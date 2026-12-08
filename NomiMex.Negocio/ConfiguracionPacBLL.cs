using NomiMex.Datos;
using NomiMex.Entidades.Catalogos;
using NomiMex.Entidades.Constantes;
using System;

namespace NomiMex.Negocio
{
    /// <summary>Datos del PAC que se muestran y capturan en la pantalla de configuración (la contraseña nunca se devuelve).</summary>
    public class ConfiguracionPac
    {
        public string Proveedor { get; set; }
        public bool Pruebas { get; set; }
        public string UrlTimbrado { get; set; }
        public string UrlCancelacion { get; set; }
        public string Usuario { get; set; }
        public bool TienePassword { get; set; }
    }

    /// <summary>
    /// Configuración del PAC en CatParametrosSistema: proveedor, ambiente (pruebas o producción), direcciones y credenciales.
    /// La contraseña se guarda cifrada con AES (ProtectorSecretos) como "IV:cifrado" en Base64.
    /// </summary>
    public class ConfiguracionPacBLL : BllBase
    {
        private readonly ParametrosSistemaDAL _dal = new ParametrosSistemaDAL();

        public ConfiguracionPac Obtener()
        {
            ControlAcceso.Exigir(ModuloSistema.Configuracion, AccionSistema.Consultar);
            CatParametrosSistema p = Ejecutar(() => _dal.Obtener()) ?? new CatParametrosSistema();
            return new ConfiguracionPac
            {
                Proveedor = string.IsNullOrWhiteSpace(p.PacProveedorNombre) ? FinkokPac.Nombre : p.PacProveedorNombre,
                Pruebas = p.ModoTimbradoPruebas,
                UrlTimbrado = p.PacEndpointTimbrado ?? UrlTimbradoPredeterminada(p.ModoTimbradoPruebas),
                UrlCancelacion = p.PacEndpointCancelacion ?? UrlCancelacionPredeterminada(p.ModoTimbradoPruebas),
                Usuario = p.PacUsuario,
                TienePassword = !string.IsNullOrEmpty(p.PacPasswordCifrado)
            };
        }

        public static string UrlTimbradoPredeterminada(bool pruebas) => pruebas ? FinkokPac.UrlTimbradoDemo : FinkokPac.UrlTimbradoProduccion;
        public static string UrlCancelacionPredeterminada(bool pruebas) => pruebas ? FinkokPac.UrlCancelacionDemo : FinkokPac.UrlCancelacionProduccion;

        /// <summary>Guarda la configuración; <paramref name="passwordNueva"/> vacía conserva la contraseña almacenada.</summary>
        public void Guardar(ConfiguracionPac c, string passwordNueva)
        {
            ControlAcceso.Exigir(ModuloSistema.Configuracion, AccionSistema.Escribir);
            Validar(c);
            if (!c.TienePassword && string.IsNullOrEmpty(passwordNueva))
                throw new ExcepcionNegocio("Capture la contraseña del PAC.");
            CatParametrosSistema p = Ejecutar(() => _dal.Obtener()) ?? new CatParametrosSistema();
            p.PacProveedorNombre = c.Proveedor;
            p.ModoTimbradoPruebas = c.Pruebas;
            p.PacEndpointTimbrado = c.UrlTimbrado.Trim();
            p.PacEndpointCancelacion = c.UrlCancelacion.Trim();
            p.PacUsuario = c.Usuario.Trim();
            p.PacPasswordCifrado = string.IsNullOrEmpty(passwordNueva) ? null : CifrarPassword(passwordNueva);
            Ejecutar(() => _dal.Guardar(p));
        }

        /// <summary>Prueba la conexión y las credenciales sin timbrar; si no se captura contraseña usa la guardada.</summary>
        public ResultadoPac ProbarCredenciales(ConfiguracionPac c, string password)
        {
            ControlAcceso.Exigir(ModuloSistema.Configuracion, AccionSistema.Consultar);
            Validar(c);
            if (string.IsNullOrEmpty(password))
            {
                CatParametrosSistema p = Ejecutar(() => _dal.Obtener());
                if (p == null || string.IsNullOrEmpty(p.PacPasswordCifrado)) throw new ExcepcionNegocio("Capture la contraseña del PAC.");
                password = DescifrarPassword(p.PacPasswordCifrado);
            }
            return new FinkokPac(c.UrlTimbrado, c.UrlCancelacion, c.Usuario, password).ProbarCredenciales();
        }

