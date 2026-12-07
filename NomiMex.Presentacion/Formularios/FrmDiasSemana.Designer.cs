namespace NomiMex.Presentacion.Formularios
{
    partial class FrmDiasSemana
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label LblEncabezado;
        private System.Windows.Forms.Label LblDias;
        private System.Windows.Forms.ComboBox cmbDias;
        private System.Windows.Forms.RadioButton rdoPeriodo;
        private System.Windows.Forms.RadioButton rdoFijo;
        private System.Windows.Forms.Label LblNota;
        private System.Windows.Forms.Button BtnAceptar;
        private System.Windows.Forms.Button BtnCancelar;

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
            this.LblEncabezado = new System.Windows.Forms.Label();
            this.LblDias = new System.Windows.Forms.Label();
            this.cmbDias = new System.Windows.Forms.ComboBox();
            this.rdoPeriodo = new System.Windows.Forms.RadioButton();
            this.rdoFijo = new System.Windows.Forms.RadioButton();
            this.LblNota = new System.Windows.Forms.Label();
            this.BtnAceptar = new System.Windows.Forms.Button();
            this.BtnCancelar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // LblEncabezado
            //
            this.LblEncabezado.Location = new System.Drawing.Point(16, 14);
            this.LblEncabezado.Name = "LblEncabezado";
            this.LblEncabezado.Size = new System.Drawing.Size(438, 36);
            this.LblEncabezado.TabIndex = 0;
            //
            // LblDias
            //
            this.LblDias.AutoSize = true;
            this.LblDias.Location = new System.Drawing.Point(16, 62);
            this.LblDias.Name = "LblDias";
            this.LblDias.Size = new System.Drawing.Size(142, 15);
            this.LblDias.TabIndex = 1;
            this.LblDias.Text = "Días laborados por semana";
            //
            // cmbDias
            //
            this.cmbDias.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDias.FormattingEnabled = true;
            this.cmbDias.Location = new System.Drawing.Point(16, 82);
            this.cmbDias.Name = "cmbDias";
            this.cmbDias.Size = new System.Drawing.Size(438, 23);
            this.cmbDias.TabIndex = 2;
            //
            // rdoPeriodo
            //
            this.rdoPeriodo.Location = new System.Drawing.Point(16, 116);
            this.rdoPeriodo.Name = "rdoPeriodo";
            this.rdoPeriodo.Size = new System.Drawing.Size(438, 22);
            this.rdoPeriodo.TabIndex = 3;
            this.rdoPeriodo.TabStop = true;
            this.rdoPeriodo.UseVisualStyleBackColor = true;
            this.rdoPeriodo.Checked = true;
            //
            // rdoFijo
            //
            this.rdoFijo.Location = new System.Drawing.Point(16, 142);
            this.rdoFijo.Name = "rdoFijo";
            this.rdoFijo.Size = new System.Drawing.Size(438, 22);
            this.rdoFijo.TabIndex = 4;
            this.rdoFijo.UseVisualStyleBackColor = true;
            //
            // LblNota
            //
            this.LblNota.Location = new System.Drawing.Point(16, 170);
            this.LblNota.Name = "LblNota";
            this.LblNota.Size = new System.Drawing.Size(438, 18);
            this.LblNota.TabIndex = 5;
            this.LblNota.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.LblNota.Text = "Fijo: \"Según contrato / jornada\" regresa a los días de su tipo de jornada.";
            //
            // BtnAceptar
            //
            this.BtnAceptar.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.BtnAceptar.Location = new System.Drawing.Point(228, 186);
            this.BtnAceptar.Name = "BtnAceptar";
            this.BtnAceptar.Size = new System.Drawing.Size(110, 32);
            this.BtnAceptar.TabIndex = 6;
            this.BtnAceptar.Text = "Aceptar";
            this.BtnAceptar.UseVisualStyleBackColor = true;
            //
            // BtnCancelar
            //
            this.BtnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.BtnCancelar.Location = new System.Drawing.Point(344, 186);
            this.BtnCancelar.Name = "BtnCancelar";
            this.BtnCancelar.Size = new System.Drawing.Size(110, 32);
            this.BtnCancelar.TabIndex = 7;
            this.BtnCancelar.Text = "Cancelar";
            this.BtnCancelar.UseVisualStyleBackColor = true;
            //
            // FrmDiasSemana
            //
            this.AcceptButton = this.BtnAceptar;
            this.CancelButton = this.BtnCancelar;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(470, 232);
            this.Controls.Add(this.LblEncabezado);
            this.Controls.Add(this.LblDias);
            this.Controls.Add(this.cmbDias);
            this.Controls.Add(this.rdoPeriodo);
            this.Controls.Add(this.rdoFijo);
            this.Controls.Add(this.LblNota);
            this.Controls.Add(this.BtnAceptar);
            this.Controls.Add(this.BtnCancelar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmDiasSemana";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Días laborados por semana";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
