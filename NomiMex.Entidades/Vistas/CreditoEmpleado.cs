using System;

namespace NomiMex.Entidades.Vistas
{
    public class CreditoEmpleado
    {
        public int CreditoId { get; set; }
        public int EmpleadoId { get; set; }
        public string Tipo { get; set; }
        public string Numero { get; set; }
        public string Modalidad { get; set; }
        public decimal? MontoOriginal { get; set; }
        public decimal? Saldo { get; set; }
        public decimal Descuento { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public int? NumeroPeriodos { get; set; }
        public string Estatus { get; set; }
    }

    public class AmortizacionEmpleado
    {
        public int PeriodoId { get; set; }
        public int NumeroPeriodo { get; set; }
        public DateTime FechaPago { get; set; }
        public DateTime FechaAplicacion { get; set; }
        public string Tipo { get; set; }
        public string Referencia { get; set; }
        public decimal SaldoAnterior { get; set; }
        public decimal Descuento { get; set; }
        public decimal SaldoNuevo { get; set; }
    }
}
