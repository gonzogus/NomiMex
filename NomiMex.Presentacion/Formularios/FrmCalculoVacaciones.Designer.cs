using System;
using System.Drawing;
using System.Windows.Forms;

namespace NomiMex.Presentacion.Formularios
{
    partial class FrmCalculoVacaciones
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Label lblSubtitulo;

        private GroupBox grpVacaciones;
        private Label lblEmpresa;
        private Label lblEmpresaActual;
        private Label lblEmpleado;
        private ComboBox cmbEmpleado;
        private Label lblDias;
        private NumericUpDown nudDiasSolicitados;
        private Label lblFechaInicio;
        private DateTimePicker dtpFechaInicio;
        private Label lblFechaFin;
        private DateTimePicker dtpFechaFin;
        private Label lblObservaciones;
        private TextBox txtObservaciones;
        private Label lblDatosEmpleado;

        private GroupBox grpDestino;
        private Label lblPeriodoDestino;
        private ComboBox cmbPeriodoDestino;
        private Button btnNuevoPeriodo;
        private Button btnAplicarVacaciones;
        private Label lblAyudaDestino;
        private Button btnCerrar;

        private TableLayoutPanel tlpCentro;
        private Panel pnlSaldos;
        private Label lblSaldosTitulo;
        private DataGridView dgvSaldos;
        private DataGridViewTextBoxColumn colAnioAntiguedad;
        private DataGridViewTextBoxColumn colDiasCorrespondientes;
        private DataGridViewTextBoxColumn colDiasDisfrutados;
        private DataGridViewTextBoxColumn colDiasDisponibles;
        private Label lblTotalDisponible;
        private Panel pnlDesglose;
        private Label lblDesgloseTitulo;
        private DataGridView dgvDesglose;
        private DataGridViewTextBoxColumn colConcepto;
        private DataGridViewTextBoxColumn colValor;
        private Label lblAviso;
        private Panel pnlEnviadas;
        private Label lblEnviadasTitulo;
        private DataGridView dgvEnviadas;
        private DataGridViewTextBoxColumn colPeriodo;
        private DataGridViewTextBoxColumn colDias;
        private DataGridViewTextBoxColumn colPrima;
        private DataGridViewTextBoxColumn colEstatusPeriodo;
        private DataGridViewTextBoxColumn colObservaciones;
        private Button btnDistribuirRegistradas;

