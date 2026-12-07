using NomiMex.Entidades.Catalogos;
using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Vistas;
using NomiMex.Negocio;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace NomiMex.Presentacion.Formularios
{
    /// <summary>
    /// Selector del catálogo oficial SAT de percepciones y deducciones. Si el concepto elegido todavía no tiene regla de
    /// cálculo, permite definirla (forma de cálculo, factor y tratamiento fiscal) y lo habilita para capturarse.
    /// Con un trabajador y un periodo también captura el movimiento (cantidad o valor, observaciones y alcance permanente)
    /// y las incidencias legales (horas extra, faltas, permisos, descuentos).
    /// </summary>
    public partial class FrmSeleccionarConceptoSAT : Form
    {
        private readonly ConceptoIncidenciaBLL _bll = new ConceptoIncidenciaBLL();
        private readonly PreNominaBLL _preBll = new PreNominaBLL();
        private readonly string _tipoInicial;
        private readonly bool _modoCaptura;
        private PreReciboDTO _empleado;
        private BaseCalculoEmpleado _base;
        private readonly PeriodoResumen _periodo;
        private List<CatConcepto> _todos = new List<CatConcepto>();
        private HashSet<string> _codigosLegales = new HashSet<string>();
        private bool _cargando;
        private bool _cambioLegal;
        private string _formulaConcepto;
        private List<FormulaIncidencia> _formulas = new List<FormulaIncidencia>();

        /// <summary>Concepto elegido y ya habilitado para capturarse; nulo si se canceló.</summary>
        public CatConcepto ConceptoSeleccionado { get; private set; }

        public FrmSeleccionarConceptoSAT() : this(null, null, null) { }

        public FrmSeleccionarConceptoSAT(string tipoInicial) : this(null, null, tipoInicial) { }

        /// <summary>Captura una percepción ("P") o deducción ("D") del trabajador en el periodo indicado.</summary>
        public FrmSeleccionarConceptoSAT(PreReciboDTO empleado, PeriodoResumen periodo, string tipoInicial)
        {
            InitializeComponent();
            Icon = Marca.Icono;
            _empleado = empleado;
            _periodo = periodo;
            _tipoInicial = tipoInicial == "D" ? "D" : "P";
            _modoCaptura = empleado != null && periodo != null;
            if (!_modoCaptura)
            {
                ConfigurarSoloSelector();
            }
        }

        // Sin trabajador no hay captura: solo queda el catálogo y la ventana se reduce a su tamaño de selector.
        private void ConfigurarSoloSelector()
        {
            ClientSize = new Size(ClientSize.Width, ClientSize.Height - PnlEncabezado.Height - PnlCaptura.Height);
            PnlEncabezado.Visible = false;
            PnlCaptura.Visible = false;
            TabCaptura.TabPages.Remove(TabLegales);
        }

        private void FrmSeleccionarConceptoSAT_Load(object sender, EventArgs e)
        {
            try
            {
                _cargando = true;
                CmbFormaCalculo.DataSource = ConceptoIncidenciaBLL.ListarFormasCalculo();
                _formulas = _bll.ListarFormulasIncidencia();
                CmbFormulaImporte.DataSource = _formulas;
                _todos = _bll.ListarCatalogo();
                CmbTipoConcepto.SelectedIndex = _tipoInicial == "D" ? 1 : 0;
                if (_modoCaptura)
                {
                    PrepararCaptura();
                }
                _cargando = false;
                AplicarFiltro();
            }
            catch (Exception ex)
            {
                _cargando = false;
                BtnAceptar.Enabled = false;
                Mensajes.Mostrar(ex, "Catálogo SAT");
            }
        }

        private void PrepararCaptura()
        {
            bool percepcion = _tipoInicial == "P";
            _empleado = _preBll.ObtenerPreRecibo(_periodo.PeriodoId, _empleado.EmpleadoId, _empleado.Notas);
            _base = _bll.ObtenerBaseCalculo(_empleado.EmpleadoId);
            LblTituloTipo.Text = percepcion ? "Agregar percepción" : "Agregar deducción";
            PnlEncabezado.BackColor = percepcion ? Color.FromArgb(226, 240, 217) : Color.FromArgb(252, 228, 214);
            Text = LblTituloTipo.Text;
            BtnAceptar.Text = "Guardar";
            LblInstruccion.Text = "Elija el concepto del catálogo oficial del SAT y capture su cantidad o valor. " +
                "Si todavía no tiene regla de cálculo, defínala para habilitarlo.";
            CmbTipoConcepto.Enabled = false;
            TabLegales.Text = percepcion ? "Horas extra, festivos y bonos" : "Faltas, permisos y descuentos";
            LblAyudaLegal.Text = percepcion
                ? "Horas extra, prima dominical, festivos y bonos: conservan sus reglas legales."
                : "Faltas, retardos, permisos, suspensiones y descuentos: conservan sus reglas legales.";
            LblEmpleado.Text = _empleado.NumeroEmpleado + " - " + _empleado.NombreCompleto;
            LblPeriodo.Text = string.Format("Periodo {0}: {1:dd/MM/yyyy} al {2:dd/MM/yyyy}",
                _periodo.NumeroPeriodo, _periodo.FechaInicio, _periodo.FechaFin);
            ChkPermanente.Text = "Dejar permanente (aplica en todos los periodos siguientes); desmarcado aplica solo para el Periodo #" +
                _periodo.NumeroPeriodo;
            ChkPermanente.Enabled = ControlAcceso.Puede(ModuloSistema.Empleados, AccionSistema.Escribir);
            _codigosLegales = new HashSet<string>(_bll.ListarTiposLegales(_tipoInicial, false).Select(t => t.Codigo));
            CmbTipoLegal.DataSource = _bll.ListarTiposLegales(_tipoInicial, true);
            DtpFechaLegal.MinDate = _periodo.FechaInicio.Date;
            DtpFechaLegal.MaxDate = _periodo.FechaFin.Date;
            DtpFechaLegal.Value = _periodo.FechaInicio.Date;
        }

        private string TipoActual()
        {
            return CmbTipoConcepto.SelectedIndex == 1 ? "D" : "P";
        }

        private CatConcepto Seleccionado()
        {
            return DgvCatalogo.SelectedRows.Count == 0 ? null : DgvCatalogo.SelectedRows[0].DataBoundItem as CatConcepto;
        }

        private void filtro_Changed(object sender, EventArgs e)
        {
            if (!_cargando) AplicarFiltro();
        }

        private void AplicarFiltro()
        {
            string tipo = TipoActual();
            string texto = (TxtBuscarConcepto.Text ?? string.Empty).Trim();
            List<CatConcepto> filtrados = _todos.Where(c => c.TipoConcepto == tipo &&
                (texto.Length == 0 ||
                 c.ClaveSAT.IndexOf(texto, StringComparison.OrdinalIgnoreCase) >= 0 ||
                 c.Descripcion.IndexOf(texto, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();
            _cargando = true;
            DgvCatalogo.DataSource = filtrados;
            _cargando = false;
            if (filtrados.Count > 0) DgvCatalogo.Rows[0].Selected = true;
            ActualizarRegla();
        }

        private void DgvCatalogo_SelectionChanged(object sender, EventArgs e)
        {
            if (!_cargando) ActualizarRegla();
        }

        private void DgvCatalogo_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (_modoCaptura) NudCantidadOValor.Focus();
            else BtnAceptar_Click(sender, EventArgs.Empty);
        }

        // Un concepto habilitado muestra su regla vigente (solo lectura); uno sin regla permite definirla.
        private void ActualizarRegla()
        {
            _cargando = true;
            try
            {
                CatConcepto c = Seleccionado();
                bool habilitado = c != null && !RequiereRegla(c);
                bool editable = c != null && !habilitado;
                CmbFormaCalculo.Enabled = editable;
                NudFactor.Enabled = editable;
                CmbFormulaImporte.Enabled = editable;
                ChkGravadoConcepto.Enabled = editable && c.TipoConcepto == "P";
                if (c == null)
                {
                    LblReglaEstado.Text = "No hay conceptos para el filtro indicado.";
                }
                else if (habilitado)
                {
                    CmbFormaCalculo.SelectedValue = c.FormaCalculo;
                    NudFactor.Value = Math.Min(Math.Max(c.FactorMultiplicador, NudFactor.Minimum), NudFactor.Maximum);
                    ChkGravadoConcepto.Checked = c.EsGravado;
                    CmbFormulaImporte.SelectedValue = c.FormulaId.Value;
                    LblReglaEstado.Text = "Concepto habilitado: el importe lo calcula la fórmula '" + c.FormulaNombre + "'.";
                }
                else
                {
                    if (c.EsIncidencia)
                    {
                        CmbFormaCalculo.SelectedValue = c.FormaCalculo;
                        NudFactor.Value = Math.Min(Math.Max(c.FactorMultiplicador, NudFactor.Minimum), NudFactor.Maximum);
                        ChkGravadoConcepto.Checked = c.EsGravado;
                    }
                    else
                    {
                        CmbFormaCalculo.SelectedIndex = 0;
                        NudFactor.Value = 1m;
                        ChkGravadoConcepto.Checked = true;
                    }
                    SugerirFormula();
                    LblReglaEstado.Text = "Sin fórmula de cálculo: al seleccionarlo se vinculará la fórmula indicada arriba." +
                        (c.TipoConcepto == "P" ? " Verifique el tratamiento fiscal (gravado o exento)." : string.Empty);
                }
                _formulaConcepto = c == null ? null : _bll.ObtenerFormulaConcepto(c.ConceptoId);
                if (!string.IsNullOrEmpty(_formulaConcepto))
                {
                    LblReglaEstado.Text += "   ·   Fórmulas fiscales del concepto: " + _formulaConcepto;
                }
            }
            finally
            {
                _cargando = false;
            }
            ActualizarCaptura();
        }

        private void captura_ValueChanged(object sender, EventArgs e)
        {
            if (_cargando) return;
            if (sender == CmbFormaCalculo)
            {
                _cargando = true;
                try { SugerirFormula(); }
                finally { _cargando = false; }
            }
            ActualizarCaptura();
        }

        private static bool RequiereRegla(CatConcepto c)
        {
            return !c.EsIncidencia || string.IsNullOrWhiteSpace(c.FormulaExpresion);
        }

        // Propone la fórmula genérica de la unidad (INCIDENCIA_<forma>); el usuario puede elegir otra del catálogo.
        private void SugerirFormula()
        {
            string forma = CmbFormaCalculo.SelectedValue as string;
            FormulaIncidencia sugerida = _formulas.FirstOrDefault(f =>
                string.Equals(f.Nombre, "INCIDENCIA_" + forma, StringComparison.OrdinalIgnoreCase));
            if (sugerida != null) CmbFormulaImporte.SelectedValue = sugerida.FormulaId;
            else if (CmbFormulaImporte.Items.Count > 0 && CmbFormulaImporte.SelectedIndex < 0) CmbFormulaImporte.SelectedIndex = 0;
        }

        private void TabCaptura_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_cargando) ActualizarCaptura();
        }

        // Concepto tal como quedaría al guardar: si aún no tiene regla se usa la definida en pantalla.
        private CatConcepto ConceptoParaCaptura()
        {
            CatConcepto c = Seleccionado();
            if (c == null || !RequiereRegla(c)) return c;
            FormulaIncidencia formula = CmbFormulaImporte.SelectedItem as FormulaIncidencia;
            return new CatConcepto
            {
                ConceptoId = c.ConceptoId,
                ClaveSAT = c.ClaveSAT,
                TipoConcepto = c.TipoConcepto,
                Descripcion = c.Descripcion,
                FormaCalculo = CmbFormaCalculo.SelectedValue as string,
                FactorMultiplicador = NudFactor.Value,
                FormulaId = formula == null ? (int?)null : formula.FormulaId,
                FormulaNombre = formula == null ? null : formula.Nombre,
                FormulaExpresion = formula == null ? null : formula.Expresion,
                EsGravado = c.TipoConcepto == "D" || ChkGravadoConcepto.Checked,
                EsIncidencia = true,
                Activo = true
            };
        }

        private decimal? ImporteActual(CatConcepto c)
        {
            if (_base == null || c == null) return null;
            try { return ConceptoIncidenciaBLL.CalcularImporte(c, NudCantidadOValor.Value, _base.SalarioDiario, _base.HorasJornada); }
            catch (ExcepcionNegocio) { return null; }
        }

        private void ActualizarCaptura()
        {
            if (!_modoCaptura || _base == null) return;

            CatConcepto c = ConceptoParaCaptura();
            LblCantidad.Text = ConceptoIncidenciaBLL.EtiquetaCantidad(c);
            LblFormula.Text = "Base: sueldo diario " + _base.SalarioDiario.ToString("C2") + " · jornada " +
                _base.HorasJornada.ToString("0.####") + " h" + (_base.HorasPredeterminadas ? " (predeterminada)" : string.Empty) +
                "\n" + ConceptoIncidenciaBLL.DescribirCalculo(c, NudCantidadOValor.Value, _base.SalarioDiario, _base.HorasJornada);
            if (c == null)
            {
                LblImporteCalculado.Text = "Seleccione un concepto.";
            }
            else
            {
                try
                {
                    LblImporteCalculado.Text = "Importe: " +
                        ConceptoIncidenciaBLL.CalcularImporte(c, NudCantidadOValor.Value, _base.SalarioDiario, _base.HorasJornada).ToString("C2");
                }
                catch (ExcepcionNegocio ex)
                {
                    LblImporteCalculado.Text = ex.Message;
                }
            }
            ActualizarTimbrado(c);
        }

        private void ActualizarTimbrado(CatConcepto c)
        {
            if (TabCaptura.SelectedTab != TabLegales)
            {
                if (c == null)
                {
                    LblClaveSAT.Text = "-";
                    LblTratamiento.Text = "-";
                    LblImportesFiscales.Text = "-";
                    return;
                }

                LblClaveSAT.Text = c.Texto;
                LblTratamiento.Text = _tipoInicial == "D" ? "Deducción (se resta del neto)"
                    : c.EsGravado ? "Gravado (integra la base del ISR)" : "Exento (no integra la base del ISR)";
                decimal? importe = ImporteActual(c);
                if (importe.HasValue)
                {
                    decimal gravado, exento;
                    ConceptoIncidenciaBLL.DesgloseFiscal(c, importe.Value, out gravado, out exento);
                    LblImportesFiscales.Text = "Gravado " + gravado.ToString("C2") + "   Exento " + exento.ToString("C2");
                }
                else
                {
                    LblImportesFiscales.Text = "-";
                }
                return;
            }

            CatTipoIncidencia t = CmbTipoLegal.SelectedItem as CatTipoIncidencia;
            string clave = ConceptoIncidenciaBLL.ClaveSATLegal(t);
            LblClaveSAT.Text = t == null ? "-" : clave != null ? "Clave SAT " + clave
                : "Sin concepto en el recibo: reduce los días pagados";
            LblTratamiento.Text = t == null || clave == null ? "-" : _tipoInicial == "D" ? "Deducción (se resta del neto)"
                : "Gravado y exento según las reglas de la LFT y la LISR";
            LblImportesFiscales.Text = clave == null ? "-" : "Se determinan al guardar y recalcular el recibo";
        }

        private void CmbTipoLegal_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_cargando) ActualizarLegal();
        }

        private void ActualizarLegal()
        {
            CatTipoIncidencia tipo = CmbTipoLegal.SelectedItem as CatTipoIncidencia;
            LblUnidadLegal.Text = _preBll.UnidadDe(tipo);
            if (tipo != null && tipo.Codigo == CodigoIncidencia.DiaFestivoLaborado &&
                _periodo != null && _periodo.Festivos.Count > 0)
                DtpFechaLegal.Value = _periodo.Festivos[0].Fecha;
            ActualizarCaptura();
        }

        private void CargarLegales()
        {
            DgvLegales.DataSource = _preBll.ObtenerPreRecibo(_periodo.PeriodoId, _empleado.EmpleadoId, _empleado.Notas)
                .Incidencias.Where(i => _codigosLegales.Contains(i.Codigo)).ToList();
            DgvLegales.ClearSelection();
        }

        private void BtnQuitarLegal_Click(object sender, EventArgs e)
        {
            try
            {
                IncidenciaListado i = DgvLegales.SelectedRows.Count == 0 ? null :
                    DgvLegales.SelectedRows[0].DataBoundItem as IncidenciaListado;
                if (i == null) throw new ExcepcionNegocio("Seleccione una incidencia legal.");
                if (!Mensajes.Confirmar("¿Quitar '" + i.TipoIncidencia + "' de este periodo?", "Incidencias")) return;
                _preBll.QuitarIncidencia(_periodo.PeriodoId, _empleado.EmpleadoId, i.IncidenciaId, _empleado.Notas);
                _cambioLegal = true;
                CargarLegales();
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Incidencias"); }
        }

        private void BtnAceptar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!_modoCaptura)
                {
                    SeleccionarConcepto();
                    return;
                }
                if (TabCaptura.SelectedTab == TabLegales)
                {
                    GuardarIncidenciaLegal();
                    return;
                }

                CatConcepto c = Seleccionado();
                if (c == null) throw new ExcepcionNegocio("Seleccione un concepto del catálogo.");
                HabilitarSiFalta(c);
                _bll.Registrar(_periodo.PeriodoId, _empleado.EmpleadoId, c.ConceptoId,
                    NudCantidadOValor.Value, TxtObservaciones.Text, ChkPermanente.Checked);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, _modoCaptura ? "Agregar incidencias" : "Catálogo SAT"); }
        }

        private void HabilitarSiFalta(CatConcepto c)
        {
            if (RequiereRegla(c))
            {
                FormulaIncidencia formula = CmbFormulaImporte.SelectedItem as FormulaIncidencia;
                if (formula == null) throw new ExcepcionNegocio("Seleccione la fórmula del importe.");
                _bll.HabilitarConcepto(c.ConceptoId, CmbFormaCalculo.SelectedValue as string, NudFactor.Value,
                    c.TipoConcepto == "D" || ChkGravadoConcepto.Checked, formula.FormulaId);
            }
        }

        private void SeleccionarConcepto()
        {
            CatConcepto c = Seleccionado();
            if (c == null) throw new ExcepcionNegocio("Seleccione un concepto del catálogo.");
            HabilitarSiFalta(c);
            ConceptoSeleccionado = _bll.ListarConceptos().Single(x => x.ConceptoId == c.ConceptoId);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void GuardarIncidenciaLegal()
        {
            string aviso;
            _preBll.AgregarIncidencia(_periodo.PeriodoId, _empleado.EmpleadoId,
                CmbTipoLegal.SelectedItem as CatTipoIncidencia, NudCantidadLegal.Value, DtpFechaLegal.Value,
                TxtObservaciones.Text, _empleado.Notas, out aviso);
            if (aviso != null) Mensajes.Informacion(aviso, "Incidencias");
            DialogResult = DialogResult.OK;
            Close();
        }

        private void FrmSeleccionarConceptoSAT_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Una eliminación ya confirmada debe refrescar el recibo aunque se cierre sin agregar otro concepto.
            if (_cambioLegal) DialogResult = DialogResult.OK;
        }
    }
}
