using NomiMex.Entidades.Configuracion;
using NomiMex.Negocio;
using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using static NomiMex.Negocio.ConfiguracionBLL;

namespace NomiMex.Presentacion.Formularios
{
    /// <summary>
    /// Configuración técnica e infraestructura local de la aplicación (conexión a BD, correo SMTP,
    /// bitácoras y parámetros generales). Solo depende de NomiMex.Negocio y NomiMex.Entidades: no
    /// construye cadenas de conexión ni usa SqlClient o System.Net.Mail directamente.
    /// </summary>
    public partial class FrmConfiguracion : Form
    {
        private readonly ConfiguracionBLL _configuracion = new();

        // tipo de llamado del formulario : true = desde FrmLogin, false = desde menú de configuración
        private readonly bool _llamadoDesdeLogin;
        private bool _respaldoEnCurso;

        internal bool RespaldoEnCurso { get { return _respaldoEnCurso; } }


        public FrmConfiguracion(bool llamadoDesdeLogin)
        {
            InitializeComponent();
            Icon = Marca.Icono;
            _llamadoDesdeLogin = llamadoDesdeLogin;
        }

        private void FrmConfiguracion_Load(object sender, EventArgs e)
        {
            CargarConfiguracion();
        }

        private void CargarConfiguracion()
        {
            try
            {
                MostrarEnFormulario(_configuracion.Cargar());
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Configuración");
            }
        }

        private void MostrarEnFormulario(AppConfiguracion config)
        {
            TxtServidor.Text = config.ServidorBaseDatos;
            TxtBaseDatos.Text = config.NombreBaseDatos;
            CmbAutenticacion.SelectedIndex = config.EsAutenticacionWindows ? 0 : 1;
            TxtUsuario.Text = config.UsuarioBaseDatos;
            TxtPassword.Text = config.PasswordBaseDatos;
            NudTimeout.Value = Acotar(config.TiempoEsperaConexion, NudTimeout);

            TxtSmtpServidor.Text = config.ServidorSmtp;
            NudPuerto.Value = Acotar(config.PuertoSmtp, NudPuerto);
            ChkSsl.Checked = config.UsarSsl;
            TxtRemitente.Text = config.CorreoRemitente;
            TxtNombreMostrar.Text = config.NombreMostrar;
            TxtSmtpPassword.Text = config.PasswordSmtp;
            TxtAsunto.Text = config.AsuntoRecibo;
            TxtCuerpo.Text = config.CuerpoRecibo;

            TxtCarpetaLogs.Text = config.CarpetaLogs;
            CmbNivelLog.SelectedIndex = AcotarIndice((int)config.Nivel, CmbNivelLog);
            NudDiasRetencion.Value = Acotar(config.DiasRetencionLogs, NudDiasRetencion);
            TxtRutaExportRecibos.Text = config.RutaExportacionRecibos;

            NudMinutosInactividad.Value = Acotar(config.MinutosInactividad, NudMinutosInactividad);
            ChkVerificarConexionInicio.Checked = config.VerificarConexionAlInicio;
            TxtRutaRespaldos.Text = config.RutaRespaldosLocal;

            ActualizarCamposAutenticacion();
        }

        private AppConfiguracion LeerFormulario()
        {
            return new AppConfiguracion
            {
                ServidorBaseDatos = TxtServidor.Text,
                NombreBaseDatos = TxtBaseDatos.Text,
                Autenticacion = CmbAutenticacion.SelectedIndex == 0 ? TipoAutenticacion.Windows : TipoAutenticacion.SqlServer,
                UsuarioBaseDatos = TxtUsuario.Text,
                PasswordBaseDatos = TxtPassword.Text,
                TiempoEsperaConexion = (int)NudTimeout.Value,

                ServidorSmtp = TxtSmtpServidor.Text,
                PuertoSmtp = (int)NudPuerto.Value,
                UsarSsl = ChkSsl.Checked,
                CorreoRemitente = TxtRemitente.Text,
                NombreMostrar = TxtNombreMostrar.Text,
                PasswordSmtp = TxtSmtpPassword.Text,
                AsuntoRecibo = TxtAsunto.Text,
                CuerpoRecibo = TxtCuerpo.Text,

                CarpetaLogs = TxtCarpetaLogs.Text,
                Nivel = (NivelBitacora)Math.Max(0, CmbNivelLog.SelectedIndex),
                DiasRetencionLogs = (int)NudDiasRetencion.Value,
                RutaExportacionRecibos = TxtRutaExportRecibos.Text,

                MinutosInactividad = (int)NudMinutosInactividad.Value,
                VerificarConexionAlInicio = ChkVerificarConexionInicio.Checked,
                RutaRespaldosLocal = TxtRutaRespaldos.Text
            };
        }

        private void CmbAutenticacion_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarCamposAutenticacion();
        }

        private void ActualizarCamposAutenticacion()
        {
            bool usaSql = CmbAutenticacion.SelectedIndex != 0;
            TxtUsuario.Enabled = usaSql;
            TxtPassword.Enabled = usaSql;
            ChkMostrarPassword.Enabled = usaSql;
        }

