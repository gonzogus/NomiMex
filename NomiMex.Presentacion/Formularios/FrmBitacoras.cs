using NomiMex.Entidades.Bitacoras;
using NomiMex.Entidades.Constantes;
using NomiMex.Negocio;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace NomiMex.Presentacion.Formularios
{
    /// <summary>Consulta, exportación y depuración de las bitácoras LogSistema (auditoría/errores) y LogAuth (accesos).</summary>
    public partial class FrmBitacoras : Form
    {
        private const string Titulo = "Bitácoras";
        private const string TodosModulos = "(todos)";
        private static readonly Color FondoError = Color.FromArgb(254, 226, 226);
        private static readonly Color FondoAdvertencia = Color.FromArgb(254, 243, 199);
        private static readonly Color FondoSeguridad = Color.FromArgb(237, 233, 254);

        private readonly BitacoraBLL _bll = new BitacoraBLL();
        private List<LogSistema> _sistema = new List<LogSistema>();
        private List<LogAuthEvento> _accesos = new List<LogAuthEvento>();
        private bool _accesosCargados;

        public FrmBitacoras()
        {
            InitializeComponent();
            Icon = Marca.Icono;
        }

        /// <summary>Abre la consulta proponiendo los días de retención configurados.</summary>
        public FrmBitacoras(int diasRetencion) : this()
        {
            nudRetencion.Value = Math.Max(nudRetencion.Minimum, Math.Min(nudRetencion.Maximum, diasRetencion));
        }

        private void FrmBitacoras_Load(object sender, EventArgs e)
        {
            try
            {
                dtpSisDesde.Value = DateTime.Today.AddDays(-7);
                dtpSisHasta.Value = DateTime.Today;
                dtpAccDesde.Value = DateTime.Today.AddDays(-7);
                dtpAccHasta.Value = DateTime.Today;
                cmbNivel.SelectedIndex = 0;
                btnDepurar.Enabled = ControlAcceso.Puede(ModuloSistema.Configuracion, AccionSistema.Escribir);
                nudRetencion.Enabled = btnDepurar.Enabled;

                cmbModulo.Items.Add(TodosModulos);
                foreach (string modulo in _bll.ListarModulos()) cmbModulo.Items.Add(modulo);
                cmbModulo.SelectedIndex = 0;

                ConsultarSistema();
            }
            catch (Exception ex) { Enabled = false; Mensajes.Mostrar(ex, Titulo); }
        }

        private void ConsultarSistema()
        {
            string nivel = cmbNivel.SelectedIndex > 0 ? cmbNivel.SelectedItem.ToString() : null;
            string modulo = cmbModulo.SelectedIndex > 0 ? cmbModulo.SelectedItem.ToString() : null;
            _sistema = _bll.ConsultarSistema(dtpSisDesde.Value.Date, dtpSisHasta.Value.Date, nivel, modulo);
            dgvSistema.DataSource = _sistema;
            MostrarDetalleSistema();
            ActualizarResumen();
        }

        private void ConsultarAccesos()
        {
            _accesos = _bll.ConsultarAccesos(dtpAccDesde.Value.Date, dtpAccHasta.Value.Date, chkSoloFallidos.Checked, txtUsuario.Text);
            dgvAccesos.DataSource = _accesos;
            _accesosCargados = true;
            ActualizarResumen();
        }

        private void ActualizarResumen()
        {
            if (tabBitacoras.SelectedTab == tabAccesos)
            {
                lblResumen.Text = string.Format("Eventos de acceso: {0}   ·   Exitosos: {1}   ·   Fallidos: {2}   ·   Bloqueos: {3}{4}",
                    _accesos.Count, _accesos.Count(a => a.Exitoso), _accesos.Count(a => !a.Exitoso),
                    _accesos.Count(a => a.Evento == "CUENTA_BLOQUEADA" || a.Evento == "LOGIN_BLOQUEADO"),
                    _accesos.Count >= BitacoraBLL.MaximoAccesos ? "   ·   (se muestran los más recientes; acote el rango)" : string.Empty);
                return;
            }

            lblResumen.Text = string.Format("Eventos: {0}   ·   Errores: {1}   ·   Advertencias: {2}   ·   Seguridad: {3}",
                _sistema.Count, _sistema.Count(l => l.Nivel == NivelLog.Error), _sistema.Count(l => l.Nivel == NivelLog.Advertencia),
                _sistema.Count(l => l.Nivel == NivelLog.Seguridad));
        }

        private void MostrarDetalleSistema()
        {
            LogSistema log = dgvSistema.CurrentRow == null ? null : dgvSistema.CurrentRow.DataBoundItem as LogSistema;
            if (log == null)
            {
                txtDetalleSistema.Clear();
                return;
            }

            txtDetalleSistema.Text = string.Format("[{0:dd/MM/yyyy HH:mm:ss}] {1} · {2} · {3}{4}{4}{5}{4}{4}{6}",
                log.FechaHora, log.Nivel, log.Modulo, log.NombreUsuario ?? "(sin usuario)", Environment.NewLine,
                log.Mensaje, string.IsNullOrWhiteSpace(log.DetalleTecnico) ? "(sin detalle técnico)" : log.DetalleTecnico);
        }

        private void btnConsultarSistema_Click(object sender, EventArgs e)
        {
            try { ConsultarSistema(); }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void btnConsultarAccesos_Click(object sender, EventArgs e)
        {
            try { ConsultarAccesos(); }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void txtUsuario_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            btnConsultarAccesos_Click(sender, e);
        }

        private void tabBitacoras_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (tabBitacoras.SelectedTab == tabAccesos && !_accesosCargados) ConsultarAccesos();
                else ActualizarResumen();
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void dgvSistema_SelectionChanged(object sender, EventArgs e)
        {
            MostrarDetalleSistema();
        }

        private void dgvSistema_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            LogSistema log = e.RowIndex < 0 ? null : dgvSistema.Rows[e.RowIndex].DataBoundItem as LogSistema;
            if (log == null) return;
            if (log.Nivel == NivelLog.Error) e.CellStyle.BackColor = FondoError;
            else if (log.Nivel == NivelLog.Advertencia) e.CellStyle.BackColor = FondoAdvertencia;
            else if (log.Nivel == NivelLog.Seguridad) e.CellStyle.BackColor = FondoSeguridad;
        }

        private void dgvAccesos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            LogAuthEvento evento = e.RowIndex < 0 ? null : dgvAccesos.Rows[e.RowIndex].DataBoundItem as LogAuthEvento;
            if (evento == null || evento.Exitoso) return;
            e.CellStyle.BackColor = evento.Evento == "CUENTA_BLOQUEADA" || evento.Evento == "LOGIN_BLOQUEADO" ? FondoError : FondoAdvertencia;
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            try
            {
                bool accesos = tabBitacoras.SelectedTab == tabAccesos;
                ExportadorTabla.Exportar(this, accesos ? dgvAccesos : dgvSistema,
                    accesos ? "BitacoraAccesos" : "BitacoraSistema",
                    accesos ? "Bitácora de accesos" : "Bitácora del sistema");
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void btnDepurar_Click(object sender, EventArgs e)
        {
            int dias = (int)nudRetencion.Value;
            if (!Mensajes.ConfirmarAccionCritica(string.Format(
                    "Se eliminarán permanentemente los eventos de sistema y de accesos con más de {0} días ({1:dd/MM/yyyy}).\n\n¿Desea continuar?",
                    dias, DateTime.Today.AddDays(-dias)), Titulo))
                return;

            try
            {
                Cursor = Cursors.WaitCursor;
                ResultadoDepuracionBitacoras r = _bll.Depurar(dias);
                ConsultarSistema();
                if (_accesosCargados) ConsultarAccesos();
                Mensajes.Informacion(string.Format("Depuración terminada.\n\nEventos de sistema eliminados: {0:N0}\nEventos de acceso eliminados: {1:N0}",
                    r.EventosSistema, r.EventosAcceso), Titulo);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
            finally { Cursor = Cursors.Default; }
        }
    }
}
