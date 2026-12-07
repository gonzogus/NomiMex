using System;
using System.Windows.Forms;

namespace NomiMex.Presentacion.Formularios
{
    public partial class FrmAgregarPeriodoEspecial : Form
    {
        private readonly int _anioEjercicio;

        public int NumeroPeriodo => (int)nudNumeroPeriodo.Value;
        public DateTime FechaInicio => dtpFechaInicio.Value.Date;
        public DateTime FechaFin => dtpFechaFin.Value.Date;
        public DateTime FechaPago => dtpFechaPago.Value.Date;
        public decimal DiasPeriodo => nudDiasPeriodo.Value;
        public bool CalculaSeptimoDia => chkCalculaSeptimo.Checked;
        public byte? DiaDescanso => cmbDiaDescanso.SelectedIndex > 0 ? (byte?)cmbDiaDescanso.SelectedIndex : null;
        public string MotivoSeleccionado => cmbMotivo.Text;

        public FrmAgregarPeriodoEspecial(int numeroSugerido, int anioEjercicio, string motivo = null)
        {
            InitializeComponent();
            Icon = Marca.Icono;
            _anioEjercicio = anioEjercicio;

            Text = $"Nuevo Periodo Especial (SAT 99) - Ejercicio {anioEjercicio}";
            nudNumeroPeriodo.Value = Math.Max(1, numeroSugerido);

            int mesActual = Math.Min(12, Math.Max(1, DateTime.Today.Month));
            dtpFechaInicio.Value = new DateTime(anioEjercicio, mesActual, 1);
            dtpFechaFin.Value = DateTime.Today.Year == anioEjercicio
                ? DateTime.Today
                : new DateTime(anioEjercicio, mesActual, DateTime.DaysInMonth(anioEjercicio, mesActual));
            dtpFechaPago.Value = dtpFechaFin.Value;

            int indiceMotivo = motivo == null ? -1 : cmbMotivo.FindStringExact(motivo);
            cmbMotivo.SelectedIndex = indiceMotivo >= 0 ? indiceMotivo : 0;
            cmbDiaDescanso.SelectedIndex = 0;
        }

        private void CmbMotivo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMotivo.Text == "Aguinaldo")
            {
                nudDiasPeriodo.Value = 15.00m;
            }
            else if (cmbMotivo.Text == "Bonos adicionales" || cmbMotivo.Text == "PTU")
            {
                nudDiasPeriodo.Value = 1.00m;
            }
        }

        private void BtnAceptar_Click(object sender, EventArgs e)
        {
            if (dtpFechaFin.Value.Date < dtpFechaInicio.Value.Date)
            {
                MessageBox.Show("La fecha fin no puede ser menor que la fecha de inicio.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpFechaPago.Value.Date < dtpFechaFin.Value.Date)
            {
                MessageBox.Show("La fecha de pago no puede ser menor que la fecha de fin.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dtpFechaPago.Value.Year != _anioEjercicio)
            {
                MessageBox.Show("La fecha de pago debe pertenecer al ejercicio fiscal del periodo.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}

