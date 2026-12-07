using System;
using System.Drawing;
using System.Windows.Forms;

namespace NomiMex.Presentacion.Formularios
{
    partial class FrmCalculoAguinaldo
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Label lblSubtitulo;

        private GroupBox grpParametros;
        private Label lblEmpresa;
        private Label lblEmpresaActual;
        private Label lblEjercicio;
        private NumericUpDown nudEjercicio;
        private Label lblFechaCorte;
        private DateTimePicker dtpFechaCorte;
        private CheckBox chkDescontarFaltas;
        private CheckBox chkTodosEmpleados;
        private Label lblEmpleado;
        private ComboBox cmbEmpleado;
        private Button btnCalcular;

        private GroupBox grpDestino;
        private Label lblPeriodoDestino;
        private ComboBox cmbPeriodoDestino;
        private Button btnNuevoPeriodo;
        private Button btnEnviarNomina;
        private Label lblAyudaDestino;
        private Button btnExportarExcel;
        private Button btnCerrar;

        private DataGridView dgvResultados;
        private DataGridViewCheckBoxColumn colSeleccionado;
        private DataGridViewTextBoxColumn colNumeroEmpleado;
        private DataGridViewTextBoxColumn colNombreCompleto;
        private DataGridViewTextBoxColumn colFechaIngreso;
        private DataGridViewTextBoxColumn colDiasTrabajados;
        private DataGridViewTextBoxColumn colDiasFaltas;
        private DataGridViewTextBoxColumn colDiasLey;
        private DataGridViewTextBoxColumn colDiasProporcionales;
        private DataGridViewTextBoxColumn colSalarioDiario;
        private DataGridViewTextBoxColumn colAguinaldoBruto;
        private DataGridViewTextBoxColumn colAguinaldoExento;
        private DataGridViewTextBoxColumn colAguinaldoGravado;
        private DataGridViewTextBoxColumn colIsrEstimado;
        private DataGridViewTextBoxColumn colNetoEstimado;
        private DataGridViewTextBoxColumn colEstado;

