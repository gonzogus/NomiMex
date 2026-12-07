namespace NomiMex.Presentacion.Formularios
{
    partial class FrmCatUsuarios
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.PnlLista = new System.Windows.Forms.Panel();
            this.DgvUsuarios = new System.Windows.Forms.DataGridView();
            this.colUsuario = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRoles = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActivo = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colBloqueado = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colUltimoAcceso = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PnlBusqueda = new System.Windows.Forms.Panel();
            this.LblConteo = new System.Windows.Forms.Label();
            this.TxtBuscar = new System.Windows.Forms.TextBox();
            this.LblBuscar = new System.Windows.Forms.Label();
            this.PnlFormulario = new System.Windows.Forms.Panel();
            this.GrpDatos = new System.Windows.Forms.GroupBox();
            this.LblObligatorios = new System.Windows.Forms.Label();
            this.clbRoles = new System.Windows.Forms.CheckedListBox();
            this.LblRoles = new System.Windows.Forms.Label();
            this.ChkBloqueado = new System.Windows.Forms.CheckBox();
            this.ChkActivo = new System.Windows.Forms.CheckBox();
            this.ChkRequiereCambio = new System.Windows.Forms.CheckBox();
            this.LblNotaContrasena = new System.Windows.Forms.Label();
            this.TxtConfirmacion = new System.Windows.Forms.TextBox();
            this.LblConfirmacion = new System.Windows.Forms.Label();
            this.TxtContrasena = new System.Windows.Forms.TextBox();
            this.LblContrasena = new System.Windows.Forms.Label();
            this.TxtEmail = new System.Windows.Forms.TextBox();
            this.LblEmail = new System.Windows.Forms.Label();
            this.TxtNombreMostrar = new System.Windows.Forms.TextBox();
            this.LblNombreMostrar = new System.Windows.Forms.Label();
            this.TxtUsuario = new System.Windows.Forms.TextBox();
            this.LblUsuario = new System.Windows.Forms.Label();
            this.PnlBotones = new System.Windows.Forms.Panel();
            this.BtnLimpiar = new System.Windows.Forms.Button();
            this.BtnEliminar = new System.Windows.Forms.Button();
            this.BtnEditar = new System.Windows.Forms.Button();
            this.BtnGuardar = new System.Windows.Forms.Button();
            this.PnlEncabezado = new System.Windows.Forms.Panel();
            this.LblSubtitulo = new System.Windows.Forms.Label();
            this.LblTitulo = new System.Windows.Forms.Label();
            this.PnlLista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvUsuarios)).BeginInit();
            this.PnlBusqueda.SuspendLayout();
            this.PnlFormulario.SuspendLayout();
            this.GrpDatos.SuspendLayout();
            this.PnlBotones.SuspendLayout();
            this.PnlEncabezado.SuspendLayout();
            this.SuspendLayout();
            // 
            // PnlLista
            // 
            this.PnlLista.Controls.Add(this.DgvUsuarios);
            this.PnlLista.Controls.Add(this.PnlBusqueda);
            this.PnlLista.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PnlLista.Location = new System.Drawing.Point(400, 64);
            this.PnlLista.Name = "PnlLista";
            this.PnlLista.Padding = new System.Windows.Forms.Padding(15);
            this.PnlLista.Size = new System.Drawing.Size(650, 640);
            this.PnlLista.TabIndex = 0;
            // 
            // DgvUsuarios
            // 
            this.DgvUsuarios.AllowUserToAddRows = false;
            this.DgvUsuarios.AllowUserToDeleteRows = false;
            this.DgvUsuarios.AllowUserToResizeRows = false;
            this.DgvUsuarios.AutoGenerateColumns = false;
            this.DgvUsuarios.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DgvUsuarios.BackgroundColor = System.Drawing.Color.White;
            this.DgvUsuarios.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.DgvUsuarios.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DgvUsuarios.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.DgvUsuarios.ColumnHeadersHeight = 34;
            this.DgvUsuarios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.DgvUsuarios.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colUsuario, this.colNombre, this.colEmail, this.colRoles, this.colActivo, this.colBloqueado, this.colUltimoAcceso});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DgvUsuarios.DefaultCellStyle = dataGridViewCellStyle4;
            this.DgvUsuarios.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DgvUsuarios.EnableHeadersVisualStyles = false;
            this.DgvUsuarios.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.DgvUsuarios.Location = new System.Drawing.Point(15, 59);
            this.DgvUsuarios.MultiSelect = false;
            this.DgvUsuarios.Name = "DgvUsuarios";
            this.DgvUsuarios.ReadOnly = true;
            this.DgvUsuarios.RowHeadersVisible = false;
            this.DgvUsuarios.RowTemplate.Height = 28;
            this.DgvUsuarios.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DgvUsuarios.Size = new System.Drawing.Size(620, 566);
            this.DgvUsuarios.TabIndex = 1;
            this.DgvUsuarios.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvUsuarios_CellClick);
            this.DgvUsuarios.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.DgvUsuarios_CellFormatting);
            // 
            // columnas de usuarios
            // 
            this.colUsuario.DataPropertyName = "NombreUsuario";
            this.colUsuario.FillWeight = 80F;
            this.colUsuario.HeaderText = "Usuario";
            this.colUsuario.Name = "colUsuario";
            this.colNombre.DataPropertyName = "NombreMostrar";
            this.colNombre.FillWeight = 120F;
            this.colNombre.HeaderText = "Nombre";
            this.colNombre.Name = "colNombre";
            this.colEmail.DataPropertyName = "Email";
            this.colEmail.FillWeight = 120F;
            this.colEmail.HeaderText = "Correo";
            this.colEmail.Name = "colEmail";
            this.colRoles.DataPropertyName = "RolesTexto";
            this.colRoles.FillWeight = 90F;
            this.colRoles.HeaderText = "Roles";
            this.colRoles.Name = "colRoles";
            this.colActivo.DataPropertyName = "Activo";
            this.colActivo.FillWeight = 45F;
            this.colActivo.HeaderText = "Activo";
            this.colActivo.Name = "colActivo";
            this.colBloqueado.DataPropertyName = "Bloqueado";
            this.colBloqueado.FillWeight = 55F;
            this.colBloqueado.HeaderText = "Bloqueado";
            this.colBloqueado.Name = "colBloqueado";
            this.colUltimoAcceso.DataPropertyName = "UltimoAccesoUtc";
            this.colUltimoAcceso.FillWeight = 85F;
            this.colUltimoAcceso.HeaderText = "Último acceso";
            this.colUltimoAcceso.Name = "colUltimoAcceso";
            // 
            // PnlBusqueda
            // 
            this.PnlBusqueda.Controls.Add(this.LblConteo);
            this.PnlBusqueda.Controls.Add(this.TxtBuscar);
            this.PnlBusqueda.Controls.Add(this.LblBuscar);
            this.PnlBusqueda.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlBusqueda.Location = new System.Drawing.Point(15, 15);
            this.PnlBusqueda.Name = "PnlBusqueda";
            this.PnlBusqueda.Size = new System.Drawing.Size(620, 44);
            this.PnlBusqueda.TabIndex = 0;
            // 
            // LblConteo
            // 
            this.LblConteo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.LblConteo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.LblConteo.Location = new System.Drawing.Point(413, 12);
            this.LblConteo.Name = "LblConteo";
            this.LblConteo.Size = new System.Drawing.Size(200, 20);
            this.LblConteo.TabIndex = 2;
            this.LblConteo.Text = "0 registros";
            this.LblConteo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // TxtBuscar
            // 
            this.TxtBuscar.Location = new System.Drawing.Point(73, 9);
            this.TxtBuscar.Name = "TxtBuscar";
            this.TxtBuscar.Size = new System.Drawing.Size(320, 23);
            this.TxtBuscar.TabIndex = 1;
            this.TxtBuscar.TextChanged += new System.EventHandler(this.TxtBuscar_TextChanged);
            // 
            // LblBuscar
            // 
            this.LblBuscar.AutoSize = true;
            this.LblBuscar.Location = new System.Drawing.Point(8, 12);
            this.LblBuscar.Name = "LblBuscar";
            this.LblBuscar.Size = new System.Drawing.Size(45, 15);
            this.LblBuscar.TabIndex = 0;
            this.LblBuscar.Text = "Buscar:";
            // 
            // PnlFormulario
            // 
            this.PnlFormulario.BackColor = System.Drawing.Color.White;
            this.PnlFormulario.Controls.Add(this.GrpDatos);
            this.PnlFormulario.Controls.Add(this.PnlBotones);
            this.PnlFormulario.Dock = System.Windows.Forms.DockStyle.Left;
            this.PnlFormulario.Location = new System.Drawing.Point(0, 64);
            this.PnlFormulario.Name = "PnlFormulario";
            this.PnlFormulario.Padding = new System.Windows.Forms.Padding(15);
            this.PnlFormulario.Size = new System.Drawing.Size(400, 640);
            this.PnlFormulario.TabIndex = 1;
            // 
            // GrpDatos
            // 
            this.GrpDatos.Controls.Add(this.LblObligatorios);
            this.GrpDatos.Controls.Add(this.clbRoles);
            this.GrpDatos.Controls.Add(this.LblRoles);
            this.GrpDatos.Controls.Add(this.ChkBloqueado);
            this.GrpDatos.Controls.Add(this.ChkActivo);
            this.GrpDatos.Controls.Add(this.ChkRequiereCambio);
            this.GrpDatos.Controls.Add(this.LblNotaContrasena);
            this.GrpDatos.Controls.Add(this.TxtConfirmacion);
            this.GrpDatos.Controls.Add(this.LblConfirmacion);
            this.GrpDatos.Controls.Add(this.TxtContrasena);
            this.GrpDatos.Controls.Add(this.LblContrasena);
            this.GrpDatos.Controls.Add(this.TxtEmail);
            this.GrpDatos.Controls.Add(this.LblEmail);
            this.GrpDatos.Controls.Add(this.TxtNombreMostrar);
            this.GrpDatos.Controls.Add(this.LblNombreMostrar);
            this.GrpDatos.Controls.Add(this.TxtUsuario);
            this.GrpDatos.Controls.Add(this.LblUsuario);
            this.GrpDatos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.GrpDatos.Location = new System.Drawing.Point(15, 15);
            this.GrpDatos.Name = "GrpDatos";
            this.GrpDatos.Size = new System.Drawing.Size(370, 500);
            this.GrpDatos.TabIndex = 0;
            this.GrpDatos.TabStop = false;
            this.GrpDatos.Text = "Nuevo usuario";
            // 
            // LblObligatorios
            // 
            this.LblObligatorios.AutoSize = true;
            this.LblObligatorios.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.LblObligatorios.Location = new System.Drawing.Point(15, 475);
            this.LblObligatorios.Name = "LblObligatorios";
            this.LblObligatorios.Size = new System.Drawing.Size(125, 15);
            this.LblObligatorios.TabIndex = 16;
            this.LblObligatorios.Text = "* Campos obligatorios";
            // 
            // clbRoles
            // 
            this.clbRoles.CheckOnClick = true;
            this.clbRoles.FormattingEnabled = true;
            this.clbRoles.Location = new System.Drawing.Point(15, 358);
            this.clbRoles.Name = "clbRoles";
            this.clbRoles.Size = new System.Drawing.Size(340, 94);
            this.clbRoles.TabIndex = 15;
            // 
            // LblRoles
            // 
            this.LblRoles.AutoSize = true;
            this.LblRoles.Location = new System.Drawing.Point(15, 338);
            this.LblRoles.Name = "LblRoles";
            this.LblRoles.Size = new System.Drawing.Size(43, 15);
            this.LblRoles.TabIndex = 14;
            this.LblRoles.Text = "Roles *";
            // 
            // ChkBloqueado
            // 
            this.ChkBloqueado.AutoSize = true;
            this.ChkBloqueado.Location = new System.Drawing.Point(185, 308);
            this.ChkBloqueado.Name = "ChkBloqueado";
            this.ChkBloqueado.Size = new System.Drawing.Size(83, 19);
            this.ChkBloqueado.TabIndex = 13;
            this.ChkBloqueado.Text = "Bloqueado";
            this.ChkBloqueado.UseVisualStyleBackColor = true;
            // 
            // ChkActivo
            // 
            this.ChkActivo.AutoSize = true;
            this.ChkActivo.Checked = true;
            this.ChkActivo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ChkActivo.Location = new System.Drawing.Point(15, 308);
            this.ChkActivo.Name = "ChkActivo";
            this.ChkActivo.Size = new System.Drawing.Size(60, 19);
            this.ChkActivo.TabIndex = 12;
            this.ChkActivo.Text = "Activo";
            this.ChkActivo.UseVisualStyleBackColor = true;
            // 
            // ChkRequiereCambio
            // 
            this.ChkRequiereCambio.AutoSize = true;
            this.ChkRequiereCambio.Location = new System.Drawing.Point(15, 281);
            this.ChkRequiereCambio.Name = "ChkRequiereCambio";
            this.ChkRequiereCambio.Size = new System.Drawing.Size(192, 19);
            this.ChkRequiereCambio.TabIndex = 11;
            this.ChkRequiereCambio.Text = "Requiere cambio de contraseña";
            this.ChkRequiereCambio.UseVisualStyleBackColor = true;
            // 
            // LblNotaContrasena
            // 
            this.LblNotaContrasena.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.LblNotaContrasena.Location = new System.Drawing.Point(15, 242);
            this.LblNotaContrasena.Name = "LblNotaContrasena";
            this.LblNotaContrasena.Size = new System.Drawing.Size(340, 32);
            this.LblNotaContrasena.TabIndex = 10;
            this.LblNotaContrasena.Text = "Mínimo 10 caracteres con letras y números. Al editar, déjela vacía para conservar" +
    " la actual.";
            // 
            // TxtConfirmacion
            // 
            this.TxtConfirmacion.Location = new System.Drawing.Point(195, 213);
            this.TxtConfirmacion.MaxLength = 256;
            this.TxtConfirmacion.Name = "TxtConfirmacion";
            this.TxtConfirmacion.Size = new System.Drawing.Size(160, 23);
            this.TxtConfirmacion.TabIndex = 9;
            this.TxtConfirmacion.UseSystemPasswordChar = true;
            // 
            // LblConfirmacion
            // 
            this.LblConfirmacion.AutoSize = true;
            this.LblConfirmacion.Location = new System.Drawing.Point(195, 193);
            this.LblConfirmacion.Name = "LblConfirmacion";
            this.LblConfirmacion.Size = new System.Drawing.Size(80, 15);
            this.LblConfirmacion.TabIndex = 8;
            this.LblConfirmacion.Text = "Confirmación";
            // 
            // TxtContrasena
            // 
            this.TxtContrasena.Location = new System.Drawing.Point(15, 213);
            this.TxtContrasena.MaxLength = 256;
            this.TxtContrasena.Name = "TxtContrasena";
            this.TxtContrasena.Size = new System.Drawing.Size(160, 23);
            this.TxtContrasena.TabIndex = 7;
            this.TxtContrasena.UseSystemPasswordChar = true;
            // 
            // LblContrasena
            // 
            this.LblContrasena.AutoSize = true;
            this.LblContrasena.Location = new System.Drawing.Point(15, 193);
            this.LblContrasena.Name = "LblContrasena";
            this.LblContrasena.Size = new System.Drawing.Size(67, 15);
            this.LblContrasena.TabIndex = 6;
            this.LblContrasena.Text = "Contraseña";
            // 
            // TxtEmail
            // 
            this.TxtEmail.Location = new System.Drawing.Point(15, 158);
            this.TxtEmail.MaxLength = 150;
            this.TxtEmail.Name = "TxtEmail";
            this.TxtEmail.Size = new System.Drawing.Size(340, 23);
            this.TxtEmail.TabIndex = 5;
            // 
            // LblEmail
            // 
            this.LblEmail.AutoSize = true;
            this.LblEmail.Location = new System.Drawing.Point(15, 138);
            this.LblEmail.Name = "LblEmail";
            this.LblEmail.Size = new System.Drawing.Size(113, 15);
            this.LblEmail.TabIndex = 4;
            this.LblEmail.Text = "Correo electrónico *";
            // 
            // TxtNombreMostrar
            // 
            this.TxtNombreMostrar.Location = new System.Drawing.Point(15, 103);
            this.TxtNombreMostrar.MaxLength = 150;
            this.TxtNombreMostrar.Name = "TxtNombreMostrar";
            this.TxtNombreMostrar.Size = new System.Drawing.Size(340, 23);
            this.TxtNombreMostrar.TabIndex = 3;
            // 
            // LblNombreMostrar
            // 
            this.LblNombreMostrar.AutoSize = true;
            this.LblNombreMostrar.Location = new System.Drawing.Point(15, 83);
            this.LblNombreMostrar.Name = "LblNombreMostrar";
            this.LblNombreMostrar.Size = new System.Drawing.Size(113, 15);
            this.LblNombreMostrar.TabIndex = 2;
            this.LblNombreMostrar.Text = "Nombre completo *";
            // 
            // TxtUsuario
            // 
            this.TxtUsuario.Location = new System.Drawing.Point(15, 48);
            this.TxtUsuario.MaxLength = 50;
            this.TxtUsuario.Name = "TxtUsuario";
            this.TxtUsuario.Size = new System.Drawing.Size(340, 23);
            this.TxtUsuario.TabIndex = 1;
            // 
            // LblUsuario
            // 
            this.LblUsuario.AutoSize = true;
            this.LblUsuario.Location = new System.Drawing.Point(15, 28);
            this.LblUsuario.Name = "LblUsuario";
            this.LblUsuario.Size = new System.Drawing.Size(55, 15);
            this.LblUsuario.TabIndex = 0;
            this.LblUsuario.Text = "Usuario *";
            // 
            // PnlBotones
            // 
            this.PnlBotones.Controls.Add(this.BtnLimpiar);
            this.PnlBotones.Controls.Add(this.BtnEliminar);
            this.PnlBotones.Controls.Add(this.BtnEditar);
            this.PnlBotones.Controls.Add(this.BtnGuardar);
            this.PnlBotones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.PnlBotones.Location = new System.Drawing.Point(15, 515);
            this.PnlBotones.Name = "PnlBotones";
            this.PnlBotones.Size = new System.Drawing.Size(370, 110);
            this.PnlBotones.TabIndex = 1;
            // 
            // BtnLimpiar
            // 
            this.BtnLimpiar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.BtnLimpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnLimpiar.FlatAppearance.BorderSize = 0;
            this.BtnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnLimpiar.ForeColor = System.Drawing.Color.White;
            this.BtnLimpiar.Location = new System.Drawing.Point(190, 58);
            this.BtnLimpiar.Name = "BtnLimpiar";
            this.BtnLimpiar.Size = new System.Drawing.Size(170, 40);
            this.BtnLimpiar.TabIndex = 3;
            this.BtnLimpiar.Text = "Limpiar";
            this.BtnLimpiar.UseVisualStyleBackColor = false;
            this.BtnLimpiar.Click += new System.EventHandler(this.BtnLimpiar_Click);
            // 
            // BtnEliminar
            // 
            this.BtnEliminar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.BtnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnEliminar.FlatAppearance.BorderSize = 0;
            this.BtnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnEliminar.ForeColor = System.Drawing.Color.White;
            this.BtnEliminar.Location = new System.Drawing.Point(0, 58);
            this.BtnEliminar.Name = "BtnEliminar";
            this.BtnEliminar.Size = new System.Drawing.Size(170, 40);
            this.BtnEliminar.TabIndex = 2;
            this.BtnEliminar.Text = "Eliminar";
            this.BtnEliminar.UseVisualStyleBackColor = false;
            this.BtnEliminar.Click += new System.EventHandler(this.BtnEliminar_Click);
            // 
            // BtnEditar
            // 
            this.BtnEditar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.BtnEditar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnEditar.FlatAppearance.BorderSize = 0;
            this.BtnEditar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnEditar.ForeColor = System.Drawing.Color.White;
            this.BtnEditar.Location = new System.Drawing.Point(190, 10);
            this.BtnEditar.Name = "BtnEditar";
            this.BtnEditar.Size = new System.Drawing.Size(170, 40);
            this.BtnEditar.TabIndex = 1;
            this.BtnEditar.Text = "Editar";
            this.BtnEditar.UseVisualStyleBackColor = false;
            this.BtnEditar.Click += new System.EventHandler(this.BtnEditar_Click);
            // 
            // BtnGuardar
            // 
            this.BtnGuardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.BtnGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnGuardar.FlatAppearance.BorderSize = 0;
            this.BtnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnGuardar.ForeColor = System.Drawing.Color.White;
            this.BtnGuardar.Location = new System.Drawing.Point(0, 10);
            this.BtnGuardar.Name = "BtnGuardar";
            this.BtnGuardar.Size = new System.Drawing.Size(170, 40);
            this.BtnGuardar.TabIndex = 0;
            this.BtnGuardar.Text = "Guardar";
            this.BtnGuardar.UseVisualStyleBackColor = false;
            this.BtnGuardar.Click += new System.EventHandler(this.BtnGuardar_Click);
            // 
            // PnlEncabezado
            // 
            this.PnlEncabezado.BackColor = System.Drawing.Color.White;
            this.PnlEncabezado.Controls.Add(this.LblSubtitulo);
            this.PnlEncabezado.Controls.Add(this.LblTitulo);
            this.PnlEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlEncabezado.Location = new System.Drawing.Point(0, 0);
            this.PnlEncabezado.Name = "PnlEncabezado";
            this.PnlEncabezado.Size = new System.Drawing.Size(1050, 64);
            this.PnlEncabezado.TabIndex = 2;
            // 
            // LblSubtitulo
            // 
            this.LblSubtitulo.AutoSize = true;
            this.LblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.LblSubtitulo.Location = new System.Drawing.Point(21, 38);
            this.LblSubtitulo.Name = "LblSubtitulo";
            this.LblSubtitulo.Size = new System.Drawing.Size(377, 15);
            this.LblSubtitulo.TabIndex = 1;
            this.LblSubtitulo.Text = "Cuentas de acceso al sistema y roles asignados (solo administradores).";
            // 
            // LblTitulo
            // 
            this.LblTitulo.AutoSize = true;
            this.LblTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.LblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.LblTitulo.Location = new System.Drawing.Point(20, 8);
            this.LblTitulo.Name = "LblTitulo";
            this.LblTitulo.Size = new System.Drawing.Size(146, 25);
            this.LblTitulo.TabIndex = 0;
            this.LblTitulo.Text = "Usuarios y roles";
            // 
            // FrmCatUsuarios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1050, 704);
            this.Controls.Add(this.PnlLista);
            this.Controls.Add(this.PnlFormulario);
            this.Controls.Add(this.PnlEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmCatUsuarios";
            this.Text = "Usuarios y roles";
            this.Load += new System.EventHandler(this.FrmCatUsuarios_Load);
            this.PnlLista.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DgvUsuarios)).EndInit();
            this.PnlBusqueda.ResumeLayout(false);
            this.PnlBusqueda.PerformLayout();
            this.PnlFormulario.ResumeLayout(false);
            this.GrpDatos.ResumeLayout(false);
            this.GrpDatos.PerformLayout();
            this.PnlBotones.ResumeLayout(false);
            this.PnlEncabezado.ResumeLayout(false);
            this.PnlEncabezado.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel PnlLista;
        private System.Windows.Forms.DataGridView DgvUsuarios;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUsuario;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRoles;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colActivo;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colBloqueado;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUltimoAcceso;
        private System.Windows.Forms.Panel PnlBusqueda;
        private System.Windows.Forms.Label LblConteo;
        private System.Windows.Forms.TextBox TxtBuscar;
        private System.Windows.Forms.Label LblBuscar;
        private System.Windows.Forms.Panel PnlFormulario;
        private System.Windows.Forms.GroupBox GrpDatos;
        private System.Windows.Forms.Label LblObligatorios;
        private System.Windows.Forms.CheckedListBox clbRoles;
        private System.Windows.Forms.Label LblRoles;
        private System.Windows.Forms.CheckBox ChkBloqueado;
        private System.Windows.Forms.CheckBox ChkActivo;
        private System.Windows.Forms.CheckBox ChkRequiereCambio;
        private System.Windows.Forms.Label LblNotaContrasena;
        private System.Windows.Forms.TextBox TxtConfirmacion;
        private System.Windows.Forms.Label LblConfirmacion;
        private System.Windows.Forms.TextBox TxtContrasena;
        private System.Windows.Forms.Label LblContrasena;
        private System.Windows.Forms.TextBox TxtEmail;
        private System.Windows.Forms.Label LblEmail;
        private System.Windows.Forms.TextBox TxtNombreMostrar;
        private System.Windows.Forms.Label LblNombreMostrar;
        private System.Windows.Forms.TextBox TxtUsuario;
        private System.Windows.Forms.Label LblUsuario;
        private System.Windows.Forms.Panel PnlBotones;
        private System.Windows.Forms.Button BtnLimpiar;
        private System.Windows.Forms.Button BtnEliminar;
        private System.Windows.Forms.Button BtnEditar;
        private System.Windows.Forms.Button BtnGuardar;
        private System.Windows.Forms.Panel PnlEncabezado;
        private System.Windows.Forms.Label LblSubtitulo;
        private System.Windows.Forms.Label LblTitulo;
    }
}
