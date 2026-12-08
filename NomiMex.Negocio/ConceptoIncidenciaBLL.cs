using NomiMex.Datos;
using NomiMex.Entidades.Catalogos;
using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Procesos;
using NomiMex.Entidades.Relaciones;
using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NomiMex.Negocio
{
    /// <summary>
    /// Reglas de las incidencias por concepto SAT. Única fuente de conceptos: dbo.CatConcepto (catálogo oficial de
    /// ingresos y deducciones). Administra la configuración individual permanente del trabajador
    /// (dbo.RelEmpleadoIncidencia) y la captura de incidencias del periodo (dbo.ProcIncidencias).
    /// </summary>
    public class ConceptoIncidenciaBLL : BllBase
    {
        private readonly ConceptoIncidenciaDAL _dal = new ConceptoIncidenciaDAL();
        private readonly EmpleadoDAL _empleadoDal = new EmpleadoDAL();

        private void ExigirEmpleadoDeEmpresa(int empleadoId)
        {
            Validador.SeleccionRequerida(empleadoId, "Empleado");
            SesionActual.ExigirEmpresaSeleccionada();
            int? empresaId = Ejecutar(() => _empleadoDal.ObtenerEmpresaId(empleadoId));
            if (!empresaId.HasValue) throw new ExcepcionNegocio("El empleado seleccionado ya no existe.");
            SesionActual.ExigirEmpresa(empresaId.Value);
        }

        private PeriodoResumen ObtenerPeriodoDeEmpresa(int periodoId)
        {
            Validador.SeleccionRequerida(periodoId, "Periodo");
            SesionActual.ExigirEmpresaSeleccionada();
            PeriodoResumen periodo = Ejecutar(() => new PeriodoDAL().ObtenerPorId(periodoId));
            if (periodo == null) throw new ExcepcionNegocio("El periodo seleccionado ya no existe.");
            SesionActual.ExigirEmpresa(periodo.EmpresaId);
            return periodo;
        }

        /// <summary>Conceptos SAT capturables como incidencia (percepción o deducción).</summary>
        public List<CatConcepto> ListarConceptos()
        {
            return Ejecutar(() => _dal.ListarConceptos());
        }

        /// <summary>Catálogo SAT completo de percepciones y deducciones, habilitadas o no para capturarse como incidencia.</summary>
        public List<CatConcepto> ListarCatalogo()
        {
            return Ejecutar(() => _dal.ListarCatalogo());
        }

        /// <summary>Formas de cálculo disponibles para un concepto: código y texto descriptivo.</summary>
        public static List<KeyValuePair<string, string>> ListarFormasCalculo()
        {
            return new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("MONTO_FIJO", "Monto fijo ($)"),
                new KeyValuePair<string, string>("DIAS", "Días (días x salario diario)"),
                new KeyValuePair<string, string>("HORAS", "Horas (horas x salario por hora)"),
                new KeyValuePair<string, string>("PORCENTAJE_SD", "Porcentaje del salario diario (%)")
            };
        }

        /// <summary>
        /// Define la regla de cálculo de un concepto del catálogo SAT y lo habilita para capturarse como incidencia
        /// (en un periodo, en un paquete o en la ficha de un trabajador).
        /// </summary>
        public void HabilitarConcepto(int conceptoId, string formaCalculo, decimal factor, bool esGravado, int formulaId)
        {
            ControlAcceso.Exigir(ModuloSistema.Empleados, AccionSistema.Escribir);
            Validador.SeleccionRequerida(conceptoId, "Concepto");
            Validador.SeleccionRequerida(formulaId, "Fórmula de cálculo");
            if (!ListarFormasCalculo().Any(f => f.Key == formaCalculo))
                throw new ExcepcionNegocio("Seleccione la forma de cálculo del concepto.");
            if (factor <= 0m || factor > 999999m || Math.Round(factor, 4) != factor)
                throw new ExcepcionNegocio("El factor debe ser mayor a cero, con máximo cuatro decimales.");
            FormulaIncidencia formula = ListarFormulasIncidencia().FirstOrDefault(f => f.FormulaId == formulaId);
            if (formula == null) throw new ExcepcionNegocio("La fórmula seleccionada ya no está activa.");
            ValidarFormulaIncidencia(formula.Expresion, formaCalculo, factor);
            Ejecutar(() => _dal.HabilitarConcepto(conceptoId, formaCalculo, factor, esGravado, formulaId));
        }

        /// <summary>Fórmulas activas de dbo.CatFormulaCalculo que pueden dar el importe de una incidencia.</summary>
        public List<FormulaIncidencia> ListarFormulasIncidencia()
        {
            return Ejecutar(() => _dal.ListarFormulasIncidencia());
        }

        /// <summary>
        /// Comprueba que la fórmula solo use datos de la incidencia (cantidad, unidad, sueldo diario, jornada y factor)
        /// evaluándola con cifras de muestra; así se rechaza al vincularla y no al capturar.
        /// </summary>
        public static void ValidarFormulaIncidencia(string expresion, string formaCalculo, decimal factor)
        {
            var muestra = new CatConcepto { FormaCalculo = formaCalculo, FactorMultiplicador = factor };
            try
            {
                EvaluarFormula(expresion, DatosFormula(muestra, 1m, 100m, HorasJornadaPredeterminada));
            }
            catch (ExcepcionNegocio ex)
            {
                throw new ExcepcionNegocio("La fórmula no se puede usar para esta incidencia: " + ex.Message +
                    " Variables disponibles: @CANTIDAD, @" + VariableUnidad(formaCalculo) +
                    ", @SD, @SALARIO_DIARIO, @HORAS_JORNADA, @SALARIO_HORA y @FACTOR.");
            }
        }

        /// <summary>Conceptos SAT del tipo indicado ('P' o 'D') activos, para el selector de incidencias.</summary>
        public List<CatConcepto> ListarConceptos(string tipo)
        {
            if (tipo != "P" && tipo != "D") throw new ExcepcionNegocio("El tipo de movimiento no es válido.");
            return ListarConceptos().Where(c => c.Activo && c.TipoConcepto == tipo).ToList();
        }

        /// <summary>Concepto de nómina (percepción o deducción) en que cae una incidencia legal.</summary>
        public static string TipoMovimientoLegal(CatTipoIncidencia t)
        {
            if (t == null) return null;
            bool percepcion = t.GeneraHorasExtra || t.Codigo == CodigoIncidencia.PrimaDominical ||
                              t.Codigo == CodigoIncidencia.DiaFestivoLaborado || t.Codigo == CodigoIncidencia.Bono;
            return percepcion ? "P" : "D";
        }

        /// <summary>Clave SAT con que el cálculo timbra la incidencia legal; null si solo reduce días pagados.</summary>
        public static string ClaveSATLegal(CatTipoIncidencia t)
        {
            if (t == null) return null;
            if (t.GeneraHorasExtra) return "019";
            switch (t.Codigo)
            {
                case CodigoIncidencia.PrimaDominical: return "020";
                case CodigoIncidencia.DiaFestivoLaborado:
                case CodigoIncidencia.Bono: return "038";
                case CodigoIncidencia.Descuento: return "004";
                default: return null;
            }
        }

        public List<CatTipoIncidencia> ListarTiposLegales(string tipo, bool soloActivos)
        {
            if (tipo != "P" && tipo != "D") throw new ExcepcionNegocio("El tipo de movimiento no es válido.");
            return new CatalogoBLL().ListarTiposIncidencia()
                .Where(t => (!soloActivos || t.Activo) && TipoMovimientoLegal(t) == tipo).ToList();
        }

        /// <summary>Reparto gravado/exento del importe, con la misma regla con que se persiste el recibo.</summary>
        public static void DesgloseFiscal(CatConcepto c, decimal importe, out decimal gravado, out decimal exento)
        {
            bool exenta = c != null && c.TipoConcepto == "P" && !c.EsGravado;
            gravado = exenta ? 0m : importe;
            exento = exenta ? importe : 0m;
        }

        /// <summary>Valida que el concepto SAT sea utilizable como incidencia.</summary>
        public static void ExigirConcepto(CatConcepto c)
        {
            if (c == null || string.IsNullOrWhiteSpace(c.ClaveSAT) || !c.EsIncidencia)
                throw new ExcepcionNegocio("El concepto '" + (c == null ? "" : c.Descripcion) +
                    "' no es un concepto SAT válido para incidencias.");
        }

        /// <summary>Sueldo diario base y horas de la jornada (turno o tipo de jornada) del trabajador, para calcular conceptos.</summary>
        public BaseCalculoEmpleado ObtenerBaseCalculo(int empleadoId, int? ejercicioId = null)
        {
            ExigirEmpleadoDeEmpresa(empleadoId);
            BaseCalculoEmpleado b = Ejecutar(() => _dal.ObtenerBaseCalculo(empleadoId));
            if (b == null) throw new ExcepcionNegocio("El trabajador no tiene datos de salario capturados.");
            b.HorasPredeterminadas = b.HorasJornada <= 0m;
            if (b.HorasPredeterminadas)
                b.HorasJornada = ejercicioId.HasValue && ejercicioId.Value > 0 ? JornadaEstandar(ejercicioId.Value) : HorasJornadaPredeterminada;
            return b;
        }

        // Sin turno, las incidencias se valúan con la misma jornada que usa el recibo (JORNADA_DIARIA): la estándar del ejercicio
        private decimal JornadaEstandar(int ejercicioId)
        {
            decimal jornada = Ejecutar(() => new PreNominaDAL().ObtenerJornadaDiariaEstandar(ejercicioId));
            return jornada > 0m ? jornada : HorasJornadaPredeterminada;
        }

        private Func<CatConcepto, decimal, decimal, decimal, decimal> CalculoConJornadaEstandar(int ejercicioId)
        {
            decimal estandar = JornadaEstandar(ejercicioId);
            return (c, cantidad, salario, horas) => CalcularImporte(c, cantidad, salario, horas > 0m ? horas : estandar);
        }

        public List<RelEmpleadoIncidencia> ListarAsignadas(int empleadoId)
        {
            ExigirEmpleadoDeEmpresa(empleadoId);
            return Ejecutar(() => _dal.ListarAsignadas(empleadoId));
        }

        public void Inicializar(int periodoId)
        {
            PeriodoResumen p = ObtenerPeriodoDeEmpresa(periodoId);
            if (!p.EstaAbierto) return;
            ControlAcceso.Exigir(ModuloSistema.Nomina, AccionSistema.Consultar);
            Ejecutar(() => _dal.Inicializar(p.EmpresaId, periodoId, CalculoConJornadaEstandar(p.EjercicioId)));
        }

        /// <summary>Jornada legal diurna: horas con que se calcula el salario por hora si el trabajador no tiene turno ni jornada con horas.</summary>
        public const decimal HorasJornadaPredeterminada = 8m;

        public static decimal CalcularImporte(CatConcepto c, decimal cantidad, decimal salarioDiario)
        {
            return CalcularImporte(c, cantidad, salarioDiario, HorasJornadaPredeterminada);
        }

        /// <summary>
        /// Importe de un concepto: evalúa la fórmula vinculada al concepto (dbo.CatConcepto.FormulaId → dbo.CatFormulaCalculo).
        /// La fórmula recibe la cantidad capturada (@CANTIDAD y, según la unidad, @DIAS, @HORAS, @PORCENTAJE o @IMPORTE),
        /// el sueldo diario (@SD, @SALARIO_DIARIO), las horas de la jornada (@HORAS_JORNADA), el sueldo por hora (@SALARIO_HORA)
        /// y el factor del concepto (@FACTOR). C# solo valida rangos y la precisión de almacenamiento.
        /// </summary>
        public static decimal CalcularImporte(CatConcepto c, decimal cantidad, decimal salarioDiario, decimal horasJornada)
        {
            try { return CalcularImporteValidado(c, cantidad, salarioDiario, HorasEfectivas(horasJornada)); }
            catch (OverflowException) { throw new ExcepcionNegocio("El importe excede la capacidad numérica permitida."); }
        }

        private static decimal HorasEfectivas(decimal horasJornada)
        {
            return horasJornada > 0m ? horasJornada : HorasJornadaPredeterminada;
        }

        /// <summary>Variable con que la fórmula recibe la cantidad en la unidad de captura del concepto.</summary>
        public static string VariableUnidad(string formaCalculo)
        {
            switch (formaCalculo)
            {
                case "DIAS": return "DIAS";
                case "HORAS": return "HORAS";
                case "PORCENTAJE_SD": return "PORCENTAJE";
                case "MONTO_FIJO": return "IMPORTE";
                default: throw new ExcepcionNegocio("La forma de cálculo del concepto no es válida.");
            }
        }

        /// <summary>Datos con que se evalúa la fórmula de una incidencia (nombre de variable sin @ → valor).</summary>
        public static Dictionary<string, decimal> DatosFormula(CatConcepto c, decimal cantidad, decimal salarioDiario, decimal horasJornada)
        {
            decimal horas = HorasEfectivas(horasJornada);
            return new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
            {
                { "CANTIDAD", cantidad },
                { VariableUnidad(c.FormaCalculo), cantidad },
                { "SD", salarioDiario },
                { "SALARIO_DIARIO", salarioDiario },
                { "HORAS_JORNADA", horas },
                { "SALARIO_HORA", salarioDiario / horas },
                { "FACTOR", c.FactorMultiplicador }
            };
        }

        /// <summary>Evalúa una expresión de dbo.CatFormulaCalculo con los datos de la incidencia.</summary>
        public static decimal EvaluarFormula(string expresion, IDictionary<string, decimal> datos)
        {
            if (string.IsNullOrWhiteSpace(expresion)) throw new ExcepcionNegocio("El concepto no tiene una fórmula activa vinculada.");
            var motor = new MotorFormulas(new[] { new FormulaCalculo { Nombre = "IMPORTE_INCIDENCIA", Expresion = expresion } });
            decimal valor;
            return motor.CrearSesion(n => datos.TryGetValue(n, out valor) ? valor : (decimal?)null).Valor("IMPORTE_INCIDENCIA");
        }

        /// <summary>Fórmula del concepto con las cifras reales, para que el usuario la verifique antes de guardar.</summary>
        public static string DescribirCalculo(CatConcepto c, decimal cantidad, decimal salarioDiario, decimal horasJornada)
        {
            if (c == null || string.IsNullOrWhiteSpace(c.FormulaExpresion)) return string.Empty;
            decimal importe;
            try { importe = CalcularImporte(c, cantidad, salarioDiario, horasJornada); }
            catch (ExcepcionNegocio) { return string.Empty; }

            Dictionary<string, decimal> datos = DatosFormula(c, cantidad, salarioDiario, horasJornada);
            var usados = datos.Where(d => c.FormulaExpresion.IndexOf("@" + d.Key, StringComparison.OrdinalIgnoreCase) >= 0)
                .Select(d => "@" + d.Key + " = " + d.Value.ToString("0.####"));
            return c.FormulaExpresion + "  [" + string.Join(", ", usados) + "]  = " + importe.ToString("C2");
        }

        private static decimal CalcularImporteValidado(CatConcepto c, decimal cantidad, decimal salarioDiario, decimal horasJornada)
        {
            if (c == null) throw new ExcepcionNegocio("Seleccione un concepto.");
            if (cantidad <= 0m || cantidad > 99999999999999.9999m)
                throw new ExcepcionNegocio("La cantidad debe ser positiva y caber en DECIMAL(18,4).");
            if (Math.Round(cantidad, 4) != cantidad)
                throw new ExcepcionNegocio("La cantidad admite como máximo cuatro decimales.");
            if (c.FactorMultiplicador <= 0m) throw new ExcepcionNegocio("El factor del concepto debe ser positivo.");
            if (string.IsNullOrWhiteSpace(c.FormulaExpresion))
                throw new ExcepcionNegocio("El concepto '" + c.Texto + "' no tiene fórmula de cálculo vinculada en el catálogo de fórmulas.");
            if (c.FormaCalculo != "MONTO_FIJO" && salarioDiario <= 0m)
                throw new ExcepcionNegocio("El trabajador debe tener un salario diario positivo.");
            decimal resultado = EvaluarFormula(c.FormulaExpresion, DatosFormula(c, cantidad, salarioDiario, horasJornada));
            // Precisión de almacenamiento de ProcIncidencias.ImporteCalculado (DECIMAL(18,2)).
            decimal importe = Math.Round(resultado, 2, MidpointRounding.AwayFromZero);
            if (importe <= 0m || importe > 9999999999999999.99m)
                throw new ExcepcionNegocio("El importe calculado por la fórmula debe ser positivo y caber en DECIMAL(18,2).");
            return importe;
        }

        public static string EtiquetaCantidad(CatConcepto c)
        {
            if (c == null) return "Cantidad";
            switch (c.FormaCalculo)
            {
                case "MONTO_FIJO": return "Monto ($)";
                case "DIAS": return "Días";
                case "HORAS": return "Horas";
                case "PORCENTAJE_SD": return "Porcentaje del salario diario (%)";
                default: throw new ExcepcionNegocio("Forma de cálculo desconocida.");
            }
        }

        private CatConcepto ExigirConceptoActivo(int id)
        {
            CatConcepto c = ListarConceptos().FirstOrDefault(x => x.ConceptoId == id && x.Activo);
            if (c == null) throw new ExcepcionNegocio("Seleccione un concepto activo.");
            ExigirConcepto(c);
            return c;
        }

        /// <summary>
        /// Captura una incidencia del periodo. Si <paramref name="permanente"/> es verdadero, el concepto se guarda
        /// además en la configuración permanente del empleado para precargarse en periodos siguientes.
        /// </summary>
        public void Registrar(int periodoId, int empleadoId, int conceptoId, decimal cantidad, string observaciones, bool permanente)
        {
            ControlAcceso.Exigir(ModuloSistema.Nomina, AccionSistema.Escribir);
            if (permanente) ControlAcceso.Exigir(ModuloSistema.Empleados, AccionSistema.Escribir);
            PeriodoResumen p = ObtenerPeriodoDeEmpresa(periodoId);
            if (!p.EstaAbierto) throw new ExcepcionNegocio("El periodo ya no admite incidencias.");
            DatosEmpleadoCalculo empleado = Ejecutar(() => new PreNominaDAL()
                .ListarEmpleadosCalculo(p.EmpresaId, periodoId, p.FechaFin, empleadoId)).SingleOrDefault();
            if (empleado == null)
            {
                throw new ExcepcionNegocio(p.EsEspecial
                    ? "El empleado no está asignado a este periodo especial. Agréguelo con '+ Agregar empleado al periodo'."
                    : "El empleado no pertenece a la empresa y periodicidad del periodo.");
            }
            CatConcepto c = ExigirConceptoActivo(conceptoId);
            string obs = Validador.Opcional(observaciones, "Observaciones", 250);
            Inicializar(periodoId);
            Func<CatConcepto, decimal, decimal, decimal, decimal> calcular = CalculoConJornadaEstandar(p.EjercicioId);
            var i = new ProcIncidenciaConcepto
            {
                IdPeriodo = periodoId,
                IdEmpleado = empleadoId,
                IdConceptoSAT = conceptoId,
                CantidadOValor = cantidad,
                ImporteCalculado = calcular(c, cantidad, empleado.SalarioDiario, empleado.HorasJornada),
                Observaciones = obs,
                EsPermanente = permanente
            };
            RelEmpleadoIncidencia asignada = permanente ? new RelEmpleadoIncidencia
            {
                IdEmpleado = empleadoId,
                IdConceptoSAT = conceptoId,
                CantidadOValor = cantidad,
                EsPermanente = true,
                Observaciones = obs,
                Activo = true
            } : null;
            Ejecutar(() => _dal.Registrar(p.EmpresaId, i, asignada, calcular));
        }

        public void Quitar(int periodoId, int empleadoId, int incidenciaId, bool tambienPermanente)
        {
            ControlAcceso.Exigir(ModuloSistema.Nomina, AccionSistema.Escribir);
            if (tambienPermanente) ControlAcceso.Exigir(ModuloSistema.Empleados, AccionSistema.Escribir);
            int empresaId = SesionActual.ExigirEmpresaSeleccionada();
            Validador.SeleccionRequerida(periodoId, "Periodo");
            Validador.SeleccionRequerida(empleadoId, "Empleado");
            Validador.SeleccionRequerida(incidenciaId, "Incidencia");
            Ejecutar(() => _dal.Quitar(empresaId, periodoId, empleadoId, incidenciaId, tambienPermanente));
        }

        public void GuardarAsignada(RelEmpleadoIncidencia r)
        {
            ControlAcceso.Exigir(ModuloSistema.Empleados, AccionSistema.Escribir);
            if (r == null) throw new ExcepcionNegocio("Falta la configuración del concepto.");
            ExigirEmpleadoDeEmpresa(r.IdEmpleado);
            if (r.Activo) ExigirConceptoActivo(r.IdConceptoSAT);
            if (r.CantidadOValor <= 0m || r.CantidadOValor > 99999999999999.9999m)
                throw new ExcepcionNegocio("La cantidad debe ser positiva y caber en DECIMAL(18,4).");
            if (Math.Round(r.CantidadOValor, 4) != r.CantidadOValor)
                throw new ExcepcionNegocio("La cantidad admite como máximo cuatro decimales.");
            r.Observaciones = Validador.Opcional(r.Observaciones, "Observaciones", 250);
            Ejecutar(() => _dal.GuardarAsignada(r, SesionActual.ExigirEmpresaSeleccionada()));
        }

        public void DesactivarAsignada(int empleadoId, int id)
        {
            ControlAcceso.Exigir(ModuloSistema.Empleados, AccionSistema.Escribir);
            RelEmpleadoIncidencia r = ListarAsignadas(empleadoId).SingleOrDefault(i => i.IdEmpleadoIncidencia == id);
            if (r == null) throw new ExcepcionNegocio("El concepto asignado ya no pertenece al empleado.");
            if (r.EsBase) throw new ExcepcionNegocio("Los conceptos base (sueldo, IMSS, ISR y subsidio) los calcula el sistema y no se pueden quitar.");
            r.Activo = false;
            Ejecutar(() => _dal.GuardarAsignada(r, SesionActual.ExigirEmpresaSeleccionada()));
        }

        /// <summary>Conceptos base (IMSS, ISR, subsidio) que el trabajador calcula o no (exclusiones permanentes).</summary>
        public ExclusionesBaseEmpleado ObtenerExclusionesBase(int empleadoId)
        {
            ExigirEmpleadoDeEmpresa(empleadoId);
            return Ejecutar(() => _dal.ObtenerExclusionesBase(empleadoId));
        }

        public void GuardarExclusionesBase(int empleadoId, ExclusionesBaseEmpleado e)
        {
            ControlAcceso.Exigir(ModuloSistema.Empleados, AccionSistema.Escribir);
            ExigirEmpleadoDeEmpresa(empleadoId);
            if (e == null) throw new ExcepcionNegocio("Faltan las exclusiones del trabajador.");
            Ejecutar(() => _dal.GuardarExclusionesBase(empleadoId, e, SesionActual.ExigirEmpresaSeleccionada()));
        }

        /// <summary>Exclusiones de conceptos base por trabajador aplicables al periodo (permanentes o del periodo).</summary>
        public Dictionary<int, HashSet<string>> ListarExclusionesBasePeriodo(int periodoId)
        {
            ObtenerPeriodoDeEmpresa(periodoId);
            return Ejecutar(() => _dal.ListarExclusionesBasePeriodo(periodoId));
        }

        /// <summary>Excluye o restaura un concepto base (IMSS/ISR/subsidio) de un trabajador solo en el periodo.</summary>
        public void ExcluirConceptoPeriodo(int periodoId, int empleadoId, string tipo, string clave, bool excluir)
        {
            ControlAcceso.Exigir(ModuloSistema.Nomina, AccionSistema.Escribir);
            int empresaId = SesionActual.ExigirEmpresaSeleccionada();
            Validador.SeleccionRequerida(periodoId, "Periodo");
            Validador.SeleccionRequerida(empleadoId, "Empleado");
            if (!((tipo == "D" && (clave == "001" || clave == "002")) || (tipo == "O" && clave == "002")))
                throw new ExcepcionNegocio("Solo se pueden excluir IMSS, ISR o subsidio como conceptos base.");
            Ejecutar(() => _dal.ExcluirConceptoPeriodo(empresaId, periodoId, empleadoId, tipo, clave, excluir));
        }

        /// <summary>Fórmula(s) de cálculo del concepto, tomadas de la BD (para mostrarlas en los formularios).</summary>
        public string ObtenerFormulaConcepto(int conceptoId)
        {
            return Ejecutar(() => _dal.ObtenerFormulaConcepto(conceptoId));
        }
    }
}
