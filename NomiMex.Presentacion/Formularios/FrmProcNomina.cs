using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Vistas;
using NomiMex.Negocio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace NomiMex.Presentacion.Formularios
{
    /// <summary>
    /// Proceso de nómina por trabajador. Izquierda: empresa activa, periodicidad, periodos del ejercicio, datos del periodo en cálculo
    /// y trabajadores del periodo. Derecha: pre-recibo tradicional del trabajador seleccionado con captura de incidencias,
    /// notas de impresión y totales. Todo cálculo y acceso a datos vive en NomiMex.Negocio.
    /// </summary>
    public partial class FrmProcNomina : Form
    {
        private const string Titulo = "Proceso de nómina";

        private readonly EmpresaBLL _empresaBll = new EmpresaBLL();
        private readonly PeriodoBLL _periodoBll = new PeriodoBLL();
        private readonly PreNominaBLL _preNominaBll = new PreNominaBLL();
        private readonly ConceptoIncidenciaBLL _conceptoBll = new ConceptoIncidenciaBLL();
        private readonly NominaBLL _nominaBll = new NominaBLL();
        private readonly PrerrequisitosNomina _prerrequisitos = new PrerrequisitosNomina();

        private int _empresaId;
        private List<PeriodoResumen> _periodos = new List<PeriodoResumen>();
        private List<PreReciboDTO> _preRecibos = new List<PreReciboDTO>();
        private PeriodoResumen _periodoActual;
        private PreReciboDTO _preActual;
        private string _avisoDeteccion = string.Empty;
        private bool _cargando;
        private List<ReciboImpresion> _recibosParaImprimir = new List<ReciboImpresion>();
        private int _indiceImpresion = 0;

        internal PeriodoResumen PeriodoSeleccionadoParaReporte { get { return _periodoActual; } }

        public FrmProcNomina()
        {
            InitializeComponent();
            Icon = Marca.Icono;
            ActualizarVisibilidadImpuestos();
        }

        private void FrmProcNomina_Load(object sender, EventArgs e)
        {
            bool anterior = _cargando;
            try
            {
                _empresaId = SesionActual.ExigirEmpresaSeleccionada();
                _prerrequisitos.ExigirEmpresaActiva(_empresaId);

                _cargando = true;
                AyudaCombos.CargarCatalogo(cmbPeriodicidad, new List<ItemCatalogo>());

                _cargando = anterior;

                MostrarEmpresa();
                ActualizarPeriodicidades();
            }
            catch (Exception ex)
            {
                _cargando = anterior;
                Enabled = false;
                Mensajes.Mostrar(ex, Titulo);
            }
        }

        #region Empresa, periodicidad y periodos del ejercicio

        private void MostrarEmpresa()
        {
            lblEmpresaActual.Text = SesionActual.NombreEmpresa;
            lblRFC.Text = SesionActual.RFCEmpresa;
            lblRegistroPatronal.Text = SesionActual.RegistroPatronalEmpresa;
        }

        // Solo se ofrecen las periodicidades asignadas a la empresa
        private void ActualizarPeriodicidades()
        {
            int empresaId = _empresaId;
            List<ItemCatalogo> periodicidades = _empresaBll.ListarPeriodicidadesItems(empresaId);

            bool anterior = _cargando;
            _cargando = true;
            AyudaCombos.CargarCatalogo(cmbPeriodicidad, periodicidades);
            if (periodicidades.Count > 0 && cmbPeriodicidad.Items.Count > 0)
            {
                cmbPeriodicidad.SelectedIndex = cmbPeriodicidad.Items.Count > 1 ? 1 : 0;
            }
            _cargando = anterior;

            if (empresaId > 0 && periodicidades.Count == 0)
            {
                MostrarSinPeriodo("La empresa no tiene periodicidades de pago asignadas. Edite la empresa en el Catálogo de empresas y asigne al menos una.", true);
                return;
            }
            DetectarPeriodo();
        }

        // Posiciona el periodo vigente a la fecha de proceso (o el abierto más cercano) y lista el ejercicio fiscal completo
        private void DetectarPeriodo()
        {
            int empresaId = _empresaId;
            int tipoPeriodoId = AyudaCombos.Id(cmbPeriodicidad) ?? 0;
            if (empresaId <= 0 || tipoPeriodoId <= 0)
            {
                MostrarSinPeriodo("Seleccione la periodicidad de pago de la empresa.", false);
                return;
            }

            DeteccionPeriodo deteccion = _periodoBll.DetectarPeriodo(empresaId, tipoPeriodoId, DateTime.Today);
            _avisoDeteccion = deteccion.Mensaje;
            if (deteccion.AnterioresPendientes > 0 && deteccion.Periodo != null)
            {
                _avisoDeteccion += " Hay " + deteccion.AnterioresPendientes + " periodo(s) anterior(es) sin procesar; puede elegirlos en la lista.";
            }

            if (deteccion.Periodo == null)
            {
                MostrarSinPeriodo(_avisoDeteccion, true);
                return;
            }

            lblAvisoPeriodo.ForeColor = deteccion.EsVigente ? Color.FromArgb(22, 101, 52) : Color.FromArgb(180, 83, 9);
            CargarPeriodos(deteccion.Periodo);
        }

        private void CargarPeriodos(PeriodoResumen seleccionar)
        {
            int empresaId = _empresaId;
            int tipoPeriodoId = AyudaCombos.Id(cmbPeriodicidad) ?? 0;
            _periodos = _periodoBll.ListarPorEmpresaTipo(empresaId, tipoPeriodoId, seleccionar.Anio);

            bool anterior = _cargando;
            _cargando = true;
            dgvPeriodosFiscal.DataSource = _periodos;
            dgvPeriodosFiscal.ClearSelection();
            int indice = _periodos.FindIndex(p => p.PeriodoId == seleccionar.PeriodoId);
            if (indice >= 0 && indice < dgvPeriodosFiscal.Rows.Count)
            {
                dgvPeriodosFiscal.Rows[indice].Selected = true;
                DataGridViewCell primeraVisible = dgvPeriodosFiscal.Rows[indice].Cells.Cast<DataGridViewCell>().FirstOrDefault(c => c.Visible);
                if (primeraVisible != null)
                {
                    dgvPeriodosFiscal.CurrentCell = primeraVisible;
                }
            }
            _cargando = anterior;

            CargarPeriodoSeleccionado(null);
        }

        private void MostrarSinPeriodo(string mensaje, bool esAlerta)
        {
            bool anterior = _cargando;
            _cargando = true;
            _periodos = new List<PeriodoResumen>();
            dgvPeriodosFiscal.DataSource = _periodos;
            _cargando = anterior;

            _periodoActual = null;
            lblAvisoPeriodo.ForeColor = esAlerta ? Color.FromArgb(185, 28, 28) : Color.FromArgb(100, 116, 139);
            lblAvisoPeriodo.Text = mensaje;
            MostrarPeriodo(null);
            MostrarTrabajadores(new List<PreReciboDTO>(), null);
        }

        // Muestra el periodo seleccionado en la lista y carga los pre-recibos de sus trabajadores
        private void CargarPeriodoSeleccionado(int? empleadoId)
        {
            DataGridViewRow fila = dgvPeriodosFiscal.SelectedRows.Count > 0 ? dgvPeriodosFiscal.SelectedRows[0] : dgvPeriodosFiscal.CurrentRow;
            _periodoActual = fila == null ? null : fila.DataBoundItem as PeriodoResumen;
            if (_periodoActual == null)
            {
                MostrarSinPeriodo("No hay un periodo seleccionado.", false);
                return;
            }
            SesionActual.ExigirEmpresa(_periodoActual.EmpresaId);

            // Asegura tener el detalle actualizado del periodo (incluyendo sus días festivos configurados)
            PeriodoResumen detallePeriodo = _periodoBll.ObtenerPorId(_periodoActual.PeriodoId);
            if (detallePeriodo != null)
            {
                _periodoActual = detallePeriodo;
                int idx = _periodos.FindIndex(p => p.PeriodoId == _periodoActual.PeriodoId);
                if (idx >= 0)
                {
                    _periodos[idx] = _periodoActual;
                }
            }

            MostrarPeriodo(_periodoActual);
            List<PreReciboDTO> preRecibos;
            int festivosPrecargados;
            try
            {
                preRecibos = ObtenerPreRecibosConFestivos(_periodoActual, false);
                festivosPrecargados = _periodoActual.EstaAbierto ? _nominaBll.ContarFestivosPrecargados(_periodoActual.PeriodoId) : 0;
                RefrescarEstatusPeriodo();
            }
            catch (ExcepcionNegocio ex)
            {
                if (ex.EsErrorTecnico)
                {
                    throw;
                }
                preRecibos = new List<PreReciboDTO>();
                lblAvisoPeriodo.ForeColor = Color.FromArgb(185, 28, 28);
                lblAvisoPeriodo.Text = ex.Message;
                MostrarTrabajadores(preRecibos, null);
                return;
            }

            string infoFestivos = _periodoActual.Festivos != null && _periodoActual.Festivos.Count > 0
                ? " (" + _periodoActual.Festivos.Count + " día(s) festivo(s) registrado(s); capture solo los realmente laborados)."
                : string.Empty;

            lblAvisoPeriodo.ForeColor = festivosPrecargados > 0 ? Color.FromArgb(185, 28, 28) :
                _periodoActual.EstaAbierto ? Color.FromArgb(100, 116, 139) : Color.FromArgb(180, 83, 9);
            lblAvisoPeriodo.Text = festivosPrecargados > 0
                ? "Revise " + festivosPrecargados + " festivo(s) precargado(s): no se confirmó si fueron laborados."
                : _periodoActual.EstaAbierto ? _avisoDeteccion + infoFestivos
                : "El periodo está " + _periodoActual.Estatus + ": sus recibos se muestran en modo de solo lectura.";
            MostrarTrabajadores(preRecibos, empleadoId);
        }

        /// <summary>
        /// Obtiene la prenómina y conserva las notas en edición al recalcular los recibos.
        /// </summary>
        private List<PreReciboDTO> ObtenerPreRecibosConFestivos(PeriodoResumen periodo, bool forzarRecalculoTotal)
        {
            List<PreReciboDTO> lista = _preNominaBll.ListarPreRecibos(periodo.PeriodoId);
            if (!periodo.EstaAbierto || lista.Count == 0)
            {
                return lista;
            }

            bool tieneFestivos = periodo.Festivos != null && periodo.Festivos.Count > 0;
            if (!forzarRecalculoTotal && !tieneFestivos)
            {
                return lista;
            }

            Dictionary<int, string> notasPrevias = _preRecibos
                .Where(p => p.Notas != null)
                .ToDictionary(p => p.EmpleadoId, p => p.Notas);

            List<PreReciboDTO> recalculados = new List<PreReciboDTO>(lista.Count);
            foreach (PreReciboDTO item in lista)
            {
                string nota = notasPrevias.ContainsKey(item.EmpleadoId) ? notasPrevias[item.EmpleadoId] : item.Notas;
                PreReciboDTO actualizado = _preNominaBll.ObtenerPreRecibo(periodo.PeriodoId, item.EmpleadoId, nota);
                recalculados.Add(actualizado);
            }

            return recalculados;
        }

        // Datos del periodo en cálculo (solo lectura)
        private void MostrarPeriodo(PeriodoResumen periodo)
        {
            // En un periodo ordinario los trabajadores salen del contrato; solo a uno especial (99) se le asignan a mano
            btnAgregarEmpleadoPeriodo.Visible = periodo != null && periodo.EsEspecial;
            if (periodo == null)
            {
                txtNumeroPeriodo.Clear();
                txtEjercicio.Clear();
                txtFechaInicio.Clear();
                txtFechaFin.Clear();
                txtFechaPago.Clear();
                txtEstatusPeriodo.Clear();
                txtDiaDescanso.Clear();
                txtFestivos.Clear();
                chkCalculaSeptimo.Checked = false;
                return;
            }

            txtNumeroPeriodo.Text = periodo.NumeroPeriodo.ToString();
            txtEjercicio.Text = periodo.Anio.ToString();
            txtFechaInicio.Text = periodo.FechaInicio.ToString("dd/MM/yyyy");
            txtFechaFin.Text = periodo.FechaFin.ToString("dd/MM/yyyy");
            txtFechaPago.Text = periodo.FechaPago.ToString("dd/MM/yyyy");
            txtEstatusPeriodo.Text = periodo.EstatusGeneral;
            txtDiaDescanso.Text = periodo.DiaDescansoTexto;
            chkCalculaSeptimo.Checked = periodo.CalculaSeptimoDia;
            txtFestivos.Text = periodo.Festivos == null || periodo.Festivos.Count == 0
                ? "Sin días festivos en el periodo"
                : string.Join(Environment.NewLine, periodo.Festivos.Select(f => f.Fecha.ToString("dd/MM/yyyy") + " - " + f.Descripcion));
        }

        // Vuelve a leer el ejercicio y el periodo conservando la selección (estatus, totales y trabajadores)
        private void RecargarPeriodoActual()
        {
            if (_periodoActual == null)
            {
                return;
            }

            int periodoId = _periodoActual.PeriodoId;
            PeriodoResumen actualizado = _periodoBll.ObtenerPorId(periodoId);
            int? empleadoId = _preActual == null ? (int?)null : _preActual.EmpleadoId;
            CargarPeriodos(actualizado);
            if (empleadoId.HasValue && _preRecibos.Any(p => p.EmpleadoId == empleadoId.Value))
            {
                SeleccionarTrabajador(empleadoId.Value);
            }
        }

        // Refleja en la lista el cambio de estatus del periodo (p. ej. CREADO pasa a PRENOMINA al capturar una incidencia)
        private void RefrescarEstatusPeriodo()
        {
            if (_periodoActual == null)
            {
                return;
            }

            PeriodoResumen reciente = _periodoBll.ObtenerPorId(_periodoActual.PeriodoId);
            if (reciente != null)
            {
                _periodoActual.Estatus = reciente.Estatus;
                txtEstatusPeriodo.Text = _periodoActual.EstatusGeneral;
                dgvPeriodosFiscal.Invalidate();
                ActualizarFlujo(_periodoActual.Estatus);
            }
        }

        #endregion

        #region Trabajadores del periodo

        private void MostrarTrabajadores(List<PreReciboDTO> preRecibos, int? empleadoId)
        {
            _preRecibos = preRecibos ?? new List<PreReciboDTO>();

            bool anterior = _cargando;
            _cargando = true;
            bsEmpleadosPeriodo.DataSource = null;
            bsEmpleadosPeriodo.DataSource = _preRecibos;
            dgvEmpleadosPeriodo.ClearSelection();
            _cargando = anterior;

            int conAlertas = _preRecibos.Count(p => p.NivelAlerta > 0);
            grpTrabajadores.Text = "Trabajadores del periodo en proceso (" + _preRecibos.Count + ")" +
                (conAlertas > 0 ? "  ·  " + conAlertas + " con alertas: revise la columna «!»" : string.Empty);
            if (_preRecibos.Count == 0)
            {
                MostrarPreRecibo(null);
                return;
            }

            int indice = empleadoId.HasValue ? _preRecibos.FindIndex(p => p.EmpleadoId == empleadoId.Value) : 0;
            SeleccionarTrabajador(_preRecibos[indice >= 0 ? indice : 0].EmpleadoId);
        }

        private void SeleccionarTrabajador(int empleadoId)
        {
            int indice = _preRecibos.FindIndex(p => p.EmpleadoId == empleadoId);
            if (indice < 0 || indice >= dgvEmpleadosPeriodo.Rows.Count)
            {
                return;
            }

            bool anterior = _cargando;
            _cargando = true;
            dgvEmpleadosPeriodo.ClearSelection();
            dgvEmpleadosPeriodo.Rows[indice].Selected = true;
            DataGridViewCell primeraVisible = dgvEmpleadosPeriodo.Rows[indice].Cells.Cast<DataGridViewCell>().FirstOrDefault(c => c.Visible);
            if (primeraVisible != null)
            {
                dgvEmpleadosPeriodo.CurrentCell = primeraVisible;
            }
            _cargando = anterior;

            RefrescarTrabajadorSeleccionado();
        }

        private PreReciboDTO TrabajadorSeleccionado()
        {
            DataGridViewRow fila = dgvEmpleadosPeriodo.SelectedRows.Count > 0 ? dgvEmpleadosPeriodo.SelectedRows[0] : dgvEmpleadosPeriodo.CurrentRow;
            return fila == null ? null : fila.DataBoundItem as PreReciboDTO;
        }

        // Recalcula en Negocio el pre-recibo del trabajador seleccionado (conservando sus notas en edición) y lo muestra
        private void RefrescarTrabajadorSeleccionado()
        {
            PreReciboDTO seleccionado = TrabajadorSeleccionado();
            if (seleccionado == null || _periodoActual == null)
            {
                MostrarPreRecibo(null);
                return;
            }

            AplicarPreRecibo(_preNominaBll.ObtenerPreRecibo(_periodoActual.PeriodoId, seleccionado.EmpleadoId, seleccionado.Notas));
        }

        // Sustituye el pre-recibo en la lista (actualiza su fila) y lo muestra en la parte derecha
        private void AplicarPreRecibo(PreReciboDTO preRecibo)
        {
            if (preRecibo == null)
            {
                MostrarPreRecibo(null);
                return;
            }

            int indice = _preRecibos.FindIndex(p => p.EmpleadoId == preRecibo.EmpleadoId);
            if (indice >= 0)
            {
                bool anterior = _cargando;
                _cargando = true;
                _preRecibos[indice] = preRecibo;
                bsEmpleadosPeriodo.ResetItem(indice);
                _cargando = anterior;
            }
            MostrarPreRecibo(preRecibo);
        }

        private void dgvEmpleadosPeriodo_SelectionChanged(object sender, EventArgs e)
        {
            if (_cargando)
            {
                return;
            }

            try
            {
                RefrescarTrabajadorSeleccionado();
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, Titulo);
            }
        }

        private void dgvEmpleadosPeriodo_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _preRecibos.Count || e.Value == null)
            {
                return;
            }

            PreReciboDTO pre = _preRecibos[e.RowIndex];
            if (pre.NivelAlerta > 0)
            {
                dgvEmpleadosPeriodo.Rows[e.RowIndex].Cells[e.ColumnIndex].ToolTipText = pre.Alertas;
                if (e.ColumnIndex == colEmpAlerta.Index)
                {
                    e.CellStyle.ForeColor = pre.NivelAlerta == AnalizadorPrenomina.Critica ? Color.FromArgb(185, 28, 28) : Color.FromArgb(180, 83, 9);
                }
                e.CellStyle.BackColor = pre.NivelAlerta == AnalizadorPrenomina.Critica ? Color.FromArgb(254, 226, 226) : Color.FromArgb(254, 243, 199);
            }

            if (e.ColumnIndex == colEmpEstatus.Index)
            {
                switch (e.Value as string)
                {
                    case EstatusTrabajadorNomina.Calculado: e.CellStyle.ForeColor = Color.FromArgb(22, 101, 52); break;
                    case EstatusTrabajadorNomina.ConIncidencias: e.CellStyle.ForeColor = Color.FromArgb(180, 83, 9); break;
                    default: e.CellStyle.ForeColor = Color.FromArgb(100, 116, 139); break;
                }
            }
            else if (e.ColumnIndex == colEmpNeto.Index && _preRecibos[e.RowIndex].NetoPagar < 0m)
            {
                e.CellStyle.ForeColor = Color.FromArgb(185, 28, 28);
            }
        }

        #endregion

        #region Pre-recibo del trabajador (parte derecha)

        private void MostrarPreRecibo(PreReciboDTO preRecibo)
        {
            bool anterior = _cargando;
            _cargando = true;
            _preActual = preRecibo;

            if (preRecibo == null)
            {
                lblNombreTrabajador.Text = string.Empty;
                lblNumeroEmpleado.Text = string.Empty;
                lblRFCTrabajador.Text = string.Empty;
                lblCURP.Text = string.Empty;
                lblNSS.Text = string.Empty;
                lblPuestoDepartamento.Text = string.Empty;
                lblSalarioDiario.Text = string.Empty;
                lblSBC.Text = string.Empty;
                lblDiasPagados.Text = string.Empty;
                dgvPercepciones.DataSource = new List<PreReciboConceptoDTO>();
                dgvDeducciones.DataSource = new List<PreReciboConceptoDTO>();
                txtNotasRecibo.Clear();
                MostrarTotales(0m, 0m, 0m);
            }
            else
            {
                lblNombreTrabajador.Text = preRecibo.NombreCompleto;
                lblNumeroEmpleado.Text = preRecibo.NumeroEmpleado;
                lblRFCTrabajador.Text = preRecibo.RFC;
                lblCURP.Text = preRecibo.CURP;
                lblNSS.Text = preRecibo.NSS;
                lblPuestoDepartamento.Text = preRecibo.PuestoDepartamento;
                lblSalarioDiario.Text = preRecibo.SalarioDiario.ToString("C2");
                lblSBC.Text = preRecibo.SBC.ToString("C2");
                lblDiasPagados.Text = preRecibo.DiasPagados.ToString("0.##") +
                    (preRecibo.DiasSemana.HasValue && preRecibo.DiasSemana.Value < 7 ? " (" + preRecibo.DiasSemana.Value + " d/sem)" : string.Empty);
                dgvPercepciones.DataSource = preRecibo.Percepciones ?? new List<PreReciboConceptoDTO>();
                dgvDeducciones.DataSource = preRecibo.Deducciones ?? new List<PreReciboConceptoDTO>();
                txtNotasRecibo.Text = preRecibo.Notas ?? string.Empty;
                MostrarTotales(preRecibo.TotalPercepciones, preRecibo.TotalDeducciones, preRecibo.NetoPagar);
            }

            dgvPercepciones.ClearSelection();
            dgvDeducciones.ClearSelection();
            _cargando = anterior;
            ActualizarControles();
        }

        private void MostrarTotales(decimal percepciones, decimal deducciones, decimal neto)
        {
            lblTotalPercepciones.Text = percepciones.ToString("C2");
            lblTotalDeducciones.Text = deducciones.ToString("C2");
            lblTotalPagar.Text = neto.ToString("C2");
            lblTotalPagar.ForeColor = neto < 0m ? Color.FromArgb(185, 28, 28) : Color.FromArgb(22, 101, 52);
        }

        private void ActualizarVisibilidadImpuestos()
        {
            if (chkVerImpuestos == null)
            {
                return;
            }

            bool mostrar = chkVerImpuestos.Checked;

            DataGridViewColumn[] columnasImpuestos =
            {
        colPercGravado, colPercExento, colPercAlcance,
        colDedGravado, colDedExento, colDedAlcance
    };

            foreach (DataGridViewColumn col in columnasImpuestos)
            {
                if (col != null)
                {
                    col.Visible = mostrar;
                }
            }
        }

        private void chkVerImpuestos_CheckedChanged(object sender, EventArgs e)
        {
            ActualizarVisibilidadImpuestos();
        }

        private void ActualizarControles()
        {
            string estatus = _periodoActual == null ? string.Empty : _periodoActual.Estatus;
            bool hayPeriodo = _periodoActual != null;
            bool hayTrabajador = _preActual != null;
            bool hayTrabajadores = _preRecibos.Count > 0;
            bool abierto = hayPeriodo && PeriodoBLL.PermiteCapturarIncidencias(estatus);
            bool puedeEscribir = ControlAcceso.Puede(ModuloSistema.Nomina, AccionSistema.Escribir);
            bool editable = abierto && hayTrabajador && puedeEscribir;

            txtNotasRecibo.ReadOnly = !editable;
            btnAgregarPercepcion.Enabled = editable;
            btnAgregarDeduccion.Enabled = editable;
            btnCargaIncidencias.Enabled = abierto && puedeEscribir && hayTrabajadores;
            btnRecalcularPeriodo.Text = abierto && !hayTrabajadores ? "Actualizar trabajadores" : "Recalcular Periodo";
            EstablecerBoton(btnRecalcularPeriodo, abierto && puedeEscribir, Color.FromArgb(217, 119, 6));
            EstablecerBoton(btnGuardarPreRecibos, editable, Color.FromArgb(43, 108, 176));
            EstablecerBoton(btnVistaPrevia, hayTrabajador, Color.FromArgb(71, 85, 105));

            bool puedeCerrar = (abierto && hayTrabajadores) || PeriodoBLL.PermiteAutorizar(estatus) || PeriodoBLL.PermiteCerrar(estatus);
            EstablecerBoton(btnCerrarNomina, hayPeriodo && puedeCerrar && ControlAcceso.Puede(ModuloSistema.Nomina, AccionSistema.Autorizar),
                Color.FromArgb(0, 135, 90));
            EstablecerBoton(btnReabrirCalculo, hayPeriodo && PeriodoBLL.PermiteReabrir(estatus) && ControlAcceso.Puede(ModuloSistema.Nomina, AccionSistema.Autorizar),
                Color.FromArgb(185, 28, 28));
            ActualizarFlujo(estatus);
        }

        // Etapa en curso en azul marino, concluidas en verde con ✓ y pendientes en gris
        private void ActualizarFlujo(string estatus)
        {
            int actual = FlujoNomina.PasoActual(estatus);
            MarcarPaso(lblPasoPeriodo, FlujoNomina.PasoPeriodo, actual, "1. Periodo");
            MarcarPaso(lblPasoIncidencias, FlujoNomina.PasoIncidencias, actual, "2. Incidencias");
            MarcarPaso(lblPasoRevision, FlujoNomina.PasoRevision, actual, "3. Revisión y ajustes");
            MarcarPaso(lblPasoCierre, FlujoNomina.PasoCierre, actual, "4. Cierre");
            MarcarPaso(lblPasoTimbrado, FlujoNomina.PasoTimbrado, actual, "5. Timbrado CFDI");
            lblSiguientePaso.Text = FlujoNomina.SiguienteAccion(estatus);
            lblSiguientePaso.ForeColor = actual == FlujoNomina.Cancelado ? Color.FromArgb(185, 28, 28) : Color.FromArgb(0, 135, 90);
        }

        private static void MarcarPaso(Label etiqueta, int paso, int actual, string texto)
        {
            bool hecho = actual != FlujoNomina.Cancelado && paso < actual;
            etiqueta.Text = hecho ? "✓ " + texto : texto;
            etiqueta.ForeColor = hecho ? Color.FromArgb(0, 135, 90)
                : paso == actual ? Color.FromArgb(15, 44, 89)
                : Color.FromArgb(148, 163, 184);
            FontStyle estilo = paso == actual ? FontStyle.Bold | FontStyle.Underline : FontStyle.Bold;
            if (etiqueta.Font.Style != estilo)
            {
                etiqueta.Font = new Font(etiqueta.Font, estilo);
            }
        }

        // Un botón plano conserva su color al deshabilitarse: se atenúa para que el estado sea evidente
        private static void EstablecerBoton(Button boton, bool habilitado, Color color)
        {
            boton.Enabled = habilitado;
            boton.BackColor = habilitado ? color : Color.FromArgb(148, 163, 184);
        }

        #endregion

        #region Selección de periodicidad y periodo

        private void cmbPeriodicidad_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_cargando)
            {
                return;
            }

            try
            {
                DetectarPeriodo();
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, Titulo);
            }
        }

        private void dgvPeriodosFiscal_SelectionChanged(object sender, EventArgs e)
        {
            if (_cargando)
            {
                return;
            }

            try
            {
                CargarPeriodoSeleccionado(null);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, Titulo);
            }
        }

        #endregion

        #region Incidencias

        private void AbrirIncidencias(string tipo)
        {
            try
            {
                if (_periodoActual == null || _preActual == null)
                {
                    Mensajes.Advertencia("Seleccione un periodo y un trabajador.", "Incidencias");
                    return;
                }

                using (var dialogo = new FrmSeleccionarConceptoSAT(_preActual, _periodoActual, tipo))
                {
                    if (dialogo.ShowDialog(this) == DialogResult.OK)
                    {
                        RefrescarEstatusPeriodo();
                        RefrescarTrabajadorSeleccionado();
                    }
                }
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Incidencias");
            }
        }

        private void btnAgregarPercepcion_Click(object sender, EventArgs e) { AbrirIncidencias("P"); }
        private void btnAgregarDeduccion_Click(object sender, EventArgs e) { AbrirIncidencias("D"); }

        private void dgvRecibo_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right) return;
            DataGridView grid = (DataGridView)sender;
            grid.ClearSelection();
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                if (grid.Columns[e.ColumnIndex].Visible)
                {
                    grid.CurrentCell = grid.Rows[e.RowIndex].Cells[e.ColumnIndex];
                }
                grid.Rows[e.RowIndex].Selected = true;
            }
        }

        private void cmsMenuRecibo_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            bool editable = _preActual != null && _preActual.EsEditable && _periodoActual != null && _periodoActual.EstaAbierto;
            mnuAgregarIncidencia.Enabled = editable;
            mnuQuitarConcepto.Enabled = editable;
            mnuEditarDiasSemana.Enabled = editable;
            mnuRestaurarBase.Enabled = editable;
        }

        private void mnuEditarDiasSemana_Click(object sender, EventArgs e)
        {
            try
            {
                if (_periodoActual == null || _preActual == null)
                {
                    Mensajes.Advertencia("Seleccione un periodo y un trabajador.", "Días laborados");
                    return;
                }

                using (var dialogo = new FrmDiasSemana(_preActual, _periodoActual))
                {
                    if (dialogo.ShowDialog(this) != DialogResult.OK)
                    {
                        return;
                    }
                    AplicarPreRecibo(_preNominaBll.CambiarDiasSemana(_periodoActual.PeriodoId, _preActual.EmpleadoId, dialogo.Dias, dialogo.Fijo, _preActual.Notas));
                }
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Días laborados");
            }
        }

        private void mnuAgregarIncidencia_Click(object sender, EventArgs e)
        {
            AbrirIncidencias(cmsMenuRecibo.SourceControl == dgvDeducciones ? "D" : "P");
        }

        private void mnuVerCalculo_Click(object sender, EventArgs e)
        {
            MostrarDesglose(cmsMenuRecibo.SourceControl as DataGridView);
        }

        private void dgvRecibo_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) MostrarDesglose(sender as DataGridView);
        }

        // Muestra de dónde sale el importe del concepto: fórmulas, variables y valores con que se calculó.
        private void MostrarDesglose(DataGridView grid)
        {
            try
            {
                PreReciboConceptoDTO concepto = grid == null || grid.SelectedRows.Count == 0
                    ? null : grid.SelectedRows[0].DataBoundItem as PreReciboConceptoDTO;
                if (concepto == null || _preActual == null) return;
                string detalle = string.IsNullOrWhiteSpace(concepto.Desglose)
                    ? "El desglose está disponible mientras el periodo está abierto; este recibo ya fue procesado y muestra los importes guardados."
                    : concepto.Desglose;
                using (var frm = new FrmDesgloseCalculo(concepto.Clave + " · " + concepto.Descripcion + " — " + _preActual.NombreCompleto,
                    concepto.Total, detalle))
                {
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, Titulo);
            }
        }

        private void mnuQuitarConcepto_Click(object sender, EventArgs e)
        {
            try
            {
                DataGridView grid = cmsMenuRecibo.SourceControl as DataGridView;
                PreReciboConceptoDTO incidencia = grid == null || grid.SelectedRows.Count == 0
                    ? null : grid.SelectedRows[0].DataBoundItem as PreReciboConceptoDTO;
                if (_periodoActual == null || _preActual == null || incidencia == null)
                {
                    Mensajes.Advertencia("Seleccione el renglón que desea quitar.", "Incidencias");
                    return;
                }
                if (!incidencia.IdIncidenciaConcepto.HasValue && incidencia.TipoConcepto == "P" && incidencia.Clave == CodigoIncidencia.HorasExtra)
                {
                    Mensajes.Advertencia("Las horas extra pueden alimentar más de un renglón. Cancele la incidencia individual desde el diálogo de captura.", "Incidencias");
                    return;
                }
                if (!incidencia.IdIncidenciaConcepto.HasValue &&
                    (incidencia.IdsIncidenciasLegales == null || incidencia.IdsIncidenciasLegales.Count == 0))
                {
                    if (EsBaseExcluible(incidencia))
                    {
                        if (!Mensajes.Confirmar("Se quitará '" + incidencia.Descripcion + "' del trabajador solo en el Periodo #" +
                            _periodoActual.NumeroPeriodo + ". ¿Desea continuar?", "Conceptos base"))
                        {
                            return;
                        }
                        _conceptoBll.ExcluirConceptoPeriodo(_periodoActual.PeriodoId, _preActual.EmpleadoId, incidencia.TipoConcepto, incidencia.Clave, true);
                        AplicarPreRecibo(_preNominaBll.ObtenerPreRecibo(_periodoActual.PeriodoId, _preActual.EmpleadoId, _preActual.Notas));
                        return;
                    }
                    Mensajes.Advertencia("No se puede eliminar un concepto automático base. Las incidencias legales se administran desde el diálogo de captura.", "Incidencias");
                    return;
                }
                string detalle = incidencia.IdsIncidenciasLegales != null && incidencia.IdsIncidenciasLegales.Count > 1
                    ? " (incluye " + incidencia.IdsIncidenciasLegales.Count + " incidencias agrupadas)" : string.Empty;
                bool tambienPermanente = false;
                if (incidencia.IdIncidenciaConcepto.HasValue && incidencia.EsPermanente)
                {
                    DialogResult resp = Mensajes.PreguntaConCancelar(
                        "'" + incidencia.Descripcion + "' es un concepto permanente.\n\n" +
                        "Sí: quitarlo también de la configuración permanente del empleado.\n" +
                        "No: quitarlo solo del Periodo #" + _periodoActual.NumeroPeriodo + ".",
                        "Incidencias");
                    if (resp == DialogResult.Cancel) return;
                    tambienPermanente = resp == DialogResult.Yes;
                }
                else if (!Mensajes.Confirmar("Se quitará '" + incidencia.Descripcion + detalle +
                    "' únicamente de este periodo. ¿Desea continuar?", "Incidencias"))
                {
                    return;
                }

                AplicarPreRecibo(_preNominaBll.QuitarConcepto(_periodoActual.PeriodoId, _preActual.EmpleadoId, incidencia, _preActual.Notas, tambienPermanente));
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Incidencias");
            }
        }

        // Conceptos base que un trabajador puede dejar de calcular por periodo (caso C): cuota obrera IMSS, ISR y subsidio.
        private static bool EsBaseExcluible(PreReciboConceptoDTO c)
        {
            return (c.TipoConcepto == "D" && (c.Clave == "001" || c.Clave == "002")) ||
                   (c.TipoConcepto == "O" && c.Clave == "002");
        }

        private void mnuRestaurarBase_Click(object sender, EventArgs e)
        {
            try
            {
                if (_periodoActual == null || _preActual == null)
                {
                    Mensajes.Advertencia("Seleccione un periodo y un trabajador.", "Conceptos base");
                    return;
                }
                if (!Mensajes.Confirmar("Se restaurarán IMSS, ISR y subsidio quitados de este trabajador en el Periodo #" +
                    _periodoActual.NumeroPeriodo + ". (No afecta las exclusiones permanentes de la ficha). ¿Desea continuar?",
                    "Conceptos base"))
                {
                    return;
                }
                _conceptoBll.ExcluirConceptoPeriodo(_periodoActual.PeriodoId, _preActual.EmpleadoId, "D", "001", false);
                _conceptoBll.ExcluirConceptoPeriodo(_periodoActual.PeriodoId, _preActual.EmpleadoId, "D", "002", false);
                _conceptoBll.ExcluirConceptoPeriodo(_periodoActual.PeriodoId, _preActual.EmpleadoId, "O", "002", false);
                AplicarPreRecibo(_preNominaBll.ObtenerPreRecibo(_periodoActual.PeriodoId, _preActual.EmpleadoId, _preActual.Notas));
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Conceptos base");
            }
        }

        #endregion

        #region Notas, recálculo, guardado, vista previa y cierre

        // Las notas en edición se conservan en memoria por trabajador hasta guardarlas o cerrar el periodo
        private void txtNotasRecibo_TextChanged(object sender, EventArgs e)
        {
            if (_cargando || _preActual == null)
            {
                return;
            }
            _preActual.Notas = txtNotasRecibo.Text;
        }

        private void btnRecalcularPeriodo_Click(object sender, EventArgs e)
        {
            try
            {
                if (_periodoActual == null)
                {
                    Mensajes.Advertencia("Seleccione un periodo para recalcular.", "Recalcular prenómina");
                    return;
                }

                if (!_periodoActual.EstaAbierto)
                {
                    Mensajes.Advertencia("Solo se pueden recalcular periodos abiertos.", "Recalcular prenómina");
                    return;
                }

                if (_preRecibos.Count == 0)
                {
                    Cursor = Cursors.WaitCursor;
                    RecargarPeriodoActual();
                    if (_preRecibos.Count == 0)
                    {
                        Mensajes.Advertencia(lblAvisoPeriodo.Text, "Actualizar trabajadores");
                    }
                    return;
                }

                string avisoFestivos = _periodoActual.Festivos != null && _periodoActual.Festivos.Count > 0
                    ? "\nLos días festivos laborados deben capturarse para cada trabajador."
                    : string.Empty;

                if (!Mensajes.Confirmar(
                    "Se recalcularán las percepciones, deducciones e impuestos de los " + _preRecibos.Count +
                    " trabajador(es) del Periodo #" + _periodoActual.NumeroPeriodo + "." + avisoFestivos +
                    "\n\n¿Desea continuar?",
                    "Recalcular prenómina"))
                {
                    return;
                }

                Cursor = Cursors.WaitCursor;
                int? empleadoIdActual = _preActual?.EmpleadoId;

                PeriodoResumen periodoRefrescado = _periodoBll.ObtenerPorId(_periodoActual.PeriodoId);
                if (periodoRefrescado != null)
                {
                    _periodoActual = periodoRefrescado;
                    MostrarPeriodo(_periodoActual);
                }

                List<PreReciboDTO> recalculados = ObtenerPreRecibosConFestivos(_periodoActual, true);
                RefrescarEstatusPeriodo();
                MostrarTrabajadores(recalculados, empleadoIdActual);

                Mensajes.Informacion(
                    "Se recalculó correctamente la prenómina de " + recalculados.Count + " trabajador(es) del Periodo #" + _periodoActual.NumeroPeriodo + ".",
                    "Recalcular prenómina");
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Recalcular prenómina");
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void btnGuardarPreRecibos_Click(object sender, EventArgs e)
        {
            try
            {
                if (_periodoActual == null)
                {
                    Mensajes.Advertencia("Seleccione un periodo.", "Guardar pre-recibos");
                    return;
                }

                if (_preRecibos == null || _preRecibos.Count == 0)
                {
                    Mensajes.Advertencia("No hay trabajadores en el periodo para guardar.", "Guardar pre-recibos");
                    return;
                }

                // Conservar en memoria las notas que el usuario esté editando actualmente
                if (_preActual != null)
                {
                    _preActual.Notas = txtNotasRecibo.Text;
                }

                if (!Mensajes.Confirmar(
                    "Se guardarán los pre-recibos de los " + _preRecibos.Count + " trabajador(es) del Periodo #" + _periodoActual.NumeroPeriodo + ".",
                    "Guardar pre-recibos"))
                {
                    return;
                }

                Cursor = Cursors.WaitCursor;

                // Tomamos una lista con los IDs y notas actuales para evitar conflictos de concurrencia/colección
                var pendientes = _preRecibos
                    .Select(p => new { p.EmpleadoId, p.Notas })
                    .ToList();

                int? empleadoSeleccionadoId = _preActual?.EmpleadoId;

                foreach (var item in pendientes)
                {
                    _preNominaBll.GuardarPreRecibo(_periodoActual.PeriodoId, item.EmpleadoId, item.Notas);
                }

                // Recarga completa desde BD para reflejar el nuevo estatus del periodo y de cada trabajador
                RecargarPeriodoActual();

                if (empleadoSeleccionadoId.HasValue && _preRecibos.Any(p => p.EmpleadoId == empleadoSeleccionadoId.Value))
                {
                    SeleccionarTrabajador(empleadoSeleccionadoId.Value);
                }

                Mensajes.Informacion(
                    "Se guardaron correctamente los pre-recibos de los trabajadores del Periodo #" + _periodoActual.NumeroPeriodo + ".",
                    "Guardar pre-recibos");
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Pre-recibo");
                RecargarSinError();
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void btnVistaPrevia_Click(object sender, EventArgs e)
        {
            try
            {
                if (_periodoActual == null || _preActual == null)
                {
                    Mensajes.Advertencia("Seleccione un periodo y un trabajador.", "Vista previa del recibo");
                    return;
                }

                ReciboImpresion recibo = _preNominaBll.ObtenerVistaPrevia(
                    _periodoActual.PeriodoId,
                    _preActual.EmpleadoId,
                    txtNotasRecibo.Text);

                if (recibo == null)
                {
                    Mensajes.Advertencia("No se pudo generar la vista previa del recibo.", "Vista previa del recibo");
                    return;
                }

                _recibosParaImprimir.Clear();
                _recibosParaImprimir.Add(recibo);
                _indiceImpresion = 0;

                ppdRecibo.ShowDialog(this);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Vista previa del recibo");
            }
        }

        private void btnImprimirTodos_Click(object sender, EventArgs e)
        {
            try
            {
                if (_periodoActual == null)
                {
                    Mensajes.Advertencia("Seleccione un periodo.", "Impresión de recibos");
                    return;
                }

                if (dgvEmpleadosPeriodo.Rows.Count == 0)
                {
                    Mensajes.Advertencia("No hay trabajadores en el periodo seleccionado.", "Impresión de recibos");
                    return;
                }

                _recibosParaImprimir.Clear();

                foreach (DataGridViewRow fila in dgvEmpleadosPeriodo.Rows)
                {
                    if (fila.IsNewRow) continue;

                    PreReciboDTO emp = fila.DataBoundItem as PreReciboDTO;
                    if (emp == null) continue;

                    // Si deseas conservar las notas particulares de cada recibo, pasa emp.Notas en lugar de txtNotasRecibo.Text
                    string notas = (emp.EmpleadoId == _preActual?.EmpleadoId) ? txtNotasRecibo.Text : emp.Notas;

                    ReciboImpresion recibo = _preNominaBll.ObtenerVistaPrevia(
                        _periodoActual.PeriodoId,
                        emp.EmpleadoId,
                        notas);

                    if (recibo != null)
                    {
                        _recibosParaImprimir.Add(recibo);
                    }
                }

                if (_recibosParaImprimir.Count == 0)
                {
                    Mensajes.Advertencia("No se encontraron recibos para imprimir.", "Impresión de recibos");
                    return;
                }

                _indiceImpresion = 0;
                ppdRecibo.ShowDialog(this);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Impresión de recibos");
            }
        }

        private void prnDocRecibo_BeginPrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            _indiceImpresion = 0;
        }

        private void prnDocRecibo_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            if (_recibosParaImprimir == null || _indiceImpresion >= _recibosParaImprimir.Count)
            {
                e.HasMorePages = false;
                return;
            }

            ReciboImpresion superior = _recibosParaImprimir[_indiceImpresion];
            ReciboImpresion inferior = (_indiceImpresion + 1 < _recibosParaImprimir.Count)
                ? _recibosParaImprimir[_indiceImpresion + 1]
                : null;

            ImpresorRecibo.DibujarDoble(e, superior, inferior);

            _indiceImpresion += 2;
            e.HasMorePages = (_indiceImpresion < _recibosParaImprimir.Count);
        }


        private void btnCerrarNomina_Click(object sender, EventArgs e)
        {
            try
            {
                if (_periodoActual == null)
                {
                    Mensajes.Advertencia("No hay un periodo seleccionado.", "Cierre de nómina");
                    return;
                }

                decimal neto = _periodoActual.EstaAbierto ? _preRecibos.Sum(p => p.NetoPagar) : _periodoActual.SumaNetoPagar;
                string pregunta = "Se emitirán los recibos definitivos de " + _preRecibos.Count + " trabajador(es) por un neto de " + neto.ToString("C2") +
                                  ", el periodo " + _periodoActual.NumeroPeriodo + " quedará CERRADO, se amortizarán los préstamos, se consolidarán " +
                                  "los acumulados fiscales y se registrarán los CFDI como pendientes. No se realizará el timbrado.\n\nEl cierre es definitivo.";

                List<string> advertencias = _nominaBll.ObtenerAdvertenciasPrevias(_periodoActual.PeriodoId);
                if (advertencias.Count > 0)
                {
                    pregunta += "\n\nAdvertencias:\n - " + string.Join("\n - ", advertencias);
                }
                if (!Mensajes.ConfirmarAccionCritica(pregunta + "\n\n¿Desea continuar?", "Cerrar nómina"))
                {
                    return;
                }

                Dictionary<int, string> notas = _preRecibos.Where(p => p.Notas != null).ToDictionary(p => p.EmpleadoId, p => p.Notas);

                Cursor = Cursors.WaitCursor;
                ResultadoCierreNomina resultado = _preNominaBll.CerrarNomina(_periodoActual.PeriodoId, notas);
                RecargarPeriodoActual();
                Mensajes.Informacion("Nómina cerrada: " + resultado.TotalRecibos + " recibo(s) por un neto de " + resultado.TotalNeto.ToString("C2") +
                                     ".\n\nEste proceso no realiza timbrado CFDI.", "Cerrar nómina");
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Cerrar nómina");
                RecargarSinError();
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        // Reverso controlado (sp_ReversarCalculo): elimina los recibos de un periodo CALCULADO y lo regresa a PRENOMINA con motivo auditado
        private void btnReabrirCalculo_Click(object sender, EventArgs e)
        {
            const string tituloReabrir = "Reabrir cálculo";
            try
            {
                if (_periodoActual == null || !PeriodoBLL.PermiteReabrir(_periodoActual.Estatus))
                {
                    Mensajes.Advertencia("Solo se puede reabrir un periodo CALCULADO que aún no se autoriza.", tituloReabrir);
                    return;
                }

                string motivo;
                using (FrmCapturaMotivo dialogo = new FrmCapturaMotivo(tituloReabrir,
                           "Se eliminarán los recibos calculados del periodo " + _periodoActual.NumeroPeriodo +
                           " y volverá a PRENÓMINA para corregir incidencias. Indique el motivo (queda en la bitácora de cálculo):"))
                {
                    if (dialogo.ShowDialog(this) != DialogResult.OK)
                    {
                        return;
                    }
                    motivo = dialogo.Motivo;
                }

                Cursor = Cursors.WaitCursor;
                _nominaBll.Reabrir(_periodoActual.PeriodoId, motivo);
                RecargarPeriodoActual();
                Mensajes.Informacion("El periodo regresó a PRENÓMINA. Corrija las incidencias y vuelva a calcular.", tituloReabrir);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, tituloReabrir);
                RecargarSinError();
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        // Tras un error en una operación del periodo se vuelve a leer su estado real sin mostrar un segundo mensaje
        private void RecargarSinError()
        {
            try
            {
                RecargarPeriodoActual();
            }
            catch (Exception)
            {
                // Se conserva el mensaje del error original
            }
        }


        #endregion

        private void btnAgregarPeriodo_Click(object sender, EventArgs e)
        {
            try
            {
                int empresaId = _empresaId;
                if (empresaId <= 0)
                {
                    Mensajes.Advertencia("Seleccione una empresa antes de agregar un periodo especial.", Titulo);
                    return;
                }

                int periodicidadId = AyudaCombos.Id(cmbPeriodicidad) ?? 0;
                if (periodicidadId <= 0)
                {
                    Mensajes.Advertencia("Seleccione la periodicidad SAT 99 (Otra periodicidad).", Titulo);
                    return;
                }
                if (AyudaCombos.ClaveCatalogo(cmbPeriodicidad) != ClavePeriodicidad.Otra)
                {
                    Mensajes.Advertencia("Para agregar un periodo especial seleccione la periodicidad SAT 99 (Otra periodicidad).", Titulo);
                    return;
                }

                int anioEjercicio;
                if (!int.TryParse(txtEjercicio.Text.Trim(), out anioEjercicio) || anioEjercicio <= 0)
                {
                    anioEjercicio = DateTime.Today.Year;
                }

                int siguienteNumero = _periodoBll.ObtenerSiguienteNumeroPeriodo99(empresaId, anioEjercicio);

                using (var dlg = new FrmAgregarPeriodoEspecial(siguienteNumero, anioEjercicio))
                {
                    if (dlg.ShowDialog(this) != DialogResult.OK)
                    {
                        return;
                    }

                    int nuevoPeriodoId = _periodoBll.CrearPeriodoEspecial(
                        empresaId: empresaId,
                        periodicidadPagoId: periodicidadId,
                        anio: anioEjercicio,
                        numeroPeriodo: dlg.NumeroPeriodo,
                        fechaInicio: dlg.FechaInicio,
                        fechaFin: dlg.FechaFin,
                        fechaPago: dlg.FechaPago,
                        diasPeriodo: dlg.DiasPeriodo,
                        diaDescanso: dlg.DiaDescanso,
                        calculaSeptimoDia: dlg.CalculaSeptimoDia);

                    Mensajes.Informacion(
                        $"Periodo especial #{dlg.NumeroPeriodo} registrado correctamente (ID: {nuevoPeriodoId}).",
                        Titulo);

                    int? seleccionadoId = _periodoActual?.PeriodoId;
                    _periodos = _periodoBll.ListarPorEmpresaTipo(empresaId, periodicidadId, anioEjercicio);
                    dgvPeriodosFiscal.DataSource = null;
                    dgvPeriodosFiscal.DataSource = _periodos;

                    if (seleccionadoId.HasValue)
                    {
                        int idx = _periodos.FindIndex(p => p.PeriodoId == seleccionadoId.Value);
                        if (idx >= 0 && idx < dgvPeriodosFiscal.Rows.Count)
                        {
                            dgvPeriodosFiscal.ClearSelection();
                            dgvPeriodosFiscal.Rows[idx].Selected = true;
                        }
                    }
                }
            }
            catch (ExcepcionNegocio ex)
            {
                Mensajes.Advertencia(ex.Message, Titulo);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, Titulo);
            }
        }

        private void btnCargaIncidencias_Click(object sender, EventArgs e)
        {
            try
            {
                if (_periodoActual == null || !_periodoActual.EstaAbierto)
                {
                    Mensajes.Advertencia("Seleccione un periodo abierto para cargar incidencias.", Titulo);
                    return;
                }
                using (var frm = new FrmCargaIncidencias(_periodoActual))
                {
                    frm.ShowDialog(this);
                    if (frm.HuboCambios) RecargarPeriodoActual();
                }
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, Titulo);
            }
        }

        private void btnAgregarEmpleadoPeriodo_Click(object sender, EventArgs e)
        {
            try
            {
                int empresaId = _empresaId;
                if (empresaId <= 0 || _periodoActual == null)
                {
                    Mensajes.Advertencia("Seleccione una empresa y un periodo válido.", Titulo);
                    return;
                }

                if (!_periodoActual.EstaAbierto)
                {
                    Mensajes.Advertencia("No es posible agregar empleados a un periodo cerrado o no abierto.", Titulo);
                    return;
                }

                DataTable candidatos = _periodoBll.ListarEmpleadosParaPeriodoEspecial(empresaId, _periodoActual.PeriodoId);
                if (candidatos == null || candidatos.Rows.Count == 0)
                {
                    Mensajes.Advertencia("No hay empleados activos disponibles para asignar en este periodo.", Titulo);
                    return;
                }

                using (var frm = new FrmSeleccionarEmpleadoPeriodo(empresaId, _periodoActual.PeriodoId))
                {
                    if (frm.ShowDialog(this) != DialogResult.OK || frm.EmpleadoIdsSeleccionados == null || frm.EmpleadoIdsSeleccionados.Count == 0)
                    {
                        return;
                    }

                    Cursor = Cursors.WaitCursor;
                    int agregados = _periodoBll.AsignarEmpleadosAPeriodoEspecial(_periodoActual.PeriodoId, frm.EmpleadoIdsSeleccionados);

                    RecargarPeriodoActual();
                    SeleccionarTrabajador(frm.EmpleadoIdsSeleccionados[0]);
                    Mensajes.Informacion(
                        "Se asignaron " + agregados + " empleado(s) al Periodo #" + _periodoActual.NumeroPeriodo + ".",
                        Titulo);
                }

            }
            catch (ExcepcionNegocio ex)
            {
                Mensajes.Advertencia(ex.Message, Titulo);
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


    }

}

