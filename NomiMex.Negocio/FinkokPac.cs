using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Security;
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Security;
using System.Text;
using System.Xml;

namespace NomiMex.Negocio
{
    /// <summary>
    /// PAC Finkok por SOAP (métodos stamp y cancel, WSDL de https://demo-facturacion.finkok.com/servicios/soap/).
    /// El ambiente demo timbra sin validez fiscal con los RFC y CSD de prueba del SAT dados de alta en la cuenta demo.
    /// </summary>
    public sealed class FinkokPac : IProveedorPac
    {
        public const string Nombre = "Finkok";
        public const string UrlTimbradoDemo = "https://demo-facturacion.finkok.com/servicios/soap/stamp";
        public const string UrlCancelacionDemo = "https://demo-facturacion.finkok.com/servicios/soap/cancel";
        public const string UrlTimbradoProduccion = "https://facturacion.finkok.com/servicios/soap/stamp";
        public const string UrlCancelacionProduccion = "https://facturacion.finkok.com/servicios/soap/cancel";
        /// <summary>Código de Finkok para usuario o contraseña inválidos.</summary>
        public const string CodigoCredencialesInvalidas = "300";
        /// <summary>Código de Finkok cuando el comprobante ya se había timbrado; la respuesta trae el timbre previo.</summary>
        public const string CodigoTimbrePrevio = "307";

        private const string NsSoap = "http://schemas.xmlsoap.org/soap/envelope/";
        private const string NsStamp = "http://facturacion.finkok.com/stamp";
        private const string NsCancel = "http://facturacion.finkok.com/cancel";
        private const string NsTipos = "apps.services.soap.core.views";
        private const string NsTimbre = "http://www.sat.gob.mx/TimbreFiscalDigital";

        private readonly string _urlTimbrado;
        private readonly string _urlCancelacion;
        private readonly string _usuario;
        private readonly string _password;

        /// <summary>Envío HTTP (url, SOAPAction, sobre) → respuesta; se sustituye en pruebas.</summary>
        internal Func<string, string, string, string> Transporte { get; set; }

        public FinkokPac(string urlTimbrado, string urlCancelacion, string usuario, string password)
        {
            if (string.IsNullOrWhiteSpace(urlTimbrado) || string.IsNullOrWhiteSpace(urlCancelacion))
                throw new ExcepcionNegocio("Faltan las direcciones de timbrado y cancelación de Finkok.");
            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrEmpty(password))
                throw new ExcepcionNegocio("Faltan el usuario y la contraseña de Finkok.");
            _urlTimbrado = urlTimbrado.Trim();
            _urlCancelacion = urlCancelacion.Trim();
            _usuario = usuario.Trim();
            _password = password;
            Transporte = EnviarHttp;
        }

        public ResultadoPac Timbrar(string xmlSellado)
        {
            if (string.IsNullOrWhiteSpace(xmlSellado)) throw new ExcepcionNegocio("No hay XML sellado que timbrar.");
            string sobre = SobreTimbrado(xmlSellado, _usuario, _password);
            return LeerTimbrado(Transporte(_urlTimbrado, "stamp", sobre));
        }

        public ResultadoPac Cancelar(string rfcEmisor, Guid uuid, string motivo, Guid? uuidSustitucion, CsdCancelacion csd)
        {
            if (csd == null || csd.CertificadoDer == null || csd.Llave == null)
                throw new ExcepcionNegocio("Se requiere el CSD vigente del emisor (certificado y llave) para cancelar.");
            if (string.IsNullOrWhiteSpace(motivo)) throw new ExcepcionNegocio("Indique el motivo de cancelación.");
            if (motivo == "01" && !uuidSustitucion.HasValue)
                throw new ExcepcionNegocio("El motivo 01 requiere el UUID del CFDI que sustituye al cancelado.");
            string sobre = SobreCancelacion(rfcEmisor, uuid, motivo, motivo == "01" ? uuidSustitucion : null,
                CertificadoPem(csd.CertificadoDer), LlavePemCifrada(csd.Llave, _password), _usuario, _password);
            return LeerCancelacion(Transporte(_urlCancelacion, "cancel", sobre), uuid);
        }

