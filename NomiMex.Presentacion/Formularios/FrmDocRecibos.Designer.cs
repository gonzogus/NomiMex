namespace NomiMex.Presentacion.Formularios
{
    partial class FrmDocRecibos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmDocRecibos));
            this.DgvRecibos = new System.Windows.Forms.DataGridView();
            this.PnlDetalle = new System.Windows.Forms.Panel();
            this.DgvDetalle = new System.Windows.Forms.DataGridView();
            this.LblDatosRecibo = new System.Windows.Forms.Label();
            this.LblDetalleTitulo = new System.Windows.Forms.Label();
            this.PnlFiltros = new System.Windows.Forms.Panel();
            this.LblTotales = new System.Windows.Forms.Label();
            this.TxtBuscar = new System.Windows.Forms.TextBox();
            this.LblBuscar = new System.Windows.Forms.Label();
            this.BtnImprimir = new System.Windows.Forms.Button();
            this.BtnVistaPrevia = new System.Windows.Forms.Button();
            this.CmbPeriodo = new System.Windows.Forms.ComboBox();
            this.LblPeriodo = new System.Windows.Forms.Label();
            this.CmbTipoPeriodo = new System.Windows.Forms.ComboBox();
            this.LblTipoPeriodo = new System.Windows.Forms.Label();
            this.LblEmpresaActual = new System.Windows.Forms.Label();
            this.LblEmpresa = new System.Windows.Forms.Label();
            this.PnlEncabezado = new System.Windows.Forms.Panel();
            this.LblSubtitulo = new System.Windows.Forms.Label();
            this.LblTitulo = new System.Windows.Forms.Label();
            this.prnRecibo = new System.Drawing.Printing.PrintDocument();
            this.ppdRecibo = new System.Windows.Forms.PrintPreviewDialog();
            this.pdgRecibo = new System.Windows.Forms.PrintDialog();
            ((System.ComponentModel.ISupportInitialize)(this.DgvRecibos)).BeginInit();
            this.PnlDetalle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvDetalle)).BeginInit();
            this.PnlFiltros.SuspendLayout();
            this.PnlEncabezado.SuspendLayout();
            this.SuspendLayout();
            // 
            // DgvRecibos
            // 
            this.DgvRecibos.AllowUserToAddRows = false;
            this.DgvRecibos.AllowUserToDeleteRows = false;
            this.DgvRecibos.AllowUserToResizeRows = false;
            this.DgvRecibos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DgvRecibos.BackgroundColor = System.Drawing.Color.White;
            this.DgvRecibos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.DgvRecibos.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DgvRecibos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.DgvRecibos.ColumnHeadersHeight = 34;
            this.DgvRecibos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DgvRecibos.DefaultCellStyle = dataGridViewCellStyle2;
            this.DgvRecibos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DgvRecibos.EnableHeadersVisualStyles = false;
            this.DgvRecibos.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.DgvRecibos.Location = new System.Drawing.Point(0, 176);
            this.DgvRecibos.MultiSelect = false;
            this.DgvRecibos.Name = "DgvRecibos";
            this.DgvRecibos.ReadOnly = true;
            this.DgvRecibos.RowHeadersVisible = false;
            this.DgvRecibos.RowTemplate.Height = 28;
            this.DgvRecibos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DgvRecibos.Size = new System.Drawing.Size(620, 528);
            this.DgvRecibos.TabIndex = 0;
            this.DgvRecibos.SelectionChanged += new System.EventHandler(this.DgvRecibos_SelectionChanged);
            // 
            // PnlDetalle
            // 
            this.PnlDetalle.BackColor = System.Drawing.Color.White;
            this.PnlDetalle.Controls.Add(this.DgvDetalle);
            this.PnlDetalle.Controls.Add(this.LblDatosRecibo);
            this.PnlDetalle.Controls.Add(this.LblDetalleTitulo);
            this.PnlDetalle.Dock = System.Windows.Forms.DockStyle.Right;
            this.PnlDetalle.Location = new System.Drawing.Point(620, 176);
            this.PnlDetalle.Name = "PnlDetalle";
            this.PnlDetalle.Padding = new System.Windows.Forms.Padding(12);
            this.PnlDetalle.Size = new System.Drawing.Size(430, 528);
            this.PnlDetalle.TabIndex = 1;
            // 
            // DgvDetalle
            // 
            this.DgvDetalle.AllowUserToAddRows = false;
            this.DgvDetalle.AllowUserToDeleteRows = false;
            this.DgvDetalle.AllowUserToResizeRows = false;
            this.DgvDetalle.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DgvDetalle.BackgroundColor = System.Drawing.Color.White;
            this.DgvDetalle.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.DgvDetalle.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.DgvDetalle.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.DgvDetalle.ColumnHeadersHeight = 30;
            this.DgvDetalle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DgvDetalle.DefaultCellStyle = dataGridViewCellStyle3;
            this.DgvDetalle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DgvDetalle.EnableHeadersVisualStyles = false;
            this.DgvDetalle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.DgvDetalle.Location = new System.Drawing.Point(12, 110);
            this.DgvDetalle.MultiSelect = false;
            this.DgvDetalle.Name = "DgvDetalle";
            this.DgvDetalle.ReadOnly = true;
            this.DgvDetalle.RowHeadersVisible = false;
            this.DgvDetalle.RowTemplate.Height = 26;
            this.DgvDetalle.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DgvDetalle.Size = new System.Drawing.Size(406, 406);
            this.DgvDetalle.TabIndex = 2;
            // 
            // LblDatosRecibo
            // 
            this.LblDatosRecibo.Dock = System.Windows.Forms.DockStyle.Top;
            this.LblDatosRecibo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.LblDatosRecibo.Location = new System.Drawing.Point(12, 40);
            this.LblDatosRecibo.Name = "LblDatosRecibo";
            this.LblDatosRecibo.Size = new System.Drawing.Size(406, 70);
            this.LblDatosRecibo.TabIndex = 1;
            this.LblDatosRecibo.Text = "Seleccione un recibo para ver su detalle.";
            // 
            // LblDetalleTitulo
            // 
            this.LblDetalleTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.LblDetalleTitulo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.LblDetalleTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.LblDetalleTitulo.Location = new System.Drawing.Point(12, 12);
            this.LblDetalleTitulo.Name = "LblDetalleTitulo";
            this.LblDetalleTitulo.Size = new System.Drawing.Size(406, 28);
            this.LblDetalleTitulo.TabIndex = 0;
            this.LblDetalleTitulo.Text = "Detalle del recibo";
            // 
            // PnlFiltros
            // 
            this.PnlFiltros.BackColor = System.Drawing.Color.White;
            this.PnlFiltros.Controls.Add(this.LblTotales);
            this.PnlFiltros.Controls.Add(this.TxtBuscar);
            this.PnlFiltros.Controls.Add(this.LblBuscar);
            this.PnlFiltros.Controls.Add(this.BtnImprimir);
            this.PnlFiltros.Controls.Add(this.BtnVistaPrevia);
            this.PnlFiltros.Controls.Add(this.CmbPeriodo);
            this.PnlFiltros.Controls.Add(this.LblPeriodo);
            this.PnlFiltros.Controls.Add(this.CmbTipoPeriodo);
            this.PnlFiltros.Controls.Add(this.LblTipoPeriodo);
            this.PnlFiltros.Controls.Add(this.LblEmpresaActual);
            this.PnlFiltros.Controls.Add(this.LblEmpresa);
            this.PnlFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlFiltros.Location = new System.Drawing.Point(0, 64);
            this.PnlFiltros.Name = "PnlFiltros";
            this.PnlFiltros.Size = new System.Drawing.Size(1050, 112);
            this.PnlFiltros.TabIndex = 2;
            // 
            // LblTotales
            // 
            this.LblTotales.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.LblTotales.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.LblTotales.Location = new System.Drawing.Point(400, 76);
            this.LblTotales.Name = "LblTotales";
            this.LblTotales.Size = new System.Drawing.Size(494, 20);
            this.LblTotales.TabIndex = 8;
            this.LblTotales.Text = "0 recibo(s)";
            this.LblTotales.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // TxtBuscar
            // 
            this.TxtBuscar.Location = new System.Drawing.Point(80, 74);
            this.TxtBuscar.Name = "TxtBuscar";
            this.TxtBuscar.Size = new System.Drawing.Size(300, 23);
            this.TxtBuscar.TabIndex = 5;
            this.TxtBuscar.TextChanged += new System.EventHandler(this.TxtBuscar_TextChanged);
            // 
            // LblBuscar
            // 
            this.LblBuscar.AutoSize = true;
            this.LblBuscar.Location = new System.Drawing.Point(20, 77);
            this.LblBuscar.Name = "LblBuscar";
            this.LblBuscar.Size = new System.Drawing.Size(45, 15);
            this.LblBuscar.TabIndex = 4;
            this.LblBuscar.Text = "Buscar:";
            // 
            // BtnImprimir
            // 
            this.BtnImprimir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.BtnImprimir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.BtnImprimir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnImprimir.FlatAppearance.BorderSize = 0;
            this.BtnImprimir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnImprimir.ForeColor = System.Drawing.Color.White;
            this.BtnImprimir.Location = new System.Drawing.Point(900, 62);
            this.BtnImprimir.Name = "BtnImprimir";
            this.BtnImprimir.Size = new System.Drawing.Size(130, 36);
            this.BtnImprimir.TabIndex = 7;
            this.BtnImprimir.Text = "Imprimir";
            this.BtnImprimir.UseVisualStyleBackColor = false;
            this.BtnImprimir.Click += new System.EventHandler(this.BtnImprimir_Click);
            // 
            // BtnVistaPrevia
            // 
            this.BtnVistaPrevia.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.BtnVistaPrevia.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.BtnVistaPrevia.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnVistaPrevia.FlatAppearance.BorderSize = 0;
            this.BtnVistaPrevia.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnVistaPrevia.ForeColor = System.Drawing.Color.White;
            this.BtnVistaPrevia.Location = new System.Drawing.Point(830, 14);
            this.BtnVistaPrevia.Name = "BtnVistaPrevia";
            this.BtnVistaPrevia.Size = new System.Drawing.Size(200, 40);
            this.BtnVistaPrevia.TabIndex = 6;
            this.BtnVistaPrevia.Text = "Vista previa del recibo";
            this.BtnVistaPrevia.UseVisualStyleBackColor = false;
            this.BtnVistaPrevia.Click += new System.EventHandler(this.BtnVistaPrevia_Click);
            // 
            // CmbPeriodo
            // 
            this.CmbPeriodo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbPeriodo.DropDownWidth = 420;
            this.CmbPeriodo.FormattingEnabled = true;
            this.CmbPeriodo.Location = new System.Drawing.Point(500, 32);
            this.CmbPeriodo.Name = "CmbPeriodo";
            this.CmbPeriodo.Size = new System.Drawing.Size(300, 23);
            this.CmbPeriodo.TabIndex = 3;
            this.CmbPeriodo.SelectedIndexChanged += new System.EventHandler(this.CmbPeriodo_SelectedIndexChanged);
            // 
            // LblPeriodo
            // 
            this.LblPeriodo.AutoSize = true;
            this.LblPeriodo.Location = new System.Drawing.Point(500, 10);
            this.LblPeriodo.Name = "LblPeriodo";
            this.LblPeriodo.Size = new System.Drawing.Size(166, 15);
            this.LblPeriodo.TabIndex = 2;
            this.LblPeriodo.Text = "Periodo de pago (con recibos)";
            // 
            // CmbTipoPeriodo
            // 
            this.CmbTipoPeriodo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbTipoPeriodo.FormattingEnabled = true;
            this.CmbTipoPeriodo.Location = new System.Drawing.Point(300, 32);
            this.CmbTipoPeriodo.Name = "CmbTipoPeriodo";
            this.CmbTipoPeriodo.Size = new System.Drawing.Size(180, 23);
            this.CmbTipoPeriodo.TabIndex = 7;
            this.CmbTipoPeriodo.SelectedIndexChanged += new System.EventHandler(this.CmbTipoPeriodo_SelectedIndexChanged);
            // 
            // LblTipoPeriodo
            // 
            this.LblTipoPeriodo.AutoSize = true;
            this.LblTipoPeriodo.Location = new System.Drawing.Point(300, 10);
            this.LblTipoPeriodo.Name = "LblTipoPeriodo";
            this.LblTipoPeriodo.Size = new System.Drawing.Size(73, 15);
            this.LblTipoPeriodo.TabIndex = 6;
            this.LblTipoPeriodo.Text = "Periodicidad";
            // 
            // LblEmpresaActual
            // 
            this.LblEmpresaActual.AutoEllipsis = true;
            this.LblEmpresaActual.Location = new System.Drawing.Point(20, 32);
            this.LblEmpresaActual.Name = "LblEmpresaActual";
            this.LblEmpresaActual.Size = new System.Drawing.Size(260, 23);
            // 
            // LblEmpresa
            // 
            this.LblEmpresa.AutoSize = true;
            this.LblEmpresa.Location = new System.Drawing.Point(20, 10);
            this.LblEmpresa.Name = "LblEmpresa";
            this.LblEmpresa.Size = new System.Drawing.Size(52, 15);
            this.LblEmpresa.TabIndex = 0;
            this.LblEmpresa.Text = "Empresa";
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
            this.LblSubtitulo.Size = new System.Drawing.Size(390, 15);
            this.LblSubtitulo.TabIndex = 1;
            this.LblSubtitulo.Text = "Consulta de recibos generados por periodo, con vista previa e impresión.";
            // 
            // LblTitulo
            // 
            this.LblTitulo.AutoSize = true;
            this.LblTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.LblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.LblTitulo.Location = new System.Drawing.Point(20, 8);
            this.LblTitulo.Name = "LblTitulo";
            this.LblTitulo.Size = new System.Drawing.Size(173, 25);
            this.LblTitulo.TabIndex = 0;
            this.LblTitulo.Text = "Recibos de nómina";
            // 
            // prnRecibo
            // 
            this.prnRecibo.DocumentName = "Recibo de nómina";
            this.prnRecibo.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
            // 
            // ppdRecibo
            // 
            this.ppdRecibo.AutoScrollMargin = new System.Drawing.Size(0, 0);
            this.ppdRecibo.AutoScrollMinSize = new System.Drawing.Size(0, 0);
            this.ppdRecibo.ClientSize = new System.Drawing.Size(900, 700);
            this.ppdRecibo.Document = this.prnRecibo;
            this.ppdRecibo.Enabled = true;
            this.ppdRecibo.Icon = ((System.Drawing.Icon)(resources.GetObject("ppdRecibo.Icon")));
            this.ppdRecibo.Name = "ppdRecibo";
            this.ppdRecibo.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.ppdRecibo.Text = "Vista previa del recibo de nómina";
            this.ppdRecibo.Visible = false;
            // 
            // pdgRecibo
            // 
            this.pdgRecibo.Document = this.prnRecibo;
            this.pdgRecibo.UseEXDialog = true;
            // 
            // FrmDocRecibos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1050, 704);
            this.Controls.Add(this.DgvRecibos);
            this.Controls.Add(this.PnlDetalle);
            this.Controls.Add(this.PnlFiltros);
            this.Controls.Add(this.PnlEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmDocRecibos";
            this.Text = "Recibos de nómina";
            this.Load += new System.EventHandler(this.FrmDocRecibos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DgvRecibos)).EndInit();
            this.PnlDetalle.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DgvDetalle)).EndInit();
            this.PnlFiltros.ResumeLayout(false);
            this.PnlFiltros.PerformLayout();
            this.PnlEncabezado.ResumeLayout(false);
            this.PnlEncabezado.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView DgvRecibos;
        private System.Windows.Forms.Panel PnlDetalle;
        private System.Windows.Forms.DataGridView DgvDetalle;
        private System.Windows.Forms.Label LblDatosRecibo;
        private System.Windows.Forms.Label LblDetalleTitulo;
        private System.Windows.Forms.Panel PnlFiltros;
        private System.Windows.Forms.Label LblTotales;
        private System.Windows.Forms.TextBox TxtBuscar;
        private System.Windows.Forms.Label LblBuscar;
        private System.Windows.Forms.Button BtnImprimir;
        private System.Windows.Forms.Button BtnVistaPrevia;
        private System.Windows.Forms.ComboBox CmbPeriodo;
        private System.Windows.Forms.Label LblPeriodo;
        private System.Windows.Forms.ComboBox CmbTipoPeriodo;
        private System.Windows.Forms.Label LblTipoPeriodo;
        private System.Windows.Forms.Label LblEmpresaActual;
        private System.Windows.Forms.Label LblEmpresa;
        private System.Windows.Forms.Panel PnlEncabezado;
        private System.Windows.Forms.Label LblSubtitulo;
        private System.Windows.Forms.Label LblTitulo;
        private System.Drawing.Printing.PrintDocument prnRecibo;
        private System.Windows.Forms.PrintPreviewDialog ppdRecibo;
        private System.Windows.Forms.PrintDialog pdgRecibo;
    }
}
