using NomiMex.Entidades.Configuracion;
using NomiMex.Negocio;
using NomiMex.Entidades.Constantes;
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
            // Antes de iniciar sesión no hay usuario ni permisos para consultar las bitácoras en la base de datos.
            btnVerBitacoras.Visible = !_llamadoDesdeLogin;
            lblReglasCalculo.Visible = btnFormulasCalculo.Visible = !_llamadoDesdeLogin;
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
            txtServidor.Text = config.ServidorBaseDatos;
            txtBaseDatos.Text = config.NombreBaseDatos;
            cmbAutenticacion.SelectedIndex = config.EsAutenticacionWindows ? 0 : 1;
            txtUsuario.Text = config.UsuarioBaseDatos;
            txtPassword.Text = config.PasswordBaseDatos;
            nudTimeout.Value = Acotar(config.TiempoEsperaConexion, nudTimeout);

            txtSmtpServidor.Text = config.ServidorSmtp;
            nudPuerto.Value = Acotar(config.PuertoSmtp, nudPuerto);
            chkSsl.Checked = config.UsarSsl;
            txtRemitente.Text = config.CorreoRemitente;
            txtNombreMostrar.Text = config.NombreMostrar;
            txtSmtpPassword.Text = config.PasswordSmtp;
            txtAsunto.Text = config.AsuntoRecibo;
            txtCuerpo.Text = config.CuerpoRecibo;

            txtCarpetaLogs.Text = config.CarpetaLogs;
            cmbNivelLog.SelectedIndex = AcotarIndice((int)config.Nivel, cmbNivelLog);
            nudDiasRetencion.Value = Acotar(config.DiasRetencionLogs, nudDiasRetencion);
            txtRutaExportRecibos.Text = config.RutaExportacionRecibos;

            nudMinutosInactividad.Value = Acotar(config.MinutosInactividad, nudMinutosInactividad);
            chkVerificarConexionInicio.Checked = config.VerificarConexionAlInicio;
            txtRutaRespaldos.Text = config.RutaRespaldosLocal;

            ActualizarCamposAutenticacion();
        }

        private AppConfiguracion LeerFormulario()
        {
            return new AppConfiguracion
            {
                ServidorBaseDatos = txtServidor.Text,
                NombreBaseDatos = txtBaseDatos.Text,
                Autenticacion = cmbAutenticacion.SelectedIndex == 0 ? TipoAutenticacion.Windows : TipoAutenticacion.SqlServer,
                UsuarioBaseDatos = txtUsuario.Text,
                PasswordBaseDatos = txtPassword.Text,
                TiempoEsperaConexion = (int)nudTimeout.Value,

                ServidorSmtp = txtSmtpServidor.Text,
                PuertoSmtp = (int)nudPuerto.Value,
                UsarSsl = chkSsl.Checked,
                CorreoRemitente = txtRemitente.Text,
                NombreMostrar = txtNombreMostrar.Text,
                PasswordSmtp = txtSmtpPassword.Text,
                AsuntoRecibo = txtAsunto.Text,
                CuerpoRecibo = txtCuerpo.Text,

                CarpetaLogs = txtCarpetaLogs.Text,
                Nivel = (NivelBitacora)Math.Max(0, cmbNivelLog.SelectedIndex),
                DiasRetencionLogs = (int)nudDiasRetencion.Value,
                RutaExportacionRecibos = txtRutaExportRecibos.Text,

                MinutosInactividad = (int)nudMinutosInactividad.Value,
                VerificarConexionAlInicio = chkVerificarConexionInicio.Checked,
                RutaRespaldosLocal = txtRutaRespaldos.Text
            };
        }

        private void cmbAutenticacion_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarCamposAutenticacion();
        }

        private void ActualizarCamposAutenticacion()
        {
            bool usaSql = cmbAutenticacion.SelectedIndex != 0;
            txtUsuario.Enabled = usaSql;
            txtPassword.Enabled = usaSql;
            chkMostrarPassword.Enabled = usaSql;
        }

        private void chkMostrarPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkMostrarPassword.Checked;
        }

        private void chkMostrarSmtp_CheckedChanged(object sender, EventArgs e)
        {
            txtSmtpPassword.UseSystemPasswordChar = !chkMostrarSmtp.Checked;
        }

        private void FrmConfiguracion_Shown(object sender, EventArgs e)
        {
            if (_llamadoDesdeLogin)
            {
                tabCorreo.Visible = false;
                tabBitacoras.Visible = false;
                tabGeneral.Visible = false;
                btnGuardar.Visible = false;
                btnCancelar.Visible = false;

                btnGuardaConexion.Visible = true;
                btnGuardaConexion.Enabled = false; // Se habilita hasta que exista la BD y conecte

                btnCrearBD.Visible = true;
                btnCrearBD.Enabled = false;        // Se habilita solo si conecta al servidor y NO existe la BD

                txtScrptsBD.Visible = true;
                txtScrptsBD.ReadOnly = true;
            }
        }

        private void btnProbarConexion_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                btnProbarConexion.Enabled = false;
                btnCrearBD.Enabled = false;
                btnGuardaConexion.Enabled = false;
                lblEstadoConexion.Text = "Conectando...";

                AppConfiguracion config = LeerFormulario();

                if (_llamadoDesdeLogin)
                {
                    ResultadoValidacionConexion resultado = _configuracion.ValidarConexionEscalonada(config);

                    if (resultado.BaseDatosExiste)
                    {
                        lblEstadoConexion.ForeColor = System.Drawing.Color.FromArgb(0, 135, 90);
                        lblEstadoConexion.Text = "Conexión correcta. SQL Server " + resultado.VersionSqlServer;
                        btnCrearBD.Enabled = false;
                        btnGuardaConexion.Enabled = true;

                        Mensajes.Informacion(
                            "La conexión con el servidor y la base de datos se estableció correctamente.",
                            "Probar conexión");
                    }
                    else
                    {
                        lblEstadoConexion.ForeColor = System.Drawing.Color.FromArgb(180, 83, 9);
                        lblEstadoConexion.Text = "Servidor conectado, pero la base de datos no existe.";
                        btnCrearBD.Enabled = true;
                        btnGuardaConexion.Enabled = false;

                        Mensajes.Advertencia(
                            $"Se conectó correctamente al servidor '{config.ServidorBaseDatos}', pero la base de datos '{config.NombreBaseDatos}' no existe.\n\n" +
                            "Puede crearla ahora presionando el botón 'Crear Base de Datos'.",
                            "Base de datos no encontrada");
                    }
                }
                else
                {
                    string version = _configuracion.ProbarConexion(config);
                    lblEstadoConexion.ForeColor = System.Drawing.Color.FromArgb(0, 135, 90);
                    lblEstadoConexion.Text = "Conexión correcta. SQL Server " + version;
                    Mensajes.Informacion("La conexión con la base de datos se estableció correctamente.", "Probar conexión");
                }
            }
            catch (Exception ex)
            {
                lblEstadoConexion.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
                lblEstadoConexion.Text = "No fue posible conectar.";
                btnCrearBD.Enabled = false;
                btnGuardaConexion.Enabled = false;
                Mensajes.Mostrar(ex, "Probar conexión");
            }
            finally
            {
                Cursor = Cursors.Default;
                btnProbarConexion.Enabled = true;
            }
        }

        private async void btnCrearBD_Click(object sender, EventArgs e)
        {
            AppConfiguracion config = LeerFormulario();
            txtScrptsBD.Clear();

            try
            {
                Cursor = Cursors.WaitCursor;
                btnCrearBD.Enabled = false;
                btnProbarConexion.Enabled = false;
                btnGuardaConexion.Enabled = false;
                lblEstadoConexion.ForeColor = System.Drawing.Color.FromArgb(30, 64, 175);
                lblEstadoConexion.Text = "Instalando base de datos...";

                Action<string> registrarLog = mensaje =>
                {
                    if (txtScrptsBD.InvokeRequired)
                    {
                        txtScrptsBD.BeginInvoke(new Action(() =>
                        {
                            txtScrptsBD.AppendText(mensaje + Environment.NewLine);
                        }));
                    }
                    else
                    {
                        txtScrptsBD.AppendText(mensaje + Environment.NewLine);
                    }
                };

                // 1. Ejecutar los scripts en segundo plano para mantener la UI responsiva
                await Task.Run(() => _configuracion.CrearBaseDatosDesdeScripts(config, registrarLog));

                // 2. Guardar la configuración en App.config (cifrada con DPAPI)
                registrarLog("Guardando configuración en App.config...");
                _configuracion.Guardar(config);

                lblEstadoConexion.ForeColor = System.Drawing.Color.FromArgb(0, 135, 90);
                lblEstadoConexion.Text = "Base de datos creada y configurada.";

                Mensajes.Informacion(
                    "La base de datos se instaló correctamente y la configuración ha sido guardada.\n\nLa aplicación se reiniciará ahora.",
                    "Instalación completada");

                // 3. Reiniciar la aplicación
                Application.Restart();
                Environment.Exit(0);
            }
            catch (Exception ex)
            {
                lblEstadoConexion.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
                lblEstadoConexion.Text = "Error al crear la base de datos.";
                btnCrearBD.Enabled = true;
                btnProbarConexion.Enabled = true;
                btnGuardaConexion.Enabled = true;
                Mensajes.Mostrar(ex, "Crear base de datos");
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void btnGuardaConexion_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                btnGuardaConexion.Enabled = false;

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
                btnGuardaConexion.Enabled = true;
                Mensajes.Mostrar(ex, "Guardar conexión");
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void btnEnviarPrueba_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                btnEnviarPrueba.Enabled = false;

                _configuracion.EnviarCorreoPrueba(LeerFormulario(), txtCorreoPrueba.Text);

                Mensajes.Informacion("El correo de prueba se envió correctamente.", "Correo de prueba");
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Correo de prueba");
            }
            finally
            {
                Cursor = Cursors.Default;
                btnEnviarPrueba.Enabled = true;
            }
        }

        private void btnExaminarLogs_Click(object sender, EventArgs e)
        {
            SeleccionarCarpeta(txtCarpetaLogs);
        }

        private void btnExaminarExport_Click(object sender, EventArgs e)
        {
            SeleccionarCarpeta(txtRutaExportRecibos);
        }

        private void btnExaminarRespaldos_Click(object sender, EventArgs e)
        {
            SeleccionarCarpeta(txtRutaRespaldos);
        }

        private async void btnCrearRespaldo_Click(object sender, EventArgs e)
        {

            if (SesionActual.HaySesion && !Permisos.Verificar(ModuloSistema.Configuracion, AccionSistema.Escribir, "Configuración")) return;
            AppConfiguracion config = LeerFormulario();
            if (!Mensajes.Confirmar("Se creará y verificará un respaldo de la base indicada. La ruta debe ser accesible " +
                                   "para el servicio de SQL Server. ¿Desea continuar?", "Respaldo"))
                return;

            try
            {
                _respaldoEnCurso = true;
                btnCrearRespaldo.Enabled = false;
                btnGuardar.Enabled = false;
                btnCancelar.Enabled = false;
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
                btnCrearRespaldo.Enabled = true;
                btnGuardar.Enabled = true;
                btnCancelar.Enabled = true;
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
                fbdBrowserDialog.SelectedPath = destino.Text;
            }

            if (fbdBrowserDialog.ShowDialog(this) == DialogResult.OK)
            {
                destino.Text = fbdBrowserDialog.SelectedPath;
            }
        }

        private void btnAbrirCarpetaLogs_Click(object sender, EventArgs e)
        {
            string carpeta = txtCarpetaLogs.Text.Trim();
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

        private void btnVerBitacoras_Click(object sender, EventArgs e)
        {
            int dias = Math.Max(1, (int)nudDiasRetencion.Value);
            using (FrmBitacoras frm = new FrmBitacoras(dias))
            {
                frm.ShowDialog(this);
            }
        }

        private void btnFormulasCalculo_Click(object sender, EventArgs e)
        {
            using (FrmFormulasCalculo frm = new FrmFormulasCalculo())
            {
                frm.ShowDialog(this);
            }
        }

        private void btnTimbradoPac_Click(object sender, EventArgs e)
        {
            try
            {
                using (FrmConfiguracionPac frm = new FrmConfiguracionPac()) frm.ShowDialog(this);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Timbrado (PAC)"); }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {

            if (SesionActual.HaySesion && !Permisos.Verificar(ModuloSistema.Configuracion, AccionSistema.Escribir, "Configuración")) return;
            try
            {
                Cursor = Cursors.WaitCursor;
                btnGuardar.Enabled = false;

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
                btnGuardar.Enabled = true;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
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
