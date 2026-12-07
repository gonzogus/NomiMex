using NomiMex.Datos;
using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Procesos;
using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;
using System.Data;

namespace NomiMex.Negocio
{
    /// <summary>
    /// Reglas del calendario de periodos (ProcPeriodoNomina): configuración por empresa y periodicidad, generación anual
    /// y detección del periodo vigente. Es independiente del cálculo de nómina (NominaBLL).
    /// </summary>
    public class PeriodoBLL : BllBase
    {
        private readonly PeriodoDAL _dal = new PeriodoDAL();
        private readonly PeriodicidadDAL _periodicidadDal = new PeriodicidadDAL();
        private readonly PrerrequisitosNomina _prerrequisitos = new PrerrequisitosNomina();

        public List<PeriodoResumen> ListarPorEmpresa(int empresaId)
        {
            if (empresaId <= 0)
            {
                return new List<PeriodoResumen>();
            }
            SesionActual.ExigirEmpresa(empresaId);
            return Ejecutar(() => _dal.ListarPorEmpresa(empresaId));
        }

        public List<PeriodoResumen> ListarPorEmpresaTipo(int empresaId, int tipoPeriodoId, int anio)
        {
            if (empresaId <= 0 || tipoPeriodoId <= 0)
            {
                return new List<PeriodoResumen>();
            }
            SesionActual.ExigirEmpresa(empresaId);
            return Ejecutar(() => _dal.ListarPorEmpresaTipo(empresaId, tipoPeriodoId, anio));
        }

        public PeriodoResumen ObtenerPorId(int periodoId)
        {
            SesionActual.ExigirEmpresaSeleccionada();
            PeriodoResumen periodo = Ejecutar(() => _dal.ObtenerPorId(periodoId));
            if (periodo == null)
            {
                throw new ExcepcionNegocio("El periodo seleccionado ya no existe.");
            }
            SesionActual.ExigirEmpresa(periodo.EmpresaId);
            return periodo;
        }

        public EmpresaPeriodicidad ObtenerConfiguracion(int empresaId, int tipoPeriodoId)
        {
            SesionActual.ExigirEmpresa(empresaId);
            return _prerrequisitos.ExigirPeriodicidadDeEmpresa(empresaId, tipoPeriodoId);
        }

        /// <summary>Guarda los días de inicio, fin, pago y descanso y la regla del séptimo día de una periodicidad de la empresa.</summary>
        public void GuardarConfiguracion(EmpresaPeriodicidad config)
        {
            ControlAcceso.Exigir(ModuloSistema.Periodos, AccionSistema.Escribir);
            if (config == null) throw new ExcepcionNegocio("Falta la configuración de la periodicidad.");
            SesionActual.ExigirEmpresa(config.EmpresaId);
            EmpresaPeriodicidad vigente = _prerrequisitos.ExigirPeriodicidadDeEmpresa(config.EmpresaId, config.PeriodicidadPagoId);

            bool porSemana = GeneradorPeriodos.EsPorSemana(vigente.PeriodicidadClave);
            if (porSemana)
            {
                if (!config.DiaInicio.HasValue || config.DiaInicio < 1 || config.DiaInicio > 7)
                {
                    throw new ExcepcionNegocio("Seleccione el día de inicio de la semana.");
                }
                if (!config.DiaPago.HasValue || config.DiaPago < 1 || config.DiaPago > 7)
                {
                    throw new ExcepcionNegocio("Seleccione el día de pago.");
                }
                config.DiaFin = GeneradorPeriodos.DiaFinSemana(config.DiaInicio.Value);
            }
            else
            {
                config.DiaInicio = null;
                config.DiaFin = null;
                config.DiaPago = null;
            }

            if (config.DiaDescanso.HasValue && (config.DiaDescanso < 1 || config.DiaDescanso > 7))
            {
                throw new ExcepcionNegocio("El día de descanso debe estar entre lunes y domingo.");
            }
            if (config.CalculaSeptimoDia && !config.DiaDescanso.HasValue)
            {
                throw new ExcepcionNegocio("Para calcular el séptimo día seleccione el día de descanso.");
            }
            Ejecutar(() => _periodicidadDal.GuardarConfiguracion(config));
        }