        private void ChkMostrarPassword_CheckedChanged(object sender, EventArgs e)
        {
            TxtPassword.UseSystemPasswordChar = !ChkMostrarPassword.Checked;
        }

        private void ChkMostrarSmtp_CheckedChanged(object sender, EventArgs e)
        {
            TxtSmtpPassword.UseSystemPasswordChar = !ChkMostrarSmtp.Checked;
        }

        private void FrmConfiguracion_Shown(object sender, EventArgs e)
        {
            if (_llamadoDesdeLogin)
            {
                TabCorreo.Visible = false;
                TabBitacoras.Visible = false;
                TabGeneral.Visible = false;
                BtnGuardar.Visible = false;
                BtnCancelar.Visible = false;

                BtnGuardaConexion.Visible = true;
                BtnGuardaConexion.Enabled = false; // Se habilita hasta que exista la BD y conecte

                BtnCrearBD.Visible = true;
                BtnCrearBD.Enabled = false;        // Se habilita solo si conecta al servidor y NO existe la BD

                TxtScrptsBD.Visible = true;
                TxtScrptsBD.ReadOnly = true;
            }
        }

        private void BtnProbarConexion_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                BtnProbarConexion.Enabled = false;
                BtnCrearBD.Enabled = false;
                BtnGuardaConexion.Enabled = false;
                LblEstadoConexion.Text = "Conectando...";

                AppConfiguracion config = LeerFormulario();

