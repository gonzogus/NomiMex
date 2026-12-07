namespace NomiMex.Presentacion.Formularios
{
    partial class FrmCatEmpresa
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

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle estiloPrimaDominical = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.chkSoloActivas = new System.Windows.Forms.CheckBox();
            this.btnPolitica = new System.Windows.Forms.Button();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.dgvEmpresas = new System.Windows.Forms.DataGridView();
            this.colEmpresaRfc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmpresaRazonSocial = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabDatos = new System.Windows.Forms.TabControl();
            this.tabGenerales = new System.Windows.Forms.TabPage();
            this.lblRazonSocial = new System.Windows.Forms.Label();
            this.txtRazonSocial = new System.Windows.Forms.TextBox();
            this.lblNombreComercial = new System.Windows.Forms.Label();
            this.txtNombreComercial = new System.Windows.Forms.TextBox();
            this.lblRfc = new System.Windows.Forms.Label();
            this.txtRfc = new System.Windows.Forms.TextBox();
            this.lblCurp = new System.Windows.Forms.Label();
            this.txtCurp = new System.Windows.Forms.TextBox();
            this.lblRegimenFiscal = new System.Windows.Forms.Label();
            this.cmbRegimenFiscal = new System.Windows.Forms.ComboBox();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.chkActiva = new System.Windows.Forms.CheckBox();
            this.lblLogo = new System.Windows.Forms.Label();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.btnCargarLogo = new System.Windows.Forms.Button();
            this.btnQuitarLogo = new System.Windows.Forms.Button();
            this.tabPatronales = new System.Windows.Forms.TabPage();
            this.lblRegistroPatronal = new System.Windows.Forms.Label();
            this.txtRegistroPatronal = new System.Windows.Forms.TextBox();
            this.lblRiesgoPuesto = new System.Windows.Forms.Label();
            this.cmbRiesgoPuesto = new System.Windows.Forms.ComboBox();
            this.lblPrimaRiesgo = new System.Windows.Forms.Label();
            this.nudPrimaRiesgo = new System.Windows.Forms.NumericUpDown();
            this.lblCodigoPostal = new System.Windows.Forms.Label();
            this.txtCodigoPostal = new System.Windows.Forms.TextBox();
            this.lblLugarExpedicion = new System.Windows.Forms.Label();
            this.txtLugarExpedicion = new System.Windows.Forms.TextBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.cmbEstado = new System.Windows.Forms.ComboBox();
            this.lblMunicipio = new System.Windows.Forms.Label();
            this.txtMunicipio = new System.Windows.Forms.TextBox();
            this.lblColonia = new System.Windows.Forms.Label();
            this.txtColonia = new System.Windows.Forms.TextBox();
            this.lblCalle = new System.Windows.Forms.Label();
            this.txtCalle = new System.Windows.Forms.TextBox();
            this.lblNumExt = new System.Windows.Forms.Label();
            this.txtNumExt = new System.Windows.Forms.TextBox();
            this.lblNumInt = new System.Windows.Forms.Label();
            this.txtNumInt = new System.Windows.Forms.TextBox();
            this.tabNomina = new System.Windows.Forms.TabPage();
            this.dgvPeriodicidades = new System.Windows.Forms.DataGridView();
            this.colPeriodicidadSat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPeriodicidadDescripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSeptimoDia = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colDiaInicio = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colDiaFin = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colDiaPago = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colDiaDescanso = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colTrabajaDomingo = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colPrimaDominical = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlPeriodicidad = new System.Windows.Forms.Panel();
            this.lblPeriodicidad = new System.Windows.Forms.Label();
            this.cmbPeriodicidadAgregar = new System.Windows.Forms.ComboBox();
            this.btnAgregarPeriodicidad = new System.Windows.Forms.Button();
            this.btnQuitarPeriodicidad = new System.Windows.Forms.Button();
            this.tabCsd = new System.Windows.Forms.TabPage();
            this.lblCsdEstado = new System.Windows.Forms.Label();
            this.lblCer = new System.Windows.Forms.Label();
            this.txtRutaCer = new System.Windows.Forms.TextBox();
            this.btnBuscarCer = new System.Windows.Forms.Button();
            this.lblKey = new System.Windows.Forms.Label();
            this.txtRutaKey = new System.Windows.Forms.TextBox();
            this.btnBuscarKey = new System.Windows.Forms.Button();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPasswordKey = new System.Windows.Forms.TextBox();
            this.pnlHeader.SuspendLayout();
            this.pnlToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmpresas)).BeginInit();
            this.tabDatos.SuspendLayout();
            this.tabGenerales.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.tabPatronales.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrimaRiesgo)).BeginInit();
            this.tabNomina.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPeriodicidades)).BeginInit();
            this.pnlPeriodicidad.SuspendLayout();
            this.tabCsd.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.pnlHeader.Controls.Add(this.lblTitulo);
            this.pnlHeader.Controls.Add(this.lblSubtitulo);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1080, 58);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(16, 8);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Catálogo de Empresas Emisoras";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(18, 34);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Configuración fiscal SAT (CFDI 4.0 / Nómina 1.2), registro patronal IMSS, periodicidades y CSD";
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.pnlToolbar.Controls.Add(this.btnNuevo);
            this.pnlToolbar.Controls.Add(this.btnEditar);
            this.pnlToolbar.Controls.Add(this.btnGuardar);
            this.pnlToolbar.Controls.Add(this.btnCancelar);
            this.pnlToolbar.Controls.Add(this.btnEliminar);
            this.pnlToolbar.Controls.Add(this.txtBuscar);
            this.pnlToolbar.Controls.Add(this.chkSoloActivas);
            this.pnlToolbar.Controls.Add(this.btnPolitica);
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Location = new System.Drawing.Point(0, 58);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Padding = new System.Windows.Forms.Padding(12, 7, 12, 7);
            this.pnlToolbar.Size = new System.Drawing.Size(1080, 46);
            this.pnlToolbar.TabIndex = 1;
            // 
            // btnNuevo
            // 
            this.btnNuevo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnNuevo.FlatAppearance.BorderSize = 0;
            this.btnNuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNuevo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnNuevo.ForeColor = System.Drawing.Color.White;
            this.btnNuevo.Location = new System.Drawing.Point(12, 8);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(86, 30);
            this.btnNuevo.TabIndex = 0;
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.UseVisualStyleBackColor = false;
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // btnEditar
            // 
            this.btnEditar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnEditar.FlatAppearance.BorderSize = 0;
            this.btnEditar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEditar.ForeColor = System.Drawing.Color.White;
            this.btnEditar.Location = new System.Drawing.Point(104, 8);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(86, 30);
            this.btnEditar.TabIndex = 1;
            this.btnEditar.Text = "Editar";
            this.btnEditar.UseVisualStyleBackColor = false;
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.btnGuardar.FlatAppearance.BorderSize = 0;
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Location = new System.Drawing.Point(196, 8);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(86, 30);
            this.btnGuardar.TabIndex = 2;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnCancelar.FlatAppearance.BorderSize = 0;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCancelar.ForeColor = System.Drawing.Color.White;
            this.btnCancelar.Location = new System.Drawing.Point(288, 8);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(86, 30);
            this.btnCancelar.TabIndex = 3;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnEliminar.FlatAppearance.BorderSize = 0;
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEliminar.ForeColor = System.Drawing.Color.White;
            this.btnEliminar.Location = new System.Drawing.Point(380, 8);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(86, 30);
            this.btnEliminar.TabIndex = 4;
            this.btnEliminar.Text = "Baja";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // txtBuscar
            // 
            this.txtBuscar.Location = new System.Drawing.Point(490, 10);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(260, 25);
            this.txtBuscar.TabIndex = 5;
            this.txtBuscar.TextChanged += new System.EventHandler(this.txtBuscar_TextChanged);
            // 
            // chkSoloActivas
            // 
            this.chkSoloActivas.AutoSize = true;
            this.chkSoloActivas.Checked = true;
            this.chkSoloActivas.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkSoloActivas.Location = new System.Drawing.Point(765, 13);
            this.chkSoloActivas.Name = "chkSoloActivas";
            this.chkSoloActivas.TabIndex = 6;
            this.chkSoloActivas.Text = "Solo activas";
            this.chkSoloActivas.CheckedChanged += new System.EventHandler(this.chkSoloActivas_CheckedChanged);
            // 
            // btnPolitica
            // 
            this.btnPolitica.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(118)))), ((int)(((byte)(110)))));
            this.btnPolitica.FlatAppearance.BorderSize = 0;
            this.btnPolitica.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPolitica.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPolitica.ForeColor = System.Drawing.Color.White;
            this.btnPolitica.Location = new System.Drawing.Point(870, 8);
            this.btnPolitica.Name = "btnPolitica";
            this.btnPolitica.Size = new System.Drawing.Size(130, 30);
            this.btnPolitica.TabIndex = 7;
            this.btnPolitica.Text = "Prestaciones...";
            this.btnPolitica.UseVisualStyleBackColor = false;
            this.btnPolitica.Click += new System.EventHandler(this.btnPolitica_Click);
            // 
            // splitMain
            // 
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitMain.Location = new System.Drawing.Point(0, 104);
            this.splitMain.Name = "splitMain";
            // 
            // splitMain.Panel1
            // 
            this.splitMain.Panel1.Controls.Add(this.dgvEmpresas);
            this.splitMain.Panel1.Padding = new System.Windows.Forms.Padding(10);
            // 
            // splitMain.Panel2
            // 
            this.splitMain.Panel2.Controls.Add(this.tabDatos);
            this.splitMain.Panel2.Padding = new System.Windows.Forms.Padding(10);
            this.splitMain.Size = new System.Drawing.Size(1080, 456);
            this.splitMain.SplitterDistance = 380;
            this.splitMain.TabIndex = 2;
            // 
            // dgvEmpresas
            // 
            this.dgvEmpresas.AllowUserToAddRows = false;
            this.dgvEmpresas.AllowUserToDeleteRows = false;
            this.dgvEmpresas.AutoGenerateColumns = false;
            this.dgvEmpresas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEmpresas.BackgroundColor = System.Drawing.Color.White;
            this.dgvEmpresas.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colEmpresaRfc,
            this.colEmpresaRazonSocial});
            this.dgvEmpresas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvEmpresas.MultiSelect = false;
            this.dgvEmpresas.Name = "dgvEmpresas";
            this.dgvEmpresas.ReadOnly = true;
            this.dgvEmpresas.RowHeadersVisible = false;
            this.dgvEmpresas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEmpresas.TabIndex = 0;
            this.dgvEmpresas.SelectionChanged += new System.EventHandler(this.dgvEmpresas_SelectionChanged);
            // 
            // colEmpresaRfc
            // 
            this.colEmpresaRfc.DataPropertyName = "RFC";
            this.colEmpresaRfc.FillWeight = 35F;
            this.colEmpresaRfc.HeaderText = "RFC";
            this.colEmpresaRfc.Name = "colEmpresaRfc";
            // 
            // colEmpresaRazonSocial
            // 
            this.colEmpresaRazonSocial.DataPropertyName = "RazonSocial";
            this.colEmpresaRazonSocial.FillWeight = 65F;
            this.colEmpresaRazonSocial.HeaderText = "Razón Social";
            this.colEmpresaRazonSocial.Name = "colEmpresaRazonSocial";
            // 
            // tabDatos
            // 
            this.tabDatos.Controls.Add(this.tabGenerales);
            this.tabDatos.Controls.Add(this.tabPatronales);
            this.tabDatos.Controls.Add(this.tabNomina);
            this.tabDatos.Controls.Add(this.tabCsd);
            this.tabDatos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabDatos.Name = "tabDatos";
            this.tabDatos.SelectedIndex = 0;
            this.tabDatos.TabIndex = 0;
            // 
            // tabGenerales
            // 
            this.tabGenerales.AutoScroll = true;
            this.tabGenerales.BackColor = System.Drawing.Color.White;
            this.tabGenerales.Controls.Add(this.lblRazonSocial);
            this.tabGenerales.Controls.Add(this.txtRazonSocial);
            this.tabGenerales.Controls.Add(this.lblNombreComercial);
            this.tabGenerales.Controls.Add(this.txtNombreComercial);
            this.tabGenerales.Controls.Add(this.lblRfc);
            this.tabGenerales.Controls.Add(this.txtRfc);
            this.tabGenerales.Controls.Add(this.lblCurp);
            this.tabGenerales.Controls.Add(this.txtCurp);
            this.tabGenerales.Controls.Add(this.lblRegimenFiscal);
            this.tabGenerales.Controls.Add(this.cmbRegimenFiscal);
            this.tabGenerales.Controls.Add(this.lblTelefono);
            this.tabGenerales.Controls.Add(this.txtTelefono);
            this.tabGenerales.Controls.Add(this.lblEmail);
            this.tabGenerales.Controls.Add(this.txtEmail);
            this.tabGenerales.Controls.Add(this.chkActiva);
            this.tabGenerales.Controls.Add(this.lblLogo);
            this.tabGenerales.Controls.Add(this.picLogo);
            this.tabGenerales.Controls.Add(this.btnCargarLogo);
            this.tabGenerales.Controls.Add(this.btnQuitarLogo);
            this.tabGenerales.Name = "tabGenerales";
            this.tabGenerales.Padding = new System.Windows.Forms.Padding(15);
            this.tabGenerales.TabIndex = 0;
            this.tabGenerales.Text = "1. Datos Fiscales";
            // 
            // lblRazonSocial
            // 
            this.lblRazonSocial.AutoSize = true;
            this.lblRazonSocial.Location = new System.Drawing.Point(18, 20);
            this.lblRazonSocial.Name = "lblRazonSocial";
            this.lblRazonSocial.Text = "Razón Social *:";
            // 
            // txtRazonSocial
            // 
            this.txtRazonSocial.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtRazonSocial.Location = new System.Drawing.Point(18, 39);
            this.txtRazonSocial.MaxLength = 250;
            this.txtRazonSocial.Name = "txtRazonSocial";
            this.txtRazonSocial.Size = new System.Drawing.Size(420, 25);
            this.txtRazonSocial.TabIndex = 10;
            // 
            // lblNombreComercial
            // 
            this.lblNombreComercial.AutoSize = true;
            this.lblNombreComercial.Location = new System.Drawing.Point(18, 68);
            this.lblNombreComercial.Name = "lblNombreComercial";
            this.lblNombreComercial.Text = "Nombre Comercial:";
            // 
            // txtNombreComercial
            // 
            this.txtNombreComercial.Location = new System.Drawing.Point(18, 87);
            this.txtNombreComercial.MaxLength = 200;
            this.txtNombreComercial.Name = "txtNombreComercial";
            this.txtNombreComercial.Size = new System.Drawing.Size(420, 25);
            this.txtNombreComercial.TabIndex = 11;
            // 
            // lblRfc
            // 
            this.lblRfc.AutoSize = true;
            this.lblRfc.Location = new System.Drawing.Point(18, 116);
            this.lblRfc.Name = "lblRfc";
            this.lblRfc.Text = "RFC Patronal *:";
            // 
            // txtRfc
            // 
            this.txtRfc.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtRfc.Location = new System.Drawing.Point(18, 135);
            this.txtRfc.MaxLength = 13;
            this.txtRfc.Name = "txtRfc";
            this.txtRfc.Size = new System.Drawing.Size(180, 25);
            this.txtRfc.TabIndex = 12;
            // 
            // lblCurp
            // 
            this.lblCurp.AutoSize = true;
            this.lblCurp.Location = new System.Drawing.Point(220, 116);
            this.lblCurp.Name = "lblCurp";
            this.lblCurp.Text = "CURP (Persona Física):";
            // 
            // txtCurp
            // 
            this.txtCurp.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCurp.Location = new System.Drawing.Point(220, 135);
            this.txtCurp.MaxLength = 18;
            this.txtCurp.Name = "txtCurp";
            this.txtCurp.Size = new System.Drawing.Size(218, 25);
            this.txtCurp.TabIndex = 13;
            // 
            // lblRegimenFiscal
            // 
            this.lblRegimenFiscal.AutoSize = true;
            this.lblRegimenFiscal.Location = new System.Drawing.Point(18, 164);
            this.lblRegimenFiscal.Name = "lblRegimenFiscal";
            this.lblRegimenFiscal.Text = "Régimen Fiscal SAT *:";
            // 
            // cmbRegimenFiscal
            // 
            this.cmbRegimenFiscal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRegimenFiscal.Location = new System.Drawing.Point(18, 183);
            this.cmbRegimenFiscal.Name = "cmbRegimenFiscal";
            this.cmbRegimenFiscal.Size = new System.Drawing.Size(420, 25);
            this.cmbRegimenFiscal.TabIndex = 14;
            // 
            // lblTelefono
            // 
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Location = new System.Drawing.Point(18, 216);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Text = "Teléfono:";
            // 
            // txtTelefono
            // 
            this.txtTelefono.Location = new System.Drawing.Point(18, 235);
            this.txtTelefono.MaxLength = 30;
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(180, 25);
            this.txtTelefono.TabIndex = 15;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(220, 216);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Text = "Correo Electrónico:";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(220, 235);
            this.txtEmail.MaxLength = 150;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(218, 25);
            this.txtEmail.TabIndex = 16;
            // 
            // chkActiva
            // 
            this.chkActiva.AutoSize = true;
            this.chkActiva.Checked = true;
            this.chkActiva.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActiva.Location = new System.Drawing.Point(18, 270);
            this.chkActiva.Name = "chkActiva";
            this.chkActiva.TabIndex = 17;
            this.chkActiva.Text = "Empresa Activa en el Sistema";
            // 
            // lblLogo
            // 
            this.lblLogo.AutoSize = true;
            this.lblLogo.Location = new System.Drawing.Point(470, 20);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Text = "Logotipo Institucional (Recibos / Reportes):";
            // 
            // picLogo
            // 
            this.picLogo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picLogo.Location = new System.Drawing.Point(470, 42);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(180, 140);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabStop = false;
            // 
            // btnCargarLogo
            // 
            this.btnCargarLogo.Location = new System.Drawing.Point(470, 190);
            this.btnCargarLogo.Name = "btnCargarLogo";
            this.btnCargarLogo.Size = new System.Drawing.Size(86, 28);
            this.btnCargarLogo.TabIndex = 18;
            this.btnCargarLogo.Text = "Cargar...";
            this.btnCargarLogo.UseVisualStyleBackColor = true;
            this.btnCargarLogo.Click += new System.EventHandler(this.btnCargarLogo_Click);
            // 
            // btnQuitarLogo
            // 
            this.btnQuitarLogo.Location = new System.Drawing.Point(564, 190);
            this.btnQuitarLogo.Name = "btnQuitarLogo";
            this.btnQuitarLogo.Size = new System.Drawing.Size(86, 28);
            this.btnQuitarLogo.TabIndex = 19;
            this.btnQuitarLogo.Text = "Quitar";
            this.btnQuitarLogo.UseVisualStyleBackColor = true;
            this.btnQuitarLogo.Click += new System.EventHandler(this.btnQuitarLogo_Click);
            // 
            // tabPatronales
            // 
            this.tabPatronales.AutoScroll = true;
            this.tabPatronales.BackColor = System.Drawing.Color.White;
            this.tabPatronales.Controls.Add(this.lblRegistroPatronal);
            this.tabPatronales.Controls.Add(this.txtRegistroPatronal);
            this.tabPatronales.Controls.Add(this.lblRiesgoPuesto);
            this.tabPatronales.Controls.Add(this.cmbRiesgoPuesto);
            this.tabPatronales.Controls.Add(this.lblPrimaRiesgo);
            this.tabPatronales.Controls.Add(this.nudPrimaRiesgo);
            this.tabPatronales.Controls.Add(this.lblCodigoPostal);
            this.tabPatronales.Controls.Add(this.txtCodigoPostal);
            this.tabPatronales.Controls.Add(this.lblLugarExpedicion);
            this.tabPatronales.Controls.Add(this.txtLugarExpedicion);
            this.tabPatronales.Controls.Add(this.lblEstado);
            this.tabPatronales.Controls.Add(this.cmbEstado);
            this.tabPatronales.Controls.Add(this.lblMunicipio);
            this.tabPatronales.Controls.Add(this.txtMunicipio);
            this.tabPatronales.Controls.Add(this.lblColonia);
            this.tabPatronales.Controls.Add(this.txtColonia);
            this.tabPatronales.Controls.Add(this.lblCalle);
            this.tabPatronales.Controls.Add(this.txtCalle);
            this.tabPatronales.Controls.Add(this.lblNumExt);
            this.tabPatronales.Controls.Add(this.txtNumExt);
            this.tabPatronales.Controls.Add(this.lblNumInt);
            this.tabPatronales.Controls.Add(this.txtNumInt);
            this.tabPatronales.Name = "tabPatronales";
            this.tabPatronales.Padding = new System.Windows.Forms.Padding(15);
            this.tabPatronales.TabIndex = 1;
            this.tabPatronales.Text = "2. IMSS y Domicilio";
            // 
            // lblRegistroPatronal
            // 
            this.lblRegistroPatronal.AutoSize = true;
            this.lblRegistroPatronal.Location = new System.Drawing.Point(18, 20);
            this.lblRegistroPatronal.Name = "lblRegistroPatronal";
            this.lblRegistroPatronal.Text = "Registro Patronal IMSS:";
            // 
            // txtRegistroPatronal
            // 
            this.txtRegistroPatronal.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtRegistroPatronal.Location = new System.Drawing.Point(18, 39);
            this.txtRegistroPatronal.MaxLength = 20;
            this.txtRegistroPatronal.Name = "txtRegistroPatronal";
            this.txtRegistroPatronal.Size = new System.Drawing.Size(200, 25);
            this.txtRegistroPatronal.TabIndex = 20;
            // 
            // lblRiesgoPuesto
            // 
            this.lblRiesgoPuesto.AutoSize = true;
            this.lblRiesgoPuesto.Location = new System.Drawing.Point(235, 20);
            this.lblRiesgoPuesto.Name = "lblRiesgoPuesto";
            this.lblRiesgoPuesto.Text = "Clase Riesgo de Puesto SAT:";
            // 
            // cmbRiesgoPuesto
            // 
            this.cmbRiesgoPuesto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRiesgoPuesto.Location = new System.Drawing.Point(235, 39);
            this.cmbRiesgoPuesto.Name = "cmbRiesgoPuesto";
            this.cmbRiesgoPuesto.Size = new System.Drawing.Size(250, 25);
            this.cmbRiesgoPuesto.TabIndex = 21;
            // 
            // lblPrimaRiesgo
            // 
            this.lblPrimaRiesgo.AutoSize = true;
            this.lblPrimaRiesgo.Location = new System.Drawing.Point(500, 20);
            this.lblPrimaRiesgo.Name = "lblPrimaRiesgo";
            this.lblPrimaRiesgo.Text = "Prima Riesgo (%):";
            // 
            // nudPrimaRiesgo
            // 
            this.nudPrimaRiesgo.DecimalPlaces = 5;
            this.nudPrimaRiesgo.Increment = new decimal(new int[] { 100, 0, 0, 327680 });
            this.nudPrimaRiesgo.Location = new System.Drawing.Point(500, 39);
            this.nudPrimaRiesgo.Maximum = new decimal(new int[] { 1500000, 0, 0, 327680 });
            this.nudPrimaRiesgo.Minimum = new decimal(new int[] { 50000, 0, 0, 327680 });
            this.nudPrimaRiesgo.Name = "nudPrimaRiesgo";
            this.nudPrimaRiesgo.Size = new System.Drawing.Size(130, 25);
            this.nudPrimaRiesgo.TabIndex = 22;
            this.nudPrimaRiesgo.Value = new decimal(new int[] { 50000, 0, 0, 327680 });
            // 
            // lblCodigoPostal
            // 
            this.lblCodigoPostal.AutoSize = true;
            this.lblCodigoPostal.Location = new System.Drawing.Point(18, 72);
            this.lblCodigoPostal.Name = "lblCodigoPostal";
            this.lblCodigoPostal.Text = "Código Postal Fiscal *:";
            // 
            // txtCodigoPostal
            // 
            this.txtCodigoPostal.Location = new System.Drawing.Point(18, 91);
            this.txtCodigoPostal.MaxLength = 5;
            this.txtCodigoPostal.Name = "txtCodigoPostal";
            this.txtCodigoPostal.Size = new System.Drawing.Size(140, 25);
            this.txtCodigoPostal.TabIndex = 23;
            this.txtCodigoPostal.Leave += new System.EventHandler(this.txtCodigoPostal_Leave);
            // 
            // lblLugarExpedicion
            // 
            this.lblLugarExpedicion.AutoSize = true;
            this.lblLugarExpedicion.Location = new System.Drawing.Point(175, 72);
            this.lblLugarExpedicion.Name = "lblLugarExpedicion";
            this.lblLugarExpedicion.Text = "Lugar Expedición (C.P.) *:";
            // 
            // txtLugarExpedicion
            // 
            this.txtLugarExpedicion.Location = new System.Drawing.Point(175, 91);
            this.txtLugarExpedicion.MaxLength = 5;
            this.txtLugarExpedicion.Name = "txtLugarExpedicion";
            this.txtLugarExpedicion.Size = new System.Drawing.Size(155, 25);
            this.txtLugarExpedicion.TabIndex = 24;
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Location = new System.Drawing.Point(345, 72);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Text = "Entidad Federativa *:";
            // 
            // cmbEstado
            // 
            this.cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstado.Location = new System.Drawing.Point(345, 91);
            this.cmbEstado.Name = "cmbEstado";
            this.cmbEstado.Size = new System.Drawing.Size(285, 25);
            this.cmbEstado.TabIndex = 25;
            // 
            // lblMunicipio
            // 
            this.lblMunicipio.AutoSize = true;
            this.lblMunicipio.Location = new System.Drawing.Point(18, 124);
            this.lblMunicipio.Name = "lblMunicipio";
            this.lblMunicipio.Text = "Municipio / Alcaldía:";
            // 
            // txtMunicipio
            // 
            this.txtMunicipio.Location = new System.Drawing.Point(18, 143);
            this.txtMunicipio.MaxLength = 120;
            this.txtMunicipio.Name = "txtMunicipio";
            this.txtMunicipio.Size = new System.Drawing.Size(295, 25);
            this.txtMunicipio.TabIndex = 26;
            // 
            // lblColonia
            // 
            this.lblColonia.AutoSize = true;
            this.lblColonia.Location = new System.Drawing.Point(330, 124);
            this.lblColonia.Name = "lblColonia";
            this.lblColonia.Text = "Colonia:";
            // 
            // txtColonia
            // 
            this.txtColonia.Location = new System.Drawing.Point(330, 143);
            this.txtColonia.MaxLength = 120;
            this.txtColonia.Name = "txtColonia";
            this.txtColonia.Size = new System.Drawing.Size(300, 25);
            this.txtColonia.TabIndex = 27;
            // 
            // lblCalle
            // 
            this.lblCalle.AutoSize = true;
            this.lblCalle.Location = new System.Drawing.Point(18, 176);
            this.lblCalle.Name = "lblCalle";
            this.lblCalle.Text = "Calle:";
            // 
            // txtCalle
            // 
            this.txtCalle.Location = new System.Drawing.Point(18, 195);
            this.txtCalle.MaxLength = 150;
            this.txtCalle.Name = "txtCalle";
            this.txtCalle.Size = new System.Drawing.Size(390, 25);
            this.txtCalle.TabIndex = 28;
            // 
            // lblNumExt
            // 
            this.lblNumExt.AutoSize = true;
            this.lblNumExt.Location = new System.Drawing.Point(425, 176);
            this.lblNumExt.Name = "lblNumExt";
            this.lblNumExt.Text = "No. Ext:";
            // 
            // txtNumExt
            // 
            this.txtNumExt.Location = new System.Drawing.Point(425, 195);
            this.txtNumExt.MaxLength = 30;
            this.txtNumExt.Name = "txtNumExt";
            this.txtNumExt.Size = new System.Drawing.Size(95, 25);
            this.txtNumExt.TabIndex = 29;
            // 
            // lblNumInt
            // 
            this.lblNumInt.AutoSize = true;
            this.lblNumInt.Location = new System.Drawing.Point(535, 176);
            this.lblNumInt.Name = "lblNumInt";
            this.lblNumInt.Text = "No. Int:";
            // 
            // txtNumInt
            // 
            this.txtNumInt.Location = new System.Drawing.Point(535, 195);
            this.txtNumInt.MaxLength = 30;
            this.txtNumInt.Name = "txtNumInt";
            this.txtNumInt.Size = new System.Drawing.Size(95, 25);
            this.txtNumInt.TabIndex = 30;
            // 
            // tabNomina
            // 
            this.tabNomina.BackColor = System.Drawing.Color.White;
            this.tabNomina.Controls.Add(this.dgvPeriodicidades);
            this.tabNomina.Controls.Add(this.pnlPeriodicidad);
            this.tabNomina.Name = "tabNomina";
            this.tabNomina.Padding = new System.Windows.Forms.Padding(15);
            this.tabNomina.TabIndex = 2;
            this.tabNomina.Text = "3. Periodicidades de Pago";
            // 
            // dgvPeriodicidades
            // 
            this.dgvPeriodicidades.AllowUserToAddRows = false;
            this.dgvPeriodicidades.AllowUserToDeleteRows = false;
            this.dgvPeriodicidades.AutoGenerateColumns = false;
            this.dgvPeriodicidades.BackgroundColor = System.Drawing.Color.White;
            this.dgvPeriodicidades.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPeriodicidadSat,
            this.colPeriodicidadDescripcion,
            this.colSeptimoDia,
            this.colDiaInicio,
            this.colDiaFin,
            this.colDiaPago,
            this.colDiaDescanso,
            this.colTrabajaDomingo,
            this.colPrimaDominical});
            this.dgvPeriodicidades.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPeriodicidades.Name = "dgvPeriodicidades";
            this.dgvPeriodicidades.RowHeadersVisible = false;
            this.dgvPeriodicidades.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPeriodicidades.TabIndex = 1;
            // 
            // colPeriodicidadSat
            // 
            this.colPeriodicidadSat.DataPropertyName = "ClavePeriodicidad";
            this.colPeriodicidadSat.HeaderText = "SAT";
            this.colPeriodicidadSat.Name = "colPeriodicidadSat";
            this.colPeriodicidadSat.ReadOnly = true;
            this.colPeriodicidadSat.Width = 45;
            // 
            // colPeriodicidadDescripcion
            // 
            this.colPeriodicidadDescripcion.DataPropertyName = "Descripcion";
            this.colPeriodicidadDescripcion.HeaderText = "Descripción";
            this.colPeriodicidadDescripcion.Name = "colPeriodicidadDescripcion";
            this.colPeriodicidadDescripcion.Width = 110;
            // 
            // colSeptimoDia
            // 
            this.colSeptimoDia.DataPropertyName = "CalculaSeptimoDia";
            this.colSeptimoDia.HeaderText = "7° Día";
            this.colSeptimoDia.Name = "colSeptimoDia";
            this.colSeptimoDia.Width = 50;
            // 
            // colDiaInicio
            // 
            this.colDiaInicio.DataPropertyName = "DiaInicio";
            this.colDiaInicio.DisplayMember = "Nombre";
            this.colDiaInicio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colDiaInicio.HeaderText = "Inicio";
            this.colDiaInicio.Name = "colDiaInicio";
            this.colDiaInicio.ValueMember = "Valor";
            this.colDiaInicio.Width = 90;
            // 
            // colDiaFin
            // 
            this.colDiaFin.DataPropertyName = "DiaFin";
            this.colDiaFin.DisplayMember = "Nombre";
            this.colDiaFin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colDiaFin.HeaderText = "Corte";
            this.colDiaFin.Name = "colDiaFin";
            this.colDiaFin.ValueMember = "Valor";
            this.colDiaFin.Width = 90;
            // 
            // colDiaPago
            // 
            this.colDiaPago.DataPropertyName = "DiaPago";
            this.colDiaPago.DisplayMember = "Nombre";
            this.colDiaPago.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colDiaPago.HeaderText = "Pago";
            this.colDiaPago.Name = "colDiaPago";
            this.colDiaPago.ValueMember = "Valor";
            this.colDiaPago.Width = 90;
            // 
            // colDiaDescanso
            // 
            this.colDiaDescanso.DataPropertyName = "DiaDescanso";
            this.colDiaDescanso.DisplayMember = "Nombre";
            this.colDiaDescanso.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colDiaDescanso.HeaderText = "Descanso";
            this.colDiaDescanso.Name = "colDiaDescanso";
            this.colDiaDescanso.ValueMember = "Valor";
            this.colDiaDescanso.Width = 90;
            // 
            // colTrabajaDomingo
            // 
            this.colTrabajaDomingo.DataPropertyName = "TrabajaDomingo";
            this.colTrabajaDomingo.HeaderText = "Lab. Dom";
            this.colTrabajaDomingo.Name = "colTrabajaDomingo";
            this.colTrabajaDomingo.Width = 60;
            // 
            // colPrimaDominical
            // 
            this.colPrimaDominical.DataPropertyName = "PorcentajePrimaDominical";
            estiloPrimaDominical.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloPrimaDominical.Format = "N2";
            this.colPrimaDominical.DefaultCellStyle = estiloPrimaDominical;
            this.colPrimaDominical.HeaderText = "% Prima Dom";
            this.colPrimaDominical.Name = "colPrimaDominical";
            this.colPrimaDominical.Width = 75;
            // 
            // pnlPeriodicidad
            // 
            this.pnlPeriodicidad.Controls.Add(this.lblPeriodicidad);
            this.pnlPeriodicidad.Controls.Add(this.cmbPeriodicidadAgregar);
            this.pnlPeriodicidad.Controls.Add(this.btnAgregarPeriodicidad);
            this.pnlPeriodicidad.Controls.Add(this.btnQuitarPeriodicidad);
            this.pnlPeriodicidad.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPeriodicidad.Name = "pnlPeriodicidad";
            this.pnlPeriodicidad.Size = new System.Drawing.Size(600, 57);
            this.pnlPeriodicidad.TabIndex = 0;
            // 
            // lblPeriodicidad
            // 
            this.lblPeriodicidad.AutoSize = true;
            this.lblPeriodicidad.Location = new System.Drawing.Point(3, 0);
            this.lblPeriodicidad.Name = "lblPeriodicidad";
            this.lblPeriodicidad.Text = "Periodicidad SAT a habilitar:";
            // 
            // cmbPeriodicidadAgregar
            // 
            this.cmbPeriodicidadAgregar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPeriodicidadAgregar.Location = new System.Drawing.Point(3, 19);
            this.cmbPeriodicidadAgregar.Name = "cmbPeriodicidadAgregar";
            this.cmbPeriodicidadAgregar.Size = new System.Drawing.Size(260, 25);
            this.cmbPeriodicidadAgregar.TabIndex = 0;
            // 
            // btnAgregarPeriodicidad
            // 
            this.btnAgregarPeriodicidad.Location = new System.Drawing.Point(275, 18);
            this.btnAgregarPeriodicidad.Name = "btnAgregarPeriodicidad";
            this.btnAgregarPeriodicidad.Size = new System.Drawing.Size(95, 27);
            this.btnAgregarPeriodicidad.TabIndex = 1;
            this.btnAgregarPeriodicidad.Text = "+ Agregar";
            this.btnAgregarPeriodicidad.UseVisualStyleBackColor = true;
            this.btnAgregarPeriodicidad.Click += new System.EventHandler(this.btnAgregarPeriodicidad_Click);
            // 
            // btnQuitarPeriodicidad
            // 
            this.btnQuitarPeriodicidad.Location = new System.Drawing.Point(380, 18);
            this.btnQuitarPeriodicidad.Name = "btnQuitarPeriodicidad";
            this.btnQuitarPeriodicidad.Size = new System.Drawing.Size(95, 27);
            this.btnQuitarPeriodicidad.TabIndex = 2;
            this.btnQuitarPeriodicidad.Text = "- Quitar";
            this.btnQuitarPeriodicidad.UseVisualStyleBackColor = true;
            this.btnQuitarPeriodicidad.Click += new System.EventHandler(this.btnQuitarPeriodicidad_Click);
            // 
            // tabCsd
            // 
            this.tabCsd.AutoScroll = true;
            this.tabCsd.BackColor = System.Drawing.Color.White;
            this.tabCsd.Controls.Add(this.lblCsdEstado);
            this.tabCsd.Controls.Add(this.lblCer);
            this.tabCsd.Controls.Add(this.txtRutaCer);
            this.tabCsd.Controls.Add(this.btnBuscarCer);
            this.tabCsd.Controls.Add(this.lblKey);
            this.tabCsd.Controls.Add(this.txtRutaKey);
            this.tabCsd.Controls.Add(this.btnBuscarKey);
            this.tabCsd.Controls.Add(this.lblPassword);
            this.tabCsd.Controls.Add(this.txtPasswordKey);
            this.tabCsd.Name = "tabCsd";
            this.tabCsd.Padding = new System.Windows.Forms.Padding(15);
            this.tabCsd.TabIndex = 3;
            this.tabCsd.Text = "4. Certificados CSD";
            // 
            // lblCsdEstado
            // 
            this.lblCsdEstado.AutoSize = true;
            this.lblCsdEstado.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCsdEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.lblCsdEstado.Location = new System.Drawing.Point(18, 20);
            this.lblCsdEstado.Name = "lblCsdEstado";
            this.lblCsdEstado.Text = "Sin certificado cargado";
            // 
            // lblCer
            // 
            this.lblCer.AutoSize = true;
            this.lblCer.Location = new System.Drawing.Point(18, 60);
            this.lblCer.Name = "lblCer";
            this.lblCer.Text = "Archivo Certificado (.cer):";
            // 
            // txtRutaCer
            // 
            this.txtRutaCer.Location = new System.Drawing.Point(18, 80);
            this.txtRutaCer.Name = "txtRutaCer";
            this.txtRutaCer.ReadOnly = true;
            this.txtRutaCer.Size = new System.Drawing.Size(440, 25);
            this.txtRutaCer.TabIndex = 40;
            // 
            // btnBuscarCer
            // 
            this.btnBuscarCer.Location = new System.Drawing.Point(468, 79);
            this.btnBuscarCer.Name = "btnBuscarCer";
            this.btnBuscarCer.Size = new System.Drawing.Size(100, 27);
            this.btnBuscarCer.TabIndex = 41;
            this.btnBuscarCer.Text = "Examinar...";
            this.btnBuscarCer.UseVisualStyleBackColor = true;
            this.btnBuscarCer.Click += new System.EventHandler(this.btnBuscarCer_Click);
            // 
            // lblKey
            // 
            this.lblKey.AutoSize = true;
            this.lblKey.Location = new System.Drawing.Point(18, 120);
            this.lblKey.Name = "lblKey";
            this.lblKey.Text = "Archivo Llave Privada (.key):";
            // 
            // txtRutaKey
            // 
            this.txtRutaKey.Location = new System.Drawing.Point(18, 140);
            this.txtRutaKey.Name = "txtRutaKey";
            this.txtRutaKey.ReadOnly = true;
            this.txtRutaKey.Size = new System.Drawing.Size(440, 25);
            this.txtRutaKey.TabIndex = 42;
            // 
            // btnBuscarKey
            // 
            this.btnBuscarKey.Location = new System.Drawing.Point(468, 139);
            this.btnBuscarKey.Name = "btnBuscarKey";
            this.btnBuscarKey.Size = new System.Drawing.Size(100, 27);
            this.btnBuscarKey.TabIndex = 43;
            this.btnBuscarKey.Text = "Examinar...";
            this.btnBuscarKey.UseVisualStyleBackColor = true;
            this.btnBuscarKey.Click += new System.EventHandler(this.btnBuscarKey_Click);
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(18, 180);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Text = "Contraseña de la Llave Privada (.key):";
            // 
            // txtPasswordKey
            // 
            this.txtPasswordKey.Location = new System.Drawing.Point(18, 200);
            this.txtPasswordKey.Name = "txtPasswordKey";
            this.txtPasswordKey.PasswordChar = '●';
            this.txtPasswordKey.Size = new System.Drawing.Size(260, 25);
            this.txtPasswordKey.TabIndex = 44;
            // 
            // FrmCatEmpresa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1080, 560);
            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.pnlToolbar);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FrmCatEmpresa";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "NomiMex - Catálogo de Empresas";
            this.Load += new System.EventHandler(this.FrmCatEmpresa_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmpresas)).EndInit();
            this.tabDatos.ResumeLayout(false);
            this.tabGenerales.ResumeLayout(false);
            this.tabGenerales.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.tabPatronales.ResumeLayout(false);
            this.tabPatronales.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrimaRiesgo)).EndInit();
            this.tabNomina.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPeriodicidades)).EndInit();
            this.pnlPeriodicidad.ResumeLayout(false);
            this.pnlPeriodicidad.PerformLayout();
            this.tabCsd.ResumeLayout(false);
            this.tabCsd.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.CheckBox chkSoloActivas;
        private System.Windows.Forms.Button btnPolitica;
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.DataGridView dgvEmpresas;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmpresaRfc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmpresaRazonSocial;
        private System.Windows.Forms.TabControl tabDatos;
        private System.Windows.Forms.TabPage tabGenerales;
        private System.Windows.Forms.Label lblRazonSocial;
        private System.Windows.Forms.TextBox txtRazonSocial;
        private System.Windows.Forms.Label lblNombreComercial;
        private System.Windows.Forms.TextBox txtNombreComercial;
        private System.Windows.Forms.Label lblRfc;
        private System.Windows.Forms.TextBox txtRfc;
        private System.Windows.Forms.Label lblCurp;
        private System.Windows.Forms.TextBox txtCurp;
        private System.Windows.Forms.Label lblRegimenFiscal;
        private System.Windows.Forms.ComboBox cmbRegimenFiscal;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.CheckBox chkActiva;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Button btnCargarLogo;
        private System.Windows.Forms.Button btnQuitarLogo;
        private System.Windows.Forms.TabPage tabPatronales;
        private System.Windows.Forms.Label lblRegistroPatronal;
        private System.Windows.Forms.TextBox txtRegistroPatronal;
        private System.Windows.Forms.Label lblRiesgoPuesto;
        private System.Windows.Forms.ComboBox cmbRiesgoPuesto;
        private System.Windows.Forms.Label lblPrimaRiesgo;
        private System.Windows.Forms.NumericUpDown nudPrimaRiesgo;
        private System.Windows.Forms.Label lblCodigoPostal;
        private System.Windows.Forms.TextBox txtCodigoPostal;
        private System.Windows.Forms.Label lblLugarExpedicion;
        private System.Windows.Forms.TextBox txtLugarExpedicion;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.Label lblMunicipio;
        private System.Windows.Forms.TextBox txtMunicipio;
        private System.Windows.Forms.Label lblColonia;
        private System.Windows.Forms.TextBox txtColonia;
        private System.Windows.Forms.Label lblCalle;
        private System.Windows.Forms.TextBox txtCalle;
        private System.Windows.Forms.Label lblNumExt;
        private System.Windows.Forms.TextBox txtNumExt;
        private System.Windows.Forms.Label lblNumInt;
        private System.Windows.Forms.TextBox txtNumInt;
        private System.Windows.Forms.TabPage tabNomina;
        private System.Windows.Forms.DataGridView dgvPeriodicidades;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPeriodicidadSat;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPeriodicidadDescripcion;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colSeptimoDia;
        private System.Windows.Forms.DataGridViewComboBoxColumn colDiaInicio;
        private System.Windows.Forms.DataGridViewComboBoxColumn colDiaFin;
        private System.Windows.Forms.DataGridViewComboBoxColumn colDiaPago;
        private System.Windows.Forms.DataGridViewComboBoxColumn colDiaDescanso;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colTrabajaDomingo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrimaDominical;
        private System.Windows.Forms.Panel pnlPeriodicidad;
        private System.Windows.Forms.Label lblPeriodicidad;
        private System.Windows.Forms.ComboBox cmbPeriodicidadAgregar;
        private System.Windows.Forms.Button btnAgregarPeriodicidad;
        private System.Windows.Forms.Button btnQuitarPeriodicidad;
        private System.Windows.Forms.TabPage tabCsd;
        private System.Windows.Forms.Label lblCsdEstado;
        private System.Windows.Forms.Label lblCer;
        private System.Windows.Forms.TextBox txtRutaCer;
        private System.Windows.Forms.Button btnBuscarCer;
        private System.Windows.Forms.Label lblKey;
        private System.Windows.Forms.TextBox txtRutaKey;
        private System.Windows.Forms.Button btnBuscarKey;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPasswordKey;
    }
}
