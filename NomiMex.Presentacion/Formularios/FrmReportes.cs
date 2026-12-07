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
            _contable = null;
            dgvListaRaya.DataSource = null;
            dgvContable.DataSource = null;
            btnGuardar.Enabled = false;
            btnEnviar.Enabled = false;
            btnExportarRaya.Enabled = false;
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
            LimpiarPeriodo();
            PeriodoResumen periodo = cmbPeriodo.SelectedItem as PeriodoResumen;
            int empresaId = _empresaId;
            SesionActual.ExigirEmpresa(empresaId);
            if (periodo == null) return;
            SesionActual.ExigirEmpresa(periodo.EmpresaId);
            _lista = _reportes.ObtenerListaRaya(empresaId, periodo.PeriodoId);
            dgvListaRaya.DataSource = _lista.Recibos;
            dgvListaRaya.ClearSelection();
            lblEstado.ForeColor = _lista.EsProvisional ? Color.DarkRed : Color.FromArgb(0, 110, 75);
            lblEstado.Text = "Estatus: " + _lista.Periodo.Estatus +
                (_lista.EsProvisional ? " — PROVISIONAL: solo recibos guardados; puede estar incompleto." : "");
            lblTotales.Text = string.Format("{0} trabajador(es)   Percepciones: {1:C2}   Deducciones: {2:C2}   Neto: {3:C2}",
                _lista.Recibos.Count, _lista.TotalPercepciones, _lista.TotalDeducciones, _lista.TotalNeto);
            btnGuardar.Enabled = true;
            btnExportarRaya.Enabled = true;
            btnEnviar.Enabled = !_enviando;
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

        private void CmbEjercicio_SelectedIndexChanged(object sender, EventArgs e)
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
                ListaRaya lista = ConsultarActual();
                using (var dialogo = new SaveFileDialog { Filter = "Archivo PDF (*.pdf)|*.pdf", FileName = NombreArchivo(lista, "Lista_raya", ".pdf"), OverwritePrompt = true })
                {
                    if (dialogo.ShowDialog(this) != DialogResult.OK) return;
                    File.WriteAllBytes(dialogo.FileName, PdfListaRaya.Generar(lista));
                }
                Mensajes.Informacion("La lista de raya se guardó en PDF.", Titulo);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void BtnExportarRaya_Click(object sender, EventArgs e)
        {
            try
            {
                if (_lista == null) return;
                ExportadorTabla.Exportar(this, dgvListaRaya, NombreArchivo(_lista, "Lista_raya", ""), Titulo);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void BtnExportarContable_Click(object sender, EventArgs e)
        {
            try
            {
                if (_lista == null) return;
                ExportadorTabla.Exportar(this, dgvContable, NombreArchivo(_lista, "Poliza_nomina", ""), Titulo);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void BtnExportarAcumulados_Click(object sender, EventArgs e)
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
