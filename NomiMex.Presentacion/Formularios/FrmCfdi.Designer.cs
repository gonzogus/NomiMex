namespace NomiMex.Presentacion.Formularios
{
    partial class FrmCfdi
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
            System.Windows.Forms.DataGridViewCellStyle estiloFecha = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloFechaEvento = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlContenido = new System.Windows.Forms.Panel();
            this.pnlLineaEncabezado = new System.Windows.Forms.Panel();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.pnlFiltros = new System.Windows.Forms.FlowLayoutPanel();
            this.lblPeriodo = new System.Windows.Forms.Label();
            this.cmbPeriodo = new System.Windows.Forms.ComboBox();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.pnlAcciones = new System.Windows.Forms.FlowLayoutPanel();
            this.btnPrevalidar = new System.Windows.Forms.Button();
            this.btnSellar = new System.Windows.Forms.Button();
            this.btnExportar = new System.Windows.Forms.Button();
            this.btnTimbrar = new System.Windows.Forms.Button();
            this.btnSustituto = new System.Windows.Forms.Button();
            this.btnConfigurarPac = new System.Windows.Forms.Button();
            this.lblMotivo = new System.Windows.Forms.Label();
            this.cmbMotivo = new System.Windows.Forms.ComboBox();
            this.lblUuid = new System.Windows.Forms.Label();
            this.txtUuidSustitucion = new System.Windows.Forms.TextBox();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.splContenedor = new System.Windows.Forms.SplitContainer();
            this.dgvCfdi = new System.Windows.Forms.DataGridView();
            this.colNumero = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrabajador = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRfc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNeto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSerie = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFolio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSellado = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colEmision = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUuid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMensaje = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblResumen = new System.Windows.Forms.Label();
            this.dgvBitacora = new System.Windows.Forms.DataGridView();
            this.colEvFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEvTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEvAnterior = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEvNuevo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEvDetalle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEvUsuario = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblBitacora = new System.Windows.Forms.Label();
            this.pnlFiltros.SuspendLayout();
            this.pnlAcciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splContenedor)).BeginInit();
            this.splContenedor.Panel1.SuspendLayout();
            this.splContenedor.Panel2.SuspendLayout();
            this.splContenedor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCfdi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBitacora)).BeginInit();
            this.pnlEncabezado.SuspendLayout();
            this.pnlContenido.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlFiltros
            // 
            this.pnlFiltros.Controls.Add(this.lblPeriodo);
            this.pnlFiltros.Controls.Add(this.cmbPeriodo);
            this.pnlFiltros.Controls.Add(this.btnActualizar);
            this.pnlFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltros.Location = new System.Drawing.Point(12, 44);
            this.pnlFiltros.Name = "pnlFiltros";
            this.pnlFiltros.Size = new System.Drawing.Size(1136, 36);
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
            this.cmbPeriodo.Size = new System.Drawing.Size(420, 23);
            this.cmbPeriodo.TabIndex = 0;
            this.cmbPeriodo.SelectedIndexChanged += new System.EventHandler(this.CambiarPeriodo);
            // 
            // btnActualizar
            // 
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(100, 28);
            this.btnActualizar.TabIndex = 1;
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
            // pnlAcciones
            // 
            this.pnlAcciones.Controls.Add(this.btnPrevalidar);
            this.pnlAcciones.Controls.Add(this.btnSellar);
            this.pnlAcciones.Controls.Add(this.btnExportar);
            this.pnlAcciones.Controls.Add(this.btnTimbrar);
            this.pnlAcciones.Controls.Add(this.btnSustituto);
            this.pnlAcciones.Controls.Add(this.lblMotivo);
            this.pnlAcciones.Controls.Add(this.cmbMotivo);
            this.pnlAcciones.Controls.Add(this.lblUuid);
            this.pnlAcciones.Controls.Add(this.txtUuidSustitucion);
            this.pnlAcciones.Controls.Add(this.btnCancelar);
            this.pnlAcciones.Controls.Add(this.btnConfigurarPac);
            this.pnlAcciones.AutoSize = true;
            this.pnlAcciones.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlAcciones.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAcciones.Location = new System.Drawing.Point(12, 80);
            this.pnlAcciones.Name = "pnlAcciones";
            this.pnlAcciones.Size = new System.Drawing.Size(1136, 40);
            this.pnlAcciones.TabIndex = 1;
            // 
            // btnPrevalidar
            // 
            this.btnPrevalidar.Name = "btnPrevalidar";
            this.btnPrevalidar.Size = new System.Drawing.Size(110, 30);
            this.btnPrevalidar.TabIndex = 0;
            this.btnPrevalidar.Text = "Prevalidar";
            this.btnPrevalidar.Click += new System.EventHandler(this.btnPrevalidar_Click);
            this.btnPrevalidar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnPrevalidar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrevalidar.FlatAppearance.BorderSize = 0;
            this.btnPrevalidar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrevalidar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnPrevalidar.ForeColor = System.Drawing.Color.White;
            this.btnPrevalidar.UseVisualStyleBackColor = false;
            // 
            // btnSellar
            // 
            this.btnSellar.Name = "btnSellar";
            this.btnSellar.Size = new System.Drawing.Size(110, 30);
            this.btnSellar.TabIndex = 1;
            this.btnSellar.Text = "Sellar";
            this.btnSellar.Click += new System.EventHandler(this.btnSellar_Click);
            this.btnSellar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnSellar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSellar.FlatAppearance.BorderSize = 0;
            this.btnSellar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSellar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSellar.ForeColor = System.Drawing.Color.White;
            this.btnSellar.UseVisualStyleBackColor = false;
            // 
            // btnExportar
            // 
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.Size = new System.Drawing.Size(110, 30);
            this.btnExportar.TabIndex = 2;
            this.btnExportar.Text = "Exportar XML";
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
            // btnTimbrar
            // 
            this.btnTimbrar.Name = "btnTimbrar";
            this.btnTimbrar.Size = new System.Drawing.Size(110, 30);
            this.btnTimbrar.TabIndex = 3;
            this.btnTimbrar.Text = "Timbrar";
            this.btnTimbrar.Click += new System.EventHandler(this.btnTimbrar_Click);
            this.btnTimbrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.btnTimbrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTimbrar.FlatAppearance.BorderSize = 0;
            this.btnTimbrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimbrar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTimbrar.ForeColor = System.Drawing.Color.White;
            this.btnTimbrar.UseVisualStyleBackColor = false;
            // 
            // btnConfigurarPac
            // 
            this.btnConfigurarPac.BackColor = System.Drawing.Color.White;
            this.btnConfigurarPac.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConfigurarPac.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfigurarPac.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnConfigurarPac.Name = "btnConfigurarPac";
            this.btnConfigurarPac.Size = new System.Drawing.Size(120, 30);
            this.btnConfigurarPac.TabIndex = 11;
            this.btnConfigurarPac.Text = "Configurar PAC...";
            this.btnConfigurarPac.UseVisualStyleBackColor = false;
            this.btnConfigurarPac.Click += new System.EventHandler(this.btnConfigurarPac_Click);
            // 
            // btnSustituto
            // 
            this.btnSustituto.Name = "btnSustituto";
            this.btnSustituto.Size = new System.Drawing.Size(120, 30);
            this.btnSustituto.TabIndex = 4;
            this.btnSustituto.Text = "Crear sustituto";
            this.btnSustituto.Click += new System.EventHandler(this.btnSustituto_Click);
            this.btnSustituto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnSustituto.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSustituto.FlatAppearance.BorderSize = 0;
            this.btnSustituto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSustituto.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSustituto.ForeColor = System.Drawing.Color.White;
            this.btnSustituto.UseVisualStyleBackColor = false;
            // 
            // lblMotivo
            // 
            this.lblMotivo.AutoSize = true;
            this.lblMotivo.Margin = new System.Windows.Forms.Padding(18, 9, 3, 0);
            this.lblMotivo.Name = "lblMotivo";
            this.lblMotivo.Text = "Motivo:";
            // 
            // cmbMotivo
            // 
            this.cmbMotivo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMotivo.Margin = new System.Windows.Forms.Padding(3, 5, 6, 3);
            this.cmbMotivo.Name = "cmbMotivo";
            this.cmbMotivo.Size = new System.Drawing.Size(230, 23);
            this.cmbMotivo.TabIndex = 5;
            // 
            // lblUuid
            // 
            this.lblUuid.AutoSize = true;
            this.lblUuid.Margin = new System.Windows.Forms.Padding(3, 9, 3, 0);
            this.lblUuid.Name = "lblUuid";
            this.lblUuid.Text = "UUID sustituto:";
            // 
            // txtUuidSustitucion
            // 
            this.txtUuidSustitucion.Margin = new System.Windows.Forms.Padding(3, 5, 6, 3);
            this.txtUuidSustitucion.MaxLength = 36;
            this.txtUuidSustitucion.Name = "txtUuidSustitucion";
            this.txtUuidSustitucion.Size = new System.Drawing.Size(250, 23);
            this.txtUuidSustitucion.TabIndex = 6;
            // 
            // btnCancelar
            // 
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(110, 30);
            this.btnCancelar.TabIndex = 7;
            this.btnCancelar.Text = "Cancelar CFDI";
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            this.btnCancelar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelar.FlatAppearance.BorderSize = 0;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCancelar.ForeColor = System.Drawing.Color.White;
            this.btnCancelar.UseVisualStyleBackColor = false;
            // 
            // splContenedor
            // 
            this.splContenedor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splContenedor.Location = new System.Drawing.Point(12, 120);
            this.splContenedor.Name = "splContenedor";
            this.splContenedor.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.splContenedor.Panel1.Controls.Add(this.dgvCfdi);
            this.splContenedor.Panel1.Controls.Add(this.lblResumen);
            this.splContenedor.Panel2.Controls.Add(this.dgvBitacora);
            this.splContenedor.Panel2.Controls.Add(this.lblBitacora);
            this.splContenedor.Size = new System.Drawing.Size(1136, 528);
            this.splContenedor.SplitterDistance = 340;
            this.splContenedor.TabIndex = 2;
            // 
            // dgvCfdi
            // 
            this.dgvCfdi.AutoGenerateColumns = false;
            this.dgvCfdi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCfdi.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNumero, this.colTrabajador, this.colRfc, this.colNeto, this.colEstado, this.colSerie, this.colFolio,
            this.colSellado, this.colEmision, this.colUuid, this.colMensaje});
            this.dgvCfdi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCfdi.Name = "dgvCfdi";
            this.dgvCfdi.ReadOnly = true;
            this.dgvCfdi.TabIndex = 0;
            this.dgvCfdi.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvCfdi_CellFormatting);
            this.dgvCfdi.SelectionChanged += new System.EventHandler(this.dgvCfdi_SelectionChanged);
            this.dgvCfdi.AllowUserToResizeRows = false;
            this.dgvCfdi.BackgroundColor = System.Drawing.Color.White;
            this.dgvCfdi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCfdi.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvCfdi.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvCfdi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCfdi.EnableHeadersVisualStyles = false;
            this.dgvCfdi.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvCfdi.RowHeadersVisible = false;
            this.dgvCfdi.RowTemplate.Height = 28;
            this.dgvCfdi.AllowUserToAddRows = false;
            this.dgvCfdi.AllowUserToDeleteRows = false;
            this.dgvCfdi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCfdi.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvCfdi.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvCfdi.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvCfdi.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvCfdi.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvCfdi.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvCfdi.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dgvCfdi.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvCfdi.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.dgvCfdi.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvCfdi.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            // 
            // columnas de CFDI
            // 
            this.colNumero.DataPropertyName = "NumeroEmpleado";
            this.colNumero.FillWeight = 45F;
            this.colNumero.HeaderText = "No.";
            this.colNumero.Name = "colNumero";
            this.colTrabajador.DataPropertyName = "NombreEmpleado";
            this.colTrabajador.FillWeight = 170F;
            this.colTrabajador.HeaderText = "Trabajador";
            this.colTrabajador.Name = "colTrabajador";
            this.colRfc.DataPropertyName = "RFC";
            this.colRfc.FillWeight = 90F;
            this.colRfc.HeaderText = "RFC";
            this.colRfc.Name = "colRfc";
            estiloMoneda.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloMoneda.Format = "N2";
            this.colNeto.DataPropertyName = "NetoPagar";
            this.colNeto.DefaultCellStyle = estiloMoneda;
            this.colNeto.FillWeight = 65F;
            this.colNeto.HeaderText = "Neto";
            this.colNeto.Name = "colNeto";
            this.colEstado.DataPropertyName = "Estado";
            this.colEstado.FillWeight = 65F;
            this.colEstado.HeaderText = "Estado";
            this.colEstado.Name = "colEstado";
            this.colSerie.DataPropertyName = "Serie";
            this.colSerie.FillWeight = 40F;
            this.colSerie.HeaderText = "Serie";
            this.colSerie.Name = "colSerie";
            this.colFolio.DataPropertyName = "Folio";
            this.colFolio.FillWeight = 45F;
            this.colFolio.HeaderText = "Folio";
            this.colFolio.Name = "colFolio";
            this.colSellado.DataPropertyName = "Sellado";
            this.colSellado.FillWeight = 40F;
            this.colSellado.HeaderText = "Sellado";
            this.colSellado.Name = "colSellado";
            estiloFecha.Format = "dd/MM/yyyy HH:mm";
            this.colEmision.DataPropertyName = "FechaEmision";
            estiloFecha.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colEmision.DefaultCellStyle = estiloFecha;
            this.colEmision.FillWeight = 80F;
            this.colEmision.HeaderText = "Emisión";
            this.colEmision.Name = "colEmision";
            this.colUuid.DataPropertyName = "UUID";
            this.colUuid.FillWeight = 150F;
            this.colUuid.HeaderText = "UUID";
            this.colUuid.Name = "colUuid";
            this.colMensaje.DataPropertyName = "PACMensaje";
            this.colMensaje.FillWeight = 140F;
            this.colMensaje.HeaderText = "Mensaje PAC";
            this.colMensaje.Name = "colMensaje";
            // 
            // lblResumen
            // 
            this.lblResumen.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblResumen.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblResumen.Name = "lblResumen";
            this.lblResumen.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.lblResumen.Size = new System.Drawing.Size(1136, 28);
            this.lblResumen.TabIndex = 1;
            // 
            // dgvBitacora
            // 
            this.dgvBitacora.AutoGenerateColumns = false;
            this.dgvBitacora.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBitacora.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colEvFecha, this.colEvTipo, this.colEvAnterior, this.colEvNuevo, this.colEvDetalle, this.colEvUsuario});
            this.dgvBitacora.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBitacora.MultiSelect = false;
            this.dgvBitacora.Name = "dgvBitacora";
            this.dgvBitacora.ReadOnly = true;
            this.dgvBitacora.TabIndex = 1;
            this.dgvBitacora.AllowUserToResizeRows = false;
            this.dgvBitacora.BackgroundColor = System.Drawing.Color.White;
            this.dgvBitacora.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvBitacora.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvBitacora.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvBitacora.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBitacora.EnableHeadersVisualStyles = false;
            this.dgvBitacora.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvBitacora.RowHeadersVisible = false;
            this.dgvBitacora.RowTemplate.Height = 28;
            this.dgvBitacora.AllowUserToAddRows = false;
            this.dgvBitacora.AllowUserToDeleteRows = false;
            this.dgvBitacora.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBitacora.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvBitacora.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvBitacora.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvBitacora.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvBitacora.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvBitacora.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvBitacora.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dgvBitacora.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvBitacora.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.dgvBitacora.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvBitacora.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            // 
            // columnas de bitácora
            // 
            estiloFechaEvento.Format = "dd/MM/yyyy HH:mm:ss";
            this.colEvFecha.DataPropertyName = "FechaEvento";
            estiloFechaEvento.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colEvFecha.DefaultCellStyle = estiloFechaEvento;
            this.colEvFecha.FillWeight = 80F;
            this.colEvFecha.HeaderText = "Fecha";
            this.colEvFecha.Name = "colEvFecha";
            this.colEvTipo.DataPropertyName = "TipoEvento";
            this.colEvTipo.FillWeight = 90F;
            this.colEvTipo.HeaderText = "Evento";
            this.colEvTipo.Name = "colEvTipo";
            this.colEvAnterior.DataPropertyName = "EstadoAnterior";
            this.colEvAnterior.FillWeight = 60F;
            this.colEvAnterior.HeaderText = "Estado anterior";
            this.colEvAnterior.Name = "colEvAnterior";
            this.colEvNuevo.DataPropertyName = "EstadoNuevo";
            this.colEvNuevo.FillWeight = 60F;
            this.colEvNuevo.HeaderText = "Estado nuevo";
            this.colEvNuevo.Name = "colEvNuevo";
            this.colEvDetalle.DataPropertyName = "Detalle";
            this.colEvDetalle.FillWeight = 220F;
            this.colEvDetalle.HeaderText = "Detalle";
            this.colEvDetalle.Name = "colEvDetalle";
            this.colEvUsuario.DataPropertyName = "Usuario";
            this.colEvUsuario.FillWeight = 60F;
            this.colEvUsuario.HeaderText = "Usuario";
            this.colEvUsuario.Name = "colEvUsuario";
            // 
            // lblBitacora
            // 
            this.lblBitacora.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBitacora.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblBitacora.Name = "lblBitacora";
            this.lblBitacora.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.lblBitacora.Size = new System.Drawing.Size(1136, 28);
            this.lblBitacora.TabIndex = 0;
            this.lblBitacora.Text = "Bitácora del CFDI seleccionado";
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
            this.pnlEncabezado.Size = new System.Drawing.Size(1160, 64);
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
            this.lblTitulo.Text = "CFDI 4.0 de nómina (complemento 1.2)";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(21, 38);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Prevalidación, sellado, timbrado y cancelación de CFDI 4.0 con complemento de Nómina 1.2.";
            // 
            // pnlLineaEncabezado
            // 
            this.pnlLineaEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.pnlLineaEncabezado.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlLineaEncabezado.Location = new System.Drawing.Point(0, 61);
            this.pnlLineaEncabezado.Name = "pnlLineaEncabezado";
            this.pnlLineaEncabezado.Size = new System.Drawing.Size(1160, 3);
            this.pnlLineaEncabezado.TabIndex = 2;
            // 
            // pnlContenido
            // 
            this.pnlContenido.Controls.Add(this.splContenedor);
            this.pnlContenido.Controls.Add(this.pnlAcciones);
            this.pnlContenido.Controls.Add(this.pnlFiltros);
            this.pnlContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContenido.Location = new System.Drawing.Point(0, 64);
            this.pnlContenido.Name = "pnlContenido";
            this.pnlContenido.Padding = new System.Windows.Forms.Padding(12);
            this.pnlContenido.Size = new System.Drawing.Size(1160, 628);
            this.pnlContenido.TabIndex = 1;
            // 
            // FrmCfdi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1160, 692);
            this.Controls.Add(this.pnlContenido);
            this.Controls.Add(this.pnlEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FrmCfdi";
            this.Text = "CFDI de nómina";
            this.Load += new System.EventHandler(this.FrmCfdi_Load);
            this.pnlFiltros.ResumeLayout(false);
            this.pnlFiltros.PerformLayout();
            this.pnlAcciones.ResumeLayout(false);
            this.pnlAcciones.PerformLayout();
            this.splContenedor.Panel1.ResumeLayout(false);
            this.splContenedor.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splContenedor)).EndInit();
            this.splContenedor.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCfdi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBitacora)).EndInit();
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.pnlContenido.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel pnlFiltros;
        private System.Windows.Forms.Label lblPeriodo;
        private System.Windows.Forms.ComboBox cmbPeriodo;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.FlowLayoutPanel pnlAcciones;
        private System.Windows.Forms.Button btnPrevalidar;
        private System.Windows.Forms.Button btnSellar;
        private System.Windows.Forms.Button btnExportar;
        private System.Windows.Forms.Button btnTimbrar;
        private System.Windows.Forms.Button btnSustituto;
        private System.Windows.Forms.Button btnConfigurarPac;
        private System.Windows.Forms.Label lblMotivo;
        private System.Windows.Forms.ComboBox cmbMotivo;
        private System.Windows.Forms.Label lblUuid;
        private System.Windows.Forms.TextBox txtUuidSustitucion;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.SplitContainer splContenedor;
        private System.Windows.Forms.DataGridView dgvCfdi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNumero;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrabajador;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRfc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNeto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstado;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSerie;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFolio;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colSellado;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmision;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUuid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMensaje;
        private System.Windows.Forms.Label lblResumen;
        private System.Windows.Forms.DataGridView dgvBitacora;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEvFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEvTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEvAnterior;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEvNuevo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEvDetalle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEvUsuario;
        private System.Windows.Forms.Label lblBitacora;
        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Panel pnlLineaEncabezado;
        private System.Windows.Forms.Panel pnlContenido;
    }
}
