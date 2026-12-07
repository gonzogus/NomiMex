using NomiMex.Entidades.Vistas;
using NomiMex.Negocio;
using NomiMex.Entidades.Constantes;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace NomiMex.Presentacion.Formularios
{
    public partial class FrmCargaIncidencias : Form
    {
        private const string Titulo = "Carga masiva de incidencias";
        private readonly CargaIncidenciasBLL _bll = new CargaIncidenciasBLL();
        private readonly PeriodoResumen _periodo;
        private List<RenglonCargaIncidencia> _renglones = new List<RenglonCargaIncidencia>();

        /// <summary>Indica si se aplicó al menos un renglón (el periodo debe recalcularse en pantalla).</summary>
        public bool HuboCambios { get; private set; }

        public FrmCargaIncidencias(PeriodoResumen periodo)
        {
            InitializeComponent();
            Icon = Marca.Icono;
            _periodo = periodo;
        }

        private void FrmCargaIncidencias_Load(object sender, EventArgs e)
        {
            try
            {
                if (_periodo == null) throw new ExcepcionNegocio("Seleccione un periodo abierto.");
                lblPeriodo.Text = string.Format("Periodo #{0} ({1:dd/MM/yyyy} al {2:dd/MM/yyyy})", _periodo.NumeroPeriodo, _periodo.FechaInicio, _periodo.FechaFin);
                lstClaves.DataSource = _bll.ListarClavesDisponibles();
                ActualizarResumen();
            }
            catch (Exception ex) { Enabled = false; Mensajes.Mostrar(ex, Titulo); }
        }

        private void btnPlantilla_Click(object sender, EventArgs e)
        {
            try
            {
                using (var dialogo = new SaveFileDialog { Filter = "Libro de Excel (*.xlsx)|*.xlsx|Archivo CSV (*.csv)|*.csv", FileName = "Plantilla_incidencias", OverwritePrompt = true })
                {
                    if (dialogo.ShowDialog(this) != DialogResult.OK) return;
                    CargaIncidenciasBLL.GuardarPlantilla(dialogo.FileName, _periodo);
                }
                Mensajes.Informacion("Plantilla guardada. Ábrala en Excel, capture un renglón por incidencia y guárdela.", Titulo);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void btnAbrir_Click(object sender, EventArgs e)
        {
            try
            {
                using (var dialogo = new OpenFileDialog { Filter = "Incidencias (*.csv;*.xlsx;*.xls)|*.csv;*.xlsx;*.xls" })
                {
                    if (dialogo.ShowDialog(this) != DialogResult.OK) return;
                    Cursor = Cursors.WaitCursor;
                    _renglones = CargaIncidenciasBLL.LeerArchivo(dialogo.FileName);
                    lblArchivo.Text = Path.GetFileName(dialogo.FileName);
                    _bll.Previsualizar(_periodo.PeriodoId, _renglones);
                    Mostrar();
                }
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
            finally { Cursor = Cursors.Default; }
        }

        private void btnValidar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_renglones.Count == 0) return;
                Cursor = Cursors.WaitCursor;
                _bll.Previsualizar(_periodo.PeriodoId, _renglones);
                Mostrar();
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
            finally { Cursor = Cursors.Default; }
        }

        private void btnAplicar_Click(object sender, EventArgs e)
        {

            if (!Permisos.Verificar(ModuloSistema.Nomina, AccionSistema.Escribir, Titulo)) return;
            try
            {
                int listos = _renglones.Count(r => r.Estado == CargaIncidenciasBLL.Listo);
                if (listos == 0) { Mensajes.Advertencia("No hay renglones listos para aplicar.", Titulo); return; }
                int errores = _renglones.Count(r => r.Estado == CargaIncidenciasBLL.Error);
                if (!Mensajes.Confirmar("Se registrarán " + listos + " incidencia(s)" +
                        (errores > 0 ? "; los " + errores + " renglón(es) con error se omitirán" : string.Empty) + ". ¿Continuar?", Titulo)) return;
                Cursor = Cursors.WaitCursor;
                _bll.Aplicar(_periodo.PeriodoId, _renglones);
                HuboCambios = _renglones.Any(r => r.Estado == CargaIncidenciasBLL.Aplicado);
                Mostrar();
                Mensajes.Informacion(lblResumen.Text, Titulo);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
            finally { Cursor = Cursors.Default; }
        }

        private void Mostrar()
        {
            dgvRenglones.DataSource = null;
            dgvRenglones.DataSource = _renglones;
            ActualizarResumen();
        }

        private void ActualizarResumen()
        {
            int listos = _renglones.Count(r => r.Estado == CargaIncidenciasBLL.Listo);
            int errores = _renglones.Count(r => r.Estado == CargaIncidenciasBLL.Error);
            int aplicados = _renglones.Count(r => r.Estado == CargaIncidenciasBLL.Aplicado);
            lblResumen.Text = _renglones.Count == 0
                ? "Descargue la plantilla, captúrela en Excel y ábrala aquí. Tipo: I = incidencia (requiere fecha), P = percepción, D = deducción."
                : string.Format("Renglones: {0}   ·   Listos: {1}   ·   Con error: {2}   ·   Aplicados: {3}", _renglones.Count, listos, errores, aplicados);
            btnValidar.Enabled = _renglones.Count > 0;
            btnAplicar.Enabled = listos > 0;
            btnAplicar.BackColor = btnAplicar.Enabled ? Color.FromArgb(0, 135, 90) : Color.FromArgb(148, 163, 184);
        }

        private void dgvRenglones_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var r = dgvRenglones.Rows[e.RowIndex].DataBoundItem as RenglonCargaIncidencia;
            if (r == null) return;
            if (r.Estado == CargaIncidenciasBLL.Error) e.CellStyle.BackColor = Color.FromArgb(254, 226, 226);
            else if (r.Estado == CargaIncidenciasBLL.Aplicado) e.CellStyle.BackColor = Color.FromArgb(220, 252, 231);
        }
    }
}
