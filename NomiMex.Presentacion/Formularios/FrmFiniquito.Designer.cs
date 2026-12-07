using System.Windows.Forms;

namespace NomiMex.Presentacion.Formularios
{
    partial class FrmFiniquito
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlHeader;
        private Label lblTitulo;
        private Label lblSubtitulo;

        private GroupBox grpCaptura;
        private Label lblEmpleado;
        private Label lblEmpleadoNombre;
        private Label lblFechaBaja;
        private DateTimePicker dtpFechaBaja;
        private Label lblTipoBaja;
        private ComboBox cmbTipoBaja;
        private Label lblDiasPendientes;
        private NumericUpDown nudDiasPendientes;
        private CheckBox chkIndemniza20;
        private CheckBox chkDescontarFaltas;
        private Button btnCalcular;
        private Label lblObservaciones;
        private TextBox txtObservaciones;
        private Button btnRegistrar;

        private TabControl tabResultados;
        private TabPage tabCalculo;
        private DataGridView dgvDetalle;
        private DataGridViewTextBoxColumn colConcepto;
        private DataGridViewTextBoxColumn colDiasBase;
        private DataGridViewTextBoxColumn colSalarioBase;
        private DataGridViewTextBoxColumn colImporteBruto;
        private DataGridViewTextBoxColumn colImporteExento;
        private DataGridViewTextBoxColumn colImporteGravado;
        private ListBox lstAdvertencias;
        private Panel pnlTotales;
        private Label lblAntiguedad;
        private Label lblTotalBruto;
        private Label lblTotalExentoGravado;
        private Label lblTotalIsr;
        private Label lblTotalNeto;

        private TabPage tabHistorial;
        private DataGridView dgvHistorial;
        private DataGridViewTextBoxColumn colHisFecha;
        private DataGridViewTextBoxColumn colHisTipo;
        private DataGridViewTextBoxColumn colHisCalculo;
        private DataGridViewTextBoxColumn colHisBruto;
        private DataGridViewTextBoxColumn colHisIsr;
        private DataGridViewTextBoxColumn colHisNeto;
        private DataGridViewTextBoxColumn colHisEstatus;
        private DataGridViewTextBoxColumn colHisObservaciones;
        private DataGridView dgvHistorialDetalle;
        private DataGridViewTextBoxColumn colHdConcepto;
        private DataGridViewTextBoxColumn colHdDias;
        private DataGridViewTextBoxColumn colHdSalario;
        private DataGridViewTextBoxColumn colHdBruto;
        private DataGridViewTextBoxColumn colHdExento;
        private DataGridViewTextBoxColumn colHdGravado;
        private Panel pnlHistorialAcciones;
        private Button btnMarcarRevisado;
        private Button btnMarcarPagado;

