using NomiMex.Entidades.Catalogos;
using System;
using System.Data;
using System.Data.SqlClient;

namespace NomiMex.Datos
{
    /// <summary>Acceso a datos de los parámetros generales del sistema (dbo.CatParametrosSistema, registro único).</summary>
    public class ParametrosSistemaDAL
    {
        private const string Columnas =
            "IdParametro, RutaRespaldosDefault, RutaExportacionRecibos, RutaArchivosSat, DiasRetencionLogs, ModoTimbradoPruebas, " +
            "PacProveedorNombre, PacRFC, PacEndpointTimbrado, PacEndpointCancelacion, PacUsuario, PacPasswordCifrado, " +
            "CfdiSerieDefault, CfdiFolioSiguiente, SeguridadMaxIntentos, SeguridadMinutosSesion, ZonaHoraria, FechaUltimaModificacion";

        /// <summary>Devuelve los parámetros generales guardados, o null si aún no existen.</summary>
        public CatParametrosSistema Obtener()
        {
            DataTable tabla = AccesoDatos.Consultar(
                "SELECT TOP 1 " + Columnas + " FROM dbo.CatParametrosSistema ORDER BY IdParametro");
            if (tabla.Rows.Count == 0)
            {
                return null;
            }

            DataRow fila = tabla.Rows[0];
            return new CatParametrosSistema
            {
                IdParametro = Fila.Obtener<int>(fila, "IdParametro"),
                RutaRespaldosDefault = Fila.Obtener<string>(fila, "RutaRespaldosDefault"),
                RutaExportacionRecibos = Fila.Obtener<string>(fila, "RutaExportacionRecibos"),
                RutaArchivosSat = Fila.Obtener<string>(fila, "RutaArchivosSat"),
                DiasRetencionLogs = Fila.Obtener<int>(fila, "DiasRetencionLogs"),
                ModoTimbradoPruebas = Fila.Obtener<bool>(fila, "ModoTimbradoPruebas"),
                PacProveedorNombre = Fila.Obtener<string>(fila, "PacProveedorNombre"),
                PacRFC = Fila.Obtener<string>(fila, "PacRFC"),
                PacEndpointTimbrado = Fila.Obtener<string>(fila, "PacEndpointTimbrado"),
                PacEndpointCancelacion = Fila.Obtener<string>(fila, "PacEndpointCancelacion"),
                PacUsuario = Fila.Obtener<string>(fila, "PacUsuario"),
                PacPasswordCifrado = Fila.Obtener<string>(fila, "PacPasswordCifrado"),
                CfdiSerieDefault = Fila.Obtener<string>(fila, "CfdiSerieDefault"),
                CfdiFolioSiguiente = Fila.Obtener<int>(fila, "CfdiFolioSiguiente"),
                SeguridadMaxIntentos = Fila.Obtener<short>(fila, "SeguridadMaxIntentos"),
                SeguridadMinutosSesion = Fila.Obtener<int>(fila, "SeguridadMinutosSesion"),
                ZonaHoraria = Fila.Obtener<string>(fila, "ZonaHoraria"),
                FechaUltimaModificacion = Fila.Obtener<DateTime>(fila, "FechaUltimaModificacion")
            };
        }

