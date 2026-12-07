namespace NomiMex.Presentacion.Formularios
{
    partial class FrmCatEmpleados
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TabPage tabIncidenciasFijas;
        private System.Windows.Forms.CheckBox chkCalculaIMSS;
        private System.Windows.Forms.CheckBox chkRetieneISR;
        private System.Windows.Forms.CheckBox chkAplicaSubsidio;
        private System.Windows.Forms.Label lblConceptosBase;
        private System.Windows.Forms.TabControl tabConceptos;
        private System.Windows.Forms.TabPage tabPercepcionesFijas;
        private System.Windows.Forms.TabPage tabDeduccionesFijas;
        private System.Windows.Forms.DataGridView dgvIncidenciasFijas;
        private System.Windows.Forms.DataGridView dgvDeduccionesFijas;
        private System.Windows.Forms.ComboBox cmbConceptoFijo;
        private System.Windows.Forms.NumericUpDown nudCantidadFija;
        private System.Windows.Forms.TextBox txtObservacionesFija;
        private System.Windows.Forms.CheckBox chkActivaFija;
        private System.Windows.Forms.Button btnGuardarFija;
        private System.Windows.Forms.Button btnDesactivarFija;
        private System.Windows.Forms.Button btnNuevaFija;
        private System.Windows.Forms.Label lblConceptoFijo;
        private System.Windows.Forms.Label lblCantidadFija;
        private System.Windows.Forms.Label lblObsFija;
        private System.Windows.Forms.Button btnCatalogoSAT;

        // Nueva pestaña de Procesos del Empleado
        private System.Windows.Forms.TabPage tabProcesos;
        private System.Windows.Forms.GroupBox grpPrestaciones;
        private System.Windows.Forms.GroupBox grpSeparacion;
        private System.Windows.Forms.Label lblDescPrestaciones;
        private System.Windows.Forms.Label lblDescSeparacion;
        private System.Windows.Forms.GroupBox grpSituacion;
        private System.Windows.Forms.Label lblSituacion;
        private System.Windows.Forms.Button btnVacaciones;
        private System.Windows.Forms.Button btnAguinaldo;
        private System.Windows.Forms.Button btnCreditos;
        private System.Windows.Forms.Button btnBajaFiniquito;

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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlLineaEncabezado = new System.Windows.Forms.Panel();
            this.components = new System.ComponentModel.Container();
            this.errValidacion = new System.Windows.Forms.ErrorProvider(this.components);
            this.tabEmpleado = new System.Windows.Forms.TabControl();
            this.tabGenerales = new System.Windows.Forms.TabPage();
            this.txtNacionalidad = new System.Windows.Forms.TextBox();
            this.lblNacionalidad = new System.Windows.Forms.Label();
            this.cmbEstadoCivil = new System.Windows.Forms.ComboBox();
            this.lblEstadoCivil = new System.Windows.Forms.Label();
            this.cmbSexo = new System.Windows.Forms.ComboBox();
            this.lblSexo = new System.Windows.Forms.Label();
            this.dtpFechaNacimiento = new System.Windows.Forms.DateTimePicker();
            this.lblFechaNacimiento = new System.Windows.Forms.Label();
            this.dtpFechaIngreso = new System.Windows.Forms.DateTimePicker();
            this.lblFechaIngreso = new System.Windows.Forms.Label();
            this.txtApellidoMaterno = new System.Windows.Forms.TextBox();
            this.lblApellidoMaterno = new System.Windows.Forms.Label();
            this.txtApellidoPaterno = new System.Windows.Forms.TextBox();
            this.lblApellidoPaterno = new System.Windows.Forms.Label();
            this.txtNombres = new System.Windows.Forms.TextBox();
            this.lblNombres = new System.Windows.Forms.Label();
            this.cmbEstatus = new System.Windows.Forms.ComboBox();
            this.lblEstatus = new System.Windows.Forms.Label();
            this.txtNumeroEmpleado = new System.Windows.Forms.TextBox();
            this.lblNumeroEmpleado = new System.Windows.Forms.Label();
            this.lblEmpresaActual = new System.Windows.Forms.Label();
            this.lblEmpresa = new System.Windows.Forms.Label();
            this.tabFiscales = new System.Windows.Forms.TabPage();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.cmbEstadoFiscal = new System.Windows.Forms.ComboBox();
            this.lblEstadoFiscal = new System.Windows.Forms.Label();
            this.txtCodigoPostal = new System.Windows.Forms.TextBox();
            this.lblCodigoPostal = new System.Windows.Forms.Label();
            this.cmbRegimenFiscal = new System.Windows.Forms.ComboBox();
            this.lblRegimenFiscal = new System.Windows.Forms.Label();
            this.txtCURP = new System.Windows.Forms.TextBox();
            this.lblCURP = new System.Windows.Forms.Label();
            this.txtRFC = new System.Windows.Forms.TextBox();
            this.lblRFC = new System.Windows.Forms.Label();
            this.tabIMSS = new System.Windows.Forms.TabPage();
            this.chkCalculaIMSS = new System.Windows.Forms.CheckBox();
            this.chkRetieneISR = new System.Windows.Forms.CheckBox();
            this.chkAplicaSubsidio = new System.Windows.Forms.CheckBox();
            this.lblConceptosBase = new System.Windows.Forms.Label();
            this.txtCLABE = new System.Windows.Forms.TextBox();
            this.lblCLABE = new System.Windows.Forms.Label();
            this.cmbBanco = new System.Windows.Forms.ComboBox();
            this.lblBanco = new System.Windows.Forms.Label();
            this.cmbFormaPago = new System.Windows.Forms.ComboBox();
            this.lblFormaPago = new System.Windows.Forms.Label();
            this.lblFactor = new System.Windows.Forms.Label();
            this.btnCalcularSDI = new System.Windows.Forms.Button();
            this.txtSBC = new System.Windows.Forms.TextBox();
            this.lblSBC = new System.Windows.Forms.Label();
            this.txtSDI = new System.Windows.Forms.TextBox();
            this.lblSDI = new System.Windows.Forms.Label();
            this.cmbRiesgo = new System.Windows.Forms.ComboBox();
            this.lblRiesgo = new System.Windows.Forms.Label();
            this.txtSalarioDiario = new System.Windows.Forms.TextBox();
            this.lblSalarioDiario = new System.Windows.Forms.Label();
            this.txtNSS = new System.Windows.Forms.TextBox();
            this.lblNSS = new System.Windows.Forms.Label();
            this.tabContrato = new System.Windows.Forms.TabPage();
            this.cmbTurno = new System.Windows.Forms.ComboBox();
            this.lblTurno = new System.Windows.Forms.Label();
            this.btnCatalogoTurnos = new System.Windows.Forms.Button();
            this.cmbPuesto = new System.Windows.Forms.ComboBox();
            this.lblPuesto = new System.Windows.Forms.Label();
            this.cmbDepartamento = new System.Windows.Forms.ComboBox();
            this.cmbCentroCosto = new System.Windows.Forms.ComboBox();
            this.lblCentroCosto = new System.Windows.Forms.Label();
            this.lblDepartamento = new System.Windows.Forms.Label();
            this.dtpFechaInicioContrato = new System.Windows.Forms.DateTimePicker();
            this.lblFechaInicioContrato = new System.Windows.Forms.Label();
            this.cmbZonaSMG = new System.Windows.Forms.ComboBox();
            this.cmbDiasSemana = new System.Windows.Forms.ComboBox();
            this.lblDiasSemana = new System.Windows.Forms.Label();
            this.btnDiasJornada = new System.Windows.Forms.Button();
            this.lblZonaSMG = new System.Windows.Forms.Label();
            this.cmbTipoPeriodo = new System.Windows.Forms.ComboBox();
            this.lblTipoPeriodo = new System.Windows.Forms.Label();
            this.cmbTipoJornada = new System.Windows.Forms.ComboBox();
            this.lblTipoJornada = new System.Windows.Forms.Label();
            this.cmbTipoRegimen = new System.Windows.Forms.ComboBox();
            this.lblTipoRegimen = new System.Windows.Forms.Label();
            this.cmbTipoContrato = new System.Windows.Forms.ComboBox();
            this.lblTipoContrato = new System.Windows.Forms.Label();
            this.tabIncidenciasFijas = new System.Windows.Forms.TabPage();
            this.tabConceptos = new System.Windows.Forms.TabControl();
            this.tabPercepcionesFijas = new System.Windows.Forms.TabPage();
            this.dgvIncidenciasFijas = new System.Windows.Forms.DataGridView();
            this.colPercFijaConcepto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPercFijaCantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPercFijaTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPercFijaActiva = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.tabDeduccionesFijas = new System.Windows.Forms.TabPage();
            this.dgvDeduccionesFijas = new System.Windows.Forms.DataGridView();
            this.colDedFijaConcepto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDedFijaCantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDedFijaTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDedFijaActiva = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.btnCatalogoSAT = new System.Windows.Forms.Button();
            this.cmbConceptoFijo = new System.Windows.Forms.ComboBox();
            this.nudCantidadFija = new System.Windows.Forms.NumericUpDown();
            this.txtObservacionesFija = new System.Windows.Forms.TextBox();
            this.chkActivaFija = new System.Windows.Forms.CheckBox();
            this.btnGuardarFija = new System.Windows.Forms.Button();
            this.btnDesactivarFija = new System.Windows.Forms.Button();
            this.btnNuevaFija = new System.Windows.Forms.Button();
            this.lblConceptoFijo = new System.Windows.Forms.Label();
            this.lblCantidadFija = new System.Windows.Forms.Label();
            this.lblObsFija = new System.Windows.Forms.Label();
            this.tabProcesos = new System.Windows.Forms.TabPage();
            this.grpPrestaciones = new System.Windows.Forms.GroupBox();
            this.lblDescPrestaciones = new System.Windows.Forms.Label();
            this.btnVacaciones = new System.Windows.Forms.Button();
            this.btnAguinaldo = new System.Windows.Forms.Button();
            this.btnCreditos = new System.Windows.Forms.Button();
            this.grpSeparacion = new System.Windows.Forms.GroupBox();
            this.lblDescSeparacion = new System.Windows.Forms.Label();
            this.grpSituacion = new System.Windows.Forms.GroupBox();
            this.lblSituacion = new System.Windows.Forms.Label();
            this.btnBajaFiniquito = new System.Windows.Forms.Button();
            this.pnlBotones = new System.Windows.Forms.Panel();
            this.lblModo = new System.Windows.Forms.Label();
            this.lblObligatorios = new System.Windows.Forms.Label();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.pnlLista = new System.Windows.Forms.Panel();
            this.dgvEmpleados = new System.Windows.Forms.DataGridView();
            this.colNumeroEmpleado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNombreCompleto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmpresa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPuesto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlBusqueda = new System.Windows.Forms.Panel();
            this.lblConteo = new System.Windows.Forms.Label();
            this.lblEmpresaFiltro = new System.Windows.Forms.Label();
            this.lblFiltroEmpresa = new System.Windows.Forms.Label();
            this.chkSoloActivos = new System.Windows.Forms.CheckBox();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.tabEmpleado.SuspendLayout();
            this.tabGenerales.SuspendLayout();
            this.tabFiscales.SuspendLayout();
            this.tabIMSS.SuspendLayout();
            this.tabContrato.SuspendLayout();
            this.tabIncidenciasFijas.SuspendLayout();
            this.tabConceptos.SuspendLayout();
            this.tabPercepcionesFijas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIncidenciasFijas)).BeginInit();
            this.tabDeduccionesFijas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDeduccionesFijas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidadFija)).BeginInit();
            this.tabProcesos.SuspendLayout();
            this.grpPrestaciones.SuspendLayout();
            this.grpSeparacion.SuspendLayout();
            this.grpSituacion.SuspendLayout();
            this.pnlBotones.SuspendLayout();
            this.pnlLista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmpleados)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errValidacion)).BeginInit();
            this.pnlBusqueda.SuspendLayout();
            this.pnlEncabezado.SuspendLayout();
            this.SuspendLayout();
            // 
            // errValidacion
            // 
            this.errValidacion.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errValidacion.ContainerControl = this;
            // 
            // tabEmpleado
            // 
            this.tabEmpleado.Controls.Add(this.tabGenerales);
            this.tabEmpleado.Controls.Add(this.tabFiscales);
            this.tabEmpleado.Controls.Add(this.tabIMSS);
            this.tabEmpleado.Controls.Add(this.tabContrato);
            this.tabEmpleado.Controls.Add(this.tabIncidenciasFijas);
            this.tabEmpleado.Controls.Add(this.tabProcesos);
            this.tabEmpleado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabEmpleado.Location = new System.Drawing.Point(0, 314);
            this.tabEmpleado.Name = "tabEmpleado";
            this.tabEmpleado.SelectedIndex = 0;
            this.tabEmpleado.Size = new System.Drawing.Size(1050, 328);
            this.tabEmpleado.TabIndex = 2;
            // 
            // tabGenerales
            // 
            this.tabGenerales.AutoScroll = true;
            this.tabGenerales.BackColor = System.Drawing.Color.White;
            this.tabGenerales.Controls.Add(this.txtNacionalidad);
            this.tabGenerales.Controls.Add(this.lblNacionalidad);
            this.tabGenerales.Controls.Add(this.cmbEstadoCivil);
            this.tabGenerales.Controls.Add(this.lblEstadoCivil);
            this.tabGenerales.Controls.Add(this.cmbSexo);
            this.tabGenerales.Controls.Add(this.lblSexo);
            this.tabGenerales.Controls.Add(this.dtpFechaNacimiento);
            this.tabGenerales.Controls.Add(this.lblFechaNacimiento);
            this.tabGenerales.Controls.Add(this.dtpFechaIngreso);
            this.tabGenerales.Controls.Add(this.lblFechaIngreso);
            this.tabGenerales.Controls.Add(this.txtApellidoMaterno);
            this.tabGenerales.Controls.Add(this.lblApellidoMaterno);
            this.tabGenerales.Controls.Add(this.txtApellidoPaterno);
            this.tabGenerales.Controls.Add(this.lblApellidoPaterno);
            this.tabGenerales.Controls.Add(this.txtNombres);
            this.tabGenerales.Controls.Add(this.lblNombres);
            this.tabGenerales.Controls.Add(this.cmbEstatus);
            this.tabGenerales.Controls.Add(this.lblEstatus);
            this.tabGenerales.Controls.Add(this.txtNumeroEmpleado);
            this.tabGenerales.Controls.Add(this.lblNumeroEmpleado);
            this.tabGenerales.Controls.Add(this.lblEmpresaActual);
            this.tabGenerales.Controls.Add(this.lblEmpresa);
            this.tabGenerales.Location = new System.Drawing.Point(4, 24);
            this.tabGenerales.Name = "tabGenerales";
            this.tabGenerales.Padding = new System.Windows.Forms.Padding(3);
            this.tabGenerales.Size = new System.Drawing.Size(1042, 300);
            this.tabGenerales.TabIndex = 0;
            this.tabGenerales.Text = "Datos generales";
            // 
            // txtNacionalidad
            // 
            this.txtNacionalidad.Location = new System.Drawing.Point(300, 197);
            this.txtNacionalidad.MaxLength = 50;
            this.txtNacionalidad.Name = "txtNacionalidad";
            this.txtNacionalidad.Size = new System.Drawing.Size(265, 23);
            this.txtNacionalidad.TabIndex = 20;
            // 
            // lblNacionalidad
            // 
            this.lblNacionalidad.AutoSize = true;
            this.lblNacionalidad.Location = new System.Drawing.Point(300, 177);
            this.lblNacionalidad.Name = "lblNacionalidad";
            this.lblNacionalidad.Size = new System.Drawing.Size(77, 15);
            this.lblNacionalidad.TabIndex = 19;
            this.lblNacionalidad.Text = "Nacionalidad";
            // 
            // cmbEstadoCivil
            // 
            this.cmbEstadoCivil.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstadoCivil.FormattingEnabled = true;
            this.cmbEstadoCivil.Location = new System.Drawing.Point(15, 197);
            this.cmbEstadoCivil.Name = "cmbEstadoCivil";
            this.cmbEstadoCivil.Size = new System.Drawing.Size(265, 23);
            this.cmbEstadoCivil.TabIndex = 18;
            // 
            // lblEstadoCivil
            // 
            this.lblEstadoCivil.AutoSize = true;
            this.lblEstadoCivil.Location = new System.Drawing.Point(15, 177);
            this.lblEstadoCivil.Name = "lblEstadoCivil";
            this.lblEstadoCivil.Size = new System.Drawing.Size(66, 15);
            this.lblEstadoCivil.TabIndex = 17;
            this.lblEstadoCivil.Text = "Estado civil";
            // 
            // cmbSexo
            // 
            this.cmbSexo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSexo.FormattingEnabled = true;
            this.cmbSexo.Location = new System.Drawing.Point(585, 142);
            this.cmbSexo.Name = "cmbSexo";
            this.cmbSexo.Size = new System.Drawing.Size(265, 23);
            this.cmbSexo.TabIndex = 16;
            this.cmbSexo.Validated += new System.EventHandler(this.ValidarCampoIdentidad);
            // 
            // lblSexo
            // 
            this.lblSexo.AutoSize = true;
            this.lblSexo.Location = new System.Drawing.Point(585, 122);
            this.lblSexo.Name = "lblSexo";
            this.lblSexo.Size = new System.Drawing.Size(31, 15);
            this.lblSexo.TabIndex = 15;
            this.lblSexo.Text = "Sexo";
            // 
            // dtpFechaNacimiento
            // 
            this.dtpFechaNacimiento.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaNacimiento.Location = new System.Drawing.Point(300, 142);
            this.dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            this.dtpFechaNacimiento.ShowCheckBox = true;
            this.dtpFechaNacimiento.Size = new System.Drawing.Size(265, 23);
            this.dtpFechaNacimiento.TabIndex = 14;
            this.dtpFechaNacimiento.Validated += new System.EventHandler(this.ValidarCampoIdentidad);
            // 
            // lblFechaNacimiento
            // 
            this.lblFechaNacimiento.AutoSize = true;
            this.lblFechaNacimiento.Location = new System.Drawing.Point(300, 122);
            this.lblFechaNacimiento.Name = "lblFechaNacimiento";
            this.lblFechaNacimiento.Size = new System.Drawing.Size(117, 15);
            this.lblFechaNacimiento.TabIndex = 13;
            this.lblFechaNacimiento.Text = "Fecha de nacimiento";
            // 
            // dtpFechaIngreso
            // 
            this.dtpFechaIngreso.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaIngreso.Location = new System.Drawing.Point(15, 142);
            this.dtpFechaIngreso.Name = "dtpFechaIngreso";
            this.dtpFechaIngreso.Size = new System.Drawing.Size(265, 23);
            this.dtpFechaIngreso.TabIndex = 12;
            // 
            // lblFechaIngreso
            // 
            this.lblFechaIngreso.AutoSize = true;
            this.lblFechaIngreso.Location = new System.Drawing.Point(15, 122);
            this.lblFechaIngreso.Name = "lblFechaIngreso";
            this.lblFechaIngreso.Size = new System.Drawing.Size(104, 15);
            this.lblFechaIngreso.TabIndex = 11;
            this.lblFechaIngreso.Text = "Fecha de ingreso *";
            // 
            // txtApellidoMaterno
            // 
            this.txtApellidoMaterno.Location = new System.Drawing.Point(585, 87);
            this.txtApellidoMaterno.MaxLength = 100;
            this.txtApellidoMaterno.Name = "txtApellidoMaterno";
            this.txtApellidoMaterno.Size = new System.Drawing.Size(265, 23);
            this.txtApellidoMaterno.TabIndex = 10;
            // 
            // lblApellidoMaterno
            // 
            this.lblApellidoMaterno.AutoSize = true;
            this.lblApellidoMaterno.Location = new System.Drawing.Point(585, 67);
            this.lblApellidoMaterno.Name = "lblApellidoMaterno";
            this.lblApellidoMaterno.Size = new System.Drawing.Size(99, 15);
            this.lblApellidoMaterno.TabIndex = 9;
            this.lblApellidoMaterno.Text = "Apellido materno";
            // 
            // txtApellidoPaterno
            // 
            this.txtApellidoPaterno.Location = new System.Drawing.Point(300, 87);
            this.txtApellidoPaterno.MaxLength = 100;
            this.txtApellidoPaterno.Name = "txtApellidoPaterno";
            this.txtApellidoPaterno.Size = new System.Drawing.Size(265, 23);
            this.txtApellidoPaterno.TabIndex = 8;
            // 
            // lblApellidoPaterno
            // 
            this.lblApellidoPaterno.AutoSize = true;
            this.lblApellidoPaterno.Location = new System.Drawing.Point(300, 67);
            this.lblApellidoPaterno.Name = "lblApellidoPaterno";
            this.lblApellidoPaterno.Size = new System.Drawing.Size(103, 15);
            this.lblApellidoPaterno.TabIndex = 7;
            this.lblApellidoPaterno.Text = "Apellido paterno *";
            // 
            // txtNombres
            // 
            this.txtNombres.Location = new System.Drawing.Point(15, 87);
            this.txtNombres.MaxLength = 100;
            this.txtNombres.Name = "txtNombres";
            this.txtNombres.Size = new System.Drawing.Size(265, 23);
            this.txtNombres.TabIndex = 6;
            // 
            // lblNombres
            // 
            this.lblNombres.AutoSize = true;
            this.lblNombres.Location = new System.Drawing.Point(15, 67);
            this.lblNombres.Name = "lblNombres";
            this.lblNombres.Size = new System.Drawing.Size(72, 15);
            this.lblNombres.TabIndex = 5;
            this.lblNombres.Text = "Nombre(s) *";
            // 
            // cmbEstatus
            // 
            this.cmbEstatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstatus.FormattingEnabled = true;
            this.cmbEstatus.Location = new System.Drawing.Point(585, 32);
            this.cmbEstatus.Name = "cmbEstatus";
            this.cmbEstatus.Size = new System.Drawing.Size(265, 23);
            this.cmbEstatus.TabIndex = 4;
            // 
            // lblEstatus
            // 
            this.lblEstatus.AutoSize = true;
            this.lblEstatus.Location = new System.Drawing.Point(585, 12);
            this.lblEstatus.Name = "lblEstatus";
            this.lblEstatus.Size = new System.Drawing.Size(44, 15);
            this.lblEstatus.TabIndex = 3;
            this.lblEstatus.Text = "Estatus";
            // 
            // txtNumeroEmpleado
            // 
            this.txtNumeroEmpleado.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtNumeroEmpleado.Location = new System.Drawing.Point(300, 32);
            this.txtNumeroEmpleado.MaxLength = 15;
            this.txtNumeroEmpleado.Name = "txtNumeroEmpleado";
            this.txtNumeroEmpleado.Size = new System.Drawing.Size(265, 23);
            this.txtNumeroEmpleado.TabIndex = 2;
            // 
            // lblNumeroEmpleado
            // 
            this.lblNumeroEmpleado.AutoSize = true;
            this.lblNumeroEmpleado.Location = new System.Drawing.Point(300, 12);
            this.lblNumeroEmpleado.Name = "lblNumeroEmpleado";
            this.lblNumeroEmpleado.Size = new System.Drawing.Size(106, 15);
            this.lblNumeroEmpleado.TabIndex = 1;
            this.lblNumeroEmpleado.Text = "No. de empleado *";
            // 
            // lblEmpresaActual
            // 
            this.lblEmpresaActual.AutoEllipsis = true;
            this.lblEmpresaActual.Location = new System.Drawing.Point(15, 32);
            this.lblEmpresaActual.Name = "lblEmpresaActual";
            this.lblEmpresaActual.Size = new System.Drawing.Size(265, 23);
            // 
            // lblEmpresa
            // 
            this.lblEmpresa.AutoSize = true;
            this.lblEmpresa.Location = new System.Drawing.Point(15, 12);
            this.lblEmpresa.Name = "lblEmpresa";
            this.lblEmpresa.Size = new System.Drawing.Size(60, 15);
            this.lblEmpresa.TabIndex = 0;
            this.lblEmpresa.Text = "Empresa seleccionada";
            // 
            // tabFiscales
            // 
            this.tabFiscales.AutoScroll = true;
            this.tabFiscales.BackColor = System.Drawing.Color.White;
            this.tabFiscales.Controls.Add(this.txtTelefono);
            this.tabFiscales.Controls.Add(this.lblTelefono);
            this.tabFiscales.Controls.Add(this.txtEmail);
            this.tabFiscales.Controls.Add(this.lblEmail);
            this.tabFiscales.Controls.Add(this.cmbEstadoFiscal);
            this.tabFiscales.Controls.Add(this.lblEstadoFiscal);
            this.tabFiscales.Controls.Add(this.txtCodigoPostal);
            this.tabFiscales.Controls.Add(this.lblCodigoPostal);
            this.tabFiscales.Controls.Add(this.cmbRegimenFiscal);
            this.tabFiscales.Controls.Add(this.lblRegimenFiscal);
            this.tabFiscales.Controls.Add(this.txtCURP);
            this.tabFiscales.Controls.Add(this.lblCURP);
            this.tabFiscales.Controls.Add(this.txtRFC);
            this.tabFiscales.Controls.Add(this.lblRFC);
            this.tabFiscales.Location = new System.Drawing.Point(4, 24);
            this.tabFiscales.Name = "tabFiscales";
            this.tabFiscales.Padding = new System.Windows.Forms.Padding(3);
            this.tabFiscales.Size = new System.Drawing.Size(1042, 300);
            this.tabFiscales.TabIndex = 1;
            this.tabFiscales.Text = "Datos fiscales";
            // 
            // txtTelefono
            // 
            this.txtTelefono.Location = new System.Drawing.Point(15, 142);
            this.txtTelefono.MaxLength = 20;
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(265, 23);
            this.txtTelefono.TabIndex = 13;
            // 
            // lblTelefono
            // 
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Location = new System.Drawing.Point(15, 122);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new System.Drawing.Size(53, 15);
            this.lblTelefono.TabIndex = 12;
            this.lblTelefono.Text = "Teléfono";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(585, 87);
            this.txtEmail.MaxLength = 100;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(265, 23);
            this.txtEmail.TabIndex = 11;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(585, 67);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(105, 15);
            this.lblEmail.TabIndex = 10;
            this.lblEmail.Text = "Correo electrónico";
            // 
            // cmbEstadoFiscal
            // 
            this.cmbEstadoFiscal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstadoFiscal.FormattingEnabled = true;
            this.cmbEstadoFiscal.Location = new System.Drawing.Point(300, 87);
            this.cmbEstadoFiscal.Name = "cmbEstadoFiscal";
            this.cmbEstadoFiscal.Size = new System.Drawing.Size(265, 23);
            this.cmbEstadoFiscal.TabIndex = 9;
            // 
            // lblEstadoFiscal
            // 
            this.lblEstadoFiscal.AutoSize = true;
            this.lblEstadoFiscal.Location = new System.Drawing.Point(300, 67);
            this.lblEstadoFiscal.Name = "lblEstadoFiscal";
            this.lblEstadoFiscal.Size = new System.Drawing.Size(42, 15);
            this.lblEstadoFiscal.TabIndex = 8;
            this.lblEstadoFiscal.Text = "Estado";
            // 
            // txtCodigoPostal
            // 
            this.txtCodigoPostal.Location = new System.Drawing.Point(15, 87);
            this.txtCodigoPostal.MaxLength = 5;
            this.txtCodigoPostal.Name = "txtCodigoPostal";
            this.txtCodigoPostal.Size = new System.Drawing.Size(265, 23);
            this.txtCodigoPostal.TabIndex = 7;
            this.txtCodigoPostal.Validated += new System.EventHandler(this.ValidarCampoIdentidad);
            // 
            // lblCodigoPostal
            // 
            this.lblCodigoPostal.AutoSize = true;
            this.lblCodigoPostal.Location = new System.Drawing.Point(15, 67);
            this.lblCodigoPostal.Name = "lblCodigoPostal";
            this.lblCodigoPostal.Size = new System.Drawing.Size(89, 15);
            this.lblCodigoPostal.TabIndex = 6;
            this.lblCodigoPostal.Text = "Código postal *";
            // 
            // cmbRegimenFiscal
            // 
            this.cmbRegimenFiscal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRegimenFiscal.FormattingEnabled = true;
            this.cmbRegimenFiscal.Location = new System.Drawing.Point(585, 32);
            this.cmbRegimenFiscal.Name = "cmbRegimenFiscal";
            this.cmbRegimenFiscal.Size = new System.Drawing.Size(265, 23);
            this.cmbRegimenFiscal.TabIndex = 5;
            // 
            // lblRegimenFiscal
            // 
            this.lblRegimenFiscal.AutoSize = true;
            this.lblRegimenFiscal.Location = new System.Drawing.Point(585, 12);
            this.lblRegimenFiscal.Name = "lblRegimenFiscal";
            this.lblRegimenFiscal.Size = new System.Drawing.Size(92, 15);
            this.lblRegimenFiscal.TabIndex = 4;
            this.lblRegimenFiscal.Text = "Régimen fiscal *";
            // 
            // txtCURP
            // 
            this.txtCURP.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCURP.Location = new System.Drawing.Point(300, 32);
            this.txtCURP.MaxLength = 18;
            this.txtCURP.Name = "txtCURP";
            this.txtCURP.Size = new System.Drawing.Size(265, 23);
            this.txtCURP.TabIndex = 3;
            this.txtCURP.Validated += new System.EventHandler(this.ValidarCampoIdentidad);
            // 
            // lblCURP
            // 
            this.lblCURP.AutoSize = true;
            this.lblCURP.Location = new System.Drawing.Point(300, 12);
            this.lblCURP.Name = "lblCURP";
            this.lblCURP.Size = new System.Drawing.Size(45, 15);
            this.lblCURP.TabIndex = 2;
            this.lblCURP.Text = "CURP *";
            // 
            // txtRFC
            // 
            this.txtRFC.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtRFC.Location = new System.Drawing.Point(15, 32);
            this.txtRFC.MaxLength = 13;
            this.txtRFC.Name = "txtRFC";
            this.txtRFC.Size = new System.Drawing.Size(265, 23);
            this.txtRFC.TabIndex = 1;
            this.txtRFC.Validated += new System.EventHandler(this.ValidarCampoIdentidad);
            // 
            // lblRFC
            // 
            this.lblRFC.AutoSize = true;
            this.lblRFC.Location = new System.Drawing.Point(15, 12);
            this.lblRFC.Name = "lblRFC";
            this.lblRFC.Size = new System.Drawing.Size(36, 15);
            this.lblRFC.TabIndex = 0;
            this.lblRFC.Text = "RFC *";
            // 
            // tabIMSS
            // 
            this.tabIMSS.AutoScroll = true;
            this.tabIMSS.BackColor = System.Drawing.Color.White;
            this.tabIMSS.Controls.Add(this.chkCalculaIMSS);
            this.tabIMSS.Controls.Add(this.chkRetieneISR);
            this.tabIMSS.Controls.Add(this.chkAplicaSubsidio);
            this.tabIMSS.Controls.Add(this.lblConceptosBase);
            this.tabIMSS.Controls.Add(this.txtCLABE);
            this.tabIMSS.Controls.Add(this.lblCLABE);
            this.tabIMSS.Controls.Add(this.cmbBanco);
            this.tabIMSS.Controls.Add(this.lblBanco);
            this.tabIMSS.Controls.Add(this.cmbFormaPago);
            this.tabIMSS.Controls.Add(this.lblFormaPago);
            this.tabIMSS.Controls.Add(this.lblFactor);
            this.tabIMSS.Controls.Add(this.btnCalcularSDI);
            this.tabIMSS.Controls.Add(this.txtSBC);
            this.tabIMSS.Controls.Add(this.lblSBC);
            this.tabIMSS.Controls.Add(this.txtSDI);
            this.tabIMSS.Controls.Add(this.lblSDI);
            this.tabIMSS.Controls.Add(this.cmbRiesgo);
            this.tabIMSS.Controls.Add(this.lblRiesgo);
            this.tabIMSS.Controls.Add(this.txtSalarioDiario);
            this.tabIMSS.Controls.Add(this.lblSalarioDiario);
            this.tabIMSS.Controls.Add(this.txtNSS);
            this.tabIMSS.Controls.Add(this.lblNSS);
            this.tabIMSS.Location = new System.Drawing.Point(4, 24);
            this.tabIMSS.Name = "tabIMSS";
            this.tabIMSS.Padding = new System.Windows.Forms.Padding(3);
            this.tabIMSS.Size = new System.Drawing.Size(1042, 300);
            this.tabIMSS.TabIndex = 2;
            this.tabIMSS.Text = "IMSS y salario";
            // 
            // chkCalculaIMSS
            // 
            this.chkCalculaIMSS.AutoSize = true;
            this.chkCalculaIMSS.Checked = true;
            this.chkCalculaIMSS.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkCalculaIMSS.Location = new System.Drawing.Point(15, 213);
            this.chkCalculaIMSS.Name = "chkCalculaIMSS";
            this.chkCalculaIMSS.Size = new System.Drawing.Size(172, 19);
            this.chkCalculaIMSS.TabIndex = 19;
            this.chkCalculaIMSS.Text = "Calcula IMSS (cuota obrera)";
            this.chkCalculaIMSS.UseVisualStyleBackColor = true;
            // 
            // chkRetieneISR
            // 
            this.chkRetieneISR.AutoSize = true;
            this.chkRetieneISR.Checked = true;
            this.chkRetieneISR.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkRetieneISR.Location = new System.Drawing.Point(230, 213);
            this.chkRetieneISR.Name = "chkRetieneISR";
            this.chkRetieneISR.Size = new System.Drawing.Size(84, 19);
            this.chkRetieneISR.TabIndex = 20;
            this.chkRetieneISR.Text = "Retiene ISR";
            this.chkRetieneISR.UseVisualStyleBackColor = true;
            // 
            // chkAplicaSubsidio
            // 
            this.chkAplicaSubsidio.AutoSize = true;
            this.chkAplicaSubsidio.Checked = true;
            this.chkAplicaSubsidio.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAplicaSubsidio.Location = new System.Drawing.Point(360, 213);
            this.chkAplicaSubsidio.Name = "chkAplicaSubsidio";
            this.chkAplicaSubsidio.Size = new System.Drawing.Size(161, 19);
            this.chkAplicaSubsidio.TabIndex = 21;
            this.chkAplicaSubsidio.Text = "Aplica subsidio al empleo";
            this.chkAplicaSubsidio.UseVisualStyleBackColor = true;
            // 
            // lblConceptosBase
            // 
            this.lblConceptosBase.AutoSize = true;
            this.lblConceptosBase.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblConceptosBase.Location = new System.Drawing.Point(15, 188);
            this.lblConceptosBase.Name = "lblConceptosBase";
            this.lblConceptosBase.Size = new System.Drawing.Size(371, 15);
            this.lblConceptosBase.TabIndex = 18;
            this.lblConceptosBase.Text = "Conceptos base que calcula (desmarque si el trabajador no los paga):";
            // 
            // txtCLABE
            // 
            this.txtCLABE.Location = new System.Drawing.Point(300, 142);
            this.txtCLABE.MaxLength = 18;
            this.txtCLABE.Name = "txtCLABE";
            this.txtCLABE.Size = new System.Drawing.Size(265, 23);
            this.txtCLABE.TabIndex = 16;
            this.txtCLABE.Validated += new System.EventHandler(this.ValidarCampoIdentidad);
            // 
            // lblCLABE
            // 
            this.lblCLABE.AutoSize = true;
            this.lblCLABE.Location = new System.Drawing.Point(300, 122);
            this.lblCLABE.Name = "lblCLABE";
            this.lblCLABE.Size = new System.Drawing.Size(137, 15);
            this.lblCLABE.TabIndex = 14;
            this.lblCLABE.Text = "CLABE interbancaria (18)";
            // 
            // cmbBanco
            // 
            this.cmbBanco.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBanco.FormattingEnabled = true;
            this.cmbBanco.Location = new System.Drawing.Point(15, 142);
            this.cmbBanco.Name = "cmbBanco";
            this.cmbBanco.Size = new System.Drawing.Size(265, 23);
            this.cmbBanco.TabIndex = 13;
            // 
            // lblBanco
            // 
            this.lblBanco.AutoSize = true;
            this.lblBanco.Location = new System.Drawing.Point(15, 122);
            this.lblBanco.Name = "lblBanco";
            this.lblBanco.Size = new System.Drawing.Size(40, 15);
            this.lblBanco.TabIndex = 12;
            this.lblBanco.Text = "Banco";
            //
            // cmbFormaPago
            //
            this.cmbFormaPago.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFormaPago.FormattingEnabled = true;
            this.cmbFormaPago.Location = new System.Drawing.Point(585, 142);
            this.cmbFormaPago.Name = "cmbFormaPago";
            this.cmbFormaPago.Size = new System.Drawing.Size(265, 23);
            this.cmbFormaPago.TabIndex = 17;
            //
            // lblFormaPago
            //
            this.lblFormaPago.AutoSize = true;
            this.lblFormaPago.Location = new System.Drawing.Point(585, 122);
            this.lblFormaPago.Name = "lblFormaPago";
            this.lblFormaPago.Size = new System.Drawing.Size(143, 15);
            this.lblFormaPago.TabIndex = 15;
            this.lblFormaPago.Text = "Forma de pago (opcional)";
            // 
            // lblFactor
            // 
            this.lblFactor.AutoSize = true;
            this.lblFactor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblFactor.Location = new System.Drawing.Point(585, 171);
            this.lblFactor.Name = "lblFactor";
            this.lblFactor.Size = new System.Drawing.Size(130, 15);
            this.lblFactor.TabIndex = 11;
            this.lblFactor.Text = "Factor de integración: -";
            // 
            // btnCalcularSDI
            // 
            this.btnCalcularSDI.Location = new System.Drawing.Point(585, 86);
            this.btnCalcularSDI.Name = "btnCalcularSDI";
            this.btnCalcularSDI.Size = new System.Drawing.Size(265, 26);
            this.btnCalcularSDI.TabIndex = 10;
            this.btnCalcularSDI.Text = "Calcular SDI / SBC";
            this.btnCalcularSDI.Click += new System.EventHandler(this.btnCalcularSDI_Click);
            this.btnCalcularSDI.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnCalcularSDI.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCalcularSDI.FlatAppearance.BorderSize = 0;
            this.btnCalcularSDI.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalcularSDI.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCalcularSDI.ForeColor = System.Drawing.Color.White;
            this.btnCalcularSDI.UseVisualStyleBackColor = false;
            // 
            // txtSBC
            // 
            this.txtSBC.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.txtSBC.Location = new System.Drawing.Point(300, 87);
            this.txtSBC.Name = "txtSBC";
            this.txtSBC.ReadOnly = true;
            this.txtSBC.Size = new System.Drawing.Size(265, 23);
            this.txtSBC.TabIndex = 9;
            this.txtSBC.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblSBC
            // 
            this.lblSBC.AutoSize = true;
            this.lblSBC.Location = new System.Drawing.Point(300, 67);
            this.lblSBC.Name = "lblSBC";
            this.lblSBC.Size = new System.Drawing.Size(174, 15);
            this.lblSBC.TabIndex = 8;
            this.lblSBC.Text = "Salario base de cotización (SBC)";
            // 
            // txtSDI
            // 
            this.txtSDI.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.txtSDI.Location = new System.Drawing.Point(15, 87);
            this.txtSDI.Name = "txtSDI";
            this.txtSDI.ReadOnly = true;
            this.txtSDI.Size = new System.Drawing.Size(265, 23);
            this.txtSDI.TabIndex = 7;
            this.txtSDI.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblSDI
            // 
            this.lblSDI.AutoSize = true;
            this.lblSDI.Location = new System.Drawing.Point(15, 67);
            this.lblSDI.Name = "lblSDI";
            this.lblSDI.Size = new System.Drawing.Size(157, 15);
            this.lblSDI.TabIndex = 6;
            this.lblSDI.Text = "Salario diario integrado (SDI)";
            // 
            // cmbRiesgo
            // 
            this.cmbRiesgo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRiesgo.FormattingEnabled = true;
            this.cmbRiesgo.Location = new System.Drawing.Point(585, 32);
            this.cmbRiesgo.Name = "cmbRiesgo";
            this.cmbRiesgo.Size = new System.Drawing.Size(265, 23);
            this.cmbRiesgo.TabIndex = 5;
            // 
            // lblRiesgo
            // 
            this.lblRiesgo.AutoSize = true;
            this.lblRiesgo.Location = new System.Drawing.Point(585, 12);
            this.lblRiesgo.Name = "lblRiesgo";
            this.lblRiesgo.Size = new System.Drawing.Size(94, 15);
            this.lblRiesgo.TabIndex = 4;
            this.lblRiesgo.Text = "Clase de riesgo *";
            // 
            // txtSalarioDiario
            // 
            this.txtSalarioDiario.Location = new System.Drawing.Point(300, 32);
            this.txtSalarioDiario.MaxLength = 18;
            this.txtSalarioDiario.Name = "txtSalarioDiario";
            this.txtSalarioDiario.Size = new System.Drawing.Size(265, 23);
            this.txtSalarioDiario.TabIndex = 3;
            this.txtSalarioDiario.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblSalarioDiario
            // 
            this.lblSalarioDiario.AutoSize = true;
            this.lblSalarioDiario.Location = new System.Drawing.Point(300, 12);
            this.lblSalarioDiario.Name = "lblSalarioDiario";
            this.lblSalarioDiario.Size = new System.Drawing.Size(83, 15);
            this.lblSalarioDiario.TabIndex = 2;
            this.lblSalarioDiario.Text = "Salario diario *";
            // 
            // txtNSS
            // 
            this.txtNSS.Location = new System.Drawing.Point(15, 32);
            this.txtNSS.MaxLength = 11;
            this.txtNSS.Name = "txtNSS";
            this.txtNSS.Size = new System.Drawing.Size(265, 23);
            this.txtNSS.TabIndex = 1;
            this.txtNSS.Validated += new System.EventHandler(this.ValidarCampoIdentidad);
            // 
            // lblNSS
            // 
            this.lblNSS.AutoSize = true;
            this.lblNSS.Location = new System.Drawing.Point(15, 12);
            this.lblNSS.Name = "lblNSS";
            this.lblNSS.Size = new System.Drawing.Size(98, 15);
            this.lblNSS.TabIndex = 0;
            this.lblNSS.Text = "NSS (11 dígitos) *";
            // 
            // tabContrato
            // 
            this.tabContrato.AutoScroll = true;
            this.tabContrato.BackColor = System.Drawing.Color.White;
            this.tabContrato.Controls.Add(this.cmbCentroCosto);
            this.tabContrato.Controls.Add(this.lblCentroCosto);
            this.tabContrato.Controls.Add(this.cmbTurno);
            this.tabContrato.Controls.Add(this.lblTurno);
            this.tabContrato.Controls.Add(this.btnCatalogoTurnos);
            this.tabContrato.Controls.Add(this.cmbPuesto);
            this.tabContrato.Controls.Add(this.lblPuesto);
            this.tabContrato.Controls.Add(this.cmbDepartamento);
            this.tabContrato.Controls.Add(this.lblDepartamento);
            this.tabContrato.Controls.Add(this.dtpFechaInicioContrato);
            this.tabContrato.Controls.Add(this.lblFechaInicioContrato);
            this.tabContrato.Controls.Add(this.cmbZonaSMG);
            this.tabContrato.Controls.Add(this.cmbDiasSemana);
            this.tabContrato.Controls.Add(this.lblDiasSemana);
            this.tabContrato.Controls.Add(this.btnDiasJornada);
            this.tabContrato.Controls.Add(this.lblZonaSMG);
            this.tabContrato.Controls.Add(this.cmbTipoPeriodo);
            this.tabContrato.Controls.Add(this.lblTipoPeriodo);
            this.tabContrato.Controls.Add(this.cmbTipoJornada);
            this.tabContrato.Controls.Add(this.lblTipoJornada);
            this.tabContrato.Controls.Add(this.cmbTipoRegimen);
            this.tabContrato.Controls.Add(this.lblTipoRegimen);
            this.tabContrato.Controls.Add(this.cmbTipoContrato);
            this.tabContrato.Controls.Add(this.lblTipoContrato);
            this.tabContrato.Location = new System.Drawing.Point(4, 24);
            this.tabContrato.Name = "tabContrato";
            this.tabContrato.Padding = new System.Windows.Forms.Padding(3);
            this.tabContrato.Size = new System.Drawing.Size(1042, 300);
            this.tabContrato.TabIndex = 3;
            this.tabContrato.Text = "Contrato y puesto";
            //
            // cmbTurno
            //
            this.cmbTurno.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTurno.FormattingEnabled = true;
            this.cmbTurno.Location = new System.Drawing.Point(15, 198);
            this.cmbTurno.Name = "cmbTurno";
            this.cmbTurno.Size = new System.Drawing.Size(265, 23);
            this.cmbTurno.TabIndex = 20;
            //
            // lblTurno
            //
            this.lblTurno.AutoSize = true;
            this.lblTurno.Location = new System.Drawing.Point(15, 178);
            this.lblTurno.Name = "lblTurno";
            this.lblTurno.Text = "Turno (opcional)";
            this.lblTurno.TabIndex = 19;
            //
            // cmbCentroCosto
            //
            this.cmbCentroCosto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCentroCosto.FormattingEnabled = true;
            this.cmbCentroCosto.Location = new System.Drawing.Point(15, 254);
            this.cmbCentroCosto.Name = "cmbCentroCosto";
            this.cmbCentroCosto.Size = new System.Drawing.Size(265, 23);
            this.cmbCentroCosto.TabIndex = 23;
            //
            // lblCentroCosto
            //
            this.lblCentroCosto.AutoSize = true;
            this.lblCentroCosto.Location = new System.Drawing.Point(15, 234);
            this.lblCentroCosto.Name = "lblCentroCosto";
            this.lblCentroCosto.Size = new System.Drawing.Size(150, 15);
            this.lblCentroCosto.TabIndex = 22;
            this.lblCentroCosto.Text = "Centro de costo (opcional)";
            //
            // btnCatalogoTurnos
            //
            this.btnCatalogoTurnos.Location = new System.Drawing.Point(300, 195);
            this.btnCatalogoTurnos.Name = "btnCatalogoTurnos";
            this.btnCatalogoTurnos.Size = new System.Drawing.Size(265, 28);
            this.btnCatalogoTurnos.TabIndex = 21;
            this.btnCatalogoTurnos.Text = "Administrar turnos globales...";
            this.btnCatalogoTurnos.Click += new System.EventHandler(this.btnCatalogoTurnos_Click);
            this.btnCatalogoTurnos.BackColor = System.Drawing.Color.White;
            this.btnCatalogoTurnos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCatalogoTurnos.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnCatalogoTurnos.FlatAppearance.BorderSize = 1;
            this.btnCatalogoTurnos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCatalogoTurnos.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCatalogoTurnos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnCatalogoTurnos.UseVisualStyleBackColor = false;
            // 
            // cmbPuesto
            // 
            this.cmbPuesto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPuesto.FormattingEnabled = true;
            this.cmbPuesto.Location = new System.Drawing.Point(300, 142);
            this.cmbPuesto.Name = "cmbPuesto";
            this.cmbPuesto.Size = new System.Drawing.Size(265, 23);
            this.cmbPuesto.TabIndex = 15;
            // 
            // lblPuesto
            // 
            this.lblPuesto.AutoSize = true;
            this.lblPuesto.Location = new System.Drawing.Point(300, 122);
            this.lblPuesto.Name = "lblPuesto";
            this.lblPuesto.Size = new System.Drawing.Size(43, 15);
            this.lblPuesto.TabIndex = 14;
            this.lblPuesto.Text = "Puesto";
            // 
            // cmbDepartamento
            // 
            this.cmbDepartamento.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDepartamento.FormattingEnabled = true;
            this.cmbDepartamento.Location = new System.Drawing.Point(15, 142);
            this.cmbDepartamento.Name = "cmbDepartamento";
            this.cmbDepartamento.Size = new System.Drawing.Size(265, 23);
            this.cmbDepartamento.TabIndex = 13;
            // 
            // lblDepartamento
            // 
            this.lblDepartamento.AutoSize = true;
            this.lblDepartamento.Location = new System.Drawing.Point(15, 122);
            this.lblDepartamento.Name = "lblDepartamento";
            this.lblDepartamento.Size = new System.Drawing.Size(83, 15);
            this.lblDepartamento.TabIndex = 12;
            this.lblDepartamento.Text = "Departamento";
            // 
            // dtpFechaInicioContrato
            // 
            this.dtpFechaInicioContrato.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaInicioContrato.Location = new System.Drawing.Point(585, 87);
            this.dtpFechaInicioContrato.Name = "dtpFechaInicioContrato";
            this.dtpFechaInicioContrato.Size = new System.Drawing.Size(265, 23);
            this.dtpFechaInicioContrato.TabIndex = 11;
            // 
            // lblFechaInicioContrato
            // 
            this.lblFechaInicioContrato.AutoSize = true;
            this.lblFechaInicioContrato.Location = new System.Drawing.Point(585, 67);
            this.lblFechaInicioContrato.Name = "lblFechaInicioContrato";
            this.lblFechaInicioContrato.Size = new System.Drawing.Size(111, 15);
            this.lblFechaInicioContrato.TabIndex = 10;
            this.lblFechaInicioContrato.Text = "Inicio del contrato *";
            // 
            // cmbZonaSMG
            // 
            this.cmbZonaSMG.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbZonaSMG.FormattingEnabled = true;
            this.cmbZonaSMG.Location = new System.Drawing.Point(300, 87);
            this.cmbZonaSMG.Name = "cmbZonaSMG";
            this.cmbZonaSMG.Size = new System.Drawing.Size(265, 23);
            this.cmbZonaSMG.TabIndex = 9;
            // 
            // cmbDiasSemana
            // 
            this.cmbDiasSemana.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDiasSemana.FormattingEnabled = true;
            this.cmbDiasSemana.Location = new System.Drawing.Point(585, 142);
            this.cmbDiasSemana.Name = "cmbDiasSemana";
            this.cmbDiasSemana.Size = new System.Drawing.Size(265, 23);
            this.cmbDiasSemana.TabIndex = 17;
            // 
            // lblDiasSemana
            // 
            this.lblDiasSemana.AutoSize = true;
            this.lblDiasSemana.Location = new System.Drawing.Point(585, 122);
            this.lblDiasSemana.Name = "lblDiasSemana";
            this.lblDiasSemana.Size = new System.Drawing.Size(220, 15);
            this.lblDiasSemana.TabIndex = 16;
            this.lblDiasSemana.Text = "Días por semana (sobrescribe la jornada)";
            // 
            // btnDiasJornada
            // 
            this.btnDiasJornada.Location = new System.Drawing.Point(585, 176);
            this.btnDiasJornada.Name = "btnDiasJornada";
            this.btnDiasJornada.Size = new System.Drawing.Size(265, 28);
            this.btnDiasJornada.TabIndex = 18;
            this.btnDiasJornada.Text = "Días por semana de cada jornada...";
            this.btnDiasJornada.Click += new System.EventHandler(this.btnDiasJornada_Click);
            this.btnDiasJornada.BackColor = System.Drawing.Color.White;
            this.btnDiasJornada.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDiasJornada.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnDiasJornada.FlatAppearance.BorderSize = 1;
            this.btnDiasJornada.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDiasJornada.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDiasJornada.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnDiasJornada.UseVisualStyleBackColor = false;
            // 
            // lblZonaSMG
            // 
            this.lblZonaSMG.AutoSize = true;
            this.lblZonaSMG.Location = new System.Drawing.Point(300, 67);
            this.lblZonaSMG.Name = "lblZonaSMG";
            this.lblZonaSMG.Size = new System.Drawing.Size(116, 15);
            this.lblZonaSMG.TabIndex = 8;
            this.lblZonaSMG.Text = "Zona salario mínimo";
            // 
            // cmbTipoPeriodo
            // 
            this.cmbTipoPeriodo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoPeriodo.FormattingEnabled = true;
            this.cmbTipoPeriodo.Location = new System.Drawing.Point(15, 87);
            this.cmbTipoPeriodo.Name = "cmbTipoPeriodo";
            this.cmbTipoPeriodo.Size = new System.Drawing.Size(265, 23);
            this.cmbTipoPeriodo.TabIndex = 7;
            // 
            // lblTipoPeriodo
            // 
            this.lblTipoPeriodo.AutoSize = true;
            this.lblTipoPeriodo.Location = new System.Drawing.Point(15, 67);
            this.lblTipoPeriodo.Name = "lblTipoPeriodo";
            this.lblTipoPeriodo.Size = new System.Drawing.Size(211, 15);
            this.lblTipoPeriodo.TabIndex = 6;
            this.lblTipoPeriodo.Text = "Periodicidad de pago (de la empresa) *";
            // 
            // cmbTipoJornada
            // 
            this.cmbTipoJornada.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoJornada.FormattingEnabled = true;
            this.cmbTipoJornada.Location = new System.Drawing.Point(585, 32);
            this.cmbTipoJornada.Name = "cmbTipoJornada";
            this.cmbTipoJornada.Size = new System.Drawing.Size(265, 23);
            this.cmbTipoJornada.TabIndex = 5;
            // 
            // lblTipoJornada
            // 
            this.lblTipoJornada.AutoSize = true;
            this.lblTipoJornada.Location = new System.Drawing.Point(585, 12);
            this.lblTipoJornada.Name = "lblTipoJornada";
            this.lblTipoJornada.Size = new System.Drawing.Size(98, 15);
            this.lblTipoJornada.TabIndex = 4;
            this.lblTipoJornada.Text = "Tipo de jornada *";
            // 
            // cmbTipoRegimen
            // 
            this.cmbTipoRegimen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoRegimen.FormattingEnabled = true;
            this.cmbTipoRegimen.Location = new System.Drawing.Point(300, 32);
            this.cmbTipoRegimen.Name = "cmbTipoRegimen";
            this.cmbTipoRegimen.Size = new System.Drawing.Size(265, 23);
            this.cmbTipoRegimen.TabIndex = 3;
            // 
            // lblTipoRegimen
            // 
            this.lblTipoRegimen.AutoSize = true;
            this.lblTipoRegimen.Location = new System.Drawing.Point(300, 12);
            this.lblTipoRegimen.Name = "lblTipoRegimen";
            this.lblTipoRegimen.Size = new System.Drawing.Size(148, 15);
            this.lblTipoRegimen.TabIndex = 2;
            this.lblTipoRegimen.Text = "Régimen de contratación *";
            // 
            // cmbTipoContrato
            // 
            this.cmbTipoContrato.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoContrato.FormattingEnabled = true;
            this.cmbTipoContrato.Location = new System.Drawing.Point(15, 32);
            this.cmbTipoContrato.Name = "cmbTipoContrato";
            this.cmbTipoContrato.Size = new System.Drawing.Size(265, 23);
            this.cmbTipoContrato.TabIndex = 1;
            // 
            // lblTipoContrato
            // 
            this.lblTipoContrato.AutoSize = true;
            this.lblTipoContrato.Location = new System.Drawing.Point(15, 12);
            this.lblTipoContrato.Name = "lblTipoContrato";
            this.lblTipoContrato.Size = new System.Drawing.Size(103, 15);
            this.lblTipoContrato.TabIndex = 0;
            this.lblTipoContrato.Text = "Tipo de contrato *";
            // 
            // tabIncidenciasFijas
            // 
            this.tabIncidenciasFijas.BackColor = System.Drawing.Color.White;
            this.tabIncidenciasFijas.Controls.Add(this.tabConceptos);
            this.tabIncidenciasFijas.Controls.Add(this.btnCatalogoSAT);
            this.tabIncidenciasFijas.Controls.Add(this.cmbConceptoFijo);
            this.tabIncidenciasFijas.Controls.Add(this.nudCantidadFija);
            this.tabIncidenciasFijas.Controls.Add(this.txtObservacionesFija);
            this.tabIncidenciasFijas.Controls.Add(this.chkActivaFija);
            this.tabIncidenciasFijas.Controls.Add(this.btnGuardarFija);
            this.tabIncidenciasFijas.Controls.Add(this.btnDesactivarFija);
            this.tabIncidenciasFijas.Controls.Add(this.btnNuevaFija);
            this.tabIncidenciasFijas.Controls.Add(this.lblConceptoFijo);
            this.tabIncidenciasFijas.Controls.Add(this.lblCantidadFija);
            this.tabIncidenciasFijas.Controls.Add(this.lblObsFija);
            this.tabIncidenciasFijas.Location = new System.Drawing.Point(4, 24);
            this.tabIncidenciasFijas.Name = "tabIncidenciasFijas";
            this.tabIncidenciasFijas.Size = new System.Drawing.Size(1042, 300);
            this.tabIncidenciasFijas.TabIndex = 4;
            this.tabIncidenciasFijas.Text = "Conceptos / Incidencias fijas";
            // 
            // tabConceptos
            // 
            this.tabConceptos.Controls.Add(this.tabPercepcionesFijas);
            this.tabConceptos.Controls.Add(this.tabDeduccionesFijas);
            this.tabConceptos.Location = new System.Drawing.Point(12, 12);
            this.tabConceptos.Name = "tabConceptos";
            this.tabConceptos.SelectedIndex = 0;
            this.tabConceptos.Size = new System.Drawing.Size(465, 272);
            this.tabConceptos.TabIndex = 0;
            this.tabConceptos.SelectedIndexChanged += new System.EventHandler(this.tabConceptos_SelectedIndexChanged);
            // 
            // tabPercepcionesFijas
            // 
            this.tabPercepcionesFijas.BackColor = System.Drawing.Color.White;
            this.tabPercepcionesFijas.Controls.Add(this.dgvIncidenciasFijas);
            this.tabPercepcionesFijas.Location = new System.Drawing.Point(4, 24);
            this.tabPercepcionesFijas.Name = "tabPercepcionesFijas";
            this.tabPercepcionesFijas.Padding = new System.Windows.Forms.Padding(3);
            this.tabPercepcionesFijas.Size = new System.Drawing.Size(457, 244);
            this.tabPercepcionesFijas.TabIndex = 0;
            this.tabPercepcionesFijas.Text = "Percepciones";
            // 
            // dgvIncidenciasFijas
            // 
            this.dgvIncidenciasFijas.AutoGenerateColumns = false;
            this.dgvIncidenciasFijas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvIncidenciasFijas.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPercFijaConcepto, this.colPercFijaCantidad, this.colPercFijaTipo, this.colPercFijaActiva});
            this.dgvIncidenciasFijas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvIncidenciasFijas.Location = new System.Drawing.Point(3, 3);
            this.dgvIncidenciasFijas.MultiSelect = false;
            this.dgvIncidenciasFijas.Name = "dgvIncidenciasFijas";
            this.dgvIncidenciasFijas.ReadOnly = true;
            this.dgvIncidenciasFijas.Size = new System.Drawing.Size(451, 238);
            this.dgvIncidenciasFijas.TabIndex = 0;
            this.dgvIncidenciasFijas.SelectionChanged += new System.EventHandler(this.dgvIncidenciasFijas_SelectionChanged);
            this.dgvIncidenciasFijas.AllowUserToResizeRows = false;
            this.dgvIncidenciasFijas.BackgroundColor = System.Drawing.Color.White;
            this.dgvIncidenciasFijas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvIncidenciasFijas.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvIncidenciasFijas.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvIncidenciasFijas.ColumnHeadersHeight = 34;
            this.dgvIncidenciasFijas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvIncidenciasFijas.EnableHeadersVisualStyles = false;
            this.dgvIncidenciasFijas.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvIncidenciasFijas.RowHeadersVisible = false;
            this.dgvIncidenciasFijas.RowTemplate.Height = 28;
            this.dgvIncidenciasFijas.AllowUserToAddRows = false;
            this.dgvIncidenciasFijas.AllowUserToDeleteRows = false;
            this.dgvIncidenciasFijas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvIncidenciasFijas.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvIncidenciasFijas.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvIncidenciasFijas.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvIncidenciasFijas.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvIncidenciasFijas.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvIncidenciasFijas.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvIncidenciasFijas.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dgvIncidenciasFijas.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvIncidenciasFijas.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.dgvIncidenciasFijas.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvIncidenciasFijas.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            // 
            // colPercFijaConcepto
            // 
            this.colPercFijaConcepto.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colPercFijaConcepto.DataPropertyName = "Concepto";
            this.colPercFijaConcepto.FillWeight = 55F;
            this.colPercFijaConcepto.HeaderText = "Concepto";
            this.colPercFijaConcepto.MinimumWidth = 140;
            this.colPercFijaConcepto.Name = "colPercFijaConcepto";
            this.colPercFijaConcepto.ReadOnly = true;
            this.colPercFijaConcepto.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colPercFijaCantidad
            // 
            this.colPercFijaCantidad.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colPercFijaCantidad.DataPropertyName = "CantidadTexto";
            this.colPercFijaCantidad.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colPercFijaCantidad.FillWeight = 18F;
            this.colPercFijaCantidad.HeaderText = "Cantidad";
            this.colPercFijaCantidad.MinimumWidth = 70;
            this.colPercFijaCantidad.Name = "colPercFijaCantidad";
            this.colPercFijaCantidad.ReadOnly = true;
            this.colPercFijaCantidad.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colPercFijaTipo
            // 
            this.colPercFijaTipo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colPercFijaTipo.DataPropertyName = "EsPermanenteTexto";
            this.colPercFijaTipo.FillWeight = 27F;
            this.colPercFijaTipo.HeaderText = "Tipo";
            this.colPercFijaTipo.MinimumWidth = 90;
            this.colPercFijaTipo.Name = "colPercFijaTipo";
            this.colPercFijaTipo.ReadOnly = true;
            this.colPercFijaTipo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colPercFijaActiva
            // 
            this.colPercFijaActiva.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colPercFijaActiva.DataPropertyName = "Activo";
            this.colPercFijaActiva.FillWeight = 14F;
            this.colPercFijaActiva.HeaderText = "Activa";
            this.colPercFijaActiva.MinimumWidth = 55;
            this.colPercFijaActiva.Name = "colPercFijaActiva";
            this.colPercFijaActiva.ReadOnly = true;
            this.colPercFijaActiva.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // tabDeduccionesFijas
            // 
            this.tabDeduccionesFijas.BackColor = System.Drawing.Color.White;
            this.tabDeduccionesFijas.Controls.Add(this.dgvDeduccionesFijas);
            this.tabDeduccionesFijas.Location = new System.Drawing.Point(4, 24);
            this.tabDeduccionesFijas.Name = "tabDeduccionesFijas";
            this.tabDeduccionesFijas.Padding = new System.Windows.Forms.Padding(3);
            this.tabDeduccionesFijas.Size = new System.Drawing.Size(457, 244);
            this.tabDeduccionesFijas.TabIndex = 1;
            this.tabDeduccionesFijas.Text = "Deducciones";
            // 
            // dgvDeduccionesFijas
            // 
            this.dgvDeduccionesFijas.AutoGenerateColumns = false;
            this.dgvDeduccionesFijas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDeduccionesFijas.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDedFijaConcepto, this.colDedFijaCantidad, this.colDedFijaTipo, this.colDedFijaActiva});
            this.dgvDeduccionesFijas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDeduccionesFijas.Location = new System.Drawing.Point(3, 3);
            this.dgvDeduccionesFijas.MultiSelect = false;
            this.dgvDeduccionesFijas.Name = "dgvDeduccionesFijas";
            this.dgvDeduccionesFijas.ReadOnly = true;
            this.dgvDeduccionesFijas.Size = new System.Drawing.Size(451, 238);
            this.dgvDeduccionesFijas.TabIndex = 0;
            this.dgvDeduccionesFijas.SelectionChanged += new System.EventHandler(this.dgvIncidenciasFijas_SelectionChanged);
            this.dgvDeduccionesFijas.AllowUserToResizeRows = false;
            this.dgvDeduccionesFijas.BackgroundColor = System.Drawing.Color.White;
            this.dgvDeduccionesFijas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDeduccionesFijas.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvDeduccionesFijas.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvDeduccionesFijas.ColumnHeadersHeight = 34;
            this.dgvDeduccionesFijas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDeduccionesFijas.EnableHeadersVisualStyles = false;
            this.dgvDeduccionesFijas.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvDeduccionesFijas.RowHeadersVisible = false;
            this.dgvDeduccionesFijas.RowTemplate.Height = 28;
            this.dgvDeduccionesFijas.AllowUserToAddRows = false;
            this.dgvDeduccionesFijas.AllowUserToDeleteRows = false;
            this.dgvDeduccionesFijas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDeduccionesFijas.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvDeduccionesFijas.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvDeduccionesFijas.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvDeduccionesFijas.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvDeduccionesFijas.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvDeduccionesFijas.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvDeduccionesFijas.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dgvDeduccionesFijas.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvDeduccionesFijas.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.dgvDeduccionesFijas.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvDeduccionesFijas.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            // 
            // colDedFijaConcepto
            // 
            this.colDedFijaConcepto.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colDedFijaConcepto.DataPropertyName = "Concepto";
            this.colDedFijaConcepto.FillWeight = 55F;
            this.colDedFijaConcepto.HeaderText = "Concepto";
            this.colDedFijaConcepto.MinimumWidth = 140;
            this.colDedFijaConcepto.Name = "colDedFijaConcepto";
            this.colDedFijaConcepto.ReadOnly = true;
            this.colDedFijaConcepto.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colDedFijaCantidad
            // 
            this.colDedFijaCantidad.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colDedFijaCantidad.DataPropertyName = "CantidadTexto";
            this.colDedFijaCantidad.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDedFijaCantidad.FillWeight = 18F;
            this.colDedFijaCantidad.HeaderText = "Cantidad";
            this.colDedFijaCantidad.MinimumWidth = 70;
            this.colDedFijaCantidad.Name = "colDedFijaCantidad";
            this.colDedFijaCantidad.ReadOnly = true;
            this.colDedFijaCantidad.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colDedFijaTipo
            // 
            this.colDedFijaTipo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colDedFijaTipo.DataPropertyName = "EsPermanenteTexto";
            this.colDedFijaTipo.FillWeight = 27F;
            this.colDedFijaTipo.HeaderText = "Tipo";
            this.colDedFijaTipo.MinimumWidth = 90;
            this.colDedFijaTipo.Name = "colDedFijaTipo";
            this.colDedFijaTipo.ReadOnly = true;
            this.colDedFijaTipo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colDedFijaActiva
            // 
            this.colDedFijaActiva.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colDedFijaActiva.DataPropertyName = "Activo";
            this.colDedFijaActiva.FillWeight = 14F;
            this.colDedFijaActiva.HeaderText = "Activa";
            this.colDedFijaActiva.MinimumWidth = 55;
            this.colDedFijaActiva.Name = "colDedFijaActiva";
            this.colDedFijaActiva.ReadOnly = true;
            this.colDedFijaActiva.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // btnCatalogoSAT
            // 
            this.btnCatalogoSAT.Location = new System.Drawing.Point(898, 8);
            this.btnCatalogoSAT.Name = "btnCatalogoSAT";
            this.btnCatalogoSAT.Size = new System.Drawing.Size(102, 28);
            this.btnCatalogoSAT.TabIndex = 8;
            this.btnCatalogoSAT.Text = "Catálogo SAT...";
            this.btnCatalogoSAT.Click += new System.EventHandler(this.btnCatalogoSAT_Click);
            this.btnCatalogoSAT.BackColor = System.Drawing.Color.White;
            this.btnCatalogoSAT.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCatalogoSAT.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnCatalogoSAT.FlatAppearance.BorderSize = 1;
            this.btnCatalogoSAT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCatalogoSAT.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCatalogoSAT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnCatalogoSAT.UseVisualStyleBackColor = false;
            // 
            // cmbConceptoFijo
            // 
            this.cmbConceptoFijo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbConceptoFijo.DropDownWidth = 520;
            this.cmbConceptoFijo.Location = new System.Drawing.Point(620, 10);
            this.cmbConceptoFijo.Name = "cmbConceptoFijo";
            this.cmbConceptoFijo.Size = new System.Drawing.Size(270, 23);
            this.cmbConceptoFijo.TabIndex = 1;
            this.cmbConceptoFijo.SelectedIndexChanged += new System.EventHandler(this.cmbConceptoFijo_SelectedIndexChanged);
            // 
            // nudCantidadFija
            // 
            this.nudCantidadFija.DecimalPlaces = 4;
            this.nudCantidadFija.Location = new System.Drawing.Point(620, 44);
            this.nudCantidadFija.Maximum = new decimal(new int[] {
            -1486618625,
            232830643,
            0,
            262144});
            this.nudCantidadFija.Name = "nudCantidadFija";
            this.nudCantidadFija.Size = new System.Drawing.Size(180, 23);
            this.nudCantidadFija.TabIndex = 2;
            this.nudCantidadFija.ThousandsSeparator = true;
            this.nudCantidadFija.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // txtObservacionesFija
            // 
            this.txtObservacionesFija.Location = new System.Drawing.Point(620, 80);
            this.txtObservacionesFija.MaxLength = 250;
            this.txtObservacionesFija.Name = "txtObservacionesFija";
            this.txtObservacionesFija.Size = new System.Drawing.Size(380, 23);
            this.txtObservacionesFija.TabIndex = 4;
            // 
            // chkActivaFija
            // 
            this.chkActivaFija.Checked = true;
            this.chkActivaFija.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActivaFija.Location = new System.Drawing.Point(820, 44);
            this.chkActivaFija.Name = "chkActivaFija";
            this.chkActivaFija.Size = new System.Drawing.Size(160, 24);
            this.chkActivaFija.TabIndex = 3;
            this.chkActivaFija.Text = "Activa";
            // 
            // btnGuardarFija
            // 
            this.btnGuardarFija.Location = new System.Drawing.Point(620, 124);
            this.btnGuardarFija.Name = "btnGuardarFija";
            this.btnGuardarFija.Size = new System.Drawing.Size(200, 34);
            this.btnGuardarFija.TabIndex = 6;
            this.btnGuardarFija.Text = "Guardar / actualizar concepto";
            this.btnGuardarFija.Click += new System.EventHandler(this.btnGuardarFija_Click);
            this.btnGuardarFija.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.btnGuardarFija.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardarFija.FlatAppearance.BorderSize = 0;
            this.btnGuardarFija.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardarFija.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGuardarFija.ForeColor = System.Drawing.Color.White;
            this.btnGuardarFija.UseVisualStyleBackColor = false;
            // 
            // btnDesactivarFija
            // 
            this.btnDesactivarFija.Location = new System.Drawing.Point(830, 124);
            this.btnDesactivarFija.Name = "btnDesactivarFija";
            this.btnDesactivarFija.Size = new System.Drawing.Size(170, 34);
            this.btnDesactivarFija.TabIndex = 7;
            this.btnDesactivarFija.Text = "Quitar del trabajador";
            this.btnDesactivarFija.Click += new System.EventHandler(this.btnDesactivarFija_Click);
            this.btnDesactivarFija.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnDesactivarFija.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDesactivarFija.FlatAppearance.BorderSize = 0;
            this.btnDesactivarFija.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDesactivarFija.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDesactivarFija.ForeColor = System.Drawing.Color.White;
            this.btnDesactivarFija.UseVisualStyleBackColor = false;
            // 
            // btnNuevaFija
            // 
            this.btnNuevaFija.Location = new System.Drawing.Point(490, 124);
            this.btnNuevaFija.Name = "btnNuevaFija";
            this.btnNuevaFija.Size = new System.Drawing.Size(120, 34);
            this.btnNuevaFija.TabIndex = 5;
            this.btnNuevaFija.Text = "Nueva";
            this.btnNuevaFija.Click += new System.EventHandler(this.btnNuevaFija_Click);
            this.btnNuevaFija.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnNuevaFija.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNuevaFija.FlatAppearance.BorderSize = 0;
            this.btnNuevaFija.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNuevaFija.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnNuevaFija.ForeColor = System.Drawing.Color.White;
            this.btnNuevaFija.UseVisualStyleBackColor = false;
            // 
            // lblConceptoFijo
            // 
            this.lblConceptoFijo.Location = new System.Drawing.Point(490, 12);
            this.lblConceptoFijo.Name = "lblConceptoFijo";
            this.lblConceptoFijo.Size = new System.Drawing.Size(118, 21);
            this.lblConceptoFijo.TabIndex = 9;
            this.lblConceptoFijo.Text = "Concepto SAT";
            // 
            // lblCantidadFija
            // 
            this.lblCantidadFija.Location = new System.Drawing.Point(490, 46);
            this.lblCantidadFija.Name = "lblCantidadFija";
            this.lblCantidadFija.Size = new System.Drawing.Size(118, 21);
            this.lblCantidadFija.TabIndex = 10;
            this.lblCantidadFija.Text = "Cantidad";
            // 
            // lblObsFija
            // 
            this.lblObsFija.Location = new System.Drawing.Point(490, 82);
            this.lblObsFija.Name = "lblObsFija";
            this.lblObsFija.Size = new System.Drawing.Size(118, 21);
            this.lblObsFija.TabIndex = 11;
            this.lblObsFija.Text = "Observaciones";
            // 
            // tabProcesos
            // 
            this.tabProcesos.BackColor = System.Drawing.Color.White;
            this.tabProcesos.Controls.Add(this.grpSituacion);
            this.tabProcesos.Controls.Add(this.grpSeparacion);
            this.tabProcesos.Controls.Add(this.grpPrestaciones);
            this.tabProcesos.Location = new System.Drawing.Point(4, 24);
            this.tabProcesos.Name = "tabProcesos";
            this.tabProcesos.Padding = new System.Windows.Forms.Padding(12);
            this.tabProcesos.Size = new System.Drawing.Size(1042, 300);
            this.tabProcesos.TabIndex = 5;
            this.tabProcesos.Text = "Procesos y prestaciones";
            // 
            // grpPrestaciones
            // 
            this.grpPrestaciones.Controls.Add(this.lblDescPrestaciones);
            this.grpPrestaciones.Controls.Add(this.btnVacaciones);
            this.grpPrestaciones.Controls.Add(this.btnAguinaldo);
            this.grpPrestaciones.Controls.Add(this.btnCreditos);
            this.grpPrestaciones.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpPrestaciones.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.grpPrestaciones.Location = new System.Drawing.Point(18, 16);
            this.grpPrestaciones.Name = "grpPrestaciones";
            this.grpPrestaciones.Size = new System.Drawing.Size(610, 145);
            this.grpPrestaciones.TabIndex = 0;
            this.grpPrestaciones.TabStop = false;
            this.grpPrestaciones.Text = "Prestaciones y créditos del trabajador";
            // 
            // lblDescPrestaciones
            // 
            this.lblDescPrestaciones.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblDescPrestaciones.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblDescPrestaciones.Location = new System.Drawing.Point(16, 26);
            this.lblDescPrestaciones.Name = "lblDescPrestaciones";
            this.lblDescPrestaciones.Size = new System.Drawing.Size(575, 34);
            this.lblDescPrestaciones.TabIndex = 3;
            this.lblDescPrestaciones.Text = "Administre vacaciones, aguinaldo y créditos INFONAVIT, FONACOT o préstamos del trabajador.";
            // 
            // btnVacaciones
            // 
            this.btnVacaciones.Location = new System.Drawing.Point(16, 74);
            this.btnVacaciones.Name = "btnVacaciones";
            this.btnVacaciones.Size = new System.Drawing.Size(180, 44);
            this.btnVacaciones.TabIndex = 0;
            this.btnVacaciones.Text = "Vacaciones y saldos";
            this.btnVacaciones.Click += new System.EventHandler(this.btnVacaciones_Click);
            this.btnVacaciones.BackColor = System.Drawing.Color.White;
            this.btnVacaciones.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVacaciones.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnVacaciones.FlatAppearance.BorderSize = 1;
            this.btnVacaciones.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVacaciones.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnVacaciones.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnVacaciones.UseVisualStyleBackColor = false;
            // 
            // btnAguinaldo
            // 
            this.btnAguinaldo.Location = new System.Drawing.Point(212, 74);
            this.btnAguinaldo.Name = "btnAguinaldo";
            this.btnAguinaldo.Size = new System.Drawing.Size(180, 44);
            this.btnAguinaldo.TabIndex = 1;
            this.btnAguinaldo.Text = "Cálculo de aguinaldo";
            this.btnAguinaldo.Click += new System.EventHandler(this.btnAguinaldo_Click);
            this.btnAguinaldo.BackColor = System.Drawing.Color.White;
            this.btnAguinaldo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAguinaldo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnAguinaldo.FlatAppearance.BorderSize = 1;
            this.btnAguinaldo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAguinaldo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnAguinaldo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnAguinaldo.UseVisualStyleBackColor = false;
            // 
            // btnCreditos
            // 
            this.btnCreditos.Location = new System.Drawing.Point(408, 74);
            this.btnCreditos.Name = "btnCreditos";
            this.btnCreditos.Size = new System.Drawing.Size(185, 44);
            this.btnCreditos.TabIndex = 2;
            this.btnCreditos.Text = "Créditos y préstamos";
            this.btnCreditos.Click += new System.EventHandler(this.btnCreditos_Click);
            this.btnCreditos.BackColor = System.Drawing.Color.White;
            this.btnCreditos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCreditos.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnCreditos.FlatAppearance.BorderSize = 1;
            this.btnCreditos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreditos.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCreditos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnCreditos.UseVisualStyleBackColor = false;
            // 
            // grpSeparacion
            // 
            this.grpSeparacion.Controls.Add(this.lblDescSeparacion);
            this.grpSeparacion.Controls.Add(this.btnBajaFiniquito);
            this.grpSeparacion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpSeparacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.grpSeparacion.Location = new System.Drawing.Point(648, 16);
            this.grpSeparacion.Name = "grpSeparacion";
            this.grpSeparacion.Size = new System.Drawing.Size(370, 145);
            this.grpSeparacion.TabIndex = 1;
            this.grpSeparacion.TabStop = false;
            this.grpSeparacion.Text = "Terminación de relación laboral";
            // 
            // lblDescSeparacion
            // 
            this.lblDescSeparacion.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblDescSeparacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblDescSeparacion.Location = new System.Drawing.Point(16, 26);
            this.lblDescSeparacion.Name = "lblDescSeparacion";
            this.lblDescSeparacion.Size = new System.Drawing.Size(338, 34);
            this.lblDescSeparacion.TabIndex = 1;
            this.lblDescSeparacion.Text = "Calcula el finiquito o la liquidación con las fórmulas del catálogo y registra la baja.";
            // 
            // grpSituacion
            // 
            this.grpSituacion.Controls.Add(this.lblSituacion);
            this.grpSituacion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpSituacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.grpSituacion.Location = new System.Drawing.Point(18, 170);
            this.grpSituacion.Name = "grpSituacion";
            this.grpSituacion.Size = new System.Drawing.Size(1000, 115);
            this.grpSituacion.TabIndex = 2;
            this.grpSituacion.TabStop = false;
            this.grpSituacion.Text = "Situación actual del trabajador";
            // 
            // lblSituacion
            // 
            this.lblSituacion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSituacion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.lblSituacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblSituacion.Name = "lblSituacion";
            this.lblSituacion.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.lblSituacion.TabIndex = 0;
            this.lblSituacion.Text = "Seleccione un empleado guardado para ver vacaciones, créditos, incapacidades y día de descanso.";
            // 
            // btnBajaFiniquito
            // 
            this.btnBajaFiniquito.Location = new System.Drawing.Point(16, 74);
            this.btnBajaFiniquito.Name = "btnBajaFiniquito";
            this.btnBajaFiniquito.Size = new System.Drawing.Size(338, 44);
            this.btnBajaFiniquito.TabIndex = 0;
            this.btnBajaFiniquito.Text = "Baja y finiquito...";
            this.btnBajaFiniquito.Click += new System.EventHandler(this.btnBajaFiniquito_Click);
            this.btnBajaFiniquito.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnBajaFiniquito.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBajaFiniquito.FlatAppearance.BorderSize = 0;
            this.btnBajaFiniquito.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBajaFiniquito.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnBajaFiniquito.ForeColor = System.Drawing.Color.White;
            this.btnBajaFiniquito.UseVisualStyleBackColor = false;
            // 
            // pnlBotones
            // 
            this.pnlBotones.BackColor = System.Drawing.Color.White;
            this.pnlBotones.Controls.Add(this.lblModo);
            this.pnlBotones.Controls.Add(this.lblObligatorios);
            this.pnlBotones.Controls.Add(this.btnNuevo);
            this.pnlBotones.Controls.Add(this.btnCancelar);
            this.pnlBotones.Controls.Add(this.btnEditar);
            this.pnlBotones.Controls.Add(this.btnGuardar);
            this.pnlBotones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBotones.Location = new System.Drawing.Point(0, 642);
            this.pnlBotones.Name = "pnlBotones";
            this.pnlBotones.Size = new System.Drawing.Size(1050, 62);
            this.pnlBotones.TabIndex = 3;
            // 
            // lblModo
            // 
            this.lblModo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblModo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblModo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblModo.Location = new System.Drawing.Point(750, 11);
            this.lblModo.Name = "lblModo";
            this.lblModo.Size = new System.Drawing.Size(290, 20);
            this.lblModo.TabIndex = 4;
            this.lblModo.Text = "Visualizando empleado";
            this.lblModo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblObligatorios
            // 
            this.lblObligatorios.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblObligatorios.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblObligatorios.Location = new System.Drawing.Point(750, 33);
            this.lblObligatorios.Name = "lblObligatorios";
            this.lblObligatorios.Size = new System.Drawing.Size(290, 20);
            this.lblObligatorios.TabIndex = 5;
            this.lblObligatorios.Text = "* Campos obligatorios";
            this.lblObligatorios.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnNuevo
            // 
            this.btnNuevo.CausesValidation = false;
            this.btnNuevo.Location = new System.Drawing.Point(15, 11);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(135, 40);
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
            // btnCancelar
            // 
            this.btnCancelar.CausesValidation = false;
            this.btnCancelar.Location = new System.Drawing.Point(456, 11);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(135, 40);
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
            // btnEditar
            // 
            this.btnEditar.Location = new System.Drawing.Point(309, 11);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(135, 40);
            this.btnEditar.TabIndex = 2;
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
            this.btnGuardar.Location = new System.Drawing.Point(162, 11);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(135, 40);
            this.btnGuardar.TabIndex = 1;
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
            // pnlLista
            // 
            this.pnlLista.Controls.Add(this.dgvEmpleados);
            this.pnlLista.Controls.Add(this.pnlBusqueda);
            this.pnlLista.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLista.Location = new System.Drawing.Point(0, 64);
            this.pnlLista.Name = "pnlLista";
            this.pnlLista.Padding = new System.Windows.Forms.Padding(15, 10, 15, 5);
            this.pnlLista.Size = new System.Drawing.Size(1050, 250);
            this.pnlLista.TabIndex = 1;
            // 
            // dgvEmpleados
            // 
            this.dgvEmpleados.AutoGenerateColumns = false;
            this.dgvEmpleados.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            this.dgvEmpleados.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvEmpleados.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNumeroEmpleado, this.colNombreCompleto, this.colEmpresa, this.colPuesto, this.colEstatus});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            this.dgvEmpleados.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvEmpleados.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvEmpleados.Location = new System.Drawing.Point(15, 54);
            this.dgvEmpleados.MultiSelect = false;
            this.dgvEmpleados.Name = "dgvEmpleados";
            this.dgvEmpleados.ReadOnly = true;
            this.dgvEmpleados.Size = new System.Drawing.Size(1020, 191);
            this.dgvEmpleados.TabIndex = 1;
            this.dgvEmpleados.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvEmpleados_CellClick);
            this.dgvEmpleados.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvEmpleados_CellFormatting);
            this.dgvEmpleados.AllowUserToResizeRows = false;
            this.dgvEmpleados.BackgroundColor = System.Drawing.Color.White;
            this.dgvEmpleados.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvEmpleados.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvEmpleados.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvEmpleados.ColumnHeadersHeight = 34;
            this.dgvEmpleados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvEmpleados.EnableHeadersVisualStyles = false;
            this.dgvEmpleados.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvEmpleados.RowHeadersVisible = false;
            this.dgvEmpleados.RowTemplate.Height = 28;
            this.dgvEmpleados.AllowUserToAddRows = false;
            this.dgvEmpleados.AllowUserToDeleteRows = false;
            this.dgvEmpleados.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEmpleados.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            // 
            // colNumeroEmpleado
            // 
            this.colNumeroEmpleado.DataPropertyName = "NumeroEmpleado";
            this.colNumeroEmpleado.FillWeight = 15F;
            this.colNumeroEmpleado.HeaderText = "No. empleado";
            this.colNumeroEmpleado.Name = "colNumeroEmpleado";
            // 
            // colNombreCompleto
            // 
            this.colNombreCompleto.DataPropertyName = "NombreCompleto";
            this.colNombreCompleto.FillWeight = 30F;
            this.colNombreCompleto.HeaderText = "Nombre";
            this.colNombreCompleto.Name = "colNombreCompleto";
            // 
            // colEmpresa
            // 
            this.colEmpresa.DataPropertyName = "Empresa";
            this.colEmpresa.FillWeight = 25F;
            this.colEmpresa.HeaderText = "Empresa";
            this.colEmpresa.Name = "colEmpresa";
            // 
            // colPuesto
            // 
            this.colPuesto.DataPropertyName = "Puesto";
            this.colPuesto.FillWeight = 20F;
            this.colPuesto.HeaderText = "Puesto";
            this.colPuesto.Name = "colPuesto";
            // 
            // colEstatus
            // 
            this.colEstatus.DataPropertyName = "Estatus";
            this.colEstatus.FillWeight = 10F;
            this.colEstatus.HeaderText = "Estatus";
            this.colEstatus.Name = "colEstatus";
            // 
            // pnlBusqueda
            // 
            this.pnlBusqueda.Controls.Add(this.lblConteo);
            this.pnlBusqueda.Controls.Add(this.lblEmpresaFiltro);
            this.pnlBusqueda.Controls.Add(this.lblFiltroEmpresa);
            this.pnlBusqueda.Controls.Add(this.chkSoloActivos);
            this.pnlBusqueda.Controls.Add(this.txtBuscar);
            this.pnlBusqueda.Controls.Add(this.lblBuscar);
            this.pnlBusqueda.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBusqueda.Location = new System.Drawing.Point(15, 10);
            this.pnlBusqueda.Name = "pnlBusqueda";
            this.pnlBusqueda.Size = new System.Drawing.Size(1020, 44);
            this.pnlBusqueda.TabIndex = 0;
            // 
            // lblConteo
            // 
            this.lblConteo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblConteo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblConteo.Location = new System.Drawing.Point(767, 12);
            this.lblConteo.Name = "lblConteo";
            this.lblConteo.Size = new System.Drawing.Size(250, 20);
            this.lblConteo.TabIndex = 3;
            this.lblConteo.Text = "0 registros";
            this.lblConteo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblEmpresaFiltro
            // 
            this.lblEmpresaFiltro.AutoEllipsis = true;
            this.lblEmpresaFiltro.Location = new System.Drawing.Point(550, 12);
            this.lblEmpresaFiltro.Name = "lblEmpresaFiltro";
            this.lblEmpresaFiltro.Size = new System.Drawing.Size(205, 23);
            // 
            // lblFiltroEmpresa
            // 
            this.lblFiltroEmpresa.AutoSize = true;
            this.lblFiltroEmpresa.Location = new System.Drawing.Point(495, 12);
            this.lblFiltroEmpresa.Name = "lblFiltroEmpresa";
            this.lblFiltroEmpresa.Size = new System.Drawing.Size(55, 15);
            this.lblFiltroEmpresa.TabIndex = 4;
            this.lblFiltroEmpresa.Text = "Empresa:";
            // 
            // chkSoloActivos
            // 
            this.chkSoloActivos.AutoSize = true;
            this.chkSoloActivos.Checked = true;
            this.chkSoloActivos.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkSoloActivos.Location = new System.Drawing.Point(338, 11);
            this.chkSoloActivos.Name = "chkSoloActivos";
            this.chkSoloActivos.Size = new System.Drawing.Size(150, 19);
            this.chkSoloActivos.TabIndex = 2;
            this.chkSoloActivos.Text = "Solo empleados activos";
            this.chkSoloActivos.UseVisualStyleBackColor = true;
            this.chkSoloActivos.CheckedChanged += new System.EventHandler(this.chkSoloActivos_CheckedChanged);
            // 
            // txtBuscar
            // 
            this.txtBuscar.Location = new System.Drawing.Point(74, 9);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(250, 23);
            this.txtBuscar.TabIndex = 1;
            this.txtBuscar.TextChanged += new System.EventHandler(this.txtBuscar_TextChanged);
            // 
            // lblBuscar
            // 
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Location = new System.Drawing.Point(9, 12);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(45, 15);
            this.lblBuscar.TabIndex = 0;
            this.lblBuscar.Text = "Buscar:";
            // 
            // pnlEncabezado
            // 
            this.pnlEncabezado.Controls.Add(this.pnlLineaEncabezado);
            this.pnlEncabezado.Controls.Add(this.lblSubtitulo);
            this.pnlEncabezado.Controls.Add(this.lblTitulo);
            this.pnlEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEncabezado.Location = new System.Drawing.Point(0, 0);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.TabIndex = 0;
            this.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.pnlEncabezado.Size = new System.Drawing.Size(1050, 64);
            this.pnlLineaEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.pnlLineaEncabezado.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlLineaEncabezado.Location = new System.Drawing.Point(0, 61);
            this.pnlLineaEncabezado.Name = "pnlLineaEncabezado";
            this.pnlLineaEncabezado.Size = new System.Drawing.Size(1050, 3);
            this.pnlLineaEncabezado.TabIndex = 2;
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(544, 15);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Expediente completo: datos generales, fiscales, IMSS/salario y contrato. Seleccio" +
    "ne una fila para editar.";
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(21, 38);
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(104, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Empleados";
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(20, 8);
            // 
            // FrmCatEmpleados
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1050, 704);
            this.Controls.Add(this.tabEmpleado);
            this.Controls.Add(this.pnlBotones);
            this.Controls.Add(this.pnlLista);
            this.Controls.Add(this.pnlEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmCatEmpleados";
            this.Text = "Catálogo de empleados";
            this.Load += new System.EventHandler(this.FrmCatEmpleados_Load);
            this.tabEmpleado.ResumeLayout(false);
            this.tabGenerales.ResumeLayout(false);
            this.tabGenerales.PerformLayout();
            this.tabFiscales.ResumeLayout(false);
            this.tabFiscales.PerformLayout();
            this.tabIMSS.ResumeLayout(false);
            this.tabIMSS.PerformLayout();
            this.tabContrato.ResumeLayout(false);
            this.tabContrato.PerformLayout();
            this.tabIncidenciasFijas.ResumeLayout(false);
            this.tabIncidenciasFijas.PerformLayout();
            this.tabConceptos.ResumeLayout(false);
            this.tabPercepcionesFijas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvIncidenciasFijas)).EndInit();
            this.tabDeduccionesFijas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDeduccionesFijas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidadFija)).EndInit();
            this.tabProcesos.ResumeLayout(false);
            this.grpPrestaciones.ResumeLayout(false);
            this.grpSeparacion.ResumeLayout(false);
            this.grpSituacion.ResumeLayout(false);
            this.pnlBotones.ResumeLayout(false);
            this.pnlLista.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmpleados)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errValidacion)).EndInit();
            this.pnlBusqueda.ResumeLayout(false);
            this.pnlBusqueda.PerformLayout();
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabEmpleado;
        private System.Windows.Forms.TabPage tabGenerales;
        private System.Windows.Forms.TextBox txtNacionalidad;
        private System.Windows.Forms.Label lblNacionalidad;
        private System.Windows.Forms.ComboBox cmbEstadoCivil;
        private System.Windows.Forms.Label lblEstadoCivil;
        private System.Windows.Forms.ComboBox cmbSexo;
        private System.Windows.Forms.Label lblSexo;
        private System.Windows.Forms.DateTimePicker dtpFechaNacimiento;
        private System.Windows.Forms.Label lblFechaNacimiento;
        private System.Windows.Forms.DateTimePicker dtpFechaIngreso;
        private System.Windows.Forms.Label lblFechaIngreso;
        private System.Windows.Forms.TextBox txtApellidoMaterno;
        private System.Windows.Forms.Label lblApellidoMaterno;
        private System.Windows.Forms.TextBox txtApellidoPaterno;
        private System.Windows.Forms.Label lblApellidoPaterno;
        private System.Windows.Forms.TextBox txtNombres;
        private System.Windows.Forms.Label lblNombres;
        private System.Windows.Forms.ComboBox cmbEstatus;
        private System.Windows.Forms.Label lblEstatus;
        private System.Windows.Forms.TextBox txtNumeroEmpleado;
        private System.Windows.Forms.Label lblNumeroEmpleado;
        private System.Windows.Forms.Label lblEmpresaActual;
        private System.Windows.Forms.Label lblEmpresa;
        private System.Windows.Forms.TabPage tabFiscales;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.ComboBox cmbEstadoFiscal;
        private System.Windows.Forms.Label lblEstadoFiscal;
        private System.Windows.Forms.TextBox txtCodigoPostal;
        private System.Windows.Forms.Label lblCodigoPostal;
        private System.Windows.Forms.ComboBox cmbRegimenFiscal;
        private System.Windows.Forms.Label lblRegimenFiscal;
        private System.Windows.Forms.TextBox txtCURP;
        private System.Windows.Forms.Label lblCURP;
        private System.Windows.Forms.TextBox txtRFC;
        private System.Windows.Forms.ErrorProvider errValidacion;
        private System.Windows.Forms.Label lblRFC;
        private System.Windows.Forms.TabPage tabIMSS;
        private System.Windows.Forms.TextBox txtCLABE;
        private System.Windows.Forms.Label lblCLABE;
        private System.Windows.Forms.ComboBox cmbBanco;
        private System.Windows.Forms.Label lblBanco;
        private System.Windows.Forms.ComboBox cmbFormaPago;
        private System.Windows.Forms.Label lblFormaPago;
        private System.Windows.Forms.Label lblFactor;
        private System.Windows.Forms.Button btnCalcularSDI;
        private System.Windows.Forms.TextBox txtSBC;
        private System.Windows.Forms.Label lblSBC;
        private System.Windows.Forms.TextBox txtSDI;
        private System.Windows.Forms.Label lblSDI;
        private System.Windows.Forms.ComboBox cmbRiesgo;
        private System.Windows.Forms.Label lblRiesgo;
        private System.Windows.Forms.TextBox txtSalarioDiario;
        private System.Windows.Forms.Label lblSalarioDiario;
        private System.Windows.Forms.TextBox txtNSS;
        private System.Windows.Forms.Label lblNSS;
        private System.Windows.Forms.TabPage tabContrato;
        private System.Windows.Forms.ComboBox cmbTurno;
        private System.Windows.Forms.Label lblTurno;
        private System.Windows.Forms.Button btnCatalogoTurnos;
        private System.Windows.Forms.ComboBox cmbPuesto;
        private System.Windows.Forms.Label lblPuesto;
        private System.Windows.Forms.ComboBox cmbDepartamento;
        private System.Windows.Forms.ComboBox cmbCentroCosto;
        private System.Windows.Forms.Label lblCentroCosto;
        private System.Windows.Forms.Label lblDepartamento;
        private System.Windows.Forms.DateTimePicker dtpFechaInicioContrato;
        private System.Windows.Forms.Label lblFechaInicioContrato;
        private System.Windows.Forms.ComboBox cmbZonaSMG;
        private System.Windows.Forms.ComboBox cmbDiasSemana;
        private System.Windows.Forms.Label lblDiasSemana;
        private System.Windows.Forms.Button btnDiasJornada;
        private System.Windows.Forms.Label lblZonaSMG;
        private System.Windows.Forms.ComboBox cmbTipoPeriodo;
        private System.Windows.Forms.Label lblTipoPeriodo;
        private System.Windows.Forms.ComboBox cmbTipoJornada;
        private System.Windows.Forms.Label lblTipoJornada;
        private System.Windows.Forms.ComboBox cmbTipoRegimen;
        private System.Windows.Forms.Label lblTipoRegimen;
        private System.Windows.Forms.ComboBox cmbTipoContrato;
        private System.Windows.Forms.Label lblTipoContrato;
        private System.Windows.Forms.Panel pnlBotones;
        private System.Windows.Forms.Label lblModo;
        private System.Windows.Forms.Label lblObligatorios;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Panel pnlLista;
        private System.Windows.Forms.DataGridView dgvEmpleados;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNumeroEmpleado;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNombreCompleto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmpresa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPuesto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPercFijaConcepto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPercFijaCantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPercFijaTipo;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colPercFijaActiva;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDedFijaConcepto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDedFijaCantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDedFijaTipo;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colDedFijaActiva;
        private System.Windows.Forms.Panel pnlBusqueda;
        private System.Windows.Forms.Label lblConteo;
        private System.Windows.Forms.Label lblEmpresaFiltro;
        private System.Windows.Forms.Label lblFiltroEmpresa;
        private System.Windows.Forms.CheckBox chkSoloActivos;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Panel pnlLineaEncabezado;
    }
}
