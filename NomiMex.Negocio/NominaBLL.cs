using NomiMex.Datos;
using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Documentos;
using NomiMex.Entidades.Vistas;
using System.Collections.Generic;

namespace NomiMex.Negocio
{
    /// <summary>
    /// Orquesta la prenómina, el cálculo de recibos, la autorización y el cierre de un periodo. Valida las precondiciones del
    /// flujo (empresa activa, periodicidad asignada, empleados activos) antes de invocar los procedimientos transaccionales y
    /// concilia cada recibo generado con las reglas de CalculadoraNomina.
    /// </summary>
    public class NominaBLL : BllBase
    {
        private readonly NominaDAL _dal = new NominaDAL();
        private readonly PeriodoDAL _periodoDal = new PeriodoDAL();
        private readonly ReciboDAL _reciboDal = new ReciboDAL();
        private readonly PrerrequisitosNomina _prerrequisitos = new PrerrequisitosNomina();

        /// <summary>Condiciones que no impiden calcular pero que el usuario debe conocer antes de continuar.</summary>
        public List<string> ObtenerAdvertenciasPrevias(int periodoId)
        {
            List<string> advertencias = new List<string>();
            PeriodoResumen periodo = ObtenerPeriodo(periodoId);

            int isr = 0, subsidio = 0, imss = 0;
            Ejecutar(() => { _dal.ContarTablasFiscales(periodoId, out isr, out subsidio, out imss); });
            if (isr == 0)
            {
                advertencias.Add("No hay tarifa de ISR cargada para el ejercicio " + periodo.Anio + "; no se podrá calcular la nómina.");
            }
            if (subsidio == 0)
            {
                advertencias.Add("No hay tabla de subsidio al empleo para el ejercicio " + periodo.Anio + ".");
            }
            if (imss == 0)
            {
                advertencias.Add("No hay cuotas IMSS cargadas para el ejercicio " + periodo.Anio + "; no se podrá calcular la nómina.");
            }
            if (isr == 0 || subsidio == 0 || imss == 0)
            {
                advertencias.Add("Cargue y revise las tablas oficiales del ejercicio antes de calcular.");
            }

            int incidenciasHuerfanas = Ejecutar(() => _dal.ContarIncidenciasSinEmpleadoActivo(periodoId));
            if (incidenciasHuerfanas > 0)
            {
                advertencias.Add(incidenciasHuerfanas + " incidencia(s) activa(s) pertenecen a empleados que ya no están activos y se ignorarán.");
            }
            int festivosPrecargados = Ejecutar(() => _dal.ContarFestivosPrecargados(periodoId));
            if (festivosPrecargados > 0)
            {
                advertencias.Add(festivosPrecargados + " festivo(s) fueron precargados automáticamente sin confirmar si se trabajaron. " +
                    "Revise cada trabajador y quite los que no correspondan antes de cerrar.");
            }

            return advertencias;
        }

        public int ContarFestivosPrecargados(int periodoId)
        {
            ObtenerPeriodo(periodoId);
            return Ejecutar(() => _dal.ContarFestivosPrecargados(periodoId));
        }

        /// <summary>
        /// Calcula el periodo con las fórmulas del recibo (el mismo motor de la prenómina) y emite sus recibos; el periodo queda
        /// CALCULADO, pendiente de autorizar y cerrar. Devuelve los totales y la conciliación de los recibos.
        /// </summary>
        public ResultadoCalculo EjecutarCalculo(int periodoId)
        {
            ControlAcceso.Exigir(ModuloSistema.Nomina, AccionSistema.Calcular);
            PeriodoResumen periodo = ObtenerPeriodo(periodoId);

            // Pasos 1, 2 y 4: empresa activa, periodicidad asignada y empleados del periodo (por contrato o, si es especial, asignados)
            _prerrequisitos.ExigirEmpleadosDelPeriodo(periodo);

            if (periodo.Estatus == EstatusPeriodo.Calculado)
            {
                throw new ExcepcionNegocio("El periodo ya fue procesado: sus recibos están emitidos y no se recalculan. " +
                                           "Si debe corregir incidencias, reabra la prenómina antes de volver a procesarlo.");
            }
            if (!PeriodoBLL.PermiteCalcular(periodo.Estatus))
            {
                throw new ExcepcionNegocio("El periodo tiene estatus " + periodo.Estatus + " y no puede calcularse.");
            }

            int elegibles = Ejecutar(() => _dal.ContarEmpleadosElegibles(periodoId));
            if (elegibles == 0)
            {
                throw new ExcepcionNegocio(PrerrequisitosNomina.MensajeSinElegibles(periodo));
            }

            new PreNominaBLL().EmitirRecibos(periodoId);
            ResultadoCalculo resultado = ObtenerResultado(periodoId);
            // En un periodo especial solo recibe recibo quien tiene conceptos capturados, no todos los asignados
            if (!periodo.EsEspecial && resultado.TotalRecibos != elegibles)
            {
                resultado.Advertencias.Insert(0, "Se esperaban " + elegibles + " recibos y se generaron " + resultado.TotalRecibos + ".");
            }
            return resultado;
        }

