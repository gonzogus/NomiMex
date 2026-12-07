using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using NomiMex.Entidades.Procesos;
using NomiMex.Entidades.Vistas;
using NomiMex.Negocio;

namespace NomiMex.Presentacion.Formularios
{
    /// <summary>
    /// Cálculo del aguinaldo y envío a nómina. La pantalla no calcula: los importes vienen de PrestacionesBLL, que evalúa
    /// las fórmulas del catálogo. Permite enviar el resultado a un periodo abierto o crear un periodo extraordinario.
    /// </summary>
    public partial class FrmCalculoAguinaldo : Form
    {
        private const string Titulo = "Aguinaldo";

        private readonly PrestacionesBLL _prestacionesBll = new PrestacionesBLL();
        private readonly PeriodoBLL _periodoBll = new PeriodoBLL();
        private readonly BindingList<FilaCalculoAguinaldoVM> _resultados = new BindingList<FilaCalculoAguinaldoVM>();

        private List<ItemCatalogo> _empleadosActivos = new List<ItemCatalogo>();
        private bool _cargando;
        private int _empresaId;

        public FrmCalculoAguinaldo()
        {
            InitializeComponent();
            Icon = Marca.Icono;
        }

        private void FrmCalculoAguinaldo_Load(object sender, EventArgs e)
        {
            // La ventana no rebasa el escritorio en pantallas pequeñas
            Rectangle escritorio = Screen.FromControl(this).WorkingArea;
            Size = new Size(Math.Min(Width, escritorio.Width - 40), Math.Min(Height, escritorio.Height - 40));
            CenterToParent();

            _cargando = true;
            int anio = DateTime.Today.Year;
            nudEjercicio.Value = Math.Min(Math.Max(anio, nudEjercicio.Minimum), nudEjercicio.Maximum);
            dtpFechaCorte.Value = new DateTime((int)nudEjercicio.Value, 12, 31);
            _cargando = false;

            ConfigurarGrid();
            CargarEmpresaActual();
        }

        #region Grid