        /// <summary>
        /// Inserta o actualiza el registro único de parámetros. PacPasswordCifrado nulo conserva la contraseña almacenada
        /// y CfdiFolioSiguiente nunca retrocede (el folio solo avanza con TomarFolioSiguiente). Devuelve el Id del registro.
        /// </summary>
        public int Guardar(CatParametrosSistema p)
        {
            if (p == null) throw new ArgumentNullException(nameof(p));

            return AccesoDatos.EjecutarEnTransaccion<int>(delegate (SqlConnection cn, SqlTransaction tx)
            {
                object id = AccesoDatos.Escalar(cn, tx,
                    "DECLARE @Id INT = (SELECT TOP 1 IdParametro FROM dbo.CatParametrosSistema WITH (UPDLOCK, HOLDLOCK) ORDER BY IdParametro); " +
                    "IF @Id IS NULL " +
                    "BEGIN " +
                    "  INSERT INTO dbo.CatParametrosSistema (RutaRespaldosDefault, RutaExportacionRecibos, RutaArchivosSat, DiasRetencionLogs, " +
                    "    ModoTimbradoPruebas, PacProveedorNombre, PacRFC, PacEndpointTimbrado, PacEndpointCancelacion, PacUsuario, PacPasswordCifrado, " +
                    "    CfdiSerieDefault, CfdiFolioSiguiente, SeguridadMaxIntentos, SeguridadMinutosSesion, ZonaHoraria) " +
                    "  VALUES (@RutaRespaldos, @RutaRecibos, @RutaSat, @Retencion, @ModoPruebas, @PacNombre, @PacRFC, @PacTimbrado, @PacCancelacion, " +
                    "    @PacUsuario, @PacPassword, @Serie, @Folio, @MaxIntentos, @MinutosSesion, @ZonaHoraria); " +
                    "  SET @Id = CAST(SCOPE_IDENTITY() AS INT); " +
                    "END " +
                    "ELSE " +
                    "  UPDATE dbo.CatParametrosSistema SET RutaRespaldosDefault = @RutaRespaldos, RutaExportacionRecibos = @RutaRecibos, " +
                    "    RutaArchivosSat = @RutaSat, DiasRetencionLogs = @Retencion, ModoTimbradoPruebas = @ModoPruebas, " +
                    "    PacProveedorNombre = @PacNombre, PacRFC = @PacRFC, PacEndpointTimbrado = @PacTimbrado, " +
                    "    PacEndpointCancelacion = @PacCancelacion, PacUsuario = @PacUsuario, " +
                    "    PacPasswordCifrado = COALESCE(@PacPassword, PacPasswordCifrado), CfdiSerieDefault = @Serie, " +
                    "    CfdiFolioSiguiente = CASE WHEN @Folio > CfdiFolioSiguiente THEN @Folio ELSE CfdiFolioSiguiente END, " +
                    "    SeguridadMaxIntentos = @MaxIntentos, SeguridadMinutosSesion = @MinutosSesion, ZonaHoraria = @ZonaHoraria, " +
                    "    FechaUltimaModificacion = SYSUTCDATETIME() " +
                    "  WHERE IdParametro = @Id; " +
                    "SELECT @Id;",
                    AccesoDatos.Parametro("@RutaRespaldos", p.RutaRespaldosDefault),
                    AccesoDatos.Parametro("@RutaRecibos", p.RutaExportacionRecibos),
                    AccesoDatos.Parametro("@RutaSat", p.RutaArchivosSat),
                    AccesoDatos.Parametro("@Retencion", p.DiasRetencionLogs),
                    AccesoDatos.Parametro("@ModoPruebas", p.ModoTimbradoPruebas),
                    AccesoDatos.Parametro("@PacNombre", p.PacProveedorNombre),
                    AccesoDatos.Parametro("@PacRFC", p.PacRFC),
                    AccesoDatos.Parametro("@PacTimbrado", p.PacEndpointTimbrado),
                    AccesoDatos.Parametro("@PacCancelacion", p.PacEndpointCancelacion),
                    AccesoDatos.Parametro("@PacUsuario", p.PacUsuario),
                    new SqlParameter("@PacPassword", SqlDbType.NVarChar, 512) { Value = (object)p.PacPasswordCifrado ?? DBNull.Value },
                    AccesoDatos.Parametro("@Serie", p.CfdiSerieDefault),
                    AccesoDatos.Parametro("@Folio", p.CfdiFolioSiguiente),
                    AccesoDatos.Parametro("@MaxIntentos", p.SeguridadMaxIntentos),
                    AccesoDatos.Parametro("@MinutosSesion", p.SeguridadMinutosSesion),
                    AccesoDatos.Parametro("@ZonaHoraria", p.ZonaHoraria));
                return Convert.ToInt32(id);
            });
        }

        /// <summary>
        /// Reserva de forma atómica el siguiente folio CFDI dentro de la transacción del sellado y devuelve la serie y el folio
        /// asignados. Formato: serie de una letra (A-Z) y folio de seis dígitos AA#### (año de emisión y consecutivo), p. ej. 260001-A.
        /// Al agotar AA9999 continúa con la siguiente letra; cada año nuevo reinicia en AA0001 con la serie A.
        /// Dos sellados concurrentes nunca reciben el mismo folio.
        /// </summary>
        public static void TomarFolioSiguiente(SqlConnection cn, SqlTransaction tx, out string serie, out int folio)
        {
            DataTable t = AccesoDatos.Consultar(cn, tx, SqlTomarFolio, AccesoDatos.Parametro("@Fecha", DateTime.Today));
            if (t.Rows.Count != 1)
            {
                throw new ExcepcionDatos("No están configurados los parámetros del sistema (serie y folio CFDI).");
            }
            serie = Fila.Obtener<string>(t.Rows[0], "Serie");
            folio = Fila.Obtener<int>(t.Rows[0], "Folio");
        }

        private const string SqlTomarFolio =
            "DECLARE @Id int, @Serie nvarchar(25), @Folio int, @Base int = (YEAR(@Fecha) % 100) * 10000; " +
            "SELECT TOP 1 @Id = IdParametro, @Serie = UPPER(LTRIM(RTRIM(CfdiSerieDefault))), @Folio = CfdiFolioSiguiente " +
            "FROM dbo.CatParametrosSistema WITH (UPDLOCK, HOLDLOCK) ORDER BY IdParametro; " +
            "IF @Id IS NULL RETURN; " +
            "IF @Serie = 'Z' AND @Folio = @Base + 10000 THROW 51073, N'Se agotaron los folios del año (serie Z, consecutivo 9999).', 1; " +
            "IF @Serie IS NULL OR @Serie NOT LIKE '[A-Z]' OR LEN(@Serie) <> 1 OR @Folio NOT BETWEEN @Base + 1 AND @Base + 9999 " +
            "    SELECT @Serie = 'A', @Folio = @Base + 1; " +
            "DECLARE @SerieSig nvarchar(25) = @Serie, @FolioSig int = @Folio + 1; " +
            "IF @Folio = @Base + 9999 AND @Serie <> 'Z' " +
            "    SELECT @SerieSig = CHAR(ASCII(@Serie) + 1), @FolioSig = @Base + 1; " +
            "UPDATE dbo.CatParametrosSistema SET CfdiSerieDefault = @SerieSig, CfdiFolioSiguiente = @FolioSig, " +
            "    FechaUltimaModificacion = SYSUTCDATETIME() WHERE IdParametro = @Id; " +
            "SELECT @Serie AS Serie, @Folio AS Folio;";
    }
}