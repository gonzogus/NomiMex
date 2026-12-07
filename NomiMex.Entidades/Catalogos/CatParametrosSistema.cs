using System;

namespace NomiMex.Entidades.Catalogos
{
    /// <summary>
    /// Parámetros generales de operación (dbo.CatParametrosSistema): rutas, retención de bitácora,
    /// proveedor de certificación (PAC), serie y folio CFDI y políticas de sesión.
    /// </summary>
    public class CatParametrosSistema
    {
        public int IdParametro { get; set; }
        public string RutaRespaldosDefault { get; set; }
        public string RutaExportacionRecibos { get; set; }
        public string RutaArchivosSat { get; set; }
        public int DiasRetencionLogs { get; set; }
        public bool ModoTimbradoPruebas { get; set; }

        public string PacProveedorNombre { get; set; }
        public string PacRFC { get; set; }
        public string PacEndpointTimbrado { get; set; }
        public string PacEndpointCancelacion { get; set; }
        public string PacUsuario { get; set; }
        /// <summary>Contraseña del PAC ya cifrada (nunca texto plano). Null en Guardar = conservar la almacenada.</summary>
        public string PacPasswordCifrado { get; set; }

        public string CfdiSerieDefault { get; set; }
        public int CfdiFolioSiguiente { get; set; }

        public short SeguridadMaxIntentos { get; set; }
        public int SeguridadMinutosSesion { get; set; }
        public string ZonaHoraria { get; set; }
        public DateTime FechaUltimaModificacion { get; set; }

        public CatParametrosSistema()
        {
            DiasRetencionLogs = 90;
            ModoTimbradoPruebas = true;
            CfdiSerieDefault = "A";
            CfdiFolioSiguiente = DateTime.Today.Year % 100 * 10000 + 1;
            SeguridadMaxIntentos = 5;
            SeguridadMinutosSesion = 480;
            ZonaHoraria = "America/Mexico_City";
        }
    }
}