using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace NomiMex.Datos
{
    /// <summary>Permisos por rol: dbo.CatPermiso (un código MODULO.ACCION por permiso) y dbo.RelRolPermiso.</summary>
    public class RolPermisoDAL
    {
        /// <summary>Códigos de los permisos activos del catálogo.</summary>
        public HashSet<string> ListarCodigosPermiso()
        {
            DataTable tabla = AccesoDatos.Consultar("SELECT Codigo FROM dbo.CatPermiso WHERE Activo = 1");
            var codigos = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
            foreach (DataRow fila in tabla.Rows)
            {
                codigos.Add(Fila.Obtener<string>(fila, "Codigo"));
            }
            return codigos;
        }

        public HashSet<string> ListarCodigosRol(int rolId)
        {
            DataTable tabla = AccesoDatos.Consultar(
                "SELECT p.Codigo FROM dbo.RelRolPermiso rp INNER JOIN dbo.CatPermiso p ON p.PermisoId = rp.PermisoId AND p.Activo = 1 " +
                "WHERE rp.RolId = @Rol",
                AccesoDatos.Parametro("@Rol", rolId));
            var codigos = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
            foreach (DataRow fila in tabla.Rows)
            {
                codigos.Add(Fila.Obtener<string>(fila, "Codigo"));
            }
            return codigos;
        }

        /// <summary>Reemplaza los permisos del rol por los indicados, en una sola transacción.</summary>
        public void Guardar(int rolId, IEnumerable<string> codigos)
        {
            AccesoDatos.EjecutarEnTransaccion(delegate (SqlConnection cn, SqlTransaction tx)
            {
                AccesoDatos.EjecutarComando(cn, tx, "DELETE FROM dbo.RelRolPermiso WHERE RolId = @Rol",
                    AccesoDatos.Parametro("@Rol", rolId));
                foreach (string codigo in codigos)
                {
                    int insertados = AccesoDatos.EjecutarComando(cn, tx,
                        "INSERT INTO dbo.RelRolPermiso (RolId, PermisoId) " +
                        "SELECT @Rol, PermisoId FROM dbo.CatPermiso WHERE Codigo = @Codigo AND Activo = 1",
                        AccesoDatos.Parametro("@Rol", rolId), AccesoDatos.Parametro("@Codigo", codigo));
                    if (insertados != 1)
                        throw new ExcepcionDatos("El permiso '" + codigo + "' no existe en el catálogo de permisos (CatPermiso).", 0, true, null);
                }
            });
        }
    }
}
