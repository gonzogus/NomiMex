using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using NomiMex.Entidades.Catalogos;
using NomiMex.Entidades.Constantes;
using NomiMex.Negocio;

namespace NomiMex.Presentacion.Formularios
{
    /// <summary>
    /// Mantenimiento de las reglas de cálculo sin tocar código: fórmulas de CatFormulaCalculo (con validación de sintaxis en vivo
    /// usando el mismo motor del cálculo) y parámetros de RelParametroCalculo globales o de la empresa activa.
    /// </summary>
    public partial class FrmFormulasCalculo : Form
    {
        private const string Titulo = "Fórmulas y parámetros";
        private const string TodosLosTipos = "(Todos)";
        private static readonly Color ColorValido = Color.FromArgb(0, 135, 90);
        private static readonly Color ColorError = Color.FromArgb(185, 28, 28);

        private readonly FormulaCatalogoBLL _bll = new FormulaCatalogoBLL();
        private List<CatFormulaCalculo> _formulas = new List<CatFormulaCalculo>();
        private List<RelParametroCalculo> _parametros = new List<RelParametroCalculo>();
        private List<CatTipoFormula> _tipos = new List<CatTipoFormula>();
        private CatFormulaCalculo _formulaActual;
        private RelParametroCalculo _parametroActual;
        private int _empresaId;
        private bool _puedeEscribir;
        private bool _cargando;
        private bool _formulaModificada;
        private bool _parametroModificado;

        public FrmFormulasCalculo()
        {
            InitializeComponent();
            Icon = Marca.Icono;
        }

