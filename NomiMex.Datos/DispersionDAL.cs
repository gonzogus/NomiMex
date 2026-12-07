using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;
using System.Data;

namespace NomiMex.Datos
{
    /// <summary>
    /// Lotes de dispersión bancaria (DocDispersionBancaria/DocDispersionDetalle). Solo se dispersan recibos autorizados o
    /// timbrados, con neto positivo y cuenta CLABE activa de transferencia (forma de pago 03 o sin definir) con dígito
    /// verificador correcto y del banco registrado.
    /// </summary>
    public class DispersionDAL
    {
        private const string Candidatos =
            "SELECT r.ReciboId, r.EmpleadoId, e.NumeroEmpleado, " +
            "CONCAT(e.ApellidoPaterno, ' ', ISNULL(e.ApellidoMaterno + ' ', ''), e.Nombres) AS NombreEmpleado, f.RFC, " +
            "c.CLABE, b.Clave AS BancoClave, b.Descripcion AS Banco, ISNULL(c.ClaveFormaPago, '03') AS FormaPago, r.NetoPagar, " +
            "CASE WHEN r.Estatus NOT IN ('AUTORIZADO','TIMBRADO') THEN N'Recibo no autorizado' " +
            "     WHEN r.NetoPagar <= 0 THEN N'Neto sin importe a pagar' " +
            "     WHEN c.CLABE IS NULL THEN N'Sin cuenta CLABE activa' " +
            "     WHEN ISNULL(c.ClaveFormaPago, '03') NOT IN ('03','99') THEN N'Forma de pago distinta a transferencia' " +
            "     WHEN c.CLABE LIKE '%[^0-9]%' OR LEN(c.CLABE) <> 18 OR v.Suma IS NULL " +
            "          OR (10 - v.Suma % 10) % 10 <> TRY_CAST(RIGHT(c.CLABE, 1) AS int) THEN N'CLABE con dígito verificador inválido' " +
            "     WHEN LEFT(c.CLABE, 3) <> ISNULL(b.Clave, LEFT(c.CLABE, 3)) THEN N'La CLABE no corresponde al banco registrado' " +
            "     ELSE NULL END AS Motivo " +
            "FROM dbo.DocReciboNomina r " +
            "INNER JOIN dbo.CatEmpleado e ON e.EmpleadoId = r.EmpleadoId " +
            "LEFT JOIN dbo.CatEmpleadoDatosFiscales f ON f.EmpleadoId = e.EmpleadoId " +
            "OUTER APPLY (SELECT TOP 1 x.CLABE, x.BancoId, x.ClaveFormaPago FROM dbo.CatEmpleadoBancoCuenta x " +
            "             WHERE x.EmpleadoId = r.EmpleadoId AND x.Activa = 1 ORDER BY x.BancoCuentaId DESC) c " +
            "LEFT JOIN dbo.CatSatBanco b ON b.BancoId = c.BancoId " +
            // Dígito verificador ABM (pesos 3-7-1, módulo 10), igual que Validador.EsCLABEValida, para que el lote nunca incluya una CLABE inválida
            "OUTER APPLY (SELECT SUM(d.Producto) AS Suma FROM (SELECT (TRY_CAST(SUBSTRING(c.CLABE, n.i, 1) AS int) * " +
            "             CASE n.i % 3 WHEN 1 THEN 3 WHEN 2 THEN 7 ELSE 1 END) % 10 AS Producto " +
            "             FROM (VALUES (1),(2),(3),(4),(5),(6),(7),(8),(9),(10),(11),(12),(13),(14),(15),(16),(17)) n(i)) d) v " +
            "WHERE r.PeriodoId = @Periodo AND r.Estatus NOT IN ('CANCELADO','PRERECIBO') ";

