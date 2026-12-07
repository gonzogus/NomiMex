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
            this.PnlLista = new System.Windows.Forms.Panel();
            this.DgvCatalogosSat = new System.Windows.Forms.DataGridView();
            this.PnlBarra = new System.Windows.Forms.Panel();
            this.TxtBuscar = new System.Windows.Forms.TextBox();
            this.LblBuscar = new System.Windows.Forms.Label();
            this.LblConteo = new System.Windows.Forms.Label();
            this.BtnImportarExcel = new System.Windows.Forms.Button();
            this.CmbCatalogosSat = new System.Windows.Forms.ComboBox();
            this.LblCatalogo = new System.Windows.Forms.Label();
            this.PnlEncabezado = new System.Windows.Forms.Panel();
            this.LblSubtitulo = new System.Windows.Forms.Label();
            this.LblTitulo = new System.Windows.Forms.Label();
            this.openFileDialogExcel = new System.Windows.Forms.OpenFileDialog();
            this.PnlLista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvCatalogosSat)).BeginInit();
            this.PnlBarra.SuspendLayout();
            this.PnlEncabezado.SuspendLayout();
            this.SuspendLayout();
            // 
            // PnlLista
            // 
            this.PnlLista.Controls.Add(this.DgvCatalogosSat);
            this.PnlLista.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PnlLista.Location = new System.Drawing.Point(0, 124);
            this.PnlLista.Name = "PnlLista";
            this.PnlLista.Padding = new System.Windows.Forms.Padding(18, 12, 18, 18);
            this.PnlLista.Size = new System.Drawing.Size(1050, 580);
            this.PnlLista.TabIndex = 2;
            // 
            // DgvCatalogosSat
            // 
            this.DgvCatalogosSat.AllowUserToAddRows = false;
            this.DgvCatalogosSat.AllowUserToDeleteRows = false;
            this.DgvCatalogosSat.AllowUserToOrderColumns = true;
            this.DgvCatalogosSat.AllowUserToResizeRows = false;
            this.DgvCatalogosSat.AutoGenerateColumns = true;
            this.DgvCatalogosSat.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DgvCatalogosSat.BackgroundColor = System.Drawing.Color.White;
            this.DgvCatalogosSat.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.DgvCatalogosSat.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DgvCatalogosSat.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.DgvCatalogosSat.ColumnHeadersHeight = 34;
            this.DgvCatalogosSat.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DgvCatalogosSat.DefaultCellStyle = dataGridViewCellStyle2;
            this.DgvCatalogosSat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DgvCatalogosSat.EnableHeadersVisualStyles = false;
            this.DgvCatalogosSat.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.DgvCatalogosSat.Location = new System.Drawing.Point(18, 12);
            this.DgvCatalogosSat.MultiSelect = false;
            this.DgvCatalogosSat.Name = "DgvCatalogosSat";
            this.DgvCatalogosSat.ReadOnly = true;
            this.DgvCatalogosSat.RowHeadersVisible = false;
            this.DgvCatalogosSat.RowTemplate.Height = 28;
            this.DgvCatalogosSat.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DgvCatalogosSat.Size = new System.Drawing.Size(1014, 550);
            this.DgvCatalogosSat.TabIndex = 0;
            this.DgvCatalogosSat.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.DgvCatalogosSat_CellFormatting);
            // 
            // PnlBarra
            // 
            this.PnlBarra.BackColor = System.Drawing.Color.White;
            this.PnlBarra.Controls.Add(this.TxtBuscar);
            this.PnlBarra.Controls.Add(this.LblBuscar);
            this.PnlBarra.Controls.Add(this.LblConteo);
            this.PnlBarra.Controls.Add(this.BtnImportarExcel);
            this.PnlBarra.Controls.Add(this.CmbCatalogosSat);
            this.PnlBarra.Controls.Add(this.LblCatalogo);
            this.PnlBarra.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlBarra.Location = new System.Drawing.Point(0, 64);
            this.PnlBarra.Name = "PnlBarra";
            this.PnlBarra.Size = new System.Drawing.Size(1050, 60);
            this.PnlBarra.TabIndex = 1;
            // 
            // TxtBuscar
            // 
            this.TxtBuscar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.TxtBuscar.Location = new System.Drawing.Point(515, 17);
            this.TxtBuscar.Name = "TxtBuscar";
            this.TxtBuscar.Size = new System.Drawing.Size(170, 24);
            this.TxtBuscar.TabIndex = 3;
            this.TxtBuscar.TextChanged += new System.EventHandler(this.TxtBuscar_TextChanged);
            // 
            // LblBuscar
            // 
            this.LblBuscar.AutoSize = true;
            this.LblBuscar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.LblBuscar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.LblBuscar.Location = new System.Drawing.Point(460, 21);
            this.LblBuscar.Name = "LblBuscar";
            this.LblBuscar.Size = new System.Drawing.Size(50, 15);
            this.LblBuscar.TabIndex = 2;
            this.LblBuscar.Text = "Buscar:";
            // 
            // LblConteo
            // 
            this.LblConteo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.LblConteo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.LblConteo.Location = new System.Drawing.Point(692, 20);
            this.LblConteo.Name = "LblConteo";
            this.LblConteo.Size = new System.Drawing.Size(110, 20);
            this.LblConteo.TabIndex = 4;
            this.LblConteo.Text = "0 registros";
            this.LblConteo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // BtnImportarExcel
            // 
            this.BtnImportarExcel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.BtnImportarExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.BtnImportarExcel.FlatAppearance.BorderSize = 0;
            this.BtnImportarExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnImportarExcel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.BtnImportarExcel.ForeColor = System.Drawing.Color.White;
            this.BtnImportarExcel.Location = new System.Drawing.Point(810, 14);
            this.BtnImportarExcel.Name = "BtnImportarExcel";
            this.BtnImportarExcel.Size = new System.Drawing.Size(222, 33);
            this.BtnImportarExcel.TabIndex = 5;
            this.BtnImportarExcel.Text = "Importar Actualización (Excel)";
            this.BtnImportarExcel.UseVisualStyleBackColor = false;
            this.BtnImportarExcel.Click += new System.EventHandler(this.BtnImportarExcel_Click);
            // 
            // CmbCatalogosSat
            // 
            this.CmbCatalogosSat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbCatalogosSat.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.CmbCatalogosSat.FormattingEnabled = true;
            this.CmbCatalogosSat.Location = new System.Drawing.Point(132, 17);
            this.CmbCatalogosSat.Name = "CmbCatalogosSat";
            this.CmbCatalogosSat.Size = new System.Drawing.Size(315, 24);
            this.CmbCatalogosSat.TabIndex = 1;
            this.CmbCatalogosSat.SelectedIndexChanged += new System.EventHandler(this.CmbCatalogosSat_SelectedIndexChanged);
            // 
            // LblCatalogo
            // 
            this.LblCatalogo.AutoSize = true;
            this.LblCatalogo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.LblCatalogo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.LblCatalogo.Location = new System.Drawing.Point(18, 21);
            this.LblCatalogo.Name = "LblCatalogo";
            this.LblCatalogo.Size = new System.Drawing.Size(108, 15);
            this.LblCatalogo.TabIndex = 0;
            this.LblCatalogo.Text = "Catálogo del SAT:";
            // 
            // PnlEncabezado
            // 
            this.PnlEncabezado.BackColor = System.Drawing.Color.White;
            this.PnlEncabezado.Controls.Add(this.LblSubtitulo);
            this.PnlEncabezado.Controls.Add(this.LblTitulo);
            this.PnlEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlEncabezado.Location = new System.Drawing.Point(0, 0);
            this.PnlEncabezado.Name = "PnlEncabezado";
            this.PnlEncabezado.Padding = new System.Windows.Forms.Padding(18, 0, 18, 0);
            this.PnlEncabezado.Size = new System.Drawing.Size(1050, 64);
            this.PnlEncabezado.TabIndex = 0;
            // 
            // LblSubtitulo
            // 
            this.LblSubtitulo.AutoSize = true;
            this.LblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.LblSubtitulo.Location = new System.Drawing.Point(20, 38);
            this.LblSubtitulo.Name = "LblSubtitulo";
            this.LblSubtitulo.Size = new System.Drawing.Size(430, 15);
            this.LblSubtitulo.TabIndex = 1;
            this.LblSubtitulo.Text = "Importe catálogos SAT de nómina y catálogos CFDI compatibles (.xls o .xlsx).";
            // 
            // LblTitulo
            // 
            this.LblTitulo.AutoSize = true;
            this.LblTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.LblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.LblTitulo.Location = new System.Drawing.Point(18, 10);
            this.LblTitulo.Name = "LblTitulo";
            this.LblTitulo.Size = new System.Drawing.Size(168, 25);
            this.LblTitulo.TabIndex = 0;
            this.LblTitulo.Text = "Catálogos del SAT";
            // 
            // openFileDialogExcel
            // 
            this.openFileDialogExcel.Filter = "Archivos de Excel del SAT (*.xls;*.xlsx)|*.xls;*.xlsx";
            this.openFileDialogExcel.Title = "Seleccione el archivo de Excel publicado por el SAT";
            // 
            // FrmCatSatCatalogos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1050, 704);
            this.Controls.Add(this.PnlLista);
            this.Controls.Add(this.PnlBarra);
            this.Controls.Add(this.PnlEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmCatSatCatalogos";
            this.Text = "Catálogos del SAT";
            this.Load += new System.EventHandler(this.FrmCatSatCatalogos_Load);
            this.PnlLista.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DgvCatalogosSat)).EndInit();
            this.PnlBarra.ResumeLayout(false);
            this.PnlBarra.PerformLayout();
            this.PnlEncabezado.ResumeLayout(false);
            this.PnlEncabezado.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel PnlLista;
        private System.Windows.Forms.DataGridView DgvCatalogosSat;
        private System.Windows.Forms.Panel PnlBarra;
        private System.Windows.Forms.Label LblCatalogo;
        private System.Windows.Forms.ComboBox CmbCatalogosSat;
        private System.Windows.Forms.Label LblBuscar;
        private System.Windows.Forms.TextBox TxtBuscar;
        private System.Windows.Forms.Button BtnImportarExcel;
        private System.Windows.Forms.Label LblConteo;
        private System.Windows.Forms.Panel PnlEncabezado;
        private System.Windows.Forms.Label LblTitulo;
        private System.Windows.Forms.Label LblSubtitulo;
        private System.Windows.Forms.OpenFileDialog openFileDialogExcel;
    }
}
