using NomiMex.Datos;
using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Vistas;
using Org.BouncyCastle.Crypto.Parameters;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Xml;

namespace NomiMex.Negocio
{
    /// <summary>Resultado de una operación masiva sobre CFDI.</summary>
    public class ResultadoCfdi
    {
        public int CFDIId { get; set; }
        public bool Exito { get; set; }
        public string Mensaje { get; set; }
    }

    /// <summary>CFDI de nómina (M10): sellado CSD, XML 4.0 + Nómina 1.2, timbrado y cancelación con el PAC configurado.</summary>
    public class CfdiBLL : BllBase
    {
        private readonly CfdiDAL _dal = new CfdiDAL();
        private readonly PeriodoDAL _periodoDal = new PeriodoDAL();

        public List<CfdiNominaListado> Listar(int empresaId, int periodoId)
        {
            ControlAcceso.Exigir(ModuloSistema.Recibos, AccionSistema.Consultar);
            ValidarPeriodo(empresaId, periodoId);
            return Ejecutar(() => _dal.ListarPorPeriodo(empresaId, periodoId));
        }

        public List<CfdiEvento> ListarEventos(int empresaId, int cfdiId)
        {
            ControlAcceso.Exigir(ModuloSistema.Recibos, AccionSistema.Consultar);
            SesionActual.ExigirEmpresa(empresaId);
            return Ejecutar(() => _dal.ListarEventos(empresaId, cfdiId));
        }

        public List<ItemCatalogo> ListarMotivosCancelacion()
        {
            ControlAcceso.Exigir(ModuloSistema.Recibos, AccionSistema.Consultar);
            return Ejecutar(() => _dal.ListarMotivosCancelacion());
        }

        /// <summary>
        /// Revisión previa sin sellar ni consumir folio: datos obligatorios, reglas del SAT y totales, con la indicación de dónde
        /// corregir cada observación.
        /// </summary>
        public List<ResultadoCfdi> Prevalidar(int empresaId, IEnumerable<int> cfdiIds)
        {
            ControlAcceso.Exigir(ModuloSistema.Recibos, AccionSistema.Consultar);
            SesionActual.ExigirEmpresa(empresaId);
            CsdEmpresa csd = Ejecutar(() => _dal.ObtenerCsdVigente(empresaId, DateTime.Now));
            var resultados = new List<ResultadoCfdi>();
            foreach (int id in cfdiIds)
            {
                var r = new ResultadoCfdi { CFDIId = id };
                try
                {
                    ComprobanteNomina c = Ejecutar(() => _dal.Prevalidar(empresaId, id));
                    List<string> observaciones = GeneradorCfdiNomina.Revisar(c, false);
                    if (csd == null) observaciones.Insert(0, "La empresa no tiene un CSD vigente → Catálogo de empresas › Certificados CSD.");
                    r.Exito = observaciones.Count == 0;
                    r.Mensaje = r.Exito ? "Sin observaciones" : "Recibo " + c.ReciboId + ": " + string.Join(" ", observaciones);
                }
                catch (ExcepcionNegocio ex)
                {
                    r.Mensaje = ex.Message;
                }
                resultados.Add(r);
            }
            return resultados;
        }

