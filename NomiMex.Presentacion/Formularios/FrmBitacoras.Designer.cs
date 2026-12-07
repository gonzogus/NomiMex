namespace NomiMex.Presentacion.Formularios
{
    partial class FrmBitacoras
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
            System.Windows.Forms.DataGridViewCellStyle estiloFechaSistema = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloFechaAcceso = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlContenido = new System.Windows.Forms.Panel();
            this.pnlLineaEncabezado = new System.Windows.Forms.Panel();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.tabBitacoras = new System.Windows.Forms.TabControl();
            this.tabSistema = new System.Windows.Forms.TabPage();
            this.dgvSistema = new System.Windows.Forms.DataGridView();
            this.colSisFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSisNivel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSisModulo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSisUsuario = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSisMensaje = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtDetalleSistema = new System.Windows.Forms.TextBox();
            this.pnlFiltrosSistema = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSisDesde = new System.Windows.Forms.Label();
            this.dtpSisDesde = new System.Windows.Forms.DateTimePicker();
            this.lblSisHasta = new System.Windows.Forms.Label();
            this.dtpSisHasta = new System.Windows.Forms.DateTimePicker();
            this.lblNivel = new System.Windows.Forms.Label();
            this.cmbNivel = new System.Windows.Forms.ComboBox();
            this.lblModulo = new System.Windows.Forms.Label();
            this.cmbModulo = new System.Windows.Forms.ComboBox();
            this.btnConsultarSistema = new System.Windows.Forms.Button();
            this.tabAccesos = new System.Windows.Forms.TabPage();
            this.dgvAccesos = new System.Windows.Forms.DataGridView();
            this.colAccFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAccUsuario = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAccEvento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAccResultado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAccDetalle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAccIp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlFiltrosAccesos = new System.Windows.Forms.FlowLayoutPanel();
            this.lblAccDesde = new System.Windows.Forms.Label();
            this.dtpAccDesde = new System.Windows.Forms.DateTimePicker();
            this.lblAccHasta = new System.Windows.Forms.Label();
            this.dtpAccHasta = new System.Windows.Forms.DateTimePicker();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.chkSoloFallidos = new System.Windows.Forms.CheckBox();
            this.btnConsultarAccesos = new System.Windows.Forms.Button();
            this.pnlAcciones = new System.Windows.Forms.FlowLayoutPanel();
            this.btnExportar = new System.Windows.Forms.Button();
            this.lblRetencion = new System.Windows.Forms.Label();
            this.nudRetencion = new System.Windows.Forms.NumericUpDown();
            this.btnDepurar = new System.Windows.Forms.Button();
            this.lblResumen = new System.Windows.Forms.Label();
            this.tabBitacoras.SuspendLayout();
            this.tabSistema.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSistema)).BeginInit();
            this.pnlFiltrosSistema.SuspendLayout();
            this.tabAccesos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAccesos)).BeginInit();
            this.pnlFiltrosAccesos.SuspendLayout();
            this.pnlAcciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudRetencion)).BeginInit();
            this.pnlEncabezado.SuspendLayout();
            this.pnlContenido.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabBitacoras
            // 
            this.tabBitacoras.Controls.Add(this.tabSistema);
            this.tabBitacoras.Controls.Add(this.tabAccesos);
            this.tabBitacoras.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabBitacoras.Location = new System.Drawing.Point(12, 44);
            this.tabBitacoras.Name = "tabBitacoras";
            this.tabBitacoras.SelectedIndex = 0;
            this.tabBitacoras.Size = new System.Drawing.Size(1036, 534);
            this.tabBitacoras.TabIndex = 0;
            this.tabBitacoras.SelectedIndexChanged += new System.EventHandler(this.tabBitacoras_SelectedIndexChanged);
            // 
            // tabSistema
            // 
            this.tabSistema.Controls.Add(this.dgvSistema);
            this.tabSistema.Controls.Add(this.txtDetalleSistema);
            this.tabSistema.Controls.Add(this.pnlFiltrosSistema);
            this.tabSistema.Location = new System.Drawing.Point(4, 24);
            this.tabSistema.Name = "tabSistema";
            this.tabSistema.Padding = new System.Windows.Forms.Padding(6);
            this.tabSistema.Size = new System.Drawing.Size(1028, 506);
            this.tabSistema.TabIndex = 0;
            this.tabSistema.Text = "Sistema (auditoría y errores)";
            this.tabSistema.UseVisualStyleBackColor = true;
            // 
            // dgvSistema
            // 
            this.dgvSistema.AutoGenerateColumns = false;
            this.dgvSistema.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSistema.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSisFecha, this.colSisNivel, this.colSisModulo, this.colSisUsuario, this.colSisMensaje});
            this.dgvSistema.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSistema.Location = new System.Drawing.Point(6, 44);
            this.dgvSistema.MultiSelect = false;
            this.dgvSistema.Name = "dgvSistema";
            this.dgvSistema.ReadOnly = true;
            this.dgvSistema.Size = new System.Drawing.Size(1016, 336);
            this.dgvSistema.TabIndex = 1;
            this.dgvSistema.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvSistema_CellFormatting);
            this.dgvSistema.SelectionChanged += new System.EventHandler(this.dgvSistema_SelectionChanged);
            this.dgvSistema.AllowUserToResizeRows = false;
            this.dgvSistema.BackgroundColor = System.Drawing.Color.White;
            this.dgvSistema.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSistema.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvSistema.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvSistema.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSistema.EnableHeadersVisualStyles = false;
            this.dgvSistema.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvSistema.RowHeadersVisible = false;
            this.dgvSistema.RowTemplate.Height = 28;
            this.dgvSistema.AllowUserToAddRows = false;
            this.dgvSistema.AllowUserToDeleteRows = false;
            this.dgvSistema.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSistema.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvSistema.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvSistema.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvSistema.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvSistema.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvSistema.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvSistema.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dgvSistema.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvSistema.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.dgvSistema.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvSistema.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            // 
            // colSisFecha
            // 
            estiloFechaSistema.Format = "dd/MM/yyyy HH:mm:ss";
            this.colSisFecha.DataPropertyName = "FechaHora";
            estiloFechaSistema.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colSisFecha.DefaultCellStyle = estiloFechaSistema;
            this.colSisFecha.FillWeight = 70F;
            this.colSisFecha.HeaderText = "Fecha y hora";
            this.colSisFecha.Name = "colSisFecha";
            this.colSisFecha.ReadOnly = true;
            // 
            // colSisNivel
            // 
            this.colSisNivel.DataPropertyName = "Nivel";
            this.colSisNivel.FillWeight = 50F;
            this.colSisNivel.HeaderText = "Nivel";
            this.colSisNivel.Name = "colSisNivel";
            this.colSisNivel.ReadOnly = true;
            // 
            // colSisModulo
            // 
            this.colSisModulo.DataPropertyName = "Modulo";
            this.colSisModulo.FillWeight = 60F;
            this.colSisModulo.HeaderText = "Módulo";
            this.colSisModulo.Name = "colSisModulo";
            this.colSisModulo.ReadOnly = true;
            // 
            // colSisUsuario
            // 
            this.colSisUsuario.DataPropertyName = "NombreUsuario";
            this.colSisUsuario.FillWeight = 55F;
            this.colSisUsuario.HeaderText = "Usuario";
            this.colSisUsuario.Name = "colSisUsuario";
            this.colSisUsuario.ReadOnly = true;
            // 
            // colSisMensaje
            // 
            this.colSisMensaje.DataPropertyName = "Mensaje";
            this.colSisMensaje.FillWeight = 230F;
            this.colSisMensaje.HeaderText = "Mensaje";
            this.colSisMensaje.Name = "colSisMensaje";
            this.colSisMensaje.ReadOnly = true;
            // 
            // txtDetalleSistema
            // 
            this.txtDetalleSistema.BackColor = System.Drawing.Color.White;
            this.txtDetalleSistema.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.txtDetalleSistema.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDetalleSistema.Location = new System.Drawing.Point(6, 380);
            this.txtDetalleSistema.Multiline = true;
            this.txtDetalleSistema.Name = "txtDetalleSistema";
            this.txtDetalleSistema.ReadOnly = true;
            this.txtDetalleSistema.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtDetalleSistema.Size = new System.Drawing.Size(1016, 120);
            this.txtDetalleSistema.TabIndex = 2;
            this.txtDetalleSistema.WordWrap = false;
            // 
            // pnlFiltrosSistema
            // 
            this.pnlFiltrosSistema.Controls.Add(this.lblSisDesde);
            this.pnlFiltrosSistema.Controls.Add(this.dtpSisDesde);
            this.pnlFiltrosSistema.Controls.Add(this.lblSisHasta);
            this.pnlFiltrosSistema.Controls.Add(this.dtpSisHasta);
            this.pnlFiltrosSistema.Controls.Add(this.lblNivel);
            this.pnlFiltrosSistema.Controls.Add(this.cmbNivel);
            this.pnlFiltrosSistema.Controls.Add(this.lblModulo);
            this.pnlFiltrosSistema.Controls.Add(this.cmbModulo);
            this.pnlFiltrosSistema.Controls.Add(this.btnConsultarSistema);
            this.pnlFiltrosSistema.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltrosSistema.Location = new System.Drawing.Point(6, 6);
            this.pnlFiltrosSistema.Name = "pnlFiltrosSistema";
            this.pnlFiltrosSistema.Size = new System.Drawing.Size(1016, 38);
            this.pnlFiltrosSistema.TabIndex = 0;
            // 
            // lblSisDesde
            // 
            this.lblSisDesde.AutoSize = true;
            this.lblSisDesde.Margin = new System.Windows.Forms.Padding(3, 9, 3, 0);
            this.lblSisDesde.Name = "lblSisDesde";
            this.lblSisDesde.Text = "Desde:";
            // 
            // dtpSisDesde
            // 
            this.dtpSisDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpSisDesde.Margin = new System.Windows.Forms.Padding(3, 5, 12, 3);
            this.dtpSisDesde.Name = "dtpSisDesde";
            this.dtpSisDesde.Size = new System.Drawing.Size(110, 23);
            this.dtpSisDesde.TabIndex = 0;
            // 
            // lblSisHasta
            // 
            this.lblSisHasta.AutoSize = true;
            this.lblSisHasta.Margin = new System.Windows.Forms.Padding(3, 9, 3, 0);
            this.lblSisHasta.Name = "lblSisHasta";
            this.lblSisHasta.Text = "Hasta:";
            // 
            // dtpSisHasta
            // 
            this.dtpSisHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpSisHasta.Margin = new System.Windows.Forms.Padding(3, 5, 12, 3);
            this.dtpSisHasta.Name = "dtpSisHasta";
            this.dtpSisHasta.Size = new System.Drawing.Size(110, 23);
            this.dtpSisHasta.TabIndex = 1;
            // 
            // lblNivel
            // 
            this.lblNivel.AutoSize = true;
            this.lblNivel.Margin = new System.Windows.Forms.Padding(3, 9, 3, 0);
            this.lblNivel.Name = "lblNivel";
            this.lblNivel.Text = "Nivel:";
            // 
            // cmbNivel
            // 
            this.cmbNivel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbNivel.Items.AddRange(new object[] { "(todos)", "INFO", "ADVERTENCIA", "ERROR", "SEGURIDAD" });
            this.cmbNivel.Margin = new System.Windows.Forms.Padding(3, 5, 12, 3);
            this.cmbNivel.Name = "cmbNivel";
            this.cmbNivel.Size = new System.Drawing.Size(130, 23);
            this.cmbNivel.TabIndex = 2;
            // 
            // lblModulo
            // 
            this.lblModulo.AutoSize = true;
            this.lblModulo.Margin = new System.Windows.Forms.Padding(3, 9, 3, 0);
            this.lblModulo.Name = "lblModulo";
            this.lblModulo.Text = "Módulo:";
            // 
            // cmbModulo
            // 
            this.cmbModulo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbModulo.Margin = new System.Windows.Forms.Padding(3, 5, 12, 3);
            this.cmbModulo.Name = "cmbModulo";
            this.cmbModulo.Size = new System.Drawing.Size(170, 23);
            this.cmbModulo.TabIndex = 3;
            // 
            // btnConsultarSistema
            // 
            this.btnConsultarSistema.Name = "btnConsultarSistema";
            this.btnConsultarSistema.Size = new System.Drawing.Size(100, 30);
            this.btnConsultarSistema.TabIndex = 4;
            this.btnConsultarSistema.Text = "Consultar";
            this.btnConsultarSistema.Click += new System.EventHandler(this.btnConsultarSistema_Click);
            this.btnConsultarSistema.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnConsultarSistema.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConsultarSistema.FlatAppearance.BorderSize = 0;
            this.btnConsultarSistema.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConsultarSistema.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnConsultarSistema.ForeColor = System.Drawing.Color.White;
            this.btnConsultarSistema.UseVisualStyleBackColor = false;
            // 
            // tabAccesos
            // 
            this.tabAccesos.Controls.Add(this.dgvAccesos);
            this.tabAccesos.Controls.Add(this.pnlFiltrosAccesos);
            this.tabAccesos.Location = new System.Drawing.Point(4, 24);
            this.tabAccesos.Name = "tabAccesos";
            this.tabAccesos.Padding = new System.Windows.Forms.Padding(6);
            this.tabAccesos.Size = new System.Drawing.Size(1028, 506);
            this.tabAccesos.TabIndex = 1;
            this.tabAccesos.Text = "Accesos (inicios de sesión)";
            this.tabAccesos.UseVisualStyleBackColor = true;
            // 
            // dgvAccesos
            // 
            this.dgvAccesos.AutoGenerateColumns = false;
            this.dgvAccesos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAccesos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colAccFecha, this.colAccUsuario, this.colAccEvento, this.colAccResultado, this.colAccDetalle, this.colAccIp});
            this.dgvAccesos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAccesos.Location = new System.Drawing.Point(6, 44);
            this.dgvAccesos.MultiSelect = false;
            this.dgvAccesos.Name = "dgvAccesos";
            this.dgvAccesos.ReadOnly = true;
            this.dgvAccesos.Size = new System.Drawing.Size(1016, 456);
            this.dgvAccesos.TabIndex = 1;
            this.dgvAccesos.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvAccesos_CellFormatting);
            this.dgvAccesos.AllowUserToResizeRows = false;
            this.dgvAccesos.BackgroundColor = System.Drawing.Color.White;
            this.dgvAccesos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvAccesos.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvAccesos.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvAccesos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAccesos.EnableHeadersVisualStyles = false;
            this.dgvAccesos.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvAccesos.RowHeadersVisible = false;
            this.dgvAccesos.RowTemplate.Height = 28;
            this.dgvAccesos.AllowUserToAddRows = false;
            this.dgvAccesos.AllowUserToDeleteRows = false;
            this.dgvAccesos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAccesos.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvAccesos.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvAccesos.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvAccesos.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvAccesos.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvAccesos.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvAccesos.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dgvAccesos.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvAccesos.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.dgvAccesos.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvAccesos.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            // 
            // colAccFecha
            // 
            estiloFechaAcceso.Format = "dd/MM/yyyy HH:mm:ss";
            this.colAccFecha.DataPropertyName = "FechaHora";
            estiloFechaAcceso.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colAccFecha.DefaultCellStyle = estiloFechaAcceso;
            this.colAccFecha.FillWeight = 70F;
            this.colAccFecha.HeaderText = "Fecha y hora";
            this.colAccFecha.Name = "colAccFecha";
            this.colAccFecha.ReadOnly = true;
            // 
            // colAccUsuario
            // 
            this.colAccUsuario.DataPropertyName = "NombreUsuario";
            this.colAccUsuario.FillWeight = 55F;
            this.colAccUsuario.HeaderText = "Usuario";
            this.colAccUsuario.Name = "colAccUsuario";
            this.colAccUsuario.ReadOnly = true;
            // 
            // colAccEvento
            // 
            this.colAccEvento.DataPropertyName = "Evento";
            this.colAccEvento.FillWeight = 65F;
            this.colAccEvento.HeaderText = "Evento";
            this.colAccEvento.Name = "colAccEvento";
            this.colAccEvento.ReadOnly = true;
            // 
            // colAccResultado
            // 
            this.colAccResultado.DataPropertyName = "Resultado";
            this.colAccResultado.FillWeight = 40F;
            this.colAccResultado.HeaderText = "Resultado";
            this.colAccResultado.Name = "colAccResultado";
            this.colAccResultado.ReadOnly = true;
            // 
            // colAccDetalle
            // 
            this.colAccDetalle.DataPropertyName = "Detalle";
            this.colAccDetalle.FillWeight = 180F;
            this.colAccDetalle.HeaderText = "Detalle";
            this.colAccDetalle.Name = "colAccDetalle";
            this.colAccDetalle.ReadOnly = true;
            // 
            // colAccIp
            // 
            this.colAccIp.DataPropertyName = "IpOrigen";
            this.colAccIp.FillWeight = 50F;
            this.colAccIp.HeaderText = "Origen";
            this.colAccIp.Name = "colAccIp";
            this.colAccIp.ReadOnly = true;
            // 
            // pnlFiltrosAccesos
            // 
            this.pnlFiltrosAccesos.Controls.Add(this.lblAccDesde);
            this.pnlFiltrosAccesos.Controls.Add(this.dtpAccDesde);
            this.pnlFiltrosAccesos.Controls.Add(this.lblAccHasta);
            this.pnlFiltrosAccesos.Controls.Add(this.dtpAccHasta);
            this.pnlFiltrosAccesos.Controls.Add(this.lblUsuario);
            this.pnlFiltrosAccesos.Controls.Add(this.txtUsuario);
            this.pnlFiltrosAccesos.Controls.Add(this.chkSoloFallidos);
            this.pnlFiltrosAccesos.Controls.Add(this.btnConsultarAccesos);
            this.pnlFiltrosAccesos.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltrosAccesos.Location = new System.Drawing.Point(6, 6);
            this.pnlFiltrosAccesos.Name = "pnlFiltrosAccesos";
            this.pnlFiltrosAccesos.Size = new System.Drawing.Size(1016, 38);
            this.pnlFiltrosAccesos.TabIndex = 0;
            // 
            // lblAccDesde
            // 
            this.lblAccDesde.AutoSize = true;
            this.lblAccDesde.Margin = new System.Windows.Forms.Padding(3, 9, 3, 0);
            this.lblAccDesde.Name = "lblAccDesde";
            this.lblAccDesde.Text = "Desde:";
            // 
            // dtpAccDesde
            // 
            this.dtpAccDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpAccDesde.Margin = new System.Windows.Forms.Padding(3, 5, 12, 3);
            this.dtpAccDesde.Name = "dtpAccDesde";
            this.dtpAccDesde.Size = new System.Drawing.Size(110, 23);
            this.dtpAccDesde.TabIndex = 0;
            // 
            // lblAccHasta
            // 
            this.lblAccHasta.AutoSize = true;
            this.lblAccHasta.Margin = new System.Windows.Forms.Padding(3, 9, 3, 0);
            this.lblAccHasta.Name = "lblAccHasta";
            this.lblAccHasta.Text = "Hasta:";
            // 
            // dtpAccHasta
            // 
            this.dtpAccHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpAccHasta.Margin = new System.Windows.Forms.Padding(3, 5, 12, 3);
            this.dtpAccHasta.Name = "dtpAccHasta";
            this.dtpAccHasta.Size = new System.Drawing.Size(110, 23);
            this.dtpAccHasta.TabIndex = 1;
            // 
            // lblUsuario
            // 
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Margin = new System.Windows.Forms.Padding(3, 9, 3, 0);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Text = "Usuario o texto:";
            // 
            // txtUsuario
            // 
            this.txtUsuario.Margin = new System.Windows.Forms.Padding(3, 5, 12, 3);
            this.txtUsuario.MaxLength = 50;
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.Size = new System.Drawing.Size(160, 23);
            this.txtUsuario.TabIndex = 2;
            this.txtUsuario.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtUsuario_KeyDown);
            // 
            // chkSoloFallidos
            // 
            this.chkSoloFallidos.AutoSize = true;
            this.chkSoloFallidos.Margin = new System.Windows.Forms.Padding(3, 8, 12, 3);
            this.chkSoloFallidos.Name = "chkSoloFallidos";
            this.chkSoloFallidos.TabIndex = 3;
            this.chkSoloFallidos.Text = "Solo fallidos y bloqueos";
            this.chkSoloFallidos.UseVisualStyleBackColor = true;
            // 
            // btnConsultarAccesos
            // 
            this.btnConsultarAccesos.Name = "btnConsultarAccesos";
            this.btnConsultarAccesos.Size = new System.Drawing.Size(100, 30);
            this.btnConsultarAccesos.TabIndex = 4;
            this.btnConsultarAccesos.Text = "Consultar";
            this.btnConsultarAccesos.Click += new System.EventHandler(this.btnConsultarAccesos_Click);
            this.btnConsultarAccesos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnConsultarAccesos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConsultarAccesos.FlatAppearance.BorderSize = 0;
            this.btnConsultarAccesos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConsultarAccesos.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnConsultarAccesos.ForeColor = System.Drawing.Color.White;
            this.btnConsultarAccesos.UseVisualStyleBackColor = false;
            // 
            // pnlAcciones
            // 
            this.pnlAcciones.Controls.Add(this.btnExportar);
            this.pnlAcciones.Controls.Add(this.lblRetencion);
            this.pnlAcciones.Controls.Add(this.nudRetencion);
            this.pnlAcciones.Controls.Add(this.btnDepurar);
            this.pnlAcciones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAcciones.Location = new System.Drawing.Point(12, 604);
            this.pnlAcciones.Name = "pnlAcciones";
            this.pnlAcciones.Size = new System.Drawing.Size(1036, 44);
            this.pnlAcciones.TabIndex = 2;
            // 
            // btnExportar
            // 
            this.btnExportar.Margin = new System.Windows.Forms.Padding(3, 6, 30, 3);
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.Size = new System.Drawing.Size(160, 30);
            this.btnExportar.TabIndex = 0;
            this.btnExportar.Text = "Exportar a Excel/PDF...";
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
            // lblRetencion
            // 
            this.lblRetencion.AutoSize = true;
            this.lblRetencion.Margin = new System.Windows.Forms.Padding(3, 13, 3, 0);
            this.lblRetencion.Name = "lblRetencion";
            this.lblRetencion.Text = "Conservar los últimos (días):";
            // 
            // nudRetencion
            // 
            this.nudRetencion.Margin = new System.Windows.Forms.Padding(3, 10, 6, 3);
            this.nudRetencion.Maximum = new decimal(new int[] { 3650, 0, 0, 0 });
            this.nudRetencion.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudRetencion.Name = "nudRetencion";
            this.nudRetencion.Size = new System.Drawing.Size(70, 23);
            this.nudRetencion.TabIndex = 1;
            this.nudRetencion.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudRetencion.Value = new decimal(new int[] { 90, 0, 0, 0 });
            // 
            // btnDepurar
            // 
            this.btnDepurar.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.btnDepurar.Name = "btnDepurar";
            this.btnDepurar.Size = new System.Drawing.Size(150, 30);
            this.btnDepurar.TabIndex = 2;
            this.btnDepurar.Text = "Depurar bitácoras...";
            this.btnDepurar.Click += new System.EventHandler(this.btnDepurar_Click);
            this.btnDepurar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnDepurar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDepurar.FlatAppearance.BorderSize = 0;
            this.btnDepurar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDepurar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDepurar.ForeColor = System.Drawing.Color.White;
            this.btnDepurar.UseVisualStyleBackColor = false;
            // 
            // lblResumen
            // 
            this.lblResumen.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblResumen.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblResumen.Location = new System.Drawing.Point(12, 578);
            this.lblResumen.Name = "lblResumen";
            this.lblResumen.Size = new System.Drawing.Size(1036, 26);
            this.lblResumen.TabIndex = 1;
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
            this.lblTitulo.Text = "Bitácoras del sistema y de accesos";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(21, 38);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Consulta, exportación y depuración de las bitácoras del sistema (LogSistema) y de accesos (LogAuth).";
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
            this.pnlContenido.Controls.Add(this.tabBitacoras);
            this.pnlContenido.Controls.Add(this.lblResumen);
            this.pnlContenido.Controls.Add(this.pnlAcciones);
            this.pnlContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContenido.Location = new System.Drawing.Point(0, 64);
            this.pnlContenido.Name = "pnlContenido";
            this.pnlContenido.Padding = new System.Windows.Forms.Padding(12);
            this.pnlContenido.Size = new System.Drawing.Size(1060, 628);
            this.pnlContenido.TabIndex = 1;
            // 
            // FrmBitacoras
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1060, 692);
            this.Controls.Add(this.pnlContenido);
            this.Controls.Add(this.pnlEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(860, 500);
            this.Name = "FrmBitacoras";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Bitácoras";
            this.Load += new System.EventHandler(this.FrmBitacoras_Load);
            this.tabBitacoras.ResumeLayout(false);
            this.tabSistema.ResumeLayout(false);
            this.tabSistema.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSistema)).EndInit();
            this.pnlFiltrosSistema.ResumeLayout(false);
            this.pnlFiltrosSistema.PerformLayout();
            this.tabAccesos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAccesos)).EndInit();
            this.pnlFiltrosAccesos.ResumeLayout(false);
            this.pnlFiltrosAccesos.PerformLayout();
            this.pnlAcciones.ResumeLayout(false);
            this.pnlAcciones.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudRetencion)).EndInit();
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.pnlContenido.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabBitacoras;
        private System.Windows.Forms.TabPage tabSistema;
        private System.Windows.Forms.DataGridView dgvSistema;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSisFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSisNivel;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSisModulo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSisUsuario;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSisMensaje;
        private System.Windows.Forms.TextBox txtDetalleSistema;
        private System.Windows.Forms.FlowLayoutPanel pnlFiltrosSistema;
        private System.Windows.Forms.Label lblSisDesde;
        private System.Windows.Forms.DateTimePicker dtpSisDesde;
        private System.Windows.Forms.Label lblSisHasta;
        private System.Windows.Forms.DateTimePicker dtpSisHasta;
        private System.Windows.Forms.Label lblNivel;
        private System.Windows.Forms.ComboBox cmbNivel;
        private System.Windows.Forms.Label lblModulo;
        private System.Windows.Forms.ComboBox cmbModulo;
        private System.Windows.Forms.Button btnConsultarSistema;
        private System.Windows.Forms.TabPage tabAccesos;
        private System.Windows.Forms.DataGridView dgvAccesos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAccFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAccUsuario;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAccEvento;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAccResultado;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAccDetalle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAccIp;
        private System.Windows.Forms.FlowLayoutPanel pnlFiltrosAccesos;
        private System.Windows.Forms.Label lblAccDesde;
        private System.Windows.Forms.DateTimePicker dtpAccDesde;
        private System.Windows.Forms.Label lblAccHasta;
        private System.Windows.Forms.DateTimePicker dtpAccHasta;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.CheckBox chkSoloFallidos;
        private System.Windows.Forms.Button btnConsultarAccesos;
        private System.Windows.Forms.FlowLayoutPanel pnlAcciones;
        private System.Windows.Forms.Button btnExportar;
        private System.Windows.Forms.Label lblRetencion;
        private System.Windows.Forms.NumericUpDown nudRetencion;
        private System.Windows.Forms.Button btnDepurar;
        private System.Windows.Forms.Label lblResumen;
        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Panel pnlLineaEncabezado;
        private System.Windows.Forms.Panel pnlContenido;
    }
}
