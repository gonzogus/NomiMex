namespace NomiMex.Presentacion.Formularios
{
    partial class FrmPtu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle estiloImporte = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloFecha = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloNumero = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloEditable = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlContenido = new System.Windows.Forms.Panel();
            this.pnlLineaEncabezado = new System.Windows.Forms.Panel();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.lblAyuda = new System.Windows.Forms.Label();
            this.pnlFiltros = new System.Windows.Forms.FlowLayoutPanel();
            this.lblEjercicio = new System.Windows.Forms.Label();
            this.nudEjercicio = new System.Windows.Forms.NumericUpDown();
            this.btnConsultar = new System.Windows.Forms.Button();
            this.lblMonto = new System.Windows.Forms.Label();
            this.nudMonto = new System.Windows.Forms.NumericUpDown();
            this.lblPeriodo = new System.Windows.Forms.Label();
            this.cmbPeriodo = new System.Windows.Forms.ComboBox();
            this.pnlAcciones = new System.Windows.Forms.FlowLayoutPanel();
            this.btnPrepararBase = new System.Windows.Forms.Button();
            this.btnGuardarBase = new System.Windows.Forms.Button();
            this.btnRepartir = new System.Windows.Forms.Button();
            this.btnEnviar = new System.Windows.Forms.Button();
            this.btnRetirar = new System.Windows.Forms.Button();
            this.btnExportar = new System.Windows.Forms.Button();
            this.dgvPtu = new System.Windows.Forms.DataGridView();
            this.colSeleccionado = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colNumero = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIngreso = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBaja = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSalarioDiario = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiasRelacion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFaltas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDias = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colElegible = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colJustificacion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSalarioBase = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTope = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPorDias = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPorSalario = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colExento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGravado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIsr = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNeto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTotales = new System.Windows.Forms.Label();
            this.pnlFiltros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudEjercicio)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMonto)).BeginInit();
            this.pnlAcciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPtu)).BeginInit();
            this.pnlEncabezado.SuspendLayout();
            this.pnlContenido.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblAyuda
            // 
            this.lblAyuda.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAyuda.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblAyuda.Location = new System.Drawing.Point(12, 42);
            this.lblAyuda.Name = "lblAyuda";
            this.lblAyuda.Size = new System.Drawing.Size(1176, 38);
            this.lblAyuda.TabIndex = 0;
            this.lblAyuda.Text = "1) Calcule la base del ejercicio; 2) ajuste días y quién participa (con justificación) y valídela; 3) capture el monto (10% de la renta " +
    "gravable) y reparta: mitad por días y mitad por salarios, con el tope de la LFT; 4) envíe a un periodo de nómina. Las reglas salen de las fórmulas PTU_*.";
            // 
            // pnlFiltros
            // 
            this.pnlFiltros.AutoSize = true;
            this.pnlFiltros.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlFiltros.Controls.Add(this.lblEjercicio);
            this.pnlFiltros.Controls.Add(this.nudEjercicio);
            this.pnlFiltros.Controls.Add(this.btnConsultar);
            this.pnlFiltros.Controls.Add(this.lblMonto);
            this.pnlFiltros.Controls.Add(this.nudMonto);
            this.pnlFiltros.Controls.Add(this.lblPeriodo);
            this.pnlFiltros.Controls.Add(this.cmbPeriodo);
            this.pnlFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltros.Location = new System.Drawing.Point(12, 80);
            this.pnlFiltros.Name = "pnlFiltros";
            this.pnlFiltros.Size = new System.Drawing.Size(1176, 36);
            this.pnlFiltros.TabIndex = 1;
            // 
            // lblEjercicio
            // 
            this.lblEjercicio.AutoSize = true;
            this.lblEjercicio.Margin = new System.Windows.Forms.Padding(3, 9, 3, 0);
            this.lblEjercicio.Name = "lblEjercicio";
            this.lblEjercicio.Size = new System.Drawing.Size(114, 15);
            this.lblEjercicio.TabIndex = 0;
            this.lblEjercicio.Text = "Ejercicio de utilidad:";
            // 
            // nudEjercicio
            // 
            this.nudEjercicio.Margin = new System.Windows.Forms.Padding(3, 5, 6, 3);
            this.nudEjercicio.Maximum = new decimal(new int[] { 2099, 0, 0, 0 });
            this.nudEjercicio.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
            this.nudEjercicio.Name = "nudEjercicio";
            this.nudEjercicio.Size = new System.Drawing.Size(70, 23);
            this.nudEjercicio.TabIndex = 1;
            this.nudEjercicio.Value = new decimal(new int[] { 2026, 0, 0, 0 });
            // 
            // btnConsultar
            // 
            this.btnConsultar.Name = "btnConsultar";
            this.btnConsultar.Size = new System.Drawing.Size(90, 30);
            this.btnConsultar.TabIndex = 2;
            this.btnConsultar.Text = "Consultar";
            this.btnConsultar.Click += new System.EventHandler(this.btnConsultar_Click);
            this.btnConsultar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnConsultar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConsultar.FlatAppearance.BorderSize = 0;
            this.btnConsultar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConsultar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnConsultar.ForeColor = System.Drawing.Color.White;
            this.btnConsultar.UseVisualStyleBackColor = false;
            // 
            // lblMonto
            // 
            this.lblMonto.AutoSize = true;
            this.lblMonto.Margin = new System.Windows.Forms.Padding(18, 9, 3, 0);
            this.lblMonto.Name = "lblMonto";
            this.lblMonto.Size = new System.Drawing.Size(103, 15);
            this.lblMonto.TabIndex = 3;
            this.lblMonto.Text = "Monto a repartir $:";
            // 
            // nudMonto
            // 
            this.nudMonto.DecimalPlaces = 2;
            this.nudMonto.Margin = new System.Windows.Forms.Padding(3, 5, 6, 3);
            this.nudMonto.Maximum = new decimal(new int[] { 1410065407, 2, 0, 0 });
            this.nudMonto.Name = "nudMonto";
            this.nudMonto.Size = new System.Drawing.Size(130, 23);
            this.nudMonto.TabIndex = 4;
            this.nudMonto.ThousandsSeparator = true;
            // 
            // lblPeriodo
            // 
            this.lblPeriodo.AutoSize = true;
            this.lblPeriodo.Margin = new System.Windows.Forms.Padding(18, 9, 3, 0);
            this.lblPeriodo.Name = "lblPeriodo";
            this.lblPeriodo.Size = new System.Drawing.Size(94, 15);
            this.lblPeriodo.TabIndex = 5;
            this.lblPeriodo.Text = "Periodo destino:";
            // 
            // cmbPeriodo
            // 
            this.cmbPeriodo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPeriodo.FormattingEnabled = true;
            this.cmbPeriodo.Margin = new System.Windows.Forms.Padding(3, 5, 3, 3);
            this.cmbPeriodo.Name = "cmbPeriodo";
            this.cmbPeriodo.Size = new System.Drawing.Size(420, 23);
            this.cmbPeriodo.TabIndex = 6;
            // 
            // pnlAcciones
            // 
            this.pnlAcciones.AutoSize = true;
            this.pnlAcciones.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlAcciones.Controls.Add(this.btnPrepararBase);
            this.pnlAcciones.Controls.Add(this.btnGuardarBase);
            this.pnlAcciones.Controls.Add(this.btnRepartir);
            this.pnlAcciones.Controls.Add(this.btnEnviar);
            this.pnlAcciones.Controls.Add(this.btnRetirar);
            this.pnlAcciones.Controls.Add(this.btnExportar);
            this.pnlAcciones.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAcciones.Location = new System.Drawing.Point(12, 116);
            this.pnlAcciones.Name = "pnlAcciones";
            this.pnlAcciones.Size = new System.Drawing.Size(1176, 36);
            this.pnlAcciones.TabIndex = 2;
            // 
            // btnPrepararBase
            // 
            this.btnPrepararBase.Name = "btnPrepararBase";
            this.btnPrepararBase.Size = new System.Drawing.Size(150, 30);
            this.btnPrepararBase.TabIndex = 0;
            this.btnPrepararBase.Text = "1. Calcular base";
            this.btnPrepararBase.Click += new System.EventHandler(this.btnPrepararBase_Click);
            this.btnPrepararBase.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnPrepararBase.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrepararBase.FlatAppearance.BorderSize = 0;
            this.btnPrepararBase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrepararBase.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnPrepararBase.ForeColor = System.Drawing.Color.White;
            this.btnPrepararBase.UseVisualStyleBackColor = false;
            // 
            // btnGuardarBase
            // 
            this.btnGuardarBase.Name = "btnGuardarBase";
            this.btnGuardarBase.Size = new System.Drawing.Size(150, 30);
            this.btnGuardarBase.TabIndex = 1;
            this.btnGuardarBase.Text = "2. Validar base";
            this.btnGuardarBase.Click += new System.EventHandler(this.btnGuardarBase_Click);
            this.btnGuardarBase.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnGuardarBase.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardarBase.FlatAppearance.BorderSize = 0;
            this.btnGuardarBase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardarBase.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnGuardarBase.ForeColor = System.Drawing.Color.White;
            this.btnGuardarBase.UseVisualStyleBackColor = false;
            // 
            // btnRepartir
            // 
            this.btnRepartir.Name = "btnRepartir";
            this.btnRepartir.Size = new System.Drawing.Size(150, 30);
            this.btnRepartir.TabIndex = 2;
            this.btnRepartir.Text = "3. Repartir";
            this.btnRepartir.Click += new System.EventHandler(this.btnRepartir_Click);
            this.btnRepartir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnRepartir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRepartir.FlatAppearance.BorderSize = 0;
            this.btnRepartir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRepartir.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnRepartir.ForeColor = System.Drawing.Color.White;
            this.btnRepartir.UseVisualStyleBackColor = false;
            // 
            // btnEnviar
            // 
            this.btnEnviar.Name = "btnEnviar";
            this.btnEnviar.Size = new System.Drawing.Size(170, 30);
            this.btnEnviar.TabIndex = 3;
            this.btnEnviar.Text = "4. Enviar a nómina";
            this.btnEnviar.Click += new System.EventHandler(this.btnEnviar_Click);
            this.btnEnviar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.btnEnviar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEnviar.FlatAppearance.BorderSize = 0;
            this.btnEnviar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnviar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEnviar.ForeColor = System.Drawing.Color.White;
            this.btnEnviar.UseVisualStyleBackColor = false;
            // 
            // btnRetirar
            // 
            this.btnRetirar.Name = "btnRetirar";
            this.btnRetirar.Size = new System.Drawing.Size(150, 30);
            this.btnRetirar.TabIndex = 4;
            this.btnRetirar.Text = "Retirar del periodo";
            this.btnRetirar.Click += new System.EventHandler(this.btnRetirar_Click);
            this.btnRetirar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnRetirar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRetirar.FlatAppearance.BorderSize = 0;
            this.btnRetirar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRetirar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnRetirar.ForeColor = System.Drawing.Color.White;
            this.btnRetirar.UseVisualStyleBackColor = false;
            // 
            // btnExportar
            // 
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.Size = new System.Drawing.Size(130, 30);
            this.btnExportar.TabIndex = 5;
            this.btnExportar.Text = "Exportar a Excel";
            this.btnExportar.Click += new System.EventHandler(this.btnExportar_Click);
            this.btnExportar.BackColor = System.Drawing.Color.White;
            this.btnExportar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnExportar.FlatAppearance.BorderSize = 1;
            this.btnExportar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnExportar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnExportar.UseVisualStyleBackColor = false;
            // 
            // dgvPtu
            // 
            this.dgvPtu.AllowUserToAddRows = false;
            this.dgvPtu.AllowUserToDeleteRows = false;
            this.dgvPtu.AutoGenerateColumns = false;
            this.dgvPtu.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSeleccionado, this.colNumero, this.colNombre, this.colIngreso, this.colBaja, this.colSalarioDiario, this.colDiasRelacion,
            this.colFaltas, this.colDias, this.colElegible, this.colJustificacion, this.colSalarioBase, this.colTope, this.colPorDias,
            this.colPorSalario, this.colTotal, this.colExento, this.colGravado, this.colIsr, this.colNeto, this.colEstado});
            this.dgvPtu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPtu.Location = new System.Drawing.Point(12, 152);
            this.dgvPtu.Name = "dgvPtu";
            this.dgvPtu.Size = new System.Drawing.Size(1176, 446);
            this.dgvPtu.TabIndex = 3;
            this.dgvPtu.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvPtu_CellFormatting);
            this.dgvPtu.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPtu_CellValueChanged);
            this.dgvPtu.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvPtu_CurrentCellDirtyStateChanged);
            this.dgvPtu.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgvPtu_DataError);
            this.dgvPtu.AllowUserToResizeRows = false;
            this.dgvPtu.BackgroundColor = System.Drawing.Color.White;
            this.dgvPtu.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvPtu.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvPtu.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvPtu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPtu.EnableHeadersVisualStyles = false;
            this.dgvPtu.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvPtu.RowHeadersVisible = false;
            this.dgvPtu.RowTemplate.Height = 28;
            this.dgvPtu.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvPtu.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvPtu.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvPtu.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvPtu.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvPtu.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvPtu.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dgvPtu.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvPtu.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.dgvPtu.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvPtu.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            // 
            // estilos de columnas
            // 
            estiloImporte.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloImporte.Format = "N2";
            estiloFecha.Format = "dd/MM/yyyy";
            estiloNumero.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloNumero.Format = "N0";
            estiloEditable.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloEditable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(249)))), ((int)(((byte)(195)))));
            estiloEditable.Format = "N0";
            // 
            // colSeleccionado
            // 
            this.colSeleccionado.DataPropertyName = "Seleccionado";
            this.colSeleccionado.HeaderText = "Sel.";
            this.colSeleccionado.Name = "colSeleccionado";
            this.colSeleccionado.Width = 40;
            // 
            // colNumero
            // 
            this.colNumero.DataPropertyName = "NumeroEmpleado";
            this.colNumero.HeaderText = "No.";
            this.colNumero.Name = "colNumero";
            this.colNumero.ReadOnly = true;
            this.colNumero.Width = 60;
            // 
            // colNombre
            // 
            this.colNombre.DataPropertyName = "NombreCompleto";
            this.colNombre.HeaderText = "Trabajador";
            this.colNombre.Name = "colNombre";
            this.colNombre.ReadOnly = true;
            this.colNombre.Width = 200;
            // 
            // colIngreso
            // 
            this.colIngreso.DataPropertyName = "FechaIngreso";
            estiloFecha.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colIngreso.DefaultCellStyle = estiloFecha;
            this.colIngreso.HeaderText = "Ingreso";
            this.colIngreso.Name = "colIngreso";
            this.colIngreso.ReadOnly = true;
            this.colIngreso.Width = 80;
            // 
            // colBaja
            // 
            this.colBaja.DataPropertyName = "FechaBaja";
            this.colBaja.DefaultCellStyle = estiloFecha;
            this.colBaja.HeaderText = "Baja";
            this.colBaja.Name = "colBaja";
            this.colBaja.ReadOnly = true;
            this.colBaja.Width = 80;
            // 
            // colSalarioDiario
            // 
            this.colSalarioDiario.DataPropertyName = "SalarioDiario";
            this.colSalarioDiario.DefaultCellStyle = estiloImporte;
            this.colSalarioDiario.HeaderText = "Salario diario";
            this.colSalarioDiario.Name = "colSalarioDiario";
            this.colSalarioDiario.ReadOnly = true;
            this.colSalarioDiario.Width = 80;
            // 
            // colDiasRelacion
            // 
            this.colDiasRelacion.DataPropertyName = "DiasRelacion";
            this.colDiasRelacion.DefaultCellStyle = estiloNumero;
            this.colDiasRelacion.HeaderText = "Días de relación";
            this.colDiasRelacion.Name = "colDiasRelacion";
            this.colDiasRelacion.ReadOnly = true;
            this.colDiasRelacion.Width = 70;
            // 
            // colFaltas
            // 
            this.colFaltas.DataPropertyName = "Faltas";
            this.colFaltas.DefaultCellStyle = estiloImporte;
            this.colFaltas.HeaderText = "Faltas";
            this.colFaltas.Name = "colFaltas";
            this.colFaltas.ReadOnly = true;
            this.colFaltas.Width = 55;
            // 
            // colDias
            // 
            this.colDias.DataPropertyName = "DiasComputables";
            this.colDias.DefaultCellStyle = estiloEditable;
            this.colDias.HeaderText = "Días computables";
            this.colDias.Name = "colDias";
            this.colDias.ToolTipText = "Días trabajados que cuentan para el reparto; puede ajustarlos con justificación.";
            this.colDias.Width = 80;
            // 
            // colElegible
            // 
            this.colElegible.DataPropertyName = "Elegible";
            this.colElegible.HeaderText = "Participa";
            this.colElegible.Name = "colElegible";
            this.colElegible.ToolTipText = "Directores, administradores y gerentes generales no participan (LFT Art. 127-I).";
            this.colElegible.Width = 60;
            // 
            // colJustificacion
            // 
            this.colJustificacion.DataPropertyName = "Justificacion";
            this.colJustificacion.HeaderText = "Justificación";
            this.colJustificacion.MaxInputLength = 500;
            this.colJustificacion.Name = "colJustificacion";
            this.colJustificacion.Width = 220;
            // 
            // colSalarioBase
            // 
            this.colSalarioBase.DataPropertyName = "SalarioBaseReparto";
            this.colSalarioBase.DefaultCellStyle = estiloImporte;
            this.colSalarioBase.HeaderText = "Salario base";
            this.colSalarioBase.Name = "colSalarioBase";
            this.colSalarioBase.ReadOnly = true;
            this.colSalarioBase.Width = 95;
            // 
            // colTope
            // 
            this.colTope.DataPropertyName = "TopeIndividual";
            this.colTope.DefaultCellStyle = estiloImporte;
            this.colTope.HeaderText = "Tope";
            this.colTope.Name = "colTope";
            this.colTope.ReadOnly = true;
            this.colTope.Width = 85;
            // 
            // colPorDias
            // 
            this.colPorDias.DataPropertyName = "MontoPorDias";
            this.colPorDias.DefaultCellStyle = estiloImporte;
            this.colPorDias.HeaderText = "Por días";
            this.colPorDias.Name = "colPorDias";
            this.colPorDias.ReadOnly = true;
            this.colPorDias.Width = 85;
            // 
            // colPorSalario
            // 
            this.colPorSalario.DataPropertyName = "MontoPorSalario";
            this.colPorSalario.DefaultCellStyle = estiloImporte;
            this.colPorSalario.HeaderText = "Por salario";
            this.colPorSalario.Name = "colPorSalario";
            this.colPorSalario.ReadOnly = true;
            this.colPorSalario.Width = 85;
            // 
            // colTotal
            // 
            this.colTotal.DataPropertyName = "MontoTotal";
            this.colTotal.DefaultCellStyle = estiloImporte;
            this.colTotal.HeaderText = "PTU";
            this.colTotal.Name = "colTotal";
            this.colTotal.ReadOnly = true;
            this.colTotal.Width = 90;
            // 
            // colExento
            // 
            this.colExento.DataPropertyName = "MontoExento";
            this.colExento.DefaultCellStyle = estiloImporte;
            this.colExento.HeaderText = "Exento";
            this.colExento.Name = "colExento";
            this.colExento.ReadOnly = true;
            this.colExento.Width = 85;
            // 
            // colGravado
            // 
            this.colGravado.DataPropertyName = "MontoGravado";
            this.colGravado.DefaultCellStyle = estiloImporte;
            this.colGravado.HeaderText = "Gravado";
            this.colGravado.Name = "colGravado";
            this.colGravado.ReadOnly = true;
            this.colGravado.Width = 85;
            // 
            // colIsr
            // 
            this.colIsr.DataPropertyName = "IsrEstimado";
            this.colIsr.DefaultCellStyle = estiloImporte;
            this.colIsr.HeaderText = "ISR estimado";
            this.colIsr.Name = "colIsr";
            this.colIsr.ReadOnly = true;
            this.colIsr.Width = 85;
            // 
            // colNeto
            // 
            this.colNeto.DataPropertyName = "NetoEstimado";
            this.colNeto.DefaultCellStyle = estiloImporte;
            this.colNeto.HeaderText = "Neto estimado";
            this.colNeto.Name = "colNeto";
            this.colNeto.ReadOnly = true;
            this.colNeto.Width = 90;
            // 
            // colEstado
            // 
            this.colEstado.DataPropertyName = "Estado";
            this.colEstado.HeaderText = "Estado";
            this.colEstado.Name = "colEstado";
            this.colEstado.ReadOnly = true;
            this.colEstado.Width = 200;
            // 
            // lblTotales
            // 
            this.lblTotales.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblTotales.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblTotales.Location = new System.Drawing.Point(12, 598);
            this.lblTotales.Name = "lblTotales";
            this.lblTotales.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.lblTotales.Size = new System.Drawing.Size(1176, 30);
            this.lblTotales.TabIndex = 4;
            // 
            // pnlEncabezado
            // 
            this.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.pnlEncabezado.Controls.Add(this.pnlLineaEncabezado);
            this.pnlEncabezado.Controls.Add(this.lblSubtitulo);
            this.pnlEncabezado.Controls.Add(this.lblTitulo);
            this.pnlEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEncabezado.Location = new System.Drawing.Point(0, 0);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.Size = new System.Drawing.Size(1200, 64);
            this.pnlEncabezado.TabIndex = 0;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(20, 8);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Reparto de PTU";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(21, 38);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Reparto de utilidades (Arts. 117 a 131 LFT): base, reparto y envío a nómina.";
            // 
            // pnlLineaEncabezado
            // 
            this.pnlLineaEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.pnlLineaEncabezado.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlLineaEncabezado.Location = new System.Drawing.Point(0, 61);
            this.pnlLineaEncabezado.Name = "pnlLineaEncabezado";
            this.pnlLineaEncabezado.Size = new System.Drawing.Size(1200, 3);
            this.pnlLineaEncabezado.TabIndex = 2;
            // 
            // pnlContenido
            // 
            this.pnlContenido.Controls.Add(this.dgvPtu);
            this.pnlContenido.Controls.Add(this.lblTotales);
            this.pnlContenido.Controls.Add(this.pnlAcciones);
            this.pnlContenido.Controls.Add(this.pnlFiltros);
            this.pnlContenido.Controls.Add(this.lblAyuda);
            this.pnlContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContenido.Location = new System.Drawing.Point(0, 64);
            this.pnlContenido.Name = "pnlContenido";
            this.pnlContenido.Padding = new System.Windows.Forms.Padding(12);
            this.pnlContenido.Size = new System.Drawing.Size(1200, 610);
            this.pnlContenido.TabIndex = 1;
            // 
            // FrmPtu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1200, 674);
            this.Controls.Add(this.pnlContenido);
            this.Controls.Add(this.pnlEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FrmPtu";
            this.Text = "Reparto de PTU";
            this.Load += new System.EventHandler(this.FrmPtu_Load);
            this.pnlFiltros.ResumeLayout(false);
            this.pnlFiltros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudEjercicio)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMonto)).EndInit();
            this.pnlAcciones.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPtu)).EndInit();
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.pnlContenido.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblAyuda;
        private System.Windows.Forms.FlowLayoutPanel pnlFiltros;
        private System.Windows.Forms.Label lblEjercicio;
        private System.Windows.Forms.NumericUpDown nudEjercicio;
        private System.Windows.Forms.Button btnConsultar;
        private System.Windows.Forms.Label lblMonto;
        private System.Windows.Forms.NumericUpDown nudMonto;
        private System.Windows.Forms.Label lblPeriodo;
        private System.Windows.Forms.ComboBox cmbPeriodo;
        private System.Windows.Forms.FlowLayoutPanel pnlAcciones;
        private System.Windows.Forms.Button btnPrepararBase;
        private System.Windows.Forms.Button btnGuardarBase;
        private System.Windows.Forms.Button btnRepartir;
        private System.Windows.Forms.Button btnEnviar;
        private System.Windows.Forms.Button btnRetirar;
        private System.Windows.Forms.Button btnExportar;
        private System.Windows.Forms.DataGridView dgvPtu;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colSeleccionado;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNumero;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIngreso;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBaja;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSalarioDiario;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiasRelacion;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFaltas;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDias;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colElegible;
        private System.Windows.Forms.DataGridViewTextBoxColumn colJustificacion;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSalarioBase;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTope;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPorDias;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPorSalario;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colExento;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGravado;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIsr;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNeto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstado;
        private System.Windows.Forms.Label lblTotales;
        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Panel pnlLineaEncabezado;
        private System.Windows.Forms.Panel pnlContenido;
    }
}
