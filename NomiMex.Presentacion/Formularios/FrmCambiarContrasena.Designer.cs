namespace NomiMex.Presentacion.Formularios
{
    partial class FrmCambiarContrasena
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
            this.PnlEncabezado = new System.Windows.Forms.Panel();
            this.LblSubtitulo = new System.Windows.Forms.Label();
            this.LblTitulo = new System.Windows.Forms.Label();
            this.PnlModoRecuperacion = new System.Windows.Forms.Panel();
            this.TxtCodigo = new System.Windows.Forms.TextBox();
            this.LblCodigo = new System.Windows.Forms.Label();
            this.LblInfoCodigo = new System.Windows.Forms.Label();
            this.BtnEnviarCodigo = new System.Windows.Forms.Button();
            this.TxtCorreo = new System.Windows.Forms.TextBox();
            this.LblCorreo = new System.Windows.Forms.Label();
            this.PnlModoVoluntario = new System.Windows.Forms.Panel();
            this.TxtPasswordActual = new System.Windows.Forms.TextBox();
            this.LblPasswordActual = new System.Windows.Forms.Label();
            this.LblNuevaPassword = new System.Windows.Forms.Label();
            this.TxtNuevaPassword = new System.Windows.Forms.TextBox();
            this.LblConfirmarPassword = new System.Windows.Forms.Label();
            this.TxtConfirmarPassword = new System.Windows.Forms.TextBox();
            this.ChkMostrarPassword = new System.Windows.Forms.CheckBox();
            this.LblRequisitos = new System.Windows.Forms.Label();
            this.BtnGuardar = new System.Windows.Forms.Button();
            this.BtnCancelar = new System.Windows.Forms.Button();
            this.PnlEncabezado.SuspendLayout();
            this.PnlModoRecuperacion.SuspendLayout();
            this.PnlModoVoluntario.SuspendLayout();
            this.SuspendLayout();
            //
            // PnlEncabezado
            //
            this.PnlEncabezado.BackColor = System.Drawing.Color.FromArgb(15, 44, 89);
            this.PnlEncabezado.Controls.Add(this.LblSubtitulo);
            this.PnlEncabezado.Controls.Add(this.LblTitulo);
            this.PnlEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlEncabezado.Location = new System.Drawing.Point(0, 0);
            this.PnlEncabezado.Name = "PnlEncabezado";
            this.PnlEncabezado.Size = new System.Drawing.Size(460, 74);
            this.PnlEncabezado.TabIndex = 0;
            //
            // LblSubtitulo
            //
            this.LblSubtitulo.AutoSize = true;
            this.LblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.LblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.LblSubtitulo.Location = new System.Drawing.Point(26, 44);
            this.LblSubtitulo.Name = "LblSubtitulo";
            this.LblSubtitulo.Size = new System.Drawing.Size(241, 17);
            this.LblSubtitulo.TabIndex = 1;
            this.LblSubtitulo.Text = "Le enviaremos un código a su correo";
            //
            // LblTitulo
            //
            this.LblTitulo.AutoSize = true;
            this.LblTitulo.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.LblTitulo.ForeColor = System.Drawing.Color.White;
            this.LblTitulo.Location = new System.Drawing.Point(23, 12);
            this.LblTitulo.Name = "LblTitulo";
            this.LblTitulo.Size = new System.Drawing.Size(181, 28);
            this.LblTitulo.TabIndex = 0;
            this.LblTitulo.Text = "Recuperar acceso";
            //
            // PnlModoRecuperacion
            //
            this.PnlModoRecuperacion.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            this.PnlModoRecuperacion.Controls.Add(this.TxtCodigo);
            this.PnlModoRecuperacion.Controls.Add(this.LblCodigo);
            this.PnlModoRecuperacion.Controls.Add(this.LblInfoCodigo);
            this.PnlModoRecuperacion.Controls.Add(this.BtnEnviarCodigo);
            this.PnlModoRecuperacion.Controls.Add(this.TxtCorreo);
            this.PnlModoRecuperacion.Controls.Add(this.LblCorreo);
            this.PnlModoRecuperacion.Location = new System.Drawing.Point(20, 86);
            this.PnlModoRecuperacion.Name = "PnlModoRecuperacion";
            this.PnlModoRecuperacion.Size = new System.Drawing.Size(420, 150);
            this.PnlModoRecuperacion.TabIndex = 1;
            //
            // TxtCodigo
            //
            this.TxtCodigo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtCodigo.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.TxtCodigo.Location = new System.Drawing.Point(0, 114);
            this.TxtCodigo.MaxLength = 128;
            this.TxtCodigo.Name = "TxtCodigo";
            this.TxtCodigo.Size = new System.Drawing.Size(420, 27);
            this.TxtCodigo.TabIndex = 5;
            //
            // LblCodigo
            //
            this.LblCodigo.AutoSize = true;
            this.LblCodigo.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.LblCodigo.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.LblCodigo.Location = new System.Drawing.Point(-3, 93);
            this.LblCodigo.Name = "LblCodigo";
            this.LblCodigo.Size = new System.Drawing.Size(144, 17);
            this.LblCodigo.TabIndex = 4;
            this.LblCodigo.Text = "Código de verificación";
            //
            // LblInfoCodigo
            //
            this.LblInfoCodigo.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.LblInfoCodigo.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.LblInfoCodigo.Location = new System.Drawing.Point(-3, 55);
            this.LblInfoCodigo.Name = "LblInfoCodigo";
            this.LblInfoCodigo.Size = new System.Drawing.Size(423, 32);
            this.LblInfoCodigo.TabIndex = 3;
            this.LblInfoCodigo.Text = "Se enviará un código de verificación al correo registrado.";
            //
            // BtnEnviarCodigo
            //
            this.BtnEnviarCodigo.BackColor = System.Drawing.Color.FromArgb(0, 135, 90);
            this.BtnEnviarCodigo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnEnviarCodigo.FlatAppearance.BorderSize = 0;
            this.BtnEnviarCodigo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 110, 74);
            this.BtnEnviarCodigo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnEnviarCodigo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.BtnEnviarCodigo.ForeColor = System.Drawing.Color.White;
            this.BtnEnviarCodigo.Location = new System.Drawing.Point(290, 21);
            this.BtnEnviarCodigo.Name = "BtnEnviarCodigo";
            this.BtnEnviarCodigo.Size = new System.Drawing.Size(130, 28);
            this.BtnEnviarCodigo.TabIndex = 2;
            this.BtnEnviarCodigo.Text = "Enviar código";
            this.BtnEnviarCodigo.UseVisualStyleBackColor = false;
            this.BtnEnviarCodigo.Click += new System.EventHandler(this.BtnEnviarCodigo_Click);
            //
            // TxtCorreo
            //
            this.TxtCorreo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtCorreo.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.TxtCorreo.Location = new System.Drawing.Point(0, 22);
            this.TxtCorreo.MaxLength = 150;
            this.TxtCorreo.Name = "TxtCorreo";
            this.TxtCorreo.Size = new System.Drawing.Size(280, 27);
            this.TxtCorreo.TabIndex = 1;
            //
            // LblCorreo
            //
            this.LblCorreo.AutoSize = true;
            this.LblCorreo.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.LblCorreo.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.LblCorreo.Location = new System.Drawing.Point(-3, 1);
            this.LblCorreo.Name = "LblCorreo";
            this.LblCorreo.Size = new System.Drawing.Size(116, 17);
            this.LblCorreo.TabIndex = 0;
            this.LblCorreo.Text = "Correo electrónico";
            //
            // PnlModoVoluntario
            //
            this.PnlModoVoluntario.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            this.PnlModoVoluntario.Controls.Add(this.TxtPasswordActual);
            this.PnlModoVoluntario.Controls.Add(this.LblPasswordActual);
            this.PnlModoVoluntario.Location = new System.Drawing.Point(20, 86);
            this.PnlModoVoluntario.Name = "PnlModoVoluntario";
            this.PnlModoVoluntario.Size = new System.Drawing.Size(420, 150);
            this.PnlModoVoluntario.TabIndex = 2;
            //
            // TxtPasswordActual
            //
            this.TxtPasswordActual.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtPasswordActual.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.TxtPasswordActual.Location = new System.Drawing.Point(0, 22);
            this.TxtPasswordActual.MaxLength = 256;
            this.TxtPasswordActual.Name = "TxtPasswordActual";
            this.TxtPasswordActual.Size = new System.Drawing.Size(420, 27);
            this.TxtPasswordActual.TabIndex = 1;
            this.TxtPasswordActual.UseSystemPasswordChar = true;
            //
            // LblPasswordActual
            //
            this.LblPasswordActual.AutoSize = true;
            this.LblPasswordActual.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.LblPasswordActual.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.LblPasswordActual.Location = new System.Drawing.Point(-3, 1);
            this.LblPasswordActual.Name = "LblPasswordActual";
            this.LblPasswordActual.Size = new System.Drawing.Size(114, 17);
            this.LblPasswordActual.TabIndex = 0;
            this.LblPasswordActual.Text = "Contraseña actual";
            //
            // LblNuevaPassword
            //
            this.LblNuevaPassword.AutoSize = true;
            this.LblNuevaPassword.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.LblNuevaPassword.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.LblNuevaPassword.Location = new System.Drawing.Point(17, 246);
            this.LblNuevaPassword.Name = "LblNuevaPassword";
            this.LblNuevaPassword.Size = new System.Drawing.Size(118, 17);
            this.LblNuevaPassword.TabIndex = 3;
            this.LblNuevaPassword.Text = "Nueva contraseña";
            //
            // TxtNuevaPassword
            //
            this.TxtNuevaPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtNuevaPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.TxtNuevaPassword.Location = new System.Drawing.Point(20, 268);
            this.TxtNuevaPassword.MaxLength = 256;
            this.TxtNuevaPassword.Name = "TxtNuevaPassword";
            this.TxtNuevaPassword.Size = new System.Drawing.Size(420, 27);
            this.TxtNuevaPassword.TabIndex = 4;
            this.TxtNuevaPassword.UseSystemPasswordChar = true;
            //
            // LblConfirmarPassword
            //
            this.LblConfirmarPassword.AutoSize = true;
            this.LblConfirmarPassword.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.LblConfirmarPassword.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.LblConfirmarPassword.Location = new System.Drawing.Point(17, 302);
            this.LblConfirmarPassword.Name = "LblConfirmarPassword";
            this.LblConfirmarPassword.Size = new System.Drawing.Size(177, 17);
            this.LblConfirmarPassword.TabIndex = 5;
            this.LblConfirmarPassword.Text = "Confirmar nueva contraseña";
            //
            // TxtConfirmarPassword
            //
            this.TxtConfirmarPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtConfirmarPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.TxtConfirmarPassword.Location = new System.Drawing.Point(20, 324);
            this.TxtConfirmarPassword.MaxLength = 256;
            this.TxtConfirmarPassword.Name = "TxtConfirmarPassword";
            this.TxtConfirmarPassword.Size = new System.Drawing.Size(420, 27);
            this.TxtConfirmarPassword.TabIndex = 6;
            this.TxtConfirmarPassword.UseSystemPasswordChar = true;
            //
            // ChkMostrarPassword
            //
            this.ChkMostrarPassword.AutoSize = true;
            this.ChkMostrarPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ChkMostrarPassword.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.ChkMostrarPassword.Location = new System.Drawing.Point(20, 358);
            this.ChkMostrarPassword.Name = "ChkMostrarPassword";
            this.ChkMostrarPassword.Size = new System.Drawing.Size(146, 19);
            this.ChkMostrarPassword.TabIndex = 7;
            this.ChkMostrarPassword.Text = "Mostrar contraseñas";
            this.ChkMostrarPassword.UseVisualStyleBackColor = true;
            this.ChkMostrarPassword.CheckedChanged += new System.EventHandler(this.ChkMostrarPassword_CheckedChanged);
            //
            // LblRequisitos
            //
            this.LblRequisitos.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.LblRequisitos.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.LblRequisitos.Location = new System.Drawing.Point(17, 382);
            this.LblRequisitos.Name = "LblRequisitos";
            this.LblRequisitos.Size = new System.Drawing.Size(423, 30);
            this.LblRequisitos.TabIndex = 8;
            this.LblRequisitos.Text = "Mínimo 10 caracteres, con mayúsculas, minúsculas y números.";
            //
            // BtnGuardar
            //
            this.BtnGuardar.BackColor = System.Drawing.Color.FromArgb(0, 135, 90);
            this.BtnGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnGuardar.FlatAppearance.BorderSize = 0;
            this.BtnGuardar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 110, 74);
            this.BtnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnGuardar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.BtnGuardar.ForeColor = System.Drawing.Color.White;
            this.BtnGuardar.Location = new System.Drawing.Point(20, 418);
            this.BtnGuardar.Name = "BtnGuardar";
            this.BtnGuardar.Size = new System.Drawing.Size(420, 44);
            this.BtnGuardar.TabIndex = 9;
            this.BtnGuardar.Text = "Restablecer contraseña";
            this.BtnGuardar.UseVisualStyleBackColor = false;
            this.BtnGuardar.Click += new System.EventHandler(this.BtnGuardar_Click);
            //
            // BtnCancelar
            //
            this.BtnCancelar.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.BtnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnCancelar.FlatAppearance.BorderSize = 0;
            this.BtnCancelar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.BtnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnCancelar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.BtnCancelar.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.BtnCancelar.Location = new System.Drawing.Point(20, 468);
            this.BtnCancelar.Name = "BtnCancelar";
            this.BtnCancelar.Size = new System.Drawing.Size(420, 34);
            this.BtnCancelar.TabIndex = 10;
            this.BtnCancelar.Text = "Cancelar";
            this.BtnCancelar.UseVisualStyleBackColor = false;
            this.BtnCancelar.Click += new System.EventHandler(this.BtnCancelar_Click);
            //
            // FrmCambiarContrasena
            //
            this.AcceptButton = this.BtnGuardar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            this.CancelButton = this.BtnCancelar;
            this.ClientSize = new System.Drawing.Size(460, 520);
            this.Controls.Add(this.BtnCancelar);
            this.Controls.Add(this.BtnGuardar);
            this.Controls.Add(this.LblRequisitos);
            this.Controls.Add(this.ChkMostrarPassword);
            this.Controls.Add(this.TxtConfirmarPassword);
            this.Controls.Add(this.LblConfirmarPassword);
            this.Controls.Add(this.TxtNuevaPassword);
            this.Controls.Add(this.LblNuevaPassword);
            this.Controls.Add(this.PnlModoVoluntario);
            this.Controls.Add(this.PnlModoRecuperacion);
            this.Controls.Add(this.PnlEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmCambiarContrasena";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "NomiMex - Contraseña";
            this.PnlEncabezado.ResumeLayout(false);
            this.PnlEncabezado.PerformLayout();
            this.PnlModoRecuperacion.ResumeLayout(false);
            this.PnlModoRecuperacion.PerformLayout();
            this.PnlModoVoluntario.ResumeLayout(false);
            this.PnlModoVoluntario.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel PnlEncabezado;
        private System.Windows.Forms.Label LblSubtitulo;
        private System.Windows.Forms.Label LblTitulo;
        private System.Windows.Forms.Panel PnlModoRecuperacion;
        private System.Windows.Forms.TextBox TxtCodigo;
        private System.Windows.Forms.Label LblCodigo;
        private System.Windows.Forms.Label LblInfoCodigo;
        private System.Windows.Forms.Button BtnEnviarCodigo;
        private System.Windows.Forms.TextBox TxtCorreo;
        private System.Windows.Forms.Label LblCorreo;
        private System.Windows.Forms.Panel PnlModoVoluntario;
        private System.Windows.Forms.TextBox TxtPasswordActual;
        private System.Windows.Forms.Label LblPasswordActual;
        private System.Windows.Forms.Label LblNuevaPassword;
        private System.Windows.Forms.TextBox TxtNuevaPassword;
        private System.Windows.Forms.Label LblConfirmarPassword;
        private System.Windows.Forms.TextBox TxtConfirmarPassword;
        private System.Windows.Forms.CheckBox ChkMostrarPassword;
        private System.Windows.Forms.Label LblRequisitos;
        private System.Windows.Forms.Button BtnGuardar;
        private System.Windows.Forms.Button BtnCancelar;
    }
}