        /// <summary>PAC con la configuración guardada, o null si aún no hay usuario y contraseña capturados.</summary>
        internal static IProveedorPac CrearProveedorConfigurado()
        {
            CatParametrosSistema p = new ParametrosSistemaDAL().Obtener();
            if (p == null || string.IsNullOrWhiteSpace(p.PacUsuario) || string.IsNullOrEmpty(p.PacPasswordCifrado)) return null;
            if (!string.IsNullOrWhiteSpace(p.PacProveedorNombre) &&
                !string.Equals(p.PacProveedorNombre, FinkokPac.Nombre, StringComparison.OrdinalIgnoreCase))
                throw new ExcepcionNegocio("El PAC configurado (" + p.PacProveedorNombre + ") no está soportado; el sistema integra " + FinkokPac.Nombre + ".");
            return new FinkokPac(p.PacEndpointTimbrado ?? UrlTimbradoPredeterminada(p.ModoTimbradoPruebas),
                                 p.PacEndpointCancelacion ?? UrlCancelacionPredeterminada(p.ModoTimbradoPruebas),
                                 p.PacUsuario, DescifrarPassword(p.PacPasswordCifrado));
        }

        private static void Validar(ConfiguracionPac c)
        {
            if (c == null) throw new ExcepcionNegocio("Capture la configuración del PAC.");
            if (!string.Equals(c.Proveedor, FinkokPac.Nombre, StringComparison.OrdinalIgnoreCase))
                throw new ExcepcionNegocio("Por ahora el sistema integra únicamente al PAC " + FinkokPac.Nombre + ".");
            c.Proveedor = FinkokPac.Nombre;
            c.Usuario = Validador.Requerido(c.Usuario, "Usuario del PAC", 100);
            foreach (string url in new[] { c.UrlTimbrado, c.UrlCancelacion })
            {
                Uri uri;
                if (!Uri.TryCreate((url ?? "").Trim(), UriKind.Absolute, out uri) || uri.Scheme != Uri.UriSchemeHttps)
                    throw new ExcepcionNegocio("Las direcciones del PAC deben ser URL https válidas.");
            }
            bool demo = c.UrlTimbrado.IndexOf("demo-", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        c.UrlCancelacion.IndexOf("demo-", StringComparison.OrdinalIgnoreCase) >= 0;
            if (demo != c.Pruebas)
                throw new ExcepcionNegocio(c.Pruebas
                    ? "En ambiente de pruebas use las direcciones demo de Finkok."
                    : "En producción no use las direcciones demo de Finkok.");
        }

        internal static string CifrarPassword(string password)
        {
            byte[] cifrado, iv;
            ProtectorSecretos.Cifrar(password, out cifrado, out iv);
            return Convert.ToBase64String(iv) + ":" + Convert.ToBase64String(cifrado);
        }

        internal static string DescifrarPassword(string guardado)
        {
            string[] partes = (guardado ?? "").Split(':');
            if (partes.Length != 2) throw new ExcepcionNegocio("La contraseña del PAC guardada no es válida; vuelva a capturarla.");
            try { return ProtectorSecretos.Descifrar(Convert.FromBase64String(partes[1]), Convert.FromBase64String(partes[0])); }
            catch (FormatException) { throw new ExcepcionNegocio("La contraseña del PAC guardada no es válida; vuelva a capturarla."); }
            catch (System.Security.Cryptography.CryptographicException)
            {
                throw new ExcepcionNegocio("No se pudo descifrar la contraseña del PAC (¿cambió la clave CsdClaveCifrado?); vuelva a capturarla.");
            }
        }
    }
}
