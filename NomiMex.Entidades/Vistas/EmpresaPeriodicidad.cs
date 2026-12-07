using NomiMex.Entidades.Relaciones;

namespace NomiMex.Entidades.Vistas
{
    public class EmpresaPeriodicidad : RelEmpresaPeriodicidad
    {
        public string PeriodicidadClave { get; set; }
        public string PeriodicidadDescripcion { get; set; }
        public decimal DiasBase { get; set; }
        public string ClavePeriodicidad { get { return PeriodicidadClave; } set { PeriodicidadClave = value; } }
        public override string ToString() { return PeriodicidadDescripcion; }
    }
}