        /// <summary>
        /// Comprueba la conexión y las credenciales enviando un comprobante vacío: Finkok valida primero el usuario
        /// (código 300) y rechaza el XML después, sin timbrar ni consumir timbres.
        /// </summary>
        public ResultadoPac ProbarCredenciales()
        {
            ResultadoPac r = LeerTimbrado(Transporte(_urlTimbrado, "stamp",
                SobreTimbrado("<cfdi:Comprobante xmlns:cfdi=\"http://www.sat.gob.mx/cfd/4\" Version=\"4.0\"/>", _usuario, _password)));
            return new ResultadoPac
            {
                Exito = r.Codigo != CodigoCredencialesInvalidas,
                Codigo = r.Codigo,
                Mensaje = r.Codigo == CodigoCredencialesInvalidas
                    ? "Finkok rechazó el usuario o la contraseña (código 300). Verifique que sean del ambiente seleccionado."
                    : "Conexión correcta: Finkok aceptó el usuario y la contraseña. No se timbró nada: el comprobante vacío de prueba se rechaza a propósito (código " + r.Codigo + ")."
            };
        }

        #region Sobres SOAP

        internal static string SobreTimbrado(string xml, string usuario, string password)
        {
            string base64 = Convert.ToBase64String(new UTF8Encoding(false).GetBytes(xml));
            return "<soapenv:Envelope xmlns:soapenv=\"" + NsSoap + "\" xmlns:stam=\"" + NsStamp + "\"><soapenv:Body><stam:stamp>" +
                   "<stam:xml>" + base64 + "</stam:xml>" +
                   "<stam:username>" + Esc(usuario) + "</stam:username>" +
                   "<stam:password>" + Esc(password) + "</stam:password>" +
                   "</stam:stamp></soapenv:Body></soapenv:Envelope>";
        }

        internal static string SobreCancelacion(string rfcEmisor, Guid uuid, string motivo, Guid? sustitucion, string cerPem, string keyPem,
                                                string usuario, string password)
        {
            return "<soapenv:Envelope xmlns:soapenv=\"" + NsSoap + "\" xmlns:can=\"" + NsCancel + "\" xmlns:apps=\"" + NsTipos + "\">" +
                   "<soapenv:Body><can:cancel><can:UUIDS>" +
                   "<apps:UUID UUID=\"" + uuid.ToString().ToUpperInvariant() + "\" Motivo=\"" + Esc(motivo) + "\" FolioSustitucion=\"" +
                   (sustitucion.HasValue ? sustitucion.Value.ToString().ToUpperInvariant() : "") + "\"/>" +
                   "</can:UUIDS>" +
                   "<can:username>" + Esc(usuario) + "</can:username>" +
                   "<can:password>" + Esc(password) + "</can:password>" +
                   "<can:taxpayer_id>" + Esc((rfcEmisor ?? "").Trim().ToUpperInvariant()) + "</can:taxpayer_id>" +
                   "<can:cer>" + Convert.ToBase64String(Encoding.ASCII.GetBytes(cerPem)) + "</can:cer>" +
                   "<can:key>" + Convert.ToBase64String(Encoding.ASCII.GetBytes(keyPem)) + "</can:key>" +
                   "<can:store_pending>false</can:store_pending>" +
                   "</can:cancel></soapenv:Body></soapenv:Envelope>";
        }

        private static string Esc(string texto)
        {
            return SecurityElement.Escape(texto ?? string.Empty);
        }

        #endregion

        #region Respuestas