        private Panel pnlTotales;
        private Label lblTotalEmpleados;
        private Label lblTotalBruto;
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
            this.grpParametros = new System.Windows.Forms.GroupBox();
            this.lblEmpresa = new System.Windows.Forms.Label();
            this.lblEmpresaActual = new System.Windows.Forms.Label();
            this.lblEjercicio = new System.Windows.Forms.Label();
            this.nudEjercicio = new System.Windows.Forms.NumericUpDown();
            this.lblFechaCorte = new System.Windows.Forms.Label();
            this.dtpFechaCorte = new System.Windows.Forms.DateTimePicker();
            this.chkDescontarFaltas = new System.Windows.Forms.CheckBox();
            this.chkTodosEmpleados = new System.Windows.Forms.CheckBox();
            this.lblEmpleado = new System.Windows.Forms.Label();
            this.cmbEmpleado = new System.Windows.Forms.ComboBox();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.grpDestino = new System.Windows.Forms.GroupBox();
            this.lblPeriodoDestino = new System.Windows.Forms.Label();
            this.cmbPeriodoDestino = new System.Windows.Forms.ComboBox();
            this.btnNuevoPeriodo = new System.Windows.Forms.Button();
            this.btnEnviarNomina = new System.Windows.Forms.Button();
            this.lblAyudaDestino = new System.Windows.Forms.Label();
            this.btnExportarExcel = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.dgvResultados = new System.Windows.Forms.DataGridView();
            this.colSeleccionado = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colNumeroEmpleado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNombreCompleto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFechaIngreso = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiasTrabajados = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiasFaltas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiasLey = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiasProporcionales = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSalarioDiario = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAguinaldoBruto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAguinaldoExento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAguinaldoGravado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIsrEstimado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNetoEstimado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTotales = new System.Windows.Forms.Panel();
            this.lblTotalEmpleados = new System.Windows.Forms.Label();
            this.lblTotalBruto = new System.Windows.Forms.Label();
            this.lblTotalExento = new System.Windows.Forms.Label();
            this.lblTotalGravado = new System.Windows.Forms.Label();
            this.lblTotalIsr = new System.Windows.Forms.Label();
            this.lblTotalNeto = new System.Windows.Forms.Label();
            this.lblNotaEstimacion = new System.Windows.Forms.Label();
            this.pnlEncabezado.SuspendLayout();
            this.grpParametros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudEjercicio)).BeginInit();
            this.grpDestino.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResultados)).BeginInit();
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
            this.lblSubtitulo.Text = "LFT Art. 87 · LISR Art. 93 fracc. XIV · Los importes se calculan con las fórmulas del catálogo (CatFormulaCalculo)";
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(21, 38);
            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(300, 25);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "Cálculo de Aguinaldo (SAT 002)";
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(20, 8);
            //
            // grpParametros
            //
            this.grpParametros.Controls.Add(this.lblEmpresa);
            this.grpParametros.Controls.Add(this.lblEmpresaActual);
            this.grpParametros.Controls.Add(this.lblEjercicio);
            this.grpParametros.Controls.Add(this.nudEjercicio);
            this.grpParametros.Controls.Add(this.lblFechaCorte);
            this.grpParametros.Controls.Add(this.dtpFechaCorte);
            this.grpParametros.Controls.Add(this.chkDescontarFaltas);
            this.grpParametros.Controls.Add(this.chkTodosEmpleados);
            this.grpParametros.Controls.Add(this.lblEmpleado);
            this.grpParametros.Controls.Add(this.cmbEmpleado);
            this.grpParametros.Controls.Add(this.btnCalcular);
            this.grpParametros.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpParametros.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpParametros.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.grpParametros.Location = new System.Drawing.Point(0, 58);
            this.grpParametros.Name = "grpParametros";
            this.grpParametros.Padding = new System.Windows.Forms.Padding(10, 3, 10, 3);
            this.grpParametros.Size = new System.Drawing.Size(1280, 96);
            this.grpParametros.TabIndex = 1;
            this.grpParametros.TabStop = false;
            this.grpParametros.Text = "1. Cálculo";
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
            this.lblEmpresaActual.Location = new System.Drawing.Point(76, 24);
            this.lblEmpresaActual.Name = "lblEmpresaActual";
            this.lblEmpresaActual.Size = new System.Drawing.Size(400, 23);
            //
            // lblEjercicio
            //
            this.lblEjercicio.AutoSize = true;
            this.lblEjercicio.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEjercicio.ForeColor = System.Drawing.Color.Black;
            this.lblEjercicio.Location = new System.Drawing.Point(496, 28);
            this.lblEjercicio.Name = "lblEjercicio";
            this.lblEjercicio.Size = new System.Drawing.Size(54, 15);
            this.lblEjercicio.TabIndex = 1;
            this.lblEjercicio.Text = "Ejercicio:";
            //
            // nudEjercicio
            //
            this.nudEjercicio.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudEjercicio.Location = new System.Drawing.Point(556, 24);
            this.nudEjercicio.Maximum = new decimal(new int[] {
            2100,
            0,
            0,
            0});
            this.nudEjercicio.Minimum = new decimal(new int[] {
            2020,
            0,
            0,
            0});
            this.nudEjercicio.Name = "nudEjercicio";
            this.nudEjercicio.Size = new System.Drawing.Size(70, 23);
            this.nudEjercicio.TabIndex = 2;
            this.nudEjercicio.Value = new decimal(new int[] {
            2026,
            0,
            0,
            0});
            this.nudEjercicio.ValueChanged += new System.EventHandler(this.nudEjercicio_ValueChanged);
            //
            // lblFechaCorte
            //
            this.lblFechaCorte.AutoSize = true;
            this.lblFechaCorte.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFechaCorte.ForeColor = System.Drawing.Color.Black;
            this.lblFechaCorte.Location = new System.Drawing.Point(646, 28);
            this.lblFechaCorte.Name = "lblFechaCorte";
            this.lblFechaCorte.Size = new System.Drawing.Size(87, 15);
            this.lblFechaCorte.TabIndex = 3;
            this.lblFechaCorte.Text = "Fecha de corte:";
            //
            // dtpFechaCorte
            //
            this.dtpFechaCorte.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpFechaCorte.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaCorte.Location = new System.Drawing.Point(739, 24);
            this.dtpFechaCorte.Name = "dtpFechaCorte";
            this.dtpFechaCorte.Size = new System.Drawing.Size(108, 23);
            this.dtpFechaCorte.TabIndex = 4;
            this.dtpFechaCorte.ValueChanged += new System.EventHandler(this.dtpFechaCorte_ValueChanged);
            //
            // chkDescontarFaltas
            //
            this.chkDescontarFaltas.AutoSize = true;
            this.chkDescontarFaltas.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkDescontarFaltas.ForeColor = System.Drawing.Color.Black;
            this.chkDescontarFaltas.Location = new System.Drawing.Point(868, 26);
            this.chkDescontarFaltas.Name = "chkDescontarFaltas";
            this.chkDescontarFaltas.Size = new System.Drawing.Size(182, 19);
            this.chkDescontarFaltas.TabIndex = 5;
            this.chkDescontarFaltas.Text = "Descontar faltas / retardos registrados";
            this.chkDescontarFaltas.UseVisualStyleBackColor = true;
            this.chkDescontarFaltas.CheckedChanged += new System.EventHandler(this.chkDescontarFaltas_CheckedChanged);
            //
            // chkTodosEmpleados
            //
            this.chkTodosEmpleados.AutoSize = true;
            this.chkTodosEmpleados.Checked = true;
            this.chkTodosEmpleados.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkTodosEmpleados.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkTodosEmpleados.ForeColor = System.Drawing.Color.Black;
            this.chkTodosEmpleados.Location = new System.Drawing.Point(17, 62);
            this.chkTodosEmpleados.Name = "chkTodosEmpleados";
            this.chkTodosEmpleados.Size = new System.Drawing.Size(187, 19);
            this.chkTodosEmpleados.TabIndex = 6;
            this.chkTodosEmpleados.Text = "Calcular toda la plantilla activa";
            this.chkTodosEmpleados.UseVisualStyleBackColor = true;
            this.chkTodosEmpleados.CheckedChanged += new System.EventHandler(this.chkTodosEmpleados_CheckedChanged);
            //
            // lblEmpleado
            //
            this.lblEmpleado.AutoSize = true;
            this.lblEmpleado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEmpleado.ForeColor = System.Drawing.Color.Black;
            this.lblEmpleado.Location = new System.Drawing.Point(226, 63);
            this.lblEmpleado.Name = "lblEmpleado";
            this.lblEmpleado.Size = new System.Drawing.Size(63, 15);
            this.lblEmpleado.TabIndex = 7;
            this.lblEmpleado.Text = "Empleado:";
            //
            // cmbEmpleado
            //
            this.cmbEmpleado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEmpleado.Enabled = false;
            this.cmbEmpleado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbEmpleado.FormattingEnabled = true;
            this.cmbEmpleado.Location = new System.Drawing.Point(294, 59);
            this.cmbEmpleado.Name = "cmbEmpleado";
            this.cmbEmpleado.Size = new System.Drawing.Size(332, 23);
            this.cmbEmpleado.TabIndex = 8;
            //
            // btnCalcular
            //
            this.btnCalcular.Location = new System.Drawing.Point(649, 56);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(198, 30);
            this.btnCalcular.TabIndex = 9;
            this.btnCalcular.Text = "Calcular aguinaldo";
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            this.btnCalcular.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnCalcular.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCalcular.FlatAppearance.BorderSize = 0;
            this.btnCalcular.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalcular.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCalcular.ForeColor = System.Drawing.Color.White;
            this.btnCalcular.UseVisualStyleBackColor = false;
            //
            // grpDestino
            //
            this.grpDestino.Controls.Add(this.lblPeriodoDestino);
            this.grpDestino.Controls.Add(this.cmbPeriodoDestino);
            this.grpDestino.Controls.Add(this.btnNuevoPeriodo);
            this.grpDestino.Controls.Add(this.btnEnviarNomina);
            this.grpDestino.Controls.Add(this.lblAyudaDestino);
            this.grpDestino.Controls.Add(this.btnExportarExcel);
            this.grpDestino.Controls.Add(this.btnCerrar);
            this.grpDestino.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpDestino.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpDestino.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.grpDestino.Location = new System.Drawing.Point(0, 154);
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
            // btnEnviarNomina
            //
            this.btnEnviarNomina.Enabled = false;
            this.btnEnviarNomina.Location = new System.Drawing.Point(800, 21);
            this.btnEnviarNomina.Name = "btnEnviarNomina";
            this.btnEnviarNomina.Size = new System.Drawing.Size(250, 30);
            this.btnEnviarNomina.TabIndex = 3;
            this.btnEnviarNomina.Text = "Enviar seleccionados al periodo";
            this.btnEnviarNomina.Click += new System.EventHandler(this.btnEnviarNomina_Click);
            this.btnEnviarNomina.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.btnEnviarNomina.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEnviarNomina.FlatAppearance.BorderSize = 0;
            this.btnEnviarNomina.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnviarNomina.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEnviarNomina.ForeColor = System.Drawing.Color.White;
            this.btnEnviarNomina.UseVisualStyleBackColor = false;
            //
            // lblAyudaDestino
            //
            this.lblAyudaDestino.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAyudaDestino.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAyudaDestino.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblAyudaDestino.Location = new System.Drawing.Point(14, 57);
            this.lblAyudaDestino.Name = "lblAyudaDestino";
            this.lblAyudaDestino.Size = new System.Drawing.Size(1010, 32);
            this.lblAyudaDestino.TabIndex = 4;
            this.lblAyudaDestino.Text = "Elija el periodo donde se pagará el aguinaldo o cree un periodo extraordinario.";
            //
            // btnExportarExcel
            //
            this.btnExportarExcel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExportarExcel.Enabled = false;
            this.btnExportarExcel.Location = new System.Drawing.Point(1038, 58);
            this.btnExportarExcel.Name = "btnExportarExcel";
            this.btnExportarExcel.Size = new System.Drawing.Size(124, 30);
            this.btnExportarExcel.TabIndex = 5;
            this.btnExportarExcel.Text = "Exportar a Excel";
            this.btnExportarExcel.Click += new System.EventHandler(this.btnExportarExcel_Click);
            this.btnExportarExcel.BackColor = System.Drawing.Color.White;
            this.btnExportarExcel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportarExcel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnExportarExcel.FlatAppearance.BorderSize = 1;
            this.btnExportarExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportarExcel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnExportarExcel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnExportarExcel.UseVisualStyleBackColor = false;
            //
            // btnCerrar
            //
            this.btnCerrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCerrar.Location = new System.Drawing.Point(1172, 58);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(94, 30);
            this.btnCerrar.TabIndex = 6;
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
            // dgvResultados
            //
            this.dgvResultados.AllowUserToAddRows = false;
            this.dgvResultados.AllowUserToDeleteRows = false;
            this.dgvResultados.AutoGenerateColumns = false;
            this.dgvResultados.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvResultados.ColumnHeadersDefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvResultados.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colSeleccionado, this.colNumeroEmpleado, this.colNombreCompleto, this.colFechaIngreso,
                this.colDiasTrabajados, this.colDiasFaltas, this.colDiasLey, this.colDiasProporcionales,
                this.colSalarioDiario, this.colAguinaldoBruto, this.colAguinaldoExento, this.colAguinaldoGravado,
                this.colIsrEstimado, this.colNetoEstimado, this.colEstado });
            this.dgvResultados.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvResultados.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvResultados.Location = new System.Drawing.Point(0, 250);
            this.dgvResultados.MultiSelect = false;
            this.dgvResultados.Name = "dgvResultados";
            this.dgvResultados.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvResultados.Size = new System.Drawing.Size(1280, 410);
            this.dgvResultados.TabIndex = 3;
            this.dgvResultados.AllowUserToResizeRows = false;
            this.dgvResultados.BackgroundColor = System.Drawing.Color.White;
            this.dgvResultados.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvResultados.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvResultados.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvResultados.ColumnHeadersHeight = 38;
            this.dgvResultados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvResultados.EnableHeadersVisualStyles = false;
            this.dgvResultados.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvResultados.RowHeadersVisible = false;
            this.dgvResultados.RowTemplate.Height = 28;
            this.dgvResultados.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvResultados.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvResultados.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvResultados.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvResultados.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvResultados.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvResultados.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dgvResultados.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvResultados.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.dgvResultados.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvResultados.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            //
            // Columnas de resultados
            //
            this.colSeleccionado.Name = "Seleccionado";
            this.colSeleccionado.HeaderText = "Enviar";
            this.colSeleccionado.DataPropertyName = "Seleccionado";
            this.colSeleccionado.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colSeleccionado.Width = 50;
            this.colNumeroEmpleado.Name = "NumeroEmpleado";
            this.colNumeroEmpleado.HeaderText = "No.";
            this.colNumeroEmpleado.DataPropertyName = "NumeroEmpleado";
            this.colNumeroEmpleado.ReadOnly = true;
            this.colNumeroEmpleado.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colNumeroEmpleado.Width = 62;
            this.colNumeroEmpleado.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colNumeroEmpleado.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colNombreCompleto.Name = "NombreCompleto";
            this.colNombreCompleto.HeaderText = "Empleado";
            this.colNombreCompleto.DataPropertyName = "NombreCompleto";
            this.colNombreCompleto.ReadOnly = true;
            this.colNombreCompleto.MinimumWidth = 170;
            this.colNombreCompleto.FillWeight = 100;
            this.colFechaIngreso.Name = "FechaIngreso";
            this.colFechaIngreso.HeaderText = "Ingreso";
            this.colFechaIngreso.DataPropertyName = "FechaIngreso";
            this.colFechaIngreso.ReadOnly = true;
            this.colFechaIngreso.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colFechaIngreso.Width = 82;
            this.colFechaIngreso.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colFechaIngreso.DefaultCellStyle.Format = "dd/MM/yyyy";
            this.colFechaIngreso.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colDiasTrabajados.Name = "DiasTrabajadosAnio";
            this.colDiasTrabajados.HeaderText = "Días del año";
            this.colDiasTrabajados.DataPropertyName = "DiasTrabajadosAnio";
            this.colDiasTrabajados.ReadOnly = true;
            this.colDiasTrabajados.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colDiasTrabajados.Width = 60;
            this.colDiasTrabajados.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDiasTrabajados.DefaultCellStyle.Format = "0.##";
            this.colDiasTrabajados.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDiasFaltas.Name = "DiasFaltas";
            this.colDiasFaltas.HeaderText = "Faltas";
            this.colDiasFaltas.DataPropertyName = "DiasFaltas";
            this.colDiasFaltas.ReadOnly = true;
            this.colDiasFaltas.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colDiasFaltas.Width = 50;
            this.colDiasFaltas.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDiasFaltas.DefaultCellStyle.Format = "0.##";
            this.colDiasFaltas.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDiasLey.Name = "DiasAguinaldoLey";
            this.colDiasLey.HeaderText = "Días por año";
            this.colDiasLey.DataPropertyName = "DiasAguinaldoLey";
            this.colDiasLey.ReadOnly = true;
            this.colDiasLey.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colDiasLey.Width = 58;
            this.colDiasLey.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDiasLey.DefaultCellStyle.Format = "0.##";
            this.colDiasLey.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDiasProporcionales.Name = "DiasProporcionales";
            this.colDiasProporcionales.HeaderText = "Días de aguinaldo";
            this.colDiasProporcionales.DataPropertyName = "DiasProporcionales";
            this.colDiasProporcionales.ReadOnly = true;
            this.colDiasProporcionales.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colDiasProporcionales.Width = 72;
            this.colDiasProporcionales.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDiasProporcionales.DefaultCellStyle.Format = "N2";
            this.colDiasProporcionales.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colSalarioDiario.Name = "SalarioDiario";
            this.colSalarioDiario.HeaderText = "Salario diario";
            this.colSalarioDiario.DataPropertyName = "SalarioDiario";
            this.colSalarioDiario.ReadOnly = true;
            this.colSalarioDiario.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colSalarioDiario.Width = 84;
            this.colSalarioDiario.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colSalarioDiario.DefaultCellStyle.Format = "C2";
            this.colSalarioDiario.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colAguinaldoBruto.Name = "AguinaldoBruto";
            this.colAguinaldoBruto.HeaderText = "Aguinaldo";
            this.colAguinaldoBruto.DataPropertyName = "AguinaldoBruto";
            this.colAguinaldoBruto.ReadOnly = true;
            this.colAguinaldoBruto.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colAguinaldoBruto.Width = 98;
            this.colAguinaldoBruto.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colAguinaldoBruto.DefaultCellStyle.Format = "C2";
            this.colAguinaldoBruto.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.colAguinaldoBruto.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colAguinaldoExento.Name = "AguinaldoExento";
            this.colAguinaldoExento.HeaderText = "Exento";
            this.colAguinaldoExento.DataPropertyName = "AguinaldoExento";
            this.colAguinaldoExento.ReadOnly = true;
            this.colAguinaldoExento.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colAguinaldoExento.Width = 90;
            this.colAguinaldoExento.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colAguinaldoExento.DefaultCellStyle.Format = "C2";
            this.colAguinaldoExento.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(0, 135, 90);
            this.colAguinaldoExento.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colAguinaldoGravado.Name = "AguinaldoGravado";
            this.colAguinaldoGravado.HeaderText = "Gravado";
            this.colAguinaldoGravado.DataPropertyName = "AguinaldoGravado";
            this.colAguinaldoGravado.ReadOnly = true;
            this.colAguinaldoGravado.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colAguinaldoGravado.Width = 90;
            this.colAguinaldoGravado.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colAguinaldoGravado.DefaultCellStyle.Format = "C2";
            this.colAguinaldoGravado.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(180, 60, 20);
            this.colAguinaldoGravado.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colIsrEstimado.Name = "IsrEstimado";
            this.colIsrEstimado.HeaderText = "ISR estimado";
            this.colIsrEstimado.DataPropertyName = "IsrEstimado";
            this.colIsrEstimado.ReadOnly = true;
            this.colIsrEstimado.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colIsrEstimado.Width = 88;
            this.colIsrEstimado.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colIsrEstimado.DefaultCellStyle.Format = "C2";
            this.colIsrEstimado.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(180, 60, 20);
            this.colIsrEstimado.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colNetoEstimado.Name = "NetoEstimado";
            this.colNetoEstimado.HeaderText = "Neto estimado";
            this.colNetoEstimado.DataPropertyName = "NetoEstimado";
            this.colNetoEstimado.ReadOnly = true;
            this.colNetoEstimado.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colNetoEstimado.Width = 98;
            this.colNetoEstimado.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colNetoEstimado.DefaultCellStyle.Format = "C2";
            this.colNetoEstimado.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.colNetoEstimado.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colEstado.Name = "Estado";
            this.colEstado.HeaderText = "Envío";
            this.colEstado.DataPropertyName = "Estado";
            this.colEstado.ReadOnly = true;
            this.colEstado.MinimumWidth = 150;
            this.colEstado.FillWeight = 90;
            this.colEstado.Visible = false;
            //
            // pnlTotales
            //
            this.pnlTotales.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(252)))));
            this.pnlTotales.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTotales.Controls.Add(this.lblTotalEmpleados);
            this.pnlTotales.Controls.Add(this.lblTotalBruto);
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
            // lblTotalEmpleados
            //
            this.lblTotalEmpleados.AutoSize = true;
            this.lblTotalEmpleados.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalEmpleados.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.lblTotalEmpleados.Location = new System.Drawing.Point(14, 8);
            this.lblTotalEmpleados.Name = "lblTotalEmpleados";
            this.lblTotalEmpleados.Size = new System.Drawing.Size(158, 17);
            this.lblTotalEmpleados.TabIndex = 0;
            this.lblTotalEmpleados.Text = "Seleccionados: 0 de 0";
            //
            // lblTotalBruto
            //
            this.lblTotalBruto.AutoSize = true;
            this.lblTotalBruto.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalBruto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.lblTotalBruto.Location = new System.Drawing.Point(220, 8);
            this.lblTotalBruto.Name = "lblTotalBruto";
            this.lblTotalBruto.Size = new System.Drawing.Size(117, 17);
            this.lblTotalBruto.TabIndex = 1;
            this.lblTotalBruto.Text = "Bruto: $0.00";
            //
            // lblTotalExento
            //
            this.lblTotalExento.AutoSize = true;
            this.lblTotalExento.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalExento.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.lblTotalExento.Location = new System.Drawing.Point(420, 8);
            this.lblTotalExento.Name = "lblTotalExento";
            this.lblTotalExento.Size = new System.Drawing.Size(158, 17);
            this.lblTotalExento.TabIndex = 2;
            this.lblTotalExento.Text = "Exento: $0.00";
            //
            // lblTotalGravado
            //
            this.lblTotalGravado.AutoSize = true;
            this.lblTotalGravado.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalGravado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(60)))), ((int)(((byte)(20)))));
            this.lblTotalGravado.Location = new System.Drawing.Point(620, 8);
            this.lblTotalGravado.Name = "lblTotalGravado";
            this.lblTotalGravado.Size = new System.Drawing.Size(167, 17);
            this.lblTotalGravado.TabIndex = 3;
            this.lblTotalGravado.Text = "Gravado: $0.00";
            //
            // lblTotalIsr
            //
            this.lblTotalIsr.AutoSize = true;
            this.lblTotalIsr.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalIsr.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(60)))), ((int)(((byte)(20)))));
            this.lblTotalIsr.Location = new System.Drawing.Point(820, 8);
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
            this.lblTotalNeto.Location = new System.Drawing.Point(1040, 8);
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
            this.lblNotaEstimacion.Text = "ISR y neto estimados para el pago del aguinaldo solo, en un periodo extraordinario (art. 174 del Reglamento de la LISR). " +
    "En un periodo ordinario el ISR se calcula junto con el sueldo.";
            //
            // FrmCalculoAguinaldo
            //
            this.CancelButton = this.btnCerrar;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1280, 726);
            this.Controls.Add(this.dgvResultados);
            this.Controls.Add(this.pnlTotales);
            this.Controls.Add(this.grpDestino);
            this.Controls.Add(this.grpParametros);
            this.Controls.Add(this.pnlEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(1040, 560);
            this.Name = "FrmCalculoAguinaldo";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "NomiMex - Cálculo de Aguinaldo (Clave SAT 002)";
            this.Load += new System.EventHandler(this.FrmCalculoAguinaldo_Load);
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.grpParametros.ResumeLayout(false);
            this.grpParametros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudEjercicio)).EndInit();
            this.grpDestino.ResumeLayout(false);
            this.grpDestino.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResultados)).EndInit();
            this.pnlTotales.ResumeLayout(false);
            this.pnlTotales.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
