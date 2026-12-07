namespace NomiMex.Presentacion.Formularios
{
    partial class FrmConfigPeriodos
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.TabConfig = new System.Windows.Forms.TabControl();
            this.TabPeriodos = new System.Windows.Forms.TabPage();
            this.DgvPeriodos = new System.Windows.Forms.DataGridView();
            this.colNumero = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colInicio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPago = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDescanso = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSeptimo = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colInicioMes = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colFinMes = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colTotalFestivos = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFestivos = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PnlResultado = new System.Windows.Forms.Panel();
            this.LblResultado = new System.Windows.Forms.Label();
            this.GrpConfiguracion = new System.Windows.Forms.GroupBox();
            this.BtnGenerar = new System.Windows.Forms.Button();
            this.BtnGuardarConfig = new System.Windows.Forms.Button();
            this.LblNotaConfig = new System.Windows.Forms.Label();
            this.ChkCalculaSeptimo = new System.Windows.Forms.CheckBox();
            this.CmbDiaDescanso = new System.Windows.Forms.ComboBox();
            this.LblDiaDescanso = new System.Windows.Forms.Label();
            this.CmbDiaPago = new System.Windows.Forms.ComboBox();
            this.LblDiaPago = new System.Windows.Forms.Label();
            this.CmbDiaFin = new System.Windows.Forms.ComboBox();
            this.LblDiaFin = new System.Windows.Forms.Label();
            this.CmbDiaInicio = new System.Windows.Forms.ComboBox();
            this.LblDiaInicio = new System.Windows.Forms.Label();
            this.PnlFiltros = new System.Windows.Forms.Panel();
            this.NudEjercicio = new System.Windows.Forms.NumericUpDown();
            this.LblEjercicio = new System.Windows.Forms.Label();
            this.CmbTipoPeriodo = new System.Windows.Forms.ComboBox();
            this.LblTipoPeriodo = new System.Windows.Forms.Label();
            this.LblEmpresaActual = new System.Windows.Forms.Label();
            this.LblEmpresa = new System.Windows.Forms.Label();
            this.TabFestivos = new System.Windows.Forms.TabPage();
            this.DgvFestivos = new System.Windows.Forms.DataGridView();
            this.colFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiaSemana = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDescripcionFestivo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAlcance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActivoFestivo = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.PnlNuevoFestivo = new System.Windows.Forms.Panel();
            this.GrpNuevoFestivo = new System.Windows.Forms.GroupBox();
            this.LblNotaFestivos = new System.Windows.Forms.Label();
            this.BtnCambiarEstadoFestivo = new System.Windows.Forms.Button();
            this.BtnAgregarFestivo = new System.Windows.Forms.Button();
            this.LblEmpresaDestinoFestivo = new System.Windows.Forms.Label();
            this.LblEmpresaNuevoFestivo = new System.Windows.Forms.Label();
            this.CmbTipoFestivo = new System.Windows.Forms.ComboBox();
            this.LblTipoFestivo = new System.Windows.Forms.Label();
            this.TxtDescripcionFestivo = new System.Windows.Forms.TextBox();
            this.LblDescripcionFestivo = new System.Windows.Forms.Label();
            this.DtpFechaFestivo = new System.Windows.Forms.DateTimePicker();
            this.LblFechaFestivo = new System.Windows.Forms.Label();
            this.PnlFiltrosFestivos = new System.Windows.Forms.Panel();
            this.BtnGenerarLey = new System.Windows.Forms.Button();
            this.LblEmpresaActualFestivo = new System.Windows.Forms.Label();
            this.LblEmpresaFiltroFestivo = new System.Windows.Forms.Label();
            this.NudAnioFestivo = new System.Windows.Forms.NumericUpDown();
            this.LblAnioFestivo = new System.Windows.Forms.Label();
            this.PnlEncabezado = new System.Windows.Forms.Panel();
            this.LblSubtitulo = new System.Windows.Forms.Label();
            this.LblTitulo = new System.Windows.Forms.Label();
            this.TabConfig.SuspendLayout();
            this.TabPeriodos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvPeriodos)).BeginInit();
            this.PnlResultado.SuspendLayout();
            this.GrpConfiguracion.SuspendLayout();
            this.PnlFiltros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NudEjercicio)).BeginInit();
            this.TabFestivos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvFestivos)).BeginInit();
            this.PnlNuevoFestivo.SuspendLayout();
            this.GrpNuevoFestivo.SuspendLayout();
            this.PnlFiltrosFestivos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NudAnioFestivo)).BeginInit();
            this.PnlEncabezado.SuspendLayout();
            this.SuspendLayout();
            //
            // TabConfig
            //
            this.TabConfig.Controls.Add(this.TabPeriodos);
            this.TabConfig.Controls.Add(this.TabFestivos);
            this.TabConfig.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TabConfig.Location = new System.Drawing.Point(0, 64);
            this.TabConfig.Name = "TabConfig";
            this.TabConfig.SelectedIndex = 0;
            this.TabConfig.Size = new System.Drawing.Size(1050, 640);
            this.TabConfig.TabIndex = 0;
            this.TabConfig.SelectedIndexChanged += new System.EventHandler(this.TabConfig_SelectedIndexChanged);
            //
            // TabPeriodos
            //
            this.TabPeriodos.BackColor = System.Drawing.Color.White;
            this.TabPeriodos.Controls.Add(this.DgvPeriodos);
            this.TabPeriodos.Controls.Add(this.PnlResultado);
            this.TabPeriodos.Controls.Add(this.GrpConfiguracion);
            this.TabPeriodos.Controls.Add(this.PnlFiltros);
            this.TabPeriodos.Location = new System.Drawing.Point(4, 24);
            this.TabPeriodos.Name = "TabPeriodos";
            this.TabPeriodos.Padding = new System.Windows.Forms.Padding(10);
            this.TabPeriodos.Size = new System.Drawing.Size(1042, 612);
            this.TabPeriodos.TabIndex = 0;
            this.TabPeriodos.Text = "1. Periodos del ejercicio";
            //
            // DgvPeriodos
            //
            this.DgvPeriodos.AllowUserToAddRows = false;
            this.DgvPeriodos.AllowUserToDeleteRows = false;
            this.DgvPeriodos.AllowUserToResizeRows = false;
            this.DgvPeriodos.AutoGenerateColumns = false;
            this.DgvPeriodos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DgvPeriodos.BackgroundColor = System.Drawing.Color.White;
            this.DgvPeriodos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.DgvPeriodos.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DgvPeriodos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.DgvPeriodos.ColumnHeadersHeight = 34;
            this.DgvPeriodos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.DgvPeriodos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNumero,
            this.colInicio,
            this.colFin,
            this.colPago,
            this.colDescanso,
            this.colSeptimo,
            this.colInicioMes,
            this.colFinMes,
            this.colTotalFestivos,
            this.colFestivos,
            this.colEstatus});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DgvPeriodos.DefaultCellStyle = dataGridViewCellStyle2;
            this.DgvPeriodos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DgvPeriodos.EnableHeadersVisualStyles = false;
            this.DgvPeriodos.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.DgvPeriodos.Location = new System.Drawing.Point(10, 230);
            this.DgvPeriodos.MultiSelect = false;
            this.DgvPeriodos.Name = "DgvPeriodos";
            this.DgvPeriodos.ReadOnly = true;
            this.DgvPeriodos.RowHeadersVisible = false;
            this.DgvPeriodos.RowTemplate.Height = 28;
            this.DgvPeriodos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DgvPeriodos.Size = new System.Drawing.Size(1022, 332);
            this.DgvPeriodos.TabIndex = 3;
            //
            // colNumero
            //
            this.colNumero.DataPropertyName = "NumeroPeriodo";
            this.colNumero.FillWeight = 6F;
            this.colNumero.HeaderText = "No.";
            this.colNumero.Name = "colNumero";
            this.colNumero.ReadOnly = true;
            //
            // colInicio
            //
            this.colInicio.DataPropertyName = "FechaInicio";
            dataGridViewCellStyle3.Format = "dd/MM/yyyy";
            this.colInicio.DefaultCellStyle = dataGridViewCellStyle3;
            this.colInicio.FillWeight = 10F;
            this.colInicio.HeaderText = "Inicio";
            this.colInicio.Name = "colInicio";
            this.colInicio.ReadOnly = true;
            //
            // colFin
            //
            this.colFin.DataPropertyName = "FechaFin";
            dataGridViewCellStyle4.Format = "dd/MM/yyyy";
            this.colFin.DefaultCellStyle = dataGridViewCellStyle4;
            this.colFin.FillWeight = 10F;
            this.colFin.HeaderText = "Fin";
            this.colFin.Name = "colFin";
            this.colFin.ReadOnly = true;
            //
            // colPago
            //
            this.colPago.DataPropertyName = "FechaPago";
            dataGridViewCellStyle5.Format = "dd/MM/yyyy";
            this.colPago.DefaultCellStyle = dataGridViewCellStyle5;
            this.colPago.FillWeight = 10F;
            this.colPago.HeaderText = "Pago";
            this.colPago.Name = "colPago";
            this.colPago.ReadOnly = true;
            //
            // colDescanso
            //
            this.colDescanso.DataPropertyName = "DiaDescansoTexto";
            this.colDescanso.FillWeight = 9F;
            this.colDescanso.HeaderText = "Descanso";
            this.colDescanso.Name = "colDescanso";
            this.colDescanso.ReadOnly = true;
            //
            // colSeptimo
            //
            this.colSeptimo.DataPropertyName = "CalculaSeptimoDia";
            this.colSeptimo.FillWeight = 7F;
            this.colSeptimo.HeaderText = "7mo día";
            this.colSeptimo.Name = "colSeptimo";
            this.colSeptimo.ReadOnly = true;
            //
            // colInicioMes
            //
            this.colInicioMes.DataPropertyName = "EsInicioMes";
            this.colInicioMes.FillWeight = 8F;
            this.colInicioMes.HeaderText = "Inicio mes";
            this.colInicioMes.Name = "colInicioMes";
            this.colInicioMes.ReadOnly = true;
            //
            // colFinMes
            //
            this.colFinMes.DataPropertyName = "EsFinMes";
            this.colFinMes.FillWeight = 8F;
            this.colFinMes.HeaderText = "Fin de mes";
            this.colFinMes.Name = "colFinMes";
            this.colFinMes.ReadOnly = true;
            //
            // colTotalFestivos
            //
            this.colTotalFestivos.DataPropertyName = "TotalFestivos";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colTotalFestivos.DefaultCellStyle = dataGridViewCellStyle6;
            this.colTotalFestivos.FillWeight = 7F;
            this.colTotalFestivos.HeaderText = "Festivos";
            this.colTotalFestivos.Name = "colTotalFestivos";
            this.colTotalFestivos.ReadOnly = true;
            //
            // colFestivos
            //
            this.colFestivos.DataPropertyName = "FestivosTexto";
            this.colFestivos.FillWeight = 28F;
            this.colFestivos.HeaderText = "Días festivos del periodo";
            this.colFestivos.Name = "colFestivos";
            this.colFestivos.ReadOnly = true;
            //
            // colEstatus
            //
            this.colEstatus.DataPropertyName = "Estatus";
            this.colEstatus.FillWeight = 10F;
            this.colEstatus.HeaderText = "Estatus";
            this.colEstatus.Name = "colEstatus";
            this.colEstatus.ReadOnly = true;
            //
            // PnlResultado
            //
            this.PnlResultado.Controls.Add(this.LblResultado);
            this.PnlResultado.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.PnlResultado.Location = new System.Drawing.Point(10, 562);
            this.PnlResultado.Name = "PnlResultado";
            this.PnlResultado.Size = new System.Drawing.Size(1022, 40);
            this.PnlResultado.TabIndex = 2;
            //
            // LblResultado
            //
            this.LblResultado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblResultado.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.LblResultado.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.LblResultado.Location = new System.Drawing.Point(0, 0);
            this.LblResultado.Name = "LblResultado";
            this.LblResultado.Size = new System.Drawing.Size(1022, 40);
            this.LblResultado.TabIndex = 0;
            this.LblResultado.Text = "Seleccione empresa, periodicidad y ejercicio fiscal.";
            this.LblResultado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // GrpConfiguracion
            //
            this.GrpConfiguracion.Controls.Add(this.BtnGenerar);
            this.GrpConfiguracion.Controls.Add(this.BtnGuardarConfig);
            this.GrpConfiguracion.Controls.Add(this.LblNotaConfig);
            this.GrpConfiguracion.Controls.Add(this.ChkCalculaSeptimo);
            this.GrpConfiguracion.Controls.Add(this.CmbDiaDescanso);
            this.GrpConfiguracion.Controls.Add(this.LblDiaDescanso);
            this.GrpConfiguracion.Controls.Add(this.CmbDiaPago);
            this.GrpConfiguracion.Controls.Add(this.LblDiaPago);
            this.GrpConfiguracion.Controls.Add(this.CmbDiaFin);
            this.GrpConfiguracion.Controls.Add(this.LblDiaFin);
            this.GrpConfiguracion.Controls.Add(this.CmbDiaInicio);
            this.GrpConfiguracion.Controls.Add(this.LblDiaInicio);
            this.GrpConfiguracion.Dock = System.Windows.Forms.DockStyle.Top;
            this.GrpConfiguracion.Location = new System.Drawing.Point(10, 80);
            this.GrpConfiguracion.Name = "GrpConfiguracion";
            this.GrpConfiguracion.Size = new System.Drawing.Size(1022, 150);
            this.GrpConfiguracion.TabIndex = 1;
            this.GrpConfiguracion.TabStop = false;
            this.GrpConfiguracion.Text = "Reglas de generación (se guardan por empresa y periodicidad)";
            //
            // BtnGenerar
            //
            this.BtnGenerar.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.BtnGenerar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnGenerar.FlatAppearance.BorderSize = 0;
            this.BtnGenerar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnGenerar.ForeColor = System.Drawing.Color.White;
            this.BtnGenerar.Location = new System.Drawing.Point(790, 70);
            this.BtnGenerar.Name = "BtnGenerar";
            this.BtnGenerar.Size = new System.Drawing.Size(215, 44);
            this.BtnGenerar.TabIndex = 11;
            this.BtnGenerar.Text = "Generar periodos del ejercicio";
            this.BtnGenerar.UseVisualStyleBackColor = false;
            this.BtnGenerar.Click += new System.EventHandler(this.BtnGenerar_Click);
            //
            // BtnGuardarConfig
            //
            this.BtnGuardarConfig.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.BtnGuardarConfig.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnGuardarConfig.FlatAppearance.BorderSize = 0;
            this.BtnGuardarConfig.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnGuardarConfig.ForeColor = System.Drawing.Color.White;
            this.BtnGuardarConfig.Location = new System.Drawing.Point(790, 20);
            this.BtnGuardarConfig.Name = "BtnGuardarConfig";
            this.BtnGuardarConfig.Size = new System.Drawing.Size(215, 40);
            this.BtnGuardarConfig.TabIndex = 10;
            this.BtnGuardarConfig.Text = "Guardar configuración";
            this.BtnGuardarConfig.UseVisualStyleBackColor = false;
            this.BtnGuardarConfig.Click += new System.EventHandler(this.BtnGuardarConfig_Click);
            //
            // LblNotaConfig
            //
            this.LblNotaConfig.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.LblNotaConfig.Location = new System.Drawing.Point(15, 90);
            this.LblNotaConfig.Name = "LblNotaConfig";
            this.LblNotaConfig.Size = new System.Drawing.Size(760, 50);
            this.LblNotaConfig.TabIndex = 9;
            this.LblNotaConfig.Text = "Seleccione una empresa y una de sus periodicidades.";
            //
            // ChkCalculaSeptimo
            //
            this.ChkCalculaSeptimo.AutoSize = true;
            this.ChkCalculaSeptimo.Location = new System.Drawing.Point(640, 50);
            this.ChkCalculaSeptimo.Name = "ChkCalculaSeptimo";
            this.ChkCalculaSeptimo.Size = new System.Drawing.Size(137, 19);
            this.ChkCalculaSeptimo.TabIndex = 8;
            this.ChkCalculaSeptimo.Text = "¿Se calcula 7mo día?";
            this.ChkCalculaSeptimo.UseVisualStyleBackColor = true;
            //
            // CmbDiaDescanso
            //
            this.CmbDiaDescanso.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbDiaDescanso.FormattingEnabled = true;
            this.CmbDiaDescanso.Location = new System.Drawing.Point(480, 48);
            this.CmbDiaDescanso.Name = "CmbDiaDescanso";
            this.CmbDiaDescanso.Size = new System.Drawing.Size(140, 23);
            this.CmbDiaDescanso.TabIndex = 7;
            //
            // LblDiaDescanso
            //
            this.LblDiaDescanso.AutoSize = true;
            this.LblDiaDescanso.Location = new System.Drawing.Point(480, 28);
            this.LblDiaDescanso.Name = "LblDiaDescanso";
            this.LblDiaDescanso.Size = new System.Drawing.Size(92, 15);
            this.LblDiaDescanso.TabIndex = 6;
            this.LblDiaDescanso.Text = "Día de descanso";
            //
            // CmbDiaPago
            //
            this.CmbDiaPago.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbDiaPago.FormattingEnabled = true;
            this.CmbDiaPago.Location = new System.Drawing.Point(325, 48);
            this.CmbDiaPago.Name = "CmbDiaPago";
            this.CmbDiaPago.Size = new System.Drawing.Size(140, 23);
            this.CmbDiaPago.TabIndex = 5;
            //
            // LblDiaPago
            //
            this.LblDiaPago.AutoSize = true;
            this.LblDiaPago.Location = new System.Drawing.Point(325, 28);
            this.LblDiaPago.Name = "LblDiaPago";
            this.LblDiaPago.Size = new System.Drawing.Size(120, 15);
            this.LblDiaPago.TabIndex = 4;
            this.LblDiaPago.Text = "Día de pago (semanal)";
            //
            // CmbDiaFin
            //
            this.CmbDiaFin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbDiaFin.Enabled = false;
            this.CmbDiaFin.FormattingEnabled = true;
            this.CmbDiaFin.Location = new System.Drawing.Point(170, 48);
            this.CmbDiaFin.Name = "CmbDiaFin";
            this.CmbDiaFin.Size = new System.Drawing.Size(140, 23);
            this.CmbDiaFin.TabIndex = 3;
            //
            // LblDiaFin
            //
            this.LblDiaFin.AutoSize = true;
            this.LblDiaFin.Location = new System.Drawing.Point(170, 28);
            this.LblDiaFin.Name = "LblDiaFin";
            this.LblDiaFin.Size = new System.Drawing.Size(115, 15);
            this.LblDiaFin.TabIndex = 2;
            this.LblDiaFin.Text = "Día de fin (automático)";
            //
            // CmbDiaInicio
            //
            this.CmbDiaInicio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbDiaInicio.FormattingEnabled = true;
            this.CmbDiaInicio.Location = new System.Drawing.Point(15, 48);
            this.CmbDiaInicio.Name = "CmbDiaInicio";
            this.CmbDiaInicio.Size = new System.Drawing.Size(140, 23);
            this.CmbDiaInicio.TabIndex = 1;
            this.CmbDiaInicio.SelectedIndexChanged += new System.EventHandler(this.CmbDiaInicio_SelectedIndexChanged);
            //
            // LblDiaInicio
            //
            this.LblDiaInicio.AutoSize = true;
            this.LblDiaInicio.Location = new System.Drawing.Point(15, 28);
            this.LblDiaInicio.Name = "LblDiaInicio";
            this.LblDiaInicio.Size = new System.Drawing.Size(130, 15);
            this.LblDiaInicio.TabIndex = 0;
            this.LblDiaInicio.Text = "Día de inicio de semana";
            //
            // PnlFiltros
            //
            this.PnlFiltros.Controls.Add(this.NudEjercicio);
            this.PnlFiltros.Controls.Add(this.LblEjercicio);
            this.PnlFiltros.Controls.Add(this.CmbTipoPeriodo);
            this.PnlFiltros.Controls.Add(this.LblTipoPeriodo);
            this.PnlFiltros.Controls.Add(this.LblEmpresaActual);
            this.PnlFiltros.Controls.Add(this.LblEmpresa);
            this.PnlFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlFiltros.Location = new System.Drawing.Point(10, 10);
            this.PnlFiltros.Name = "PnlFiltros";
            this.PnlFiltros.Size = new System.Drawing.Size(1022, 70);
            this.PnlFiltros.TabIndex = 0;
            //
            // NudEjercicio
            //
            this.NudEjercicio.Location = new System.Drawing.Point(560, 30);
            this.NudEjercicio.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            this.NudEjercicio.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
            this.NudEjercicio.Name = "NudEjercicio";
            this.NudEjercicio.Size = new System.Drawing.Size(110, 23);
            this.NudEjercicio.TabIndex = 5;
            this.NudEjercicio.Value = new decimal(new int[] { 2026, 0, 0, 0 });
            this.NudEjercicio.ValueChanged += new System.EventHandler(this.NudEjercicio_ValueChanged);
            //
            // LblEjercicio
            //
            this.LblEjercicio.AutoSize = true;
            this.LblEjercicio.Location = new System.Drawing.Point(560, 10);
            this.LblEjercicio.Name = "LblEjercicio";
            this.LblEjercicio.Size = new System.Drawing.Size(88, 15);
            this.LblEjercicio.TabIndex = 4;
            this.LblEjercicio.Text = "Ejercicio fiscal *";
            //
            // CmbTipoPeriodo
            //
            this.CmbTipoPeriodo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbTipoPeriodo.FormattingEnabled = true;
            this.CmbTipoPeriodo.Location = new System.Drawing.Point(340, 30);
            this.CmbTipoPeriodo.Name = "CmbTipoPeriodo";
            this.CmbTipoPeriodo.Size = new System.Drawing.Size(200, 23);
            this.CmbTipoPeriodo.TabIndex = 3;
            this.CmbTipoPeriodo.SelectedIndexChanged += new System.EventHandler(this.CmbTipoPeriodo_SelectedIndexChanged);
            //
            // LblTipoPeriodo
            //
            this.LblTipoPeriodo.AutoSize = true;
            this.LblTipoPeriodo.Location = new System.Drawing.Point(340, 10);
            this.LblTipoPeriodo.Name = "LblTipoPeriodo";
            this.LblTipoPeriodo.Size = new System.Drawing.Size(150, 15);
            this.LblTipoPeriodo.TabIndex = 2;
            this.LblTipoPeriodo.Text = "Periodicidad de la empresa *";
            //
            // LblEmpresaActual
            //
            this.LblEmpresaActual.AutoEllipsis = true;
            this.LblEmpresaActual.Location = new System.Drawing.Point(10, 30);
            this.LblEmpresaActual.Name = "LblEmpresaActual";
            this.LblEmpresaActual.Size = new System.Drawing.Size(310, 23);
            //
            // LblEmpresa
            //
            this.LblEmpresa.AutoSize = true;
            this.LblEmpresa.Location = new System.Drawing.Point(10, 10);
            this.LblEmpresa.Name = "LblEmpresa";
            this.LblEmpresa.Size = new System.Drawing.Size(58, 15);
            this.LblEmpresa.TabIndex = 0;
            this.LblEmpresa.Text = "Empresa seleccionada";
            //
            // TabFestivos
            //
            this.TabFestivos.BackColor = System.Drawing.Color.White;
            this.TabFestivos.Controls.Add(this.DgvFestivos);
            this.TabFestivos.Controls.Add(this.PnlNuevoFestivo);
            this.TabFestivos.Controls.Add(this.PnlFiltrosFestivos);
            this.TabFestivos.Location = new System.Drawing.Point(4, 24);
            this.TabFestivos.Name = "TabFestivos";
            this.TabFestivos.Padding = new System.Windows.Forms.Padding(10);
            this.TabFestivos.Size = new System.Drawing.Size(1042, 612);
            this.TabFestivos.TabIndex = 1;
            this.TabFestivos.Text = "2. Días festivos";
            //
            // DgvFestivos
            //
            this.DgvFestivos.AllowUserToAddRows = false;
            this.DgvFestivos.AllowUserToDeleteRows = false;
            this.DgvFestivos.AllowUserToResizeRows = false;
            this.DgvFestivos.AutoGenerateColumns = false;
            this.DgvFestivos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DgvFestivos.BackgroundColor = System.Drawing.Color.White;
            this.DgvFestivos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.DgvFestivos.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DgvFestivos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.DgvFestivos.ColumnHeadersHeight = 34;
            this.DgvFestivos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.DgvFestivos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colFecha,
            this.colDiaSemana,
            this.colDescripcionFestivo,
            this.colAlcance,
            this.colActivoFestivo});
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DgvFestivos.DefaultCellStyle = dataGridViewCellStyle8;
            this.DgvFestivos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DgvFestivos.EnableHeadersVisualStyles = false;
            this.DgvFestivos.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.DgvFestivos.Location = new System.Drawing.Point(370, 80);
            this.DgvFestivos.MultiSelect = false;
            this.DgvFestivos.Name = "DgvFestivos";
            this.DgvFestivos.ReadOnly = true;
            this.DgvFestivos.RowHeadersVisible = false;
            this.DgvFestivos.RowTemplate.Height = 28;
            this.DgvFestivos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DgvFestivos.Size = new System.Drawing.Size(662, 522);
            this.DgvFestivos.TabIndex = 2;
            this.DgvFestivos.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.DgvFestivos_CellFormatting);
            //
            // colFecha
            //
            this.colFecha.DataPropertyName = "Fecha";
            dataGridViewCellStyle9.Format = "dd/MM/yyyy";
            this.colFecha.DefaultCellStyle = dataGridViewCellStyle9;
            this.colFecha.FillWeight = 16F;
            this.colFecha.HeaderText = "Fecha";
            this.colFecha.Name = "colFecha";
            this.colFecha.ReadOnly = true;
            //
            // colDiaSemana
            //
            this.colDiaSemana.DataPropertyName = "DiaSemana";
            this.colDiaSemana.FillWeight = 14F;
            this.colDiaSemana.HeaderText = "Día";
            this.colDiaSemana.Name = "colDiaSemana";
            this.colDiaSemana.ReadOnly = true;
            //
            // colDescripcionFestivo
            //
            this.colDescripcionFestivo.DataPropertyName = "Descripcion";
            this.colDescripcionFestivo.FillWeight = 38F;
            this.colDescripcionFestivo.HeaderText = "Descripción";
            this.colDescripcionFestivo.Name = "colDescripcionFestivo";
            this.colDescripcionFestivo.ReadOnly = true;
            //
            // colAlcance
            //
            this.colAlcance.DataPropertyName = "Alcance";
            this.colAlcance.FillWeight = 24F;
            this.colAlcance.HeaderText = "Aplica a";
            this.colAlcance.Name = "colAlcance";
            this.colAlcance.ReadOnly = true;
            //
            // colActivoFestivo
            //
            this.colActivoFestivo.DataPropertyName = "Activo";
            this.colActivoFestivo.FillWeight = 8F;
            this.colActivoFestivo.HeaderText = "Activo";
            this.colActivoFestivo.Name = "colActivoFestivo";
            this.colActivoFestivo.ReadOnly = true;
            //
            // PnlNuevoFestivo
            //
            this.PnlNuevoFestivo.Controls.Add(this.GrpNuevoFestivo);
            this.PnlNuevoFestivo.Dock = System.Windows.Forms.DockStyle.Left;
            this.PnlNuevoFestivo.Location = new System.Drawing.Point(10, 80);
            this.PnlNuevoFestivo.Name = "PnlNuevoFestivo";
            this.PnlNuevoFestivo.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.PnlNuevoFestivo.Size = new System.Drawing.Size(360, 522);
            this.PnlNuevoFestivo.TabIndex = 1;
            //
            // GrpNuevoFestivo
            //
            this.GrpNuevoFestivo.Controls.Add(this.LblNotaFestivos);
            this.GrpNuevoFestivo.Controls.Add(this.BtnCambiarEstadoFestivo);
            this.GrpNuevoFestivo.Controls.Add(this.BtnAgregarFestivo);
            this.GrpNuevoFestivo.Controls.Add(this.LblEmpresaDestinoFestivo);
            this.GrpNuevoFestivo.Controls.Add(this.LblEmpresaNuevoFestivo);
            this.GrpNuevoFestivo.Controls.Add(this.CmbTipoFestivo);
            this.GrpNuevoFestivo.Controls.Add(this.LblTipoFestivo);
            this.GrpNuevoFestivo.Controls.Add(this.TxtDescripcionFestivo);
            this.GrpNuevoFestivo.Controls.Add(this.LblDescripcionFestivo);
            this.GrpNuevoFestivo.Controls.Add(this.DtpFechaFestivo);
            this.GrpNuevoFestivo.Controls.Add(this.LblFechaFestivo);
            this.GrpNuevoFestivo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.GrpNuevoFestivo.Location = new System.Drawing.Point(0, 0);
            this.GrpNuevoFestivo.Name = "GrpNuevoFestivo";
            this.GrpNuevoFestivo.Size = new System.Drawing.Size(350, 522);
            this.GrpNuevoFestivo.TabIndex = 0;
            this.GrpNuevoFestivo.TabStop = false;
            this.GrpNuevoFestivo.Text = "Agregar día festivo";
            //
            // LblNotaFestivos
            //
            this.LblNotaFestivos.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.LblNotaFestivos.Location = new System.Drawing.Point(15, 370);
            this.LblNotaFestivos.Name = "LblNotaFestivos";
            this.LblNotaFestivos.Size = new System.Drawing.Size(320, 90);
            this.LblNotaFestivos.TabIndex = 10;
            this.LblNotaFestivos.Text = "Los festivos activos se vinculan automáticamente al periodo en que caen (FechaFestivo entre inicio y fin). Los de ley aplican a todas las empresas; los de empresa solo a la seleccionada.";
            //
            // BtnCambiarEstadoFestivo
            //
            this.BtnCambiarEstadoFestivo.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.BtnCambiarEstadoFestivo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnCambiarEstadoFestivo.FlatAppearance.BorderSize = 0;
            this.BtnCambiarEstadoFestivo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnCambiarEstadoFestivo.ForeColor = System.Drawing.Color.White;
            this.BtnCambiarEstadoFestivo.Location = new System.Drawing.Point(15, 310);
            this.BtnCambiarEstadoFestivo.Name = "BtnCambiarEstadoFestivo";
            this.BtnCambiarEstadoFestivo.Size = new System.Drawing.Size(320, 38);
            this.BtnCambiarEstadoFestivo.TabIndex = 9;
            this.BtnCambiarEstadoFestivo.Text = "Activar / desactivar el seleccionado";
            this.BtnCambiarEstadoFestivo.UseVisualStyleBackColor = false;
            this.BtnCambiarEstadoFestivo.Click += new System.EventHandler(this.BtnCambiarEstadoFestivo_Click);
            //
            // BtnAgregarFestivo
            //
            this.BtnAgregarFestivo.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.BtnAgregarFestivo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnAgregarFestivo.FlatAppearance.BorderSize = 0;
            this.BtnAgregarFestivo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnAgregarFestivo.ForeColor = System.Drawing.Color.White;
            this.BtnAgregarFestivo.Location = new System.Drawing.Point(15, 262);
            this.BtnAgregarFestivo.Name = "BtnAgregarFestivo";
            this.BtnAgregarFestivo.Size = new System.Drawing.Size(320, 38);
            this.BtnAgregarFestivo.TabIndex = 8;
            this.BtnAgregarFestivo.Text = "Agregar día festivo";
            this.BtnAgregarFestivo.UseVisualStyleBackColor = false;
            this.BtnAgregarFestivo.Click += new System.EventHandler(this.BtnAgregarFestivo_Click);
            //
            // LblEmpresaDestinoFestivo
            //
            this.LblEmpresaDestinoFestivo.AutoEllipsis = true;
            this.LblEmpresaDestinoFestivo.Location = new System.Drawing.Point(15, 223);
            this.LblEmpresaDestinoFestivo.Name = "LblEmpresaDestinoFestivo";
            this.LblEmpresaDestinoFestivo.Size = new System.Drawing.Size(320, 23);
            //
            // LblEmpresaNuevoFestivo
            //
            this.LblEmpresaNuevoFestivo.AutoSize = true;
            this.LblEmpresaNuevoFestivo.Location = new System.Drawing.Point(15, 203);
            this.LblEmpresaNuevoFestivo.Name = "LblEmpresaNuevoFestivo";
            this.LblEmpresaNuevoFestivo.Size = new System.Drawing.Size(172, 15);
            this.LblEmpresaNuevoFestivo.TabIndex = 6;
            this.LblEmpresaNuevoFestivo.Text = "Empresa (solo festivos de empresa)";
            //
            // CmbTipoFestivo
            //
            this.CmbTipoFestivo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbTipoFestivo.FormattingEnabled = true;
            this.CmbTipoFestivo.Location = new System.Drawing.Point(15, 168);
            this.CmbTipoFestivo.Name = "CmbTipoFestivo";
            this.CmbTipoFestivo.Size = new System.Drawing.Size(320, 23);
            this.CmbTipoFestivo.TabIndex = 5;
            this.CmbTipoFestivo.SelectedIndexChanged += new System.EventHandler(this.CmbTipoFestivo_SelectedIndexChanged);
            //
            // LblTipoFestivo
            //
            this.LblTipoFestivo.AutoSize = true;
            this.LblTipoFestivo.Location = new System.Drawing.Point(15, 148);
            this.LblTipoFestivo.Name = "LblTipoFestivo";
            this.LblTipoFestivo.Size = new System.Drawing.Size(34, 15);
            this.LblTipoFestivo.TabIndex = 4;
            this.LblTipoFestivo.Text = "Tipo *";
            //
            // TxtDescripcionFestivo
            //
            this.TxtDescripcionFestivo.Location = new System.Drawing.Point(15, 113);
            this.TxtDescripcionFestivo.MaxLength = 100;
            this.TxtDescripcionFestivo.Name = "TxtDescripcionFestivo";
            this.TxtDescripcionFestivo.Size = new System.Drawing.Size(320, 23);
            this.TxtDescripcionFestivo.TabIndex = 3;
            //
            // LblDescripcionFestivo
            //
            this.LblDescripcionFestivo.AutoSize = true;
            this.LblDescripcionFestivo.Location = new System.Drawing.Point(15, 93);
            this.LblDescripcionFestivo.Name = "LblDescripcionFestivo";
            this.LblDescripcionFestivo.Size = new System.Drawing.Size(73, 15);
            this.LblDescripcionFestivo.TabIndex = 2;
            this.LblDescripcionFestivo.Text = "Descripción *";
            //
            // DtpFechaFestivo
            //
            this.DtpFechaFestivo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.DtpFechaFestivo.Location = new System.Drawing.Point(15, 58);
            this.DtpFechaFestivo.Name = "DtpFechaFestivo";
            this.DtpFechaFestivo.Size = new System.Drawing.Size(320, 23);
            this.DtpFechaFestivo.TabIndex = 1;
            //
            // LblFechaFestivo
            //
            this.LblFechaFestivo.AutoSize = true;
            this.LblFechaFestivo.Location = new System.Drawing.Point(15, 38);
            this.LblFechaFestivo.Name = "LblFechaFestivo";
            this.LblFechaFestivo.Size = new System.Drawing.Size(47, 15);
            this.LblFechaFestivo.TabIndex = 0;
            this.LblFechaFestivo.Text = "Fecha *";
            //
            // PnlFiltrosFestivos
            //
            this.PnlFiltrosFestivos.Controls.Add(this.BtnGenerarLey);
            this.PnlFiltrosFestivos.Controls.Add(this.LblEmpresaActualFestivo);
            this.PnlFiltrosFestivos.Controls.Add(this.LblEmpresaFiltroFestivo);
            this.PnlFiltrosFestivos.Controls.Add(this.NudAnioFestivo);
            this.PnlFiltrosFestivos.Controls.Add(this.LblAnioFestivo);
            this.PnlFiltrosFestivos.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlFiltrosFestivos.Location = new System.Drawing.Point(10, 10);
            this.PnlFiltrosFestivos.Name = "PnlFiltrosFestivos";
            this.PnlFiltrosFestivos.Size = new System.Drawing.Size(1022, 70);
            this.PnlFiltrosFestivos.TabIndex = 0;
            //
            // BtnGenerarLey
            //
            this.BtnGenerarLey.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.BtnGenerarLey.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnGenerarLey.FlatAppearance.BorderSize = 0;
            this.BtnGenerarLey.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnGenerarLey.ForeColor = System.Drawing.Color.White;
            this.BtnGenerarLey.Location = new System.Drawing.Point(450, 22);
            this.BtnGenerarLey.Name = "BtnGenerarLey";
            this.BtnGenerarLey.Size = new System.Drawing.Size(300, 36);
            this.BtnGenerarLey.TabIndex = 4;
            this.BtnGenerarLey.Text = "Generar festivos de ley del año (Art. 74 LFT)";
            this.BtnGenerarLey.UseVisualStyleBackColor = false;
            this.BtnGenerarLey.Click += new System.EventHandler(this.BtnGenerarLey_Click);
            //
            // LblEmpresaActualFestivo
            //
            this.LblEmpresaActualFestivo.AutoEllipsis = true;
            this.LblEmpresaActualFestivo.Location = new System.Drawing.Point(130, 28);
            this.LblEmpresaActualFestivo.Name = "LblEmpresaActualFestivo";
            this.LblEmpresaActualFestivo.Size = new System.Drawing.Size(300, 23);
            //
            // LblEmpresaFiltroFestivo
            //
            this.LblEmpresaFiltroFestivo.AutoSize = true;
            this.LblEmpresaFiltroFestivo.Location = new System.Drawing.Point(130, 8);
            this.LblEmpresaFiltroFestivo.Name = "LblEmpresaFiltroFestivo";
            this.LblEmpresaFiltroFestivo.Size = new System.Drawing.Size(207, 15);
            this.LblEmpresaFiltroFestivo.TabIndex = 2;
            this.LblEmpresaFiltroFestivo.Text = "Ver festivos de ley y de la empresa";
            //
            // NudAnioFestivo
            //
            this.NudAnioFestivo.Location = new System.Drawing.Point(10, 28);
            this.NudAnioFestivo.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            this.NudAnioFestivo.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
            this.NudAnioFestivo.Name = "NudAnioFestivo";
            this.NudAnioFestivo.Size = new System.Drawing.Size(100, 23);
            this.NudAnioFestivo.TabIndex = 1;
            this.NudAnioFestivo.Value = new decimal(new int[] { 2026, 0, 0, 0 });
            this.NudAnioFestivo.ValueChanged += new System.EventHandler(this.NudAnioFestivo_ValueChanged);
            //
            // LblAnioFestivo
            //
            this.LblAnioFestivo.AutoSize = true;
            this.LblAnioFestivo.Location = new System.Drawing.Point(10, 8);
            this.LblAnioFestivo.Name = "LblAnioFestivo";
            this.LblAnioFestivo.Size = new System.Drawing.Size(88, 15);
            this.LblAnioFestivo.TabIndex = 0;
            this.LblAnioFestivo.Text = "Año fiscal *";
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
            this.PnlEncabezado.TabIndex = 1;
            //
            // LblSubtitulo
            //
            this.LblSubtitulo.AutoSize = true;
            this.LblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.LblSubtitulo.Location = new System.Drawing.Point(21, 38);
            this.LblSubtitulo.Name = "LblSubtitulo";
            this.LblSubtitulo.Size = new System.Drawing.Size(560, 15);
            this.LblSubtitulo.TabIndex = 1;
            this.LblSubtitulo.Text = "Genera todos los periodos del ejercicio fiscal por empresa y periodicidad y los vincula con los días festivos.";
            //
            // LblTitulo
            //
            this.LblTitulo.AutoSize = true;
            this.LblTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.LblTitulo.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.LblTitulo.Location = new System.Drawing.Point(20, 8);
            this.LblTitulo.Name = "LblTitulo";
            this.LblTitulo.Size = new System.Drawing.Size(224, 25);
            this.LblTitulo.TabIndex = 0;
            this.LblTitulo.Text = "Periodos y días festivos";
            //
            // FrmConfigPeriodos
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1050, 704);
            this.Controls.Add(this.TabConfig);
            this.Controls.Add(this.PnlEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmConfigPeriodos";
            this.Text = "Periodos y días festivos";
            this.Load += new System.EventHandler(this.FrmConfigPeriodos_Load);
            this.TabConfig.ResumeLayout(false);
            this.TabPeriodos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DgvPeriodos)).EndInit();
            this.PnlResultado.ResumeLayout(false);
            this.GrpConfiguracion.ResumeLayout(false);
            this.GrpConfiguracion.PerformLayout();
            this.PnlFiltros.ResumeLayout(false);
            this.PnlFiltros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NudEjercicio)).EndInit();
            this.TabFestivos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DgvFestivos)).EndInit();
            this.PnlNuevoFestivo.ResumeLayout(false);
            this.GrpNuevoFestivo.ResumeLayout(false);
            this.GrpNuevoFestivo.PerformLayout();
            this.PnlFiltrosFestivos.ResumeLayout(false);
            this.PnlFiltrosFestivos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NudAnioFestivo)).EndInit();
            this.PnlEncabezado.ResumeLayout(false);
            this.PnlEncabezado.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl TabConfig;
        private System.Windows.Forms.TabPage TabPeriodos;
        private System.Windows.Forms.DataGridView DgvPeriodos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNumero;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInicio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFin;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPago;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDescanso;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colSeptimo;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colInicioMes;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colFinMes;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotalFestivos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFestivos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstatus;
        private System.Windows.Forms.Panel PnlResultado;
        private System.Windows.Forms.Label LblResultado;
        private System.Windows.Forms.GroupBox GrpConfiguracion;
        private System.Windows.Forms.Button BtnGenerar;
        private System.Windows.Forms.Button BtnGuardarConfig;
        private System.Windows.Forms.Label LblNotaConfig;
        private System.Windows.Forms.CheckBox ChkCalculaSeptimo;
        private System.Windows.Forms.ComboBox CmbDiaDescanso;
        private System.Windows.Forms.Label LblDiaDescanso;
        private System.Windows.Forms.ComboBox CmbDiaPago;
        private System.Windows.Forms.Label LblDiaPago;
        private System.Windows.Forms.ComboBox CmbDiaFin;
        private System.Windows.Forms.Label LblDiaFin;
        private System.Windows.Forms.ComboBox CmbDiaInicio;
        private System.Windows.Forms.Label LblDiaInicio;
        private System.Windows.Forms.Panel PnlFiltros;
        private System.Windows.Forms.NumericUpDown NudEjercicio;
        private System.Windows.Forms.Label LblEjercicio;
        private System.Windows.Forms.ComboBox CmbTipoPeriodo;
        private System.Windows.Forms.Label LblTipoPeriodo;
        private System.Windows.Forms.Label LblEmpresaActual;
        private System.Windows.Forms.Label LblEmpresa;
        private System.Windows.Forms.TabPage TabFestivos;
        private System.Windows.Forms.DataGridView DgvFestivos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiaSemana;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDescripcionFestivo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAlcance;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colActivoFestivo;
        private System.Windows.Forms.Panel PnlNuevoFestivo;
        private System.Windows.Forms.GroupBox GrpNuevoFestivo;
        private System.Windows.Forms.Label LblNotaFestivos;
        private System.Windows.Forms.Button BtnCambiarEstadoFestivo;
        private System.Windows.Forms.Button BtnAgregarFestivo;
        private System.Windows.Forms.Label LblEmpresaDestinoFestivo;
        private System.Windows.Forms.Label LblEmpresaNuevoFestivo;
        private System.Windows.Forms.ComboBox CmbTipoFestivo;
        private System.Windows.Forms.Label LblTipoFestivo;
        private System.Windows.Forms.TextBox TxtDescripcionFestivo;
        private System.Windows.Forms.Label LblDescripcionFestivo;
        private System.Windows.Forms.DateTimePicker DtpFechaFestivo;
        private System.Windows.Forms.Label LblFechaFestivo;
        private System.Windows.Forms.Panel PnlFiltrosFestivos;
        private System.Windows.Forms.Button BtnGenerarLey;
        private System.Windows.Forms.Label LblEmpresaActualFestivo;
        private System.Windows.Forms.Label LblEmpresaFiltroFestivo;
        private System.Windows.Forms.NumericUpDown NudAnioFestivo;
        private System.Windows.Forms.Label LblAnioFestivo;
        private System.Windows.Forms.Panel PnlEncabezado;
        private System.Windows.Forms.Label LblSubtitulo;
        private System.Windows.Forms.Label LblTitulo;
    }
}
