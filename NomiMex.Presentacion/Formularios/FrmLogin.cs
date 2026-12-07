using NomiMex.Negocio;
using System;
using System.Windows.Forms;

namespace NomiMex.Presentacion.Formularios
{
    public partial class FrmLogin : Form
    {
        private readonly AutenticacionBLL _autenticacion = new();

        public FrmLogin()
        {
            InitializeComponent();
            Icon = Marca.Icono;
        }

        private void FrmLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (DialogResult != DialogResult.OK)
            {
                _autenticacion.CerrarSesion();
            }
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            //Validar si se puede conectar a la base de datos
            if (!AutenticacionBLL.ValidarConexion())
            {

                // Preguntar si desea instalar la base de datos del sistema y o configuracion de la conexion
                if (Mensajes.Pregunta("No se puede establecer conexión con la base de datos. ¿Desea configurar la conexión?", "Inicio de sesión") == DialogResult.Yes)
                {
                    if (!ConfigurarConexion())
                    {
                        Mensajes.Advertencia("No se pudo establecer conexión con la base de datos. El sistema se cerrará.", "Inicio de sesión");
                        Application.Exit();
                    }
                }
                else
                {
                    Application.Exit();
                }
            }
        }

        private void FrmLogin_Shown(object sender, EventArgs e)
        {
            txtUsuario.Focus();
        }

        // Llamar modulo de configuración de conexión a la base de datos cuando no se puede establecer conexión con la base de datos
        private bool ConfigurarConexion()
        {
            using FrmConfiguracion frm = new(true);
            return frm.ShowDialog(this) == DialogResult.OK;
        }

        private void txtContrasena_EstadoTeclado(object sender, EventArgs e)
        {
            lblBloqMayus.Visible = IsKeyLocked(Keys.CapsLock);
        }

        private void txtContrasena_Leave(object sender, EventArgs e)
        {
            lblBloqMayus.Visible = false;
        }

        private void txtContrasena_KeyUp(object sender, KeyEventArgs e)
        {
            txtContrasena_EstadoTeclado(sender, e);
        }

        private void chkMostrarContrasena_CheckedChanged(object sender, EventArgs e)
        {
            txtContrasena.UseSystemPasswordChar = !chkMostrarContrasena.Checked;
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                btnIngresar.Enabled = false;

                _autenticacion.IniciarSesion(txtUsuario.Text, txtContrasena.Text);

                if (SesionActual.HaySesion && SesionActual.Usuario.RequiereCambioPwd)
                {
                    using (FrmCambiarContrasena frm = new FrmCambiarContrasena(ModoCambioContrasena.Voluntario))
                    {
                        if (frm.ShowDialog(this) != DialogResult.OK)
                        {
                            _autenticacion.CerrarSesion();
                            Mensajes.Advertencia("Debe actualizar su contraseña para poder ingresar al sistema.", "Inicio de sesión");
                            txtContrasena.Clear();
                            txtContrasena.Focus();
                            return;
                        }
                    }
                }

                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Inicio de sesión");
                txtContrasena.Clear();
                txtContrasena.Focus();
            }
            finally
            {
                Cursor = Cursors.Default;
                btnIngresar.Enabled = true;
            }
        }

        private void lnkOlvideContrasena_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                using FrmCambiarContrasena frm = new FrmCambiarContrasena(ModoCambioContrasena.Recuperacion);
                frm.ShowDialog(this);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Recuperar acceso");
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }


    }
}
