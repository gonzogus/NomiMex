using NomiMex.Entidades.Vistas;
using NomiMex.Negocio;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NomiMex.Presentacion.Formularios
{
    public partial class FrmReportes : Form
    {
        private const string Titulo = "Reportes";
        private readonly ReportesBLL _reportes = new ReportesBLL();
        private readonly PeriodoResumen _inicial;
        private bool _cargando;
        private bool _enviando;
        private bool _acumuladosCargados;
        private ListaRaya _lista;
        private ListaRaya _vista;
        private bool _filtrandoRaya;
        private List<ResumenContableRenglon> _contable;
        private int _empresaId;

        internal bool EnvioEnCurso { get { return _enviando; } }

        public FrmReportes(PeriodoResumen inicial)
        {
            InitializeComponent();
            Icon = Marca.Icono;
            _inicial = inicial;
        }

        private void Cargar(object sender, EventArgs e)
        {
            try
            {
                _empresaId = SesionActual.ExigirEmpresaSeleccionada();
                if (_inicial != null) SesionActual.ExigirEmpresa(_inicial.EmpresaId);
                lblEmpresa.Text = SesionActual.NombreEmpresa;
                CargarPeriodos(_inicial == null ? (int?)null : _inicial.PeriodoId);
            }
            catch (Exception ex) { _cargando = false; Enabled = false; Mensajes.Mostrar(ex, Titulo); }
        }

        private void CargarPeriodos(int? seleccionado)
        {
            int empresaId = _empresaId;
            SesionActual.ExigirEmpresa(empresaId);
            _cargando = true;
            try
            {
                LimpiarPeriodo();
                var periodos = _reportes.ListarPeriodos(empresaId);
                cmbPeriodo.DataSource = null;
                cmbPeriodo.DisplayMember = "Descripcion";
                cmbPeriodo.ValueMember = "PeriodoId";
                cmbPeriodo.DataSource = periodos;
                if (seleccionado.HasValue) cmbPeriodo.SelectedValue = seleccionado.Value;
                if (!seleccionado.HasValue && cmbPeriodo.SelectedIndex < 0 && periodos.Count > 0) cmbPeriodo.SelectedIndex = 0;
            }
            finally { _cargando = false; }
            MostrarPeriodo();
            if (seleccionado.HasValue && cmbPeriodo.SelectedIndex < 0)
                lblEstado.Text = "El periodo seleccionado no tiene recibos vigentes para el reporte.";
        }

        private void CambiarPeriodo(object sender, EventArgs e)
        {
            if (_cargando) return;
            try { MostrarPeriodo(); }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void CambiarPestana(object sender, EventArgs e)
        {
            if (tabReportes.SelectedTab != tabAcumulados || _acumuladosCargados || _empresaId <= 0) return;
            try { CargarEjercicios(); }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void LimpiarPeriodo()
        {
            _lista = null;
            _vista = null;
            _contable = null;
            dgvListaRaya.DataSource = null;
            dgvTotalesGrupo.DataSource = null;
            dgvContable.DataSource = null;
            btnGuardar.Enabled = false;
            btnEnviar.Enabled = false;
            btnExportarRaya.Enabled = false;
            btnExportarTotales.Enabled = false;
            btnExportarContable.Enabled = false;
            lblEstado.Text = "Seleccione un periodo con recibos.";
            lblTotales.Text = "";
            lblTotalesContable.Text = "";
        }

        private void MostrarPeriodo()
        {
            MostrarLista();
            if (_lista == null) return;
            _contable = _reportes.ObtenerResumenContable(_empresaId, _lista.Periodo.PeriodoId);
            dgvContable.DataSource = _contable;
            dgvContable.ClearSelection();
            decimal cargo = _contable.Sum(r => r.Cargo), abono = _contable.Sum(r => r.Abono);
            lblTotalesContable.Text = string.Format("Cargos (percepciones y otros pagos): {0:C2}   Abonos (deducciones): {1:C2}   " +
                "Neto por pagar (abono a bancos): {2:C2}{3}", cargo, abono, cargo - abono,
                _lista.EsProvisional ? "   — PROVISIONAL" : "");
            btnExportarContable.Enabled = _contable.Count > 0;
        }

        private void MostrarLista()
        {
            string departamentoPrevio = cmbDepartamentoRaya.SelectedItem as string;
            string centroPrevio = cmbCentroRaya.SelectedItem as string;
            LimpiarPeriodo();
            PeriodoResumen periodo = cmbPeriodo.SelectedItem as PeriodoResumen;
            int empresaId = _empresaId;
            SesionActual.ExigirEmpresa(empresaId);
            if (periodo == null) return;
            SesionActual.ExigirEmpresa(periodo.EmpresaId);
            _lista = _reportes.ObtenerListaRaya(empresaId, periodo.PeriodoId);
            lblEstado.ForeColor = _lista.EsProvisional ? Color.DarkRed : Color.FromArgb(0, 110, 75);
            lblEstado.Text = "Estatus: " + _lista.Periodo.Estatus +
                (_lista.EsProvisional ? " — PROVISIONAL: solo recibos guardados; puede estar incompleto." : "");
            _filtrandoRaya = true;
            try
            {
                CargarOpcionesFiltro(cmbDepartamentoRaya, FiltroListaRaya.Opciones(_lista.Recibos, false), departamentoPrevio);
                CargarOpcionesFiltro(cmbCentroRaya, FiltroListaRaya.Opciones(_lista.Recibos, true), centroPrevio);
                if (cmbAgruparRaya.SelectedIndex < 0) cmbAgruparRaya.SelectedIndex = 0;
            }
            finally { _filtrandoRaya = false; }
            AplicarFiltroRaya();
            btnEnviar.Enabled = !_enviando;
        }

        private static void CargarOpcionesFiltro(ComboBox combo, List<string> opciones, string previo)
        {
            combo.BeginUpdate();
            try
            {
                combo.Items.Clear();
                foreach (string opcion in opciones) combo.Items.Add(opcion);
                int indice = previo == null ? -1 : combo.Items.IndexOf(previo);
                combo.SelectedIndex = indice >= 0 ? indice : 0;
            }
            finally { combo.EndUpdate(); }
        }

        private void AplicarFiltroRaya()
        {
            if (_lista == null) return;
            string texto = txtBuscarRaya.Text;
            string departamento = cmbDepartamentoRaya.SelectedItem as string;
            string centro = cmbCentroRaya.SelectedItem as string;
            List<ReciboListado> recibos = FiltroListaRaya.Filtrar(_lista.Recibos, texto, departamento, centro);
            _vista = FiltroListaRaya.Subconjunto(_lista, recibos, texto, departamento, centro);

            bool porCentro = cmbAgruparRaya.SelectedIndex == 1;
            colGrupo.HeaderText = porCentro ? "Centro de costo" : "Departamento";
            dgvListaRaya.DataSource = recibos;
            dgvListaRaya.ClearSelection();
            dgvTotalesGrupo.DataSource = FiltroListaRaya.Totalizar(recibos, porCentro);
            dgvTotalesGrupo.ClearSelection();

            lblTotales.ForeColor = _vista.Filtro == null ? SystemColors.ControlText : Color.FromArgb(15, 44, 89);
            lblTotales.Text = string.Format("{0} trabajador(es)   Percepciones: {1:C2}   Deducciones: {2:C2}   Neto: {3:C2}{4}",
                recibos.Count, _vista.TotalPercepciones, _vista.TotalDeducciones, _vista.TotalNeto,
                _vista.Filtro == null ? "" : string.Format("   — FILTRADO: {0} de {1} (neto del periodo {2:C2})",
                    recibos.Count, _lista.Recibos.Count, _lista.TotalNeto));
            btnGuardar.Enabled = recibos.Count > 0;
            btnExportarRaya.Enabled = recibos.Count > 0;
            btnExportarTotales.Enabled = recibos.Count > 0;
        }

        private void FiltroRaya_Changed(object sender, EventArgs e)
        {
            if (_cargando || _filtrandoRaya) return;
            try { AplicarFiltroRaya(); }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void btnLimpiarFiltrosRaya_Click(object sender, EventArgs e)
        {
            _filtrandoRaya = true;
            try
            {
                txtBuscarRaya.Clear();
                if (cmbDepartamentoRaya.Items.Count > 0) cmbDepartamentoRaya.SelectedIndex = 0;
                if (cmbCentroRaya.Items.Count > 0) cmbCentroRaya.SelectedIndex = 0;
            }
            finally { _filtrandoRaya = false; }
            FiltroRaya_Changed(sender, e);
        }

        // Doble clic en un subtotal: filtra la lista por ese departamento o centro de costo
        private void dgvTotalesGrupo_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || !(dgvTotalesGrupo.Rows[e.RowIndex].DataBoundItem is TotalGrupoListaRaya grupo)) return;
            ComboBox combo = cmbAgruparRaya.SelectedIndex == 1 ? cmbCentroRaya : cmbDepartamentoRaya;
            int indice = combo.Items.IndexOf(grupo.Grupo);
            if (indice >= 0) combo.SelectedIndex = indice;
        }

        private void CargarEjercicios()
        {
            List<int> anios = _reportes.ListarEjerciciosAcumulados(_empresaId);
            _acumuladosCargados = true;
            cmbEjercicio.DataSource = anios;
            if (anios.Count == 0)
            {
                dgvAcumulados.DataSource = null;
                lblTotalesAcumulados.Text = "No hay acumulados mensuales registrados para la empresa (se generan al cerrar periodos).";
                btnExportarAcumulados.Enabled = false;
            }
        }

        private void cmbEjercicio_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (!(cmbEjercicio.SelectedItem is int anio)) return;
                SesionActual.ExigirEmpresa(_empresaId);
                List<AcumuladoAnualEmpleado> datos = _reportes.ObtenerAcumuladosAnuales(_empresaId, anio);
                dgvAcumulados.DataSource = datos;
                dgvAcumulados.ClearSelection();
                lblTotalesAcumulados.Text = string.Format("{0} trabajador(es)   Percepciones: {1:C2}   Gravado ISR: {2:C2}   " +
                    "ISR retenido: {3:C2}   Subsidio: {4:C2}   IMSS obrero: {5:C2}", datos.Count,
                    datos.Sum(d => d.TotalPercepciones), datos.Sum(d => d.BaseGravadaISR), datos.Sum(d => d.ISRRetenido),
                    datos.Sum(d => d.SubsidioEntregado), datos.Sum(d => d.CuotaObrera));
                btnExportarAcumulados.Enabled = datos.Count > 0;
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private ListaRaya ConsultarActual()
        {
            PeriodoResumen periodo = cmbPeriodo.SelectedItem as PeriodoResumen;
            if (periodo == null) throw new ExcepcionNegocio("Seleccione el periodo.");
            MostrarPeriodo();
            if (_lista == null) throw new ExcepcionNegocio("Seleccione un periodo con recibos de la empresa actual.");
            return _lista;
        }

        private static string NombreArchivo(ListaRaya lista, string prefijo, string extension)
        {
            return prefijo + "_" + lista.Periodo.FechaInicio.ToString("yyyyMMdd") + "_" + lista.Periodo.PeriodoId + extension;
        }

        private void Guardar(object sender, EventArgs e)
        {
            try
            {
                ConsultarActual();
                ListaRaya lista = _vista ?? _lista;
                if (lista.Recibos.Count == 0) throw new ExcepcionNegocio("El filtro no deja trabajadores para el PDF.");
                string prefijo = lista.Filtro == null ? "Lista_raya" : "Lista_raya_filtrada";
                using (var dialogo = new SaveFileDialog { Filter = "Archivo PDF (*.pdf)|*.pdf", FileName = NombreArchivo(lista, prefijo, ".pdf"), OverwritePrompt = true })
                {
                    if (dialogo.ShowDialog(this) != DialogResult.OK) return;
                    File.WriteAllBytes(dialogo.FileName, PdfListaRaya.Generar(lista));
                }
                Mensajes.Informacion(lista.Filtro == null ? "La lista de raya se guardó en PDF."
                    : "La lista de raya filtrada se guardó en PDF (el filtro aparece en el encabezado).", Titulo);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void btnExportarRaya_Click(object sender, EventArgs e)
        {
            try
            {
                if (_lista == null) return;
                string prefijo = _vista != null && _vista.Filtro != null ? "Lista_raya_filtrada" : "Lista_raya";
                ExportadorTabla.Exportar(this, dgvListaRaya, NombreArchivo(_lista, prefijo, ""), Titulo);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void btnExportarTotales_Click(object sender, EventArgs e)
        {
            try
            {
                if (_lista == null) return;
                string prefijo = cmbAgruparRaya.SelectedIndex == 1 ? "Subtotales_centro_costo" : "Subtotales_departamento";
                ExportadorTabla.Exportar(this, dgvTotalesGrupo, NombreArchivo(_lista, prefijo, ""), Titulo);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void btnExportarContable_Click(object sender, EventArgs e)
        {
            try
            {
                if (_lista == null) return;
                ExportadorTabla.Exportar(this, dgvContable, NombreArchivo(_lista, "Poliza_nomina", ""), Titulo);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void btnExportarAcumulados_Click(object sender, EventArgs e)
        {
            try
            {
                if (!(cmbEjercicio.SelectedItem is int anio)) return;
                ExportadorTabla.Exportar(this, dgvAcumulados, "Acumulados_" + anio + "_" + _empresaId, Titulo);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private async void Enviar(object sender, EventArgs e)
        {
            try
            {
                ListaRaya lista = ConsultarActual();
                string destinatario = txtCorreo.Text.Trim();
                if (!Validador.EsCorreoValido(destinatario))
                    throw new ExcepcionNegocio("Capture una dirección de correo válida.");
                if (!Mensajes.Confirmar("Se enviará información de nómina a " + destinatario + ".\n\n" +
                    lista.Periodo.Descripcion + (lista.EsProvisional ? "\nREPORTE PROVISIONAL" : "") +
                    (_vista != null && _vista.Filtro != null ? "\nSe envía la lista COMPLETA del periodo; los filtros de pantalla no aplican al correo." : "") +
                    "\n\nEl correo incluirá los totales y el PDF, se marcará como urgente y solicitará confirmación de lectura " +
                    "y una respuesta. La confirmación de lectura depende del destinatario y su servicio de correo." +
                    "\n\n¿Desea continuar?", Titulo))
                    return;
                byte[] pdf = PdfListaRaya.Generar(lista);
                _enviando = true;
                btnEnviar.Enabled = false;
                await Task.Run(() => _reportes.EnviarListaRaya(destinatario, pdf, NombreArchivo(lista, "Lista_raya", ".pdf"), lista));
                Mensajes.Informacion("La lista de raya se envió al servidor de correo. La confirmación de lectura " +
                    "y la respuesta dependen del destinatario.", Titulo);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
            finally { _enviando = false; if (!IsDisposed) btnEnviar.Enabled = _lista != null; }
        }
    }
}
