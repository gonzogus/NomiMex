namespace NomiMex.Presentacion.Formularios
{
    partial class FrmReportes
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
            System.Windows.Forms.DataGridViewCellStyle estiloNumero = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloTrabajador = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloDias = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloPercepciones = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloDeducciones = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloNeto = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloConCentro = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloConTipo = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloConClave = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloConDescripcion = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloConTrabajadores = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloConGravado = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloConExento = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloConCargo = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloConAbono = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloAcuNumero = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloAcuNombre = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloAcuRfc = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloAcuMeses = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloAcuPercepciones = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloAcuGravado = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloAcuExento = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloAcuIsr = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloAcuSubsidio = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloAcuImss = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloAcuDeducciones = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblEncabezado = new System.Windows.Forms.Label();
            this.pnlFiltros = new System.Windows.Forms.FlowLayoutPanel();
            this.lblEmpresaTitulo = new System.Windows.Forms.Label();
            this.lblEmpresa = new System.Windows.Forms.Label();
            this.lblPeriodoTitulo = new System.Windows.Forms.Label();
            this.cmbPeriodo = new System.Windows.Forms.ComboBox();
            this.tabReportes = new System.Windows.Forms.TabControl();
            this.tabListaRaya = new System.Windows.Forms.TabPage();
            this.dgvListaRaya = new System.Windows.Forms.DataGridView();
            this.colNumero = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrabajador = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDias = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPercepciones = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeducciones = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNeto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTotales = new System.Windows.Forms.Label();
            this.pnlAccionesRaya = new System.Windows.Forms.FlowLayoutPanel();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnExportarRaya = new System.Windows.Forms.Button();
            this.lblDestinatario = new System.Windows.Forms.Label();
            this.txtCorreo = new System.Windows.Forms.TextBox();
            this.btnEnviar = new System.Windows.Forms.Button();
            this.lblEstado = new System.Windows.Forms.Label();
            this.tabContable = new System.Windows.Forms.TabPage();
            this.dgvContable = new System.Windows.Forms.DataGridView();
            this.colConCentro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colConTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colConClave = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colConDescripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colConTrabajadores = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colConGravado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colConExento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colConCargo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colConAbono = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTotalesContable = new System.Windows.Forms.Label();
            this.pnlAccionesContable = new System.Windows.Forms.FlowLayoutPanel();
            this.btnExportarContable = new System.Windows.Forms.Button();
            this.tabAcumulados = new System.Windows.Forms.TabPage();
            this.dgvAcumulados = new System.Windows.Forms.DataGridView();
            this.colAcuNumero = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAcuNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAcuRfc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAcuMeses = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAcuPercepciones = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAcuGravado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAcuExento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAcuIsr = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAcuSubsidio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAcuImss = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAcuDeducciones = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlFiltroAcumulados = new System.Windows.Forms.FlowLayoutPanel();
            this.lblEjercicio = new System.Windows.Forms.Label();
            this.cmbEjercicio = new System.Windows.Forms.ComboBox();
            this.btnExportarAcumulados = new System.Windows.Forms.Button();
            this.lblTotalesAcumulados = new System.Windows.Forms.Label();
            this.pnlFiltros.SuspendLayout();
            this.tabReportes.SuspendLayout();
            this.tabListaRaya.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListaRaya)).BeginInit();
            this.pnlAccionesRaya.SuspendLayout();
            this.tabContable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContable)).BeginInit();
            this.pnlAccionesContable.SuspendLayout();
            this.tabAcumulados.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAcumulados)).BeginInit();
            this.pnlFiltroAcumulados.SuspendLayout();
            this.SuspendLayout();
            //
            // lblEncabezado
            //
            this.lblEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEncabezado.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblEncabezado.ForeColor = System.Drawing.Color.FromArgb(15, 44, 89);
            this.lblEncabezado.Name = "lblEncabezado";
            this.lblEncabezado.Size = new System.Drawing.Size(968, 38);
            this.lblEncabezado.Text = "Reportes de nómina";
            //
            // pnlFiltros
            //
            this.pnlFiltros.AutoScroll = true;
            this.pnlFiltros.Controls.Add(this.lblEmpresaTitulo);
            this.pnlFiltros.Controls.Add(this.lblEmpresa);
            this.pnlFiltros.Controls.Add(this.lblPeriodoTitulo);
            this.pnlFiltros.Controls.Add(this.cmbPeriodo);
            this.pnlFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltros.Name = "pnlFiltros";
            this.pnlFiltros.Size = new System.Drawing.Size(968, 45);
            this.pnlFiltros.WrapContents = false;
            //
            // lblEmpresaTitulo
            //
            this.lblEmpresaTitulo.AutoSize = true;
            this.lblEmpresaTitulo.Margin = new System.Windows.Forms.Padding(3, 8, 3, 0);
            this.lblEmpresaTitulo.Name = "lblEmpresaTitulo";
            this.lblEmpresaTitulo.Text = "Empresa:";
            //
            // lblEmpresa
            //
            this.lblEmpresa.AutoEllipsis = true;
            this.lblEmpresa.Margin = new System.Windows.Forms.Padding(3, 8, 3, 0);
            this.lblEmpresa.Name = "lblEmpresa";
            this.lblEmpresa.Size = new System.Drawing.Size(260, 25);
            //
            // lblPeriodoTitulo
            //
            this.lblPeriodoTitulo.AutoSize = true;
            this.lblPeriodoTitulo.Margin = new System.Windows.Forms.Padding(12, 8, 3, 0);
            this.lblPeriodoTitulo.Name = "lblPeriodoTitulo";
            this.lblPeriodoTitulo.Text = "Periodo:";
            //
            // cmbPeriodo
            //
            this.cmbPeriodo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPeriodo.Name = "cmbPeriodo";
            this.cmbPeriodo.Size = new System.Drawing.Size(480, 23);
            this.cmbPeriodo.SelectedIndexChanged += new System.EventHandler(this.CambiarPeriodo);
            //
            // tabReportes
            //
            this.tabReportes.Controls.Add(this.tabListaRaya);
            this.tabReportes.Controls.Add(this.tabContable);
            this.tabReportes.Controls.Add(this.tabAcumulados);
            this.tabReportes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabReportes.Name = "tabReportes";
            this.tabReportes.SelectedIndex = 0;
            this.tabReportes.SelectedIndexChanged += new System.EventHandler(this.CambiarPestana);
            //
            // tabListaRaya
            //
            this.tabListaRaya.Controls.Add(this.dgvListaRaya);
            this.tabListaRaya.Controls.Add(this.lblTotales);
            this.tabListaRaya.Controls.Add(this.pnlAccionesRaya);
            this.tabListaRaya.Controls.Add(this.lblEstado);
            this.tabListaRaya.Name = "tabListaRaya";
            this.tabListaRaya.Padding = new System.Windows.Forms.Padding(6);
            this.tabListaRaya.Text = "Lista de raya";
            this.tabListaRaya.UseVisualStyleBackColor = true;
            //
            // dgvListaRaya
            //
            this.dgvListaRaya.AllowUserToAddRows = false;
            this.dgvListaRaya.AllowUserToDeleteRows = false;
            this.dgvListaRaya.AutoGenerateColumns = false;
            this.dgvListaRaya.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvListaRaya.BackgroundColor = System.Drawing.Color.White;
            this.dgvListaRaya.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvListaRaya.ReadOnly = true;
            this.dgvListaRaya.RowHeadersVisible = false;
            this.dgvListaRaya.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvListaRaya.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colNumero, this.colTrabajador, this.colDias, this.colPercepciones, this.colDeducciones, this.colNeto });
            this.dgvListaRaya.Name = "dgvListaRaya";
            estiloNumero.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            estiloNumero.Format = "";
            estiloNumero.NullValue = "Sin dato";
            this.colNumero.DataPropertyName = "NumeroEmpleado";
            this.colNumero.DefaultCellStyle = estiloNumero;
            this.colNumero.FillWeight = 12F;
            this.colNumero.HeaderText = "No.";
            this.colNumero.MinimumWidth = 55;
            this.colNumero.Name = "colNumero";
            estiloTrabajador.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            estiloTrabajador.Format = "";
            estiloTrabajador.NullValue = "Sin dato";
            this.colTrabajador.DataPropertyName = "NombreEmpleado";
            this.colTrabajador.DefaultCellStyle = estiloTrabajador;
            this.colTrabajador.FillWeight = 38F;
            this.colTrabajador.HeaderText = "Trabajador";
            this.colTrabajador.MinimumWidth = 55;
            this.colTrabajador.Name = "colTrabajador";
            estiloDias.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloDias.Format = "N2";
            estiloDias.NullValue = "Sin dato";
            this.colDias.DataPropertyName = "DiasPagadosReporte";
            this.colDias.DefaultCellStyle = estiloDias;
            this.colDias.FillWeight = 10F;
            this.colDias.HeaderText = "Días";
            this.colDias.MinimumWidth = 55;
            this.colDias.Name = "colDias";
            estiloPercepciones.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloPercepciones.Format = "C2";
            estiloPercepciones.NullValue = "Sin dato";
            this.colPercepciones.DataPropertyName = "TotalPercepciones";
            this.colPercepciones.DefaultCellStyle = estiloPercepciones;
            this.colPercepciones.FillWeight = 18F;
            this.colPercepciones.HeaderText = "Percepciones";
            this.colPercepciones.MinimumWidth = 55;
            this.colPercepciones.Name = "colPercepciones";
            estiloDeducciones.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloDeducciones.Format = "C2";
            estiloDeducciones.NullValue = "Sin dato";
            this.colDeducciones.DataPropertyName = "TotalDeducciones";
            this.colDeducciones.DefaultCellStyle = estiloDeducciones;
            this.colDeducciones.FillWeight = 18F;
            this.colDeducciones.HeaderText = "Deducciones";
            this.colDeducciones.MinimumWidth = 55;
            this.colDeducciones.Name = "colDeducciones";
            estiloNeto.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloNeto.Format = "C2";
            estiloNeto.NullValue = "Sin dato";
            this.colNeto.DataPropertyName = "NetoPagar";
            this.colNeto.DefaultCellStyle = estiloNeto;
            this.colNeto.FillWeight = 18F;
            this.colNeto.HeaderText = "Neto";
            this.colNeto.MinimumWidth = 55;
            this.colNeto.Name = "colNeto";
            //
            // lblTotales
            //
            this.lblTotales.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblTotales.Name = "lblTotales";
            this.lblTotales.Padding = new System.Windows.Forms.Padding(4, 7, 0, 0);
            this.lblTotales.Size = new System.Drawing.Size(940, 30);
            //
            // pnlAccionesRaya
            //
            this.pnlAccionesRaya.AutoScroll = true;
            this.pnlAccionesRaya.Controls.Add(this.btnGuardar);
            this.pnlAccionesRaya.Controls.Add(this.btnExportarRaya);
            this.pnlAccionesRaya.Controls.Add(this.lblDestinatario);
            this.pnlAccionesRaya.Controls.Add(this.txtCorreo);
            this.pnlAccionesRaya.Controls.Add(this.btnEnviar);
            this.pnlAccionesRaya.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAccionesRaya.Name = "pnlAccionesRaya";
            this.pnlAccionesRaya.Size = new System.Drawing.Size(940, 48);
            this.pnlAccionesRaya.WrapContents = false;
            //
            // btnGuardar
            //
            this.btnGuardar.AutoSize = true;
            this.btnGuardar.Enabled = false;
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Text = "Guardar PDF";
            this.btnGuardar.Click += new System.EventHandler(this.Guardar);
            //
            // btnExportarRaya
            //
            this.btnExportarRaya.AutoSize = true;
            this.btnExportarRaya.Enabled = false;
            this.btnExportarRaya.Name = "btnExportarRaya";
            this.btnExportarRaya.Text = "Exportar a Excel";
            this.btnExportarRaya.Click += new System.EventHandler(this.BtnExportarRaya_Click);
            //
            // lblDestinatario
            //
            this.lblDestinatario.AutoSize = true;
            this.lblDestinatario.Margin = new System.Windows.Forms.Padding(14, 8, 3, 0);
            this.lblDestinatario.Name = "lblDestinatario";
            this.lblDestinatario.Text = "Destinatario:";
            //
            // txtCorreo
            //
            this.txtCorreo.MaxLength = 254;
            this.txtCorreo.Name = "txtCorreo";
            this.txtCorreo.Size = new System.Drawing.Size(270, 23);
            //
            // btnEnviar
            //
            this.btnEnviar.AutoSize = true;
            this.btnEnviar.Enabled = false;
            this.btnEnviar.Name = "btnEnviar";
            this.btnEnviar.Text = "Enviar por correo";
            this.btnEnviar.Click += new System.EventHandler(this.Enviar);
            //
            // lblEstado
            //
            this.lblEstado.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Padding = new System.Windows.Forms.Padding(4, 8, 0, 0);
            this.lblEstado.Size = new System.Drawing.Size(940, 32);
            //
            // tabContable
            //
            this.tabContable.Controls.Add(this.dgvContable);
            this.tabContable.Controls.Add(this.lblTotalesContable);
            this.tabContable.Controls.Add(this.pnlAccionesContable);
            this.tabContable.Name = "tabContable";
            this.tabContable.Padding = new System.Windows.Forms.Padding(6);
            this.tabContable.Text = "Resumen contable";
            this.tabContable.UseVisualStyleBackColor = true;
            //
            // dgvContable
            //
            this.dgvContable.AllowUserToAddRows = false;
            this.dgvContable.AllowUserToDeleteRows = false;
            this.dgvContable.AutoGenerateColumns = false;
            this.dgvContable.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvContable.BackgroundColor = System.Drawing.Color.White;
            this.dgvContable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvContable.ReadOnly = true;
            this.dgvContable.RowHeadersVisible = false;
            this.dgvContable.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvContable.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colConCentro, this.colConTipo, this.colConClave, this.colConDescripcion, this.colConTrabajadores,
                this.colConGravado, this.colConExento, this.colConCargo, this.colConAbono });
            this.dgvContable.Name = "dgvContable";
            estiloConCentro.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            estiloConCentro.Format = "";
            estiloConCentro.NullValue = "Sin dato";
            this.colConCentro.DataPropertyName = "CentroCosto";
            this.colConCentro.DefaultCellStyle = estiloConCentro;
            this.colConCentro.FillWeight = 20F;
            this.colConCentro.HeaderText = "Centro de costo";
            this.colConCentro.MinimumWidth = 80;
            this.colConCentro.Name = "colConCentro";
            estiloConTipo.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            estiloConTipo.Format = "";
            estiloConTipo.NullValue = "Sin dato";
            this.colConTipo.DataPropertyName = "Tipo";
            this.colConTipo.DefaultCellStyle = estiloConTipo;
            this.colConTipo.FillWeight = 12F;
            this.colConTipo.HeaderText = "Tipo";
            this.colConTipo.MinimumWidth = 55;
            this.colConTipo.Name = "colConTipo";
            estiloConClave.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            estiloConClave.Format = "";
            estiloConClave.NullValue = "Sin dato";
            this.colConClave.DataPropertyName = "ClaveSAT";
            this.colConClave.DefaultCellStyle = estiloConClave;
            this.colConClave.FillWeight = 9F;
            this.colConClave.HeaderText = "Clave SAT";
            this.colConClave.MinimumWidth = 55;
            this.colConClave.Name = "colConClave";
            estiloConDescripcion.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            estiloConDescripcion.Format = "";
            estiloConDescripcion.NullValue = "Sin dato";
            this.colConDescripcion.DataPropertyName = "Descripcion";
            this.colConDescripcion.DefaultCellStyle = estiloConDescripcion;
            this.colConDescripcion.FillWeight = 30F;
            this.colConDescripcion.HeaderText = "Concepto";
            this.colConDescripcion.MinimumWidth = 55;
            this.colConDescripcion.Name = "colConDescripcion";
            estiloConTrabajadores.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloConTrabajadores.Format = "N0";
            estiloConTrabajadores.NullValue = "Sin dato";
            this.colConTrabajadores.DataPropertyName = "Trabajadores";
            this.colConTrabajadores.DefaultCellStyle = estiloConTrabajadores;
            this.colConTrabajadores.FillWeight = 9F;
            this.colConTrabajadores.HeaderText = "Trabajadores";
            this.colConTrabajadores.MinimumWidth = 55;
            this.colConTrabajadores.Name = "colConTrabajadores";
            estiloConGravado.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloConGravado.Format = "C2";
            estiloConGravado.NullValue = "Sin dato";
            this.colConGravado.DataPropertyName = "Gravado";
            this.colConGravado.DefaultCellStyle = estiloConGravado;
            this.colConGravado.FillWeight = 13F;
            this.colConGravado.HeaderText = "Gravado";
            this.colConGravado.MinimumWidth = 55;
            this.colConGravado.Name = "colConGravado";
            estiloConExento.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloConExento.Format = "C2";
            estiloConExento.NullValue = "Sin dato";
            this.colConExento.DataPropertyName = "Exento";
            this.colConExento.DefaultCellStyle = estiloConExento;
            this.colConExento.FillWeight = 13F;
            this.colConExento.HeaderText = "Exento";
            this.colConExento.MinimumWidth = 55;
            this.colConExento.Name = "colConExento";
            estiloConCargo.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloConCargo.Format = "C2";
            estiloConCargo.NullValue = "Sin dato";
            this.colConCargo.DataPropertyName = "Cargo";
            this.colConCargo.DefaultCellStyle = estiloConCargo;
            this.colConCargo.FillWeight = 13F;
            this.colConCargo.HeaderText = "Cargo";
            this.colConCargo.MinimumWidth = 55;
            this.colConCargo.Name = "colConCargo";
            estiloConAbono.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloConAbono.Format = "C2";
            estiloConAbono.NullValue = "Sin dato";
            this.colConAbono.DataPropertyName = "Abono";
            this.colConAbono.DefaultCellStyle = estiloConAbono;
            this.colConAbono.FillWeight = 13F;
            this.colConAbono.HeaderText = "Abono";
            this.colConAbono.MinimumWidth = 55;
            this.colConAbono.Name = "colConAbono";
            //
            // lblTotalesContable
            //
            this.lblTotalesContable.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblTotalesContable.Name = "lblTotalesContable";
            this.lblTotalesContable.Padding = new System.Windows.Forms.Padding(4, 7, 0, 0);
            this.lblTotalesContable.Size = new System.Drawing.Size(940, 30);
            //
            // pnlAccionesContable
            //
            this.pnlAccionesContable.Controls.Add(this.btnExportarContable);
            this.pnlAccionesContable.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAccionesContable.Name = "pnlAccionesContable";
            this.pnlAccionesContable.Size = new System.Drawing.Size(940, 44);
            //
            // btnExportarContable
            //
            this.btnExportarContable.AutoSize = true;
            this.btnExportarContable.Enabled = false;
            this.btnExportarContable.Name = "btnExportarContable";
            this.btnExportarContable.Text = "Exportar póliza a Excel";
            this.btnExportarContable.Click += new System.EventHandler(this.BtnExportarContable_Click);
            //
            // tabAcumulados
            //
            this.tabAcumulados.Controls.Add(this.dgvAcumulados);
            this.tabAcumulados.Controls.Add(this.lblTotalesAcumulados);
            this.tabAcumulados.Controls.Add(this.pnlFiltroAcumulados);
            this.tabAcumulados.Name = "tabAcumulados";
            this.tabAcumulados.Padding = new System.Windows.Forms.Padding(6);
            this.tabAcumulados.Text = "Acumulados anuales";
            this.tabAcumulados.UseVisualStyleBackColor = true;
            //
            // dgvAcumulados
            //
            this.dgvAcumulados.AllowUserToAddRows = false;
            this.dgvAcumulados.AllowUserToDeleteRows = false;
            this.dgvAcumulados.AutoGenerateColumns = false;
            this.dgvAcumulados.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAcumulados.BackgroundColor = System.Drawing.Color.White;
            this.dgvAcumulados.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAcumulados.ReadOnly = true;
            this.dgvAcumulados.RowHeadersVisible = false;
            this.dgvAcumulados.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAcumulados.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colAcuNumero, this.colAcuNombre, this.colAcuRfc, this.colAcuMeses, this.colAcuPercepciones,
                this.colAcuGravado, this.colAcuExento, this.colAcuIsr, this.colAcuSubsidio, this.colAcuImss, this.colAcuDeducciones });
            this.dgvAcumulados.Name = "dgvAcumulados";
            estiloAcuNumero.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            estiloAcuNumero.Format = "";
            estiloAcuNumero.NullValue = "Sin dato";
            this.colAcuNumero.DataPropertyName = "NumeroEmpleado";
            this.colAcuNumero.DefaultCellStyle = estiloAcuNumero;
            this.colAcuNumero.FillWeight = 7F;
            this.colAcuNumero.HeaderText = "No.";
            this.colAcuNumero.MinimumWidth = 55;
            this.colAcuNumero.Name = "colAcuNumero";
            estiloAcuNombre.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            estiloAcuNombre.Format = "";
            estiloAcuNombre.NullValue = "Sin dato";
            this.colAcuNombre.DataPropertyName = "NombreEmpleado";
            this.colAcuNombre.DefaultCellStyle = estiloAcuNombre;
            this.colAcuNombre.FillWeight = 22F;
            this.colAcuNombre.HeaderText = "Trabajador";
            this.colAcuNombre.MinimumWidth = 55;
            this.colAcuNombre.Name = "colAcuNombre";
            estiloAcuRfc.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            estiloAcuRfc.Format = "";
            estiloAcuRfc.NullValue = "Sin dato";
            this.colAcuRfc.DataPropertyName = "RFC";
            this.colAcuRfc.DefaultCellStyle = estiloAcuRfc;
            this.colAcuRfc.FillWeight = 11F;
            this.colAcuRfc.HeaderText = "RFC";
            this.colAcuRfc.MinimumWidth = 55;
            this.colAcuRfc.Name = "colAcuRfc";
            estiloAcuMeses.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloAcuMeses.Format = "N0";
            estiloAcuMeses.NullValue = "Sin dato";
            this.colAcuMeses.DataPropertyName = "Meses";
            this.colAcuMeses.DefaultCellStyle = estiloAcuMeses;
            this.colAcuMeses.FillWeight = 5F;
            this.colAcuMeses.HeaderText = "Meses";
            this.colAcuMeses.MinimumWidth = 55;
            this.colAcuMeses.Name = "colAcuMeses";
            estiloAcuPercepciones.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloAcuPercepciones.Format = "C2";
            estiloAcuPercepciones.NullValue = "Sin dato";
            this.colAcuPercepciones.DataPropertyName = "TotalPercepciones";
            this.colAcuPercepciones.DefaultCellStyle = estiloAcuPercepciones;
            this.colAcuPercepciones.FillWeight = 10F;
            this.colAcuPercepciones.HeaderText = "Percepciones";
            this.colAcuPercepciones.MinimumWidth = 55;
            this.colAcuPercepciones.Name = "colAcuPercepciones";
            estiloAcuGravado.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloAcuGravado.Format = "C2";
            estiloAcuGravado.NullValue = "Sin dato";
            this.colAcuGravado.DataPropertyName = "BaseGravadaISR";
            this.colAcuGravado.DefaultCellStyle = estiloAcuGravado;
            this.colAcuGravado.FillWeight = 10F;
            this.colAcuGravado.HeaderText = "Gravado ISR";
            this.colAcuGravado.MinimumWidth = 55;
            this.colAcuGravado.Name = "colAcuGravado";
            estiloAcuExento.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloAcuExento.Format = "C2";
            estiloAcuExento.NullValue = "Sin dato";
            this.colAcuExento.DataPropertyName = "BaseExentaISR";
            this.colAcuExento.DefaultCellStyle = estiloAcuExento;
            this.colAcuExento.FillWeight = 9F;
            this.colAcuExento.HeaderText = "Exento ISR";
            this.colAcuExento.MinimumWidth = 55;
            this.colAcuExento.Name = "colAcuExento";
            estiloAcuIsr.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloAcuIsr.Format = "C2";
            estiloAcuIsr.NullValue = "Sin dato";
            this.colAcuIsr.DataPropertyName = "ISRRetenido";
            this.colAcuIsr.DefaultCellStyle = estiloAcuIsr;
            this.colAcuIsr.FillWeight = 9F;
            this.colAcuIsr.HeaderText = "ISR retenido";
            this.colAcuIsr.MinimumWidth = 55;
            this.colAcuIsr.Name = "colAcuIsr";
            estiloAcuSubsidio.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloAcuSubsidio.Format = "C2";
            estiloAcuSubsidio.NullValue = "Sin dato";
            this.colAcuSubsidio.DataPropertyName = "SubsidioEntregado";
            this.colAcuSubsidio.DefaultCellStyle = estiloAcuSubsidio;
            this.colAcuSubsidio.FillWeight = 8F;
            this.colAcuSubsidio.HeaderText = "Subsidio";
            this.colAcuSubsidio.MinimumWidth = 55;
            this.colAcuSubsidio.Name = "colAcuSubsidio";
            estiloAcuImss.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloAcuImss.Format = "C2";
            estiloAcuImss.NullValue = "Sin dato";
            this.colAcuImss.DataPropertyName = "CuotaObrera";
            this.colAcuImss.DefaultCellStyle = estiloAcuImss;
            this.colAcuImss.FillWeight = 8F;
            this.colAcuImss.HeaderText = "IMSS obrero";
            this.colAcuImss.MinimumWidth = 55;
            this.colAcuImss.Name = "colAcuImss";
            estiloAcuDeducciones.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloAcuDeducciones.Format = "C2";
            estiloAcuDeducciones.NullValue = "Sin dato";
            this.colAcuDeducciones.DataPropertyName = "TotalDeducciones";
            this.colAcuDeducciones.DefaultCellStyle = estiloAcuDeducciones;
            this.colAcuDeducciones.FillWeight = 9F;
            this.colAcuDeducciones.HeaderText = "Deducciones";
            this.colAcuDeducciones.MinimumWidth = 55;
            this.colAcuDeducciones.Name = "colAcuDeducciones";
            //
            // lblTotalesAcumulados
            //
            this.lblTotalesAcumulados.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblTotalesAcumulados.Name = "lblTotalesAcumulados";
            this.lblTotalesAcumulados.Padding = new System.Windows.Forms.Padding(4, 7, 0, 0);
            this.lblTotalesAcumulados.Size = new System.Drawing.Size(940, 30);
            //
            // pnlFiltroAcumulados
            //
            this.pnlFiltroAcumulados.Controls.Add(this.lblEjercicio);
            this.pnlFiltroAcumulados.Controls.Add(this.cmbEjercicio);
            this.pnlFiltroAcumulados.Controls.Add(this.btnExportarAcumulados);
            this.pnlFiltroAcumulados.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltroAcumulados.Name = "pnlFiltroAcumulados";
            this.pnlFiltroAcumulados.Size = new System.Drawing.Size(940, 40);
            //
            // lblEjercicio
            //
            this.lblEjercicio.AutoSize = true;
            this.lblEjercicio.Margin = new System.Windows.Forms.Padding(3, 8, 3, 0);
            this.lblEjercicio.Name = "lblEjercicio";
            this.lblEjercicio.Text = "Ejercicio:";
            //
            // cmbEjercicio
            //
            this.cmbEjercicio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEjercicio.Name = "cmbEjercicio";
            this.cmbEjercicio.Size = new System.Drawing.Size(100, 23);
            this.cmbEjercicio.SelectedIndexChanged += new System.EventHandler(this.CmbEjercicio_SelectedIndexChanged);
            //
            // btnExportarAcumulados
            //
            this.btnExportarAcumulados.AutoSize = true;
            this.btnExportarAcumulados.Enabled = false;
            this.btnExportarAcumulados.Margin = new System.Windows.Forms.Padding(14, 3, 3, 3);
            this.btnExportarAcumulados.Name = "btnExportarAcumulados";
            this.btnExportarAcumulados.Text = "Exportar a Excel";
            this.btnExportarAcumulados.Click += new System.EventHandler(this.BtnExportarAcumulados_Click);
            //
            // FrmReportes
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1000, 640);
            this.Controls.Add(this.tabReportes);
            this.Controls.Add(this.pnlFiltros);
            this.Controls.Add(this.lblEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(820, 480);
            this.Name = "FrmReportes";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Reportes";
            this.Load += new System.EventHandler(this.Cargar);
            this.pnlFiltros.ResumeLayout(false);
            this.pnlFiltros.PerformLayout();
            this.tabReportes.ResumeLayout(false);
            this.tabListaRaya.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvListaRaya)).EndInit();
            this.pnlAccionesRaya.ResumeLayout(false);
            this.pnlAccionesRaya.PerformLayout();
            this.tabContable.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvContable)).EndInit();
            this.pnlAccionesContable.ResumeLayout(false);
            this.pnlAccionesContable.PerformLayout();
            this.tabAcumulados.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAcumulados)).EndInit();
            this.pnlFiltroAcumulados.ResumeLayout(false);
            this.pnlFiltroAcumulados.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblEncabezado;
        private System.Windows.Forms.FlowLayoutPanel pnlFiltros;
        private System.Windows.Forms.Label lblEmpresaTitulo;
        private System.Windows.Forms.Label lblEmpresa;
        private System.Windows.Forms.Label lblPeriodoTitulo;
        private System.Windows.Forms.ComboBox cmbPeriodo;
        private System.Windows.Forms.TabControl tabReportes;
        private System.Windows.Forms.TabPage tabListaRaya;
        private System.Windows.Forms.DataGridView dgvListaRaya;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNumero;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrabajador;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDias;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPercepciones;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeducciones;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNeto;
        private System.Windows.Forms.Label lblTotales;
        private System.Windows.Forms.FlowLayoutPanel pnlAccionesRaya;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnExportarRaya;
        private System.Windows.Forms.Label lblDestinatario;
        private System.Windows.Forms.TextBox txtCorreo;
        private System.Windows.Forms.Button btnEnviar;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.TabPage tabContable;
        private System.Windows.Forms.DataGridView dgvContable;
        private System.Windows.Forms.DataGridViewTextBoxColumn colConCentro;
        private System.Windows.Forms.DataGridViewTextBoxColumn colConTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colConClave;
        private System.Windows.Forms.DataGridViewTextBoxColumn colConDescripcion;
        private System.Windows.Forms.DataGridViewTextBoxColumn colConTrabajadores;
        private System.Windows.Forms.DataGridViewTextBoxColumn colConGravado;
        private System.Windows.Forms.DataGridViewTextBoxColumn colConExento;
        private System.Windows.Forms.DataGridViewTextBoxColumn colConCargo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colConAbono;
        private System.Windows.Forms.Label lblTotalesContable;
        private System.Windows.Forms.FlowLayoutPanel pnlAccionesContable;
        private System.Windows.Forms.Button btnExportarContable;
        private System.Windows.Forms.TabPage tabAcumulados;
        private System.Windows.Forms.DataGridView dgvAcumulados;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAcuNumero;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAcuNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAcuRfc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAcuMeses;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAcuPercepciones;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAcuGravado;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAcuExento;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAcuIsr;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAcuSubsidio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAcuImss;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAcuDeducciones;
        private System.Windows.Forms.FlowLayoutPanel pnlFiltroAcumulados;
        private System.Windows.Forms.Label lblEjercicio;
        private System.Windows.Forms.ComboBox cmbEjercicio;
        private System.Windows.Forms.Button btnExportarAcumulados;
        private System.Windows.Forms.Label lblTotalesAcumulados;
    }
}
