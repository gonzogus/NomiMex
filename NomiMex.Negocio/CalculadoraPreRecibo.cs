using NomiMex.Entidades.Procesos;
using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace NomiMex.Negocio
{
    /// <summary>
    /// Cálculo del pre-recibo de un trabajador. Las reglas no están en el código: cada importe sale de una fórmula de
    /// dbo.CatFormulaCalculo (tipo RECIBO) y los renglones automáticos del recibo, de dbo.CatReciboRenglon. Aquí solo se
    /// reúnen los datos del trabajador y del periodo (<see cref="DatosDisponibles"/>), se ofrecen las consultas a las tablas
    /// fiscales (<see cref="FuncionesDeTabla"/>) y se arma el recibo con lo que devuelven las fórmulas.
    /// Cada renglón se redondea a centavos y los totales son la suma de los renglones.
    /// </summary>
    public static class CalculadoraPreRecibo
    {
        private const decimal HorasPorJornada = ConceptoIncidenciaBLL.HorasJornadaPredeterminada;
        private const decimal LimiteBaseFiscal = 99999999999999.99m;
        private static readonly string[] ClavesCuotaObrera = { "EM_EXC", "EM_DIN", "EM_GMP", "IV", "CEV" };

        /// <summary>Resultados que el recibo toma de las fórmulas además de sus renglones.</summary>
        public const string FormulaDiasPagados = "DIAS_PAGADOS_RECIBO";
        public const string FormulaDiasSeptimo = "DIAS_SEPTIMO";

        private const string PercepcionesGravadas = "PERCEPCIONES_GRAVADAS";
        private const string PercepcionesExentas = "PERCEPCIONES_EXENTAS";

        /// <summary>
        /// Datos que las fórmulas pueden usar como @VARIABLE. Los pone el sistema para cada trabajador y periodo, por lo que
        /// una fórmula no puede llamarse igual que uno de ellos.
        /// </summary>
        public static readonly string[] DatosDisponibles =
        {
            // Periodo
            "DIAS_PERIODO", "DIAS_CALENDARIO_PERIODO", "DIAS_ANTES_INGRESO", "DESCANSOS", "FESTIVOS_PERIODO", "ES_ESPECIAL", "ES_MENSUAL", "ANIO_CALCULO", "MES_CALCULO",
            // Trabajador
            "SD", "SDI", "SBC", "ES_ASIMILADO_06", "SALARIO_ASIMILADO_06", "DIAS_ASIMILADO_06",
            "HORAS_JORNADA", "JORNADA_DIARIA", "TIENE_DIAS_SEMANA", "DIAS_SEMANA", "ANIOS_SERVICIO",
            "RETIENE_ISR", "CALCULA_IMSS", "APLICA_SUBSIDIO",
            "INFONAVIT_CUOTA_FIJA", "INFONAVIT_PORCENTAJE",             "INFONAVIT_VSM", "INFONAVIT_DIAS_VIGENTES", "INFONAVIT_SALDO", "FONACOT_ABONO", "PRESTAMOS_ABONO",
            // Valores vigentes y política de pagos (con el ajuste por empresa, periodo o trabajador cuando existe)
            "UMA", "UMA_MENSUAL", "SMG", "PORCENTAJE_PRIMA_DOMINICAL", "TOPE_UMA_PRIMA_DOMINICAL", "FACTOR_HORAS_EXTRA_DOBLE",
            "FACTOR_HORAS_EXTRA_TRIPLE", "EXENCION_HORAS_EXTRA_UMAS_SEMANAL", "LIMITE_HORAS_EXTRA_SIN_GRAVAR",
            "FACTOR_DIA_FESTIVO_LABORADO", "TOPE_UMA_AGUINALDO", "PORCENTAJE_PRIMA_VACACIONAL", "TOPE_UMA_PRIMA_VACACIONAL",
            // Cantidades capturadas en el periodo
            "DIAS_DESCONTADOS", "HORAS_EXTRA_CAPTURADAS", "HORAS_EXTRA_TRIPLES_CAPTURADAS", "DIAS_FESTIVOS_LABORADOS", "DIAS_PRIMA_DOMINICAL",
            "BONOS", "DESCUENTOS", "DIAS_AGUINALDO", "DIAS_PRIMA_VACACIONAL", "DIAS_VACACIONES_PERIODO", "DIAS_ANTIGUEDAD", "DIAS_INDEMNIZACION", "PTU_CAPTURADA",
            // Conceptos capturados con importe (percepciones gravadas y exentas, y deducciones)
            "CONCEPTOS_GRAVADOS", "CONCEPTOS_EXENTOS", "CONCEPTOS_DEDUCCIONES",
            // Suma de los renglones de percepción del recibo más los conceptos capturados: base del ISR
            PercepcionesGravadas, PercepcionesExentas
        };

        /// <summary>Funciones que consultan las tablas fiscales del ejercicio y que las fórmulas pueden llamar.</summary>
        public static readonly string[] FuncionesDeTabla = { "TARIFA_ISR", "SUBSIDIO_EMPLEO", "SUBSIDIO_ENTREGABLE", "CUOTA_IMSS_OBRERA", "TARIFA_ISR_ANUAL" };

        /// <summary>
        /// Datos que salen de la política de pagos de la empresa y que un parámetro de empleado, periodo o empresa puede sustituir.
        /// La fila global de RelParametroCalculo es solo un valor de respaldo y no le gana a la política.
        /// </summary>
        private static readonly string[] ParametrosDePolitica =
        {
            "PORCENTAJE_PRIMA_DOMINICAL", "TOPE_UMA_PRIMA_DOMINICAL", "FACTOR_HORAS_EXTRA_DOBLE", "FACTOR_HORAS_EXTRA_TRIPLE",
            "EXENCION_HORAS_EXTRA_UMAS_SEMANAL", "LIMITE_HORAS_EXTRA_SIN_GRAVAR", "FACTOR_DIA_FESTIVO_LABORADO"
        };

        private static readonly ConditionalWeakTable<ParametrosCalculoNomina, Catalogo> Catalogos =
            new ConditionalWeakTable<ParametrosCalculoNomina, Catalogo>();

        public static PreReciboDTO Calcular(PeriodoResumen periodo, ParametrosCalculoNomina par, DatosEmpleadoCalculo empleado,
                                            IncidenciasEmpleado incidencias, IEnumerable<ProcIncidenciaConcepto> conceptos = null,
                                            ISet<string> conceptosBaseExcluidos = null)
        {
            ExigirPeriodoFiscal(periodo);
            ExigirDatosFiscales(par, periodo.Anio, periodo.FechaPago);
            Catalogo catalogo = Catalogos.GetValue(par, p => new Catalogo(p));
            List<ProcIncidenciaConcepto> movimientos = (conceptos ?? Enumerable.Empty<ProcIncidenciaConcepto>()).ToList();
            IncidenciasEmpleado inc = incidencias ?? new IncidenciasEmpleado();
            var excluidos = new HashSet<string>(conceptosBaseExcluidos ?? new HashSet<string>());
            Dictionary<string, decimal> datos = ReunirDatos(periodo, par, empleado, inc, movimientos, excluidos);
            foreach (string nombre in ParametrosDePolitica)
            {
                decimal? especifico = catalogo.ParametroEspecifico(nombre, periodo.EmpresaId, periodo.PeriodoId, empleado.EmpleadoId);
                if (especifico.HasValue) datos[nombre] = especifico.Value;
            }

            MotorFormulas.Sesion sesion = null;
            sesion = catalogo.Motor.CrearSesion(
                delegate (string nombre)
                {
                    decimal valor;
                    if (datos.TryGetValue(nombre, out valor)) return valor;
                    // La base del ISR usa las mismas partes redondeadas que se guardan en el recibo.
                    if (Igual(nombre, PercepcionesGravadas))
                        return catalogo.Percepciones.Sum(r => Partes(sesion, r).Gravado) + datos["CONCEPTOS_GRAVADOS"];
                    if (Igual(nombre, PercepcionesExentas))
                        return catalogo.Percepciones.Sum(r => Partes(sesion, r).Exento) + datos["CONCEPTOS_EXENTOS"];
                    return (decimal?)null;
                },
                nombre => catalogo.Parametro(nombre, periodo.EmpresaId, periodo.PeriodoId, empleado.EmpleadoId),
                (funcion, argumentos) => ConsultarTabla(funcion, argumentos, par));

            if (inc.DiasVacacionesPeriodo > 0m &&
                (periodo.EsEspecial || inc.DiasVacacionesPeriodo > sesion.Valor("DIAS_LABORABLES_PAGADOS") ||
                 sesion.Valor("SUELDO_SIN_VACACIONES") < 0m))
                throw new ExcepcionNegocio("Los días de vacaciones asignados superan el sueldo pagado en el periodo. Revise la distribución y las incidencias.");

            PreReciboDTO pre = new PreReciboDTO
            {
                PeriodoId = periodo.PeriodoId,
                EmpleadoId = empleado.EmpleadoId,
                NumeroEmpleado = empleado.NumeroEmpleado,
                NombreCompleto = empleado.NombreCompleto,
                RFC = empleado.RFC,
                CURP = empleado.CURP,
                NSS = empleado.NSS,
                Puesto = empleado.Puesto,
                Departamento = empleado.Departamento,
                TipoRegimenId = empleado.TipoRegimenId,
                SalarioDiario = empleado.SalarioDiario,
                SDI = empleado.SDI,
                SBC = empleado.SBC,
                DiasPagados = sesion.Valor(FormulaDiasPagados),
                DiasSeptimo = sesion.Valor(FormulaDiasSeptimo),
                DiasSemana = empleado.DiasLaboradosSemana,
                DiasSemanaSoloPeriodo = empleado.DiasSemanaSoloPeriodo,
                TotalGravado = Dec(sesion.Valor(PercepcionesGravadas), 4),
                TotalExento = Dec(sesion.Valor(PercepcionesExentas), 4),
                TotalIncidencias = inc.TotalActivas + movimientos.Count,
                IncidenciasCalculo = inc,
                ExclusionesCalculo = excluidos,
                ReglasCalculo = par,
                PeriodoCalculo = new PeriodoResumen
                {
                    PeriodoId = periodo.PeriodoId,
                    EmpresaId = periodo.EmpresaId,
                    EjercicioId = periodo.EjercicioId,
                    Anio = periodo.Anio,
                    PeriodicidadPagoId = periodo.PeriodicidadPagoId,
                    PeriodicidadClave = periodo.PeriodicidadClave,
                    FechaInicio = periodo.FechaInicio,
                    FechaFin = periodo.FechaFin,
                    FechaPago = periodo.FechaPago,
                    DiasPeriodo = periodo.DiasPeriodo,
                    DiaDescanso = periodo.DiaDescanso,
                    CalculaSeptimoDia = periodo.CalculaSeptimoDia,
                    TotalFestivos = periodo.TotalFestivos
                },
                FechaIngresoCalculo = empleado.FechaIngreso,
                HorasJornadaCalculo = empleado.HorasJornada,
                CreditosCalculo = new CreditosCalculo
                {
                    TipoInfonavit = empleado.TipoDescuentoInfonavit,
                    MontoInfonavit = empleado.MontoDescuentoInfonavit,
                    DiasInfonavit = empleado.DiasVigenciaInfonavit,
                    SaldoInfonavit = empleado.SaldoInfonavit,
                    AbonoFonacot = empleado.DescuentoFonacot,
                    AbonoPrestamos = empleado.DescuentoPrestamos
                }
            };

            foreach (RenglonRecibo r in catalogo.Renglones)
            {
                var partes = Partes(sesion, r);
                decimal? cantidad = r.VariableCantidad == null ? (decimal?)null : sesion.Valor(r.VariableCantidad);
                string Desglose() => "Importe:" + Environment.NewLine + sesion.Explicar(r.FormulaImporte) +
                    (r.FormulaExento == null ? string.Empty : Environment.NewLine + Environment.NewLine + "Parte exenta:" + Environment.NewLine + sesion.Explicar(r.FormulaExento));
                AgregarConcepto(r.TipoConcepto == "D" ? pre.Deducciones : pre.Percepciones, r.TipoConcepto, r.ClaveSAT, r.Descripcion,
                    cantidad, partes.Gravado, partes.Exento, catalogo.CodigosOrigen[r], Desglose);
            }

            foreach (ProcIncidenciaConcepto i in movimientos)
            {
                ConceptoIncidenciaBLL.ExigirConcepto(i.Concepto);
                bool percepcion = i.Concepto.TipoConcepto == "P";
                // Los otros pagos (p. ej. saldo a favor del ajuste anual, 004) no son ingreso gravable: van completos como exentos
                bool otroPago = i.Concepto.TipoConcepto == "O";
                var linea = new PreReciboConceptoDTO
                {
                    IdIncidenciaConcepto = i.IdIncidencia,
                    EsPermanente = i.EsPermanente,
                    TipoConcepto = i.Concepto.TipoConcepto,
                    Clave = i.Concepto.ClaveSAT,
                    Descripcion = i.Concepto.Descripcion,
                    Cantidad = i.CantidadOValor,
                    UnidadCaptura = i.Concepto.FormaCalculo == "HORAS" ? " h" :
                        i.Concepto.FormaCalculo == "DIAS" ? " d" : i.Concepto.FormaCalculo == "PORCENTAJE_SD" ? " %" : " $",
                    ImporteGravado = otroPago || (percepcion && !i.Concepto.EsGravado) ? 0m : i.ImporteCalculado,
                    ImporteExento = otroPago || (percepcion && !i.Concepto.EsGravado) ? i.ImporteCalculado : 0m,
                    Desglose = "Concepto capturado: " + i.Concepto.Descripcion + " (" + i.CantidadOValor.ToString("0.####") + ")" +
                        Environment.NewLine + "Importe registrado: " + i.ImporteCalculado.ToString("C2") + Environment.NewLine +
                        "Fórmula del concepto con los datos vigentes del trabajador:" + Environment.NewLine +
                        ConceptoIncidenciaBLL.DescribirCalculo(i.Concepto, i.CantidadOValor, empleado.SalarioDiario,
                            empleado.HorasJornada > 0m ? empleado.HorasJornada : par.JornadaDiariaEstandar)
                };
                (percepcion || otroPago ? pre.Percepciones : pre.Deducciones).Add(linea);
            }

            pre.TotalPercepciones = pre.Percepciones.Sum(c => c.Total);
            pre.TotalDeducciones = pre.Deducciones.Sum(c => c.Total);
            pre.NetoPagar = CalculadoraNomina.CalcularNeto(pre.TotalPercepciones, pre.TotalDeducciones);
            return pre;
        }

        /// <summary>
        /// Prepara la evaluación de fórmulas del catálogo fuera de un recibo, para los módulos que anticipan un importe (como
        /// Aguinaldo). Usa las mismas fórmulas, parámetros y tablas fiscales que el recibo; <paramref name="datos"/> aporta
        /// los valores propios del módulo y devuelve null para lo que no conoce. <paramref name="funciones"/> agrega tablas
        /// propias del módulo (como TARIFA_ISR_ANUAL en el ajuste anual) y devuelve null para las que no atiende.
        /// </summary>
        public static MotorFormulas.Sesion CrearSesion(ParametrosCalculoNomina par, Func<string, decimal?> datos,
                                                       int empresaId, int? periodoId, int empleadoId,
                                                       Func<string, decimal[], decimal?> funciones = null)
        {
            Catalogo catalogo = Catalogos.GetValue(par, p => new Catalogo(p));
            return catalogo.Motor.CrearSesion(
                datos,
                nombre => catalogo.Parametro(nombre, empresaId, periodoId, empleadoId),
                (funcion, argumentos) => (funciones == null ? null : funciones(funcion, argumentos)) ?? ConsultarTabla(funcion, argumentos, par));
        }

        #region Datos del trabajador y del periodo

        private static Dictionary<string, decimal> ReunirDatos(PeriodoResumen periodo, ParametrosCalculoNomina par, DatosEmpleadoCalculo empleado,
                                                               IncidenciasEmpleado inc, List<ProcIncidenciaConcepto> movimientos, ISet<string> excluidos)
        {
            string tipoInfonavit = empleado.TipoDescuentoInfonavit;
            decimal montoInfonavit = empleado.MontoDescuentoInfonavit;
            bool asimilado06 = empleado.TipoRegimenId == TipoRegimenSat.AsimiladoSociedadCivilId;
            return new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
            {
                { "DIAS_PERIODO", periodo.DiasPeriodo },
                { "DIAS_CALENDARIO_PERIODO", (periodo.FechaFin.Date - periodo.FechaInicio.Date).Days + 1 },
                { "DIAS_ANTES_INGRESO", CalculadoraNomina.DiasAntesDeIngreso(periodo, empleado.FechaIngreso) },
                { "DESCANSOS", CalculadoraNomina.ContarDescansos(periodo, empleado.FechaIngreso) },
                { "FESTIVOS_PERIODO", periodo.TotalFestivos },
                { "ES_ESPECIAL", periodo.EsEspecial ? 1m : 0m },
                { "ES_MENSUAL", periodo.PeriodicidadClave == ClavePeriodicidad.Mensual ? 1m : 0m },
                { "ANIO_CALCULO", periodo.FechaPago.Year },
                { "MES_CALCULO", periodo.FechaPago.Month },

                { "SD", asimilado06 ? 0m : empleado.SalarioDiario },
                { "SDI", asimilado06 ? 0m : empleado.SDI },
                { "SBC", asimilado06 ? 0m : empleado.SBC },
                { "ES_ASIMILADO_06", asimilado06 ? 1m : 0m },
                { "SALARIO_ASIMILADO_06", asimilado06 ? empleado.SalarioDiario : 0m },
                { "DIAS_ASIMILADO_06", DiasAsimiladoRegimen06(periodo, empleado) },
                { "HORAS_JORNADA", empleado.HorasJornada },
                { "JORNADA_DIARIA", par.JornadaDiariaEstandar > 0m ? par.JornadaDiariaEstandar : HorasPorJornada },
                { "TIENE_DIAS_SEMANA", empleado.DiasLaboradosSemana.HasValue ? 1m : 0m },
                { "DIAS_SEMANA", empleado.DiasLaboradosSemana ?? 0 },
                { "ANIOS_SERVICIO", AniosCumplidos(empleado.FechaIngreso, periodo.FechaFin) },
                // Checks de la ficha del trabajador (o conceptos base quitados solo en el periodo): "TipoConcepto|ClaveSAT"
                { "CALCULA_IMSS", !asimilado06 && !excluidos.Contains("D|001") ? 1m : 0m },
                { "RETIENE_ISR", asimilado06 || !excluidos.Contains("D|002") ? 1m : 0m },
                { "APLICA_SUBSIDIO", !asimilado06 && !excluidos.Contains("O|002") ? 1m : 0m },
                { "INFONAVIT_CUOTA_FIJA", tipoInfonavit == "CUOTA_FIJA" ? montoInfonavit : 0m },
                { "INFONAVIT_PORCENTAJE", tipoInfonavit == "PORCENTAJE" ? montoInfonavit : 0m },
                { "INFONAVIT_VSM", tipoInfonavit == "VSM" ? montoInfonavit : 0m },
                { "INFONAVIT_DIAS_VIGENTES", empleado.DiasVigenciaInfonavit },
                { "INFONAVIT_SALDO", empleado.SaldoInfonavit ?? 0m },
                { "FONACOT_ABONO", empleado.DescuentoFonacot },
                { "PRESTAMOS_ABONO", empleado.DescuentoPrestamos },

                { "UMA", par.UMADiaria },
                { "UMA_MENSUAL", par.UMAMensual },
                { "SMG", par.SalarioMinimoGeneral },
                // Política de pagos de la empresa; Calcular la sustituye con el parámetro de empleado, periodo o empresa si existe
                { "PORCENTAJE_PRIMA_DOMINICAL", par.PorcentajePrimaDominical },
                { "TOPE_UMA_PRIMA_DOMINICAL", par.ExencionPrimaDominicalUMAs },
                { "FACTOR_HORAS_EXTRA_DOBLE", par.FactorHoraExtraDoble },
                { "FACTOR_HORAS_EXTRA_TRIPLE", par.FactorHoraExtraTriple },
                { "EXENCION_HORAS_EXTRA_UMAS_SEMANAL", par.ExencionHorasExtraUMAsSemanal },
                { "LIMITE_HORAS_EXTRA_SIN_GRAVAR", par.LimiteHorasExtraSinGravar },
                { "FACTOR_DIA_FESTIVO_LABORADO", par.FactorDiaFestivoLaborado },

                { "DIAS_DESCONTADOS", Dec(inc.DiasDescontados, 2) },
                // Horas extra tal como se capturaron; el reparto doble/triple lo hacen las fórmulas HORAS_EXTRA_DOBLES y _TRIPLES.
                { "HORAS_EXTRA_CAPTURADAS", Dec(inc.HorasExtraDobles, 2) },
                { "HORAS_EXTRA_TRIPLES_CAPTURADAS", Dec(inc.HorasExtraTriples, 2) },
                { "DIAS_FESTIVOS_LABORADOS", Dec(inc.DiasFestivosLaborados, 2) },
                { "DIAS_PRIMA_DOMINICAL", Dec(inc.DiasPrimaDominical, 2) },
                { "BONOS", Dec(inc.Bonos, 2) },
                { "DESCUENTOS", Dec(inc.Descuentos, 2) },
                { "DIAS_AGUINALDO", Dec(inc.DiasAguinaldo, 2) },
                { "DIAS_PRIMA_VACACIONAL", Dec(inc.DiasPrimaVacacional, 2) },
                { "DIAS_VACACIONES_PERIODO", Dec(inc.DiasVacacionesPeriodo, 2) },
                { "DIAS_ANTIGUEDAD", Dec(inc.DiasAntiguedad, 2) },
                { "DIAS_INDEMNIZACION", Dec(inc.DiasIndemnizacion, 2) },
                { "PTU_CAPTURADA", Dec(inc.ImportePTU, 2) },

                { "CONCEPTOS_GRAVADOS", movimientos.Where(i => i.Concepto.TipoConcepto == "P" && i.Concepto.EsGravado).Sum(i => i.ImporteCalculado) },
                { "CONCEPTOS_EXENTOS", movimientos.Where(i => i.Concepto.TipoConcepto == "P" && !i.Concepto.EsGravado).Sum(i => i.ImporteCalculado) },
                { "CONCEPTOS_DEDUCCIONES", movimientos.Where(i => i.Concepto.TipoConcepto == "D").Sum(i => i.ImporteCalculado) }
            };
        }

        private static decimal DiasAsimiladoRegimen06(PeriodoResumen periodo, DatosEmpleadoCalculo empleado)
        {
            if (empleado.TipoRegimenId != TipoRegimenSat.AsimiladoSociedadCivilId || periodo.EsEspecial)
                return 0m;
            DateTime inicio = empleado.FechaIngreso.Date > periodo.FechaInicio.Date
                ? empleado.FechaIngreso.Date
                : periodo.FechaInicio.Date;
            return inicio > periodo.FechaFin.Date ? 0m : (periodo.FechaFin.Date - inicio).Days + 1m;
        }

        /// <summary>Años completos de servicio entre ingreso y corte (equivalente a dbo.fn_AniosCumplidos).</summary>
        private static int AniosCumplidos(DateTime ingreso, DateTime corte)
        {
            if (corte < ingreso) return 0;
            int anios = corte.Year - ingreso.Year;
            if (ingreso.AddYears(anios) > corte) anios--;
            return anios;
        }

        #endregion

        #region Consultas a las tablas fiscales

        /// <summary>Evita usar las tarifas de un ejercicio distinto al de la fecha de pago.</summary>
        public static void ExigirPeriodoFiscal(PeriodoResumen periodo)
        {
            if (periodo == null || periodo.FechaFin == DateTime.MinValue || periodo.FechaPago == DateTime.MinValue)
                throw new ExcepcionNegocio("El periodo debe tener fecha final y fecha de pago para calcular la nómina.");
            if (periodo.FechaPago.Year != periodo.Anio)
                throw new ExcepcionNegocio("La fecha de pago pertenece a un ejercicio distinto al del periodo. " +
                    "Este caso requiere seleccionar y validar las tarifas del ejercicio de pago antes de calcular.");
        }

        /// <summary>Impide calcular con datos fiscales incompletos antes de inicializar o emitir incidencias.</summary>
        public static void ExigirDatosFiscales(ParametrosCalculoNomina par, int anio, DateTime fecha)
        {
            if (par == null) throw new ExcepcionNegocio("No se recibieron los datos fiscales del periodo.");

            var faltantes = new List<string>();
            if (par.UMADiaria <= 0m || par.UMAMensual <= 0m) faltantes.Add("UMA diaria y mensual vigente");
            if (par.SalarioMinimoGeneral <= 0m) faltantes.Add("salario mínimo general vigente");
            if (!TarifaCompleta(par.TablaISR)) faltantes.Add("tarifa mensual de ISR completa y sin huecos");
            if (!SubsidioCompleto(par.TablaSubsidio)) faltantes.Add("tabla completa de subsidio al empleo");
            if (!CuotasCompletas(par.CuotasIMSS))
                faltantes.Add("cuotas obreras IMSS completas");

            if (faltantes.Count > 0)
                throw new ExcepcionNegocio("No se puede calcular la nómina del ejercicio " + anio +
                    " con fecha de pago " + fecha.ToString("dd/MM/yyyy") + ". Faltan: " + string.Join(", ", faltantes) +
                    ". Cargue y revise los valores oficiales vigentes antes de continuar.");
        }

        private static bool TarifaCompleta(List<TramoISR> tarifa)
        {
            if (tarifa == null || tarifa.Count == 0 || tarifa.Any(t => t == null)) return false;
            List<TramoISR> tramos = tarifa.OrderBy(t => t.Renglon).ToList();
            if (tramos[0].LimiteInferior < 0m || tramos[0].LimiteInferior > 0.01m) return false;
            for (int i = 0; i < tramos.Count; i++)
            {
                TramoISR tramo = tramos[i];
                if (tramo.Renglon <= 0 || tramo.LimiteSuperior < tramo.LimiteInferior ||
                    tramo.CuotaFija < 0m || tramo.TasaExcedente < 0m || tramo.TasaExcedente > 1m)
                    return false;
                if (i > 0 && (tramo.Renglon == tramos[i - 1].Renglon ||
                              tramo.LimiteInferior != tramos[i - 1].LimiteSuperior + 0.01m))
                    return false;
            }
            return tramos[tramos.Count - 1].LimiteSuperior >= LimiteBaseFiscal;
        }

        private static bool SubsidioCompleto(List<TramoSubsidio> tabla)
        {
            if (tabla == null || tabla.Count == 0 || tabla.Any(t => t == null)) return false;
            List<TramoSubsidio> tramos = tabla.OrderBy(t => t.HastaIngreso).ToList();
            for (int i = 0; i < tramos.Count; i++)
            {
                if (tramos[i].HastaIngreso < 0m || tramos[i].MontoSubsidio < 0m ||
                    (i > 0 && tramos[i].HastaIngreso == tramos[i - 1].HastaIngreso))
                    return false;
            }
            return tramos[tramos.Count - 1].HastaIngreso >= LimiteBaseFiscal;
        }

        private static bool CuotasCompletas(List<CuotaIMSSObrera> cuotas)
        {
            if (cuotas == null || cuotas.Any(c => c == null)) return false;
            foreach (string clave in ClavesCuotaObrera)
            {
                List<CuotaIMSSObrera> coincidencias = cuotas.Where(c => Igual(c.ClaveConcepto, clave)).ToList();
                if (coincidencias.Count != 1) return false;
                CuotaIMSSObrera cuota = coincidencias[0];
                if (cuota.PorcentajeObrero <= 0m || cuota.PorcentajeObrero > 1m ||
                    !(Igual(cuota.BaseCalculo, "SBC") || Igual(cuota.BaseCalculo, "SBC_EXCEDENTE_3UMA") ||
                      Igual(cuota.BaseCalculo, "UMA_DIARIA_POR_TRAB")))
                    return false;
            }
            return true;
        }

        private static decimal? ConsultarTabla(string funcion, decimal[] argumentos, ParametrosCalculoNomina par)
        {
            if (funcion == "TARIFA_ISR" && argumentos.Length == 1) return CalcularISRMensual(argumentos[0], par.TablaISR);
            if (funcion == "SUBSIDIO_EMPLEO" && argumentos.Length == 1) return CalcularSubsidioMensual(argumentos[0], par.TablaSubsidio);
            if (funcion == "SUBSIDIO_ENTREGABLE" && argumentos.Length == 1)
                return argumentos[0] <= 0m ? 0m : (BuscarTramoSubsidio(argumentos[0], par.TablaSubsidio).PermiteEntrega ? 1m : 0m);
            if (funcion == "CUOTA_IMSS_OBRERA" && argumentos.Length == 2) return CalcularCuotaObrera(argumentos[0], par.UMADiaria, argumentos[1], par.CuotasIMSS);
            return null;
        }

        /// <summary>ISR mensual (Art. 96 LISR): cuota fija más la tasa sobre el excedente del límite inferior.</summary>
        public static decimal CalcularISRMensual(decimal baseMensual, IEnumerable<TramoISR> tarifa)
        {
            return CalcularTarifa(baseMensual, tarifa, "mensual");
        }

        /// <summary>
        /// Impuesto de una tarifa de ISR (mensual del Art. 96 o anual del Art. 152): cuota fija más la tasa sobre el
        /// excedente del límite inferior del renglón que contiene la base.
        /// </summary>
        public static decimal CalcularTarifa(decimal baseGravable, IEnumerable<TramoISR> tarifa, string nombreTarifa)
        {
            if (tarifa == null || !tarifa.Any())
                throw new ExcepcionNegocio("No hay tarifa " + nombreTarifa + " de ISR para el ejercicio.");
            if (baseGravable <= 0m) return 0m;
            baseGravable = Dec(baseGravable, 2);
            if (baseGravable == 0m) return 0m;
            TramoISR tramo = tarifa.OrderBy(t => t.Renglon)
                .FirstOrDefault(t => baseGravable >= t.LimiteInferior && baseGravable <= t.LimiteSuperior);
            if (tramo == null)
                throw new ExcepcionNegocio("La tarifa " + nombreTarifa + " de ISR no cubre la base " + baseGravable.ToString("N2") + ".");
            return Dec(tramo.CuotaFija + (baseGravable - tramo.LimiteInferior) * tramo.TasaExcedente, 4);
        }

        /// <summary>Subsidio al empleo mensual: monto del primer renglón cuyo tope cubre la base.</summary>
        public static decimal CalcularSubsidioMensual(decimal baseMensual, IEnumerable<TramoSubsidio> tabla)
        {
            if (tabla == null || !tabla.Any())
                throw new ExcepcionNegocio("No hay tabla de subsidio al empleo para el ejercicio.");
            if (baseMensual <= 0m) return 0m;
            return Dec(BuscarTramoSubsidio(baseMensual, tabla).MontoSubsidio, 4);
        }

        private static TramoSubsidio BuscarTramoSubsidio(decimal baseMensual, IEnumerable<TramoSubsidio> tabla)
        {
            if (tabla == null)
                throw new ExcepcionNegocio("No hay tabla de subsidio al empleo para el ejercicio.");
            TramoSubsidio tramo = tabla.OrderBy(t => t.HastaIngreso).FirstOrDefault(t => baseMensual <= t.HastaIngreso);
            if (tramo == null)
                throw new ExcepcionNegocio("La tabla de subsidio al empleo no cubre la base " + baseMensual.ToString("N2") + ".");
            return tramo;
        }

        /// <summary>Cuota obrera IMSS (enfermedad y maternidad, invalidez y vida, cesantía y vejez) sobre el SBC de los días trabajados.</summary>
        public static decimal CalcularCuotaObrera(decimal sbc, decimal umaDiaria, decimal diasTrabajados, IEnumerable<CuotaIMSSObrera> cuotas)
        {
            if (cuotas == null) throw new ExcepcionNegocio("No hay cuotas obreras IMSS para el ejercicio.");
            decimal baseSBC = sbc * diasTrabajados;
            decimal excedente = sbc > 3m * umaDiaria ? (sbc - 3m * umaDiaria) * diasTrabajados : 0m;

            decimal total = 0m;
            foreach (CuotaIMSSObrera c in cuotas.Where(x => x != null && x.PorcentajeObrero > 0m &&
                         ClavesCuotaObrera.Any(clave => Igual(clave, x.ClaveConcepto))))
            {
                decimal baseCuota;
                if (Igual(c.BaseCalculo, "SBC")) baseCuota = baseSBC;
                else if (Igual(c.BaseCalculo, "SBC_EXCEDENTE_3UMA")) baseCuota = excedente;
                else if (Igual(c.BaseCalculo, "UMA_DIARIA_POR_TRAB")) baseCuota = umaDiaria * diasTrabajados;
                else throw new ExcepcionNegocio("La cuota IMSS '" + c.ClaveConcepto + "' tiene una base de cálculo desconocida.");
                total += c.PorcentajeObrero * baseCuota;
            }
            return Dec(total, 4);
        }

        #endregion

        #region Armado del recibo

        private static (decimal Gravado, decimal Exento) Partes(MotorFormulas.Sesion sesion, RenglonRecibo r)
        {
            decimal importe = sesion.Valor(r.FormulaImporte);
            decimal exento = r.FormulaExento == null ? 0m : sesion.Valor(r.FormulaExento);
            if (importe < 0m || exento < 0m || exento > importe || (r.TipoConcepto == "D" && exento != 0m))
                throw new ExcepcionNegocio("El renglón '" + r.Descripcion +
                    "' tiene importes inválidos: revise sus fórmulas de importe y exención.");
            return (Dec(importe - exento, 2), Dec(exento, 2));
        }

        // Un renglón solo aparece cuando su importe, ya redondeado a centavos, es mayor a cero
        private static void AgregarConcepto(List<PreReciboConceptoDTO> destino, string tipo, string clave, string descripcion,
                                            decimal? cantidad, decimal gravado, decimal exento, string[] codigosOrigen, Func<string> desglose)
        {
            decimal g = Dec(gravado, 2);
            decimal e = Dec(exento, 2);
            if (g + e <= 0m)
            {
                return;
            }

            destino.Add(new PreReciboConceptoDTO
            {
                TipoConcepto = tipo,
                CodigosOrigen = codigosOrigen,
                Clave = clave,
                Descripcion = descripcion,
                Cantidad = cantidad.HasValue ? Dec(cantidad.Value, 4) : (decimal?)null,
                ImporteGravado = g,
                ImporteExento = e,
                Desglose = desglose()
            });
        }

        private static decimal Dec(decimal valor, int decimales)
        {
            return Math.Round(valor, decimales, MidpointRounding.AwayFromZero);
        }

        private static bool Igual(string a, string b)
        {
            return string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
        }

        #endregion

        #region Catálogo de fórmulas, renglones y parámetros

        /// <summary>Fórmulas ya interpretadas, renglones validados y parámetros indexados; se prepara una vez por juego de parámetros.</summary>
        private sealed class Catalogo
        {
            private readonly Dictionary<string, List<ParametroCalculo>> _parametros =
                new Dictionary<string, List<ParametroCalculo>>(StringComparer.OrdinalIgnoreCase);

            public MotorFormulas Motor { get; private set; }
            public List<RenglonRecibo> Renglones { get; private set; }
            public List<RenglonRecibo> Percepciones { get; private set; }
            public Dictionary<RenglonRecibo, string[]> CodigosOrigen { get; private set; }

            public Catalogo(ParametrosCalculoNomina par)
            {
                if (par.Formulas == null || par.Formulas.Count == 0 || par.Renglones == null || par.Renglones.Count == 0)
                {
                    throw new ExcepcionNegocio("No están cargadas las fórmulas del recibo (CatFormulaCalculo tipo RECIBO y CatReciboRenglon). " +
                                               "Ejecute el script NomiMex_Instalacion.sql en una base nueva.");
                }

                Motor = new MotorFormulas(par.Formulas);
                string reservada = Motor.Nombres.FirstOrDefault(n => DatosDisponibles.Contains(n, StringComparer.OrdinalIgnoreCase));
                if (reservada != null)
                {
                    throw new ExcepcionNegocio("La fórmula '" + reservada + "' usa el nombre de un dato que el sistema ya proporciona. Cámbiele el nombre.");
                }
                foreach (string requerida in new[] { FormulaDiasPagados, FormulaDiasSeptimo })
                {
                    if (!Motor.Existe(requerida))
                    {
                        throw new ExcepcionNegocio("Falta la fórmula activa '" + requerida + "', que el recibo necesita.");
                    }
                }

                Renglones = par.Renglones.OrderBy(r => r.Orden).ToList();
                CodigosOrigen = new Dictionary<RenglonRecibo, string[]>();
                foreach (RenglonRecibo r in Renglones)
                {
                    if (r.TipoConcepto != "P" && r.TipoConcepto != "D" && r.TipoConcepto != "O")
                    {
                        throw new ExcepcionNegocio("El renglón '" + r.Descripcion + "' del recibo debe ser una percepción, una deducción u otro pago.");
                    }
                    r.FormulaImporte = Limpiar(r.FormulaImporte);
                    r.FormulaExento = Limpiar(r.FormulaExento);
                    r.VariableCantidad = Limpiar(r.VariableCantidad);
                    ExigirDefinida(r, r.FormulaImporte, true);
                    ExigirDefinida(r, r.FormulaExento, false);
                    ExigirDefinida(r, r.VariableCantidad, false);
                    CodigosOrigen[r] = (r.CodigosOrigen ?? string.Empty)
                        .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(c => c.Trim()).Where(c => c.Length > 0).ToArray();
                }
                Percepciones = Renglones.Where(r => r.TipoConcepto == "P").ToList();

                foreach (ParametroCalculo p in par.Parametros ?? new List<ParametroCalculo>())
                {
                    if (p == null || string.IsNullOrWhiteSpace(p.Nombre))
                        throw new ExcepcionNegocio("Hay un parámetro de cálculo sin nombre. Revise RelParametroCalculo.");
                    List<ParametroCalculo> lista;
                    if (!_parametros.TryGetValue(p.Nombre.Trim(), out lista)) _parametros[p.Nombre.Trim()] = lista = new List<ParametroCalculo>();
                    if (lista.Any(x => x.EmpresaId == p.EmpresaId && x.PeriodoId == p.PeriodoId && x.EmpleadoId == p.EmpleadoId))
                        throw new ExcepcionNegocio("El parámetro '" + p.Nombre.Trim() +
                            "' está repetido para la misma empresa, periodo y trabajador. Corrija la configuración antes de calcular.");
                    lista.Add(p);
                }
            }

            /// <summary>Parámetro aplicable al trabajador en el periodo; gana el más específico, como en dbo.fn_ResolverParametro.</summary>
            public decimal? Parametro(string nombre, int empresaId, int? periodoId, int empleadoId)
            {
                return Resolver(nombre, empresaId, periodoId, empleadoId, false);
            }

            /// <summary>Igual que <see cref="Parametro"/>, pero ignora la fila global y solo considera las de empleado, periodo o empresa.</summary>
            public decimal? ParametroEspecifico(string nombre, int empresaId, int? periodoId, int empleadoId)
            {
                return Resolver(nombre, empresaId, periodoId, empleadoId, true);
            }

            private decimal? Resolver(string nombre, int empresaId, int? periodoId, int empleadoId, bool soloEspecificos)
            {
                List<ParametroCalculo> lista;
                if (!_parametros.TryGetValue(nombre, out lista))
                {
                    return null;
                }
                ParametroCalculo elegido = lista
                    .Where(p => (!p.EmpleadoId.HasValue || p.EmpleadoId == empleadoId)
                             && (!p.PeriodoId.HasValue || p.PeriodoId == periodoId)
                             && (!p.EmpresaId.HasValue || p.EmpresaId == empresaId)
                             && (!soloEspecificos || p.EmpleadoId.HasValue || p.PeriodoId.HasValue || p.EmpresaId.HasValue))
                    .OrderBy(p => p.EmpleadoId.HasValue ? 0 : 1)
                    .ThenBy(p => p.PeriodoId.HasValue ? 0 : 1)
                    .ThenBy(p => p.EmpresaId.HasValue ? 0 : 1)
                    .FirstOrDefault();
                return elegido == null ? (decimal?)null : elegido.Valor;
            }

            private static string Limpiar(string nombre)
            {
                return string.IsNullOrWhiteSpace(nombre) ? null : nombre.Trim().TrimStart('@');
            }

            private void ExigirDefinida(RenglonRecibo r, string nombre, bool obligatoria)
            {
                if (nombre == null)
                {
                    if (obligatoria) throw new ExcepcionNegocio("El renglón '" + r.Descripcion + "' del recibo no indica la fórmula de su importe.");
                    return;
                }
                if (!Motor.Existe(nombre) && !DatosDisponibles.Contains(nombre, StringComparer.OrdinalIgnoreCase))
                {
                    throw new ExcepcionNegocio("El renglón '" + r.Descripcion + "' del recibo usa '" + nombre +
                                               "', que no es una fórmula activa ni un dato del cálculo.");
                }
            }
        }

        #endregion
    }
}
