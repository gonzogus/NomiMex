using System;
using System.Windows.Forms;

namespace NomiMex.Presentacion.Formularios
{
    /// <summary>Captura un motivo obligatorio para operaciones auditables (reversos, cancelaciones).</summary>
    public partial class FrmCapturaMotivo : Form
    {
        private const int LongitudMinima = 10;

        public FrmCapturaMotivo()
        {
            InitializeComponent();
            Icon = Marca.Icono;
        }

        public FrmCapturaMotivo(string titulo, string instruccion) : this()
        {
            Text = titulo;
            lblTitulo.Text = titulo;
            lblInstruccion.Text = instruccion;
        }

        /// <summary>Motivo capturado, sin espacios sobrantes.</summary>
        public string Motivo => txtMotivo.Text.Trim();

        private void txtMotivo_TextChanged(object sender, EventArgs e)
        {
            int longitud = Motivo.Length;
            btnAceptar.Enabled = longitud >= LongitudMinima;
            lblContador.Text = longitud < LongitudMinima
                ? string.Format("{0} / {1}  (mínimo {2} caracteres)", txtMotivo.TextLength, txtMotivo.MaxLength, LongitudMinima)
                : string.Format("{0} / {1}", txtMotivo.TextLength, txtMotivo.MaxLength);
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (Motivo.Length < LongitudMinima) return;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
