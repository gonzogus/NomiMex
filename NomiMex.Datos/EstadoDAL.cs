using NomiMex.Entidades.Catalogos;
using System;
using System.Collections.Generic;
using System.Data;

namespace NomiMex.Datos
{
    /// <summary>Acceso de solo lectura a dbo.CatSatEstado (catálogo oficial SAT c_Estado).</summary>
    public class EstadoDAL
    {
        public List<CatSatEstado> Listar(bool soloActivos, string clavePais = "MEX")
        {
            string sql = "SELECT Clave, ClavePais, Descripcion, FechaInicioVigencia, FechaFinVigencia, Activo " +
                         "FROM dbo.CatSatEstado " +
                         "WHERE ClavePais = @ClavePais" +
                         (soloActivos ? " AND Activo = 1" : string.Empty) +
                         " ORDER BY Descripcion";

            DataTable tabla = AccesoDatos.Consultar(sql, AccesoDatos.Parametro("@ClavePais", clavePais));
            List<CatSatEstado> lista = new List<CatSatEstado>();

            foreach (DataRow fila in tabla.Rows)
            {
                lista.Add(new CatSatEstado
                {
                    Clave = Fila.Obtener<string>(fila, "Clave"),
                    ClavePais = Fila.Obtener<string>(fila, "ClavePais"),
                    Descripcion = Fila.Obtener<string>(fila, "Descripcion"),
                    FechaInicioVigencia = Fila.Obtener<DateTime>(fila, "FechaInicioVigencia"),
                    FechaFinVigencia = Fila.Obtener<DateTime?>(fila, "FechaFinVigencia"),
                    Activo = Fila.Obtener<bool>(fila, "Activo")
                });
            }

            return lista;
        }

        public bool Existe(string clave, string clavePais = "MEX")
        {
            object r = AccesoDatos.Escalar(
                "SELECT COUNT(1) FROM dbo.CatSatEstado WHERE Clave = @Clave AND ClavePais = @ClavePais",
                AccesoDatos.Parametro("@Clave", clave),
                AccesoDatos.Parametro("@ClavePais", clavePais));

            return Convert.ToInt32(r) > 0;
        }
    }
}
