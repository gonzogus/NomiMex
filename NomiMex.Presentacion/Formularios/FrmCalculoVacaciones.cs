using NomiMex.Entidades.Constantes;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using NomiMex.Entidades.Procesos;
using NomiMex.Entidades.Vistas;
using NomiMex.Negocio;

namespace NomiMex.Presentacion.Formularios
{
    /// <summary>
    /// Registro de vacaciones y envío de la prima vacacional a nómina. La pantalla no calcula: los importes vienen de
    /// PrestacionesBLL, que evalúa las fórmulas del catálogo. Permite enviar la prima a un periodo abierto o crear un
    /// periodo extraordinario.
    /// </summary>
    public partial class FrmCalculoVacaciones : Form
    {
        private const string Titulo = "Vacaciones";

        private readonly PrestacionesBLL _prestacionesBll = new PrestacionesBLL();
        private readonly PeriodoBLL _periodoBll = new PeriodoBLL();
        private readonly int? _empleadoInicial;

        private bool _cargando;
        private decimal _diasDisponibles;
        private ResultadoCalculoVacaciones _calculo;
        private int _empresaId;

        public FrmCalculoVacaciones() : this(null)
        {
        }

        /// <summary>Abre la pantalla con el trabajador indicado ya seleccionado (si está activo).</summary>
        public FrmCalculoVacaciones(int? empleadoId)
        {
            InitializeComponent();
            Icon = Marca.Icono;
            _empleadoInicial = empleadoId.HasValue && empleadoId.Value > 0 ? empleadoId : null;
        }

        private void FrmCalculoVacaciones_Load(object sender, EventArgs e)
        {
            // La ventana no rebasa el escritorio en pantallas pequeñas
            Rectangle escritorio = Screen.FromControl(this).WorkingArea;
            Size = new Size(Math.Min(Width, escritorio.Width - 40), Math.Min(Height, escritorio.Height - 40));
            CenterToParent();

            CargarEmpresaActual();
        }

        private void dgvDesglose_CellToolTipTextNeeded(object sender, DataGridViewCellToolTipTextNeededEventArgs e)
        {
            FilaDesglose fila = e.RowIndex >= 0 ? dgvDesglose.Rows[e.RowIndex].DataBoundItem as FilaDesglose : null;
            if (fila != null)
                e.ToolTipText = fila.Formula.Length > 0 ? "Fórmula del catálogo: " + fila.Formula : "Dato de la captura o del trabajador";
        }

        #region Empresa, trabajador y periodos

        private void CargarEmpresaActual()
        {
            int? empleado = _empleadoInicial;
            try
            {
                _empresaId = SesionActual.ExigirEmpresaSeleccionada();
                new PrerrequisitosNomina().ExigirEmpresaActiva(_empresaId);
                lblEmpresaActual.Text = SesionActual.NombreEmpresa;
                if (empleado.HasValue)
                    SesionActual.ExigirEmpresa(_prestacionesBll.ObtenerEmpresaDeEmpleado(empleado.Value));
            }
            catch (Exception ex)
            {
                Enabled = false;
                Mensajes.Mostrar(ex, Titulo);
                return;
            }
            CargarDatosDeEmpresa(empleado);
        }

        private void CargarDatosDeEmpresa(int? seleccionarEmpleado)
        {
            int empresaId = EmpresaSeleccionada();
            try
            {
                _cargando = true;
                List<ItemCatalogo> empleados = empresaId > 0 ? _prestacionesBll.ObtenerEmpleadosActivos(empresaId) : new List<ItemCatalogo>();
                AyudaCombos.CargarCatalogo(cmbEmpleado, empleados);
                if (seleccionarEmpleado.HasValue)
                {
                    AyudaCombos.SeleccionarId(cmbEmpleado, seleccionarEmpleado);
                }
                CargarPeriodos(empresaId, null);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, Titulo);
            }
            finally
            {
                _cargando = false;
            }
            CargarEmpleado();
        }

        private void CargarPeriodos(int empresaId, int? seleccionar)
        {
            List<ItemCatalogo> periodos = empresaId > 0 ? _prestacionesBll.ObtenerPeriodosAbiertos(empresaId) : new List<ItemCatalogo>();
            AyudaCombos.CargarCatalogo(cmbPeriodoDestino, periodos);
            if (seleccionar.HasValue)
            {
                AyudaCombos.SeleccionarId(cmbPeriodoDestino, seleccionar);
            }
        }

