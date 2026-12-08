using NomiMex.Entidades.Vistas;
using NomiMex.Entidades.Constantes;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Security;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;

namespace NomiMex.Negocio
{
    /// <summary>
    /// Construye el CFDI 4.0 con complemento de nómina 1.2 a partir de un recibo autorizado,
    /// obtiene su cadena original (orden del XSLT del SAT) y lo sella con el CSD de la empresa.
    /// No calcula importes: solo traslada los del recibo y valida su consistencia.
    /// </summary>
    public static class GeneradorCfdiNomina
    {
        public const string NsCfdi = "http://www.sat.gob.mx/cfd/4";
        public const string NsNomina = "http://www.sat.gob.mx/nomina12";
        private const string NsXsi = "http://www.w3.org/2001/XMLSchema-instance";
        private const string Esquemas =
            "http://www.sat.gob.mx/cfd/4 http://www.sat.gob.mx/sitio_internet/cfd/4/cfdv40.xsd " +
            "http://www.sat.gob.mx/nomina12 http://www.sat.gob.mx/sitio_internet/cfd/nomina/nomina12.xsd";

        private static readonly HashSet<string> ClavesSeparacion = new HashSet<string> { "022", "023", "025" };
        private static readonly HashSet<string> ClavesJubilacion = new HashSet<string> { "039", "044" };
        private static readonly Regex Espacios = new Regex(@"\s+", RegexOptions.Compiled);
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        /// <summary>Construye el XML sin Sello ni Certificado (o con ellos si se proporcionan).</summary>
        public static XmlDocument Construir(ComprobanteNomina c, string sello = null, string certificadoBase64 = null)
        {
            Validar(c);

            List<PartidaCfdiNomina> percepciones = c.Partidas.Where(p => p.TipoConcepto == 'P' && p.Importe > 0m).ToList();
            List<PartidaCfdiNomina> deducciones = c.Partidas.Where(p => p.TipoConcepto == 'D' && p.Importe > 0m).ToList();
            List<PartidaCfdiNomina> otros = c.Partidas.Where(p => p.TipoConcepto == 'O'
                && (p.Importe > 0m || (p.ClaveSAT == "002" && (p.SubsidioCausado ?? 0m) > 0m))).ToList();

            decimal subTotal = c.TotalPercepciones + c.TotalOtrosPagos;
            decimal total = subTotal - c.TotalDeducciones;

            var doc = new XmlDocument();
            doc.AppendChild(doc.CreateXmlDeclaration("1.0", "UTF-8", null));
            XmlElement comprobante = Elemento(doc, null, "cfdi", "Comprobante", NsCfdi);
            comprobante.SetAttribute("xmlns:cfdi", NsCfdi);
            comprobante.SetAttribute("xmlns:xsi", NsXsi);
            comprobante.SetAttribute("xmlns:nomina12", NsNomina);
            XmlAttribute esquemas = doc.CreateAttribute("xsi", "schemaLocation", NsXsi);
            esquemas.Value = Esquemas;
            comprobante.Attributes.Append(esquemas);
            Atributo(comprobante, "Version", "4.0");
            Atributo(comprobante, "Serie", c.Serie);
            Atributo(comprobante, "Folio", c.Folio);
            Atributo(comprobante, "Fecha", c.Fecha.Value.ToString("yyyy-MM-ddTHH:mm:ss", Inv));
            Atributo(comprobante, "Sello", sello);
            Atributo(comprobante, "NoCertificado", c.NoCertificado);
            Atributo(comprobante, "Certificado", certificadoBase64);
            Atributo(comprobante, "SubTotal", Importe(subTotal));
            if (c.TotalDeducciones > 0m) Atributo(comprobante, "Descuento", Importe(c.TotalDeducciones));
            Atributo(comprobante, "Moneda", "MXN");
            Atributo(comprobante, "Total", Importe(total));
            Atributo(comprobante, "TipoDeComprobante", "N");
            Atributo(comprobante, "Exportacion", "01");
            Atributo(comprobante, "MetodoPago", "PUE");
            Atributo(comprobante, "LugarExpedicion", c.LugarExpedicion);
            doc.AppendChild(comprobante);

            foreach (IGrouping<string, CfdiRelacion> grupo in c.Relacionados.GroupBy(r => r.TipoRelacion))
            {
                XmlElement relacionados = Elemento(doc, comprobante, "cfdi", "CfdiRelacionados", NsCfdi);
                Atributo(relacionados, "TipoRelacion", grupo.Key);
                foreach (CfdiRelacion r in grupo)
                {
                    Atributo(Elemento(doc, relacionados, "cfdi", "CfdiRelacionado", NsCfdi), "UUID", r.UUID.ToString().ToUpperInvariant());
                }
            }

            XmlElement emisor = Elemento(doc, comprobante, "cfdi", "Emisor", NsCfdi);
            Atributo(emisor, "Rfc", c.EmisorRfc);
            Atributo(emisor, "Nombre", c.EmisorNombre);
            Atributo(emisor, "RegimenFiscal", c.EmisorRegimenFiscal);

            XmlElement receptor = Elemento(doc, comprobante, "cfdi", "Receptor", NsCfdi);
            Atributo(receptor, "Rfc", c.ReceptorRfc);
            Atributo(receptor, "Nombre", c.ReceptorNombre);
            Atributo(receptor, "DomicilioFiscalReceptor", c.ReceptorCodigoPostal);
            Atributo(receptor, "RegimenFiscalReceptor", c.ReceptorRegimenFiscal);
            Atributo(receptor, "UsoCFDI", "CN01");

            XmlElement concepto = Elemento(doc, Elemento(doc, comprobante, "cfdi", "Conceptos", NsCfdi), "cfdi", "Concepto", NsCfdi);
            Atributo(concepto, "ClaveProdServ", "84111505");
            Atributo(concepto, "Cantidad", "1");
            Atributo(concepto, "ClaveUnidad", "ACT");
            Atributo(concepto, "Descripcion", "Pago de nómina");
            Atributo(concepto, "ValorUnitario", Importe(subTotal));
            Atributo(concepto, "Importe", Importe(subTotal));
            if (c.TotalDeducciones > 0m) Atributo(concepto, "Descuento", Importe(c.TotalDeducciones));
            Atributo(concepto, "ObjetoImp", "01");

            XmlElement nomina = Elemento(doc, Elemento(doc, comprobante, "cfdi", "Complemento", NsCfdi), "nomina12", "Nomina", NsNomina);
            Atributo(nomina, "Version", "1.2");
            Atributo(nomina, "TipoNomina", c.TipoNomina);
            Atributo(nomina, "FechaPago", Fecha(c.FechaPago));
            Atributo(nomina, "FechaInicialPago", Fecha(c.FechaInicialPago));
            Atributo(nomina, "FechaFinalPago", Fecha(c.FechaFinalPago));
            decimal dias = c.NumDiasPagados <= 0m && c.TipoNomina == "E" ? 1m : c.NumDiasPagados;
            Atributo(nomina, "NumDiasPagados", dias.ToString("0.###", Inv));
            if (percepciones.Count > 0) Atributo(nomina, "TotalPercepciones", Importe(c.TotalPercepciones));
            if (deducciones.Count > 0) Atributo(nomina, "TotalDeducciones", Importe(c.TotalDeducciones));
            if (otros.Count > 0) Atributo(nomina, "TotalOtrosPagos", Importe(c.TotalOtrosPagos));

            NodoEmisorNomina(doc, nomina, c);
            NodoReceptorNomina(doc, nomina, c);
            if (percepciones.Count > 0) NodoPercepciones(doc, nomina, c, percepciones);
            if (deducciones.Count > 0) NodoDeducciones(doc, nomina, deducciones);
            if (otros.Count > 0) NodoOtrosPagos(doc, nomina, otros);
            if (c.Incapacidades.Count > 0)
            {
                XmlElement incapacidades = Elemento(doc, nomina, "nomina12", "Incapacidades", NsNomina);
                foreach (IncapacidadCfdiNomina i in c.Incapacidades)
                {
                    XmlElement e = Elemento(doc, incapacidades, "nomina12", "Incapacidad", NsNomina);
                    Atributo(e, "DiasIncapacidad", i.DiasIncapacidad.ToString(Inv));
                    Atributo(e, "TipoIncapacidad", i.TipoIncapacidad);
                    if (i.ImporteMonetario.HasValue && i.ImporteMonetario.Value > 0m) Atributo(e, "ImporteMonetario", Importe(i.ImporteMonetario.Value));
                }
            }
            return doc;
        }

