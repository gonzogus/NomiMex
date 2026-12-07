using NomiMex.Entidades.Catalogos;
using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace NomiMex.Datos
{
    /// <summary>Acceso a dbo.CatDiaFestivo. Las modificaciones solo revinculan periodos creados sin capturas.</summary>
    public class DiaFestivoDAL
    {
        private const string ConsultaListado =
            "SELECT f.DiaFestivoId, f.EmpresaId, e.RazonSocial AS Empresa, f.Fecha, f.Anio, f.Descripcion, f.Tipo, f.Activo " +
            "FROM dbo.CatDiaFestivo f LEFT JOIN dbo.CatEmpresa e ON e.EmpresaId = f.EmpresaId " +
            "WHERE f.Anio = @Anio AND (f.EmpresaId IS NULL OR f.EmpresaId = @Empresa) " +
            "ORDER BY f.Fecha, f.Tipo";
        private const string CambiarEstadoSql =
            "UPDATE dbo.CatDiaFestivo SET Activo = @Activo OUTPUT INSERTED.EmpresaId AS EmpresaId " +
            "WHERE DiaFestivoId = @Id AND (EmpresaId IS NULL OR EmpresaId = @Empresa)";

        public List<DiaFestivoListado> Listar(int anio, int? empresaId)
        {
            DataTable tabla = AccesoDatos.Consultar(
                ConsultaListado,
                AccesoDatos.Parametro("@Anio", anio),
                AccesoDatos.ParametroEntero("@Empresa", empresaId));

            List<DiaFestivoListado> lista = new List<DiaFestivoListado>();
            foreach (DataRow fila in tabla.Rows)
            {
                lista.Add(new DiaFestivoListado
                {
                    DiaFestivoId = Fila.Obtener<int>(fila, "DiaFestivoId"),
                    EmpresaId = Fila.Obtener<int?>(fila, "EmpresaId"),
                    Empresa = Fila.Obtener<string>(fila, "Empresa"),
                    Fecha = Fila.Obtener<DateTime>(fila, "Fecha"),
                    Anio = Fila.Obtener<int>(fila, "Anio"),
                    Descripcion = Fila.Obtener<string>(fila, "Descripcion"),
                    Tipo = Fila.Obtener<string>(fila, "Tipo"),
                    Activo = Fila.Obtener<bool>(fila, "Activo")
                });
            }
            return lista;
        }

        public int Insertar(CatDiaFestivo f)
        {
            return AccesoDatos.EjecutarEnTransaccion<int>(delegate (SqlConnection cn, SqlTransaction tx)
            {
                object id = AccesoDatos.Escalar(cn, tx,
                    "INSERT INTO dbo.CatDiaFestivo (EmpresaId, Fecha, Descripcion, Tipo, Activo) " +
                    "VALUES (@Empresa, @Fecha, @Descripcion, @Tipo, 1); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    AccesoDatos.ParametroEntero("@Empresa", f.EmpresaId),
                    AccesoDatos.Parametro("@Fecha", f.Fecha.Date),
                    AccesoDatos.Parametro("@Descripcion", f.Descripcion),
                    AccesoDatos.Parametro("@Tipo", f.Tipo));
                Revincular(cn, tx, f.EmpresaId);
                return Convert.ToInt32(id);
            });
        }

        public void CambiarEstado(int diaFestivoId, bool activo, int? empresaId)
        {
            AccesoDatos.EjecutarEnTransaccion(delegate (SqlConnection cn, SqlTransaction tx)
            {
                DataTable alcance = AccesoDatos.Consultar(cn, tx, CambiarEstadoSql,
                    AccesoDatos.Parametro("@Activo", activo),
                    AccesoDatos.Parametro("@Id", diaFestivoId),
                    AccesoDatos.ParametroEntero("@Empresa", empresaId));
                if (alcance.Rows.Count == 0)
                {
                    throw new ExcepcionDatos("El día festivo ya no existe o no pertenece a la empresa seleccionada.", 0, true, null);
                }
                Revincular(cn, tx, Fila.Obtener<int?>(alcance.Rows[0], "EmpresaId"));
            });
        }

        /// <summary>Genera los festivos del Art. 74 LFT del año (idempotente) y devuelve cuántos festivos de ley tiene el año.</summary>
        public int GenerarFestivosLey(int anio)
        {
            return AccesoDatos.EjecutarEnTransaccion<int>(delegate (SqlConnection cn, SqlTransaction tx)
            {
                AccesoDatos.EjecutarSP(cn, tx, "dbo.sp_GenerarDiasFestivosLey", AccesoDatos.Parametro("@Anio", anio));
                Revincular(cn, tx, null);
                return Convert.ToInt32(AccesoDatos.Escalar(cn, tx,
                    "SELECT COUNT(1) FROM dbo.CatDiaFestivo WHERE Anio = @Anio AND Tipo = 'LEY'",
                    AccesoDatos.Parametro("@Anio", anio)));
            });
        }

        private static void Revincular(SqlConnection cn, SqlTransaction tx, int? empresaId)
        {
            PeriodoDAL.VincularFestivosSinCapturas(cn, tx, empresaId, null, null);
        }
    }
}
