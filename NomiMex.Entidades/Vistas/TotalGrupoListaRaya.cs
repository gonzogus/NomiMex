namespace NomiMex.Entidades.Vistas
{
    /// <summary>Subtotal de la lista de raya por departamento o centro de costo.</summary>
    public class TotalGrupoListaRaya
    {
        public string Grupo { get; set; }
        public int Trabajadores { get; set; }
        public decimal Percepciones { get; set; }
        public decimal Deducciones { get; set; }
        public decimal Neto { get; set; }
    }
}
