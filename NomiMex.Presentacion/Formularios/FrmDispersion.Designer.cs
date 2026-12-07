namespace NomiMex.Presentacion.Formularios
{
    partial class FrmDispersion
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
            System.Windows.Forms.DataGridViewCellStyle estiloMoneda = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloMonedaLote = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlContenido = new System.Windows.Forms.Panel();
            this.pnlLineaEncabezado = new System.Windows.Forms.Panel();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.pnlFiltros = new System.Windows.Forms.FlowLayoutPanel();
            this.lblPeriodo = new System.Windows.Forms.Label();
            this.cmbPeriodo = new System.Windows.Forms.ComboBox();
            this.lblBanco = new System.Windows.Forms.Label();
            this.cmbBancoEmisor = new System.Windows.Forms.ComboBox();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.splContenedor = new System.Windows.Forms.SplitContainer();
            this.dgvVistaPrevia = new System.Windows.Forms.DataGridView();
            this.colNumero = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrabajador = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRfc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBanco = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colClabe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFormaPago = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNeto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMotivo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblResumen = new System.Windows.Forms.Label();
            this.lblVistaPrevia = new System.Windows.Forms.Label();
            this.dgvLotes = new System.Windows.Forms.DataGridView();
            this.colLoteId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoteFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoteBanco = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoteRegistros = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoteMonto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoteArchivo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoteEstatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlAccionesLote = new System.Windows.Forms.FlowLayoutPanel();
            this.lblLotes = new System.Windows.Forms.Label();
            this.btnGenerar = new System.Windows.Forms.Button();
            this.btnExportar = new System.Windows.Forms.Button();
            this.btnEnviado = new System.Windows.Forms.Button();
            this.btnAplicado = new System.Windows.Forms.Button();
            this.btnCancelarLote = new System.Windows.Forms.Button();
            this.pnlFiltros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splContenedor)).BeginInit();
            this.splContenedor.Panel1.SuspendLayout();
            this.splContenedor.Panel2.SuspendLayout();
            this.splContenedor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVistaPrevia)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLotes)).BeginInit();
            this.pnlAccionesLote.SuspendLayout();
            this.pnlEncabezado.SuspendLayout();
            this.pnlContenido.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlFiltros
            // 
            this.pnlFiltros.Controls.Add(this.lblPeriodo);
            this.pnlFiltros.Controls.Add(this.cmbPeriodo);
            this.pnlFiltros.Controls.Add(this.lblBanco);
            this.pnlFiltros.Controls.Add(this.cmbBancoEmisor);
            this.pnlFiltros.Controls.Add(this.btnActualizar);
            this.pnlFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltros.Location = new System.Drawing.Point(12, 44);
            this.pnlFiltros.Name = "pnlFiltros";
            this.pnlFiltros.Size = new System.Drawing.Size(1036, 36);
            this.pnlFiltros.TabIndex = 0;
            // 
            // lblPeriodo
            // 
            this.lblPeriodo.AutoSize = true;
            this.lblPeriodo.Margin = new System.Windows.Forms.Padding(3, 8, 3, 0);
            this.lblPeriodo.Name = "lblPeriodo";
            this.lblPeriodo.Text = "Periodo:";
            // 
            // cmbPeriodo
            // 
            this.cmbPeriodo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPeriodo.Margin = new System.Windows.Forms.Padding(3, 4, 12, 3);
            this.cmbPeriodo.Name = "cmbPeriodo";
            this.cmbPeriodo.Size = new System.Drawing.Size(380, 23);
            this.cmbPeriodo.TabIndex = 0;
            this.cmbPeriodo.SelectedIndexChanged += new System.EventHandler(this.CambiarPeriodo);
            // 
            // lblBanco
            // 
            this.lblBanco.AutoSize = true;
            this.lblBanco.Margin = new System.Windows.Forms.Padding(3, 8, 3, 0);
            this.lblBanco.Name = "lblBanco";
            this.lblBanco.Text = "Banco emisor:";
            // 
            // cmbBancoEmisor
            // 
            this.cmbBancoEmisor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBancoEmisor.Margin = new System.Windows.Forms.Padding(3, 4, 12, 3);
            this.cmbBancoEmisor.Name = "cmbBancoEmisor";
            this.cmbBancoEmisor.Size = new System.Drawing.Size(260, 23);
            this.cmbBancoEmisor.TabIndex = 1;
            // 
            // btnActualizar
            // 
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(100, 28);
            this.btnActualizar.TabIndex = 2;
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            this.btnActualizar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnActualizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnActualizar.FlatAppearance.BorderSize = 0;
            this.btnActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActualizar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnActualizar.ForeColor = System.Drawing.Color.White;
            this.btnActualizar.UseVisualStyleBackColor = false;
            // 
            // splContenedor
            // 
            this.splContenedor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splContenedor.Location = new System.Drawing.Point(12, 80);
            this.splContenedor.Name = "splContenedor";
            this.splContenedor.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.splContenedor.Panel1.Controls.Add(this.dgvVistaPrevia);
            this.splContenedor.Panel1.Controls.Add(this.lblResumen);
            this.splContenedor.Panel1.Controls.Add(this.lblVistaPrevia);
            this.splContenedor.Panel2.Controls.Add(this.dgvLotes);
            this.splContenedor.Panel2.Controls.Add(this.pnlAccionesLote);
            this.splContenedor.Size = new System.Drawing.Size(1036, 568);
            this.splContenedor.SplitterDistance = 330;
            this.splContenedor.TabIndex = 1;
            // 
            // dgvVistaPrevia
            // 
            this.dgvVistaPrevia.AutoGenerateColumns = false;
            this.dgvVistaPrevia.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVistaPrevia.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNumero, this.colTrabajador, this.colRfc, this.colBanco, this.colClabe, this.colFormaPago, this.colNeto, this.colMotivo});
            this.dgvVistaPrevia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvVistaPrevia.Name = "dgvVistaPrevia";
            this.dgvVistaPrevia.ReadOnly = true;
            this.dgvVistaPrevia.TabIndex = 1;
            this.dgvVistaPrevia.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvVistaPrevia_CellFormatting);
            this.dgvVistaPrevia.AllowUserToResizeRows = false;
            this.dgvVistaPrevia.BackgroundColor = System.Drawing.Color.White;
            this.dgvVistaPrevia.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvVistaPrevia.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvVistaPrevia.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvVistaPrevia.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVistaPrevia.EnableHeadersVisualStyles = false;
            this.dgvVistaPrevia.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvVistaPrevia.RowHeadersVisible = false;
            this.dgvVistaPrevia.RowTemplate.Height = 28;
            this.dgvVistaPrevia.AllowUserToAddRows = false;
            this.dgvVistaPrevia.AllowUserToDeleteRows = false;
            this.dgvVistaPrevia.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvVistaPrevia.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvVistaPrevia.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvVistaPrevia.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvVistaPrevia.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvVistaPrevia.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvVistaPrevia.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvVistaPrevia.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dgvVistaPrevia.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvVistaPrevia.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.dgvVistaPrevia.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvVistaPrevia.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            // 
            // columnas de vista previa
            // 
            this.colNumero.DataPropertyName = "NumeroEmpleado";
            this.colNumero.FillWeight = 50F;
            this.colNumero.HeaderText = "No.";
            this.colNumero.Name = "colNumero";
            this.colTrabajador.DataPropertyName = "NombreEmpleado";
            this.colTrabajador.FillWeight = 180F;
            this.colTrabajador.HeaderText = "Trabajador";
            this.colTrabajador.Name = "colTrabajador";
            this.colRfc.DataPropertyName = "RFC";
            this.colRfc.FillWeight = 90F;
            this.colRfc.HeaderText = "RFC";
            this.colRfc.Name = "colRfc";
            this.colBanco.DataPropertyName = "Banco";
            this.colBanco.HeaderText = "Banco";
            this.colBanco.Name = "colBanco";
            this.colClabe.DataPropertyName = "CLABE";
            this.colClabe.FillWeight = 110F;
            this.colClabe.HeaderText = "CLABE";
            this.colClabe.Name = "colClabe";
            this.colFormaPago.DataPropertyName = "FormaPago";
            this.colFormaPago.FillWeight = 50F;
            this.colFormaPago.HeaderText = "Forma pago";
            this.colFormaPago.Name = "colFormaPago";
            estiloMoneda.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloMoneda.Format = "N2";
            this.colNeto.DataPropertyName = "NetoPagar";
            this.colNeto.DefaultCellStyle = estiloMoneda;
            this.colNeto.FillWeight = 70F;
            this.colNeto.HeaderText = "Neto";
            this.colNeto.Name = "colNeto";
            this.colMotivo.DataPropertyName = "Motivo";
            this.colMotivo.FillWeight = 170F;
            this.colMotivo.HeaderText = "Motivo de exclusión";
            this.colMotivo.Name = "colMotivo";
            // 
            // lblResumen
            // 
            this.lblResumen.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblResumen.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblResumen.Name = "lblResumen";
            this.lblResumen.Size = new System.Drawing.Size(1036, 26);
            this.lblResumen.TabIndex = 2;
            this.lblResumen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblVistaPrevia
            // 
            this.lblVistaPrevia.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblVistaPrevia.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblVistaPrevia.Name = "lblVistaPrevia";
            this.lblVistaPrevia.Size = new System.Drawing.Size(1036, 24);
            this.lblVistaPrevia.TabIndex = 0;
            this.lblVistaPrevia.Text = "Vista previa (recibos del periodo; los renglones con motivo quedan fuera del lote)";
            this.lblVistaPrevia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvLotes
            // 
            this.dgvLotes.AutoGenerateColumns = false;
            this.dgvLotes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLotes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLoteId, this.colLoteFecha, this.colLoteBanco, this.colLoteRegistros, this.colLoteMonto, this.colLoteArchivo, this.colLoteEstatus});
            this.dgvLotes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLotes.MultiSelect = false;
            this.dgvLotes.Name = "dgvLotes";
            this.dgvLotes.ReadOnly = true;
            this.dgvLotes.TabIndex = 1;
            this.dgvLotes.SelectionChanged += new System.EventHandler(this.dgvLotes_SelectionChanged);
            this.dgvLotes.AllowUserToResizeRows = false;
            this.dgvLotes.BackgroundColor = System.Drawing.Color.White;
            this.dgvLotes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvLotes.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvLotes.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvLotes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLotes.EnableHeadersVisualStyles = false;
            this.dgvLotes.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvLotes.RowHeadersVisible = false;
            this.dgvLotes.RowTemplate.Height = 28;
            this.dgvLotes.AllowUserToAddRows = false;
            this.dgvLotes.AllowUserToDeleteRows = false;
            this.dgvLotes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLotes.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvLotes.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvLotes.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvLotes.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvLotes.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvLotes.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvLotes.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dgvLotes.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvLotes.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.dgvLotes.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvLotes.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            // 
            // columnas de lotes
            // 
            this.colLoteId.DataPropertyName = "DispersionId";
            this.colLoteId.FillWeight = 40F;
            this.colLoteId.HeaderText = "Lote";
            this.colLoteId.Name = "colLoteId";
            this.colLoteFecha.DataPropertyName = "FechaGeneracion";
            this.colLoteFecha.HeaderText = "Generado";
            this.colLoteFecha.Name = "colLoteFecha";
            this.colLoteBanco.DataPropertyName = "BancoEmisor";
            this.colLoteBanco.HeaderText = "Banco emisor";
            this.colLoteBanco.Name = "colLoteBanco";
            this.colLoteRegistros.DataPropertyName = "TotalRegistros";
            this.colLoteRegistros.FillWeight = 50F;
            this.colLoteRegistros.HeaderText = "Registros";
            this.colLoteRegistros.Name = "colLoteRegistros";
            estiloMonedaLote.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloMonedaLote.Format = "N2";
            this.colLoteMonto.DataPropertyName = "MontoTotal";
            this.colLoteMonto.DefaultCellStyle = estiloMonedaLote;
            this.colLoteMonto.FillWeight = 70F;
            this.colLoteMonto.HeaderText = "Monto";
            this.colLoteMonto.Name = "colLoteMonto";
            this.colLoteArchivo.DataPropertyName = "NombreArchivo";
            this.colLoteArchivo.FillWeight = 140F;
            this.colLoteArchivo.HeaderText = "Archivo";
            this.colLoteArchivo.Name = "colLoteArchivo";
            this.colLoteEstatus.DataPropertyName = "Estatus";
            this.colLoteEstatus.FillWeight = 60F;
            this.colLoteEstatus.HeaderText = "Estatus";
            this.colLoteEstatus.Name = "colLoteEstatus";
            // 
            // pnlAccionesLote
            // 
            this.pnlAccionesLote.Controls.Add(this.lblLotes);
            this.pnlAccionesLote.Controls.Add(this.btnGenerar);
            this.pnlAccionesLote.Controls.Add(this.btnExportar);
            this.pnlAccionesLote.Controls.Add(this.btnEnviado);
            this.pnlAccionesLote.Controls.Add(this.btnAplicado);
            this.pnlAccionesLote.Controls.Add(this.btnCancelarLote);
            this.pnlAccionesLote.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAccionesLote.Name = "pnlAccionesLote";
            this.pnlAccionesLote.Size = new System.Drawing.Size(1036, 38);
            this.pnlAccionesLote.TabIndex = 0;
            // 
            // lblLotes
            // 
            this.lblLotes.AutoSize = true;
            this.lblLotes.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblLotes.Margin = new System.Windows.Forms.Padding(3, 9, 12, 0);
            this.lblLotes.Name = "lblLotes";
            this.lblLotes.Text = "Lotes del periodo";
            // 
            // btnGenerar
            // 
            this.btnGenerar.Name = "btnGenerar";
            this.btnGenerar.Size = new System.Drawing.Size(120, 30);
            this.btnGenerar.TabIndex = 0;
            this.btnGenerar.Text = "Generar lote";
            this.btnGenerar.Click += new System.EventHandler(this.btnGenerar_Click);
            this.btnGenerar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.btnGenerar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenerar.FlatAppearance.BorderSize = 0;
            this.btnGenerar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGenerar.ForeColor = System.Drawing.Color.White;
            this.btnGenerar.UseVisualStyleBackColor = false;
            // 
            // btnExportar
            // 
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.Size = new System.Drawing.Size(130, 30);
            this.btnExportar.TabIndex = 1;
            this.btnExportar.Text = "Exportar layout";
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
            // btnEnviado
            // 
            this.btnEnviado.Name = "btnEnviado";
            this.btnEnviado.Size = new System.Drawing.Size(130, 30);
            this.btnEnviado.TabIndex = 2;
            this.btnEnviado.Text = "Marcar enviado";
            this.btnEnviado.Click += new System.EventHandler(this.btnEnviado_Click);
            this.btnEnviado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnEnviado.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEnviado.FlatAppearance.BorderSize = 0;
            this.btnEnviado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnviado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnEnviado.ForeColor = System.Drawing.Color.White;
            this.btnEnviado.UseVisualStyleBackColor = false;
            // 
            // btnAplicado
            // 
            this.btnAplicado.Name = "btnAplicado";
            this.btnAplicado.Size = new System.Drawing.Size(130, 30);
            this.btnAplicado.TabIndex = 3;
            this.btnAplicado.Text = "Marcar aplicado";
            this.btnAplicado.Click += new System.EventHandler(this.btnAplicado_Click);
            this.btnAplicado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnAplicado.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAplicado.FlatAppearance.BorderSize = 0;
            this.btnAplicado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAplicado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnAplicado.ForeColor = System.Drawing.Color.White;
            this.btnAplicado.UseVisualStyleBackColor = false;
            // 
            // btnCancelarLote
            // 
            this.btnCancelarLote.Name = "btnCancelarLote";
            this.btnCancelarLote.Size = new System.Drawing.Size(120, 30);
            this.btnCancelarLote.TabIndex = 4;
            this.btnCancelarLote.Text = "Cancelar lote";
            this.btnCancelarLote.Click += new System.EventHandler(this.btnCancelarLote_Click);
            this.btnCancelarLote.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnCancelarLote.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelarLote.FlatAppearance.BorderSize = 0;
            this.btnCancelarLote.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelarLote.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCancelarLote.ForeColor = System.Drawing.Color.White;
            this.btnCancelarLote.UseVisualStyleBackColor = false;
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
            this.pnlEncabezado.Size = new System.Drawing.Size(1060, 64);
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
            this.lblTitulo.Text = "Dispersión bancaria de nómina";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(21, 38);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Lotes de dispersión y layouts bancarios con validación previa de cuentas CLABE.";
            // 
            // pnlLineaEncabezado
            // 
            this.pnlLineaEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.pnlLineaEncabezado.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlLineaEncabezado.Location = new System.Drawing.Point(0, 61);
            this.pnlLineaEncabezado.Name = "pnlLineaEncabezado";
            this.pnlLineaEncabezado.Size = new System.Drawing.Size(1060, 3);
            this.pnlLineaEncabezado.TabIndex = 2;
            // 
            // pnlContenido
            // 
            this.pnlContenido.Controls.Add(this.splContenedor);
            this.pnlContenido.Controls.Add(this.pnlFiltros);
            this.pnlContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContenido.Location = new System.Drawing.Point(0, 64);
            this.pnlContenido.Name = "pnlContenido";
            this.pnlContenido.Padding = new System.Windows.Forms.Padding(12);
            this.pnlContenido.Size = new System.Drawing.Size(1060, 628);
            this.pnlContenido.TabIndex = 1;
            // 
            // FrmDispersion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1060, 692);
            this.Controls.Add(this.pnlContenido);
            this.Controls.Add(this.pnlEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FrmDispersion";
            this.Text = "Dispersión bancaria";
            this.Load += new System.EventHandler(this.FrmDispersion_Load);
            this.pnlFiltros.ResumeLayout(false);
            this.pnlFiltros.PerformLayout();
            this.splContenedor.Panel1.ResumeLayout(false);
            this.splContenedor.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splContenedor)).EndInit();
            this.splContenedor.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvVistaPrevia)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLotes)).EndInit();
            this.pnlAccionesLote.ResumeLayout(false);
            this.pnlAccionesLote.PerformLayout();
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.pnlContenido.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel pnlFiltros;
        private System.Windows.Forms.Label lblPeriodo;
        private System.Windows.Forms.ComboBox cmbPeriodo;
        private System.Windows.Forms.Label lblBanco;
        private System.Windows.Forms.ComboBox cmbBancoEmisor;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.SplitContainer splContenedor;
        private System.Windows.Forms.DataGridView dgvVistaPrevia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNumero;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrabajador;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRfc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBanco;
        private System.Windows.Forms.DataGridViewTextBoxColumn colClabe;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFormaPago;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNeto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMotivo;
        private System.Windows.Forms.Label lblResumen;
        private System.Windows.Forms.Label lblVistaPrevia;
        private System.Windows.Forms.DataGridView dgvLotes;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoteId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoteFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoteBanco;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoteRegistros;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoteMonto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoteArchivo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoteEstatus;
        private System.Windows.Forms.FlowLayoutPanel pnlAccionesLote;
        private System.Windows.Forms.Label lblLotes;
        private System.Windows.Forms.Button btnGenerar;
        private System.Windows.Forms.Button btnExportar;
        private System.Windows.Forms.Button btnEnviado;
        private System.Windows.Forms.Button btnAplicado;
        private System.Windows.Forms.Button btnCancelarLote;
        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Panel pnlLineaEncabezado;
        private System.Windows.Forms.Panel pnlContenido;
    }
}