        /// <summary>Congela datos fiscales, asigna folio, genera la cadena original y sella cada CFDI con el CSD vigente.</summary>
        public List<ResultadoCfdi> Sellar(int empresaId, IEnumerable<int> cfdiIds)
        {
            ControlAcceso.Exigir(ModuloSistema.Nomina, AccionSistema.Autorizar);
            SesionActual.ExigirEmpresa(empresaId);
            DateTime ahora = DateTime.Now;
            CsdEmpresa csd = Ejecutar(() => _dal.ObtenerCsdVigente(empresaId, ahora));
            if (csd == null || csd.Certificado == null || csd.Llave == null)
                throw new ExcepcionNegocio("La empresa no tiene un CSD vigente con llave privada. Regístrelo en el catálogo de empresas.");

            X509Certificate2 certificado = ValidadorCsd.LeerCertificado(csd.Certificado);
            string password = ProtectorSecretos.Descifrar(csd.PasswordCifrado, csd.PasswordIV);
            RsaPrivateCrtKeyParameters llave = ValidadorCsd.AbrirLlave(certificado, csd.Llave, password);

            var resultados = new List<ResultadoCfdi>();
            foreach (int id in cfdiIds)
            {
                var r = new ResultadoCfdi { CFDIId = id };
                try
                {
                    Ejecutar(() => _dal.Preparar(empresaId, id, c =>
                    {
                        c.Fecha = new DateTime(ahora.Year, ahora.Month, ahora.Day, ahora.Hour, ahora.Minute, ahora.Second);
                        c.NoCertificado = csd.NoCertificado;
                        string cadena = GeneradorCfdiNomina.CadenaOriginal(GeneradorCfdiNomina.Construir(c));
                        string sello = GeneradorCfdiNomina.Sellar(cadena, llave);
                        if (!GeneradorCfdiNomina.VerificarSello(cadena, sello, certificado))
                            throw new ExcepcionNegocio("El sello generado no se pudo verificar con el certificado.");
                        return Tuple.Create(cadena, sello);
                    }, DispersionBLL.Usuario()));
                    r.Exito = true;
                    r.Mensaje = "Sellado";
                }
                catch (ExcepcionNegocio ex)
                {
                    r.Mensaje = ex.Message;
                }
                resultados.Add(r);
            }
            return resultados;
        }

        /// <summary>XML del CFDI: el timbrado si existe; si no, el sellado regenerado (debe coincidir con la cadena guardada).</summary>
        public string ObtenerXml(int empresaId, int cfdiId)
        {
            ControlAcceso.Exigir(ModuloSistema.Recibos, AccionSistema.Consultar);
            SesionActual.ExigirEmpresa(empresaId);
            ComprobanteNomina c = Ejecutar(() => _dal.ObtenerComprobante(empresaId, cfdiId));
            if (c == null) throw new ExcepcionNegocio("El CFDI no existe en la empresa activa.");
            if (!string.IsNullOrEmpty(c.XmlTimbrado)) return c.XmlTimbrado;
            if (string.IsNullOrEmpty(c.SelloGuardado)) throw new ExcepcionNegocio("El CFDI aún no está sellado.");
            return Ejecutar(() => XmlSellado(empresaId, c));
        }

        public List<ResultadoCfdi> Timbrar(int empresaId, IEnumerable<int> cfdiIds)
        {
            ControlAcceso.Exigir(ModuloSistema.Nomina, AccionSistema.Autorizar);
            SesionActual.ExigirEmpresa(empresaId);
            IProveedorPac pac = ProveedoresPac.Exigir();
            var resultados = new List<ResultadoCfdi>();
            foreach (int id in cfdiIds)
            {
                var r = new ResultadoCfdi { CFDIId = id };
                try
                {
                    string xml = ObtenerXml(empresaId, id);
                    ResultadoPac p = pac.Timbrar(xml);
                    if (p.Exito)
                    {
                        string cadenaSat = GeneradorCfdiNomina.CadenaTimbre(p.UUID, p.FechaTimbrado, p.RfcProvCertif, LeerSello(xml), p.NoCertificadoSAT);
                        Ejecutar(() => _dal.RegistrarTimbre(empresaId, id, p.UUID, p.FechaTimbrado, p.SelloSAT, p.NoCertificadoSAT,
                            p.RfcProvCertif, cadenaSat, p.XmlTimbrado, DispersionBLL.Usuario()));
                        r.Exito = true;
                        r.Mensaje = "UUID " + p.UUID;
                    }
                    else
                    {
                        Ejecutar(() => _dal.RegistrarError(empresaId, id, p.Codigo, p.Mensaje, DispersionBLL.Usuario()));
                        r.Mensaje = p.Codigo + " " + p.Mensaje;
                    }
                }
                catch (ExcepcionNegocio ex)
                {
                    r.Mensaje = ex.Message;
                }
                resultados.Add(r);
            }
            return resultados;
        }

