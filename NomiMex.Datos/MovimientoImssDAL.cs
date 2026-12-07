using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;
using System.Data;

namespace NomiMex.Datos
{
    /// <summary>
    /// Movimientos afiliatorios IMSS (DocMovimientoIMSS). Se detectan a partir de contratos (alta/reingreso),
    /// del historial salarial (modificación de SBC) y de las bajas registradas; la detección es idempotente.
    /// </summary>
    public class MovimientoImssDAL
    {
        // SBC vigente a la fecha del movimiento: historial salarial y, en su defecto, datos IMSS del trabajador.
        private const string SbcVigente =
            "COALESCE((SELECT TOP 1 h.SBC FROM dbo.HistEmpleadoSalario h WHERE h.EmpleadoId = {0}.EmpleadoId " +
            "AND h.FechaEfectiva <= {1} ORDER BY h.FechaEfectiva DESC, h.SalarioHistId DESC), " +
            "(SELECT i.SBC FROM dbo.CatEmpleadoDatosIMSS i WHERE i.EmpleadoId = {0}.EmpleadoId))";

        private static readonly string Detectar =
            "IF NOT EXISTS (SELECT 1 FROM dbo.CatEmpresa WHERE EmpresaId=@Empresa) THROW 51050, N'La empresa no existe.', 1; " +
            "DECLARE @Nuevos TABLE (EmpleadoId int, Tipo nvarchar(20), Fecha date, SBC decimal(18,4), Obs nvarchar(300)); " +
            // Alta: primer contrato del trabajador. Reingreso: primer contrato posterior a una baja registrada.
            "INSERT INTO @Nuevos " +
            "SELECT c.EmpleadoId, CASE WHEN ub.FechaBaja IS NULL THEN 'ALTA' ELSE 'REINGRESO' END, c.FechaInicio, " +
            string.Format(SbcVigente, "c", "c.FechaInicio") + ", N'Detectado del contrato' " +
            "FROM dbo.DocContratoEmpleado c INNER JOIN dbo.CatEmpleado e ON e.EmpleadoId = c.EmpleadoId AND e.EmpresaId = @Empresa " +
            "OUTER APPLY (SELECT MAX(b.FechaBaja) AS FechaBaja FROM dbo.DocEmpleadoBaja b WHERE b.EmpleadoId = c.EmpleadoId AND b.FechaBaja < c.FechaInicio) ub " +
            "WHERE c.FechaInicio >= @Desde " +
            "AND NOT EXISTS (SELECT 1 FROM dbo.DocContratoEmpleado p WHERE p.EmpleadoId = c.EmpleadoId " +
            "    AND (p.FechaInicio < c.FechaInicio OR (p.FechaInicio = c.FechaInicio AND p.EmpleadoContratoId < c.EmpleadoContratoId)) " +
            "    AND (ub.FechaBaja IS NULL OR p.FechaInicio > ub.FechaBaja)); " +
            // Modificación: registro salarial cuyo SBC difiere del registro anterior y no coincide con un alta.
            "INSERT INTO @Nuevos " +
            "SELECT h.EmpleadoId, 'MODIFICACION_SBC', h.FechaEfectiva, h.SBC, LEFT(N'Cambio de SBC: ' + ISNULL(h.MotivoCambio, N''), 300) " +
            "FROM dbo.HistEmpleadoSalario h INNER JOIN dbo.CatEmpleado e ON e.EmpleadoId = h.EmpleadoId AND e.EmpresaId = @Empresa " +
            "CROSS APPLY (SELECT TOP 1 a.SBC FROM dbo.HistEmpleadoSalario a WHERE a.EmpleadoId = h.EmpleadoId " +
            "    AND (a.FechaEfectiva < h.FechaEfectiva OR (a.FechaEfectiva = h.FechaEfectiva AND a.SalarioHistId < h.SalarioHistId)) " +
            "    ORDER BY a.FechaEfectiva DESC, a.SalarioHistId DESC) ant " +
            "WHERE h.FechaEfectiva >= @Desde AND ant.SBC <> h.SBC " +
            "AND NOT EXISTS (SELECT 1 FROM dbo.HistEmpleadoSalario z WHERE z.EmpleadoId = h.EmpleadoId AND z.FechaEfectiva = h.FechaEfectiva AND z.SalarioHistId > h.SalarioHistId) " +
            "AND NOT EXISTS (SELECT 1 FROM @Nuevos n WHERE n.EmpleadoId = h.EmpleadoId AND n.Fecha = h.FechaEfectiva) " +
            "AND NOT EXISTS (SELECT 1 FROM dbo.DocMovimientoIMSS m WHERE m.EmpleadoId = h.EmpleadoId AND m.FechaMovimiento = h.FechaEfectiva " +
            "    AND m.TipoMovimiento IN ('ALTA','REINGRESO')); " +
            // Baja: cada baja registrada con el último SBC vigente.
            "INSERT INTO @Nuevos " +
            "SELECT b.EmpleadoId, 'BAJA', b.FechaBaja, " + string.Format(SbcVigente, "b", "b.FechaBaja") + ", LEFT(N'Baja ' + b.TipoBaja, 300) " +
            "FROM dbo.DocEmpleadoBaja b INNER JOIN dbo.CatEmpleado e ON e.EmpleadoId = b.EmpleadoId AND e.EmpresaId = @Empresa " +
            "WHERE b.FechaBaja >= @Desde; " +
            "INSERT INTO dbo.DocMovimientoIMSS (EmpleadoId, TipoMovimiento, FechaMovimiento, SBCReportado, Observaciones) " +
            "SELECT n.EmpleadoId, n.Tipo, n.Fecha, n.SBC, n.Obs FROM @Nuevos n " +
            "WHERE n.SBC > 0 AND NOT EXISTS (SELECT 1 FROM dbo.DocMovimientoIMSS m WITH (UPDLOCK,HOLDLOCK) " +
            "    WHERE m.EmpleadoId = n.EmpleadoId AND m.TipoMovimiento = n.Tipo AND m.FechaMovimiento = n.Fecha); " +
            "DECLARE @Insertados int = @@ROWCOUNT; " +
            "DECLARE @SinSbc int = (SELECT COUNT(*) FROM @Nuevos n WHERE ISNULL(n.SBC, 0) <= 0 AND NOT EXISTS (SELECT 1 FROM dbo.DocMovimientoIMSS m " +
            "    WHERE m.EmpleadoId = n.EmpleadoId AND m.TipoMovimiento = n.Tipo AND m.FechaMovimiento = n.Fecha)); " +
            "IF @Insertados > 0 INSERT INTO dbo.LogSistema (Nivel, Modulo, Mensaje, IdUsuario) VALUES ('INFO', 'IMSS', " +
            "    LEFT(CONCAT(@Insertados, N' movimiento(s) IMSS detectados desde ', CONVERT(nvarchar(10), @Desde, 23), N' por ', @Usuario), 1000), @UsuarioId); " +
            "SELECT @Insertados AS Insertados, @SinSbc AS SinSbc;";

