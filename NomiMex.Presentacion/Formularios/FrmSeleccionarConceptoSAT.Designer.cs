namespace NomiMex.Presentacion.Formularios
{
    partial class FrmSeleccionarConceptoSAT
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.TabCaptura = new System.Windows.Forms.TabControl();
            this.TabCatalogo = new System.Windows.Forms.TabPage();
            this.LblInstruccion = new System.Windows.Forms.Label();
            this.LblTipoConcepto = new System.Windows.Forms.Label();
            this.CmbTipoConcepto = new System.Windows.Forms.ComboBox();
            this.LblBuscarConcepto = new System.Windows.Forms.Label();
            this.TxtBuscarConcepto = new System.Windows.Forms.TextBox();
            this.DgvCatalogo = new System.Windows.Forms.DataGridView();
            this.colCatClave = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCatDescripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCatEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GrpRegla = new System.Windows.Forms.GroupBox();
            this.LblFormaCalculo = new System.Windows.Forms.Label();
            this.CmbFormaCalculo = new System.Windows.Forms.ComboBox();
            this.LblFactor = new System.Windows.Forms.Label();
            this.NudFactor = new System.Windows.Forms.NumericUpDown();
            this.ChkGravadoConcepto = new System.Windows.Forms.CheckBox();
            this.LblFormulaImporte = new System.Windows.Forms.Label();
            this.CmbFormulaImporte = new System.Windows.Forms.ComboBox();
            this.LblReglaEstado = new System.Windows.Forms.Label();
            this.TabLegales = new System.Windows.Forms.TabPage();
            this.LblAyudaLegal = new System.Windows.Forms.Label();
            this.CmbTipoLegal = new System.Windows.Forms.ComboBox();
            this.NudCantidadLegal = new System.Windows.Forms.NumericUpDown();
            this.LblUnidadLegal = new System.Windows.Forms.Label();
            this.DtpFechaLegal = new System.Windows.Forms.DateTimePicker();
            this.DgvLegales = new System.Windows.Forms.DataGridView();
            this.colLegalConcepto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLegalCantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLegalFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BtnQuitarLegal = new System.Windows.Forms.Button();
            this.PnlCaptura = new System.Windows.Forms.Panel();
            this.LblCantidad = new System.Windows.Forms.Label();
            this.NudCantidadOValor = new System.Windows.Forms.NumericUpDown();
            this.LblImporteCalculado = new System.Windows.Forms.Label();
            this.LblFormula = new System.Windows.Forms.Label();
            this.ChkPermanente = new System.Windows.Forms.CheckBox();
            this.LblObservaciones = new System.Windows.Forms.Label();
            this.TxtObservaciones = new System.Windows.Forms.TextBox();
            this.GrpTimbrado = new System.Windows.Forms.GroupBox();
            this.LblClaveSATTitulo = new System.Windows.Forms.Label();
            this.LblClaveSAT = new System.Windows.Forms.Label();
            this.LblTratamientoTitulo = new System.Windows.Forms.Label();
            this.LblTratamiento = new System.Windows.Forms.Label();
            this.LblImportesTitulo = new System.Windows.Forms.Label();
            this.LblImportesFiscales = new System.Windows.Forms.Label();
            this.PnlBotones = new System.Windows.Forms.Panel();
            this.BtnAceptar = new System.Windows.Forms.Button();
            this.BtnCancelar = new System.Windows.Forms.Button();
            this.PnlEncabezado = new System.Windows.Forms.Panel();
            this.LblTituloTipo = new System.Windows.Forms.Label();
            this.LblEmpleado = new System.Windows.Forms.Label();
            this.LblPeriodo = new System.Windows.Forms.Label();
            this.TabCaptura.SuspendLayout();
            this.TabCatalogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvCatalogo)).BeginInit();
            this.GrpRegla.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NudFactor)).BeginInit();
            this.TabLegales.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NudCantidadLegal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DgvLegales)).BeginInit();
            this.PnlCaptura.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NudCantidadOValor)).BeginInit();
            this.GrpTimbrado.SuspendLayout();
            this.PnlBotones.SuspendLayout();
            this.PnlEncabezado.SuspendLayout();
            this.SuspendLayout();
            //
            // TabCaptura
            //
            this.TabCaptura.Controls.Add(this.TabCatalogo);
            this.TabCaptura.Controls.Add(this.TabLegales);
            this.TabCaptura.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TabCaptura.Location = new System.Drawing.Point(0, 70);
            this.TabCaptura.Name = "TabCaptura";
            this.TabCaptura.SelectedIndex = 0;
            this.TabCaptura.Size = new System.Drawing.Size(820, 374);
            this.TabCaptura.TabIndex = 0;
            this.TabCaptura.SelectedIndexChanged += new System.EventHandler(this.TabCaptura_SelectedIndexChanged);
            //
            // TabCatalogo
            //
            this.TabCatalogo.Controls.Add(this.LblInstruccion);
            this.TabCatalogo.Controls.Add(this.LblTipoConcepto);
            this.TabCatalogo.Controls.Add(this.CmbTipoConcepto);
            this.TabCatalogo.Controls.Add(this.LblBuscarConcepto);
            this.TabCatalogo.Controls.Add(this.TxtBuscarConcepto);
            this.TabCatalogo.Controls.Add(this.DgvCatalogo);
            this.TabCatalogo.Controls.Add(this.GrpRegla);
            this.TabCatalogo.Location = new System.Drawing.Point(4, 24);
            this.TabCatalogo.Name = "TabCatalogo";
            this.TabCatalogo.Padding = new System.Windows.Forms.Padding(3);
            this.TabCatalogo.Size = new System.Drawing.Size(812, 346);
            this.TabCatalogo.TabIndex = 0;
            this.TabCatalogo.Text = "Catálogo SAT";
            this.TabCatalogo.UseVisualStyleBackColor = true;
            //
            // LblInstruccion
            //
            this.LblInstruccion.Location = new System.Drawing.Point(12, 6);
            this.LblInstruccion.Name = "LblInstruccion";
            this.LblInstruccion.Size = new System.Drawing.Size(788, 32);
            this.LblInstruccion.TabIndex = 0;
            this.LblInstruccion.Text = "Elija el concepto del catálogo oficial del SAT. Si todavía no tiene regla de cálculo, defínala para habilitarlo.";
            //
            // LblTipoConcepto
            //
            this.LblTipoConcepto.Location = new System.Drawing.Point(12, 40);
            this.LblTipoConcepto.Name = "LblTipoConcepto";
            this.LblTipoConcepto.Size = new System.Drawing.Size(180, 18);
            this.LblTipoConcepto.TabIndex = 1;
            this.LblTipoConcepto.Text = "Tipo de concepto";
            //
            // CmbTipoConcepto
            //
            this.CmbTipoConcepto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbTipoConcepto.FormattingEnabled = true;
            this.CmbTipoConcepto.Items.AddRange(new object[] {
            "Percepciones",
            "Deducciones"});
            this.CmbTipoConcepto.Location = new System.Drawing.Point(12, 60);
            this.CmbTipoConcepto.Name = "CmbTipoConcepto";
            this.CmbTipoConcepto.Size = new System.Drawing.Size(180, 23);
            this.CmbTipoConcepto.TabIndex = 2;
            this.CmbTipoConcepto.SelectedIndexChanged += new System.EventHandler(this.filtro_Changed);
            //
            // LblBuscarConcepto
            //
            this.LblBuscarConcepto.Location = new System.Drawing.Point(210, 40);
            this.LblBuscarConcepto.Name = "LblBuscarConcepto";
            this.LblBuscarConcepto.Size = new System.Drawing.Size(432, 18);
            this.LblBuscarConcepto.TabIndex = 3;
            this.LblBuscarConcepto.Text = "Buscar por clave o descripción";
            //
            // TxtBuscarConcepto
            //
            this.TxtBuscarConcepto.Location = new System.Drawing.Point(210, 60);
            this.TxtBuscarConcepto.Name = "TxtBuscarConcepto";
            this.TxtBuscarConcepto.Size = new System.Drawing.Size(590, 23);
            this.TxtBuscarConcepto.TabIndex = 4;
            this.TxtBuscarConcepto.TextChanged += new System.EventHandler(this.filtro_Changed);
            //
            // DgvCatalogo
            //
            this.DgvCatalogo.AllowUserToAddRows = false;
            this.DgvCatalogo.AllowUserToDeleteRows = false;
            this.DgvCatalogo.AllowUserToResizeRows = false;
            this.DgvCatalogo.AutoGenerateColumns = false;
            this.DgvCatalogo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DgvCatalogo.BackgroundColor = System.Drawing.Color.White;
            this.DgvCatalogo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCatClave,
            this.colCatDescripcion,
            this.colCatEstado});
            this.DgvCatalogo.Location = new System.Drawing.Point(12, 92);
            this.DgvCatalogo.MultiSelect = false;
            this.DgvCatalogo.Name = "DgvCatalogo";
            this.DgvCatalogo.ReadOnly = true;
            this.DgvCatalogo.RowHeadersVisible = false;
            this.DgvCatalogo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DgvCatalogo.Size = new System.Drawing.Size(788, 108);
            this.DgvCatalogo.TabIndex = 5;
            this.DgvCatalogo.SelectionChanged += new System.EventHandler(this.DgvCatalogo_SelectionChanged);
            this.DgvCatalogo.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvCatalogo_CellDoubleClick);
            //
            // colCatClave
            //
            this.colCatClave.DataPropertyName = "ClaveSAT";
            this.colCatClave.FillWeight = 14F;
            this.colCatClave.HeaderText = "Clave SAT";
            this.colCatClave.Name = "colCatClave";
            this.colCatClave.ReadOnly = true;
            //
            // colCatDescripcion
            //
            this.colCatDescripcion.DataPropertyName = "Descripcion";
            this.colCatDescripcion.FillWeight = 64F;
            this.colCatDescripcion.HeaderText = "Descripción";
            this.colCatDescripcion.Name = "colCatDescripcion";
            this.colCatDescripcion.ReadOnly = true;
            //
            // colCatEstado
            //
            this.colCatEstado.DataPropertyName = "EstadoTexto";
            this.colCatEstado.FillWeight = 22F;
            this.colCatEstado.HeaderText = "Estado";
            this.colCatEstado.Name = "colCatEstado";
            this.colCatEstado.ReadOnly = true;
            //
            // GrpRegla
            //
            this.GrpRegla.Controls.Add(this.LblFormaCalculo);
            this.GrpRegla.Controls.Add(this.CmbFormaCalculo);
            this.GrpRegla.Controls.Add(this.LblFactor);
            this.GrpRegla.Controls.Add(this.NudFactor);
            this.GrpRegla.Controls.Add(this.ChkGravadoConcepto);
            this.GrpRegla.Controls.Add(this.LblFormulaImporte);
            this.GrpRegla.Controls.Add(this.CmbFormulaImporte);
            this.GrpRegla.Controls.Add(this.LblReglaEstado);
            this.GrpRegla.Location = new System.Drawing.Point(12, 204);
            this.GrpRegla.Name = "GrpRegla";
            this.GrpRegla.Size = new System.Drawing.Size(788, 138);
            this.GrpRegla.TabIndex = 6;
            this.GrpRegla.TabStop = false;
            this.GrpRegla.Text = "Regla de cálculo del concepto";
            //
            // LblFormaCalculo
            //
            this.LblFormaCalculo.Location = new System.Drawing.Point(14, 20);
            this.LblFormaCalculo.Name = "LblFormaCalculo";
            this.LblFormaCalculo.Size = new System.Drawing.Size(300, 18);
            this.LblFormaCalculo.TabIndex = 0;
            this.LblFormaCalculo.Text = "Forma de cálculo";
            //
            // CmbFormaCalculo
            //
            this.CmbFormaCalculo.DisplayMember = "Value";
            this.CmbFormaCalculo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbFormaCalculo.FormattingEnabled = true;
            this.CmbFormaCalculo.Location = new System.Drawing.Point(14, 40);
            this.CmbFormaCalculo.Name = "CmbFormaCalculo";
            this.CmbFormaCalculo.Size = new System.Drawing.Size(300, 23);
            this.CmbFormaCalculo.TabIndex = 1;
            this.CmbFormaCalculo.ValueMember = "Key";
            this.CmbFormaCalculo.SelectedIndexChanged += new System.EventHandler(this.captura_ValueChanged);
            //
            // LblFactor
            //
            this.LblFactor.Location = new System.Drawing.Point(330, 20);
            this.LblFactor.Name = "LblFactor";
            this.LblFactor.Size = new System.Drawing.Size(130, 18);
            this.LblFactor.TabIndex = 2;
            this.LblFactor.Text = "Factor multiplicador";
            //
            // NudFactor
            //
            this.NudFactor.DecimalPlaces = 4;
            this.NudFactor.Increment = new decimal(new int[] {
            25,
            0,
            0,
            131072});
            this.NudFactor.Location = new System.Drawing.Point(330, 40);
            this.NudFactor.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.NudFactor.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            262144});
            this.NudFactor.Name = "NudFactor";
            this.NudFactor.Size = new System.Drawing.Size(120, 23);
            this.NudFactor.TabIndex = 3;
            this.NudFactor.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.NudFactor.ValueChanged += new System.EventHandler(this.captura_ValueChanged);
            //
            // ChkGravadoConcepto
            //
            this.ChkGravadoConcepto.Checked = true;
            this.ChkGravadoConcepto.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ChkGravadoConcepto.Location = new System.Drawing.Point(470, 40);
            this.ChkGravadoConcepto.Name = "ChkGravadoConcepto";
            this.ChkGravadoConcepto.Size = new System.Drawing.Size(146, 24);
            this.ChkGravadoConcepto.TabIndex = 4;
            this.ChkGravadoConcepto.Text = "Gravado (ISR)";
            this.ChkGravadoConcepto.CheckedChanged += new System.EventHandler(this.captura_ValueChanged);
            //
            // LblFormulaImporte
            //
            this.LblFormulaImporte.Location = new System.Drawing.Point(14, 66);
            this.LblFormulaImporte.Name = "LblFormulaImporte";
            this.LblFormulaImporte.Size = new System.Drawing.Size(760, 18);
            this.LblFormulaImporte.TabIndex = 5;
            this.LblFormulaImporte.Text = "Fórmula del importe (catálogo de fórmulas)";
            //
            // CmbFormulaImporte
            //
            this.CmbFormulaImporte.DisplayMember = "Texto";
            this.CmbFormulaImporte.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbFormulaImporte.FormattingEnabled = true;
            this.CmbFormulaImporte.Location = new System.Drawing.Point(14, 86);
            this.CmbFormulaImporte.Name = "CmbFormulaImporte";
            this.CmbFormulaImporte.Size = new System.Drawing.Size(760, 23);
            this.CmbFormulaImporte.TabIndex = 6;
            this.CmbFormulaImporte.ValueMember = "FormulaId";
            this.CmbFormulaImporte.SelectedIndexChanged += new System.EventHandler(this.captura_ValueChanged);
            //
            // LblReglaEstado
            //
            this.LblReglaEstado.Location = new System.Drawing.Point(14, 112);
            this.LblReglaEstado.Name = "LblReglaEstado";
            this.LblReglaEstado.Size = new System.Drawing.Size(760, 22);
            this.LblReglaEstado.TabIndex = 7;
            this.LblReglaEstado.Text = "Seleccione un concepto.";
            //
            // TabLegales
            //
            this.TabLegales.Controls.Add(this.LblAyudaLegal);
            this.TabLegales.Controls.Add(this.CmbTipoLegal);
            this.TabLegales.Controls.Add(this.NudCantidadLegal);
            this.TabLegales.Controls.Add(this.LblUnidadLegal);
            this.TabLegales.Controls.Add(this.DtpFechaLegal);
            this.TabLegales.Controls.Add(this.DgvLegales);
            this.TabLegales.Controls.Add(this.BtnQuitarLegal);
            this.TabLegales.Location = new System.Drawing.Point(4, 24);
            this.TabLegales.Name = "TabLegales";
            this.TabLegales.Padding = new System.Windows.Forms.Padding(3);
            this.TabLegales.Size = new System.Drawing.Size(812, 346);
            this.TabLegales.TabIndex = 1;
            this.TabLegales.Text = "Incidencias legales";
            this.TabLegales.UseVisualStyleBackColor = true;
            //
            // LblAyudaLegal
            //
            this.LblAyudaLegal.Location = new System.Drawing.Point(12, 8);
            this.LblAyudaLegal.Name = "LblAyudaLegal";
            this.LblAyudaLegal.Size = new System.Drawing.Size(788, 30);
            this.LblAyudaLegal.TabIndex = 0;
            this.LblAyudaLegal.Text = "Conservan sus reglas legales.";
            //
            // CmbTipoLegal
            //
            this.CmbTipoLegal.DisplayMember = "Descripcion";
            this.CmbTipoLegal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbTipoLegal.FormattingEnabled = true;
            this.CmbTipoLegal.Location = new System.Drawing.Point(12, 40);
            this.CmbTipoLegal.Name = "CmbTipoLegal";
            this.CmbTipoLegal.Size = new System.Drawing.Size(788, 23);
            this.CmbTipoLegal.TabIndex = 1;
            this.CmbTipoLegal.ValueMember = "TipoIncidenciaId";
            this.CmbTipoLegal.SelectedIndexChanged += new System.EventHandler(this.CmbTipoLegal_SelectedIndexChanged);
            //
            // NudCantidadLegal
            //
            this.NudCantidadLegal.DecimalPlaces = 4;
            this.NudCantidadLegal.Location = new System.Drawing.Point(12, 78);
            this.NudCantidadLegal.Maximum = new decimal(new int[] {
            99999999,
            0,
            0,
            0});
            this.NudCantidadLegal.Name = "NudCantidadLegal";
            this.NudCantidadLegal.Size = new System.Drawing.Size(150, 23);
            this.NudCantidadLegal.TabIndex = 2;
            this.NudCantidadLegal.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            //
            // LblUnidadLegal
            //
            this.LblUnidadLegal.Location = new System.Drawing.Point(172, 80);
            this.LblUnidadLegal.Name = "LblUnidadLegal";
            this.LblUnidadLegal.Size = new System.Drawing.Size(150, 20);
            this.LblUnidadLegal.TabIndex = 3;
            //
            // DtpFechaLegal
            //
            this.DtpFechaLegal.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.DtpFechaLegal.Location = new System.Drawing.Point(340, 78);
            this.DtpFechaLegal.Name = "DtpFechaLegal";
            this.DtpFechaLegal.Size = new System.Drawing.Size(240, 23);
            this.DtpFechaLegal.TabIndex = 4;
            //
            // DgvLegales
            //
            this.DgvLegales.AllowUserToAddRows = false;
            this.DgvLegales.AllowUserToDeleteRows = false;
            this.DgvLegales.AutoGenerateColumns = false;
            this.DgvLegales.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DgvLegales.BackgroundColor = System.Drawing.Color.White;
            this.DgvLegales.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLegalConcepto,
            this.colLegalCantidad,
            this.colLegalFecha});
            this.DgvLegales.Location = new System.Drawing.Point(12, 114);
            this.DgvLegales.MultiSelect = false;
            this.DgvLegales.Name = "DgvLegales";
            this.DgvLegales.ReadOnly = true;
            this.DgvLegales.RowHeadersVisible = false;
            this.DgvLegales.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DgvLegales.Size = new System.Drawing.Size(788, 186);
            this.DgvLegales.TabIndex = 5;
            //
            // colLegalConcepto
            //
            this.colLegalConcepto.DataPropertyName = "TipoIncidencia";
            this.colLegalConcepto.HeaderText = "Concepto";
            this.colLegalConcepto.Name = "colLegalConcepto";
            this.colLegalConcepto.ReadOnly = true;
            //
            // colLegalCantidad
            //
            this.colLegalCantidad.DataPropertyName = "Cantidad";
            this.colLegalCantidad.HeaderText = "Cantidad";
            this.colLegalCantidad.Name = "colLegalCantidad";
            this.colLegalCantidad.ReadOnly = true;
            //
            // colLegalFecha
            //
            this.colLegalFecha.DataPropertyName = "FechaIncidencia";
            this.colLegalFecha.HeaderText = "Fecha";
            this.colLegalFecha.Name = "colLegalFecha";
            this.colLegalFecha.ReadOnly = true;
            //
            // BtnQuitarLegal
            //
            this.BtnQuitarLegal.Location = new System.Drawing.Point(540, 308);
            this.BtnQuitarLegal.Name = "BtnQuitarLegal";
            this.BtnQuitarLegal.Size = new System.Drawing.Size(260, 28);
            this.BtnQuitarLegal.TabIndex = 6;
            this.BtnQuitarLegal.Text = "Quitar incidencia legal seleccionada";
            this.BtnQuitarLegal.UseVisualStyleBackColor = true;
            this.BtnQuitarLegal.Click += new System.EventHandler(this.BtnQuitarLegal_Click);
            //
            // PnlCaptura
            //
            this.PnlCaptura.Controls.Add(this.LblCantidad);
            this.PnlCaptura.Controls.Add(this.NudCantidadOValor);
            this.PnlCaptura.Controls.Add(this.LblImporteCalculado);
            this.PnlCaptura.Controls.Add(this.LblFormula);
            this.PnlCaptura.Controls.Add(this.ChkPermanente);
            this.PnlCaptura.Controls.Add(this.LblObservaciones);
            this.PnlCaptura.Controls.Add(this.TxtObservaciones);
            this.PnlCaptura.Controls.Add(this.GrpTimbrado);
            this.PnlCaptura.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.PnlCaptura.Location = new System.Drawing.Point(0, 444);
            this.PnlCaptura.Name = "PnlCaptura";
            this.PnlCaptura.Size = new System.Drawing.Size(820, 192);
            this.PnlCaptura.TabIndex = 1;
            //
            // LblCantidad
            //
            this.LblCantidad.Location = new System.Drawing.Point(16, 8);
            this.LblCantidad.Name = "LblCantidad";
            this.LblCantidad.Size = new System.Drawing.Size(190, 18);
            this.LblCantidad.TabIndex = 0;
            this.LblCantidad.Text = "Cantidad";
            //
            // NudCantidadOValor
            //
            this.NudCantidadOValor.DecimalPlaces = 4;
            this.NudCantidadOValor.Location = new System.Drawing.Point(16, 28);
            this.NudCantidadOValor.Maximum = new decimal(new int[] {
            -1486618625,
            232830643,
            0,
            262144});
            this.NudCantidadOValor.Name = "NudCantidadOValor";
            this.NudCantidadOValor.Size = new System.Drawing.Size(190, 23);
            this.NudCantidadOValor.TabIndex = 1;
            this.NudCantidadOValor.ThousandsSeparator = true;
            this.NudCantidadOValor.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.NudCantidadOValor.ValueChanged += new System.EventHandler(this.captura_ValueChanged);
            //
            // LblImporteCalculado
            //
            this.LblImporteCalculado.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.LblImporteCalculado.Location = new System.Drawing.Point(216, 8);
            this.LblImporteCalculado.Name = "LblImporteCalculado";
            this.LblImporteCalculado.Size = new System.Drawing.Size(200, 44);
            this.LblImporteCalculado.TabIndex = 2;
            this.LblImporteCalculado.Text = "Importe";
            this.LblImporteCalculado.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            //
            // LblFormula
            //
            this.LblFormula.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.LblFormula.Location = new System.Drawing.Point(16, 56);
            this.LblFormula.Name = "LblFormula";
            this.LblFormula.Size = new System.Drawing.Size(400, 34);
            this.LblFormula.TabIndex = 7;
            this.LblFormula.Text = "-";
            //
            // ChkPermanente
            //
            this.ChkPermanente.Location = new System.Drawing.Point(16, 92);
            this.ChkPermanente.Name = "ChkPermanente";
            this.ChkPermanente.Size = new System.Drawing.Size(400, 36);
            this.ChkPermanente.TabIndex = 3;
            this.ChkPermanente.Text = "Dejar permanente para los siguientes periodos";
            this.ChkPermanente.UseVisualStyleBackColor = true;
            //
            // LblObservaciones
            //
            this.LblObservaciones.Location = new System.Drawing.Point(16, 130);
            this.LblObservaciones.Name = "LblObservaciones";
            this.LblObservaciones.Size = new System.Drawing.Size(400, 16);
            this.LblObservaciones.TabIndex = 4;
            this.LblObservaciones.Text = "Observaciones";
            //
            // TxtObservaciones
            //
            this.TxtObservaciones.Location = new System.Drawing.Point(16, 148);
            this.TxtObservaciones.MaxLength = 250;
            this.TxtObservaciones.Multiline = true;
            this.TxtObservaciones.Name = "TxtObservaciones";
            this.TxtObservaciones.Size = new System.Drawing.Size(400, 44);
            this.TxtObservaciones.TabIndex = 5;
            //
            // GrpTimbrado
            //
            this.GrpTimbrado.Controls.Add(this.LblClaveSATTitulo);
            this.GrpTimbrado.Controls.Add(this.LblClaveSAT);
            this.GrpTimbrado.Controls.Add(this.LblTratamientoTitulo);
            this.GrpTimbrado.Controls.Add(this.LblTratamiento);
            this.GrpTimbrado.Controls.Add(this.LblImportesTitulo);
            this.GrpTimbrado.Controls.Add(this.LblImportesFiscales);
            this.GrpTimbrado.Location = new System.Drawing.Point(436, 8);
            this.GrpTimbrado.Name = "GrpTimbrado";
            this.GrpTimbrado.Size = new System.Drawing.Size(372, 176);
            this.GrpTimbrado.TabIndex = 6;
            this.GrpTimbrado.TabStop = false;
            this.GrpTimbrado.Text = "Datos para timbrado (CFDI Nómina 1.2)";
            //
            // LblClaveSATTitulo
            //
            this.LblClaveSATTitulo.Location = new System.Drawing.Point(12, 24);
            this.LblClaveSATTitulo.Name = "LblClaveSATTitulo";
            this.LblClaveSATTitulo.Size = new System.Drawing.Size(100, 18);
            this.LblClaveSATTitulo.TabIndex = 0;
            this.LblClaveSATTitulo.Text = "Clave SAT";
            //
            // LblClaveSAT
            //
            this.LblClaveSAT.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.LblClaveSAT.Location = new System.Drawing.Point(116, 24);
            this.LblClaveSAT.Name = "LblClaveSAT";
            this.LblClaveSAT.Size = new System.Drawing.Size(248, 34);
            this.LblClaveSAT.TabIndex = 1;
            this.LblClaveSAT.Text = "-";
            //
            // LblTratamientoTitulo
            //
            this.LblTratamientoTitulo.Location = new System.Drawing.Point(12, 62);
            this.LblTratamientoTitulo.Name = "LblTratamientoTitulo";
            this.LblTratamientoTitulo.Size = new System.Drawing.Size(100, 32);
            this.LblTratamientoTitulo.TabIndex = 2;
            this.LblTratamientoTitulo.Text = "Tratamiento fiscal";
            //
            // LblTratamiento
            //
            this.LblTratamiento.Location = new System.Drawing.Point(116, 62);
            this.LblTratamiento.Name = "LblTratamiento";
            this.LblTratamiento.Size = new System.Drawing.Size(248, 32);
            this.LblTratamiento.TabIndex = 3;
            this.LblTratamiento.Text = "-";
            //
            // LblImportesTitulo
            //
            this.LblImportesTitulo.Location = new System.Drawing.Point(12, 100);
            this.LblImportesTitulo.Name = "LblImportesTitulo";
            this.LblImportesTitulo.Size = new System.Drawing.Size(100, 18);
            this.LblImportesTitulo.TabIndex = 4;
            this.LblImportesTitulo.Text = "Importes";
            //
            // LblImportesFiscales
            //
            this.LblImportesFiscales.Location = new System.Drawing.Point(116, 100);
            this.LblImportesFiscales.Name = "LblImportesFiscales";
            this.LblImportesFiscales.Size = new System.Drawing.Size(248, 44);
            this.LblImportesFiscales.TabIndex = 5;
            this.LblImportesFiscales.Text = "-";
            //
            // PnlBotones
            //
            this.PnlBotones.Controls.Add(this.BtnAceptar);
            this.PnlBotones.Controls.Add(this.BtnCancelar);
            this.PnlBotones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.PnlBotones.Location = new System.Drawing.Point(0, 636);
            this.PnlBotones.Name = "PnlBotones";
            this.PnlBotones.Size = new System.Drawing.Size(820, 56);
            this.PnlBotones.TabIndex = 2;
            //
            // BtnAceptar
            //
            this.BtnAceptar.Location = new System.Drawing.Point(572, 10);
            this.BtnAceptar.Name = "BtnAceptar";
            this.BtnAceptar.Size = new System.Drawing.Size(116, 34);
            this.BtnAceptar.TabIndex = 0;
            this.BtnAceptar.Text = "Seleccionar";
            this.BtnAceptar.UseVisualStyleBackColor = true;
            this.BtnAceptar.Click += new System.EventHandler(this.BtnAceptar_Click);
            //
            // BtnCancelar
            //
            this.BtnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.BtnCancelar.Location = new System.Drawing.Point(696, 10);
            this.BtnCancelar.Name = "BtnCancelar";
            this.BtnCancelar.Size = new System.Drawing.Size(116, 34);
            this.BtnCancelar.TabIndex = 1;
            this.BtnCancelar.Text = "Cancelar";
            this.BtnCancelar.UseVisualStyleBackColor = true;
            //
            // PnlEncabezado
            //
            this.PnlEncabezado.BackColor = System.Drawing.Color.FromArgb(222, 235, 247);
            this.PnlEncabezado.Controls.Add(this.LblTituloTipo);
            this.PnlEncabezado.Controls.Add(this.LblEmpleado);
            this.PnlEncabezado.Controls.Add(this.LblPeriodo);
            this.PnlEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlEncabezado.Location = new System.Drawing.Point(0, 0);
            this.PnlEncabezado.Name = "PnlEncabezado";
            this.PnlEncabezado.Size = new System.Drawing.Size(820, 70);
            this.PnlEncabezado.TabIndex = 3;
            this.PnlEncabezado.TabStop = false;
            //
            // LblTituloTipo
            //
            this.LblTituloTipo.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.LblTituloTipo.Location = new System.Drawing.Point(16, 6);
            this.LblTituloTipo.Name = "LblTituloTipo";
            this.LblTituloTipo.Size = new System.Drawing.Size(788, 28);
            this.LblTituloTipo.TabIndex = 0;
            this.LblTituloTipo.Text = "Agregar percepción";
            //
            // LblEmpleado
            //
            this.LblEmpleado.Location = new System.Drawing.Point(16, 34);
            this.LblEmpleado.Name = "LblEmpleado";
            this.LblEmpleado.Size = new System.Drawing.Size(788, 18);
            this.LblEmpleado.TabIndex = 1;
            this.LblEmpleado.Text = "Trabajador";
            //
            // LblPeriodo
            //
            this.LblPeriodo.Location = new System.Drawing.Point(16, 50);
            this.LblPeriodo.Name = "LblPeriodo";
            this.LblPeriodo.Size = new System.Drawing.Size(788, 18);
            this.LblPeriodo.TabIndex = 2;
            this.LblPeriodo.Text = "Periodo";
            //
            // FrmSeleccionarConceptoSAT
            //
            this.AcceptButton = this.BtnAceptar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.BtnCancelar;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(820, 692);
            this.Controls.Add(this.TabCaptura);
            this.Controls.Add(this.PnlCaptura);
            this.Controls.Add(this.PnlBotones);
            this.Controls.Add(this.PnlEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmSeleccionarConceptoSAT";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Catálogo SAT de percepciones y deducciones";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmSeleccionarConceptoSAT_FormClosing);
            this.Load += new System.EventHandler(this.FrmSeleccionarConceptoSAT_Load);
            this.TabCaptura.ResumeLayout(false);
            this.TabCatalogo.ResumeLayout(false);
            this.TabCatalogo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvCatalogo)).EndInit();
            this.GrpRegla.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.NudFactor)).EndInit();
            this.TabLegales.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.NudCantidadLegal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DgvLegales)).EndInit();
            this.PnlCaptura.ResumeLayout(false);
            this.PnlCaptura.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NudCantidadOValor)).EndInit();
            this.GrpTimbrado.ResumeLayout(false);
            this.PnlBotones.ResumeLayout(false);
            this.PnlEncabezado.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl TabCaptura;
        private System.Windows.Forms.TabPage TabCatalogo;
        private System.Windows.Forms.TabPage TabLegales;
        private System.Windows.Forms.Label LblInstruccion;
        private System.Windows.Forms.Label LblTipoConcepto;
        private System.Windows.Forms.ComboBox CmbTipoConcepto;
        private System.Windows.Forms.Label LblBuscarConcepto;
        private System.Windows.Forms.TextBox TxtBuscarConcepto;
        private System.Windows.Forms.DataGridView DgvCatalogo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCatClave;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCatDescripcion;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCatEstado;
        private System.Windows.Forms.GroupBox GrpRegla;
        private System.Windows.Forms.Label LblFormaCalculo;
        private System.Windows.Forms.ComboBox CmbFormaCalculo;
        private System.Windows.Forms.Label LblFactor;
        private System.Windows.Forms.NumericUpDown NudFactor;
        private System.Windows.Forms.CheckBox ChkGravadoConcepto;
        private System.Windows.Forms.Label LblFormulaImporte;
        private System.Windows.Forms.ComboBox CmbFormulaImporte;
        private System.Windows.Forms.Label LblReglaEstado;
        private System.Windows.Forms.Label LblAyudaLegal;
        private System.Windows.Forms.ComboBox CmbTipoLegal;
        private System.Windows.Forms.NumericUpDown NudCantidadLegal;
        private System.Windows.Forms.Label LblUnidadLegal;
        private System.Windows.Forms.DateTimePicker DtpFechaLegal;
        private System.Windows.Forms.DataGridView DgvLegales;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLegalConcepto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLegalCantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLegalFecha;
        private System.Windows.Forms.Button BtnQuitarLegal;
        private System.Windows.Forms.Panel PnlCaptura;
        private System.Windows.Forms.Label LblCantidad;
        private System.Windows.Forms.NumericUpDown NudCantidadOValor;
        private System.Windows.Forms.Label LblImporteCalculado;
        private System.Windows.Forms.Label LblFormula;
        private System.Windows.Forms.CheckBox ChkPermanente;
        private System.Windows.Forms.Label LblObservaciones;
        private System.Windows.Forms.TextBox TxtObservaciones;
        private System.Windows.Forms.GroupBox GrpTimbrado;
        private System.Windows.Forms.Label LblClaveSATTitulo;
        private System.Windows.Forms.Label LblClaveSAT;
        private System.Windows.Forms.Label LblTratamientoTitulo;
        private System.Windows.Forms.Label LblTratamiento;
        private System.Windows.Forms.Label LblImportesTitulo;
        private System.Windows.Forms.Label LblImportesFiscales;
        private System.Windows.Forms.Panel PnlBotones;
        private System.Windows.Forms.Button BtnAceptar;
        private System.Windows.Forms.Button BtnCancelar;
        private System.Windows.Forms.Panel PnlEncabezado;
        private System.Windows.Forms.Label LblTituloTipo;
        private System.Windows.Forms.Label LblEmpleado;
        private System.Windows.Forms.Label LblPeriodo;
    }
}
