namespace NomiMex.Entidades.Vistas
{
    /// <summary>Permisos de un rol sobre un módulo (dbo.RelRolPermiso), una casilla por acción.</summary>
    public class PermisoModuloFila
    {
        /// <summary>Nombre del módulo (ModuloSistema).</summary>
        public string Modulo { get; set; }
        public string Descripcion { get; set; }
        public bool Consultar { get; set; }
        public bool Escribir { get; set; }
        public bool Calcular { get; set; }
        public bool Autorizar { get; set; }
    }
}