        private const string Generar =
            "IF NOT EXISTS (SELECT 1 FROM dbo.ProcPeriodoNomina WITH (UPDLOCK,HOLDLOCK) WHERE PeriodoId=@Periodo AND EmpresaId=@Empresa) " +
            "    THROW 51040, N'El periodo no corresponde a la empresa activa.', 1; " +
            "IF NOT EXISTS (SELECT 1 FROM dbo.ProcPeriodoNomina WHERE PeriodoId=@Periodo AND Estatus IN ('AUTORIZADO','CERRADO','TIMBRADO')) " +
            "    THROW 51041, N'Solo se dispersan periodos autorizados, cerrados o timbrados.', 1; " +
            "IF EXISTS (SELECT 1 FROM dbo.DocDispersionBancaria WITH (UPDLOCK,HOLDLOCK) WHERE PeriodoId=@Periodo AND Estatus<>'CANCELADO') " +
            "    THROW 51042, N'El periodo ya tiene un lote de dispersión vigente. Cancélelo antes de generar otro.', 1; " +
            "DECLARE @Det TABLE (ReciboId int, EmpleadoId int, CLABE char(18), Monto decimal(18,2)); " +
            "INSERT INTO @Det SELECT q.ReciboId, q.EmpleadoId, q.CLABE, q.NetoPagar FROM (" + Candidatos + ") q WHERE q.Motivo IS NULL; " +
            "IF NOT EXISTS (SELECT 1 FROM @Det) THROW 51043, N'No hay recibos con cuenta CLABE válida para dispersar.', 1; " +
            "INSERT INTO dbo.DocDispersionBancaria (EmpresaId, PeriodoId, BancoEmisorId, TotalRegistros, MontoTotal, NombreArchivo) " +
            "SELECT @Empresa, @Periodo, @Banco, COUNT(*), SUM(Monto), @Archivo FROM @Det; " +
            "DECLARE @Id int = SCOPE_IDENTITY(); " +
            "INSERT INTO dbo.DocDispersionDetalle (DispersionId, ReciboId, EmpleadoId, CLABE, MontoTransferir) " +
            "SELECT @Id, ReciboId, EmpleadoId, CLABE, Monto FROM @Det; " +
            "INSERT INTO dbo.LogSistema (Nivel, Modulo, Mensaje, IdUsuario) VALUES ('INFO', 'DISPERSION', " +
            "    LEFT(CONCAT(N'Lote ', @Id, N' generado para el periodo ', @Periodo, N' por ', @Usuario), 1000), @UsuarioId); " +
            "SELECT @Id;";

        private const string CambiarEstatusSql =
            "DECLARE @Actual nvarchar(20) = (SELECT d.Estatus FROM dbo.DocDispersionBancaria d WITH (UPDLOCK,HOLDLOCK) " +
            "    WHERE d.DispersionId=@Id AND d.EmpresaId=@Empresa); " +
            "IF @Actual IS NULL THROW 51044, N'El lote de dispersión no existe en la empresa activa.', 1; " +
            "IF NOT ((@Actual='GENERADO' AND @Nuevo IN ('ENVIADO','CANCELADO')) OR (@Actual='ENVIADO' AND @Nuevo IN ('APLICADO','CANCELADO'))) " +
            "    THROW 51045, N'La transición de estatus del lote no es válida.', 1; " +
            "UPDATE dbo.DocDispersionBancaria SET Estatus=@Nuevo WHERE DispersionId=@Id; " +
            "IF @Nuevo='APLICADO' UPDATE dbo.DocDispersionDetalle SET EstatusPago='PAGADO' WHERE DispersionId=@Id AND EstatusPago='PENDIENTE'; " +
            "INSERT INTO dbo.LogSistema (Nivel, Modulo, Mensaje, IdUsuario) VALUES ('INFO', 'DISPERSION', " +
            "    LEFT(CONCAT(N'Lote ', @Id, N': ', @Actual, N' -> ', @Nuevo, N' por ', @Usuario), 1000), @UsuarioId);";

        public List<DispersionRenglon> Previsualizar(int periodoId)
        {
            DataTable tabla = AccesoDatos.Consultar(Candidatos + "ORDER BY e.ApellidoPaterno, e.ApellidoMaterno, e.Nombres, r.ReciboId",
                AccesoDatos.Parametro("@Periodo", periodoId));
            var lista = new List<DispersionRenglon>();
            foreach (DataRow f in tabla.Rows) lista.Add(Mapear(f));
            return lista;
        }

        public int GenerarLote(int empresaId, int periodoId, int? bancoEmisorId, string nombreArchivo, string usuario, int? usuarioId)
        {
            object id = AccesoDatos.EjecutarEnTransaccion((cn, tx) => AccesoDatos.Escalar(cn, tx, Generar,
                AccesoDatos.Parametro("@Empresa", empresaId),
                AccesoDatos.Parametro("@Periodo", periodoId),
                AccesoDatos.ParametroEntero("@Banco", bancoEmisorId),
                AccesoDatos.Parametro("@Archivo", (object)nombreArchivo ?? DBNull.Value),
                AccesoDatos.Parametro("@Usuario", usuario ?? ""),
                AccesoDatos.ParametroEntero("@UsuarioId", usuarioId)));
            return Convert.ToInt32(id);
        }

        public void CambiarEstatus(int empresaId, int dispersionId, string nuevo, string usuario, int? usuarioId)
        {
            AccesoDatos.EjecutarEnTransaccion((cn, tx) => AccesoDatos.EjecutarComando(cn, tx, CambiarEstatusSql,
                AccesoDatos.Parametro("@Empresa", empresaId),
                AccesoDatos.Parametro("@Id", dispersionId),
                AccesoDatos.Parametro("@Nuevo", nuevo),
                AccesoDatos.Parametro("@Usuario", usuario ?? ""),
                AccesoDatos.ParametroEntero("@UsuarioId", usuarioId)));
        }

