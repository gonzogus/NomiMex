using System;

namespace NomiMex.Entidades.Vistas
{
    /// <summary>Resumen de prestaciones, créditos, incapacidades y descanso del trabajador para el expediente.</summary>
    public class SituacionEmpleado
    {
        public decimal DiasVacacionesDisponibles { get; set; }
        public int CreditosInfonavit { get; set; }
        public int CreditosFonacot { get; set; }
        public int Prestamos { get; set; }
        public decimal SaldoCreditos { get; set; }
        public DateTime? IncapacidadVigenteHasta { get; set; }
        public string IncapacidadVigenteTipo { get; set; }
        public int IncapacidadesAnio { get; set; }
        public decimal DiasIncapacidadAnio { get; set; }
        public string Periodicidad { get; set; }
        public bool PeriodicidadConfigurada { get; set; }
        public byte? DiaDescanso { get; set; }
        public bool CalculaSeptimoDia { get; set; }
        public bool TrabajaDomingo { get; set; }

        public int CreditosActivos
        {
            get { return CreditosInfonavit + CreditosFonacot + Prestamos; }
        }
    }

    public class RenglonSituacion
    {
        public RenglonSituacion(string tema, string detalle, bool alerta)
        {
            Tema = tema;
            Detalle = detalle;
            Alerta = alerta;
        }

        public string Tema { get; private set; }
        public string Detalle { get; private set; }
        public bool Alerta { get; private set; }
    }
}
