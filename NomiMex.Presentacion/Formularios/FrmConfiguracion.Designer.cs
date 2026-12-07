namespace NomiMex.Presentacion.Formularios
{
    partial class FrmConfiguracion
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
            this.PnlAcciones = new System.Windows.Forms.Panel();
            this.BtnCancelar = new System.Windows.Forms.Button();
            this.BtnGuardar = new System.Windows.Forms.Button();
            this.TabConfiguracion = new System.Windows.Forms.TabControl();
            this.TabConexion = new System.Windows.Forms.TabPage();
            this.LblEstadoConexion = new System.Windows.Forms.Label();
            this.BtnProbarConexion = new System.Windows.Forms.Button();
            this.NudTimeout = new System.Windows.Forms.NumericUpDown();
            this.LblTimeout = new System.Windows.Forms.Label();
            this.ChkMostrarPassword = new System.Windows.Forms.CheckBox();
            this.TxtPassword = new System.Windows.Forms.TextBox();
            this.LblPassword = new System.Windows.Forms.Label();
            this.TxtUsuario = new System.Windows.Forms.TextBox();
            this.LblUsuario = new System.Windows.Forms.Label();
            this.CmbAutenticacion = new System.Windows.Forms.ComboBox();
            this.LblAutenticacion = new System.Windows.Forms.Label();
            this.TxtBaseDatos = new System.Windows.Forms.TextBox();
            this.LblBaseDatos = new System.Windows.Forms.Label();
            this.TxtServidor = new System.Windows.Forms.TextBox();
            this.LblServidor = new System.Windows.Forms.Label();
            this.TabCorreo = new System.Windows.Forms.TabPage();
            this.BtnEnviarPrueba = new System.Windows.Forms.Button();
            this.TxtCorreoPrueba = new System.Windows.Forms.TextBox();
            this.LblCorreoPrueba = new System.Windows.Forms.Label();
            this.TxtCuerpo = new System.Windows.Forms.TextBox();
            this.LblCuerpo = new System.Windows.Forms.Label();
            this.TxtAsunto = new System.Windows.Forms.TextBox();
            this.LblAsunto = new System.Windows.Forms.Label();
            this.ChkMostrarSmtp = new System.Windows.Forms.CheckBox();
            this.TxtSmtpPassword = new System.Windows.Forms.TextBox();
            this.LblSmtpPassword = new System.Windows.Forms.Label();
            this.TxtNombreMostrar = new System.Windows.Forms.TextBox();
            this.LblNombreMostrar = new System.Windows.Forms.Label();
            this.TxtRemitente = new System.Windows.Forms.TextBox();
            this.LblRemitente = new System.Windows.Forms.Label();
            this.ChkSsl = new System.Windows.Forms.CheckBox();
            this.NudPuerto = new System.Windows.Forms.NumericUpDown();
            this.LblPuerto = new System.Windows.Forms.Label();
            this.TxtSmtpServidor = new System.Windows.Forms.TextBox();
            this.LblSmtpServidor = new System.Windows.Forms.Label();
            this.TabBitacoras = new System.Windows.Forms.TabPage();
            this.BtnExaminarExport = new System.Windows.Forms.Button();
            this.TxtRutaExportRecibos = new System.Windows.Forms.TextBox();
            this.LblRutaExport = new System.Windows.Forms.Label();
            this.NudDiasRetencion = new System.Windows.Forms.NumericUpDown();
            this.LblDiasRetencion = new System.Windows.Forms.Label();
            this.CmbNivelLog = new System.Windows.Forms.ComboBox();
            this.LblNivelLog = new System.Windows.Forms.Label();
            this.BtnAbrirCarpetaLogs = new System.Windows.Forms.Button();
            this.BtnExaminarLogs = new System.Windows.Forms.Button();
            this.TxtCarpetaLogs = new System.Windows.Forms.TextBox();
            this.LblCarpetaLogs = new System.Windows.Forms.Label();
            this.TabGeneral = new System.Windows.Forms.TabPage();
            this.BtnCrearRespaldo = new System.Windows.Forms.Button();
            this.BtnExaminarRespaldos = new System.Windows.Forms.Button();
            this.TxtRutaRespaldos = new System.Windows.Forms.TextBox();
            this.LblRutaRespaldos = new System.Windows.Forms.Label();
            this.ChkVerificarConexionInicio = new System.Windows.Forms.CheckBox();
            this.NudMinutosInactividad = new System.Windows.Forms.NumericUpDown();
            this.LblMinutosInactividad = new System.Windows.Forms.Label();
            this.folderBrowserDialog = new System.Windows.Forms.FolderBrowserDialog();
            this.BtnGuardaConexion = new System.Windows.Forms.Button();
            this.BtnCrearBD = new System.Windows.Forms.Button();
            this.TxtScrptsBD = new System.Windows.Forms.TextBox();
            this.PnlEncabezado.SuspendLayout();
            this.PnlAcciones.SuspendLayout();
            this.TabConfiguracion.SuspendLayout();
            this.TabConexion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NudTimeout)).BeginInit();
            this.TabCorreo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NudPuerto)).BeginInit();
            this.TabBitacoras.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NudDiasRetencion)).BeginInit();
            this.TabGeneral.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NudMinutosInactividad)).BeginInit();
            this.SuspendLayout();
            // 
            // PnlEncabezado
            // 
            this.PnlEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.PnlEncabezado.Controls.Add(this.LblSubtitulo);
            this.PnlEncabezado.Controls.Add(this.LblTitulo);
            this.PnlEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlEncabezado.Location = new System.Drawing.Point(0, 0);
            this.PnlEncabezado.Name = "PnlEncabezado";
            this.PnlEncabezado.Size = new System.Drawing.Size(584, 70);
            this.PnlEncabezado.TabIndex = 0;
            // 
            // LblSubtitulo
            // 
            this.LblSubtitulo.AutoSize = true;
            this.LblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.LblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.LblSubtitulo.Location = new System.Drawing.Point(22, 42);
            this.LblSubtitulo.Name = "LblSubtitulo";
            this.LblSubtitulo.Size = new System.Drawing.Size(256, 17);
            this.LblSubtitulo.TabIndex = 1;
            this.LblSubtitulo.Text = "Parámetros técnicos e infraestructura local";
            // 
            // LblTitulo
            // 
            this.LblTitulo.AutoSize = true;
            this.LblTitulo.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.LblTitulo.ForeColor = System.Drawing.Color.White;
            this.LblTitulo.Location = new System.Drawing.Point(20, 10);
            this.LblTitulo.Name = "LblTitulo";
            this.LblTitulo.Size = new System.Drawing.Size(258, 28);
            this.LblTitulo.TabIndex = 0;
            this.LblTitulo.Text = "Configuración del sistema";
            // 
            // PnlAcciones
            // 
            this.PnlAcciones.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.PnlAcciones.Controls.Add(this.BtnCancelar);
            this.PnlAcciones.Controls.Add(this.BtnGuardar);
            this.PnlAcciones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.PnlAcciones.Location = new System.Drawing.Point(0, 582);
            this.PnlAcciones.Name = "PnlAcciones";
            this.PnlAcciones.Size = new System.Drawing.Size(584, 58);
            this.PnlAcciones.TabIndex = 2;
            // 
            // BtnCancelar
            // 
            this.BtnCancelar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.BtnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.BtnCancelar.FlatAppearance.BorderSize = 0;
            this.BtnCancelar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.BtnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnCancelar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.BtnCancelar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.BtnCancelar.Location = new System.Drawing.Point(300, 12);
            this.BtnCancelar.Name = "BtnCancelar";
            this.BtnCancelar.Size = new System.Drawing.Size(120, 34);
            this.BtnCancelar.TabIndex = 0;
            this.BtnCancelar.Text = "Cerrar";
            this.BtnCancelar.UseVisualStyleBackColor = false;
            this.BtnCancelar.Click += new System.EventHandler(this.BtnCancelar_Click);
            // 
            // BtnGuardar
            // 
            this.BtnGuardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.BtnGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnGuardar.FlatAppearance.BorderSize = 0;
            this.BtnGuardar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(110)))), ((int)(((byte)(74)))));
            this.BtnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnGuardar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.BtnGuardar.ForeColor = System.Drawing.Color.White;
            this.BtnGuardar.Location = new System.Drawing.Point(432, 12);
            this.BtnGuardar.Name = "BtnGuardar";
            this.BtnGuardar.Size = new System.Drawing.Size(140, 34);
            this.BtnGuardar.TabIndex = 1;
            this.BtnGuardar.Text = "Guardar";
            this.BtnGuardar.UseVisualStyleBackColor = false;
            this.BtnGuardar.Click += new System.EventHandler(this.BtnGuardar_Click);
            // 
            // TabConfiguracion
            // 
            this.TabConfiguracion.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.TabConfiguracion.Controls.Add(this.TabConexion);
            this.TabConfiguracion.Controls.Add(this.TabCorreo);
            this.TabConfiguracion.Controls.Add(this.TabBitacoras);
            this.TabConfiguracion.Controls.Add(this.TabGeneral);
            this.TabConfiguracion.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.TabConfiguracion.Location = new System.Drawing.Point(12, 82);
            this.TabConfiguracion.Name = "TabConfiguracion";
            this.TabConfiguracion.SelectedIndex = 0;
            this.TabConfiguracion.Size = new System.Drawing.Size(560, 488);
            this.TabConfiguracion.TabIndex = 1;
            // 
            // TabConexion
            // 
            this.TabConexion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.TabConexion.Controls.Add(this.TxtScrptsBD);
            this.TabConexion.Controls.Add(this.BtnCrearBD);
            this.TabConexion.Controls.Add(this.BtnGuardaConexion);
            this.TabConexion.Controls.Add(this.LblEstadoConexion);
            this.TabConexion.Controls.Add(this.BtnProbarConexion);
            this.TabConexion.Controls.Add(this.NudTimeout);
            this.TabConexion.Controls.Add(this.LblTimeout);
            this.TabConexion.Controls.Add(this.ChkMostrarPassword);
            this.TabConexion.Controls.Add(this.TxtPassword);
            this.TabConexion.Controls.Add(this.LblPassword);
            this.TabConexion.Controls.Add(this.TxtUsuario);
            this.TabConexion.Controls.Add(this.LblUsuario);
            this.TabConexion.Controls.Add(this.CmbAutenticacion);
            this.TabConexion.Controls.Add(this.LblAutenticacion);
            this.TabConexion.Controls.Add(this.TxtBaseDatos);
            this.TabConexion.Controls.Add(this.LblBaseDatos);
            this.TabConexion.Controls.Add(this.TxtServidor);
            this.TabConexion.Controls.Add(this.LblServidor);
            this.TabConexion.Location = new System.Drawing.Point(4, 26);
            this.TabConexion.Name = "TabConexion";
            this.TabConexion.Padding = new System.Windows.Forms.Padding(3);
            this.TabConexion.Size = new System.Drawing.Size(552, 458);
            this.TabConexion.TabIndex = 0;
            this.TabConexion.Text = "Conexión a BD";
            // 
            // LblEstadoConexion
            // 
            this.LblEstadoConexion.AutoSize = true;
            this.LblEstadoConexion.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.LblEstadoConexion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.LblEstadoConexion.Location = new System.Drawing.Point(20, 330);
            this.LblEstadoConexion.Name = "LblEstadoConexion";
            this.LblEstadoConexion.Size = new System.Drawing.Size(0, 15);
            this.LblEstadoConexion.TabIndex = 14;
            // 
            // BtnProbarConexion
            // 
            this.BtnProbarConexion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.BtnProbarConexion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnProbarConexion.FlatAppearance.BorderSize = 0;
            this.BtnProbarConexion.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(110)))), ((int)(((byte)(74)))));
            this.BtnProbarConexion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnProbarConexion.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.BtnProbarConexion.ForeColor = System.Drawing.Color.White;
            this.BtnProbarConexion.Location = new System.Drawing.Point(340, 228);
            this.BtnProbarConexion.Name = "BtnProbarConexion";
            this.BtnProbarConexion.Size = new System.Drawing.Size(180, 36);
            this.BtnProbarConexion.TabIndex = 13;
            this.BtnProbarConexion.Text = "Probar conexión";
            this.BtnProbarConexion.UseVisualStyleBackColor = false;
            this.BtnProbarConexion.Click += new System.EventHandler(this.BtnProbarConexion_Click);
            // 
            // NudTimeout
            // 
            this.NudTimeout.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.NudTimeout.Location = new System.Drawing.Point(200, 236);
            this.NudTimeout.Maximum = new decimal(new int[] {
            600,
            0,
            0,
            0});
            this.NudTimeout.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.NudTimeout.Name = "NudTimeout";
            this.NudTimeout.Size = new System.Drawing.Size(90, 25);
            this.NudTimeout.TabIndex = 12;
            this.NudTimeout.Value = new decimal(new int[] {
            15,
            0,
            0,
            0});
            // 
            // LblTimeout
            // 
            this.LblTimeout.AutoSize = true;
            this.LblTimeout.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.LblTimeout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.LblTimeout.Location = new System.Drawing.Point(20, 239);
            this.LblTimeout.Name = "LblTimeout";
            this.LblTimeout.Size = new System.Drawing.Size(184, 17);
            this.LblTimeout.TabIndex = 11;
            this.LblTimeout.Text = "Tiempo de espera (segundos)";
            // 
            // ChkMostrarPassword
            // 
            this.ChkMostrarPassword.AutoSize = true;
            this.ChkMostrarPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ChkMostrarPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.ChkMostrarPassword.Location = new System.Drawing.Point(200, 205);
            this.ChkMostrarPassword.Name = "ChkMostrarPassword";
            this.ChkMostrarPassword.Size = new System.Drawing.Size(128, 19);
            this.ChkMostrarPassword.TabIndex = 10;
            this.ChkMostrarPassword.Text = "Mostrar contraseña";
            this.ChkMostrarPassword.UseVisualStyleBackColor = true;
            this.ChkMostrarPassword.CheckedChanged += new System.EventHandler(this.ChkMostrarPassword_CheckedChanged);
            // 
            // TxtPassword
            // 
            this.TxtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.TxtPassword.Location = new System.Drawing.Point(200, 175);
            this.TxtPassword.MaxLength = 128;
            this.TxtPassword.Name = "TxtPassword";
            this.TxtPassword.Size = new System.Drawing.Size(320, 25);
            this.TxtPassword.TabIndex = 9;
            this.TxtPassword.UseSystemPasswordChar = true;
            // 
            // LblPassword
            // 
            this.LblPassword.AutoSize = true;
            this.LblPassword.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.LblPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.LblPassword.Location = new System.Drawing.Point(20, 178);
            this.LblPassword.Name = "LblPassword";
            this.LblPassword.Size = new System.Drawing.Size(74, 17);
            this.LblPassword.TabIndex = 8;
            this.LblPassword.Text = "Contraseña";
            // 
            // TxtUsuario
            // 
            this.TxtUsuario.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtUsuario.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.TxtUsuario.Location = new System.Drawing.Point(200, 137);
            this.TxtUsuario.MaxLength = 128;
            this.TxtUsuario.Name = "TxtUsuario";
            this.TxtUsuario.Size = new System.Drawing.Size(320, 25);
            this.TxtUsuario.TabIndex = 7;
            // 
            // LblUsuario
            // 
            this.LblUsuario.AutoSize = true;
            this.LblUsuario.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.LblUsuario.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.LblUsuario.Location = new System.Drawing.Point(20, 140);
            this.LblUsuario.Name = "LblUsuario";
            this.LblUsuario.Size = new System.Drawing.Size(53, 17);
            this.LblUsuario.TabIndex = 6;
            this.LblUsuario.Text = "Usuario";
            // 
            // CmbAutenticacion
            // 
            this.CmbAutenticacion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbAutenticacion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.CmbAutenticacion.FormattingEnabled = true;
            this.CmbAutenticacion.Items.AddRange(new object[] {
            "Windows",
            "SQL Server"});
            this.CmbAutenticacion.Location = new System.Drawing.Point(200, 98);
            this.CmbAutenticacion.Name = "CmbAutenticacion";
            this.CmbAutenticacion.Size = new System.Drawing.Size(200, 25);
            this.CmbAutenticacion.TabIndex = 5;
            this.CmbAutenticacion.SelectedIndexChanged += new System.EventHandler(this.CmbAutenticacion_SelectedIndexChanged);
            // 
            // LblAutenticacion
            // 
            this.LblAutenticacion.AutoSize = true;
            this.LblAutenticacion.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.LblAutenticacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.LblAutenticacion.Location = new System.Drawing.Point(20, 101);
            this.LblAutenticacion.Name = "LblAutenticacion";
            this.LblAutenticacion.Size = new System.Drawing.Size(85, 17);
            this.LblAutenticacion.TabIndex = 4;
            this.LblAutenticacion.Text = "Autenticación";
            // 
            // TxtBaseDatos
            // 
            this.TxtBaseDatos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtBaseDatos.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.TxtBaseDatos.Location = new System.Drawing.Point(200, 60);
            this.TxtBaseDatos.MaxLength = 128;
            this.TxtBaseDatos.Name = "TxtBaseDatos";
            this.TxtBaseDatos.Size = new System.Drawing.Size(200, 25);
            this.TxtBaseDatos.TabIndex = 3;
            // 
            // LblBaseDatos
            // 
            this.LblBaseDatos.AutoSize = true;
            this.LblBaseDatos.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.LblBaseDatos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.LblBaseDatos.Location = new System.Drawing.Point(20, 63);
            this.LblBaseDatos.Name = "LblBaseDatos";
            this.LblBaseDatos.Size = new System.Drawing.Size(91, 17);
            this.LblBaseDatos.TabIndex = 2;
            this.LblBaseDatos.Text = "Base de datos";
            // 
            // TxtServidor
            // 
            this.TxtServidor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtServidor.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.TxtServidor.Location = new System.Drawing.Point(200, 22);
            this.TxtServidor.MaxLength = 128;
            this.TxtServidor.Name = "TxtServidor";
            this.TxtServidor.Size = new System.Drawing.Size(320, 25);
            this.TxtServidor.TabIndex = 1;
            // 
            // LblServidor
            // 
            this.LblServidor.AutoSize = true;
            this.LblServidor.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.LblServidor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.LblServidor.Location = new System.Drawing.Point(20, 25);
            this.LblServidor.Name = "LblServidor";
            this.LblServidor.Size = new System.Drawing.Size(120, 17);
            this.LblServidor.TabIndex = 0;
            this.LblServidor.Text = "Servidor / Instancia";
            // 
            // TabCorreo
            // 
            this.TabCorreo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.TabCorreo.Controls.Add(this.BtnEnviarPrueba);
            this.TabCorreo.Controls.Add(this.TxtCorreoPrueba);
            this.TabCorreo.Controls.Add(this.LblCorreoPrueba);
            this.TabCorreo.Controls.Add(this.TxtCuerpo);
            this.TabCorreo.Controls.Add(this.LblCuerpo);
            this.TabCorreo.Controls.Add(this.TxtAsunto);
            this.TabCorreo.Controls.Add(this.LblAsunto);
            this.TabCorreo.Controls.Add(this.ChkMostrarSmtp);
            this.TabCorreo.Controls.Add(this.TxtSmtpPassword);
            this.TabCorreo.Controls.Add(this.LblSmtpPassword);
            this.TabCorreo.Controls.Add(this.TxtNombreMostrar);
            this.TabCorreo.Controls.Add(this.LblNombreMostrar);
            this.TabCorreo.Controls.Add(this.TxtRemitente);
            this.TabCorreo.Controls.Add(this.LblRemitente);
            this.TabCorreo.Controls.Add(this.ChkSsl);
            this.TabCorreo.Controls.Add(this.NudPuerto);
            this.TabCorreo.Controls.Add(this.LblPuerto);
            this.TabCorreo.Controls.Add(this.TxtSmtpServidor);
            this.TabCorreo.Controls.Add(this.LblSmtpServidor);
            this.TabCorreo.Location = new System.Drawing.Point(4, 26);
            this.TabCorreo.Name = "TabCorreo";
            this.TabCorreo.Padding = new System.Windows.Forms.Padding(3);
            this.TabCorreo.Size = new System.Drawing.Size(552, 458);
            this.TabCorreo.TabIndex = 1;
            this.TabCorreo.Text = "Correo electrónico";
            // 
            // BtnEnviarPrueba
            // 
            this.BtnEnviarPrueba.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.BtnEnviarPrueba.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnEnviarPrueba.FlatAppearance.BorderSize = 0;
            this.BtnEnviarPrueba.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(110)))), ((int)(((byte)(74)))));
            this.BtnEnviarPrueba.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnEnviarPrueba.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.BtnEnviarPrueba.ForeColor = System.Drawing.Color.White;
            this.BtnEnviarPrueba.Location = new System.Drawing.Point(410, 388);
            this.BtnEnviarPrueba.Name = "BtnEnviarPrueba";
            this.BtnEnviarPrueba.Size = new System.Drawing.Size(130, 32);
            this.BtnEnviarPrueba.TabIndex = 18;
            this.BtnEnviarPrueba.Text = "Enviar prueba";
            this.BtnEnviarPrueba.UseVisualStyleBackColor = false;
            this.BtnEnviarPrueba.Click += new System.EventHandler(this.BtnEnviarPrueba_Click);
            // 
            // TxtCorreoPrueba
            // 
            this.TxtCorreoPrueba.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtCorreoPrueba.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.TxtCorreoPrueba.Location = new System.Drawing.Point(200, 390);
            this.TxtCorreoPrueba.MaxLength = 150;
            this.TxtCorreoPrueba.Name = "TxtCorreoPrueba";
            this.TxtCorreoPrueba.Size = new System.Drawing.Size(200, 25);
            this.TxtCorreoPrueba.TabIndex = 17;
            // 
            // LblCorreoPrueba
            // 
            this.LblCorreoPrueba.AutoSize = true;
            this.LblCorreoPrueba.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.LblCorreoPrueba.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.LblCorreoPrueba.Location = new System.Drawing.Point(20, 393);
            this.LblCorreoPrueba.Name = "LblCorreoPrueba";
            this.LblCorreoPrueba.Size = new System.Drawing.Size(169, 17);
            this.LblCorreoPrueba.TabIndex = 16;
            this.LblCorreoPrueba.Text = "Correo de prueba (destino)";
            // 
            // TxtCuerpo
            // 
            this.TxtCuerpo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtCuerpo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.TxtCuerpo.Location = new System.Drawing.Point(200, 271);
            this.TxtCuerpo.Multiline = true;
            this.TxtCuerpo.Name = "TxtCuerpo";
            this.TxtCuerpo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.TxtCuerpo.Size = new System.Drawing.Size(340, 100);
            this.TxtCuerpo.TabIndex = 15;
            // 
            // LblCuerpo
            // 
            this.LblCuerpo.AutoSize = true;
            this.LblCuerpo.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.LblCuerpo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.LblCuerpo.Location = new System.Drawing.Point(20, 274);
            this.LblCuerpo.Name = "LblCuerpo";
            this.LblCuerpo.Size = new System.Drawing.Size(157, 17);
            this.LblCuerpo.TabIndex = 14;
            this.LblCuerpo.Text = "Cuerpo base del mensaje";
            // 
            // TxtAsunto
            // 
            this.TxtAsunto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtAsunto.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.TxtAsunto.Location = new System.Drawing.Point(200, 233);
            this.TxtAsunto.MaxLength = 200;
            this.TxtAsunto.Name = "TxtAsunto";
            this.TxtAsunto.Size = new System.Drawing.Size(340, 25);
            this.TxtAsunto.TabIndex = 13;
            // 
            // LblAsunto
            // 
            this.LblAsunto.AutoSize = true;
            this.LblAsunto.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.LblAsunto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.LblAsunto.Location = new System.Drawing.Point(20, 236);
            this.LblAsunto.Name = "LblAsunto";
            this.LblAsunto.Size = new System.Drawing.Size(147, 17);
            this.LblAsunto.TabIndex = 12;
            this.LblAsunto.Text = "Asunto predeterminado";
            // 
            // ChkMostrarSmtp
            // 
            this.ChkMostrarSmtp.AutoSize = true;
            this.ChkMostrarSmtp.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ChkMostrarSmtp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.ChkMostrarSmtp.Location = new System.Drawing.Point(200, 202);
            this.ChkMostrarSmtp.Name = "ChkMostrarSmtp";
            this.ChkMostrarSmtp.Size = new System.Drawing.Size(128, 19);
            this.ChkMostrarSmtp.TabIndex = 11;
            this.ChkMostrarSmtp.Text = "Mostrar contraseña";
            this.ChkMostrarSmtp.UseVisualStyleBackColor = true;
            this.ChkMostrarSmtp.CheckedChanged += new System.EventHandler(this.ChkMostrarSmtp_CheckedChanged);
            // 
            // TxtSmtpPassword
            // 
            this.TxtSmtpPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtSmtpPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.TxtSmtpPassword.Location = new System.Drawing.Point(200, 172);
            this.TxtSmtpPassword.MaxLength = 200;
            this.TxtSmtpPassword.Name = "TxtSmtpPassword";
            this.TxtSmtpPassword.Size = new System.Drawing.Size(340, 25);
            this.TxtSmtpPassword.TabIndex = 10;
            this.TxtSmtpPassword.UseSystemPasswordChar = true;
            // 
            // LblSmtpPassword
            // 
            this.LblSmtpPassword.AutoSize = true;
            this.LblSmtpPassword.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.LblSmtpPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.LblSmtpPassword.Location = new System.Drawing.Point(20, 175);
            this.LblSmtpPassword.Name = "LblSmtpPassword";
            this.LblSmtpPassword.Size = new System.Drawing.Size(164, 17);
            this.LblSmtpPassword.TabIndex = 9;
            this.LblSmtpPassword.Text = "Contraseña / Clave de app";
            // 
            // TxtNombreMostrar
            // 
            this.TxtNombreMostrar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtNombreMostrar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.TxtNombreMostrar.Location = new System.Drawing.Point(200, 134);
            this.TxtNombreMostrar.MaxLength = 150;
            this.TxtNombreMostrar.Name = "TxtNombreMostrar";
            this.TxtNombreMostrar.Size = new System.Drawing.Size(340, 25);
            this.TxtNombreMostrar.TabIndex = 8;
            // 
            // LblNombreMostrar
            // 
            this.LblNombreMostrar.AutoSize = true;
            this.LblNombreMostrar.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.LblNombreMostrar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.LblNombreMostrar.Location = new System.Drawing.Point(20, 137);
            this.LblNombreMostrar.Name = "LblNombreMostrar";
            this.LblNombreMostrar.Size = new System.Drawing.Size(138, 17);
            this.LblNombreMostrar.TabIndex = 7;
            this.LblNombreMostrar.Text = "Nombre para mostrar";
            // 
            // TxtRemitente
            // 
            this.TxtRemitente.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtRemitente.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.TxtRemitente.Location = new System.Drawing.Point(200, 96);
            this.TxtRemitente.MaxLength = 150;
            this.TxtRemitente.Name = "TxtRemitente";
            this.TxtRemitente.Size = new System.Drawing.Size(340, 25);
            this.TxtRemitente.TabIndex = 6;
            // 
            // LblRemitente
            // 
            this.LblRemitente.AutoSize = true;
            this.LblRemitente.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.LblRemitente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.LblRemitente.Location = new System.Drawing.Point(20, 99);
            this.LblRemitente.Name = "LblRemitente";
            this.LblRemitente.Size = new System.Drawing.Size(108, 17);
            this.LblRemitente.TabIndex = 5;
            this.LblRemitente.Text = "Correo remitente";
            // 
            // ChkSsl
            // 
            this.ChkSsl.AutoSize = true;
            this.ChkSsl.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ChkSsl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.ChkSsl.Location = new System.Drawing.Point(320, 61);
            this.ChkSsl.Name = "ChkSsl";
            this.ChkSsl.Size = new System.Drawing.Size(103, 21);
            this.ChkSsl.TabIndex = 4;
            this.ChkSsl.Text = "Usar SSL/TLS";
            this.ChkSsl.UseVisualStyleBackColor = true;
            // 
            // NudPuerto
            // 
            this.NudPuerto.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.NudPuerto.Location = new System.Drawing.Point(200, 59);
            this.NudPuerto.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.NudPuerto.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.NudPuerto.Name = "NudPuerto";
            this.NudPuerto.Size = new System.Drawing.Size(90, 25);
            this.NudPuerto.TabIndex = 3;
            this.NudPuerto.Value = new decimal(new int[] {
            587,
            0,
            0,
            0});
            // 
            // LblPuerto
            // 
            this.LblPuerto.AutoSize = true;
            this.LblPuerto.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.LblPuerto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.LblPuerto.Location = new System.Drawing.Point(20, 61);
            this.LblPuerto.Name = "LblPuerto";
            this.LblPuerto.Size = new System.Drawing.Size(46, 17);
            this.LblPuerto.TabIndex = 2;
            this.LblPuerto.Text = "Puerto";
            // 
            // TxtSmtpServidor
            // 
            this.TxtSmtpServidor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtSmtpServidor.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.TxtSmtpServidor.Location = new System.Drawing.Point(200, 22);
            this.TxtSmtpServidor.MaxLength = 200;
            this.TxtSmtpServidor.Name = "TxtSmtpServidor";
            this.TxtSmtpServidor.Size = new System.Drawing.Size(340, 25);
            this.TxtSmtpServidor.TabIndex = 1;
            // 
            // LblSmtpServidor
            // 
            this.LblSmtpServidor.AutoSize = true;
            this.LblSmtpServidor.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.LblSmtpServidor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.LblSmtpServidor.Location = new System.Drawing.Point(20, 25);
            this.LblSmtpServidor.Name = "LblSmtpServidor";
            this.LblSmtpServidor.Size = new System.Drawing.Size(94, 17);
            this.LblSmtpServidor.TabIndex = 0;
            this.LblSmtpServidor.Text = "Servidor SMTP";
            // 
            // TabBitacoras
            // 
            this.TabBitacoras.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.TabBitacoras.Controls.Add(this.BtnExaminarExport);
            this.TabBitacoras.Controls.Add(this.TxtRutaExportRecibos);
            this.TabBitacoras.Controls.Add(this.LblRutaExport);
            this.TabBitacoras.Controls.Add(this.NudDiasRetencion);
            this.TabBitacoras.Controls.Add(this.LblDiasRetencion);
            this.TabBitacoras.Controls.Add(this.CmbNivelLog);
            this.TabBitacoras.Controls.Add(this.LblNivelLog);
            this.TabBitacoras.Controls.Add(this.BtnAbrirCarpetaLogs);
            this.TabBitacoras.Controls.Add(this.BtnExaminarLogs);
            this.TabBitacoras.Controls.Add(this.TxtCarpetaLogs);
            this.TabBitacoras.Controls.Add(this.LblCarpetaLogs);
            this.TabBitacoras.Location = new System.Drawing.Point(4, 26);
            this.TabBitacoras.Name = "TabBitacoras";
            this.TabBitacoras.Padding = new System.Windows.Forms.Padding(3);
            this.TabBitacoras.Size = new System.Drawing.Size(552, 458);
            this.TabBitacoras.TabIndex = 2;
            this.TabBitacoras.Text = "Bitácoras y rutas";
            // 
            // BtnExaminarExport
            // 
            this.BtnExaminarExport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.BtnExaminarExport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnExaminarExport.FlatAppearance.BorderSize = 0;
            this.BtnExaminarExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnExaminarExport.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.BtnExaminarExport.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.BtnExaminarExport.Location = new System.Drawing.Point(448, 168);
            this.BtnExaminarExport.Name = "BtnExaminarExport";
            this.BtnExaminarExport.Size = new System.Drawing.Size(44, 27);
            this.BtnExaminarExport.TabIndex = 10;
            this.BtnExaminarExport.Text = "...";
            this.BtnExaminarExport.UseVisualStyleBackColor = false;
            this.BtnExaminarExport.Click += new System.EventHandler(this.BtnExaminarExport_Click);
            // 
            // TxtRutaExportRecibos
            // 
            this.TxtRutaExportRecibos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtRutaExportRecibos.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.TxtRutaExportRecibos.Location = new System.Drawing.Point(200, 169);
            this.TxtRutaExportRecibos.MaxLength = 260;
            this.TxtRutaExportRecibos.Name = "TxtRutaExportRecibos";
            this.TxtRutaExportRecibos.Size = new System.Drawing.Size(240, 25);
            this.TxtRutaExportRecibos.TabIndex = 9;
            // 
            // LblRutaExport
            // 
            this.LblRutaExport.AutoSize = true;
            this.LblRutaExport.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.LblRutaExport.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.LblRutaExport.Location = new System.Drawing.Point(20, 172);
            this.LblRutaExport.Name = "LblRutaExport";
            this.LblRutaExport.Size = new System.Drawing.Size(173, 17);
            this.LblRutaExport.TabIndex = 8;
            this.LblRutaExport.Text = "Ruta exportación de recibos";
            // 
            // NudDiasRetencion
            // 
            this.NudDiasRetencion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.NudDiasRetencion.Location = new System.Drawing.Point(200, 131);
            this.NudDiasRetencion.Maximum = new decimal(new int[] {
            3650,
            0,
            0,
            0});
            this.NudDiasRetencion.Name = "NudDiasRetencion";
            this.NudDiasRetencion.Size = new System.Drawing.Size(90, 25);
            this.NudDiasRetencion.TabIndex = 7;
            this.NudDiasRetencion.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            // 
            // LblDiasRetencion
            // 
            this.LblDiasRetencion.AutoSize = true;
            this.LblDiasRetencion.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.LblDiasRetencion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.LblDiasRetencion.Location = new System.Drawing.Point(20, 134);
            this.LblDiasRetencion.Name = "LblDiasRetencion";
            this.LblDiasRetencion.Size = new System.Drawing.Size(158, 17);
            this.LblDiasRetencion.TabIndex = 6;
            this.LblDiasRetencion.Text = "Días de retención de logs";
            // 
            // CmbNivelLog
            // 
            this.CmbNivelLog.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbNivelLog.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.CmbNivelLog.FormattingEnabled = true;
            this.CmbNivelLog.Items.AddRange(new object[] {
            "Solo errores",
            "Advertencias y errores",
            "Informativo / Debug"});
            this.CmbNivelLog.Location = new System.Drawing.Point(200, 92);
            this.CmbNivelLog.Name = "CmbNivelLog";
            this.CmbNivelLog.Size = new System.Drawing.Size(240, 25);
            this.CmbNivelLog.TabIndex = 5;
            // 
            // LblNivelLog
            // 
            this.LblNivelLog.AutoSize = true;
            this.LblNivelLog.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.LblNivelLog.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.LblNivelLog.Location = new System.Drawing.Point(20, 95);
            this.LblNivelLog.Name = "LblNivelLog";
            this.LblNivelLog.Size = new System.Drawing.Size(106, 17);
            this.LblNivelLog.TabIndex = 4;
            this.LblNivelLog.Text = "Nivel de registro";
            // 
            // BtnAbrirCarpetaLogs
            // 
            this.BtnAbrirCarpetaLogs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.BtnAbrirCarpetaLogs.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnAbrirCarpetaLogs.FlatAppearance.BorderSize = 0;
            this.BtnAbrirCarpetaLogs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnAbrirCarpetaLogs.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.BtnAbrirCarpetaLogs.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.BtnAbrirCarpetaLogs.Location = new System.Drawing.Point(200, 52);
            this.BtnAbrirCarpetaLogs.Name = "BtnAbrirCarpetaLogs";
            this.BtnAbrirCarpetaLogs.Size = new System.Drawing.Size(160, 28);
            this.BtnAbrirCarpetaLogs.TabIndex = 3;
            this.BtnAbrirCarpetaLogs.Text = "Abrir carpeta";
            this.BtnAbrirCarpetaLogs.UseVisualStyleBackColor = false;
            this.BtnAbrirCarpetaLogs.Click += new System.EventHandler(this.BtnAbrirCarpetaLogs_Click);
            // 
            // BtnExaminarLogs
            // 
            this.BtnExaminarLogs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.BtnExaminarLogs.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnExaminarLogs.FlatAppearance.BorderSize = 0;
            this.BtnExaminarLogs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnExaminarLogs.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.BtnExaminarLogs.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.BtnExaminarLogs.Location = new System.Drawing.Point(448, 20);
            this.BtnExaminarLogs.Name = "BtnExaminarLogs";
            this.BtnExaminarLogs.Size = new System.Drawing.Size(44, 27);
            this.BtnExaminarLogs.TabIndex = 2;
            this.BtnExaminarLogs.Text = "...";
            this.BtnExaminarLogs.UseVisualStyleBackColor = false;
            this.BtnExaminarLogs.Click += new System.EventHandler(this.BtnExaminarLogs_Click);
            // 
            // TxtCarpetaLogs
            // 
            this.TxtCarpetaLogs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtCarpetaLogs.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.TxtCarpetaLogs.Location = new System.Drawing.Point(200, 21);
            this.TxtCarpetaLogs.MaxLength = 260;
            this.TxtCarpetaLogs.Name = "TxtCarpetaLogs";
            this.TxtCarpetaLogs.Size = new System.Drawing.Size(240, 25);
            this.TxtCarpetaLogs.TabIndex = 1;
            // 
            // LblCarpetaLogs
            // 
            this.LblCarpetaLogs.AutoSize = true;
            this.LblCarpetaLogs.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.LblCarpetaLogs.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.LblCarpetaLogs.Location = new System.Drawing.Point(20, 24);
            this.LblCarpetaLogs.Name = "LblCarpetaLogs";
            this.LblCarpetaLogs.Size = new System.Drawing.Size(131, 17);
            this.LblCarpetaLogs.TabIndex = 0;
            this.LblCarpetaLogs.Text = "Carpeta de bitácoras";
            // 
            // TabGeneral
            // 
            this.TabGeneral.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.TabGeneral.Controls.Add(this.BtnCrearRespaldo);
            this.TabGeneral.Controls.Add(this.BtnExaminarRespaldos);
            this.TabGeneral.Controls.Add(this.TxtRutaRespaldos);
            this.TabGeneral.Controls.Add(this.LblRutaRespaldos);
            this.TabGeneral.Controls.Add(this.ChkVerificarConexionInicio);
            this.TabGeneral.Controls.Add(this.NudMinutosInactividad);
            this.TabGeneral.Controls.Add(this.LblMinutosInactividad);
            this.TabGeneral.Location = new System.Drawing.Point(4, 26);
            this.TabGeneral.Name = "TabGeneral";
            this.TabGeneral.Padding = new System.Windows.Forms.Padding(3);
            this.TabGeneral.Size = new System.Drawing.Size(552, 458);
            this.TabGeneral.TabIndex = 3;
            this.TabGeneral.Text = "General";
            // 
            // BtnCrearRespaldo
            // 
            this.BtnCrearRespaldo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.BtnCrearRespaldo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnCrearRespaldo.FlatAppearance.BorderSize = 0;
            this.BtnCrearRespaldo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnCrearRespaldo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.BtnCrearRespaldo.ForeColor = System.Drawing.Color.White;
            this.BtnCrearRespaldo.Location = new System.Drawing.Point(200, 135);
            this.BtnCrearRespaldo.Name = "BtnCrearRespaldo";
            this.BtnCrearRespaldo.Size = new System.Drawing.Size(165, 32);
            this.BtnCrearRespaldo.TabIndex = 6;
            this.BtnCrearRespaldo.Text = "Crear respaldo .bak";
            this.BtnCrearRespaldo.UseVisualStyleBackColor = false;
            this.BtnCrearRespaldo.Click += new System.EventHandler(this.BtnCrearRespaldo_Click);
            // 
            // BtnExaminarRespaldos
            // 
            this.BtnExaminarRespaldos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.BtnExaminarRespaldos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnExaminarRespaldos.FlatAppearance.BorderSize = 0;
            this.BtnExaminarRespaldos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnExaminarRespaldos.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.BtnExaminarRespaldos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.BtnExaminarRespaldos.Location = new System.Drawing.Point(448, 95);
            this.BtnExaminarRespaldos.Name = "BtnExaminarRespaldos";
            this.BtnExaminarRespaldos.Size = new System.Drawing.Size(44, 27);
            this.BtnExaminarRespaldos.TabIndex = 5;
            this.BtnExaminarRespaldos.Text = "...";
            this.BtnExaminarRespaldos.UseVisualStyleBackColor = false;
            this.BtnExaminarRespaldos.Click += new System.EventHandler(this.BtnExaminarRespaldos_Click);
            // 
            // TxtRutaRespaldos
            // 
            this.TxtRutaRespaldos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtRutaRespaldos.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.TxtRutaRespaldos.Location = new System.Drawing.Point(200, 96);
            this.TxtRutaRespaldos.MaxLength = 260;
            this.TxtRutaRespaldos.Name = "TxtRutaRespaldos";
            this.TxtRutaRespaldos.Size = new System.Drawing.Size(240, 25);
            this.TxtRutaRespaldos.TabIndex = 4;
            // 
            // LblRutaRespaldos
            // 
            this.LblRutaRespaldos.AutoSize = true;
            this.LblRutaRespaldos.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.LblRutaRespaldos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.LblRutaRespaldos.Location = new System.Drawing.Point(20, 99);
            this.LblRutaRespaldos.Name = "LblRutaRespaldos";
            this.LblRutaRespaldos.Size = new System.Drawing.Size(146, 17);
            this.LblRutaRespaldos.TabIndex = 3;
            this.LblRutaRespaldos.Text = "Ruta de respaldos local";
            // 
            // ChkVerificarConexionInicio
            // 
            this.ChkVerificarConexionInicio.AutoSize = true;
            this.ChkVerificarConexionInicio.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ChkVerificarConexionInicio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.ChkVerificarConexionInicio.Location = new System.Drawing.Point(20, 59);
            this.ChkVerificarConexionInicio.Name = "ChkVerificarConexionInicio";
            this.ChkVerificarConexionInicio.Size = new System.Drawing.Size(258, 21);
            this.ChkVerificarConexionInicio.TabIndex = 2;
            this.ChkVerificarConexionInicio.Text = "Verificar la conexión al iniciar el sistema";
            this.ChkVerificarConexionInicio.UseVisualStyleBackColor = true;
            // 
            // NudMinutosInactividad
            // 
            this.NudMinutosInactividad.Enabled = false;
            this.NudMinutosInactividad.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.NudMinutosInactividad.Location = new System.Drawing.Point(280, 21);
            this.NudMinutosInactividad.Maximum = new decimal(new int[] {
            480,
            0,
            0,
            0});
            this.NudMinutosInactividad.Name = "NudMinutosInactividad";
            this.NudMinutosInactividad.Size = new System.Drawing.Size(90, 25);
            this.NudMinutosInactividad.TabIndex = 1;
            this.NudMinutosInactividad.Value = new decimal(new int[] {
            15,
            0,
            0,
            0});
            // 
            // LblMinutosInactividad
            // 
            this.LblMinutosInactividad.AutoSize = true;
            this.LblMinutosInactividad.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.LblMinutosInactividad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.LblMinutosInactividad.Location = new System.Drawing.Point(20, 24);
            this.LblMinutosInactividad.Name = "LblMinutosInactividad";
            this.LblMinutosInactividad.Size = new System.Drawing.Size(247, 17);
            this.LblMinutosInactividad.TabIndex = 0;
            this.LblMinutosInactividad.Text = "Bloqueo por inactividad (pendiente)";
            // 
            // BtnGuardaConexion
            // 
            this.BtnGuardaConexion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.BtnGuardaConexion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnGuardaConexion.FlatAppearance.BorderSize = 0;
            this.BtnGuardaConexion.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(110)))), ((int)(((byte)(74)))));
            this.BtnGuardaConexion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnGuardaConexion.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.BtnGuardaConexion.ForeColor = System.Drawing.Color.White;
            this.BtnGuardaConexion.Location = new System.Drawing.Point(366, 416);
            this.BtnGuardaConexion.Name = "BtnGuardaConexion";
            this.BtnGuardaConexion.Size = new System.Drawing.Size(180, 36);
            this.BtnGuardaConexion.TabIndex = 15;
            this.BtnGuardaConexion.Text = "Guardar conexión";
            this.BtnGuardaConexion.UseVisualStyleBackColor = false;
            // 
            // BtnCrearBD
            // 
            this.BtnCrearBD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.BtnCrearBD.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnCrearBD.FlatAppearance.BorderSize = 0;
            this.BtnCrearBD.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(110)))), ((int)(((byte)(74)))));
            this.BtnCrearBD.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnCrearBD.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.BtnCrearBD.ForeColor = System.Drawing.Color.White;
            this.BtnCrearBD.Location = new System.Drawing.Point(406, 60);
            this.BtnCrearBD.Name = "BtnCrearBD";
            this.BtnCrearBD.Size = new System.Drawing.Size(114, 25);
            this.BtnCrearBD.TabIndex = 16;
            this.BtnCrearBD.Text = "Crear DB";
            this.BtnCrearBD.UseVisualStyleBackColor = false;
            this.BtnCrearBD.Click += new System.EventHandler(this.BtnCrearBD_Click);
            // 
            // TxtScrptsBD
            // 
            this.TxtScrptsBD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtScrptsBD.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.TxtScrptsBD.Location = new System.Drawing.Point(3, 270);
            this.TxtScrptsBD.MaxLength = 128;
            this.TxtScrptsBD.Multiline = true;
            this.TxtScrptsBD.Name = "TxtScrptsBD";
            this.TxtScrptsBD.Size = new System.Drawing.Size(543, 140);
            this.TxtScrptsBD.TabIndex = 17;
            this.TxtScrptsBD.UseSystemPasswordChar = true;
            // 
            // FrmConfiguracion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.CancelButton = this.BtnCancelar;
            this.ClientSize = new System.Drawing.Size(584, 640);
            this.Controls.Add(this.TabConfiguracion);
            this.Controls.Add(this.PnlAcciones);
            this.Controls.Add(this.PnlEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmConfiguracion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "NomiMex - Configuración";
            this.Load += new System.EventHandler(this.FrmConfiguracion_Load);
            this.Shown += new System.EventHandler(this.FrmConfiguracion_Shown);
            this.PnlEncabezado.ResumeLayout(false);
            this.PnlEncabezado.PerformLayout();
            this.PnlAcciones.ResumeLayout(false);
            this.TabConfiguracion.ResumeLayout(false);
            this.TabConexion.ResumeLayout(false);
            this.TabConexion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NudTimeout)).EndInit();
            this.TabCorreo.ResumeLayout(false);
            this.TabCorreo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NudPuerto)).EndInit();
            this.TabBitacoras.ResumeLayout(false);
            this.TabBitacoras.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NudDiasRetencion)).EndInit();
            this.TabGeneral.ResumeLayout(false);
            this.TabGeneral.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NudMinutosInactividad)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel PnlEncabezado;
        private System.Windows.Forms.Label LblSubtitulo;
        private System.Windows.Forms.Label LblTitulo;
        private System.Windows.Forms.Panel PnlAcciones;
        private System.Windows.Forms.Button BtnCancelar;
        private System.Windows.Forms.Button BtnGuardar;
        private System.Windows.Forms.TabControl TabConfiguracion;
        private System.Windows.Forms.TabPage TabConexion;
        private System.Windows.Forms.Label LblServidor;
        private System.Windows.Forms.TextBox TxtServidor;
        private System.Windows.Forms.Label LblBaseDatos;
        private System.Windows.Forms.TextBox TxtBaseDatos;
        private System.Windows.Forms.Label LblAutenticacion;
        private System.Windows.Forms.ComboBox CmbAutenticacion;
        private System.Windows.Forms.Label LblUsuario;
        private System.Windows.Forms.TextBox TxtUsuario;
        private System.Windows.Forms.Label LblPassword;
        private System.Windows.Forms.TextBox TxtPassword;
        private System.Windows.Forms.CheckBox ChkMostrarPassword;
        private System.Windows.Forms.Label LblTimeout;
        private System.Windows.Forms.NumericUpDown NudTimeout;
        private System.Windows.Forms.Button BtnProbarConexion;
        private System.Windows.Forms.Label LblEstadoConexion;
        private System.Windows.Forms.TabPage TabCorreo;
        private System.Windows.Forms.Label LblSmtpServidor;
        private System.Windows.Forms.TextBox TxtSmtpServidor;
        private System.Windows.Forms.Label LblPuerto;
        private System.Windows.Forms.NumericUpDown NudPuerto;
        private System.Windows.Forms.CheckBox ChkSsl;
        private System.Windows.Forms.Label LblRemitente;
        private System.Windows.Forms.TextBox TxtRemitente;
        private System.Windows.Forms.Label LblNombreMostrar;
        private System.Windows.Forms.TextBox TxtNombreMostrar;
        private System.Windows.Forms.Label LblSmtpPassword;
        private System.Windows.Forms.TextBox TxtSmtpPassword;
        private System.Windows.Forms.CheckBox ChkMostrarSmtp;
        private System.Windows.Forms.Label LblAsunto;
        private System.Windows.Forms.TextBox TxtAsunto;
        private System.Windows.Forms.Label LblCuerpo;
        private System.Windows.Forms.TextBox TxtCuerpo;
        private System.Windows.Forms.Label LblCorreoPrueba;
        private System.Windows.Forms.TextBox TxtCorreoPrueba;
        private System.Windows.Forms.Button BtnEnviarPrueba;
        private System.Windows.Forms.TabPage TabBitacoras;
        private System.Windows.Forms.Label LblCarpetaLogs;
        private System.Windows.Forms.TextBox TxtCarpetaLogs;
        private System.Windows.Forms.Button BtnExaminarLogs;
        private System.Windows.Forms.Button BtnAbrirCarpetaLogs;
        private System.Windows.Forms.Label LblNivelLog;
        private System.Windows.Forms.ComboBox CmbNivelLog;
        private System.Windows.Forms.Label LblDiasRetencion;
        private System.Windows.Forms.NumericUpDown NudDiasRetencion;
        private System.Windows.Forms.Label LblRutaExport;
        private System.Windows.Forms.TextBox TxtRutaExportRecibos;
        private System.Windows.Forms.Button BtnExaminarExport;
        private System.Windows.Forms.TabPage TabGeneral;
        private System.Windows.Forms.Button BtnCrearRespaldo;
        private System.Windows.Forms.Label LblMinutosInactividad;
        private System.Windows.Forms.NumericUpDown NudMinutosInactividad;
        private System.Windows.Forms.CheckBox ChkVerificarConexionInicio;
        private System.Windows.Forms.Label LblRutaRespaldos;
        private System.Windows.Forms.TextBox TxtRutaRespaldos;
        private System.Windows.Forms.Button BtnExaminarRespaldos;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog;
        private System.Windows.Forms.Button BtnGuardaConexion;
        private System.Windows.Forms.TextBox TxtScrptsBD;
        private System.Windows.Forms.Button BtnCrearBD;
    }
}