        private Panel pnlTotales;
        private Label lblTotalDias;
        private Label lblTotalPrima;
        private Label lblTotalExento;
        private Label lblTotalGravado;
        private Label lblTotalIsr;
        private Label lblTotalNeto;
        private Label lblNotaEstimacion;
        private System.Windows.Forms.Panel pnlLineaEncabezado;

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
            this.pnlLineaEncabezado = new System.Windows.Forms.Panel();
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.grpVacaciones = new System.Windows.Forms.GroupBox();
            this.lblEmpresa = new System.Windows.Forms.Label();
            this.lblEmpresaActual = new System.Windows.Forms.Label();
            this.lblEmpleado = new System.Windows.Forms.Label();
            this.cmbEmpleado = new System.Windows.Forms.ComboBox();
            this.lblDias = new System.Windows.Forms.Label();
            this.nudDiasSolicitados = new System.Windows.Forms.NumericUpDown();
            this.lblFechaInicio = new System.Windows.Forms.Label();
            this.dtpFechaInicio = new System.Windows.Forms.DateTimePicker();
            this.lblFechaFin = new System.Windows.Forms.Label();
            this.dtpFechaFin = new System.Windows.Forms.DateTimePicker();
            this.lblObservaciones = new System.Windows.Forms.Label();
            this.txtObservaciones = new System.Windows.Forms.TextBox();
            this.lblDatosEmpleado = new System.Windows.Forms.Label();
            this.grpDestino = new System.Windows.Forms.GroupBox();
            this.lblPeriodoDestino = new System.Windows.Forms.Label();
            this.cmbPeriodoDestino = new System.Windows.Forms.ComboBox();
            this.btnNuevoPeriodo = new System.Windows.Forms.Button();
            this.btnAplicarVacaciones = new System.Windows.Forms.Button();
            this.lblAyudaDestino = new System.Windows.Forms.Label();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.tlpCentro = new System.Windows.Forms.TableLayoutPanel();
            this.pnlSaldos = new System.Windows.Forms.Panel();
            this.dgvSaldos = new System.Windows.Forms.DataGridView();
            this.colAnioAntiguedad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiasCorrespondientes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiasDisfrutados = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiasDisponibles = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTotalDisponible = new System.Windows.Forms.Label();
            this.lblSaldosTitulo = new System.Windows.Forms.Label();
            this.pnlDesglose = new System.Windows.Forms.Panel();
            this.dgvDesglose = new System.Windows.Forms.DataGridView();
            this.colConcepto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colValor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblAviso = new System.Windows.Forms.Label();
            this.lblDesgloseTitulo = new System.Windows.Forms.Label();
            this.pnlEnviadas = new System.Windows.Forms.Panel();
            this.dgvEnviadas = new System.Windows.Forms.DataGridView();
            this.colPeriodo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDias = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrima = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstatusPeriodo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colObservaciones = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblEnviadasTitulo = new System.Windows.Forms.Label();
            this.btnDistribuirRegistradas = new System.Windows.Forms.Button();
            this.pnlTotales = new System.Windows.Forms.Panel();
            this.lblTotalDias = new System.Windows.Forms.Label();
            this.lblTotalPrima = new System.Windows.Forms.Label();
            this.lblTotalExento = new System.Windows.Forms.Label();
            this.lblTotalGravado = new System.Windows.Forms.Label();
            this.lblTotalIsr = new System.Windows.Forms.Label();
            this.lblTotalNeto = new System.Windows.Forms.Label();
            this.lblNotaEstimacion = new System.Windows.Forms.Label();
            this.pnlEncabezado.SuspendLayout();
            this.grpVacaciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDiasSolicitados)).BeginInit();
            this.grpDestino.SuspendLayout();
            this.tlpCentro.SuspendLayout();
            this.pnlSaldos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSaldos)).BeginInit();
            this.pnlDesglose.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDesglose)).BeginInit();
            this.pnlEnviadas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEnviadas)).BeginInit();
            this.pnlTotales.SuspendLayout();
            this.SuspendLayout();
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
            this.pnlEncabezado.Size = new System.Drawing.Size(1280, 64);
            this.pnlLineaEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.pnlLineaEncabezado.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlLineaEncabezado.Location = new System.Drawing.Point(0, 61);
            this.pnlLineaEncabezado.Name = "pnlLineaEncabezado";
            this.pnlLineaEncabezado.Size = new System.Drawing.Size(1280, 3);
            this.pnlLineaEncabezado.TabIndex = 2;
            //
            // lblSubtitulo
            //
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(600, 15);
            this.lblSubtitulo.TabIndex = 0;
            this.lblSubtitulo.Text = "LFT Arts. 76 a 81 · LISR Art. 93 fracc. XIV · Los importes se calculan con las fórmulas del catálogo (CatFormulaCalculo)";
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(21, 38);
            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(380, 25);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "Vacaciones y Prima Vacacional (SAT 021)";
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(20, 8);
            //
            // grpVacaciones
            //
            this.grpVacaciones.Controls.Add(this.lblEmpresa);
            this.grpVacaciones.Controls.Add(this.lblEmpresaActual);
            this.grpVacaciones.Controls.Add(this.lblEmpleado);
            this.grpVacaciones.Controls.Add(this.cmbEmpleado);
            this.grpVacaciones.Controls.Add(this.lblDias);
            this.grpVacaciones.Controls.Add(this.nudDiasSolicitados);
            this.grpVacaciones.Controls.Add(this.lblFechaInicio);
            this.grpVacaciones.Controls.Add(this.dtpFechaInicio);
            this.grpVacaciones.Controls.Add(this.lblFechaFin);
            this.grpVacaciones.Controls.Add(this.dtpFechaFin);
            this.grpVacaciones.Controls.Add(this.lblObservaciones);
            this.grpVacaciones.Controls.Add(this.txtObservaciones);
            this.grpVacaciones.Controls.Add(this.lblDatosEmpleado);
            this.grpVacaciones.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpVacaciones.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpVacaciones.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.grpVacaciones.Location = new System.Drawing.Point(0, 58);
            this.grpVacaciones.Name = "grpVacaciones";
            this.grpVacaciones.Padding = new System.Windows.Forms.Padding(10, 3, 10, 3);
            this.grpVacaciones.Size = new System.Drawing.Size(1280, 118);
            this.grpVacaciones.TabIndex = 1;
            this.grpVacaciones.TabStop = false;
            this.grpVacaciones.Text = "1. Trabajador y vacaciones";
            //
            // lblEmpresa
            //
            this.lblEmpresa.AutoSize = true;
            this.lblEmpresa.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEmpresa.ForeColor = System.Drawing.Color.Black;
            this.lblEmpresa.Location = new System.Drawing.Point(14, 28);
            this.lblEmpresa.Name = "lblEmpresa";
            this.lblEmpresa.Size = new System.Drawing.Size(55, 15);
            this.lblEmpresa.TabIndex = 0;
            this.lblEmpresa.Text = "Empresa:";
            //
            // lblEmpresaActual
            //
            this.lblEmpresaActual.AutoEllipsis = true;
            this.lblEmpresaActual.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEmpresaActual.Location = new System.Drawing.Point(114, 24);
            this.lblEmpresaActual.Name = "lblEmpresaActual";
            this.lblEmpresaActual.Size = new System.Drawing.Size(450, 23);
            //
            // lblEmpleado
            //
            this.lblEmpleado.AutoSize = true;
            this.lblEmpleado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEmpleado.ForeColor = System.Drawing.Color.Black;
            this.lblEmpleado.Location = new System.Drawing.Point(584, 28);
            this.lblEmpleado.Name = "lblEmpleado";
            this.lblEmpleado.Size = new System.Drawing.Size(63, 15);
            this.lblEmpleado.TabIndex = 1;
            this.lblEmpleado.Text = "Empleado:";
            //
            // cmbEmpleado
            //
            this.cmbEmpleado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEmpleado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbEmpleado.FormattingEnabled = true;
            this.cmbEmpleado.Location = new System.Drawing.Point(654, 24);
            this.cmbEmpleado.MaxDropDownItems = 16;
            this.cmbEmpleado.Name = "cmbEmpleado";
            this.cmbEmpleado.Size = new System.Drawing.Size(396, 23);
            this.cmbEmpleado.TabIndex = 2;
            this.cmbEmpleado.SelectedIndexChanged += new System.EventHandler(this.cmbEmpleado_SelectedIndexChanged);
            //
            // lblDias
            //
            this.lblDias.AutoSize = true;
            this.lblDias.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDias.ForeColor = System.Drawing.Color.Black;
            this.lblDias.Location = new System.Drawing.Point(14, 63);
            this.lblDias.Name = "lblDias";
            this.lblDias.Size = new System.Drawing.Size(94, 15);
            this.lblDias.TabIndex = 3;
            this.lblDias.Text = "Días a disfrutar:";
            //
            // nudDiasSolicitados
            //
            this.nudDiasSolicitados.DecimalPlaces = 2;
            this.nudDiasSolicitados.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.nudDiasSolicitados.Location = new System.Drawing.Point(114, 59);
            this.nudDiasSolicitados.Maximum = new decimal(new int[] {
            365,
            0,
            0,
            0});
            this.nudDiasSolicitados.Minimum = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.nudDiasSolicitados.Name = "nudDiasSolicitados";
            this.nudDiasSolicitados.Size = new System.Drawing.Size(80, 23);
            this.nudDiasSolicitados.TabIndex = 4;
            this.nudDiasSolicitados.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudDiasSolicitados.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudDiasSolicitados.ValueChanged += new System.EventHandler(this.nudDiasSolicitados_ValueChanged);
            //
            // lblFechaInicio
            //
            this.lblFechaInicio.AutoSize = true;
            this.lblFechaInicio.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFechaInicio.ForeColor = System.Drawing.Color.Black;
            this.lblFechaInicio.Location = new System.Drawing.Point(214, 63);
            this.lblFechaInicio.Name = "lblFechaInicio";
            this.lblFechaInicio.Size = new System.Drawing.Size(27, 15);
            this.lblFechaInicio.TabIndex = 5;
            this.lblFechaInicio.Text = "Del:";
            //
            // dtpFechaInicio
            //
            this.dtpFechaInicio.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpFechaInicio.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaInicio.Location = new System.Drawing.Point(246, 59);
            this.dtpFechaInicio.Name = "dtpFechaInicio";
            this.dtpFechaInicio.Size = new System.Drawing.Size(108, 23);
            this.dtpFechaInicio.TabIndex = 6;
            this.dtpFechaInicio.ValueChanged += new System.EventHandler(this.dtpFechaInicio_ValueChanged);
            //
            // lblFechaFin
            //
            this.lblFechaFin.AutoSize = true;
            this.lblFechaFin.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFechaFin.ForeColor = System.Drawing.Color.Black;
            this.lblFechaFin.Location = new System.Drawing.Point(366, 63);
            this.lblFechaFin.Name = "lblFechaFin";
            this.lblFechaFin.Size = new System.Drawing.Size(18, 15);
            this.lblFechaFin.TabIndex = 7;
            this.lblFechaFin.Text = "al:";
            //
            // dtpFechaFin
            //
            this.dtpFechaFin.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpFechaFin.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaFin.Location = new System.Drawing.Point(390, 59);
            this.dtpFechaFin.Name = "dtpFechaFin";
            this.dtpFechaFin.Size = new System.Drawing.Size(108, 23);
            this.dtpFechaFin.TabIndex = 8;
            //
            // lblObservaciones
            //
            this.lblObservaciones.AutoSize = true;
            this.lblObservaciones.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblObservaciones.ForeColor = System.Drawing.Color.Black;
            this.lblObservaciones.Location = new System.Drawing.Point(518, 63);
            this.lblObservaciones.Name = "lblObservaciones";
            this.lblObservaciones.Size = new System.Drawing.Size(87, 15);
            this.lblObservaciones.TabIndex = 9;
            this.lblObservaciones.Text = "Observaciones:";
            //
            // txtObservaciones
            //
            this.txtObservaciones.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtObservaciones.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtObservaciones.Location = new System.Drawing.Point(611, 59);
            this.txtObservaciones.MaxLength = 200;
            this.txtObservaciones.Name = "txtObservaciones";
            this.txtObservaciones.Size = new System.Drawing.Size(655, 23);
            this.txtObservaciones.TabIndex = 10;
            //
            // lblDatosEmpleado
            //
            this.lblDatosEmpleado.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDatosEmpleado.AutoEllipsis = true;
            this.lblDatosEmpleado.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblDatosEmpleado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblDatosEmpleado.Location = new System.Drawing.Point(14, 92);
            this.lblDatosEmpleado.Name = "lblDatosEmpleado";
            this.lblDatosEmpleado.Size = new System.Drawing.Size(1252, 18);
            this.lblDatosEmpleado.TabIndex = 11;
            this.lblDatosEmpleado.Text = "Seleccione al trabajador que tomará vacaciones.";
            //
            // grpDestino
            //
            this.grpDestino.Controls.Add(this.lblPeriodoDestino);
            this.grpDestino.Controls.Add(this.cmbPeriodoDestino);
            this.grpDestino.Controls.Add(this.btnNuevoPeriodo);
            this.grpDestino.Controls.Add(this.btnAplicarVacaciones);
            this.grpDestino.Controls.Add(this.lblAyudaDestino);
            this.grpDestino.Controls.Add(this.btnCerrar);
            this.grpDestino.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpDestino.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpDestino.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.grpDestino.Location = new System.Drawing.Point(0, 176);
            this.grpDestino.Name = "grpDestino";
            this.grpDestino.Padding = new System.Windows.Forms.Padding(10, 3, 10, 3);
            this.grpDestino.Size = new System.Drawing.Size(1280, 96);
            this.grpDestino.TabIndex = 2;
            this.grpDestino.TabStop = false;
            this.grpDestino.Text = "2. Envío a nómina";
            //
            // lblPeriodoDestino
            //
            this.lblPeriodoDestino.AutoSize = true;
            this.lblPeriodoDestino.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPeriodoDestino.ForeColor = System.Drawing.Color.Black;
            this.lblPeriodoDestino.Location = new System.Drawing.Point(14, 28);
            this.lblPeriodoDestino.Name = "lblPeriodoDestino";
            this.lblPeriodoDestino.Size = new System.Drawing.Size(93, 15);
            this.lblPeriodoDestino.TabIndex = 0;
            this.lblPeriodoDestino.Text = "Periodo destino:";
            //
            // cmbPeriodoDestino
            //
            this.cmbPeriodoDestino.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPeriodoDestino.DropDownWidth = 480;
            this.cmbPeriodoDestino.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbPeriodoDestino.FormattingEnabled = true;
            this.cmbPeriodoDestino.Location = new System.Drawing.Point(114, 24);
            this.cmbPeriodoDestino.MaxDropDownItems = 16;
            this.cmbPeriodoDestino.Name = "cmbPeriodoDestino";
            this.cmbPeriodoDestino.Size = new System.Drawing.Size(450, 23);
            this.cmbPeriodoDestino.TabIndex = 1;
            this.cmbPeriodoDestino.SelectedIndexChanged += new System.EventHandler(this.cmbPeriodoDestino_SelectedIndexChanged);
            //
            // btnNuevoPeriodo
            //
            this.btnNuevoPeriodo.Location = new System.Drawing.Point(576, 21);
            this.btnNuevoPeriodo.Name = "btnNuevoPeriodo";
            this.btnNuevoPeriodo.Size = new System.Drawing.Size(212, 30);
            this.btnNuevoPeriodo.TabIndex = 2;
            this.btnNuevoPeriodo.Text = "+ Nuevo periodo extraordinario…";
            this.btnNuevoPeriodo.Click += new System.EventHandler(this.btnNuevoPeriodo_Click);
            this.btnNuevoPeriodo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnNuevoPeriodo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNuevoPeriodo.FlatAppearance.BorderSize = 0;
            this.btnNuevoPeriodo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNuevoPeriodo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnNuevoPeriodo.ForeColor = System.Drawing.Color.White;
            this.btnNuevoPeriodo.UseVisualStyleBackColor = false;
            //
            // btnAplicarVacaciones
            //
            this.btnAplicarVacaciones.Enabled = false;
            this.btnAplicarVacaciones.Location = new System.Drawing.Point(800, 21);
            this.btnAplicarVacaciones.Name = "btnAplicarVacaciones";
            this.btnAplicarVacaciones.Size = new System.Drawing.Size(250, 30);
            this.btnAplicarVacaciones.TabIndex = 3;
            this.btnAplicarVacaciones.Text = "Registrar vacaciones y enviar prima";
            this.btnAplicarVacaciones.Click += new System.EventHandler(this.btnAplicarVacaciones_Click);
            this.btnAplicarVacaciones.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.btnAplicarVacaciones.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAplicarVacaciones.FlatAppearance.BorderSize = 0;
            this.btnAplicarVacaciones.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAplicarVacaciones.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAplicarVacaciones.ForeColor = System.Drawing.Color.White;
            this.btnAplicarVacaciones.UseVisualStyleBackColor = false;
            //
            // lblAyudaDestino
            //
            this.lblAyudaDestino.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAyudaDestino.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAyudaDestino.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblAyudaDestino.Location = new System.Drawing.Point(14, 57);
            this.lblAyudaDestino.Name = "lblAyudaDestino";
            this.lblAyudaDestino.Size = new System.Drawing.Size(1144, 32);
            this.lblAyudaDestino.TabIndex = 4;
            this.lblAyudaDestino.Text = "Elija el periodo donde se pagará la prima vacacional o cree un periodo extraordinario.";
            //
            // btnCerrar
            //
            this.btnCerrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCerrar.Location = new System.Drawing.Point(1172, 58);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(94, 30);
            this.btnCerrar.TabIndex = 5;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            this.btnCerrar.BackColor = System.Drawing.Color.White;
            this.btnCerrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCerrar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnCerrar.FlatAppearance.BorderSize = 1;
            this.btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCerrar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnCerrar.UseVisualStyleBackColor = false;
            //
            // tlpCentro
            //
            this.tlpCentro.BackColor = System.Drawing.Color.White;
            this.tlpCentro.ColumnCount = 3;
            this.tlpCentro.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 300F));
            this.tlpCentro.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 330F));
            this.tlpCentro.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCentro.Controls.Add(this.pnlSaldos, 0, 0);
            this.tlpCentro.Controls.Add(this.pnlDesglose, 1, 0);
            this.tlpCentro.Controls.Add(this.pnlEnviadas, 2, 0);
            this.tlpCentro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCentro.Location = new System.Drawing.Point(0, 272);
            this.tlpCentro.Name = "tlpCentro";
            this.tlpCentro.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.tlpCentro.RowCount = 1;
            this.tlpCentro.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCentro.Size = new System.Drawing.Size(1280, 388);
            this.tlpCentro.TabIndex = 3;
            //
            // pnlSaldos
            //
            this.pnlSaldos.Controls.Add(this.dgvSaldos);
            this.pnlSaldos.Controls.Add(this.lblTotalDisponible);
            this.pnlSaldos.Controls.Add(this.lblSaldosTitulo);
            this.pnlSaldos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSaldos.Location = new System.Drawing.Point(9, 7);
            this.pnlSaldos.Margin = new System.Windows.Forms.Padding(3, 3, 6, 3);
            this.pnlSaldos.Name = "pnlSaldos";
            this.pnlSaldos.Size = new System.Drawing.Size(291, 374);
            this.pnlSaldos.TabIndex = 0;
            //
            // dgvSaldos
            //
            this.dgvSaldos.AutoGenerateColumns = false;
            this.dgvSaldos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSaldos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colAnioAntiguedad, this.colDiasCorrespondientes, this.colDiasDisfrutados, this.colDiasDisponibles });
            this.dgvSaldos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSaldos.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvSaldos.Location = new System.Drawing.Point(0, 24);
            this.dgvSaldos.MultiSelect = false;
            this.dgvSaldos.Name = "dgvSaldos";
            this.dgvSaldos.ReadOnly = true;
            this.dgvSaldos.Size = new System.Drawing.Size(291, 324);
            this.dgvSaldos.TabIndex = 1;
            this.dgvSaldos.AllowUserToResizeRows = false;
            this.dgvSaldos.BackgroundColor = System.Drawing.Color.White;
            this.dgvSaldos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSaldos.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvSaldos.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvSaldos.ColumnHeadersHeight = 34;
            this.dgvSaldos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvSaldos.EnableHeadersVisualStyles = false;
            this.dgvSaldos.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvSaldos.RowHeadersVisible = false;
            this.dgvSaldos.RowTemplate.Height = 28;
            this.dgvSaldos.AllowUserToAddRows = false;
            this.dgvSaldos.AllowUserToDeleteRows = false;
            this.dgvSaldos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSaldos.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvSaldos.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvSaldos.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvSaldos.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvSaldos.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvSaldos.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvSaldos.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dgvSaldos.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvSaldos.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.dgvSaldos.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvSaldos.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            //
            // Columnas de saldos
            //
            this.colAnioAntiguedad.Name = "AnioAntiguedad";
            this.colAnioAntiguedad.HeaderText = "Año";
            this.colAnioAntiguedad.DataPropertyName = "AnioAntiguedad";
            this.colAnioAntiguedad.ReadOnly = true;
            this.colAnioAntiguedad.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colAnioAntiguedad.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colAnioAntiguedad.Width = 46;
            this.colAnioAntiguedad.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colAnioAntiguedad.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colDiasCorrespondientes.Name = "DiasCorrespondientes";
            this.colDiasCorrespondientes.HeaderText = "Por ley";
            this.colDiasCorrespondientes.DataPropertyName = "DiasCorrespondientes";
            this.colDiasCorrespondientes.ReadOnly = true;
            this.colDiasCorrespondientes.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colDiasCorrespondientes.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDiasCorrespondientes.DefaultCellStyle.Format = "N2";
            this.colDiasCorrespondientes.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDiasDisfrutados.Name = "DiasDisfrutados";
            this.colDiasDisfrutados.HeaderText = "Disfrutados";
            this.colDiasDisfrutados.DataPropertyName = "DiasDisfrutados";
            this.colDiasDisfrutados.ReadOnly = true;
            this.colDiasDisfrutados.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colDiasDisfrutados.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDiasDisfrutados.DefaultCellStyle.Format = "N2";
            this.colDiasDisfrutados.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDiasDisponibles.Name = "DiasDisponibles";
            this.colDiasDisponibles.HeaderText = "Disponibles";
            this.colDiasDisponibles.DataPropertyName = "DiasDisponibles";
            this.colDiasDisponibles.ReadOnly = true;
            this.colDiasDisponibles.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colDiasDisponibles.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDiasDisponibles.DefaultCellStyle.Format = "N2";
            this.colDiasDisponibles.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(0, 135, 90);
            this.colDiasDisponibles.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.colDiasDisponibles.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            //
            // lblTotalDisponible
            //
            this.lblTotalDisponible.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblTotalDisponible.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalDisponible.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.lblTotalDisponible.Location = new System.Drawing.Point(0, 348);
            this.lblTotalDisponible.Name = "lblTotalDisponible";
            this.lblTotalDisponible.Size = new System.Drawing.Size(291, 26);
            this.lblTotalDisponible.TabIndex = 2;
            this.lblTotalDisponible.Text = "Días disponibles: 0.00";
            this.lblTotalDisponible.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblSaldosTitulo
            //
            this.lblSaldosTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSaldosTitulo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSaldosTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.lblSaldosTitulo.Location = new System.Drawing.Point(0, 0);
            this.lblSaldosTitulo.Name = "lblSaldosTitulo";
            this.lblSaldosTitulo.Size = new System.Drawing.Size(291, 24);
            this.lblSaldosTitulo.TabIndex = 0;
            this.lblSaldosTitulo.Text = "Saldo de vacaciones por año de antigüedad";
            this.lblSaldosTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlDesglose
            //
            this.pnlDesglose.Controls.Add(this.dgvDesglose);
            this.pnlDesglose.Controls.Add(this.lblAviso);
            this.pnlDesglose.Controls.Add(this.lblDesgloseTitulo);
            this.pnlDesglose.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDesglose.Location = new System.Drawing.Point(312, 7);
            this.pnlDesglose.Margin = new System.Windows.Forms.Padding(6, 3, 6, 3);
            this.pnlDesglose.Name = "pnlDesglose";
            this.pnlDesglose.Size = new System.Drawing.Size(318, 374);
            this.pnlDesglose.TabIndex = 1;
            //
            // dgvDesglose
            //
            this.dgvDesglose.AutoGenerateColumns = false;
            this.dgvDesglose.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDesglose.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colConcepto, this.colValor });
            this.dgvDesglose.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDesglose.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvDesglose.Location = new System.Drawing.Point(0, 24);
            this.dgvDesglose.MultiSelect = false;
            this.dgvDesglose.Name = "dgvDesglose";
            this.dgvDesglose.ReadOnly = true;
            this.dgvDesglose.Size = new System.Drawing.Size(318, 310);
            this.dgvDesglose.TabIndex = 1;
            this.dgvDesglose.CellToolTipTextNeeded += new System.Windows.Forms.DataGridViewCellToolTipTextNeededEventHandler(this.dgvDesglose_CellToolTipTextNeeded);
            this.dgvDesglose.AllowUserToResizeRows = false;
            this.dgvDesglose.BackgroundColor = System.Drawing.Color.White;
            this.dgvDesglose.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDesglose.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvDesglose.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvDesglose.ColumnHeadersHeight = 34;
            this.dgvDesglose.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDesglose.EnableHeadersVisualStyles = false;
            this.dgvDesglose.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvDesglose.RowHeadersVisible = false;
            this.dgvDesglose.RowTemplate.Height = 28;
            this.dgvDesglose.AllowUserToAddRows = false;
            this.dgvDesglose.AllowUserToDeleteRows = false;
            this.dgvDesglose.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDesglose.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvDesglose.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvDesglose.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvDesglose.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvDesglose.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvDesglose.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvDesglose.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dgvDesglose.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvDesglose.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.dgvDesglose.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvDesglose.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            //
            // Columnas de desglose
            //
            this.colConcepto.Name = "Concepto";
            this.colConcepto.HeaderText = "Concepto";
            this.colConcepto.DataPropertyName = "Concepto";
            this.colConcepto.ReadOnly = true;
            this.colConcepto.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colConcepto.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colConcepto.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colValor.Name = "Valor";
            this.colValor.HeaderText = "Valor";
            this.colValor.DataPropertyName = "Valor";
            this.colValor.ReadOnly = true;
            this.colValor.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colValor.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colValor.Width = 96;
            this.colValor.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colValor.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.colValor.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            //
            // lblAviso
            //
            this.lblAviso.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblAviso.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAviso.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(60)))), ((int)(((byte)(20)))));
            this.lblAviso.Location = new System.Drawing.Point(0, 334);
            this.lblAviso.Name = "lblAviso";
            this.lblAviso.Size = new System.Drawing.Size(318, 40);
            this.lblAviso.TabIndex = 2;
            this.lblAviso.Visible = false;
            //
            // lblDesgloseTitulo
            //
            this.lblDesgloseTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDesgloseTitulo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDesgloseTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.lblDesgloseTitulo.Location = new System.Drawing.Point(0, 0);
            this.lblDesgloseTitulo.Name = "lblDesgloseTitulo";
            this.lblDesgloseTitulo.Size = new System.Drawing.Size(318, 24);
            this.lblDesgloseTitulo.TabIndex = 0;
            this.lblDesgloseTitulo.Text = "Cálculo de la prima (fórmulas del catálogo)";
            this.lblDesgloseTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlEnviadas
            //
            this.pnlEnviadas.Controls.Add(this.dgvEnviadas);
            this.pnlEnviadas.Controls.Add(this.lblEnviadasTitulo);
            this.pnlEnviadas.Controls.Add(this.btnDistribuirRegistradas);
            this.pnlEnviadas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEnviadas.Location = new System.Drawing.Point(642, 7);
            this.pnlEnviadas.Margin = new System.Windows.Forms.Padding(6, 3, 3, 3);
            this.pnlEnviadas.Name = "pnlEnviadas";
            this.pnlEnviadas.Size = new System.Drawing.Size(629, 374);
            this.pnlEnviadas.TabIndex = 2;
            //
            // dgvEnviadas
            //
            this.dgvEnviadas.AutoGenerateColumns = false;
            this.dgvEnviadas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEnviadas.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colPeriodo, this.colDias, this.colPrima, this.colEstatusPeriodo, this.colObservaciones });
            this.dgvEnviadas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvEnviadas.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvEnviadas.Location = new System.Drawing.Point(0, 24);
            this.dgvEnviadas.MultiSelect = false;
            this.dgvEnviadas.Name = "dgvEnviadas";
            this.dgvEnviadas.ReadOnly = true;
            this.dgvEnviadas.ShowCellToolTips = true;
            this.dgvEnviadas.Size = new System.Drawing.Size(629, 350);
            this.dgvEnviadas.TabIndex = 1;
            this.dgvEnviadas.AllowUserToResizeRows = false;
            this.dgvEnviadas.BackgroundColor = System.Drawing.Color.White;
            this.dgvEnviadas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvEnviadas.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvEnviadas.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvEnviadas.ColumnHeadersHeight = 34;
            this.dgvEnviadas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvEnviadas.EnableHeadersVisualStyles = false;
            this.dgvEnviadas.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvEnviadas.RowHeadersVisible = false;
            this.dgvEnviadas.RowTemplate.Height = 28;
            this.dgvEnviadas.AllowUserToAddRows = false;
            this.dgvEnviadas.AllowUserToDeleteRows = false;
            this.dgvEnviadas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEnviadas.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvEnviadas.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvEnviadas.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvEnviadas.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvEnviadas.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvEnviadas.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvEnviadas.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dgvEnviadas.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvEnviadas.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.dgvEnviadas.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvEnviadas.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            //
            // Columnas de primas enviadas
            //
            this.colPeriodo.Name = "Periodo";
            this.colPeriodo.HeaderText = "Periodo";
            this.colPeriodo.DataPropertyName = "Periodo";
            this.colPeriodo.ReadOnly = true;
            this.colPeriodo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colPeriodo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colPeriodo.Width = 200;
            this.colPeriodo.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colPeriodo.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colDias.Name = "Dias";
            this.colDias.HeaderText = "Días";
            this.colDias.DataPropertyName = "Dias";
            this.colDias.ReadOnly = true;
            this.colDias.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colDias.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colDias.Width = 46;
            this.colDias.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDias.DefaultCellStyle.Format = "N2";
            this.colDias.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colPrima.Name = "Prima";
            this.colPrima.HeaderText = "Prima";
            this.colPrima.DataPropertyName = "Prima";
            this.colPrima.ReadOnly = true;
            this.colPrima.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colPrima.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colPrima.Width = 78;
            this.colPrima.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colPrima.DefaultCellStyle.Format = "C2";
            this.colPrima.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.colPrima.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colEstatusPeriodo.Name = "EstatusPeriodo";
            this.colEstatusPeriodo.HeaderText = "Estatus";
            this.colEstatusPeriodo.DataPropertyName = "EstatusPeriodo";
            this.colEstatusPeriodo.ReadOnly = true;
            this.colEstatusPeriodo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colEstatusPeriodo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colEstatusPeriodo.Width = 82;
            this.colEstatusPeriodo.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colEstatusPeriodo.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colObservaciones.Name = "Observaciones";
            this.colObservaciones.HeaderText = "Observaciones";
            this.colObservaciones.DataPropertyName = "Observaciones";
            this.colObservaciones.ReadOnly = true;
            this.colObservaciones.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colObservaciones.MinimumWidth = 92;
            this.colObservaciones.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colObservaciones.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            //
            // btnDistribuirRegistradas
            //
            this.btnDistribuirRegistradas.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnDistribuirRegistradas.Height = 32;
            this.btnDistribuirRegistradas.Name = "btnDistribuirRegistradas";
            this.btnDistribuirRegistradas.Text = "Distribuir vacaciones ya registradas";
            this.btnDistribuirRegistradas.Click += new System.EventHandler(this.btnDistribuirRegistradas_Click);
            this.btnDistribuirRegistradas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnDistribuirRegistradas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDistribuirRegistradas.FlatAppearance.BorderSize = 0;
            this.btnDistribuirRegistradas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDistribuirRegistradas.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDistribuirRegistradas.ForeColor = System.Drawing.Color.White;
            this.btnDistribuirRegistradas.UseVisualStyleBackColor = false;
            //
            // lblEnviadasTitulo
            //
            this.lblEnviadasTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEnviadasTitulo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEnviadasTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.lblEnviadasTitulo.Location = new System.Drawing.Point(0, 0);
            this.lblEnviadasTitulo.Name = "lblEnviadasTitulo";
            this.lblEnviadasTitulo.Size = new System.Drawing.Size(629, 24);
            this.lblEnviadasTitulo.TabIndex = 0;
            this.lblEnviadasTitulo.Text = "Primas vacacionales ya enviadas a nómina";
            this.lblEnviadasTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlTotales
            //
            this.pnlTotales.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(252)))));
            this.pnlTotales.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTotales.Controls.Add(this.lblTotalDias);
            this.pnlTotales.Controls.Add(this.lblTotalPrima);
            this.pnlTotales.Controls.Add(this.lblTotalExento);
            this.pnlTotales.Controls.Add(this.lblTotalGravado);
            this.pnlTotales.Controls.Add(this.lblTotalIsr);
            this.pnlTotales.Controls.Add(this.lblTotalNeto);
            this.pnlTotales.Controls.Add(this.lblNotaEstimacion);
            this.pnlTotales.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTotales.Location = new System.Drawing.Point(0, 660);
            this.pnlTotales.Name = "pnlTotales";
            this.pnlTotales.Size = new System.Drawing.Size(1280, 60);
            this.pnlTotales.TabIndex = 4;
            //
            // lblTotalDias
            //
            this.lblTotalDias.AutoSize = true;
            this.lblTotalDias.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalDias.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.lblTotalDias.Location = new System.Drawing.Point(14, 8);
            this.lblTotalDias.Name = "lblTotalDias";
            this.lblTotalDias.Size = new System.Drawing.Size(158, 17);
            this.lblTotalDias.TabIndex = 0;
            this.lblTotalDias.Text = "Días de vacaciones: 0.00";
            //
            // lblTotalPrima
            //
            this.lblTotalPrima.AutoSize = true;
            this.lblTotalPrima.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalPrima.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.lblTotalPrima.Location = new System.Drawing.Point(220, 8);
            this.lblTotalPrima.Name = "lblTotalPrima";
            this.lblTotalPrima.Size = new System.Drawing.Size(150, 17);
            this.lblTotalPrima.TabIndex = 1;
            this.lblTotalPrima.Text = "Prima vacacional: $0.00";
            //
            // lblTotalExento
            //
            this.lblTotalExento.AutoSize = true;
            this.lblTotalExento.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalExento.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.lblTotalExento.Location = new System.Drawing.Point(420, 8);
            this.lblTotalExento.Name = "lblTotalExento";
            this.lblTotalExento.Size = new System.Drawing.Size(100, 17);
            this.lblTotalExento.TabIndex = 2;
            this.lblTotalExento.Text = "Exenta: $0.00";
            //
            // lblTotalGravado
            //
            this.lblTotalGravado.AutoSize = true;
            this.lblTotalGravado.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalGravado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(60)))), ((int)(((byte)(20)))));
            this.lblTotalGravado.Location = new System.Drawing.Point(580, 8);
            this.lblTotalGravado.Name = "lblTotalGravado";
            this.lblTotalGravado.Size = new System.Drawing.Size(110, 17);
            this.lblTotalGravado.TabIndex = 3;
            this.lblTotalGravado.Text = "Gravada: $0.00";
            //
            // lblTotalIsr
            //
            this.lblTotalIsr.AutoSize = true;
            this.lblTotalIsr.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalIsr.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(60)))), ((int)(((byte)(20)))));
            this.lblTotalIsr.Location = new System.Drawing.Point(750, 8);
            this.lblTotalIsr.Name = "lblTotalIsr";
            this.lblTotalIsr.Size = new System.Drawing.Size(140, 17);
            this.lblTotalIsr.TabIndex = 4;
            this.lblTotalIsr.Text = "ISR estimado: $0.00";
            //
            // lblTotalNeto
            //
            this.lblTotalNeto.AutoSize = true;
            this.lblTotalNeto.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalNeto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.lblTotalNeto.Location = new System.Drawing.Point(950, 8);
            this.lblTotalNeto.Name = "lblTotalNeto";
            this.lblTotalNeto.Size = new System.Drawing.Size(150, 17);
            this.lblTotalNeto.TabIndex = 5;
            this.lblTotalNeto.Text = "Neto estimado: $0.00";
            //
            // lblNotaEstimacion
            //
            this.lblNotaEstimacion.AutoSize = true;
            this.lblNotaEstimacion.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblNotaEstimacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblNotaEstimacion.Location = new System.Drawing.Point(14, 34);
            this.lblNotaEstimacion.Name = "lblNotaEstimacion";
            this.lblNotaEstimacion.Size = new System.Drawing.Size(900, 13);
            this.lblNotaEstimacion.TabIndex = 6;
            this.lblNotaEstimacion.Text = "ISR y neto estimados para el pago de la prima sola, en un periodo extraordinario (art. 174 del Reglamento de la LISR). " +
    "En un periodo ordinario el ISR se calcula junto con el sueldo.";
            //
            // FrmCalculoVacaciones
            //
            this.CancelButton = this.btnCerrar;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1280, 726);
            this.Controls.Add(this.tlpCentro);
            this.Controls.Add(this.pnlTotales);
            this.Controls.Add(this.grpDestino);
            this.Controls.Add(this.grpVacaciones);
            this.Controls.Add(this.pnlEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(1180, 680);
            this.Name = "FrmCalculoVacaciones";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "NomiMex - Vacaciones y Prima Vacacional (Clave SAT 021)";
            this.Load += new System.EventHandler(this.FrmCalculoVacaciones_Load);
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.grpVacaciones.ResumeLayout(false);
            this.grpVacaciones.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDiasSolicitados)).EndInit();
            this.grpDestino.ResumeLayout(false);
            this.grpDestino.PerformLayout();
            this.tlpCentro.ResumeLayout(false);
            this.pnlSaldos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSaldos)).EndInit();
            this.pnlDesglose.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDesglose)).EndInit();
            this.pnlEnviadas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEnviadas)).EndInit();
            this.pnlTotales.ResumeLayout(false);
            this.pnlTotales.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
