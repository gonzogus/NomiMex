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

    /// <summary>Contrato de timbrado y cancelación que implementará cada PAC (fase 2).</summary>
    public interface IProveedorPac
    {
        ResultadoPac Timbrar(string xmlSellado);
        ResultadoPac Cancelar(string rfcEmisor, Guid uuid, string motivo, Guid? uuidSustitucion);
    }

    /// <summary>Punto único donde la fase 2 registrará el PAC configurado; mientras devuelva null el timbrado queda deshabilitado.</summary>
    public static class ProveedoresPac
    {
        public static Func<IProveedorPac> Fabrica { get; set; } = () => null;

        internal static IProveedorPac Exigir()
        {
            IProveedorPac pac = Fabrica?.Invoke();
            if (pac == null)
            {
                throw new ExcepcionNegocio("No hay un PAC configurado. El timbrado y la cancelación ante el SAT se habilitan en la fase 2; " +
                    "por ahora puede sellar los CFDI y exportar su XML.");
            }
            return pac;
        }
    }
}
