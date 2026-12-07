using NomiMex.Datos;
using NomiMex.Entidades.Configuracion;
using NomiMex.Entidades.Constantes;
using System;
using System.IO;
using System.Text.RegularExpressions;

namespace NomiMex.Negocio
{
    /// <summary>
    /// Reglas de negocio de la configuración técnica de la aplicación: validación de campos
    /// obligatorios, formato de correo, rangos de puertos y existencia de directorios; prueba de
    /// conexión a SQL Server (vía ConfiguracionDAL) y prueba de envío SMTP (vía ServicioCorreo).
    /// </summary>
    public class ConfiguracionBLL : BllBase
    {
        private readonly ConfiguracionDAL _dal = new ConfiguracionDAL();

        /// <summary>
        /// Resultado de la validación escalonada de conexión (Servidor -> Base de Datos).
        /// </summary>
        public class ResultadoValidacionConexion
        {
            public bool ConexionServidorExitosa { get; set; }
            public bool BaseDatosExiste { get; set; }
            public string VersionSqlServer { get; set; }
        }

        /// <summary>Lee la configuración técnica actual.</summary>
        public AppConfiguracion Cargar()
        {
            return Ejecutar(() => _dal.Cargar());
        }

        /// <summary>Valida y guarda la configuración técnica completa.</summary>
        public void Guardar(AppConfiguracion config)
        {
            ValidarConexion(config);
            ValidarCorreoParaGuardar(config);
            ValidarBitacoras(config);
            ValidarOperacion(config);

            Ejecutar(() => _dal.Guardar(config));
        }

        /// <summary>Valida los datos de conexión y abre una conexión real; devuelve la versión del servidor.</summary>
        public string ProbarConexion(AppConfiguracion config)
        {
            ValidarConexion(config);
            return Ejecutar(() => _dal.ProbarConexion(config));
        }

        /// <summary>Crea y verifica un respaldo .bak en una ruta accesible para el servidor SQL.</summary>
        public string CrearRespaldo(AppConfiguracion config)
        {
            ControlAcceso.Exigir(ModuloSistema.Configuracion, AccionSistema.Escribir);
            ValidarConexion(config);
            Validador.Requerido(config.RutaRespaldosLocal, "Ruta de respaldos", 260);
            ValidarDirectorioOpcional(config.RutaRespaldosLocal, "Ruta de respaldos");
            return Ejecutar(() => _dal.CrearRespaldo(config));
        }


        public void ProbarConexionSinBaseDatos(AppConfiguracion config)
        {
            ValidarConexion(config);
            Ejecutar(() => _dal.ProbarConexionSinBaseDatos(config));
        }

        /// <summary>Valida la configuración SMTP y envía un correo de prueba al destinatario indicado.</summary>
        public void EnviarCorreoPrueba(AppConfiguracion config, string destinatario)
        {
            ValidarCorreoParaEnvio(config);

            if (!Validador.EsCorreoValido(destinatario))
            {
                throw new ExcepcionNegocio("Capture un correo de destino válido para la prueba.");
            }

            ServicioCorreo.EnviarPrueba(config, destinatario.Trim());
        }

        #region Validaciones

        private static void ValidarConexion(AppConfiguracion config)
        {
            if (config == null)
            {
                throw new ExcepcionNegocio("No se recibió la configuración.");
            }

            Validador.Requerido(config.ServidorBaseDatos, "Servidor / Instancia", 128);
            Validador.Requerido(config.NombreBaseDatos, "Base de datos", 128);

            if (!config.EsAutenticacionWindows)
            {
                Validador.Requerido(config.UsuarioBaseDatos, "Usuario de SQL Server", 128);
            }

            ValidarRango(config.TiempoEsperaConexion, 1, 600, "Tiempo de espera de conexión");
        }

        private static void ValidarCorreoParaGuardar(AppConfiguracion config)
        {
            // El correo es opcional al guardar: solo se valida cuando ya se capturó un servidor SMTP.
            if (string.IsNullOrWhiteSpace(config.ServidorSmtp))
            {
                return;
            }
            ValidarCorreoComun(config);
        }

        private static void ValidarCorreoParaEnvio(AppConfiguracion config)
        {
            if (config == null)
            {
                throw new ExcepcionNegocio("No se recibió la configuración.");
            }
            Validador.Requerido(config.ServidorSmtp, "Servidor SMTP", 200);
            ValidarCorreoComun(config);
        }

        private static void ValidarCorreoComun(AppConfiguracion config)
        {
            ValidarRango(config.PuertoSmtp, 1, 65535, "Puerto SMTP");

            if (!Validador.EsCorreoValido(config.CorreoRemitente))
            {
                throw new ExcepcionNegocio("El correo remitente no tiene un formato válido.");
            }
        }

        private static void ValidarBitacoras(AppConfiguracion config)
        {
            Validador.Requerido(config.CarpetaLogs, "Carpeta de bitácoras", 260);
            ValidarRango(config.DiasRetencionLogs, 0, 3650, "Días de retención de bitácoras");
            ValidarDirectorioOpcional(config.RutaExportacionRecibos, "Ruta de exportación de recibos");
        }

