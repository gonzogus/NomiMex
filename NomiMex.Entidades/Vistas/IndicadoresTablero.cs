using System;

namespace NomiMex.Entidades.Vistas
{
    /// <summary>Indicadores del tablero de inicio para la empresa activa.</summary>
    public class IndicadoresTablero
    {
        public int EmpleadosActivos { get; set; }
        public int PeriodosAbiertos { get; set; }
        public decimal NetoUltimoPeriodo { get; set; }
        public DateTime? FechaPagoUltimoPeriodo { get; set; }
        public int TrabajadoresUltimoPeriodo { get; set; }
        public int CfdiPendientes { get; set; }
        public int CfdiConError { get; set; }
        public DateTime? VigenciaCsd { get; set; }
        public int ExpedientesIncompletos { get; set; }
    }
}
