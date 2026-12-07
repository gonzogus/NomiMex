using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Procesos;
using NomiMex.Negocio;

namespace NomiMex.Presentacion.Formularios
{
    /// <summary>
    /// Baja del trabajador con su finiquito o liquidación. La pantalla no calcula: PrestacionesBLL evalúa las fórmulas
    /// FINIQUITO_* con la política empresarial vigente y registra baja, finiquito y detalle en una sola transacción.
    /// </summary>
    public partial class FrmFiniquito : Form
    {
        private const string Titulo = "Baja y finiquito";

        private readonly PrestacionesBLL _prestacionesBll = new PrestacionesBLL();
        private readonly int _empleadoId;
        private readonly bool _empleadoActivo;
        private ResultadoCalculoFiniquito _calculo;
        private bool _cargando;

        /// <summary>Indica si se registró una baja; el catálogo de empleados debe recargarse.</summary>
        public bool BajaRegistrada { get; private set; }

        public FrmFiniquito(int empleadoId, string nombreEmpleado, bool empleadoActivo)
        {
            InitializeComponent();
            Icon = Marca.Icono;
            _empleadoId = empleadoId;
            _empleadoActivo = empleadoActivo;
            lblEmpleadoNombre.Text = nombreEmpleado;
        }

        private void FrmFiniquito_Load(object sender, EventArgs e)
        {
            Rectangle escritorio = Screen.FromControl(this).WorkingArea;
            Size = new Size(Math.Min(Width, escritorio.Width - 40), Math.Min(Height, escritorio.Height - 40));
            CenterToParent();

            _cargando = true;
            AyudaCombos.CargarTextos(cmbTipoBaja, TipoBaja.Todos, false);
            AyudaCombos.SeleccionarTexto(cmbTipoBaja, TipoBaja.Voluntaria);
            dtpFechaBaja.MaxDate = DateTime.Today;
            dtpFechaBaja.Value = DateTime.Today;
            _cargando = false;
            ActualizarIndemnizacion();

            if (!_empleadoActivo)
            {
                grpCaptura.Enabled = false;
                tabResultados.SelectedTab = tabHistorial;
            }
            CargarHistorial();
            if (!_empleadoActivo)
            {
                // Empleado ya dado de baja: se permite generar o revisar su movimiento IMSS con la última fecha de baja
                FiniquitoListado ultimo = (dgvHistorial.DataSource as List<FiniquitoListado>)?.OrderByDescending(f => f.FechaBaja).FirstOrDefault();
                _fechaBajaImss = ultimo?.FechaBaja;
            }
            ActualizarPasos();
        }

        private DateTime? _fechaBajaImss;

        private void ActualizarPasos()
        {
            int actual = _fechaBajaImss.HasValue ? 4 : _calculo == null ? 1 : 3;
            MarcarPaso(lblPaso1, 1, actual);
            MarcarPaso(lblPaso2, 2, actual);
            MarcarPaso(lblPaso3, 3, actual);
            MarcarPaso(lblPaso4, 4, actual);
            btnMovimientoImss.Enabled = _fechaBajaImss.HasValue;
        }

        private static void MarcarPaso(Label paso, int numero, int actual)
        {
            bool hecho = numero < actual;
            bool vigente = numero == actual;
            paso.BackColor = vigente ? Color.FromArgb(15, 44, 89) : hecho ? Color.FromArgb(220, 242, 233) : Color.FromArgb(244, 246, 249);
            paso.ForeColor = vigente ? Color.White : hecho ? Color.FromArgb(0, 135, 90) : Color.DimGray;
            string texto = paso.Text.TrimStart('✓', ' ');
            paso.Text = hecho ? "✓ " + texto : texto;
        }

        private void btnMovimientoImss_Click(object sender, EventArgs e)
        {
            if (!_fechaBajaImss.HasValue) return;
            try
            {
                using (FrmMovimientosImss frm = new FrmMovimientosImss(_fechaBajaImss.Value, _empleadoId))
                    frm.ShowDialog(this);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, Titulo);
            }
        }

        #region Cálculo y registro

