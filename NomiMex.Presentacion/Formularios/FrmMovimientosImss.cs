using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Vistas;
using NomiMex.Negocio;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace NomiMex.Presentacion.Formularios
{
    public partial class FrmMovimientosImss : Form
    {
        private const string Titulo = "Movimientos IMSS";
        private readonly MovimientoImssBLL _bll = new MovimientoImssBLL();
        private int _empresaId;
        private readonly DateTime? _desdeInicial;
        private readonly int? _empleadoEnfocado;

        public FrmMovimientosImss()
        {
            InitializeComponent();
            Icon = Marca.Icono;
        }

        /// <summary>
        /// Abre la bandeja desde el asistente de baja: detecta los movimientos a partir de <paramref name="desde"/> y deja
        /// seleccionados los del empleado indicado, listos para el lote IDSE.
        /// </summary>
        public FrmMovimientosImss(DateTime desde, int empleadoId) : this()
        {
            _desdeInicial = desde.Date;
            _empleadoEnfocado = empleadoId;
        }

        private void FrmMovimientosImss_Load(object sender, EventArgs e)
        {
            try
            {
                _empresaId = SesionActual.ExigirEmpresaSeleccionada();
                dtpDesde.Value = _desdeInicial ?? new DateTime(DateTime.Today.Year, 1, 1);
                dtpHasta.Value = DateTime.Today > dtpDesde.Value ? DateTime.Today : dtpDesde.Value;
                cmbEstatus.SelectedIndex = 1;
                if (_empleadoEnfocado.HasValue && ControlAcceso.Puede(ModuloSistema.Empleados, AccionSistema.Escribir))
                    _bll.Detectar(_empresaId, dtpDesde.Value.Date);
                Consultar();
                if (_empleadoEnfocado.HasValue) EnfocarEmpleado(_empleadoEnfocado.Value);
            }
            catch (Exception ex) { Enabled = false; Mensajes.Mostrar(ex, Titulo); }
        }

        private void EnfocarEmpleado(int empleadoId)
        {
            dgvMovimientos.ClearSelection();
            DataGridViewRow primera = null;
            foreach (DataGridViewRow fila in dgvMovimientos.Rows)
            {
                if (!(fila.DataBoundItem is MovimientoImss m) || m.EmpleadoId != empleadoId) continue;
                fila.Selected = true;
                if (primera == null) primera = fila;
            }
            if (primera == null)
            {
                lblResumen.Text += "   ·   El empleado no tiene movimientos pendientes en el rango (revise SBC o estatus).";
                return;
            }
            dgvMovimientos.FirstDisplayedScrollingRowIndex = primera.Index;
            ActualizarBotones();
        }

        private List<MovimientoImss> Seleccionados()
        {
            return dgvMovimientos.SelectedRows.Cast<DataGridViewRow>()
                .Select(f => f.DataBoundItem as MovimientoImss).Where(m => m != null)
                .OrderBy(m => m.FechaMovimiento).ThenBy(m => m.NumeroEmpleado).ToList();
        }

        private void Consultar()
        {
            string estatus = cmbEstatus.SelectedIndex > 0 ? cmbEstatus.SelectedItem.ToString() : null;
            List<MovimientoImss> lista = _bll.Listar(_empresaId, dtpDesde.Value.Date, dtpHasta.Value.Date, estatus);
            dgvMovimientos.DataSource = lista;
            lblResumen.Text = string.Format("Movimientos: {0}   ·   Pendientes: {1}   ·   Rechazados: {2}",
                lista.Count, lista.Count(m => m.EstatusEnvio == "PENDIENTE"), lista.Count(m => m.EstatusEnvio == "RECHAZADO"));
            ActualizarBotones();
        }

        private void ActualizarBotones()
        {
            var sel = Seleccionados();
            bool todos(string estatus) => sel.Count > 0 && sel.All(m => m.EstatusEnvio == estatus);
            btnLoteIdse.Enabled = todos("PENDIENTE");
            btnEnviado.Enabled = todos("PENDIENTE");
            btnAceptado.Enabled = todos("ENVIADO");
            btnRechazado.Enabled = todos("ENVIADO");
            btnPendiente.Enabled = todos("RECHAZADO");
        }

        private void dgvMovimientos_SelectionChanged(object sender, EventArgs e) { ActualizarBotones(); }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            try { Consultar(); }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void btnDetectar_Click(object sender, EventArgs e)
        {
            try
            {
                int[] r = _bll.Detectar(_empresaId, dtpDesde.Value.Date);
                Consultar();
                string mensaje = string.Format("Movimientos nuevos registrados: {0}.", r[0]);
                if (r.Length > 1 && r[1] > 0)
                    mensaje += string.Format("\n{0} movimiento(s) se omitieron por no tener SBC; capture el salario del trabajador.", r[1]);
                Mensajes.Informacion(mensaje, Titulo);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void btnLoteIdse_Click(object sender, EventArgs e)
        {
            try
            {
                string contenido = _bll.GenerarLoteIdse(Seleccionados(), txtGuia.Text.Trim());
                using (var dialogo = new SaveFileDialog
                {
                    Filter = "Archivo IDSE (*.txt)|*.txt",
                    FileName = "IDSE_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".txt",
                    OverwritePrompt = true
                })
                {
                    if (dialogo.ShowDialog(this) != DialogResult.OK) return;
                    File.WriteAllText(dialogo.FileName, contenido, Encoding.ASCII);
                }
                Mensajes.Informacion("Archivo generado. Al enviarlo a IDSE, capture el folio del lote y márquelo como enviado.", Titulo);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void btnEnviado_Click(object sender, EventArgs e) { Cambiar("ENVIADO"); }

        private void btnAceptado_Click(object sender, EventArgs e) { Cambiar("ACEPTADO"); }

        private void btnRechazado_Click(object sender, EventArgs e) { Cambiar("RECHAZADO"); }

        private void btnPendiente_Click(object sender, EventArgs e) { Cambiar("PENDIENTE"); }

        private void Cambiar(string estatus)
        {
            try
            {
                var sel = Seleccionados();
                if (!Mensajes.Confirmar(string.Format("¿Marcar {0} movimiento(s) como {1}?", sel.Count, estatus), Titulo)) return;
                string folio = string.IsNullOrWhiteSpace(txtFolio.Text) ? null : txtFolio.Text.Trim();
                string obs = string.IsNullOrWhiteSpace(txtObservaciones.Text) ? null : txtObservaciones.Text.Trim();
                _bll.CambiarEstatus(_empresaId, sel, estatus, folio, obs);
                txtObservaciones.Clear();
                Consultar();
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }
    }
}
