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
            this.lblEncabezado = new System.Windows.Forms.Label();
            this.pnlFiltros = new System.Windows.Forms.FlowLayoutPanel();
            this.lblPeriodo = new System.Windows.Forms.Label();
            this.cmbPeriodo = new System.Windows.Forms.ComboBox();
            this.lblBanco = new System.Windows.Forms.Label();
            this.cmbBancoEmisor = new System.Windows.Forms.ComboBox();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.splitContenedor = new System.Windows.Forms.SplitContainer();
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
            ((System.ComponentModel.ISupportInitialize)(this.splitContenedor)).BeginInit();
            this.splitContenedor.Panel1.SuspendLayout();
            this.splitContenedor.Panel2.SuspendLayout();
            this.splitContenedor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVistaPrevia)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLotes)).BeginInit();
            this.pnlAccionesLote.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblEncabezado
            // 
            this.lblEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEncabezado.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.lblEncabezado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.lblEncabezado.Location = new System.Drawing.Point(12, 12);
            this.lblEncabezado.Name = "lblEncabezado";
            this.lblEncabezado.Size = new System.Drawing.Size(1036, 32);
            this.lblEncabezado.TabIndex = 0;
            this.lblEncabezado.Text = "Dispersión bancaria de nómina";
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
            this.pnlFiltros.TabIndex = 1;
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
            this.btnActualizar.UseVisualStyleBackColor = true;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // splitContenedor
            // 
            this.splitContenedor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContenedor.Location = new System.Drawing.Point(12, 80);
            this.splitContenedor.Name = "splitContenedor";
            this.splitContenedor.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.splitContenedor.Panel1.Controls.Add(this.dgvVistaPrevia);
            this.splitContenedor.Panel1.Controls.Add(this.lblResumen);
            this.splitContenedor.Panel1.Controls.Add(this.lblVistaPrevia);
            this.splitContenedor.Panel2.Controls.Add(this.dgvLotes);
            this.splitContenedor.Panel2.Controls.Add(this.pnlAccionesLote);
            this.splitContenedor.Size = new System.Drawing.Size(1036, 568);
            this.splitContenedor.SplitterDistance = 330;
            this.splitContenedor.TabIndex = 2;
            // 
            // dgvVistaPrevia
            // 
            this.dgvVistaPrevia.AllowUserToAddRows = false;
            this.dgvVistaPrevia.AllowUserToDeleteRows = false;
            this.dgvVistaPrevia.AutoGenerateColumns = false;
            this.dgvVistaPrevia.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVistaPrevia.BackgroundColor = System.Drawing.Color.White;
            this.dgvVistaPrevia.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVistaPrevia.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNumero, this.colTrabajador, this.colRfc, this.colBanco, this.colClabe, this.colFormaPago, this.colNeto, this.colMotivo});
            this.dgvVistaPrevia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvVistaPrevia.Name = "dgvVistaPrevia";
            this.dgvVistaPrevia.ReadOnly = true;
            this.dgvVistaPrevia.RowHeadersVisible = false;
            this.dgvVistaPrevia.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvVistaPrevia.TabIndex = 1;
            this.dgvVistaPrevia.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvVistaPrevia_CellFormatting);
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
            this.lblResumen.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblResumen.Name = "lblResumen";
            this.lblResumen.Size = new System.Drawing.Size(1036, 26);
            this.lblResumen.TabIndex = 2;
            this.lblResumen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblVistaPrevia
            // 
            this.lblVistaPrevia.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblVistaPrevia.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblVistaPrevia.Name = "lblVistaPrevia";
            this.lblVistaPrevia.Size = new System.Drawing.Size(1036, 24);
            this.lblVistaPrevia.TabIndex = 0;
            this.lblVistaPrevia.Text = "Vista previa (recibos del periodo; los renglones con motivo quedan fuera del lote)";
            this.lblVistaPrevia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvLotes
            // 
            this.dgvLotes.AllowUserToAddRows = false;
            this.dgvLotes.AllowUserToDeleteRows = false;
            this.dgvLotes.AutoGenerateColumns = false;
            this.dgvLotes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLotes.BackgroundColor = System.Drawing.Color.White;
            this.dgvLotes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLotes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLoteId, this.colLoteFecha, this.colLoteBanco, this.colLoteRegistros, this.colLoteMonto, this.colLoteArchivo, this.colLoteEstatus});
            this.dgvLotes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLotes.MultiSelect = false;
            this.dgvLotes.Name = "dgvLotes";
            this.dgvLotes.ReadOnly = true;
            this.dgvLotes.RowHeadersVisible = false;
            this.dgvLotes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLotes.TabIndex = 1;
            this.dgvLotes.SelectionChanged += new System.EventHandler(this.dgvLotes_SelectionChanged);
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
            this.lblLotes.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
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
            this.btnGenerar.UseVisualStyleBackColor = true;
            this.btnGenerar.Click += new System.EventHandler(this.btnGenerar_Click);
            // 
            // btnExportar
            // 
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.Size = new System.Drawing.Size(130, 30);
            this.btnExportar.TabIndex = 1;
            this.btnExportar.Text = "Exportar layout";
            this.btnExportar.UseVisualStyleBackColor = true;
            this.btnExportar.Click += new System.EventHandler(this.btnExportar_Click);
            // 
            // btnEnviado
            // 
            this.btnEnviado.Name = "btnEnviado";
            this.btnEnviado.Size = new System.Drawing.Size(130, 30);
            this.btnEnviado.TabIndex = 2;
            this.btnEnviado.Text = "Marcar enviado";
            this.btnEnviado.UseVisualStyleBackColor = true;
            this.btnEnviado.Click += new System.EventHandler(this.btnEnviado_Click);
            // 
            // btnAplicado
            // 
            this.btnAplicado.Name = "btnAplicado";
            this.btnAplicado.Size = new System.Drawing.Size(130, 30);
            this.btnAplicado.TabIndex = 3;
            this.btnAplicado.Text = "Marcar aplicado";
            this.btnAplicado.UseVisualStyleBackColor = true;
            this.btnAplicado.Click += new System.EventHandler(this.btnAplicado_Click);
            // 
            // btnCancelarLote
            // 
            this.btnCancelarLote.Name = "btnCancelarLote";
            this.btnCancelarLote.Size = new System.Drawing.Size(120, 30);
            this.btnCancelarLote.TabIndex = 4;
            this.btnCancelarLote.Text = "Cancelar lote";
            this.btnCancelarLote.UseVisualStyleBackColor = true;
            this.btnCancelarLote.Click += new System.EventHandler(this.btnCancelarLote_Click);
            // 
            // FrmDispersion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1060, 660);
            this.Controls.Add(this.splitContenedor);
            this.Controls.Add(this.pnlFiltros);
            this.Controls.Add(this.lblEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FrmDispersion";
            this.Padding = new System.Windows.Forms.Padding(12);
            this.Text = "Dispersión bancaria";
            this.Load += new System.EventHandler(this.FrmDispersion_Load);
            this.pnlFiltros.ResumeLayout(false);
            this.pnlFiltros.PerformLayout();
            this.splitContenedor.Panel1.ResumeLayout(false);
            this.splitContenedor.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContenedor)).EndInit();
            this.splitContenedor.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvVistaPrevia)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLotes)).EndInit();
            this.pnlAccionesLote.ResumeLayout(false);
            this.pnlAccionesLote.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblEncabezado;
        private System.Windows.Forms.FlowLayoutPanel pnlFiltros;
        private System.Windows.Forms.Label lblPeriodo;
        private System.Windows.Forms.ComboBox cmbPeriodo;
        private System.Windows.Forms.Label lblBanco;
        private System.Windows.Forms.ComboBox cmbBancoEmisor;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.SplitContainer splitContenedor;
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
    }
}