                if (_llamadoDesdeLogin)
                {
                    ResultadoValidacionConexion resultado = _configuracion.ValidarConexionEscalonada(config);

                    if (resultado.BaseDatosExiste)
                    {
                        LblEstadoConexion.ForeColor = System.Drawing.Color.FromArgb(0, 135, 90);
                        LblEstadoConexion.Text = "Conexión correcta. SQL Server " + resultado.VersionSqlServer;
                        BtnCrearBD.Enabled = false;
                        BtnGuardaConexion.Enabled = true;

                        Mensajes.Informacion(
                            "La conexión con el servidor y la base de datos se estableció correctamente.",
                            "Probar conexión");
                    }
                    else
                    {
                        LblEstadoConexion.ForeColor = System.Drawing.Color.FromArgb(180, 83, 9);
                        LblEstadoConexion.Text = "Servidor conectado, pero la base de datos no existe.";
                        BtnCrearBD.Enabled = true;
                        BtnGuardaConexion.Enabled = false;

                        Mensajes.Advertencia(
                            $"Se conectó correctamente al servidor '{config.ServidorBaseDatos}', pero la base de datos '{config.NombreBaseDatos}' no existe.\n\n" +
                            "Puede crearla ahora presionando el botón 'Crear Base de Datos'.",
                            "Base de datos no encontrada");
                    }
                }
                else
                {
                    string version = _configuracion.ProbarConexion(config);
                    LblEstadoConexion.ForeColor = System.Drawing.Color.FromArgb(0, 135, 90);
                    LblEstadoConexion.Text = "Conexión correcta. SQL Server " + version;
                    Mensajes.Informacion("La conexión con la base de datos se estableció correctamente.", "Probar conexión");
                }
            }
            catch (Exception ex)
            {
                LblEstadoConexion.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
                LblEstadoConexion.Text = "No fue posible conectar.";
                BtnCrearBD.Enabled = false;
                BtnGuardaConexion.Enabled = false;
                Mensajes.Mostrar(ex, "Probar conexión");
            }
            finally
            {
                Cursor = Cursors.Default;
                BtnProbarConexion.Enabled = true;
            }
        }

        private async void BtnCrearBD_Click(object sender, EventArgs e)
        {
            AppConfiguracion config = LeerFormulario();
            TxtScrptsBD.Clear();

            try
            {
                Cursor = Cursors.WaitCursor;
                BtnCrearBD.Enabled = false;
                BtnProbarConexion.Enabled = false;
                BtnGuardaConexion.Enabled = false;
                LblEstadoConexion.ForeColor = System.Drawing.Color.FromArgb(30, 64, 175);
                LblEstadoConexion.Text = "Instalando base de datos...";

                Action<string> registrarLog = mensaje =>
                {
                    if (TxtScrptsBD.InvokeRequired)
                    {
                        TxtScrptsBD.BeginInvoke(new Action(() =>
                        {
                            TxtScrptsBD.AppendText(mensaje + Environment.NewLine);
                        }));
                    }
                    else
                    {
                        TxtScrptsBD.AppendText(mensaje + Environment.NewLine);
                    }
                };

                // 1. Ejecutar los scripts en segundo plano para mantener la UI responsiva
                await Task.Run(() => _configuracion.CrearBaseDatosDesdeScripts(config, registrarLog));

                // 2. Guardar la configuración en App.config (cifrada con DPAPI)
                registrarLog("Guardando configuración en App.config...");
                _configuracion.Guardar(config);

                LblEstadoConexion.ForeColor = System.Drawing.Color.FromArgb(0, 135, 90);
                LblEstadoConexion.Text = "Base de datos creada y configurada.";

                Mensajes.Informacion(
                    "La base de datos se instaló correctamente y la configuración ha sido guardada.\n\nLa aplicación se reiniciará ahora.",
                    "Instalación completada");

                // 3. Reiniciar la aplicación
                Application.Restart();
                Environment.Exit(0);
            }
            catch (Exception ex)
            {
                LblEstadoConexion.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
                LblEstadoConexion.Text = "Error al crear la base de datos.";
                BtnCrearBD.Enabled = true;
                BtnProbarConexion.Enabled = true;
                Mensajes.Mostrar(ex, "Crear base de datos");
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void BtnGuardaConexion_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                BtnGuardaConexion.Enabled = false;

                AppConfiguracion config = LeerFormulario();
                _configuracion.ProbarConexion(config);
                _configuracion.Guardar(config);

                Mensajes.Informacion(
                    "La configuración de conexión se guardó correctamente. La aplicación se reiniciará.",
                    "Configuración");

                Application.Restart();
                Environment.Exit(0);
            }
            catch (Exception ex)
            {
                BtnGuardaConexion.Enabled = true;
                Mensajes.Mostrar(ex, "Guardar conexión");
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void BtnEnviarPrueba_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                BtnEnviarPrueba.Enabled = false;

                _configuracion.EnviarCorreoPrueba(LeerFormulario(), TxtCorreoPrueba.Text);

                Mensajes.Informacion("El correo de prueba se envió correctamente.", "Correo de prueba");
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Correo de prueba");
            }
            finally
            {
                Cursor = Cursors.Default;
                BtnEnviarPrueba.Enabled = true;
            }
        }

        private void BtnExaminarLogs_Click(object sender, EventArgs e)
        {
            SeleccionarCarpeta(TxtCarpetaLogs);
        }

        private void BtnExaminarExport_Click(object sender, EventArgs e)
        {
            SeleccionarCarpeta(TxtRutaExportRecibos);
        }

        private void BtnExaminarRespaldos_Click(object sender, EventArgs e)
        {
            SeleccionarCarpeta(TxtRutaRespaldos);
        }

        private async void BtnCrearRespaldo_Click(object sender, EventArgs e)
        {
            AppConfiguracion config = LeerFormulario();
            if (!Mensajes.Confirmar("Se creará y verificará un respaldo de la base indicada. La ruta debe ser accesible " +
                                   "para el servicio de SQL Server. ¿Desea continuar?", "Respaldo"))
                return;

            try
            {
                _respaldoEnCurso = true;
                BtnCrearRespaldo.Enabled = false;
                BtnGuardar.Enabled = false;
                BtnCancelar.Enabled = false;
                Cursor = Cursors.WaitCursor;
                string ruta = await Task.Run(() => _configuracion.CrearRespaldo(config));
                Mensajes.Informacion("Respaldo creado y verificado:\n" + ruta, "Respaldo");
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Respaldo");
            }
            finally
            {
                _respaldoEnCurso = false;
                BtnCrearRespaldo.Enabled = true;
                BtnGuardar.Enabled = true;
                BtnCancelar.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_respaldoEnCurso && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Mensajes.Advertencia("Espere a que termine el respaldo antes de cerrar la configuración.", "Respaldo");
            }
            base.OnFormClosing(e);
        }

        private void SeleccionarCarpeta(TextBox destino)
        {
            if (!string.IsNullOrWhiteSpace(destino.Text) && Directory.Exists(destino.Text))
            {
                folderBrowserDialog.SelectedPath = destino.Text;
            }

            if (folderBrowserDialog.ShowDialog(this) == DialogResult.OK)
            {
                destino.Text = folderBrowserDialog.SelectedPath;
            }
        }

        private void BtnAbrirCarpetaLogs_Click(object sender, EventArgs e)
        {
            string carpeta = TxtCarpetaLogs.Text.Trim();
            if (string.IsNullOrEmpty(carpeta) || !Directory.Exists(carpeta))
            {
                Mensajes.Advertencia("La carpeta de bitácoras indicada no existe todavía. Guarde la configuración para crearla.",
                    "Bitácoras");
                return;
            }

            try
            {
                Process.Start("explorer.exe", carpeta);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Bitácoras");
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                BtnGuardar.Enabled = false;

                _configuracion.Guardar(LeerFormulario());

                Mensajes.Informacion("La configuración se guardó correctamente.", "Configuración");
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Configuración");
            }
            finally
            {
                Cursor = Cursors.Default;
                BtnGuardar.Enabled = true;
            }
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private static decimal Acotar(int valor, NumericUpDown control)
        {
            if (valor < control.Minimum)
            {
                return control.Minimum;
            }
            if (valor > control.Maximum)
            {
                return control.Maximum;
            }
            return valor;
        }

        private static int AcotarIndice(int indice, ComboBox combo)
        {
            if (indice < 0)
            {
                return 0;
            }
            if (indice > combo.Items.Count - 1)
            {
                return combo.Items.Count - 1;
            }
            return indice;
        }
    }
}
