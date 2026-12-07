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
    /// Ajuste anual de ISR (Art. 97 LISR). La pantalla no calcula: los importes vienen de PrestacionesBLL, que evalúa las
    /// fórmulas AJUSTE_ANUAL_* e ISR_ANUAL con los acumulados de los periodos cerrados del ejercicio.
    /// </summary>
    public partial class FrmAjusteAnual : Form
    {
        private const string Titulo = "Ajuste anual de ISR";

        private readonly PrestacionesBLL _bll = new PrestacionesBLL();
        private BindingList<FilaAjusteAnual> _filas = new BindingList<FilaAjusteAnual>();
        private int _empresaId;

        public FrmAjusteAnual()
        {
            InitializeComponent();
            Icon = Marca.Icono;
        }

        private void FrmAjusteAnual_Load(object sender, EventArgs e)
        {
            try
            {
                _empresaId = SesionActual.ExigirEmpresaSeleccionada();
                // En diciembre se prepara el ajuste del año en curso; de enero a noviembre, el del año anterior
                nudEjercicio.Value = DateTime.Today.Month == 12 ? DateTime.Today.Year : DateTime.Today.Year - 1;
                var periodos = new List<ItemCatalogo> { new ItemCatalogo { Id = 0, Descripcion = "(seleccione el periodo donde se aplicará)" } };
                periodos.AddRange(_bll.ObtenerPeriodosAbiertos(_empresaId));
                cmbPeriodo.DisplayMember = "Texto";
                cmbPeriodo.DataSource = periodos;
                Consultar();
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, Titulo);
            }
        }

        private int Ejercicio => (int)nudEjercicio.Value;

        private void Mostrar(List<FilaAjusteAnual> filas)
        {
            _filas = new BindingList<FilaAjusteAnual>(filas);
            dgvAjuste.DataSource = _filas;
            List<FilaAjusteAnual> aplican = _filas.Where(f => f.Aplica).ToList();
            lblTotales.Text = _filas.Count + " trabajador(es) con acumulados, " + aplican.Count + " con ajuste  |  A cargo: " +
                              aplican.Sum(f => f.ACargo).ToString("C2") + "  A favor: " + aplican.Sum(f => f.AFavor).ToString("C2") +
                              (_filas.Any(f => f.Aplica && !f.Calculado && !f.Aplicado) ? "  |  Hay ajustes sin guardar." : string.Empty);
            bool puedeCalcular = ControlAcceso.Puede(ModuloSistema.Nomina, AccionSistema.Calcular);
            bool puedeEscribir = ControlAcceso.Puede(ModuloSistema.Nomina, AccionSistema.Escribir);
            btnCalcular.Enabled = puedeCalcular && _filas.Count > 0;
            btnAplicar.Enabled = puedeEscribir && _filas.Any(f => f.Calculado && (f.ACargo > 0m || f.AFavor > 0m));
            btnRetirar.Enabled = puedeEscribir && _filas.Any(f => f.Aplicado);
        }

        private void Consultar()
        {
            Mostrar(_bll.ListarAjusteAnual(_empresaId, Ejercicio));
            if (_filas.Count == 0)
                lblTotales.Text = "No hay acumulados del ejercicio " + Ejercicio + ": el ajuste se calcula con los periodos cerrados del año.";
        }

        private List<FilaAjusteAnual> Seleccionados(Func<FilaAjusteAnual, bool> condicion)
        {
            dgvAjuste.EndEdit();
            return _filas.Where(f => f.Seleccionado && condicion(f)).ToList();
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            try { Consultar(); }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                Mostrar(_bll.CalcularAjusteAnual(_empresaId, Ejercicio));
                Mensajes.Informacion("Ajuste anual calculado y guardado para los trabajadores a los que les corresponde.", Titulo);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void btnAplicar_Click(object sender, EventArgs e)
        {
            try
            {
                var periodo = cmbPeriodo.SelectedItem as ItemCatalogo;
                if (periodo == null || periodo.Id <= 0) throw new ExcepcionNegocio("Seleccione el periodo de nómina donde se aplicará el ajuste.");
                List<FilaAjusteAnual> elegidos = Seleccionados(f => f.Aplica && (f.ACargo > 0m || f.AFavor > 0m));
                if (elegidos.Count == 0) throw new ExcepcionNegocio("Marque en la columna Sel. los trabajadores con diferencia que desea aplicar.");
                if (!Mensajes.Confirmar("Se aplicará el ajuste de " + elegidos.Count + " trabajador(es) en el periodo " + periodo.Texto +
                                        ": a cargo " + elegidos.Sum(f => f.ACargo).ToString("C2") + ", a favor " +
                                        elegidos.Sum(f => f.AFavor).ToString("C2") + ". ¿Desea continuar?", Titulo))
                    return;
                var rechazados = new Dictionary<int, string>();
                int aplicados = _bll.AplicarAjusteANomina(Ejercicio, periodo.Id, elegidos.Select(f => f.EmpleadoId), rechazados);
                Consultar();
                InformarResultado("aplicó el ajuste de", aplicados, rechazados);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void btnRetirar_Click(object sender, EventArgs e)
        {
            try
            {
                List<FilaAjusteAnual> elegidos = Seleccionados(f => f.Aplicado);
                if (elegidos.Count == 0) throw new ExcepcionNegocio("Marque en la columna Sel. los trabajadores con ajuste aplicado que desea retirar.");
                if (!Mensajes.Confirmar("Se retirará el ajuste de " + elegidos.Count + " trabajador(es) de su periodo de nómina. ¿Desea continuar?", Titulo))
                    return;
                var rechazados = new Dictionary<int, string>();
                int retirados = 0;
                foreach (FilaAjusteAnual f in elegidos)
                {
                    try { _bll.RetirarAjusteAnual(_empresaId, Ejercicio, f.EmpleadoId); retirados++; }
                    catch (ExcepcionNegocio ex) when (!ex.EsErrorTecnico) { rechazados[f.EmpleadoId] = ex.Message; }
                }
                Consultar();
                InformarResultado("retiró el ajuste de", retirados, rechazados);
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
            try { ExportadorTabla.Exportar(this, dgvAjuste, "Ajuste_anual_ISR_" + Ejercicio, Titulo); }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void dgvAjuste_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvAjuste.IsCurrentCellDirty) dgvAjuste.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void dgvAjuste_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _filas.Count) return;
            FilaAjusteAnual f = _filas[e.RowIndex];
            if (!f.Aplica) e.CellStyle.ForeColor = Color.Gray;
            else if (f.Aplicado) e.CellStyle.ForeColor = Color.FromArgb(0, 110, 70);
            else if (e.ColumnIndex == colACargo.Index && f.ACargo > 0m) e.CellStyle.ForeColor = Color.FromArgb(185, 28, 28);
            else if (e.ColumnIndex == colAFavor.Index && f.AFavor > 0m) e.CellStyle.ForeColor = Color.FromArgb(0, 110, 70);
        }
    }
}
