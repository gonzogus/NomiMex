namespace NomiMex.Presentacion.Formularios
{
    partial class FrmJornadas
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvJornadas;
        private System.Windows.Forms.DataGridViewTextBoxColumn colJornada;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHoras;
        private System.Windows.Forms.DataGridViewComboBoxColumn colDias;
        private System.Windows.Forms.Button BtnGuardar;
        private System.Windows.Forms.Button BtnCerrar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvJornadas = new System.Windows.Forms.DataGridView();
            this.colJornada = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHoras = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDias = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.BtnGuardar = new System.Windows.Forms.Button();
            this.BtnCerrar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvJornadas)).BeginInit();
            this.SuspendLayout();
            //
            // dgvJornadas
            //
            this.dgvJornadas.AllowUserToAddRows = false;
            this.dgvJornadas.AllowUserToDeleteRows = false;
            this.dgvJornadas.AutoGenerateColumns = false;
            this.dgvJornadas.BackgroundColor = System.Drawing.Color.White;
            this.dgvJornadas.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colJornada,
            this.colHoras,
            this.colDias});
            this.dgvJornadas.Location = new System.Drawing.Point(12, 12);
            this.dgvJornadas.Name = "dgvJornadas";
            this.dgvJornadas.RowHeadersVisible = false;
            this.dgvJornadas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvJornadas.Size = new System.Drawing.Size(796, 336);
            this.dgvJornadas.TabIndex = 0;
            this.dgvJornadas.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.grid_DataError);
            //
            // colJornada
            //
            this.colJornada.DataPropertyName = "Texto";
            this.colJornada.HeaderText = "Tipo de jornada";
            this.colJornada.ReadOnly = true;
            this.colJornada.Width = 470;
            //
            // colHoras
            //
            this.colHoras.DataPropertyName = "HorasMaximasLegal";
            this.colHoras.HeaderText = "Horas";
            this.colHoras.ReadOnly = true;
            this.colHoras.Width = 60;
            //
            // colDias
            //
            this.colDias.DataPropertyName = "DiasSemana";
            this.colDias.DisplayMember = "Descripcion";
            this.colDias.HeaderText = "Días por semana";
            this.colDias.ReadOnly = false;
            this.colDias.ValueMember = "Id";
            this.colDias.Width = 230;
            //
            // BtnGuardar
            //
            this.BtnGuardar.Location = new System.Drawing.Point(582, 358);
            this.BtnGuardar.Name = "BtnGuardar";
            this.BtnGuardar.Size = new System.Drawing.Size(110, 32);
            this.BtnGuardar.TabIndex = 1;
            this.BtnGuardar.Text = "Guardar";
            this.BtnGuardar.UseVisualStyleBackColor = true;
            this.BtnGuardar.Click += new System.EventHandler(this.Guardar_Click);
            //
            // BtnCerrar
            //
            this.BtnCerrar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.BtnCerrar.Location = new System.Drawing.Point(698, 358);
            this.BtnCerrar.Name = "BtnCerrar";
            this.BtnCerrar.Size = new System.Drawing.Size(110, 32);
            this.BtnCerrar.TabIndex = 2;
            this.BtnCerrar.Text = "Cerrar";
            this.BtnCerrar.UseVisualStyleBackColor = true;
            //
            // FrmJornadas
            //
            this.CancelButton = this.BtnCerrar;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(820, 400);
            this.Controls.Add(this.dgvJornadas);
            this.Controls.Add(this.BtnGuardar);
            this.Controls.Add(this.BtnCerrar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmJornadas";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Días por jornada";
            this.Load += new System.EventHandler(this.FrmJornadas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvJornadas)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