        // Datos del trabajador, su saldo de vacaciones y las primas que ya tiene enviadas
        private void CargarEmpleado()
        {
            int empleadoId = EmpleadoSeleccionado();
            _diasDisponibles = 0m;
            var saldos = new List<VacacionesSaldoItem>();
            var enviadas = new List<VacacionesEnviadasItem>();
            string datos = "Seleccione al trabajador que tomará vacaciones.";

            if (empleadoId > 0)
            {
                try
                {
                    var laborales = _prestacionesBll.ObtenerDatosLaboralesEmpleado(empleadoId);
                    saldos = _prestacionesBll.ListarSaldosVacaciones(empleadoId);
                    enviadas = _prestacionesBll.ListarVacacionesEnviadas(empleadoId);
                    _diasDisponibles = saldos.Sum(s => s.DiasDisponibles);

                    int anios = AniosCumplidos(laborales.FechaIngreso, DateTime.Today);
                    datos = string.Format("Ingreso: {0:dd/MM/yyyy}   ·   Antigüedad: {1} año(s)   ·   Próximo aniversario: {2:dd/MM/yyyy}   ·   " +
                                          "Salario diario: {3:C2}   ·   Puesto: {4}",
                                          laborales.FechaIngreso, anios, laborales.FechaIngreso.AddYears(anios + 1), laborales.SalarioDiario,
                                          laborales.Puesto);
                }
                catch (Exception ex)
                {
                    saldos = new List<VacacionesSaldoItem>();
                    enviadas = new List<VacacionesEnviadasItem>();
                    _diasDisponibles = 0m;
                    datos = "No se pudieron cargar los datos del trabajador.";
                    Mensajes.Mostrar(ex, Titulo);
                }
            }

            lblDatosEmpleado.Text = datos;
            dgvSaldos.DataSource = saldos;
            dgvEnviadas.DataSource = enviadas;
            dgvSaldos.ClearSelection();
            dgvEnviadas.ClearSelection();
            lblTotalDisponible.Text = "Días disponibles: " + _diasDisponibles.ToString("N2");

            // Por omisión un día; el máximo es el saldo del trabajador
            _cargando = true;
            nudDiasSolicitados.Maximum = Math.Max(_diasDisponibles, nudDiasSolicitados.Minimum);
            nudDiasSolicitados.Value = Math.Max(nudDiasSolicitados.Minimum, Math.Min(1m, nudDiasSolicitados.Maximum));
            _cargando = false;

            SincronizarFechaFin();
            Recalcular();
        }

        private int EmpresaSeleccionada()
        {
            SesionActual.ExigirEmpresa(_empresaId);
            return _empresaId;
        }

        private int EmpleadoSeleccionado()
        {
            return AyudaCombos.Id(cmbEmpleado) ?? 0;
        }

        private ItemCatalogo PeriodoSeleccionado()
        {
            ItemCatalogo item = cmbPeriodoDestino.SelectedItem as ItemCatalogo;
            return item != null && item.Id > 0 ? item : null;
        }

        private static bool EsExtraordinario(ItemCatalogo periodo)
        {
            return periodo != null && periodo.Clave == PrestacionesBLL.ClavePeriodoExtraordinario;
        }

        private static int AniosCumplidos(DateTime fechaIngreso, DateTime fecha)
        {
            if (fecha < fechaIngreso) return 0;
            int anios = fecha.Year - fechaIngreso.Year;
            return fechaIngreso.AddYears(anios) > fecha ? anios - 1 : anios;
        }

        // La fecha final se propone a partir de los días; el usuario puede ajustarla (por descansos o festivos intermedios)
        private void SincronizarFechaFin()
        {
            int diasEnteros = Math.Max(1, (int)Math.Ceiling(nudDiasSolicitados.Value));
            dtpFechaFin.Value = dtpFechaInicio.Value.Date.AddDays(diasEnteros - 1);
        }

