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
    public partial class FrmCfdi : Form
    {
        private const string Titulo = "CFDI de nómina";
        private readonly CfdiBLL _bll = new CfdiBLL();
        private readonly ReportesBLL _reportes = new ReportesBLL();
        private int _empresaId;
        private bool _cargando;

        public FrmCfdi()
        {
            InitializeComponent();
            Icon = Marca.Icono;
        }

        private PeriodoResumen PeriodoActual => cmbPeriodo.SelectedItem as PeriodoResumen;
        private CfdiNominaListado CfdiActual => dgvCfdi.CurrentRow == null ? null : dgvCfdi.CurrentRow.DataBoundItem as CfdiNominaListado;

        private List<CfdiNominaListado> Seleccionados()
        {
            return dgvCfdi.SelectedRows.Cast<DataGridViewRow>()
                .Select(f => f.DataBoundItem as CfdiNominaListado).Where(c => c != null).ToList();
        }

        private void FrmCfdi_Load(object sender, EventArgs e)
        {
            try
            {
                _empresaId = SesionActual.ExigirEmpresaSeleccionada();
                _cargando = true;
                cmbMotivo.DisplayMember = "Texto";
                cmbMotivo.DataSource = _bll.ListarMotivosCancelacion();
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

        private void Refrescar(int? seleccionar = null)
        {
            PeriodoResumen periodo = PeriodoActual;
            List<CfdiNominaListado> lista = periodo == null ? new List<CfdiNominaListado>() : _bll.Listar(_empresaId, periodo.PeriodoId);
            dgvCfdi.DataSource = lista;
            lblResumen.Text = periodo == null
                ? "No hay periodos con recibos vigentes."
                : lista.Count == 0
                    ? "El periodo no tiene CFDI: se generan al cerrar el periodo."
                    : string.Join("   ·   ", lista.GroupBy(c => c.Estado).Select(g => g.Key + ": " + g.Count()));
            if (seleccionar.HasValue)
            {
                foreach (DataGridViewRow fila in dgvCfdi.Rows)
                {
                    var c = fila.DataBoundItem as CfdiNominaListado;
                    if (c != null && c.CFDIId == seleccionar.Value)
                    {
                        dgvCfdi.CurrentCell = fila.Cells[0];
                        break;
                    }
                }
            }
            CargarBitacora();
        }

        private void dgvCfdi_SelectionChanged(object sender, EventArgs e)
        {
            try { CargarBitacora(); }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void CargarBitacora()
        {
            CfdiNominaListado actual = CfdiActual;
            dgvBitacora.DataSource = actual == null ? null : _bll.ListarEventos(_empresaId, actual.CFDIId);
            List<CfdiNominaListado> seleccion = Seleccionados();
            bool pendientes = seleccion.Any(c => c.EstadoCFDI == 1 || c.EstadoCFDI == 5);
            btnSellar.Enabled = pendientes;
            btnPrevalidar.Enabled = pendientes;
            btnTimbrar.Enabled = seleccion.Any(c => (c.EstadoCFDI == 1 || c.EstadoCFDI == 5) && c.Sellado);
            btnExportar.Enabled = seleccion.Any(c => c.Sellado || c.UUID.HasValue);
            btnCancelar.Enabled = actual != null && actual.EstadoCFDI == 2;
            btnSustituto.Enabled = actual != null && actual.EstadoCFDI == 2;
            btnConfigurarPac.Enabled = ControlAcceso.Puede(ModuloSistema.Configuracion, AccionSistema.Escribir);
        }

        private void dgvCfdi_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var c = dgvCfdi.Rows[e.RowIndex].DataBoundItem as CfdiNominaListado;
            if (c == null) return;
            switch (c.EstadoCFDI)
            {
                case 2: e.CellStyle.ForeColor = Color.SeaGreen; break;
                case 3: e.CellStyle.ForeColor = Color.Gray; break;
                case 4: e.CellStyle.ForeColor = Color.DarkOrange; break;
                case 5: e.CellStyle.ForeColor = Color.Firebrick; break;
            }
        }

        private void btnPrevalidar_Click(object sender, EventArgs e)
        {
            try
            {
                List<int> ids = Seleccionados().Where(c => c.EstadoCFDI == 1 || c.EstadoCFDI == 5).Select(c => c.CFDIId).ToList();
                if (ids.Count == 0)
                {
                    Mensajes.Advertencia("Seleccione CFDI pendientes o con error para revisarlos antes de sellar.", Titulo);
                    return;
                }
                List<ResultadoCfdi> resultados;
                using (new CursorEspera(this)) resultados = _bll.Prevalidar(_empresaId, ids);
                MostrarResultados("Prevalidación (no se selló ni se consumió folio)", resultados);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void btnSellar_Click(object sender, EventArgs e)
        {

            if (!Permisos.Verificar(ModuloSistema.Nomina, AccionSistema.Autorizar, Titulo)) return;
            try
            {
                List<int> ids = Seleccionados().Where(c => c.EstadoCFDI == 1 || c.EstadoCFDI == 5).Select(c => c.CFDIId).ToList();
                if (ids.Count == 0 || !Mensajes.Confirmar(string.Format("Se sellarán {0} CFDI con el CSD vigente de la empresa. ¿Continuar?", ids.Count), Titulo)) return;
                List<ResultadoCfdi> resultados;
                using (new CursorEspera(this)) resultados = _bll.Sellar(_empresaId, ids);
                Refrescar(CfdiActual?.CFDIId);
                MostrarResultados("Sellado", resultados);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void btnTimbrar_Click(object sender, EventArgs e)
        {

            if (!Permisos.Verificar(ModuloSistema.Nomina, AccionSistema.Autorizar, Titulo)) return;
            try
            {
                List<int> ids = Seleccionados().Where(c => (c.EstadoCFDI == 1 || c.EstadoCFDI == 5) && c.Sellado).Select(c => c.CFDIId).ToList();
                if (ids.Count == 0 || !Mensajes.ConfirmarAccionCritica(string.Format("Se enviarán {0} CFDI al PAC para timbrar. ¿Continuar?", ids.Count), Titulo)) return;
                List<ResultadoCfdi> resultados;
                using (new CursorEspera(this)) resultados = _bll.Timbrar(_empresaId, ids);
                Refrescar(CfdiActual?.CFDIId);
                MostrarResultados("Timbrado", resultados);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            try
            {
                List<CfdiNominaListado> lista = Seleccionados().Where(c => c.Sellado || c.UUID.HasValue).ToList();
                if (lista.Count == 0) return;
                using (var dialogo = new FolderBrowserDialog { Description = "Carpeta donde se guardarán los XML" })
                {
                    if (dialogo.ShowDialog(this) != DialogResult.OK) return;
                    var resultados = new List<ResultadoCfdi>();
                    foreach (CfdiNominaListado c in lista)
                    {
                        var r = new ResultadoCfdi { CFDIId = c.CFDIId };
                        try
                        {
                            string nombre = c.UUID.HasValue ? c.UUID.Value.ToString().ToUpperInvariant() : (c.Serie + c.Folio + "_" + c.RFC);
                            File.WriteAllText(Path.Combine(dialogo.SelectedPath, nombre + ".xml"), _bll.ObtenerXml(_empresaId, c.CFDIId), new UTF8Encoding(false));
                            r.Exito = true;
                            r.Mensaje = nombre + ".xml";
                        }
                        catch (ExcepcionNegocio ex) { r.Mensaje = ex.Message; }
                        resultados.Add(r);
                    }
                    MostrarResultados("Exportación", resultados);
                }
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {

            if (!Permisos.Verificar(ModuloSistema.Nomina, AccionSistema.Autorizar, Titulo)) return;
            try
            {
                CfdiNominaListado actual = CfdiActual;
                var motivo = cmbMotivo.SelectedItem as ItemCatalogo;
                if (actual == null || motivo == null) return;
                Guid? sustitucion = null;
                if (!string.IsNullOrWhiteSpace(txtUuidSustitucion.Text))
                {
                    if (!Guid.TryParse(txtUuidSustitucion.Text.Trim(), out Guid uuid))
                        throw new ExcepcionNegocio("El UUID de sustitución no tiene un formato válido.");
                    sustitucion = uuid;
                }
                if (!Mensajes.ConfirmarAccionCritica("¿Solicitar al SAT la cancelación del CFDI " + actual.UUID + " con motivo " + motivo.Texto + "?", Titulo)) return;
                _bll.Cancelar(_empresaId, actual.CFDIId, motivo, sustitucion);
                Refrescar(actual.CFDIId);
                Mensajes.Informacion("Cancelación aceptada.", Titulo);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, Titulo);
                try { Refrescar(CfdiActual?.CFDIId); } catch (Exception recarga) { Mensajes.Mostrar(recarga, Titulo); }
            }
        }

        private void btnConfigurarPac_Click(object sender, EventArgs e)
        {
            try
            {
                using (var frm = new FrmConfiguracionPac()) frm.ShowDialog(this);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void btnSustituto_Click(object sender, EventArgs e)
        {

            if (!Permisos.Verificar(ModuloSistema.Nomina, AccionSistema.Autorizar, Titulo)) return;
            try
            {
                CfdiNominaListado actual = CfdiActual;
                if (actual == null || !Mensajes.Confirmar("Se creará un CFDI pendiente que sustituye (relación 04) al timbrado. ¿Continuar?", Titulo)) return;
                int id = _bll.CrearSustituto(_empresaId, actual.CFDIId);
                Refrescar(id);
                Mensajes.Informacion("CFDI sustituto " + id + " creado. Séllelo y tímbrelo; después cancele el original con motivo 01.", Titulo);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void MostrarResultados(string operacion, List<ResultadoCfdi> resultados)
        {
            int correctos = resultados.Count(r => r.Exito);
            var texto = new StringBuilder(string.Format("{0}: {1} correcto(s), {2} con error.", operacion, correctos, resultados.Count - correctos));
            foreach (ResultadoCfdi r in resultados.Where(x => !x.Exito).Take(15))
                texto.AppendLine().Append("CFDI ").Append(r.CFDIId).Append(": ").Append(r.Mensaje);
            if (correctos == resultados.Count) Mensajes.Informacion(texto.ToString(), Titulo);
            else Mensajes.Advertencia(texto.ToString(), Titulo);
        }

        private sealed class CursorEspera : IDisposable
        {
            private readonly Control _control;
            public CursorEspera(Control control) { _control = control; _control.Cursor = Cursors.WaitCursor; }
            public void Dispose() { _control.Cursor = Cursors.Default; }
        }
    }
}
