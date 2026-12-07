using NomiMex.Entidades.Bitacoras;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace NomiMex.Datos
{
    /// <summary>Acceso a datos de la bitácora de auditoría y errores (dbo.LogSistema).</summary>
    public class LogSistemaDAL
    {
        /// <summary>Inserta un evento en la bitácora.</summary>
        public void Insertar(LogSistema log)
        {
            AccesoDatos.EjecutarSP("dbo.sp_Log_Insertar",
                AccesoDatos.Parametro("@Nivel", log.Nivel),
                AccesoDatos.Parametro("@Modulo", log.Modulo),
                AccesoDatos.Parametro("@Mensaje", log.Mensaje),
                AccesoDatos.Parametro("@DetalleTecnico", log.DetalleTecnico),
                AccesoDatos.ParametroEntero("@IdUsuario", log.IdUsuario));
        }

        /// <summary>
        /// Consulta la bitácora con filtros opcionales. <paramref name="nivel"/> null o "TODOS"
        /// no restringe por nivel; <paramref name="modulo"/> null no restringe por módulo.
        /// </summary>
        public List<LogSistema> Consultar(DateTime? fechaInicio, DateTime? fechaFin, string nivel, string modulo)
        {
            DataTable tabla = AccesoDatos.Consultar("EXEC dbo.sp_Log_Consultar @FechaInicio, @FechaFin, @Nivel, @Modulo",
                ParametroFecha("@FechaInicio", fechaInicio),
                ParametroFecha("@FechaFin", fechaFin),
                AccesoDatos.Parametro("@Nivel", string.IsNullOrEmpty(nivel) ? null : nivel),
                AccesoDatos.Parametro("@Modulo", string.IsNullOrEmpty(modulo) ? null : modulo));

            List<LogSistema> lista = new List<LogSistema>();
            foreach (DataRow fila in tabla.Rows)
            {
                lista.Add(new LogSistema
                {
                    IdLog = Fila.Obtener<long>(fila, "IdLog"),
                    FechaHora = Fila.Obtener<DateTime>(fila, "FechaHora"),
                    Nivel = Fila.Obtener<string>(fila, "Nivel"),
                    Modulo = Fila.Obtener<string>(fila, "Modulo"),
                    Mensaje = Fila.Obtener<string>(fila, "Mensaje"),
                    DetalleTecnico = Fila.Obtener<string>(fila, "DetalleTecnico"),
                    IdUsuario = fila["IdUsuario"] == DBNull.Value ? (int?)null : Fila.Obtener<int>(fila, "IdUsuario"),
                    NombreUsuario = Fila.Obtener<string>(fila, "NombreUsuario")
                });
            }
            return lista;
        }

        /// <summary>Elimina los registros anteriores a <paramref name="diasRetencion"/> días. Devuelve cuántos se eliminaron.</summary>
        public int Depurar(int diasRetencion)
        {
            SqlParameter eliminados = AccesoDatos.ParametroSalida("@Eliminados", SqlDbType.Int, 0);

            AccesoDatos.EjecutarSP("dbo.sp_Log_Depurar",
                AccesoDatos.Parametro("@DiasRetencion", diasRetencion),
                eliminados);

            return eliminados.Value == DBNull.Value ? 0 : (int)eliminados.Value;
        }

        private static SqlParameter ParametroFecha(string nombre, DateTime? valor)
        {
            SqlParameter p = new SqlParameter(nombre, SqlDbType.DateTime);
            p.Value = valor.HasValue ? (object)valor.Value : DBNull.Value;
            return p;
        }

        /// <summary>Módulos distintos registrados en la bitácora, para el filtro de consulta.</summary>
        public List<string> ListarModulos()
        {
            DataTable tabla = AccesoDatos.Consultar(
                "SELECT DISTINCT Modulo FROM dbo.LogSistema WHERE Modulo IS NOT NULL AND Modulo <> N'' ORDER BY Modulo");
            List<string> lista = new List<string>();
            foreach (DataRow fila in tabla.Rows) lista.Add(Fila.Obtener<string>(fila, "Modulo"));
            return lista;
        }

        /// <summary>
        /// Consulta la bitácora de accesos (dbo.LogAuth) entre dos instantes UTC. <paramref name="usuario"/> busca por nombre de
        /// usuario o en el detalle (los intentos con usuario inexistente solo lo registran ahí).
        /// </summary>
        public List<LogAuthEvento> ConsultarAccesos(DateTime desdeUtc, DateTime hastaUtc, bool soloFallidos, string usuario, int maximo)
        {
            DataTable tabla = AccesoDatos.Consultar(
                "SELECT TOP (@Maximo) a.BitacoraAuthId, a.FechaUtc, a.UsuarioId, u.NombreUsuario, a.Evento, a.Exitoso, a.Detalle, " +
                "a.IpOrigen, a.UserAgent FROM dbo.LogAuth a LEFT JOIN dbo.CatUsuario u ON u.UsuarioId = a.UsuarioId " +
                "WHERE a.FechaUtc >= @Desde AND a.FechaUtc < @Hasta AND (@SoloFallidos = 0 OR a.Exitoso = 0) " +
                "AND (@Patron IS NULL OR u.NombreUsuario LIKE @Patron OR a.Detalle LIKE @Patron) " +
                "ORDER BY a.FechaUtc DESC, a.BitacoraAuthId DESC",
                AccesoDatos.Parametro("@Maximo", maximo),
                ParametroFecha("@Desde", desdeUtc),
                ParametroFecha("@Hasta", hastaUtc),
                AccesoDatos.Parametro("@SoloFallidos", soloFallidos),
                AccesoDatos.Parametro("@Patron", string.IsNullOrEmpty(usuario) ? (object)DBNull.Value : "%" + EscaparLike(usuario) + "%"));

            List<LogAuthEvento> lista = new List<LogAuthEvento>();
            foreach (DataRow fila in tabla.Rows)
            {
                lista.Add(new LogAuthEvento
                {
                    BitacoraAuthId = Fila.Obtener<int>(fila, "BitacoraAuthId"),
                    FechaHora = DateTime.SpecifyKind(Fila.Obtener<DateTime>(fila, "FechaUtc"), DateTimeKind.Utc).ToLocalTime(),
                    UsuarioId = fila["UsuarioId"] == DBNull.Value ? (int?)null : Fila.Obtener<int>(fila, "UsuarioId"),
                    NombreUsuario = Fila.Obtener<string>(fila, "NombreUsuario"),
                    Evento = Fila.Obtener<string>(fila, "Evento"),
                    Exitoso = Fila.Obtener<bool>(fila, "Exitoso"),
                    Detalle = Fila.Obtener<string>(fila, "Detalle"),
                    IpOrigen = Fila.Obtener<string>(fila, "IpOrigen"),
                    UserAgent = Fila.Obtener<string>(fila, "UserAgent")
                });
            }
            return lista;
        }

        /// <summary>Elimina los eventos de acceso anteriores a <paramref name="diasRetencion"/> días. Devuelve cuántos se eliminaron.</summary>
        public int DepurarAccesos(int diasRetencion)
        {
            object eliminados = AccesoDatos.Escalar(
                "DELETE FROM dbo.LogAuth WHERE FechaUtc < DATEADD(DAY, -@Dias, SYSUTCDATETIME()); SELECT @@ROWCOUNT;",
                AccesoDatos.Parametro("@Dias", diasRetencion));
            return eliminados == null || eliminados == DBNull.Value ? 0 : Convert.ToInt32(eliminados);
        }

        private static string EscaparLike(string texto)
        {
            return texto.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
        }
    }
}
