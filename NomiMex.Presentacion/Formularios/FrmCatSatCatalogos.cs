using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Vistas;
using NomiMex.Negocio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace NomiMex.Presentacion.Formularios
{
    /// <summary>
    /// Módulo de configuración para consultar los catálogos oficiales del SAT y actualizarlos importando los
    /// archivos de Excel que publica la autoridad fiscal. Es un formulario de solo lectura sobre la rejilla: toda
    /// la lectura del Excel y los INSERT/UPDATE masivos los realiza la capa de negocio (NomiMex.Negocio).
    /// </summary>
    public partial class FrmCatSatCatalogos : Form
    {
        private const int UmbralCatalogoGrande = 10000;

        private readonly CatalogoSatBLL _bll = new CatalogoSatBLL();
        private DataTable _datosActuales;
        private bool _cargando;

        public FrmCatSatCatalogos()
        {
            InitializeComponent();
            Icon = Marca.Icono;
        }

        private void FrmCatSatCatalogos_Load(object sender, EventArgs e)
        {
            try
            {
                btnImportarExcel.Enabled = ControlAcceso.Puede(ModuloSistema.Configuracion, AccionSistema.Escribir);
                CargarCatalogos();
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Catálogos del SAT");
            }
        }

        private void CargarCatalogos()
        {
            _cargando = true;
            cmbCatalogosSat.DataSource = _bll.ListarCatalogos();
            cmbCatalogosSat.DisplayMember = "Nombre";
            cmbCatalogosSat.ValueMember = "Clave";
            cmbCatalogosSat.SelectedIndex = cmbCatalogosSat.Items.Count > 0 ? 0 : -1;
            _cargando = false;
            CargarCatalogoSeleccionado();
        }

        private void cmbCatalogosSat_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_cargando)
            {
                txtBuscar.Clear();
                CargarCatalogoSeleccionado();
            }
        }

        private void CargarCatalogoSeleccionado()
        {
            CatalogoSatOpcion catalogo = cmbCatalogosSat.SelectedItem as CatalogoSatOpcion;
            if (catalogo == null)
            {
                return;
            }

            LiberarDatos();

            try
            {
                _datosActuales = _bll.ObtenerDatos(catalogo.Clave);

                if (_datosActuales != null)
                {
                    // AllCells mediría cada renglón (decenas de miles en CP o productos); basta con lo visible.
                    dgvCatalogosSat.AutoSizeColumnsMode = _datosActuales.Columns.Count > 7
                        ? DataGridViewAutoSizeColumnsMode.DisplayedCells
                        : DataGridViewAutoSizeColumnsMode.Fill;
                }

                dgvCatalogosSat.DataSource = _datosActuales;
                AplicarFiltro();
            }
            catch (Exception ex)
            {
                LiberarDatos();
                lblConteo.Text = "0 registros";
                Mensajes.Mostrar(ex, "Catálogos del SAT");
            }
        }

        /// <summary>
        /// Desliga la rejilla y libera el catálogo cargado antes de consultar otro, para no retener dos tablas grandes
        /// a la vez. Si el catálogo era grande, compacta el montón de objetos grandes para devolver la memoria.
        /// </summary>
        private void LiberarDatos()
        {
            DataTable anterior = _datosActuales;
            _datosActuales = null;
            dgvCatalogosSat.DataSource = null;
            if (anterior == null)
            {
                return;
            }

            bool eraGrande = anterior.Rows.Count >= UmbralCatalogoGrande;
            anterior.Clear();
            anterior.Dispose();

            if (eraGrande)
            {
                System.Runtime.GCSettings.LargeObjectHeapCompactionMode = System.Runtime.GCLargeObjectHeapCompactionMode.CompactOnce;
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
            }
        }

        private void FrmCatSatCatalogos_FormClosed(object sender, FormClosedEventArgs e)
        {
            LiberarDatos();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltro();
        }

        private void AplicarFiltro()
        {
            if (_datosActuales == null)
            {
                lblConteo.Text = "0 registros";
                return;
            }

            string texto = txtBuscar.Text.Trim();
            if (string.IsNullOrEmpty(texto))
            {
                _datosActuales.DefaultView.RowFilter = string.Empty;
            }
            else
            {
                string escapado = texto.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]");
                List<string> condiciones = new List<string>();
                foreach (DataColumn col in _datosActuales.Columns)
                {
                    if (col.DataType == typeof(string))
                    {
                        condiciones.Add("[" + col.ColumnName + "] LIKE '%" + escapado + "%'");
                    }
                }
                _datosActuales.DefaultView.RowFilter = condiciones.Count > 0
                    ? string.Join(" OR ", condiciones)
                    : string.Empty;
            }

            lblConteo.Text = dgvCatalogosSat.Rows.Count + " registros";
        }

        private void btnImportarExcel_Click(object sender, EventArgs e)
        {
            CatalogoSatOpcion catalogo = cmbCatalogosSat.SelectedItem as CatalogoSatOpcion;
            if (catalogo == null)
            {
                Mensajes.Advertencia("Seleccione primero el catálogo que desea actualizar.", "Catálogos del SAT");
                return;
            }

            if (ofdFileDialogExcel.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            VistaPreviaImportacionSat vista;
            try
            {
                Cursor = Cursors.WaitCursor;
                vista = _bll.PrevisualizarImportacion(catalogo.Clave, ofdFileDialogExcel.FileName);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Importar actualización");
                return;
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            using (FrmVistaPreviaImportacionSat previa = new FrmVistaPreviaImportacionSat(vista))
            {
                if (previa.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                ResultadoImportacionSat resultado = _bll.AplicarImportacion(vista);
                CargarCatalogoSeleccionado();
                Mensajes.Informacion("La actualización se aplicó correctamente.\n\n" + resultado.Resumen(),
                    "Importar actualización");
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Importar actualización");
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void dgvCatalogosSat_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !dgvCatalogosSat.Columns.Contains("Activo"))
            {
                return;
            }

            object valor = dgvCatalogosSat.Rows[e.RowIndex].Cells["Activo"].Value;
            if (valor is bool && !(bool)valor)
            {
                e.CellStyle.ForeColor = Color.Gray;
            }
        }
    }
}
