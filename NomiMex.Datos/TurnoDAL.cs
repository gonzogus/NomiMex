using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using NomiMex.Entidades.Catalogos;
using NomiMex.Entidades.Vistas;

namespace NomiMex.Datos
{
    public class TurnoDAL
    {
        public List<CatTurno> Listar()
        {
            DataTable tabla = AccesoDatos.Consultar(
                "SELECT TurnoId, Descripcion, Horas, TipoJornadaId, PeriodicidadPagoId, HoraInicio, HoraFin, Activo " +
                "FROM dbo.CatTurno ORDER BY Descripcion, TurnoId");
            var turnos = new List<CatTurno>();
            foreach (DataRow f in tabla.Rows)
            {
                turnos.Add(new CatTurno
                {
                    TurnoId = Fila.Obtener<int>(f, "TurnoId"),
                    Descripcion = Fila.Obtener<string>(f, "Descripcion"),
                    Horas = Fila.Obtener<decimal>(f, "Horas"),
                    TipoJornadaId = Fila.Obtener<int?>(f, "TipoJornadaId"),
                    PeriodicidadPagoId = Fila.Obtener<int?>(f, "PeriodicidadPagoId"),
                    HoraInicio = f.IsNull("HoraInicio") ? (TimeSpan?)null : (TimeSpan)f["HoraInicio"],
                    HoraFin = f.IsNull("HoraFin") ? (TimeSpan?)null : (TimeSpan)f["HoraFin"],
                    Activo = Fila.Obtener<bool>(f, "Activo")
                });
            }
            return turnos;
        }

        public List<ItemCatalogo> ListarJornadas()
        {
            return ListarOpciones("SELECT TipoJornadaId AS Id, Clave, Descripcion, Activo FROM dbo.CatSatTipoJornada ORDER BY Clave");
        }

        public List<ItemCatalogo> ListarPeriodicidades()
        {
            return ListarOpciones("SELECT PeriodicidadPagoId AS Id, Clave, Descripcion, Activo FROM dbo.CatSatPeriodicidadPago ORDER BY Clave");
        }

        private static List<ItemCatalogo> ListarOpciones(string sql)
        {
            var opciones = new List<ItemCatalogo>();
            foreach (DataRow fila in AccesoDatos.Consultar(sql).Rows)
                opciones.Add(new ItemCatalogo
                {
                    Id = Fila.Obtener<int>(fila, "Id"),
                    Clave = Fila.Obtener<string>(fila, "Clave"),
                    Descripcion = Fila.Obtener<string>(fila, "Descripcion") +
                        (Fila.Obtener<bool>(fila, "Activo") ? "" : " (inactivo)")
                });
            return opciones;
        }

        public int Guardar(CatTurno turno)
        {
            return AccesoDatos.EjecutarEnTransaccion((SqlConnection cn, SqlTransaction tx) =>
            {
                SqlParameter[] parametros =
                {
                    AccesoDatos.Parametro("@Id", turno.TurnoId),
                    AccesoDatos.Parametro("@Descripcion", turno.Descripcion),
                    AccesoDatos.ParametroDecimal("@Horas", turno.Horas, 4, 2),
                    AccesoDatos.ParametroEntero("@Jornada", turno.TipoJornadaId),
                    AccesoDatos.ParametroEntero("@Periodicidad", turno.PeriodicidadPagoId),
                    new SqlParameter("@Inicio", SqlDbType.Time) { Value = (object)turno.HoraInicio ?? DBNull.Value },
                    new SqlParameter("@Fin", SqlDbType.Time) { Value = (object)turno.HoraFin ?? DBNull.Value },
                    AccesoDatos.Parametro("@Activo", turno.Activo)
                };
                const string sql = @"
                    IF @Id = 0
                    BEGIN
                        INSERT dbo.CatTurno (Descripcion, Horas, TipoJornadaId, PeriodicidadPagoId, HoraInicio, HoraFin, Activo)
                        VALUES (@Descripcion, @Horas, @Jornada, @Periodicidad, @Inicio, @Fin, @Activo);
                        SELECT CAST(SCOPE_IDENTITY() AS INT);
                    END
                    ELSE
                    BEGIN
                        IF NOT EXISTS (SELECT 1 FROM dbo.CatTurno WITH (UPDLOCK, HOLDLOCK) WHERE TurnoId = @Id)
                            THROW 51131, 'El turno seleccionado ya no existe.', 1;
                        IF @Activo = 0 AND EXISTS (SELECT 1 FROM dbo.CatEmpleado WHERE TurnoId = @Id AND Estatus <> 'BAJA')
                            THROW 51132, 'No se puede desactivar un turno asignado a empleados activos.', 1;
                        IF EXISTS (
                            SELECT 1
                            FROM dbo.CatEmpleado e
                            INNER JOIN dbo.DocContratoEmpleado c ON c.EmpleadoId = e.EmpleadoId AND c.Activo = 1
                            WHERE e.TurnoId = @Id AND e.Estatus <> 'BAJA'
                              AND ((@Jornada IS NOT NULL AND c.TipoJornadaId <> @Jornada)
                                OR (@Periodicidad IS NOT NULL AND c.PeriodicidadPagoId <> @Periodicidad)))
                            THROW 51134, 'El turno no corresponde a la jornada o periodicidad de los contratos activos asignados.', 1;
                        UPDATE dbo.CatTurno
                        SET Descripcion = @Descripcion, Horas = @Horas, TipoJornadaId = @Jornada,
                            PeriodicidadPagoId = @Periodicidad, HoraInicio = @Inicio, HoraFin = @Fin, Activo = @Activo
                        WHERE TurnoId = @Id;
                        SELECT @Id;
                    END";
                return Convert.ToInt32(AccesoDatos.Escalar(cn, tx, sql, parametros));
            });
        }
    }
}