        private void ActualizarAyudaDestino()
        {
            ItemCatalogo periodo = PeriodoSeleccionado();
            if (periodo == null)
            {
                lblAyudaDestino.Text = "Elija el periodo donde se pagará la prima vacacional. Para pagarla aparte de la nómina ordinaria use un " +
                                       "periodo extraordinario; si aún no existe, créelo con «+ Nuevo periodo extraordinario».";
            }
            else if (EsExtraordinario(periodo))
            {
                lblAyudaDestino.Text = "Periodo extraordinario: la prima vacacional se paga sola, sin sueldo ni descuentos, y se le retiene el ISR del " +
                                       "art. 174. El trabajador queda asignado al periodo; si es lo único que se le paga ahí, el ISR y el neto estimados son los de su recibo.";
            }
            else
            {
                lblAyudaDestino.Text = "Periodo ordinario: la prima vacacional se suma al recibo de sueldo de ese periodo y el ISR se calcula con todo " +
                                       "junto. Solo se admite si el trabajador tiene contrato de esa periodicidad.";
            }
        }

        private void cmbEmpleado_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_cargando) return;
            CargarEmpleado();
        }

        private void nudDiasSolicitados_ValueChanged(object sender, EventArgs e)
        {
            if (_cargando) return;
            SincronizarFechaFin();
            Recalcular();
        }

        private void dtpFechaInicio_ValueChanged(object sender, EventArgs e)
        {
            if (_cargando) return;
            SincronizarFechaFin();
            Recalcular();
        }

        // El periodo destino define la UMA y los parámetros con que se calcula, así que al cambiarlo se recalcula
        private void cmbPeriodoDestino_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_cargando) return;
            Recalcular();
        }

        private void btnNuevoPeriodo_Click(object sender, EventArgs e)
        {

            if (!Permisos.Verificar(ModuloSistema.Periodos, AccionSistema.Escribir, "Vacaciones")) return;
            int empresaId = EmpresaSeleccionada();
            if (empresaId <= 0)
            {
                Mensajes.Advertencia("Seleccione una empresa antes de crear el periodo extraordinario.", Titulo);
                return;
            }

            try
            {
                int anio = DateTime.Today.Year;
                int numero = _periodoBll.ObtenerSiguienteNumeroPeriodo99(empresaId, anio);
                using (var dlg = new FrmAgregarPeriodoEspecial(numero, anio, "Vacaciones / Prima vacacional"))
                {
                    if (dlg.ShowDialog(this) != DialogResult.OK)
                    {
                        return;
                    }
                    int periodoId = _periodoBll.CrearPeriodoExtraordinario(empresaId, anio, dlg.NumeroPeriodo, dlg.FechaInicio, dlg.FechaFin,
                                                                           dlg.FechaPago, dlg.DiasPeriodo);
                    _cargando = true;
                    CargarPeriodos(empresaId, periodoId);
                    _cargando = false;
                    Recalcular();
                }
            }
            catch (Exception ex)
            {
                _cargando = false;
                Mensajes.Mostrar(ex, Titulo);
            }
        }

        #endregion

        #region Cálculo

        // Pide el cálculo a la capa de negocio (fórmulas del catálogo) y lo muestra; los motivos por los que no se puede
        // calcular o registrar aparecen bajo el desglose, sin interrumpir la captura
        private void Recalcular()
        {
            _calculo = null;
            string aviso = null;
            int empleadoId = EmpleadoSeleccionado();
            ItemCatalogo periodo = PeriodoSeleccionado();

            if (empleadoId > 0)
            {
                try
                {
                    _calculo = _prestacionesBll.CalcularVacaciones(empleadoId, nudDiasSolicitados.Value, dtpFechaInicio.Value.Date,
                                                                   periodo == null ? (int?)null : periodo.Id);
                    if (_diasDisponibles <= 0m)
                    {
                        aviso = "El trabajador no tiene días de vacaciones disponibles; el cálculo es solo informativo.";
                    }
                    else if (_calculo.DiasSolicitados > _diasDisponibles)
                    {
                        aviso = "Los días a disfrutar superan los " + _diasDisponibles.ToString("0.##") + " disponibles; el cálculo es solo informativo.";
                    }
                }
                catch (ExcepcionNegocio ex)
                {
                    aviso = ex.Message;
                }
                catch (Exception ex)
                {
                    aviso = "No se pudo calcular la prima vacacional: " + ex.Message;
                }
            }

            var filas = new List<FilaDesglose>();
            if (_calculo != null)
            {
                filas.Add(new FilaDesglose("Salario diario", _calculo.SalarioDiario.ToString("C2"), string.Empty));
                filas.Add(new FilaDesglose("Días a disfrutar", _calculo.DiasSolicitados.ToString("N2"), string.Empty));
                filas.Add(new FilaDesglose("Sueldo de esos días (referencia)", _calculo.ImporteVacaciones.ToString("C2"), "VACACIONES_SUELDO"));
                filas.Add(new FilaDesglose("Porcentaje de prima", _calculo.PorcentajePrima.ToString("0.##") + " %", "PORCENTAJE_PRIMA_VACACIONAL"));
                filas.Add(new FilaDesglose("Prima vacacional (SAT 021)", _calculo.PrimaVacacionalTotal.ToString("C2"), "PRIMA_VACACIONAL"));
                filas.Add(new FilaDesglose("Exenta (tope " + _calculo.TopeExentoUMA.ToString("0.##") + " UMA)", _calculo.PrimaVacacionalExenta.ToString("C2"), "PRIMA_VACACIONAL_EXENTO"));
                filas.Add(new FilaDesglose("Gravada", _calculo.PrimaVacacionalGravada.ToString("C2"), "PRIMA_VACACIONAL_GRAVADO"));
                filas.Add(new FilaDesglose("ISR estimado", _calculo.IsrEstimado.ToString("C2"), "ISR"));
                filas.Add(new FilaDesglose("Neto estimado", _calculo.NetoEstimado.ToString("C2"), "PRIMA_VACACIONAL_NETO"));
            }
            dgvDesglose.DataSource = filas;
            dgvDesglose.ClearSelection();

            lblAviso.Text = aviso ?? string.Empty;
            lblAviso.Visible = aviso != null;

            lblTotalDias.Text = "Días de vacaciones: " + (_calculo == null ? 0m : _calculo.DiasSolicitados).ToString("N2");
            lblTotalPrima.Text = "Prima vacacional: " + (_calculo == null ? 0m : _calculo.PrimaVacacionalTotal).ToString("C2");
            lblTotalExento.Text = "Exenta: " + (_calculo == null ? 0m : _calculo.PrimaVacacionalExenta).ToString("C2");
            lblTotalGravado.Text = "Gravada: " + (_calculo == null ? 0m : _calculo.PrimaVacacionalGravada).ToString("C2");
            lblTotalIsr.Text = "ISR estimado: " + (_calculo == null ? 0m : _calculo.IsrEstimado).ToString("C2");
            lblTotalNeto.Text = "Neto estimado: " + (_calculo == null ? 0m : _calculo.NetoEstimado).ToString("C2");

            btnAplicarVacaciones.Enabled = periodo != null && _calculo != null && _calculo.PrimaVacacionalTotal > 0m &&
                                           _calculo.DiasSolicitados <= _diasDisponibles;
            ActualizarAyudaDestino();
        }

        #endregion

        #region Registro y envío a nómina

        private void btnAplicarVacaciones_Click(object sender, EventArgs e)
        {

            if (!Permisos.Verificar(ModuloSistema.Nomina, AccionSistema.Escribir, "Vacaciones")) return;
            ItemCatalogo empleado = cmbEmpleado.SelectedItem as ItemCatalogo;
            ItemCatalogo periodo = PeriodoSeleccionado();
            if (empleado == null || empleado.Id <= 0)
            {
                Mensajes.Advertencia("Seleccione al trabajador.", Titulo);
                return;
            }
            if (periodo == null)
            {
                Mensajes.Advertencia("Seleccione el periodo destino o cree un periodo extraordinario.", Titulo);
                return;
            }
            if (_calculo == null)
            {
                Mensajes.Advertencia("No hay un cálculo de prima vacacional para enviar.", Titulo);
                return;
            }
            if (dtpFechaFin.Value.Date < dtpFechaInicio.Value.Date)
            {
                Mensajes.Advertencia("La fecha final de las vacaciones no puede ser menor que la inicial.", Titulo);
                return;
            }

            List<VacacionesPeriodoItem> distribucion;
            try
            {
                distribucion = DistribuirVacaciones(empleado.Id, dtpFechaInicio.Value.Date, dtpFechaFin.Value.Date, _calculo.DiasSolicitados);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, Titulo);
                return;
            }
            if (distribucion == null) return;

            string detalle = EsExtraordinario(periodo)
                ? "Se pagará solo la prima, con un ISR estimado de " + _calculo.IsrEstimado.ToString("C2") + " y un neto de " +
                  _calculo.NetoEstimado.ToString("C2") + "."
                : "Se sumará al recibo de sueldo del periodo; el ISR se calculará con todo junto.";
            if (!Mensajes.Confirmar(
                "Se registrarán " + _calculo.DiasSolicitados.ToString("0.##") + " día(s) de vacaciones de " + empleado.Texto + ", del " +
                dtpFechaInicio.Value.ToString("dd/MM/yyyy") + " al " + dtpFechaFin.Value.ToString("dd/MM/yyyy") + ", y su prima vacacional por " +
                _calculo.PrimaVacacionalTotal.ToString("C2") + " se enviará al periodo:\n\n" + periodo.Texto + "\n\n" + detalle +
                "\n\nLos días se descuentan del saldo del trabajador. ¿Desea continuar?", Titulo))
            {
                return;
            }

            Cursor = Cursors.WaitCursor;
            try
            {
                ResultadoCalculoVacaciones enviado = _prestacionesBll.RegistrarGoceVacaciones(
                    empleado.Id, periodo.Id, nudDiasSolicitados.Value, dtpFechaInicio.Value.Date, dtpFechaFin.Value.Date,
                    txtObservaciones.Text.Trim(), distribucion);

                txtObservaciones.Clear();
                CargarEmpleado();
                Mensajes.Informacion(
                    "Vacaciones registradas: se descontaron " + enviado.DiasSolicitados.ToString("0.##") + " día(s) del saldo y la prima vacacional por " +
                    enviado.PrimaVacacionalTotal.ToString("C2") + " quedó en el periodo " + periodo.Texto + ".\n\nRevísela en Cálculo de nómina, en ese periodo.",
                    Titulo);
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

        private List<VacacionesPeriodoItem> DistribuirVacaciones(int empleadoId, DateTime inicio, DateTime fin, decimal dias)
        {
            List<VacacionesPeriodoItem> periodos = _prestacionesBll.ListarPeriodosVacaciones(empleadoId, inicio, fin);
            if (periodos.Count == 0)
                throw new ExcepcionNegocio("No hay periodos ordinarios abiertos del trabajador que coincidan con las fechas de vacaciones.");

            using (var dialogo = new FrmDistribuirVacaciones(periodos, dias))
                return dialogo.ShowDialog(this) == DialogResult.OK ? dialogo.Distribucion : null;
        }

        private void btnDistribuirRegistradas_Click(object sender, EventArgs e)
        {
            if (!Permisos.Verificar(ModuloSistema.Nomina, AccionSistema.Escribir, "Vacaciones")) return;
            VacacionesEnviadasItem item = dgvEnviadas.SelectedRows.Count == 0
                ? null : dgvEnviadas.SelectedRows[0].DataBoundItem as VacacionesEnviadasItem;
            int empleadoId = EmpleadoSeleccionado();
            if (item == null || empleadoId <= 0)
            {
                Mensajes.Advertencia("Seleccione una prima vacacional registrada.", Titulo);
                return;
            }
            string obs = item.Observaciones ?? string.Empty;
            DateTime inicio, fin;
            if (!obs.StartsWith("Vacaciones del ", StringComparison.Ordinal) || obs.Length < 39 ||
                !DateTime.TryParseExact(obs.Substring(15, 10), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out inicio) ||
                !DateTime.TryParseExact(obs.Substring(29, 10), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out fin))
            {
                Mensajes.Advertencia("La incidencia no contiene el rango de vacaciones registrado por el módulo.", Titulo);
                return;
            }
            try
            {
                List<VacacionesPeriodoItem> distribucion = DistribuirVacaciones(empleadoId, inicio, fin, item.Dias);
                if (distribucion == null) return;
                if (!Mensajes.Confirmar("Se distribuirán " + item.Dias.ToString("0.##") +
                    " días ya registrados entre periodos ordinarios. No se volverá a descontar el saldo ni se enviará otra prima. ¿Desea continuar?", Titulo))
                    return;
                _prestacionesBll.DistribuirVacacionesRegistradas(empleadoId, item.IncidenciaId, item.Dias, inicio, fin, distribucion);
                Mensajes.Informacion("La distribución quedó registrada. Recalcule los periodos ordinarios abiertos.", Titulo);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, Titulo);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        #endregion

        private sealed class FilaDesglose
        {
            public FilaDesglose(string concepto, string valor, string formula)
            {
                Concepto = concepto;
                Valor = valor;
                Formula = formula;
            }

            public string Concepto { get; }
            public string Valor { get; }
            public string Formula { get; }
        }
    }
}
