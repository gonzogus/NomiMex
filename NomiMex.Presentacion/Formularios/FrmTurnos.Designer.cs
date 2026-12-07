namespace NomiMex.Presentacion.Formularios
{
    partial class FrmTurnos
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView DgvTurnos;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColDescripcion;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColHoras;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ColActivo;
        private System.Windows.Forms.TextBox TxtDescripcion;
        private System.Windows.Forms.NumericUpDown NudHoras;
        private System.Windows.Forms.ComboBox CmbJornada;
        private System.Windows.Forms.ComboBox CmbPeriodicidad;
        private System.Windows.Forms.TextBox TxtInicio;
        private System.Windows.Forms.TextBox TxtFin;
        private System.Windows.Forms.CheckBox ChkActivo;
        private System.Windows.Forms.Button BtnNuevo;
        private System.Windows.Forms.Button BtnGuardar;
        private System.Windows.Forms.Label LblDescripcion;
        private System.Windows.Forms.Label LblHoras;
        private System.Windows.Forms.Label LblJornada;
        private System.Windows.Forms.Label LblPeriodicidad;
        private System.Windows.Forms.Label LblInicio;
        private System.Windows.Forms.Label LblFin;
        private System.Windows.Forms.Label LblGlobal;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.DgvTurnos = new System.Windows.Forms.DataGridView();
            this.ColDescripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColHoras = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColActivo = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.TxtDescripcion = new System.Windows.Forms.TextBox();
            this.NudHoras = new System.Windows.Forms.NumericUpDown();
            this.CmbJornada = new System.Windows.Forms.ComboBox();
            this.CmbPeriodicidad = new System.Windows.Forms.ComboBox();
            this.TxtInicio = new System.Windows.Forms.TextBox();
            this.TxtFin = new System.Windows.Forms.TextBox();
            this.ChkActivo = new System.Windows.Forms.CheckBox();
            this.BtnNuevo = new System.Windows.Forms.Button();
            this.BtnGuardar = new System.Windows.Forms.Button();
            this.LblDescripcion = new System.Windows.Forms.Label();
            this.LblHoras = new System.Windows.Forms.Label();
            this.LblJornada = new System.Windows.Forms.Label();
            this.LblPeriodicidad = new System.Windows.Forms.Label();
            this.LblInicio = new System.Windows.Forms.Label();
            this.LblFin = new System.Windows.Forms.Label();
            this.LblGlobal = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.DgvTurnos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NudHoras)).BeginInit();
            this.SuspendLayout();
            this.DgvTurnos.AllowUserToAddRows = false;
            this.DgvTurnos.AllowUserToDeleteRows = false;
            this.DgvTurnos.AutoGenerateColumns = false;
            this.DgvTurnos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DgvTurnos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.ColDescripcion, this.ColHoras, this.ColActivo });
            this.DgvTurnos.Location = new System.Drawing.Point(12, 42);
            this.DgvTurnos.MultiSelect = false;
            this.DgvTurnos.Name = "DgvTurnos";
            this.DgvTurnos.BackgroundColor = System.Drawing.Color.White;
            this.DgvTurnos.ReadOnly = true;
            this.DgvTurnos.RowHeadersVisible = false;
            this.DgvTurnos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DgvTurnos.Size = new System.Drawing.Size(560, 180);
            this.DgvTurnos.TabIndex = 0;
            this.DgvTurnos.SelectionChanged += new System.EventHandler(this.GridTurnos_SelectionChanged);
            this.ColDescripcion.DataPropertyName = "Descripcion";
            this.ColDescripcion.HeaderText = "Turno";
            this.ColDescripcion.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ColHoras.DataPropertyName = "Horas";
            this.ColHoras.HeaderText = "Horas";
            this.ColHoras.Width = 80;
            this.ColActivo.DataPropertyName = "Activo";
            this.ColActivo.HeaderText = "Activo";
            this.ColActivo.Width = 60;
            this.LblGlobal.AutoSize = true;
            this.LblGlobal.Location = new System.Drawing.Point(12, 12);
            this.LblGlobal.Text = "Catálogo global: los turnos pueden usarse en todas las empresas.";
            this.LblDescripcion.AutoSize = true;
            this.LblDescripcion.Location = new System.Drawing.Point(12, 237);
            this.LblDescripcion.Text = "Descripción *";
            this.TxtDescripcion.Location = new System.Drawing.Point(12, 257);
            this.TxtDescripcion.MaxLength = 50;
            this.TxtDescripcion.Size = new System.Drawing.Size(365, 23);
            this.TxtDescripcion.TabIndex = 1;
            this.LblHoras.AutoSize = true;
            this.LblHoras.Location = new System.Drawing.Point(398, 237);
            this.LblHoras.Text = "Horas diarias *";
            this.NudHoras.DecimalPlaces = 2;
            this.NudHoras.Increment = 0.25M;
            this.NudHoras.Maximum = 24;
            this.NudHoras.Location = new System.Drawing.Point(398, 257);
            this.NudHoras.Size = new System.Drawing.Size(100, 23);
            this.NudHoras.TabIndex = 2;
            this.LblJornada.AutoSize = true;
            this.LblJornada.Location = new System.Drawing.Point(12, 295);
            this.LblJornada.Text = "Tipo de jornada (opcional)";
            this.CmbJornada.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbJornada.Location = new System.Drawing.Point(12, 315);
            this.CmbJornada.Size = new System.Drawing.Size(265, 23);
            this.CmbJornada.TabIndex = 3;
            this.LblPeriodicidad.AutoSize = true;
            this.LblPeriodicidad.Location = new System.Drawing.Point(305, 295);
            this.LblPeriodicidad.Text = "Periodicidad (opcional)";
            this.CmbPeriodicidad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbPeriodicidad.Location = new System.Drawing.Point(305, 315);
            this.CmbPeriodicidad.Size = new System.Drawing.Size(265, 23);
            this.CmbPeriodicidad.TabIndex = 4;
            this.LblInicio.AutoSize = true;
            this.LblInicio.Location = new System.Drawing.Point(12, 352);
            this.LblInicio.Text = "Inicio (HH:mm[:ss.fffffff])";
            this.TxtInicio.Location = new System.Drawing.Point(12, 372);
            this.TxtInicio.MaxLength = 16;
            this.TxtInicio.Size = new System.Drawing.Size(125, 23);
            this.TxtInicio.TabIndex = 5;
            this.LblFin.AutoSize = true;
            this.LblFin.Location = new System.Drawing.Point(160, 352);
            this.LblFin.Text = "Fin (HH:mm[:ss.fffffff])";
            this.TxtFin.Location = new System.Drawing.Point(160, 372);
            this.TxtFin.MaxLength = 16;
            this.TxtFin.Size = new System.Drawing.Size(125, 23);
            this.TxtFin.TabIndex = 6;
            this.ChkActivo.AutoSize = true;
            this.ChkActivo.Location = new System.Drawing.Point(305, 375);
            this.ChkActivo.Text = "Activo";
            this.ChkActivo.TabIndex = 7;
            this.BtnNuevo.Location = new System.Drawing.Point(356, 420);
            this.BtnNuevo.Size = new System.Drawing.Size(100, 30);
            this.BtnNuevo.Text = "Nuevo";
            this.BtnNuevo.TabIndex = 8;
            this.BtnNuevo.Click += new System.EventHandler(this.BtnNuevo_Click);
            this.BtnGuardar.Location = new System.Drawing.Point(472, 420);
            this.BtnGuardar.Size = new System.Drawing.Size(100, 30);
            this.BtnGuardar.Text = "Guardar";
            this.BtnGuardar.TabIndex = 9;
            this.BtnGuardar.Click += new System.EventHandler(this.BtnGuardar_Click);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(584, 466);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.DgvTurnos, this.LblGlobal, this.LblDescripcion, this.TxtDescripcion, this.LblHoras, this.NudHoras,
                this.LblJornada, this.CmbJornada, this.LblPeriodicidad, this.CmbPeriodicidad, this.LblInicio, this.TxtInicio,
                this.LblFin, this.TxtFin, this.ChkActivo, this.BtnNuevo, this.BtnGuardar });
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmTurnos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Turnos";
            this.Load += new System.EventHandler(this.FrmTurnos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DgvTurnos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NudHoras)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
