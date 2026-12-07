using NomiMex.Entidades.Catalogos;
using System.Collections.Generic;
using System.Data;

namespace NomiMex.Datos
{
    /// <summary>Acceso a dbo.CatCentroCosto (catálogo general) y a su uso en dbo.DocContratoEmpleado.</summary>
    public class CentroCostoDAL
    {
        public List<CatCentroCosto> Listar(bool soloActivos)
        {
            DataTable tabla = AccesoDatos.Consultar(
                "SELECT CentroCostoId, Clave, Descripcion, Activo FROM dbo.CatCentroCosto" +
                (soloActivos ? " WHERE Activo = 1" : string.Empty) + " ORDER BY Clave");
            var lista = new List<CatCentroCosto>();
            foreach (DataRow fila in tabla.Rows)
            {
                lista.Add(new CatCentroCosto
                {
                    CentroCostoId = Fila.Obtener<int>(fila, "CentroCostoId"),
                    Clave = Fila.Obtener<string>(fila, "Clave"),
                    Descripcion = Fila.Obtener<string>(fila, "Descripcion"),
                    Activo = Fila.Obtener<bool>(fila, "Activo")
                });
            }
            return lista;
        }

        public bool ExisteClave(string clave, int excluirId)
        {
            object r = AccesoDatos.Escalar(
                "SELECT COUNT(1) FROM dbo.CatCentroCosto WHERE Clave = @Clave AND CentroCostoId <> @Id",
                AccesoDatos.Parametro("@Clave", clave), AccesoDatos.Parametro("@Id", excluirId));
            return System.Convert.ToInt32(r) > 0;
        }

        public int Insertar(CatCentroCosto c)
        {
            object id = AccesoDatos.Escalar(
                "INSERT INTO dbo.CatCentroCosto (Clave, Descripcion, Activo) VALUES (@Clave, @Descripcion, @Activo); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                AccesoDatos.Parametro("@Clave", c.Clave),
                AccesoDatos.Parametro("@Descripcion", c.Descripcion),
                AccesoDatos.Parametro("@Activo", c.Activo));
            return System.Convert.ToInt32(id);
        }

        public void Actualizar(CatCentroCosto c)
        {
            AccesoDatos.EjecutarComando(
                "UPDATE dbo.CatCentroCosto SET Clave = @Clave, Descripcion = @Descripcion, Activo = @Activo WHERE CentroCostoId = @Id",
                AccesoDatos.Parametro("@Id", c.CentroCostoId),
                AccesoDatos.Parametro("@Clave", c.Clave),
                AccesoDatos.Parametro("@Descripcion", c.Descripcion),
                AccesoDatos.Parametro("@Activo", c.Activo));
        }

        /// <summary>Contratos activos de trabajadores sin baja que usan el centro de costo, en cualquier empresa.</summary>
        public int ContarContratosActivos(int centroCostoId)
        {
            object r = AccesoDatos.Escalar(
                "SELECT COUNT(1) FROM dbo.DocContratoEmpleado c INNER JOIN dbo.CatEmpleado e ON e.EmpleadoId = c.EmpleadoId " +
                "WHERE c.CentroCostoId = @Id AND c.Activo = 1 AND e.Estatus <> 'BAJA'",
                AccesoDatos.Parametro("@Id", centroCostoId));
            return System.Convert.ToInt32(r);
        }

        public void DesactivarLogico(int centroCostoId)
        {
            AccesoDatos.EjecutarComando("UPDATE dbo.CatCentroCosto SET Activo = 0 WHERE CentroCostoId = @Id",
                AccesoDatos.Parametro("@Id", centroCostoId));
        }
    }
}
