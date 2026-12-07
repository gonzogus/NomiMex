namespace NomiMex.Presentacion.Formularios
{
    partial class FrmProcNomina
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlLineaEncabezado = new System.Windows.Forms.Panel();
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmProcNomina));
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.pnlFlujo = new System.Windows.Forms.FlowLayoutPanel();
            this.lblPasoPeriodo = new System.Windows.Forms.Label();
            this.lblPasoIncidencias = new System.Windows.Forms.Label();
            this.lblPasoRevision = new System.Windows.Forms.Label();
            this.lblPasoCierre = new System.Windows.Forms.Label();
            this.lblPasoTimbrado = new System.Windows.Forms.Label();
            this.lblSiguientePaso = new System.Windows.Forms.Label();
            this.chkVerImpuestos = new System.Windows.Forms.CheckBox();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.splPrincipal = new System.Windows.Forms.SplitContainer();
            this.splIzquierdo = new System.Windows.Forms.SplitContainer();
            this.tlpParteA = new System.Windows.Forms.TableLayoutPanel();
            this.tlpIzquierdaA = new System.Windows.Forms.TableLayoutPanel();
            this.grpEmpresa = new System.Windows.Forms.GroupBox();
            this.tlpEmpresa = new System.Windows.Forms.TableLayoutPanel();
            this.lblEmpresa = new System.Windows.Forms.Label();
            this.lblEmpresaActual = new System.Windows.Forms.Label();
            this.lblRFCTitulo = new System.Windows.Forms.Label();
            this.lblRFC = new System.Windows.Forms.Label();
            this.lblRegistroPatronalTitulo = new System.Windows.Forms.Label();
            this.lblRegistroPatronal = new System.Windows.Forms.Label();
            this.lblPeriodicidad = new System.Windows.Forms.Label();
            this.cmbPeriodicidad = new System.Windows.Forms.ComboBox();
            this.grpPeriodoCalculo = new System.Windows.Forms.GroupBox();
            this.tlpPeriodoCalculo = new System.Windows.Forms.TableLayoutPanel();
            this.lblNumeroPeriodo = new System.Windows.Forms.Label();
            this.txtNumeroPeriodo = new System.Windows.Forms.TextBox();
            this.lblEjercicio = new System.Windows.Forms.Label();
            this.txtEjercicio = new System.Windows.Forms.TextBox();
            this.lblFechaInicio = new System.Windows.Forms.Label();
            this.txtFechaInicio = new System.Windows.Forms.TextBox();
            this.lblFechaFin = new System.Windows.Forms.Label();
            this.txtFechaFin = new System.Windows.Forms.TextBox();
            this.lblFechaPago = new System.Windows.Forms.Label();
            this.txtFechaPago = new System.Windows.Forms.TextBox();
            this.lblEstatusPeriodo = new System.Windows.Forms.Label();
            this.txtEstatusPeriodo = new System.Windows.Forms.TextBox();
            this.lblDiaDescanso = new System.Windows.Forms.Label();
            this.txtDiaDescanso = new System.Windows.Forms.TextBox();
            this.chkCalculaSeptimo = new System.Windows.Forms.CheckBox();
            this.lblFestivos = new System.Windows.Forms.Label();
            this.txtFestivos = new System.Windows.Forms.TextBox();
            this.grpPeriodosFiscal = new System.Windows.Forms.GroupBox();
            this.dgvPeriodosFiscal = new System.Windows.Forms.DataGridView();
            this.colPeriodoNumero = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPeriodoInicio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPeriodoFin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPeriodoEstatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnAgregarPeriodo = new System.Windows.Forms.Button();
            this.lblAvisoPeriodo = new System.Windows.Forms.Label();
            this.grpTrabajadores = new System.Windows.Forms.GroupBox();
            this.dgvEmpleadosPeriodo = new System.Windows.Forms.DataGridView();
            this.colEmpAlerta = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmpNumero = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmpNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmpPuesto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmpSalarioDiario = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmpPercepciones = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmpDeducciones = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmpNeto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmpEstatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bsEmpleadosPeriodo = new System.Windows.Forms.BindingSource(this.components);
            this.btnAgregarEmpleadoPeriodo = new System.Windows.Forms.Button();
            this.btnCargaIncidencias = new System.Windows.Forms.Button();
            this.tlpRecibo = new System.Windows.Forms.TableLayoutPanel();
            this.grpTrabajador = new System.Windows.Forms.GroupBox();
            this.tlpTrabajador = new System.Windows.Forms.TableLayoutPanel();
            this.lblNombreTitulo = new System.Windows.Forms.Label();
            this.lblNombreTrabajador = new System.Windows.Forms.Label();
            this.lblNumeroEmpleadoTitulo = new System.Windows.Forms.Label();
            this.lblNumeroEmpleado = new System.Windows.Forms.Label();
            this.lblRFCTrabajadorTitulo = new System.Windows.Forms.Label();
            this.lblRFCTrabajador = new System.Windows.Forms.Label();
            this.lblCURPTitulo = new System.Windows.Forms.Label();
            this.lblCURP = new System.Windows.Forms.Label();
            this.lblNSSTitulo = new System.Windows.Forms.Label();
            this.lblNSS = new System.Windows.Forms.Label();
            this.lblPuestoTitulo = new System.Windows.Forms.Label();
            this.lblPuestoDepartamento = new System.Windows.Forms.Label();
            this.lblSalarioDiarioTitulo = new System.Windows.Forms.Label();
            this.lblSalarioDiario = new System.Windows.Forms.Label();
            this.lblSBCTitulo = new System.Windows.Forms.Label();
            this.lblSBC = new System.Windows.Forms.Label();
            this.lblDiasPagadosTitulo = new System.Windows.Forms.Label();
            this.lblDiasPagados = new System.Windows.Forms.Label();
            this.tlpCuerpo = new System.Windows.Forms.TableLayoutPanel();
            this.grpPercepciones = new System.Windows.Forms.GroupBox();
            this.dgvPercepciones = new System.Windows.Forms.DataGridView();
            this.cmsMenuRecibo = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuAgregarIncidencia = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEditarDiasSemana = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQuitarConcepto = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRestaurarBase = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuVerCalculo = new System.Windows.Forms.ToolStripMenuItem();
            this.btnAgregarPercepcion = new System.Windows.Forms.Button();
            this.grpDeducciones = new System.Windows.Forms.GroupBox();
            this.dgvDeducciones = new System.Windows.Forms.DataGridView();
            this.btnAgregarDeduccion = new System.Windows.Forms.Button();
            this.tlpPie = new System.Windows.Forms.TableLayoutPanel();
            this.pnlNotas = new System.Windows.Forms.Panel();
            this.txtNotasRecibo = new System.Windows.Forms.TextBox();
            this.lblNotasRecibo = new System.Windows.Forms.Label();
            this.tlpTotales = new System.Windows.Forms.TableLayoutPanel();
            this.lblTotalPercepcionesTitulo = new System.Windows.Forms.Label();
            this.lblTotalPercepciones = new System.Windows.Forms.Label();
            this.lblTotalDeduccionesTitulo = new System.Windows.Forms.Label();
            this.lblTotalDeducciones = new System.Windows.Forms.Label();
            this.lblTotalPagarTitulo = new System.Windows.Forms.Label();
            this.lblTotalPagar = new System.Windows.Forms.Label();
            this.tlpAcciones = new System.Windows.Forms.TableLayoutPanel();
            this.btnRecalcularPeriodo = new System.Windows.Forms.Button();
            this.btnGuardarPreRecibos = new System.Windows.Forms.Button();
            this.btnVistaPrevia = new System.Windows.Forms.Button();
            this.btnImprimirTodos = new System.Windows.Forms.Button();
            this.btnReabrirCalculo = new System.Windows.Forms.Button();
            this.btnCerrarNomina = new System.Windows.Forms.Button();
            this.colPercClave = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPercConcepto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPercCantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPercGravado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPercExento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPercTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPercAlcance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDedClave = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDedConcepto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDedCantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDedGravado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDedExento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDedTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDedAlcance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.prnDocRecibo = new System.Drawing.Printing.PrintDocument();
            this.ppdRecibo = new System.Windows.Forms.PrintPreviewDialog();
            this.pnlEncabezado.SuspendLayout();
            this.pnlFlujo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splPrincipal)).BeginInit();
            this.splPrincipal.Panel1.SuspendLayout();
            this.splPrincipal.Panel2.SuspendLayout();
            this.splPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splIzquierdo)).BeginInit();
            this.splIzquierdo.Panel1.SuspendLayout();
            this.splIzquierdo.Panel2.SuspendLayout();
            this.splIzquierdo.SuspendLayout();
            this.tlpParteA.SuspendLayout();
            this.tlpIzquierdaA.SuspendLayout();
            this.grpEmpresa.SuspendLayout();
            this.tlpEmpresa.SuspendLayout();
            this.grpPeriodoCalculo.SuspendLayout();
            this.tlpPeriodoCalculo.SuspendLayout();
            this.grpPeriodosFiscal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPeriodosFiscal)).BeginInit();
            this.grpTrabajadores.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmpleadosPeriodo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsEmpleadosPeriodo)).BeginInit();
            this.tlpRecibo.SuspendLayout();
            this.grpTrabajador.SuspendLayout();
            this.tlpTrabajador.SuspendLayout();
            this.tlpCuerpo.SuspendLayout();
            this.grpPercepciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPercepciones)).BeginInit();
            this.cmsMenuRecibo.SuspendLayout();
            this.grpDeducciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDeducciones)).BeginInit();
            this.tlpPie.SuspendLayout();
            this.pnlNotas.SuspendLayout();
            this.tlpTotales.SuspendLayout();
            this.tlpAcciones.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlEncabezado
            // 
            this.pnlEncabezado.Controls.Add(this.pnlLineaEncabezado);
            this.pnlEncabezado.Controls.Add(this.chkVerImpuestos);
            this.pnlEncabezado.Controls.Add(this.lblSubtitulo);
            this.pnlEncabezado.Controls.Add(this.lblTitulo);
            this.pnlEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEncabezado.Location = new System.Drawing.Point(0, 0);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.TabIndex = 0;
            this.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            this.pnlEncabezado.Size = new System.Drawing.Size(1366, 64);
            this.pnlLineaEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.pnlLineaEncabezado.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlLineaEncabezado.Location = new System.Drawing.Point(0, 61);
            this.pnlLineaEncabezado.Name = "pnlLineaEncabezado";
            this.pnlLineaEncabezado.Size = new System.Drawing.Size(1366, 3);
            this.pnlLineaEncabezado.TabIndex = 3;
            // 
            // chkVerImpuestos
            // 
            this.chkVerImpuestos.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkVerImpuestos.AutoSize = true;
            this.chkVerImpuestos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkVerImpuestos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.chkVerImpuestos.Location = new System.Drawing.Point(1046, 20);
            this.chkVerImpuestos.Name = "chkVerImpuestos";
            this.chkVerImpuestos.Size = new System.Drawing.Size(300, 19);
            this.chkVerImpuestos.TabIndex = 2;
            this.chkVerImpuestos.Text = "Visualizar impuestos (Gravado / Exento / Alcance)";
            this.chkVerImpuestos.UseVisualStyleBackColor = true;
            this.chkVerImpuestos.CheckedChanged += new System.EventHandler(this.chkVerImpuestos_CheckedChanged);
            this.chkVerImpuestos.ForeColor = System.Drawing.Color.White;
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(482, 15);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Revise el pre-recibo de cada trabajador, capture incidencias y cierre la nómina d" +
    "el periodo.";
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(21, 38);
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(174, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Proceso de nómina";
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(20, 8);
            // 
            // pnlFlujo
            // 
            this.pnlFlujo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.pnlFlujo.Controls.Add(this.lblPasoPeriodo);
            this.pnlFlujo.Controls.Add(this.lblPasoIncidencias);
            this.pnlFlujo.Controls.Add(this.lblPasoRevision);
            this.pnlFlujo.Controls.Add(this.lblPasoCierre);
            this.pnlFlujo.Controls.Add(this.lblPasoTimbrado);
            this.pnlFlujo.Controls.Add(this.lblSiguientePaso);
            this.pnlFlujo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFlujo.Location = new System.Drawing.Point(0, 58);
            this.pnlFlujo.Name = "pnlFlujo";
            this.pnlFlujo.Padding = new System.Windows.Forms.Padding(14, 5, 6, 3);
            this.pnlFlujo.Size = new System.Drawing.Size(1366, 34);
            this.pnlFlujo.TabIndex = 1;
            this.pnlFlujo.WrapContents = false;
            // 
            // lblPasoPeriodo
            // 
            this.lblPasoPeriodo.AutoSize = true;
            this.lblPasoPeriodo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPasoPeriodo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblPasoPeriodo.Margin = new System.Windows.Forms.Padding(0, 3, 14, 0);
            this.lblPasoPeriodo.Name = "lblPasoPeriodo";
            this.lblPasoPeriodo.TabIndex = 0;
            this.lblPasoPeriodo.Text = "1. Periodo";
            // 
            // lblPasoIncidencias
            // 
            this.lblPasoIncidencias.AutoSize = true;
            this.lblPasoIncidencias.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPasoIncidencias.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblPasoIncidencias.Margin = new System.Windows.Forms.Padding(0, 3, 14, 0);
            this.lblPasoIncidencias.Name = "lblPasoIncidencias";
            this.lblPasoIncidencias.TabIndex = 1;
            this.lblPasoIncidencias.Text = "2. Incidencias";
            // 
            // lblPasoRevision
            // 
            this.lblPasoRevision.AutoSize = true;
            this.lblPasoRevision.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPasoRevision.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblPasoRevision.Margin = new System.Windows.Forms.Padding(0, 3, 14, 0);
            this.lblPasoRevision.Name = "lblPasoRevision";
            this.lblPasoRevision.TabIndex = 2;
            this.lblPasoRevision.Text = "3. Revisión y ajustes";
            // 
            // lblPasoCierre
            // 
            this.lblPasoCierre.AutoSize = true;
            this.lblPasoCierre.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPasoCierre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblPasoCierre.Margin = new System.Windows.Forms.Padding(0, 3, 14, 0);
            this.lblPasoCierre.Name = "lblPasoCierre";
            this.lblPasoCierre.TabIndex = 3;
            this.lblPasoCierre.Text = "4. Cierre";
            // 
            // lblPasoTimbrado
            // 
            this.lblPasoTimbrado.AutoSize = true;
            this.lblPasoTimbrado.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPasoTimbrado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblPasoTimbrado.Margin = new System.Windows.Forms.Padding(0, 3, 24, 0);
            this.lblPasoTimbrado.Name = "lblPasoTimbrado";
            this.lblPasoTimbrado.TabIndex = 4;
            this.lblPasoTimbrado.Text = "5. Timbrado CFDI";
            // 
            // lblSiguientePaso
            // 
            this.lblSiguientePaso.AutoSize = true;
            this.lblSiguientePaso.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblSiguientePaso.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.lblSiguientePaso.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.lblSiguientePaso.Name = "lblSiguientePaso";
            this.lblSiguientePaso.TabIndex = 5;
            this.lblSiguientePaso.Text = "Siguiente: seleccione la periodicidad y el periodo a procesar.";
            // 
            // splPrincipal
            // 
            this.splPrincipal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.splPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splPrincipal.Location = new System.Drawing.Point(0, 58);
            this.splPrincipal.Name = "splPrincipal";
            // 
            // splPrincipal.Panel1
            // 
            this.splPrincipal.Panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.splPrincipal.Panel1.Controls.Add(this.splIzquierdo);
            this.splPrincipal.Panel1MinSize = 480;
            // 
            // splPrincipal.Panel2
            // 
            this.splPrincipal.Panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.splPrincipal.Panel2.Controls.Add(this.tlpRecibo);
            this.splPrincipal.Panel2MinSize = 560;
            this.splPrincipal.Size = new System.Drawing.Size(1366, 710);
            this.splPrincipal.SplitterDistance = 650;
            this.splPrincipal.SplitterWidth = 5;
            this.splPrincipal.TabIndex = 2;
            // 
            // splIzquierdo
            // 
            this.splIzquierdo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.splIzquierdo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splIzquierdo.Location = new System.Drawing.Point(0, 0);
            this.splIzquierdo.Name = "splIzquierdo";
            this.splIzquierdo.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splIzquierdo.Panel1
            // 
            this.splIzquierdo.Panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.splIzquierdo.Panel1.Controls.Add(this.tlpParteA);
            this.splIzquierdo.Panel1MinSize = 340;
            // 
            // splIzquierdo.Panel2
            // 
            this.splIzquierdo.Panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.splIzquierdo.Panel2.Controls.Add(this.grpTrabajadores);
            this.splIzquierdo.Panel2MinSize = 140;
            this.splIzquierdo.Size = new System.Drawing.Size(650, 710);
            this.splIzquierdo.SplitterDistance = 372;
            this.splIzquierdo.SplitterWidth = 5;
            this.splIzquierdo.TabIndex = 0;
            // 
            // tlpParteA
            // 
            this.tlpParteA.ColumnCount = 2;
            this.tlpParteA.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpParteA.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpParteA.Controls.Add(this.tlpIzquierdaA, 0, 0);
            this.tlpParteA.Controls.Add(this.grpPeriodosFiscal, 1, 0);
            this.tlpParteA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpParteA.Location = new System.Drawing.Point(0, 0);
            this.tlpParteA.Name = "tlpParteA";
            this.tlpParteA.Padding = new System.Windows.Forms.Padding(6);
            this.tlpParteA.RowCount = 1;
            this.tlpParteA.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpParteA.Size = new System.Drawing.Size(650, 372);
            this.tlpParteA.TabIndex = 0;
            // 
            // tlpIzquierdaA
            // 
            this.tlpIzquierdaA.ColumnCount = 1;
            this.tlpIzquierdaA.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpIzquierdaA.Controls.Add(this.grpEmpresa, 0, 0);
            this.tlpIzquierdaA.Controls.Add(this.grpPeriodoCalculo, 0, 1);
            this.tlpIzquierdaA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpIzquierdaA.Location = new System.Drawing.Point(9, 9);
            this.tlpIzquierdaA.Margin = new System.Windows.Forms.Padding(3, 3, 6, 3);
            this.tlpIzquierdaA.Name = "tlpIzquierdaA";
            this.tlpIzquierdaA.RowCount = 2;
            this.tlpIzquierdaA.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 134F));
            this.tlpIzquierdaA.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpIzquierdaA.Size = new System.Drawing.Size(310, 354);
            this.tlpIzquierdaA.TabIndex = 0;
            // 
            // grpEmpresa
            // 
            this.grpEmpresa.Controls.Add(this.tlpEmpresa);
            this.grpEmpresa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpEmpresa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.grpEmpresa.Location = new System.Drawing.Point(3, 3);
            this.grpEmpresa.Name = "grpEmpresa";
            this.grpEmpresa.Padding = new System.Windows.Forms.Padding(6, 2, 6, 4);
            this.grpEmpresa.Size = new System.Drawing.Size(304, 128);
            this.grpEmpresa.TabIndex = 0;
            this.grpEmpresa.TabStop = false;
            this.grpEmpresa.Text = "Empresa";
            // 
            // tlpEmpresa
            // 
            this.tlpEmpresa.ColumnCount = 2;
            this.tlpEmpresa.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpEmpresa.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpEmpresa.Controls.Add(this.lblEmpresa, 0, 0);
            this.tlpEmpresa.Controls.Add(this.lblEmpresaActual, 1, 0);
            this.tlpEmpresa.Controls.Add(this.lblRFCTitulo, 0, 1);
            this.tlpEmpresa.Controls.Add(this.lblRFC, 1, 1);
            this.tlpEmpresa.Controls.Add(this.lblRegistroPatronalTitulo, 0, 2);
            this.tlpEmpresa.Controls.Add(this.lblRegistroPatronal, 1, 2);
            this.tlpEmpresa.Controls.Add(this.lblPeriodicidad, 0, 3);
            this.tlpEmpresa.Controls.Add(this.cmbPeriodicidad, 1, 3);
            this.tlpEmpresa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpEmpresa.Location = new System.Drawing.Point(6, 18);
            this.tlpEmpresa.Name = "tlpEmpresa";
            this.tlpEmpresa.RowCount = 4;
            this.tlpEmpresa.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpEmpresa.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpEmpresa.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpEmpresa.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpEmpresa.Size = new System.Drawing.Size(292, 106);
            this.tlpEmpresa.TabIndex = 0;
            // 
            // lblEmpresa
            // 
            this.lblEmpresa.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblEmpresa.AutoSize = true;
            this.lblEmpresa.Location = new System.Drawing.Point(3, 5);
            this.lblEmpresa.Name = "lblEmpresa";
            this.lblEmpresa.Size = new System.Drawing.Size(52, 15);
            this.lblEmpresa.TabIndex = 0;
            this.lblEmpresa.Text = "Empresa";
            // 
            // lblEmpresaActual
            // 
            this.lblEmpresaActual.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblEmpresaActual.AutoEllipsis = true;
            this.lblEmpresaActual.Location = new System.Drawing.Point(86, 3);
            this.lblEmpresaActual.Name = "lblEmpresaActual";
            this.lblEmpresaActual.Size = new System.Drawing.Size(203, 23);
            // 
            // lblRFCTitulo
            // 
            this.lblRFCTitulo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblRFCTitulo.AutoSize = true;
            this.lblRFCTitulo.Location = new System.Drawing.Point(3, 31);
            this.lblRFCTitulo.Name = "lblRFCTitulo";
            this.lblRFCTitulo.Size = new System.Drawing.Size(28, 15);
            this.lblRFCTitulo.TabIndex = 1;
            this.lblRFCTitulo.Text = "RFC";
            // 
            // lblRFC
            // 
            this.lblRFC.AutoEllipsis = true;
            this.lblRFC.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRFC.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRFC.Location = new System.Drawing.Point(86, 26);
            this.lblRFC.Name = "lblRFC";
            this.lblRFC.Size = new System.Drawing.Size(203, 26);
            this.lblRFC.TabIndex = 2;
            this.lblRFC.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRegistroPatronalTitulo
            // 
            this.lblRegistroPatronalTitulo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblRegistroPatronalTitulo.AutoSize = true;
            this.lblRegistroPatronalTitulo.Location = new System.Drawing.Point(3, 57);
            this.lblRegistroPatronalTitulo.Name = "lblRegistroPatronalTitulo";
            this.lblRegistroPatronalTitulo.Size = new System.Drawing.Size(77, 15);
            this.lblRegistroPatronalTitulo.TabIndex = 3;
            this.lblRegistroPatronalTitulo.Text = "Reg. patronal";
            // 
            // lblRegistroPatronal
            // 
            this.lblRegistroPatronal.AutoEllipsis = true;
            this.lblRegistroPatronal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRegistroPatronal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRegistroPatronal.Location = new System.Drawing.Point(86, 52);
            this.lblRegistroPatronal.Name = "lblRegistroPatronal";
            this.lblRegistroPatronal.Size = new System.Drawing.Size(203, 26);
            this.lblRegistroPatronal.TabIndex = 4;
            this.lblRegistroPatronal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPeriodicidad
            // 
            this.lblPeriodicidad.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPeriodicidad.AutoSize = true;
            this.lblPeriodicidad.Location = new System.Drawing.Point(3, 84);
            this.lblPeriodicidad.Name = "lblPeriodicidad";
            this.lblPeriodicidad.Size = new System.Drawing.Size(73, 15);
            this.lblPeriodicidad.TabIndex = 5;
            this.lblPeriodicidad.Text = "Periodicidad";
            // 
            // cmbPeriodicidad
            // 
            this.cmbPeriodicidad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbPeriodicidad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPeriodicidad.FormattingEnabled = true;
            this.cmbPeriodicidad.Location = new System.Drawing.Point(86, 81);
            this.cmbPeriodicidad.Name = "cmbPeriodicidad";
            this.cmbPeriodicidad.Size = new System.Drawing.Size(203, 23);
            this.cmbPeriodicidad.TabIndex = 6;
            this.cmbPeriodicidad.SelectedIndexChanged += new System.EventHandler(this.cmbPeriodicidad_SelectedIndexChanged);
            // 
            // grpPeriodoCalculo
            // 
            this.grpPeriodoCalculo.Controls.Add(this.tlpPeriodoCalculo);
            this.grpPeriodoCalculo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpPeriodoCalculo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.grpPeriodoCalculo.Location = new System.Drawing.Point(3, 137);
            this.grpPeriodoCalculo.Name = "grpPeriodoCalculo";
            this.grpPeriodoCalculo.Padding = new System.Windows.Forms.Padding(6, 2, 6, 4);
            this.grpPeriodoCalculo.Size = new System.Drawing.Size(304, 214);
            this.grpPeriodoCalculo.TabIndex = 1;
            this.grpPeriodoCalculo.TabStop = false;
            this.grpPeriodoCalculo.Text = "Periodo en cálculo (solo lectura)";
            // 
            // tlpPeriodoCalculo
            // 
            this.tlpPeriodoCalculo.ColumnCount = 4;
            this.tlpPeriodoCalculo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpPeriodoCalculo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpPeriodoCalculo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpPeriodoCalculo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpPeriodoCalculo.Controls.Add(this.lblNumeroPeriodo, 0, 0);
            this.tlpPeriodoCalculo.Controls.Add(this.txtNumeroPeriodo, 1, 0);
            this.tlpPeriodoCalculo.Controls.Add(this.lblEjercicio, 2, 0);
            this.tlpPeriodoCalculo.Controls.Add(this.txtEjercicio, 3, 0);
            this.tlpPeriodoCalculo.Controls.Add(this.lblFechaInicio, 0, 1);
            this.tlpPeriodoCalculo.Controls.Add(this.txtFechaInicio, 1, 1);
            this.tlpPeriodoCalculo.Controls.Add(this.lblFechaFin, 2, 1);
            this.tlpPeriodoCalculo.Controls.Add(this.txtFechaFin, 3, 1);
            this.tlpPeriodoCalculo.Controls.Add(this.lblFechaPago, 0, 2);
            this.tlpPeriodoCalculo.Controls.Add(this.txtFechaPago, 1, 2);
            this.tlpPeriodoCalculo.Controls.Add(this.lblEstatusPeriodo, 2, 2);
            this.tlpPeriodoCalculo.Controls.Add(this.txtEstatusPeriodo, 3, 2);
            this.tlpPeriodoCalculo.Controls.Add(this.lblDiaDescanso, 0, 3);
            this.tlpPeriodoCalculo.Controls.Add(this.txtDiaDescanso, 1, 3);
            this.tlpPeriodoCalculo.Controls.Add(this.chkCalculaSeptimo, 2, 3);
            this.tlpPeriodoCalculo.Controls.Add(this.lblFestivos, 0, 4);
            this.tlpPeriodoCalculo.Controls.Add(this.txtFestivos, 1, 4);
            this.tlpPeriodoCalculo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPeriodoCalculo.Location = new System.Drawing.Point(6, 18);
            this.tlpPeriodoCalculo.Name = "tlpPeriodoCalculo";
            this.tlpPeriodoCalculo.RowCount = 5;
            this.tlpPeriodoCalculo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tlpPeriodoCalculo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tlpPeriodoCalculo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tlpPeriodoCalculo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tlpPeriodoCalculo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPeriodoCalculo.Size = new System.Drawing.Size(292, 192);
            this.tlpPeriodoCalculo.TabIndex = 0;
            // 
            // lblNumeroPeriodo
            // 
            this.lblNumeroPeriodo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNumeroPeriodo.AutoSize = true;
            this.lblNumeroPeriodo.Location = new System.Drawing.Point(3, 6);
            this.lblNumeroPeriodo.Name = "lblNumeroPeriodo";
            this.lblNumeroPeriodo.Size = new System.Drawing.Size(48, 15);
            this.lblNumeroPeriodo.TabIndex = 0;
            this.lblNumeroPeriodo.Text = "Periodo";
            // 
            // txtNumeroPeriodo
            // 
            this.txtNumeroPeriodo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNumeroPeriodo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtNumeroPeriodo.Location = new System.Drawing.Point(66, 3);
            this.txtNumeroPeriodo.Name = "txtNumeroPeriodo";
            this.txtNumeroPeriodo.ReadOnly = true;
            this.txtNumeroPeriodo.Size = new System.Drawing.Size(80, 23);
            this.txtNumeroPeriodo.TabIndex = 1;
            this.txtNumeroPeriodo.TabStop = false;
            // 
            // lblEjercicio
            // 
            this.lblEjercicio.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblEjercicio.AutoSize = true;
            this.lblEjercicio.Location = new System.Drawing.Point(152, 6);
            this.lblEjercicio.Name = "lblEjercicio";
            this.lblEjercicio.Size = new System.Drawing.Size(51, 15);
            this.lblEjercicio.TabIndex = 2;
            this.lblEjercicio.Text = "Ejercicio";
            // 
            // txtEjercicio
            // 
            this.txtEjercicio.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEjercicio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtEjercicio.Location = new System.Drawing.Point(209, 3);
            this.txtEjercicio.Name = "txtEjercicio";
            this.txtEjercicio.ReadOnly = true;
            this.txtEjercicio.Size = new System.Drawing.Size(80, 23);
            this.txtEjercicio.TabIndex = 3;
            this.txtEjercicio.TabStop = false;
            // 
            // lblFechaInicio
            // 
            this.lblFechaInicio.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblFechaInicio.AutoSize = true;
            this.lblFechaInicio.Location = new System.Drawing.Point(3, 34);
            this.lblFechaInicio.Name = "lblFechaInicio";
            this.lblFechaInicio.Size = new System.Drawing.Size(36, 15);
            this.lblFechaInicio.TabIndex = 4;
            this.lblFechaInicio.Text = "Inicio";
            // 
            // txtFechaInicio
            // 
            this.txtFechaInicio.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFechaInicio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtFechaInicio.Location = new System.Drawing.Point(66, 31);
            this.txtFechaInicio.Name = "txtFechaInicio";
            this.txtFechaInicio.ReadOnly = true;
            this.txtFechaInicio.Size = new System.Drawing.Size(80, 23);
            this.txtFechaInicio.TabIndex = 5;
            this.txtFechaInicio.TabStop = false;
            // 
            // lblFechaFin
            // 
            this.lblFechaFin.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblFechaFin.AutoSize = true;
            this.lblFechaFin.Location = new System.Drawing.Point(152, 34);
            this.lblFechaFin.Name = "lblFechaFin";
            this.lblFechaFin.Size = new System.Drawing.Size(23, 15);
            this.lblFechaFin.TabIndex = 6;
            this.lblFechaFin.Text = "Fin";
            // 
            // txtFechaFin
            // 
            this.txtFechaFin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFechaFin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtFechaFin.Location = new System.Drawing.Point(209, 31);
            this.txtFechaFin.Name = "txtFechaFin";
            this.txtFechaFin.ReadOnly = true;
            this.txtFechaFin.Size = new System.Drawing.Size(80, 23);
            this.txtFechaFin.TabIndex = 7;
            this.txtFechaFin.TabStop = false;
            // 
            // lblFechaPago
            // 
            this.lblFechaPago.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblFechaPago.AutoSize = true;
            this.lblFechaPago.Location = new System.Drawing.Point(3, 62);
            this.lblFechaPago.Name = "lblFechaPago";
            this.lblFechaPago.Size = new System.Drawing.Size(34, 15);
            this.lblFechaPago.TabIndex = 8;
            this.lblFechaPago.Text = "Pago";
            // 
            // txtFechaPago
            // 
            this.txtFechaPago.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFechaPago.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtFechaPago.Location = new System.Drawing.Point(66, 59);
            this.txtFechaPago.Name = "txtFechaPago";
            this.txtFechaPago.ReadOnly = true;
            this.txtFechaPago.Size = new System.Drawing.Size(80, 23);
            this.txtFechaPago.TabIndex = 9;
            this.txtFechaPago.TabStop = false;
            // 
            // lblEstatusPeriodo
            // 
            this.lblEstatusPeriodo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblEstatusPeriodo.AutoSize = true;
            this.lblEstatusPeriodo.Location = new System.Drawing.Point(152, 62);
            this.lblEstatusPeriodo.Name = "lblEstatusPeriodo";
            this.lblEstatusPeriodo.Size = new System.Drawing.Size(44, 15);
            this.lblEstatusPeriodo.TabIndex = 10;
            this.lblEstatusPeriodo.Text = "Estatus";
            // 
            // txtEstatusPeriodo
            // 
            this.txtEstatusPeriodo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEstatusPeriodo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtEstatusPeriodo.Location = new System.Drawing.Point(209, 59);
            this.txtEstatusPeriodo.Name = "txtEstatusPeriodo";
            this.txtEstatusPeriodo.ReadOnly = true;
            this.txtEstatusPeriodo.Size = new System.Drawing.Size(80, 23);
            this.txtEstatusPeriodo.TabIndex = 11;
            this.txtEstatusPeriodo.TabStop = false;
            // 
            // lblDiaDescanso
            // 
            this.lblDiaDescanso.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDiaDescanso.AutoSize = true;
            this.lblDiaDescanso.Location = new System.Drawing.Point(3, 90);
            this.lblDiaDescanso.Name = "lblDiaDescanso";
            this.lblDiaDescanso.Size = new System.Drawing.Size(57, 15);
            this.lblDiaDescanso.TabIndex = 12;
            this.lblDiaDescanso.Text = "Descanso";
            // 
            // txtDiaDescanso
            // 
            this.txtDiaDescanso.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDiaDescanso.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtDiaDescanso.Location = new System.Drawing.Point(66, 87);
            this.txtDiaDescanso.Name = "txtDiaDescanso";
            this.txtDiaDescanso.ReadOnly = true;
            this.txtDiaDescanso.Size = new System.Drawing.Size(80, 23);
            this.txtDiaDescanso.TabIndex = 13;
            this.txtDiaDescanso.TabStop = false;
            // 
            // chkCalculaSeptimo
            // 
            this.chkCalculaSeptimo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.chkCalculaSeptimo.AutoSize = true;
            this.tlpPeriodoCalculo.SetColumnSpan(this.chkCalculaSeptimo, 2);
            this.chkCalculaSeptimo.Enabled = false;
            this.chkCalculaSeptimo.Location = new System.Drawing.Point(152, 88);
            this.chkCalculaSeptimo.Name = "chkCalculaSeptimo";
            this.chkCalculaSeptimo.Size = new System.Drawing.Size(134, 19);
            this.chkCalculaSeptimo.TabIndex = 14;
            this.chkCalculaSeptimo.Text = "¿Se calcula 7mo día?";
            this.chkCalculaSeptimo.UseVisualStyleBackColor = true;
            // 
            // lblFestivos
            // 
            this.lblFestivos.AutoSize = true;
            this.lblFestivos.Location = new System.Drawing.Point(3, 120);
            this.lblFestivos.Margin = new System.Windows.Forms.Padding(3, 8, 3, 0);
            this.lblFestivos.Name = "lblFestivos";
            this.lblFestivos.Size = new System.Drawing.Size(49, 15);
            this.lblFestivos.TabIndex = 15;
            this.lblFestivos.Text = "Festivos";
            // 
            // txtFestivos
            // 
            this.txtFestivos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tlpPeriodoCalculo.SetColumnSpan(this.txtFestivos, 3);
            this.txtFestivos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtFestivos.Location = new System.Drawing.Point(66, 115);
            this.txtFestivos.Multiline = true;
            this.txtFestivos.Name = "txtFestivos";
            this.txtFestivos.ReadOnly = true;
            this.txtFestivos.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtFestivos.Size = new System.Drawing.Size(223, 74);
            this.txtFestivos.TabIndex = 16;
            this.txtFestivos.TabStop = false;
            // 
            // grpPeriodosFiscal
            // 
            this.grpPeriodosFiscal.Controls.Add(this.dgvPeriodosFiscal);
            this.grpPeriodosFiscal.Controls.Add(this.btnAgregarPeriodo);
            this.grpPeriodosFiscal.Controls.Add(this.lblAvisoPeriodo);
            this.grpPeriodosFiscal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpPeriodosFiscal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.grpPeriodosFiscal.Location = new System.Drawing.Point(328, 9);
            this.grpPeriodosFiscal.Name = "grpPeriodosFiscal";
            this.grpPeriodosFiscal.Padding = new System.Windows.Forms.Padding(6, 2, 6, 6);
            this.grpPeriodosFiscal.Size = new System.Drawing.Size(313, 354);
            this.grpPeriodosFiscal.TabIndex = 1;
            this.grpPeriodosFiscal.TabStop = false;
            this.grpPeriodosFiscal.Text = "Periodos del ejercicio fiscal";
            // 
            // dgvPeriodosFiscal
            // 
            this.dgvPeriodosFiscal.AutoGenerateColumns = false;
            this.dgvPeriodosFiscal.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            this.dgvPeriodosFiscal.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvPeriodosFiscal.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPeriodoNumero,
            this.colPeriodoInicio,
            this.colPeriodoFin,
            this.colPeriodoEstatus});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            this.dgvPeriodosFiscal.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvPeriodosFiscal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPeriodosFiscal.Location = new System.Drawing.Point(6, 63);
            this.dgvPeriodosFiscal.MultiSelect = false;
            this.dgvPeriodosFiscal.Name = "dgvPeriodosFiscal";
            this.dgvPeriodosFiscal.ReadOnly = true;
            this.dgvPeriodosFiscal.Size = new System.Drawing.Size(301, 239);
            this.dgvPeriodosFiscal.TabIndex = 1;
            this.dgvPeriodosFiscal.SelectionChanged += new System.EventHandler(this.dgvPeriodosFiscal_SelectionChanged);
            this.dgvPeriodosFiscal.AllowUserToResizeRows = false;
            this.dgvPeriodosFiscal.BackgroundColor = System.Drawing.Color.White;
            this.dgvPeriodosFiscal.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvPeriodosFiscal.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvPeriodosFiscal.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvPeriodosFiscal.ColumnHeadersHeight = 34;
            this.dgvPeriodosFiscal.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvPeriodosFiscal.EnableHeadersVisualStyles = false;
            this.dgvPeriodosFiscal.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvPeriodosFiscal.RowHeadersVisible = false;
            this.dgvPeriodosFiscal.RowTemplate.Height = 28;
            this.dgvPeriodosFiscal.AllowUserToAddRows = false;
            this.dgvPeriodosFiscal.AllowUserToDeleteRows = false;
            this.dgvPeriodosFiscal.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPeriodosFiscal.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            // 
            // colPeriodoNumero
            // 
            this.colPeriodoNumero.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colPeriodoNumero.DataPropertyName = "NumeroPeriodo";
            this.colPeriodoNumero.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colPeriodoNumero.FillWeight = 14F;
            this.colPeriodoNumero.HeaderText = "Periodo";
            this.colPeriodoNumero.MinimumWidth = 70;
            this.colPeriodoNumero.Name = "colPeriodoNumero";
            this.colPeriodoNumero.ReadOnly = true;
            this.colPeriodoNumero.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colPeriodoInicio
            // 
            this.colPeriodoInicio.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colPeriodoInicio.DataPropertyName = "FechaInicio";
            this.colPeriodoInicio.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colPeriodoInicio.DefaultCellStyle.Format = "dd/MM/yyyy";
            this.colPeriodoInicio.FillWeight = 28F;
            this.colPeriodoInicio.HeaderText = "Inicio";
            this.colPeriodoInicio.MinimumWidth = 85;
            this.colPeriodoInicio.Name = "colPeriodoInicio";
            this.colPeriodoInicio.ReadOnly = true;
            this.colPeriodoInicio.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colPeriodoFin
            // 
            this.colPeriodoFin.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colPeriodoFin.DataPropertyName = "FechaFin";
            this.colPeriodoFin.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colPeriodoFin.DefaultCellStyle.Format = "dd/MM/yyyy";
            this.colPeriodoFin.FillWeight = 28F;
            this.colPeriodoFin.HeaderText = "Fin";
            this.colPeriodoFin.MinimumWidth = 85;
            this.colPeriodoFin.Name = "colPeriodoFin";
            this.colPeriodoFin.ReadOnly = true;
            this.colPeriodoFin.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colPeriodoEstatus
            // 
            this.colPeriodoEstatus.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colPeriodoEstatus.DataPropertyName = "EstatusGeneral";
            this.colPeriodoEstatus.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colPeriodoEstatus.FillWeight = 30F;
            this.colPeriodoEstatus.HeaderText = "Estatus";
            this.colPeriodoEstatus.MinimumWidth = 80;
            this.colPeriodoEstatus.Name = "colPeriodoEstatus";
            this.colPeriodoEstatus.ReadOnly = true;
            this.colPeriodoEstatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // btnAgregarPeriodo
            // 
            this.btnAgregarPeriodo.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAgregarPeriodo.Location = new System.Drawing.Point(6, 18);
            this.btnAgregarPeriodo.Name = "btnAgregarPeriodo";
            this.btnAgregarPeriodo.Size = new System.Drawing.Size(301, 45);
            this.btnAgregarPeriodo.TabIndex = 0;
            this.btnAgregarPeriodo.Text = "Agregar periodo especial (SAT 99)";
            this.btnAgregarPeriodo.Click += new System.EventHandler(this.btnAgregarPeriodo_Click);
            this.btnAgregarPeriodo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnAgregarPeriodo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAgregarPeriodo.FlatAppearance.BorderSize = 0;
            this.btnAgregarPeriodo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregarPeriodo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnAgregarPeriodo.ForeColor = System.Drawing.Color.White;
            this.btnAgregarPeriodo.UseVisualStyleBackColor = false;
            // 
            // lblAvisoPeriodo
            // 
            this.lblAvisoPeriodo.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblAvisoPeriodo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblAvisoPeriodo.Location = new System.Drawing.Point(6, 302);
            this.lblAvisoPeriodo.Name = "lblAvisoPeriodo";
            this.lblAvisoPeriodo.Size = new System.Drawing.Size(301, 46);
            this.lblAvisoPeriodo.TabIndex = 2;
            this.lblAvisoPeriodo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpTrabajadores
            // 
            this.grpTrabajadores.Controls.Add(this.dgvEmpleadosPeriodo);
            this.grpTrabajadores.Controls.Add(this.btnAgregarEmpleadoPeriodo);
            this.grpTrabajadores.Controls.Add(this.btnCargaIncidencias);
            this.grpTrabajadores.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpTrabajadores.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.grpTrabajadores.Location = new System.Drawing.Point(0, 0);
            this.grpTrabajadores.Name = "grpTrabajadores";
            this.grpTrabajadores.Padding = new System.Windows.Forms.Padding(8, 2, 8, 8);
            this.grpTrabajadores.Size = new System.Drawing.Size(650, 333);
            this.grpTrabajadores.TabIndex = 0;
            this.grpTrabajadores.TabStop = false;
            this.grpTrabajadores.Text = "Trabajadores del periodo en proceso";
            // 
            // dgvEmpleadosPeriodo
            // 
            this.dgvEmpleadosPeriodo.AutoGenerateColumns = false;
            this.dgvEmpleadosPeriodo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            this.dgvEmpleadosPeriodo.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvEmpleadosPeriodo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colEmpAlerta,
            this.colEmpNumero,
            this.colEmpNombre,
            this.colEmpPuesto,
            this.colEmpSalarioDiario,
            this.colEmpPercepciones,
            this.colEmpDeducciones,
            this.colEmpNeto,
            this.colEmpEstatus});
            this.dgvEmpleadosPeriodo.DataSource = this.bsEmpleadosPeriodo;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.White;
            this.dgvEmpleadosPeriodo.DefaultCellStyle = dataGridViewCellStyle8;
            this.dgvEmpleadosPeriodo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvEmpleadosPeriodo.Location = new System.Drawing.Point(8, 48);
            this.dgvEmpleadosPeriodo.MultiSelect = false;
            this.dgvEmpleadosPeriodo.Name = "dgvEmpleadosPeriodo";
            this.dgvEmpleadosPeriodo.ReadOnly = true;
            this.dgvEmpleadosPeriodo.Size = new System.Drawing.Size(634, 277);
            this.dgvEmpleadosPeriodo.TabIndex = 2;
            this.dgvEmpleadosPeriodo.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvEmpleadosPeriodo_CellFormatting);
            this.dgvEmpleadosPeriodo.SelectionChanged += new System.EventHandler(this.dgvEmpleadosPeriodo_SelectionChanged);
            this.dgvEmpleadosPeriodo.AllowUserToResizeRows = false;
            this.dgvEmpleadosPeriodo.BackgroundColor = System.Drawing.Color.White;
            this.dgvEmpleadosPeriodo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvEmpleadosPeriodo.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvEmpleadosPeriodo.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvEmpleadosPeriodo.ColumnHeadersHeight = 42;
            this.dgvEmpleadosPeriodo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvEmpleadosPeriodo.EnableHeadersVisualStyles = false;
            this.dgvEmpleadosPeriodo.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvEmpleadosPeriodo.RowHeadersVisible = false;
            this.dgvEmpleadosPeriodo.RowTemplate.Height = 28;
            this.dgvEmpleadosPeriodo.AllowUserToAddRows = false;
            this.dgvEmpleadosPeriodo.AllowUserToDeleteRows = false;
            this.dgvEmpleadosPeriodo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEmpleadosPeriodo.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            // 
            // colEmpAlerta
            // 
            this.colEmpAlerta.DataPropertyName = "IndicadorAlerta";
            this.colEmpAlerta.FillWeight = 3F;
            this.colEmpAlerta.HeaderText = "!";
            this.colEmpAlerta.MinimumWidth = 24;
            this.colEmpAlerta.Name = "colEmpAlerta";
            this.colEmpAlerta.ReadOnly = true;
            this.colEmpAlerta.ToolTipText = "Alertas de la revisión automática de la prenómina";
            // 
            // colEmpNumero
            // 
            this.colEmpNumero.DataPropertyName = "NumeroEmpleado";
            this.colEmpNumero.FillWeight = 9F;
            this.colEmpNumero.HeaderText = "Clave";
            this.colEmpNumero.Name = "colEmpNumero";
            this.colEmpNumero.ReadOnly = true;
            // 
            // colEmpNombre
            // 
            this.colEmpNombre.DataPropertyName = "NombreCompleto";
            this.colEmpNombre.FillWeight = 24F;
            this.colEmpNombre.HeaderText = "Nombre completo";
            this.colEmpNombre.Name = "colEmpNombre";
            this.colEmpNombre.ReadOnly = true;
            // 
            // colEmpPuesto
            // 
            this.colEmpPuesto.DataPropertyName = "Puesto";
            this.colEmpPuesto.FillWeight = 14F;
            this.colEmpPuesto.HeaderText = "Puesto";
            this.colEmpPuesto.Name = "colEmpPuesto";
            this.colEmpPuesto.ReadOnly = true;
            // 
            // colEmpSalarioDiario
            // 
            this.colEmpSalarioDiario.DataPropertyName = "SalarioDiario";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.Format = "C2";
            this.colEmpSalarioDiario.DefaultCellStyle = dataGridViewCellStyle4;
            this.colEmpSalarioDiario.FillWeight = 12F;
            this.colEmpSalarioDiario.HeaderText = "Salario Diario";
            this.colEmpSalarioDiario.Name = "colEmpSalarioDiario";
            this.colEmpSalarioDiario.ReadOnly = true;
            // 
            // colEmpPercepciones
            // 
            this.colEmpPercepciones.DataPropertyName = "TotalPercepciones";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle5.Format = "C2";
            this.colEmpPercepciones.DefaultCellStyle = dataGridViewCellStyle5;
            this.colEmpPercepciones.FillWeight = 13F;
            this.colEmpPercepciones.HeaderText = "Total Percepciones";
            this.colEmpPercepciones.Name = "colEmpPercepciones";
            this.colEmpPercepciones.ReadOnly = true;
            // 
            // colEmpDeducciones
            // 
            this.colEmpDeducciones.DataPropertyName = "TotalDeducciones";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle6.Format = "C2";
            this.colEmpDeducciones.DefaultCellStyle = dataGridViewCellStyle6;
            this.colEmpDeducciones.FillWeight = 13F;
            this.colEmpDeducciones.HeaderText = "Total Deducciones";
            this.colEmpDeducciones.Name = "colEmpDeducciones";
            this.colEmpDeducciones.ReadOnly = true;
            // 
            // colEmpNeto
            // 
            this.colEmpNeto.DataPropertyName = "NetoPagar";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle7.Format = "C2";
            this.colEmpNeto.DefaultCellStyle = dataGridViewCellStyle7;
            this.colEmpNeto.FillWeight = 13F;
            this.colEmpNeto.HeaderText = "Neto a Pagar";
            this.colEmpNeto.Name = "colEmpNeto";
            this.colEmpNeto.ReadOnly = true;
            // 
            // colEmpEstatus
            // 
            this.colEmpEstatus.DataPropertyName = "Estatus";
            this.colEmpEstatus.FillWeight = 17F;
            this.colEmpEstatus.HeaderText = "Estatus";
            this.colEmpEstatus.Name = "colEmpEstatus";
            this.colEmpEstatus.ReadOnly = true;
            // 
            // bsEmpleadosPeriodo
            // 
            this.bsEmpleadosPeriodo.DataSource = typeof(NomiMex.Entidades.Vistas.PreReciboDTO);
            // 
            // btnAgregarEmpleadoPeriodo
            // 
            this.btnAgregarEmpleadoPeriodo.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAgregarEmpleadoPeriodo.Location = new System.Drawing.Point(8, 18);
            this.btnAgregarEmpleadoPeriodo.Name = "btnAgregarEmpleadoPeriodo";
            this.btnAgregarEmpleadoPeriodo.Size = new System.Drawing.Size(634, 30);
            this.btnAgregarEmpleadoPeriodo.TabIndex = 1;
            this.btnAgregarEmpleadoPeriodo.Text = "+ Agregar empleado al periodo";
            this.btnAgregarEmpleadoPeriodo.Click += new System.EventHandler(this.btnAgregarEmpleadoPeriodo_Click);
            this.btnAgregarEmpleadoPeriodo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnAgregarEmpleadoPeriodo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAgregarEmpleadoPeriodo.FlatAppearance.BorderSize = 0;
            this.btnAgregarEmpleadoPeriodo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregarEmpleadoPeriodo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnAgregarEmpleadoPeriodo.ForeColor = System.Drawing.Color.White;
            this.btnAgregarEmpleadoPeriodo.UseVisualStyleBackColor = false;
            // 
            // btnCargaIncidencias
            // 
            this.btnCargaIncidencias.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnCargaIncidencias.Name = "btnCargaIncidencias";
            this.btnCargaIncidencias.Size = new System.Drawing.Size(634, 30);
            this.btnCargaIncidencias.TabIndex = 0;
            this.btnCargaIncidencias.Text = "Carga masiva de incidencias (Excel / CSV)...";
            this.btnCargaIncidencias.Click += new System.EventHandler(this.btnCargaIncidencias_Click);
            this.btnCargaIncidencias.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnCargaIncidencias.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCargaIncidencias.FlatAppearance.BorderSize = 0;
            this.btnCargaIncidencias.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCargaIncidencias.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCargaIncidencias.ForeColor = System.Drawing.Color.White;
            this.btnCargaIncidencias.UseVisualStyleBackColor = false;
            // 
            // tlpRecibo
            // 
            this.tlpRecibo.ColumnCount = 1;
            this.tlpRecibo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRecibo.Controls.Add(this.grpTrabajador, 0, 0);
            this.tlpRecibo.Controls.Add(this.tlpCuerpo, 0, 1);
            this.tlpRecibo.Controls.Add(this.tlpPie, 0, 2);
            this.tlpRecibo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRecibo.Location = new System.Drawing.Point(0, 0);
            this.tlpRecibo.Name = "tlpRecibo";
            this.tlpRecibo.Padding = new System.Windows.Forms.Padding(6);
            this.tlpRecibo.RowCount = 3;
            this.tlpRecibo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 106F));
            this.tlpRecibo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRecibo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 206F));
            this.tlpRecibo.Size = new System.Drawing.Size(711, 710);
            this.tlpRecibo.TabIndex = 0;
            // 
            // grpTrabajador
            // 
            this.grpTrabajador.Controls.Add(this.tlpTrabajador);
            this.grpTrabajador.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpTrabajador.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.grpTrabajador.Location = new System.Drawing.Point(9, 9);
            this.grpTrabajador.Name = "grpTrabajador";
            this.grpTrabajador.Padding = new System.Windows.Forms.Padding(6, 2, 6, 4);
            this.grpTrabajador.Size = new System.Drawing.Size(693, 100);
            this.grpTrabajador.TabIndex = 0;
            this.grpTrabajador.TabStop = false;
            this.grpTrabajador.Text = "Datos del trabajador";
            // 
            // tlpTrabajador
            // 
            this.tlpTrabajador.ColumnCount = 6;
            this.tlpTrabajador.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpTrabajador.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tlpTrabajador.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpTrabajador.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 24F));
            this.tlpTrabajador.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpTrabajador.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36F));
            this.tlpTrabajador.Controls.Add(this.lblNombreTitulo, 0, 0);
            this.tlpTrabajador.Controls.Add(this.lblNombreTrabajador, 1, 0);
            this.tlpTrabajador.Controls.Add(this.lblNumeroEmpleadoTitulo, 2, 0);
            this.tlpTrabajador.Controls.Add(this.lblNumeroEmpleado, 3, 0);
            this.tlpTrabajador.Controls.Add(this.lblRFCTrabajadorTitulo, 4, 0);
            this.tlpTrabajador.Controls.Add(this.lblRFCTrabajador, 5, 0);
            this.tlpTrabajador.Controls.Add(this.lblCURPTitulo, 0, 1);
            this.tlpTrabajador.Controls.Add(this.lblCURP, 1, 1);
            this.tlpTrabajador.Controls.Add(this.lblNSSTitulo, 2, 1);
            this.tlpTrabajador.Controls.Add(this.lblNSS, 3, 1);
            this.tlpTrabajador.Controls.Add(this.lblPuestoTitulo, 4, 1);
            this.tlpTrabajador.Controls.Add(this.lblPuestoDepartamento, 5, 1);
            this.tlpTrabajador.Controls.Add(this.lblSalarioDiarioTitulo, 0, 2);
            this.tlpTrabajador.Controls.Add(this.lblSalarioDiario, 1, 2);
            this.tlpTrabajador.Controls.Add(this.lblSBCTitulo, 2, 2);
            this.tlpTrabajador.Controls.Add(this.lblSBC, 3, 2);
            this.tlpTrabajador.Controls.Add(this.lblDiasPagadosTitulo, 4, 2);
            this.tlpTrabajador.Controls.Add(this.lblDiasPagados, 5, 2);
            this.tlpTrabajador.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTrabajador.Location = new System.Drawing.Point(6, 18);
            this.tlpTrabajador.Name = "tlpTrabajador";
            this.tlpTrabajador.RowCount = 3;
            this.tlpTrabajador.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpTrabajador.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpTrabajador.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.tlpTrabajador.Size = new System.Drawing.Size(681, 78);
            this.tlpTrabajador.TabIndex = 0;
            // 
            // lblNombreTitulo
            // 
            this.lblNombreTitulo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNombreTitulo.AutoSize = true;
            this.lblNombreTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblNombreTitulo.Location = new System.Drawing.Point(3, 5);
            this.lblNombreTitulo.Name = "lblNombreTitulo";
            this.lblNombreTitulo.Size = new System.Drawing.Size(51, 15);
            this.lblNombreTitulo.TabIndex = 0;
            this.lblNombreTitulo.Text = "Nombre";
            // 
            // lblNombreTrabajador
            // 
            this.lblNombreTrabajador.AutoEllipsis = true;
            this.lblNombreTrabajador.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNombreTrabajador.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNombreTrabajador.Location = new System.Drawing.Point(76, 0);
            this.lblNombreTrabajador.Name = "lblNombreTrabajador";
            this.lblNombreTrabajador.Size = new System.Drawing.Size(166, 25);
            this.lblNombreTrabajador.TabIndex = 1;
            this.lblNombreTrabajador.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblNumeroEmpleadoTitulo
            // 
            this.lblNumeroEmpleadoTitulo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNumeroEmpleadoTitulo.AutoSize = true;
            this.lblNumeroEmpleadoTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblNumeroEmpleadoTitulo.Location = new System.Drawing.Point(248, 5);
            this.lblNumeroEmpleadoTitulo.Name = "lblNumeroEmpleadoTitulo";
            this.lblNumeroEmpleadoTitulo.Size = new System.Drawing.Size(82, 15);
            this.lblNumeroEmpleadoTitulo.TabIndex = 2;
            this.lblNumeroEmpleadoTitulo.Text = "No. empleado";
            // 
            // lblNumeroEmpleado
            // 
            this.lblNumeroEmpleado.AutoEllipsis = true;
            this.lblNumeroEmpleado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNumeroEmpleado.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNumeroEmpleado.Location = new System.Drawing.Point(336, 0);
            this.lblNumeroEmpleado.Name = "lblNumeroEmpleado";
            this.lblNumeroEmpleado.Size = new System.Drawing.Size(97, 25);
            this.lblNumeroEmpleado.TabIndex = 3;
            this.lblNumeroEmpleado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRFCTrabajadorTitulo
            // 
            this.lblRFCTrabajadorTitulo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblRFCTrabajadorTitulo.AutoSize = true;
            this.lblRFCTrabajadorTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblRFCTrabajadorTitulo.Location = new System.Drawing.Point(439, 5);
            this.lblRFCTrabajadorTitulo.Name = "lblRFCTrabajadorTitulo";
            this.lblRFCTrabajadorTitulo.Size = new System.Drawing.Size(28, 15);
            this.lblRFCTrabajadorTitulo.TabIndex = 4;
            this.lblRFCTrabajadorTitulo.Text = "RFC";
            // 
            // lblRFCTrabajador
            // 
            this.lblRFCTrabajador.AutoEllipsis = true;
            this.lblRFCTrabajador.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRFCTrabajador.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRFCTrabajador.Location = new System.Drawing.Point(528, 0);
            this.lblRFCTrabajador.Name = "lblRFCTrabajador";
            this.lblRFCTrabajador.Size = new System.Drawing.Size(150, 25);
            this.lblRFCTrabajador.TabIndex = 5;
            this.lblRFCTrabajador.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCURPTitulo
            // 
            this.lblCURPTitulo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCURPTitulo.AutoSize = true;
            this.lblCURPTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCURPTitulo.Location = new System.Drawing.Point(3, 30);
            this.lblCURPTitulo.Name = "lblCURPTitulo";
            this.lblCURPTitulo.Size = new System.Drawing.Size(37, 15);
            this.lblCURPTitulo.TabIndex = 6;
            this.lblCURPTitulo.Text = "CURP";
            // 
            // lblCURP
            // 
            this.lblCURP.AutoEllipsis = true;
            this.lblCURP.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCURP.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCURP.Location = new System.Drawing.Point(76, 25);
            this.lblCURP.Name = "lblCURP";
            this.lblCURP.Size = new System.Drawing.Size(166, 25);
            this.lblCURP.TabIndex = 7;
            this.lblCURP.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblNSSTitulo
            // 
            this.lblNSSTitulo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNSSTitulo.AutoSize = true;
            this.lblNSSTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblNSSTitulo.Location = new System.Drawing.Point(248, 30);
            this.lblNSSTitulo.Name = "lblNSSTitulo";
            this.lblNSSTitulo.Size = new System.Drawing.Size(28, 15);
            this.lblNSSTitulo.TabIndex = 8;
            this.lblNSSTitulo.Text = "NSS";
            // 
            // lblNSS
            // 
            this.lblNSS.AutoEllipsis = true;
            this.lblNSS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNSS.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNSS.Location = new System.Drawing.Point(336, 25);
            this.lblNSS.Name = "lblNSS";
            this.lblNSS.Size = new System.Drawing.Size(97, 25);
            this.lblNSS.TabIndex = 9;
            this.lblNSS.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPuestoTitulo
            // 
            this.lblPuestoTitulo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPuestoTitulo.AutoSize = true;
            this.lblPuestoTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblPuestoTitulo.Location = new System.Drawing.Point(439, 30);
            this.lblPuestoTitulo.Name = "lblPuestoTitulo";
            this.lblPuestoTitulo.Size = new System.Drawing.Size(83, 15);
            this.lblPuestoTitulo.TabIndex = 10;
            this.lblPuestoTitulo.Text = "Puesto/Depto.";
            // 
            // lblPuestoDepartamento
            // 
            this.lblPuestoDepartamento.AutoEllipsis = true;
            this.lblPuestoDepartamento.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPuestoDepartamento.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPuestoDepartamento.Location = new System.Drawing.Point(528, 25);
            this.lblPuestoDepartamento.Name = "lblPuestoDepartamento";
            this.lblPuestoDepartamento.Size = new System.Drawing.Size(150, 25);
            this.lblPuestoDepartamento.TabIndex = 11;
            this.lblPuestoDepartamento.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSalarioDiarioTitulo
            // 
            this.lblSalarioDiarioTitulo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSalarioDiarioTitulo.AutoSize = true;
            this.lblSalarioDiarioTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSalarioDiarioTitulo.Location = new System.Drawing.Point(3, 56);
            this.lblSalarioDiarioTitulo.Name = "lblSalarioDiarioTitulo";
            this.lblSalarioDiarioTitulo.Size = new System.Drawing.Size(67, 15);
            this.lblSalarioDiarioTitulo.TabIndex = 12;
            this.lblSalarioDiarioTitulo.Text = "Salario (SD)";
            // 
            // lblSalarioDiario
            // 
            this.lblSalarioDiario.AutoEllipsis = true;
            this.lblSalarioDiario.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSalarioDiario.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSalarioDiario.Location = new System.Drawing.Point(76, 50);
            this.lblSalarioDiario.Name = "lblSalarioDiario";
            this.lblSalarioDiario.Size = new System.Drawing.Size(166, 28);
            this.lblSalarioDiario.TabIndex = 13;
            this.lblSalarioDiario.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSBCTitulo
            // 
            this.lblSBCTitulo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSBCTitulo.AutoSize = true;
            this.lblSBCTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSBCTitulo.Location = new System.Drawing.Point(248, 56);
            this.lblSBCTitulo.Name = "lblSBCTitulo";
            this.lblSBCTitulo.Size = new System.Drawing.Size(28, 15);
            this.lblSBCTitulo.TabIndex = 14;
            this.lblSBCTitulo.Text = "SBC";
            // 
            // lblSBC
            // 
            this.lblSBC.AutoEllipsis = true;
            this.lblSBC.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSBC.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSBC.Location = new System.Drawing.Point(336, 50);
            this.lblSBC.Name = "lblSBC";
            this.lblSBC.Size = new System.Drawing.Size(97, 28);
            this.lblSBC.TabIndex = 15;
            this.lblSBC.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDiasPagadosTitulo
            // 
            this.lblDiasPagadosTitulo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDiasPagadosTitulo.AutoSize = true;
            this.lblDiasPagadosTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblDiasPagadosTitulo.Location = new System.Drawing.Point(439, 56);
            this.lblDiasPagadosTitulo.Name = "lblDiasPagadosTitulo";
            this.lblDiasPagadosTitulo.Size = new System.Drawing.Size(77, 15);
            this.lblDiasPagadosTitulo.TabIndex = 16;
            this.lblDiasPagadosTitulo.Text = "Días pagados";
            // 
            // lblDiasPagados
            // 
            this.lblDiasPagados.AutoEllipsis = true;
            this.lblDiasPagados.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDiasPagados.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDiasPagados.Location = new System.Drawing.Point(528, 50);
            this.lblDiasPagados.Name = "lblDiasPagados";
            this.lblDiasPagados.Size = new System.Drawing.Size(150, 28);
            this.lblDiasPagados.TabIndex = 17;
            this.lblDiasPagados.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tlpCuerpo
            // 
            this.tlpCuerpo.ColumnCount = 2;
            this.tlpCuerpo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpCuerpo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpCuerpo.Controls.Add(this.grpPercepciones, 0, 0);
            this.tlpCuerpo.Controls.Add(this.grpDeducciones, 1, 0);
            this.tlpCuerpo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCuerpo.Location = new System.Drawing.Point(9, 115);
            this.tlpCuerpo.Name = "tlpCuerpo";
            this.tlpCuerpo.RowCount = 1;
            this.tlpCuerpo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCuerpo.Size = new System.Drawing.Size(693, 380);
            this.tlpCuerpo.TabIndex = 1;
            // 
            // grpPercepciones
            // 
            this.grpPercepciones.Controls.Add(this.dgvPercepciones);
            this.grpPercepciones.Controls.Add(this.btnAgregarPercepcion);
            this.grpPercepciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpPercepciones.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpPercepciones.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.grpPercepciones.Location = new System.Drawing.Point(3, 3);
            this.grpPercepciones.Margin = new System.Windows.Forms.Padding(3, 3, 4, 3);
            this.grpPercepciones.Name = "grpPercepciones";
            this.grpPercepciones.Padding = new System.Windows.Forms.Padding(4, 2, 4, 4);
            this.grpPercepciones.Size = new System.Drawing.Size(339, 374);
            this.grpPercepciones.TabIndex = 0;
            this.grpPercepciones.TabStop = false;
            this.grpPercepciones.Text = "PERCEPCIONES";
            // 
            // dgvPercepciones
            // 
            this.dgvPercepciones.AutoGenerateColumns = false;
            this.dgvPercepciones.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPercepciones.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.White;
            this.dgvPercepciones.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.dgvPercepciones.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPercClave, this.colPercConcepto, this.colPercCantidad, this.colPercGravado,
            this.colPercExento, this.colPercTotal, this.colPercAlcance});
            this.dgvPercepciones.ContextMenuStrip = this.cmsMenuRecibo;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.White;
            this.dgvPercepciones.DefaultCellStyle = dataGridViewCellStyle10;
            this.dgvPercepciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPercepciones.Location = new System.Drawing.Point(4, 50);
            this.dgvPercepciones.MultiSelect = false;
            this.dgvPercepciones.Name = "dgvPercepciones";
            this.dgvPercepciones.ReadOnly = true;
            this.dgvPercepciones.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            this.dgvPercepciones.Size = new System.Drawing.Size(331, 320);
            this.dgvPercepciones.TabIndex = 1;
            this.dgvPercepciones.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRecibo_CellDoubleClick);
            this.dgvPercepciones.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvRecibo_CellMouseDown);
            this.dgvPercepciones.AllowUserToResizeRows = false;
            this.dgvPercepciones.BackgroundColor = System.Drawing.Color.White;
            this.dgvPercepciones.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvPercepciones.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvPercepciones.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvPercepciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPercepciones.EnableHeadersVisualStyles = false;
            this.dgvPercepciones.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvPercepciones.RowHeadersVisible = false;
            this.dgvPercepciones.RowTemplate.Height = 28;
            this.dgvPercepciones.AllowUserToAddRows = false;
            this.dgvPercepciones.AllowUserToDeleteRows = false;
            this.dgvPercepciones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPercepciones.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            // 
            // cmsMenuRecibo
            // 
            this.cmsMenuRecibo.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuVerCalculo,
            this.mnuAgregarIncidencia,
            this.mnuEditarDiasSemana,
            this.mnuQuitarConcepto,
            this.mnuRestaurarBase});
            this.cmsMenuRecibo.Name = "cmsMenuRecibo";
            this.cmsMenuRecibo.Size = new System.Drawing.Size(348, 114);
            this.cmsMenuRecibo.Opening += new System.ComponentModel.CancelEventHandler(this.cmsMenuRecibo_Opening);
            // 
            // mnuAgregarIncidencia
            // 
            this.mnuAgregarIncidencia.Name = "mnuAgregarIncidencia";
            this.mnuAgregarIncidencia.Size = new System.Drawing.Size(347, 22);
            this.mnuAgregarIncidencia.Text = "Agregar Incidencia / Concepto...";
            this.mnuAgregarIncidencia.Click += new System.EventHandler(this.mnuAgregarIncidencia_Click);
            // 
            // mnuEditarDiasSemana
            // 
            this.mnuEditarDiasSemana.Name = "mnuEditarDiasSemana";
            this.mnuEditarDiasSemana.Size = new System.Drawing.Size(347, 22);
            this.mnuEditarDiasSemana.Text = "Editar días laborados por semana (jornada)...";
            this.mnuEditarDiasSemana.Click += new System.EventHandler(this.mnuEditarDiasSemana_Click);
            // 
            // mnuQuitarConcepto
            // 
            this.mnuQuitarConcepto.Name = "mnuQuitarConcepto";
            this.mnuQuitarConcepto.Size = new System.Drawing.Size(347, 22);
            this.mnuQuitarConcepto.Text = "Quitar Concepto Seleccionado";
            this.mnuQuitarConcepto.Click += new System.EventHandler(this.mnuQuitarConcepto_Click);
            // 
            // mnuRestaurarBase
            // 
            this.mnuRestaurarBase.Name = "mnuRestaurarBase";
            this.mnuRestaurarBase.Size = new System.Drawing.Size(347, 22);
            this.mnuRestaurarBase.Text = "Restaurar IMSS/ISR/subsidio quitados (este periodo)";
            this.mnuRestaurarBase.Click += new System.EventHandler(this.mnuRestaurarBase_Click);
            // 
            // mnuVerCalculo
            // 
            this.mnuVerCalculo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.mnuVerCalculo.Name = "mnuVerCalculo";
            this.mnuVerCalculo.Size = new System.Drawing.Size(347, 22);
            this.mnuVerCalculo.Text = "Ver cálculo de este concepto...";
            this.mnuVerCalculo.Click += new System.EventHandler(this.mnuVerCalculo_Click);
            // 
            // btnAgregarPercepcion
            // 
            this.btnAgregarPercepcion.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAgregarPercepcion.Location = new System.Drawing.Point(4, 18);
            this.btnAgregarPercepcion.Name = "btnAgregarPercepcion";
            this.btnAgregarPercepcion.Size = new System.Drawing.Size(331, 32);
            this.btnAgregarPercepcion.TabIndex = 0;
            this.btnAgregarPercepcion.Text = "+ Agregar Percepción";
            this.btnAgregarPercepcion.Click += new System.EventHandler(this.btnAgregarPercepcion_Click);
            this.btnAgregarPercepcion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnAgregarPercepcion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAgregarPercepcion.FlatAppearance.BorderSize = 0;
            this.btnAgregarPercepcion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregarPercepcion.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnAgregarPercepcion.ForeColor = System.Drawing.Color.White;
            this.btnAgregarPercepcion.UseVisualStyleBackColor = false;
            // 
            // grpDeducciones
            // 
            this.grpDeducciones.Controls.Add(this.dgvDeducciones);
            this.grpDeducciones.Controls.Add(this.btnAgregarDeduccion);
            this.grpDeducciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpDeducciones.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpDeducciones.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.grpDeducciones.Location = new System.Drawing.Point(350, 3);
            this.grpDeducciones.Margin = new System.Windows.Forms.Padding(4, 3, 3, 3);
            this.grpDeducciones.Name = "grpDeducciones";
            this.grpDeducciones.Padding = new System.Windows.Forms.Padding(4, 2, 4, 4);
            this.grpDeducciones.Size = new System.Drawing.Size(340, 374);
            this.grpDeducciones.TabIndex = 1;
            this.grpDeducciones.TabStop = false;
            this.grpDeducciones.Text = "DEDUCCIONES";
            // 
            // dgvDeducciones
            // 
            this.dgvDeducciones.AutoGenerateColumns = false;
            this.dgvDeducciones.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDeducciones.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dataGridViewCellStyle11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            dataGridViewCellStyle11.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))));
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.Color.White;
            this.dgvDeducciones.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
            this.dgvDeducciones.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDedClave, this.colDedConcepto, this.colDedCantidad, this.colDedGravado,
            this.colDedExento, this.colDedTotal, this.colDedAlcance});
            this.dgvDeducciones.ContextMenuStrip = this.cmsMenuRecibo;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dataGridViewCellStyle12.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.Color.White;
            this.dgvDeducciones.DefaultCellStyle = dataGridViewCellStyle12;
            this.dgvDeducciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDeducciones.Location = new System.Drawing.Point(4, 50);
            this.dgvDeducciones.MultiSelect = false;
            this.dgvDeducciones.Name = "dgvDeducciones";
            this.dgvDeducciones.ReadOnly = true;
            this.dgvDeducciones.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            this.dgvDeducciones.Size = new System.Drawing.Size(332, 320);
            this.dgvDeducciones.TabIndex = 1;
            this.dgvDeducciones.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRecibo_CellDoubleClick);
            this.dgvDeducciones.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvRecibo_CellMouseDown);
            this.dgvDeducciones.AllowUserToResizeRows = false;
            this.dgvDeducciones.BackgroundColor = System.Drawing.Color.White;
            this.dgvDeducciones.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDeducciones.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvDeducciones.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvDeducciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDeducciones.EnableHeadersVisualStyles = false;
            this.dgvDeducciones.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvDeducciones.RowHeadersVisible = false;
            this.dgvDeducciones.RowTemplate.Height = 28;
            this.dgvDeducciones.AllowUserToAddRows = false;
            this.dgvDeducciones.AllowUserToDeleteRows = false;
            this.dgvDeducciones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDeducciones.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            // 
            // btnAgregarDeduccion
            // 
            this.btnAgregarDeduccion.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAgregarDeduccion.Location = new System.Drawing.Point(4, 18);
            this.btnAgregarDeduccion.Name = "btnAgregarDeduccion";
            this.btnAgregarDeduccion.Size = new System.Drawing.Size(332, 32);
            this.btnAgregarDeduccion.TabIndex = 0;
            this.btnAgregarDeduccion.Text = "+ Agregar Deducción";
            this.btnAgregarDeduccion.Click += new System.EventHandler(this.btnAgregarDeduccion_Click);
            this.btnAgregarDeduccion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnAgregarDeduccion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAgregarDeduccion.FlatAppearance.BorderSize = 0;
            this.btnAgregarDeduccion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregarDeduccion.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnAgregarDeduccion.ForeColor = System.Drawing.Color.White;
            this.btnAgregarDeduccion.UseVisualStyleBackColor = false;
            // 
            // tlpPie
            // 
            this.tlpPie.ColumnCount = 2;
            this.tlpPie.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 56F));
            this.tlpPie.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 44F));
            this.tlpPie.Controls.Add(this.pnlNotas, 0, 0);
            this.tlpPie.Controls.Add(this.tlpTotales, 1, 0);
            this.tlpPie.Controls.Add(this.tlpAcciones, 0, 1);
            this.tlpPie.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPie.Location = new System.Drawing.Point(9, 501);
            this.tlpPie.Name = "tlpPie";
            this.tlpPie.RowCount = 2;
            this.tlpPie.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPie.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tlpPie.Size = new System.Drawing.Size(693, 200);
            this.tlpPie.TabIndex = 2;
            // 
            // pnlNotas
            // 
            this.pnlNotas.Controls.Add(this.txtNotasRecibo);
            this.pnlNotas.Controls.Add(this.lblNotasRecibo);
            this.pnlNotas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNotas.Location = new System.Drawing.Point(3, 3);
            this.pnlNotas.Name = "pnlNotas";
            this.pnlNotas.Size = new System.Drawing.Size(382, 146);
            this.pnlNotas.TabIndex = 0;
            // 
            // txtNotasRecibo
            // 
            this.txtNotasRecibo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNotasRecibo.Location = new System.Drawing.Point(0, 34);
            this.txtNotasRecibo.MaxLength = 500;
            this.txtNotasRecibo.Multiline = true;
            this.txtNotasRecibo.Name = "txtNotasRecibo";
            this.txtNotasRecibo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNotasRecibo.Size = new System.Drawing.Size(382, 112);
            this.txtNotasRecibo.TabIndex = 1;
            this.txtNotasRecibo.TextChanged += new System.EventHandler(this.txtNotasRecibo_TextChanged);
            // 
            // lblNotasRecibo
            // 
            this.lblNotasRecibo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNotasRecibo.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblNotasRecibo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblNotasRecibo.Location = new System.Drawing.Point(0, 0);
            this.lblNotasRecibo.Name = "lblNotasRecibo";
            this.lblNotasRecibo.Size = new System.Drawing.Size(382, 34);
            this.lblNotasRecibo.TabIndex = 0;
            this.lblNotasRecibo.Text = "Notas para el recibo (se imprimirá en el recibo únicamente si contiene texto)";
            this.lblNotasRecibo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tlpTotales
            // 
            this.tlpTotales.ColumnCount = 2;
            this.tlpTotales.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 52F));
            this.tlpTotales.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 48F));
            this.tlpTotales.Controls.Add(this.lblTotalPercepcionesTitulo, 0, 0);
            this.tlpTotales.Controls.Add(this.lblTotalPercepciones, 1, 0);
            this.tlpTotales.Controls.Add(this.lblTotalDeduccionesTitulo, 0, 1);
            this.tlpTotales.Controls.Add(this.lblTotalDeducciones, 1, 1);
            this.tlpTotales.Controls.Add(this.lblTotalPagarTitulo, 0, 2);
            this.tlpTotales.Controls.Add(this.lblTotalPagar, 1, 2);
            this.tlpTotales.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTotales.Location = new System.Drawing.Point(391, 3);
            this.tlpTotales.Name = "tlpTotales";
            this.tlpTotales.RowCount = 3;
            this.tlpTotales.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 27F));
            this.tlpTotales.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 27F));
            this.tlpTotales.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 46F));
            this.tlpTotales.Size = new System.Drawing.Size(299, 146);
            this.tlpTotales.TabIndex = 1;
            // 
            // lblTotalPercepcionesTitulo
            // 
            this.lblTotalPercepcionesTitulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalPercepcionesTitulo.Location = new System.Drawing.Point(3, 0);
            this.lblTotalPercepcionesTitulo.Name = "lblTotalPercepcionesTitulo";
            this.lblTotalPercepcionesTitulo.Size = new System.Drawing.Size(149, 39);
            this.lblTotalPercepcionesTitulo.TabIndex = 0;
            this.lblTotalPercepcionesTitulo.Text = "Total Percepciones";
            this.lblTotalPercepcionesTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTotalPercepciones
            // 
            this.lblTotalPercepciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalPercepciones.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblTotalPercepciones.Location = new System.Drawing.Point(158, 0);
            this.lblTotalPercepciones.Name = "lblTotalPercepciones";
            this.lblTotalPercepciones.Size = new System.Drawing.Size(138, 39);
            this.lblTotalPercepciones.TabIndex = 1;
            this.lblTotalPercepciones.Text = "$0.00";
            this.lblTotalPercepciones.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTotalDeduccionesTitulo
            // 
            this.lblTotalDeduccionesTitulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalDeduccionesTitulo.Location = new System.Drawing.Point(3, 39);
            this.lblTotalDeduccionesTitulo.Name = "lblTotalDeduccionesTitulo";
            this.lblTotalDeduccionesTitulo.Size = new System.Drawing.Size(149, 39);
            this.lblTotalDeduccionesTitulo.TabIndex = 2;
            this.lblTotalDeduccionesTitulo.Text = "Total Deducciones";
            this.lblTotalDeduccionesTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTotalDeducciones
            // 
            this.lblTotalDeducciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalDeducciones.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblTotalDeducciones.Location = new System.Drawing.Point(158, 39);
            this.lblTotalDeducciones.Name = "lblTotalDeducciones";
            this.lblTotalDeducciones.Size = new System.Drawing.Size(138, 39);
            this.lblTotalDeducciones.TabIndex = 3;
            this.lblTotalDeducciones.Text = "$0.00";
            this.lblTotalDeducciones.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTotalPagarTitulo
            // 
            this.lblTotalPagarTitulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalPagarTitulo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalPagarTitulo.Location = new System.Drawing.Point(3, 78);
            this.lblTotalPagarTitulo.Name = "lblTotalPagarTitulo";
            this.lblTotalPagarTitulo.Size = new System.Drawing.Size(149, 68);
            this.lblTotalPagarTitulo.TabIndex = 4;
            this.lblTotalPagarTitulo.Text = "Total a Pagar";
            this.lblTotalPagarTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTotalPagar
            // 
            this.lblTotalPagar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalPagar.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTotalPagar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.lblTotalPagar.Location = new System.Drawing.Point(158, 78);
            this.lblTotalPagar.Name = "lblTotalPagar";
            this.lblTotalPagar.Size = new System.Drawing.Size(138, 68);
            this.lblTotalPagar.TabIndex = 5;
            this.lblTotalPagar.Text = "$0.00";
            this.lblTotalPagar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tlpAcciones
            // 
            this.tlpAcciones.ColumnCount = 6;
            this.tlpPie.SetColumnSpan(this.tlpAcciones, 2);
            this.tlpAcciones.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16F));
            this.tlpAcciones.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18F));
            this.tlpAcciones.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 13F));
            this.tlpAcciones.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tlpAcciones.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tlpAcciones.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 23F));
            this.tlpAcciones.Controls.Add(this.btnRecalcularPeriodo, 0, 0);
            this.tlpAcciones.Controls.Add(this.btnGuardarPreRecibos, 1, 0);
            this.tlpAcciones.Controls.Add(this.btnVistaPrevia, 2, 0);
            this.tlpAcciones.Controls.Add(this.btnImprimirTodos, 3, 0);
            this.tlpAcciones.Controls.Add(this.btnReabrirCalculo, 4, 0);
            this.tlpAcciones.Controls.Add(this.btnCerrarNomina, 5, 0);
            this.tlpAcciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpAcciones.Location = new System.Drawing.Point(3, 155);
            this.tlpAcciones.Name = "tlpAcciones";
            this.tlpAcciones.RowCount = 1;
            this.tlpAcciones.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpAcciones.Size = new System.Drawing.Size(687, 42);
            this.tlpAcciones.TabIndex = 2;
            // 
            // btnRecalcularPeriodo
            // 
            this.btnRecalcularPeriodo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRecalcularPeriodo.Location = new System.Drawing.Point(3, 3);
            this.btnRecalcularPeriodo.Name = "btnRecalcularPeriodo";
            this.btnRecalcularPeriodo.Size = new System.Drawing.Size(124, 36);
            this.btnRecalcularPeriodo.TabIndex = 0;
            this.btnRecalcularPeriodo.Text = "Recalcular Periodo";
            this.btnRecalcularPeriodo.Click += new System.EventHandler(this.btnRecalcularPeriodo_Click);
            this.btnRecalcularPeriodo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.btnRecalcularPeriodo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRecalcularPeriodo.FlatAppearance.BorderSize = 0;
            this.btnRecalcularPeriodo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecalcularPeriodo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnRecalcularPeriodo.ForeColor = System.Drawing.Color.White;
            this.btnRecalcularPeriodo.UseVisualStyleBackColor = false;
            // 
            // btnGuardarPreRecibos
            // 
            this.btnGuardarPreRecibos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnGuardarPreRecibos.Location = new System.Drawing.Point(133, 3);
            this.btnGuardarPreRecibos.Name = "btnGuardarPreRecibos";
            this.btnGuardarPreRecibos.Size = new System.Drawing.Size(138, 36);
            this.btnGuardarPreRecibos.TabIndex = 1;
            this.btnGuardarPreRecibos.Text = "Guardar Pre-recibos";
            this.btnGuardarPreRecibos.Click += new System.EventHandler(this.btnGuardarPreRecibos_Click);
            this.btnGuardarPreRecibos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.btnGuardarPreRecibos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardarPreRecibos.FlatAppearance.BorderSize = 0;
            this.btnGuardarPreRecibos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardarPreRecibos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGuardarPreRecibos.ForeColor = System.Drawing.Color.White;
            this.btnGuardarPreRecibos.UseVisualStyleBackColor = false;
            // 
            // btnVistaPrevia
            // 
            this.btnVistaPrevia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnVistaPrevia.Location = new System.Drawing.Point(277, 3);
            this.btnVistaPrevia.Name = "btnVistaPrevia";
            this.btnVistaPrevia.Size = new System.Drawing.Size(103, 36);
            this.btnVistaPrevia.TabIndex = 2;
            this.btnVistaPrevia.Text = "Vista Previa";
            this.btnVistaPrevia.Click += new System.EventHandler(this.btnVistaPrevia_Click);
            this.btnVistaPrevia.BackColor = System.Drawing.Color.White;
            this.btnVistaPrevia.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVistaPrevia.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnVistaPrevia.FlatAppearance.BorderSize = 1;
            this.btnVistaPrevia.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVistaPrevia.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnVistaPrevia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnVistaPrevia.UseVisualStyleBackColor = false;
            // 
            // btnImprimirTodos
            // 
            this.btnImprimirTodos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnImprimirTodos.Location = new System.Drawing.Point(312, 3);
            this.btnImprimirTodos.Name = "btnImprimirTodos";
            this.btnImprimirTodos.Size = new System.Drawing.Size(97, 36);
            this.btnImprimirTodos.TabIndex = 3;
            this.btnImprimirTodos.Text = "Imprimir Todos";
            this.btnImprimirTodos.Click += new System.EventHandler(this.btnImprimirTodos_Click);
            this.btnImprimirTodos.BackColor = System.Drawing.Color.White;
            this.btnImprimirTodos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnImprimirTodos.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnImprimirTodos.FlatAppearance.BorderSize = 1;
            this.btnImprimirTodos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImprimirTodos.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnImprimirTodos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnImprimirTodos.UseVisualStyleBackColor = false;
            // 
            // btnReabrirCalculo
            // 
            this.btnReabrirCalculo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnReabrirCalculo.Location = new System.Drawing.Point(415, 3);
            this.btnReabrirCalculo.Name = "btnReabrirCalculo";
            this.btnReabrirCalculo.Size = new System.Drawing.Size(97, 36);
            this.btnReabrirCalculo.TabIndex = 4;
            this.btnReabrirCalculo.Text = "Reabrir cálculo";
            this.btnReabrirCalculo.Click += new System.EventHandler(this.btnReabrirCalculo_Click);
            this.btnReabrirCalculo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnReabrirCalculo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReabrirCalculo.FlatAppearance.BorderSize = 0;
            this.btnReabrirCalculo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReabrirCalculo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnReabrirCalculo.ForeColor = System.Drawing.Color.White;
            this.btnReabrirCalculo.UseVisualStyleBackColor = false;
            // 
            // btnCerrarNomina
            // 
            this.btnCerrarNomina.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCerrarNomina.Location = new System.Drawing.Point(518, 3);
            this.btnCerrarNomina.Name = "btnCerrarNomina";
            this.btnCerrarNomina.Size = new System.Drawing.Size(166, 36);
            this.btnCerrarNomina.TabIndex = 5;
            this.btnCerrarNomina.Text = "Cerrar nómina";
            this.btnCerrarNomina.Click += new System.EventHandler(this.btnCerrarNomina_Click);
            this.btnCerrarNomina.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.btnCerrarNomina.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCerrarNomina.FlatAppearance.BorderSize = 0;
            this.btnCerrarNomina.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrarNomina.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCerrarNomina.ForeColor = System.Drawing.Color.White;
            this.btnCerrarNomina.UseVisualStyleBackColor = false;
            // 
            // colPercClave
            // 
            this.colPercClave.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colPercClave.DataPropertyName = "Clave";
            this.colPercClave.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colPercClave.FillWeight = 14F;
            this.colPercClave.HeaderText = "Clave";
            this.colPercClave.MinimumWidth = 60;
            this.colPercClave.Name = "colPercClave";
            this.colPercClave.ReadOnly = true;
            this.colPercClave.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colPercConcepto
            // 
            this.colPercConcepto.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colPercConcepto.DataPropertyName = "Descripcion";
            this.colPercConcepto.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colPercConcepto.FillWeight = 50F;
            this.colPercConcepto.HeaderText = "Concepto";
            this.colPercConcepto.MinimumWidth = 110;
            this.colPercConcepto.Name = "colPercConcepto";
            this.colPercConcepto.ReadOnly = true;
            this.colPercConcepto.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colPercCantidad
            // 
            this.colPercCantidad.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colPercCantidad.DataPropertyName = "CantidadTexto";
            this.colPercCantidad.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colPercCantidad.FillWeight = 20F;
            this.colPercCantidad.HeaderText = "Cantidad";
            this.colPercCantidad.MinimumWidth = 80;
            this.colPercCantidad.Name = "colPercCantidad";
            this.colPercCantidad.ReadOnly = true;
            this.colPercCantidad.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colPercGravado
            // 
            this.colPercGravado.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colPercGravado.DataPropertyName = "ImporteGravado";
            this.colPercGravado.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colPercGravado.DefaultCellStyle.Format = "C2";
            this.colPercGravado.FillWeight = 22F;
            this.colPercGravado.HeaderText = "Gravado";
            this.colPercGravado.MinimumWidth = 80;
            this.colPercGravado.Name = "colPercGravado";
            this.colPercGravado.ReadOnly = true;
            this.colPercGravado.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colPercExento
            // 
            this.colPercExento.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colPercExento.DataPropertyName = "ImporteExento";
            this.colPercExento.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colPercExento.DefaultCellStyle.Format = "C2";
            this.colPercExento.FillWeight = 22F;
            this.colPercExento.HeaderText = "Exento";
            this.colPercExento.MinimumWidth = 70;
            this.colPercExento.Name = "colPercExento";
            this.colPercExento.ReadOnly = true;
            this.colPercExento.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colPercTotal
            // 
            this.colPercTotal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colPercTotal.DataPropertyName = "Total";
            this.colPercTotal.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colPercTotal.DefaultCellStyle.Format = "C2";
            this.colPercTotal.FillWeight = 24F;
            this.colPercTotal.HeaderText = "Total";
            this.colPercTotal.MinimumWidth = 75;
            this.colPercTotal.Name = "colPercTotal";
            this.colPercTotal.ReadOnly = true;
            this.colPercTotal.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colPercAlcance
            // 
            this.colPercAlcance.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colPercAlcance.DataPropertyName = "AlcanceTexto";
            this.colPercAlcance.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colPercAlcance.FillWeight = 26F;
            this.colPercAlcance.HeaderText = "Alcance";
            this.colPercAlcance.MinimumWidth = 80;
            this.colPercAlcance.Name = "colPercAlcance";
            this.colPercAlcance.ReadOnly = true;
            this.colPercAlcance.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colDedClave
            // 
            this.colDedClave.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colDedClave.DataPropertyName = "Clave";
            this.colDedClave.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colDedClave.FillWeight = 14F;
            this.colDedClave.HeaderText = "Clave";
            this.colDedClave.MinimumWidth = 60;
            this.colDedClave.Name = "colDedClave";
            this.colDedClave.ReadOnly = true;
            this.colDedClave.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colDedConcepto
            // 
            this.colDedConcepto.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colDedConcepto.DataPropertyName = "Descripcion";
            this.colDedConcepto.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colDedConcepto.FillWeight = 50F;
            this.colDedConcepto.HeaderText = "Concepto";
            this.colDedConcepto.MinimumWidth = 110;
            this.colDedConcepto.Name = "colDedConcepto";
            this.colDedConcepto.ReadOnly = true;
            this.colDedConcepto.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colDedCantidad
            // 
            this.colDedCantidad.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colDedCantidad.DataPropertyName = "CantidadTexto";
            this.colDedCantidad.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDedCantidad.FillWeight = 20F;
            this.colDedCantidad.HeaderText = "Cantidad";
            this.colDedCantidad.MinimumWidth = 80;
            this.colDedCantidad.Name = "colDedCantidad";
            this.colDedCantidad.ReadOnly = true;
            this.colDedCantidad.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colDedGravado
            // 
            this.colDedGravado.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colDedGravado.DataPropertyName = "ImporteGravado";
            this.colDedGravado.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDedGravado.DefaultCellStyle.Format = "C2";
            this.colDedGravado.FillWeight = 22F;
            this.colDedGravado.HeaderText = "Gravado";
            this.colDedGravado.MinimumWidth = 80;
            this.colDedGravado.Name = "colDedGravado";
            this.colDedGravado.ReadOnly = true;
            this.colDedGravado.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colDedExento
            // 
            this.colDedExento.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colDedExento.DataPropertyName = "ImporteExento";
            this.colDedExento.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDedExento.DefaultCellStyle.Format = "C2";
            this.colDedExento.FillWeight = 22F;
            this.colDedExento.HeaderText = "Exento";
            this.colDedExento.MinimumWidth = 70;
            this.colDedExento.Name = "colDedExento";
            this.colDedExento.ReadOnly = true;
            this.colDedExento.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colDedTotal
            // 
            this.colDedTotal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colDedTotal.DataPropertyName = "Total";
            this.colDedTotal.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDedTotal.DefaultCellStyle.Format = "C2";
            this.colDedTotal.FillWeight = 24F;
            this.colDedTotal.HeaderText = "Total";
            this.colDedTotal.MinimumWidth = 75;
            this.colDedTotal.Name = "colDedTotal";
            this.colDedTotal.ReadOnly = true;
            this.colDedTotal.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colDedAlcance
            // 
            this.colDedAlcance.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colDedAlcance.DataPropertyName = "AlcanceTexto";
            this.colDedAlcance.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colDedAlcance.FillWeight = 26F;
            this.colDedAlcance.HeaderText = "Alcance";
            this.colDedAlcance.MinimumWidth = 80;
            this.colDedAlcance.Name = "colDedAlcance";
            this.colDedAlcance.ReadOnly = true;
            this.colDedAlcance.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // prnDocRecibo
            // 
            this.prnDocRecibo.DocumentName = "Pre-recibo de nómina";
            this.prnDocRecibo.BeginPrint += new System.Drawing.Printing.PrintEventHandler(this.prnDocRecibo_BeginPrint);
            this.prnDocRecibo.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.prnDocRecibo_PrintPage);
            // 
            // ppdRecibo
            // 
            this.ppdRecibo.AutoScrollMargin = new System.Drawing.Size(0, 0);
            this.ppdRecibo.AutoScrollMinSize = new System.Drawing.Size(0, 0);
            this.ppdRecibo.ClientSize = new System.Drawing.Size(900, 700);
            this.ppdRecibo.Document = this.prnDocRecibo;
            this.ppdRecibo.Enabled = true;
            this.ppdRecibo.Icon = ((System.Drawing.Icon)(resources.GetObject("ppdRecibo.Icon")));
            this.ppdRecibo.Name = "ppdRecibo";
            this.ppdRecibo.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.ppdRecibo.Text = "Vista previa del recibo de nómina";
            this.ppdRecibo.Visible = false;
            // 
            // FrmProcNomina
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1366, 774);
            this.Controls.Add(this.splPrincipal);
            this.Controls.Add(this.pnlFlujo);
            this.Controls.Add(this.pnlEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmProcNomina";
            this.Text = "Proceso de nómina";
            this.Load += new System.EventHandler(this.FrmProcNomina_Load);
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.pnlFlujo.ResumeLayout(false);
            this.pnlFlujo.PerformLayout();
            this.splPrincipal.Panel1.ResumeLayout(false);
            this.splPrincipal.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splPrincipal)).EndInit();
            this.splPrincipal.ResumeLayout(false);
            this.splIzquierdo.Panel1.ResumeLayout(false);
            this.splIzquierdo.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splIzquierdo)).EndInit();
            this.splIzquierdo.ResumeLayout(false);
            this.tlpParteA.ResumeLayout(false);
            this.tlpIzquierdaA.ResumeLayout(false);
            this.grpEmpresa.ResumeLayout(false);
            this.tlpEmpresa.ResumeLayout(false);
            this.tlpEmpresa.PerformLayout();
            this.grpPeriodoCalculo.ResumeLayout(false);
            this.tlpPeriodoCalculo.ResumeLayout(false);
            this.tlpPeriodoCalculo.PerformLayout();
            this.grpPeriodosFiscal.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPeriodosFiscal)).EndInit();
            this.grpTrabajadores.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmpleadosPeriodo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsEmpleadosPeriodo)).EndInit();
            this.tlpRecibo.ResumeLayout(false);
            this.grpTrabajador.ResumeLayout(false);
            this.tlpTrabajador.ResumeLayout(false);
            this.tlpTrabajador.PerformLayout();
            this.tlpCuerpo.ResumeLayout(false);
            this.grpPercepciones.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPercepciones)).EndInit();
            this.cmsMenuRecibo.ResumeLayout(false);
            this.grpDeducciones.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDeducciones)).EndInit();
            this.tlpPie.ResumeLayout(false);
            this.pnlNotas.ResumeLayout(false);
            this.pnlNotas.PerformLayout();
            this.tlpTotales.ResumeLayout(false);
            this.tlpAcciones.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.FlowLayoutPanel pnlFlujo;
        private System.Windows.Forms.Label lblPasoPeriodo;
        private System.Windows.Forms.Label lblPasoIncidencias;
        private System.Windows.Forms.Label lblPasoRevision;
        private System.Windows.Forms.Label lblPasoCierre;
        private System.Windows.Forms.Label lblPasoTimbrado;
        private System.Windows.Forms.Label lblSiguientePaso;
        private System.Windows.Forms.CheckBox chkVerImpuestos;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.SplitContainer splPrincipal;
        private System.Windows.Forms.SplitContainer splIzquierdo;
        private System.Windows.Forms.TableLayoutPanel tlpParteA;
        private System.Windows.Forms.TableLayoutPanel tlpIzquierdaA;
        private System.Windows.Forms.GroupBox grpEmpresa;
        private System.Windows.Forms.TableLayoutPanel tlpEmpresa;
        private System.Windows.Forms.Label lblEmpresa;
        private System.Windows.Forms.Label lblEmpresaActual;
        private System.Windows.Forms.Label lblRFCTitulo;
        private System.Windows.Forms.Label lblRFC;
        private System.Windows.Forms.Label lblRegistroPatronalTitulo;
        private System.Windows.Forms.Label lblRegistroPatronal;
        private System.Windows.Forms.Label lblPeriodicidad;
        private System.Windows.Forms.ComboBox cmbPeriodicidad;
        private System.Windows.Forms.GroupBox grpPeriodoCalculo;
        private System.Windows.Forms.TableLayoutPanel tlpPeriodoCalculo;
        private System.Windows.Forms.Label lblNumeroPeriodo;
        private System.Windows.Forms.TextBox txtNumeroPeriodo;
        private System.Windows.Forms.Label lblEjercicio;
        private System.Windows.Forms.TextBox txtEjercicio;
        private System.Windows.Forms.Label lblFechaInicio;
        private System.Windows.Forms.TextBox txtFechaInicio;
        private System.Windows.Forms.Label lblFechaFin;
        private System.Windows.Forms.TextBox txtFechaFin;
        private System.Windows.Forms.Label lblFechaPago;
        private System.Windows.Forms.TextBox txtFechaPago;
        private System.Windows.Forms.Label lblEstatusPeriodo;
        private System.Windows.Forms.TextBox txtEstatusPeriodo;
        private System.Windows.Forms.Label lblDiaDescanso;
        private System.Windows.Forms.TextBox txtDiaDescanso;
        private System.Windows.Forms.CheckBox chkCalculaSeptimo;
        private System.Windows.Forms.Label lblFestivos;
        private System.Windows.Forms.TextBox txtFestivos;
        private System.Windows.Forms.GroupBox grpPeriodosFiscal;
        private System.Windows.Forms.DataGridView dgvPeriodosFiscal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPeriodoNumero;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPeriodoInicio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPeriodoFin;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPeriodoEstatus;
        private System.Windows.Forms.Label lblAvisoPeriodo;
        private System.Windows.Forms.GroupBox grpTrabajadores;
        private System.Windows.Forms.DataGridView dgvEmpleadosPeriodo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmpAlerta;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmpNumero;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmpNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmpPuesto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmpSalarioDiario;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmpPercepciones;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmpDeducciones;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmpNeto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmpEstatus;
        private System.Windows.Forms.BindingSource bsEmpleadosPeriodo;
        private System.Windows.Forms.TableLayoutPanel tlpRecibo;
        private System.Windows.Forms.GroupBox grpTrabajador;
        private System.Windows.Forms.TableLayoutPanel tlpTrabajador;
        private System.Windows.Forms.Label lblNombreTitulo;
        private System.Windows.Forms.Label lblNombreTrabajador;
        private System.Windows.Forms.Label lblNumeroEmpleadoTitulo;
        private System.Windows.Forms.Label lblNumeroEmpleado;
        private System.Windows.Forms.Label lblRFCTrabajadorTitulo;
        private System.Windows.Forms.Label lblRFCTrabajador;
        private System.Windows.Forms.Label lblCURPTitulo;
        private System.Windows.Forms.Label lblCURP;
        private System.Windows.Forms.Label lblNSSTitulo;
        private System.Windows.Forms.Label lblNSS;
        private System.Windows.Forms.Label lblPuestoTitulo;
        private System.Windows.Forms.Label lblPuestoDepartamento;
        private System.Windows.Forms.Label lblSalarioDiarioTitulo;
        private System.Windows.Forms.Label lblSalarioDiario;
        private System.Windows.Forms.Label lblSBCTitulo;
        private System.Windows.Forms.Label lblSBC;
        private System.Windows.Forms.Label lblDiasPagadosTitulo;
        private System.Windows.Forms.Label lblDiasPagados;
        private System.Windows.Forms.Button btnAgregarPercepcion;
        private System.Windows.Forms.Button btnAgregarDeduccion;
        private System.Windows.Forms.ContextMenuStrip cmsMenuRecibo;
        private System.Windows.Forms.ToolStripMenuItem mnuAgregarIncidencia;
        private System.Windows.Forms.ToolStripMenuItem mnuQuitarConcepto;
        private System.Windows.Forms.ToolStripMenuItem mnuRestaurarBase;
        private System.Windows.Forms.ToolStripMenuItem mnuVerCalculo;
        private System.Windows.Forms.ToolStripMenuItem mnuEditarDiasSemana;
        private System.Windows.Forms.TableLayoutPanel tlpCuerpo;
        private System.Windows.Forms.GroupBox grpPercepciones;
        private System.Windows.Forms.DataGridView dgvPercepciones;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPercClave;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPercConcepto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPercCantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPercGravado;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPercExento;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPercTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPercAlcance;
        private System.Windows.Forms.GroupBox grpDeducciones;
        private System.Windows.Forms.DataGridView dgvDeducciones;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDedClave;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDedConcepto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDedCantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDedGravado;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDedExento;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDedTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDedAlcance;
        private System.Windows.Forms.TableLayoutPanel tlpPie;
        private System.Windows.Forms.Panel pnlNotas;
        private System.Windows.Forms.TextBox txtNotasRecibo;
        private System.Windows.Forms.Label lblNotasRecibo;
        private System.Windows.Forms.TableLayoutPanel tlpTotales;
        private System.Windows.Forms.Label lblTotalPercepcionesTitulo;
        private System.Windows.Forms.Label lblTotalPercepciones;
        private System.Windows.Forms.Label lblTotalDeduccionesTitulo;
        private System.Windows.Forms.Label lblTotalDeducciones;
        private System.Windows.Forms.Label lblTotalPagarTitulo;
        private System.Windows.Forms.Label lblTotalPagar;
        private System.Windows.Forms.TableLayoutPanel tlpAcciones;
        private System.Windows.Forms.Button btnRecalcularPeriodo;
        private System.Windows.Forms.Button btnGuardarPreRecibos;
        private System.Windows.Forms.Button btnVistaPrevia;
        private System.Windows.Forms.Button btnImprimirTodos;
        private System.Windows.Forms.Button btnReabrirCalculo;
        private System.Windows.Forms.Button btnCerrarNomina;
        private System.Drawing.Printing.PrintDocument prnDocRecibo;
        private System.Windows.Forms.PrintPreviewDialog ppdRecibo;
        private System.Windows.Forms.Button btnAgregarPeriodo;
        private System.Windows.Forms.Button btnAgregarEmpleadoPeriodo;
        private System.Windows.Forms.Button btnCargaIncidencias;
        private System.Windows.Forms.Panel pnlLineaEncabezado;

    }
}

