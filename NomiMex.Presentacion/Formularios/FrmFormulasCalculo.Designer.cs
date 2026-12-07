namespace NomiMex.Presentacion.Formularios
{
    partial class FrmFormulasCalculo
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
            System.Windows.Forms.DataGridViewCellStyle estiloExpresion = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloValor = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlContenido = new System.Windows.Forms.Panel();
            this.pnlLineaEncabezado = new System.Windows.Forms.Panel();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.tabPrincipal = new System.Windows.Forms.TabControl();
            this.tabFormulas = new System.Windows.Forms.TabPage();
            this.dgvFormulas = new System.Windows.Forms.DataGridView();
            this.colTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colExpresion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActiva = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colDescripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpEditor = new System.Windows.Forms.GroupBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblTipo = new System.Windows.Forms.Label();
            this.cmbTipo = new System.Windows.Forms.ComboBox();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.lblExpresion = new System.Windows.Forms.Label();
            this.txtExpresion = new System.Windows.Forms.TextBox();
            this.lblValidacion = new System.Windows.Forms.Label();
            this.lblVariables = new System.Windows.Forms.Label();
            this.txtVariables = new System.Windows.Forms.TextBox();
            this.chkActiva = new System.Windows.Forms.CheckBox();
            this.lblAyuda = new System.Windows.Forms.Label();
            this.lblCreado = new System.Windows.Forms.Label();
            this.btnDescartarFormula = new System.Windows.Forms.Button();
            this.btnGuardarFormula = new System.Windows.Forms.Button();
            this.pnlFiltroFormulas = new System.Windows.Forms.FlowLayoutPanel();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.lblTipoFiltro = new System.Windows.Forms.Label();
            this.cmbTipoFiltro = new System.Windows.Forms.ComboBox();
            this.chkSoloActivas = new System.Windows.Forms.CheckBox();
            this.btnNuevaFormula = new System.Windows.Forms.Button();
            this.tabParametros = new System.Windows.Forms.TabPage();
            this.dgvParametros = new System.Windows.Forms.DataGridView();
            this.colParNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colParValor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colParAlcance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colParActivo = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.grpParametro = new System.Windows.Forms.GroupBox();
            this.lblParNombre = new System.Windows.Forms.Label();
            this.txtParNombre = new System.Windows.Forms.TextBox();
            this.lblParValor = new System.Windows.Forms.Label();
            this.nudParValor = new System.Windows.Forms.NumericUpDown();
            this.lblParAlcance = new System.Windows.Forms.Label();
            this.cmbParAlcance = new System.Windows.Forms.ComboBox();
            this.chkParActivo = new System.Windows.Forms.CheckBox();
            this.lblParNota = new System.Windows.Forms.Label();
            this.btnDescartarParametro = new System.Windows.Forms.Button();
            this.btnGuardarParametro = new System.Windows.Forms.Button();
            this.pnlFiltroParametros = new System.Windows.Forms.FlowLayoutPanel();
            this.lblBuscarParametro = new System.Windows.Forms.Label();
            this.txtBuscarParametro = new System.Windows.Forms.TextBox();
            this.btnNuevoParametro = new System.Windows.Forms.Button();
            this.pnlPie = new System.Windows.Forms.Panel();
            this.lblResumen = new System.Windows.Forms.Label();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.tabPrincipal.SuspendLayout();
            this.tabFormulas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFormulas)).BeginInit();
            this.grpEditor.SuspendLayout();
            this.pnlFiltroFormulas.SuspendLayout();
            this.tabParametros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvParametros)).BeginInit();
            this.grpParametro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudParValor)).BeginInit();
            this.pnlFiltroParametros.SuspendLayout();
            this.pnlPie.SuspendLayout();
            this.pnlEncabezado.SuspendLayout();
            this.pnlContenido.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabPrincipal
            // 
            this.tabPrincipal.Controls.Add(this.tabFormulas);
            this.tabPrincipal.Controls.Add(this.tabParametros);
            this.tabPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPrincipal.Location = new System.Drawing.Point(12, 44);
            this.tabPrincipal.Name = "tabPrincipal";
            this.tabPrincipal.SelectedIndex = 0;
            this.tabPrincipal.Size = new System.Drawing.Size(1136, 574);
            this.tabPrincipal.TabIndex = 0;
            // 
            // tabFormulas
            // 
            this.tabFormulas.Controls.Add(this.dgvFormulas);
            this.tabFormulas.Controls.Add(this.grpEditor);
            this.tabFormulas.Controls.Add(this.pnlFiltroFormulas);
            this.tabFormulas.Location = new System.Drawing.Point(4, 24);
            this.tabFormulas.Name = "tabFormulas";
            this.tabFormulas.Padding = new System.Windows.Forms.Padding(6);
            this.tabFormulas.Size = new System.Drawing.Size(1128, 546);
            this.tabFormulas.TabIndex = 0;
            this.tabFormulas.Text = "Fórmulas (CatFormulaCalculo)";
            this.tabFormulas.UseVisualStyleBackColor = true;
            // 
            // dgvFormulas
            // 
            this.dgvFormulas.AutoGenerateColumns = false;
            this.dgvFormulas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFormulas.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTipo, this.colNombre, this.colExpresion, this.colActiva, this.colDescripcion});
            this.dgvFormulas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvFormulas.Location = new System.Drawing.Point(6, 42);
            this.dgvFormulas.MultiSelect = false;
            this.dgvFormulas.Name = "dgvFormulas";
            this.dgvFormulas.ReadOnly = true;
            this.dgvFormulas.Size = new System.Drawing.Size(646, 498);
            this.dgvFormulas.TabIndex = 1;
            this.dgvFormulas.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvFormulas_CellFormatting);
            this.dgvFormulas.SelectionChanged += new System.EventHandler(this.dgvFormulas_SelectionChanged);
            this.dgvFormulas.AllowUserToResizeRows = false;
            this.dgvFormulas.BackgroundColor = System.Drawing.Color.White;
            this.dgvFormulas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvFormulas.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvFormulas.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvFormulas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFormulas.EnableHeadersVisualStyles = false;
            this.dgvFormulas.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvFormulas.RowHeadersVisible = false;
            this.dgvFormulas.RowTemplate.Height = 28;
            this.dgvFormulas.AllowUserToAddRows = false;
            this.dgvFormulas.AllowUserToDeleteRows = false;
            this.dgvFormulas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFormulas.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvFormulas.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvFormulas.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvFormulas.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvFormulas.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvFormulas.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvFormulas.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dgvFormulas.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvFormulas.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.dgvFormulas.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvFormulas.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            // 
            // colTipo
            // 
            this.colTipo.DataPropertyName = "TipoCodigo";
            this.colTipo.FillWeight = 45F;
            this.colTipo.HeaderText = "Tipo";
            this.colTipo.Name = "colTipo";
            this.colTipo.ReadOnly = true;
            // 
            // colNombre
            // 
            this.colNombre.DataPropertyName = "Nombre";
            this.colNombre.FillWeight = 110F;
            this.colNombre.HeaderText = "Nombre";
            this.colNombre.Name = "colNombre";
            this.colNombre.ReadOnly = true;
            // 
            // colExpresion
            // 
            estiloExpresion.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.colExpresion.DataPropertyName = "ExpresionCalculo";
            this.colExpresion.DefaultCellStyle = estiloExpresion;
            this.colExpresion.FillWeight = 200F;
            this.colExpresion.HeaderText = "Expresión";
            this.colExpresion.Name = "colExpresion";
            this.colExpresion.ReadOnly = true;
            // 
            // colActiva
            // 
            this.colActiva.DataPropertyName = "Activa";
            this.colActiva.FillWeight = 35F;
            this.colActiva.HeaderText = "Activa";
            this.colActiva.Name = "colActiva";
            this.colActiva.ReadOnly = true;
            // 
            // colDescripcion
            // 
            this.colDescripcion.DataPropertyName = "Descripcion";
            this.colDescripcion.FillWeight = 120F;
            this.colDescripcion.HeaderText = "Descripción";
            this.colDescripcion.Name = "colDescripcion";
            this.colDescripcion.ReadOnly = true;
            // 
            // grpEditor
            // 
            this.grpEditor.Controls.Add(this.lblNombre);
            this.grpEditor.Controls.Add(this.txtNombre);
            this.grpEditor.Controls.Add(this.lblTipo);
            this.grpEditor.Controls.Add(this.cmbTipo);
            this.grpEditor.Controls.Add(this.lblDescripcion);
            this.grpEditor.Controls.Add(this.txtDescripcion);
            this.grpEditor.Controls.Add(this.lblExpresion);
            this.grpEditor.Controls.Add(this.txtExpresion);
            this.grpEditor.Controls.Add(this.lblValidacion);
            this.grpEditor.Controls.Add(this.lblVariables);
            this.grpEditor.Controls.Add(this.txtVariables);
            this.grpEditor.Controls.Add(this.chkActiva);
            this.grpEditor.Controls.Add(this.lblAyuda);
            this.grpEditor.Controls.Add(this.lblCreado);
            this.grpEditor.Controls.Add(this.btnDescartarFormula);
            this.grpEditor.Controls.Add(this.btnGuardarFormula);
            this.grpEditor.Dock = System.Windows.Forms.DockStyle.Right;
            this.grpEditor.Location = new System.Drawing.Point(652, 42);
            this.grpEditor.Name = "grpEditor";
            this.grpEditor.Size = new System.Drawing.Size(470, 498);
            this.grpEditor.TabIndex = 2;
            this.grpEditor.TabStop = false;
            this.grpEditor.Text = "Editor de fórmula";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(12, 24);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(211, 15);
            this.lblNombre.TabIndex = 0;
            this.lblNombre.Text = "Nombre (se usa como @VARIABLE)";
            // 
            // txtNombre
            // 
            this.txtNombre.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtNombre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNombre.Location = new System.Drawing.Point(12, 42);
            this.txtNombre.MaxLength = 100;
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(446, 23);
            this.txtNombre.TabIndex = 1;
            this.txtNombre.TextChanged += new System.EventHandler(this.Editor_Changed);
            // 
            // lblTipo
            // 
            this.lblTipo.AutoSize = true;
            this.lblTipo.Location = new System.Drawing.Point(12, 70);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(31, 15);
            this.lblTipo.TabIndex = 2;
            this.lblTipo.Text = "Tipo";
            // 
            // cmbTipo
            // 
            this.cmbTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipo.FormattingEnabled = true;
            this.cmbTipo.Location = new System.Drawing.Point(12, 88);
            this.cmbTipo.Name = "cmbTipo";
            this.cmbTipo.Size = new System.Drawing.Size(446, 23);
            this.cmbTipo.TabIndex = 3;
            this.cmbTipo.SelectedIndexChanged += new System.EventHandler(this.cmbTipo_SelectedIndexChanged);
            // 
            // lblDescripcion
            // 
            this.lblDescripcion.AutoSize = true;
            this.lblDescripcion.Location = new System.Drawing.Point(12, 116);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(69, 15);
            this.lblDescripcion.TabIndex = 4;
            this.lblDescripcion.Text = "Descripción";
            // 
            // txtDescripcion
            // 
            this.txtDescripcion.Location = new System.Drawing.Point(12, 134);
            this.txtDescripcion.MaxLength = 300;
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.Size = new System.Drawing.Size(446, 23);
            this.txtDescripcion.TabIndex = 5;
            this.txtDescripcion.TextChanged += new System.EventHandler(this.Editor_Changed);
            // 
            // lblExpresion
            // 
            this.lblExpresion.AutoSize = true;
            this.lblExpresion.Location = new System.Drawing.Point(12, 162);
            this.lblExpresion.Name = "lblExpresion";
            this.lblExpresion.Size = new System.Drawing.Size(244, 15);
            this.lblExpresion.TabIndex = 6;
            this.lblExpresion.Text = "Expresión (se valida mientras escribe)";
            // 
            // txtExpresion
            // 
            this.txtExpresion.AcceptsReturn = true;
            this.txtExpresion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtExpresion.Location = new System.Drawing.Point(12, 180);
            this.txtExpresion.MaxLength = 1000;
            this.txtExpresion.Multiline = true;
            this.txtExpresion.Name = "txtExpresion";
            this.txtExpresion.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtExpresion.Size = new System.Drawing.Size(446, 110);
            this.txtExpresion.TabIndex = 7;
            this.txtExpresion.TextChanged += new System.EventHandler(this.Editor_Changed);
            // 
            // lblValidacion
            // 
            this.lblValidacion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblValidacion.Location = new System.Drawing.Point(12, 294);
            this.lblValidacion.Name = "lblValidacion";
            this.lblValidacion.Size = new System.Drawing.Size(446, 48);
            this.lblValidacion.TabIndex = 8;
            // 
            // lblVariables
            // 
            this.lblVariables.AutoSize = true;
            this.lblVariables.Location = new System.Drawing.Point(12, 344);
            this.lblVariables.Name = "lblVariables";
            this.lblVariables.Size = new System.Drawing.Size(270, 15);
            this.lblVariables.TabIndex = 9;
            this.lblVariables.Text = "Variables disponibles (documentación, opcional)";
            // 
            // txtVariables
            // 
            this.txtVariables.Location = new System.Drawing.Point(12, 362);
            this.txtVariables.MaxLength = 500;
            this.txtVariables.Name = "txtVariables";
            this.txtVariables.Size = new System.Drawing.Size(446, 23);
            this.txtVariables.TabIndex = 10;
            this.txtVariables.TextChanged += new System.EventHandler(this.Editor_Changed);
            // 
            // chkActiva
            // 
            this.chkActiva.AutoSize = true;
            this.chkActiva.Checked = true;
            this.chkActiva.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActiva.Location = new System.Drawing.Point(12, 392);
            this.chkActiva.Name = "chkActiva";
            this.chkActiva.Size = new System.Drawing.Size(201, 19);
            this.chkActiva.TabIndex = 11;
            this.chkActiva.Text = "Activa (se usa en los cálculos)";
            this.chkActiva.UseVisualStyleBackColor = true;
            this.chkActiva.CheckedChanged += new System.EventHandler(this.Editor_Changed);
            // 
            // lblAyuda
            // 
            this.lblAyuda.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblAyuda.ForeColor = System.Drawing.Color.DimGray;
            this.lblAyuda.Location = new System.Drawing.Point(12, 416);
            this.lblAyuda.Name = "lblAyuda";
            this.lblAyuda.Size = new System.Drawing.Size(446, 42);
            this.lblAyuda.TabIndex = 12;
            this.lblAyuda.Text = "Operadores: + - * / ( )  < <= > >= = <>   ·   Funciones: SI(cond, sí, no), MIN, MAX, REDONDEAR(x, dec), ABS, Y, O, NO y las del motor (p. ej. TARIFA_ISR). Ctrl+S guarda · Ctrl+N nueva.";
            // 
            // lblCreado
            // 
            this.lblCreado.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblCreado.ForeColor = System.Drawing.Color.DimGray;
            this.lblCreado.Location = new System.Drawing.Point(12, 466);
            this.lblCreado.Name = "lblCreado";
            this.lblCreado.Size = new System.Drawing.Size(196, 26);
            this.lblCreado.TabIndex = 13;
            // 
            // btnDescartarFormula
            // 
            this.btnDescartarFormula.Location = new System.Drawing.Point(214, 462);
            this.btnDescartarFormula.Name = "btnDescartarFormula";
            this.btnDescartarFormula.Size = new System.Drawing.Size(100, 30);
            this.btnDescartarFormula.TabIndex = 14;
            this.btnDescartarFormula.Text = "Descartar";
            this.btnDescartarFormula.Click += new System.EventHandler(this.btnDescartarFormula_Click);
            this.btnDescartarFormula.BackColor = System.Drawing.Color.White;
            this.btnDescartarFormula.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDescartarFormula.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnDescartarFormula.FlatAppearance.BorderSize = 1;
            this.btnDescartarFormula.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDescartarFormula.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDescartarFormula.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnDescartarFormula.UseVisualStyleBackColor = false;
            // 
            // btnGuardarFormula
            // 
            this.btnGuardarFormula.Location = new System.Drawing.Point(320, 462);
            this.btnGuardarFormula.Name = "btnGuardarFormula";
            this.btnGuardarFormula.Size = new System.Drawing.Size(138, 30);
            this.btnGuardarFormula.TabIndex = 15;
            this.btnGuardarFormula.Text = "Guardar fórmula";
            this.btnGuardarFormula.Click += new System.EventHandler(this.btnGuardarFormula_Click);
            this.btnGuardarFormula.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.btnGuardarFormula.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardarFormula.FlatAppearance.BorderSize = 0;
            this.btnGuardarFormula.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardarFormula.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGuardarFormula.ForeColor = System.Drawing.Color.White;
            this.btnGuardarFormula.UseVisualStyleBackColor = false;
            // 
            // pnlFiltroFormulas
            // 
            this.pnlFiltroFormulas.Controls.Add(this.lblBuscar);
            this.pnlFiltroFormulas.Controls.Add(this.txtBuscar);
            this.pnlFiltroFormulas.Controls.Add(this.lblTipoFiltro);
            this.pnlFiltroFormulas.Controls.Add(this.cmbTipoFiltro);
            this.pnlFiltroFormulas.Controls.Add(this.chkSoloActivas);
            this.pnlFiltroFormulas.Controls.Add(this.btnNuevaFormula);
            this.pnlFiltroFormulas.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltroFormulas.Location = new System.Drawing.Point(6, 6);
            this.pnlFiltroFormulas.Name = "pnlFiltroFormulas";
            this.pnlFiltroFormulas.Size = new System.Drawing.Size(1116, 36);
            this.pnlFiltroFormulas.TabIndex = 0;
            this.pnlFiltroFormulas.WrapContents = false;
            // 
            // lblBuscar
            // 
            this.lblBuscar.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Location = new System.Drawing.Point(3, 8);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(42, 15);
            this.lblBuscar.TabIndex = 0;
            this.lblBuscar.Text = "Buscar";
            // 
            // txtBuscar
            // 
            this.txtBuscar.Location = new System.Drawing.Point(51, 4);
            this.txtBuscar.Margin = new System.Windows.Forms.Padding(3, 4, 12, 3);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(240, 23);
            this.txtBuscar.TabIndex = 1;
            this.txtBuscar.TextChanged += new System.EventHandler(this.FiltroFormulas_Changed);
            // 
            // lblTipoFiltro
            // 
            this.lblTipoFiltro.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTipoFiltro.AutoSize = true;
            this.lblTipoFiltro.Location = new System.Drawing.Point(306, 8);
            this.lblTipoFiltro.Name = "lblTipoFiltro";
            this.lblTipoFiltro.Size = new System.Drawing.Size(31, 15);
            this.lblTipoFiltro.TabIndex = 2;
            this.lblTipoFiltro.Text = "Tipo";
            // 
            // cmbTipoFiltro
            // 
            this.cmbTipoFiltro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoFiltro.FormattingEnabled = true;
            this.cmbTipoFiltro.Location = new System.Drawing.Point(343, 4);
            this.cmbTipoFiltro.Margin = new System.Windows.Forms.Padding(3, 4, 12, 3);
            this.cmbTipoFiltro.Name = "cmbTipoFiltro";
            this.cmbTipoFiltro.Size = new System.Drawing.Size(140, 23);
            this.cmbTipoFiltro.TabIndex = 3;
            this.cmbTipoFiltro.SelectedIndexChanged += new System.EventHandler(this.FiltroFormulas_Changed);
            // 
            // chkSoloActivas
            // 
            this.chkSoloActivas.AutoSize = true;
            this.chkSoloActivas.Location = new System.Drawing.Point(498, 6);
            this.chkSoloActivas.Margin = new System.Windows.Forms.Padding(3, 6, 24, 3);
            this.chkSoloActivas.Name = "chkSoloActivas";
            this.chkSoloActivas.Size = new System.Drawing.Size(89, 19);
            this.chkSoloActivas.TabIndex = 4;
            this.chkSoloActivas.Text = "Solo activas";
            this.chkSoloActivas.UseVisualStyleBackColor = true;
            this.chkSoloActivas.CheckedChanged += new System.EventHandler(this.FiltroFormulas_Changed);
            // 
            // btnNuevaFormula
            // 
            this.btnNuevaFormula.Location = new System.Drawing.Point(614, 2);
            this.btnNuevaFormula.Margin = new System.Windows.Forms.Padding(3, 2, 3, 3);
            this.btnNuevaFormula.Name = "btnNuevaFormula";
            this.btnNuevaFormula.Size = new System.Drawing.Size(130, 28);
            this.btnNuevaFormula.TabIndex = 5;
            this.btnNuevaFormula.Text = "+ Nueva fórmula";
            this.btnNuevaFormula.Click += new System.EventHandler(this.btnNuevaFormula_Click);
            this.btnNuevaFormula.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnNuevaFormula.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNuevaFormula.FlatAppearance.BorderSize = 0;
            this.btnNuevaFormula.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNuevaFormula.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnNuevaFormula.ForeColor = System.Drawing.Color.White;
            this.btnNuevaFormula.UseVisualStyleBackColor = false;
            // 
            // tabParametros
            // 
            this.tabParametros.Controls.Add(this.dgvParametros);
            this.tabParametros.Controls.Add(this.grpParametro);
            this.tabParametros.Controls.Add(this.pnlFiltroParametros);
            this.tabParametros.Location = new System.Drawing.Point(4, 24);
            this.tabParametros.Name = "tabParametros";
            this.tabParametros.Padding = new System.Windows.Forms.Padding(6);
            this.tabParametros.Size = new System.Drawing.Size(1128, 546);
            this.tabParametros.TabIndex = 1;
            this.tabParametros.Text = "Parámetros (RelParametroCalculo)";
            this.tabParametros.UseVisualStyleBackColor = true;
            // 
            // dgvParametros
            // 
            this.dgvParametros.AutoGenerateColumns = false;
            this.dgvParametros.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvParametros.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colParNombre, this.colParValor, this.colParAlcance, this.colParActivo});
            this.dgvParametros.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvParametros.Location = new System.Drawing.Point(6, 42);
            this.dgvParametros.MultiSelect = false;
            this.dgvParametros.Name = "dgvParametros";
            this.dgvParametros.ReadOnly = true;
            this.dgvParametros.Size = new System.Drawing.Size(736, 498);
            this.dgvParametros.TabIndex = 1;
            this.dgvParametros.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvParametros_CellFormatting);
            this.dgvParametros.SelectionChanged += new System.EventHandler(this.dgvParametros_SelectionChanged);
            this.dgvParametros.AllowUserToResizeRows = false;
            this.dgvParametros.BackgroundColor = System.Drawing.Color.White;
            this.dgvParametros.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvParametros.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvParametros.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvParametros.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvParametros.EnableHeadersVisualStyles = false;
            this.dgvParametros.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvParametros.RowHeadersVisible = false;
            this.dgvParametros.RowTemplate.Height = 28;
            this.dgvParametros.AllowUserToAddRows = false;
            this.dgvParametros.AllowUserToDeleteRows = false;
            this.dgvParametros.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvParametros.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvParametros.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvParametros.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvParametros.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvParametros.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvParametros.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvParametros.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dgvParametros.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvParametros.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.dgvParametros.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvParametros.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            // 
            // colParNombre
            // 
            this.colParNombre.DataPropertyName = "Nombre";
            this.colParNombre.FillWeight = 140F;
            this.colParNombre.HeaderText = "Nombre";
            this.colParNombre.Name = "colParNombre";
            this.colParNombre.ReadOnly = true;
            // 
            // colParValor
            // 
            estiloValor.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloValor.Format = "#,##0.######";
            this.colParValor.DataPropertyName = "Valor";
            this.colParValor.DefaultCellStyle = estiloValor;
            this.colParValor.FillWeight = 80F;
            this.colParValor.HeaderText = "Valor";
            this.colParValor.Name = "colParValor";
            this.colParValor.ReadOnly = true;
            // 
            // colParAlcance
            // 
            this.colParAlcance.DataPropertyName = "Alcance";
            this.colParAlcance.FillWeight = 90F;
            this.colParAlcance.HeaderText = "Alcance";
            this.colParAlcance.Name = "colParAlcance";
            this.colParAlcance.ReadOnly = true;
            // 
            // colParActivo
            // 
            this.colParActivo.DataPropertyName = "Activo";
            this.colParActivo.FillWeight = 40F;
            this.colParActivo.HeaderText = "Activo";
            this.colParActivo.Name = "colParActivo";
            this.colParActivo.ReadOnly = true;
            // 
            // grpParametro
            // 
            this.grpParametro.Controls.Add(this.lblParNombre);
            this.grpParametro.Controls.Add(this.txtParNombre);
            this.grpParametro.Controls.Add(this.lblParValor);
            this.grpParametro.Controls.Add(this.nudParValor);
            this.grpParametro.Controls.Add(this.lblParAlcance);
            this.grpParametro.Controls.Add(this.cmbParAlcance);
            this.grpParametro.Controls.Add(this.chkParActivo);
            this.grpParametro.Controls.Add(this.lblParNota);
            this.grpParametro.Controls.Add(this.btnDescartarParametro);
            this.grpParametro.Controls.Add(this.btnGuardarParametro);
            this.grpParametro.Dock = System.Windows.Forms.DockStyle.Right;
            this.grpParametro.Location = new System.Drawing.Point(742, 42);
            this.grpParametro.Name = "grpParametro";
            this.grpParametro.Size = new System.Drawing.Size(380, 498);
            this.grpParametro.TabIndex = 2;
            this.grpParametro.TabStop = false;
            this.grpParametro.Text = "Parámetro";
            // 
            // lblParNombre
            // 
            this.lblParNombre.AutoSize = true;
            this.lblParNombre.Location = new System.Drawing.Point(12, 24);
            this.lblParNombre.Name = "lblParNombre";
            this.lblParNombre.Size = new System.Drawing.Size(211, 15);
            this.lblParNombre.TabIndex = 0;
            this.lblParNombre.Text = "Nombre (se usa como @VARIABLE)";
            // 
            // txtParNombre
            // 
            this.txtParNombre.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtParNombre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtParNombre.Location = new System.Drawing.Point(12, 42);
            this.txtParNombre.MaxLength = 60;
            this.txtParNombre.Name = "txtParNombre";
            this.txtParNombre.Size = new System.Drawing.Size(356, 23);
            this.txtParNombre.TabIndex = 1;
            this.txtParNombre.TextChanged += new System.EventHandler(this.Parametro_Changed);
            // 
            // lblParValor
            // 
            this.lblParValor.AutoSize = true;
            this.lblParValor.Location = new System.Drawing.Point(12, 72);
            this.lblParValor.Name = "lblParValor";
            this.lblParValor.Size = new System.Drawing.Size(140, 15);
            this.lblParValor.TabIndex = 2;
            this.lblParValor.Text = "Valor (hasta 6 decimales)";
            // 
            // nudParValor
            // 
            this.nudParValor.DecimalPlaces = 6;
            this.nudParValor.Location = new System.Drawing.Point(12, 90);
            this.nudParValor.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            0});
            this.nudParValor.Minimum = new decimal(new int[] {
            -727379969,
            232,
            0,
            -2147483648});
            this.nudParValor.Name = "nudParValor";
            this.nudParValor.Size = new System.Drawing.Size(200, 23);
            this.nudParValor.TabIndex = 3;
            this.nudParValor.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudParValor.ThousandsSeparator = true;
            this.nudParValor.ValueChanged += new System.EventHandler(this.Parametro_Changed);
            // 
            // lblParAlcance
            // 
            this.lblParAlcance.AutoSize = true;
            this.lblParAlcance.Location = new System.Drawing.Point(12, 120);
            this.lblParAlcance.Name = "lblParAlcance";
            this.lblParAlcance.Size = new System.Drawing.Size(51, 15);
            this.lblParAlcance.TabIndex = 4;
            this.lblParAlcance.Text = "Alcance";
            // 
            // cmbParAlcance
            // 
            this.cmbParAlcance.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbParAlcance.FormattingEnabled = true;
            this.cmbParAlcance.Items.AddRange(new object[] {
            "Global (todas las empresas)",
            "Empresa activa"});
            this.cmbParAlcance.Location = new System.Drawing.Point(12, 138);
            this.cmbParAlcance.Name = "cmbParAlcance";
            this.cmbParAlcance.Size = new System.Drawing.Size(356, 23);
            this.cmbParAlcance.TabIndex = 5;
            this.cmbParAlcance.SelectedIndexChanged += new System.EventHandler(this.Parametro_Changed);
            // 
            // chkParActivo
            // 
            this.chkParActivo.AutoSize = true;
            this.chkParActivo.Checked = true;
            this.chkParActivo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkParActivo.Location = new System.Drawing.Point(12, 170);
            this.chkParActivo.Name = "chkParActivo";
            this.chkParActivo.Size = new System.Drawing.Size(60, 19);
            this.chkParActivo.TabIndex = 6;
            this.chkParActivo.Text = "Activo";
            this.chkParActivo.UseVisualStyleBackColor = true;
            this.chkParActivo.CheckedChanged += new System.EventHandler(this.Parametro_Changed);
            // 
            // lblParNota
            // 
            this.lblParNota.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblParNota.ForeColor = System.Drawing.Color.DimGray;
            this.lblParNota.Location = new System.Drawing.Point(12, 198);
            this.lblParNota.Name = "lblParNota";
            this.lblParNota.Size = new System.Drawing.Size(356, 110);
            this.lblParNota.TabIndex = 7;
            this.lblParNota.Text = "El valor más específico gana: empleado, luego periodo, luego empresa y al final el global. Los parámetros de periodo o de empleado se consultan aquí, pero se capturan en sus módulos. Un cambio aplica en el siguiente cálculo; si hay un cálculo en curso, el sistema detecta el cambio y pide recargar.";
            // 
            // btnDescartarParametro
            // 
            this.btnDescartarParametro.Location = new System.Drawing.Point(124, 318);
            this.btnDescartarParametro.Name = "btnDescartarParametro";
            this.btnDescartarParametro.Size = new System.Drawing.Size(100, 30);
            this.btnDescartarParametro.TabIndex = 8;
            this.btnDescartarParametro.Text = "Descartar";
            this.btnDescartarParametro.Click += new System.EventHandler(this.btnDescartarParametro_Click);
            this.btnDescartarParametro.BackColor = System.Drawing.Color.White;
            this.btnDescartarParametro.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDescartarParametro.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnDescartarParametro.FlatAppearance.BorderSize = 1;
            this.btnDescartarParametro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDescartarParametro.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDescartarParametro.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnDescartarParametro.UseVisualStyleBackColor = false;
            // 
            // btnGuardarParametro
            // 
            this.btnGuardarParametro.Location = new System.Drawing.Point(230, 318);
            this.btnGuardarParametro.Name = "btnGuardarParametro";
            this.btnGuardarParametro.Size = new System.Drawing.Size(138, 30);
            this.btnGuardarParametro.TabIndex = 9;
            this.btnGuardarParametro.Text = "Guardar parámetro";
            this.btnGuardarParametro.Click += new System.EventHandler(this.btnGuardarParametro_Click);
            this.btnGuardarParametro.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.btnGuardarParametro.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardarParametro.FlatAppearance.BorderSize = 0;
            this.btnGuardarParametro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardarParametro.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGuardarParametro.ForeColor = System.Drawing.Color.White;
            this.btnGuardarParametro.UseVisualStyleBackColor = false;
            // 
            // pnlFiltroParametros
            // 
            this.pnlFiltroParametros.Controls.Add(this.lblBuscarParametro);
            this.pnlFiltroParametros.Controls.Add(this.txtBuscarParametro);
            this.pnlFiltroParametros.Controls.Add(this.btnNuevoParametro);
            this.pnlFiltroParametros.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltroParametros.Location = new System.Drawing.Point(6, 6);
            this.pnlFiltroParametros.Name = "pnlFiltroParametros";
            this.pnlFiltroParametros.Size = new System.Drawing.Size(1116, 36);
            this.pnlFiltroParametros.TabIndex = 0;
            this.pnlFiltroParametros.WrapContents = false;
            // 
            // lblBuscarParametro
            // 
            this.lblBuscarParametro.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblBuscarParametro.AutoSize = true;
            this.lblBuscarParametro.Location = new System.Drawing.Point(3, 8);
            this.lblBuscarParametro.Name = "lblBuscarParametro";
            this.lblBuscarParametro.Size = new System.Drawing.Size(42, 15);
            this.lblBuscarParametro.TabIndex = 0;
            this.lblBuscarParametro.Text = "Buscar";
            // 
            // txtBuscarParametro
            // 
            this.txtBuscarParametro.Location = new System.Drawing.Point(51, 4);
            this.txtBuscarParametro.Margin = new System.Windows.Forms.Padding(3, 4, 24, 3);
            this.txtBuscarParametro.Name = "txtBuscarParametro";
            this.txtBuscarParametro.Size = new System.Drawing.Size(240, 23);
            this.txtBuscarParametro.TabIndex = 1;
            this.txtBuscarParametro.TextChanged += new System.EventHandler(this.FiltroParametros_Changed);
            // 
            // btnNuevoParametro
            // 
            this.btnNuevoParametro.Location = new System.Drawing.Point(318, 2);
            this.btnNuevoParametro.Margin = new System.Windows.Forms.Padding(3, 2, 3, 3);
            this.btnNuevoParametro.Name = "btnNuevoParametro";
            this.btnNuevoParametro.Size = new System.Drawing.Size(140, 28);
            this.btnNuevoParametro.TabIndex = 2;
            this.btnNuevoParametro.Text = "+ Nuevo parámetro";
            this.btnNuevoParametro.Click += new System.EventHandler(this.btnNuevoParametro_Click);
            this.btnNuevoParametro.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnNuevoParametro.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNuevoParametro.FlatAppearance.BorderSize = 0;
            this.btnNuevoParametro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNuevoParametro.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnNuevoParametro.ForeColor = System.Drawing.Color.White;
            this.btnNuevoParametro.UseVisualStyleBackColor = false;
            // 
            // pnlPie
            // 
            this.pnlPie.Controls.Add(this.lblResumen);
            this.pnlPie.Controls.Add(this.btnCerrar);
            this.pnlPie.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlPie.Location = new System.Drawing.Point(12, 618);
            this.pnlPie.Name = "pnlPie";
            this.pnlPie.Size = new System.Drawing.Size(1136, 40);
            this.pnlPie.TabIndex = 1;
            // 
            // lblResumen
            // 
            this.lblResumen.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblResumen.ForeColor = System.Drawing.Color.DimGray;
            this.lblResumen.Location = new System.Drawing.Point(0, 12);
            this.lblResumen.Name = "lblResumen";
            this.lblResumen.Size = new System.Drawing.Size(1010, 20);
            this.lblResumen.TabIndex = 0;
            // 
            // btnCerrar
            // 
            this.btnCerrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCerrar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCerrar.Location = new System.Drawing.Point(1036, 6);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(100, 30);
            this.btnCerrar.TabIndex = 1;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.BackColor = System.Drawing.Color.White;
            this.btnCerrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCerrar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnCerrar.FlatAppearance.BorderSize = 1;
            this.btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCerrar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnCerrar.UseVisualStyleBackColor = false;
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
            this.pnlEncabezado.Size = new System.Drawing.Size(1160, 64);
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
            this.lblTitulo.Text = "Fórmulas y parámetros de cálculo";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(21, 38);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Expresiones de CatFormulaCalculo y parámetros de RelParametroCalculo que usa el motor de nómina.";
            // 
            // pnlLineaEncabezado
            // 
            this.pnlLineaEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.pnlLineaEncabezado.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlLineaEncabezado.Location = new System.Drawing.Point(0, 61);
            this.pnlLineaEncabezado.Name = "pnlLineaEncabezado";
            this.pnlLineaEncabezado.Size = new System.Drawing.Size(1160, 3);
            this.pnlLineaEncabezado.TabIndex = 2;
            // 
            // pnlContenido
            // 
            this.pnlContenido.Controls.Add(this.tabPrincipal);
            this.pnlContenido.Controls.Add(this.pnlPie);
            this.pnlContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContenido.Location = new System.Drawing.Point(0, 64);
            this.pnlContenido.Name = "pnlContenido";
            this.pnlContenido.Padding = new System.Windows.Forms.Padding(12);
            this.pnlContenido.Size = new System.Drawing.Size(1160, 638);
            this.pnlContenido.TabIndex = 1;
            // 
            // FrmFormulasCalculo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.CancelButton = this.btnCerrar;
            this.ClientSize = new System.Drawing.Size(1160, 702);
            this.Controls.Add(this.pnlContenido);
            this.Controls.Add(this.pnlEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.KeyPreview = true;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(980, 600);
            this.Name = "FrmFormulasCalculo";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Fórmulas y parámetros de cálculo";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmFormulasCalculo_FormClosing);
            this.Load += new System.EventHandler(this.FrmFormulasCalculo_Load);
            this.tabPrincipal.ResumeLayout(false);
            this.tabFormulas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFormulas)).EndInit();
            this.grpEditor.ResumeLayout(false);
            this.grpEditor.PerformLayout();
            this.pnlFiltroFormulas.ResumeLayout(false);
            this.pnlFiltroFormulas.PerformLayout();
            this.tabParametros.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvParametros)).EndInit();
            this.grpParametro.ResumeLayout(false);
            this.grpParametro.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudParValor)).EndInit();
            this.pnlFiltroParametros.ResumeLayout(false);
            this.pnlFiltroParametros.PerformLayout();
            this.pnlPie.ResumeLayout(false);
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.pnlContenido.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabPrincipal;
        private System.Windows.Forms.TabPage tabFormulas;
        private System.Windows.Forms.DataGridView dgvFormulas;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colExpresion;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colActiva;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDescripcion;
        private System.Windows.Forms.GroupBox grpEditor;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.ComboBox cmbTipo;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.Label lblExpresion;
        private System.Windows.Forms.TextBox txtExpresion;
        private System.Windows.Forms.Label lblValidacion;
        private System.Windows.Forms.Label lblVariables;
        private System.Windows.Forms.TextBox txtVariables;
        private System.Windows.Forms.CheckBox chkActiva;
        private System.Windows.Forms.Label lblAyuda;
        private System.Windows.Forms.Label lblCreado;
        private System.Windows.Forms.Button btnDescartarFormula;
        private System.Windows.Forms.Button btnGuardarFormula;
        private System.Windows.Forms.FlowLayoutPanel pnlFiltroFormulas;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Label lblTipoFiltro;
        private System.Windows.Forms.ComboBox cmbTipoFiltro;
        private System.Windows.Forms.CheckBox chkSoloActivas;
        private System.Windows.Forms.Button btnNuevaFormula;
        private System.Windows.Forms.TabPage tabParametros;
        private System.Windows.Forms.DataGridView dgvParametros;
        private System.Windows.Forms.DataGridViewTextBoxColumn colParNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colParValor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colParAlcance;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colParActivo;
        private System.Windows.Forms.GroupBox grpParametro;
        private System.Windows.Forms.Label lblParNombre;
        private System.Windows.Forms.TextBox txtParNombre;
        private System.Windows.Forms.Label lblParValor;
        private System.Windows.Forms.NumericUpDown nudParValor;
        private System.Windows.Forms.Label lblParAlcance;
        private System.Windows.Forms.ComboBox cmbParAlcance;
        private System.Windows.Forms.CheckBox chkParActivo;
        private System.Windows.Forms.Label lblParNota;
        private System.Windows.Forms.Button btnDescartarParametro;
        private System.Windows.Forms.Button btnGuardarParametro;
        private System.Windows.Forms.FlowLayoutPanel pnlFiltroParametros;
        private System.Windows.Forms.Label lblBuscarParametro;
        private System.Windows.Forms.TextBox txtBuscarParametro;
        private System.Windows.Forms.Button btnNuevoParametro;
        private System.Windows.Forms.Panel pnlPie;
        private System.Windows.Forms.Label lblResumen;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Panel pnlLineaEncabezado;
        private System.Windows.Forms.Panel pnlContenido;
    }
}
