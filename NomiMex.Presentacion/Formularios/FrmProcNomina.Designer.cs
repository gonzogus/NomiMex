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
            this.PnlEncabezado = new System.Windows.Forms.Panel();
            this.ChkVerImpuestos = new System.Windows.Forms.CheckBox();
            this.LblSubtitulo = new System.Windows.Forms.Label();
            this.LblTitulo = new System.Windows.Forms.Label();
            this.splitPrincipal = new System.Windows.Forms.SplitContainer();
            this.splitIzquierdo = new System.Windows.Forms.SplitContainer();
            this.tlpParteA = new System.Windows.Forms.TableLayoutPanel();
            this.tlpIzquierdaA = new System.Windows.Forms.TableLayoutPanel();
            this.GrpEmpresa = new System.Windows.Forms.GroupBox();
            this.tlpEmpresa = new System.Windows.Forms.TableLayoutPanel();
            this.LblEmpresa = new System.Windows.Forms.Label();
            this.LblEmpresaActual = new System.Windows.Forms.Label();
            this.LblRFCTitulo = new System.Windows.Forms.Label();
            this.LblRFC = new System.Windows.Forms.Label();
            this.LblRegistroPatronalTitulo = new System.Windows.Forms.Label();
            this.LblRegistroPatronal = new System.Windows.Forms.Label();
            this.LblPeriodicidad = new System.Windows.Forms.Label();
            this.CmbPeriodicidad = new System.Windows.Forms.ComboBox();
            this.GrpPeriodoCalculo = new System.Windows.Forms.GroupBox();
            this.tlpPeriodoCalculo = new System.Windows.Forms.TableLayoutPanel();
            this.LblNumeroPeriodo = new System.Windows.Forms.Label();
            this.TxtNumeroPeriodo = new System.Windows.Forms.TextBox();
            this.LblEjercicio = new System.Windows.Forms.Label();
            this.TxtEjercicio = new System.Windows.Forms.TextBox();
            this.LblFechaInicio = new System.Windows.Forms.Label();
            this.TxtFechaInicio = new System.Windows.Forms.TextBox();
            this.LblFechaFin = new System.Windows.Forms.Label();
            this.TxtFechaFin = new System.Windows.Forms.TextBox();
            this.LblFechaPago = new System.Windows.Forms.Label();
            this.TxtFechaPago = new System.Windows.Forms.TextBox();
            this.LblEstatusPeriodo = new System.Windows.Forms.Label();
            this.TxtEstatusPeriodo = new System.Windows.Forms.TextBox();
            this.LblDiaDescanso = new System.Windows.Forms.Label();
            this.TxtDiaDescanso = new System.Windows.Forms.TextBox();
            this.ChkCalculaSeptimo = new System.Windows.Forms.CheckBox();
            this.LblFestivos = new System.Windows.Forms.Label();
            this.TxtFestivos = new System.Windows.Forms.TextBox();
            this.GrpPeriodosFiscal = new System.Windows.Forms.GroupBox();
            this.DgvPeriodosFiscal = new System.Windows.Forms.DataGridView();
            this.colPeriodoNumero = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPeriodoInicio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPeriodoFin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPeriodoEstatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BtnAgregarPeriodo = new System.Windows.Forms.Button();
            this.LblAvisoPeriodo = new System.Windows.Forms.Label();
            this.GrpTrabajadores = new System.Windows.Forms.GroupBox();
            this.DgvEmpleadosPeriodo = new System.Windows.Forms.DataGridView();
            this.colEmpAlerta = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmpNumero = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmpNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmpPuesto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmpSalarioDiario = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmpPercepciones = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmpDeducciones = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmpNeto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmpEstatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BsEmpleadosPeriodo = new System.Windows.Forms.BindingSource(this.components);
            this.BtnAgregarEmpleadoPeriodo = new System.Windows.Forms.Button();
            this.BtnCargaIncidencias = new System.Windows.Forms.Button();
            this.tlpRecibo = new System.Windows.Forms.TableLayoutPanel();
            this.GrpTrabajador = new System.Windows.Forms.GroupBox();
            this.tlpTrabajador = new System.Windows.Forms.TableLayoutPanel();
            this.LblNombreTitulo = new System.Windows.Forms.Label();
            this.LblNombreTrabajador = new System.Windows.Forms.Label();
            this.LblNumeroEmpleadoTitulo = new System.Windows.Forms.Label();
            this.LblNumeroEmpleado = new System.Windows.Forms.Label();
            this.LblRFCTrabajadorTitulo = new System.Windows.Forms.Label();
            this.LblRFCTrabajador = new System.Windows.Forms.Label();
            this.LblCURPTitulo = new System.Windows.Forms.Label();
            this.LblCURP = new System.Windows.Forms.Label();
            this.LblNSSTitulo = new System.Windows.Forms.Label();
            this.LblNSS = new System.Windows.Forms.Label();
            this.LblPuestoTitulo = new System.Windows.Forms.Label();
            this.LblPuestoDepartamento = new System.Windows.Forms.Label();
            this.LblSalarioDiarioTitulo = new System.Windows.Forms.Label();
            this.LblSalarioDiario = new System.Windows.Forms.Label();
            this.LblSBCTitulo = new System.Windows.Forms.Label();
            this.LblSBC = new System.Windows.Forms.Label();
            this.LblDiasPagadosTitulo = new System.Windows.Forms.Label();
            this.LblDiasPagados = new System.Windows.Forms.Label();
            this.tlpCuerpo = new System.Windows.Forms.TableLayoutPanel();
            this.GrpPercepciones = new System.Windows.Forms.GroupBox();
            this.DgvPercepciones = new System.Windows.Forms.DataGridView();
            this.CmsMenuRecibo = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuAgregarIncidencia = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEditarDiasSemana = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQuitarConcepto = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRestaurarBase = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuVerCalculo = new System.Windows.Forms.ToolStripMenuItem();
            this.BtnAgregarPercepcion = new System.Windows.Forms.Button();
            this.GrpDeducciones = new System.Windows.Forms.GroupBox();
            this.DgvDeducciones = new System.Windows.Forms.DataGridView();
            this.BtnAgregarDeduccion = new System.Windows.Forms.Button();
            this.tlpPie = new System.Windows.Forms.TableLayoutPanel();
            this.PnlNotas = new System.Windows.Forms.Panel();
            this.TxtNotasRecibo = new System.Windows.Forms.TextBox();
            this.LblNotasRecibo = new System.Windows.Forms.Label();
            this.tlpTotales = new System.Windows.Forms.TableLayoutPanel();
            this.LblTotalPercepcionesTitulo = new System.Windows.Forms.Label();
            this.LblTotalPercepciones = new System.Windows.Forms.Label();
            this.LblTotalDeduccionesTitulo = new System.Windows.Forms.Label();
            this.LblTotalDeducciones = new System.Windows.Forms.Label();
            this.LblTotalPagarTitulo = new System.Windows.Forms.Label();
            this.LblTotalPagar = new System.Windows.Forms.Label();
            this.tlpAcciones = new System.Windows.Forms.TableLayoutPanel();
            this.BtnRecalcularPeriodo = new System.Windows.Forms.Button();
            this.BtnGuardarPreRecibos = new System.Windows.Forms.Button();
            this.BtnVistaPrevia = new System.Windows.Forms.Button();
            this.BtnImprimirTodos = new System.Windows.Forms.Button();
            this.BtnCerrarNomina = new System.Windows.Forms.Button();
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
            this.PrintDocRecibo = new System.Drawing.Printing.PrintDocument();
            this.PpdRecibo = new System.Windows.Forms.PrintPreviewDialog();
            this.PnlEncabezado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitPrincipal)).BeginInit();
            this.splitPrincipal.Panel1.SuspendLayout();
            this.splitPrincipal.Panel2.SuspendLayout();
            this.splitPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitIzquierdo)).BeginInit();
            this.splitIzquierdo.Panel1.SuspendLayout();
            this.splitIzquierdo.Panel2.SuspendLayout();
            this.splitIzquierdo.SuspendLayout();
            this.tlpParteA.SuspendLayout();
            this.tlpIzquierdaA.SuspendLayout();
            this.GrpEmpresa.SuspendLayout();
            this.tlpEmpresa.SuspendLayout();
            this.GrpPeriodoCalculo.SuspendLayout();
            this.tlpPeriodoCalculo.SuspendLayout();
            this.GrpPeriodosFiscal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvPeriodosFiscal)).BeginInit();
            this.GrpTrabajadores.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvEmpleadosPeriodo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BsEmpleadosPeriodo)).BeginInit();
            this.tlpRecibo.SuspendLayout();
            this.GrpTrabajador.SuspendLayout();
            this.tlpTrabajador.SuspendLayout();
            this.tlpCuerpo.SuspendLayout();
            this.GrpPercepciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvPercepciones)).BeginInit();
            this.CmsMenuRecibo.SuspendLayout();
            this.GrpDeducciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvDeducciones)).BeginInit();
            this.tlpPie.SuspendLayout();
            this.PnlNotas.SuspendLayout();
            this.tlpTotales.SuspendLayout();
            this.tlpAcciones.SuspendLayout();
            this.SuspendLayout();
            // 
            // PnlEncabezado
            // 
            this.PnlEncabezado.BackColor = System.Drawing.Color.White;
            this.PnlEncabezado.Controls.Add(this.ChkVerImpuestos);
            this.PnlEncabezado.Controls.Add(this.LblSubtitulo);
            this.PnlEncabezado.Controls.Add(this.LblTitulo);
            this.PnlEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlEncabezado.Location = new System.Drawing.Point(0, 0);
            this.PnlEncabezado.Name = "PnlEncabezado";
            this.PnlEncabezado.Size = new System.Drawing.Size(1366, 58);
            this.PnlEncabezado.TabIndex = 1;
            // 
            // ChkVerImpuestos
            // 
            this.ChkVerImpuestos.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ChkVerImpuestos.AutoSize = true;
            this.ChkVerImpuestos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ChkVerImpuestos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.ChkVerImpuestos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.ChkVerImpuestos.Location = new System.Drawing.Point(1046, 20);
            this.ChkVerImpuestos.Name = "ChkVerImpuestos";
            this.ChkVerImpuestos.Size = new System.Drawing.Size(300, 19);
            this.ChkVerImpuestos.TabIndex = 2;
            this.ChkVerImpuestos.Text = "Visualizar impuestos (Gravado / Exento / Alcance)";
            this.ChkVerImpuestos.UseVisualStyleBackColor = true;
            this.ChkVerImpuestos.CheckedChanged += new System.EventHandler(this.ChkVerImpuestos_CheckedChanged);
            // 
            // LblSubtitulo
            // 
            this.LblSubtitulo.AutoSize = true;
            this.LblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.LblSubtitulo.Location = new System.Drawing.Point(21, 36);
            this.LblSubtitulo.Name = "LblSubtitulo";
            this.LblSubtitulo.Size = new System.Drawing.Size(482, 15);
            this.LblSubtitulo.TabIndex = 1;
            this.LblSubtitulo.Text = "Revise el pre-recibo de cada trabajador, capture incidencias y cierre la nómina d" +
    "el periodo.";
            // 
            // LblTitulo
            // 
            this.LblTitulo.AutoSize = true;
            this.LblTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.LblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.LblTitulo.Location = new System.Drawing.Point(20, 6);
            this.LblTitulo.Name = "LblTitulo";
            this.LblTitulo.Size = new System.Drawing.Size(174, 25);
            this.LblTitulo.TabIndex = 0;
            this.LblTitulo.Text = "Proceso de nómina";
            // 
            // splitPrincipal
            // 
            this.splitPrincipal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.splitPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitPrincipal.Location = new System.Drawing.Point(0, 58);
            this.splitPrincipal.Name = "splitPrincipal";
            // 
            // splitPrincipal.Panel1
            // 
            this.splitPrincipal.Panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.splitPrincipal.Panel1.Controls.Add(this.splitIzquierdo);
            this.splitPrincipal.Panel1MinSize = 480;
            // 
            // splitPrincipal.Panel2
            // 
            this.splitPrincipal.Panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.splitPrincipal.Panel2.Controls.Add(this.tlpRecibo);
            this.splitPrincipal.Panel2MinSize = 560;
            this.splitPrincipal.Size = new System.Drawing.Size(1366, 710);
            this.splitPrincipal.SplitterDistance = 650;
            this.splitPrincipal.SplitterWidth = 5;
            this.splitPrincipal.TabIndex = 0;
            // 
            // splitIzquierdo
            // 
            this.splitIzquierdo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.splitIzquierdo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitIzquierdo.Location = new System.Drawing.Point(0, 0);
            this.splitIzquierdo.Name = "splitIzquierdo";
            this.splitIzquierdo.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitIzquierdo.Panel1
            // 
            this.splitIzquierdo.Panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.splitIzquierdo.Panel1.Controls.Add(this.tlpParteA);
            this.splitIzquierdo.Panel1MinSize = 340;
            // 
            // splitIzquierdo.Panel2
            // 
            this.splitIzquierdo.Panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.splitIzquierdo.Panel2.Controls.Add(this.GrpTrabajadores);
            this.splitIzquierdo.Panel2MinSize = 140;
            this.splitIzquierdo.Size = new System.Drawing.Size(650, 710);
            this.splitIzquierdo.SplitterDistance = 372;
            this.splitIzquierdo.SplitterWidth = 5;
            this.splitIzquierdo.TabIndex = 0;
            // 
            // tlpParteA
            // 
            this.tlpParteA.ColumnCount = 2;
            this.tlpParteA.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpParteA.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpParteA.Controls.Add(this.tlpIzquierdaA, 0, 0);
            this.tlpParteA.Controls.Add(this.GrpPeriodosFiscal, 1, 0);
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
            this.tlpIzquierdaA.Controls.Add(this.GrpEmpresa, 0, 0);
            this.tlpIzquierdaA.Controls.Add(this.GrpPeriodoCalculo, 0, 1);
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
            // GrpEmpresa
            // 
            this.GrpEmpresa.Controls.Add(this.tlpEmpresa);
            this.GrpEmpresa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.GrpEmpresa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.GrpEmpresa.Location = new System.Drawing.Point(3, 3);
            this.GrpEmpresa.Name = "GrpEmpresa";
            this.GrpEmpresa.Padding = new System.Windows.Forms.Padding(6, 2, 6, 4);
            this.GrpEmpresa.Size = new System.Drawing.Size(304, 128);
            this.GrpEmpresa.TabIndex = 0;
            this.GrpEmpresa.TabStop = false;
            this.GrpEmpresa.Text = "Empresa";
            // 
            // tlpEmpresa
            // 
            this.tlpEmpresa.ColumnCount = 2;
            this.tlpEmpresa.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpEmpresa.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpEmpresa.Controls.Add(this.LblEmpresa, 0, 0);
            this.tlpEmpresa.Controls.Add(this.LblEmpresaActual, 1, 0);
            this.tlpEmpresa.Controls.Add(this.LblRFCTitulo, 0, 1);
            this.tlpEmpresa.Controls.Add(this.LblRFC, 1, 1);
            this.tlpEmpresa.Controls.Add(this.LblRegistroPatronalTitulo, 0, 2);
            this.tlpEmpresa.Controls.Add(this.LblRegistroPatronal, 1, 2);
            this.tlpEmpresa.Controls.Add(this.LblPeriodicidad, 0, 3);
            this.tlpEmpresa.Controls.Add(this.CmbPeriodicidad, 1, 3);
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
            // LblEmpresa
            // 
            this.LblEmpresa.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.LblEmpresa.AutoSize = true;
            this.LblEmpresa.Location = new System.Drawing.Point(3, 5);
            this.LblEmpresa.Name = "LblEmpresa";
            this.LblEmpresa.Size = new System.Drawing.Size(52, 15);
            this.LblEmpresa.TabIndex = 0;
            this.LblEmpresa.Text = "Empresa";
            // 
            // LblEmpresaActual
            // 
            this.LblEmpresaActual.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.LblEmpresaActual.AutoEllipsis = true;
            this.LblEmpresaActual.Location = new System.Drawing.Point(86, 3);
            this.LblEmpresaActual.Name = "LblEmpresaActual";
            this.LblEmpresaActual.Size = new System.Drawing.Size(203, 23);
            // 
            // LblRFCTitulo
            // 
            this.LblRFCTitulo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.LblRFCTitulo.AutoSize = true;
            this.LblRFCTitulo.Location = new System.Drawing.Point(3, 31);
            this.LblRFCTitulo.Name = "LblRFCTitulo";
            this.LblRFCTitulo.Size = new System.Drawing.Size(28, 15);
            this.LblRFCTitulo.TabIndex = 1;
            this.LblRFCTitulo.Text = "RFC";
            // 
            // LblRFC
            // 
            this.LblRFC.AutoEllipsis = true;
            this.LblRFC.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblRFC.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.LblRFC.Location = new System.Drawing.Point(86, 26);
            this.LblRFC.Name = "LblRFC";
            this.LblRFC.Size = new System.Drawing.Size(203, 26);
            this.LblRFC.TabIndex = 1;
            this.LblRFC.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LblRegistroPatronalTitulo
            // 
            this.LblRegistroPatronalTitulo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.LblRegistroPatronalTitulo.AutoSize = true;
            this.LblRegistroPatronalTitulo.Location = new System.Drawing.Point(3, 57);
            this.LblRegistroPatronalTitulo.Name = "LblRegistroPatronalTitulo";
            this.LblRegistroPatronalTitulo.Size = new System.Drawing.Size(77, 15);
            this.LblRegistroPatronalTitulo.TabIndex = 2;
            this.LblRegistroPatronalTitulo.Text = "Reg. patronal";
            // 
            // LblRegistroPatronal
            // 
            this.LblRegistroPatronal.AutoEllipsis = true;
            this.LblRegistroPatronal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblRegistroPatronal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.LblRegistroPatronal.Location = new System.Drawing.Point(86, 52);
            this.LblRegistroPatronal.Name = "LblRegistroPatronal";
            this.LblRegistroPatronal.Size = new System.Drawing.Size(203, 26);
            this.LblRegistroPatronal.TabIndex = 2;
            this.LblRegistroPatronal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LblPeriodicidad
            // 
            this.LblPeriodicidad.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.LblPeriodicidad.AutoSize = true;
            this.LblPeriodicidad.Location = new System.Drawing.Point(3, 84);
            this.LblPeriodicidad.Name = "LblPeriodicidad";
            this.LblPeriodicidad.Size = new System.Drawing.Size(73, 15);
            this.LblPeriodicidad.TabIndex = 3;
            this.LblPeriodicidad.Text = "Periodicidad";
            // 
            // CmbPeriodicidad
            // 
            this.CmbPeriodicidad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.CmbPeriodicidad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbPeriodicidad.FormattingEnabled = true;
            this.CmbPeriodicidad.Location = new System.Drawing.Point(86, 81);
            this.CmbPeriodicidad.Name = "CmbPeriodicidad";
            this.CmbPeriodicidad.Size = new System.Drawing.Size(203, 23);
            this.CmbPeriodicidad.TabIndex = 1;
            this.CmbPeriodicidad.SelectedIndexChanged += new System.EventHandler(this.CmbPeriodicidad_SelectedIndexChanged);
            // 
            // GrpPeriodoCalculo
            // 
            this.GrpPeriodoCalculo.Controls.Add(this.tlpPeriodoCalculo);
            this.GrpPeriodoCalculo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.GrpPeriodoCalculo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.GrpPeriodoCalculo.Location = new System.Drawing.Point(3, 137);
            this.GrpPeriodoCalculo.Name = "GrpPeriodoCalculo";
            this.GrpPeriodoCalculo.Padding = new System.Windows.Forms.Padding(6, 2, 6, 4);
            this.GrpPeriodoCalculo.Size = new System.Drawing.Size(304, 214);
            this.GrpPeriodoCalculo.TabIndex = 1;
            this.GrpPeriodoCalculo.TabStop = false;
            this.GrpPeriodoCalculo.Text = "Periodo en cálculo (solo lectura)";
            // 
            // tlpPeriodoCalculo
            // 
            this.tlpPeriodoCalculo.ColumnCount = 4;
            this.tlpPeriodoCalculo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpPeriodoCalculo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpPeriodoCalculo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpPeriodoCalculo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpPeriodoCalculo.Controls.Add(this.LblNumeroPeriodo, 0, 0);
            this.tlpPeriodoCalculo.Controls.Add(this.TxtNumeroPeriodo, 1, 0);
            this.tlpPeriodoCalculo.Controls.Add(this.LblEjercicio, 2, 0);
            this.tlpPeriodoCalculo.Controls.Add(this.TxtEjercicio, 3, 0);
            this.tlpPeriodoCalculo.Controls.Add(this.LblFechaInicio, 0, 1);
            this.tlpPeriodoCalculo.Controls.Add(this.TxtFechaInicio, 1, 1);
            this.tlpPeriodoCalculo.Controls.Add(this.LblFechaFin, 2, 1);
            this.tlpPeriodoCalculo.Controls.Add(this.TxtFechaFin, 3, 1);
            this.tlpPeriodoCalculo.Controls.Add(this.LblFechaPago, 0, 2);
            this.tlpPeriodoCalculo.Controls.Add(this.TxtFechaPago, 1, 2);
            this.tlpPeriodoCalculo.Controls.Add(this.LblEstatusPeriodo, 2, 2);
            this.tlpPeriodoCalculo.Controls.Add(this.TxtEstatusPeriodo, 3, 2);
            this.tlpPeriodoCalculo.Controls.Add(this.LblDiaDescanso, 0, 3);
            this.tlpPeriodoCalculo.Controls.Add(this.TxtDiaDescanso, 1, 3);
            this.tlpPeriodoCalculo.Controls.Add(this.ChkCalculaSeptimo, 2, 3);
            this.tlpPeriodoCalculo.Controls.Add(this.LblFestivos, 0, 4);
            this.tlpPeriodoCalculo.Controls.Add(this.TxtFestivos, 1, 4);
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
            // LblNumeroPeriodo
            // 
            this.LblNumeroPeriodo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.LblNumeroPeriodo.AutoSize = true;
            this.LblNumeroPeriodo.Location = new System.Drawing.Point(3, 6);
            this.LblNumeroPeriodo.Name = "LblNumeroPeriodo";
            this.LblNumeroPeriodo.Size = new System.Drawing.Size(48, 15);
            this.LblNumeroPeriodo.TabIndex = 0;
            this.LblNumeroPeriodo.Text = "Periodo";
            // 
            // TxtNumeroPeriodo
            // 
            this.TxtNumeroPeriodo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.TxtNumeroPeriodo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.TxtNumeroPeriodo.Location = new System.Drawing.Point(66, 3);
            this.TxtNumeroPeriodo.Name = "TxtNumeroPeriodo";
            this.TxtNumeroPeriodo.ReadOnly = true;
            this.TxtNumeroPeriodo.Size = new System.Drawing.Size(80, 23);
            this.TxtNumeroPeriodo.TabIndex = 0;
            this.TxtNumeroPeriodo.TabStop = false;
            // 
            // LblEjercicio
            // 
            this.LblEjercicio.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.LblEjercicio.AutoSize = true;
            this.LblEjercicio.Location = new System.Drawing.Point(152, 6);
            this.LblEjercicio.Name = "LblEjercicio";
            this.LblEjercicio.Size = new System.Drawing.Size(51, 15);
            this.LblEjercicio.TabIndex = 1;
            this.LblEjercicio.Text = "Ejercicio";
            // 
            // TxtEjercicio
            // 
            this.TxtEjercicio.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.TxtEjercicio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.TxtEjercicio.Location = new System.Drawing.Point(209, 3);
            this.TxtEjercicio.Name = "TxtEjercicio";
            this.TxtEjercicio.ReadOnly = true;
            this.TxtEjercicio.Size = new System.Drawing.Size(80, 23);
            this.TxtEjercicio.TabIndex = 1;
            this.TxtEjercicio.TabStop = false;
            // 
            // LblFechaInicio
            // 
            this.LblFechaInicio.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.LblFechaInicio.AutoSize = true;
            this.LblFechaInicio.Location = new System.Drawing.Point(3, 34);
            this.LblFechaInicio.Name = "LblFechaInicio";
            this.LblFechaInicio.Size = new System.Drawing.Size(36, 15);
            this.LblFechaInicio.TabIndex = 2;
            this.LblFechaInicio.Text = "Inicio";
            // 
            // TxtFechaInicio
            // 
            this.TxtFechaInicio.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.TxtFechaInicio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.TxtFechaInicio.Location = new System.Drawing.Point(66, 31);
            this.TxtFechaInicio.Name = "TxtFechaInicio";
            this.TxtFechaInicio.ReadOnly = true;
            this.TxtFechaInicio.Size = new System.Drawing.Size(80, 23);
            this.TxtFechaInicio.TabIndex = 2;
            this.TxtFechaInicio.TabStop = false;
            // 
            // LblFechaFin
            // 
            this.LblFechaFin.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.LblFechaFin.AutoSize = true;
            this.LblFechaFin.Location = new System.Drawing.Point(152, 34);
            this.LblFechaFin.Name = "LblFechaFin";
            this.LblFechaFin.Size = new System.Drawing.Size(23, 15);
            this.LblFechaFin.TabIndex = 3;
            this.LblFechaFin.Text = "Fin";
            // 
            // TxtFechaFin
            // 
            this.TxtFechaFin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.TxtFechaFin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.TxtFechaFin.Location = new System.Drawing.Point(209, 31);
            this.TxtFechaFin.Name = "TxtFechaFin";
            this.TxtFechaFin.ReadOnly = true;
            this.TxtFechaFin.Size = new System.Drawing.Size(80, 23);
            this.TxtFechaFin.TabIndex = 3;
            this.TxtFechaFin.TabStop = false;
            // 
            // LblFechaPago
            // 
            this.LblFechaPago.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.LblFechaPago.AutoSize = true;
            this.LblFechaPago.Location = new System.Drawing.Point(3, 62);
            this.LblFechaPago.Name = "LblFechaPago";
            this.LblFechaPago.Size = new System.Drawing.Size(34, 15);
            this.LblFechaPago.TabIndex = 4;
            this.LblFechaPago.Text = "Pago";
            // 
            // TxtFechaPago
            // 
            this.TxtFechaPago.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.TxtFechaPago.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.TxtFechaPago.Location = new System.Drawing.Point(66, 59);
            this.TxtFechaPago.Name = "TxtFechaPago";
            this.TxtFechaPago.ReadOnly = true;
            this.TxtFechaPago.Size = new System.Drawing.Size(80, 23);
            this.TxtFechaPago.TabIndex = 4;
            this.TxtFechaPago.TabStop = false;
            // 
            // LblEstatusPeriodo
            // 
            this.LblEstatusPeriodo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.LblEstatusPeriodo.AutoSize = true;
            this.LblEstatusPeriodo.Location = new System.Drawing.Point(152, 62);
            this.LblEstatusPeriodo.Name = "LblEstatusPeriodo";
            this.LblEstatusPeriodo.Size = new System.Drawing.Size(44, 15);
            this.LblEstatusPeriodo.TabIndex = 5;
            this.LblEstatusPeriodo.Text = "Estatus";
            // 
            // TxtEstatusPeriodo
            // 
            this.TxtEstatusPeriodo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.TxtEstatusPeriodo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.TxtEstatusPeriodo.Location = new System.Drawing.Point(209, 59);
            this.TxtEstatusPeriodo.Name = "TxtEstatusPeriodo";
            this.TxtEstatusPeriodo.ReadOnly = true;
            this.TxtEstatusPeriodo.Size = new System.Drawing.Size(80, 23);
            this.TxtEstatusPeriodo.TabIndex = 5;
            this.TxtEstatusPeriodo.TabStop = false;
            // 
            // LblDiaDescanso
            // 
            this.LblDiaDescanso.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.LblDiaDescanso.AutoSize = true;
            this.LblDiaDescanso.Location = new System.Drawing.Point(3, 90);
            this.LblDiaDescanso.Name = "LblDiaDescanso";
            this.LblDiaDescanso.Size = new System.Drawing.Size(57, 15);
            this.LblDiaDescanso.TabIndex = 6;
            this.LblDiaDescanso.Text = "Descanso";
            // 
            // TxtDiaDescanso
            // 
            this.TxtDiaDescanso.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.TxtDiaDescanso.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.TxtDiaDescanso.Location = new System.Drawing.Point(66, 87);
            this.TxtDiaDescanso.Name = "TxtDiaDescanso";
            this.TxtDiaDescanso.ReadOnly = true;
            this.TxtDiaDescanso.Size = new System.Drawing.Size(80, 23);
            this.TxtDiaDescanso.TabIndex = 6;
            this.TxtDiaDescanso.TabStop = false;
            // 
            // ChkCalculaSeptimo
            // 
            this.ChkCalculaSeptimo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.ChkCalculaSeptimo.AutoSize = true;
            this.tlpPeriodoCalculo.SetColumnSpan(this.ChkCalculaSeptimo, 2);
            this.ChkCalculaSeptimo.Enabled = false;
            this.ChkCalculaSeptimo.Location = new System.Drawing.Point(152, 88);
            this.ChkCalculaSeptimo.Name = "ChkCalculaSeptimo";
            this.ChkCalculaSeptimo.Size = new System.Drawing.Size(134, 19);
            this.ChkCalculaSeptimo.TabIndex = 7;
            this.ChkCalculaSeptimo.Text = "¿Se calcula 7mo día?";
            this.ChkCalculaSeptimo.UseVisualStyleBackColor = true;
            // 
            // LblFestivos
            // 
            this.LblFestivos.AutoSize = true;
            this.LblFestivos.Location = new System.Drawing.Point(3, 120);
            this.LblFestivos.Margin = new System.Windows.Forms.Padding(3, 8, 3, 0);
            this.LblFestivos.Name = "LblFestivos";
            this.LblFestivos.Size = new System.Drawing.Size(49, 15);
            this.LblFestivos.TabIndex = 8;
            this.LblFestivos.Text = "Festivos";
            // 
            // TxtFestivos
            // 
            this.TxtFestivos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tlpPeriodoCalculo.SetColumnSpan(this.TxtFestivos, 3);
            this.TxtFestivos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TxtFestivos.Location = new System.Drawing.Point(66, 115);
            this.TxtFestivos.Multiline = true;
            this.TxtFestivos.Name = "TxtFestivos";
            this.TxtFestivos.ReadOnly = true;
            this.TxtFestivos.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.TxtFestivos.Size = new System.Drawing.Size(223, 74);
            this.TxtFestivos.TabIndex = 8;
            this.TxtFestivos.TabStop = false;
            // 
            // GrpPeriodosFiscal
            // 
            this.GrpPeriodosFiscal.Controls.Add(this.DgvPeriodosFiscal);
            this.GrpPeriodosFiscal.Controls.Add(this.BtnAgregarPeriodo);
            this.GrpPeriodosFiscal.Controls.Add(this.LblAvisoPeriodo);
            this.GrpPeriodosFiscal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.GrpPeriodosFiscal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.GrpPeriodosFiscal.Location = new System.Drawing.Point(328, 9);
            this.GrpPeriodosFiscal.Name = "GrpPeriodosFiscal";
            this.GrpPeriodosFiscal.Padding = new System.Windows.Forms.Padding(6, 2, 6, 6);
            this.GrpPeriodosFiscal.Size = new System.Drawing.Size(313, 354);
            this.GrpPeriodosFiscal.TabIndex = 1;
            this.GrpPeriodosFiscal.TabStop = false;
            this.GrpPeriodosFiscal.Text = "Periodos del ejercicio fiscal";
            // 
            // DgvPeriodosFiscal
            // 
            this.DgvPeriodosFiscal.AllowUserToAddRows = false;
            this.DgvPeriodosFiscal.AllowUserToDeleteRows = false;
            this.DgvPeriodosFiscal.AllowUserToResizeRows = false;
            this.DgvPeriodosFiscal.AutoGenerateColumns = false;
            this.DgvPeriodosFiscal.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DgvPeriodosFiscal.BackgroundColor = System.Drawing.Color.White;
            this.DgvPeriodosFiscal.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.DgvPeriodosFiscal.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DgvPeriodosFiscal.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.DgvPeriodosFiscal.ColumnHeadersHeight = 30;
            this.DgvPeriodosFiscal.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.DgvPeriodosFiscal.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPeriodoNumero,
            this.colPeriodoInicio,
            this.colPeriodoFin,
            this.colPeriodoEstatus});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DgvPeriodosFiscal.DefaultCellStyle = dataGridViewCellStyle2;
            this.DgvPeriodosFiscal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DgvPeriodosFiscal.EnableHeadersVisualStyles = false;
            this.DgvPeriodosFiscal.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.DgvPeriodosFiscal.Location = new System.Drawing.Point(6, 63);
            this.DgvPeriodosFiscal.MultiSelect = false;
            this.DgvPeriodosFiscal.Name = "DgvPeriodosFiscal";
            this.DgvPeriodosFiscal.ReadOnly = true;
            this.DgvPeriodosFiscal.RowHeadersVisible = false;
            this.DgvPeriodosFiscal.RowTemplate.Height = 26;
            this.DgvPeriodosFiscal.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DgvPeriodosFiscal.Size = new System.Drawing.Size(301, 239);
            this.DgvPeriodosFiscal.TabIndex = 0;
            this.DgvPeriodosFiscal.SelectionChanged += new System.EventHandler(this.DgvPeriodosFiscal_SelectionChanged);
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
            // BtnAgregarPeriodo
            // 
            this.BtnAgregarPeriodo.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtnAgregarPeriodo.Location = new System.Drawing.Point(6, 18);
            this.BtnAgregarPeriodo.Name = "BtnAgregarPeriodo";
            this.BtnAgregarPeriodo.Size = new System.Drawing.Size(301, 45);
            this.BtnAgregarPeriodo.TabIndex = 2;
            this.BtnAgregarPeriodo.Text = "Agregar periodo especial (SAT 99)";
            this.BtnAgregarPeriodo.UseVisualStyleBackColor = true;
            this.BtnAgregarPeriodo.Click += new System.EventHandler(this.BtnAgregarPeriodo_Click);
            // 
            // LblAvisoPeriodo
            // 
            this.LblAvisoPeriodo.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.LblAvisoPeriodo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.LblAvisoPeriodo.Location = new System.Drawing.Point(6, 302);
            this.LblAvisoPeriodo.Name = "LblAvisoPeriodo";
            this.LblAvisoPeriodo.Size = new System.Drawing.Size(301, 46);
            this.LblAvisoPeriodo.TabIndex = 1;
            this.LblAvisoPeriodo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // GrpTrabajadores
            // 
            this.GrpTrabajadores.Controls.Add(this.DgvEmpleadosPeriodo);
            this.GrpTrabajadores.Controls.Add(this.BtnAgregarEmpleadoPeriodo);
            this.GrpTrabajadores.Controls.Add(this.BtnCargaIncidencias);
            this.GrpTrabajadores.Dock = System.Windows.Forms.DockStyle.Fill;
            this.GrpTrabajadores.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.GrpTrabajadores.Location = new System.Drawing.Point(0, 0);
            this.GrpTrabajadores.Name = "GrpTrabajadores";
            this.GrpTrabajadores.Padding = new System.Windows.Forms.Padding(8, 2, 8, 8);
            this.GrpTrabajadores.Size = new System.Drawing.Size(650, 333);
            this.GrpTrabajadores.TabIndex = 0;
            this.GrpTrabajadores.TabStop = false;
            this.GrpTrabajadores.Text = "Trabajadores del periodo en proceso";
            // 
            // DgvEmpleadosPeriodo
            // 
            this.DgvEmpleadosPeriodo.AllowUserToAddRows = false;
            this.DgvEmpleadosPeriodo.AllowUserToDeleteRows = false;
            this.DgvEmpleadosPeriodo.AllowUserToResizeRows = false;
            this.DgvEmpleadosPeriodo.AutoGenerateColumns = false;
            this.DgvEmpleadosPeriodo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DgvEmpleadosPeriodo.BackgroundColor = System.Drawing.Color.White;
            this.DgvEmpleadosPeriodo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.DgvEmpleadosPeriodo.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DgvEmpleadosPeriodo.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.DgvEmpleadosPeriodo.ColumnHeadersHeight = 42;
            this.DgvEmpleadosPeriodo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.DgvEmpleadosPeriodo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colEmpAlerta,
            this.colEmpNumero,
            this.colEmpNombre,
            this.colEmpPuesto,
            this.colEmpSalarioDiario,
            this.colEmpPercepciones,
            this.colEmpDeducciones,
            this.colEmpNeto,
            this.colEmpEstatus});
            this.DgvEmpleadosPeriodo.DataSource = this.BsEmpleadosPeriodo;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DgvEmpleadosPeriodo.DefaultCellStyle = dataGridViewCellStyle8;
            this.DgvEmpleadosPeriodo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DgvEmpleadosPeriodo.EnableHeadersVisualStyles = false;
            this.DgvEmpleadosPeriodo.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.DgvEmpleadosPeriodo.Location = new System.Drawing.Point(8, 48);
            this.DgvEmpleadosPeriodo.MultiSelect = false;
            this.DgvEmpleadosPeriodo.Name = "DgvEmpleadosPeriodo";
            this.DgvEmpleadosPeriodo.ReadOnly = true;
            this.DgvEmpleadosPeriodo.RowHeadersVisible = false;
            this.DgvEmpleadosPeriodo.RowTemplate.Height = 28;
            this.DgvEmpleadosPeriodo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DgvEmpleadosPeriodo.Size = new System.Drawing.Size(634, 277);
            this.DgvEmpleadosPeriodo.TabIndex = 0;
            this.DgvEmpleadosPeriodo.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.DgvEmpleadosPeriodo_CellFormatting);
            this.DgvEmpleadosPeriodo.SelectionChanged += new System.EventHandler(this.DgvEmpleadosPeriodo_SelectionChanged);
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
            // BsEmpleadosPeriodo
            // 
            this.BsEmpleadosPeriodo.DataSource = typeof(NomiMex.Entidades.Vistas.PreReciboDTO);
            // 
            // BtnAgregarEmpleadoPeriodo
            // 
            this.BtnAgregarEmpleadoPeriodo.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtnAgregarEmpleadoPeriodo.Location = new System.Drawing.Point(8, 18);
            this.BtnAgregarEmpleadoPeriodo.Name = "BtnAgregarEmpleadoPeriodo";
            this.BtnAgregarEmpleadoPeriodo.Size = new System.Drawing.Size(634, 30);
            this.BtnAgregarEmpleadoPeriodo.TabIndex = 1;
            this.BtnAgregarEmpleadoPeriodo.Text = "+ Agregar empleado al periodo";
            this.BtnAgregarEmpleadoPeriodo.UseVisualStyleBackColor = true;
            this.BtnAgregarEmpleadoPeriodo.Click += new System.EventHandler(this.BtnAgregarEmpleadoPeriodo_Click);
            // 
            // BtnCargaIncidencias
            // 
            this.BtnCargaIncidencias.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtnCargaIncidencias.Name = "BtnCargaIncidencias";
            this.BtnCargaIncidencias.Size = new System.Drawing.Size(634, 30);
            this.BtnCargaIncidencias.TabIndex = 2;
            this.BtnCargaIncidencias.Text = "Carga masiva de incidencias (Excel / CSV)...";
            this.BtnCargaIncidencias.UseVisualStyleBackColor = true;
            this.BtnCargaIncidencias.Click += new System.EventHandler(this.BtnCargaIncidencias_Click);
            // 
            // tlpRecibo
            // 
            this.tlpRecibo.ColumnCount = 1;
            this.tlpRecibo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRecibo.Controls.Add(this.GrpTrabajador, 0, 0);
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
            // GrpTrabajador
            // 
            this.GrpTrabajador.Controls.Add(this.tlpTrabajador);
            this.GrpTrabajador.Dock = System.Windows.Forms.DockStyle.Fill;
            this.GrpTrabajador.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.GrpTrabajador.Location = new System.Drawing.Point(9, 9);
            this.GrpTrabajador.Name = "GrpTrabajador";
            this.GrpTrabajador.Padding = new System.Windows.Forms.Padding(6, 2, 6, 4);
            this.GrpTrabajador.Size = new System.Drawing.Size(693, 100);
            this.GrpTrabajador.TabIndex = 0;
            this.GrpTrabajador.TabStop = false;
            this.GrpTrabajador.Text = "Datos del trabajador";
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
            this.tlpTrabajador.Controls.Add(this.LblNombreTitulo, 0, 0);
            this.tlpTrabajador.Controls.Add(this.LblNombreTrabajador, 1, 0);
            this.tlpTrabajador.Controls.Add(this.LblNumeroEmpleadoTitulo, 2, 0);
            this.tlpTrabajador.Controls.Add(this.LblNumeroEmpleado, 3, 0);
            this.tlpTrabajador.Controls.Add(this.LblRFCTrabajadorTitulo, 4, 0);
            this.tlpTrabajador.Controls.Add(this.LblRFCTrabajador, 5, 0);
            this.tlpTrabajador.Controls.Add(this.LblCURPTitulo, 0, 1);
            this.tlpTrabajador.Controls.Add(this.LblCURP, 1, 1);
            this.tlpTrabajador.Controls.Add(this.LblNSSTitulo, 2, 1);
            this.tlpTrabajador.Controls.Add(this.LblNSS, 3, 1);
            this.tlpTrabajador.Controls.Add(this.LblPuestoTitulo, 4, 1);
            this.tlpTrabajador.Controls.Add(this.LblPuestoDepartamento, 5, 1);
            this.tlpTrabajador.Controls.Add(this.LblSalarioDiarioTitulo, 0, 2);
            this.tlpTrabajador.Controls.Add(this.LblSalarioDiario, 1, 2);
            this.tlpTrabajador.Controls.Add(this.LblSBCTitulo, 2, 2);
            this.tlpTrabajador.Controls.Add(this.LblSBC, 3, 2);
            this.tlpTrabajador.Controls.Add(this.LblDiasPagadosTitulo, 4, 2);
            this.tlpTrabajador.Controls.Add(this.LblDiasPagados, 5, 2);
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
            // LblNombreTitulo
            // 
            this.LblNombreTitulo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.LblNombreTitulo.AutoSize = true;
            this.LblNombreTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.LblNombreTitulo.Location = new System.Drawing.Point(3, 5);
            this.LblNombreTitulo.Name = "LblNombreTitulo";
            this.LblNombreTitulo.Size = new System.Drawing.Size(51, 15);
            this.LblNombreTitulo.TabIndex = 0;
            this.LblNombreTitulo.Text = "Nombre";
            // 
            // LblNombreTrabajador
            // 
            this.LblNombreTrabajador.AutoEllipsis = true;
            this.LblNombreTrabajador.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblNombreTrabajador.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.LblNombreTrabajador.Location = new System.Drawing.Point(76, 0);
            this.LblNombreTrabajador.Name = "LblNombreTrabajador";
            this.LblNombreTrabajador.Size = new System.Drawing.Size(166, 25);
            this.LblNombreTrabajador.TabIndex = 1;
            this.LblNombreTrabajador.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LblNumeroEmpleadoTitulo
            // 
            this.LblNumeroEmpleadoTitulo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.LblNumeroEmpleadoTitulo.AutoSize = true;
            this.LblNumeroEmpleadoTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.LblNumeroEmpleadoTitulo.Location = new System.Drawing.Point(248, 5);
            this.LblNumeroEmpleadoTitulo.Name = "LblNumeroEmpleadoTitulo";
            this.LblNumeroEmpleadoTitulo.Size = new System.Drawing.Size(82, 15);
            this.LblNumeroEmpleadoTitulo.TabIndex = 2;
            this.LblNumeroEmpleadoTitulo.Text = "No. empleado";
            // 
            // LblNumeroEmpleado
            // 
            this.LblNumeroEmpleado.AutoEllipsis = true;
            this.LblNumeroEmpleado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblNumeroEmpleado.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.LblNumeroEmpleado.Location = new System.Drawing.Point(336, 0);
            this.LblNumeroEmpleado.Name = "LblNumeroEmpleado";
            this.LblNumeroEmpleado.Size = new System.Drawing.Size(97, 25);
            this.LblNumeroEmpleado.TabIndex = 3;
            this.LblNumeroEmpleado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LblRFCTrabajadorTitulo
            // 
            this.LblRFCTrabajadorTitulo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.LblRFCTrabajadorTitulo.AutoSize = true;
            this.LblRFCTrabajadorTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.LblRFCTrabajadorTitulo.Location = new System.Drawing.Point(439, 5);
            this.LblRFCTrabajadorTitulo.Name = "LblRFCTrabajadorTitulo";
            this.LblRFCTrabajadorTitulo.Size = new System.Drawing.Size(28, 15);
            this.LblRFCTrabajadorTitulo.TabIndex = 4;
            this.LblRFCTrabajadorTitulo.Text = "RFC";
            // 
            // LblRFCTrabajador
            // 
            this.LblRFCTrabajador.AutoEllipsis = true;
            this.LblRFCTrabajador.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblRFCTrabajador.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.LblRFCTrabajador.Location = new System.Drawing.Point(528, 0);
            this.LblRFCTrabajador.Name = "LblRFCTrabajador";
            this.LblRFCTrabajador.Size = new System.Drawing.Size(150, 25);
            this.LblRFCTrabajador.TabIndex = 5;
            this.LblRFCTrabajador.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LblCURPTitulo
            // 
            this.LblCURPTitulo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.LblCURPTitulo.AutoSize = true;
            this.LblCURPTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.LblCURPTitulo.Location = new System.Drawing.Point(3, 30);
            this.LblCURPTitulo.Name = "LblCURPTitulo";
            this.LblCURPTitulo.Size = new System.Drawing.Size(37, 15);
            this.LblCURPTitulo.TabIndex = 6;
            this.LblCURPTitulo.Text = "CURP";
            // 
            // LblCURP
            // 
            this.LblCURP.AutoEllipsis = true;
            this.LblCURP.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblCURP.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.LblCURP.Location = new System.Drawing.Point(76, 25);
            this.LblCURP.Name = "LblCURP";
            this.LblCURP.Size = new System.Drawing.Size(166, 25);
            this.LblCURP.TabIndex = 7;
            this.LblCURP.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LblNSSTitulo
            // 
            this.LblNSSTitulo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.LblNSSTitulo.AutoSize = true;
            this.LblNSSTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.LblNSSTitulo.Location = new System.Drawing.Point(248, 30);
            this.LblNSSTitulo.Name = "LblNSSTitulo";
            this.LblNSSTitulo.Size = new System.Drawing.Size(28, 15);
            this.LblNSSTitulo.TabIndex = 8;
            this.LblNSSTitulo.Text = "NSS";
            // 
            // LblNSS
            // 
            this.LblNSS.AutoEllipsis = true;
            this.LblNSS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblNSS.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.LblNSS.Location = new System.Drawing.Point(336, 25);
            this.LblNSS.Name = "LblNSS";
            this.LblNSS.Size = new System.Drawing.Size(97, 25);
            this.LblNSS.TabIndex = 9;
            this.LblNSS.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LblPuestoTitulo
            // 
            this.LblPuestoTitulo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.LblPuestoTitulo.AutoSize = true;
            this.LblPuestoTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.LblPuestoTitulo.Location = new System.Drawing.Point(439, 30);
            this.LblPuestoTitulo.Name = "LblPuestoTitulo";
            this.LblPuestoTitulo.Size = new System.Drawing.Size(83, 15);
            this.LblPuestoTitulo.TabIndex = 10;
            this.LblPuestoTitulo.Text = "Puesto/Depto.";
            // 
            // LblPuestoDepartamento
            // 
            this.LblPuestoDepartamento.AutoEllipsis = true;
            this.LblPuestoDepartamento.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblPuestoDepartamento.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.LblPuestoDepartamento.Location = new System.Drawing.Point(528, 25);
            this.LblPuestoDepartamento.Name = "LblPuestoDepartamento";
            this.LblPuestoDepartamento.Size = new System.Drawing.Size(150, 25);
            this.LblPuestoDepartamento.TabIndex = 11;
            this.LblPuestoDepartamento.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LblSalarioDiarioTitulo
            // 
            this.LblSalarioDiarioTitulo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.LblSalarioDiarioTitulo.AutoSize = true;
            this.LblSalarioDiarioTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.LblSalarioDiarioTitulo.Location = new System.Drawing.Point(3, 56);
            this.LblSalarioDiarioTitulo.Name = "LblSalarioDiarioTitulo";
            this.LblSalarioDiarioTitulo.Size = new System.Drawing.Size(67, 15);
            this.LblSalarioDiarioTitulo.TabIndex = 12;
            this.LblSalarioDiarioTitulo.Text = "Salario (SD)";
            // 
            // LblSalarioDiario
            // 
            this.LblSalarioDiario.AutoEllipsis = true;
            this.LblSalarioDiario.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblSalarioDiario.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.LblSalarioDiario.Location = new System.Drawing.Point(76, 50);
            this.LblSalarioDiario.Name = "LblSalarioDiario";
            this.LblSalarioDiario.Size = new System.Drawing.Size(166, 28);
            this.LblSalarioDiario.TabIndex = 13;
            this.LblSalarioDiario.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LblSBCTitulo
            // 
            this.LblSBCTitulo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.LblSBCTitulo.AutoSize = true;
            this.LblSBCTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.LblSBCTitulo.Location = new System.Drawing.Point(248, 56);
            this.LblSBCTitulo.Name = "LblSBCTitulo";
            this.LblSBCTitulo.Size = new System.Drawing.Size(28, 15);
            this.LblSBCTitulo.TabIndex = 14;
            this.LblSBCTitulo.Text = "SBC";
            // 
            // LblSBC
            // 
            this.LblSBC.AutoEllipsis = true;
            this.LblSBC.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblSBC.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.LblSBC.Location = new System.Drawing.Point(336, 50);
            this.LblSBC.Name = "LblSBC";
            this.LblSBC.Size = new System.Drawing.Size(97, 28);
            this.LblSBC.TabIndex = 15;
            this.LblSBC.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LblDiasPagadosTitulo
            // 
            this.LblDiasPagadosTitulo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.LblDiasPagadosTitulo.AutoSize = true;
            this.LblDiasPagadosTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.LblDiasPagadosTitulo.Location = new System.Drawing.Point(439, 56);
            this.LblDiasPagadosTitulo.Name = "LblDiasPagadosTitulo";
            this.LblDiasPagadosTitulo.Size = new System.Drawing.Size(77, 15);
            this.LblDiasPagadosTitulo.TabIndex = 16;
            this.LblDiasPagadosTitulo.Text = "Días pagados";
            // 
            // LblDiasPagados
            // 
            this.LblDiasPagados.AutoEllipsis = true;
            this.LblDiasPagados.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblDiasPagados.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.LblDiasPagados.Location = new System.Drawing.Point(528, 50);
            this.LblDiasPagados.Name = "LblDiasPagados";
            this.LblDiasPagados.Size = new System.Drawing.Size(150, 28);
            this.LblDiasPagados.TabIndex = 17;
            this.LblDiasPagados.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tlpCuerpo
            // 
            this.tlpCuerpo.ColumnCount = 2;
            this.tlpCuerpo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpCuerpo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpCuerpo.Controls.Add(this.GrpPercepciones, 0, 0);
            this.tlpCuerpo.Controls.Add(this.GrpDeducciones, 1, 0);
            this.tlpCuerpo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCuerpo.Location = new System.Drawing.Point(9, 115);
            this.tlpCuerpo.Name = "tlpCuerpo";
            this.tlpCuerpo.RowCount = 1;
            this.tlpCuerpo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCuerpo.Size = new System.Drawing.Size(693, 380);
            this.tlpCuerpo.TabIndex = 2;
            // 
            // GrpPercepciones
            // 
            this.GrpPercepciones.Controls.Add(this.DgvPercepciones);
            this.GrpPercepciones.Controls.Add(this.BtnAgregarPercepcion);
            this.GrpPercepciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.GrpPercepciones.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.GrpPercepciones.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.GrpPercepciones.Location = new System.Drawing.Point(3, 3);
            this.GrpPercepciones.Margin = new System.Windows.Forms.Padding(3, 3, 4, 3);
            this.GrpPercepciones.Name = "GrpPercepciones";
            this.GrpPercepciones.Padding = new System.Windows.Forms.Padding(4, 2, 4, 4);
            this.GrpPercepciones.Size = new System.Drawing.Size(339, 374);
            this.GrpPercepciones.TabIndex = 0;
            this.GrpPercepciones.TabStop = false;
            this.GrpPercepciones.Text = "PERCEPCIONES";
            // 
            // DgvPercepciones
            // 
            this.DgvPercepciones.AllowUserToAddRows = false;
            this.DgvPercepciones.AllowUserToDeleteRows = false;
            this.DgvPercepciones.AllowUserToResizeRows = false;
            this.DgvPercepciones.AutoGenerateColumns = false;
            this.DgvPercepciones.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DgvPercepciones.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.DgvPercepciones.BackgroundColor = System.Drawing.Color.White;
            this.DgvPercepciones.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.DgvPercepciones.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DgvPercepciones.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.DgvPercepciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DgvPercepciones.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPercClave, this.colPercConcepto, this.colPercCantidad, this.colPercGravado,
            this.colPercExento, this.colPercTotal, this.colPercAlcance});
            this.DgvPercepciones.ContextMenuStrip = this.CmsMenuRecibo;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DgvPercepciones.DefaultCellStyle = dataGridViewCellStyle10;
            this.DgvPercepciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DgvPercepciones.EnableHeadersVisualStyles = false;
            this.DgvPercepciones.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.DgvPercepciones.Location = new System.Drawing.Point(4, 50);
            this.DgvPercepciones.MultiSelect = false;
            this.DgvPercepciones.Name = "DgvPercepciones";
            this.DgvPercepciones.ReadOnly = true;
            this.DgvPercepciones.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            this.DgvPercepciones.RowHeadersVisible = false;
            this.DgvPercepciones.RowTemplate.Height = 24;
            this.DgvPercepciones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DgvPercepciones.Size = new System.Drawing.Size(331, 320);
            this.DgvPercepciones.TabIndex = 0;
            this.DgvPercepciones.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvRecibo_CellDoubleClick);
            this.DgvPercepciones.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.DgvRecibo_CellMouseDown);
            // 
            // CmsMenuRecibo
            // 
            this.CmsMenuRecibo.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuVerCalculo,
            this.mnuAgregarIncidencia,
            this.mnuEditarDiasSemana,
            this.mnuQuitarConcepto,
            this.mnuRestaurarBase});
            this.CmsMenuRecibo.Name = "cmsMenuRecibo";
            this.CmsMenuRecibo.Size = new System.Drawing.Size(348, 114);
            this.CmsMenuRecibo.Opening += new System.ComponentModel.CancelEventHandler(this.cmsMenuRecibo_Opening);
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
            // BtnAgregarPercepcion
            // 
            this.BtnAgregarPercepcion.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtnAgregarPercepcion.Location = new System.Drawing.Point(4, 18);
            this.BtnAgregarPercepcion.Name = "BtnAgregarPercepcion";
            this.BtnAgregarPercepcion.Size = new System.Drawing.Size(331, 32);
            this.BtnAgregarPercepcion.TabIndex = 0;
            this.BtnAgregarPercepcion.Text = "+ Agregar Percepción";
            this.BtnAgregarPercepcion.Click += new System.EventHandler(this.BtnAgregarPercepcion_Click);
            // 
            // GrpDeducciones
            // 
            this.GrpDeducciones.Controls.Add(this.DgvDeducciones);
            this.GrpDeducciones.Controls.Add(this.BtnAgregarDeduccion);
            this.GrpDeducciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.GrpDeducciones.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.GrpDeducciones.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.GrpDeducciones.Location = new System.Drawing.Point(350, 3);
            this.GrpDeducciones.Margin = new System.Windows.Forms.Padding(4, 3, 3, 3);
            this.GrpDeducciones.Name = "GrpDeducciones";
            this.GrpDeducciones.Padding = new System.Windows.Forms.Padding(4, 2, 4, 4);
            this.GrpDeducciones.Size = new System.Drawing.Size(340, 374);
            this.GrpDeducciones.TabIndex = 1;
            this.GrpDeducciones.TabStop = false;
            this.GrpDeducciones.Text = "DEDUCCIONES";
            // 
            // DgvDeducciones
            // 
            this.DgvDeducciones.AllowUserToAddRows = false;
            this.DgvDeducciones.AllowUserToDeleteRows = false;
            this.DgvDeducciones.AllowUserToResizeRows = false;
            this.DgvDeducciones.AutoGenerateColumns = false;
            this.DgvDeducciones.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DgvDeducciones.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.DgvDeducciones.BackgroundColor = System.Drawing.Color.White;
            this.DgvDeducciones.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.DgvDeducciones.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DgvDeducciones.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
            this.DgvDeducciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DgvDeducciones.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDedClave, this.colDedConcepto, this.colDedCantidad, this.colDedGravado,
            this.colDedExento, this.colDedTotal, this.colDedAlcance});
            this.DgvDeducciones.ContextMenuStrip = this.CmsMenuRecibo;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DgvDeducciones.DefaultCellStyle = dataGridViewCellStyle12;
            this.DgvDeducciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DgvDeducciones.EnableHeadersVisualStyles = false;
            this.DgvDeducciones.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.DgvDeducciones.Location = new System.Drawing.Point(4, 50);
            this.DgvDeducciones.MultiSelect = false;
            this.DgvDeducciones.Name = "DgvDeducciones";
            this.DgvDeducciones.ReadOnly = true;
            this.DgvDeducciones.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            this.DgvDeducciones.RowHeadersVisible = false;
            this.DgvDeducciones.RowTemplate.Height = 24;
            this.DgvDeducciones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DgvDeducciones.Size = new System.Drawing.Size(332, 320);
            this.DgvDeducciones.TabIndex = 0;
            this.DgvDeducciones.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvRecibo_CellDoubleClick);
            this.DgvDeducciones.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.DgvRecibo_CellMouseDown);
            // 
            // BtnAgregarDeduccion
            // 
            this.BtnAgregarDeduccion.Dock = System.Windows.Forms.DockStyle.Top;
            this.BtnAgregarDeduccion.Location = new System.Drawing.Point(4, 18);
            this.BtnAgregarDeduccion.Name = "BtnAgregarDeduccion";
            this.BtnAgregarDeduccion.Size = new System.Drawing.Size(332, 32);
            this.BtnAgregarDeduccion.TabIndex = 0;
            this.BtnAgregarDeduccion.Text = "+ Agregar Deducción";
            this.BtnAgregarDeduccion.Click += new System.EventHandler(this.BtnAgregarDeduccion_Click);
            // 
            // tlpPie
            // 
            this.tlpPie.ColumnCount = 2;
            this.tlpPie.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 56F));
            this.tlpPie.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 44F));
            this.tlpPie.Controls.Add(this.PnlNotas, 0, 0);
            this.tlpPie.Controls.Add(this.tlpTotales, 1, 0);
            this.tlpPie.Controls.Add(this.tlpAcciones, 0, 1);
            this.tlpPie.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPie.Location = new System.Drawing.Point(9, 501);
            this.tlpPie.Name = "tlpPie";
            this.tlpPie.RowCount = 2;
            this.tlpPie.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPie.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tlpPie.Size = new System.Drawing.Size(693, 200);
            this.tlpPie.TabIndex = 3;
            // 
            // PnlNotas
            // 
            this.PnlNotas.Controls.Add(this.TxtNotasRecibo);
            this.PnlNotas.Controls.Add(this.LblNotasRecibo);
            this.PnlNotas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PnlNotas.Location = new System.Drawing.Point(3, 3);
            this.PnlNotas.Name = "PnlNotas";
            this.PnlNotas.Size = new System.Drawing.Size(382, 146);
            this.PnlNotas.TabIndex = 0;
            // 
            // TxtNotasRecibo
            // 
            this.TxtNotasRecibo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TxtNotasRecibo.Location = new System.Drawing.Point(0, 34);
            this.TxtNotasRecibo.MaxLength = 500;
            this.TxtNotasRecibo.Multiline = true;
            this.TxtNotasRecibo.Name = "TxtNotasRecibo";
            this.TxtNotasRecibo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.TxtNotasRecibo.Size = new System.Drawing.Size(382, 112);
            this.TxtNotasRecibo.TabIndex = 1;
            this.TxtNotasRecibo.TextChanged += new System.EventHandler(this.TxtNotasRecibo_TextChanged);
            // 
            // LblNotasRecibo
            // 
            this.LblNotasRecibo.Dock = System.Windows.Forms.DockStyle.Top;
            this.LblNotasRecibo.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.LblNotasRecibo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.LblNotasRecibo.Location = new System.Drawing.Point(0, 0);
            this.LblNotasRecibo.Name = "LblNotasRecibo";
            this.LblNotasRecibo.Size = new System.Drawing.Size(382, 34);
            this.LblNotasRecibo.TabIndex = 0;
            this.LblNotasRecibo.Text = "Notas para el recibo (se imprimirá en el recibo únicamente si contiene texto)";
            this.LblNotasRecibo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tlpTotales
            // 
            this.tlpTotales.ColumnCount = 2;
            this.tlpTotales.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 52F));
            this.tlpTotales.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 48F));
            this.tlpTotales.Controls.Add(this.LblTotalPercepcionesTitulo, 0, 0);
            this.tlpTotales.Controls.Add(this.LblTotalPercepciones, 1, 0);
            this.tlpTotales.Controls.Add(this.LblTotalDeduccionesTitulo, 0, 1);
            this.tlpTotales.Controls.Add(this.LblTotalDeducciones, 1, 1);
            this.tlpTotales.Controls.Add(this.LblTotalPagarTitulo, 0, 2);
            this.tlpTotales.Controls.Add(this.LblTotalPagar, 1, 2);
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
            // LblTotalPercepcionesTitulo
            // 
            this.LblTotalPercepcionesTitulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblTotalPercepcionesTitulo.Location = new System.Drawing.Point(3, 0);
            this.LblTotalPercepcionesTitulo.Name = "LblTotalPercepcionesTitulo";
            this.LblTotalPercepcionesTitulo.Size = new System.Drawing.Size(149, 39);
            this.LblTotalPercepcionesTitulo.TabIndex = 0;
            this.LblTotalPercepcionesTitulo.Text = "Total Percepciones";
            this.LblTotalPercepcionesTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LblTotalPercepciones
            // 
            this.LblTotalPercepciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblTotalPercepciones.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.LblTotalPercepciones.Location = new System.Drawing.Point(158, 0);
            this.LblTotalPercepciones.Name = "LblTotalPercepciones";
            this.LblTotalPercepciones.Size = new System.Drawing.Size(138, 39);
            this.LblTotalPercepciones.TabIndex = 1;
            this.LblTotalPercepciones.Text = "$0.00";
            this.LblTotalPercepciones.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // LblTotalDeduccionesTitulo
            // 
            this.LblTotalDeduccionesTitulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblTotalDeduccionesTitulo.Location = new System.Drawing.Point(3, 39);
            this.LblTotalDeduccionesTitulo.Name = "LblTotalDeduccionesTitulo";
            this.LblTotalDeduccionesTitulo.Size = new System.Drawing.Size(149, 39);
            this.LblTotalDeduccionesTitulo.TabIndex = 2;
            this.LblTotalDeduccionesTitulo.Text = "Total Deducciones";
            this.LblTotalDeduccionesTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LblTotalDeducciones
            // 
            this.LblTotalDeducciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblTotalDeducciones.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.LblTotalDeducciones.Location = new System.Drawing.Point(158, 39);
            this.LblTotalDeducciones.Name = "LblTotalDeducciones";
            this.LblTotalDeducciones.Size = new System.Drawing.Size(138, 39);
            this.LblTotalDeducciones.TabIndex = 3;
            this.LblTotalDeducciones.Text = "$0.00";
            this.LblTotalDeducciones.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // LblTotalPagarTitulo
            // 
            this.LblTotalPagarTitulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblTotalPagarTitulo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.LblTotalPagarTitulo.Location = new System.Drawing.Point(3, 78);
            this.LblTotalPagarTitulo.Name = "LblTotalPagarTitulo";
            this.LblTotalPagarTitulo.Size = new System.Drawing.Size(149, 68);
            this.LblTotalPagarTitulo.TabIndex = 4;
            this.LblTotalPagarTitulo.Text = "Total a Pagar";
            this.LblTotalPagarTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LblTotalPagar
            // 
            this.LblTotalPagar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblTotalPagar.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.LblTotalPagar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.LblTotalPagar.Location = new System.Drawing.Point(158, 78);
            this.LblTotalPagar.Name = "LblTotalPagar";
            this.LblTotalPagar.Size = new System.Drawing.Size(138, 68);
            this.LblTotalPagar.TabIndex = 5;
            this.LblTotalPagar.Text = "$0.00";
            this.LblTotalPagar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tlpAcciones
            // 
            this.tlpAcciones.ColumnCount = 5;
            this.tlpPie.SetColumnSpan(this.tlpAcciones, 2);
            this.tlpAcciones.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 19F));
            this.tlpAcciones.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 21F));
            this.tlpAcciones.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16F));
            this.tlpAcciones.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18F));
            this.tlpAcciones.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 26F));
            this.tlpAcciones.Controls.Add(this.BtnRecalcularPeriodo, 0, 0);
            this.tlpAcciones.Controls.Add(this.BtnGuardarPreRecibos, 1, 0);
            this.tlpAcciones.Controls.Add(this.BtnVistaPrevia, 2, 0);
            this.tlpAcciones.Controls.Add(this.BtnImprimirTodos, 3, 0);
            this.tlpAcciones.Controls.Add(this.BtnCerrarNomina, 4, 0);
            this.tlpAcciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpAcciones.Location = new System.Drawing.Point(3, 155);
            this.tlpAcciones.Name = "tlpAcciones";
            this.tlpAcciones.RowCount = 1;
            this.tlpAcciones.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpAcciones.Size = new System.Drawing.Size(687, 42);
            this.tlpAcciones.TabIndex = 2;
            // 
            // BtnRecalcularPeriodo
            // 
            this.BtnRecalcularPeriodo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.BtnRecalcularPeriodo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnRecalcularPeriodo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BtnRecalcularPeriodo.FlatAppearance.BorderSize = 0;
            this.BtnRecalcularPeriodo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnRecalcularPeriodo.ForeColor = System.Drawing.Color.White;
            this.BtnRecalcularPeriodo.Location = new System.Drawing.Point(3, 3);
            this.BtnRecalcularPeriodo.Name = "BtnRecalcularPeriodo";
            this.BtnRecalcularPeriodo.Size = new System.Drawing.Size(124, 36);
            this.BtnRecalcularPeriodo.TabIndex = 0;
            this.BtnRecalcularPeriodo.Text = "Recalcular Periodo";
            this.BtnRecalcularPeriodo.UseVisualStyleBackColor = false;
            this.BtnRecalcularPeriodo.Click += new System.EventHandler(this.BtnRecalcularPeriodo_Click);
            // 
            // BtnGuardarPreRecibos
            // 
            this.BtnGuardarPreRecibos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.BtnGuardarPreRecibos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnGuardarPreRecibos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BtnGuardarPreRecibos.FlatAppearance.BorderSize = 0;
            this.BtnGuardarPreRecibos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnGuardarPreRecibos.ForeColor = System.Drawing.Color.White;
            this.BtnGuardarPreRecibos.Location = new System.Drawing.Point(133, 3);
            this.BtnGuardarPreRecibos.Name = "BtnGuardarPreRecibos";
            this.BtnGuardarPreRecibos.Size = new System.Drawing.Size(138, 36);
            this.BtnGuardarPreRecibos.TabIndex = 1;
            this.BtnGuardarPreRecibos.Text = "Guardar Pre-recibos";
            this.BtnGuardarPreRecibos.UseVisualStyleBackColor = false;
            this.BtnGuardarPreRecibos.Click += new System.EventHandler(this.BtnGuardarPreRecibos_Click);
            // 
            // BtnVistaPrevia
            // 
            this.BtnVistaPrevia.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.BtnVistaPrevia.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnVistaPrevia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BtnVistaPrevia.FlatAppearance.BorderSize = 0;
            this.BtnVistaPrevia.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnVistaPrevia.ForeColor = System.Drawing.Color.White;
            this.BtnVistaPrevia.Location = new System.Drawing.Point(277, 3);
            this.BtnVistaPrevia.Name = "BtnVistaPrevia";
            this.BtnVistaPrevia.Size = new System.Drawing.Size(103, 36);
            this.BtnVistaPrevia.TabIndex = 2;
            this.BtnVistaPrevia.Text = "Vista Previa";
            this.BtnVistaPrevia.UseVisualStyleBackColor = false;
            this.BtnVistaPrevia.Click += new System.EventHandler(this.BtnVistaPrevia_Click);
            // 
            // BtnImprimirTodos
            // 
            this.BtnImprimirTodos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(118)))), ((int)(((byte)(110)))));
            this.BtnImprimirTodos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnImprimirTodos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BtnImprimirTodos.FlatAppearance.BorderSize = 0;
            this.BtnImprimirTodos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnImprimirTodos.ForeColor = System.Drawing.Color.White;
            this.BtnImprimirTodos.Location = new System.Drawing.Point(386, 3);
            this.BtnImprimirTodos.Name = "BtnImprimirTodos";
            this.BtnImprimirTodos.Size = new System.Drawing.Size(117, 36);
            this.BtnImprimirTodos.TabIndex = 3;
            this.BtnImprimirTodos.Text = "Imprimir Todos";
            this.BtnImprimirTodos.UseVisualStyleBackColor = false;
            this.BtnImprimirTodos.Click += new System.EventHandler(this.BtnImprimirTodos_Click);
            // 
            // BtnCerrarNomina
            // 
            this.BtnCerrarNomina.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.BtnCerrarNomina.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnCerrarNomina.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BtnCerrarNomina.FlatAppearance.BorderSize = 0;
            this.BtnCerrarNomina.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnCerrarNomina.ForeColor = System.Drawing.Color.White;
            this.BtnCerrarNomina.Location = new System.Drawing.Point(509, 3);
            this.BtnCerrarNomina.Name = "BtnCerrarNomina";
            this.BtnCerrarNomina.Size = new System.Drawing.Size(175, 36);
            this.BtnCerrarNomina.TabIndex = 4;
            this.BtnCerrarNomina.Text = "Cerrar nómina";
            this.BtnCerrarNomina.UseVisualStyleBackColor = false;
            this.BtnCerrarNomina.Click += new System.EventHandler(this.BtnCerrarNomina_Click);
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
            // PrintDocRecibo
            // 
            this.PrintDocRecibo.DocumentName = "Pre-recibo de nómina";
            this.PrintDocRecibo.BeginPrint += new System.Drawing.Printing.PrintEventHandler(this.PrintDocRecibo_BeginPrint);
            this.PrintDocRecibo.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.PrintDocRecibo_PrintPage);
            // 
            // PpdRecibo
            // 
            this.PpdRecibo.AutoScrollMargin = new System.Drawing.Size(0, 0);
            this.PpdRecibo.AutoScrollMinSize = new System.Drawing.Size(0, 0);
            this.PpdRecibo.ClientSize = new System.Drawing.Size(900, 700);
            this.PpdRecibo.Document = this.PrintDocRecibo;
            this.PpdRecibo.Enabled = true;
            this.PpdRecibo.Icon = ((System.Drawing.Icon)(resources.GetObject("PpdRecibo.Icon")));
            this.PpdRecibo.Name = "ppdRecibo";
            this.PpdRecibo.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.PpdRecibo.Text = "Vista previa del recibo de nómina";
            this.PpdRecibo.Visible = false;
            // 
            // FrmProcNomina
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1366, 768);
            this.Controls.Add(this.splitPrincipal);
            this.Controls.Add(this.PnlEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmProcNomina";
            this.Text = "Proceso de nómina";
            this.Load += new System.EventHandler(this.FrmProcNomina_Load);
            this.PnlEncabezado.ResumeLayout(false);
            this.PnlEncabezado.PerformLayout();
            this.splitPrincipal.Panel1.ResumeLayout(false);
            this.splitPrincipal.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitPrincipal)).EndInit();
            this.splitPrincipal.ResumeLayout(false);
            this.splitIzquierdo.Panel1.ResumeLayout(false);
            this.splitIzquierdo.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitIzquierdo)).EndInit();
            this.splitIzquierdo.ResumeLayout(false);
            this.tlpParteA.ResumeLayout(false);
            this.tlpIzquierdaA.ResumeLayout(false);
            this.GrpEmpresa.ResumeLayout(false);
            this.tlpEmpresa.ResumeLayout(false);
            this.tlpEmpresa.PerformLayout();
            this.GrpPeriodoCalculo.ResumeLayout(false);
            this.tlpPeriodoCalculo.ResumeLayout(false);
            this.tlpPeriodoCalculo.PerformLayout();
            this.GrpPeriodosFiscal.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DgvPeriodosFiscal)).EndInit();
            this.GrpTrabajadores.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DgvEmpleadosPeriodo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BsEmpleadosPeriodo)).EndInit();
            this.tlpRecibo.ResumeLayout(false);
            this.GrpTrabajador.ResumeLayout(false);
            this.tlpTrabajador.ResumeLayout(false);
            this.tlpTrabajador.PerformLayout();
            this.tlpCuerpo.ResumeLayout(false);
            this.GrpPercepciones.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DgvPercepciones)).EndInit();
            this.CmsMenuRecibo.ResumeLayout(false);
            this.GrpDeducciones.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DgvDeducciones)).EndInit();
            this.tlpPie.ResumeLayout(false);
            this.PnlNotas.ResumeLayout(false);
            this.PnlNotas.PerformLayout();
            this.tlpTotales.ResumeLayout(false);
            this.tlpAcciones.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel PnlEncabezado;
        private System.Windows.Forms.CheckBox ChkVerImpuestos;
        private System.Windows.Forms.Label LblSubtitulo;
        private System.Windows.Forms.Label LblTitulo;
        private System.Windows.Forms.SplitContainer splitPrincipal;
        private System.Windows.Forms.SplitContainer splitIzquierdo;
        private System.Windows.Forms.TableLayoutPanel tlpParteA;
        private System.Windows.Forms.TableLayoutPanel tlpIzquierdaA;
        private System.Windows.Forms.GroupBox GrpEmpresa;
        private System.Windows.Forms.TableLayoutPanel tlpEmpresa;
        private System.Windows.Forms.Label LblEmpresa;
        private System.Windows.Forms.Label LblEmpresaActual;
        private System.Windows.Forms.Label LblRFCTitulo;
        private System.Windows.Forms.Label LblRFC;
        private System.Windows.Forms.Label LblRegistroPatronalTitulo;
        private System.Windows.Forms.Label LblRegistroPatronal;
        private System.Windows.Forms.Label LblPeriodicidad;
        private System.Windows.Forms.ComboBox CmbPeriodicidad;
        private System.Windows.Forms.GroupBox GrpPeriodoCalculo;
        private System.Windows.Forms.TableLayoutPanel tlpPeriodoCalculo;
        private System.Windows.Forms.Label LblNumeroPeriodo;
        private System.Windows.Forms.TextBox TxtNumeroPeriodo;
        private System.Windows.Forms.Label LblEjercicio;
        private System.Windows.Forms.TextBox TxtEjercicio;
        private System.Windows.Forms.Label LblFechaInicio;
        private System.Windows.Forms.TextBox TxtFechaInicio;
        private System.Windows.Forms.Label LblFechaFin;
        private System.Windows.Forms.TextBox TxtFechaFin;
        private System.Windows.Forms.Label LblFechaPago;
        private System.Windows.Forms.TextBox TxtFechaPago;
        private System.Windows.Forms.Label LblEstatusPeriodo;
        private System.Windows.Forms.TextBox TxtEstatusPeriodo;
        private System.Windows.Forms.Label LblDiaDescanso;
        private System.Windows.Forms.TextBox TxtDiaDescanso;
        private System.Windows.Forms.CheckBox ChkCalculaSeptimo;
        private System.Windows.Forms.Label LblFestivos;
        private System.Windows.Forms.TextBox TxtFestivos;
        private System.Windows.Forms.GroupBox GrpPeriodosFiscal;
        private System.Windows.Forms.DataGridView DgvPeriodosFiscal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPeriodoNumero;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPeriodoInicio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPeriodoFin;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPeriodoEstatus;
        private System.Windows.Forms.Label LblAvisoPeriodo;
        private System.Windows.Forms.GroupBox GrpTrabajadores;
        private System.Windows.Forms.DataGridView DgvEmpleadosPeriodo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmpAlerta;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmpNumero;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmpNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmpPuesto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmpSalarioDiario;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmpPercepciones;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmpDeducciones;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmpNeto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmpEstatus;
        private System.Windows.Forms.BindingSource BsEmpleadosPeriodo;
        private System.Windows.Forms.TableLayoutPanel tlpRecibo;
        private System.Windows.Forms.GroupBox GrpTrabajador;
        private System.Windows.Forms.TableLayoutPanel tlpTrabajador;
        private System.Windows.Forms.Label LblNombreTitulo;
        private System.Windows.Forms.Label LblNombreTrabajador;
        private System.Windows.Forms.Label LblNumeroEmpleadoTitulo;
        private System.Windows.Forms.Label LblNumeroEmpleado;
        private System.Windows.Forms.Label LblRFCTrabajadorTitulo;
        private System.Windows.Forms.Label LblRFCTrabajador;
        private System.Windows.Forms.Label LblCURPTitulo;
        private System.Windows.Forms.Label LblCURP;
        private System.Windows.Forms.Label LblNSSTitulo;
        private System.Windows.Forms.Label LblNSS;
        private System.Windows.Forms.Label LblPuestoTitulo;
        private System.Windows.Forms.Label LblPuestoDepartamento;
        private System.Windows.Forms.Label LblSalarioDiarioTitulo;
        private System.Windows.Forms.Label LblSalarioDiario;
        private System.Windows.Forms.Label LblSBCTitulo;
        private System.Windows.Forms.Label LblSBC;
        private System.Windows.Forms.Label LblDiasPagadosTitulo;
        private System.Windows.Forms.Label LblDiasPagados;
        private System.Windows.Forms.Button BtnAgregarPercepcion;
        private System.Windows.Forms.Button BtnAgregarDeduccion;
        private System.Windows.Forms.ContextMenuStrip CmsMenuRecibo;
        private System.Windows.Forms.ToolStripMenuItem mnuAgregarIncidencia;
        private System.Windows.Forms.ToolStripMenuItem mnuQuitarConcepto;
        private System.Windows.Forms.ToolStripMenuItem mnuRestaurarBase;
        private System.Windows.Forms.ToolStripMenuItem mnuVerCalculo;
        private System.Windows.Forms.ToolStripMenuItem mnuEditarDiasSemana;
        private System.Windows.Forms.TableLayoutPanel tlpCuerpo;
        private System.Windows.Forms.GroupBox GrpPercepciones;
        private System.Windows.Forms.DataGridView DgvPercepciones;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPercClave;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPercConcepto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPercCantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPercGravado;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPercExento;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPercTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPercAlcance;
        private System.Windows.Forms.GroupBox GrpDeducciones;
        private System.Windows.Forms.DataGridView DgvDeducciones;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDedClave;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDedConcepto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDedCantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDedGravado;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDedExento;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDedTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDedAlcance;
        private System.Windows.Forms.TableLayoutPanel tlpPie;
        private System.Windows.Forms.Panel PnlNotas;
        private System.Windows.Forms.TextBox TxtNotasRecibo;
        private System.Windows.Forms.Label LblNotasRecibo;
        private System.Windows.Forms.TableLayoutPanel tlpTotales;
        private System.Windows.Forms.Label LblTotalPercepcionesTitulo;
        private System.Windows.Forms.Label LblTotalPercepciones;
        private System.Windows.Forms.Label LblTotalDeduccionesTitulo;
        private System.Windows.Forms.Label LblTotalDeducciones;
        private System.Windows.Forms.Label LblTotalPagarTitulo;
        private System.Windows.Forms.Label LblTotalPagar;
        private System.Windows.Forms.TableLayoutPanel tlpAcciones;
        private System.Windows.Forms.Button BtnRecalcularPeriodo;
        private System.Windows.Forms.Button BtnGuardarPreRecibos;
        private System.Windows.Forms.Button BtnVistaPrevia;
        private System.Windows.Forms.Button BtnImprimirTodos;
        private System.Windows.Forms.Button BtnCerrarNomina;
        private System.Drawing.Printing.PrintDocument PrintDocRecibo;
        private System.Windows.Forms.PrintPreviewDialog PpdRecibo;
        private System.Windows.Forms.Button BtnAgregarPeriodo;
        private System.Windows.Forms.Button BtnAgregarEmpleadoPeriodo;
        private System.Windows.Forms.Button BtnCargaIncidencias;

    }
}

