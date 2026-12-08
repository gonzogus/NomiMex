namespace NomiMex.Presentacion.Formularios
{
    partial class FrmConfiguracionPac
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
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlLineaEncabezado = new System.Windows.Forms.Panel();
            this.lblProveedor = new System.Windows.Forms.Label();
            this.cmbProveedor = new System.Windows.Forms.ComboBox();
            this.grpAmbiente = new System.Windows.Forms.GroupBox();
            this.rdoPruebas = new System.Windows.Forms.RadioButton();
            this.rdoProduccion = new System.Windows.Forms.RadioButton();
            this.lblUrlTimbrado = new System.Windows.Forms.Label();
            this.txtUrlTimbrado = new System.Windows.Forms.TextBox();
            this.lblUrlCancelacion = new System.Windows.Forms.Label();
            this.txtUrlCancelacion = new System.Windows.Forms.TextBox();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.chkMostrarPassword = new System.Windows.Forms.CheckBox();
            this.lblAyuda = new System.Windows.Forms.Label();
            this.lblResultado = new System.Windows.Forms.Label();
            this.btnProbar = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.pnlEncabezado.SuspendLayout();
            this.grpAmbiente.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlEncabezado
            // 
            this.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.pnlEncabezado.Controls.Add(this.lblSubtitulo);
            this.pnlEncabezado.Controls.Add(this.lblTitulo);
            this.pnlEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEncabezado.Location = new System.Drawing.Point(0, 0);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.Size = new System.Drawing.Size(640, 70);
            this.pnlEncabezado.TabIndex = 0;
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(20, 42);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(330, 15);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Proveedor de certificación, ambiente y credenciales de timbrado";
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(18, 12);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(150, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Timbrado (PAC)";
            // 
            // pnlLineaEncabezado
            // 
            this.pnlLineaEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.pnlLineaEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLineaEncabezado.Location = new System.Drawing.Point(0, 70);
            this.pnlLineaEncabezado.Name = "pnlLineaEncabezado";
            this.pnlLineaEncabezado.Size = new System.Drawing.Size(640, 3);
            this.pnlLineaEncabezado.TabIndex = 1;
            // 
            // lblProveedor
            // 
            this.lblProveedor.AutoSize = true;
            this.lblProveedor.Location = new System.Drawing.Point(24, 95);
            this.lblProveedor.Name = "lblProveedor";
            this.lblProveedor.Size = new System.Drawing.Size(61, 15);
            this.lblProveedor.TabIndex = 2;
            this.lblProveedor.Text = "Proveedor";
            // 
            // cmbProveedor
            // 
            this.cmbProveedor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProveedor.FormattingEnabled = true;
            this.cmbProveedor.Items.AddRange(new object[] { "Finkok" });
            this.cmbProveedor.Location = new System.Drawing.Point(180, 92);
            this.cmbProveedor.Name = "cmbProveedor";
            this.cmbProveedor.Size = new System.Drawing.Size(200, 23);
            this.cmbProveedor.TabIndex = 3;
            // 
            // grpAmbiente
            // 
            this.grpAmbiente.Controls.Add(this.rdoPruebas);
            this.grpAmbiente.Controls.Add(this.rdoProduccion);
            this.grpAmbiente.Location = new System.Drawing.Point(24, 125);
            this.grpAmbiente.Name = "grpAmbiente";
            this.grpAmbiente.Size = new System.Drawing.Size(590, 55);
            this.grpAmbiente.TabIndex = 4;
            this.grpAmbiente.TabStop = false;
            this.grpAmbiente.Text = "Ambiente";
            // 
            // rdoPruebas
            // 
            this.rdoPruebas.AutoSize = true;
            this.rdoPruebas.Checked = true;
            this.rdoPruebas.Location = new System.Drawing.Point(16, 22);
            this.rdoPruebas.Name = "rdoPruebas";
            this.rdoPruebas.Size = new System.Drawing.Size(210, 19);
            this.rdoPruebas.TabIndex = 0;
            this.rdoPruebas.TabStop = true;
            this.rdoPruebas.Text = "Pruebas (demo, sin validez fiscal)";
            this.rdoPruebas.UseVisualStyleBackColor = true;
            this.rdoPruebas.CheckedChanged += new System.EventHandler(this.rdoAmbiente_CheckedChanged);
            // 
            // rdoProduccion
            // 
            this.rdoProduccion.AutoSize = true;
            this.rdoProduccion.Location = new System.Drawing.Point(300, 22);
            this.rdoProduccion.Name = "rdoProduccion";
            this.rdoProduccion.Size = new System.Drawing.Size(180, 19);
            this.rdoProduccion.TabIndex = 1;
            this.rdoProduccion.Text = "Producción (timbres reales)";
            this.rdoProduccion.UseVisualStyleBackColor = true;
            this.rdoProduccion.CheckedChanged += new System.EventHandler(this.rdoAmbiente_CheckedChanged);
            // 
            // lblUrlTimbrado
            // 
            this.lblUrlTimbrado.AutoSize = true;
            this.lblUrlTimbrado.Location = new System.Drawing.Point(24, 197);
            this.lblUrlTimbrado.Name = "lblUrlTimbrado";
            this.lblUrlTimbrado.Size = new System.Drawing.Size(103, 15);
            this.lblUrlTimbrado.TabIndex = 5;
            this.lblUrlTimbrado.Text = "URL de timbrado";
            // 
            // txtUrlTimbrado
            // 
            this.txtUrlTimbrado.Location = new System.Drawing.Point(180, 194);
            this.txtUrlTimbrado.MaxLength = 250;
            this.txtUrlTimbrado.Name = "txtUrlTimbrado";
            this.txtUrlTimbrado.Size = new System.Drawing.Size(434, 23);
            this.txtUrlTimbrado.TabIndex = 6;
            // 
            // lblUrlCancelacion
            // 
            this.lblUrlCancelacion.AutoSize = true;
            this.lblUrlCancelacion.Location = new System.Drawing.Point(24, 231);
            this.lblUrlCancelacion.Name = "lblUrlCancelacion";
            this.lblUrlCancelacion.Size = new System.Drawing.Size(118, 15);
            this.lblUrlCancelacion.TabIndex = 7;
            this.lblUrlCancelacion.Text = "URL de cancelación";
            // 
            // txtUrlCancelacion
            // 
            this.txtUrlCancelacion.Location = new System.Drawing.Point(180, 228);
            this.txtUrlCancelacion.MaxLength = 250;
            this.txtUrlCancelacion.Name = "txtUrlCancelacion";
            this.txtUrlCancelacion.Size = new System.Drawing.Size(434, 23);
            this.txtUrlCancelacion.TabIndex = 8;
            // 
            // lblUsuario
            // 
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Location = new System.Drawing.Point(24, 270);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(110, 15);
            this.lblUsuario.TabIndex = 9;
            this.lblUsuario.Text = "Usuario (correo) *";
            // 
            // txtUsuario
            // 
            this.txtUsuario.Location = new System.Drawing.Point(180, 267);
            this.txtUsuario.MaxLength = 100;
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.Size = new System.Drawing.Size(300, 23);
            this.txtUsuario.TabIndex = 10;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(24, 304);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(70, 15);
            this.lblPassword.TabIndex = 11;
            this.lblPassword.Text = "Contraseña";
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(180, 301);
            this.txtPassword.MaxLength = 200;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(300, 23);
            this.txtPassword.TabIndex = 12;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // chkMostrarPassword
            // 
            this.chkMostrarPassword.AutoSize = true;
            this.chkMostrarPassword.Location = new System.Drawing.Point(492, 303);
            this.chkMostrarPassword.Name = "chkMostrarPassword";
            this.chkMostrarPassword.Size = new System.Drawing.Size(68, 19);
            this.chkMostrarPassword.TabIndex = 13;
            this.chkMostrarPassword.Text = "Mostrar";
            this.chkMostrarPassword.UseVisualStyleBackColor = true;
            this.chkMostrarPassword.CheckedChanged += new System.EventHandler(this.chkMostrarPassword_CheckedChanged);
            // 
            // lblAyuda
            // 
            this.lblAyuda.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblAyuda.Location = new System.Drawing.Point(24, 336);
            this.lblAyuda.Name = "lblAyuda";
            this.lblAyuda.Size = new System.Drawing.Size(590, 64);
            this.lblAyuda.TabIndex = 14;
            this.lblAyuda.Text = "La contraseña se guarda cifrada; déjela en blanco para conservar la guardada. En pruebas, el RFC emisor (con su CSD de prueba del SAT) " +
    "debe estar dado de alta como cliente en la cuenta demo de Finkok. Probar credenciales no timbra ni consume timbres.";
            // 
            // lblResultado
            // 
            this.lblResultado.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResultado.Location = new System.Drawing.Point(24, 402);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(590, 40);
            this.lblResultado.TabIndex = 15;
            // 
            // btnProbar
            // 
            this.btnProbar.BackColor = System.Drawing.Color.White;
            this.btnProbar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProbar.Location = new System.Drawing.Point(24, 450);
            this.btnProbar.Name = "btnProbar";
            this.btnProbar.Size = new System.Drawing.Size(160, 32);
            this.btnProbar.TabIndex = 16;
            this.btnProbar.Text = "Probar credenciales";
            this.btnProbar.UseVisualStyleBackColor = false;
            this.btnProbar.Click += new System.EventHandler(this.btnProbar_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.btnGuardar.FlatAppearance.BorderSize = 0;
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Location = new System.Drawing.Point(368, 450);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(120, 32);
            this.btnGuardar.TabIndex = 17;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnCerrar
            // 
            this.btnCerrar.BackColor = System.Drawing.Color.White;
            this.btnCerrar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrar.Location = new System.Drawing.Point(494, 450);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(120, 32);
            this.btnCerrar.TabIndex = 18;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = false;
            // 
            // FrmConfiguracionPac
            // 
            this.AcceptButton = this.btnGuardar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.CancelButton = this.btnCerrar;
            this.ClientSize = new System.Drawing.Size(640, 500);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnProbar);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.lblAyuda);
            this.Controls.Add(this.chkMostrarPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtUsuario);
            this.Controls.Add(this.lblUsuario);
            this.Controls.Add(this.txtUrlCancelacion);
            this.Controls.Add(this.lblUrlCancelacion);
            this.Controls.Add(this.txtUrlTimbrado);
            this.Controls.Add(this.lblUrlTimbrado);
            this.Controls.Add(this.grpAmbiente);
            this.Controls.Add(this.cmbProveedor);
            this.Controls.Add(this.lblProveedor);
            this.Controls.Add(this.pnlLineaEncabezado);
            this.Controls.Add(this.pnlEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmConfiguracionPac";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Timbrado (PAC)";
            this.Load += new System.EventHandler(this.FrmConfiguracionPac_Load);
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.grpAmbiente.ResumeLayout(false);
            this.grpAmbiente.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel pnlLineaEncabezado;
        private System.Windows.Forms.Label lblProveedor;
        private System.Windows.Forms.ComboBox cmbProveedor;
        private System.Windows.Forms.GroupBox grpAmbiente;
        private System.Windows.Forms.RadioButton rdoPruebas;
        private System.Windows.Forms.RadioButton rdoProduccion;
        private System.Windows.Forms.Label lblUrlTimbrado;
        private System.Windows.Forms.TextBox txtUrlTimbrado;
        private System.Windows.Forms.Label lblUrlCancelacion;
        private System.Windows.Forms.TextBox txtUrlCancelacion;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.CheckBox chkMostrarPassword;
        private System.Windows.Forms.Label lblAyuda;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.Button btnProbar;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCerrar;
    }
}
