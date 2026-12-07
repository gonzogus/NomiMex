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
            this.lblEncabezado = new System.Windows.Forms.Label();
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
            this.SuspendLayout();
            // 
            // lblEncabezado
            // 
            this.lblEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEncabezado.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.lblEncabezado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.lblEncabezado.Location = new System.Drawing.Point(12, 12);
            this.lblEncabezado.Name = "lblEncabezado";
            this.lblEncabezado.Size = new System.Drawing.Size(1076, 30);
            this.lblEncabezado.TabIndex = 0;
            this.lblEncabezado.Text = "Carga masiva de incidencias";
            // 
            // lblPeriodo
            // 
            this.lblPeriodo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPeriodo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblPeriodo.Location = new System.Drawing.Point(12, 42);
            this.lblPeriodo.Name = "lblPeriodo";
            this.lblPeriodo.Size = new System.Drawing.Size(1076, 22);
            this.lblPeriodo.TabIndex = 1;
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
            this.pnlAcciones.TabIndex = 2;
            // 
            // btnPlantilla
            // 
            this.btnPlantilla.Name = "btnPlantilla";
            this.btnPlantilla.Size = new System.Drawing.Size(140, 30);
            this.btnPlantilla.TabIndex = 0;
            this.btnPlantilla.Text = "Descargar plantilla";
            this.btnPlantilla.UseVisualStyleBackColor = true;
            this.btnPlantilla.Click += new System.EventHandler(this.btnPlantilla_Click);
            // 
            // btnAbrir
            // 
            this.btnAbrir.Name = "btnAbrir";
            this.btnAbrir.Size = new System.Drawing.Size(140, 30);
            this.btnAbrir.TabIndex = 1;
            this.btnAbrir.Text = "Abrir archivo...";
            this.btnAbrir.UseVisualStyleBackColor = true;
            this.btnAbrir.Click += new System.EventHandler(this.btnAbrir_Click);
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
            this.btnValidar.UseVisualStyleBackColor = true;
            this.btnValidar.Click += new System.EventHandler(this.btnValidar_Click);
            // 
            // btnAplicar
            // 
            this.btnAplicar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.btnAplicar.Enabled = false;
            this.btnAplicar.FlatAppearance.BorderSize = 0;
            this.btnAplicar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAplicar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAplicar.ForeColor = System.Drawing.Color.White;
            this.btnAplicar.Name = "btnAplicar";
            this.btnAplicar.Size = new System.Drawing.Size(150, 30);
            this.btnAplicar.TabIndex = 4;
            this.btnAplicar.Text = "Aplicar renglones listos";
            this.btnAplicar.UseVisualStyleBackColor = false;
            this.btnAplicar.Click += new System.EventHandler(this.btnAplicar_Click);
            // 
            // dgvRenglones
            // 
            this.dgvRenglones.AllowUserToAddRows = false;
            this.dgvRenglones.AllowUserToDeleteRows = false;
            this.dgvRenglones.AutoGenerateColumns = false;
            this.dgvRenglones.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRenglones.BackgroundColor = System.Drawing.Color.White;
            this.dgvRenglones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRenglones.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLinea, this.colNumero, this.colEmpleado, this.colTipo, this.colClave, this.colConcepto, this.colFecha,
            this.colCantidad, this.colEstado, this.colMensaje});
            this.dgvRenglones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRenglones.Name = "dgvRenglones";
            this.dgvRenglones.ReadOnly = true;
            this.dgvRenglones.RowHeadersVisible = false;
            this.dgvRenglones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRenglones.TabIndex = 3;
            this.dgvRenglones.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvRenglones_CellFormatting);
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
            this.pnlClaves.TabIndex = 4;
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
            this.lblClaves.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblClaves.Name = "lblClaves";
            this.lblClaves.Size = new System.Drawing.Size(302, 22);
            this.lblClaves.TabIndex = 0;
            this.lblClaves.Text = "Claves disponibles: Tipo · Clave · Concepto";
            // 
            // lblResumen
            // 
            this.lblResumen.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblResumen.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblResumen.Name = "lblResumen";
            this.lblResumen.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.lblResumen.Size = new System.Drawing.Size(1076, 30);
            this.lblResumen.TabIndex = 5;
            // 
            // FrmCargaIncidencias
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1100, 640);
            this.Controls.Add(this.dgvRenglones);
            this.Controls.Add(this.pnlClaves);
            this.Controls.Add(this.lblResumen);
            this.Controls.Add(this.pnlAcciones);
            this.Controls.Add(this.lblPeriodo);
            this.Controls.Add(this.lblEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(900, 480);
            this.Name = "FrmCargaIncidencias";
            this.Padding = new System.Windows.Forms.Padding(12);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Carga masiva de incidencias";
            this.Load += new System.EventHandler(this.FrmCargaIncidencias_Load);
            this.pnlAcciones.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRenglones)).EndInit();
            this.pnlClaves.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblEncabezado;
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
    }
}
