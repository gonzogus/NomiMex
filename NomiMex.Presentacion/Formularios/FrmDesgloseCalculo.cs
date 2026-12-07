using System;
using System.Globalization;
using System.Windows.Forms;

namespace NomiMex.Presentacion.Formularios
{
    /// <summary>Explica cómo se calculó un concepto del recibo: fórmulas de CatFormulaCalculo, variables y valores.</summary>
    public partial class FrmDesgloseCalculo : Form
    {
        public FrmDesgloseCalculo(string concepto, decimal importe, string desglose)
        {
            InitializeComponent();
            Icon = Marca.Icono;
            lblConcepto.Text = concepto;
            lblImporte.Text = "Importe en el recibo: " + importe.ToString("C2", CultureInfo.CurrentCulture);
            txtDesglose.Text = (desglose ?? string.Empty).Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
            txtDesglose.Select(0, 0);
        }

        private void btnCopiar_Click(object sender, EventArgs e)
        {
            try
            {
                Clipboard.SetText(lblConcepto.Text + Environment.NewLine + lblImporte.Text + Environment.NewLine + Environment.NewLine + txtDesglose.Text);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Desglose del cálculo");
            }
        }
    }
}