        /// <summary>Interpreta stampResponse: éxito si trae UUID y el XML con el TimbreFiscalDigital.</summary>
        internal static ResultadoPac LeerTimbrado(string respuesta)
        {
            XmlDocument doc = Cargar(respuesta);
            XmlElement fault = Primero(doc.DocumentElement, "Fault");
            if (fault != null)
                return new ResultadoPac { Codigo = Texto(fault, "faultcode") ?? "SOAP", Mensaje = Texto(fault, "faultstring") ?? "Error SOAP de Finkok." };

            XmlElement resultado = Primero(doc.DocumentElement, "stampResult")
                ?? throw new ExcepcionNegocio("Finkok devolvió una respuesta de timbrado sin stampResult.");
            XmlElement incidencia = Primero(resultado, "Incidencia");
            string codigo = incidencia != null ? Texto(incidencia, "CodigoError") : Texto(resultado, "faultcode");
            string mensaje = incidencia != null ? Unir(Texto(incidencia, "MensajeIncidencia"), Texto(incidencia, "ExtraInfo"))
                                                : Texto(resultado, "faultstring") ?? Texto(resultado, "CodEstatus");
            string xml = Texto(resultado, "xml");

            if (!string.IsNullOrWhiteSpace(xml) && !string.IsNullOrWhiteSpace(Texto(resultado, "UUID")))
            {
                ResultadoPac r = LeerTimbre(xml);
                r.Codigo = codigo ?? "0";
                r.Mensaje = codigo == CodigoTimbrePrevio ? "El comprobante ya estaba timbrado; se recuperó su timbre." : Texto(resultado, "CodEstatus");
                return r;
            }
            return new ResultadoPac { Codigo = codigo ?? "SIN_TIMBRE", Mensaje = mensaje ?? "Finkok no devolvió el timbre ni una incidencia." };
        }

