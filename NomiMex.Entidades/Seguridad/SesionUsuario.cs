using System.Collections.Generic;


namespace NomiMex.Entidades.Seguridad
{
    /// <summary>Datos de la sesión autenticada (resultado de sp_Auth_IniciarSesion + roles).</summary>
    public class SesionUsuario
    {
        public SesionUsuario()
        {
            Roles = new List<string>();
            Permisos = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
        }

        public string Token { get; set; }
        /// <summary>Fin de la sesión según la duración configurada (UTC, ajustado al reloj local); null si no se conoce.</summary>
        public System.DateTime? ExpiraUtc { get; set; }
        public int UsuarioId { get; set; }
        public string NombreUsuario { get; set; }
        public string NombreMostrar { get; set; }
        public string Email { get; set; }
        public bool RequiereCambioPwd { get; set; }
        public List<string> Roles { get; set; }
        /// <summary>Códigos de dbo.CatPermiso (MODULO.ACCION) que otorgan los roles activos del usuario (dbo.RelRolPermiso).</summary>
        public HashSet<string> Permisos { get; set; }

        public string RolesTexto
        {
            get { return string.Join(", ", Roles); }
        }
    }
}