        /// <summary>Cadena original del comprobante: valores de atributos en orden de documento, sin Sello ni Certificado.</summary>
        public static string CadenaOriginal(XmlDocument doc)
        {
            var sb = new StringBuilder("||");
            bool primero = true;
            Recorrer(doc.DocumentElement, sb, ref primero, true);
            return sb.Append("||").ToString();
        }

        /// <summary>Sello digital SHA256withRSA en Base64 de la cadena original.</summary>
        public static string Sellar(string cadenaOriginal, ICipherParameters llavePrivada)
        {
            ISigner firmante = SignerUtilities.GetSigner("SHA256WITHRSA");
            firmante.Init(true, llavePrivada);
            byte[] datos = Encoding.UTF8.GetBytes(cadenaOriginal);
            firmante.BlockUpdate(datos, 0, datos.Length);
            return Convert.ToBase64String(firmante.GenerateSignature());
        }

        /// <summary>Verifica el sello con la llave pública del certificado.</summary>
        public static bool VerificarSello(string cadenaOriginal, string sello, X509Certificate2 certificado)
        {
            using (RSA rsa = certificado.GetRSAPublicKey())
            {
                return rsa != null && rsa.VerifyData(Encoding.UTF8.GetBytes(cadenaOriginal), Convert.FromBase64String(sello),
                    HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            }
        }

        /// <summary>Serializa el XML en UTF-8 sin BOM.</summary>
        public static string Serializar(XmlDocument doc)
        {
            var ajustes = new XmlWriterSettings { Encoding = new UTF8Encoding(false), Indent = false };
            using (var ms = new MemoryStream())
            {
                using (XmlWriter w = XmlWriter.Create(ms, ajustes))
                {
                    doc.Save(w);
                }
                return new UTF8Encoding(false).GetString(ms.ToArray());
            }
        }

        /// <summary>Cadena original del timbre fiscal digital 1.1.</summary>
        public static string CadenaTimbre(Guid uuid, DateTime fechaTimbrado, string rfcProvCertif, string selloCfd, string noCertificadoSat)
        {
            return "||1.1|" + uuid.ToString().ToUpperInvariant() + "|" + fechaTimbrado.ToString("yyyy-MM-ddTHH:mm:ss", Inv) + "|" +
                rfcProvCertif + "|" + selloCfd + "|" + noCertificadoSat + "||";
        }

        /// <summary>
        /// Revisión previa al sellado/timbrado: datos obligatorios, reglas del SAT para nómina 1.2 y cuadre de totales. Cada
        /// observación indica dónde se corrige. Lista vacía = el comprobante puede generarse.
        /// </summary>
        public static List<string> Revisar(ComprobanteNomina c, bool exigirSello = true)
        {
            var obs = new List<string>();
            void Exigir(string valor, string nombre, string dondeCorregir)
            {
                if (string.IsNullOrWhiteSpace(valor)) obs.Add("Falta " + nombre + " → " + dondeCorregir + ".");
            }
            const string Empresa = "Catálogo de empresas";
            const string Fiscales = "Empleados › Datos fiscales";
            const string Imss = "Empleados › IMSS y contrato";

            if (exigirSello)
            {
                if (!c.Fecha.HasValue) obs.Add("Falta fecha de emisión → se asigna al sellar.");
                Exigir(c.Folio, "folio", "Configuración › Parámetros del sistema (serie y folio)");
                Exigir(c.NoCertificado, "número de certificado", Empresa + " › Certificados CSD");
            }
            Exigir(c.LugarExpedicion, "lugar de expedición (CP de la empresa)", Empresa);
            Exigir(c.EmisorRfc, "RFC del emisor", Empresa);
            Exigir(c.EmisorNombre, "nombre del emisor", Empresa);
            Exigir(c.EmisorRegimenFiscal, "régimen fiscal del emisor", Empresa);
            Exigir(c.ReceptorRfc, "RFC del trabajador", Fiscales);
            Exigir(c.ReceptorNombre, "nombre del trabajador", Fiscales);
            Exigir(c.ReceptorCodigoPostal, "código postal fiscal del trabajador", Fiscales);
            Exigir(c.ReceptorRegimenFiscal, "régimen fiscal del trabajador", Fiscales);
            Exigir(c.ReceptorCurp, "CURP del trabajador", Fiscales);
            Exigir(c.TipoContrato, "tipo de contrato", Imss);
            Exigir(c.TipoRegimen, "tipo de régimen", Imss);
            Exigir(c.NumEmpleado, "número de empleado", "Empleados");
            Exigir(c.PeriodicidadPago, "periodicidad de pago", Imss);
            Exigir(c.ClaveEntFed, "entidad federativa de prestación del servicio", Fiscales);
            Exigir(c.TipoNomina, "tipo de nómina", "Periodos de nómina");
            bool requiereDatosIMSS = !string.Equals(c.TipoRegimen, TipoRegimenSat.AsimiladoSociedadCivil, StringComparison.Ordinal);
            if (!string.IsNullOrWhiteSpace(c.RegistroPatronal) && requiereDatosIMSS)
            {
                Exigir(c.NumSeguridadSocial, "NSS del trabajador", Imss);
                Exigir(c.RiesgoPuesto, "riesgo de puesto", Imss);
                if (!c.FechaInicioRelLaboral.HasValue) obs.Add("Falta fecha de inicio de la relación laboral → " + Imss + ".");
                if ((c.SalarioDiarioIntegrado ?? 0m) <= 0m) obs.Add("Falta salario diario integrado → " + Imss + " (Calcular SDI).");
            }
            if (EsPersonaFisica(c.EmisorRfc) && !string.IsNullOrWhiteSpace(c.RegistroPatronal))
                Exigir(c.EmisorCurp, "CURP del patrón (persona física)", Empresa);

            // Reglas del SAT para el receptor y el complemento de nómina 1.2.
            if (!string.IsNullOrWhiteSpace(c.ReceptorRfc) && !Validador.EsRFCValido(c.ReceptorRfc, true))
                obs.Add("El RFC del trabajador debe ser de persona física (13 caracteres) → " + Fiscales + ".");
            if (!string.IsNullOrWhiteSpace(c.ReceptorCurp) && !Validador.EsCURPValida(c.ReceptorCurp))
                obs.Add("La CURP del trabajador no tiene formato válido → " + Fiscales + ".");
            if (!string.IsNullOrWhiteSpace(c.ReceptorRegimenFiscal) && c.ReceptorRegimenFiscal.Trim() != "605")
                obs.Add("El régimen fiscal del trabajador debe ser 605 (Sueldos y salarios) para el uso CN01 → " + Fiscales + ".");
            if (!string.IsNullOrWhiteSpace(c.ReceptorCodigoPostal) && !Validador.EsCodigoPostalValido(c.ReceptorCodigoPostal))
                obs.Add("El código postal fiscal del trabajador debe tener 5 dígitos → " + Fiscales + ".");
            if (!string.IsNullOrWhiteSpace(c.NumSeguridadSocial) && !Validador.EsNSSValido(c.NumSeguridadSocial))
                obs.Add("El NSS del trabajador debe tener 11 dígitos → " + Imss + ".");
            if (requiereDatosIMSS && string.IsNullOrWhiteSpace(c.RegistroPatronal) && !string.IsNullOrWhiteSpace(c.TipoContrato) &&
                string.CompareOrdinal(c.TipoContrato.Trim(), "01") >= 0 && string.CompareOrdinal(c.TipoContrato.Trim(), "08") <= 0)
                obs.Add("Con tipo de contrato " + c.TipoContrato + " el SAT exige registro patronal → " + Empresa + ".");
            if (c.FechaInicioRelLaboral.HasValue && c.FechaInicioRelLaboral.Value.Date > c.FechaFinalPago.Date)
                obs.Add("La fecha de inicio de la relación laboral es posterior al periodo pagado → " + Imss + ".");
            if (c.FechaInicialPago.Date > c.FechaFinalPago.Date)
                obs.Add("La fecha inicial de pago es posterior a la final → Periodos de nómina.");
            if (c.TipoNomina == "O" && c.PeriodicidadPago == "99")
                obs.Add("Una nómina ordinaria no puede tener periodicidad 99 → Periodos de nómina.");
            if (c.TipoNomina == "E" && c.PeriodicidadPago != "99")
                obs.Add("Una nómina extraordinaria debe tener periodicidad 99 → Periodos de nómina.");
            if (c.TipoNomina == "O" && c.NumDiasPagados <= 0m)
                obs.Add("Una nómina ordinaria debe pagar al menos un día (NumDiasPagados) → Prenómina del periodo.");

            // Totales: el XML debe cuadrar con el recibo autorizado.
            Cuadrar(obs, c, 'P', c.TotalPercepciones, "percepciones");
            Cuadrar(obs, c, 'D', c.TotalDeducciones, "deducciones");
            Cuadrar(obs, c, 'O', c.TotalOtrosPagos, "otros pagos");
            if (c.TotalPercepciones + c.TotalOtrosPagos - c.TotalDeducciones < 0m)
                obs.Add("Las deducciones exceden a las percepciones y otros pagos; el total del CFDI sería negativo → Prenómina del periodo.");
            if (c.Partidas.Any(p => p.Importe < 0m))
                obs.Add("Hay conceptos con importe negativo → Prenómina del periodo.");
            if (c.Partidas.Any(p => string.IsNullOrWhiteSpace(p.ClaveSAT)))
                obs.Add("Hay conceptos sin clave SAT → Catálogo de conceptos.");
            return obs;
        }

        private static void Validar(ComprobanteNomina c)
        {
            List<string> observaciones = Revisar(c);
            if (observaciones.Count > 0)
            {
                throw new ExcepcionNegocio("Recibo " + c.ReciboId + ": " + string.Join(" ", observaciones));
            }
        }

        private static void Cuadrar(List<string> obs, ComprobanteNomina c, char tipo, decimal total, string nombre)
        {
            decimal suma = c.Partidas.Where(p => p.TipoConcepto == tipo).Sum(p => p.Importe);
            if (Math.Round(suma, 2) != Math.Round(total, 2))
            {
                obs.Add("El total de " + nombre + " (" + Importe(total) + ") no coincide con la suma de sus conceptos (" + Importe(suma) +
                    ") → recalcule y autorice de nuevo el periodo.");
            }
        }
        private static void NodoEmisorNomina(XmlDocument doc, XmlElement nomina, ComprobanteNomina c)
        {
            bool curp = EsPersonaFisica(c.EmisorRfc) && !string.IsNullOrWhiteSpace(c.EmisorCurp);
            bool sncf = !string.IsNullOrWhiteSpace(c.OrigenRecurso);
            if (!curp && string.IsNullOrWhiteSpace(c.RegistroPatronal) && string.IsNullOrWhiteSpace(c.RfcPatronOrigen) && !sncf) return;

            XmlElement emisor = Elemento(doc, nomina, "nomina12", "Emisor", NsNomina);
            if (curp) Atributo(emisor, "Curp", c.EmisorCurp);
            Atributo(emisor, "RegistroPatronal", c.RegistroPatronal);
            Atributo(emisor, "RfcPatronOrigen", c.RfcPatronOrigen);
            if (sncf)
            {
                XmlElement entidad = Elemento(doc, emisor, "nomina12", "EntidadSNCF", NsNomina);
                Atributo(entidad, "OrigenRecurso", c.OrigenRecurso);
                if (c.OrigenRecurso == "IM" && c.MontoRecursoPropio.HasValue) Atributo(entidad, "MontoRecursoPropio", Importe(c.MontoRecursoPropio.Value));
            }
        }

        private static void NodoReceptorNomina(XmlDocument doc, XmlElement nomina, ComprobanteNomina c)
        {
            XmlElement r = Elemento(doc, nomina, "nomina12", "Receptor", NsNomina);
            Atributo(r, "Curp", c.ReceptorCurp);
            Atributo(r, "NumSeguridadSocial", c.NumSeguridadSocial);
            if (c.FechaInicioRelLaboral.HasValue)
            {
                Atributo(r, "FechaInicioRelLaboral", Fecha(c.FechaInicioRelLaboral.Value));
                Atributo(r, "Antigüedad", Antiguedad(c.FechaInicioRelLaboral.Value, c.FechaFinalPago));
            }
            Atributo(r, "TipoContrato", c.TipoContrato);
            if (c.Sindicalizado.HasValue) Atributo(r, "Sindicalizado", c.Sindicalizado.Value ? "Sí" : "No");
            Atributo(r, "TipoJornada", c.TipoJornada);
            Atributo(r, "TipoRegimen", c.TipoRegimen);
            Atributo(r, "NumEmpleado", c.NumEmpleado);
            Atributo(r, "Departamento", c.Departamento);
            Atributo(r, "Puesto", c.Puesto);
            Atributo(r, "RiesgoPuesto", c.RiesgoPuesto);
            Atributo(r, "PeriodicidadPago", c.PeriodicidadPago);
            string cuenta = string.IsNullOrWhiteSpace(c.CuentaBancaria) ? null : c.CuentaBancaria.Trim();
            if (cuenta != null && cuenta.Length != 18) Atributo(r, "Banco", c.Banco);
            Atributo(r, "CuentaBancaria", cuenta);
            if (c.SalarioBaseCotApor.HasValue && c.SalarioBaseCotApor.Value > 0m) Atributo(r, "SalarioBaseCotApor", Importe(c.SalarioBaseCotApor.Value));
            if (c.SalarioDiarioIntegrado.HasValue && c.SalarioDiarioIntegrado.Value > 0m) Atributo(r, "SalarioDiarioIntegrado", Importe(c.SalarioDiarioIntegrado.Value));
            Atributo(r, "ClaveEntFed", c.ClaveEntFed);
        }

        private static void NodoPercepciones(XmlDocument doc, XmlElement nomina, ComprobanteNomina c, List<PartidaCfdiNomina> percepciones)
        {
            List<PartidaCfdiNomina> sueldos = percepciones.Where(p => !ClavesSeparacion.Contains(p.ClaveSAT) && !ClavesJubilacion.Contains(p.ClaveSAT)).ToList();
            List<PartidaCfdiNomina> separacion = percepciones.Where(p => ClavesSeparacion.Contains(p.ClaveSAT)).ToList();
            List<PartidaCfdiNomina> jubilacion = percepciones.Where(p => ClavesJubilacion.Contains(p.ClaveSAT)).ToList();

            XmlElement nodo = Elemento(doc, nomina, "nomina12", "Percepciones", NsNomina);
            if (sueldos.Count > 0) Atributo(nodo, "TotalSueldos", Importe(sueldos.Sum(p => p.Importe)));
            if (separacion.Count > 0) Atributo(nodo, "TotalSeparacionIndemnizacion", Importe(separacion.Sum(p => p.Importe)));
            if (jubilacion.Count > 0) Atributo(nodo, "TotalJubilacionPensionRetiro", Importe(jubilacion.Sum(p => p.Importe)));
            Atributo(nodo, "TotalGravado", Importe(percepciones.Sum(p => p.ImporteGravado)));
            Atributo(nodo, "TotalExento", Importe(percepciones.Sum(p => p.ImporteExento)));

            foreach (PartidaCfdiNomina p in percepciones)
            {
                XmlElement e = Elemento(doc, nodo, "nomina12", "Percepcion", NsNomina);
                Atributo(e, "TipoPercepcion", p.ClaveSAT);
                Atributo(e, "Clave", p.ClaveSAT);
                Atributo(e, "Concepto", p.Concepto);
                Atributo(e, "ImporteGravado", Importe(p.ImporteGravado));
                Atributo(e, "ImporteExento", Importe(p.ImporteExento));
                if (p.ClaveSAT == "045" && p.ValorMercado.HasValue && p.PrecioAlOtorgarse.HasValue)
                {
                    XmlElement acciones = Elemento(doc, e, "nomina12", "AccionesOTitulos", NsNomina);
                    Atributo(acciones, "ValorMercado", Importe(p.ValorMercado.Value));
                    Atributo(acciones, "PrecioAlOtorgarse", Importe(p.PrecioAlOtorgarse.Value));
                }
                foreach (HorasExtraCfdiNomina h in p.HorasExtra)
                {
                    XmlElement he = Elemento(doc, e, "nomina12", "HorasExtra", NsNomina);
                    Atributo(he, "Dias", h.Dias.ToString(Inv));
                    Atributo(he, "TipoHoras", h.TipoHoras);
                    Atributo(he, "HorasExtra", h.HorasExtra.ToString(Inv));
                    Atributo(he, "ImportePagado", Importe(h.ImportePagado));
                }
            }

            if (jubilacion.Count > 0)
            {
                if (c.Jubilacion == null) throw new ExcepcionNegocio("Recibo " + c.ReciboId + ": falta el detalle de jubilación, pensión o retiro.");
                XmlElement j = Elemento(doc, nodo, "nomina12", "JubilacionPensionRetiro", NsNomina);
                if (c.Jubilacion.TotalUnaExhibicion.HasValue) Atributo(j, "TotalUnaExhibicion", Importe(c.Jubilacion.TotalUnaExhibicion.Value));
                if (c.Jubilacion.TotalParcialidad.HasValue) Atributo(j, "TotalParcialidad", Importe(c.Jubilacion.TotalParcialidad.Value));
                if (c.Jubilacion.MontoDiario.HasValue) Atributo(j, "MontoDiario", Importe(c.Jubilacion.MontoDiario.Value));
                Atributo(j, "IngresoAcumulable", Importe(c.Jubilacion.IngresoAcumulable));
                Atributo(j, "IngresoNoAcumulable", Importe(c.Jubilacion.IngresoNoAcumulable));
            }
            if (separacion.Count > 0)
            {
                if (c.Separacion == null) throw new ExcepcionNegocio("Recibo " + c.ReciboId + ": falta el detalle de separación o indemnización.");
                XmlElement s = Elemento(doc, nodo, "nomina12", "SeparacionIndemnizacion", NsNomina);
                Atributo(s, "TotalPagado", Importe(c.Separacion.TotalPagado));
                Atributo(s, "NumAñosServicio", c.Separacion.NumAniosServicio.ToString(Inv));
                Atributo(s, "UltimoSueldoMensOrd", Importe(c.Separacion.UltimoSueldoMensOrd));
                Atributo(s, "IngresoAcumulable", Importe(c.Separacion.IngresoAcumulable));
                Atributo(s, "IngresoNoAcumulable", Importe(c.Separacion.IngresoNoAcumulable));
            }
        }

        private static void NodoDeducciones(XmlDocument doc, XmlElement nomina, List<PartidaCfdiNomina> deducciones)
        {
            XmlElement nodo = Elemento(doc, nomina, "nomina12", "Deducciones", NsNomina);
            List<PartidaCfdiNomina> otras = deducciones.Where(d => d.ClaveSAT != "002").ToList();
            List<PartidaCfdiNomina> isr = deducciones.Where(d => d.ClaveSAT == "002").ToList();
            if (otras.Count > 0) Atributo(nodo, "TotalOtrasDeducciones", Importe(otras.Sum(d => d.Importe)));
            if (isr.Count > 0) Atributo(nodo, "TotalImpuestosRetenidos", Importe(isr.Sum(d => d.Importe)));
            foreach (PartidaCfdiNomina d in deducciones)
            {
                XmlElement e = Elemento(doc, nodo, "nomina12", "Deduccion", NsNomina);
                Atributo(e, "TipoDeduccion", d.ClaveSAT);
                Atributo(e, "Clave", d.ClaveSAT);
                Atributo(e, "Concepto", d.Concepto);
                Atributo(e, "Importe", Importe(d.Importe));
            }
        }

        private static void NodoOtrosPagos(XmlDocument doc, XmlElement nomina, List<PartidaCfdiNomina> otros)
        {
            XmlElement nodo = Elemento(doc, nomina, "nomina12", "OtrosPagos", NsNomina);
            foreach (PartidaCfdiNomina o in otros)
            {
                XmlElement e = Elemento(doc, nodo, "nomina12", "OtroPago", NsNomina);
                Atributo(e, "TipoOtroPago", o.ClaveSAT);
                Atributo(e, "Clave", o.ClaveSAT);
                Atributo(e, "Concepto", o.Concepto);
                Atributo(e, "Importe", Importe(o.Importe));
                if (o.ClaveSAT == "002")
                {
                    Atributo(Elemento(doc, e, "nomina12", "SubsidioAlEmpleo", NsNomina), "SubsidioCausado", Importe(o.SubsidioCausado ?? o.Importe));
                }
                if (o.ClaveSAT == "004" && o.SaldoAFavor.HasValue && o.AnioSaldoAFavor.HasValue)
                {
                    XmlElement saldo = Elemento(doc, e, "nomina12", "CompensacionSaldosAFavor", NsNomina);
                    Atributo(saldo, "SaldoAFavor", Importe(o.SaldoAFavor.Value));
                    Atributo(saldo, "Año", o.AnioSaldoAFavor.Value.ToString(Inv));
                    Atributo(saldo, "RemanenteSalFav", Importe(o.RemanenteSalFav ?? 0m));
                }
            }
        }

        private static void Recorrer(XmlElement e, StringBuilder sb, ref bool primero, bool esRaiz)
        {
            foreach (XmlAttribute a in e.Attributes)
            {
                if (a.Prefix == "xmlns" || a.Name == "xmlns" || a.NamespaceURI == NsXsi) continue;
                if (esRaiz && (a.LocalName == "Sello" || a.LocalName == "Certificado")) continue;
                if (!primero) sb.Append('|');
                sb.Append(Normalizar(a.Value));
                primero = false;
            }
            foreach (XmlNode hijo in e.ChildNodes)
            {
                if (hijo is XmlElement h) Recorrer(h, sb, ref primero, false);
            }
        }

        private static XmlElement Elemento(XmlDocument doc, XmlElement padre, string prefijo, string nombre, string ns)
        {
            XmlElement e = doc.CreateElement(prefijo, nombre, ns);
            padre?.AppendChild(e);
            return e;
        }

        private static void Atributo(XmlElement e, string nombre, string valor)
        {
            if (string.IsNullOrWhiteSpace(valor)) return;
            e.SetAttribute(nombre, Normalizar(valor));
        }

        private static string Normalizar(string valor) => Espacios.Replace(valor.Trim(), " ");

        private static string Importe(decimal valor) => Math.Round(valor, 2, MidpointRounding.AwayFromZero).ToString("0.00", Inv);

        private static string Fecha(DateTime valor) => valor.ToString("yyyy-MM-dd", Inv);

        private static bool EsPersonaFisica(string rfc) => !string.IsNullOrWhiteSpace(rfc) && rfc.Trim().Length == 13;

        internal static string Antiguedad(DateTime inicio, DateTime fin)
        {
            int semanas = Math.Max(0, ((fin.Date - inicio.Date).Days + 1) / 7);
            return "P" + semanas.ToString(Inv) + "W";
        }
    }
}
