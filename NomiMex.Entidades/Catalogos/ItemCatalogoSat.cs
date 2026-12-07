namespace NomiMex.Entidades.Catalogos
{
    public class ItemCatalogoSat
    {
        public int Id { get; set; }
        public string Clave { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string DescripcionCompleta => $"{Clave} - {Descripcion}";
    }
}