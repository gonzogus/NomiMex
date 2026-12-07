namespace NomiMex.Presentacion.Formularios
{
    partial class FrmCatEmpleados
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TabPage TabIncidenciasFijas;
        private System.Windows.Forms.CheckBox ChkCalculaIMSS;
        private System.Windows.Forms.CheckBox ChkRetieneISR;
        private System.Windows.Forms.CheckBox ChkAplicaSubsidio;
        private System.Windows.Forms.Label LblConceptosBase;
        private System.Windows.Forms.TabControl TabConceptos;
        private System.Windows.Forms.TabPage TabPercepcionesFijas;
        private System.Windows.Forms.TabPage TabDeduccionesFijas;
        private System.Windows.Forms.DataGridView DgvIncidenciasFijas;
        private System.Windows.Forms.DataGridView DgvDeduccionesFijas;
        private System.Windows.Forms.ComboBox CmbConceptoFijo;
        private System.Windows.Forms.NumericUpDown NudCantidadFija;
        private System.Windows.Forms.TextBox TxtObservacionesFija;
        private System.Windows.Forms.CheckBox ChkActivaFija;
        private System.Windows.Forms.Button BtnGuardarFija;
        private System.Windows.Forms.Button BtnDesactivarFija;
        private System.Windows.Forms.Button BtnNuevaFija;
        private System.Windows.Forms.Label LblConceptoFijo;
        private System.Windows.Forms.Label LblCantidadFija;
        private System.Windows.Forms.Label LblObsFija;
        private System.Windows.Forms.Button BtnCatalogoSAT;

        // Nueva pestaña de Procesos del Empleado
        private System.Windows.Forms.TabPage TabProcesos;
        private System.Windows.Forms.GroupBox GrpPrestaciones;
        private System.Windows.Forms.GroupBox GrpSeparacion;
        private System.Windows.Forms.Label LblDescPrestaciones;
        private System.Windows.Forms.Label LblDescSeparacion;
        private System.Windows.Forms.Button BtnVacaciones;
        private System.Windows.Forms.Button BtnAguinaldo;
        private System.Windows.Forms.Button BtnCreditos;
        private System.Windows.Forms.Button BtnBajaFiniquito;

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
            this.components = new System.ComponentModel.Container();
            this.ErrValidacion = new System.Windows.Forms.ErrorProvider(this.components);
            this.TabEmpleado = new System.Windows.Forms.TabControl();
            this.TabGenerales = new System.Windows.Forms.TabPage();
            this.TxtNacionalidad = new System.Windows.Forms.TextBox();
            this.LblNacionalidad = new System.Windows.Forms.Label();
            this.CmbEstadoCivil = new System.Windows.Forms.ComboBox();
            this.LblEstadoCivil = new System.Windows.Forms.Label();
            this.CmbSexo = new System.Windows.Forms.ComboBox();
            this.LblSexo = new System.Windows.Forms.Label();
            this.DtpFechaNacimiento = new System.Windows.Forms.DateTimePicker();
            this.LblFechaNacimiento = new System.Windows.Forms.Label();
            this.DtpFechaIngreso = new System.Windows.Forms.DateTimePicker();
            this.LblFechaIngreso = new System.Windows.Forms.Label();
            this.TxtApellidoMaterno = new System.Windows.Forms.TextBox();
            this.LblApellidoMaterno = new System.Windows.Forms.Label();
            this.TxtApellidoPaterno = new System.Windows.Forms.TextBox();
            this.LblApellidoPaterno = new System.Windows.Forms.Label();
            this.TxtNombres = new System.Windows.Forms.TextBox();
            this.LblNombres = new System.Windows.Forms.Label();
            this.CmbEstatus = new System.Windows.Forms.ComboBox();
            this.LblEstatus = new System.Windows.Forms.Label();
            this.TxtNumeroEmpleado = new System.Windows.Forms.TextBox();
            this.LblNumeroEmpleado = new System.Windows.Forms.Label();
            this.LblEmpresaActual = new System.Windows.Forms.Label();
            this.LblEmpresa = new System.Windows.Forms.Label();
            this.TabFiscales = new System.Windows.Forms.TabPage();
            this.TxtTelefono = new System.Windows.Forms.TextBox();
            this.LblTelefono = new System.Windows.Forms.Label();
            this.TxtEmail = new System.Windows.Forms.TextBox();
            this.LblEmail = new System.Windows.Forms.Label();
            this.CmbEstadoFiscal = new System.Windows.Forms.ComboBox();
            this.LblEstadoFiscal = new System.Windows.Forms.Label();
            this.TxtCodigoPostal = new System.Windows.Forms.TextBox();
            this.LblCodigoPostal = new System.Windows.Forms.Label();
            this.CmbRegimenFiscal = new System.Windows.Forms.ComboBox();
            this.LblRegimenFiscal = new System.Windows.Forms.Label();
            this.TxtCURP = new System.Windows.Forms.TextBox();
            this.LblCURP = new System.Windows.Forms.Label();
            this.TxtRFC = new System.Windows.Forms.TextBox();
            this.LblRFC = new System.Windows.Forms.Label();
            this.TabIMSS = new System.Windows.Forms.TabPage();
            this.ChkCalculaIMSS = new System.Windows.Forms.CheckBox();
            this.ChkRetieneISR = new System.Windows.Forms.CheckBox();
            this.ChkAplicaSubsidio = new System.Windows.Forms.CheckBox();
            this.LblConceptosBase = new System.Windows.Forms.Label();
            this.TxtCLABE = new System.Windows.Forms.TextBox();
            this.LblCLABE = new System.Windows.Forms.Label();
            this.CmbBanco = new System.Windows.Forms.ComboBox();
            this.LblBanco = new System.Windows.Forms.Label();
            this.CmbFormaPago = new System.Windows.Forms.ComboBox();
            this.LblFormaPago = new System.Windows.Forms.Label();
            this.LblFactor = new System.Windows.Forms.Label();
            this.BtnCalcularSDI = new System.Windows.Forms.Button();
            this.TxtSBC = new System.Windows.Forms.TextBox();
            this.LblSBC = new System.Windows.Forms.Label();
            this.TxtSDI = new System.Windows.Forms.TextBox();
            this.LblSDI = new System.Windows.Forms.Label();
            this.CmbRiesgo = new System.Windows.Forms.ComboBox();
            this.LblRiesgo = new System.Windows.Forms.Label();
            this.TxtSalarioDiario = new System.Windows.Forms.TextBox();
            this.LblSalarioDiario = new System.Windows.Forms.Label();
            this.TxtNSS = new System.Windows.Forms.TextBox();
            this.LblNSS = new System.Windows.Forms.Label();
            this.TabContrato = new System.Windows.Forms.TabPage();
            this.CmbTurno = new System.Windows.Forms.ComboBox();
            this.LblTurno = new System.Windows.Forms.Label();
            this.BtnCatalogoTurnos = new System.Windows.Forms.Button();
            this.CmbPuesto = new System.Windows.Forms.ComboBox();
            this.LblPuesto = new System.Windows.Forms.Label();
            this.CmbDepartamento = new System.Windows.Forms.ComboBox();
            this.CmbCentroCosto = new System.Windows.Forms.ComboBox();
            this.LblCentroCosto = new System.Windows.Forms.Label();
            this.LblDepartamento = new System.Windows.Forms.Label();
            this.DtpFechaInicioContrato = new System.Windows.Forms.DateTimePicker();
            this.LblFechaInicioContrato = new System.Windows.Forms.Label();
            this.CmbZonaSMG = new System.Windows.Forms.ComboBox();
            this.CmbDiasSemana = new System.Windows.Forms.ComboBox();
            this.LblDiasSemana = new System.Windows.Forms.Label();
            this.BtnDiasJornada = new System.Windows.Forms.Button();
            this.LblZonaSMG = new System.Windows.Forms.Label();
            this.CmbTipoPeriodo = new System.Windows.Forms.ComboBox();
            this.LblTipoPeriodo = new System.Windows.Forms.Label();
            this.CmbTipoJornada = new System.Windows.Forms.ComboBox();
            this.LblTipoJornada = new System.Windows.Forms.Label();
            this.CmbTipoRegimen = new System.Windows.Forms.ComboBox();
            this.LblTipoRegimen = new System.Windows.Forms.Label();
            this.CmbTipoContrato = new System.Windows.Forms.ComboBox();
            this.LblTipoContrato = new System.Windows.Forms.Label();
            this.TabIncidenciasFijas = new System.Windows.Forms.TabPage();
            this.TabConceptos = new System.Windows.Forms.TabControl();
            this.TabPercepcionesFijas = new System.Windows.Forms.TabPage();
            this.DgvIncidenciasFijas = new System.Windows.Forms.DataGridView();
            this.colPercFijaConcepto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPercFijaCantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPercFijaTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPercFijaActiva = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.TabDeduccionesFijas = new System.Windows.Forms.TabPage();
            this.DgvDeduccionesFijas = new System.Windows.Forms.DataGridView();
            this.colDedFijaConcepto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDedFijaCantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDedFijaTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDedFijaActiva = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.BtnCatalogoSAT = new System.Windows.Forms.Button();
            this.CmbConceptoFijo = new System.Windows.Forms.ComboBox();
            this.NudCantidadFija = new System.Windows.Forms.NumericUpDown();
            this.TxtObservacionesFija = new System.Windows.Forms.TextBox();
            this.ChkActivaFija = new System.Windows.Forms.CheckBox();
            this.BtnGuardarFija = new System.Windows.Forms.Button();
            this.BtnDesactivarFija = new System.Windows.Forms.Button();
            this.BtnNuevaFija = new System.Windows.Forms.Button();
            this.LblConceptoFijo = new System.Windows.Forms.Label();
            this.LblCantidadFija = new System.Windows.Forms.Label();
            this.LblObsFija = new System.Windows.Forms.Label();
            this.TabProcesos = new System.Windows.Forms.TabPage();
            this.GrpPrestaciones = new System.Windows.Forms.GroupBox();
            this.LblDescPrestaciones = new System.Windows.Forms.Label();
            this.BtnVacaciones = new System.Windows.Forms.Button();
            this.BtnAguinaldo = new System.Windows.Forms.Button();
            this.BtnCreditos = new System.Windows.Forms.Button();
            this.GrpSeparacion = new System.Windows.Forms.GroupBox();
            this.LblDescSeparacion = new System.Windows.Forms.Label();
            this.BtnBajaFiniquito = new System.Windows.Forms.Button();
            this.PnlBotones = new System.Windows.Forms.Panel();
            this.LblModo = new System.Windows.Forms.Label();
            this.LblObligatorios = new System.Windows.Forms.Label();
            this.BtnNuevo = new System.Windows.Forms.Button();
            this.BtnCancelar = new System.Windows.Forms.Button();
            this.BtnEditar = new System.Windows.Forms.Button();
            this.BtnGuardar = new System.Windows.Forms.Button();
            this.PnlLista = new System.Windows.Forms.Panel();
            this.DgvEmpleados = new System.Windows.Forms.DataGridView();
            this.colNumeroEmpleado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNombreCompleto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmpresa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPuesto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PnlBusqueda = new System.Windows.Forms.Panel();
            this.LblConteo = new System.Windows.Forms.Label();
            this.LblEmpresaFiltro = new System.Windows.Forms.Label();
            this.LblFiltroEmpresa = new System.Windows.Forms.Label();
            this.ChkSoloActivos = new System.Windows.Forms.CheckBox();
            this.TxtBuscar = new System.Windows.Forms.TextBox();
            this.LblBuscar = new System.Windows.Forms.Label();
            this.PnlEncabezado = new System.Windows.Forms.Panel();
            this.LblSubtitulo = new System.Windows.Forms.Label();
            this.LblTitulo = new System.Windows.Forms.Label();
            this.TabEmpleado.SuspendLayout();
            this.TabGenerales.SuspendLayout();
            this.TabFiscales.SuspendLayout();
            this.TabIMSS.SuspendLayout();
            this.TabContrato.SuspendLayout();
            this.TabIncidenciasFijas.SuspendLayout();
            this.TabConceptos.SuspendLayout();
            this.TabPercepcionesFijas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvIncidenciasFijas)).BeginInit();
            this.TabDeduccionesFijas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvDeduccionesFijas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NudCantidadFija)).BeginInit();
            this.TabProcesos.SuspendLayout();
            this.GrpPrestaciones.SuspendLayout();
            this.GrpSeparacion.SuspendLayout();
            this.PnlBotones.SuspendLayout();
            this.PnlLista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvEmpleados)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ErrValidacion)).BeginInit();
            this.PnlBusqueda.SuspendLayout();
            this.PnlEncabezado.SuspendLayout();
            this.SuspendLayout();
            // 
            // ErrValidacion
            // 
            this.ErrValidacion.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.ErrValidacion.ContainerControl = this;
            // 
            // TabEmpleado
            // 
            this.TabEmpleado.Controls.Add(this.TabGenerales);
            this.TabEmpleado.Controls.Add(this.TabFiscales);
            this.TabEmpleado.Controls.Add(this.TabIMSS);
            this.TabEmpleado.Controls.Add(this.TabContrato);
            this.TabEmpleado.Controls.Add(this.TabIncidenciasFijas);
            this.TabEmpleado.Controls.Add(this.TabProcesos);
            this.TabEmpleado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TabEmpleado.Location = new System.Drawing.Point(0, 314);
            this.TabEmpleado.Name = "TabEmpleado";
            this.TabEmpleado.SelectedIndex = 0;
            this.TabEmpleado.Size = new System.Drawing.Size(1050, 328);
            this.TabEmpleado.TabIndex = 0;
            // 
            // TabGenerales
            // 
            this.TabGenerales.AutoScroll = true;
            this.TabGenerales.BackColor = System.Drawing.Color.White;
            this.TabGenerales.Controls.Add(this.TxtNacionalidad);
            this.TabGenerales.Controls.Add(this.LblNacionalidad);
            this.TabGenerales.Controls.Add(this.CmbEstadoCivil);
            this.TabGenerales.Controls.Add(this.LblEstadoCivil);
            this.TabGenerales.Controls.Add(this.CmbSexo);
            this.TabGenerales.Controls.Add(this.LblSexo);
            this.TabGenerales.Controls.Add(this.DtpFechaNacimiento);
            this.TabGenerales.Controls.Add(this.LblFechaNacimiento);
            this.TabGenerales.Controls.Add(this.DtpFechaIngreso);
            this.TabGenerales.Controls.Add(this.LblFechaIngreso);
            this.TabGenerales.Controls.Add(this.TxtApellidoMaterno);
            this.TabGenerales.Controls.Add(this.LblApellidoMaterno);
            this.TabGenerales.Controls.Add(this.TxtApellidoPaterno);
            this.TabGenerales.Controls.Add(this.LblApellidoPaterno);
            this.TabGenerales.Controls.Add(this.TxtNombres);
            this.TabGenerales.Controls.Add(this.LblNombres);
            this.TabGenerales.Controls.Add(this.CmbEstatus);
            this.TabGenerales.Controls.Add(this.LblEstatus);
            this.TabGenerales.Controls.Add(this.TxtNumeroEmpleado);
            this.TabGenerales.Controls.Add(this.LblNumeroEmpleado);
            this.TabGenerales.Controls.Add(this.LblEmpresaActual);
            this.TabGenerales.Controls.Add(this.LblEmpresa);
            this.TabGenerales.Location = new System.Drawing.Point(4, 24);
            this.TabGenerales.Name = "TabGenerales";
            this.TabGenerales.Padding = new System.Windows.Forms.Padding(3);
            this.TabGenerales.Size = new System.Drawing.Size(1042, 300);
            this.TabGenerales.TabIndex = 0;
            this.TabGenerales.Text = "Datos generales";
            // 
            // TxtNacionalidad
            // 
            this.TxtNacionalidad.Location = new System.Drawing.Point(300, 197);
            this.TxtNacionalidad.MaxLength = 50;
            this.TxtNacionalidad.Name = "TxtNacionalidad";
            this.TxtNacionalidad.Size = new System.Drawing.Size(265, 23);
            this.TxtNacionalidad.TabIndex = 21;
            // 
            // LblNacionalidad
            // 
            this.LblNacionalidad.AutoSize = true;
            this.LblNacionalidad.Location = new System.Drawing.Point(300, 177);
            this.LblNacionalidad.Name = "LblNacionalidad";
            this.LblNacionalidad.Size = new System.Drawing.Size(77, 15);
            this.LblNacionalidad.TabIndex = 20;
            this.LblNacionalidad.Text = "Nacionalidad";
            // 
            // CmbEstadoCivil
            // 
            this.CmbEstadoCivil.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbEstadoCivil.FormattingEnabled = true;
            this.CmbEstadoCivil.Location = new System.Drawing.Point(15, 197);
            this.CmbEstadoCivil.Name = "CmbEstadoCivil";
            this.CmbEstadoCivil.Size = new System.Drawing.Size(265, 23);
            this.CmbEstadoCivil.TabIndex = 19;
            // 
            // LblEstadoCivil
            // 
            this.LblEstadoCivil.AutoSize = true;
            this.LblEstadoCivil.Location = new System.Drawing.Point(15, 177);
            this.LblEstadoCivil.Name = "LblEstadoCivil";
            this.LblEstadoCivil.Size = new System.Drawing.Size(66, 15);
            this.LblEstadoCivil.TabIndex = 18;
            this.LblEstadoCivil.Text = "Estado civil";
            // 
            // CmbSexo
            // 
            this.CmbSexo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbSexo.FormattingEnabled = true;
            this.CmbSexo.Location = new System.Drawing.Point(585, 142);
            this.CmbSexo.Name = "CmbSexo";
            this.CmbSexo.Size = new System.Drawing.Size(265, 23);
            this.CmbSexo.TabIndex = 17;
            this.CmbSexo.Validated += new System.EventHandler(this.ValidarCampoIdentidad);
            // 
            // LblSexo
            // 
            this.LblSexo.AutoSize = true;
            this.LblSexo.Location = new System.Drawing.Point(585, 122);
            this.LblSexo.Name = "LblSexo";
            this.LblSexo.Size = new System.Drawing.Size(31, 15);
            this.LblSexo.TabIndex = 16;
            this.LblSexo.Text = "Sexo";
            // 
            // DtpFechaNacimiento
            // 
            this.DtpFechaNacimiento.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.DtpFechaNacimiento.Location = new System.Drawing.Point(300, 142);
            this.DtpFechaNacimiento.Name = "DtpFechaNacimiento";
            this.DtpFechaNacimiento.ShowCheckBox = true;
            this.DtpFechaNacimiento.Size = new System.Drawing.Size(265, 23);
            this.DtpFechaNacimiento.TabIndex = 15;
            this.DtpFechaNacimiento.Validated += new System.EventHandler(this.ValidarCampoIdentidad);
            // 
            // LblFechaNacimiento
            // 
            this.LblFechaNacimiento.AutoSize = true;
            this.LblFechaNacimiento.Location = new System.Drawing.Point(300, 122);
            this.LblFechaNacimiento.Name = "LblFechaNacimiento";
            this.LblFechaNacimiento.Size = new System.Drawing.Size(117, 15);
            this.LblFechaNacimiento.TabIndex = 14;
            this.LblFechaNacimiento.Text = "Fecha de nacimiento";
            // 
            // DtpFechaIngreso
            // 
            this.DtpFechaIngreso.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.DtpFechaIngreso.Location = new System.Drawing.Point(15, 142);
            this.DtpFechaIngreso.Name = "DtpFechaIngreso";
            this.DtpFechaIngreso.Size = new System.Drawing.Size(265, 23);
            this.DtpFechaIngreso.TabIndex = 13;
            // 
            // LblFechaIngreso
            // 
            this.LblFechaIngreso.AutoSize = true;
            this.LblFechaIngreso.Location = new System.Drawing.Point(15, 122);
            this.LblFechaIngreso.Name = "LblFechaIngreso";
            this.LblFechaIngreso.Size = new System.Drawing.Size(104, 15);
            this.LblFechaIngreso.TabIndex = 12;
            this.LblFechaIngreso.Text = "Fecha de ingreso *";
            // 
            // TxtApellidoMaterno
            // 
            this.TxtApellidoMaterno.Location = new System.Drawing.Point(585, 87);
            this.TxtApellidoMaterno.MaxLength = 100;
            this.TxtApellidoMaterno.Name = "TxtApellidoMaterno";
            this.TxtApellidoMaterno.Size = new System.Drawing.Size(265, 23);
            this.TxtApellidoMaterno.TabIndex = 11;
            // 
            // LblApellidoMaterno
            // 
            this.LblApellidoMaterno.AutoSize = true;
            this.LblApellidoMaterno.Location = new System.Drawing.Point(585, 67);
            this.LblApellidoMaterno.Name = "LblApellidoMaterno";
            this.LblApellidoMaterno.Size = new System.Drawing.Size(99, 15);
            this.LblApellidoMaterno.TabIndex = 10;
            this.LblApellidoMaterno.Text = "Apellido materno";
            // 
            // TxtApellidoPaterno
            // 
            this.TxtApellidoPaterno.Location = new System.Drawing.Point(300, 87);
            this.TxtApellidoPaterno.MaxLength = 100;
            this.TxtApellidoPaterno.Name = "TxtApellidoPaterno";
            this.TxtApellidoPaterno.Size = new System.Drawing.Size(265, 23);
            this.TxtApellidoPaterno.TabIndex = 9;
            // 
            // LblApellidoPaterno
            // 
            this.LblApellidoPaterno.AutoSize = true;
            this.LblApellidoPaterno.Location = new System.Drawing.Point(300, 67);
            this.LblApellidoPaterno.Name = "LblApellidoPaterno";
            this.LblApellidoPaterno.Size = new System.Drawing.Size(103, 15);
            this.LblApellidoPaterno.TabIndex = 8;
            this.LblApellidoPaterno.Text = "Apellido paterno *";
            // 
            // TxtNombres
            // 
            this.TxtNombres.Location = new System.Drawing.Point(15, 87);
            this.TxtNombres.MaxLength = 100;
            this.TxtNombres.Name = "TxtNombres";
            this.TxtNombres.Size = new System.Drawing.Size(265, 23);
            this.TxtNombres.TabIndex = 7;
            // 
            // LblNombres
            // 
            this.LblNombres.AutoSize = true;
            this.LblNombres.Location = new System.Drawing.Point(15, 67);
            this.LblNombres.Name = "LblNombres";
            this.LblNombres.Size = new System.Drawing.Size(72, 15);
            this.LblNombres.TabIndex = 6;
            this.LblNombres.Text = "Nombre(s) *";
            // 
            // CmbEstatus
            // 
            this.CmbEstatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbEstatus.FormattingEnabled = true;
            this.CmbEstatus.Location = new System.Drawing.Point(585, 32);
            this.CmbEstatus.Name = "CmbEstatus";
            this.CmbEstatus.Size = new System.Drawing.Size(265, 23);
            this.CmbEstatus.TabIndex = 5;
            // 
            // LblEstatus
            // 
            this.LblEstatus.AutoSize = true;
            this.LblEstatus.Location = new System.Drawing.Point(585, 12);
            this.LblEstatus.Name = "LblEstatus";
            this.LblEstatus.Size = new System.Drawing.Size(44, 15);
            this.LblEstatus.TabIndex = 4;
            this.LblEstatus.Text = "Estatus";
            // 
            // TxtNumeroEmpleado
            // 
            this.TxtNumeroEmpleado.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.TxtNumeroEmpleado.Location = new System.Drawing.Point(300, 32);
            this.TxtNumeroEmpleado.MaxLength = 15;
            this.TxtNumeroEmpleado.Name = "TxtNumeroEmpleado";
            this.TxtNumeroEmpleado.Size = new System.Drawing.Size(265, 23);
            this.TxtNumeroEmpleado.TabIndex = 3;
            // 
            // LblNumeroEmpleado
            // 
            this.LblNumeroEmpleado.AutoSize = true;
            this.LblNumeroEmpleado.Location = new System.Drawing.Point(300, 12);
            this.LblNumeroEmpleado.Name = "LblNumeroEmpleado";
            this.LblNumeroEmpleado.Size = new System.Drawing.Size(106, 15);
            this.LblNumeroEmpleado.TabIndex = 2;
            this.LblNumeroEmpleado.Text = "No. de empleado *";
            // 
            // LblEmpresaActual
            // 
            this.LblEmpresaActual.AutoEllipsis = true;
            this.LblEmpresaActual.Location = new System.Drawing.Point(15, 32);
            this.LblEmpresaActual.Name = "LblEmpresaActual";
            this.LblEmpresaActual.Size = new System.Drawing.Size(265, 23);
            // 
            // LblEmpresa
            // 
            this.LblEmpresa.AutoSize = true;
            this.LblEmpresa.Location = new System.Drawing.Point(15, 12);
            this.LblEmpresa.Name = "LblEmpresa";
            this.LblEmpresa.Size = new System.Drawing.Size(60, 15);
            this.LblEmpresa.TabIndex = 0;
            this.LblEmpresa.Text = "Empresa seleccionada";
            // 
            // TabFiscales
            // 
            this.TabFiscales.AutoScroll = true;
            this.TabFiscales.BackColor = System.Drawing.Color.White;
            this.TabFiscales.Controls.Add(this.TxtTelefono);
            this.TabFiscales.Controls.Add(this.LblTelefono);
            this.TabFiscales.Controls.Add(this.TxtEmail);
            this.TabFiscales.Controls.Add(this.LblEmail);
            this.TabFiscales.Controls.Add(this.CmbEstadoFiscal);
            this.TabFiscales.Controls.Add(this.LblEstadoFiscal);
            this.TabFiscales.Controls.Add(this.TxtCodigoPostal);
            this.TabFiscales.Controls.Add(this.LblCodigoPostal);
            this.TabFiscales.Controls.Add(this.CmbRegimenFiscal);
            this.TabFiscales.Controls.Add(this.LblRegimenFiscal);
            this.TabFiscales.Controls.Add(this.TxtCURP);
            this.TabFiscales.Controls.Add(this.LblCURP);
            this.TabFiscales.Controls.Add(this.TxtRFC);
            this.TabFiscales.Controls.Add(this.LblRFC);
            this.TabFiscales.Location = new System.Drawing.Point(4, 24);
            this.TabFiscales.Name = "TabFiscales";
            this.TabFiscales.Padding = new System.Windows.Forms.Padding(3);
            this.TabFiscales.Size = new System.Drawing.Size(1042, 300);
            this.TabFiscales.TabIndex = 1;
            this.TabFiscales.Text = "Datos fiscales";
            // 
            // TxtTelefono
            // 
            this.TxtTelefono.Location = new System.Drawing.Point(15, 142);
            this.TxtTelefono.MaxLength = 20;
            this.TxtTelefono.Name = "TxtTelefono";
            this.TxtTelefono.Size = new System.Drawing.Size(265, 23);
            this.TxtTelefono.TabIndex = 13;
            // 
            // LblTelefono
            // 
            this.LblTelefono.AutoSize = true;
            this.LblTelefono.Location = new System.Drawing.Point(15, 122);
            this.LblTelefono.Name = "LblTelefono";
            this.LblTelefono.Size = new System.Drawing.Size(53, 15);
            this.LblTelefono.TabIndex = 12;
            this.LblTelefono.Text = "Teléfono";
            // 
            // TxtEmail
            // 
            this.TxtEmail.Location = new System.Drawing.Point(585, 87);
            this.TxtEmail.MaxLength = 100;
            this.TxtEmail.Name = "TxtEmail";
            this.TxtEmail.Size = new System.Drawing.Size(265, 23);
            this.TxtEmail.TabIndex = 11;
            // 
            // LblEmail
            // 
            this.LblEmail.AutoSize = true;
            this.LblEmail.Location = new System.Drawing.Point(585, 67);
            this.LblEmail.Name = "LblEmail";
            this.LblEmail.Size = new System.Drawing.Size(105, 15);
            this.LblEmail.TabIndex = 10;
            this.LblEmail.Text = "Correo electrónico";
            // 
            // CmbEstadoFiscal
            // 
            this.CmbEstadoFiscal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbEstadoFiscal.FormattingEnabled = true;
            this.CmbEstadoFiscal.Location = new System.Drawing.Point(300, 87);
            this.CmbEstadoFiscal.Name = "CmbEstadoFiscal";
            this.CmbEstadoFiscal.Size = new System.Drawing.Size(265, 23);
            this.CmbEstadoFiscal.TabIndex = 9;
            // 
            // LblEstadoFiscal
            // 
            this.LblEstadoFiscal.AutoSize = true;
            this.LblEstadoFiscal.Location = new System.Drawing.Point(300, 67);
            this.LblEstadoFiscal.Name = "LblEstadoFiscal";
            this.LblEstadoFiscal.Size = new System.Drawing.Size(42, 15);
            this.LblEstadoFiscal.TabIndex = 8;
            this.LblEstadoFiscal.Text = "Estado";
            // 
            // TxtCodigoPostal
            // 
            this.TxtCodigoPostal.Location = new System.Drawing.Point(15, 87);
            this.TxtCodigoPostal.MaxLength = 5;
            this.TxtCodigoPostal.Name = "TxtCodigoPostal";
            this.TxtCodigoPostal.Size = new System.Drawing.Size(265, 23);
            this.TxtCodigoPostal.TabIndex = 7;
            this.TxtCodigoPostal.Validated += new System.EventHandler(this.ValidarCampoIdentidad);
            // 
            // LblCodigoPostal
            // 
            this.LblCodigoPostal.AutoSize = true;
            this.LblCodigoPostal.Location = new System.Drawing.Point(15, 67);
            this.LblCodigoPostal.Name = "LblCodigoPostal";
            this.LblCodigoPostal.Size = new System.Drawing.Size(89, 15);
            this.LblCodigoPostal.TabIndex = 6;
            this.LblCodigoPostal.Text = "Código postal *";
            // 
            // CmbRegimenFiscal
            // 
            this.CmbRegimenFiscal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbRegimenFiscal.FormattingEnabled = true;
            this.CmbRegimenFiscal.Location = new System.Drawing.Point(585, 32);
            this.CmbRegimenFiscal.Name = "CmbRegimenFiscal";
            this.CmbRegimenFiscal.Size = new System.Drawing.Size(265, 23);
            this.CmbRegimenFiscal.TabIndex = 5;
            // 
            // LblRegimenFiscal
            // 
            this.LblRegimenFiscal.AutoSize = true;
            this.LblRegimenFiscal.Location = new System.Drawing.Point(585, 12);
            this.LblRegimenFiscal.Name = "LblRegimenFiscal";
            this.LblRegimenFiscal.Size = new System.Drawing.Size(92, 15);
            this.LblRegimenFiscal.TabIndex = 4;
            this.LblRegimenFiscal.Text = "Régimen fiscal *";
            // 
            // TxtCURP
            // 
            this.TxtCURP.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.TxtCURP.Location = new System.Drawing.Point(300, 32);
            this.TxtCURP.MaxLength = 18;
            this.TxtCURP.Name = "TxtCURP";
            this.TxtCURP.Size = new System.Drawing.Size(265, 23);
            this.TxtCURP.TabIndex = 3;
            this.TxtCURP.Validated += new System.EventHandler(this.ValidarCampoIdentidad);
            // 
            // LblCURP
            // 
            this.LblCURP.AutoSize = true;
            this.LblCURP.Location = new System.Drawing.Point(300, 12);
            this.LblCURP.Name = "LblCURP";
            this.LblCURP.Size = new System.Drawing.Size(45, 15);
            this.LblCURP.TabIndex = 2;
            this.LblCURP.Text = "CURP *";
            // 
            // TxtRFC
            // 
            this.TxtRFC.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.TxtRFC.Location = new System.Drawing.Point(15, 32);
            this.TxtRFC.MaxLength = 13;
            this.TxtRFC.Name = "TxtRFC";
            this.TxtRFC.Size = new System.Drawing.Size(265, 23);
            this.TxtRFC.TabIndex = 1;
            this.TxtRFC.Validated += new System.EventHandler(this.ValidarCampoIdentidad);
            // 
            // LblRFC
            // 
            this.LblRFC.AutoSize = true;
            this.LblRFC.Location = new System.Drawing.Point(15, 12);
            this.LblRFC.Name = "LblRFC";
            this.LblRFC.Size = new System.Drawing.Size(36, 15);
            this.LblRFC.TabIndex = 0;
            this.LblRFC.Text = "RFC *";
            // 
            // TabIMSS
            // 
            this.TabIMSS.AutoScroll = true;
            this.TabIMSS.BackColor = System.Drawing.Color.White;
            this.TabIMSS.Controls.Add(this.ChkCalculaIMSS);
            this.TabIMSS.Controls.Add(this.ChkRetieneISR);
            this.TabIMSS.Controls.Add(this.ChkAplicaSubsidio);
            this.TabIMSS.Controls.Add(this.LblConceptosBase);
            this.TabIMSS.Controls.Add(this.TxtCLABE);
            this.TabIMSS.Controls.Add(this.LblCLABE);
            this.TabIMSS.Controls.Add(this.CmbBanco);
            this.TabIMSS.Controls.Add(this.LblBanco);
            this.TabIMSS.Controls.Add(this.CmbFormaPago);
            this.TabIMSS.Controls.Add(this.LblFormaPago);
            this.TabIMSS.Controls.Add(this.LblFactor);
            this.TabIMSS.Controls.Add(this.BtnCalcularSDI);
            this.TabIMSS.Controls.Add(this.TxtSBC);
            this.TabIMSS.Controls.Add(this.LblSBC);
            this.TabIMSS.Controls.Add(this.TxtSDI);
            this.TabIMSS.Controls.Add(this.LblSDI);
            this.TabIMSS.Controls.Add(this.CmbRiesgo);
            this.TabIMSS.Controls.Add(this.LblRiesgo);
            this.TabIMSS.Controls.Add(this.TxtSalarioDiario);
            this.TabIMSS.Controls.Add(this.LblSalarioDiario);
            this.TabIMSS.Controls.Add(this.TxtNSS);
            this.TabIMSS.Controls.Add(this.LblNSS);
            this.TabIMSS.Location = new System.Drawing.Point(4, 24);
            this.TabIMSS.Name = "TabIMSS";
            this.TabIMSS.Padding = new System.Windows.Forms.Padding(3);
            this.TabIMSS.Size = new System.Drawing.Size(1042, 300);
            this.TabIMSS.TabIndex = 2;
            this.TabIMSS.Text = "IMSS y salario";
            // 
            // ChkCalculaIMSS
            // 
            this.ChkCalculaIMSS.AutoSize = true;
            this.ChkCalculaIMSS.Checked = true;
            this.ChkCalculaIMSS.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ChkCalculaIMSS.Location = new System.Drawing.Point(15, 213);
            this.ChkCalculaIMSS.Name = "ChkCalculaIMSS";
            this.ChkCalculaIMSS.Size = new System.Drawing.Size(172, 19);
            this.ChkCalculaIMSS.TabIndex = 17;
            this.ChkCalculaIMSS.Text = "Calcula IMSS (cuota obrera)";
            this.ChkCalculaIMSS.UseVisualStyleBackColor = true;
            // 
            // ChkRetieneISR
            // 
            this.ChkRetieneISR.AutoSize = true;
            this.ChkRetieneISR.Checked = true;
            this.ChkRetieneISR.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ChkRetieneISR.Location = new System.Drawing.Point(230, 213);
            this.ChkRetieneISR.Name = "ChkRetieneISR";
            this.ChkRetieneISR.Size = new System.Drawing.Size(84, 19);
            this.ChkRetieneISR.TabIndex = 18;
            this.ChkRetieneISR.Text = "Retiene ISR";
            this.ChkRetieneISR.UseVisualStyleBackColor = true;
            // 
            // ChkAplicaSubsidio
            // 
            this.ChkAplicaSubsidio.AutoSize = true;
            this.ChkAplicaSubsidio.Checked = true;
            this.ChkAplicaSubsidio.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ChkAplicaSubsidio.Location = new System.Drawing.Point(360, 213);
            this.ChkAplicaSubsidio.Name = "ChkAplicaSubsidio";
            this.ChkAplicaSubsidio.Size = new System.Drawing.Size(161, 19);
            this.ChkAplicaSubsidio.TabIndex = 19;
            this.ChkAplicaSubsidio.Text = "Aplica subsidio al empleo";
            this.ChkAplicaSubsidio.UseVisualStyleBackColor = true;
            // 
            // LblConceptosBase
            // 
            this.LblConceptosBase.AutoSize = true;
            this.LblConceptosBase.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.LblConceptosBase.Location = new System.Drawing.Point(15, 188);
            this.LblConceptosBase.Name = "LblConceptosBase";
            this.LblConceptosBase.Size = new System.Drawing.Size(371, 15);
            this.LblConceptosBase.TabIndex = 16;
            this.LblConceptosBase.Text = "Conceptos base que calcula (desmarque si el trabajador no los paga):";
            // 
            // TxtCLABE
            // 
            this.TxtCLABE.Location = new System.Drawing.Point(300, 142);
            this.TxtCLABE.MaxLength = 18;
            this.TxtCLABE.Name = "TxtCLABE";
            this.TxtCLABE.Size = new System.Drawing.Size(265, 23);
            this.TxtCLABE.TabIndex = 15;
            this.TxtCLABE.Validated += new System.EventHandler(this.ValidarCampoIdentidad);
            // 
            // LblCLABE
            // 
            this.LblCLABE.AutoSize = true;
            this.LblCLABE.Location = new System.Drawing.Point(300, 122);
            this.LblCLABE.Name = "LblCLABE";
            this.LblCLABE.Size = new System.Drawing.Size(137, 15);
            this.LblCLABE.TabIndex = 14;
            this.LblCLABE.Text = "CLABE interbancaria (18)";
            // 
            // CmbBanco
            // 
            this.CmbBanco.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbBanco.FormattingEnabled = true;
            this.CmbBanco.Location = new System.Drawing.Point(15, 142);
            this.CmbBanco.Name = "CmbBanco";
            this.CmbBanco.Size = new System.Drawing.Size(265, 23);
            this.CmbBanco.TabIndex = 13;
            // 
            // LblBanco
            // 
            this.LblBanco.AutoSize = true;
            this.LblBanco.Location = new System.Drawing.Point(15, 122);
            this.LblBanco.Name = "LblBanco";
            this.LblBanco.Size = new System.Drawing.Size(40, 15);
            this.LblBanco.TabIndex = 12;
            this.LblBanco.Text = "Banco";
            //
            // CmbFormaPago
            //
            this.CmbFormaPago.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbFormaPago.FormattingEnabled = true;
            this.CmbFormaPago.Location = new System.Drawing.Point(585, 142);
            this.CmbFormaPago.Name = "CmbFormaPago";
            this.CmbFormaPago.Size = new System.Drawing.Size(265, 23);
            this.CmbFormaPago.TabIndex = 16;
            //
            // LblFormaPago
            //
            this.LblFormaPago.AutoSize = true;
            this.LblFormaPago.Location = new System.Drawing.Point(585, 122);
            this.LblFormaPago.Name = "LblFormaPago";
            this.LblFormaPago.Size = new System.Drawing.Size(143, 15);
            this.LblFormaPago.TabIndex = 15;
            this.LblFormaPago.Text = "Forma de pago (opcional)";
            // 
            // LblFactor
            // 
            this.LblFactor.AutoSize = true;
            this.LblFactor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.LblFactor.Location = new System.Drawing.Point(585, 171);
            this.LblFactor.Name = "LblFactor";
            this.LblFactor.Size = new System.Drawing.Size(130, 15);
            this.LblFactor.TabIndex = 11;
            this.LblFactor.Text = "Factor de integración: -";
            // 
            // BtnCalcularSDI
            // 
            this.BtnCalcularSDI.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.BtnCalcularSDI.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnCalcularSDI.FlatAppearance.BorderSize = 0;
            this.BtnCalcularSDI.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnCalcularSDI.ForeColor = System.Drawing.Color.White;
            this.BtnCalcularSDI.Location = new System.Drawing.Point(585, 86);
            this.BtnCalcularSDI.Name = "BtnCalcularSDI";
            this.BtnCalcularSDI.Size = new System.Drawing.Size(265, 26);
            this.BtnCalcularSDI.TabIndex = 10;
            this.BtnCalcularSDI.Text = "Calcular SDI / SBC";
            this.BtnCalcularSDI.UseVisualStyleBackColor = false;
            this.BtnCalcularSDI.Click += new System.EventHandler(this.BtnCalcularSDI_Click);
            // 
            // TxtSBC
            // 
            this.TxtSBC.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.TxtSBC.Location = new System.Drawing.Point(300, 87);
            this.TxtSBC.Name = "TxtSBC";
            this.TxtSBC.ReadOnly = true;
            this.TxtSBC.Size = new System.Drawing.Size(265, 23);
            this.TxtSBC.TabIndex = 9;
            this.TxtSBC.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // LblSBC
            // 
            this.LblSBC.AutoSize = true;
            this.LblSBC.Location = new System.Drawing.Point(300, 67);
            this.LblSBC.Name = "LblSBC";
            this.LblSBC.Size = new System.Drawing.Size(174, 15);
            this.LblSBC.TabIndex = 8;
            this.LblSBC.Text = "Salario base de cotización (SBC)";
            // 
            // TxtSDI
            // 
            this.TxtSDI.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.TxtSDI.Location = new System.Drawing.Point(15, 87);
            this.TxtSDI.Name = "TxtSDI";
            this.TxtSDI.ReadOnly = true;
            this.TxtSDI.Size = new System.Drawing.Size(265, 23);
            this.TxtSDI.TabIndex = 7;
            this.TxtSDI.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // LblSDI
            // 
            this.LblSDI.AutoSize = true;
            this.LblSDI.Location = new System.Drawing.Point(15, 67);
            this.LblSDI.Name = "LblSDI";
            this.LblSDI.Size = new System.Drawing.Size(157, 15);
            this.LblSDI.TabIndex = 6;
            this.LblSDI.Text = "Salario diario integrado (SDI)";
            // 
            // CmbRiesgo
            // 
            this.CmbRiesgo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbRiesgo.FormattingEnabled = true;
            this.CmbRiesgo.Location = new System.Drawing.Point(585, 32);
            this.CmbRiesgo.Name = "CmbRiesgo";
            this.CmbRiesgo.Size = new System.Drawing.Size(265, 23);
            this.CmbRiesgo.TabIndex = 5;
            // 
            // LblRiesgo
            // 
            this.LblRiesgo.AutoSize = true;
            this.LblRiesgo.Location = new System.Drawing.Point(585, 12);
            this.LblRiesgo.Name = "LblRiesgo";
            this.LblRiesgo.Size = new System.Drawing.Size(94, 15);
            this.LblRiesgo.TabIndex = 4;
            this.LblRiesgo.Text = "Clase de riesgo *";
            // 
            // TxtSalarioDiario
            // 
            this.TxtSalarioDiario.Location = new System.Drawing.Point(300, 32);
            this.TxtSalarioDiario.MaxLength = 18;
            this.TxtSalarioDiario.Name = "TxtSalarioDiario";
            this.TxtSalarioDiario.Size = new System.Drawing.Size(265, 23);
            this.TxtSalarioDiario.TabIndex = 3;
            this.TxtSalarioDiario.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // LblSalarioDiario
            // 
            this.LblSalarioDiario.AutoSize = true;
            this.LblSalarioDiario.Location = new System.Drawing.Point(300, 12);
            this.LblSalarioDiario.Name = "LblSalarioDiario";
            this.LblSalarioDiario.Size = new System.Drawing.Size(83, 15);
            this.LblSalarioDiario.TabIndex = 2;
            this.LblSalarioDiario.Text = "Salario diario *";
            // 
            // TxtNSS
            // 
            this.TxtNSS.Location = new System.Drawing.Point(15, 32);
            this.TxtNSS.MaxLength = 11;
            this.TxtNSS.Name = "TxtNSS";
            this.TxtNSS.Size = new System.Drawing.Size(265, 23);
            this.TxtNSS.TabIndex = 1;
            this.TxtNSS.Validated += new System.EventHandler(this.ValidarCampoIdentidad);
            // 
            // LblNSS
            // 
            this.LblNSS.AutoSize = true;
            this.LblNSS.Location = new System.Drawing.Point(15, 12);
            this.LblNSS.Name = "LblNSS";
            this.LblNSS.Size = new System.Drawing.Size(98, 15);
            this.LblNSS.TabIndex = 0;
            this.LblNSS.Text = "NSS (11 dígitos) *";
            // 
            // TabContrato
            // 
            this.TabContrato.AutoScroll = true;
            this.TabContrato.BackColor = System.Drawing.Color.White;
            this.TabContrato.Controls.Add(this.CmbCentroCosto);
            this.TabContrato.Controls.Add(this.LblCentroCosto);
            this.TabContrato.Controls.Add(this.CmbTurno);
            this.TabContrato.Controls.Add(this.LblTurno);
            this.TabContrato.Controls.Add(this.BtnCatalogoTurnos);
            this.TabContrato.Controls.Add(this.CmbPuesto);
            this.TabContrato.Controls.Add(this.LblPuesto);
            this.TabContrato.Controls.Add(this.CmbDepartamento);
            this.TabContrato.Controls.Add(this.LblDepartamento);
            this.TabContrato.Controls.Add(this.DtpFechaInicioContrato);
            this.TabContrato.Controls.Add(this.LblFechaInicioContrato);
            this.TabContrato.Controls.Add(this.CmbZonaSMG);
            this.TabContrato.Controls.Add(this.CmbDiasSemana);
            this.TabContrato.Controls.Add(this.LblDiasSemana);
            this.TabContrato.Controls.Add(this.BtnDiasJornada);
            this.TabContrato.Controls.Add(this.LblZonaSMG);
            this.TabContrato.Controls.Add(this.CmbTipoPeriodo);
            this.TabContrato.Controls.Add(this.LblTipoPeriodo);
            this.TabContrato.Controls.Add(this.CmbTipoJornada);
            this.TabContrato.Controls.Add(this.LblTipoJornada);
            this.TabContrato.Controls.Add(this.CmbTipoRegimen);
            this.TabContrato.Controls.Add(this.LblTipoRegimen);
            this.TabContrato.Controls.Add(this.CmbTipoContrato);
            this.TabContrato.Controls.Add(this.LblTipoContrato);
            this.TabContrato.Location = new System.Drawing.Point(4, 24);
            this.TabContrato.Name = "TabContrato";
            this.TabContrato.Padding = new System.Windows.Forms.Padding(3);
            this.TabContrato.Size = new System.Drawing.Size(1042, 300);
            this.TabContrato.TabIndex = 3;
            this.TabContrato.Text = "Contrato y puesto";
            //
            // CmbTurno
            //
            this.CmbTurno.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbTurno.FormattingEnabled = true;
            this.CmbTurno.Location = new System.Drawing.Point(15, 198);
            this.CmbTurno.Name = "CmbTurno";
            this.CmbTurno.Size = new System.Drawing.Size(265, 23);
            this.CmbTurno.TabIndex = 20;
            //
            // LblTurno
            //
            this.LblTurno.AutoSize = true;
            this.LblTurno.Location = new System.Drawing.Point(15, 178);
            this.LblTurno.Name = "LblTurno";
            this.LblTurno.Text = "Turno (opcional)";
            this.LblTurno.TabIndex = 19;
            //
            // CmbCentroCosto
            //
            this.CmbCentroCosto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbCentroCosto.FormattingEnabled = true;
            this.CmbCentroCosto.Location = new System.Drawing.Point(15, 254);
            this.CmbCentroCosto.Name = "CmbCentroCosto";
            this.CmbCentroCosto.Size = new System.Drawing.Size(265, 23);
            this.CmbCentroCosto.TabIndex = 23;
            //
            // LblCentroCosto
            //
            this.LblCentroCosto.AutoSize = true;
            this.LblCentroCosto.Location = new System.Drawing.Point(15, 234);
            this.LblCentroCosto.Name = "LblCentroCosto";
            this.LblCentroCosto.Size = new System.Drawing.Size(150, 15);
            this.LblCentroCosto.TabIndex = 22;
            this.LblCentroCosto.Text = "Centro de costo (opcional)";
            //
            // BtnCatalogoTurnos
            //
            this.BtnCatalogoTurnos.Location = new System.Drawing.Point(300, 195);
            this.BtnCatalogoTurnos.Name = "BtnCatalogoTurnos";
            this.BtnCatalogoTurnos.Size = new System.Drawing.Size(265, 28);
            this.BtnCatalogoTurnos.TabIndex = 21;
            this.BtnCatalogoTurnos.Text = "Administrar turnos globales...";
            this.BtnCatalogoTurnos.UseVisualStyleBackColor = true;
            this.BtnCatalogoTurnos.Click += new System.EventHandler(this.BtnCatalogoTurnos_Click);
            // 
            // CmbPuesto
            // 
            this.CmbPuesto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbPuesto.FormattingEnabled = true;
            this.CmbPuesto.Location = new System.Drawing.Point(300, 142);
            this.CmbPuesto.Name = "CmbPuesto";
            this.CmbPuesto.Size = new System.Drawing.Size(265, 23);
            this.CmbPuesto.TabIndex = 15;
            // 
            // LblPuesto
            // 
            this.LblPuesto.AutoSize = true;
            this.LblPuesto.Location = new System.Drawing.Point(300, 122);
            this.LblPuesto.Name = "LblPuesto";
            this.LblPuesto.Size = new System.Drawing.Size(43, 15);
            this.LblPuesto.TabIndex = 14;
            this.LblPuesto.Text = "Puesto";
            // 
            // CmbDepartamento
            // 
            this.CmbDepartamento.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbDepartamento.FormattingEnabled = true;
            this.CmbDepartamento.Location = new System.Drawing.Point(15, 142);
            this.CmbDepartamento.Name = "CmbDepartamento";
            this.CmbDepartamento.Size = new System.Drawing.Size(265, 23);
            this.CmbDepartamento.TabIndex = 13;
            // 
            // LblDepartamento
            // 
            this.LblDepartamento.AutoSize = true;
            this.LblDepartamento.Location = new System.Drawing.Point(15, 122);
            this.LblDepartamento.Name = "LblDepartamento";
            this.LblDepartamento.Size = new System.Drawing.Size(83, 15);
            this.LblDepartamento.TabIndex = 12;
            this.LblDepartamento.Text = "Departamento";
            // 
            // DtpFechaInicioContrato
            // 
            this.DtpFechaInicioContrato.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.DtpFechaInicioContrato.Location = new System.Drawing.Point(585, 87);
            this.DtpFechaInicioContrato.Name = "DtpFechaInicioContrato";
            this.DtpFechaInicioContrato.Size = new System.Drawing.Size(265, 23);
            this.DtpFechaInicioContrato.TabIndex = 11;
            // 
            // LblFechaInicioContrato
            // 
            this.LblFechaInicioContrato.AutoSize = true;
            this.LblFechaInicioContrato.Location = new System.Drawing.Point(585, 67);
            this.LblFechaInicioContrato.Name = "LblFechaInicioContrato";
            this.LblFechaInicioContrato.Size = new System.Drawing.Size(111, 15);
            this.LblFechaInicioContrato.TabIndex = 10;
            this.LblFechaInicioContrato.Text = "Inicio del contrato *";
            // 
            // CmbZonaSMG
            // 
            this.CmbZonaSMG.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbZonaSMG.FormattingEnabled = true;
            this.CmbZonaSMG.Location = new System.Drawing.Point(300, 87);
            this.CmbZonaSMG.Name = "CmbZonaSMG";
            this.CmbZonaSMG.Size = new System.Drawing.Size(265, 23);
            this.CmbZonaSMG.TabIndex = 9;
            // 
            // CmbDiasSemana
            // 
            this.CmbDiasSemana.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbDiasSemana.FormattingEnabled = true;
            this.CmbDiasSemana.Location = new System.Drawing.Point(585, 142);
            this.CmbDiasSemana.Name = "CmbDiasSemana";
            this.CmbDiasSemana.Size = new System.Drawing.Size(265, 23);
            this.CmbDiasSemana.TabIndex = 17;
            // 
            // LblDiasSemana
            // 
            this.LblDiasSemana.AutoSize = true;
            this.LblDiasSemana.Location = new System.Drawing.Point(585, 122);
            this.LblDiasSemana.Name = "LblDiasSemana";
            this.LblDiasSemana.Size = new System.Drawing.Size(220, 15);
            this.LblDiasSemana.TabIndex = 16;
            this.LblDiasSemana.Text = "Días por semana (sobrescribe la jornada)";
            // 
            // BtnDiasJornada
            // 
            this.BtnDiasJornada.Location = new System.Drawing.Point(585, 176);
            this.BtnDiasJornada.Name = "BtnDiasJornada";
            this.BtnDiasJornada.Size = new System.Drawing.Size(265, 28);
            this.BtnDiasJornada.TabIndex = 18;
            this.BtnDiasJornada.Text = "Días por semana de cada jornada...";
            this.BtnDiasJornada.UseVisualStyleBackColor = true;
            this.BtnDiasJornada.Click += new System.EventHandler(this.BtnDiasJornada_Click);
            // 
            // LblZonaSMG
            // 
            this.LblZonaSMG.AutoSize = true;
            this.LblZonaSMG.Location = new System.Drawing.Point(300, 67);
            this.LblZonaSMG.Name = "LblZonaSMG";
            this.LblZonaSMG.Size = new System.Drawing.Size(116, 15);
            this.LblZonaSMG.TabIndex = 8;
            this.LblZonaSMG.Text = "Zona salario mínimo";
            // 
            // CmbTipoPeriodo
            // 
            this.CmbTipoPeriodo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbTipoPeriodo.FormattingEnabled = true;
            this.CmbTipoPeriodo.Location = new System.Drawing.Point(15, 87);
            this.CmbTipoPeriodo.Name = "CmbTipoPeriodo";
            this.CmbTipoPeriodo.Size = new System.Drawing.Size(265, 23);
            this.CmbTipoPeriodo.TabIndex = 7;
            // 
            // LblTipoPeriodo
            // 
            this.LblTipoPeriodo.AutoSize = true;
            this.LblTipoPeriodo.Location = new System.Drawing.Point(15, 67);
            this.LblTipoPeriodo.Name = "LblTipoPeriodo";
            this.LblTipoPeriodo.Size = new System.Drawing.Size(211, 15);
            this.LblTipoPeriodo.TabIndex = 6;
            this.LblTipoPeriodo.Text = "Periodicidad de pago (de la empresa) *";
            // 
            // CmbTipoJornada
            // 
            this.CmbTipoJornada.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbTipoJornada.FormattingEnabled = true;
            this.CmbTipoJornada.Location = new System.Drawing.Point(585, 32);
            this.CmbTipoJornada.Name = "CmbTipoJornada";
            this.CmbTipoJornada.Size = new System.Drawing.Size(265, 23);
            this.CmbTipoJornada.TabIndex = 5;
            // 
            // LblTipoJornada
            // 
            this.LblTipoJornada.AutoSize = true;
            this.LblTipoJornada.Location = new System.Drawing.Point(585, 12);
            this.LblTipoJornada.Name = "LblTipoJornada";
            this.LblTipoJornada.Size = new System.Drawing.Size(98, 15);
            this.LblTipoJornada.TabIndex = 4;
            this.LblTipoJornada.Text = "Tipo de jornada *";
            // 
            // CmbTipoRegimen
            // 
            this.CmbTipoRegimen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbTipoRegimen.FormattingEnabled = true;
            this.CmbTipoRegimen.Location = new System.Drawing.Point(300, 32);
            this.CmbTipoRegimen.Name = "CmbTipoRegimen";
            this.CmbTipoRegimen.Size = new System.Drawing.Size(265, 23);
            this.CmbTipoRegimen.TabIndex = 3;
            // 
            // LblTipoRegimen
            // 
            this.LblTipoRegimen.AutoSize = true;
            this.LblTipoRegimen.Location = new System.Drawing.Point(300, 12);
            this.LblTipoRegimen.Name = "LblTipoRegimen";
            this.LblTipoRegimen.Size = new System.Drawing.Size(148, 15);
            this.LblTipoRegimen.TabIndex = 2;
            this.LblTipoRegimen.Text = "Régimen de contratación *";
            // 
            // CmbTipoContrato
            // 
            this.CmbTipoContrato.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbTipoContrato.FormattingEnabled = true;
            this.CmbTipoContrato.Location = new System.Drawing.Point(15, 32);
            this.CmbTipoContrato.Name = "CmbTipoContrato";
            this.CmbTipoContrato.Size = new System.Drawing.Size(265, 23);
            this.CmbTipoContrato.TabIndex = 1;
            // 
            // LblTipoContrato
            // 
            this.LblTipoContrato.AutoSize = true;
            this.LblTipoContrato.Location = new System.Drawing.Point(15, 12);
            this.LblTipoContrato.Name = "LblTipoContrato";
            this.LblTipoContrato.Size = new System.Drawing.Size(103, 15);
            this.LblTipoContrato.TabIndex = 0;
            this.LblTipoContrato.Text = "Tipo de contrato *";
            // 
            // TabIncidenciasFijas
            // 
            this.TabIncidenciasFijas.BackColor = System.Drawing.Color.White;
            this.TabIncidenciasFijas.Controls.Add(this.TabConceptos);
            this.TabIncidenciasFijas.Controls.Add(this.BtnCatalogoSAT);
            this.TabIncidenciasFijas.Controls.Add(this.CmbConceptoFijo);
            this.TabIncidenciasFijas.Controls.Add(this.NudCantidadFija);
            this.TabIncidenciasFijas.Controls.Add(this.TxtObservacionesFija);
            this.TabIncidenciasFijas.Controls.Add(this.ChkActivaFija);
            this.TabIncidenciasFijas.Controls.Add(this.BtnGuardarFija);
            this.TabIncidenciasFijas.Controls.Add(this.BtnDesactivarFija);
            this.TabIncidenciasFijas.Controls.Add(this.BtnNuevaFija);
            this.TabIncidenciasFijas.Controls.Add(this.LblConceptoFijo);
            this.TabIncidenciasFijas.Controls.Add(this.LblCantidadFija);
            this.TabIncidenciasFijas.Controls.Add(this.LblObsFija);
            this.TabIncidenciasFijas.Location = new System.Drawing.Point(4, 24);
            this.TabIncidenciasFijas.Name = "TabIncidenciasFijas";
            this.TabIncidenciasFijas.Size = new System.Drawing.Size(1042, 300);
            this.TabIncidenciasFijas.TabIndex = 4;
            this.TabIncidenciasFijas.Text = "Conceptos / Incidencias fijas";
            // 
            // TabConceptos
            // 
            this.TabConceptos.Controls.Add(this.TabPercepcionesFijas);
            this.TabConceptos.Controls.Add(this.TabDeduccionesFijas);
            this.TabConceptos.Location = new System.Drawing.Point(12, 12);
            this.TabConceptos.Name = "TabConceptos";
            this.TabConceptos.SelectedIndex = 0;
            this.TabConceptos.Size = new System.Drawing.Size(465, 272);
            this.TabConceptos.TabIndex = 0;
            this.TabConceptos.SelectedIndexChanged += new System.EventHandler(this.TabConceptos_SelectedIndexChanged);
            // 
            // TabPercepcionesFijas
            // 
            this.TabPercepcionesFijas.BackColor = System.Drawing.Color.White;
            this.TabPercepcionesFijas.Controls.Add(this.DgvIncidenciasFijas);
            this.TabPercepcionesFijas.Location = new System.Drawing.Point(4, 24);
            this.TabPercepcionesFijas.Name = "TabPercepcionesFijas";
            this.TabPercepcionesFijas.Padding = new System.Windows.Forms.Padding(3);
            this.TabPercepcionesFijas.Size = new System.Drawing.Size(457, 244);
            this.TabPercepcionesFijas.TabIndex = 0;
            this.TabPercepcionesFijas.Text = "Percepciones";
            // 
            // DgvIncidenciasFijas
            // 
            this.DgvIncidenciasFijas.AllowUserToAddRows = false;
            this.DgvIncidenciasFijas.AllowUserToDeleteRows = false;
            this.DgvIncidenciasFijas.AutoGenerateColumns = false;
            this.DgvIncidenciasFijas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DgvIncidenciasFijas.BackgroundColor = System.Drawing.Color.White;
            this.DgvIncidenciasFijas.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPercFijaConcepto, this.colPercFijaCantidad, this.colPercFijaTipo, this.colPercFijaActiva});
            this.DgvIncidenciasFijas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DgvIncidenciasFijas.Location = new System.Drawing.Point(3, 3);
            this.DgvIncidenciasFijas.MultiSelect = false;
            this.DgvIncidenciasFijas.Name = "DgvIncidenciasFijas";
            this.DgvIncidenciasFijas.ReadOnly = true;
            this.DgvIncidenciasFijas.RowHeadersVisible = false;
            this.DgvIncidenciasFijas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DgvIncidenciasFijas.Size = new System.Drawing.Size(451, 238);
            this.DgvIncidenciasFijas.TabIndex = 0;
            this.DgvIncidenciasFijas.SelectionChanged += new System.EventHandler(this.DgvIncidenciasFijas_SelectionChanged);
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
            // TabDeduccionesFijas
            // 
            this.TabDeduccionesFijas.BackColor = System.Drawing.Color.White;
            this.TabDeduccionesFijas.Controls.Add(this.DgvDeduccionesFijas);
            this.TabDeduccionesFijas.Location = new System.Drawing.Point(4, 24);
            this.TabDeduccionesFijas.Name = "TabDeduccionesFijas";
            this.TabDeduccionesFijas.Padding = new System.Windows.Forms.Padding(3);
            this.TabDeduccionesFijas.Size = new System.Drawing.Size(457, 244);
            this.TabDeduccionesFijas.TabIndex = 1;
            this.TabDeduccionesFijas.Text = "Deducciones";
            // 
            // DgvDeduccionesFijas
            // 
            this.DgvDeduccionesFijas.AllowUserToAddRows = false;
            this.DgvDeduccionesFijas.AllowUserToDeleteRows = false;
            this.DgvDeduccionesFijas.AutoGenerateColumns = false;
            this.DgvDeduccionesFijas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DgvDeduccionesFijas.BackgroundColor = System.Drawing.Color.White;
            this.DgvDeduccionesFijas.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDedFijaConcepto, this.colDedFijaCantidad, this.colDedFijaTipo, this.colDedFijaActiva});
            this.DgvDeduccionesFijas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DgvDeduccionesFijas.Location = new System.Drawing.Point(3, 3);
            this.DgvDeduccionesFijas.MultiSelect = false;
            this.DgvDeduccionesFijas.Name = "DgvDeduccionesFijas";
            this.DgvDeduccionesFijas.ReadOnly = true;
            this.DgvDeduccionesFijas.RowHeadersVisible = false;
            this.DgvDeduccionesFijas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DgvDeduccionesFijas.Size = new System.Drawing.Size(451, 238);
            this.DgvDeduccionesFijas.TabIndex = 0;
            this.DgvDeduccionesFijas.SelectionChanged += new System.EventHandler(this.DgvIncidenciasFijas_SelectionChanged);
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
            // BtnCatalogoSAT
            // 
            this.BtnCatalogoSAT.Location = new System.Drawing.Point(898, 8);
            this.BtnCatalogoSAT.Name = "BtnCatalogoSAT";
            this.BtnCatalogoSAT.Size = new System.Drawing.Size(102, 28);
            this.BtnCatalogoSAT.TabIndex = 11;
            this.BtnCatalogoSAT.Text = "Catálogo SAT...";
            this.BtnCatalogoSAT.Click += new System.EventHandler(this.BtnCatalogoSAT_Click);
            // 
            // CmbConceptoFijo
            // 
            this.CmbConceptoFijo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbConceptoFijo.DropDownWidth = 520;
            this.CmbConceptoFijo.Location = new System.Drawing.Point(620, 10);
            this.CmbConceptoFijo.Name = "CmbConceptoFijo";
            this.CmbConceptoFijo.Size = new System.Drawing.Size(270, 23);
            this.CmbConceptoFijo.TabIndex = 1;
            this.CmbConceptoFijo.SelectedIndexChanged += new System.EventHandler(this.CmbConceptoFijo_SelectedIndexChanged);
            // 
            // NudCantidadFija
            // 
            this.NudCantidadFija.DecimalPlaces = 4;
            this.NudCantidadFija.Location = new System.Drawing.Point(620, 44);
            this.NudCantidadFija.Maximum = new decimal(new int[] {
            -1486618625,
            232830643,
            0,
            262144});
            this.NudCantidadFija.Name = "NudCantidadFija";
            this.NudCantidadFija.Size = new System.Drawing.Size(180, 23);
            this.NudCantidadFija.TabIndex = 2;
            this.NudCantidadFija.ThousandsSeparator = true;
            this.NudCantidadFija.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // TxtObservacionesFija
            // 
            this.TxtObservacionesFija.Location = new System.Drawing.Point(620, 80);
            this.TxtObservacionesFija.MaxLength = 250;
            this.TxtObservacionesFija.Name = "TxtObservacionesFija";
            this.TxtObservacionesFija.Size = new System.Drawing.Size(380, 23);
            this.TxtObservacionesFija.TabIndex = 7;
            // 
            // ChkActivaFija
            // 
            this.ChkActivaFija.Checked = true;
            this.ChkActivaFija.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ChkActivaFija.Location = new System.Drawing.Point(820, 44);
            this.ChkActivaFija.Name = "ChkActivaFija";
            this.ChkActivaFija.Size = new System.Drawing.Size(160, 24);
            this.ChkActivaFija.TabIndex = 4;
            this.ChkActivaFija.Text = "Activa";
            // 
            // BtnGuardarFija
            // 
            this.BtnGuardarFija.Location = new System.Drawing.Point(620, 124);
            this.BtnGuardarFija.Name = "BtnGuardarFija";
            this.BtnGuardarFija.Size = new System.Drawing.Size(200, 34);
            this.BtnGuardarFija.TabIndex = 9;
            this.BtnGuardarFija.Text = "Guardar / actualizar concepto";
            this.BtnGuardarFija.Click += new System.EventHandler(this.BtnGuardarFija_Click);
            // 
            // BtnDesactivarFija
            // 
            this.BtnDesactivarFija.Location = new System.Drawing.Point(830, 124);
            this.BtnDesactivarFija.Name = "BtnDesactivarFija";
            this.BtnDesactivarFija.Size = new System.Drawing.Size(170, 34);
            this.BtnDesactivarFija.TabIndex = 10;
            this.BtnDesactivarFija.Text = "Quitar del trabajador";
            this.BtnDesactivarFija.Click += new System.EventHandler(this.BtnDesactivarFija_Click);
            // 
            // BtnNuevaFija
            // 
            this.BtnNuevaFija.Location = new System.Drawing.Point(490, 124);
            this.BtnNuevaFija.Name = "BtnNuevaFija";
            this.BtnNuevaFija.Size = new System.Drawing.Size(120, 34);
            this.BtnNuevaFija.TabIndex = 8;
            this.BtnNuevaFija.Text = "Nueva";
            this.BtnNuevaFija.Click += new System.EventHandler(this.BtnNuevaFija_Click);
            // 
            // LblConceptoFijo
            // 
            this.LblConceptoFijo.Location = new System.Drawing.Point(490, 12);
            this.LblConceptoFijo.Name = "LblConceptoFijo";
            this.LblConceptoFijo.Size = new System.Drawing.Size(118, 21);
            this.LblConceptoFijo.TabIndex = 12;
            this.LblConceptoFijo.Text = "Concepto SAT";
            // 
            // LblCantidadFija
            // 
            this.LblCantidadFija.Location = new System.Drawing.Point(490, 46);
            this.LblCantidadFija.Name = "LblCantidadFija";
            this.LblCantidadFija.Size = new System.Drawing.Size(118, 21);
            this.LblCantidadFija.TabIndex = 13;
            this.LblCantidadFija.Text = "Cantidad";
            // 
            // LblObsFija
            // 
            this.LblObsFija.Location = new System.Drawing.Point(490, 82);
            this.LblObsFija.Name = "LblObsFija";
            this.LblObsFija.Size = new System.Drawing.Size(118, 21);
            this.LblObsFija.TabIndex = 14;
            this.LblObsFija.Text = "Observaciones";
            // 
            // TabProcesos
            // 
            this.TabProcesos.BackColor = System.Drawing.Color.White;
            this.TabProcesos.Controls.Add(this.GrpSeparacion);
            this.TabProcesos.Controls.Add(this.GrpPrestaciones);
            this.TabProcesos.Location = new System.Drawing.Point(4, 24);
            this.TabProcesos.Name = "TabProcesos";
            this.TabProcesos.Padding = new System.Windows.Forms.Padding(12);
            this.TabProcesos.Size = new System.Drawing.Size(1042, 300);
            this.TabProcesos.TabIndex = 5;
            this.TabProcesos.Text = "Procesos y prestaciones";
            // 
            // GrpPrestaciones
            // 
            this.GrpPrestaciones.Controls.Add(this.LblDescPrestaciones);
            this.GrpPrestaciones.Controls.Add(this.BtnVacaciones);
            this.GrpPrestaciones.Controls.Add(this.BtnAguinaldo);
            this.GrpPrestaciones.Controls.Add(this.BtnCreditos);
            this.GrpPrestaciones.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.GrpPrestaciones.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.GrpPrestaciones.Location = new System.Drawing.Point(18, 16);
            this.GrpPrestaciones.Name = "GrpPrestaciones";
            this.GrpPrestaciones.Size = new System.Drawing.Size(610, 145);
            this.GrpPrestaciones.TabIndex = 0;
            this.GrpPrestaciones.TabStop = false;
            this.GrpPrestaciones.Text = "Prestaciones y créditos del trabajador";
            // 
            // LblDescPrestaciones
            // 
            this.LblDescPrestaciones.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.LblDescPrestaciones.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.LblDescPrestaciones.Location = new System.Drawing.Point(16, 26);
            this.LblDescPrestaciones.Name = "LblDescPrestaciones";
            this.LblDescPrestaciones.Size = new System.Drawing.Size(575, 34);
            this.LblDescPrestaciones.TabIndex = 3;
            this.LblDescPrestaciones.Text = "Administre vacaciones y aguinaldo. La captura de créditos y préstamos está pendiente.";
            // 
            // BtnVacaciones
            // 
            this.BtnVacaciones.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(148)))), ((int)(((byte)(136)))));
            this.BtnVacaciones.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnVacaciones.FlatAppearance.BorderSize = 0;
            this.BtnVacaciones.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnVacaciones.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.BtnVacaciones.ForeColor = System.Drawing.Color.White;
            this.BtnVacaciones.Location = new System.Drawing.Point(16, 74);
            this.BtnVacaciones.Name = "BtnVacaciones";
            this.BtnVacaciones.Size = new System.Drawing.Size(180, 44);
            this.BtnVacaciones.TabIndex = 0;
            this.BtnVacaciones.Text = "Vacaciones y saldos";
            this.BtnVacaciones.UseVisualStyleBackColor = false;
            this.BtnVacaciones.Click += new System.EventHandler(this.BtnVacaciones_Click);
            // 
            // BtnAguinaldo
            // 
            this.BtnAguinaldo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.BtnAguinaldo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnAguinaldo.FlatAppearance.BorderSize = 0;
            this.BtnAguinaldo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnAguinaldo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.BtnAguinaldo.ForeColor = System.Drawing.Color.White;
            this.BtnAguinaldo.Location = new System.Drawing.Point(212, 74);
            this.BtnAguinaldo.Name = "BtnAguinaldo";
            this.BtnAguinaldo.Size = new System.Drawing.Size(180, 44);
            this.BtnAguinaldo.TabIndex = 1;
            this.BtnAguinaldo.Text = "Cálculo de aguinaldo";
            this.BtnAguinaldo.UseVisualStyleBackColor = false;
            this.BtnAguinaldo.Click += new System.EventHandler(this.BtnAguinaldo_Click);
            // 
            // BtnCreditos
            // 
            this.BtnCreditos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.BtnCreditos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnCreditos.FlatAppearance.BorderSize = 0;
            this.BtnCreditos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnCreditos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.BtnCreditos.ForeColor = System.Drawing.Color.White;
            this.BtnCreditos.Location = new System.Drawing.Point(408, 74);
            this.BtnCreditos.Name = "BtnCreditos";
            this.BtnCreditos.Size = new System.Drawing.Size(185, 44);
            this.BtnCreditos.TabIndex = 2;
            this.BtnCreditos.Text = "Créditos y préstamos";
            this.BtnCreditos.UseVisualStyleBackColor = false;
            this.BtnCreditos.Click += new System.EventHandler(this.BtnCreditos_Click);
            // 
            // GrpSeparacion
            // 
            this.GrpSeparacion.Controls.Add(this.LblDescSeparacion);
            this.GrpSeparacion.Controls.Add(this.BtnBajaFiniquito);
            this.GrpSeparacion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.GrpSeparacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.GrpSeparacion.Location = new System.Drawing.Point(648, 16);
            this.GrpSeparacion.Name = "GrpSeparacion";
            this.GrpSeparacion.Size = new System.Drawing.Size(370, 145);
            this.GrpSeparacion.TabIndex = 1;
            this.GrpSeparacion.TabStop = false;
            this.GrpSeparacion.Text = "Terminación de relación laboral";
            // 
            // LblDescSeparacion
            // 
            this.LblDescSeparacion.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.LblDescSeparacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.LblDescSeparacion.Location = new System.Drawing.Point(16, 26);
            this.LblDescSeparacion.Name = "LblDescSeparacion";
            this.LblDescSeparacion.Size = new System.Drawing.Size(338, 34);
            this.LblDescSeparacion.TabIndex = 1;
            this.LblDescSeparacion.Text = "Calcula el finiquito o la liquidación con las fórmulas del catálogo y registra la baja.";
            // 
            // BtnBajaFiniquito
            // 
            this.BtnBajaFiniquito.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.BtnBajaFiniquito.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnBajaFiniquito.FlatAppearance.BorderSize = 0;
            this.BtnBajaFiniquito.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnBajaFiniquito.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.BtnBajaFiniquito.ForeColor = System.Drawing.Color.White;
            this.BtnBajaFiniquito.Location = new System.Drawing.Point(16, 74);
            this.BtnBajaFiniquito.Name = "BtnBajaFiniquito";
            this.BtnBajaFiniquito.Size = new System.Drawing.Size(338, 44);
            this.BtnBajaFiniquito.TabIndex = 0;
            this.BtnBajaFiniquito.Text = "Baja y finiquito...";
            this.BtnBajaFiniquito.UseVisualStyleBackColor = false;
            this.BtnBajaFiniquito.Click += new System.EventHandler(this.BtnBajaFiniquito_Click);
            // 
            // PnlBotones
            // 
            this.PnlBotones.BackColor = System.Drawing.Color.White;
            this.PnlBotones.Controls.Add(this.LblModo);
            this.PnlBotones.Controls.Add(this.LblObligatorios);
            this.PnlBotones.Controls.Add(this.BtnNuevo);
            this.PnlBotones.Controls.Add(this.BtnCancelar);
            this.PnlBotones.Controls.Add(this.BtnEditar);
            this.PnlBotones.Controls.Add(this.BtnGuardar);
            this.PnlBotones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.PnlBotones.Location = new System.Drawing.Point(0, 642);
            this.PnlBotones.Name = "PnlBotones";
            this.PnlBotones.Size = new System.Drawing.Size(1050, 62);
            this.PnlBotones.TabIndex = 1;
            // 
            // LblModo
            // 
            this.LblModo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.LblModo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.LblModo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.LblModo.Location = new System.Drawing.Point(750, 11);
            this.LblModo.Name = "LblModo";
            this.LblModo.Size = new System.Drawing.Size(290, 20);
            this.LblModo.TabIndex = 5;
            this.LblModo.Text = "Visualizando empleado";
            this.LblModo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // LblObligatorios
            // 
            this.LblObligatorios.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.LblObligatorios.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.LblObligatorios.Location = new System.Drawing.Point(750, 33);
            this.LblObligatorios.Name = "LblObligatorios";
            this.LblObligatorios.Size = new System.Drawing.Size(290, 20);
            this.LblObligatorios.TabIndex = 6;
            this.LblObligatorios.Text = "* Campos obligatorios";
            this.LblObligatorios.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // BtnNuevo
            // 
            this.BtnNuevo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.BtnNuevo.CausesValidation = false;
            this.BtnNuevo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnNuevo.FlatAppearance.BorderSize = 0;
            this.BtnNuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnNuevo.ForeColor = System.Drawing.Color.White;
            this.BtnNuevo.Location = new System.Drawing.Point(15, 11);
            this.BtnNuevo.Name = "BtnNuevo";
            this.BtnNuevo.Size = new System.Drawing.Size(135, 40);
            this.BtnNuevo.TabIndex = 0;
            this.BtnNuevo.Text = "Nuevo";
            this.BtnNuevo.UseVisualStyleBackColor = false;
            this.BtnNuevo.Click += new System.EventHandler(this.BtnNuevo_Click);
            // 
            // BtnCancelar
            // 
            this.BtnCancelar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.BtnCancelar.CausesValidation = false;
            this.BtnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnCancelar.FlatAppearance.BorderSize = 0;
            this.BtnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnCancelar.ForeColor = System.Drawing.Color.White;
            this.BtnCancelar.Location = new System.Drawing.Point(456, 11);
            this.BtnCancelar.Name = "BtnCancelar";
            this.BtnCancelar.Size = new System.Drawing.Size(135, 40);
            this.BtnCancelar.TabIndex = 3;
            this.BtnCancelar.Text = "Cancelar";
            this.BtnCancelar.UseVisualStyleBackColor = false;
            this.BtnCancelar.Click += new System.EventHandler(this.BtnCancelar_Click);
            // 
            // BtnEditar
            // 
            this.BtnEditar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.BtnEditar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnEditar.FlatAppearance.BorderSize = 0;
            this.BtnEditar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnEditar.ForeColor = System.Drawing.Color.White;
            this.BtnEditar.Location = new System.Drawing.Point(309, 11);
            this.BtnEditar.Name = "BtnEditar";
            this.BtnEditar.Size = new System.Drawing.Size(135, 40);
            this.BtnEditar.TabIndex = 2;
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
            this.BtnGuardar.Location = new System.Drawing.Point(162, 11);
            this.BtnGuardar.Name = "BtnGuardar";
            this.BtnGuardar.Size = new System.Drawing.Size(135, 40);
            this.BtnGuardar.TabIndex = 1;
            this.BtnGuardar.Text = "Guardar";
            this.BtnGuardar.UseVisualStyleBackColor = false;
            this.BtnGuardar.Click += new System.EventHandler(this.BtnGuardar_Click);
            // 
            // PnlLista
            // 
            this.PnlLista.Controls.Add(this.DgvEmpleados);
            this.PnlLista.Controls.Add(this.PnlBusqueda);
            this.PnlLista.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlLista.Location = new System.Drawing.Point(0, 64);
            this.PnlLista.Name = "PnlLista";
            this.PnlLista.Padding = new System.Windows.Forms.Padding(15, 10, 15, 5);
            this.PnlLista.Size = new System.Drawing.Size(1050, 250);
            this.PnlLista.TabIndex = 2;
            // 
            // DgvEmpleados
            // 
            this.DgvEmpleados.AllowUserToAddRows = false;
            this.DgvEmpleados.AllowUserToDeleteRows = false;
            this.DgvEmpleados.AllowUserToResizeRows = false;
            this.DgvEmpleados.AutoGenerateColumns = false;
            this.DgvEmpleados.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DgvEmpleados.BackgroundColor = System.Drawing.Color.White;
            this.DgvEmpleados.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.DgvEmpleados.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DgvEmpleados.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.DgvEmpleados.ColumnHeadersHeight = 32;
            this.DgvEmpleados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.DgvEmpleados.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNumeroEmpleado, this.colNombreCompleto, this.colEmpresa, this.colPuesto, this.colEstatus});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DgvEmpleados.DefaultCellStyle = dataGridViewCellStyle2;
            this.DgvEmpleados.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DgvEmpleados.EnableHeadersVisualStyles = false;
            this.DgvEmpleados.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.DgvEmpleados.Location = new System.Drawing.Point(15, 54);
            this.DgvEmpleados.MultiSelect = false;
            this.DgvEmpleados.Name = "DgvEmpleados";
            this.DgvEmpleados.ReadOnly = true;
            this.DgvEmpleados.RowHeadersVisible = false;
            this.DgvEmpleados.RowTemplate.Height = 26;
            this.DgvEmpleados.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DgvEmpleados.Size = new System.Drawing.Size(1020, 191);
            this.DgvEmpleados.TabIndex = 1;
            this.DgvEmpleados.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvEmpleados_CellClick);
            this.DgvEmpleados.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.DgvEmpleados_CellFormatting);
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
            // PnlBusqueda
            // 
            this.PnlBusqueda.Controls.Add(this.LblConteo);
            this.PnlBusqueda.Controls.Add(this.LblEmpresaFiltro);
            this.PnlBusqueda.Controls.Add(this.LblFiltroEmpresa);
            this.PnlBusqueda.Controls.Add(this.ChkSoloActivos);
            this.PnlBusqueda.Controls.Add(this.TxtBuscar);
            this.PnlBusqueda.Controls.Add(this.LblBuscar);
            this.PnlBusqueda.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlBusqueda.Location = new System.Drawing.Point(15, 10);
            this.PnlBusqueda.Name = "PnlBusqueda";
            this.PnlBusqueda.Size = new System.Drawing.Size(1020, 44);
            this.PnlBusqueda.TabIndex = 0;
            // 
            // LblConteo
            // 
            this.LblConteo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.LblConteo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.LblConteo.Location = new System.Drawing.Point(767, 12);
            this.LblConteo.Name = "LblConteo";
            this.LblConteo.Size = new System.Drawing.Size(250, 20);
            this.LblConteo.TabIndex = 3;
            this.LblConteo.Text = "0 registros";
            this.LblConteo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // LblEmpresaFiltro
            // 
            this.LblEmpresaFiltro.AutoEllipsis = true;
            this.LblEmpresaFiltro.Location = new System.Drawing.Point(550, 12);
            this.LblEmpresaFiltro.Name = "LblEmpresaFiltro";
            this.LblEmpresaFiltro.Size = new System.Drawing.Size(205, 23);
            // 
            // LblFiltroEmpresa
            // 
            this.LblFiltroEmpresa.AutoSize = true;
            this.LblFiltroEmpresa.Location = new System.Drawing.Point(495, 12);
            this.LblFiltroEmpresa.Name = "LblFiltroEmpresa";
            this.LblFiltroEmpresa.Size = new System.Drawing.Size(55, 15);
            this.LblFiltroEmpresa.TabIndex = 5;
            this.LblFiltroEmpresa.Text = "Empresa:";
            // 
            // ChkSoloActivos
            // 
            this.ChkSoloActivos.AutoSize = true;
            this.ChkSoloActivos.Checked = true;
            this.ChkSoloActivos.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ChkSoloActivos.Location = new System.Drawing.Point(338, 11);
            this.ChkSoloActivos.Name = "ChkSoloActivos";
            this.ChkSoloActivos.Size = new System.Drawing.Size(150, 19);
            this.ChkSoloActivos.TabIndex = 2;
            this.ChkSoloActivos.Text = "Solo empleados activos";
            this.ChkSoloActivos.UseVisualStyleBackColor = true;
            this.ChkSoloActivos.CheckedChanged += new System.EventHandler(this.ChkSoloActivos_CheckedChanged);
            // 
            // TxtBuscar
            // 
            this.TxtBuscar.Location = new System.Drawing.Point(74, 9);
            this.TxtBuscar.Name = "TxtBuscar";
            this.TxtBuscar.Size = new System.Drawing.Size(250, 23);
            this.TxtBuscar.TabIndex = 1;
            this.TxtBuscar.TextChanged += new System.EventHandler(this.TxtBuscar_TextChanged);
            // 
            // LblBuscar
            // 
            this.LblBuscar.AutoSize = true;
            this.LblBuscar.Location = new System.Drawing.Point(9, 12);
            this.LblBuscar.Name = "LblBuscar";
            this.LblBuscar.Size = new System.Drawing.Size(45, 15);
            this.LblBuscar.TabIndex = 0;
            this.LblBuscar.Text = "Buscar:";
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
            this.PnlEncabezado.TabIndex = 3;
            // 
            // LblSubtitulo
            // 
            this.LblSubtitulo.AutoSize = true;
            this.LblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.LblSubtitulo.Location = new System.Drawing.Point(21, 38);
            this.LblSubtitulo.Name = "LblSubtitulo";
            this.LblSubtitulo.Size = new System.Drawing.Size(544, 15);
            this.LblSubtitulo.TabIndex = 1;
            this.LblSubtitulo.Text = "Expediente completo: datos generales, fiscales, IMSS/salario y contrato. Seleccio" +
    "ne una fila para editar.";
            // 
            // LblTitulo
            // 
            this.LblTitulo.AutoSize = true;
            this.LblTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.LblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.LblTitulo.Location = new System.Drawing.Point(20, 8);
            this.LblTitulo.Name = "LblTitulo";
            this.LblTitulo.Size = new System.Drawing.Size(104, 25);
            this.LblTitulo.TabIndex = 0;
            this.LblTitulo.Text = "Empleados";
            // 
            // FrmCatEmpleados
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1050, 704);
            this.Controls.Add(this.TabEmpleado);
            this.Controls.Add(this.PnlBotones);
            this.Controls.Add(this.PnlLista);
            this.Controls.Add(this.PnlEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmCatEmpleados";
            this.Text = "Catálogo de empleados";
            this.Load += new System.EventHandler(this.FrmCatEmpleados_Load);
            this.TabEmpleado.ResumeLayout(false);
            this.TabGenerales.ResumeLayout(false);
            this.TabGenerales.PerformLayout();
            this.TabFiscales.ResumeLayout(false);
            this.TabFiscales.PerformLayout();
            this.TabIMSS.ResumeLayout(false);
            this.TabIMSS.PerformLayout();
            this.TabContrato.ResumeLayout(false);
            this.TabContrato.PerformLayout();
            this.TabIncidenciasFijas.ResumeLayout(false);
            this.TabIncidenciasFijas.PerformLayout();
            this.TabConceptos.ResumeLayout(false);
            this.TabPercepcionesFijas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DgvIncidenciasFijas)).EndInit();
            this.TabDeduccionesFijas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DgvDeduccionesFijas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NudCantidadFija)).EndInit();
            this.TabProcesos.ResumeLayout(false);
            this.GrpPrestaciones.ResumeLayout(false);
            this.GrpSeparacion.ResumeLayout(false);
            this.PnlBotones.ResumeLayout(false);
            this.PnlLista.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DgvEmpleados)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ErrValidacion)).EndInit();
            this.PnlBusqueda.ResumeLayout(false);
            this.PnlBusqueda.PerformLayout();
            this.PnlEncabezado.ResumeLayout(false);
            this.PnlEncabezado.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl TabEmpleado;
        private System.Windows.Forms.TabPage TabGenerales;
        private System.Windows.Forms.TextBox TxtNacionalidad;
        private System.Windows.Forms.Label LblNacionalidad;
        private System.Windows.Forms.ComboBox CmbEstadoCivil;
        private System.Windows.Forms.Label LblEstadoCivil;
        private System.Windows.Forms.ComboBox CmbSexo;
        private System.Windows.Forms.Label LblSexo;
        private System.Windows.Forms.DateTimePicker DtpFechaNacimiento;
        private System.Windows.Forms.Label LblFechaNacimiento;
        private System.Windows.Forms.DateTimePicker DtpFechaIngreso;
        private System.Windows.Forms.Label LblFechaIngreso;
        private System.Windows.Forms.TextBox TxtApellidoMaterno;
        private System.Windows.Forms.Label LblApellidoMaterno;
        private System.Windows.Forms.TextBox TxtApellidoPaterno;
        private System.Windows.Forms.Label LblApellidoPaterno;
        private System.Windows.Forms.TextBox TxtNombres;
        private System.Windows.Forms.Label LblNombres;
        private System.Windows.Forms.ComboBox CmbEstatus;
        private System.Windows.Forms.Label LblEstatus;
        private System.Windows.Forms.TextBox TxtNumeroEmpleado;
        private System.Windows.Forms.Label LblNumeroEmpleado;
        private System.Windows.Forms.Label LblEmpresaActual;
        private System.Windows.Forms.Label LblEmpresa;
        private System.Windows.Forms.TabPage TabFiscales;
        private System.Windows.Forms.TextBox TxtTelefono;
        private System.Windows.Forms.Label LblTelefono;
        private System.Windows.Forms.TextBox TxtEmail;
        private System.Windows.Forms.Label LblEmail;
        private System.Windows.Forms.ComboBox CmbEstadoFiscal;
        private System.Windows.Forms.Label LblEstadoFiscal;
        private System.Windows.Forms.TextBox TxtCodigoPostal;
        private System.Windows.Forms.Label LblCodigoPostal;
        private System.Windows.Forms.ComboBox CmbRegimenFiscal;
        private System.Windows.Forms.Label LblRegimenFiscal;
        private System.Windows.Forms.TextBox TxtCURP;
        private System.Windows.Forms.Label LblCURP;
        private System.Windows.Forms.TextBox TxtRFC;
        private System.Windows.Forms.ErrorProvider ErrValidacion;
        private System.Windows.Forms.Label LblRFC;
        private System.Windows.Forms.TabPage TabIMSS;
        private System.Windows.Forms.TextBox TxtCLABE;
        private System.Windows.Forms.Label LblCLABE;
        private System.Windows.Forms.ComboBox CmbBanco;
        private System.Windows.Forms.Label LblBanco;
        private System.Windows.Forms.ComboBox CmbFormaPago;
        private System.Windows.Forms.Label LblFormaPago;
        private System.Windows.Forms.Label LblFactor;
        private System.Windows.Forms.Button BtnCalcularSDI;
        private System.Windows.Forms.TextBox TxtSBC;
        private System.Windows.Forms.Label LblSBC;
        private System.Windows.Forms.TextBox TxtSDI;
        private System.Windows.Forms.Label LblSDI;
        private System.Windows.Forms.ComboBox CmbRiesgo;
        private System.Windows.Forms.Label LblRiesgo;
        private System.Windows.Forms.TextBox TxtSalarioDiario;
        private System.Windows.Forms.Label LblSalarioDiario;
        private System.Windows.Forms.TextBox TxtNSS;
        private System.Windows.Forms.Label LblNSS;
        private System.Windows.Forms.TabPage TabContrato;
        private System.Windows.Forms.ComboBox CmbTurno;
        private System.Windows.Forms.Label LblTurno;
        private System.Windows.Forms.Button BtnCatalogoTurnos;
        private System.Windows.Forms.ComboBox CmbPuesto;
        private System.Windows.Forms.Label LblPuesto;
        private System.Windows.Forms.ComboBox CmbDepartamento;
        private System.Windows.Forms.ComboBox CmbCentroCosto;
        private System.Windows.Forms.Label LblCentroCosto;
        private System.Windows.Forms.Label LblDepartamento;
        private System.Windows.Forms.DateTimePicker DtpFechaInicioContrato;
        private System.Windows.Forms.Label LblFechaInicioContrato;
        private System.Windows.Forms.ComboBox CmbZonaSMG;
        private System.Windows.Forms.ComboBox CmbDiasSemana;
        private System.Windows.Forms.Label LblDiasSemana;
        private System.Windows.Forms.Button BtnDiasJornada;
        private System.Windows.Forms.Label LblZonaSMG;
        private System.Windows.Forms.ComboBox CmbTipoPeriodo;
        private System.Windows.Forms.Label LblTipoPeriodo;
        private System.Windows.Forms.ComboBox CmbTipoJornada;
        private System.Windows.Forms.Label LblTipoJornada;
        private System.Windows.Forms.ComboBox CmbTipoRegimen;
        private System.Windows.Forms.Label LblTipoRegimen;
        private System.Windows.Forms.ComboBox CmbTipoContrato;
        private System.Windows.Forms.Label LblTipoContrato;
        private System.Windows.Forms.Panel PnlBotones;
        private System.Windows.Forms.Label LblModo;
        private System.Windows.Forms.Label LblObligatorios;
        private System.Windows.Forms.Button BtnCancelar;
        private System.Windows.Forms.Button BtnEditar;
        private System.Windows.Forms.Button BtnGuardar;
        private System.Windows.Forms.Panel PnlLista;
        private System.Windows.Forms.DataGridView DgvEmpleados;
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
        private System.Windows.Forms.Panel PnlBusqueda;
        private System.Windows.Forms.Label LblConteo;
        private System.Windows.Forms.Label LblEmpresaFiltro;
        private System.Windows.Forms.Label LblFiltroEmpresa;
        private System.Windows.Forms.CheckBox ChkSoloActivos;
        private System.Windows.Forms.TextBox TxtBuscar;
        private System.Windows.Forms.Label LblBuscar;
        private System.Windows.Forms.Panel PnlEncabezado;
        private System.Windows.Forms.Label LblSubtitulo;
        private System.Windows.Forms.Label LblTitulo;
        private System.Windows.Forms.Button BtnNuevo;
    }
}