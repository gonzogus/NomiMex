using System;

namespace NomiMex.Entidades.Vistas
{
    /// <summary>Recibo candidato a la dispersión bancaria del periodo.</summary>
    public class DispersionRenglon
    {
        public int ReciboId { get; set; }
        public int EmpleadoId { get; set; }
        public string NumeroEmpleado { get; set; }
        public string NombreEmpleado { get; set; }
        public string RFC { get; set; }
        public string CLABE { get; set; }
        public string BancoClave { get; set; }
        public string Banco { get; set; }
        public string FormaPago { get; set; }
        public decimal NetoPagar { get; set; }
        public string EstatusPago { get; set; }
        public string Motivo { get; set; }
        public bool Incluido => string.IsNullOrEmpty(Motivo);
    }

    /// <summary>Encabezado de un lote de dispersión (DocDispersionBancaria).</summary>
    public class DispersionLote
    {
        public int DispersionId { get; set; }
        public int PeriodoId { get; set; }
        public int? BancoEmisorId { get; set; }
        public string BancoEmisor { get; set; }
        public DateTime FechaGeneracion { get; set; }
        public int TotalRegistros { get; set; }
        public decimal MontoTotal { get; set; }
        public string NombreArchivo { get; set; }
        public string Estatus { get; set; }
    }

    /// <summary>Movimiento afiliatorio IMSS (DocMovimientoIMSS) con los datos para IDSE.</summary>
    public class MovimientoImss
    {
        public int MovimientoIMSSId { get; set; }
        public int EmpleadoId { get; set; }
        public string NumeroEmpleado { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public string Nombres { get; set; }
        public string NombreEmpleado => (ApellidoPaterno + " " + (ApellidoMaterno ?? "") + " " + Nombres).Replace("  ", " ").Trim();
        public string NSS { get; set; }
        public string CURP { get; set; }
        public string RegistroPatronal { get; set; }
        public string TipoContratoSat { get; set; }
        public string TipoBaja { get; set; }
        public string TipoMovimiento { get; set; }
        public DateTime FechaMovimiento { get; set; }
        public decimal SBCReportado { get; set; }
        public string FolioLoteIDSE { get; set; }
        public string EstatusEnvio { get; set; }
        public string Observaciones { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}