        /// <summary>
        /// Genera el ejercicio y actualiza los periodos creados sin capturas con la configuración y los días festivos vigentes.
        /// </summary>
        public ResultadoGeneracionPeriodos GenerarEjercicio(int empresaId, int tipoPeriodoId, int anio)
        {
            ControlAcceso.Exigir(ModuloSistema.Periodos, AccionSistema.Escribir);
            SesionActual.ExigirEmpresa(empresaId);
            EmpresaPeriodicidad config = _prerrequisitos.ExigirPeriodicidadDeEmpresa(empresaId, tipoPeriodoId);

            DateTime? ancla = null;
            if (config.PeriodicidadClave == ClavePeriodicidad.Catorcenal)
            {
                DateTime? ultimoFin = Ejecutar(() => _dal.ObtenerUltimaFechaFinEjercicio(empresaId, tipoPeriodoId, anio - 1));
                ancla = ultimoFin.HasValue ? ultimoFin.Value.AddDays(1) : (DateTime?)null;
            }

            List<ProcPeriodoNomina> periodos = GeneradorPeriodos.Generar(config.PeriodicidadClave, anio, config, ancla);
            return Ejecutar(() => _dal.GuardarCalendario(empresaId, tipoPeriodoId, anio, periodos));
        }

        /// <summary>
        /// Periodo que corresponde procesar en la fecha indicada: el que la contiene si sigue abierto; si ya se procesó, el
        /// siguiente abierto; si no hay periodo vigente, el último abierto que quedó pendiente.
        /// </summary>
        public DeteccionPeriodo DetectarPeriodo(int empresaId, int tipoPeriodoId, DateTime fecha)
        {
            SesionActual.ExigirEmpresa(empresaId);
            _prerrequisitos.ExigirPeriodicidadDeEmpresa(empresaId, tipoPeriodoId);
            DeteccionPeriodo deteccion = new DeteccionPeriodo();
            deteccion.AnterioresPendientes = Ejecutar(() => _dal.ContarAbiertosAnteriores(empresaId, tipoPeriodoId, fecha));

            int? id = Ejecutar(() => _dal.ObtenerIdVigente(empresaId, tipoPeriodoId, fecha));
            if (id.HasValue)
            {
                PeriodoResumen vigente = ObtenerPorId(id.Value);
                if (vigente.EstaAbierto)
                {
                    deteccion.Periodo = vigente;
                    deteccion.EsVigente = true;
                    deteccion.Mensaje = "Periodo vigente a la fecha " + fecha.ToString("dd/MM/yyyy") + ".";
                    return deteccion;
                }

                int? siguiente = Ejecutar(() => _dal.ObtenerIdSiguienteAbierto(empresaId, tipoPeriodoId, fecha));
                if (siguiente.HasValue)
                {
                    deteccion.Periodo = ObtenerPorId(siguiente.Value);
                    deteccion.Mensaje = "El periodo vigente (#" + vigente.NumeroPeriodo + ") ya fue procesado. Se muestra el siguiente periodo abierto.";
                    return deteccion;
                }

                deteccion.Periodo = vigente;
                deteccion.EsVigente = true;
                deteccion.Mensaje = "El periodo vigente ya fue procesado y no hay un siguiente periodo abierto. Genere el ejercicio siguiente.";
                return deteccion;
            }

            int? pendiente = Ejecutar(() => _dal.ObtenerIdUltimoAbiertoAnterior(empresaId, tipoPeriodoId, fecha));
            if (pendiente.HasValue)
            {
                deteccion.Periodo = ObtenerPorId(pendiente.Value);
                deteccion.Mensaje = "No hay un periodo vigente a la fecha. Se muestra el último periodo abierto pendiente de pago.";
                return deteccion;
            }

            int? futuro = Ejecutar(() => _dal.ObtenerIdSiguienteAbierto(empresaId, tipoPeriodoId, fecha));
            if (futuro.HasValue)
            {
                deteccion.Periodo = ObtenerPorId(futuro.Value);
                deteccion.Mensaje = "No hay un periodo vigente a la fecha. Se muestra el siguiente periodo abierto.";
                return deteccion;
            }

            deteccion.Mensaje = "No hay periodos generados para esta empresa y periodicidad en la fecha " + fecha.ToString("dd/MM/yyyy") +
                                ". Genérelos en Configuración de periodos.";
            return deteccion;
        }