        private const string CambiarEstatusSql =
            "DECLARE @Actual nvarchar(20) = (SELECT m.EstatusEnvio FROM dbo.DocMovimientoIMSS m WITH (UPDLOCK,HOLDLOCK) " +
            "    INNER JOIN dbo.CatEmpleado e ON e.EmpleadoId = m.EmpleadoId WHERE m.MovimientoIMSSId=@Id AND e.EmpresaId=@Empresa); " +
            "IF @Actual IS NULL THROW 51051, N'El movimiento IMSS no existe en la empresa activa.', 1; " +
            "IF NOT ((@Actual='PENDIENTE' AND @Nuevo='ENVIADO') OR (@Actual='ENVIADO' AND @Nuevo IN ('ACEPTADO','RECHAZADO')) " +
            "    OR (@Actual='RECHAZADO' AND @Nuevo='PENDIENTE')) " +
            "    THROW 51052, N'La transición de estatus del movimiento IMSS no es válida.', 1; " +
            "UPDATE dbo.DocMovimientoIMSS SET EstatusEnvio=@Nuevo, FolioLoteIDSE=COALESCE(@Folio, FolioLoteIDSE), " +
            "    Observaciones=COALESCE(@Obs, Observaciones) WHERE MovimientoIMSSId=@Id; " +
            "INSERT INTO dbo.LogSistema (Nivel, Modulo, Mensaje, IdUsuario) VALUES ('INFO', 'IMSS', " +
            "    LEFT(CONCAT(N'Movimiento ', @Id, N': ', @Actual, N' -> ', @Nuevo, N' por ', @Usuario), 1000), @UsuarioId);";

        public int[] DetectarPendientes(int empresaId, DateTime desde, string usuario, int? usuarioId)
        {
            DataTable t = AccesoDatos.EjecutarEnTransaccion((cn, tx) => AccesoDatos.Consultar(cn, tx, Detectar,
                AccesoDatos.Parametro("@Empresa", empresaId),
                AccesoDatos.Parametro("@Desde", desde.Date),
                AccesoDatos.Parametro("@Usuario", usuario ?? ""),
                AccesoDatos.ParametroEntero("@UsuarioId", usuarioId)));
            return new[] { Fila.Obtener<int>(t.Rows[0], "Insertados"), Fila.Obtener<int>(t.Rows[0], "SinSbc") };
        }

