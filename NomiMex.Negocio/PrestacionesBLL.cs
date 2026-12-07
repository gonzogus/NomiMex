using NomiMex.Datos;
using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Procesos;
using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NomiMex.Negocio
{
    public partial class PrestacionesBLL : BllBase
    {
        private readonly PrestacionesDAL _dal = new PrestacionesDAL();
        private readonly EmpleadoDAL _empleadoDal = new EmpleadoDAL();
        private readonly PeriodoDAL _periodoDal = new PeriodoDAL();
        private readonly PreNominaDAL _preNominaDal = new PreNominaDAL();
        private readonly ConceptoIncidenciaDAL _conceptoDal = new ConceptoIncidenciaDAL();

        public const string ClavePeriodoExtraordinario = "Extraordinario";

        #region Listas de las pantallas

        public List<ItemCatalogo> ObtenerEmpleadosActivos(int empresaId)
        {
            SesionActual.ExigirEmpresa(empresaId);
            return Ejecutar(() => _dal.ListarEmpleadosActivosPorEmpresa(empresaId));
        }

        /// <summary>
        /// Periodos abiertos de la empresa a los que se puede enviar un concepto: primero los extraordinarios (su clave es
        /// <see cref="ClavePeriodoExtraordinario"/>) y después los ordinarios.
        /// </summary>
        public List<ItemCatalogo> ObtenerPeriodosAbiertos(int empresaId)
        {
            SesionActual.ExigirEmpresa(empresaId);
            return Ejecutar(() => _dal.ListarPeriodosDestino(empresaId, ClavePeriodoExtraordinario));
        }

        public (DateTime FechaIngreso, decimal SalarioDiario, string Puesto) ObtenerDatosLaboralesEmpleado(int empleadoId)
        {
            ObtenerEmpleadoDeEmpresa(empleadoId);
            return Ejecutar(() => _dal.ObtenerDatosLaboralesEmpleado(empleadoId));
        }

        /// <summary>Empresa del trabajador, siempre que corresponda a la empresa seleccionada.</summary>
        public int ObtenerEmpresaDeEmpleado(int empleadoId)
        {
            return ObtenerEmpleadoDeEmpresa(empleadoId).Empleado.EmpresaId;
        }

        private EmpleadoExpediente ObtenerEmpleadoDeEmpresa(int empleadoId)
        {
            SesionActual.ExigirEmpresaSeleccionada();
            Validador.SeleccionRequerida(empleadoId, "Empleado");
            EmpleadoExpediente exp = Ejecutar(() => _empleadoDal.ObtenerExpediente(empleadoId));
            if (exp == null || exp.Empleado == null)
                throw new ExcepcionNegocio("El empleado no existe.");
            SesionActual.ExigirEmpresa(exp.Empleado.EmpresaId);
            return exp;
        }

        #endregion

        #region Vacaciones

        public List<VacacionesSaldoItem> ListarSaldosVacaciones(int empleadoId)
        {
            ObtenerEmpleadoDeEmpresa(empleadoId);
            return Ejecutar(() => _dal.ListarSaldosVacaciones(empleadoId));
        }

        /// <summary>Primas vacacionales del trabajador ya enviadas a nómina, de la más reciente a la más antigua.</summary>
        public List<VacacionesEnviadasItem> ListarVacacionesEnviadas(int empleadoId)
        {
            ObtenerEmpleadoDeEmpresa(empleadoId);
            return Ejecutar(() => _dal.ListarVacacionesEnviadas(empleadoId));
        }

        public List<VacacionesPeriodoItem> ListarPeriodosVacaciones(int empleadoId, DateTime inicio, DateTime fin)
        {
            if (empleadoId <= 0 || fin.Date < inicio.Date)
                throw new ExcepcionNegocio("Seleccione un trabajador y un rango de fechas válido.");
            ObtenerEmpleadoDeEmpresa(empleadoId);
            return Ejecutar(() => _dal.ListarPeriodosVacaciones(empleadoId, inicio, fin));
        }

        /// <summary>
        /// Calcula la prima vacacional de los días a disfrutar con las fórmulas del catálogo (CatFormulaCalculo): prima, parte
        /// exenta y gravada, sueldo de referencia de esos días y el ISR y el neto si la prima se paga sola, en un periodo
        /// extraordinario. Si se indica el periodo destino se usan su UMA, su tarifa y sus parámetros, para que coincida con
        /// el recibo; sin él, los vigentes al inicio de las vacaciones.
        /// </summary>
        public ResultadoCalculoVacaciones CalcularVacaciones(int empleadoId, decimal dias, DateTime fechaInicio, int? periodoId)
        {
            if (dias <= 0m)
            {
                throw new ExcepcionNegocio("Indique los días de vacaciones a disfrutar.");
            }
            EmpleadoExpediente exp = ObtenerEmpleadoDeEmpresa(empleadoId);
            if (exp.IMSS == null)
            {
                throw new ExcepcionNegocio("El empleado no tiene capturados sus datos IMSS (salario diario).");
            }

            var datosBase = new BaseCalculo();
            CargarBase(datosBase, exp.Empleado.EmpresaId, fechaInicio.Year, fechaInicio.Date, periodoId);
            return CalcularVacaciones(datosBase, exp, dias);
        }

        private ResultadoCalculoVacaciones CalcularVacaciones(BaseCalculo datosBase, EmpleadoExpediente exp, decimal dias)
        {
            int empleadoId = exp.Empleado.EmpleadoId;
            int? periodoId = datosBase.PeriodoId;
            // Datos del trabajador para las fórmulas. El módulo estima el pago de la prima sola, en un periodo extraordinario
            var datos = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
            {
                { "SD", exp.IMSS.SalarioDiario },
                { "SDI", exp.IMSS.SalarioDiarioIntegrado },
                { "SBC", exp.IMSS.SBC },
                { "UMA", datosBase.Parametros.UMADiaria },
                { "SMG", datosBase.Parametros.SalarioMinimoGeneral },
                { "DIAS_PRIMA_VACACIONAL", Centavos(dias) },
                { "ES_ESPECIAL", 1m },
                { "RETIENE_ISR", RetieneIsr(datosBase, empleadoId) ? 1m : 0m }
            };

            MotorFormulas.Sesion formulas = null;
            formulas = CalculadoraPreRecibo.CrearSesion(datosBase.Parametros, delegate (string nombre)
            {
                decimal valor;
                if (datos.TryGetValue(nombre, out valor)) return valor;
                // Aquí la base del ISR es solo la prima vacacional gravada
                if (string.Equals(nombre, "PERCEPCIONES_GRAVADAS", StringComparison.OrdinalIgnoreCase)) return formulas.Valor("PRIMA_VACACIONAL_GRAVADO");
                return (decimal?)null;
            }, datosBase.EmpresaId, periodoId, empleadoId);

            // Mismo redondeo a centavos que el renglón del recibo: exento y gravado por separado
            decimal exenta = Centavos(formulas.Valor("PRIMA_VACACIONAL_EXENTO"));
            decimal gravada = Centavos(formulas.Valor("PRIMA_VACACIONAL_GRAVADO"));
            return new ResultadoCalculoVacaciones
            {
                EmpleadoId = empleadoId,
                DiasSolicitados = Centavos(dias),
                SalarioDiario = exp.IMSS.SalarioDiario,
                PorcentajePrima = formulas.Valor("PORCENTAJE_PRIMA_VACACIONAL"),
                ImporteVacaciones = Centavos(formulas.Valor("VACACIONES_SUELDO")),
                PrimaVacacionalTotal = exenta + gravada,
                PrimaVacacionalExenta = exenta,
                PrimaVacacionalGravada = gravada,
                TopeExentoUMA = formulas.Valor("TOPE_UMA_PRIMA_VACACIONAL"),
                IsrEstimado = Centavos(formulas.Valor("ISR")),
                NetoEstimado = Centavos(formulas.Valor("PRIMA_VACACIONAL_NETO"))
            };
        }

        /// <summary>
        /// Registra el goce de vacaciones: descuenta los días del saldo del trabajador y envía su prima vacacional (calculada
        /// con las fórmulas) al periodo de nómina. El periodo debe estar abierto; si es extraordinario el trabajador queda
        /// asignado a él, y si es ordinario el trabajador debe pertenecer a su periodicidad. Devuelve la prima enviada.
        /// </summary>
        public ResultadoCalculoVacaciones RegistrarGoceVacaciones(int empleadoId, int periodoId, decimal diasSolicitados,
                                                                  DateTime fechaInicio, DateTime fechaFin, string observaciones,
                                                                  IList<VacacionesPeriodoItem> distribucion)
        {
            ControlAcceso.Exigir(ModuloSistema.Nomina, AccionSistema.Escribir);
            if (periodoId <= 0)
                throw new ExcepcionNegocio("Seleccione el periodo de nómina donde se pagará la prima vacacional.");
            if (diasSolicitados <= 0m)
                throw new ExcepcionNegocio("Indique los días de vacaciones a disfrutar.");
            if (fechaFin.Date < fechaInicio.Date)
                throw new ExcepcionNegocio("La fecha final de vacaciones no puede ser menor que la fecha inicial.");
            ValidarDistribucionVacaciones(empleadoId, diasSolicitados, fechaInicio, fechaFin, distribucion);

            decimal totalDisponible = ListarSaldosVacaciones(empleadoId).Sum(s => s.DiasDisponibles);
            if (diasSolicitados > totalDisponible)
                throw new ExcepcionNegocio($"El empleado solo cuenta con {totalDisponible:0.##} días de vacaciones disponibles.");

            ExigirDestino(periodoId, empleadoId, "su prima vacacional");
            ResultadoCalculoVacaciones calculo = CalcularVacaciones(empleadoId, diasSolicitados, fechaInicio, periodoId);
            if (calculo.PrimaVacacionalTotal <= 0m)
                throw new ExcepcionNegocio("La prima vacacional calculada es cero. Revise el salario diario del trabajador y la fórmula PRIMA_VACACIONAL.");

            // Primero se cargan los conceptos fijos del periodo, igual que al capturar cualquier otro concepto
            new ConceptoIncidenciaBLL().Inicializar(periodoId);
            Ejecutar(() => _dal.RegistrarGoceVacaciones(empleadoId, periodoId, calculo.DiasSolicitados, calculo.PrimaVacacionalTotal,
                                                        fechaInicio, fechaFin, observaciones,
                                                        distribucion.OrderBy(d => d.PeriodoId).ToList()));
            return calculo;
        }

        public void DistribuirVacacionesRegistradas(int empleadoId, int incidenciaId, decimal dias, DateTime fechaInicio,
                                                     DateTime fechaFin, IList<VacacionesPeriodoItem> distribucion)
        {
            ControlAcceso.Exigir(ModuloSistema.Nomina, AccionSistema.Escribir);
            if (incidenciaId <= 0 || dias <= 0m || fechaFin.Date < fechaInicio.Date)
                throw new ExcepcionNegocio("Seleccione una incidencia y un rango de vacaciones válido.");
            ValidarDistribucionVacaciones(empleadoId, dias, fechaInicio, fechaFin, distribucion);
            Ejecutar(() => _dal.DistribuirVacacionesRegistradas(empleadoId, incidenciaId, fechaInicio, fechaFin, distribucion));
        }

        private void ValidarDistribucionVacaciones(int empleadoId, decimal diasSolicitados, DateTime fechaInicio,
                                                   DateTime fechaFin, IList<VacacionesPeriodoItem> distribucion)
        {
            if (distribucion == null || distribucion.Count == 0 ||
                distribucion.Any(d => d == null || d.PeriodoId <= 0 || d.Dias <= 0m || d.Dias != Centavos(d.Dias)) ||
                distribucion.Select(d => d.PeriodoId).Distinct().Count() != distribucion.Count ||
                distribucion.Sum(d => d.Dias) != Centavos(diasSolicitados))
                throw new ExcepcionNegocio("Distribuya todos los días solicitados entre periodos ordinarios, sin repetirlos.");

            var disponibles = ListarPeriodosVacaciones(empleadoId, fechaInicio, fechaFin).ToDictionary(d => d.PeriodoId);
            foreach (VacacionesPeriodoItem reparto in distribucion)
            {
                VacacionesPeriodoItem periodo;
                if (!disponibles.TryGetValue(reparto.PeriodoId, out periodo))
                    throw new ExcepcionNegocio("Un periodo de la distribución no corresponde al trabajador o las fechas.");
                DateTime inicio = periodo.FechaInicio > fechaInicio.Date ? periodo.FechaInicio : fechaInicio.Date;
                DateTime fin = periodo.FechaFin < fechaFin.Date ? periodo.FechaFin : fechaFin.Date;
                if (reparto.Dias > (fin - inicio).Days + 1)
                    throw new ExcepcionNegocio("Los días asignados a un periodo exceden los días del rango que coinciden con él.");
            }
        }

        #endregion

        #region Lo que comparten los cálculos

        // Fórmulas, tablas fiscales, parámetros y exclusiones con que se calcula para una empresa y, si lo hay, un periodo destino
        private class BaseCalculo
        {
            public int EmpresaId;
            public int? PeriodoId;
            public PeriodoResumen Periodo;
            public ParametrosCalculoNomina Parametros;
            public Dictionary<int, HashSet<string>> ExclusionesPeriodo;
        }

        // Con periodo destino se calcula con lo que usará su recibo (ejercicio, UMA y parámetros del periodo); sin él, con el
        // ejercicio del año indicado y la UMA vigente a la fecha
        private void CargarBase(BaseCalculo datosBase, int empresaId, int anio, DateTime fecha, int? periodoId)
        {
            SesionActual.ExigirEmpresa(empresaId);
            PeriodoResumen periodo = periodoId.HasValue ? Ejecutar(() => _periodoDal.ObtenerPorId(periodoId.Value)) : null;
            if (periodoId.HasValue && (periodo == null || periodo.EmpresaId != empresaId))
            {
                throw new ExcepcionNegocio("El periodo destino no existe o no pertenece a la empresa del trabajador.");
            }
            if (periodo != null) CalculadoraPreRecibo.ExigirPeriodoFiscal(periodo);
            int ejercicioId = periodo != null ? periodo.EjercicioId : Ejecutar(() => _periodoDal.ObtenerEjercicioIdPorAnio(anio));

            datosBase.EmpresaId = empresaId;
            datosBase.PeriodoId = periodoId;
            datosBase.Periodo = periodo;
            datosBase.Parametros = Ejecutar(() => _preNominaDal.ObtenerParametros(
                empresaId, ejercicioId, periodo != null ? periodo.FechaFin : fecha.Date,
                periodo != null ? periodo.FechaPago : fecha.Date, periodoId));
            datosBase.ExclusionesPeriodo = periodoId.HasValue ? Ejecutar(() => _conceptoDal.ListarExclusionesBasePeriodo(periodoId.Value)) : null;
        }

        // Check "Retiene ISR" de la ficha del trabajador o, con periodo destino, también si se le quitó el ISR en ese periodo
        private bool RetieneIsr(BaseCalculo datosBase, int empleadoId)
        {
            if (datosBase.ExclusionesPeriodo != null)
            {
                HashSet<string> excluidos;
                return !datosBase.ExclusionesPeriodo.TryGetValue(empleadoId, out excluidos) || !excluidos.Contains("D|002");
            }
            return Ejecutar(() => _conceptoDal.ObtenerExclusionesBase(empleadoId)).RetieneISR;
        }

        // El periodo destino debe estar abierto y, si es ordinario, el trabajador debe pertenecer a su periodicidad
        private void ExigirDestino(int periodoId, int empleadoId, string queSeEnvia)
        {
            SesionActual.ExigirEmpresaSeleccionada();
            PeriodoResumen periodo = Ejecutar(() => _periodoDal.ObtenerPorId(periodoId));
            if (periodo == null)
                throw new ExcepcionNegocio("El periodo destino no existe.");
            SesionActual.ExigirEmpresa(periodo.EmpresaId);
            ObtenerEmpleadoDeEmpresa(empleadoId);
            if (!periodo.EstaAbierto)
                throw new ExcepcionNegocio("El periodo destino tiene estatus " + periodo.Estatus + " y ya no admite conceptos.");
            if (!periodo.EsEspecial && !Ejecutar(() => _empleadoDal.EsElegibleEnPeriodo(periodoId, empleadoId)))
                throw new ExcepcionNegocio("El trabajador no pertenece al periodo " + periodo.TipoPeriodo + " #" + periodo.NumeroPeriodo +
                                           " (no tiene contrato vigente de esa periodicidad). Envíe " + queSeEnvia + " a un periodo de su " +
                                           "periodicidad o a un periodo extraordinario.");
        }

        private static decimal Centavos(decimal valor)
        {
            return Math.Round(valor, 2, MidpointRounding.AwayFromZero);
        }

        #endregion
        #region Aguinaldo

        /// <summary>Aguinaldo de un trabajador; ver <see cref="CalcularAguinaldos"/>.</summary>
        public ResultadoCalculoAguinaldo CalcularAguinaldo(int empleadoId, int ejercicio, DateTime fechaCorte, bool descontarFaltas, int? periodoId = null)
        {
            EmpleadoExpediente exp = ObtenerEmpleadoDeEmpresa(empleadoId);
            return CalcularAguinaldo(PrepararAguinaldo(exp.Empleado.EmpresaId, ejercicio, fechaCorte, periodoId), exp, descontarFaltas);
        }

        /// <summary>
        /// Calcula el aguinaldo de varios trabajadores con las fórmulas del catálogo (CatFormulaCalculo): días que
        /// corresponden, importe, parte exenta y gravada, y el ISR y el neto si se paga solo, en un periodo extraordinario.
        /// Si se indica el periodo destino se usan su UMA, su tarifa y sus parámetros, para que coincida con el recibo;
        /// la política empresarial debe estar vigente al cierre de ese periodo o, sin destino, a la fecha de corte.
        /// Los trabajadores que no se pueden calcular quedan en <paramref name="omitidos"/> con el motivo.
        /// </summary>
        public List<ResultadoCalculoAguinaldo> CalcularAguinaldos(int empresaId, IEnumerable<int> empleadoIds, int ejercicio, DateTime fechaCorte,
                                                                  bool descontarFaltas, int? periodoId, IDictionary<int, string> omitidos)
        {
            BaseAguinaldo datosBase = PrepararAguinaldo(empresaId, ejercicio, fechaCorte, periodoId);
            var resultados = new List<ResultadoCalculoAguinaldo>();
            foreach (int empleadoId in empleadoIds)
            {
                try
                {
                    EmpleadoExpediente exp = Ejecutar(() => _empleadoDal.ObtenerExpediente(empleadoId));
                    resultados.Add(CalcularAguinaldo(datosBase, exp, descontarFaltas));
                }
                catch (ExcepcionNegocio ex) when (!ex.EsErrorTecnico && omitidos != null)
                {
                    omitidos[empleadoId] = ex.Message;
                }
            }
            return resultados;
        }

        // Lo que comparten todos los trabajadores de un mismo cálculo de aguinaldo, además de la base común
        private sealed class BaseAguinaldo : BaseCalculo
        {
            public int Ejercicio;
            public DateTime FechaCorte;
        }

        private BaseAguinaldo PrepararAguinaldo(int empresaId, int ejercicio, DateTime fechaCorte, int? periodoId)
        {
            DateTime finAnio = new DateTime(ejercicio, 12, 31);
            var datosBase = new BaseAguinaldo
            {
                Ejercicio = ejercicio,
                FechaCorte = fechaCorte.Date > finAnio ? finAnio : fechaCorte.Date
            };
            CargarBase(datosBase, empresaId, ejercicio, datosBase.FechaCorte, periodoId);
            ExigirBaseAguinaldo(ejercicio, datosBase.Periodo, datosBase.Parametros);
            return datosBase;
        }

        private static void ExigirBaseAguinaldo(int ejercicio, PeriodoResumen periodo, ParametrosCalculoNomina parametros)
        {
            if (periodo != null && periodo.Anio != ejercicio)
                throw new ExcepcionNegocio("El periodo destino no corresponde al ejercicio del aguinaldo.");
            if (!parametros.DiasAguinaldoPolitica.HasValue)
                throw new ExcepcionNegocio("No hay una política empresarial vigente para la fecha del periodo destino o del corte del aguinaldo.");
        }

        private ResultadoCalculoAguinaldo CalcularAguinaldo(BaseAguinaldo datosBase, EmpleadoExpediente exp, bool descontarFaltas)
        {
            if (exp == null || exp.Empleado == null)
            {
                throw new ExcepcionNegocio("El empleado no existe.");
            }
            if (exp.Empleado.EmpresaId != datosBase.EmpresaId)
            {
                throw new ExcepcionNegocio("El empleado no pertenece a la empresa seleccionada.");
            }
            if (exp.IMSS == null)
            {
                throw new ExcepcionNegocio("El empleado no tiene capturados sus datos IMSS (salario diario).");
            }

            int empleadoId = exp.Empleado.EmpleadoId;
            DateTime inicioAnio = new DateTime(datosBase.Ejercicio, 1, 1);
            DateTime fechaBase = exp.Empleado.FechaIngreso.Date > inicioAnio ? exp.Empleado.FechaIngreso.Date : inicioAnio;
            if (fechaBase > datosBase.FechaCorte)
            {
                throw new ExcepcionNegocio("La fecha de ingreso es posterior a la fecha de corte del aguinaldo.");
            }

            decimal faltas = descontarFaltas
                ? Ejecutar(() => _dal.ContarFaltasAguinaldo(empleadoId, fechaBase, datosBase.FechaCorte))
                : 0m;

            // Datos del trabajador para las fórmulas. El módulo estima el pago del aguinaldo solo, en un periodo extraordinario
            var datos = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
            {
                { "SD", exp.IMSS.SalarioDiario },
                { "SDI", exp.IMSS.SalarioDiarioIntegrado },
                { "SBC", exp.IMSS.SBC },
                { "UMA", datosBase.Parametros.UMADiaria },
                { "SMG", datosBase.Parametros.SalarioMinimoGeneral },
                { "DIAS_AGUINALDO_POLITICA", datosBase.Parametros.DiasAguinaldoPolitica.Value },
                { "DIAS_TRANSCURRIDOS_ANIO", (datosBase.FechaCorte - fechaBase).Days + 1 },
                { "FALTAS_ANIO", faltas },
                { "DIAS_ANIO", DateTime.IsLeapYear(datosBase.Ejercicio) ? 366 : 365 },
                { "ES_ESPECIAL", 1m },
                { "RETIENE_ISR", RetieneIsr(datosBase, empleadoId) ? 1m : 0m }
            };

            MotorFormulas.Sesion formulas = null;
            formulas = CalculadoraPreRecibo.CrearSesion(datosBase.Parametros, delegate (string nombre)
            {
                decimal valor;
                if (datos.TryGetValue(nombre, out valor)) return valor;
                // Aquí los días de aguinaldo son los proporcionales y la base del ISR es solo el aguinaldo gravado
                if (string.Equals(nombre, "DIAS_AGUINALDO", StringComparison.OrdinalIgnoreCase)) return formulas.Valor("AGUINALDO_DIAS_PROPORCIONALES");
                if (string.Equals(nombre, "PERCEPCIONES_GRAVADAS", StringComparison.OrdinalIgnoreCase)) return formulas.Valor("AGUINALDO_GRAVADO");
                return (decimal?)null;
            }, datosBase.EmpresaId, datosBase.PeriodoId, empleadoId);

            // Mismo redondeo a centavos que el renglón del recibo: exento y gravado por separado
            decimal exento = Centavos(formulas.Valor("AGUINALDO_EXENTO"));
            decimal gravado = Centavos(formulas.Valor("AGUINALDO_GRAVADO"));
            return new ResultadoCalculoAguinaldo
            {
                EmpleadoId = empleadoId,
                PeriodoId = datosBase.PeriodoId,
                Ejercicio = datosBase.Ejercicio,
                FechaIngreso = exp.Empleado.FechaIngreso,
                FechaCorte = datosBase.FechaCorte,
                DescontarFaltas = descontarFaltas,
                DiasTrabajadosAnio = formulas.Valor("AGUINALDO_DIAS_EFECTIVOS"),
                DiasFaltas = faltas,
                DiasAguinaldoLey = formulas.Valor("AGUINALDO_DIAS_LEY"),
                DiasProporcionales = formulas.Valor("AGUINALDO_DIAS_PROPORCIONALES"),
                SalarioDiario = exp.IMSS.SalarioDiario,
                AguinaldoBruto = exento + gravado,
                AguinaldoExento = exento,
                AguinaldoGravado = gravado,
                TopeExentoUMA = Centavos(formulas.Valor("AGUINALDO_TOPE_EXENTO")),
                IsrEstimado = Centavos(formulas.Valor("ISR")),
                NetoEstimado = Centavos(formulas.Valor("AGUINALDO_NETO"))
            };
        }


        /// <summary>
        /// Envía el aguinaldo calculado al periodo de nómina. El periodo debe estar abierto; si es extraordinario el
        /// trabajador queda asignado a él, y si es ordinario el trabajador debe pertenecer a su periodicidad. El resultado
        /// debe corresponder al mismo periodo y se verifica de nuevo antes de registrarlo.
        /// </summary>
        public void EnviarAguinaldoANomina(int empleadoId, int periodoId, ResultadoCalculoAguinaldo calculo)
        {
            ControlAcceso.Exigir(ModuloSistema.Nomina, AccionSistema.Escribir);
            if (periodoId <= 0)
                throw new ExcepcionNegocio("Seleccione el periodo de nómina (ordinario o extraordinario) donde se pagará el aguinaldo.");
            if (calculo == null || calculo.AguinaldoBruto <= 0m)
                throw new ExcepcionNegocio("Calcule primero un importe de aguinaldo válido.");
            if (calculo.EmpleadoId != empleadoId)
                throw new ExcepcionNegocio("El cálculo de aguinaldo corresponde a otro trabajador.");
            if (calculo.PeriodoId != periodoId)
                throw new ExcepcionNegocio("El aguinaldo se calculó para otro periodo o sin destino. Seleccione el periodo y vuelva a calcularlo.");

            ExigirDestino(periodoId, empleadoId, "su aguinaldo");
            ResultadoCalculoAguinaldo vigente = CalcularAguinaldo(
                empleadoId, calculo.Ejercicio, calculo.FechaCorte, calculo.DescontarFaltas, periodoId);
            ExigirAguinaldoVigente(calculo, vigente);

            // Primero se cargan los conceptos fijos del periodo, igual que al capturar cualquier otro concepto
            new ConceptoIncidenciaBLL().Inicializar(periodoId);
            string obs = $"Aguinaldo {calculo.Ejercicio} ({calculo.DiasProporcionales:0.##} días)";
            Ejecutar(() => _dal.RegistrarAguinaldoEnPeriodo(empleadoId, periodoId, calculo.Ejercicio,
                                                            calculo.DiasProporcionales, calculo.AguinaldoBruto, obs));
        }

        private static void ExigirAguinaldoVigente(ResultadoCalculoAguinaldo calculado, ResultadoCalculoAguinaldo vigente)
        {
            if (calculado.FechaIngreso != vigente.FechaIngreso ||
                calculado.DiasTrabajadosAnio != vigente.DiasTrabajadosAnio || calculado.DiasFaltas != vigente.DiasFaltas ||
                calculado.DiasAguinaldoLey != vigente.DiasAguinaldoLey || calculado.DiasProporcionales != vigente.DiasProporcionales ||
                calculado.SalarioDiario != vigente.SalarioDiario || calculado.AguinaldoBruto != vigente.AguinaldoBruto ||
                calculado.AguinaldoExento != vigente.AguinaldoExento || calculado.AguinaldoGravado != vigente.AguinaldoGravado ||
                calculado.TopeExentoUMA != vigente.TopeExentoUMA || calculado.IsrEstimado != vigente.IsrEstimado ||
                calculado.NetoEstimado != vigente.NetoEstimado)
                throw new ExcepcionNegocio("Los datos o reglas del aguinaldo cambiaron. Vuelva a calcularlo y confirme los importes antes de enviarlo.");
        }

        /// <summary>
        /// Envía varios aguinaldos al periodo. Los que no se pueden enviar quedan en <paramref name="rechazados"/> con el
        /// motivo y no detienen a los demás. Devuelve cuántos se enviaron.
        /// </summary>
        public int EnviarAguinaldosANomina(int periodoId, IEnumerable<ResultadoCalculoAguinaldo> calculos, IDictionary<int, string> rechazados)
        {
            int enviados = 0;
            foreach (ResultadoCalculoAguinaldo calculo in calculos)
            {
                try
                {
                    EnviarAguinaldoANomina(calculo.EmpleadoId, periodoId, calculo);
                    enviados++;
                }
                catch (ExcepcionNegocio ex) when (!ex.EsErrorTecnico && rechazados != null)
                {
                    rechazados[calculo.EmpleadoId] = ex.Message;
                }
            }
            return enviados;
        }

        #endregion
    }
}
