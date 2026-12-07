using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Vistas;
using NomiMex.Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace NomiMex.Presentacion.Formularios
{
    /// <summary>
    /// Reparto de la PTU del ejercicio. La pantalla no calcula: la base y el reparto vienen de PrestacionesBLL, que evalúa
    /// las fórmulas PTU_* del catálogo. Permite ajustar la base con justificación y enviar la PTU a un periodo abierto.
    /// </summary>
    public partial class FrmPtu : Form
    {
        private const string Titulo = "Reparto de PTU";

        private readonly PrestacionesBLL _bll = new PrestacionesBLL();
        private BindingList<FilaPtu> _filas = new BindingList<FilaPtu>();
        private int _empresaId;
        private bool _baseModificada;
        private bool _cargando;

        public FrmPtu()
        {
            InitializeComponent();
            Icon = Marca.Icono;
        }

        private void FrmPtu_Load(object sender, EventArgs e)
        {
            try
            {
                _empresaId = SesionActual.ExigirEmpresaSeleccionada();
                nudEjercicio.Value = DateTime.Today.Year - 1;
                CargarPeriodos();
                Consultar();
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, Titulo);
            }
        }

        private int Ejercicio => (int)nudEjercicio.Value;

        private int? PeriodoDestino => (cmbPeriodo.SelectedItem as ItemCatalogo)?.Id > 0 ? ((ItemCatalogo)cmbPeriodo.SelectedItem).Id : (int?)null;

        private void CargarPeriodos()
        {
            var periodos = new List<ItemCatalogo> { new ItemCatalogo { Id = 0, Descripcion = "(sin periodo: estimar ISR con los valores de hoy)" } };
            periodos.AddRange(_bll.ObtenerPeriodosAbiertos(_empresaId));
            cmbPeriodo.DisplayMember = "Texto";
            cmbPeriodo.DataSource = periodos;
        }

        private void Mostrar(List<FilaPtu> filas)
        {
            _cargando = true;
            try
            {
                _filas = new BindingList<FilaPtu>(filas);
                dgvPtu.DataSource = _filas;
                _baseModificada = false;
                ActualizarTotales();
            }
            finally { _cargando = false; }
        }

        private void Consultar()
        {
            Mostrar(_bll.ListarPtu(_empresaId, Ejercicio, PeriodoDestino));
        }

        private void ActualizarTotales()
        {
            List<FilaPtu> participan = _filas.Where(f => f.TieneReparto).ToList();
            decimal repartido = participan.Sum(f => f.MontoTotal);
            string texto = _filas.Count + " trabajador(es), " + _filas.Count(f => f.TieneBase && f.Elegible) + " participan";
            if (participan.Count > 0)
            {
                texto += "  |  Repartido: " + repartido.ToString("C2") + "  ISR: " + participan.Sum(f => f.IsrEstimado).ToString("C2") +
                         "  Neto: " + participan.Sum(f => f.NetoEstimado).ToString("C2");
                if (nudMonto.Value > 0m && nudMonto.Value > repartido)
                    texto += "  |  Remanente por topes: " + (nudMonto.Value - repartido).ToString("C2") + " (se suma al reparto del año siguiente)";
            }
            if (_baseModificada) texto += "  |  Hay cambios en la base: valídela antes de repartir.";
            lblTotales.Text = texto;

            bool enviada = _filas.Any(f => f.Enviado);
            bool puedeCalcular = ControlAcceso.Puede(ModuloSistema.Nomina, AccionSistema.Calcular);
            bool puedeEscribir = ControlAcceso.Puede(ModuloSistema.Nomina, AccionSistema.Escribir);
            btnPrepararBase.Enabled = puedeCalcular && !enviada;
            btnGuardarBase.Enabled = puedeEscribir && !enviada && _filas.Any(f => f.TieneBase);
            btnRepartir.Enabled = puedeCalcular && !enviada && _filas.Any(f => f.TieneBase);
            btnEnviar.Enabled = puedeEscribir && _filas.Any(f => f.TieneReparto && f.MontoTotal > 0m);
            btnRetirar.Enabled = puedeEscribir && enviada;
            bool editable = puedeEscribir && !enviada;
            colDias.ReadOnly = !editable;
            colElegible.ReadOnly = !editable;
            colJustificacion.ReadOnly = !editable;
        }

        private List<FilaPtu> Seleccionados(Func<FilaPtu, bool> condicion)
        {
            dgvPtu.EndEdit();
            return _filas.Where(f => f.Seleccionado && condicion(f)).ToList();
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            try { Consultar(); }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void btnPrepararBase_Click(object sender, EventArgs e)
        {
            try
            {
                if (_filas.Any(f => f.TieneBase) &&
                    !Mensajes.ConfirmarAccionCritica("Se volverá a calcular la base del ejercicio " + Ejercicio + " y se perderán los ajustes y el reparto guardados. ¿Desea continuar?", Titulo))
                    return;
                Mostrar(_bll.PrepararBasePtu(_empresaId, Ejercicio));
                Mensajes.Informacion("Base calculada. Revise los días y quién participa (los directores, administradores y gerentes generales no participan), " +
                                     "anote la justificación de cada ajuste y valide la base.", Titulo);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void btnGuardarBase_Click(object sender, EventArgs e)
        {
            try
            {
                dgvPtu.EndEdit();
                Mostrar(_bll.GuardarBasePtu(_empresaId, Ejercicio, _filas.ToList()));
                Mensajes.Informacion("Base validada. Capture el monto a repartir y reparta.", Titulo);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void btnRepartir_Click(object sender, EventArgs e)
        {
            try
            {
                if (_baseModificada)
                    throw new ExcepcionNegocio("Valide primero los cambios de la base.");
                Mostrar(_bll.RepartirPtu(_empresaId, Ejercicio, nudMonto.Value, PeriodoDestino));
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void btnEnviar_Click(object sender, EventArgs e)
        {
            try
            {
                int? periodo = PeriodoDestino;
                if (!periodo.HasValue) throw new ExcepcionNegocio("Seleccione el periodo de nómina donde se pagará la PTU.");
                List<FilaPtu> elegidos = Seleccionados(f => f.TieneReparto && f.MontoTotal > 0m);
                if (elegidos.Count == 0) throw new ExcepcionNegocio("Marque en la columna Sel. los trabajadores con PTU calculada que desea enviar.");
                if (!Mensajes.Confirmar("Se enviará la PTU de " + elegidos.Count + " trabajador(es), " + elegidos.Sum(f => f.MontoTotal).ToString("C2") +
                                        ", al periodo " + cmbPeriodo.Text + ". ¿Desea continuar?", Titulo))
                    return;
                var rechazados = new Dictionary<int, string>();
                int enviados = _bll.EnviarPtuANomina(Ejercicio, periodo.Value, elegidos.Select(f => f.EmpleadoId), rechazados);
                Consultar();
                InformarResultado("enviaron", enviados, rechazados);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void btnRetirar_Click(object sender, EventArgs e)
        {
            try
            {
                List<FilaPtu> elegidos = Seleccionados(f => f.Enviado);
                if (elegidos.Count == 0) throw new ExcepcionNegocio("Marque en la columna Sel. los trabajadores con PTU enviada que desea retirar.");
                if (!Mensajes.Confirmar("Se retirará la PTU de " + elegidos.Count + " trabajador(es) de su periodo de nómina. ¿Desea continuar?", Titulo))
                    return;
                var rechazados = new Dictionary<int, string>();
                int retirados = 0;
                foreach (FilaPtu f in elegidos)
                {
                    try { _bll.RetirarPtu(_empresaId, Ejercicio, f.EmpleadoId); retirados++; }
                    catch (ExcepcionNegocio ex) when (!ex.EsErrorTecnico) { rechazados[f.EmpleadoId] = ex.Message; }
                }
                Consultar();
                InformarResultado("retiraron", retirados, rechazados);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void InformarResultado(string accion, int hechos, Dictionary<int, string> rechazados)
        {
            string texto = "Se " + accion + " " + hechos + " trabajador(es).";
            if (rechazados.Count > 0)
                texto += Environment.NewLine + Environment.NewLine + "No se procesaron:" + Environment.NewLine +
                         string.Join(Environment.NewLine, rechazados.Select(r =>
                             "• " + (_filas.FirstOrDefault(f => f.EmpleadoId == r.Key)?.NombreCompleto ?? r.Key.ToString()) + ": " + r.Value));
            if (rechazados.Count > 0) Mensajes.Advertencia(texto, Titulo);
            else Mensajes.Informacion(texto, Titulo);
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            try { ExportadorTabla.Exportar(this, dgvPtu, "PTU_" + Ejercicio, Titulo); }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void dgvPtu_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvPtu.IsCurrentCellDirty && dgvPtu.CurrentCell is DataGridViewCheckBoxCell)
                dgvPtu.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void dgvPtu_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_cargando || e.RowIndex < 0) return;
            string columna = dgvPtu.Columns[e.ColumnIndex].Name;
            if (columna == colDias.Name || columna == colElegible.Name || columna == colJustificacion.Name)
            {
                _baseModificada = true;
                ActualizarTotales();
            }
        }

        private void dgvPtu_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            Mensajes.Advertencia("Capture un número entero de días.", Titulo);
            e.Cancel = true;
        }

        private void dgvPtu_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _filas.Count) return;
            FilaPtu f = _filas[e.RowIndex];
            if (f.TieneBase && !f.Elegible) e.CellStyle.ForeColor = Color.Gray;
            if (f.Enviado) e.CellStyle.ForeColor = Color.FromArgb(0, 110, 70);
        }
    }
}