        public void Cancelar(int empresaId, int cfdiId, ItemCatalogo motivo, Guid? uuidSustitucion)
        {
            ControlAcceso.Exigir(ModuloSistema.Nomina, AccionSistema.Autorizar);
            SesionActual.ExigirEmpresa(empresaId);
            if (motivo == null) throw new ExcepcionNegocio("Seleccione el motivo de cancelación.");
            IProveedorPac pac = ProveedoresPac.Exigir();
            ComprobanteNomina c = Ejecutar(() => _dal.ObtenerComprobante(empresaId, cfdiId));
            if (c == null || !c.UUID.HasValue) throw new ExcepcionNegocio("Solo se pueden cancelar CFDI timbrados.");

            CsdCancelacion csd = CsdParaCancelar(empresaId);
            Ejecutar(() => _dal.SolicitarCancelacion(empresaId, cfdiId, motivo.Id, uuidSustitucion, DispersionBLL.Usuario()));
            ResultadoPac p = pac.Cancelar(c.EmisorRfc, c.UUID.Value, motivo.Clave, uuidSustitucion, csd);
            Ejecutar(() => _dal.ResolverCancelacion(empresaId, cfdiId, p.Exito, p.Acuse, p.Codigo + " " + p.Mensaje, DispersionBLL.Usuario()));
            if (!p.Exito) throw new ExcepcionNegocio("El SAT rechazó la cancelación: " + p.Mensaje);
        }

        /// <summary>Genera un CFDI pendiente que sustituye (relación 04) a uno timbrado.</summary>
        public int CrearSustituto(int empresaId, int cfdiId)
        {
            ControlAcceso.Exigir(ModuloSistema.Nomina, AccionSistema.Autorizar);
            SesionActual.ExigirEmpresa(empresaId);
            return Ejecutar(() => _dal.CrearSustituto(empresaId, cfdiId, DispersionBLL.Usuario()));
        }

        // El SAT exige que la solicitud de cancelación se firme con un CSD vigente del emisor
        private CsdCancelacion CsdParaCancelar(int empresaId)
        {
            CsdEmpresa csd = Ejecutar(() => _dal.ObtenerCsdVigente(empresaId, DateTime.Now));
            if (csd == null || csd.Certificado == null || csd.Llave == null)
                throw new ExcepcionNegocio("La empresa no tiene un CSD vigente con llave privada para firmar la cancelación.");
            X509Certificate2 certificado = ValidadorCsd.LeerCertificado(csd.Certificado);
            string password = ProtectorSecretos.Descifrar(csd.PasswordCifrado, csd.PasswordIV);
            return new CsdCancelacion { CertificadoDer = certificado.RawData, Llave = ValidadorCsd.AbrirLlave(certificado, csd.Llave, password) };
        }

        private string XmlSellado(int empresaId, ComprobanteNomina c)
        {
            byte[] cer = _dal.ObtenerCertificado(empresaId, c.NoCertificado);
            if (cer == null) throw new ExcepcionNegocio("No se encontró el certificado " + c.NoCertificado + " con que se selló el CFDI.");
            XmlDocument doc = GeneradorCfdiNomina.Construir(c, c.SelloGuardado, Convert.ToBase64String(ValidadorCsd.LeerCertificado(cer).RawData));
            if (GeneradorCfdiNomina.CadenaOriginal(doc) != c.CadenaOriginalGuardada)
                throw new ExcepcionNegocio("Los datos del recibo " + c.ReciboId + " cambiaron después de sellar; vuelva a sellar el CFDI.");
            return GeneradorCfdiNomina.Serializar(doc);
        }

        private static string LeerSello(string xml)
        {
            var doc = new XmlDocument();
            doc.LoadXml(xml);
            return doc.DocumentElement.GetAttribute("Sello");
        }

        private void ValidarPeriodo(int empresaId, int periodoId)
        {
            SesionActual.ExigirEmpresa(empresaId);
            PeriodoResumen periodo = Ejecutar(() => _periodoDal.ObtenerPorId(periodoId));
            if (periodo == null || periodo.EmpresaId != empresaId)
                throw new ExcepcionNegocio("El periodo seleccionado no corresponde a la empresa.");
        }
    }
}
