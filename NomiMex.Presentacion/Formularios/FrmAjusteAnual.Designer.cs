namespace NomiMex.Presentacion.Formularios
{
    partial class FrmAjusteAnual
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
            this.lblEncabezado = new System.Windows.Forms.Label();
            this.lblAyuda = new System.Windows.Forms.Label();
            this.pnlFiltros = new System.Windows.Forms.FlowLayoutPanel();
            this.lblEjercicio = new System.Windows.Forms.Label();
            this.nudEjercicio = new System.Windows.Forms.NumericUpDown();
            this.btnConsultar = new System.Windows.Forms.Button();
            this.lblPeriodo = new System.Windows.Forms.Label();
            this.cmbPeriodo = new System.Windows.Forms.ComboBox();
            this.pnlAcciones = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnAplicar = new System.Windows.Forms.Button();
            this.btnRetirar = new System.Windows.Forms.Button();
            this.btnExportar = new System.Windows.Forms.Button();
            this.dgvAjuste = new System.Windows.Forms.DataGridView();
            this.colSeleccionado = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colNumero = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIngreso = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBaja = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMeses = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIngresos = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBaseGravada = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIsrAnual = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIsrRetenido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubsidio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colACargo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAFavor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTotales = new System.Windows.Forms.Label();
            this.pnlFiltros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudEjercicio)).BeginInit();
            this.pnlAcciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAjuste)).BeginInit();
            this.SuspendLayout();
            // 
            // lblEncabezado
            // 
            this.lblEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEncabezado.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.lblEncabezado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.lblEncabezado.Location = new System.Drawing.Point(12, 12);
            this.lblEncabezado.Name = "lblEncabezado";
            this.lblEncabezado.Size = new System.Drawing.Size(1176, 30);
            this.lblEncabezado.TabIndex = 0;
            this.lblEncabezado.Text = "Ajuste anual de ISR";
            // 
            // lblAyuda
            // 
            this.lblAyuda.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAyuda.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblAyuda.Location = new System.Drawing.Point(12, 42);
            this.lblAyuda.Name = "lblAyuda";
            this.lblAyuda.Size = new System.Drawing.Size(1176, 38);
            this.lblAyuda.TabIndex = 1;
            this.lblAyuda.Text = "Art. 97 LISR: con los acumulados de los periodos cerrados se calcula el ISR del año con la tarifa anual. La diferencia a cargo se retiene " +
    "(deducción 101) y el saldo a favor se compensa (otro pago 004) en un periodo del año siguiente. Las reglas salen de las fórmulas AJUSTE_ANUAL_* e ISR_ANUAL.";
            // 
            // pnlFiltros
            // 
            this.pnlFiltros.AutoSize = true;
            this.pnlFiltros.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlFiltros.Controls.Add(this.lblEjercicio);
            this.pnlFiltros.Controls.Add(this.nudEjercicio);
            this.pnlFiltros.Controls.Add(this.btnConsultar);
            this.pnlFiltros.Controls.Add(this.lblPeriodo);
            this.pnlFiltros.Controls.Add(this.cmbPeriodo);
            this.pnlFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltros.Location = new System.Drawing.Point(12, 80);
            this.pnlFiltros.Name = "pnlFiltros";
            this.pnlFiltros.Size = new System.Drawing.Size(1176, 36);
            this.pnlFiltros.TabIndex = 2;
            // 
            // lblEjercicio
            // 
            this.lblEjercicio.AutoSize = true;
            this.lblEjercicio.Margin = new System.Windows.Forms.Padding(3, 9, 3, 0);
            this.lblEjercicio.Name = "lblEjercicio";
            this.lblEjercicio.Size = new System.Drawing.Size(55, 15);
            this.lblEjercicio.TabIndex = 0;
            this.lblEjercicio.Text = "Ejercicio:";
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
            this.btnConsultar.UseVisualStyleBackColor = true;
            this.btnConsultar.Click += new System.EventHandler(this.btnConsultar_Click);
            // 
            // lblPeriodo
            // 
            this.lblPeriodo.AutoSize = true;
            this.lblPeriodo.Margin = new System.Windows.Forms.Padding(18, 9, 3, 0);
            this.lblPeriodo.Name = "lblPeriodo";
            this.lblPeriodo.Size = new System.Drawing.Size(121, 15);
            this.lblPeriodo.TabIndex = 3;
            this.lblPeriodo.Text = "Periodo de aplicación:";
            // 
            // cmbPeriodo
            // 
            this.cmbPeriodo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPeriodo.FormattingEnabled = true;
            this.cmbPeriodo.Margin = new System.Windows.Forms.Padding(3, 5, 3, 3);
            this.cmbPeriodo.Name = "cmbPeriodo";
            this.cmbPeriodo.Size = new System.Drawing.Size(420, 23);
            this.cmbPeriodo.TabIndex = 4;
            // 
            // pnlAcciones
            // 
            this.pnlAcciones.AutoSize = true;
            this.pnlAcciones.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlAcciones.Controls.Add(this.btnCalcular);
            this.pnlAcciones.Controls.Add(this.btnAplicar);
            this.pnlAcciones.Controls.Add(this.btnRetirar);
            this.pnlAcciones.Controls.Add(this.btnExportar);
            this.pnlAcciones.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAcciones.Location = new System.Drawing.Point(12, 116);
            this.pnlAcciones.Name = "pnlAcciones";
            this.pnlAcciones.Size = new System.Drawing.Size(1176, 36);
            this.pnlAcciones.TabIndex = 3;
            // 
            // btnCalcular
            // 
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(160, 30);
            this.btnCalcular.TabIndex = 0;
            this.btnCalcular.Text = "1. Calcular y guardar";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // btnAplicar
            // 
            this.btnAplicar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.btnAplicar.FlatAppearance.BorderSize = 0;
            this.btnAplicar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAplicar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAplicar.ForeColor = System.Drawing.Color.White;
            this.btnAplicar.Name = "btnAplicar";
            this.btnAplicar.Size = new System.Drawing.Size(170, 30);
            this.btnAplicar.TabIndex = 1;
            this.btnAplicar.Text = "2. Aplicar en nómina";
            this.btnAplicar.UseVisualStyleBackColor = false;
            this.btnAplicar.Click += new System.EventHandler(this.btnAplicar_Click);
            // 
            // btnRetirar
            // 
            this.btnRetirar.Name = "btnRetirar";
            this.btnRetirar.Size = new System.Drawing.Size(150, 30);
            this.btnRetirar.TabIndex = 2;
            this.btnRetirar.Text = "Retirar del periodo";
            this.btnRetirar.UseVisualStyleBackColor = true;
            this.btnRetirar.Click += new System.EventHandler(this.btnRetirar_Click);
            // 
            // btnExportar
            // 
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.Size = new System.Drawing.Size(130, 30);
            this.btnExportar.TabIndex = 3;
            this.btnExportar.Text = "Exportar a Excel";
            this.btnExportar.UseVisualStyleBackColor = true;
            this.btnExportar.Click += new System.EventHandler(this.btnExportar_Click);
            // 
            // dgvAjuste
            // 
            this.dgvAjuste.AllowUserToAddRows = false;
            this.dgvAjuste.AllowUserToDeleteRows = false;
            this.dgvAjuste.AllowUserToResizeRows = false;
            this.dgvAjuste.AutoGenerateColumns = false;
            this.dgvAjuste.BackgroundColor = System.Drawing.Color.White;
            this.dgvAjuste.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAjuste.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSeleccionado, this.colNumero, this.colNombre, this.colIngreso, this.colBaja, this.colMeses, this.colIngresos,
            this.colBaseGravada, this.colIsrAnual, this.colIsrRetenido, this.colSubsidio, this.colACargo, this.colAFavor, this.colEstado});
            this.dgvAjuste.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAjuste.Location = new System.Drawing.Point(12, 152);
            this.dgvAjuste.Name = "dgvAjuste";
            this.dgvAjuste.RowHeadersVisible = false;
            this.dgvAjuste.RowTemplate.Height = 26;
            this.dgvAjuste.Size = new System.Drawing.Size(1176, 446);
            this.dgvAjuste.TabIndex = 4;
            this.dgvAjuste.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvAjuste_CellFormatting);
            this.dgvAjuste.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvAjuste_CurrentCellDirtyStateChanged);
            // 
            // estilos de columnas
            // 
            estiloImporte.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloImporte.Format = "N2";
            estiloFecha.Format = "dd/MM/yyyy";
            estiloNumero.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloNumero.Format = "N0";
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
            this.colNombre.Width = 210;
            // 
            // colIngreso
            // 
            this.colIngreso.DataPropertyName = "FechaIngreso";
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
            // colMeses
            // 
            this.colMeses.DataPropertyName = "MesesAcumulados";
            this.colMeses.DefaultCellStyle = estiloNumero;
            this.colMeses.HeaderText = "Meses";
            this.colMeses.Name = "colMeses";
            this.colMeses.ReadOnly = true;
            this.colMeses.Width = 55;
            // 
            // colIngresos
            // 
            this.colIngresos.DataPropertyName = "IngresosAnuales";
            this.colIngresos.DefaultCellStyle = estiloImporte;
            this.colIngresos.HeaderText = "Ingresos del año";
            this.colIngresos.Name = "colIngresos";
            this.colIngresos.ReadOnly = true;
            this.colIngresos.Width = 100;
            // 
            // colBaseGravada
            // 
            this.colBaseGravada.DataPropertyName = "BaseGravadaAnual";
            this.colBaseGravada.DefaultCellStyle = estiloImporte;
            this.colBaseGravada.HeaderText = "Gravado del año";
            this.colBaseGravada.Name = "colBaseGravada";
            this.colBaseGravada.ReadOnly = true;
            this.colBaseGravada.Width = 100;
            // 
            // colIsrAnual
            // 
            this.colIsrAnual.DataPropertyName = "IsrAnual";
            this.colIsrAnual.DefaultCellStyle = estiloImporte;
            this.colIsrAnual.HeaderText = "ISR anual";
            this.colIsrAnual.Name = "colIsrAnual";
            this.colIsrAnual.ReadOnly = true;
            this.colIsrAnual.Width = 90;
            // 
            // colIsrRetenido
            // 
            this.colIsrRetenido.DataPropertyName = "IsrRetenido";
            this.colIsrRetenido.DefaultCellStyle = estiloImporte;
            this.colIsrRetenido.HeaderText = "ISR retenido";
            this.colIsrRetenido.Name = "colIsrRetenido";
            this.colIsrRetenido.ReadOnly = true;
            this.colIsrRetenido.Width = 90;
            // 
            // colSubsidio
            // 
            this.colSubsidio.DataPropertyName = "SubsidioEntregado";
            this.colSubsidio.DefaultCellStyle = estiloImporte;
            this.colSubsidio.HeaderText = "Subsidio entregado";
            this.colSubsidio.Name = "colSubsidio";
            this.colSubsidio.ReadOnly = true;
            this.colSubsidio.Width = 90;
            // 
            // colACargo
            // 
            this.colACargo.DataPropertyName = "ACargo";
            this.colACargo.DefaultCellStyle = estiloImporte;
            this.colACargo.HeaderText = "A cargo";
            this.colACargo.Name = "colACargo";
            this.colACargo.ReadOnly = true;
            this.colACargo.Width = 90;
            // 
            // colAFavor
            // 
            this.colAFavor.DataPropertyName = "AFavor";
            this.colAFavor.DefaultCellStyle = estiloImporte;
            this.colAFavor.HeaderText = "A favor";
            this.colAFavor.Name = "colAFavor";
            this.colAFavor.ReadOnly = true;
            this.colAFavor.Width = 90;
            // 
            // colEstado
            // 
            this.colEstado.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colEstado.DataPropertyName = "Estado";
            this.colEstado.HeaderText = "Estado";
            this.colEstado.MinimumWidth = 200;
            this.colEstado.Name = "colEstado";
            this.colEstado.ReadOnly = true;
            // 
            // lblTotales
            // 
            this.lblTotales.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblTotales.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblTotales.Location = new System.Drawing.Point(12, 598);
            this.lblTotales.Name = "lblTotales";
            this.lblTotales.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.lblTotales.Size = new System.Drawing.Size(1176, 30);
            this.lblTotales.TabIndex = 5;
            // 
            // FrmAjusteAnual
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1200, 640);
            this.Controls.Add(this.dgvAjuste);
            this.Controls.Add(this.lblTotales);
            this.Controls.Add(this.pnlAcciones);
            this.Controls.Add(this.pnlFiltros);
            this.Controls.Add(this.lblAyuda);
            this.Controls.Add(this.lblEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FrmAjusteAnual";
            this.Padding = new System.Windows.Forms.Padding(12);
            this.Text = "Ajuste anual de ISR";
            this.Load += new System.EventHandler(this.FrmAjusteAnual_Load);
            this.pnlFiltros.ResumeLayout(false);
            this.pnlFiltros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudEjercicio)).EndInit();
            this.pnlAcciones.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAjuste)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblEncabezado;
        private System.Windows.Forms.Label lblAyuda;
        private System.Windows.Forms.FlowLayoutPanel pnlFiltros;
        private System.Windows.Forms.Label lblEjercicio;
        private System.Windows.Forms.NumericUpDown nudEjercicio;
        private System.Windows.Forms.Button btnConsultar;
        private System.Windows.Forms.Label lblPeriodo;
        private System.Windows.Forms.ComboBox cmbPeriodo;
        private System.Windows.Forms.FlowLayoutPanel pnlAcciones;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnAplicar;
        private System.Windows.Forms.Button btnRetirar;
        private System.Windows.Forms.Button btnExportar;
        private System.Windows.Forms.DataGridView dgvAjuste;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colSeleccionado;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNumero;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIngreso;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBaja;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMeses;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIngresos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBaseGravada;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIsrAnual;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIsrRetenido;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubsidio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colACargo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAFavor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstado;
        private System.Windows.Forms.Label lblTotales;
    }
}
