namespace NomiMex.Presentacion.Formularios
{
    partial class FrmCargaIncidencias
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
            System.Windows.Forms.DataGridViewCellStyle estiloCantidad = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloFecha = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlContenido = new System.Windows.Forms.Panel();
            this.pnlLineaEncabezado = new System.Windows.Forms.Panel();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.lblPeriodo = new System.Windows.Forms.Label();
            this.pnlAcciones = new System.Windows.Forms.FlowLayoutPanel();
            this.btnPlantilla = new System.Windows.Forms.Button();
            this.btnAbrir = new System.Windows.Forms.Button();
            this.lblArchivo = new System.Windows.Forms.Label();
            this.btnValidar = new System.Windows.Forms.Button();
            this.btnAplicar = new System.Windows.Forms.Button();
            this.dgvRenglones = new System.Windows.Forms.DataGridView();
            this.colLinea = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNumero = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmpleado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colClave = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colConcepto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMensaje = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlClaves = new System.Windows.Forms.Panel();
            this.lstClaves = new System.Windows.Forms.ListBox();
            this.lblClaves = new System.Windows.Forms.Label();
            this.lblResumen = new System.Windows.Forms.Label();
            this.pnlAcciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRenglones)).BeginInit();
            this.pnlClaves.SuspendLayout();
            this.pnlEncabezado.SuspendLayout();
            this.pnlContenido.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblPeriodo
            // 
            this.lblPeriodo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPeriodo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblPeriodo.Location = new System.Drawing.Point(12, 42);
            this.lblPeriodo.Name = "lblPeriodo";
            this.lblPeriodo.Size = new System.Drawing.Size(1076, 22);
            this.lblPeriodo.TabIndex = 0;
            // 
            // pnlAcciones
            // 
            this.pnlAcciones.AutoSize = true;
            this.pnlAcciones.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlAcciones.Controls.Add(this.btnPlantilla);
            this.pnlAcciones.Controls.Add(this.btnAbrir);
            this.pnlAcciones.Controls.Add(this.lblArchivo);
            this.pnlAcciones.Controls.Add(this.btnValidar);
            this.pnlAcciones.Controls.Add(this.btnAplicar);
            this.pnlAcciones.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAcciones.Location = new System.Drawing.Point(12, 64);
            this.pnlAcciones.Name = "pnlAcciones";
            this.pnlAcciones.Size = new System.Drawing.Size(1076, 36);
            this.pnlAcciones.TabIndex = 1;
            // 
            // btnPlantilla
            // 
            this.btnPlantilla.Name = "btnPlantilla";
            this.btnPlantilla.Size = new System.Drawing.Size(140, 30);
            this.btnPlantilla.TabIndex = 0;
            this.btnPlantilla.Text = "Descargar plantilla";
            this.btnPlantilla.Click += new System.EventHandler(this.btnPlantilla_Click);
            this.btnPlantilla.BackColor = System.Drawing.Color.White;
            this.btnPlantilla.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPlantilla.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnPlantilla.FlatAppearance.BorderSize = 1;
            this.btnPlantilla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlantilla.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnPlantilla.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnPlantilla.UseVisualStyleBackColor = false;
            // 
            // btnAbrir
            // 
            this.btnAbrir.Name = "btnAbrir";
            this.btnAbrir.Size = new System.Drawing.Size(140, 30);
            this.btnAbrir.TabIndex = 1;
            this.btnAbrir.Text = "Abrir archivo...";
            this.btnAbrir.Click += new System.EventHandler(this.btnAbrir_Click);
            this.btnAbrir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnAbrir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAbrir.FlatAppearance.BorderSize = 0;
            this.btnAbrir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAbrir.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnAbrir.ForeColor = System.Drawing.Color.White;
            this.btnAbrir.UseVisualStyleBackColor = false;
            // 
            // lblArchivo
            // 
            this.lblArchivo.AutoEllipsis = true;
            this.lblArchivo.Margin = new System.Windows.Forms.Padding(6, 9, 6, 0);
            this.lblArchivo.Name = "lblArchivo";
            this.lblArchivo.Size = new System.Drawing.Size(320, 20);
            this.lblArchivo.TabIndex = 2;
            this.lblArchivo.Text = "(sin archivo)";
            // 
            // btnValidar
            // 
            this.btnValidar.Enabled = false;
            this.btnValidar.Name = "btnValidar";
            this.btnValidar.Size = new System.Drawing.Size(120, 30);
            this.btnValidar.TabIndex = 3;
            this.btnValidar.Text = "Validar de nuevo";
            this.btnValidar.Click += new System.EventHandler(this.btnValidar_Click);
            this.btnValidar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnValidar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnValidar.FlatAppearance.BorderSize = 0;
            this.btnValidar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnValidar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnValidar.ForeColor = System.Drawing.Color.White;
            this.btnValidar.UseVisualStyleBackColor = false;
            // 
            // btnAplicar
            // 
            this.btnAplicar.Enabled = false;
            this.btnAplicar.Name = "btnAplicar";
            this.btnAplicar.Size = new System.Drawing.Size(150, 30);
            this.btnAplicar.TabIndex = 4;
            this.btnAplicar.Text = "Aplicar renglones listos";
            this.btnAplicar.Click += new System.EventHandler(this.btnAplicar_Click);
            this.btnAplicar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.btnAplicar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAplicar.FlatAppearance.BorderSize = 0;
            this.btnAplicar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAplicar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAplicar.ForeColor = System.Drawing.Color.White;
            this.btnAplicar.UseVisualStyleBackColor = false;
            // 
            // dgvRenglones
            // 
            this.dgvRenglones.AutoGenerateColumns = false;
            this.dgvRenglones.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRenglones.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLinea, this.colNumero, this.colEmpleado, this.colTipo, this.colClave, this.colConcepto, this.colFecha,
            this.colCantidad, this.colEstado, this.colMensaje});
            this.dgvRenglones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRenglones.Name = "dgvRenglones";
            this.dgvRenglones.ReadOnly = true;
            this.dgvRenglones.TabIndex = 2;
            this.dgvRenglones.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvRenglones_CellFormatting);
            this.dgvRenglones.AllowUserToResizeRows = false;
            this.dgvRenglones.BackgroundColor = System.Drawing.Color.White;
            this.dgvRenglones.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRenglones.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvRenglones.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvRenglones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRenglones.EnableHeadersVisualStyles = false;
            this.dgvRenglones.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvRenglones.RowHeadersVisible = false;
            this.dgvRenglones.RowTemplate.Height = 28;
            this.dgvRenglones.AllowUserToAddRows = false;
            this.dgvRenglones.AllowUserToDeleteRows = false;
            this.dgvRenglones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRenglones.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvRenglones.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvRenglones.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvRenglones.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvRenglones.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvRenglones.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvRenglones.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dgvRenglones.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvRenglones.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.dgvRenglones.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvRenglones.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            // 
            // columnas de renglones
            // 
            this.colLinea.DataPropertyName = "Linea";
            this.colLinea.FillWeight = 30F;
            this.colLinea.HeaderText = "Línea";
            this.colLinea.Name = "colLinea";
            this.colNumero.DataPropertyName = "NumeroEmpleado";
            this.colNumero.FillWeight = 45F;
            this.colNumero.HeaderText = "No.";
            this.colNumero.Name = "colNumero";
            this.colEmpleado.DataPropertyName = "NombreEmpleado";
            this.colEmpleado.FillWeight = 130F;
            this.colEmpleado.HeaderText = "Trabajador";
            this.colEmpleado.Name = "colEmpleado";
            this.colTipo.DataPropertyName = "Tipo";
            this.colTipo.FillWeight = 30F;
            this.colTipo.HeaderText = "Tipo";
            this.colTipo.Name = "colTipo";
            this.colClave.DataPropertyName = "Clave";
            this.colClave.FillWeight = 40F;
            this.colClave.HeaderText = "Clave";
            this.colClave.Name = "colClave";
            this.colConcepto.DataPropertyName = "Concepto";
            this.colConcepto.FillWeight = 120F;
            this.colConcepto.HeaderText = "Concepto";
            this.colConcepto.Name = "colConcepto";
            estiloFecha.Format = "dd/MM/yyyy";
            this.colFecha.DataPropertyName = "Fecha";
            estiloFecha.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colFecha.DefaultCellStyle = estiloFecha;
            this.colFecha.FillWeight = 60F;
            this.colFecha.HeaderText = "Fecha";
            this.colFecha.Name = "colFecha";
            estiloCantidad.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloCantidad.Format = "N2";
            this.colCantidad.DataPropertyName = "Cantidad";
            this.colCantidad.DefaultCellStyle = estiloCantidad;
            this.colCantidad.FillWeight = 50F;
            this.colCantidad.HeaderText = "Cantidad";
            this.colCantidad.Name = "colCantidad";
            this.colEstado.DataPropertyName = "Estado";
            this.colEstado.FillWeight = 55F;
            this.colEstado.HeaderText = "Estado";
            this.colEstado.Name = "colEstado";
            this.colMensaje.DataPropertyName = "Mensaje";
            this.colMensaje.FillWeight = 220F;
            this.colMensaje.HeaderText = "Resultado";
            this.colMensaje.Name = "colMensaje";
            // 
            // pnlClaves
            // 
            this.pnlClaves.Controls.Add(this.lstClaves);
            this.pnlClaves.Controls.Add(this.lblClaves);
            this.pnlClaves.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlClaves.Location = new System.Drawing.Point(778, 100);
            this.pnlClaves.Name = "pnlClaves";
            this.pnlClaves.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.pnlClaves.Size = new System.Drawing.Size(310, 498);
            this.pnlClaves.TabIndex = 3;
            // 
            // lstClaves
            // 
            this.lstClaves.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstClaves.IntegralHeight = false;
            this.lstClaves.Name = "lstClaves";
            this.lstClaves.TabIndex = 1;
            // 
            // lblClaves
            // 
            this.lblClaves.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblClaves.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblClaves.Name = "lblClaves";
            this.lblClaves.Size = new System.Drawing.Size(302, 22);
            this.lblClaves.TabIndex = 0;
            this.lblClaves.Text = "Claves disponibles: Tipo · Clave · Concepto";
            // 
            // lblResumen
            // 
            this.lblResumen.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblResumen.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblResumen.Name = "lblResumen";
            this.lblResumen.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.lblResumen.Size = new System.Drawing.Size(1076, 30);
            this.lblResumen.TabIndex = 4;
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
            this.pnlEncabezado.Size = new System.Drawing.Size(1100, 64);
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
            this.lblTitulo.Text = "Carga masiva de incidencias";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(21, 38);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Importación masiva de incidencias desde Excel o CSV con validación por renglón antes de aplicar.";
            // 
            // pnlLineaEncabezado
            // 
            this.pnlLineaEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.pnlLineaEncabezado.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlLineaEncabezado.Location = new System.Drawing.Point(0, 61);
            this.pnlLineaEncabezado.Name = "pnlLineaEncabezado";
            this.pnlLineaEncabezado.Size = new System.Drawing.Size(1100, 3);
            this.pnlLineaEncabezado.TabIndex = 2;
            // 
            // pnlContenido
            // 
            this.pnlContenido.Controls.Add(this.dgvRenglones);
            this.pnlContenido.Controls.Add(this.pnlClaves);
            this.pnlContenido.Controls.Add(this.lblResumen);
            this.pnlContenido.Controls.Add(this.pnlAcciones);
            this.pnlContenido.Controls.Add(this.lblPeriodo);
            this.pnlContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContenido.Location = new System.Drawing.Point(0, 64);
            this.pnlContenido.Name = "pnlContenido";
            this.pnlContenido.Padding = new System.Windows.Forms.Padding(12);
            this.pnlContenido.Size = new System.Drawing.Size(1100, 610);
            this.pnlContenido.TabIndex = 1;
            // 
            // FrmCargaIncidencias
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1100, 674);
            this.Controls.Add(this.pnlContenido);
            this.Controls.Add(this.pnlEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(900, 480);
            this.Name = "FrmCargaIncidencias";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Carga masiva de incidencias";
            this.Load += new System.EventHandler(this.FrmCargaIncidencias_Load);
            this.pnlAcciones.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRenglones)).EndInit();
            this.pnlClaves.ResumeLayout(false);
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.pnlContenido.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblPeriodo;
        private System.Windows.Forms.FlowLayoutPanel pnlAcciones;
        private System.Windows.Forms.Button btnPlantilla;
        private System.Windows.Forms.Button btnAbrir;
        private System.Windows.Forms.Label lblArchivo;
        private System.Windows.Forms.Button btnValidar;
        private System.Windows.Forms.Button btnAplicar;
        private System.Windows.Forms.DataGridView dgvRenglones;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLinea;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNumero;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmpleado;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colClave;
        private System.Windows.Forms.DataGridViewTextBoxColumn colConcepto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstado;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMensaje;
        private System.Windows.Forms.Panel pnlClaves;
        private System.Windows.Forms.ListBox lstClaves;
        private System.Windows.Forms.Label lblClaves;
        private System.Windows.Forms.Label lblResumen;
        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Panel pnlLineaEncabezado;
        private System.Windows.Forms.Panel pnlContenido;
    }
}
