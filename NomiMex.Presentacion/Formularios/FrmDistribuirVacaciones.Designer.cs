using System.Windows.Forms;

namespace NomiMex.Presentacion.Formularios
{
    partial class FrmDistribuirVacaciones
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvPeriodos;
        private DataGridViewTextBoxColumn colPeriodo;
        private DataGridViewTextBoxColumn colDias;
        private Label lblAviso;
        private FlowLayoutPanel pnlBotones;
        private Button btnCancelar;
        private Button btnAceptar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvPeriodos = new System.Windows.Forms.DataGridView();
            this.colPeriodo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDias = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblAviso = new System.Windows.Forms.Label();
            this.pnlBotones = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnAceptar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPeriodos)).BeginInit();
            this.pnlBotones.SuspendLayout();
            this.SuspendLayout();
            //
            // dgvPeriodos
            //
            this.dgvPeriodos.AllowUserToAddRows = false;
            this.dgvPeriodos.AllowUserToDeleteRows = false;
            this.dgvPeriodos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPeriodos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPeriodos.Name = "dgvPeriodos";
            this.dgvPeriodos.BackgroundColor = System.Drawing.Color.White;
            this.dgvPeriodos.RowHeadersVisible = false;
            //
            // colPeriodo
            //
            this.colPeriodo.HeaderText = "Periodo ordinario";
            this.colPeriodo.Name = "colPeriodo";
            this.colPeriodo.ReadOnly = true;
            this.colPeriodo.FillWeight = 75F;
            //
            // colDias
            //
            this.colDias.HeaderText = "Días";
            this.colDias.Name = "colDias";
            this.colDias.FillWeight = 25F;
            this.dgvPeriodos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colPeriodo, this.colDias });
            //
            // lblAviso
            //
            this.lblAviso.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAviso.Height = 48;
            this.lblAviso.Name = "lblAviso";
            this.lblAviso.Padding = new System.Windows.Forms.Padding(8);
            //
            // pnlBotones
            //
            this.pnlBotones.Controls.Add(this.btnCancelar);
            this.pnlBotones.Controls.Add(this.btnAceptar);
            this.pnlBotones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBotones.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.pnlBotones.Height = 45;
            this.pnlBotones.Name = "pnlBotones";
            //
            // btnCancelar
            //
            this.btnCancelar.AutoSize = true;
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Text = "Cancelar";
            //
            // btnAceptar
            //
            this.btnAceptar.AutoSize = true;
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Text = "Aceptar";
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            //
            // FrmDistribuirVacaciones
            //
            this.AcceptButton = this.btnAceptar;
            this.CancelButton = this.btnCancelar;
            this.Controls.Add(this.dgvPeriodos);
            this.Controls.Add(this.pnlBotones);
            this.Controls.Add(this.lblAviso);
            this.MinimumSize = new System.Drawing.Size(560, 300);
            this.Name = "FrmDistribuirVacaciones";
            this.ShowInTaskbar = false;
            this.Size = new System.Drawing.Size(690, 360);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Distribuir días de vacaciones";
            ((System.ComponentModel.ISupportInitialize)(this.dgvPeriodos)).EndInit();
            this.pnlBotones.ResumeLayout(false);
            this.pnlBotones.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
