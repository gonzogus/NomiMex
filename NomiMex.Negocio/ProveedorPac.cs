using Org.BouncyCastle.Crypto.Parameters;
using System;

namespace NomiMex.Negocio
{
    /// <summary>Respuesta de un proveedor autorizado de certificación (PAC).</summary>
    public class ResultadoPac
    {
        public bool Exito { get; set; }
        public string Codigo { get; set; }
        public string Mensaje { get; set; }
        public Guid UUID { get; set; }
        public DateTime FechaTimbrado { get; set; }
        public string SelloSAT { get; set; }
        public string NoCertificadoSAT { get; set; }
        public string RfcProvCertif { get; set; }
        public string XmlTimbrado { get; set; }
        public string Acuse { get; set; }
    }

    /// <summary>Certificado (DER) y llave privada del CSD vigente del emisor, que el PAC necesita para solicitar la cancelación.</summary>
    public class CsdCancelacion
    {
        public byte[] CertificadoDer { get; set; }
        public RsaPrivateCrtKeyParameters Llave { get; set; }
    }

    /// <summary>Contrato de timbrado y cancelación que implementa cada PAC.</summary>
    public interface IProveedorPac
    {
        ResultadoPac Timbrar(string xmlSellado);
        ResultadoPac Cancelar(string rfcEmisor, Guid uuid, string motivo, Guid? uuidSustitucion, CsdCancelacion csd);
    }

    /// <summary>
    /// PAC configurado en CatParametrosSistema (Configuración › Timbrado). Mientras no haya proveedor configurado el timbrado
    /// queda deshabilitado; <see cref="Fabrica"/> se puede sustituir en pruebas.
    /// </summary>
    public static class ProveedoresPac
    {
        public static Func<IProveedorPac> Fabrica { get; set; } = ConfiguracionPacBLL.CrearProveedorConfigurado;

        internal static IProveedorPac Exigir()
        {
            IProveedorPac pac = Fabrica?.Invoke();
            if (pac == null)
            {
                throw new ExcepcionNegocio("No hay un PAC configurado. Capture el proveedor, el ambiente y las credenciales en " +
                    "Configuración › Timbrado (PAC); mientras tanto puede sellar los CFDI y exportar su XML.");
            }
            return pac;
        }
    }
}
