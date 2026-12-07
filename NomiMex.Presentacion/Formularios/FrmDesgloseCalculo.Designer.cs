namespace NomiMex.Presentacion.Formularios
{
    partial class FrmDesgloseCalculo
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            this.lblConcepto = new System.Windows.Forms.Label();
            this.lblImporte = new System.Windows.Forms.Label();
            this.lblAyuda = new System.Windows.Forms.Label();
            this.txtDesglose = new System.Windows.Forms.TextBox();
            this.pnlBotones = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnCopiar = new System.Windows.Forms.Button();
            this.pnlBotones.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblConcepto
            // 
            this.lblConcepto.AutoEllipsis = true;
            this.lblConcepto.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblConcepto.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.lblConcepto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.lblConcepto.Location = new System.Drawing.Point(12, 12);
            this.lblConcepto.Name = "lblConcepto";
            this.lblConcepto.Size = new System.Drawing.Size(836, 28);
            this.lblConcepto.TabIndex = 0;
            // 
            // lblImporte
            // 
            this.lblImporte.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblImporte.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblImporte.Location = new System.Drawing.Point(12, 40);
            this.lblImporte.Name = "lblImporte";
            this.lblImporte.Size = new System.Drawing.Size(836, 22);
            this.lblImporte.TabIndex = 1;
            // 
            // lblAyuda
            // 
            this.lblAyuda.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAyuda.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblAyuda.Location = new System.Drawing.Point(12, 62);
            this.lblAyuda.Name = "lblAyuda";
            this.lblAyuda.Size = new System.Drawing.Size(836, 36);
            this.lblAyuda.TabIndex = 2;
            this.lblAyuda.Text = "Cada línea es una variable usada en el cálculo: [dato] viene del expediente o del periodo, [parámetro] de la configur" +
    "ación vigente (UMA, salario mínimo, política) y [fórmula] del catálogo de fórmulas, con su expresión.";
            // 
            // txtDesglose
            // 
            this.txtDesglose.BackColor = System.Drawing.Color.White;
            this.txtDesglose.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDesglose.Font = new System.Drawing.Font("Consolas", 9.75F);
            this.txtDesglose.Location = new System.Drawing.Point(12, 98);
            this.txtDesglose.Multiline = true;
            this.txtDesglose.Name = "txtDesglose";
            this.txtDesglose.ReadOnly = true;
            this.txtDesglose.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtDesglose.Size = new System.Drawing.Size(836, 400);
            this.txtDesglose.TabIndex = 3;
            this.txtDesglose.WordWrap = false;
            // 
            // pnlBotones
            // 
            this.pnlBotones.Controls.Add(this.btnCerrar);
            this.pnlBotones.Controls.Add(this.btnCopiar);
            this.pnlBotones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBotones.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.pnlBotones.Location = new System.Drawing.Point(12, 498);
            this.pnlBotones.Name = "pnlBotones";
            this.pnlBotones.Size = new System.Drawing.Size(836, 40);
            this.pnlBotones.TabIndex = 4;
            // 
            // btnCerrar
            // 
            this.btnCerrar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(100, 30);
            this.btnCerrar.TabIndex = 1;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            // 
            // btnCopiar
            // 
            this.btnCopiar.Name = "btnCopiar";
            this.btnCopiar.Size = new System.Drawing.Size(150, 30);
            this.btnCopiar.TabIndex = 0;
            this.btnCopiar.Text = "Copiar al portapapeles";
            this.btnCopiar.UseVisualStyleBackColor = true;
            this.btnCopiar.Click += new System.EventHandler(this.btnCopiar_Click);
            // 
            // FrmDesgloseCalculo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.CancelButton = this.btnCerrar;
            this.ClientSize = new System.Drawing.Size(860, 550);
            this.Controls.Add(this.txtDesglose);
            this.Controls.Add(this.pnlBotones);
            this.Controls.Add(this.lblAyuda);
            this.Controls.Add(this.lblImporte);
            this.Controls.Add(this.lblConcepto);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(600, 360);
            this.Name = "FrmDesgloseCalculo";
            this.Padding = new System.Windows.Forms.Padding(12);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "¿De dónde sale este importe?";
            this.pnlBotones.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblConcepto;
        private System.Windows.Forms.Label lblImporte;
        private System.Windows.Forms.Label lblAyuda;
        private System.Windows.Forms.TextBox txtDesglose;
        private System.Windows.Forms.FlowLayoutPanel pnlBotones;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Button btnCopiar;
    }
}
