using NomiMex.Datos;
using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace NomiMex.Negocio
{
    /// <summary>
    /// Prestaciones anuales de la empresa: reparto de la PTU y ajuste anual de ISR. Los importes salen de las fórmulas del
    /// catálogo (PTU_* y AJUSTE_ANUAL_*, ISR_ANUAL, ISR) con los parámetros de RelParametroCalculo; aquí solo se reúnen
    /// los datos de cada trabajador y se registran los resultados.
    /// </summary>
    public partial class PrestacionesBLL
    {
        private readonly PrestacionesAnualesDAL _anualesDal = new PrestacionesAnualesDAL();

        #region PTU

        /// <summary>Trabajadores con relación laboral en el ejercicio, con su base, reparto y envío a nómina.</summary>
        public List<FilaPtu> ListarPtu(int empresaId, int anio, int? periodoDestinoId = null)
        {
            ControlAcceso.Exigir(ModuloSistema.Nomina, AccionSistema.Consultar);
            SesionActual.ExigirEmpresa(empresaId);
            ValidarEjercicio(anio);
            List<FilaPtu> filas = Ejecutar(() => _anualesDal.ListarPtu(empresaId, anio));
            if (filas.Any(f => f.TieneReparto))
            {
                BaseCalculo pago = BaseDelPago(empresaId, periodoDestinoId);
                foreach (FilaPtu f in filas.Where(x => x.TieneReparto))
                    EstimarPagoPtu(pago, f, null);
            }
            return filas;
        }

        /// <summary>
        /// Calcula y guarda la base del reparto de cada trabajador con las fórmulas PTU_DIAS_COMPUTABLES, PTU_SALARIO_BASE,
        /// PTU_TOPE_INDIVIDUAL y PTU_ELEGIBLE. La base queda por validar y reemplaza el reparto anterior.
        /// </summary>
        public List<FilaPtu> PrepararBasePtu(int empresaId, int anio)
        {
            ControlAcceso.Exigir(ModuloSistema.Nomina, AccionSistema.Calcular);
            List<FilaPtu> filas = ListarPtu(empresaId, anio);
            if (filas.Count == 0)
                throw new ExcepcionNegocio("La empresa no tiene trabajadores con relación laboral en el ejercicio " + anio + ".");
            BaseCalculo datosBase = BaseDelEjercicio(empresaId, anio);
            foreach (FilaPtu f in filas)
            {
                CalcularBasePtu(datosBase, f, null, null);
                f.Validado = false;
                f.Justificacion = "Calculada: " + f.DiasRelacion + " días con relación laboral y " +
                                  f.Faltas.ToString("0.##", CultureInfo.CurrentCulture) + " faltas.";
            }
            Ejecutar(() => _anualesDal.GuardarBasePtu(empresaId, anio, filas));
            return ListarPtu(empresaId, anio);
        }

        /// <summary>
        /// Valida la base con los ajustes del usuario (días computables y si participa, con su justificación). El salario base
        /// y el tope se recalculan con las fórmulas usando los días capturados. Reemplaza el reparto anterior.
        /// </summary>
        public List<FilaPtu> GuardarBasePtu(int empresaId, int anio, IList<FilaPtu> filas)
        {
            ControlAcceso.Exigir(ModuloSistema.Nomina, AccionSistema.Escribir);
            SesionActual.ExigirEmpresa(empresaId);
            ValidarEjercicio(anio);
            if (filas == null || filas.Count == 0) throw new ExcepcionNegocio("Prepare primero la base del reparto.");
            Dictionary<int, FilaPtu> vigentes = Ejecutar(() => _anualesDal.ListarPtu(empresaId, anio)).ToDictionary(f => f.EmpleadoId);
            BaseCalculo datosBase = BaseDelEjercicio(empresaId, anio);
            foreach (FilaPtu f in filas)
            {
                FilaPtu vigente;
                if (!vigentes.TryGetValue(f.EmpleadoId, out vigente))
                    throw new ExcepcionNegocio("El trabajador " + f.NumeroEmpleado + " no tiene relación laboral en el ejercicio " + anio + ".");
                if (f.DiasComputables < 0 || f.DiasComputables > vigente.DiasRelacion)
                    throw new ExcepcionNegocio("Los días computables de " + f.NumeroEmpleado + " deben estar entre 0 y " + vigente.DiasRelacion +
                                               " (días con relación laboral en el ejercicio).");
                f.Justificacion = Validador.Requerido(f.Justificacion, "Justificación de " + f.NumeroEmpleado, 500);
                f.SalarioDiario = vigente.SalarioDiario;
                f.DiasRelacion = vigente.DiasRelacion;
                f.Faltas = vigente.Faltas;
                f.PromedioPtu3Anios = vigente.PromedioPtu3Anios;
                CalcularBasePtu(datosBase, f, f.DiasComputables, f.Elegible);
                f.Validado = true;
            }
            Ejecutar(() => _anualesDal.GuardarBasePtu(empresaId, anio, filas));
            return ListarPtu(empresaId, anio);
        }

        /// <summary>
        /// Reparte <paramref name="montoRepartir"/> entre los trabajadores elegibles con las fórmulas PTU_REPARTO_DIAS,
        /// PTU_REPARTO_SALARIO y PTU_MONTO (mitad por días, mitad por salarios, con tope individual) y guarda el resultado.
        /// El ISR y el neto se estiman con los parámetros del periodo destino o, sin él, con los de hoy.
        /// </summary>
        public List<FilaPtu> RepartirPtu(int empresaId, int anio, decimal montoRepartir, int? periodoDestinoId)
        {
            ControlAcceso.Exigir(ModuloSistema.Nomina, AccionSistema.Calcular);
            if (montoRepartir <= 0m || montoRepartir > 9999999999m)
                throw new ExcepcionNegocio("Capture el monto de PTU a repartir (10% de la renta gravable de la empresa).");
            List<FilaPtu> filas = ListarPtu(empresaId, anio);
            if (filas.Count == 0 || filas.Any(f => !f.TieneBase))
                throw new ExcepcionNegocio("Prepare la base del reparto antes de repartir.");
            if (filas.Any(f => !f.Validado))
                throw new ExcepcionNegocio("Revise y guarde la base del reparto (días y trabajadores que participan) antes de repartir.");
            List<FilaPtu> participan = filas.Where(f => f.Elegible && f.DiasComputables > 0).ToList();
            if (participan.Count == 0) throw new ExcepcionNegocio("Ningún trabajador participa en el reparto.");

            decimal sumaDias = participan.Sum(f => (decimal)f.DiasComputables);
            decimal sumaSalarios = participan.Sum(f => f.SalarioBaseReparto);
            BaseCalculo pago = BaseDelPago(empresaId, periodoDestinoId);
            foreach (FilaPtu f in filas)
            {
                f.MontoPorDias = f.MontoPorSalario = f.MontoTotal = f.MontoExento = f.MontoGravado = f.IsrEstimado = f.NetoEstimado = 0m;
                f.TieneReparto = participan.Contains(f);
                if (!f.TieneReparto) continue;
                EstimarPagoPtu(pago, f, new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
                {
                    { "PTU_MONTO_REPARTIR", montoRepartir },
                    { "PTU_SUMA_DIAS", sumaDias },
                    { "PTU_SUMA_SALARIOS", sumaSalarios }
                });
            }
            Ejecutar(() => _anualesDal.GuardarRepartoPtu(empresaId, anio, participan));
            return filas;
        }

        /// <summary>Envía la PTU calculada de los trabajadores al periodo abierto. Devuelve cuántos se enviaron.</summary>
        public int EnviarPtuANomina(int anio, int periodoId, IEnumerable<int> empleadoIds, IDictionary<int, string> rechazados)
        {
            ControlAcceso.Exigir(ModuloSistema.Nomina, AccionSistema.Escribir);
            ValidarEjercicio(anio);
            Validador.SeleccionRequerida(periodoId, "Periodo de nómina");
            return EnviarANomina(periodoId, empleadoIds, rechazados, "su PTU",
                empleadoId => Ejecutar(() => _anualesDal.RegistrarPtuEnPeriodo(empleadoId, periodoId, anio)));
        }

        public void RetirarPtu(int empresaId, int anio, int empleadoId)
        {
            ControlAcceso.Exigir(ModuloSistema.Nomina, AccionSistema.Escribir);
            SesionActual.ExigirEmpresa(empresaId);
            Ejecutar(() => _anualesDal.RetirarPtu(empresaId, empleadoId, anio));
        }

        private static void CalcularBasePtu(BaseCalculo datosBase, FilaPtu f, int? dias, bool? elegible)
        {
            var datos = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
            {
                { "SD", f.SalarioDiario },
                { "UMA", datosBase.Parametros.UMADiaria },
                { "SMG", datosBase.Parametros.SalarioMinimoGeneral },
                { "DIAS_RELACION_EJERCICIO", f.DiasRelacion },
                { "FALTAS_EJERCICIO", f.Faltas },
                { "PTU_PROMEDIO_3_ANIOS", f.PromedioPtu3Anios }
            };
            // Los días que el usuario valida sustituyen a los calculados en el salario base y el tope
            if (dias.HasValue) datos["PTU_DIAS_COMPUTABLES"] = dias.Value;
            MotorFormulas.Sesion formulas = CalculadoraPreRecibo.CrearSesion(datosBase.Parametros,
                n => datos.TryGetValue(n, out decimal v) ? v : (decimal?)null, datosBase.EmpresaId, null, f.EmpleadoId);
            f.DiasComputables = (int)Math.Round(formulas.Valor("PTU_DIAS_COMPUTABLES"), 0, MidpointRounding.AwayFromZero);
            f.SalarioBaseReparto = Centavos(formulas.Valor("PTU_SALARIO_BASE"));
            f.TopeIndividual = Centavos(formulas.Valor("PTU_TOPE_INDIVIDUAL"));
            f.Elegible = elegible ?? formulas.Valor("PTU_ELEGIBLE") == 1m;
            f.TieneBase = true;
        }

        // Con reparto (datos de la empresa) calcula el monto; sin él, estima el pago del monto ya repartido
        private void EstimarPagoPtu(BaseCalculo pago, FilaPtu f, Dictionary<string, decimal> reparto)
        {
            var datos = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
            {
                { "SD", f.SalarioDiario },
                { "UMA", pago.Parametros.UMADiaria },
                { "SMG", pago.Parametros.SalarioMinimoGeneral },
                { "PTU_DIAS", f.DiasComputables },
                { "PTU_SALARIO", f.SalarioBaseReparto },
                { "PTU_TOPE", f.TopeIndividual },
                { "PTU_ELEGIBLE_BASE", f.Elegible ? 1m : 0m },
                { "ES_ESPECIAL", 1m },
                { "RETIENE_ISR", RetieneIsr(pago, f.EmpleadoId) ? 1m : 0m }
            };
            if (reparto != null) foreach (var d in reparto) datos[d.Key] = d.Value;
            else datos["PTU_CAPTURADA"] = f.MontoTotal;

            MotorFormulas.Sesion formulas = null;
            formulas = CalculadoraPreRecibo.CrearSesion(pago.Parametros, delegate (string nombre)
            {
                decimal valor;
                if (datos.TryGetValue(nombre, out valor)) return valor;
                // Se estima el pago de la PTU sola: lo capturado es el monto del reparto y la base del ISR, su parte gravada
                if (string.Equals(nombre, "PTU_CAPTURADA", StringComparison.OrdinalIgnoreCase)) return Centavos(formulas.Valor("PTU_MONTO"));
                if (string.Equals(nombre, "PERCEPCIONES_GRAVADAS", StringComparison.OrdinalIgnoreCase)) return formulas.Valor("PTU_GRAVADO");
                return (decimal?)null;
            }, pago.EmpresaId, pago.PeriodoId, f.EmpleadoId);

            if (reparto != null)
            {
                f.MontoPorDias = Centavos(formulas.Valor("PTU_REPARTO_DIAS"));
                f.MontoPorSalario = Centavos(formulas.Valor("PTU_REPARTO_SALARIO"));
                f.MontoTotal = Centavos(formulas.Valor("PTU_MONTO"));
            }
            f.MontoExento = Centavos(formulas.Valor("PTU_EXENTO"));
            f.MontoGravado = Centavos(formulas.Valor("PTU_GRAVADO"));
            f.IsrEstimado = Centavos(formulas.Valor("ISR"));
            f.NetoEstimado = Centavos(formulas.Valor("PTU_NETO"));
        }

        #endregion

        #region Ajuste anual de ISR

        /// <summary>
        /// Ajuste anual de cada trabajador con acumulados en el ejercicio (Art. 97 LISR), calculado con las fórmulas
        /// AJUSTE_ANUAL_* e ISR_ANUAL sobre los acumulados de los periodos cerrados. Los ya aplicados en nómina muestran lo
        /// registrado. No guarda nada; ver <see cref="CalcularAjusteAnual"/>.
        /// </summary>
        public List<FilaAjusteAnual> ListarAjusteAnual(int empresaId, int anio)
        {
            ControlAcceso.Exigir(ModuloSistema.Nomina, AccionSistema.Consultar);
            SesionActual.ExigirEmpresa(empresaId);
            ValidarEjercicio(anio);
            List<FilaAjusteAnual> filas = Ejecutar(() => _anualesDal.ListarAjusteAnual(empresaId, anio));
            if (filas.Count == 0) return filas;

            List<TramoISR> tarifa = Ejecutar(() => _anualesDal.ObtenerTarifaAnual(anio));
            if (tarifa.Count == 0)
                throw new ExcepcionNegocio("No hay tarifa anual de ISR (CatTablaISRAnual) del ejercicio " + anio + ". Cargue los datos fiscales del año.");
            BaseCalculo datosBase = BaseDelEjercicio(empresaId, anio);
            foreach (FilaAjusteAnual f in filas.Where(x => !x.Aplicado))
            {
                bool guardado = f.Calculado;
                decimal isr = f.IsrAnual, aCargo = f.ACargo, aFavor = f.AFavor;
                CalcularAjuste(datosBase, tarifa, anio, f);
                // Lo guardado solo vale si coincide con los acumulados y reglas de hoy
                f.Calculado = guardado && f.Aplica && isr == f.IsrAnual && aCargo == f.ACargo && aFavor == f.AFavor;
            }
            return filas;
        }

        /// <summary>Calcula y guarda el ajuste anual de los trabajadores que aún no lo tienen aplicado en nómina.</summary>
        public List<FilaAjusteAnual> CalcularAjusteAnual(int empresaId, int anio)
        {
            ControlAcceso.Exigir(ModuloSistema.Nomina, AccionSistema.Calcular);
            List<FilaAjusteAnual> filas = ListarAjusteAnual(empresaId, anio);
            if (filas.Count == 0)
                throw new ExcepcionNegocio("No hay acumulados del ejercicio " + anio + ": el ajuste anual se calcula con los periodos cerrados del año.");
            Ejecutar(() => _anualesDal.GuardarAjusteAnual(empresaId, anio, filas.Where(f => !f.Aplicado)));
            foreach (FilaAjusteAnual f in filas.Where(x => !x.Aplicado)) f.Calculado = f.Aplica;
            return filas;
        }

        /// <summary>
        /// Aplica el ajuste en el periodo abierto: la diferencia a cargo se retiene (deducción 101) y el saldo a favor se
        /// compensa (otro pago 004). Devuelve cuántos se aplicaron.
        /// </summary>
        public int AplicarAjusteANomina(int anio, int periodoId, IEnumerable<int> empleadoIds, IDictionary<int, string> rechazados)
        {
            ControlAcceso.Exigir(ModuloSistema.Nomina, AccionSistema.Escribir);
            ValidarEjercicio(anio);
            Validador.SeleccionRequerida(periodoId, "Periodo de nómina");
            Dictionary<int, FilaAjusteAnual> vigentes = ListarAjusteAnual(SesionActual.ExigirEmpresaSeleccionada(), anio).ToDictionary(f => f.EmpleadoId);
            return EnviarANomina(periodoId, empleadoIds, rechazados, "su ajuste anual", delegate (int empleadoId)
            {
                FilaAjusteAnual f;
                if (!vigentes.TryGetValue(empleadoId, out f) || !f.Aplica)
                    throw new ExcepcionNegocio("Al trabajador no le corresponde ajuste anual del ejercicio " + anio + ".");
                if (!f.Calculado && !f.Aplicado)
                    throw new ExcepcionNegocio("Los acumulados o las reglas cambiaron desde que se guardó el ajuste. Vuelva a calcularlo.");
                return Ejecutar(() => _anualesDal.AplicarAjusteEnPeriodo(empleadoId, periodoId, anio));
            });
        }

        public void RetirarAjusteAnual(int empresaId, int anio, int empleadoId)
        {
            ControlAcceso.Exigir(ModuloSistema.Nomina, AccionSistema.Escribir);
            SesionActual.ExigirEmpresa(empresaId);
            Ejecutar(() => _anualesDal.RetirarAjuste(empresaId, empleadoId, anio));
        }

        private static void CalcularAjuste(BaseCalculo datosBase, List<TramoISR> tarifa, int anio, FilaAjusteAnual f)
        {
            var datos = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
            {
                { "BASE_GRAVADA_ANUAL", f.BaseGravadaAnual },
                { "ISR_RETENIDO_ANUAL", f.IsrRetenido },
                { "SUBSIDIO_ENTREGADO_ANUAL", f.SubsidioEntregado },
                { "INGRESOS_ANUALES", f.IngresosAnuales },
                { "INICIO_ANTES_EJERCICIO", f.FechaIngreso.Date <= new DateTime(anio, 1, 1) ? 1m : 0m },
                { "ACTIVO_DICIEMBRE", !f.FechaBaja.HasValue || f.FechaBaja.Value.Date >= new DateTime(anio, 12, 1) ? 1m : 0m }
            };
            MotorFormulas.Sesion formulas = CalculadoraPreRecibo.CrearSesion(datosBase.Parametros,
                n => datos.TryGetValue(n, out decimal v) ? v : (decimal?)null, datosBase.EmpresaId, null, f.EmpleadoId,
                (funcion, argumentos) => funcion == "TARIFA_ISR_ANUAL" && argumentos.Length == 1
                    ? CalculadoraPreRecibo.CalcularTarifa(argumentos[0], tarifa, "anual") : (decimal?)null);

            f.Aplica = formulas.Valor("AJUSTE_ANUAL_APLICA") == 1m;
            f.IsrAnual = Centavos(formulas.Valor("ISR_ANUAL"));
            f.ACargo = Centavos(formulas.Valor("AJUSTE_ANUAL_A_CARGO"));
            f.AFavor = Centavos(formulas.Valor("AJUSTE_ANUAL_A_FAVOR"));
            f.Motivo = f.Aplica ? null : MotivoSinAjuste(formulas, datos, anio);
        }

        // Explica cuál de las condiciones de AJUSTE_ANUAL_APLICA no se cumplió (los valores vienen del mismo cálculo)
        private static string MotivoSinAjuste(MotorFormulas.Sesion formulas, Dictionary<string, decimal> datos, int anio)
        {
            var motivos = new List<string>();
            if (datos["INICIO_ANTES_EJERCICIO"] == 0m) motivos.Add("ingresó después del 1 de enero de " + anio);
            if (datos["ACTIVO_DICIEMBRE"] == 0m) motivos.Add("dejó de laborar antes del 1 de diciembre");
            if (datos["INGRESOS_ANUALES"] > formulas.Valor("TOPE_INGRESOS_AJUSTE_ANUAL"))
                motivos.Add("sus ingresos rebasan " + formulas.Valor("TOPE_INGRESOS_AJUSTE_ANUAL").ToString("C0", CultureInfo.CurrentCulture) + ": debe declarar");
            if (formulas.Valor("AJUSTE_ANUAL_EXCLUIR") != 0m) motivos.Add("presentará su propia declaración");
            if (datos["BASE_GRAVADA_ANUAL"] <= 0m) motivos.Add("no tiene ingresos gravados");
            return motivos.Count == 0 ? "No cumple las condiciones de la fórmula AJUSTE_ANUAL_APLICA" : "No aplica: " + string.Join("; ", motivos) + ".";
        }

        #endregion

        #region Comunes

        private static void ValidarEjercicio(int anio)
        {
            if (anio < 2000 || anio > 2099) throw new ExcepcionNegocio("Seleccione un ejercicio válido.");
        }

        // Parámetros (UMA, política y RelParametroCalculo) al cierre del ejercicio
        private BaseCalculo BaseDelEjercicio(int empresaId, int anio)
        {
            var datosBase = new BaseCalculo();
            CargarBase(datosBase, empresaId, anio, new DateTime(anio, 12, 31), null);
            return datosBase;
        }

        // Parámetros con que se pagará: los del periodo destino o, sin él, los vigentes hoy
        private BaseCalculo BaseDelPago(int empresaId, int? periodoDestinoId)
        {
            var datosBase = new BaseCalculo();
            CargarBase(datosBase, empresaId, DateTime.Today.Year, DateTime.Today, periodoDestinoId);
            return datosBase;
        }

        private int EnviarANomina(int periodoId, IEnumerable<int> empleadoIds, IDictionary<int, string> rechazados, string queSeEnvia,
                                  Func<int, decimal> registrar)
        {
            int enviados = 0;
            bool inicializado = false;
            foreach (int empleadoId in (empleadoIds ?? Enumerable.Empty<int>()).Distinct())
            {
                try
                {
                    ExigirDestino(periodoId, empleadoId, queSeEnvia);
                    if (!inicializado)
                    {
                        // Primero se cargan los conceptos fijos del periodo, igual que al capturar cualquier otro concepto
                        new ConceptoIncidenciaBLL().Inicializar(periodoId);
                        inicializado = true;
                    }
                    registrar(empleadoId);
                    enviados++;
                }
                catch (ExcepcionNegocio ex) when (!ex.EsErrorTecnico && rechazados != null)
                {
                    rechazados[empleadoId] = ex.Message;
                }
            }
            return enviados;
        }

        #endregion
    }
}