        /// <summary>Un periodo admite incidencias y cálculo solo mientras no se haya procesado (CREADO o PRENOMINA).</summary>
        public static bool PermiteCapturarIncidencias(string estatus)
        {
            return estatus == EstatusPeriodo.Creado || estatus == EstatusPeriodo.Prenomina;
        }

        public static bool PermiteCalcular(string estatus)
        {
            return PermiteCapturarIncidencias(estatus);
        }

        public static bool PermiteReabrir(string estatus)
        {
            return estatus == EstatusPeriodo.Calculado;
        }

        public static bool PermiteAutorizar(string estatus)
        {
            return estatus == EstatusPeriodo.Calculado;
        }

        public static bool PermiteCerrar(string estatus)
        {
            return estatus == EstatusPeriodo.Autorizado;
        }


        public int ObtenerSiguienteNumeroPeriodo99(int empresaId, int anio)
        {
            SesionActual.ExigirEmpresa(empresaId);
            if (anio <= 0) throw new ExcepcionNegocio("Seleccione un ejercicio fiscal válido.");
            int ejercicioId = Ejecutar(() => _dal.ObtenerEjercicioIdPorAnio(anio));
            return Ejecutar(() => _dal.ObtenerSiguienteNumeroPeriodo99(empresaId, ejercicioId));
        }

        public int CrearPeriodoEspecial(
            int empresaId,
            int periodicidadPagoId,
            int anio,
            int numeroPeriodo,
            DateTime fechaInicio,
            DateTime fechaFin,
            DateTime fechaPago,
            decimal diasPeriodo,
            byte? diaDescanso = null,
            bool calculaSeptimoDia = false)
        {
            ControlAcceso.Exigir(ModuloSistema.Periodos, AccionSistema.Escribir);

            if (empresaId <= 0)
            {
                throw new ExcepcionNegocio("Seleccione una empresa válida.");
            }
            SesionActual.ExigirEmpresa(empresaId);
            if (periodicidadPagoId <= 0)
            {
                throw new ExcepcionNegocio("Seleccione la periodicidad SAT 99 (Otra periodicidad).");
            }
            if (numeroPeriodo <= 0)
            {
                throw new ExcepcionNegocio("El número de periodo debe ser mayor a cero.");
            }
            if (fechaFin.Date < fechaInicio.Date)
            {
                throw new ExcepcionNegocio("La fecha fin no puede ser menor que la fecha de inicio.");
            }
            if (fechaPago.Date < fechaFin.Date)
            {
                throw new ExcepcionNegocio("La fecha de pago no puede ser menor que la fecha de fin.");
            }
            if (fechaPago.Year != anio)
            {
                throw new ExcepcionNegocio("La fecha de pago debe pertenecer al ejercicio fiscal del periodo.");
            }
            if (diasPeriodo <= 0 || diasPeriodo > 999.99m || Math.Round(diasPeriodo, 2) != diasPeriodo)
            {
                throw new ExcepcionNegocio("Los días del periodo deben ser positivos, no exceder 999.99 y tener máximo dos decimales.");
            }
            if (diaDescanso.HasValue && (diaDescanso.Value < 1 || diaDescanso.Value > 7))
            {
                throw new ExcepcionNegocio("El día de descanso debe estar entre lunes (1) y domingo (7).");
            }
            if (calculaSeptimoDia && !diaDescanso.HasValue)
            {
                throw new ExcepcionNegocio("Para calcular el séptimo día seleccione el día de descanso.");
            }

            EmpresaPeriodicidad periodicidad = _prerrequisitos.ExigirPeriodicidadDeEmpresa(empresaId, periodicidadPagoId);
            ExigirPeriodicidadEspecial(periodicidad.PeriodicidadClave);

            return Ejecutar(() => _dal.CrearPeriodoEspecial(
                empresaId,
                periodicidadPagoId,
                anio,
                numeroPeriodo,
                fechaInicio,
                fechaFin,
                fechaPago,
                diasPeriodo,
                diaDescanso,
                calculaSeptimoDia));
        }

