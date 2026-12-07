using NomiMex.Negocio;
using System;
using System.Globalization;
using System.Windows.Forms;

namespace NomiMex.Presentacion.Formularios
{
    /// <summary>Modo de operación del formulario de contraseña.</summary>
    public enum ModoCambioContrasena
    {
        /// <summary>Recuperación por correo (código de verificación), invocado desde FrmLogin.</summary>
        Recuperacion,

        /// <summary>Cambio voluntario u obligatorio con la contraseña actual, en sesión iniciada.</summary>
        Voluntario
    }

    public partial class FrmCambiarContrasena : Form
    {
        private readonly RecuperacionBLL _recuperacion = new RecuperacionBLL();
        private readonly ModoCambioContrasena _modo;
        private bool _codigoEnviado;

        /// <summary>Constructor por omisión: abre el formulario en modo recuperación.</summary>
        public FrmCambiarContrasena() : this(ModoCambioContrasena.Recuperacion)
        {

        }

        /// <summary>Constructor sobrecargado que selecciona el modo de operación.</summary>
        public FrmCambiarContrasena(ModoCambioContrasena modo)
        {
            _modo = modo;
            InitializeComponent();
            Icon = Marca.Icono;
            ConfigurarModo();
        }


        private void ConfigurarModo()
        {
            if (_modo == ModoCambioContrasena.Recuperacion)
            {
                Text = "NomiMex - Restablecer contraseña";
                LblTitulo.Text = "Recuperar acceso";
                LblSubtitulo.Text = "Le enviaremos un código a su correo";
                BtnGuardar.Text = "Restablecer contraseña";

                PnlModoRecuperacion.Visible = true;
                PnlModoVoluntario.Visible = false;

                // Hasta no enviar el código, los campos de restablecimiento quedan deshabilitados.
                HabilitarRestablecimiento(false);
            }
            else
            {
                Text = "NomiMex - Cambiar contraseña";
                LblTitulo.Text = "Cambiar contraseña";
                LblSubtitulo.Text = "Actualice su contraseña de acceso";
                BtnGuardar.Text = "Guardar";

                PnlModoRecuperacion.Visible = false;
                PnlModoVoluntario.Visible = true;
            }
        }

        private void HabilitarRestablecimiento(bool habilitado)
        {
            TxtCodigo.Enabled = habilitado;
            TxtNuevaPassword.Enabled = habilitado;
            TxtConfirmarPassword.Enabled = habilitado;
            ChkMostrarPassword.Enabled = habilitado;
            BtnGuardar.Enabled = habilitado;
        }

        private void BtnEnviarCodigo_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                BtnEnviarCodigo.Enabled = false;

                DateTime expiraUtc = _recuperacion.SolicitarCodigo(TxtCorreo.Text);

                _codigoEnviado = true;
                HabilitarRestablecimiento(true);

                DateTime expiraLocal = expiraUtc.ToLocalTime();
                LblInfoCodigo.Text = "Código enviado. Vigente hasta las " +
                    expiraLocal.ToString("HH:mm", CultureInfo.CurrentCulture) + ". Revise su correo.";

                Mensajes.Informacion(
                    "Se envió un código de verificación al correo indicado. Captúrelo junto con su nueva contraseña.",
                    "Recuperar acceso");

                TxtCodigo.Focus();
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Recuperar acceso");
            }
            finally
            {
                Cursor = Cursors.Default;
                BtnEnviarCodigo.Enabled = true;
            }
        }

        private void ChkMostrarPassword_CheckedChanged(object sender, EventArgs e)
        {
            bool ocultar = !ChkMostrarPassword.Checked;
            TxtPasswordActual.UseSystemPasswordChar = ocultar;
            TxtNuevaPassword.UseSystemPasswordChar = ocultar;
            TxtConfirmarPassword.UseSystemPasswordChar = ocultar;
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                BtnGuardar.Enabled = false;

                if (_modo == ModoCambioContrasena.Recuperacion)
                {
                    if (!_codigoEnviado)
                    {
                        Mensajes.Advertencia("Primero solicite un código con el botón \"Enviar código\".", "Recuperar acceso");
                        return;
                    }

                    _recuperacion.Restablecer(TxtCorreo.Text, TxtCodigo.Text, TxtNuevaPassword.Text, TxtConfirmarPassword.Text);
                    Mensajes.Informacion("Su contraseña se restableció correctamente. Ya puede iniciar sesión.", "Recuperar acceso");
                }
                else
                {
                    _recuperacion.CambiarPropia(TxtPasswordActual.Text, TxtNuevaPassword.Text, TxtConfirmarPassword.Text);
                    Mensajes.Informacion("Su contraseña se actualizó correctamente.", "Cambiar contraseña");
                }

                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Cambiar contraseña");
            }
            finally
            {
                Cursor = Cursors.Default;
                BtnGuardar.Enabled = true;
            }
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
