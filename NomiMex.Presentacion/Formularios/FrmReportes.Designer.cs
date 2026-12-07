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
            System.Windows.Forms.DataGridViewCellStyle estiloGrupoTrabajadores = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloGrupoPercepciones = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloGrupoDeducciones = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloGrupoNeto = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlContenido = new System.Windows.Forms.Panel();
            this.pnlLineaEncabezado = new System.Windows.Forms.Panel();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlEncabezado = new System.Windows.Forms.Panel();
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
            this.colDepartamento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCentroCosto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDias = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPercepciones = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeducciones = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNeto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTotalesGrupo = new System.Windows.Forms.DataGridView();
            this.colGrupo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGrupoTrabajadores = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGrupoPercepciones = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGrupoDeducciones = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGrupoNeto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlFiltroRaya = new System.Windows.Forms.FlowLayoutPanel();
            this.lblBuscarRaya = new System.Windows.Forms.Label();
            this.txtBuscarRaya = new System.Windows.Forms.TextBox();
            this.lblDepartamentoRaya = new System.Windows.Forms.Label();
            this.cmbDepartamentoRaya = new System.Windows.Forms.ComboBox();
            this.lblCentroRaya = new System.Windows.Forms.Label();
            this.cmbCentroRaya = new System.Windows.Forms.ComboBox();
            this.lblAgruparRaya = new System.Windows.Forms.Label();
            this.cmbAgruparRaya = new System.Windows.Forms.ComboBox();
            this.btnLimpiarFiltrosRaya = new System.Windows.Forms.Button();
            this.btnExportarTotales = new System.Windows.Forms.Button();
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
            ((System.ComponentModel.ISupportInitialize)(this.dgvTotalesGrupo)).BeginInit();
            this.pnlFiltroRaya.SuspendLayout();
            this.pnlAccionesRaya.SuspendLayout();
            this.tabContable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContable)).BeginInit();
            this.pnlAccionesContable.SuspendLayout();
            this.tabAcumulados.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAcumulados)).BeginInit();
            this.pnlFiltroAcumulados.SuspendLayout();
            this.pnlEncabezado.SuspendLayout();
            this.pnlContenido.SuspendLayout();
            this.SuspendLayout();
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
            this.tabListaRaya.Controls.Add(this.dgvTotalesGrupo);
            this.tabListaRaya.Controls.Add(this.lblTotales);
            this.tabListaRaya.Controls.Add(this.pnlAccionesRaya);
            this.tabListaRaya.Controls.Add(this.pnlFiltroRaya);
            this.tabListaRaya.Controls.Add(this.lblEstado);
            this.tabListaRaya.Name = "tabListaRaya";
            this.tabListaRaya.Padding = new System.Windows.Forms.Padding(6);
            this.tabListaRaya.Text = "Lista de raya";
            this.tabListaRaya.UseVisualStyleBackColor = true;
            //
            // dgvListaRaya
            //
            this.dgvListaRaya.AutoGenerateColumns = false;
            this.dgvListaRaya.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvListaRaya.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvListaRaya.ReadOnly = true;
            this.dgvListaRaya.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colNumero, this.colTrabajador, this.colDepartamento, this.colCentroCosto, this.colDias, this.colPercepciones, this.colDeducciones, this.colNeto });
            this.dgvListaRaya.Name = "dgvListaRaya";
            this.dgvListaRaya.AllowUserToResizeRows = false;
            this.dgvListaRaya.BackgroundColor = System.Drawing.Color.White;
            this.dgvListaRaya.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvListaRaya.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvListaRaya.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvListaRaya.ColumnHeadersHeight = 34;
            this.dgvListaRaya.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvListaRaya.EnableHeadersVisualStyles = false;
            this.dgvListaRaya.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvListaRaya.RowHeadersVisible = false;
            this.dgvListaRaya.RowTemplate.Height = 28;
            this.dgvListaRaya.AllowUserToAddRows = false;
            this.dgvListaRaya.AllowUserToDeleteRows = false;
            this.dgvListaRaya.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvListaRaya.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvListaRaya.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvListaRaya.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvListaRaya.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvListaRaya.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvListaRaya.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvListaRaya.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dgvListaRaya.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvListaRaya.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.dgvListaRaya.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvListaRaya.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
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
            this.colTrabajador.FillWeight = 30F;
            this.colTrabajador.HeaderText = "Trabajador";
            this.colTrabajador.MinimumWidth = 55;
            this.colTrabajador.Name = "colTrabajador";
            this.colDepartamento.DataPropertyName = "Departamento";
            this.colDepartamento.FillWeight = 16F;
            this.colDepartamento.HeaderText = "Departamento";
            this.colDepartamento.MinimumWidth = 55;
            this.colDepartamento.Name = "colDepartamento";
            this.colCentroCosto.DataPropertyName = "CentroCosto";
            this.colCentroCosto.FillWeight = 16F;
            this.colCentroCosto.HeaderText = "Centro de costo";
            this.colCentroCosto.MinimumWidth = 55;
            this.colCentroCosto.Name = "colCentroCosto";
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
            // dgvTotalesGrupo
            //
            this.dgvTotalesGrupo.AutoGenerateColumns = false;
            this.dgvTotalesGrupo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTotalesGrupo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colGrupo, this.colGrupoTrabajadores, this.colGrupoPercepciones, this.colGrupoDeducciones, this.colGrupoNeto });
            this.dgvTotalesGrupo.Dock = System.Windows.Forms.DockStyle.Right;
            this.dgvTotalesGrupo.Name = "dgvTotalesGrupo";
            this.dgvTotalesGrupo.ReadOnly = true;
            this.dgvTotalesGrupo.Size = new System.Drawing.Size(420, 300);
            this.dgvTotalesGrupo.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTotalesGrupo_CellDoubleClick);
            this.dgvTotalesGrupo.AllowUserToResizeRows = false;
            this.dgvTotalesGrupo.BackgroundColor = System.Drawing.Color.White;
            this.dgvTotalesGrupo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTotalesGrupo.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvTotalesGrupo.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvTotalesGrupo.ColumnHeadersHeight = 34;
            this.dgvTotalesGrupo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvTotalesGrupo.EnableHeadersVisualStyles = false;
            this.dgvTotalesGrupo.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvTotalesGrupo.RowHeadersVisible = false;
            this.dgvTotalesGrupo.RowTemplate.Height = 28;
            this.dgvTotalesGrupo.AllowUserToAddRows = false;
            this.dgvTotalesGrupo.AllowUserToDeleteRows = false;
            this.dgvTotalesGrupo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTotalesGrupo.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvTotalesGrupo.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvTotalesGrupo.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvTotalesGrupo.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvTotalesGrupo.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvTotalesGrupo.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvTotalesGrupo.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dgvTotalesGrupo.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvTotalesGrupo.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.dgvTotalesGrupo.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvTotalesGrupo.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.colGrupo.DataPropertyName = "Grupo";
            this.colGrupo.FillWeight = 34F;
            this.colGrupo.HeaderText = "Departamento";
            this.colGrupo.MinimumWidth = 60;
            this.colGrupo.Name = "colGrupo";
            this.colGrupo.ToolTipText = "Doble clic para filtrar la lista por este grupo";
            estiloGrupoTrabajadores.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colGrupoTrabajadores.DataPropertyName = "Trabajadores";
            this.colGrupoTrabajadores.DefaultCellStyle = estiloGrupoTrabajadores;
            this.colGrupoTrabajadores.FillWeight = 12F;
            this.colGrupoTrabajadores.HeaderText = "Trab.";
            this.colGrupoTrabajadores.MinimumWidth = 40;
            this.colGrupoTrabajadores.Name = "colGrupoTrabajadores";
            estiloGrupoPercepciones.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloGrupoPercepciones.Format = "C2";
            this.colGrupoPercepciones.DataPropertyName = "Percepciones";
            this.colGrupoPercepciones.DefaultCellStyle = estiloGrupoPercepciones;
            this.colGrupoPercepciones.FillWeight = 18F;
            this.colGrupoPercepciones.HeaderText = "Percepciones";
            this.colGrupoPercepciones.MinimumWidth = 55;
            this.colGrupoPercepciones.Name = "colGrupoPercepciones";
            estiloGrupoDeducciones.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloGrupoDeducciones.Format = "C2";
            this.colGrupoDeducciones.DataPropertyName = "Deducciones";
            this.colGrupoDeducciones.DefaultCellStyle = estiloGrupoDeducciones;
            this.colGrupoDeducciones.FillWeight = 18F;
            this.colGrupoDeducciones.HeaderText = "Deducciones";
            this.colGrupoDeducciones.MinimumWidth = 55;
            this.colGrupoDeducciones.Name = "colGrupoDeducciones";
            estiloGrupoNeto.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            estiloGrupoNeto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            estiloGrupoNeto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            estiloGrupoNeto.Format = "C2";
            this.colGrupoNeto.DataPropertyName = "Neto";
            this.colGrupoNeto.DefaultCellStyle = estiloGrupoNeto;
            this.colGrupoNeto.FillWeight = 18F;
            this.colGrupoNeto.HeaderText = "Neto";
            this.colGrupoNeto.MinimumWidth = 55;
            this.colGrupoNeto.Name = "colGrupoNeto";
            //
            // pnlFiltroRaya
            //
            this.pnlFiltroRaya.AutoScroll = true;
            this.pnlFiltroRaya.Controls.Add(this.lblBuscarRaya);
            this.pnlFiltroRaya.Controls.Add(this.txtBuscarRaya);
            this.pnlFiltroRaya.Controls.Add(this.lblDepartamentoRaya);
            this.pnlFiltroRaya.Controls.Add(this.cmbDepartamentoRaya);
            this.pnlFiltroRaya.Controls.Add(this.lblCentroRaya);
            this.pnlFiltroRaya.Controls.Add(this.cmbCentroRaya);
            this.pnlFiltroRaya.Controls.Add(this.lblAgruparRaya);
            this.pnlFiltroRaya.Controls.Add(this.cmbAgruparRaya);
            this.pnlFiltroRaya.Controls.Add(this.btnLimpiarFiltrosRaya);
            this.pnlFiltroRaya.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltroRaya.Name = "pnlFiltroRaya";
            this.pnlFiltroRaya.Size = new System.Drawing.Size(940, 36);
            this.pnlFiltroRaya.WrapContents = false;
            //
            // lblBuscarRaya
            //
            this.lblBuscarRaya.AutoSize = true;
            this.lblBuscarRaya.Margin = new System.Windows.Forms.Padding(3, 8, 3, 0);
            this.lblBuscarRaya.Name = "lblBuscarRaya";
            this.lblBuscarRaya.Text = "Buscar:";
            //
            // txtBuscarRaya
            //
            this.txtBuscarRaya.MaxLength = 100;
            this.txtBuscarRaya.Name = "txtBuscarRaya";
            this.txtBuscarRaya.Size = new System.Drawing.Size(170, 23);
            this.txtBuscarRaya.TextChanged += new System.EventHandler(this.FiltroRaya_Changed);
            //
            // lblDepartamentoRaya
            //
            this.lblDepartamentoRaya.AutoSize = true;
            this.lblDepartamentoRaya.Margin = new System.Windows.Forms.Padding(10, 8, 3, 0);
            this.lblDepartamentoRaya.Name = "lblDepartamentoRaya";
            this.lblDepartamentoRaya.Text = "Departamento:";
            //
            // cmbDepartamentoRaya
            //
            this.cmbDepartamentoRaya.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDepartamentoRaya.Name = "cmbDepartamentoRaya";
            this.cmbDepartamentoRaya.Size = new System.Drawing.Size(170, 23);
            this.cmbDepartamentoRaya.SelectedIndexChanged += new System.EventHandler(this.FiltroRaya_Changed);
            //
            // lblCentroRaya
            //
            this.lblCentroRaya.AutoSize = true;
            this.lblCentroRaya.Margin = new System.Windows.Forms.Padding(10, 8, 3, 0);
            this.lblCentroRaya.Name = "lblCentroRaya";
            this.lblCentroRaya.Text = "Centro de costo:";
            //
            // cmbCentroRaya
            //
            this.cmbCentroRaya.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCentroRaya.Name = "cmbCentroRaya";
            this.cmbCentroRaya.Size = new System.Drawing.Size(170, 23);
            this.cmbCentroRaya.SelectedIndexChanged += new System.EventHandler(this.FiltroRaya_Changed);
            //
            // lblAgruparRaya
            //
            this.lblAgruparRaya.AutoSize = true;
            this.lblAgruparRaya.Margin = new System.Windows.Forms.Padding(10, 8, 3, 0);
            this.lblAgruparRaya.Name = "lblAgruparRaya";
            this.lblAgruparRaya.Text = "Subtotales por:";
            //
            // cmbAgruparRaya
            //
            this.cmbAgruparRaya.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAgruparRaya.Items.AddRange(new object[] {
            "Departamento",
            "Centro de costo"});
            this.cmbAgruparRaya.Name = "cmbAgruparRaya";
            this.cmbAgruparRaya.Size = new System.Drawing.Size(120, 23);
            this.cmbAgruparRaya.SelectedIndexChanged += new System.EventHandler(this.FiltroRaya_Changed);
            //
            // btnLimpiarFiltrosRaya
            //
            this.btnLimpiarFiltrosRaya.AutoSize = true;
            this.btnLimpiarFiltrosRaya.Margin = new System.Windows.Forms.Padding(10, 3, 3, 3);
            this.btnLimpiarFiltrosRaya.Name = "btnLimpiarFiltrosRaya";
            this.btnLimpiarFiltrosRaya.Text = "Quitar filtros";
            this.btnLimpiarFiltrosRaya.Click += new System.EventHandler(this.btnLimpiarFiltrosRaya_Click);
            this.btnLimpiarFiltrosRaya.BackColor = System.Drawing.Color.White;
            this.btnLimpiarFiltrosRaya.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpiarFiltrosRaya.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnLimpiarFiltrosRaya.FlatAppearance.BorderSize = 1;
            this.btnLimpiarFiltrosRaya.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiarFiltrosRaya.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnLimpiarFiltrosRaya.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnLimpiarFiltrosRaya.UseVisualStyleBackColor = false;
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
            this.pnlAccionesRaya.Controls.Add(this.btnExportarTotales);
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
            this.btnGuardar.BackColor = System.Drawing.Color.White;
            this.btnGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnGuardar.FlatAppearance.BorderSize = 1;
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnGuardar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnGuardar.UseVisualStyleBackColor = false;
            //
            // btnExportarRaya
            //
            this.btnExportarRaya.AutoSize = true;
            this.btnExportarRaya.Enabled = false;
            this.btnExportarRaya.Name = "btnExportarRaya";
            this.btnExportarRaya.Text = "Exportar a Excel";
            this.btnExportarRaya.Click += new System.EventHandler(this.btnExportarRaya_Click);
            this.btnExportarRaya.BackColor = System.Drawing.Color.White;
            this.btnExportarRaya.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportarRaya.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnExportarRaya.FlatAppearance.BorderSize = 1;
            this.btnExportarRaya.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportarRaya.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnExportarRaya.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnExportarRaya.UseVisualStyleBackColor = false;
            //
            // btnExportarTotales
            //
            this.btnExportarTotales.AutoSize = true;
            this.btnExportarTotales.Enabled = false;
            this.btnExportarTotales.Name = "btnExportarTotales";
            this.btnExportarTotales.Text = "Exportar subtotales";
            this.btnExportarTotales.Click += new System.EventHandler(this.btnExportarTotales_Click);
            this.btnExportarTotales.BackColor = System.Drawing.Color.White;
            this.btnExportarTotales.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportarTotales.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnExportarTotales.FlatAppearance.BorderSize = 1;
            this.btnExportarTotales.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportarTotales.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnExportarTotales.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnExportarTotales.UseVisualStyleBackColor = false;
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
            this.btnEnviar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnEnviar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEnviar.FlatAppearance.BorderSize = 0;
            this.btnEnviar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnviar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnEnviar.ForeColor = System.Drawing.Color.White;
            this.btnEnviar.UseVisualStyleBackColor = false;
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
            this.dgvContable.AutoGenerateColumns = false;
            this.dgvContable.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvContable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvContable.ReadOnly = true;
            this.dgvContable.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colConCentro, this.colConTipo, this.colConClave, this.colConDescripcion, this.colConTrabajadores,
                this.colConGravado, this.colConExento, this.colConCargo, this.colConAbono });
            this.dgvContable.Name = "dgvContable";
            this.dgvContable.AllowUserToResizeRows = false;
            this.dgvContable.BackgroundColor = System.Drawing.Color.White;
            this.dgvContable.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvContable.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvContable.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvContable.ColumnHeadersHeight = 34;
            this.dgvContable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvContable.EnableHeadersVisualStyles = false;
            this.dgvContable.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvContable.RowHeadersVisible = false;
            this.dgvContable.RowTemplate.Height = 28;
            this.dgvContable.AllowUserToAddRows = false;
            this.dgvContable.AllowUserToDeleteRows = false;
            this.dgvContable.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvContable.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvContable.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvContable.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvContable.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvContable.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvContable.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvContable.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dgvContable.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvContable.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.dgvContable.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvContable.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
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
            this.btnExportarContable.Click += new System.EventHandler(this.btnExportarContable_Click);
            this.btnExportarContable.BackColor = System.Drawing.Color.White;
            this.btnExportarContable.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportarContable.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnExportarContable.FlatAppearance.BorderSize = 1;
            this.btnExportarContable.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportarContable.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnExportarContable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnExportarContable.UseVisualStyleBackColor = false;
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
            this.dgvAcumulados.AutoGenerateColumns = false;
            this.dgvAcumulados.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAcumulados.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAcumulados.ReadOnly = true;
            this.dgvAcumulados.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colAcuNumero, this.colAcuNombre, this.colAcuRfc, this.colAcuMeses, this.colAcuPercepciones,
                this.colAcuGravado, this.colAcuExento, this.colAcuIsr, this.colAcuSubsidio, this.colAcuImss, this.colAcuDeducciones });
            this.dgvAcumulados.Name = "dgvAcumulados";
            this.dgvAcumulados.AllowUserToResizeRows = false;
            this.dgvAcumulados.BackgroundColor = System.Drawing.Color.White;
            this.dgvAcumulados.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvAcumulados.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvAcumulados.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvAcumulados.ColumnHeadersHeight = 34;
            this.dgvAcumulados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvAcumulados.EnableHeadersVisualStyles = false;
            this.dgvAcumulados.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvAcumulados.RowHeadersVisible = false;
            this.dgvAcumulados.RowTemplate.Height = 28;
            this.dgvAcumulados.AllowUserToAddRows = false;
            this.dgvAcumulados.AllowUserToDeleteRows = false;
            this.dgvAcumulados.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAcumulados.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvAcumulados.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvAcumulados.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvAcumulados.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.dgvAcumulados.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvAcumulados.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvAcumulados.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dgvAcumulados.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvAcumulados.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.dgvAcumulados.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvAcumulados.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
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
            this.cmbEjercicio.SelectedIndexChanged += new System.EventHandler(this.cmbEjercicio_SelectedIndexChanged);
            //
            // btnExportarAcumulados
            //
            this.btnExportarAcumulados.AutoSize = true;
            this.btnExportarAcumulados.Enabled = false;
            this.btnExportarAcumulados.Margin = new System.Windows.Forms.Padding(14, 3, 3, 3);
            this.btnExportarAcumulados.Name = "btnExportarAcumulados";
            this.btnExportarAcumulados.Text = "Exportar a Excel";
            this.btnExportarAcumulados.Click += new System.EventHandler(this.btnExportarAcumulados_Click);
            this.btnExportarAcumulados.BackColor = System.Drawing.Color.White;
            this.btnExportarAcumulados.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportarAcumulados.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnExportarAcumulados.FlatAppearance.BorderSize = 1;
            this.btnExportarAcumulados.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportarAcumulados.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnExportarAcumulados.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnExportarAcumulados.UseVisualStyleBackColor = false;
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
            this.pnlEncabezado.Size = new System.Drawing.Size(1000, 64);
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
            this.lblTitulo.Text = "Reportes de nómina";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(21, 38);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Lista de raya, póliza contable y acumulados con filtros y exportación a Excel o PDF.";
            // 
            // pnlLineaEncabezado
            // 
            this.pnlLineaEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.pnlLineaEncabezado.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlLineaEncabezado.Location = new System.Drawing.Point(0, 61);
            this.pnlLineaEncabezado.Name = "pnlLineaEncabezado";
            this.pnlLineaEncabezado.Size = new System.Drawing.Size(1000, 3);
            this.pnlLineaEncabezado.TabIndex = 2;
            // 
            // pnlContenido
            // 
            this.pnlContenido.Controls.Add(this.tabReportes);
            this.pnlContenido.Controls.Add(this.pnlFiltros);
            this.pnlContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContenido.Location = new System.Drawing.Point(0, 64);
            this.pnlContenido.Name = "pnlContenido";
            this.pnlContenido.Padding = new System.Windows.Forms.Padding(12);
            this.pnlContenido.Size = new System.Drawing.Size(1000, 602);
            this.pnlContenido.TabIndex = 1;
            //
            // FrmReportes
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1000, 666);
            this.Controls.Add(this.pnlContenido);
            this.Controls.Add(this.pnlEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(820, 480);
            this.Name = "FrmReportes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Reportes";
            this.Load += new System.EventHandler(this.Cargar);
            this.pnlFiltros.ResumeLayout(false);
            this.pnlFiltros.PerformLayout();
            this.tabReportes.ResumeLayout(false);
            this.tabListaRaya.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvListaRaya)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTotalesGrupo)).EndInit();
            this.pnlFiltroRaya.ResumeLayout(false);
            this.pnlFiltroRaya.PerformLayout();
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
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.pnlContenido.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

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
        private System.Windows.Forms.DataGridViewTextBoxColumn colDepartamento;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCentroCosto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDias;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPercepciones;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeducciones;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNeto;
        private System.Windows.Forms.DataGridView dgvTotalesGrupo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGrupo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGrupoTrabajadores;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGrupoPercepciones;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGrupoDeducciones;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGrupoNeto;
        private System.Windows.Forms.FlowLayoutPanel pnlFiltroRaya;
        private System.Windows.Forms.Label lblBuscarRaya;
        private System.Windows.Forms.TextBox txtBuscarRaya;
        private System.Windows.Forms.Label lblDepartamentoRaya;
        private System.Windows.Forms.ComboBox cmbDepartamentoRaya;
        private System.Windows.Forms.Label lblCentroRaya;
        private System.Windows.Forms.ComboBox cmbCentroRaya;
        private System.Windows.Forms.Label lblAgruparRaya;
        private System.Windows.Forms.ComboBox cmbAgruparRaya;
        private System.Windows.Forms.Button btnLimpiarFiltrosRaya;
        private System.Windows.Forms.Button btnExportarTotales;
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
        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Panel pnlLineaEncabezado;
        private System.Windows.Forms.Panel pnlContenido;
    }
}