        /// <summary>Datos del TimbreFiscalDigital del XML timbrado.</summary>
        internal static ResultadoPac LeerTimbre(string xmlTimbrado)
        {
            XmlDocument doc = Cargar(xmlTimbrado);
            XmlElement tfd = doc.GetElementsByTagName("TimbreFiscalDigital", NsTimbre).OfType<XmlElement>().FirstOrDefault()
                ?? throw new ExcepcionNegocio("El XML devuelto por Finkok no contiene el TimbreFiscalDigital.");
            return new ResultadoPac
            {
                Exito = true,
                UUID = Guid.Parse(tfd.GetAttribute("UUID")),
                FechaTimbrado = DateTime.ParseExact(tfd.GetAttribute("FechaTimbrado"), "yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture),
                SelloSAT = tfd.GetAttribute("SelloSAT"),
                NoCertificadoSAT = tfd.GetAttribute("NoCertificadoSAT"),
                RfcProvCertif = tfd.GetAttribute("RfcProvCertif"),
                XmlTimbrado = xmlTimbrado
            };
        }

        /// <summary>
        /// Interpreta cancelResponse. El SAT acepta la solicitud con EstatusUUID 201 (cancelación solicitada) o 202 (ya estaba
        /// cancelado); cualquier otro estatus o un CodEstatus sin folios es un rechazo.
        /// </summary>
        internal static ResultadoPac LeerCancelacion(string respuesta, Guid uuid)
        {
            XmlDocument doc = Cargar(respuesta);
            XmlElement fault = Primero(doc.DocumentElement, "Fault");
            if (fault != null)
                return new ResultadoPac { Codigo = Texto(fault, "faultcode") ?? "SOAP", Mensaje = Texto(fault, "faultstring") ?? "Error SOAP de Finkok." };

            XmlElement resultado = Primero(doc.DocumentElement, "cancelResult")
                ?? throw new ExcepcionNegocio("Finkok devolvió una respuesta de cancelación sin cancelResult.");
            XmlElement folio = resultado.GetElementsByTagName("Folio", NsTipos).OfType<XmlElement>()
                .FirstOrDefault(f => string.Equals(Texto(f, "UUID"), uuid.ToString(), StringComparison.OrdinalIgnoreCase))
                ?? resultado.GetElementsByTagName("Folio", NsTipos).OfType<XmlElement>().FirstOrDefault();
            if (folio == null)
                return new ResultadoPac { Codigo = "SIN_FOLIO", Mensaje = Texto(resultado, "CodEstatus") ?? "Finkok no devolvió el estatus del UUID." };

            string estatus = Texto(folio, "EstatusUUID");
            bool aceptada = estatus == "201" || estatus == "202";
            return new ResultadoPac
            {
                Exito = aceptada,
                UUID = uuid,
                Codigo = estatus,
                Mensaje = Unir(estatus == "201" ? "Solicitud de cancelación recibida por el SAT." : estatus == "202" ? "El CFDI ya estaba cancelado." : null,
                               Unir(Texto(folio, "EstatusCancelacion"), Texto(resultado, "CodEstatus"))),
                Acuse = Texto(resultado, "Acuse")
            };
        }

        private static XmlDocument Cargar(string xml)
        {
            if (string.IsNullOrWhiteSpace(xml)) throw new ExcepcionNegocio("Finkok no devolvió respuesta.");
            var doc = new XmlDocument { XmlResolver = null, PreserveWhitespace = true };
            try { doc.LoadXml(xml); }
            catch (XmlException ex) { throw new ExcepcionNegocio("La respuesta de Finkok no es XML válido: " + ex.Message); }
            return doc;
        }

        private static XmlElement Primero(XmlElement raiz, string nombreLocal)
        {
            return raiz.GetElementsByTagName("*").OfType<XmlElement>().FirstOrDefault(e => e.LocalName == nombreLocal);
        }

        // Texto de un hijo directo (sin importar su espacio de nombres); null si no existe o está vacío
        private static string Texto(XmlElement padre, string nombreLocal)
        {
            XmlElement e = padre.ChildNodes.OfType<XmlElement>().FirstOrDefault(x => x.LocalName == nombreLocal);
            string t = e == null ? null : e.InnerText.Trim();
            return string.IsNullOrEmpty(t) ? null : t;
        }

        private static string Unir(string a, string b)
        {
            if (string.IsNullOrEmpty(a)) return b;
            if (string.IsNullOrEmpty(b)) return a;
            return a + " " + b;
        }

        #endregion

        #region Certificado y llave en PEM

        internal static string CertificadoPem(byte[] der)
        {
            return "-----BEGIN CERTIFICATE-----\n" + Base64EnLineas(der) + "-----END CERTIFICATE-----\n";
        }

        /// <summary>Llave privada en PEM cifrada con DES-EDE3-CBC y la contraseña de Finkok, como pide su servicio de cancelación.</summary>
        internal static string LlavePemCifrada(RsaPrivateCrtKeyParameters llave, string password)
        {
            using (var texto = new StringWriter(CultureInfo.InvariantCulture))
            {
                var pem = new PemWriter(texto);
                pem.WriteObject(new MiscPemGenerator(llave, "DES-EDE3-CBC", password.ToCharArray(), new SecureRandom()));
                pem.Writer.Flush();
                return texto.ToString().Replace("\r\n", "\n");
            }
        }

        private static string Base64EnLineas(byte[] datos)
        {
            string b64 = Convert.ToBase64String(datos);
            var sb = new StringBuilder();
            for (int i = 0; i < b64.Length; i += 64)
                sb.Append(b64, i, Math.Min(64, b64.Length - i)).Append('\n');
            return sb.ToString();
        }

        #endregion

        private static string EnviarHttp(string url, string accion, string sobre)
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            var solicitud = (HttpWebRequest)WebRequest.Create(url);
            solicitud.Method = "POST";
            solicitud.ContentType = "text/xml; charset=utf-8";
            solicitud.Headers["SOAPAction"] = accion;
            solicitud.Timeout = 120000;
            byte[] cuerpo = new UTF8Encoding(false).GetBytes(sobre);
            try
            {
                using (Stream s = solicitud.GetRequestStream()) s.Write(cuerpo, 0, cuerpo.Length);
                using (var respuesta = (HttpWebResponse)solicitud.GetResponse())
                using (var lector = new StreamReader(respuesta.GetResponseStream(), Encoding.UTF8))
                    return lector.ReadToEnd();
            }
            catch (WebException ex) when (ex.Response != null)
            {
                // Los SOAP Fault llegan con HTTP 500 y el detalle en el cuerpo
                using (var lector = new StreamReader(ex.Response.GetResponseStream(), Encoding.UTF8))
                {
                    string cuerpoError = lector.ReadToEnd();
                    if (cuerpoError.IndexOf("Envelope", StringComparison.Ordinal) >= 0) return cuerpoError;
                }
                throw new ExcepcionNegocio("Finkok respondió con error HTTP: " + ex.Message);
            }
            catch (WebException ex)
            {
                throw new ExcepcionNegocio("No se pudo conectar con Finkok (" + url + "): " + ex.Message);
            }
        }
    }
}
