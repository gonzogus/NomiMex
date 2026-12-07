namespace NomiMex.Presentacion.Formularios
{
    partial class FrmRolesPermisos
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
            this.lblEncabezado = new System.Windows.Forms.Label();
            this.lblAyuda = new System.Windows.Forms.Label();
            this.pnlAcciones = new System.Windows.Forms.FlowLayoutPanel();
            this.lblRol = new System.Windows.Forms.Label();
            this.cmbRol = new System.Windows.Forms.ComboBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnDeshacer = new System.Windows.Forms.Button();
            this.dgvPermisos = new System.Windows.Forms.DataGridView();
            this.colModulo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colConsultar = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colEscribir = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colCalcular = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colAutorizar = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.lblEstado = new System.Windows.Forms.Label();
            this.pnlAcciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPermisos)).BeginInit();
            this.SuspendLayout();
            // 
            // lblEncabezado
            // 
            this.lblEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEncabezado.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.lblEncabezado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.lblEncabezado.Location = new System.Drawing.Point(12, 12);
            this.lblEncabezado.Name = "lblEncabezado";
            this.lblEncabezado.Size = new System.Drawing.Size(876, 30);
            this.lblEncabezado.TabIndex = 0;
            this.lblEncabezado.Text = "Permisos por rol";
            // 
            // lblAyuda
            // 
            this.lblAyuda.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAyuda.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblAyuda.Location = new System.Drawing.Point(12, 42);
            this.lblAyuda.Name = "lblAyuda";
            this.lblAyuda.Size = new System.Drawing.Size(876, 38);
            this.lblAyuda.TabIndex = 1;
            this.lblAyuda.Text = "Marque lo que cada rol puede hacer en cada módulo. Cualquier acción incluye consultar el módulo. " +
    "El rol SUPERADMIN siempre tiene acceso total. El menú principal se ajusta la próxima vez que el usuario inicie sesión.";
            // 
            // pnlAcciones
            // 
            this.pnlAcciones.AutoSize = true;
            this.pnlAcciones.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlAcciones.Controls.Add(this.lblRol);
            this.pnlAcciones.Controls.Add(this.cmbRol);
            this.pnlAcciones.Controls.Add(this.btnGuardar);
            this.pnlAcciones.Controls.Add(this.btnDeshacer);
            this.pnlAcciones.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAcciones.Location = new System.Drawing.Point(12, 80);
            this.pnlAcciones.Name = "pnlAcciones";
            this.pnlAcciones.Size = new System.Drawing.Size(876, 36);
            this.pnlAcciones.TabIndex = 2;
            // 
            // lblRol
            // 
            this.lblRol.AutoSize = true;
            this.lblRol.Margin = new System.Windows.Forms.Padding(3, 9, 3, 0);
            this.lblRol.Name = "lblRol";
            this.lblRol.Size = new System.Drawing.Size(26, 15);
            this.lblRol.TabIndex = 0;
            this.lblRol.Text = "Rol:";
            // 
            // cmbRol
            // 
            this.cmbRol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRol.FormattingEnabled = true;
            this.cmbRol.Margin = new System.Windows.Forms.Padding(3, 5, 12, 3);
            this.cmbRol.Name = "cmbRol";
            this.cmbRol.Size = new System.Drawing.Size(360, 23);
            this.cmbRol.TabIndex = 1;
            this.cmbRol.SelectedIndexChanged += new System.EventHandler(this.cmbRol_SelectedIndexChanged);
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.btnGuardar.FlatAppearance.BorderSize = 0;
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(140, 30);
            this.btnGuardar.TabIndex = 2;
            this.btnGuardar.Text = "Guardar permisos";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnDeshacer
            // 
            this.btnDeshacer.Name = "btnDeshacer";
            this.btnDeshacer.Size = new System.Drawing.Size(130, 30);
            this.btnDeshacer.TabIndex = 3;
            this.btnDeshacer.Text = "Deshacer cambios";
            this.btnDeshacer.UseVisualStyleBackColor = true;
            this.btnDeshacer.Click += new System.EventHandler(this.btnDeshacer_Click);
            // 
            // dgvPermisos
            // 
            this.dgvPermisos.AllowUserToAddRows = false;
            this.dgvPermisos.AllowUserToDeleteRows = false;
            this.dgvPermisos.AllowUserToResizeRows = false;
            this.dgvPermisos.AutoGenerateColumns = false;
            this.dgvPermisos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPermisos.BackgroundColor = System.Drawing.Color.White;
            this.dgvPermisos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPermisos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colModulo, this.colConsultar, this.colEscribir, this.colCalcular, this.colAutorizar});
            this.dgvPermisos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPermisos.Location = new System.Drawing.Point(12, 116);
            this.dgvPermisos.MultiSelect = false;
            this.dgvPermisos.Name = "dgvPermisos";
            this.dgvPermisos.RowHeadersVisible = false;
            this.dgvPermisos.RowTemplate.Height = 28;
            this.dgvPermisos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvPermisos.Size = new System.Drawing.Size(876, 442);
            this.dgvPermisos.TabIndex = 3;
            this.dgvPermisos.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPermisos_CellValueChanged);
            this.dgvPermisos.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvPermisos_CurrentCellDirtyStateChanged);
            // 
            // colModulo
            // 
            this.colModulo.DataPropertyName = "Descripcion";
            this.colModulo.FillWeight = 260F;
            this.colModulo.HeaderText = "Módulo";
            this.colModulo.Name = "colModulo";
            this.colModulo.ReadOnly = true;
            // 
            // colConsultar
            // 
            this.colConsultar.DataPropertyName = "Consultar";
            this.colConsultar.FillWeight = 60F;
            this.colConsultar.HeaderText = "Consultar";
            this.colConsultar.Name = "colConsultar";
            // 
            // colEscribir
            // 
            this.colEscribir.DataPropertyName = "Escribir";
            this.colEscribir.FillWeight = 60F;
            this.colEscribir.HeaderText = "Capturar y modificar";
            this.colEscribir.Name = "colEscribir";
            // 
            // colCalcular
            // 
            this.colCalcular.DataPropertyName = "Calcular";
            this.colCalcular.FillWeight = 60F;
            this.colCalcular.HeaderText = "Calcular";
            this.colCalcular.Name = "colCalcular";
            // 
            // colAutorizar
            // 
            this.colAutorizar.DataPropertyName = "Autorizar";
            this.colAutorizar.FillWeight = 60F;
            this.colAutorizar.HeaderText = "Autorizar y cerrar";
            this.colAutorizar.Name = "colAutorizar";
            // 
            // lblEstado
            // 
            this.lblEstado.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblEstado.Location = new System.Drawing.Point(12, 558);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.lblEstado.Size = new System.Drawing.Size(876, 30);
            this.lblEstado.TabIndex = 4;
            // 
            // FrmRolesPermisos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.dgvPermisos);
            this.Controls.Add(this.lblEstado);
            this.Controls.Add(this.pnlAcciones);
            this.Controls.Add(this.lblAyuda);
            this.Controls.Add(this.lblEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FrmRolesPermisos";
            this.Padding = new System.Windows.Forms.Padding(12);
            this.Text = "Permisos por rol";
            this.Load += new System.EventHandler(this.FrmRolesPermisos_Load);
            this.pnlAcciones.ResumeLayout(false);
            this.pnlAcciones.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPermisos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblEncabezado;
        private System.Windows.Forms.Label lblAyuda;
        private System.Windows.Forms.FlowLayoutPanel pnlAcciones;
        private System.Windows.Forms.Label lblRol;
        private System.Windows.Forms.ComboBox cmbRol;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnDeshacer;
        private System.Windows.Forms.DataGridView dgvPermisos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colModulo;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colConsultar;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colEscribir;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colCalcular;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colAutorizar;
        private System.Windows.Forms.Label lblEstado;
    }
}
