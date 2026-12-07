using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NomiMex.Datos;
using NomiMex.Entidades.Catalogos;
using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Vistas;

namespace NomiMex.Negocio
{
    public class EmpresaBLL : BllBase
    {
        private readonly EmpresaDAL _empresaDal = new EmpresaDAL();
        private readonly EmpresaPeriodicidadDAL _periodicidadDal = new EmpresaPeriodicidadDAL();

        private static readonly Regex RegexRfc = new Regex(
            @"^([A-ZÑ&]{3,4})(\d{2})(0[1-9]|1[0-2])(0[1-9]|[12]\d|3[01])[A-Z\d]{3}$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        private static readonly Regex RegexCurp = new Regex(
            @"^[A-Z][AEIOUX][A-Z]{2}\d{2}(0[1-9]|1[0-2])(0[1-9]|[12]\d|3[01])[HM][A-Z]{2}[B-DF-HJ-NP-TV-Z]{3}[A-Z\d]\d$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        private static readonly Regex RegexCp = new Regex(@"^\d{5}$", RegexOptions.Compiled);

        public List<CatEmpresa> Listar(bool soloActivas = false) => Ejecutar(() => _empresaDal.Listar(soloActivas));

        public void SeleccionarParaSesion(int empresaId)
        {
            ControlAcceso.Exigir(ModuloSistema.Empresa, AccionSistema.Consultar);
            if (empresaId <= 0)
                throw new ExcepcionNegocio("Seleccione una empresa.");
            CatEmpresa empresa = Ejecutar(() => _empresaDal.Listar(true)).FirstOrDefault(e => e.EmpresaId == empresaId);
            if (empresa == null)
                throw new ExcepcionNegocio("La empresa ya no existe o está inactiva. Actualice la lista y seleccione otra.");
            SesionActual.SeleccionarEmpresa(empresa);
        }

        public byte[] ObtenerLogo(int empresaId) => Ejecutar(() => _empresaDal.ObtenerLogo(empresaId));

        public List<EmpresaPeriodicidad> ListarPeriodicidades(int empresaId) => Ejecutar(() => _periodicidadDal.ListarPorEmpresa(empresaId));

        public List<ItemCatalogo> ListarPeriodicidadesItems(int empresaId)
        {
            return ListarPeriodicidades(empresaId).Select(p => new ItemCatalogo { Id = p.PeriodicidadPagoId, Clave = p.PeriodicidadClave, Descripcion = p.Descripcion }).ToList();
        }

        public List<ItemCatalogo> ListarPeriodicidadesItems(int empresaId, bool soloActivas)
        {
            return Ejecutar(() => _periodicidadDal.ListarPorEmpresa(empresaId, soloActivas))
                .Select(p => new ItemCatalogo
                {
                    Id = p.PeriodicidadPagoId,
                    Clave = p.PeriodicidadClave,
                    Descripcion = (p.Descripcion ?? p.PeriodicidadDescripcion) + (p.Activo ? string.Empty : " (inactiva)")
                }).ToList();
        }

        public string BuscarEstadoPorCodigoPostal(string cp)
        {
            if (string.IsNullOrWhiteSpace(cp) || !RegexCp.IsMatch(cp.Trim()))
                return null;
            return Ejecutar(() => _empresaDal.ObtenerEstadoPorCodigoPostal(cp.Trim()));
        }

        public EmpresaPeriodicidad CrearConfiguracionPredeterminada(int periodicidadPagoId, string claveSat, string descripcion)
        {
            bool esSemanal = claveSat == "02";
            return new EmpresaPeriodicidad
            {
                PeriodicidadPagoId = periodicidadPagoId,
                ClavePeriodicidad = claveSat,
                Descripcion = descripcion,
                CalculaSeptimoDia = esSemanal,
                DiaInicio = esSemanal ? (byte)7 : (byte)1,
                DiaFin = esSemanal ? (byte)6 : (byte)7,
                DiaPago = esSemanal ? (byte)6 : (byte)5,
                DiaDescanso = 7,
                TrabajaDomingo = false,
                PorcentajePrimaDominical = 25.00m,
                Activo = true
            };
        }

        public int Guardar(CatEmpresa empresa)
        {
            if (empresa == null)
                throw new ArgumentNullException(nameof(empresa));

            ControlAcceso.Exigir(ModuloSistema.Empresa, AccionSistema.Escribir);

            ValidarDatosEmpresa(empresa);

            if (Ejecutar(() => _empresaDal.ExisteRfc(empresa.RFC, empresa.EmpresaId)))
                throw new ExcepcionNegocio($"El RFC '{empresa.RFC}' ya se encuentra registrado en otra empresa.");

            if (Ejecutar(() => _empresaDal.ObtenerEstadoPorCodigoPostal(empresa.CodigoPostal)) == null)
                throw new ExcepcionNegocio($"El Código Postal fiscal '{empresa.CodigoPostal}' no existe en el catálogo oficial del SAT.");

            if (Ejecutar(() => _empresaDal.ObtenerEstadoPorCodigoPostal(empresa.LugarExpedicion)) == null)
                throw new ExcepcionNegocio($"El Código Postal de Lugar de Expedición '{empresa.LugarExpedicion}' no existe en el catálogo oficial del SAT.");

            byte[] pwdEnc = null, pwdIv = null;
            bool guardarCsd = empresa.ArchivoCer != null || empresa.ArchivoKey != null;
            if (guardarCsd)
            {
                ValidarCertificadoCSD(empresa);
                ProtectorSecretos.Cifrar(empresa.PasswordCSDPlano, out pwdEnc, out pwdIv);
            }

            int empresaId = Ejecutar(() => _empresaDal.Guardar(empresa, guardarCsd, pwdEnc, pwdIv));
            if (SesionActual.EmpresaId == empresaId)
            {
                if (empresa.Activa) SesionActual.SeleccionarEmpresa(empresa);
                else SesionActual.CerrarEmpresa();
            }
            return empresaId;
        }

        public void EliminarLogico(int empresaId)
        {
            ControlAcceso.Exigir(ModuloSistema.Empresa, AccionSistema.Escribir);
            if (empresaId <= 0)
                throw new ExcepcionNegocio("Seleccione una empresa válida.");
            Ejecutar(() => _empresaDal.EliminarLogico(empresaId));
            if (SesionActual.EmpresaId == empresaId)
                SesionActual.CerrarEmpresa();
        }

        /// <summary>Certificados de sello digital activos de la empresa (vacía si aún no se guarda).</summary>
        public List<EmpresaCertificado> ListarCertificados(int empresaId)
        {
            if (empresaId <= 0) return new List<EmpresaCertificado>();
            return Ejecutar(() => _empresaDal.ListarCertificadosActivos(empresaId));
        }

        /// <summary>
        /// Valida el par .cer/.key y lo registra como el certificado activo de la empresa; el anterior queda en
        /// dbo.HistEmpresaCSD con fecha y motivo de baja. Todo ocurre en una transacción.
        /// </summary>
        public void CargarCertificado(int empresaId, byte[] cer, byte[] key, string password)
        {
            ControlAcceso.Exigir(ModuloSistema.Empresa, AccionSistema.Escribir);
            if (empresaId <= 0)
                throw new ExcepcionNegocio("Seleccione una empresa de la lista antes de cargar su certificado.");
            CatEmpresa empresa = Ejecutar(() => _empresaDal.Listar(true)).FirstOrDefault(e => e.EmpresaId == empresaId);
            if (empresa == null)
                throw new ExcepcionNegocio("La empresa no existe o está inactiva.");
            DatosCsd datos = ValidadorCsd.Validar(cer, key, password, empresa.RFC, DateTime.Today);
            if (Ejecutar(() => _empresaDal.ExisteCertificado(datos.NoCertificado)))
                throw new ExcepcionNegocio("El certificado " + datos.NoCertificado + " ya está registrado.");
            ProtectorSecretos.Cifrar(password, out byte[] pwdEnc, out byte[] pwdIv);

            Ejecutar(() => _empresaDal.RegistrarCertificado(empresaId, datos.NoCertificado, datos.VigenciaDesde, datos.VigenciaHasta,
                cer, key, pwdEnc, pwdIv));
        }

        private static void ValidarDatosEmpresa(CatEmpresa e)
        {
            if (string.IsNullOrWhiteSpace(e.RazonSocial))
                throw new ExcepcionNegocio("La Razón Social es obligatoria.");

            if (string.IsNullOrWhiteSpace(e.RFC) || !RegexRfc.IsMatch(e.RFC.Trim()))
                throw new ExcepcionNegocio("El RFC no tiene un formato válido (12 caracteres Moral o 13 caracteres Física).");

            bool esPersonaFisica = e.RFC.Trim().Length == 13;
            if (esPersonaFisica && (string.IsNullOrWhiteSpace(e.CURP) || !RegexCurp.IsMatch(e.CURP.Trim())))
                throw new ExcepcionNegocio("Para Persona Física (RFC de 13 posiciones), la CURP válida es obligatoria.");

            if (!string.IsNullOrWhiteSpace(e.CURP) && !RegexCurp.IsMatch(e.CURP.Trim()))
                throw new ExcepcionNegocio("La CURP capturada no cumple con el formato oficial de 18 caracteres.");

            if (string.IsNullOrWhiteSpace(e.RegistroPatronal))
                throw new ExcepcionNegocio("El Registro Patronal IMSS es obligatorio.");

            if (!e.RegimenFiscalId.HasValue || e.RegimenFiscalId.Value <= 0)
                throw new ExcepcionNegocio("Debe seleccionar el Régimen Fiscal SAT de la empresa.");

            if (string.IsNullOrWhiteSpace(e.CodigoPostal) || !RegexCp.IsMatch(e.CodigoPostal.Trim()))
                throw new ExcepcionNegocio("El Código Postal fiscal debe ser numérico de 5 dígitos.");

            if (string.IsNullOrWhiteSpace(e.LugarExpedicion) || !RegexCp.IsMatch(e.LugarExpedicion.Trim()))
                throw new ExcepcionNegocio("El Lugar de Expedición (C.P.) debe ser numérico de 5 dígitos.");

            if (string.IsNullOrWhiteSpace(e.ClaveEntidadFederativa))
                throw new ExcepcionNegocio("Debe seleccionar la Entidad Federativa.");

            if (e.PrimaRiesgoTrabajoPct.HasValue && (e.PrimaRiesgoTrabajoPct.Value < 0.50m || e.PrimaRiesgoTrabajoPct.Value > 15.00m))
                throw new ExcepcionNegocio("La Prima de Riesgo de Trabajo debe ubicarse entre 0.50000% y 15.00000%.");

            if (e.Periodicidades == null || e.Periodicidades.Count == 0)
                throw new ExcepcionNegocio("Debe configurar al menos una Periodicidad de Pago para la empresa.");

            foreach (var p in e.Periodicidades)
            {
                if (p.DiaInicio < 1 || p.DiaInicio > 7 || p.DiaFin < 1 || p.DiaFin > 7 ||
                    p.DiaPago < 1 || p.DiaPago > 7 || p.DiaDescanso < 1 || p.DiaDescanso > 7)
                {
                    throw new ExcepcionNegocio($"Los días configurados en la periodicidad '{p.Descripcion}' deben estar entre 1 (Lunes) y 7 (Domingo).");
                }

                if (p.PorcentajePrimaDominical < 25.00m || p.PorcentajePrimaDominical > 100.00m)
                {
                    throw new ExcepcionNegocio($"La Prima Dominical en '{p.Descripcion}' no puede ser menor al 25% de ley ni mayor al 100%.");
                }
            }

            if (e.LogoModificado && e.Logo != null && e.Logo.Length > 2 * 1024 * 1024)
                throw new ExcepcionNegocio("El logotipo no debe exceder 2 MB.");
        }

        private static void ValidarCertificadoCSD(CatEmpresa e)
        {
            if (e.ArchivoCer == null || e.ArchivoKey == null)
                throw new ExcepcionNegocio("Para actualizar el CSD debe seleccionar tanto el archivo .cer como el archivo .key.");

            if (string.IsNullOrWhiteSpace(e.PasswordCSDPlano))
                throw new ExcepcionNegocio("Debe ingresar la contraseña de la llave privada (.key) del CSD.");

            // Valida vigencia, pertenencia al RFC de la empresa y correspondencia entre la llave y su contraseña.
            DatosCsd datos = ValidadorCsd.Validar(e.ArchivoCer, e.ArchivoKey, e.PasswordCSDPlano, e.RFC, DateTime.Today);
            e.NoCertificadoCSD = datos.NoCertificado;
            e.VigenciaDesdeCSD = datos.VigenciaDesde;
            e.VigenciaHastaCSD = datos.VigenciaHasta;
        }
    }
}