        private void ConfigurarGrid()
        {
            dgvResultados.DataSource = _resultados;
            dgvResultados.CurrentCellDirtyStateChanged += (s, e) =>
            {
                if (dgvResultados.IsCurrentCellDirty)
                    dgvResultados.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };
            dgvResultados.CellValueChanged += (s, e) => ActualizarTotales();
            dgvResultados.CellToolTipTextNeeded += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex < _resultados.Count && dgvResultados.Columns[e.ColumnIndex].Name == "Estado")
                    e.ToolTipText = _resultados[e.RowIndex].Estado;
            };
        }

        #endregion

        #region Empresa, empleados y periodos

        private void CargarEmpresaActual()
        {
            try
            {
                _empresaId = SesionActual.ExigirEmpresaSeleccionada();
                new PrerrequisitosNomina().ExigirEmpresaActiva(_empresaId);
                lblEmpresaActual.Text = SesionActual.NombreEmpresa;
            }
            catch (Exception ex)
            {
                Enabled = false;
                Mensajes.Mostrar(ex, Titulo);
                return;
            }
            CargarDatosDeEmpresa();
        }

        private void CargarDatosDeEmpresa()
        {
            int empresaId = EmpresaSeleccionada();
            try
            {
                _cargando = true;
                _empleadosActivos = empresaId > 0 ? _prestacionesBll.ObtenerEmpleadosActivos(empresaId) : new List<ItemCatalogo>();
                AyudaCombos.CargarCatalogo(cmbEmpleado, _empleadosActivos);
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
            LimpiarResultados();
            ActualizarAyudaDestino();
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

        private int EmpresaSeleccionada()
        {
            SesionActual.ExigirEmpresa(_empresaId);
            return _empresaId;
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

        private void ActualizarAyudaDestino()
        {
            ItemCatalogo periodo = PeriodoSeleccionado();
            if (periodo == null)
            {
                lblAyudaDestino.Text = "Elija el periodo donde se pagará el aguinaldo. Para pagarlo aparte de la nómina ordinaria use un periodo " +
                                       "extraordinario; si aún no existe, créelo con «+ Nuevo periodo extraordinario».";
            }
            else if (EsExtraordinario(periodo))
            {
                lblAyudaDestino.Text = "Periodo extraordinario: el aguinaldo se paga solo, sin sueldo ni descuentos, y se le retiene el ISR del " +
                                       "art. 174. Los trabajadores enviados quedan asignados al periodo; si es lo único que se les paga ahí, el ISR y el neto de la tabla son los de su recibo.";
            }
            else
            {
                lblAyudaDestino.Text = "Periodo ordinario: el aguinaldo se suma al recibo de sueldo de ese periodo y el ISR se calcula con todo junto. " +
                                       "Solo se envía a los trabajadores con contrato de esa periodicidad.";
            }
            btnEnviarNomina.Enabled = periodo != null && _resultados.Any(r => r.Seleccionado && r.AguinaldoBruto > 0m);
        }

        private void nudEjercicio_ValueChanged(object sender, EventArgs e)
        {
            if (_cargando) return;
            _cargando = true;
            dtpFechaCorte.Value = new DateTime((int)nudEjercicio.Value, 12, 31);
            _cargando = false;
            LimpiarResultados();
        }

        private void dtpFechaCorte_ValueChanged(object sender, EventArgs e)
        {
            if (_cargando) return;
            LimpiarResultados();
        }

        private void chkDescontarFaltas_CheckedChanged(object sender, EventArgs e)
        {
            if (_cargando) return;
            LimpiarResultados();
        }

        private void chkTodosEmpleados_CheckedChanged(object sender, EventArgs e)
        {
            cmbEmpleado.Enabled = !chkTodosEmpleados.Checked;
        }

        // El periodo destino define la UMA y los parámetros con que se calcula, así que al cambiarlo se recalcula
        private void cmbPeriodoDestino_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_cargando) return;
            if (_resultados.Count > 0)
            {
                Calcular(false);
            }
            ActualizarAyudaDestino();
        }

        private void btnNuevoPeriodo_Click(object sender, EventArgs e)
        {
            int empresaId = EmpresaSeleccionada();
            if (empresaId <= 0)
            {
                Mensajes.Advertencia("Seleccione una empresa antes de crear el periodo extraordinario.", Titulo);
                return;
            }

            try
            {
                int anio = (int)nudEjercicio.Value;
                int numero = _periodoBll.ObtenerSiguienteNumeroPeriodo99(empresaId, anio);
                using (var dlg = new FrmAgregarPeriodoEspecial(numero, anio, "Aguinaldo"))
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
                    if (_resultados.Count > 0)
                    {
                        Calcular(false);
                    }
                    ActualizarAyudaDestino();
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

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            Calcular(true);
        }

        private void Calcular(bool avisar)
        {
            int empresaId = EmpresaSeleccionada();
            if (empresaId <= 0)
            {
                if (avisar) Mensajes.Advertencia("Seleccione una empresa.", Titulo);
                return;
            }

            var empleados = new List<ItemCatalogo>();
            if (chkTodosEmpleados.Checked)
            {
                empleados.AddRange(_empleadosActivos.Where(x => x.Id > 0));
            }
            else
            {
                ItemCatalogo uno = cmbEmpleado.SelectedItem as ItemCatalogo;
                if (uno != null && uno.Id > 0) empleados.Add(uno);
            }
            if (empleados.Count == 0)
            {
                if (avisar)
                {
                    Mensajes.Advertencia(chkTodosEmpleados.Checked
                        ? "La empresa no tiene empleados activos."
                        : "Seleccione un empleado o marque «Calcular toda la plantilla activa».", Titulo);
                }
                return;
            }

            ItemCatalogo periodo = PeriodoSeleccionado();
            var omitidos = new Dictionary<int, string>();
            Cursor = Cursors.WaitCursor;
            try
            {
                List<ResultadoCalculoAguinaldo> calculos = _prestacionesBll.CalcularAguinaldos(
                    empresaId, empleados.Select(x => x.Id), (int)nudEjercicio.Value, dtpFechaCorte.Value.Date, chkDescontarFaltas.Checked,
                    periodo == null ? (int?)null : periodo.Id, omitidos);

                Dictionary<int, ItemCatalogo> porId = empleados.ToDictionary(x => x.Id);
                _resultados.RaiseListChangedEvents = false;
                _resultados.Clear();
                foreach (ResultadoCalculoAguinaldo c in calculos)
                {
                    _resultados.Add(new FilaCalculoAguinaldoVM
                    {
                        Seleccionado = c.AguinaldoBruto > 0m,
                        NumeroEmpleado = porId[c.EmpleadoId].Clave,
                        NombreCompleto = porId[c.EmpleadoId].Descripcion,
                        Calculo = c
                    });
                }
                _resultados.RaiseListChangedEvents = true;
                _resultados.ResetBindings();
                dgvResultados.Columns["Estado"].Visible = false;

                ActualizarTotales();
                btnExportarCsv.Enabled = _resultados.Count > 0;

                if (avisar && omitidos.Count > 0)
                {
                    Mensajes.Advertencia(
                        "No se pudo calcular el aguinaldo de " + omitidos.Count + " empleado(s):\n\n" +
                        string.Join("\n", omitidos.Take(10).Select(o => "• " + porId[o.Key].Clave + " " + porId[o.Key].Descripcion + ": " + o.Value)) +
                        (omitidos.Count > 10 ? "\n• ... y " + (omitidos.Count - 10) + " más." : string.Empty),
                        Titulo);
                }
            }
            catch (Exception ex)
            {
                _resultados.RaiseListChangedEvents = true;
                LimpiarResultados();
                Mensajes.Mostrar(ex, Titulo);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        #endregion

        #region Envío a nómina

        private void btnEnviarNomina_Click(object sender, EventArgs e)
        {
            ItemCatalogo periodo = PeriodoSeleccionado();
            if (periodo == null)
            {
                Mensajes.Advertencia("Seleccione el periodo destino o cree un periodo extraordinario.", Titulo);
                return;
            }

            List<FilaCalculoAguinaldoVM> seleccionados = _resultados.Where(r => r.Seleccionado && r.AguinaldoBruto > 0m).ToList();
            if (seleccionados.Count == 0)
            {
                Mensajes.Advertencia("Marque al menos un empleado con aguinaldo mayor a cero.", Titulo);
                return;
            }

            string detalle = EsExtraordinario(periodo)
                ? "Se pagará solo el aguinaldo, con un ISR estimado de " + seleccionados.Sum(x => x.IsrEstimado).ToString("C2") +
                  " y un neto de " + seleccionados.Sum(x => x.NetoEstimado).ToString("C2") + "."
                : "Se sumará al recibo de sueldo del periodo; el ISR se calculará con todo junto.";
            if (!Mensajes.Confirmar(
                "Se enviará el aguinaldo de " + seleccionados.Count + " empleado(s), por " + seleccionados.Sum(x => x.AguinaldoBruto).ToString("C2") +
                ", al periodo:\n\n" + periodo.Texto + "\n\n" + detalle + "\n\n¿Desea continuar?", Titulo))
            {
                return;
            }

            Cursor = Cursors.WaitCursor;
            try
            {
                var rechazados = new Dictionary<int, string>();
                int enviados = _prestacionesBll.EnviarAguinaldosANomina(periodo.Id, seleccionados.Select(x => x.Calculo), rechazados);

                foreach (FilaCalculoAguinaldoVM fila in seleccionados)
                {
                    string motivo;
                    fila.Estado = rechazados.TryGetValue(fila.Calculo.EmpleadoId, out motivo) ? "No enviado: " + motivo : "Enviado";
                }
                dgvResultados.Columns["Estado"].Visible = true;
                _resultados.ResetBindings();

                string resumen = enviados + " aguinaldo(s) enviado(s) al periodo " + periodo.Texto + ".";
                if (rechazados.Count == 0)
                {
                    Mensajes.Informacion(resumen + "\n\nRevíselos en Cálculo de nómina, en ese periodo.", Titulo);
                }
                else
                {
                    Mensajes.Advertencia(resumen + "\n\n" + rechazados.Count + " no se enviaron; el motivo aparece en la columna «Envío»:\n\n" +
                                         string.Join("\n", seleccionados.Where(f => rechazados.ContainsKey(f.Calculo.EmpleadoId)).Take(8)
                                             .Select(f => "• " + f.NumeroEmpleado + " " + f.NombreCompleto + ": " + rechazados[f.Calculo.EmpleadoId])),
                                         Titulo);
                }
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

        #region Exportación y totales

        private void btnExportarCsv_Click(object sender, EventArgs e)
        {
            if (_resultados.Count == 0) return;

            using (var sfd = new SaveFileDialog
            {
                Filter = "Archivo CSV (*.csv)|*.csv",
                FileName = "Calculo_Aguinaldo_" + nudEjercicio.Value + ".csv"
            })
            {
                if (sfd.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    CultureInfo inv = CultureInfo.InvariantCulture;
                    var sb = new StringBuilder();
                    sb.AppendLine("NumeroEmpleado,Empleado,FechaIngreso,FechaCorte,DiasDelAnio,Faltas,DiasPorAnio,DiasAguinaldo,SalarioDiario," +
                                  "Aguinaldo,Exento,Gravado,IsrEstimado,NetoEstimado,Envio");
                    foreach (FilaCalculoAguinaldoVM r in _resultados)
                    {
                        sb.AppendLine(string.Join(",",
                            Csv(r.NumeroEmpleado),
                            Csv(r.NombreCompleto),
                            r.FechaIngreso.ToString("yyyy-MM-dd", inv),
                            r.Calculo.FechaCorte.ToString("yyyy-MM-dd", inv),
                            r.DiasTrabajadosAnio.ToString(inv),
                            r.DiasFaltas.ToString(inv),
                            r.DiasAguinaldoLey.ToString("0.##", inv),
                            r.DiasProporcionales.ToString("0.00", inv),
                            r.SalarioDiario.ToString("0.00", inv),
                            r.AguinaldoBruto.ToString("0.00", inv),
                            r.AguinaldoExento.ToString("0.00", inv),
                            r.AguinaldoGravado.ToString("0.00", inv),
                            r.IsrEstimado.ToString("0.00", inv),
                            r.NetoEstimado.ToString("0.00", inv),
                            Csv(r.Estado)));
                    }
                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                    Mensajes.Informacion("Archivo CSV exportado correctamente.", Titulo);
                }
                catch (Exception ex)
                {
                    Mensajes.Mostrar(ex, Titulo);
                }
            }
        }

        private static string Csv(string texto)
        {
            return "\"" + (texto ?? string.Empty).Replace("\"", "\"\"") + "\"";
        }

        private void ActualizarTotales()
        {
            List<FilaCalculoAguinaldoVM> marcados = _resultados.Where(r => r.Seleccionado).ToList();
            lblTotalEmpleados.Text = "Seleccionados: " + marcados.Count + " de " + _resultados.Count;
            lblTotalBruto.Text = "Aguinaldo: " + marcados.Sum(x => x.AguinaldoBruto).ToString("C2");
            lblTotalExento.Text = "Exento: " + marcados.Sum(x => x.AguinaldoExento).ToString("C2");
            lblTotalGravado.Text = "Gravado: " + marcados.Sum(x => x.AguinaldoGravado).ToString("C2");
            lblTotalIsr.Text = "ISR estimado: " + marcados.Sum(x => x.IsrEstimado).ToString("C2");
            lblTotalNeto.Text = "Neto estimado: " + marcados.Sum(x => x.NetoEstimado).ToString("C2");
            btnEnviarNomina.Enabled = PeriodoSeleccionado() != null && marcados.Any(r => r.AguinaldoBruto > 0m);
        }

        private void LimpiarResultados()
        {
            _resultados.Clear();
            if (dgvResultados.Columns.Contains("Estado")) dgvResultados.Columns["Estado"].Visible = false;
            ActualizarTotales();
            btnExportarCsv.Enabled = false;
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        #endregion

        private sealed class FilaCalculoAguinaldoVM
        {
            public bool Seleccionado { get; set; }
            public string NumeroEmpleado { get; set; }
            public string NombreCompleto { get; set; }
            public string Estado { get; set; }
            public ResultadoCalculoAguinaldo Calculo { get; set; }

            public DateTime FechaIngreso => Calculo.FechaIngreso;
            public decimal DiasTrabajadosAnio => Calculo.DiasTrabajadosAnio;
            public decimal DiasFaltas => Calculo.DiasFaltas;
            public decimal DiasAguinaldoLey => Calculo.DiasAguinaldoLey;
            public decimal DiasProporcionales => Calculo.DiasProporcionales;
            public decimal SalarioDiario => Calculo.SalarioDiario;
            public decimal AguinaldoBruto => Calculo.AguinaldoBruto;
            public decimal AguinaldoExento => Calculo.AguinaldoExento;
            public decimal AguinaldoGravado => Calculo.AguinaldoGravado;
            public decimal IsrEstimado => Calculo.IsrEstimado;
            public decimal NetoEstimado => Calculo.NetoEstimado;
        }
    }
}