        private static void ValidarOperacion(AppConfiguracion config)
        {
            ValidarRango(config.MinutosInactividad, 0, 480, "Minutos de inactividad");
            ValidarDirectorioOpcional(config.RutaRespaldosLocal, "Ruta de respaldos local");
        }

        private static void ValidarRango(int valor, int minimo, int maximo, string campo)
        {
            if (valor < minimo || valor > maximo)
            {
                throw new ExcepcionNegocio(
                    "El campo '" + campo + "' debe estar entre " + minimo + " y " + maximo + ".");
            }
        }

        private static void ValidarDirectorioOpcional(string ruta, string campo)
        {
            if (string.IsNullOrWhiteSpace(ruta))
            {
                return;
            }
            if (!Directory.Exists(ruta.Trim()))
            {
                throw new ExcepcionNegocio("La carpeta indicada en '" + campo + "' no existe: " + ruta.Trim());
            }
        }

        #endregion


        /// <summary>
        /// 1. Valida la conexión al servidor/instancia sin base de datos.
        /// 2. Verifica si la base de datos existe.
        /// 3. Si existe, valida la conexión completa contra la base de datos y obtiene la versión de SQL Server.
        /// </summary>
        public ResultadoValidacionConexion ValidarConexionEscalonada(AppConfiguracion config)
        {
            ValidarConexion(config);

            // Paso 1: Validar conexión al motor sin especificar Base de Datos
            Ejecutar(() => _dal.ProbarConexionSinBaseDatos(config));

            // Paso 2: Verificar si la Base de Datos existe en el servidor
            bool existeBd = Ejecutar(() => _dal.ExisteBaseDatos(config));

            if (!existeBd)
            {
                return new ResultadoValidacionConexion
                {
                    ConexionServidorExitosa = true,
                    BaseDatosExiste = false,
                    VersionSqlServer = null
                };
            }

            // Paso 3: Si existe, validar conexión completa ya apuntando a la Base de Datos
            string version = Ejecutar(() => _dal.ProbarConexion(config));

            return new ResultadoValidacionConexion
            {
                ConexionServidorExitosa = true,
                BaseDatosExiste = true,
                VersionSqlServer = version
            };
        }

        /// <summary>
        /// Ejecuta en orden los scripts de instalación de la base de datos desde la carpeta 'script'
        /// ubicada en la raíz de la aplicación. Solo instala cuando la base de datos indicada no existe:
        /// si ya existe se rechaza la operación sin modificarla.
        /// </summary>
        public void CrearBaseDatosDesdeScripts(AppConfiguracion config, Action<string> reportarProgreso = null)
        {
            ValidarConexion(config);

            // El nombre se sustituye como texto dentro de los scripts ($(BaseDatos)): solo letras, números y guion bajo.
            string nombreBase = config.NombreBaseDatos.Trim();
            if (!Regex.IsMatch(nombreBase, "^[A-Za-z0-9_]+$"))
            {
                throw new ExcepcionNegocio("El nombre de la base de datos solo puede contener letras sin acento, números y guion bajo.");
            }

            if (Ejecutar(() => _dal.ExisteBaseDatos(config)))
            {
                throw new ExcepcionNegocio("La base de datos '" + nombreBase + "' ya existe en el servidor. " +
                                           "Solo se puede crear cuando no existe; no se modificó nada. " +
                                           "Si desea usarla, pruebe la conexión y guárdela.");
            }

            string carpetaScripts = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "script");
            if (!Directory.Exists(carpetaScripts))
            {
                throw new ExcepcionNegocio("No se encontró la carpeta de scripts en la ruta: " + carpetaScripts);
            }

            // Orden obligatorio de ejecución
            var scriptsOrdenados = new[]
            {
                new { Archivo = "NomiMex_Instalacion.sql", UsarBD = false },
                new { Archivo = "NomiMex_Complemento_Procedimientos.sql", UsarBD = true },
                new { Archivo = "NomiMex_Semillas_SAT_2026.sql", UsarBD = true },
                new { Archivo = "NomiMex_Semillas_Formulas_SAT.sql", UsarBD = true },
                new { Archivo = "NomiMex_DatosIniciales.sql", UsarBD = true }
            };

            // Validar que todos los archivos existan antes de iniciar la instalación
            foreach (var item in scriptsOrdenados)
            {
                string rutaCompleta = Path.Combine(carpetaScripts, item.Archivo);
                if (!File.Exists(rutaCompleta))
                {
                    throw new ExcepcionNegocio("Falta el archivo de script requerido: " + rutaCompleta);
                }
            }

            // Ejecutar secuencialmente
            foreach (var item in scriptsOrdenados)
            {
                string rutaCompleta = Path.Combine(carpetaScripts, item.Archivo);
                Ejecutar(() => _dal.EjecutarScriptSql(config, rutaCompleta, item.UsarBD, reportarProgreso));
            }
        }
    }
}