        public List<MovimientoImss> Listar(int empresaId, DateTime desde, DateTime hasta, string estatus)
        {
            DataTable tabla = AccesoDatos.Consultar(
                "SELECT m.MovimientoIMSSId, m.EmpleadoId, e.NumeroEmpleado, e.ApellidoPaterno, e.ApellidoMaterno, e.Nombres, " +
                "i.NSS, f.CURP, emp.RegistroPatronal, tc.Clave AS TipoContratoSat, " +
                "(SELECT TOP 1 b.TipoBaja FROM dbo.DocEmpleadoBaja b WHERE b.EmpleadoId = m.EmpleadoId AND b.FechaBaja = m.FechaMovimiento) AS TipoBaja, " +
                "m.TipoMovimiento, m.FechaMovimiento, m.SBCReportado, m.FolioLoteIDSE, m.EstatusEnvio, m.Observaciones, m.FechaRegistro " +
                "FROM dbo.DocMovimientoIMSS m INNER JOIN dbo.CatEmpleado e ON e.EmpleadoId = m.EmpleadoId " +
                "INNER JOIN dbo.CatEmpresa emp ON emp.EmpresaId = e.EmpresaId " +
                "LEFT JOIN dbo.CatEmpleadoDatosIMSS i ON i.EmpleadoId = e.EmpleadoId " +
                "LEFT JOIN dbo.CatEmpleadoDatosFiscales f ON f.EmpleadoId = e.EmpleadoId " +
                "OUTER APPLY (SELECT TOP 1 c.TipoContratoId FROM dbo.DocContratoEmpleado c WHERE c.EmpleadoId = m.EmpleadoId " +
                "    AND c.FechaInicio <= m.FechaMovimiento ORDER BY c.FechaInicio DESC, c.EmpleadoContratoId DESC) ct " +
                "LEFT JOIN dbo.CatSatTipoContrato tc ON tc.TipoContratoId = ct.TipoContratoId " +
                "WHERE e.EmpresaId = @Empresa AND m.FechaMovimiento BETWEEN @Desde AND @Hasta " +
                "AND (@Estatus IS NULL OR m.EstatusEnvio = @Estatus) " +
                "ORDER BY m.FechaMovimiento, m.MovimientoIMSSId",
                AccesoDatos.Parametro("@Empresa", empresaId), AccesoDatos.Parametro("@Desde", desde.Date),
                AccesoDatos.Parametro("@Hasta", hasta.Date), AccesoDatos.Parametro("@Estatus", (object)estatus ?? DBNull.Value));
            var lista = new List<MovimientoImss>();
            foreach (DataRow f in tabla.Rows)
                lista.Add(new MovimientoImss
                {
                    MovimientoIMSSId = Fila.Obtener<int>(f, "MovimientoIMSSId"),
                    EmpleadoId = Fila.Obtener<int>(f, "EmpleadoId"),
                    NumeroEmpleado = Fila.Obtener<string>(f, "NumeroEmpleado"),
                    ApellidoPaterno = Fila.Obtener<string>(f, "ApellidoPaterno"),
                    ApellidoMaterno = Fila.Obtener<string>(f, "ApellidoMaterno"),
                    Nombres = Fila.Obtener<string>(f, "Nombres"),
                    NSS = Fila.Obtener<string>(f, "NSS"),
                    CURP = Fila.Obtener<string>(f, "CURP"),
                    RegistroPatronal = Fila.Obtener<string>(f, "RegistroPatronal"),
                    TipoContratoSat = Fila.Obtener<string>(f, "TipoContratoSat"),
                    TipoBaja = Fila.Obtener<string>(f, "TipoBaja"),
                    TipoMovimiento = Fila.Obtener<string>(f, "TipoMovimiento"),
                    FechaMovimiento = Fila.Obtener<DateTime>(f, "FechaMovimiento"),
                    SBCReportado = Fila.Obtener<decimal>(f, "SBCReportado"),
                    FolioLoteIDSE = Fila.Obtener<string>(f, "FolioLoteIDSE"),
                    EstatusEnvio = Fila.Obtener<string>(f, "EstatusEnvio"),
                    Observaciones = Fila.Obtener<string>(f, "Observaciones"),
                    FechaRegistro = Fila.Obtener<DateTime>(f, "FechaRegistro")
                });
            return lista;
        }

        public void CambiarEstatus(int empresaId, IEnumerable<int> ids, string nuevo, string folio, string observaciones,
            string usuario, int? usuarioId)
        {
            AccesoDatos.EjecutarEnTransaccion((cn, tx) =>
            {
                foreach (int id in ids)
                    AccesoDatos.EjecutarComando(cn, tx, CambiarEstatusSql,
                        AccesoDatos.Parametro("@Empresa", empresaId),
                        AccesoDatos.Parametro("@Id", id),
                        AccesoDatos.Parametro("@Nuevo", nuevo),
                        AccesoDatos.Parametro("@Folio", string.IsNullOrWhiteSpace(folio) ? (object)DBNull.Value : folio.Trim()),
                        AccesoDatos.Parametro("@Obs", string.IsNullOrWhiteSpace(observaciones) ? (object)DBNull.Value : observaciones.Trim()),
                        AccesoDatos.Parametro("@Usuario", usuario ?? ""),
                        AccesoDatos.ParametroEntero("@UsuarioId", usuarioId));
            });
        }
    }
}
