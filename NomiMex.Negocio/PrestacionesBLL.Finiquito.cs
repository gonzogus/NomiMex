using NomiMex.Datos;
using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Procesos;
using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NomiMex.Negocio
{
    public partial class PrestacionesBLL
    {
        private readonly FiniquitoDAL _finiquitoDal = new FiniquitoDAL();
        private readonly CreditoEmpleadoDAL _creditoDal = new CreditoEmpleadoDAL();

        #region Finiquitos y liquidaciones

        /// <summary>
        /// Calcula el finiquito o la liquidación con las fórmulas FINIQUITO_* del catálogo y la política empresarial vigente a la
        /// fecha de baja: sueldo pendiente, vacaciones (saldo y proporcionales) con su prima, aguinaldo proporcional no pagado,
        /// prima de antigüedad e indemnización según el tipo de baja, sus exenciones y el ISR (Art. 174 RLISR y Art. 95 LISR).
        /// </summary>
        public ResultadoCalculoFiniquito CalcularFiniquito(int empleadoId, DateTime fechaBaja, string tipoBaja,
                                                           decimal diasSueldoPendiente, bool indemniza20DiasPorAnio, bool descontarFaltas)
        {
            ValidarTipoBaja(tipoBaja, indemniza20DiasPorAnio);
            EmpleadoExpediente exp = ObtenerEmpleadoDeEmpresa(empleadoId);
            if (exp.IMSS == null)
                throw new ExcepcionNegocio("El empleado no tiene capturados sus datos IMSS (salario diario).");
            if (exp.Empleado.Estatus != EstatusEmpleado.Activo)
                throw new ExcepcionNegocio("El trabajador ya no está activo; su baja ya fue registrada.");

            DateTime baja = fechaBaja.Date;
            DateTime ingreso = exp.Empleado.FechaIngreso.Date;
            if (baja < ingreso)
                throw new ExcepcionNegocio("La fecha de baja no puede ser anterior a la fecha de ingreso.");
            if (baja > DateTime.Today)
                throw new ExcepcionNegocio("La fecha de baja no puede ser futura: el saldo de vacaciones se conoce hasta hoy.");
            if (diasSueldoPendiente < 0m || diasSueldoPendiente > (baja - ingreso).Days + 1)
                throw new ExcepcionNegocio("Los días de sueldo pendiente deben estar entre cero y los días trabajados.");
            DateTime? ultimoDiaPagado = Ejecutar(() => _finiquitoDal.ObtenerUltimoDiaPagado(exp.Empleado.EmpresaId, empleadoId));
            int diasSinPagar = FiniquitoDAL.DiasSinPagar(ingreso, baja, ultimoDiaPagado);
            if (diasSueldoPendiente > diasSinPagar)
                throw new ExcepcionNegocio("Los días de sueldo pendiente no pueden exceder los " + diasSinPagar +
                    " día(s) posteriores a la última nómina cerrada (" + (ultimoDiaPagado.HasValue ? ultimoDiaPagado.Value.ToString("dd/MM/yyyy") : "ninguna") + ").");

            var datosBase = new BaseCalculo();
            CargarBase(datosBase, exp.Empleado.EmpresaId, baja.Year, baja, null);
            ParametrosCalculoNomina par = datosBase.Parametros;
            CalculadoraPreRecibo.ExigirDatosFiscales(par, baja.Year, baja);
            ExigirPoliticaFiniquito(par, baja);

            int anios = AniosCumplidosA(ingreso, baja);
            DatosFiniquitoEmpleado acumulados = Ejecutar(() => _finiquitoDal.ObtenerDatos(empleadoId, baja, anios));
            DateTime inicioAguinaldo = InicioAguinaldo(ingreso, baja);
            acumulados.FaltasAnio = descontarFaltas ? Ejecutar(() => _dal.ContarFaltasAguinaldo(empleadoId, inicioAguinaldo, baja)) : 0m;
            acumulados.RetieneIsr = RetieneIsr(datosBase, empleadoId);

            ResultadoCalculoFiniquito r = CalcularFiniquito(par, datosBase.EmpresaId, exp, baja, tipoBaja,
                diasSueldoPendiente, indemniza20DiasPorAnio, descontarFaltas, acumulados);

            foreach (CreditoEmpleado c in Ejecutar(() => _creditoDal.Listar(datosBase.EmpresaId, empleadoId)))
            {
                if (c.Estatus != "ACTIVO") continue;
                if (c.Tipo == "INFONAVIT")
                    r.Advertencias.Add("El crédito INFONAVIT " + c.Numero + " se suspenderá con la baja; avise al INFONAVIT.");
                else if ((c.Saldo ?? 0m) > 0m)
                    r.Advertencias.Add("El " + (c.Tipo == "FONACOT" ? "crédito FONACOT " : "préstamo ") + c.Numero + " tiene saldo de " +
                                       c.Saldo.Value.ToString("C2") + "; el finiquito no lo descuenta.");
            }
            return r;
        }

        private static void ValidarTipoBaja(string tipoBaja, bool indemniza20DiasPorAnio)
        {
            if (!TipoBaja.Todos.Contains(tipoBaja))
                throw new ExcepcionNegocio("Seleccione el tipo de baja.");
            if (indemniza20DiasPorAnio && tipoBaja != TipoBaja.Injustificada && tipoBaja != TipoBaja.RescisionPatron)
                throw new ExcepcionNegocio("Los 20 días por año solo proceden en despido injustificado o rescisión imputable al patrón.");
        }

        private static void ExigirPoliticaFiniquito(ParametrosCalculoNomina par, DateTime baja)
        {
            if (!par.DiasAguinaldoPolitica.HasValue || !par.PorcentajePrimaVacacionalPolitica.HasValue ||
                !par.DiasPrimaAntiguedadPolitica.HasValue || !par.FactorTopePrimaAntiguedadPolitica.HasValue ||
                !par.DiasIndemnizacion3MesesPolitica.HasValue || !par.DiasIndemnizacion20DiasAnioPolitica.HasValue)
                throw new ExcepcionNegocio("No hay una política empresarial vigente al " + baja.ToString("dd/MM/yyyy") +
                                           ". Regístrela antes de calcular el finiquito.");
        }

        private static DateTime InicioAguinaldo(DateTime ingreso, DateTime baja)
        {
            var inicioAnio = new DateTime(baja.Year, 1, 1);
            return ingreso > inicioAnio ? ingreso : inicioAnio;
        }

        // Cálculo puro: con los parámetros, la política y los acumulados del trabajador evalúa las fórmulas del finiquito
        private static ResultadoCalculoFiniquito CalcularFiniquito(ParametrosCalculoNomina par, int empresaId, EmpleadoExpediente exp,
            DateTime baja, string tipoBaja, decimal diasSueldoPendiente, bool indemniza20DiasPorAnio, bool descontarFaltas,
            DatosFiniquitoEmpleado acumulados)
        {
            ExigirPoliticaFiniquito(par, baja);
            int empleadoId = exp.Empleado.EmpleadoId;
            DateTime ingreso = exp.Empleado.FechaIngreso.Date;
            bool rescision = tipoBaja == TipoBaja.RescisionPatron;
            DateTime aniversario = ingreso.AddYears(AniosCumplidosA(ingreso, baja));
            DateTime inicioAguinaldo = InicioAguinaldo(ingreso, baja);

            // Datos del trabajador y de la baja; los importes, días y exenciones salen de las fórmulas FINIQUITO_*
            var datos = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
            {
                { "SD", exp.IMSS.SalarioDiario },
                { "SDI", exp.IMSS.SalarioDiarioIntegrado },
                { "SBC", exp.IMSS.SBC },
                { "UMA", par.UMADiaria },
                { "SMG", par.SalarioMinimoGeneral },
                { "ES_ESPECIAL", 1m },
                { "RETIENE_ISR", acumulados.RetieneIsr ? 1m : 0m },
                { "DIAS_SERVICIO", (baja - ingreso).Days + 1 },
                { "ES_RETIRO_VOLUNTARIO", tipoBaja == TipoBaja.Voluntaria || tipoBaja == TipoBaja.Pension ? 1m : 0m },
                { "INDEMNIZA_3_MESES", tipoBaja == TipoBaja.Injustificada || rescision ? 1m : 0m },
                { "INDEMNIZA_20_DIAS", indemniza20DiasPorAnio || rescision ? 1m : 0m },
                { "DIAS_AGUINALDO_POLITICA", par.DiasAguinaldoPolitica.Value },
                { "PORCENTAJE_PRIMA_VACACIONAL", par.PorcentajePrimaVacacionalPolitica.Value },
                { "DIAS_PRIMA_ANTIGUEDAD_POLITICA", par.DiasPrimaAntiguedadPolitica.Value },
                { "FACTOR_TOPE_PRIMA_ANTIGUEDAD", par.FactorTopePrimaAntiguedadPolitica.Value },
                { "DIAS_INDEMNIZACION_3_MESES_POLITICA", par.DiasIndemnizacion3MesesPolitica.Value },
                { "DIAS_INDEMNIZACION_ANIO_POLITICA", par.DiasIndemnizacion20DiasAnioPolitica.Value },
                { "DIAS_TRANSCURRIDOS_ANIO", (baja - inicioAguinaldo).Days + 1 },
                { "FALTAS_ANIO", acumulados.FaltasAnio },
                { "DIAS_ANIO", DateTime.IsLeapYear(baja.Year) ? 366 : 365 },
                { "AGUINALDO_DIAS_PAGADOS_ANIO", acumulados.DiasAguinaldoPagadosAnio },
                { "DIAS_VACACIONES_PENDIENTES", acumulados.DiasVacacionesPendientes },
                { "DIAS_DESDE_ANIVERSARIO", (baja - aniversario).Days },
                { "DIAS_VACACIONES_ANIO_EN_CURSO", acumulados.DiasVacacionesAnioEnCurso },
                { "DIAS_SUELDO_PENDIENTE", Centavos(diasSueldoPendiente) }
            };

            // Las fórmulas generales de prima, aguinaldo, separación e ISR toman aquí sus días y bases de las del finiquito
            var redirigidos = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "DIAS_ANTIGUEDAD", "FINIQUITO_DIAS_PRIMA_ANTIGUEDAD" },
                { "DIAS_INDEMNIZACION", "FINIQUITO_DIAS_INDEMNIZACION" },
                { "DIAS_AGUINALDO", "FINIQUITO_DIAS_AGUINALDO" },
                { "DIAS_PRIMA_VACACIONAL", "FINIQUITO_DIAS_VACACIONES" },
                { "ANIOS_SERVICIO", "FINIQUITO_ANIOS_EXENCION" },
                { "PERCEPCIONES_GRAVADAS", "FINIQUITO_GRAVADO_ORDINARIO" }
            };
            MotorFormulas.Sesion formulas = null;
            formulas = CalculadoraPreRecibo.CrearSesion(par, delegate (string nombre)
            {
                decimal valor;
                if (datos.TryGetValue(nombre, out valor)) return valor;
                string formula;
                if (redirigidos.TryGetValue(nombre, out formula)) return formulas.Valor(formula);
                return (decimal?)null;
            }, empresaId, null, empleadoId);

            var r = new ResultadoCalculoFiniquito
            {
                EmpleadoId = empleadoId,
                FechaIngreso = ingreso,
                FechaBaja = baja,
                TipoBaja = tipoBaja,
                DiasSueldoPendiente = Centavos(diasSueldoPendiente),
                Indemniza20DiasPorAnio = indemniza20DiasPorAnio,
                DescontarFaltas = descontarFaltas,
                SalarioDiario = exp.IMSS.SalarioDiario,
                SDI = exp.IMSS.SalarioDiarioIntegrado,
                AniosServicio = formulas.Valor("FINIQUITO_ANIOS_SERVICIO")
            };
            decimal sd = exp.IMSS.SalarioDiario;
            AgregarRenglon(r, "Sueldo pendiente", diasSueldoPendiente, sd, 0m, formulas.Valor("FINIQUITO_SUELDO_PENDIENTE"));
            decimal diasVacaciones = formulas.Valor("FINIQUITO_DIAS_VACACIONES");
            AgregarRenglon(r, "Vacaciones pendientes y proporcionales", diasVacaciones, sd, 0m, formulas.Valor("VACACIONES_SUELDO"));
            AgregarRenglon(r, "Prima vacacional", diasVacaciones, sd,
                formulas.Valor("PRIMA_VACACIONAL_EXENTO"), formulas.Valor("PRIMA_VACACIONAL_GRAVADO"));
            AgregarRenglon(r, "Aguinaldo proporcional", formulas.Valor("FINIQUITO_DIAS_AGUINALDO"), sd,
                formulas.Valor("AGUINALDO_EXENTO"), formulas.Valor("AGUINALDO_GRAVADO"));
            AgregarRenglon(r, "Prima de antigüedad", formulas.Valor("FINIQUITO_DIAS_PRIMA_ANTIGUEDAD"), formulas.Valor("PRIMA_ANTIGUEDAD_SALARIO"),
                formulas.Valor("PRIMA_ANTIGUEDAD_EXENTO"), formulas.Valor("PRIMA_ANTIGUEDAD_GRAVADO"));
            AgregarRenglon(r, "Indemnización", formulas.Valor("FINIQUITO_DIAS_INDEMNIZACION"), exp.IMSS.SalarioDiarioIntegrado,
                formulas.Valor("INDEMNIZACION_EXENTO"), formulas.Valor("INDEMNIZACION_GRAVADO"));

            r.TotalExento = r.Detalle.Sum(d => d.ImporteExento);
            r.TotalGravado = r.Detalle.Sum(d => d.ImporteGravado);
            r.TotalBruto = r.TotalExento + r.TotalGravado;
            r.IsrOrdinario = Centavos(formulas.Valor("ISR"));
            r.IsrSeparacion = Centavos(formulas.Valor("FINIQUITO_ISR_SEPARACION"));
            r.IsrTotal = Centavos(formulas.Valor("FINIQUITO_ISR"));
            r.TotalNeto = r.TotalBruto - r.IsrTotal;
            if (r.TotalBruto <= 0m)
                r.Advertencias.Add("No resultan importes a pagar con los datos capturados.");
            if (r.TotalNeto < 0m)
                throw new ExcepcionNegocio("El ISR del finiquito excede los importes a pagar. Revise las fórmulas FINIQUITO_* del catálogo.");
            return r;
        }

        /// <summary>
        /// Registra la baja con su finiquito: recalcula con los mismos datos y exige los mismos importes que se mostraron, y
        /// en una transacción guarda la baja y el detalle, marca al trabajador en BAJA, cierra su contrato y su retención INFONAVIT.
        /// </summary>
        public int RegistrarFiniquito(ResultadoCalculoFiniquito calculo, string observaciones)
        {
            ControlAcceso.Exigir(ModuloSistema.Empleados, AccionSistema.Escribir);
            if (calculo == null)
                throw new ExcepcionNegocio("Calcule primero el finiquito.");
            observaciones = string.IsNullOrWhiteSpace(observaciones) ? null : observaciones.Trim();
            if (observaciones != null && observaciones.Length > 500)
                throw new ExcepcionNegocio("Las observaciones admiten hasta 500 caracteres.");

            ResultadoCalculoFiniquito vigente = CalcularFiniquito(calculo.EmpleadoId, calculo.FechaBaja, calculo.TipoBaja,
                calculo.DiasSueldoPendiente, calculo.Indemniza20DiasPorAnio, calculo.DescontarFaltas);
            ExigirFiniquitoVigente(calculo, vigente);
            int empresaId = SesionActual.ExigirEmpresaSeleccionada();
            int? usuario = SesionActual.HaySesion ? SesionActual.Usuario.UsuarioId : (int?)null;
            return Ejecutar(() => _finiquitoDal.Registrar(empresaId, vigente, observaciones, usuario));
        }

        public List<FiniquitoListado> ListarFiniquitos(int? empleadoId)
        {
            int empresaId = SesionActual.ExigirEmpresaSeleccionada();
            return Ejecutar(() => _finiquitoDal.Listar(empresaId, empleadoId));
        }

        public List<FiniquitoDetalleItem> ListarDetalleFiniquito(int finiquitoId)
        {
            int empresaId = SesionActual.ExigirEmpresaSeleccionada();
            return Ejecutar(() => _finiquitoDal.ListarDetalle(empresaId, finiquitoId));
        }

        /// <summary>Avanza el estatus del finiquito registrado: Calculado → Revisado → Pagado.</summary>
        public void CambiarEstatusFiniquito(int finiquitoId, string nuevoEstatus)
        {
            ControlAcceso.Exigir(ModuloSistema.Empleados, AccionSistema.Autorizar);
            if (nuevoEstatus != EstatusFiniquito.Revisado && nuevoEstatus != EstatusFiniquito.Pagado)
                throw new ExcepcionNegocio("El finiquito solo puede pasar a Revisado o a Pagado.");
            int empresaId = SesionActual.ExigirEmpresaSeleccionada();
            int? usuario = SesionActual.HaySesion ? SesionActual.Usuario.UsuarioId : (int?)null;
            Ejecutar(() => _finiquitoDal.CambiarEstatus(empresaId, finiquitoId, nuevoEstatus, usuario));
        }

        // Exento y gravado se redondean a centavos por separado, igual que en el recibo; el bruto es su suma
        private static void AgregarRenglon(ResultadoCalculoFiniquito r, string concepto, decimal dias, decimal salario, decimal exento, decimal gravado)
        {
            decimal ex = Centavos(exento), gr = Centavos(gravado);
            if (ex + gr <= 0m) return;
            r.Detalle.Add(new FiniquitoDetalleItem
            {
                Concepto = concepto,
                DiasBase = Math.Round(dias, 4, MidpointRounding.AwayFromZero),
                SalarioBase = Math.Round(salario, 4, MidpointRounding.AwayFromZero),
                ImporteExento = ex,
                ImporteGravado = gr,
                ImporteBruto = ex + gr
            });
        }

        private static void ExigirFiniquitoVigente(ResultadoCalculoFiniquito calculado, ResultadoCalculoFiniquito vigente)
        {
            bool igual = calculado.FechaIngreso == vigente.FechaIngreso && calculado.SalarioDiario == vigente.SalarioDiario &&
                         calculado.SDI == vigente.SDI && calculado.TotalBruto == vigente.TotalBruto &&
                         calculado.TotalExento == vigente.TotalExento && calculado.IsrTotal == vigente.IsrTotal &&
                         calculado.TotalNeto == vigente.TotalNeto && calculado.Detalle.Count == vigente.Detalle.Count &&
                         calculado.Detalle.Zip(vigente.Detalle, (a, b) => a.Concepto == b.Concepto && a.DiasBase == b.DiasBase &&
                             a.ImporteExento == b.ImporteExento && a.ImporteGravado == b.ImporteGravado).All(x => x);
            if (!igual)
                throw new ExcepcionNegocio("Los datos o reglas del finiquito cambiaron. Vuelva a calcularlo y confirme los importes antes de registrarlo.");
        }

        private static int AniosCumplidosA(DateTime ingreso, DateTime corte)
        {
            if (corte < ingreso) return 0;
            int anios = corte.Year - ingreso.Year;
            if (ingreso.AddYears(anios) > corte) anios--;
            return anios;
        }

        #endregion
    }
}
