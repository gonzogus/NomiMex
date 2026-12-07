namespace NomiMex.Presentacion.Formularios
{
    partial class FrmCatSatCatalogos
    {
        /// <summary>Variable del diseñador necesaria.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Limpiar los recursos que se estén usando.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlLineaEncabezado = new System.Windows.Forms.Panel();
            this.pnlLista = new System.Windows.Forms.Panel();
            this.dgvCatalogosSat = new System.Windows.Forms.DataGridView();
            this.pnlBarra = new System.Windows.Forms.Panel();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.lblConteo = new System.Windows.Forms.Label();
            this.btnImportarExcel = new System.Windows.Forms.Button();
            this.cmbCatalogosSat = new System.Windows.Forms.ComboBox();
            this.lblCatalogo = new System.Windows.Forms.Label();
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.ofdFileDialogExcel = new System.Windows.Forms.OpenFileDialog();
            this.pnlLista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCatalogosSat)).BeginInit();
            this.pnlBarra.SuspendLayout();
            this.pnlEncabezado.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlLista
            // 
            this.pnlLista.Controls.Add(this.dgvCatalogosSat);
            this.pnlLista.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLista.Location = new System.Drawing.Point(0, 124);
            this.pnlLista.Name = "pnlLista";
            this.pnlLista.Padding = new System.Windows.Forms.Padding(18, 12, 18, 18);
            this.pnlLista.Size = new System.Drawing.Size(1050, 580);
            this.pnlLista.TabIndex = 2;
            // 
            // dgvCatalogosSat
            // 
            this.dgvCatalogosSat.AllowUserToOrderColumns = true;
            this.dgvCatalogosSat.AutoGenerateColumns = true;
            this.dgvCatalogosSat.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            this.dgvCatalogosSat.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            this.dgvCatalogosSat.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvCatalogosSat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCatalogosSat.Location = new System.Drawing.Point(18, 12);
            this.dgvCatalogosSat.MultiSelect = false;
            this.dgvCatalogosSat.Name = "dgvCatalogosSat";
            this.dgvCatalogosSat.ReadOnly = true;
            this.dgvCatalogosSat.Size = new System.Drawing.Size(1014, 550);
            this.dgvCatalogosSat.TabIndex = 0;
            this.dgvCatalogosSat.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvCatalogosSat_CellFormatting);
            this.dgvCatalogosSat.AllowUserToResizeRows = false;
            this.dgvCatalogosSat.BackgroundColor = System.Drawing.Color.White;
            this.dgvCatalogosSat.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCatalogosSat.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvCatalogosSat.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvCatalogosSat.ColumnHeadersHeight = 34;
            this.dgvCatalogosSat.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvCatalogosSat.EnableHeadersVisualStyles = false;
            this.dgvCatalogosSat.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvCatalogosSat.RowHeadersVisible = false;
            this.dgvCatalogosSat.RowTemplate.Height = 28;
            this.dgvCatalogosSat.AllowUserToAddRows = false;
            this.dgvCatalogosSat.AllowUserToDeleteRows = false;
            this.dgvCatalogosSat.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCatalogosSat.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            // 
            // pnlBarra
            // 
            this.pnlBarra.BackColor = System.Drawing.Color.White;
            this.pnlBarra.Controls.Add(this.txtBuscar);
            this.pnlBarra.Controls.Add(this.lblBuscar);
            this.pnlBarra.Controls.Add(this.lblConteo);
            this.pnlBarra.Controls.Add(this.btnImportarExcel);
            this.pnlBarra.Controls.Add(this.cmbCatalogosSat);
            this.pnlBarra.Controls.Add(this.lblCatalogo);
            this.pnlBarra.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBarra.Location = new System.Drawing.Point(0, 64);
            this.pnlBarra.Name = "pnlBarra";
            this.pnlBarra.Size = new System.Drawing.Size(1050, 60);
            this.pnlBarra.TabIndex = 1;
            // 
            // txtBuscar
            // 
            this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtBuscar.Location = new System.Drawing.Point(515, 17);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(170, 24);
            this.txtBuscar.TabIndex = 3;
            this.txtBuscar.TextChanged += new System.EventHandler(this.txtBuscar_TextChanged);
            // 
            // lblBuscar
            // 
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBuscar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblBuscar.Location = new System.Drawing.Point(460, 21);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(50, 15);
            this.lblBuscar.TabIndex = 2;
            this.lblBuscar.Text = "Buscar:";
            // 
            // lblConteo
            // 
            this.lblConteo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblConteo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblConteo.Location = new System.Drawing.Point(692, 20);
            this.lblConteo.Name = "lblConteo";
            this.lblConteo.Size = new System.Drawing.Size(110, 20);
            this.lblConteo.TabIndex = 4;
            this.lblConteo.Text = "0 registros";
            this.lblConteo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnImportarExcel
            // 
            this.btnImportarExcel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnImportarExcel.Location = new System.Drawing.Point(810, 14);
            this.btnImportarExcel.Name = "btnImportarExcel";
            this.btnImportarExcel.Size = new System.Drawing.Size(222, 33);
            this.btnImportarExcel.TabIndex = 5;
            this.btnImportarExcel.Text = "Importar Actualización (Excel)";
            this.btnImportarExcel.Click += new System.EventHandler(this.btnImportarExcel_Click);
            this.btnImportarExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnImportarExcel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnImportarExcel.FlatAppearance.BorderSize = 0;
            this.btnImportarExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImportarExcel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnImportarExcel.ForeColor = System.Drawing.Color.White;
            this.btnImportarExcel.UseVisualStyleBackColor = false;
            // 
            // cmbCatalogosSat
            // 
            this.cmbCatalogosSat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCatalogosSat.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbCatalogosSat.FormattingEnabled = true;
            this.cmbCatalogosSat.Location = new System.Drawing.Point(132, 17);
            this.cmbCatalogosSat.Name = "cmbCatalogosSat";
            this.cmbCatalogosSat.Size = new System.Drawing.Size(315, 24);
            this.cmbCatalogosSat.TabIndex = 1;
            this.cmbCatalogosSat.SelectedIndexChanged += new System.EventHandler(this.cmbCatalogosSat_SelectedIndexChanged);
            // 
            // lblCatalogo
            // 
            this.lblCatalogo.AutoSize = true;
            this.lblCatalogo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCatalogo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblCatalogo.Location = new System.Drawing.Point(18, 21);
            this.lblCatalogo.Name = "lblCatalogo";
            this.lblCatalogo.Size = new System.Drawing.Size(108, 15);
            this.lblCatalogo.TabIndex = 0;
            this.lblCatalogo.Text = "Catálogo del SAT:";
            // 
            // pnlEncabezado
            // 
            this.pnlEncabezado.Controls.Add(this.pnlLineaEncabezado);
            this.pnlEncabezado.Controls.Add(this.lblSubtitulo);
            this.pnlEncabezado.Controls.Add(this.lblTitulo);
            this.pnlEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEncabezado.Location = new System.Drawing.Point(0, 0);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.Padding = new System.Windows.Forms.Padding(18, 0, 18, 0);
            this.pnlEncabezado.TabIndex = 0;
            this.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.pnlEncabezado.Size = new System.Drawing.Size(1050, 64);
            this.pnlLineaEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.pnlLineaEncabezado.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlLineaEncabezado.Location = new System.Drawing.Point(0, 61);
            this.pnlLineaEncabezado.Name = "pnlLineaEncabezado";
            this.pnlLineaEncabezado.Size = new System.Drawing.Size(1050, 3);
            this.pnlLineaEncabezado.TabIndex = 2;
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(430, 15);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Importe catálogos SAT de nómina y catálogos CFDI compatibles (.xls o .xlsx).";
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(21, 38);
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(168, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Catálogos del SAT";
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(20, 8);
            // 
            // ofdFileDialogExcel
            // 
            this.ofdFileDialogExcel.Filter = "Archivos de Excel del SAT (*.xls;*.xlsx)|*.xls;*.xlsx";
            this.ofdFileDialogExcel.Title = "Seleccione el archivo de Excel publicado por el SAT";
            // 
            // FrmCatSatCatalogos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1050, 704);
            this.Controls.Add(this.pnlLista);
            this.Controls.Add(this.pnlBarra);
            this.Controls.Add(this.pnlEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmCatSatCatalogos";
            this.Text = "Catálogos del SAT";
            this.Load += new System.EventHandler(this.FrmCatSatCatalogos_Load);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FrmCatSatCatalogos_FormClosed);
            this.pnlLista.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCatalogosSat)).EndInit();
            this.pnlBarra.ResumeLayout(false);
            this.pnlBarra.PerformLayout();
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlLista;
        private System.Windows.Forms.DataGridView dgvCatalogosSat;
        private System.Windows.Forms.Panel pnlBarra;
        private System.Windows.Forms.Label lblCatalogo;
        private System.Windows.Forms.ComboBox cmbCatalogosSat;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Button btnImportarExcel;
        private System.Windows.Forms.Label lblConteo;
        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.OpenFileDialog ofdFileDialogExcel;
        private System.Windows.Forms.Panel pnlLineaEncabezado;
    }
}
