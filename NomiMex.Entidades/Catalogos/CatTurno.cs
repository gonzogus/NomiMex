using System;

namespace NomiMex.Entidades.Catalogos
{
    public class CatTurno
    {
        public int TurnoId { get; set; }
        public string Descripcion { get; set; }
        public decimal Horas { get; set; }
        public int? TipoJornadaId { get; set; }
        public int? PeriodicidadPagoId { get; set; }
        public TimeSpan? HoraInicio { get; set; }
        public TimeSpan? HoraFin { get; set; }
        public bool Activo { get; set; }
    }
}
