namespace NomiMex.Presentacion.Formularios
{
    partial class FrmMovimientosImss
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
            this.pnlContenido = new System.Windows.Forms.Panel();
            this.pnlLineaEncabezado = new System.Windows.Forms.Panel();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.pnlFiltros = new System.Windows.Forms.FlowLayoutPanel();
            this.lblDesde = new System.Windows.Forms.Label();
            this.dtpDesde = new System.Windows.Forms.DateTimePicker();
            this.lblHasta = new System.Windows.Forms.Label();
            this.dtpHasta = new System.Windows.Forms.DateTimePicker();
            this.lblEstatus = new System.Windows.Forms.Label();
            this.cmbEstatus = new System.Windows.Forms.ComboBox();
            this.btnConsultar = new System.Windows.Forms.Button();
            this.btnDetectar = new System.Windows.Forms.Button();
            this.dgvMovimientos = new System.Windows.Forms.DataGridView();
            this.colNumero = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrabajador = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNss = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSbc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFolio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colObservaciones = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlAcciones = new System.Windows.Forms.TableLayoutPanel();
            this.lblGuia = new System.Windows.Forms.Label();
            this.txtGuia = new System.Windows.Forms.TextBox();
            this.btnLoteIdse = new System.Windows.Forms.Button();
            this.lblFolio = new System.Windows.Forms.Label();
            this.txtFolio = new System.Windows.Forms.TextBox();
            this.lblObservaciones = new System.Windows.Forms.Label();
            this.txtObservaciones = new System.Windows.Forms.TextBox();
            this.pnlBotonesEstatus = new System.Windows.Forms.FlowLayoutPanel();
            this.btnEnviado = new System.Windows.Forms.Button();
            this.btnAceptado = new System.Windows.Forms.Button();
            this.btnRechazado = new System.Windows.Forms.Button();
            this.btnPendiente = new System.Windows.Forms.Button();
            this.lblResumen = new System.Windows.Forms.Label();
            this.pnlFiltros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovimientos)).BeginInit();
            this.pnlAcciones.SuspendLayout();
            this.pnlBotonesEstatus.SuspendLayout();
            this.pnlEncabezado.SuspendLayout();
            this.pnlContenido.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlFiltros
            // 
            this.pnlFiltros.Controls.Add(this.lblDesde);
            this.pnlFiltros.Controls.Add(this.dtpDesde);
            this.pnlFiltros.Controls.Add(this.lblHasta);
            this.pnlFiltros.Controls.Add(this.dtpHasta);
            this.pnlFiltros.Controls.Add(this.lblEstatus);
            this.pnlFiltros.Controls.Add(this.cmbEstatus);
            this.pnlFiltros.Controls.Add(this.btnConsultar);
            this.pnlFiltros.Controls.Add(this.btnDetectar);
            this.pnlFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltros.Name = "pnlFiltros";
            this.pnlFiltros.Size = new System.Drawing.Size(1036, 38);
            this.pnlFiltros.TabIndex = 0;
            // 
            // lblDesde
            // 
            this.lblDesde.AutoSize = true;
            this.lblDesde.Margin = new System.Windows.Forms.Padding(3, 9, 3, 0);
            this.lblDesde.Name = "lblDesde";
            this.lblDesde.Text = "Desde:";
            // 
            // dtpDesde
            // 
            this.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDesde.Margin = new System.Windows.Forms.Padding(3, 5, 12, 3);
            this.dtpDesde.Name = "dtpDesde";
            this.dtpDesde.Size = new System.Drawing.Size(110, 23);
            this.dtpDesde.TabIndex = 0;
            // 
            // lblHasta
            // 
            this.lblHasta.AutoSize = true;
            this.lblHasta.Margin = new System.Windows.Forms.Padding(3, 9, 3, 0);
            this.lblHasta.Name = "lblHasta";
            this.lblHasta.Text = "Hasta:";
            // 
            // dtpHasta
            // 
            this.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHasta.Margin = new System.Windows.Forms.Padding(3, 5, 12, 3);
            this.dtpHasta.Name = "dtpHasta";
            this.dtpHasta.Size = new System.Drawing.Size(110, 23);
            this.dtpHasta.TabIndex = 1;
            // 
            // lblEstatus
            // 
            this.lblEstatus.AutoSize = true;
            this.lblEstatus.Margin = new System.Windows.Forms.Padding(3, 9, 3, 0);
            this.lblEstatus.Name = "lblEstatus";
            this.lblEstatus.Text = "Estatus:";
            // 
            // cmbEstatus
            // 
            this.cmbEstatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstatus.Items.AddRange(new object[] { "(todos)", "PENDIENTE", "ENVIADO", "ACEPTADO", "RECHAZADO" });
            this.cmbEstatus.Margin = new System.Windows.Forms.Padding(3, 5, 12, 3);
            this.cmbEstatus.Name = "cmbEstatus";
            this.cmbEstatus.Size = new System.Drawing.Size(130, 23);
            this.cmbEstatus.TabIndex = 2;
            // 
            // btnConsultar
            // 
            this.btnConsultar.Name = "btnConsultar";
            this.btnConsultar.Size = new System.Drawing.Size(100, 30);
            this.btnConsultar.TabIndex = 3;
            this.btnConsultar.Text = "Consultar";
            this.btnConsultar.Click += new System.EventHandler(this.btnConsultar_Click);
            this.btnConsultar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnConsultar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConsultar.FlatAppearance.BorderSize = 0;
            this.btnConsultar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConsultar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnConsultar.ForeColor = System.Drawing.Color.White;
            this.btnConsultar.UseVisualStyleBackColor = false;
            // 
            // btnDetectar
            // 
            this.btnDetectar.Name = "btnDetectar";
            this.btnDetectar.Size = new System.Drawing.Size(190, 30);
            this.btnDetectar.TabIndex = 4;
            this.btnDetectar.Text = "Detectar movimientos nuevos";
            this.btnDetectar.Click += new System.EventHandler(this.btnDetectar_Click);
            this.btnDetectar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnDetectar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDetectar.FlatAppearance.BorderSize = 0;
            this.btnDetectar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDetectar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDetectar.ForeColor = System.Drawing.Color.White;
            this.btnDetectar.UseVisualStyleBackColor = false;
            // 
            // dgvMovimientos
            // 
            this.dgvMovimientos.AutoGenerateColumns = false;
            this.dgvMovimientos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMovimientos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNumero, this.colTrabajador, this.colNss, this.colTipo, this.colFecha, this.colSbc, this.colEstatus, this.colFolio, this.colObservaciones});
            this.dgvMovimientos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMovimientos.Name = "dgvMovimientos";
            this.dgvMovimientos.ReadOnly = true;
            this.dgvMovimientos.TabIndex = 1;
            this.dgvMovimientos.SelectionChanged += new System.EventHandler(this.dgvMovimientos_SelectionChanged);
            this.dgvMovimientos.AllowUserToResizeRows = false;
            this.dgvMovimientos.BackgroundColor = System.Drawing.Color.White;
            this.dgvMovimientos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvMovimientos.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvMovimientos.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvMovimientos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMovimientos.EnableHeadersVisualStyles = false;
            this.dgvMovimientos.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvMovimientos.RowHeadersVisible = false;
            this.dgvMovimientos.RowTemplate.Height = 28;
            this.dgvMovimientos.AllowUserToAddRows = false;
            this.dgvMovimientos.AllowUserToDeleteRows = false;
            this.dgvMovimientos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMovimientos.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvMovimientos.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvMovimientos.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvMovimientos.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvMovimientos.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvMovimientos.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvMovimientos.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dgvMovimientos.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvMovimientos.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.dgvMovimientos.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvMovimientos.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            // 
            // columnas
            // 
            this.colNumero.DataPropertyName = "NumeroEmpleado";
            this.colNumero.FillWeight = 50F;
            this.colNumero.HeaderText = "No.";
            this.colNumero.Name = "colNumero";
            this.colTrabajador.DataPropertyName = "NombreEmpleado";
            this.colTrabajador.FillWeight = 170F;
            this.colTrabajador.HeaderText = "Trabajador";
            this.colTrabajador.Name = "colTrabajador";
            this.colNss.DataPropertyName = "NSS";
            this.colNss.FillWeight = 80F;
            this.colNss.HeaderText = "NSS";
            this.colNss.Name = "colNss";
            this.colTipo.DataPropertyName = "TipoMovimiento";
            this.colTipo.HeaderText = "Movimiento";
            this.colTipo.Name = "colTipo";
            estiloFecha.Format = "d";
            this.colFecha.DataPropertyName = "FechaMovimiento";
            estiloFecha.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colFecha.DefaultCellStyle = estiloFecha;
            this.colFecha.FillWeight = 70F;
            this.colFecha.HeaderText = "Fecha";
            this.colFecha.Name = "colFecha";
            estiloMoneda.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloMoneda.Format = "N2";
            this.colSbc.DataPropertyName = "SBCReportado";
            this.colSbc.DefaultCellStyle = estiloMoneda;
            this.colSbc.FillWeight = 60F;
            this.colSbc.HeaderText = "SBC";
            this.colSbc.Name = "colSbc";
            this.colEstatus.DataPropertyName = "EstatusEnvio";
            this.colEstatus.FillWeight = 70F;
            this.colEstatus.HeaderText = "Estatus";
            this.colEstatus.Name = "colEstatus";
            this.colFolio.DataPropertyName = "FolioLoteIDSE";
            this.colFolio.FillWeight = 80F;
            this.colFolio.HeaderText = "Folio IDSE";
            this.colFolio.Name = "colFolio";
            this.colObservaciones.DataPropertyName = "Observaciones";
            this.colObservaciones.FillWeight = 150F;
            this.colObservaciones.HeaderText = "Observaciones";
            this.colObservaciones.Name = "colObservaciones";
            // 
            // pnlAcciones
            // 
            this.pnlAcciones.ColumnCount = 4;
            this.pnlAcciones.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.pnlAcciones.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 220F));
            this.pnlAcciones.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.pnlAcciones.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlAcciones.Controls.Add(this.lblGuia, 0, 0);
            this.pnlAcciones.Controls.Add(this.txtGuia, 1, 0);
            this.pnlAcciones.Controls.Add(this.btnLoteIdse, 2, 0);
            this.pnlAcciones.Controls.Add(this.lblFolio, 0, 1);
            this.pnlAcciones.Controls.Add(this.txtFolio, 1, 1);
            this.pnlAcciones.Controls.Add(this.lblObservaciones, 2, 1);
            this.pnlAcciones.Controls.Add(this.txtObservaciones, 3, 1);
            this.pnlAcciones.Controls.Add(this.pnlBotonesEstatus, 0, 2);
            this.pnlAcciones.SetColumnSpan(this.btnLoteIdse, 2);
            this.pnlAcciones.SetColumnSpan(this.pnlBotonesEstatus, 4);
            this.pnlAcciones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAcciones.Name = "pnlAcciones";
            this.pnlAcciones.RowCount = 3;
            this.pnlAcciones.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.pnlAcciones.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.pnlAcciones.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.pnlAcciones.Size = new System.Drawing.Size(1036, 116);
            this.pnlAcciones.TabIndex = 3;
            // 
            // lblGuia
            // 
            this.lblGuia.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblGuia.AutoSize = true;
            this.lblGuia.Name = "lblGuia";
            this.lblGuia.Text = "Guía IDSE (5):";
            // 
            // txtGuia
            // 
            this.txtGuia.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtGuia.MaxLength = 5;
            this.txtGuia.Name = "txtGuia";
            this.txtGuia.Size = new System.Drawing.Size(80, 23);
            this.txtGuia.TabIndex = 0;
            // 
            // btnLoteIdse
            // 
            this.btnLoteIdse.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnLoteIdse.Name = "btnLoteIdse";
            this.btnLoteIdse.Size = new System.Drawing.Size(220, 30);
            this.btnLoteIdse.TabIndex = 1;
            this.btnLoteIdse.Text = "Generar archivo IDSE (.txt)";
            this.btnLoteIdse.Click += new System.EventHandler(this.btnLoteIdse_Click);
            this.btnLoteIdse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.btnLoteIdse.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoteIdse.FlatAppearance.BorderSize = 0;
            this.btnLoteIdse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoteIdse.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLoteIdse.ForeColor = System.Drawing.Color.White;
            this.btnLoteIdse.UseVisualStyleBackColor = false;
            // 
            // lblFolio
            // 
            this.lblFolio.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblFolio.AutoSize = true;
            this.lblFolio.Name = "lblFolio";
            this.lblFolio.Text = "Folio de lote:";
            // 
            // txtFolio
            // 
            this.txtFolio.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFolio.MaxLength = 40;
            this.txtFolio.Name = "txtFolio";
            this.txtFolio.TabIndex = 2;
            // 
            // lblObservaciones
            // 
            this.lblObservaciones.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblObservaciones.AutoSize = true;
            this.lblObservaciones.Name = "lblObservaciones";
            this.lblObservaciones.Text = "Observaciones:";
            // 
            // txtObservaciones
            // 
            this.txtObservaciones.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtObservaciones.MaxLength = 300;
            this.txtObservaciones.Name = "txtObservaciones";
            this.txtObservaciones.TabIndex = 3;
            // 
            // pnlBotonesEstatus
            // 
            this.pnlBotonesEstatus.Controls.Add(this.btnEnviado);
            this.pnlBotonesEstatus.Controls.Add(this.btnAceptado);
            this.pnlBotonesEstatus.Controls.Add(this.btnRechazado);
            this.pnlBotonesEstatus.Controls.Add(this.btnPendiente);
            this.pnlBotonesEstatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBotonesEstatus.Margin = new System.Windows.Forms.Padding(0);
            this.pnlBotonesEstatus.Name = "pnlBotonesEstatus";
            this.pnlBotonesEstatus.TabIndex = 4;
            // 
            // btnEnviado
            // 
            this.btnEnviado.Name = "btnEnviado";
            this.btnEnviado.Size = new System.Drawing.Size(140, 30);
            this.btnEnviado.TabIndex = 0;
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
            // btnAceptado
            // 
            this.btnAceptado.Name = "btnAceptado";
            this.btnAceptado.Size = new System.Drawing.Size(140, 30);
            this.btnAceptado.TabIndex = 1;
            this.btnAceptado.Text = "Marcar aceptado";
            this.btnAceptado.Click += new System.EventHandler(this.btnAceptado_Click);
            this.btnAceptado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnAceptado.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAceptado.FlatAppearance.BorderSize = 0;
            this.btnAceptado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAceptado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnAceptado.ForeColor = System.Drawing.Color.White;
            this.btnAceptado.UseVisualStyleBackColor = false;
            // 
            // btnRechazado
            // 
            this.btnRechazado.Name = "btnRechazado";
            this.btnRechazado.Size = new System.Drawing.Size(140, 30);
            this.btnRechazado.TabIndex = 2;
            this.btnRechazado.Text = "Marcar rechazado";
            this.btnRechazado.Click += new System.EventHandler(this.btnRechazado_Click);
            this.btnRechazado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnRechazado.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRechazado.FlatAppearance.BorderSize = 0;
            this.btnRechazado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRechazado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnRechazado.ForeColor = System.Drawing.Color.White;
            this.btnRechazado.UseVisualStyleBackColor = false;
            // 
            // btnPendiente
            // 
            this.btnPendiente.Name = "btnPendiente";
            this.btnPendiente.Size = new System.Drawing.Size(160, 30);
            this.btnPendiente.TabIndex = 3;
            this.btnPendiente.Text = "Regresar a pendiente";
            this.btnPendiente.Click += new System.EventHandler(this.btnPendiente_Click);
            this.btnPendiente.BackColor = System.Drawing.Color.White;
            this.btnPendiente.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPendiente.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnPendiente.FlatAppearance.BorderSize = 1;
            this.btnPendiente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPendiente.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnPendiente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnPendiente.UseVisualStyleBackColor = false;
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
            this.lblTitulo.Text = "Movimientos afiliatorios IMSS (IDSE)";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(21, 38);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Altas, bajas y modificaciones de salario (DocMovimientoIMSS) y archivo de envío a IDSE.";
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
            this.pnlContenido.Controls.Add(this.dgvMovimientos);
            this.pnlContenido.Controls.Add(this.lblResumen);
            this.pnlContenido.Controls.Add(this.pnlAcciones);
            this.pnlContenido.Controls.Add(this.pnlFiltros);
            this.pnlContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContenido.Location = new System.Drawing.Point(0, 64);
            this.pnlContenido.Name = "pnlContenido";
            this.pnlContenido.Padding = new System.Windows.Forms.Padding(12);
            this.pnlContenido.Size = new System.Drawing.Size(1060, 628);
            this.pnlContenido.TabIndex = 1;
            // 
            // FrmMovimientosImss
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1060, 692);
            this.Controls.Add(this.pnlContenido);
            this.Controls.Add(this.pnlEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FrmMovimientosImss";
            this.Text = "Movimientos IMSS";
            this.Load += new System.EventHandler(this.FrmMovimientosImss_Load);
            this.pnlFiltros.ResumeLayout(false);
            this.pnlFiltros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovimientos)).EndInit();
            this.pnlAcciones.ResumeLayout(false);
            this.pnlAcciones.PerformLayout();
            this.pnlBotonesEstatus.ResumeLayout(false);
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.pnlContenido.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel pnlFiltros;
        private System.Windows.Forms.Label lblDesde;
        private System.Windows.Forms.DateTimePicker dtpDesde;
        private System.Windows.Forms.Label lblHasta;
        private System.Windows.Forms.DateTimePicker dtpHasta;
        private System.Windows.Forms.Label lblEstatus;
        private System.Windows.Forms.ComboBox cmbEstatus;
        private System.Windows.Forms.Button btnConsultar;
        private System.Windows.Forms.Button btnDetectar;
        private System.Windows.Forms.DataGridView dgvMovimientos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNumero;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrabajador;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNss;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSbc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFolio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colObservaciones;
        private System.Windows.Forms.TableLayoutPanel pnlAcciones;
        private System.Windows.Forms.Label lblGuia;
        private System.Windows.Forms.TextBox txtGuia;
        private System.Windows.Forms.Button btnLoteIdse;
        private System.Windows.Forms.Label lblFolio;
        private System.Windows.Forms.TextBox txtFolio;
        private System.Windows.Forms.Label lblObservaciones;
        private System.Windows.Forms.TextBox txtObservaciones;
        private System.Windows.Forms.FlowLayoutPanel pnlBotonesEstatus;
        private System.Windows.Forms.Button btnEnviado;
        private System.Windows.Forms.Button btnAceptado;
        private System.Windows.Forms.Button btnRechazado;
        private System.Windows.Forms.Button btnPendiente;
        private System.Windows.Forms.Label lblResumen;
        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Panel pnlLineaEncabezado;
        private System.Windows.Forms.Panel pnlContenido;
    }
}
