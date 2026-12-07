using NomiMex.Entidades.Vistas;
using NomiMex.Negocio;
using NomiMex.Entidades.Constantes;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace NomiMex.Presentacion.Formularios
{
    public partial class FrmDispersion : Form
    {
        private const string Titulo = "Dispersión bancaria";
        private readonly DispersionBLL _bll = new DispersionBLL();
        private readonly ReportesBLL _reportes = new ReportesBLL();
        private readonly CatalogoBLL _catalogo = new CatalogoBLL();
        private List<DispersionRenglon> _vista = new List<DispersionRenglon>();
        private int _empresaId;
        private bool _cargando;

        public FrmDispersion()
        {
            InitializeComponent();
            Icon = Marca.Icono;
        }

        private PeriodoResumen PeriodoActual => cmbPeriodo.SelectedItem as PeriodoResumen;
        private DispersionLote LoteActual => dgvLotes.CurrentRow == null ? null : dgvLotes.CurrentRow.DataBoundItem as DispersionLote;

        private void FrmDispersion_Load(object sender, EventArgs e)
        {
            try
            {
                _empresaId = SesionActual.ExigirEmpresaSeleccionada();
                _cargando = true;
                var bancos = new List<ItemCatalogo> { new ItemCatalogo { Id = 0, Descripcion = "(sin especificar)" } };
                bancos.AddRange(_catalogo.ListarBancos());
                cmbBancoEmisor.DisplayMember = "Texto";
                cmbBancoEmisor.ValueMember = "Id";
                cmbBancoEmisor.DataSource = bancos;
                cmbPeriodo.DisplayMember = "Descripcion";
                cmbPeriodo.ValueMember = "PeriodoId";
                cmbPeriodo.DataSource = _reportes.ListarPeriodos(_empresaId);
                _cargando = false;
                Refrescar();
            }
            catch (Exception ex) { _cargando = false; Enabled = false; Mensajes.Mostrar(ex, Titulo); }
        }

        private void CambiarPeriodo(object sender, EventArgs e)
        {
            if (_cargando) return;
            try { Refrescar(); }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try { Refrescar(); }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void Refrescar()
        {
            PeriodoResumen periodo = PeriodoActual;
            if (periodo == null)
            {
                _vista = new List<DispersionRenglon>();
                dgvVistaPrevia.DataSource = null;
                dgvLotes.DataSource = null;
                lblResumen.Text = "No hay periodos con recibos vigentes.";
                ActualizarBotones();
                return;
            }
            _vista = _bll.Previsualizar(_empresaId, periodo.PeriodoId);
            dgvVistaPrevia.DataSource = _vista;
            var incluidos = _vista.Where(r => r.Incluido).ToList();
            string desglose = string.Join(", ", _vista.Where(r => !r.Incluido).GroupBy(r => r.Motivo)
                .OrderByDescending(g => g.Count()).Select(g => g.Count() + " " + g.Key.ToLowerInvariant()));
            lblResumen.Text = string.Format("Incluidos: {0} por {1:C2}   ·   Excluidos: {2}{3}",
                incluidos.Count, incluidos.Sum(r => r.NetoPagar), _vista.Count - incluidos.Count,
                desglose.Length == 0 ? string.Empty : " (" + desglose + ")");
            dgvLotes.DataSource = _bll.ListarLotes(_empresaId, periodo.PeriodoId);
            ActualizarBotones();
        }

        private void ActualizarBotones()
        {
            DispersionLote lote = LoteActual;
            bool hayVigente = dgvLotes.Rows.Cast<DataGridViewRow>()
                .Select(f => f.DataBoundItem as DispersionLote).Any(l => l != null && l.Estatus != "CANCELADO");
            btnGenerar.Enabled = PeriodoActual != null && !hayVigente && _vista.Any(r => r.Incluido);
            btnExportar.Enabled = lote != null && lote.Estatus != "CANCELADO";
            btnEnviado.Enabled = lote != null && lote.Estatus == "GENERADO";
            btnAplicado.Enabled = lote != null && lote.Estatus == "ENVIADO";
            btnCancelarLote.Enabled = lote != null && (lote.Estatus == "GENERADO" || lote.Estatus == "ENVIADO");
        }

        private void dgvLotes_SelectionChanged(object sender, EventArgs e)
        {
            ActualizarBotones();
        }

        private void dgvVistaPrevia_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var renglon = dgvVistaPrevia.Rows[e.RowIndex].DataBoundItem as DispersionRenglon;
            if (renglon != null && !renglon.Incluido) e.CellStyle.ForeColor = Color.Firebrick;
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {

            if (!Permisos.Verificar(ModuloSistema.Nomina, AccionSistema.Autorizar, Titulo)) return;
            try
            {
                PeriodoResumen periodo = PeriodoActual;
                if (periodo == null) return;
                int incluidos = _vista.Count(r => r.Incluido);
                if (!Mensajes.Confirmar(string.Format("Se generará el lote con {0} transferencia(s). ¿Continuar?", incluidos), Titulo)) return;
                int bancoId = Convert.ToInt32(cmbBancoEmisor.SelectedValue ?? 0);
                int id = _bll.GenerarLote(_empresaId, periodo.PeriodoId, bancoId > 0 ? bancoId : (int?)null);
                Refrescar();
                SeleccionarLote(id);
                Mensajes.Informacion("Lote " + id + " generado. Exporte el layout para enviarlo al banco.", Titulo);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            try
            {
                DispersionLote lote = LoteActual;
                string contenido = _bll.GenerarLayout(_empresaId, lote, PeriodoActual);
                using (var dialogo = new SaveFileDialog { Filter = "Layout de dispersión (*.csv)|*.csv", FileName = lote.NombreArchivo, OverwritePrompt = true })
                {
                    if (dialogo.ShowDialog(this) != DialogResult.OK) return;
                    File.WriteAllText(dialogo.FileName, contenido, new UTF8Encoding(false));
                }
                Mensajes.Informacion("Layout exportado correctamente.", Titulo);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void btnEnviado_Click(object sender, EventArgs e) { Cambiar("ENVIADO", "¿Confirma que el lote se envió al banco?"); }

        private void btnAplicado_Click(object sender, EventArgs e) { Cambiar("APLICADO", "¿Confirma que el banco aplicó las transferencias del lote?"); }

        private void btnCancelarLote_Click(object sender, EventArgs e) { Cambiar("CANCELADO", "¿Cancelar el lote? Podrá generar uno nuevo para el periodo."); }

        private void Cambiar(string estatus, string pregunta)
        {
            try
            {
                DispersionLote lote = LoteActual;
                if (lote == null || !Permisos.Verificar(ModuloSistema.Nomina, AccionSistema.Autorizar, Titulo)) return;
                bool confirmado = estatus == "CANCELADO"
                    ? Mensajes.ConfirmarAccionCritica(pregunta, Titulo)
                    : Mensajes.Confirmar(pregunta, Titulo);
                if (!confirmado) return;
                _bll.CambiarEstatus(_empresaId, lote.DispersionId, estatus);
                Refrescar();
                SeleccionarLote(lote.DispersionId);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void SeleccionarLote(int dispersionId)
        {
            foreach (DataGridViewRow fila in dgvLotes.Rows)
            {
                var lote = fila.DataBoundItem as DispersionLote;
                if (lote != null && lote.DispersionId == dispersionId)
                {
                    dgvLotes.CurrentCell = fila.Cells[0];
                    break;
                }
            }
            ActualizarBotones();
        }
    }
}
