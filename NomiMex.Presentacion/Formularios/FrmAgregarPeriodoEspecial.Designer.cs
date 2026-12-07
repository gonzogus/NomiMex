namespace NomiMex.Presentacion.Formularios
{
    partial class FrmAgregarPeriodoEspecial
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlLineaEncabezado = new System.Windows.Forms.Panel();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.lblMotivo = new System.Windows.Forms.Label();
            this.cmbMotivo = new System.Windows.Forms.ComboBox();
            this.lblNumeroPeriodo = new System.Windows.Forms.Label();
            this.nudNumeroPeriodo = new System.Windows.Forms.NumericUpDown();
            this.lblFechaInicio = new System.Windows.Forms.Label();
            this.dtpFechaInicio = new System.Windows.Forms.DateTimePicker();
            this.lblFechaFin = new System.Windows.Forms.Label();
            this.dtpFechaFin = new System.Windows.Forms.DateTimePicker();
            this.lblFechaPago = new System.Windows.Forms.Label();
            this.dtpFechaPago = new System.Windows.Forms.DateTimePicker();
            this.lblDiasPeriodo = new System.Windows.Forms.Label();
            this.nudDiasPeriodo = new System.Windows.Forms.NumericUpDown();
            this.lblDiaDescanso = new System.Windows.Forms.Label();
            this.cmbDiaDescanso = new System.Windows.Forms.ComboBox();
            this.chkCalculaSeptimo = new System.Windows.Forms.CheckBox();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudNumeroPeriodo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDiasPeriodo)).BeginInit();
            this.pnlEncabezado.SuspendLayout();
            this.SuspendLayout();
            //
            // lblMotivo
            //
            this.lblMotivo.AutoSize = true;
            this.lblMotivo.Location = new System.Drawing.Point(16, 79);
            this.lblMotivo.Name = "lblMotivo";
            this.lblMotivo.Size = new System.Drawing.Size(79, 15);
            this.lblMotivo.TabIndex = 1;
            this.lblMotivo.Text = "Tipo / Motivo";
            //
            // cmbMotivo
            //
            this.cmbMotivo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMotivo.FormattingEnabled = true;
            this.cmbMotivo.Items.AddRange(new object[] {
            "Bonos adicionales",
            "Aguinaldo",
            "Vacaciones / Prima vacacional",
            "PTU",
            "Otro periodo extraordinario"});
            this.cmbMotivo.Location = new System.Drawing.Point(145, 76);
            this.cmbMotivo.Name = "cmbMotivo";
            this.cmbMotivo.Size = new System.Drawing.Size(240, 23);
            this.cmbMotivo.TabIndex = 2;
            this.cmbMotivo.SelectedIndexChanged += new System.EventHandler(this.cmbMotivo_SelectedIndexChanged);
            //
            // lblNumeroPeriodo
            //
            this.lblNumeroPeriodo.AutoSize = true;
            this.lblNumeroPeriodo.Location = new System.Drawing.Point(16, 113);
            this.lblNumeroPeriodo.Name = "lblNumeroPeriodo";
            this.lblNumeroPeriodo.Size = new System.Drawing.Size(92, 15);
            this.lblNumeroPeriodo.TabIndex = 3;
            this.lblNumeroPeriodo.Text = "No. de periodo";
            //
            // nudNumeroPeriodo
            //
            this.nudNumeroPeriodo.Location = new System.Drawing.Point(145, 110);
            this.nudNumeroPeriodo.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            this.nudNumeroPeriodo.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudNumeroPeriodo.Name = "nudNumeroPeriodo";
            this.nudNumeroPeriodo.Size = new System.Drawing.Size(110, 23);
            this.nudNumeroPeriodo.TabIndex = 4;
            this.nudNumeroPeriodo.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // lblFechaInicio
            //
            this.lblFechaInicio.AutoSize = true;
            this.lblFechaInicio.Location = new System.Drawing.Point(16, 147);
            this.lblFechaInicio.Name = "lblFechaInicio";
            this.lblFechaInicio.Size = new System.Drawing.Size(68, 15);
            this.lblFechaInicio.TabIndex = 5;
            this.lblFechaInicio.Text = "Fecha inicio";
            //
            // dtpFechaInicio
            //
            this.dtpFechaInicio.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaInicio.Location = new System.Drawing.Point(145, 144);
            this.dtpFechaInicio.Name = "dtpFechaInicio";
            this.dtpFechaInicio.Size = new System.Drawing.Size(150, 23);
            this.dtpFechaInicio.TabIndex = 6;
            //
            // lblFechaFin
            //
            this.lblFechaFin.AutoSize = true;
            this.lblFechaFin.Location = new System.Drawing.Point(16, 181);
            this.lblFechaFin.Name = "lblFechaFin";
            this.lblFechaFin.Size = new System.Drawing.Size(56, 15);
            this.lblFechaFin.TabIndex = 7;
            this.lblFechaFin.Text = "Fecha fin";
            //
            // dtpFechaFin
            //
            this.dtpFechaFin.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaFin.Location = new System.Drawing.Point(145, 178);
            this.dtpFechaFin.Name = "dtpFechaFin";
            this.dtpFechaFin.Size = new System.Drawing.Size(150, 23);
            this.dtpFechaFin.TabIndex = 8;
            //
            // lblFechaPago
            //
            this.lblFechaPago.AutoSize = true;
            this.lblFechaPago.Location = new System.Drawing.Point(16, 215);
            this.lblFechaPago.Name = "lblFechaPago";
            this.lblFechaPago.Size = new System.Drawing.Size(67, 15);
            this.lblFechaPago.TabIndex = 9;
            this.lblFechaPago.Text = "Fecha pago";
            //
            // dtpFechaPago
            //
            this.dtpFechaPago.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaPago.Location = new System.Drawing.Point(145, 212);
            this.dtpFechaPago.Name = "dtpFechaPago";
            this.dtpFechaPago.Size = new System.Drawing.Size(150, 23);
            this.dtpFechaPago.TabIndex = 10;
            //
            // lblDiasPeriodo
            //
            this.lblDiasPeriodo.AutoSize = true;
            this.lblDiasPeriodo.Location = new System.Drawing.Point(16, 249);
            this.lblDiasPeriodo.Name = "lblDiasPeriodo";
            this.lblDiasPeriodo.Size = new System.Drawing.Size(96, 15);
            this.lblDiasPeriodo.TabIndex = 11;
            this.lblDiasPeriodo.Text = "Días del periodo";
            //
            // nudDiasPeriodo
            //
            this.nudDiasPeriodo.DecimalPlaces = 2;
            this.nudDiasPeriodo.Location = new System.Drawing.Point(145, 246);
            this.nudDiasPeriodo.Maximum = new decimal(new int[] { 366, 0, 0, 0 });
            this.nudDiasPeriodo.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            this.nudDiasPeriodo.Name = "nudDiasPeriodo";
            this.nudDiasPeriodo.Size = new System.Drawing.Size(110, 23);
            this.nudDiasPeriodo.TabIndex = 12;
            this.nudDiasPeriodo.Value = new decimal(new int[] { 100, 0, 0, 131072 });
            //
            // lblDiaDescanso
            //
            this.lblDiaDescanso.AutoSize = true;
            this.lblDiaDescanso.Location = new System.Drawing.Point(16, 283);
            this.lblDiaDescanso.Name = "lblDiaDescanso";
            this.lblDiaDescanso.Size = new System.Drawing.Size(81, 15);
            this.lblDiaDescanso.TabIndex = 14;
            this.lblDiaDescanso.Text = "Día descanso";
            //
            // cmbDiaDescanso
            //
            this.cmbDiaDescanso.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDiaDescanso.FormattingEnabled = true;
            this.cmbDiaDescanso.Items.AddRange(new object[] {
            "No aplica",
            "1 - Lunes",
            "2 - Martes",
            "3 - Miércoles",
            "4 - Jueves",
            "5 - Viernes",
            "6 - Sábado",
            "7 - Domingo"});
            this.cmbDiaDescanso.Location = new System.Drawing.Point(145, 280);
            this.cmbDiaDescanso.Name = "cmbDiaDescanso";
            this.cmbDiaDescanso.Size = new System.Drawing.Size(150, 23);
            this.cmbDiaDescanso.TabIndex = 15;
            //
            // chkCalculaSeptimo
            //
            this.chkCalculaSeptimo.AutoSize = true;
            this.chkCalculaSeptimo.Location = new System.Drawing.Point(265, 248);
            this.chkCalculaSeptimo.Name = "chkCalculaSeptimo";
            this.chkCalculaSeptimo.Size = new System.Drawing.Size(130, 19);
            this.chkCalculaSeptimo.TabIndex = 13;
            this.chkCalculaSeptimo.Text = "¿Calcular 7mo día?";
            this.chkCalculaSeptimo.UseVisualStyleBackColor = true;
            //
            // btnAceptar
            //
            this.btnAceptar.Location = new System.Drawing.Point(215, 326);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(85, 32);
            this.btnAceptar.TabIndex = 16;
            this.btnAceptar.Text = "Guardar";
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            this.btnAceptar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.btnAceptar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAceptar.FlatAppearance.BorderSize = 0;
            this.btnAceptar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAceptar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAceptar.ForeColor = System.Drawing.Color.White;
            this.btnAceptar.UseVisualStyleBackColor = false;
            //
            // btnCancelar
            //
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.Location = new System.Drawing.Point(308, 326);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(85, 32);
            this.btnCancelar.TabIndex = 17;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.BackColor = System.Drawing.Color.White;
            this.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnCancelar.FlatAppearance.BorderSize = 1;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCancelar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnCancelar.UseVisualStyleBackColor = false;
            // 
            // pnlEncabezado
            // 
            this.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.pnlEncabezado.Controls.Add(this.pnlLineaEncabezado);
            this.pnlEncabezado.Controls.Add(this.lblSubtitulo);
            this.pnlEncabezado.Controls.Add(this.lblTitulo);
            this.pnlEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEncabezado.Location = new System.Drawing.Point(0, 0);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.Size = new System.Drawing.Size(410, 64);
            this.pnlEncabezado.TabIndex = 0;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(20, 8);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Nuevo periodo especial";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(21, 38);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Periodo extraordinario (SAT 99) para finiquitos, aguinaldo, PTU u otros pagos.";
            // 
            // pnlLineaEncabezado
            // 
            this.pnlLineaEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.pnlLineaEncabezado.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlLineaEncabezado.Location = new System.Drawing.Point(0, 61);
            this.pnlLineaEncabezado.Name = "pnlLineaEncabezado";
            this.pnlLineaEncabezado.Size = new System.Drawing.Size(410, 3);
            this.pnlLineaEncabezado.TabIndex = 2;
            //
            // FrmAgregarPeriodoEspecial
            //
            this.AcceptButton = this.btnAceptar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancelar;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(410, 376);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.cmbDiaDescanso);
            this.Controls.Add(this.lblDiaDescanso);
            this.Controls.Add(this.chkCalculaSeptimo);
            this.Controls.Add(this.nudDiasPeriodo);
            this.Controls.Add(this.lblDiasPeriodo);
            this.Controls.Add(this.dtpFechaPago);
            this.Controls.Add(this.lblFechaPago);
            this.Controls.Add(this.dtpFechaFin);
            this.Controls.Add(this.lblFechaFin);
            this.Controls.Add(this.dtpFechaInicio);
            this.Controls.Add(this.lblFechaInicio);
            this.Controls.Add(this.nudNumeroPeriodo);
            this.Controls.Add(this.lblNumeroPeriodo);
            this.Controls.Add(this.cmbMotivo);
            this.Controls.Add(this.lblMotivo);
            this.Controls.Add(this.pnlEncabezado);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmAgregarPeriodoEspecial";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Nuevo Periodo Especial (SAT 99)";
            ((System.ComponentModel.ISupportInitialize)(this.nudNumeroPeriodo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDiasPeriodo)).EndInit();
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblMotivo;
        private System.Windows.Forms.ComboBox cmbMotivo;
        private System.Windows.Forms.Label lblNumeroPeriodo;
        private System.Windows.Forms.NumericUpDown nudNumeroPeriodo;
        private System.Windows.Forms.Label lblFechaInicio;
        private System.Windows.Forms.DateTimePicker dtpFechaInicio;
        private System.Windows.Forms.Label lblFechaFin;
        private System.Windows.Forms.DateTimePicker dtpFechaFin;
        private System.Windows.Forms.Label lblFechaPago;
        private System.Windows.Forms.DateTimePicker dtpFechaPago;
        private System.Windows.Forms.Label lblDiasPeriodo;
        private System.Windows.Forms.NumericUpDown nudDiasPeriodo;
        private System.Windows.Forms.Label lblDiaDescanso;
        private System.Windows.Forms.ComboBox cmbDiaDescanso;
        private System.Windows.Forms.CheckBox chkCalculaSeptimo;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Panel pnlLineaEncabezado;
    }
}