        private void cmbTipoBaja_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarIndemnizacion();
            Captura_Changed(sender, e);
        }

        // Los 20 días por año solo proceden en despido injustificado; en rescisión imputable al patrón son obligatorios
        private void ActualizarIndemnizacion()
        {
            string tipo = AyudaCombos.Texto(cmbTipoBaja);
            bool rescision = tipo == TipoBaja.RescisionPatron;
            chkIndemniza20.Enabled = tipo == TipoBaja.Injustificada;
            if (rescision) chkIndemniza20.Checked = true;
            else if (!chkIndemniza20.Enabled) chkIndemniza20.Checked = false;
        }

        private void Captura_Changed(object sender, EventArgs e)
        {
            if (_cargando || _calculo == null) return;
            // Cualquier cambio invalida la vista previa: debe recalcularse antes de registrar
            _calculo = null;
            MostrarCalculo(null);
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                _calculo = _prestacionesBll.CalcularFiniquito(_empleadoId, dtpFechaBaja.Value.Date, AyudaCombos.Texto(cmbTipoBaja),
                    nudDiasPendientes.Value, chkIndemniza20.Checked, chkDescontarFaltas.Checked);
                MostrarCalculo(_calculo);
                tabResultados.SelectedTab = tabCalculo;
            }
            catch (Exception ex)
            {
                _calculo = null;
                MostrarCalculo(null);
                Mensajes.Mostrar(ex, Titulo);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void MostrarCalculo(ResultadoCalculoFiniquito calculo)
        {
            dgvDetalle.DataSource = calculo == null ? null : calculo.Detalle.ToList();
            lstAdvertencias.Items.Clear();
            if (calculo != null)
                foreach (string advertencia in calculo.Advertencias) lstAdvertencias.Items.Add(advertencia);

            lblAntiguedad.Text = "Antigüedad: " + (calculo == null ? "—" : calculo.AniosServicio.ToString("N4") + " años");
            lblTotalBruto.Text = "Total bruto: " + Moneda(calculo, c => c.TotalBruto);
            lblTotalExentoGravado.Text = "Exento: " + Moneda(calculo, c => c.TotalExento) +
                                         " · Gravado: " + Moneda(calculo, c => c.TotalGravado);
            lblTotalIsr.Text = "ISR: " + Moneda(calculo, c => c.IsrTotal) + " (ordinario " + Moneda(calculo, c => c.IsrOrdinario) +
                               ", separación " + Moneda(calculo, c => c.IsrSeparacion) + ")";
            lblTotalNeto.Text = "Neto a pagar: " + Moneda(calculo, c => c.TotalNeto);
            btnRegistrar.Enabled = calculo != null && _empleadoActivo;
            ActualizarPasos();
        }

        private static string Moneda(ResultadoCalculoFiniquito calculo, Func<ResultadoCalculoFiniquito, decimal> valor)
        {
            return (calculo == null ? 0m : valor(calculo)).ToString("C2");
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (_calculo == null) return;
            if (!Mensajes.ConfirmarAccionCritica("Se registrará la baja " + _calculo.TipoBaja + " al " + _calculo.FechaBaja.ToString("dd/MM/yyyy") +
                                    " con un neto de " + _calculo.TotalNeto.ToString("C2") + ".\n\nEl empleado pasará a BAJA, su contrato " +
                                    "se cerrará y su crédito INFONAVIT se suspenderá. ¿Desea continuar?", Titulo))
                return;
            try
            {
                Cursor = Cursors.WaitCursor;
                _prestacionesBll.RegistrarFiniquito(_calculo, txtObservaciones.Text.Trim());
                BajaRegistrada = true;
                _fechaBajaImss = _calculo.FechaBaja;
                grpCaptura.Enabled = false;
                btnRegistrar.Enabled = false;
                CargarHistorial();
                tabResultados.SelectedTab = tabHistorial;
                ActualizarPasos();
                if (Mensajes.Confirmar("La baja y el finiquito se registraron correctamente.\n\n" +
                                       "¿Desea generar ahora el movimiento de baja IMSS (IDSE) del empleado?", Titulo))
                    btnMovimientoImss_Click(sender, e);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, Titulo);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        #endregion

        #region Historial

        private void CargarHistorial()
        {
            try
            {
                List<FiniquitoListado> finiquitos = _prestacionesBll.ListarFiniquitos(_empleadoId);
                dgvHistorial.DataSource = finiquitos;
                if (finiquitos.Count == 0) dgvHistorialDetalle.DataSource = null;
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, Titulo);
            }
            ActualizarAccionesHistorial();
        }

        private FiniquitoListado FiniquitoSeleccionado()
        {
            return dgvHistorial.CurrentRow == null ? null : dgvHistorial.CurrentRow.DataBoundItem as FiniquitoListado;
        }

        private void dgvHistorial_SelectionChanged(object sender, EventArgs e)
        {
            FiniquitoListado fila = FiniquitoSeleccionado();
            try
            {
                dgvHistorialDetalle.DataSource = fila == null ? null : _prestacionesBll.ListarDetalleFiniquito(fila.FiniquitoId);
            }
            catch (Exception ex)
            {
                dgvHistorialDetalle.DataSource = null;
                Mensajes.Mostrar(ex, Titulo);
            }
            ActualizarAccionesHistorial();
        }

        private void ActualizarAccionesHistorial()
        {
            FiniquitoListado fila = FiniquitoSeleccionado();
            bool puede = ControlAcceso.Puede(ModuloSistema.Empleados, AccionSistema.Autorizar);
            btnMarcarRevisado.Enabled = puede && fila != null && fila.Estatus == EstatusFiniquito.Calculado;
            btnMarcarPagado.Enabled = puede && fila != null && fila.Estatus == EstatusFiniquito.Revisado;
        }

        private void btnMarcarRevisado_Click(object sender, EventArgs e)
        {
            CambiarEstatus(EstatusFiniquito.Revisado);
        }

        private void btnMarcarPagado_Click(object sender, EventArgs e)
        {
            CambiarEstatus(EstatusFiniquito.Pagado);
        }

        private void CambiarEstatus(string nuevoEstatus)
        {
            FiniquitoListado fila = FiniquitoSeleccionado();
            if (fila == null) return;
            if (!Mensajes.Confirmar("¿Marcar el finiquito como " + nuevoEstatus + "?", Titulo)) return;
            try
            {
                _prestacionesBll.CambiarEstatusFiniquito(fila.FiniquitoId, nuevoEstatus);
                CargarHistorial();
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, Titulo);
            }
        }

        #endregion
    }
}
