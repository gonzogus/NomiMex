namespace NomiMex.Entidades.Catalogos
{
    /// <summary>Tabla dbo.CatCentroCosto (catálogo general, no depende de la empresa).</summary>
    public class CatCentroCosto
    {
        public int CentroCostoId { get; set; }
        public string Clave { get; set; }
        public string Descripcion { get; set; }
        public bool Activo { get; set; }

        public string Texto => Clave + " - " + Descripcion;
    }
}
