using NomiMex.Negocio;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace NomiMex.Presentacion.Formularios
{
    /// <summary>Configuración del PAC (CatParametrosSistema): ambiente, direcciones y credenciales, con prueba de conexión.</summary>
    public partial class FrmConfiguracionPac : Form
    {
        private const string Titulo = "Timbrado (PAC)";
        private readonly ConfiguracionPacBLL _bll = new ConfiguracionPacBLL();
        private bool _tienePassword;
        private bool _cargando;

        public FrmConfiguracionPac()
        {
            InitializeComponent();
            Icon = Marca.Icono;
        }

        private void FrmConfiguracionPac_Load(object sender, EventArgs e)
        {
            try
            {
                _cargando = true;
                ConfiguracionPac c = _bll.Obtener();
                cmbProveedor.SelectedItem = c.Proveedor;
                if (cmbProveedor.SelectedIndex < 0) cmbProveedor.SelectedIndex = 0;
                rdoPruebas.Checked = c.Pruebas;
                rdoProduccion.Checked = !c.Pruebas;
                txtUrlTimbrado.Text = c.UrlTimbrado;
                txtUrlCancelacion.Text = c.UrlCancelacion;
                txtUsuario.Text = c.Usuario;
                _tienePassword = c.TienePassword;
                lblPassword.Text = _tienePassword ? "Contraseña (guardada)" : "Contraseña *";
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, Titulo);
            }
            finally { _cargando = false; }
        }

        private ConfiguracionPac Leer()
        {
            return new ConfiguracionPac
            {
                Proveedor = Convert.ToString(cmbProveedor.SelectedItem),
                Pruebas = rdoPruebas.Checked,
                UrlTimbrado = txtUrlTimbrado.Text,
                UrlCancelacion = txtUrlCancelacion.Text,
                Usuario = txtUsuario.Text,
                TienePassword = _tienePassword
            };
        }

        // Al cambiar de ambiente se proponen las direcciones de Finkok de ese ambiente
        private void rdoAmbiente_CheckedChanged(object sender, EventArgs e)
        {
            if (_cargando || !((RadioButton)sender).Checked) return;
            if (rdoProduccion.Checked &&
                !Mensajes.Confirmar("En producción cada CFDI timbrado tiene validez fiscal y consume timbres. ¿Desea cambiar a producción?", Titulo))
            {
                _cargando = true;
                rdoPruebas.Checked = true;
                _cargando = false;
                return;
            }
            txtUrlTimbrado.Text = ConfiguracionPacBLL.UrlTimbradoPredeterminada(rdoPruebas.Checked);
            txtUrlCancelacion.Text = ConfiguracionPacBLL.UrlCancelacionPredeterminada(rdoPruebas.Checked);
            lblResultado.Text = "Capture las credenciales del ambiente " + (rdoPruebas.Checked ? "de pruebas." : "de producción.");
            lblResultado.ForeColor = SystemColors.ControlText;
        }

        private void chkMostrarPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkMostrarPassword.Checked;
        }

        private void btnProbar_Click(object sender, EventArgs e)
        {
            try
            {
                lblResultado.Text = "Conectando con " + cmbProveedor.SelectedItem + "...";
                lblResultado.ForeColor = SystemColors.ControlText;
                Refresh();
                ResultadoPac r;
                Cursor = Cursors.WaitCursor;
                try { r = _bll.ProbarCredenciales(Leer(), txtPassword.Text); }
                finally { Cursor = Cursors.Default; }
                lblResultado.Text = r.Mensaje;
                lblResultado.ForeColor = r.Exito ? Color.FromArgb(0, 110, 70) : Color.FromArgb(185, 28, 28);
            }
            catch (Exception ex)
            {
                lblResultado.Text = string.Empty;
                Mensajes.Mostrar(ex, Titulo);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                _bll.Guardar(Leer(), txtPassword.Text);
                _tienePassword = true;
                txtPassword.Clear();
                lblPassword.Text = "Contraseña (guardada)";
                Mensajes.Informacion("Configuración del PAC guardada. Ya puede timbrar desde CFDI de nómina.", Titulo);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, Titulo);
            }
        }
    }
}