        private static void ExigirPeriodicidadEspecial(string clave)
        {
            if (clave != ClavePeriodicidad.Otra)
                throw new ExcepcionNegocio("Un periodo especial requiere la periodicidad SAT 99 (Otra periodicidad).");
        }

        /// <summary>
        /// Crea un periodo extraordinario (periodicidad SAT 99) para pagar conceptos fuera de la nómina ordinaria, como el
        /// aguinaldo. No paga sueldo ni séptimo día: solo lo que se capture o se le envíe.
        /// </summary>
        public int CrearPeriodoExtraordinario(int empresaId, int anio, int numeroPeriodo, DateTime fechaInicio, DateTime fechaFin,
                                              DateTime fechaPago, decimal diasPeriodo)
        {
            ControlAcceso.Exigir(ModuloSistema.Periodos, AccionSistema.Escribir);
            SesionActual.ExigirEmpresa(empresaId);
            int periodicidadId = Ejecutar(() => _dal.ObtenerPeriodicidadEspecialId());
            return CrearPeriodoEspecial(empresaId, periodicidadId, anio, numeroPeriodo, fechaInicio, fechaFin, fechaPago, diasPeriodo);
        }

        public DataTable ListarEmpleadosParaPeriodoEspecial(int empresaId, int periodoId)
        {
            SesionActual.ExigirEmpresa(empresaId);
            Validador.SeleccionRequerida(periodoId, "Periodo");
            PeriodoResumen periodo = ObtenerPorId(periodoId);
            SesionActual.ExigirEmpresa(periodo.EmpresaId);
            if (!periodo.EsEspecial)
                throw new ExcepcionNegocio("Solo los periodos especiales (periodicidad 99) admiten asignar trabajadores.");
            return Ejecutar(() => _dal.ListarEmpleadosParaPeriodoEspecial(empresaId, periodoId));
        }

        public int AsignarEmpleadosAPeriodoEspecial(int periodoId, IList<int> empleadoIds)
        {
            ControlAcceso.Exigir(ModuloSistema.Periodos, AccionSistema.Escribir);

            if (periodoId <= 0)
            {
                throw new ExcepcionNegocio("Seleccione un periodo válido.");
            }
            if (empleadoIds == null || empleadoIds.Count == 0)
            {
                throw new ExcepcionNegocio("Seleccione al menos un empleado para asignar al periodo.");
            }

            PeriodoResumen periodo = Ejecutar(() => _dal.ObtenerPorId(periodoId));
            if (periodo == null)
            {
                throw new ExcepcionNegocio("El periodo seleccionado no existe.");
            }
            SesionActual.ExigirEmpresa(periodo.EmpresaId);
            if (!periodo.EsEspecial)
            {
                throw new ExcepcionNegocio("Solo los periodos especiales (periodicidad 99) admiten asignar trabajadores. En el periodo " +
                                           "de '" + periodo.TipoPeriodo + "' participan quienes tienen contrato vigente de esa periodicidad.");
            }

            return Ejecutar(() => _dal.AsignarEmpleadosAPeriodoEspecial(periodoId, periodo.EmpresaId, empleadoIds));
        }


    }
}