        public List<DispersionLote> ListarLotes(int periodoId)
        {
            DataTable tabla = AccesoDatos.Consultar(
                "SELECT d.DispersionId, d.PeriodoId, d.BancoEmisorId, b.Descripcion AS BancoEmisor, d.FechaGeneracion, " +
                "d.TotalRegistros, d.MontoTotal, d.NombreArchivo, d.Estatus FROM dbo.DocDispersionBancaria d " +
                "LEFT JOIN dbo.CatSatBanco b ON b.BancoId = d.BancoEmisorId WHERE d.PeriodoId = @Periodo ORDER BY d.DispersionId DESC",
                AccesoDatos.Parametro("@Periodo", periodoId));
            var lista = new List<DispersionLote>();
            foreach (DataRow f in tabla.Rows)
                lista.Add(new DispersionLote
                {
                    DispersionId = Fila.Obtener<int>(f, "DispersionId"),
                    PeriodoId = Fila.Obtener<int>(f, "PeriodoId"),
                    BancoEmisorId = Fila.Obtener<int?>(f, "BancoEmisorId"),
                    BancoEmisor = Fila.Obtener<string>(f, "BancoEmisor"),
                    FechaGeneracion = Fila.Obtener<DateTime>(f, "FechaGeneracion"),
                    TotalRegistros = Fila.Obtener<int>(f, "TotalRegistros"),
                    MontoTotal = Fila.Obtener<decimal>(f, "MontoTotal"),
                    NombreArchivo = Fila.Obtener<string>(f, "NombreArchivo"),
                    Estatus = Fila.Obtener<string>(f, "Estatus")
                });
            return lista;
        }

        public List<DispersionRenglon> DetalleLote(int empresaId, int dispersionId)
        {
            DataTable tabla = AccesoDatos.Consultar(
                "SELECT d.ReciboId, d.EmpleadoId, e.NumeroEmpleado, " +
                "CONCAT(e.ApellidoPaterno, ' ', ISNULL(e.ApellidoMaterno + ' ', ''), e.Nombres) AS NombreEmpleado, f.RFC, " +
                "d.CLABE, b.Clave AS BancoClave, b.Descripcion AS Banco, '03' AS FormaPago, d.MontoTransferir AS NetoPagar, " +
                "d.EstatusPago, CAST(NULL AS nvarchar(100)) AS Motivo " +
                "FROM dbo.DocDispersionDetalle d INNER JOIN dbo.DocDispersionBancaria h ON h.DispersionId = d.DispersionId " +
                "INNER JOIN dbo.CatEmpleado e ON e.EmpleadoId = d.EmpleadoId " +
                "LEFT JOIN dbo.CatEmpleadoDatosFiscales f ON f.EmpleadoId = e.EmpleadoId " +
                "LEFT JOIN dbo.CatSatBanco b ON b.Clave = LEFT(d.CLABE, 3) AND b.Activo = 1 " +
                "WHERE d.DispersionId = @Id AND h.EmpresaId = @Empresa ORDER BY e.ApellidoPaterno, e.ApellidoMaterno, e.Nombres, d.DispersionDetId",
                AccesoDatos.Parametro("@Id", dispersionId), AccesoDatos.Parametro("@Empresa", empresaId));
            var lista = new List<DispersionRenglon>();
            foreach (DataRow f in tabla.Rows) lista.Add(Mapear(f));
            return lista;
        }

        private static DispersionRenglon Mapear(DataRow f)
        {
            return new DispersionRenglon
            {
                ReciboId = Fila.Obtener<int>(f, "ReciboId"),
                EmpleadoId = Fila.Obtener<int>(f, "EmpleadoId"),
                NumeroEmpleado = Fila.Obtener<string>(f, "NumeroEmpleado"),
                NombreEmpleado = Fila.Obtener<string>(f, "NombreEmpleado"),
                RFC = Fila.Obtener<string>(f, "RFC"),
                CLABE = Fila.Obtener<string>(f, "CLABE"),
                BancoClave = Fila.Obtener<string>(f, "BancoClave"),
                Banco = Fila.Obtener<string>(f, "Banco"),
                FormaPago = Fila.Obtener<string>(f, "FormaPago"),
                NetoPagar = Fila.Obtener<decimal>(f, "NetoPagar"),
                EstatusPago = f.Table.Columns.Contains("EstatusPago") ? Fila.Obtener<string>(f, "EstatusPago") : null,
                Motivo = Fila.Obtener<string>(f, "Motivo")
            };
        }
    }
}