        private void FrmFormulasCalculo_Load(object sender, EventArgs e)
        {
            try
            {
                _empresaId = SesionActual.EmpresaId ?? 0;
                _puedeEscribir = ControlAcceso.Puede(ModuloSistema.Configuracion, AccionSistema.Escribir);
                _tipos = _bll.ListarTipos();

                _cargando = true;
                cmbTipo.DataSource = _tipos.ToList();
                cmbTipoFiltro.Items.Add(TodosLosTipos);
                foreach (CatTipoFormula t in _tipos) cmbTipoFiltro.Items.Add(t.Codigo);
                cmbTipoFiltro.SelectedIndex = 0;
                if (_empresaId == 0)
                {
                    cmbParAlcance.Items.RemoveAt(1);
                    lblParNota.Text += "\n\nNo hay empresa activa: solo se muestran y editan parámetros globales.";
                }
                _cargando = false;

                btnNuevaFormula.Visible = btnNuevoParametro.Visible = _puedeEscribir;
                CargarFormulas(null);
                CargarParametros(null);
            }
            catch (Exception ex)
            {
                _cargando = false;
                Enabled = false;
                Mensajes.Mostrar(ex, Titulo);
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.S))
            {
                if (tabPrincipal.SelectedTab == tabFormulas && btnGuardarFormula.Enabled) btnGuardarFormula.PerformClick();
                else if (tabPrincipal.SelectedTab == tabParametros && btnGuardarParametro.Enabled) btnGuardarParametro.PerformClick();
                return true;
            }
            if (keyData == (Keys.Control | Keys.N) && _puedeEscribir)
            {
                if (tabPrincipal.SelectedTab == tabFormulas) btnNuevaFormula.PerformClick();
                else btnNuevoParametro.PerformClick();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void FrmFormulasCalculo_FormClosing(object sender, FormClosingEventArgs e)
        {
            if ((_formulaModificada || _parametroModificado) &&
                !Mensajes.Confirmar("Hay cambios sin guardar. ¿Desea cerrar y descartarlos?", Titulo))
                e.Cancel = true;
        }

        #region Fórmulas

        private void CargarFormulas(int? seleccionar)
        {
            _formulas = _bll.ListarFormulas();
            FiltrarFormulas(seleccionar ?? _formulaActual?.FormulaId);
        }

        private void FiltroFormulas_Changed(object sender, EventArgs e)
        {
            if (_cargando) return;
            FiltrarFormulas(_formulaActual?.FormulaId);
        }

        private void FiltrarFormulas(int? seleccionar)
        {
            string texto = txtBuscar.Text.Trim();
            string tipo = cmbTipoFiltro.SelectedItem as string;
            List<CatFormulaCalculo> vista = _formulas.Where(f =>
                    (texto.Length == 0 || Contiene(f.Nombre, texto) || Contiene(f.ExpresionCalculo, texto) || Contiene(f.Descripcion, texto)) &&
                    (tipo == null || tipo == TodosLosTipos || f.TipoCodigo == tipo) &&
                    (!chkSoloActivas.Checked || f.Activa))
                .ToList();

            _cargando = true;
            dgvFormulas.DataSource = vista;
            _cargando = false;
            lblResumen.Text = vista.Count + " de " + _formulas.Count + " fórmula(s) · " + _formulas.Count(f => f.Activa) + " activa(s)" +
                              (_puedeEscribir ? string.Empty : " · Solo consulta (sin permiso de escritura en Configuración)");

            if (_formulaModificada) return;
            DataGridViewRow fila = dgvFormulas.Rows.Cast<DataGridViewRow>()
                .FirstOrDefault(r => seleccionar.HasValue && ((CatFormulaCalculo)r.DataBoundItem).FormulaId == seleccionar.Value);
            if (fila != null)
            {
                dgvFormulas.CurrentCell = fila.Cells[colNombre.Index];
                MostrarFormula((CatFormulaCalculo)fila.DataBoundItem);
            }
            else
            {
                MostrarFormula(dgvFormulas.CurrentRow?.DataBoundItem as CatFormulaCalculo);
            }
        }

        private static bool Contiene(string valor, string texto)
        {
            return valor != null && valor.IndexOf(texto, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void dgvFormulas_SelectionChanged(object sender, EventArgs e)
        {
            if (_cargando) return;
            CatFormulaCalculo elegida = dgvFormulas.CurrentRow?.DataBoundItem as CatFormulaCalculo;
            if (elegida == null || (_formulaActual != null && elegida.FormulaId == _formulaActual.FormulaId)) return;
            if (_formulaModificada && !Mensajes.Confirmar("La fórmula " + (_formulaActual?.Nombre ?? "nueva") +
                                                          " tiene cambios sin guardar. ¿Desea descartarlos?", Titulo))
            {
                RegresarSeleccionFormula();
                return;
            }
            MostrarFormula(elegida);
        }

        private void RegresarSeleccionFormula()
        {
            DataGridViewRow anterior = dgvFormulas.Rows.Cast<DataGridViewRow>()
                .FirstOrDefault(r => _formulaActual != null && ((CatFormulaCalculo)r.DataBoundItem).FormulaId == _formulaActual.FormulaId);
            _cargando = true;
            if (anterior != null) dgvFormulas.CurrentCell = anterior.Cells[colNombre.Index];
            else dgvFormulas.ClearSelection();
            _cargando = false;
        }

        private void MostrarFormula(CatFormulaCalculo f)
        {
            _cargando = true;
            _formulaActual = f;
            txtNombre.Text = f?.Nombre ?? string.Empty;
            cmbTipo.SelectedItem = f == null ? null : _tipos.FirstOrDefault(t => t.TipoFormulaId == f.TipoFormulaId);
            txtDescripcion.Text = f?.Descripcion ?? string.Empty;
            txtExpresion.Text = f?.ExpresionCalculo ?? string.Empty;
            txtVariables.Text = f?.VariablesDisponibles ?? string.Empty;
            chkActiva.Checked = f == null || f.Activa;
            lblCreado.Text = f == null || f.FormulaId == 0 ? "Fórmula nueva" :
                "Creada " + f.FechaCreacion.ToString("dd/MM/yyyy") + (string.IsNullOrEmpty(f.CreadoPor) ? string.Empty : " por " + f.CreadoPor);
            grpEditor.Text = f == null ? "Editor de fórmula" : f.FormulaId == 0 ? "Nueva fórmula" : "Editando " + f.Nombre;
            _cargando = false;
            _formulaModificada = false;
            ValidarEditor();
        }

        private void btnNuevaFormula_Click(object sender, EventArgs e)
        {
            if (_formulaModificada && !Mensajes.Confirmar("Hay cambios sin guardar en la fórmula actual. ¿Desea descartarlos?", Titulo)) return;
            CatTipoFormula tipo = _tipos.FirstOrDefault(t => t.Codigo == FormulaCatalogoBLL.TipoRecibo) ?? _tipos.FirstOrDefault();
            _cargando = true;
            dgvFormulas.ClearSelection();
            _cargando = false;
            MostrarFormula(new CatFormulaCalculo { TipoFormulaId = tipo?.TipoFormulaId ?? 0, Activa = true });
            txtNombre.Focus();
        }

        private void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_cargando) return;
            // Al crear, el ejemplo del tipo sirve de punto de partida
            if (_formulaActual != null && _formulaActual.FormulaId == 0 && txtExpresion.Text.Trim().Length == 0 &&
                cmbTipo.SelectedItem is CatTipoFormula tipo && !string.IsNullOrEmpty(tipo.EjemploExpresion))
                txtExpresion.Text = tipo.EjemploExpresion;
            Editor_Changed(sender, e);
        }

        private void Editor_Changed(object sender, EventArgs e)
        {
            if (_cargando) return;
            _formulaModificada = _formulaActual != null;
            ValidarEditor();
        }

        private void ValidarEditor()
        {
            bool hay = _formulaActual != null;
            foreach (Control c in grpEditor.Controls)
                if (c != lblValidacion && c != lblAyuda && c != lblCreado) c.Enabled = hay && _puedeEscribir;
            if (!hay)
            {
                lblValidacion.Text = "Seleccione una fórmula o pulse «Nueva fórmula».";
                lblValidacion.ForeColor = Color.DimGray;
                return;
            }

            string nombre = txtNombre.Text.Trim();
            string error = null;
            if (nombre.Length == 0) error = "Capture el nombre de la fórmula.";
            else if (!MotorFormulas.EsNombreValido(nombre)) error = "Nombre no válido: solo letras sin acento, números y guion bajo, empezando con letra.";
            else if (_formulas.Any(f => f.FormulaId != _formulaActual.FormulaId && string.Equals(f.Nombre, nombre, StringComparison.OrdinalIgnoreCase)))
                error = "Ya existe otra fórmula llamada " + nombre + ".";
            else if (!(cmbTipo.SelectedItem is CatTipoFormula)) error = "Seleccione el tipo de fórmula.";

            ResultadoValidacionFormula sintaxis = FormulaCatalogoBLL.Validar(txtExpresion.Text);
            if (error == null && !sintaxis.Valida) error = sintaxis.Mensaje;
            if (error == null && sintaxis.Variables.Contains(nombre.ToUpperInvariant()))
                error = "La fórmula no puede usarse a sí misma (@" + nombre + ").";

            lblValidacion.Text = error ?? "✓ " + sintaxis.Mensaje;
            lblValidacion.ForeColor = error == null ? ColorValido : ColorError;
            txtExpresion.BackColor = sintaxis.Valida ? SystemColors.Window : Color.FromArgb(254, 242, 242);
            btnGuardarFormula.Enabled = _puedeEscribir && error == null && _formulaModificada;
            btnDescartarFormula.Enabled = _formulaModificada;
        }

        private void btnDescartarFormula_Click(object sender, EventArgs e)
        {
            CatFormulaCalculo original = _formulaActual != null && _formulaActual.FormulaId > 0
                ? _formulas.FirstOrDefault(f => f.FormulaId == _formulaActual.FormulaId)
                : dgvFormulas.CurrentRow?.DataBoundItem as CatFormulaCalculo;
            _formulaModificada = false;
            MostrarFormula(original);
        }

        private void btnGuardarFormula_Click(object sender, EventArgs e)
        {
            if (_formulaActual == null) return;
            var datos = new CatFormulaCalculo
            {
                FormulaId = _formulaActual.FormulaId,
                TipoFormulaId = (cmbTipo.SelectedItem as CatTipoFormula)?.TipoFormulaId ?? 0,
                Nombre = txtNombre.Text,
                Descripcion = txtDescripcion.Text,
                ExpresionCalculo = txtExpresion.Text,
                VariablesDisponibles = txtVariables.Text,
                Activa = chkActiva.Checked
            };
            if (datos.FormulaId > 0 && _formulaActual.Activa && !datos.Activa &&
                !Mensajes.Confirmar("La fórmula " + _formulaActual.Nombre + " dejará de usarse en los siguientes cálculos. ¿Desea continuar?", Titulo))
                return;
            try
            {
                Cursor = Cursors.WaitCursor;
                int id = _bll.GuardarFormula(datos);
                _formulaModificada = false;
                _formulaActual = null;
                CargarFormulas(id);
                lblResumen.Text = "Fórmula " + datos.Nombre.Trim().ToUpperInvariant() + " guardada; se aplicará en el siguiente cálculo.";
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

        private void dgvFormulas_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !(dgvFormulas.Rows[e.RowIndex].DataBoundItem is CatFormulaCalculo f) || f.Activa) return;
            e.CellStyle.ForeColor = Color.Gray;
        }

        #endregion

        #region Parámetros

        private void CargarParametros(int? seleccionar)
        {
            _parametros = _bll.ListarParametros(_empresaId);
            FiltrarParametros(seleccionar ?? _parametroActual?.ParametroId);
        }

        private void FiltroParametros_Changed(object sender, EventArgs e)
        {
            if (_cargando) return;
            FiltrarParametros(_parametroActual?.ParametroId);
        }

        private void FiltrarParametros(int? seleccionar)
        {
            string texto = txtBuscarParametro.Text.Trim();
            List<RelParametroCalculo> vista = _parametros.Where(p => texto.Length == 0 || Contiene(p.Nombre, texto) || Contiene(p.Alcance, texto)).ToList();
            _cargando = true;
            dgvParametros.DataSource = vista;
            _cargando = false;
            tabParametros.Text = "Parámetros (" + _parametros.Count(p => p.Activo) + " activos)";

            if (_parametroModificado) return;
            DataGridViewRow fila = dgvParametros.Rows.Cast<DataGridViewRow>()
                .FirstOrDefault(r => seleccionar.HasValue && ((RelParametroCalculo)r.DataBoundItem).ParametroId == seleccionar.Value);
            if (fila != null)
            {
                dgvParametros.CurrentCell = fila.Cells[colParNombre.Index];
                MostrarParametro((RelParametroCalculo)fila.DataBoundItem);
            }
            else
            {
                MostrarParametro(dgvParametros.CurrentRow?.DataBoundItem as RelParametroCalculo);
            }
        }

        private void dgvParametros_SelectionChanged(object sender, EventArgs e)
        {
            if (_cargando) return;
            RelParametroCalculo elegido = dgvParametros.CurrentRow?.DataBoundItem as RelParametroCalculo;
            if (elegido == null || (_parametroActual != null && elegido.ParametroId == _parametroActual.ParametroId)) return;
            if (_parametroModificado && !Mensajes.Confirmar("El parámetro tiene cambios sin guardar. ¿Desea descartarlos?", Titulo))
            {
                DataGridViewRow anterior = dgvParametros.Rows.Cast<DataGridViewRow>()
                    .FirstOrDefault(r => _parametroActual != null && ((RelParametroCalculo)r.DataBoundItem).ParametroId == _parametroActual.ParametroId);
                _cargando = true;
                if (anterior != null) dgvParametros.CurrentCell = anterior.Cells[colParNombre.Index];
                else dgvParametros.ClearSelection();
                _cargando = false;
                return;
            }
            MostrarParametro(elegido);
        }

        private void MostrarParametro(RelParametroCalculo p)
        {
            _cargando = true;
            _parametroActual = p;
            txtParNombre.Text = p?.Nombre ?? string.Empty;
            nudParValor.Value = p == null ? 0m : Math.Max(nudParValor.Minimum, Math.Min(nudParValor.Maximum, p.Valor));
            cmbParAlcance.SelectedIndex = p == null ? -1 : p.EmpresaId.HasValue && cmbParAlcance.Items.Count > 1 ? 1 : 0;
            chkParActivo.Checked = p == null || p.Activo;
            grpParametro.Text = p == null ? "Parámetro" : p.ParametroId == 0 ? "Nuevo parámetro" : "Parámetro " + p.Nombre + " · " + p.Alcance;

            bool editable = p != null && p.Editable && _puedeEscribir;
            bool nuevo = p != null && p.ParametroId == 0;
            txtParNombre.ReadOnly = !nuevo;
            txtParNombre.Enabled = editable;
            cmbParAlcance.Enabled = editable && nuevo;
            nudParValor.Enabled = chkParActivo.Enabled = editable;
            _cargando = false;
            _parametroModificado = false;
            ActualizarBotonesParametro();
        }

        private void btnNuevoParametro_Click(object sender, EventArgs e)
        {
            if (_parametroModificado && !Mensajes.Confirmar("Hay cambios sin guardar en el parámetro actual. ¿Desea descartarlos?", Titulo)) return;
            _cargando = true;
            dgvParametros.ClearSelection();
            _cargando = false;
            MostrarParametro(new RelParametroCalculo { Activo = true, Alcance = "Global" });
            txtParNombre.Focus();
        }

        private void Parametro_Changed(object sender, EventArgs e)
        {
            if (_cargando) return;
            _parametroModificado = _parametroActual != null;
            ActualizarBotonesParametro();
        }

        private void ActualizarBotonesParametro()
        {
            string nombre = txtParNombre.Text.Trim().TrimStart('@');
            bool nombreValido = MotorFormulas.EsNombreValido(nombre);
            txtParNombre.BackColor = nombre.Length == 0 || nombreValido ? SystemColors.Window : Color.FromArgb(254, 242, 242);
            btnGuardarParametro.Enabled = _puedeEscribir && _parametroModificado && nombreValido && cmbParAlcance.SelectedIndex >= 0 &&
                                          _parametroActual != null && _parametroActual.Editable;
            btnDescartarParametro.Enabled = _parametroModificado;
        }

        private void btnDescartarParametro_Click(object sender, EventArgs e)
        {
            RelParametroCalculo original = _parametroActual != null && _parametroActual.ParametroId > 0
                ? _parametros.FirstOrDefault(p => p.ParametroId == _parametroActual.ParametroId)
                : dgvParametros.CurrentRow?.DataBoundItem as RelParametroCalculo;
            _parametroModificado = false;
            MostrarParametro(original);
        }

        private void btnGuardarParametro_Click(object sender, EventArgs e)
        {
            if (_parametroActual == null) return;
            var datos = new RelParametroCalculo
            {
                ParametroId = _parametroActual.ParametroId,
                Nombre = txtParNombre.Text,
                Valor = nudParValor.Value,
                EmpresaId = _parametroActual.ParametroId > 0 ? _parametroActual.EmpresaId
                          : cmbParAlcance.SelectedIndex == 1 ? _empresaId : (int?)null,
                Activo = chkParActivo.Checked
            };
            if (datos.ParametroId > 0 && _parametroActual.Valor != datos.Valor &&
                !Mensajes.Confirmar("El parámetro " + _parametroActual.Nombre + " (" + _parametroActual.Alcance + ") cambiará de " +
                                    _parametroActual.Valor.ToString("#,##0.######") + " a " + datos.Valor.ToString("#,##0.######") +
                                    ". Afectará los siguientes cálculos. ¿Desea continuar?", Titulo))
                return;
            try
            {
                Cursor = Cursors.WaitCursor;
                int id = _bll.GuardarParametro(datos, _empresaId);
                _parametroModificado = false;
                _parametroActual = null;
                CargarParametros(id);
                lblResumen.Text = "Parámetro " + datos.Nombre.Trim().TrimStart('@').ToUpperInvariant() + " guardado.";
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

        private void dgvParametros_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !(dgvParametros.Rows[e.RowIndex].DataBoundItem is RelParametroCalculo p)) return;
            if (!p.Activo) e.CellStyle.ForeColor = Color.Gray;
            else if (!p.Editable) e.CellStyle.ForeColor = Color.FromArgb(71, 85, 105);
        }

        #endregion
    }
}
