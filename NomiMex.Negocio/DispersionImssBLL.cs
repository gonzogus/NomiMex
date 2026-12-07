using NomiMex.Datos;
using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NomiMex.Negocio
{
    /// <summary>Dispersión bancaria (M11): lotes por periodo autorizado y su layout SPEI.</summary>
    public class DispersionBLL : BllBase
    {
        private readonly DispersionDAL _dal = new DispersionDAL();
        private readonly PeriodoDAL _periodoDal = new PeriodoDAL();

        public List<DispersionRenglon> Previsualizar(int empresaId, int periodoId)
        {
            ControlAcceso.Exigir(ModuloSistema.Nomina, AccionSistema.Consultar);
            ValidarPeriodo(empresaId, periodoId);
            return Ejecutar(() => _dal.Previsualizar(periodoId));
        }

        public List<DispersionLote> ListarLotes(int empresaId, int periodoId)
        {
            ControlAcceso.Exigir(ModuloSistema.Nomina, AccionSistema.Consultar);
            ValidarPeriodo(empresaId, periodoId);
            return Ejecutar(() => _dal.ListarLotes(periodoId));
        }

        public int GenerarLote(int empresaId, int periodoId, int? bancoEmisorId)
        {
            ControlAcceso.Exigir(ModuloSistema.Nomina, AccionSistema.Autorizar);
            PeriodoResumen periodo = ValidarPeriodo(empresaId, periodoId);
            string archivo = "Dispersion_" + periodo.FechaInicio.ToString("yyyyMMdd") + "_" + periodoId + ".csv";
            return Ejecutar(() => _dal.GenerarLote(empresaId, periodoId, bancoEmisorId, archivo, Usuario(), UsuarioId()));
        }

        public void CambiarEstatus(int empresaId, int dispersionId, string nuevo)
        {
            ControlAcceso.Exigir(ModuloSistema.Nomina, AccionSistema.Autorizar);
            if (!new[] { "ENVIADO", "APLICADO", "CANCELADO" }.Contains(nuevo))
                throw new ExcepcionNegocio("Estatus de dispersión no válido.");
            Ejecutar(() => _dal.CambiarEstatus(empresaId, dispersionId, nuevo, Usuario(), UsuarioId()));
        }

        /// <summary>Contenido del layout del lote ya registrado (los importes salen del lote, no se recalculan).</summary>
        public string GenerarLayout(int empresaId, DispersionLote lote, PeriodoResumen periodo)
        {
            ControlAcceso.Exigir(ModuloSistema.Nomina, AccionSistema.Consultar);
            if (lote == null) throw new ExcepcionNegocio("Seleccione un lote de dispersión.");
            if (lote.Estatus == "CANCELADO") throw new ExcepcionNegocio("El lote está cancelado.");
            List<DispersionRenglon> detalle = Ejecutar(() => _dal.DetalleLote(empresaId, lote.DispersionId));
            if (detalle.Count == 0) throw new ExcepcionNegocio("El lote no tiene registros en la empresa activa.");
            List<string> invalidas = detalle.Where(d => !Validador.EsCLABEValida(d.CLABE))
                .Select(d => d.NumeroEmpleado + " " + d.NombreEmpleado + " (" + d.CLABE + ")").ToList();
            if (invalidas.Count > 0)
                throw new ExcepcionNegocio("El lote contiene CLABE con dígito verificador inválido y el banco las rechazaría. " +
                    "Cancele el lote, corrija las cuentas y genere uno nuevo:\n - " + string.Join("\n - ", invalidas.Take(15)) +
                    (invalidas.Count > 15 ? "\n - ... y " + (invalidas.Count - 15) + " más" : string.Empty));
            string referencia = (lote.DispersionId % 10000000).ToString("0000000");
            string concepto = "NOMINA " + (periodo != null ? periodo.FechaFin.ToString("ddMMyyyy") : "");
            return LayoutsM11.GenerarDispersion(detalle, referencia, concepto);
        }

        private PeriodoResumen ValidarPeriodo(int empresaId, int periodoId)
        {
            SesionActual.ExigirEmpresa(empresaId);
            PeriodoResumen periodo = Ejecutar(() => _periodoDal.ObtenerPorId(periodoId));
            if (periodo == null || periodo.EmpresaId != empresaId)
                throw new ExcepcionNegocio("El periodo seleccionado no corresponde a la empresa.");
            return periodo;
        }

        internal static string Usuario() => SesionActual.HaySesion ? SesionActual.Usuario.NombreUsuario : null;
        internal static int? UsuarioId() => SesionActual.HaySesion ? SesionActual.Usuario.UsuarioId : (int?)null;
    }

    /// <summary>Movimientos afiliatorios IMSS (M11): detección, seguimiento de envío y lote IDSE.</summary>
    public class MovimientoImssBLL : BllBase
    {
        private readonly MovimientoImssDAL _dal = new MovimientoImssDAL();

        public int[] Detectar(int empresaId, DateTime desde)
        {
            ControlAcceso.Exigir(ModuloSistema.Empleados, AccionSistema.Escribir);
            SesionActual.ExigirEmpresa(empresaId);
            if (desde.Year < 2000 || desde.Date > DateTime.Today.AddYears(1))
                throw new ExcepcionNegocio("La fecha inicial de detección no es válida.");
            return Ejecutar(() => _dal.DetectarPendientes(empresaId, desde, DispersionBLL.Usuario(), DispersionBLL.UsuarioId()));
        }

        public List<MovimientoImss> Listar(int empresaId, DateTime desde, DateTime hasta, string estatus)
        {
            ControlAcceso.Exigir(ModuloSistema.Empleados, AccionSistema.Consultar);
            SesionActual.ExigirEmpresa(empresaId);
            if (hasta.Date < desde.Date) throw new ExcepcionNegocio("La fecha final debe ser posterior a la inicial.");
            return Ejecutar(() => _dal.Listar(empresaId, desde, hasta, string.IsNullOrWhiteSpace(estatus) ? null : estatus));
        }

        public void CambiarEstatus(int empresaId, IList<MovimientoImss> movimientos, string nuevo, string folio, string observaciones)
        {
            ControlAcceso.Exigir(ModuloSistema.Empleados, AccionSistema.Escribir);
            SesionActual.ExigirEmpresa(empresaId);
            if (movimientos == null || movimientos.Count == 0) throw new ExcepcionNegocio("Seleccione al menos un movimiento.");
            if (!new[] { "ENVIADO", "ACEPTADO", "RECHAZADO", "PENDIENTE" }.Contains(nuevo))
                throw new ExcepcionNegocio("Estatus de movimiento no válido.");
            if (folio != null && folio.Trim().Length > 40) throw new ExcepcionNegocio("El folio del lote IDSE admite hasta 40 caracteres.");
            if (observaciones != null && observaciones.Trim().Length > 300) throw new ExcepcionNegocio("Las observaciones admiten hasta 300 caracteres.");
            if (nuevo == "RECHAZADO" && string.IsNullOrWhiteSpace(observaciones))
                throw new ExcepcionNegocio("Capture el motivo de rechazo que devolvió IDSE.");
            Ejecutar(() => _dal.CambiarEstatus(empresaId, movimientos.Select(m => m.MovimientoIMSSId).ToList(), nuevo, folio, observaciones,
                DispersionBLL.Usuario(), DispersionBLL.UsuarioId()));
        }

        /// <summary>Genera el archivo DISPMAG de los movimientos pendientes seleccionados.</summary>
        public string GenerarLoteIdse(IList<MovimientoImss> movimientos, string guia)
        {
            ControlAcceso.Exigir(ModuloSistema.Empleados, AccionSistema.Consultar);
            if (movimientos == null || movimientos.Count == 0) throw new ExcepcionNegocio("Seleccione al menos un movimiento.");
            if (movimientos.Any(m => m.EstatusEnvio != "PENDIENTE"))
                throw new ExcepcionNegocio("Solo se incluyen en el lote movimientos en estatus PENDIENTE.");
            return LayoutsM11.GenerarIdse(movimientos, guia);
        }
    }
}
