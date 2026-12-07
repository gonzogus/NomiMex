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
            this.components = new System.ComponentModel.Container();
            this.errValidacion = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlLineaEncabezado = new System.Windows.Forms.Panel();
            this.pnlEncabezado = new System.Windows.Forms.Panel();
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
            this.splMain = new System.Windows.Forms.SplitContainer();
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
            ((System.ComponentModel.ISupportInitialize)(this.errValidacion)).BeginInit();
            this.pnlEncabezado.SuspendLayout();
            this.pnlToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splMain)).BeginInit();
            this.splMain.Panel1.SuspendLayout();
            this.splMain.Panel2.SuspendLayout();
            this.splMain.SuspendLayout();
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
            // errValidacion
            // 
            this.errValidacion.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errValidacion.ContainerControl = this;
            // 
            // pnlEncabezado
            // 
            this.pnlEncabezado.Controls.Add(this.pnlLineaEncabezado);
            this.pnlEncabezado.Controls.Add(this.lblTitulo);
            this.pnlEncabezado.Controls.Add(this.lblSubtitulo);
            this.pnlEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEncabezado.Location = new System.Drawing.Point(0, 0);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.TabIndex = 0;
            this.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.pnlEncabezado.Size = new System.Drawing.Size(1080, 64);
            this.pnlLineaEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.pnlLineaEncabezado.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlLineaEncabezado.Location = new System.Drawing.Point(0, 61);
            this.pnlLineaEncabezado.Name = "pnlLineaEncabezado";
            this.pnlLineaEncabezado.Size = new System.Drawing.Size(1080, 3);
            this.pnlLineaEncabezado.TabIndex = 2;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(279, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Catálogo de Empresas Emisoras";
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(20, 8);
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(501, 15);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Configuración fiscal SAT (CFDI 4.0 / Nómina 1.2), registro patronal IMSS, periodi" +
    "cidades y CSD";
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(21, 38);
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
            this.btnNuevo.Location = new System.Drawing.Point(12, 8);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(86, 30);
            this.btnNuevo.TabIndex = 0;
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            this.btnNuevo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnNuevo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNuevo.FlatAppearance.BorderSize = 0;
            this.btnNuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNuevo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnNuevo.ForeColor = System.Drawing.Color.White;
            this.btnNuevo.UseVisualStyleBackColor = false;
            // 
            // btnEditar
            // 
            this.btnEditar.Location = new System.Drawing.Point(104, 8);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(86, 30);
            this.btnEditar.TabIndex = 1;
            this.btnEditar.Text = "Editar";
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
            this.btnEditar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnEditar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEditar.FlatAppearance.BorderSize = 0;
            this.btnEditar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnEditar.ForeColor = System.Drawing.Color.White;
            this.btnEditar.UseVisualStyleBackColor = false;
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(196, 8);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(86, 30);
            this.btnGuardar.TabIndex = 2;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.btnGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardar.FlatAppearance.BorderSize = 0;
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.UseVisualStyleBackColor = false;
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(288, 8);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(86, 30);
            this.btnCancelar.TabIndex = 3;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            this.btnCancelar.BackColor = System.Drawing.Color.White;
            this.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnCancelar.FlatAppearance.BorderSize = 1;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCancelar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnCancelar.UseVisualStyleBackColor = false;
            // 
            // btnEliminar
            // 
            this.btnEliminar.Location = new System.Drawing.Point(380, 8);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(86, 30);
            this.btnEliminar.TabIndex = 4;
            this.btnEliminar.Text = "Baja";
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            this.btnEliminar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEliminar.FlatAppearance.BorderSize = 0;
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnEliminar.ForeColor = System.Drawing.Color.White;
            this.btnEliminar.UseVisualStyleBackColor = false;
            // 
            // txtBuscar
            // 
            this.txtBuscar.Location = new System.Drawing.Point(490, 10);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(260, 23);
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
            this.chkSoloActivas.Size = new System.Drawing.Size(88, 19);
            this.chkSoloActivas.TabIndex = 6;
            this.chkSoloActivas.Text = "Solo activas";
            this.chkSoloActivas.CheckedChanged += new System.EventHandler(this.chkSoloActivas_CheckedChanged);
            // 
            // btnPolitica
            // 
            this.btnPolitica.Location = new System.Drawing.Point(870, 8);
            this.btnPolitica.Name = "btnPolitica";
            this.btnPolitica.Size = new System.Drawing.Size(130, 30);
            this.btnPolitica.TabIndex = 7;
            this.btnPolitica.Text = "Prestaciones...";
            this.btnPolitica.Click += new System.EventHandler(this.btnPolitica_Click);
            this.btnPolitica.BackColor = System.Drawing.Color.White;
            this.btnPolitica.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPolitica.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnPolitica.FlatAppearance.BorderSize = 1;
            this.btnPolitica.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPolitica.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnPolitica.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnPolitica.UseVisualStyleBackColor = false;
            // 
            // splMain
            // 
            this.splMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splMain.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splMain.Location = new System.Drawing.Point(0, 104);
            this.splMain.Name = "splMain";
            // 
            // splMain.Panel1
            // 
            this.splMain.Panel1.Controls.Add(this.dgvEmpresas);
            this.splMain.Panel1.Padding = new System.Windows.Forms.Padding(10);
            // 
            // splMain.Panel2
            // 
            this.splMain.Panel2.Controls.Add(this.tabDatos);
            this.splMain.Panel2.Padding = new System.Windows.Forms.Padding(10);
            this.splMain.Size = new System.Drawing.Size(1080, 456);
            this.splMain.SplitterDistance = 380;
            this.splMain.TabIndex = 2;
            // 
            // dgvEmpresas
            // 
            this.dgvEmpresas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEmpresas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvEmpresas.Location = new System.Drawing.Point(10, 10);
            this.dgvEmpresas.MultiSelect = false;
            this.dgvEmpresas.Name = "dgvEmpresas";
            this.dgvEmpresas.ReadOnly = true;
            this.dgvEmpresas.Size = new System.Drawing.Size(360, 436);
            this.dgvEmpresas.TabIndex = 0;
            this.dgvEmpresas.SelectionChanged += new System.EventHandler(this.dgvEmpresas_SelectionChanged);
            this.dgvEmpresas.AllowUserToResizeRows = false;
            this.dgvEmpresas.BackgroundColor = System.Drawing.Color.White;
            this.dgvEmpresas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvEmpresas.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvEmpresas.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvEmpresas.ColumnHeadersHeight = 34;
            this.dgvEmpresas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvEmpresas.EnableHeadersVisualStyles = false;
            this.dgvEmpresas.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvEmpresas.RowHeadersVisible = false;
            this.dgvEmpresas.RowTemplate.Height = 28;
            this.dgvEmpresas.AllowUserToAddRows = false;
            this.dgvEmpresas.AllowUserToDeleteRows = false;
            this.dgvEmpresas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEmpresas.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvEmpresas.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvEmpresas.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvEmpresas.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvEmpresas.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvEmpresas.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvEmpresas.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dgvEmpresas.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvEmpresas.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.dgvEmpresas.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvEmpresas.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.dgvEmpresas.AutoGenerateColumns = false;
            this.dgvEmpresas.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colEmpresaRfc,
            this.colEmpresaRazonSocial});
            this.colEmpresaRfc.DataPropertyName = "RFC";
            this.colEmpresaRfc.FillWeight = 35F;
            this.colEmpresaRfc.HeaderText = "RFC";
            this.colEmpresaRfc.Name = "colEmpresaRfc";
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
            this.tabDatos.Location = new System.Drawing.Point(10, 10);
            this.tabDatos.Name = "tabDatos";
            this.tabDatos.SelectedIndex = 0;
            this.tabDatos.Size = new System.Drawing.Size(676, 436);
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
            this.tabGenerales.Location = new System.Drawing.Point(4, 24);
            this.tabGenerales.Name = "tabGenerales";
            this.tabGenerales.Padding = new System.Windows.Forms.Padding(15);
            this.tabGenerales.Size = new System.Drawing.Size(668, 408);
            this.tabGenerales.TabIndex = 0;
            this.tabGenerales.Text = "1. Datos Fiscales";
            // 
            // lblRazonSocial
            // 
            this.lblRazonSocial.AutoSize = true;
            this.lblRazonSocial.Location = new System.Drawing.Point(18, 20);
            this.lblRazonSocial.Name = "lblRazonSocial";
            this.lblRazonSocial.Size = new System.Drawing.Size(84, 15);
            this.lblRazonSocial.TabIndex = 10;
            this.lblRazonSocial.Text = "Razón Social *:";
            // 
            // txtRazonSocial
            // 
            this.txtRazonSocial.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtRazonSocial.Location = new System.Drawing.Point(18, 39);
            this.txtRazonSocial.MaxLength = 250;
            this.txtRazonSocial.Name = "txtRazonSocial";
            this.txtRazonSocial.Size = new System.Drawing.Size(420, 23);
            this.txtRazonSocial.TabIndex = 0;
            // 
            // lblNombreComercial
            // 
            this.lblNombreComercial.AutoSize = true;
            this.lblNombreComercial.Location = new System.Drawing.Point(18, 68);
            this.lblNombreComercial.Name = "lblNombreComercial";
            this.lblNombreComercial.Size = new System.Drawing.Size(111, 15);
            this.lblNombreComercial.TabIndex = 13;
            this.lblNombreComercial.Text = "Nombre Comercial:";
            // 
            // txtNombreComercial
            // 
            this.txtNombreComercial.Location = new System.Drawing.Point(18, 87);
            this.txtNombreComercial.MaxLength = 200;
            this.txtNombreComercial.Name = "txtNombreComercial";
            this.txtNombreComercial.Size = new System.Drawing.Size(420, 23);
            this.txtNombreComercial.TabIndex = 1;
            // 
            // lblRfc
            // 
            this.lblRfc.AutoSize = true;
            this.lblRfc.Location = new System.Drawing.Point(18, 116);
            this.lblRfc.Name = "lblRfc";
            this.lblRfc.Size = new System.Drawing.Size(86, 15);
            this.lblRfc.TabIndex = 14;
            this.lblRfc.Text = "RFC Patronal *:";
            // 
            // txtRfc
            // 
            this.txtRfc.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtRfc.Location = new System.Drawing.Point(18, 135);
            this.txtRfc.MaxLength = 13;
            this.txtRfc.Name = "txtRfc";
            this.txtRfc.Size = new System.Drawing.Size(180, 23);
            this.txtRfc.TabIndex = 2;
            this.txtRfc.TextChanged += new System.EventHandler(this.txtIdentificador_TextChanged);
            // 
            // lblCurp
            // 
            this.lblCurp.AutoSize = true;
            this.lblCurp.Location = new System.Drawing.Point(220, 116);
            this.lblCurp.Name = "lblCurp";
            this.lblCurp.Size = new System.Drawing.Size(125, 15);
            this.lblCurp.TabIndex = 15;
            this.lblCurp.Text = "CURP (Persona Física):";
            // 
            // txtCurp
            // 
            this.txtCurp.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCurp.Location = new System.Drawing.Point(220, 135);
            this.txtCurp.MaxLength = 18;
            this.txtCurp.Name = "txtCurp";
            this.txtCurp.Size = new System.Drawing.Size(218, 23);
            this.txtCurp.TabIndex = 3;
            this.txtCurp.TextChanged += new System.EventHandler(this.txtIdentificador_TextChanged);
            // 
            // lblRegimenFiscal
            // 
            this.lblRegimenFiscal.AutoSize = true;
            this.lblRegimenFiscal.Location = new System.Drawing.Point(18, 164);
            this.lblRegimenFiscal.Name = "lblRegimenFiscal";
            this.lblRegimenFiscal.Size = new System.Drawing.Size(120, 15);
            this.lblRegimenFiscal.TabIndex = 16;
            this.lblRegimenFiscal.Text = "Régimen Fiscal SAT *:";
            // 
            // cmbRegimenFiscal
            // 
            this.cmbRegimenFiscal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRegimenFiscal.Location = new System.Drawing.Point(18, 183);
            this.cmbRegimenFiscal.Name = "cmbRegimenFiscal";
            this.cmbRegimenFiscal.Size = new System.Drawing.Size(420, 23);
            this.cmbRegimenFiscal.TabIndex = 4;
            // 
            // lblTelefono
            // 
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Location = new System.Drawing.Point(18, 216);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new System.Drawing.Size(56, 15);
            this.lblTelefono.TabIndex = 17;
            this.lblTelefono.Text = "Teléfono:";
            // 
            // txtTelefono
            // 
            this.txtTelefono.Location = new System.Drawing.Point(18, 235);
            this.txtTelefono.MaxLength = 30;
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(180, 23);
            this.txtTelefono.TabIndex = 5;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(220, 216);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(108, 15);
            this.lblEmail.TabIndex = 18;
            this.lblEmail.Text = "Correo Electrónico:";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(220, 235);
            this.txtEmail.MaxLength = 150;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(218, 23);
            this.txtEmail.TabIndex = 6;
            // 
            // chkActiva
            // 
            this.chkActiva.AutoSize = true;
            this.chkActiva.Checked = true;
            this.chkActiva.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActiva.Location = new System.Drawing.Point(18, 270);
            this.chkActiva.Name = "chkActiva";
            this.chkActiva.Size = new System.Drawing.Size(179, 19);
            this.chkActiva.TabIndex = 7;
            this.chkActiva.Text = "Empresa Activa en el Sistema";
            // 
            // lblLogo
            // 
            this.lblLogo.AutoSize = true;
            this.lblLogo.Location = new System.Drawing.Point(470, 20);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(235, 15);
            this.lblLogo.TabIndex = 11;
            this.lblLogo.Text = "Logotipo Institucional (Recibos / Reportes):";
            // 
            // picLogo
            // 
            this.picLogo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picLogo.Location = new System.Drawing.Point(470, 42);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(180, 140);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 12;
            this.picLogo.TabStop = false;
            // 
            // btnCargarLogo
            // 
            this.btnCargarLogo.Location = new System.Drawing.Point(470, 190);
            this.btnCargarLogo.Name = "btnCargarLogo";
            this.btnCargarLogo.Size = new System.Drawing.Size(86, 28);
            this.btnCargarLogo.TabIndex = 8;
            this.btnCargarLogo.Text = "Cargar...";
            this.btnCargarLogo.Click += new System.EventHandler(this.btnCargarLogo_Click);
            this.btnCargarLogo.BackColor = System.Drawing.Color.White;
            this.btnCargarLogo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCargarLogo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnCargarLogo.FlatAppearance.BorderSize = 1;
            this.btnCargarLogo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCargarLogo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCargarLogo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnCargarLogo.UseVisualStyleBackColor = false;
            // 
            // btnQuitarLogo
            // 
            this.btnQuitarLogo.Location = new System.Drawing.Point(564, 190);
            this.btnQuitarLogo.Name = "btnQuitarLogo";
            this.btnQuitarLogo.Size = new System.Drawing.Size(86, 28);
            this.btnQuitarLogo.TabIndex = 9;
            this.btnQuitarLogo.Text = "Quitar";
            this.btnQuitarLogo.Click += new System.EventHandler(this.btnQuitarLogo_Click);
            this.btnQuitarLogo.BackColor = System.Drawing.Color.White;
            this.btnQuitarLogo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuitarLogo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnQuitarLogo.FlatAppearance.BorderSize = 1;
            this.btnQuitarLogo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuitarLogo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnQuitarLogo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnQuitarLogo.UseVisualStyleBackColor = false;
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
            this.tabPatronales.Location = new System.Drawing.Point(4, 24);
            this.tabPatronales.Name = "tabPatronales";
            this.tabPatronales.Padding = new System.Windows.Forms.Padding(15);
            this.tabPatronales.Size = new System.Drawing.Size(668, 408);
            this.tabPatronales.TabIndex = 1;
            this.tabPatronales.Text = "2. IMSS y Domicilio";
            // 
            // lblRegistroPatronal
            // 
            this.lblRegistroPatronal.AutoSize = true;
            this.lblRegistroPatronal.Location = new System.Drawing.Point(18, 20);
            this.lblRegistroPatronal.Name = "lblRegistroPatronal";
            this.lblRegistroPatronal.Size = new System.Drawing.Size(129, 15);
            this.lblRegistroPatronal.TabIndex = 11;
            this.lblRegistroPatronal.Text = "Registro Patronal IMSS:";
            // 
            // txtRegistroPatronal
            // 
            this.txtRegistroPatronal.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtRegistroPatronal.Location = new System.Drawing.Point(18, 39);
            this.txtRegistroPatronal.MaxLength = 20;
            this.txtRegistroPatronal.Name = "txtRegistroPatronal";
            this.txtRegistroPatronal.Size = new System.Drawing.Size(200, 23);
            this.txtRegistroPatronal.TabIndex = 0;
            // 
            // lblRiesgoPuesto
            // 
            this.lblRiesgoPuesto.AutoSize = true;
            this.lblRiesgoPuesto.Location = new System.Drawing.Point(235, 20);
            this.lblRiesgoPuesto.Name = "lblRiesgoPuesto";
            this.lblRiesgoPuesto.Size = new System.Drawing.Size(154, 15);
            this.lblRiesgoPuesto.TabIndex = 12;
            this.lblRiesgoPuesto.Text = "Clase Riesgo de Puesto SAT:";
            // 
            // cmbRiesgoPuesto
            // 
            this.cmbRiesgoPuesto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRiesgoPuesto.Location = new System.Drawing.Point(235, 39);
            this.cmbRiesgoPuesto.Name = "cmbRiesgoPuesto";
            this.cmbRiesgoPuesto.Size = new System.Drawing.Size(250, 23);
            this.cmbRiesgoPuesto.TabIndex = 1;
            // 
            // lblPrimaRiesgo
            // 
            this.lblPrimaRiesgo.AutoSize = true;
            this.lblPrimaRiesgo.Location = new System.Drawing.Point(500, 20);
            this.lblPrimaRiesgo.Name = "lblPrimaRiesgo";
            this.lblPrimaRiesgo.Size = new System.Drawing.Size(100, 15);
            this.lblPrimaRiesgo.TabIndex = 13;
            this.lblPrimaRiesgo.Text = "Prima Riesgo (%):";
            // 
            // nudPrimaRiesgo
            // 
            this.nudPrimaRiesgo.DecimalPlaces = 5;
            this.nudPrimaRiesgo.Increment = new decimal(new int[] {
            100,
            0,
            0,
            327680});
            this.nudPrimaRiesgo.Location = new System.Drawing.Point(500, 39);
            this.nudPrimaRiesgo.Maximum = new decimal(new int[] {
            1500000,
            0,
            0,
            327680});
            this.nudPrimaRiesgo.Minimum = new decimal(new int[] {
            50000,
            0,
            0,
            327680});
            this.nudPrimaRiesgo.Name = "nudPrimaRiesgo";
            this.nudPrimaRiesgo.Size = new System.Drawing.Size(130, 23);
            this.nudPrimaRiesgo.TabIndex = 2;
            this.nudPrimaRiesgo.Value = new decimal(new int[] {
            50000,
            0,
            0,
            327680});
            // 
            // lblCodigoPostal
            // 
            this.lblCodigoPostal.AutoSize = true;
            this.lblCodigoPostal.Location = new System.Drawing.Point(18, 72);
            this.lblCodigoPostal.Name = "lblCodigoPostal";
            this.lblCodigoPostal.Size = new System.Drawing.Size(124, 15);
            this.lblCodigoPostal.TabIndex = 14;
            this.lblCodigoPostal.Text = "Código Postal Fiscal *:";
            // 
            // txtCodigoPostal
            // 
            this.txtCodigoPostal.Location = new System.Drawing.Point(18, 91);
            this.txtCodigoPostal.MaxLength = 5;
            this.txtCodigoPostal.Name = "txtCodigoPostal";
            this.txtCodigoPostal.Size = new System.Drawing.Size(140, 23);
            this.txtCodigoPostal.TabIndex = 3;
            this.txtCodigoPostal.Leave += new System.EventHandler(this.txtCodigoPostal_Leave);
            // 
            // lblLugarExpedicion
            // 
            this.lblLugarExpedicion.AutoSize = true;
            this.lblLugarExpedicion.Location = new System.Drawing.Point(175, 72);
            this.lblLugarExpedicion.Name = "lblLugarExpedicion";
            this.lblLugarExpedicion.Size = new System.Drawing.Size(140, 15);
            this.lblLugarExpedicion.TabIndex = 15;
            this.lblLugarExpedicion.Text = "Lugar Expedición (C.P.) *:";
            // 
            // txtLugarExpedicion
            // 
            this.txtLugarExpedicion.Location = new System.Drawing.Point(175, 91);
            this.txtLugarExpedicion.MaxLength = 5;
            this.txtLugarExpedicion.Name = "txtLugarExpedicion";
            this.txtLugarExpedicion.Size = new System.Drawing.Size(155, 23);
            this.txtLugarExpedicion.TabIndex = 4;
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Location = new System.Drawing.Point(345, 72);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(115, 15);
            this.lblEstado.TabIndex = 16;
            this.lblEstado.Text = "Entidad Federativa *:";
            // 
            // cmbEstado
            // 
            this.cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstado.Location = new System.Drawing.Point(345, 91);
            this.cmbEstado.Name = "cmbEstado";
            this.cmbEstado.Size = new System.Drawing.Size(285, 23);
            this.cmbEstado.TabIndex = 5;
            // 
            // lblMunicipio
            // 
            this.lblMunicipio.AutoSize = true;
            this.lblMunicipio.Location = new System.Drawing.Point(18, 124);
            this.lblMunicipio.Name = "lblMunicipio";
            this.lblMunicipio.Size = new System.Drawing.Size(117, 15);
            this.lblMunicipio.TabIndex = 17;
            this.lblMunicipio.Text = "Municipio / Alcaldía:";
            // 
            // txtMunicipio
            // 
            this.txtMunicipio.Location = new System.Drawing.Point(18, 143);
            this.txtMunicipio.MaxLength = 120;
            this.txtMunicipio.Name = "txtMunicipio";
            this.txtMunicipio.Size = new System.Drawing.Size(295, 23);
            this.txtMunicipio.TabIndex = 6;
            // 
            // lblColonia
            // 
            this.lblColonia.AutoSize = true;
            this.lblColonia.Location = new System.Drawing.Point(330, 124);
            this.lblColonia.Name = "lblColonia";
            this.lblColonia.Size = new System.Drawing.Size(51, 15);
            this.lblColonia.TabIndex = 18;
            this.lblColonia.Text = "Colonia:";
            // 
            // txtColonia
            // 
            this.txtColonia.Location = new System.Drawing.Point(330, 143);
            this.txtColonia.MaxLength = 120;
            this.txtColonia.Name = "txtColonia";
            this.txtColonia.Size = new System.Drawing.Size(300, 23);
            this.txtColonia.TabIndex = 7;
            // 
            // lblCalle
            // 
            this.lblCalle.AutoSize = true;
            this.lblCalle.Location = new System.Drawing.Point(18, 176);
            this.lblCalle.Name = "lblCalle";
            this.lblCalle.Size = new System.Drawing.Size(36, 15);
            this.lblCalle.TabIndex = 19;
            this.lblCalle.Text = "Calle:";
            // 
            // txtCalle
            // 
            this.txtCalle.Location = new System.Drawing.Point(18, 195);
            this.txtCalle.MaxLength = 150;
            this.txtCalle.Name = "txtCalle";
            this.txtCalle.Size = new System.Drawing.Size(390, 23);
            this.txtCalle.TabIndex = 8;
            // 
            // lblNumExt
            // 
            this.lblNumExt.AutoSize = true;
            this.lblNumExt.Location = new System.Drawing.Point(425, 176);
            this.lblNumExt.Name = "lblNumExt";
            this.lblNumExt.Size = new System.Drawing.Size(47, 15);
            this.lblNumExt.TabIndex = 20;
            this.lblNumExt.Text = "No. Ext:";
            // 
            // txtNumExt
            // 
            this.txtNumExt.Location = new System.Drawing.Point(425, 195);
            this.txtNumExt.MaxLength = 30;
            this.txtNumExt.Name = "txtNumExt";
            this.txtNumExt.Size = new System.Drawing.Size(95, 23);
            this.txtNumExt.TabIndex = 9;
            // 
            // lblNumInt
            // 
            this.lblNumInt.AutoSize = true;
            this.lblNumInt.Location = new System.Drawing.Point(535, 176);
            this.lblNumInt.Name = "lblNumInt";
            this.lblNumInt.Size = new System.Drawing.Size(46, 15);
            this.lblNumInt.TabIndex = 21;
            this.lblNumInt.Text = "No. Int:";
            // 
            // txtNumInt
            // 
            this.txtNumInt.Location = new System.Drawing.Point(535, 195);
            this.txtNumInt.MaxLength = 30;
            this.txtNumInt.Name = "txtNumInt";
            this.txtNumInt.Size = new System.Drawing.Size(95, 23);
            this.txtNumInt.TabIndex = 10;
            // 
            // tabNomina
            // 
            this.tabNomina.BackColor = System.Drawing.Color.White;
            this.tabNomina.Controls.Add(this.dgvPeriodicidades);
            this.tabNomina.Controls.Add(this.pnlPeriodicidad);
            this.tabNomina.Location = new System.Drawing.Point(4, 24);
            this.tabNomina.Name = "tabNomina";
            this.tabNomina.Padding = new System.Windows.Forms.Padding(15);
            this.tabNomina.Size = new System.Drawing.Size(668, 408);
            this.tabNomina.TabIndex = 2;
            this.tabNomina.Text = "3. Periodicidades de Pago";
            // 
            // dgvPeriodicidades
            // 
            this.dgvPeriodicidades.AllowUserToAddRows = false;
            this.dgvPeriodicidades.AllowUserToDeleteRows = false;
            this.dgvPeriodicidades.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPeriodicidades.Location = new System.Drawing.Point(15, 72);
            this.dgvPeriodicidades.Name = "dgvPeriodicidades";
            this.dgvPeriodicidades.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPeriodicidades.Size = new System.Drawing.Size(638, 321);
            this.dgvPeriodicidades.TabIndex = 1;
            this.dgvPeriodicidades.AllowUserToResizeRows = false;
            this.dgvPeriodicidades.BackgroundColor = System.Drawing.Color.White;
            this.dgvPeriodicidades.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvPeriodicidades.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvPeriodicidades.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvPeriodicidades.ColumnHeadersHeight = 34;
            this.dgvPeriodicidades.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvPeriodicidades.EnableHeadersVisualStyles = false;
            this.dgvPeriodicidades.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvPeriodicidades.RowHeadersVisible = false;
            this.dgvPeriodicidades.RowTemplate.Height = 28;
            this.dgvPeriodicidades.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvPeriodicidades.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvPeriodicidades.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvPeriodicidades.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvPeriodicidades.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvPeriodicidades.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvPeriodicidades.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dgvPeriodicidades.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvPeriodicidades.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.dgvPeriodicidades.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvPeriodicidades.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.dgvPeriodicidades.AutoGenerateColumns = false;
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
            this.colPeriodicidadSat.DataPropertyName = "ClavePeriodicidad";
            this.colPeriodicidadSat.HeaderText = "SAT";
            this.colPeriodicidadSat.Name = "colPeriodicidadSat";
            this.colPeriodicidadSat.ReadOnly = true;
            this.colPeriodicidadSat.Width = 45;
            this.colPeriodicidadDescripcion.DataPropertyName = "Descripcion";
            this.colPeriodicidadDescripcion.HeaderText = "Descripción";
            this.colPeriodicidadDescripcion.Name = "colPeriodicidadDescripcion";
            this.colPeriodicidadDescripcion.Width = 110;
            this.colSeptimoDia.DataPropertyName = "CalculaSeptimoDia";
            this.colSeptimoDia.HeaderText = "7° Día";
            this.colSeptimoDia.Name = "colSeptimoDia";
            this.colSeptimoDia.Width = 50;
            this.colDiaInicio.DataPropertyName = "DiaInicio";
            this.colDiaInicio.DisplayMember = "Nombre";
            this.colDiaInicio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colDiaInicio.HeaderText = "Inicio";
            this.colDiaInicio.Name = "colDiaInicio";
            this.colDiaInicio.ValueMember = "Valor";
            this.colDiaInicio.Width = 90;
            this.colDiaFin.DataPropertyName = "DiaFin";
            this.colDiaFin.DisplayMember = "Nombre";
            this.colDiaFin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colDiaFin.HeaderText = "Corte";
            this.colDiaFin.Name = "colDiaFin";
            this.colDiaFin.ValueMember = "Valor";
            this.colDiaFin.Width = 90;
            this.colDiaPago.DataPropertyName = "DiaPago";
            this.colDiaPago.DisplayMember = "Nombre";
            this.colDiaPago.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colDiaPago.HeaderText = "Pago";
            this.colDiaPago.Name = "colDiaPago";
            this.colDiaPago.ValueMember = "Valor";
            this.colDiaPago.Width = 90;
            this.colDiaDescanso.DataPropertyName = "DiaDescanso";
            this.colDiaDescanso.DisplayMember = "Nombre";
            this.colDiaDescanso.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colDiaDescanso.HeaderText = "Descanso";
            this.colDiaDescanso.Name = "colDiaDescanso";
            this.colDiaDescanso.ValueMember = "Valor";
            this.colDiaDescanso.Width = 90;
            this.colTrabajaDomingo.DataPropertyName = "TrabajaDomingo";
            this.colTrabajaDomingo.HeaderText = "Lab. Dom";
            this.colTrabajaDomingo.Name = "colTrabajaDomingo";
            this.colTrabajaDomingo.Width = 60;
            this.colPrimaDominical.DataPropertyName = "PorcentajePrimaDominical";
            this.colPrimaDominical.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colPrimaDominical.DefaultCellStyle.Format = "N2";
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
            this.pnlPeriodicidad.Location = new System.Drawing.Point(15, 15);
            this.pnlPeriodicidad.Name = "pnlPeriodicidad";
            this.pnlPeriodicidad.Size = new System.Drawing.Size(638, 57);
            this.pnlPeriodicidad.TabIndex = 0;
            // 
            // lblPeriodicidad
            // 
            this.lblPeriodicidad.AutoSize = true;
            this.lblPeriodicidad.Location = new System.Drawing.Point(3, 0);
            this.lblPeriodicidad.Name = "lblPeriodicidad";
            this.lblPeriodicidad.Size = new System.Drawing.Size(154, 15);
            this.lblPeriodicidad.TabIndex = 3;
            this.lblPeriodicidad.Text = "Periodicidad SAT a habilitar:";
            // 
            // cmbPeriodicidadAgregar
            // 
            this.cmbPeriodicidadAgregar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPeriodicidadAgregar.Location = new System.Drawing.Point(3, 19);
            this.cmbPeriodicidadAgregar.Name = "cmbPeriodicidadAgregar";
            this.cmbPeriodicidadAgregar.Size = new System.Drawing.Size(260, 23);
            this.cmbPeriodicidadAgregar.TabIndex = 0;
            // 
            // btnAgregarPeriodicidad
            // 
            this.btnAgregarPeriodicidad.Location = new System.Drawing.Point(275, 18);
            this.btnAgregarPeriodicidad.Name = "btnAgregarPeriodicidad";
            this.btnAgregarPeriodicidad.Size = new System.Drawing.Size(95, 27);
            this.btnAgregarPeriodicidad.TabIndex = 1;
            this.btnAgregarPeriodicidad.Text = "+ Agregar";
            this.btnAgregarPeriodicidad.Click += new System.EventHandler(this.btnAgregarPeriodicidad_Click);
            this.btnAgregarPeriodicidad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnAgregarPeriodicidad.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAgregarPeriodicidad.FlatAppearance.BorderSize = 0;
            this.btnAgregarPeriodicidad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregarPeriodicidad.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnAgregarPeriodicidad.ForeColor = System.Drawing.Color.White;
            this.btnAgregarPeriodicidad.UseVisualStyleBackColor = false;
            // 
            // btnQuitarPeriodicidad
            // 
            this.btnQuitarPeriodicidad.Location = new System.Drawing.Point(380, 18);
            this.btnQuitarPeriodicidad.Name = "btnQuitarPeriodicidad";
            this.btnQuitarPeriodicidad.Size = new System.Drawing.Size(95, 27);
            this.btnQuitarPeriodicidad.TabIndex = 2;
            this.btnQuitarPeriodicidad.Text = "- Quitar";
            this.btnQuitarPeriodicidad.Click += new System.EventHandler(this.btnQuitarPeriodicidad_Click);
            this.btnQuitarPeriodicidad.BackColor = System.Drawing.Color.White;
            this.btnQuitarPeriodicidad.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuitarPeriodicidad.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnQuitarPeriodicidad.FlatAppearance.BorderSize = 1;
            this.btnQuitarPeriodicidad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuitarPeriodicidad.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnQuitarPeriodicidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnQuitarPeriodicidad.UseVisualStyleBackColor = false;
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
            this.tabCsd.Location = new System.Drawing.Point(4, 24);
            this.tabCsd.Name = "tabCsd";
            this.tabCsd.Padding = new System.Windows.Forms.Padding(15);
            this.tabCsd.Size = new System.Drawing.Size(668, 408);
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
            this.lblCsdEstado.Size = new System.Drawing.Size(149, 17);
            this.lblCsdEstado.TabIndex = 5;
            this.lblCsdEstado.Text = "Sin certificado cargado";
            // 
            // lblCer
            // 
            this.lblCer.AutoSize = true;
            this.lblCer.Location = new System.Drawing.Point(18, 60);
            this.lblCer.Name = "lblCer";
            this.lblCer.Size = new System.Drawing.Size(142, 15);
            this.lblCer.TabIndex = 6;
            this.lblCer.Text = "Archivo Certificado (.cer):";
            // 
            // txtRutaCer
            // 
            this.txtRutaCer.Location = new System.Drawing.Point(18, 80);
            this.txtRutaCer.Name = "txtRutaCer";
            this.txtRutaCer.ReadOnly = true;
            this.txtRutaCer.Size = new System.Drawing.Size(440, 23);
            this.txtRutaCer.TabIndex = 0;
            // 
            // btnBuscarCer
            // 
            this.btnBuscarCer.Location = new System.Drawing.Point(468, 79);
            this.btnBuscarCer.Name = "btnBuscarCer";
            this.btnBuscarCer.Size = new System.Drawing.Size(100, 27);
            this.btnBuscarCer.TabIndex = 1;
            this.btnBuscarCer.Text = "Examinar...";
            this.btnBuscarCer.Click += new System.EventHandler(this.btnBuscarCer_Click);
            this.btnBuscarCer.BackColor = System.Drawing.Color.White;
            this.btnBuscarCer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBuscarCer.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnBuscarCer.FlatAppearance.BorderSize = 1;
            this.btnBuscarCer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscarCer.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnBuscarCer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnBuscarCer.UseVisualStyleBackColor = false;
            // 
            // lblKey
            // 
            this.lblKey.AutoSize = true;
            this.lblKey.Location = new System.Drawing.Point(18, 120);
            this.lblKey.Name = "lblKey";
            this.lblKey.Size = new System.Drawing.Size(155, 15);
            this.lblKey.TabIndex = 7;
            this.lblKey.Text = "Archivo Llave Privada (.key):";
            // 
            // txtRutaKey
            // 
            this.txtRutaKey.Location = new System.Drawing.Point(18, 140);
            this.txtRutaKey.Name = "txtRutaKey";
            this.txtRutaKey.ReadOnly = true;
            this.txtRutaKey.Size = new System.Drawing.Size(440, 23);
            this.txtRutaKey.TabIndex = 2;
            // 
            // btnBuscarKey
            // 
            this.btnBuscarKey.Location = new System.Drawing.Point(468, 139);
            this.btnBuscarKey.Name = "btnBuscarKey";
            this.btnBuscarKey.Size = new System.Drawing.Size(100, 27);
            this.btnBuscarKey.TabIndex = 3;
            this.btnBuscarKey.Text = "Examinar...";
            this.btnBuscarKey.Click += new System.EventHandler(this.btnBuscarKey_Click);
            this.btnBuscarKey.BackColor = System.Drawing.Color.White;
            this.btnBuscarKey.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBuscarKey.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnBuscarKey.FlatAppearance.BorderSize = 1;
            this.btnBuscarKey.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscarKey.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnBuscarKey.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnBuscarKey.UseVisualStyleBackColor = false;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(18, 180);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(202, 15);
            this.lblPassword.TabIndex = 8;
            this.lblPassword.Text = "Contraseña de la Llave Privada (.key):";
            // 
            // txtPasswordKey
            // 
            this.txtPasswordKey.Location = new System.Drawing.Point(18, 200);
            this.txtPasswordKey.Name = "txtPasswordKey";
            this.txtPasswordKey.PasswordChar = '●';
            this.txtPasswordKey.Size = new System.Drawing.Size(260, 23);
            this.txtPasswordKey.TabIndex = 4;
            // 
            // FrmCatEmpresa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1080, 566);
            this.Controls.Add(this.splMain);
            this.Controls.Add(this.pnlToolbar);
            this.Controls.Add(this.pnlEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FrmCatEmpresa";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "NomiMex - Catálogo de Empresas";
            this.Load += new System.EventHandler(this.FrmCatEmpresa_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errValidacion)).EndInit();
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            this.splMain.Panel1.ResumeLayout(false);
            this.splMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splMain)).EndInit();
            this.splMain.ResumeLayout(false);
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

        private System.Windows.Forms.ErrorProvider errValidacion;
        private System.Windows.Forms.Panel pnlEncabezado;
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
        private System.Windows.Forms.SplitContainer splMain;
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
        private System.Windows.Forms.Panel pnlLineaEncabezado;
    }
}