        private Panel pnlBotones;
        private Label lblNota;
        private Button btnCerrar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle estiloMoneda = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloDias = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloFecha = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.grpCaptura = new System.Windows.Forms.GroupBox();
            this.lblEmpleado = new System.Windows.Forms.Label();
            this.lblEmpleadoNombre = new System.Windows.Forms.Label();
            this.lblFechaBaja = new System.Windows.Forms.Label();
            this.dtpFechaBaja = new System.Windows.Forms.DateTimePicker();
            this.lblTipoBaja = new System.Windows.Forms.Label();
            this.cmbTipoBaja = new System.Windows.Forms.ComboBox();
            this.lblDiasPendientes = new System.Windows.Forms.Label();
            this.nudDiasPendientes = new System.Windows.Forms.NumericUpDown();
            this.chkIndemniza20 = new System.Windows.Forms.CheckBox();
            this.chkDescontarFaltas = new System.Windows.Forms.CheckBox();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.lblObservaciones = new System.Windows.Forms.Label();
            this.txtObservaciones = new System.Windows.Forms.TextBox();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.tabResultados = new System.Windows.Forms.TabControl();
            this.tabCalculo = new System.Windows.Forms.TabPage();
            this.dgvDetalle = new System.Windows.Forms.DataGridView();
            this.colConcepto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiasBase = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSalarioBase = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colImporteBruto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colImporteExento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colImporteGravado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lstAdvertencias = new System.Windows.Forms.ListBox();
            this.pnlTotales = new System.Windows.Forms.Panel();
            this.lblAntiguedad = new System.Windows.Forms.Label();
            this.lblTotalBruto = new System.Windows.Forms.Label();
            this.lblTotalExentoGravado = new System.Windows.Forms.Label();
            this.lblTotalIsr = new System.Windows.Forms.Label();
            this.lblTotalNeto = new System.Windows.Forms.Label();
            this.tabHistorial = new System.Windows.Forms.TabPage();
            this.dgvHistorial = new System.Windows.Forms.DataGridView();
            this.colHisFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHisTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHisCalculo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHisBruto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHisIsr = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHisNeto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHisEstatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHisObservaciones = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvHistorialDetalle = new System.Windows.Forms.DataGridView();
            this.colHdConcepto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHdDias = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHdSalario = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHdBruto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHdExento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHdGravado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlHistorialAcciones = new System.Windows.Forms.Panel();
            this.btnMarcarRevisado = new System.Windows.Forms.Button();
            this.btnMarcarPagado = new System.Windows.Forms.Button();
            this.pnlBotones = new System.Windows.Forms.Panel();
            this.lblNota = new System.Windows.Forms.Label();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.grpCaptura.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDiasPendientes)).BeginInit();
            this.tabResultados.SuspendLayout();
            this.tabCalculo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalle)).BeginInit();
            this.pnlTotales.SuspendLayout();
            this.tabHistorial.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistorial)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistorialDetalle)).BeginInit();
            this.pnlHistorialAcciones.SuspendLayout();
            this.pnlBotones.SuspendLayout();
            this.SuspendLayout();
            //
            // estilos de celda
            //
            estiloMoneda.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloMoneda.Format = "C2";
            estiloDias.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloDias.Format = "N4";
            estiloFecha.Format = "dd/MM/yyyy";
            //
            // pnlHeader
            //
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.pnlHeader.Controls.Add(this.lblSubtitulo);
            this.pnlHeader.Controls.Add(this.lblTitulo);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1100, 58);
            this.pnlHeader.TabIndex = 4;
            //
            // lblSubtitulo
            //
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(224)))), ((int)(((byte)(245)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(15, 34);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(700, 15);
            this.lblSubtitulo.TabIndex = 0;
            this.lblSubtitulo.Text = "LFT Arts. 50, 76, 80, 87, 162 · LISR Arts. 93 y 96 · Importes calculados con las fórmulas FINIQUITO_* del catálogo (CatFormulaCalculo)";
            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(14, 8);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(300, 25);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "Baja, finiquito y liquidación";
            //
            // grpCaptura
            //
            this.grpCaptura.Controls.Add(this.lblEmpleado);
            this.grpCaptura.Controls.Add(this.lblEmpleadoNombre);
            this.grpCaptura.Controls.Add(this.lblFechaBaja);
            this.grpCaptura.Controls.Add(this.dtpFechaBaja);
            this.grpCaptura.Controls.Add(this.lblTipoBaja);
            this.grpCaptura.Controls.Add(this.cmbTipoBaja);
            this.grpCaptura.Controls.Add(this.lblDiasPendientes);
            this.grpCaptura.Controls.Add(this.nudDiasPendientes);
            this.grpCaptura.Controls.Add(this.chkIndemniza20);
            this.grpCaptura.Controls.Add(this.chkDescontarFaltas);
            this.grpCaptura.Controls.Add(this.btnCalcular);
            this.grpCaptura.Controls.Add(this.lblObservaciones);
            this.grpCaptura.Controls.Add(this.txtObservaciones);
            this.grpCaptura.Controls.Add(this.btnRegistrar);
            this.grpCaptura.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpCaptura.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpCaptura.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.grpCaptura.Location = new System.Drawing.Point(0, 58);
            this.grpCaptura.Name = "grpCaptura";
            this.grpCaptura.Padding = new System.Windows.Forms.Padding(10, 3, 10, 3);
            this.grpCaptura.Size = new System.Drawing.Size(1100, 132);
            this.grpCaptura.TabIndex = 0;
            this.grpCaptura.TabStop = false;
            this.grpCaptura.Text = "1. Datos de la baja";
            //
            // lblEmpleado
            //
            this.lblEmpleado.AutoSize = true;
            this.lblEmpleado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEmpleado.ForeColor = System.Drawing.Color.Black;
            this.lblEmpleado.Location = new System.Drawing.Point(14, 28);
            this.lblEmpleado.Name = "lblEmpleado";
            this.lblEmpleado.Size = new System.Drawing.Size(63, 15);
            this.lblEmpleado.TabIndex = 0;
            this.lblEmpleado.Text = "Empleado:";
            //
            // lblEmpleadoNombre
            //
            this.lblEmpleadoNombre.AutoEllipsis = true;
            this.lblEmpleadoNombre.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEmpleadoNombre.ForeColor = System.Drawing.Color.Black;
            this.lblEmpleadoNombre.Location = new System.Drawing.Point(84, 28);
            this.lblEmpleadoNombre.Name = "lblEmpleadoNombre";
            this.lblEmpleadoNombre.Size = new System.Drawing.Size(330, 18);
            this.lblEmpleadoNombre.TabIndex = 1;
            //
            // lblFechaBaja
            //
            this.lblFechaBaja.AutoSize = true;
            this.lblFechaBaja.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFechaBaja.ForeColor = System.Drawing.Color.Black;
            this.lblFechaBaja.Location = new System.Drawing.Point(430, 28);
            this.lblFechaBaja.Name = "lblFechaBaja";
            this.lblFechaBaja.Size = new System.Drawing.Size(84, 15);
            this.lblFechaBaja.TabIndex = 2;
            this.lblFechaBaja.Text = "Fecha de baja:";
            //
            // dtpFechaBaja
            //
            this.dtpFechaBaja.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpFechaBaja.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaBaja.Location = new System.Drawing.Point(520, 24);
            this.dtpFechaBaja.Name = "dtpFechaBaja";
            this.dtpFechaBaja.Size = new System.Drawing.Size(108, 23);
            this.dtpFechaBaja.TabIndex = 3;
            this.dtpFechaBaja.ValueChanged += new System.EventHandler(this.Captura_Changed);
            //
            // lblTipoBaja
            //
            this.lblTipoBaja.AutoSize = true;
            this.lblTipoBaja.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTipoBaja.ForeColor = System.Drawing.Color.Black;
            this.lblTipoBaja.Location = new System.Drawing.Point(646, 28);
            this.lblTipoBaja.Name = "lblTipoBaja";
            this.lblTipoBaja.Size = new System.Drawing.Size(77, 15);
            this.lblTipoBaja.TabIndex = 4;
            this.lblTipoBaja.Text = "Tipo de baja:";
            //
            // cmbTipoBaja
            //
            this.cmbTipoBaja.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoBaja.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbTipoBaja.Location = new System.Drawing.Point(729, 24);
            this.cmbTipoBaja.Name = "cmbTipoBaja";
            this.cmbTipoBaja.Size = new System.Drawing.Size(180, 23);
            this.cmbTipoBaja.TabIndex = 5;
            this.cmbTipoBaja.SelectedIndexChanged += new System.EventHandler(this.cmbTipoBaja_SelectedIndexChanged);
            //
            // lblDiasPendientes
            //
            this.lblDiasPendientes.AutoSize = true;
            this.lblDiasPendientes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDiasPendientes.ForeColor = System.Drawing.Color.Black;
            this.lblDiasPendientes.Location = new System.Drawing.Point(14, 62);
            this.lblDiasPendientes.Name = "lblDiasPendientes";
            this.lblDiasPendientes.Size = new System.Drawing.Size(162, 15);
            this.lblDiasPendientes.TabIndex = 6;
            this.lblDiasPendientes.Text = "Días de sueldo no pagados:";
            //
            // nudDiasPendientes
            //
            this.nudDiasPendientes.DecimalPlaces = 2;
            this.nudDiasPendientes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudDiasPendientes.Location = new System.Drawing.Point(180, 58);
            this.nudDiasPendientes.Maximum = new decimal(new int[] {
            31,
            0,
            0,
            0});
            this.nudDiasPendientes.Name = "nudDiasPendientes";
            this.nudDiasPendientes.Size = new System.Drawing.Size(70, 23);
            this.nudDiasPendientes.TabIndex = 7;
            this.nudDiasPendientes.ValueChanged += new System.EventHandler(this.Captura_Changed);
            //
            // chkIndemniza20
            //
            this.chkIndemniza20.AutoSize = true;
            this.chkIndemniza20.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkIndemniza20.ForeColor = System.Drawing.Color.Black;
            this.chkIndemniza20.Location = new System.Drawing.Point(270, 61);
            this.chkIndemniza20.Name = "chkIndemniza20";
            this.chkIndemniza20.Size = new System.Drawing.Size(250, 19);
            this.chkIndemniza20.TabIndex = 8;
            this.chkIndemniza20.Text = "Indemnizar 20 días por año (Art. 50 LFT)";
            this.chkIndemniza20.CheckedChanged += new System.EventHandler(this.Captura_Changed);
            //
            // chkDescontarFaltas
            //
            this.chkDescontarFaltas.AutoSize = true;
            this.chkDescontarFaltas.Checked = true;
            this.chkDescontarFaltas.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkDescontarFaltas.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkDescontarFaltas.ForeColor = System.Drawing.Color.Black;
            this.chkDescontarFaltas.Location = new System.Drawing.Point(540, 61);
            this.chkDescontarFaltas.Name = "chkDescontarFaltas";
            this.chkDescontarFaltas.Size = new System.Drawing.Size(250, 19);
            this.chkDescontarFaltas.TabIndex = 9;
            this.chkDescontarFaltas.Text = "Descontar faltas del aguinaldo proporcional";
            this.chkDescontarFaltas.CheckedChanged += new System.EventHandler(this.Captura_Changed);
            //
            // btnCalcular
            //
            this.btnCalcular.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnCalcular.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCalcular.FlatAppearance.BorderSize = 0;
            this.btnCalcular.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalcular.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCalcular.ForeColor = System.Drawing.Color.White;
            this.btnCalcular.Location = new System.Drawing.Point(930, 22);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(150, 30);
            this.btnCalcular.TabIndex = 10;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = false;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            //
            // lblObservaciones
            //
            this.lblObservaciones.AutoSize = true;
            this.lblObservaciones.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblObservaciones.ForeColor = System.Drawing.Color.Black;
            this.lblObservaciones.Location = new System.Drawing.Point(14, 96);
            this.lblObservaciones.Name = "lblObservaciones";
            this.lblObservaciones.Size = new System.Drawing.Size(141, 15);
            this.lblObservaciones.TabIndex = 11;
            this.lblObservaciones.Text = "Motivo / observaciones:";
            //
            // txtObservaciones
            //
            this.txtObservaciones.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtObservaciones.Location = new System.Drawing.Point(180, 92);
            this.txtObservaciones.MaxLength = 500;
            this.txtObservaciones.Name = "txtObservaciones";
            this.txtObservaciones.Size = new System.Drawing.Size(729, 23);
            this.txtObservaciones.TabIndex = 12;
            //
            // btnRegistrar
            //
            this.btnRegistrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnRegistrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegistrar.Enabled = false;
            this.btnRegistrar.FlatAppearance.BorderSize = 0;
            this.btnRegistrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistrar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRegistrar.ForeColor = System.Drawing.Color.White;
            this.btnRegistrar.Location = new System.Drawing.Point(930, 88);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(150, 30);
            this.btnRegistrar.TabIndex = 13;
            this.btnRegistrar.Text = "Registrar baja";
            this.btnRegistrar.UseVisualStyleBackColor = false;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            //
            // tabResultados
            //
            this.tabResultados.Controls.Add(this.tabCalculo);
            this.tabResultados.Controls.Add(this.tabHistorial);
            this.tabResultados.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabResultados.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tabResultados.Location = new System.Drawing.Point(0, 190);
            this.tabResultados.Name = "tabResultados";
            this.tabResultados.SelectedIndex = 0;
            this.tabResultados.Size = new System.Drawing.Size(1100, 420);
            this.tabResultados.TabIndex = 1;
            //
            // tabCalculo
            //
            this.tabCalculo.Controls.Add(this.dgvDetalle);
            this.tabCalculo.Controls.Add(this.lstAdvertencias);
            this.tabCalculo.Controls.Add(this.pnlTotales);
            this.tabCalculo.Location = new System.Drawing.Point(4, 24);
            this.tabCalculo.Name = "tabCalculo";
            this.tabCalculo.Padding = new System.Windows.Forms.Padding(6);
            this.tabCalculo.Size = new System.Drawing.Size(1092, 392);
            this.tabCalculo.TabIndex = 0;
            this.tabCalculo.Text = "2. Cálculo";
            this.tabCalculo.UseVisualStyleBackColor = true;
            //
            // dgvDetalle
            //
            this.dgvDetalle.AllowUserToAddRows = false;
            this.dgvDetalle.AllowUserToDeleteRows = false;
            this.dgvDetalle.AutoGenerateColumns = false;
            this.dgvDetalle.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetalle.BackgroundColor = System.Drawing.Color.White;
            this.dgvDetalle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetalle.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colConcepto,
            this.colDiasBase,
            this.colSalarioBase,
            this.colImporteBruto,
            this.colImporteExento,
            this.colImporteGravado});
            this.dgvDetalle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDetalle.Location = new System.Drawing.Point(6, 6);
            this.dgvDetalle.Name = "dgvDetalle";
            this.dgvDetalle.ReadOnly = true;
            this.dgvDetalle.RowHeadersVisible = false;
            this.dgvDetalle.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDetalle.Size = new System.Drawing.Size(1080, 246);
            this.dgvDetalle.TabIndex = 0;
            //
            // colConcepto
            //
            this.colConcepto.DataPropertyName = "Concepto";
            this.colConcepto.FillWeight = 220F;
            this.colConcepto.HeaderText = "Concepto";
            this.colConcepto.Name = "colConcepto";
            this.colConcepto.ReadOnly = true;
            //
            // colDiasBase
            //
            this.colDiasBase.DataPropertyName = "DiasBase";
            this.colDiasBase.DefaultCellStyle = estiloDias;
            this.colDiasBase.HeaderText = "Días";
            this.colDiasBase.Name = "colDiasBase";
            this.colDiasBase.ReadOnly = true;
            //
            // colSalarioBase
            //
            this.colSalarioBase.DataPropertyName = "SalarioBase";
            this.colSalarioBase.DefaultCellStyle = estiloMoneda;
            this.colSalarioBase.HeaderText = "Salario base";
            this.colSalarioBase.Name = "colSalarioBase";
            this.colSalarioBase.ReadOnly = true;
            //
            // colImporteBruto
            //
            this.colImporteBruto.DataPropertyName = "ImporteBruto";
            this.colImporteBruto.DefaultCellStyle = estiloMoneda;
            this.colImporteBruto.HeaderText = "Importe";
            this.colImporteBruto.Name = "colImporteBruto";
            this.colImporteBruto.ReadOnly = true;
            //
            // colImporteExento
            //
            this.colImporteExento.DataPropertyName = "ImporteExento";
            this.colImporteExento.DefaultCellStyle = estiloMoneda;
            this.colImporteExento.HeaderText = "Exento";
            this.colImporteExento.Name = "colImporteExento";
            this.colImporteExento.ReadOnly = true;
            //
            // colImporteGravado
            //
            this.colImporteGravado.DataPropertyName = "ImporteGravado";
            this.colImporteGravado.DefaultCellStyle = estiloMoneda;
            this.colImporteGravado.HeaderText = "Gravado";
            this.colImporteGravado.Name = "colImporteGravado";
            this.colImporteGravado.ReadOnly = true;
            //
            // lstAdvertencias
            //
            this.lstAdvertencias.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lstAdvertencias.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(83)))), ((int)(((byte)(9)))));
            this.lstAdvertencias.HorizontalScrollbar = true;
            this.lstAdvertencias.IntegralHeight = false;
            this.lstAdvertencias.ItemHeight = 15;
            this.lstAdvertencias.Location = new System.Drawing.Point(6, 252);
            this.lstAdvertencias.Name = "lstAdvertencias";
            this.lstAdvertencias.Size = new System.Drawing.Size(1080, 70);
            this.lstAdvertencias.TabIndex = 1;
            //
            // pnlTotales
            //
            this.pnlTotales.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.pnlTotales.Controls.Add(this.lblAntiguedad);
            this.pnlTotales.Controls.Add(this.lblTotalBruto);
            this.pnlTotales.Controls.Add(this.lblTotalExentoGravado);
            this.pnlTotales.Controls.Add(this.lblTotalIsr);
            this.pnlTotales.Controls.Add(this.lblTotalNeto);
            this.pnlTotales.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTotales.Location = new System.Drawing.Point(6, 322);
            this.pnlTotales.Name = "pnlTotales";
            this.pnlTotales.Size = new System.Drawing.Size(1080, 64);
            this.pnlTotales.TabIndex = 2;
            //
            // lblAntiguedad
            //
            this.lblAntiguedad.Location = new System.Drawing.Point(10, 8);
            this.lblAntiguedad.Name = "lblAntiguedad";
            this.lblAntiguedad.Size = new System.Drawing.Size(300, 18);
            this.lblAntiguedad.TabIndex = 0;
            this.lblAntiguedad.Text = "Antigüedad: —";
            //
            // lblTotalBruto
            //
            this.lblTotalBruto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotalBruto.Location = new System.Drawing.Point(10, 36);
            this.lblTotalBruto.Name = "lblTotalBruto";
            this.lblTotalBruto.Size = new System.Drawing.Size(300, 18);
            this.lblTotalBruto.TabIndex = 1;
            this.lblTotalBruto.Text = "Total bruto: $0.00";
            //
            // lblTotalExentoGravado
            //
            this.lblTotalExentoGravado.Location = new System.Drawing.Point(330, 8);
            this.lblTotalExentoGravado.Name = "lblTotalExentoGravado";
            this.lblTotalExentoGravado.Size = new System.Drawing.Size(400, 18);
            this.lblTotalExentoGravado.TabIndex = 2;
            this.lblTotalExentoGravado.Text = "Exento: $0.00 · Gravado: $0.00";
            //
            // lblTotalIsr
            //
            this.lblTotalIsr.Location = new System.Drawing.Point(330, 36);
            this.lblTotalIsr.Name = "lblTotalIsr";
            this.lblTotalIsr.Size = new System.Drawing.Size(400, 18);
            this.lblTotalIsr.TabIndex = 3;
            this.lblTotalIsr.Text = "ISR: $0.00";
            //
            // lblTotalNeto
            //
            this.lblTotalNeto.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalNeto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.lblTotalNeto.Location = new System.Drawing.Point(760, 18);
            this.lblTotalNeto.Name = "lblTotalNeto";
            this.lblTotalNeto.Size = new System.Drawing.Size(310, 26);
            this.lblTotalNeto.TabIndex = 4;
            this.lblTotalNeto.Text = "Neto a pagar: $0.00";
            this.lblTotalNeto.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // tabHistorial
            //
            this.tabHistorial.Controls.Add(this.dgvHistorial);
            this.tabHistorial.Controls.Add(this.dgvHistorialDetalle);
            this.tabHistorial.Controls.Add(this.pnlHistorialAcciones);
            this.tabHistorial.Location = new System.Drawing.Point(4, 24);
            this.tabHistorial.Name = "tabHistorial";
            this.tabHistorial.Padding = new System.Windows.Forms.Padding(6);
            this.tabHistorial.Size = new System.Drawing.Size(1092, 392);
            this.tabHistorial.TabIndex = 1;
            this.tabHistorial.Text = "Historial de finiquitos";
            this.tabHistorial.UseVisualStyleBackColor = true;
            //
            // dgvHistorial
            //
            this.dgvHistorial.AllowUserToAddRows = false;
            this.dgvHistorial.AllowUserToDeleteRows = false;
            this.dgvHistorial.AutoGenerateColumns = false;
            this.dgvHistorial.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHistorial.BackgroundColor = System.Drawing.Color.White;
            this.dgvHistorial.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHistorial.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colHisFecha,
            this.colHisTipo,
            this.colHisCalculo,
            this.colHisBruto,
            this.colHisIsr,
            this.colHisNeto,
            this.colHisEstatus,
            this.colHisObservaciones});
            this.dgvHistorial.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHistorial.Location = new System.Drawing.Point(6, 46);
            this.dgvHistorial.MultiSelect = false;
            this.dgvHistorial.Name = "dgvHistorial";
            this.dgvHistorial.ReadOnly = true;
            this.dgvHistorial.RowHeadersVisible = false;
            this.dgvHistorial.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHistorial.Size = new System.Drawing.Size(1080, 180);
            this.dgvHistorial.TabIndex = 1;
            this.dgvHistorial.SelectionChanged += new System.EventHandler(this.dgvHistorial_SelectionChanged);
            //
            // colHisFecha
            //
            this.colHisFecha.DataPropertyName = "FechaBaja";
            this.colHisFecha.DefaultCellStyle = estiloFecha;
            this.colHisFecha.HeaderText = "Fecha de baja";
            this.colHisFecha.Name = "colHisFecha";
            this.colHisFecha.ReadOnly = true;
            //
            // colHisTipo
            //
            this.colHisTipo.DataPropertyName = "TipoBaja";
            this.colHisTipo.HeaderText = "Tipo";
            this.colHisTipo.Name = "colHisTipo";
            this.colHisTipo.ReadOnly = true;
            //
            // colHisCalculo
            //
            this.colHisCalculo.DataPropertyName = "FechaCalculo";
            this.colHisCalculo.DefaultCellStyle = estiloFecha;
            this.colHisCalculo.HeaderText = "Calculado";
            this.colHisCalculo.Name = "colHisCalculo";
            this.colHisCalculo.ReadOnly = true;
            //
            // colHisBruto
            //
            this.colHisBruto.DataPropertyName = "TotalBruto";
            this.colHisBruto.DefaultCellStyle = estiloMoneda;
            this.colHisBruto.HeaderText = "Bruto";
            this.colHisBruto.Name = "colHisBruto";
            this.colHisBruto.ReadOnly = true;
            //
            // colHisIsr
            //
            this.colHisIsr.DataPropertyName = "ISRFiniquito";
            this.colHisIsr.DefaultCellStyle = estiloMoneda;
            this.colHisIsr.HeaderText = "ISR";
            this.colHisIsr.Name = "colHisIsr";
            this.colHisIsr.ReadOnly = true;
            //
            // colHisNeto
            //
            this.colHisNeto.DataPropertyName = "TotalNeto";
            this.colHisNeto.DefaultCellStyle = estiloMoneda;
            this.colHisNeto.HeaderText = "Neto";
            this.colHisNeto.Name = "colHisNeto";
            this.colHisNeto.ReadOnly = true;
            //
            // colHisEstatus
            //
            this.colHisEstatus.DataPropertyName = "Estatus";
            this.colHisEstatus.HeaderText = "Estatus";
            this.colHisEstatus.Name = "colHisEstatus";
            this.colHisEstatus.ReadOnly = true;
            //
            // colHisObservaciones
            //
            this.colHisObservaciones.DataPropertyName = "Observaciones";
            this.colHisObservaciones.FillWeight = 200F;
            this.colHisObservaciones.HeaderText = "Observaciones";
            this.colHisObservaciones.Name = "colHisObservaciones";
            this.colHisObservaciones.ReadOnly = true;
            //
            // dgvHistorialDetalle
            //
            this.dgvHistorialDetalle.AllowUserToAddRows = false;
            this.dgvHistorialDetalle.AllowUserToDeleteRows = false;
            this.dgvHistorialDetalle.AutoGenerateColumns = false;
            this.dgvHistorialDetalle.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHistorialDetalle.BackgroundColor = System.Drawing.Color.White;
            this.dgvHistorialDetalle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHistorialDetalle.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colHdConcepto,
            this.colHdDias,
            this.colHdSalario,
            this.colHdBruto,
            this.colHdExento,
            this.colHdGravado});
            this.dgvHistorialDetalle.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvHistorialDetalle.Location = new System.Drawing.Point(6, 226);
            this.dgvHistorialDetalle.Name = "dgvHistorialDetalle";
            this.dgvHistorialDetalle.ReadOnly = true;
            this.dgvHistorialDetalle.RowHeadersVisible = false;
            this.dgvHistorialDetalle.Size = new System.Drawing.Size(1080, 160);
            this.dgvHistorialDetalle.TabIndex = 2;
            //
            // colHdConcepto
            //
            this.colHdConcepto.DataPropertyName = "Concepto";
            this.colHdConcepto.FillWeight = 220F;
            this.colHdConcepto.HeaderText = "Concepto";
            this.colHdConcepto.Name = "colHdConcepto";
            this.colHdConcepto.ReadOnly = true;
            //
            // colHdDias
            //
            this.colHdDias.DataPropertyName = "DiasBase";
            this.colHdDias.DefaultCellStyle = estiloDias;
            this.colHdDias.HeaderText = "Días";
            this.colHdDias.Name = "colHdDias";
            this.colHdDias.ReadOnly = true;
            //
            // colHdSalario
            //
            this.colHdSalario.DataPropertyName = "SalarioBase";
            this.colHdSalario.DefaultCellStyle = estiloMoneda;
            this.colHdSalario.HeaderText = "Salario base";
            this.colHdSalario.Name = "colHdSalario";
            this.colHdSalario.ReadOnly = true;
            //
            // colHdBruto
            //
            this.colHdBruto.DataPropertyName = "ImporteBruto";
            this.colHdBruto.DefaultCellStyle = estiloMoneda;
            this.colHdBruto.HeaderText = "Importe";
            this.colHdBruto.Name = "colHdBruto";
            this.colHdBruto.ReadOnly = true;
            //
            // colHdExento
            //
            this.colHdExento.DataPropertyName = "ImporteExento";
            this.colHdExento.DefaultCellStyle = estiloMoneda;
            this.colHdExento.HeaderText = "Exento";
            this.colHdExento.Name = "colHdExento";
            this.colHdExento.ReadOnly = true;
            //
            // colHdGravado
            //
            this.colHdGravado.DataPropertyName = "ImporteGravado";
            this.colHdGravado.DefaultCellStyle = estiloMoneda;
            this.colHdGravado.HeaderText = "Gravado";
            this.colHdGravado.Name = "colHdGravado";
            this.colHdGravado.ReadOnly = true;
            //
            // pnlHistorialAcciones
            //
            this.pnlHistorialAcciones.Controls.Add(this.btnMarcarRevisado);
            this.pnlHistorialAcciones.Controls.Add(this.btnMarcarPagado);
            this.pnlHistorialAcciones.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHistorialAcciones.Location = new System.Drawing.Point(6, 6);
            this.pnlHistorialAcciones.Name = "pnlHistorialAcciones";
            this.pnlHistorialAcciones.Size = new System.Drawing.Size(1080, 40);
            this.pnlHistorialAcciones.TabIndex = 0;
            //
            // btnMarcarRevisado
            //
            this.btnMarcarRevisado.Enabled = false;
            this.btnMarcarRevisado.Location = new System.Drawing.Point(0, 5);
            this.btnMarcarRevisado.Name = "btnMarcarRevisado";
            this.btnMarcarRevisado.Size = new System.Drawing.Size(160, 28);
            this.btnMarcarRevisado.TabIndex = 0;
            this.btnMarcarRevisado.Text = "Marcar como revisado";
            this.btnMarcarRevisado.UseVisualStyleBackColor = true;
            this.btnMarcarRevisado.Click += new System.EventHandler(this.btnMarcarRevisado_Click);
            //
            // btnMarcarPagado
            //
            this.btnMarcarPagado.Enabled = false;
            this.btnMarcarPagado.Location = new System.Drawing.Point(170, 5);
            this.btnMarcarPagado.Name = "btnMarcarPagado";
            this.btnMarcarPagado.Size = new System.Drawing.Size(160, 28);
            this.btnMarcarPagado.TabIndex = 1;
            this.btnMarcarPagado.Text = "Marcar como pagado";
            this.btnMarcarPagado.UseVisualStyleBackColor = true;
            this.btnMarcarPagado.Click += new System.EventHandler(this.btnMarcarPagado_Click);
            //
            // pnlBotones
            //
            this.pnlBotones.Controls.Add(this.lblNota);
            this.pnlBotones.Controls.Add(this.btnCerrar);
            this.pnlBotones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBotones.Location = new System.Drawing.Point(0, 610);
            this.pnlBotones.Name = "pnlBotones";
            this.pnlBotones.Size = new System.Drawing.Size(1100, 50);
            this.pnlBotones.TabIndex = 2;
            //
            // lblNota
            //
            this.lblNota.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblNota.ForeColor = System.Drawing.Color.DimGray;
            this.lblNota.Location = new System.Drawing.Point(12, 8);
            this.lblNota.Name = "lblNota";
            this.lblNota.Size = new System.Drawing.Size(900, 34);
            this.lblNota.TabIndex = 0;
            this.lblNota.Text = "Registrar la baja da de baja al empleado, cierra su contrato y suspende su crédito INFONAVIT. Los días, topes y exenciones salen de la política empresarial vigente y de las fórmulas del catálogo.";
            //
            // btnCerrar
            //
            this.btnCerrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCerrar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCerrar.Location = new System.Drawing.Point(980, 10);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(100, 30);
            this.btnCerrar.TabIndex = 1;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            //
            // FrmFiniquito
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.CancelButton = this.btnCerrar;
            this.ClientSize = new System.Drawing.Size(1100, 660);
            this.Controls.Add(this.tabResultados);
            this.Controls.Add(this.pnlBotones);
            this.Controls.Add(this.grpCaptura);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(900, 560);
            this.Name = "FrmFiniquito";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Baja, finiquito y liquidación";
            this.Load += new System.EventHandler(this.FrmFiniquito_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpCaptura.ResumeLayout(false);
            this.grpCaptura.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDiasPendientes)).EndInit();
            this.tabResultados.ResumeLayout(false);
            this.tabCalculo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalle)).EndInit();
            this.pnlTotales.ResumeLayout(false);
            this.tabHistorial.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistorial)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistorialDetalle)).EndInit();
            this.pnlHistorialAcciones.ResumeLayout(false);
            this.pnlBotones.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