        /// <summary>Regresa un periodo calculado a prenómina eliminando sus recibos, para corregir incidencias y reprocesarlo.</summary>
        public void Reabrir(int periodoId, string motivo)
        {
            ControlAcceso.Exigir(ModuloSistema.Nomina, AccionSistema.Autorizar);
            PeriodoResumen periodo = ObtenerPeriodo(periodoId);
            if (!PeriodoBLL.PermiteReabrir(periodo.Estatus))
            {
                throw new ExcepcionNegocio("Solo se puede reabrir un periodo CALCULADO que aún no se autoriza (actual: " + periodo.Estatus + ").");
            }

            int? usuarioId = SesionActual.HaySesion ? SesionActual.Usuario.UsuarioId : (int?)null;
            string nota = Validador.Opcional(motivo, "Motivo", 300);
            Ejecutar(() => _dal.ReversarCalculo(periodoId, usuarioId, nota));
        }

        /// <summary>Totales del periodo y conciliación de todos sus recibos (una sola consulta de cabeceras y otra de detalles).</summary>
        public ResultadoCalculo ObtenerResultado(int periodoId)
        {
            ObtenerPeriodo(periodoId);
            List<ReciboListado> recibos = Ejecutar(() => _dal.ListarRecibos(periodoId));
            Dictionary<int, List<DocReciboDetalle>> detalles = Ejecutar(() => _reciboDal.ListarDetallePorPeriodo(periodoId));

            ResultadoCalculo resultado = new ResultadoCalculo { PeriodoId = periodoId, TotalRecibos = recibos.Count };
            if (recibos.Count == 0)
            {
                return resultado;
            }

            foreach (ReciboListado r in recibos)
            {
                resultado.TotalPercepciones += r.TotalPercepciones;
                resultado.TotalDeducciones += r.TotalDeducciones;
                resultado.TotalNeto += r.NetoPagar;

                DocReciboNomina cabecera = new DocReciboNomina
                {
                    ReciboId = r.ReciboId,
                    TotalPercepciones = r.TotalPercepciones,
                    TotalDeducciones = r.TotalDeducciones,
                    NetoPagar = r.NetoPagar,
                    SnapshotSalarioDiario = r.SnapshotSalarioDiario,
                    SnapshotDiasPagados = r.SnapshotDiasPagados
                };
                List<DocReciboDetalle> detalleRecibo;
                if (!detalles.TryGetValue(r.ReciboId, out detalleRecibo))
                {
                    detalleRecibo = new List<DocReciboDetalle>();
                }

                foreach (string problema in CalculadoraNomina.ConciliarRecibo(cabecera, detalleRecibo))
                {
                    resultado.Advertencias.Add(r.NumeroEmpleado + " " + r.NombreEmpleado + ": " + problema);
                }
            }
            return resultado;
        }

        public void Autorizar(int periodoId, string comentario)
        {
            ControlAcceso.Exigir(ModuloSistema.Nomina, AccionSistema.Autorizar);
            PeriodoResumen periodo = ObtenerPeriodo(periodoId);
            if (!PeriodoBLL.PermiteAutorizar(periodo.Estatus))
            {
                throw new ExcepcionNegocio("Solo se puede autorizar un periodo en estatus CALCULADO (actual: " + periodo.Estatus + ").");
            }

            ResultadoCalculo resultado = ObtenerResultado(periodoId);
            if (resultado.TotalRecibos == 0)
            {
                throw new ExcepcionNegocio("El periodo no tiene recibos calculados.");
            }
            if (resultado.TotalNeto <= 0m)
            {
                throw new ExcepcionNegocio("El neto total del periodo debe ser mayor a cero para autorizarlo.");
            }

            int? usuarioId = SesionActual.HaySesion ? SesionActual.Usuario.UsuarioId : (int?)null;
            string nota = Validador.Opcional(comentario, "Comentario", 300);
            Ejecutar(() => _dal.AutorizarPeriodo(periodoId, usuarioId, nota));
        }

        public void Cerrar(int periodoId)
        {
            ControlAcceso.Exigir(ModuloSistema.Nomina, AccionSistema.Autorizar);
            PeriodoResumen periodo = ObtenerPeriodo(periodoId);
            if (!PeriodoBLL.PermiteCerrar(periodo.Estatus))
            {
                throw new ExcepcionNegocio("Solo se puede cerrar un periodo AUTORIZADO (actual: " + periodo.Estatus + ").");
            }
            Ejecutar(() => _dal.CerrarPeriodo(periodoId));
        }

        private PeriodoResumen ObtenerPeriodo(int periodoId)
        {
            if (periodoId <= 0)
            {
                throw new ExcepcionNegocio("Seleccione un periodo de nómina.");
            }
            PeriodoResumen periodo = Ejecutar(() => _periodoDal.ObtenerPorId(periodoId));
            if (periodo == null)
            {
                throw new ExcepcionNegocio("El periodo seleccionado ya no existe.");
            }
            SesionActual.ExigirEmpresa(periodo.EmpresaId);
            return periodo;
        }
    }
}
