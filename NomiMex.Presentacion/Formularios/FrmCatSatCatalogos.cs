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
                BtnImportarExcel.Enabled = ControlAcceso.Puede(ModuloSistema.Configuracion, AccionSistema.Escribir);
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
            CmbCatalogosSat.DataSource = _bll.ListarCatalogos();
            CmbCatalogosSat.DisplayMember = "Nombre";
            CmbCatalogosSat.ValueMember = "Clave";
            CmbCatalogosSat.SelectedIndex = CmbCatalogosSat.Items.Count > 0 ? 0 : -1;
            _cargando = false;
            CargarCatalogoSeleccionado();
        }

        private void CmbCatalogosSat_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_cargando)
            {
                TxtBuscar.Clear();
                CargarCatalogoSeleccionado();
            }
        }

        private void CargarCatalogoSeleccionado()
        {
            CatalogoSatOpcion catalogo = CmbCatalogosSat.SelectedItem as CatalogoSatOpcion;
            if (catalogo == null)
            {
                return;
            }

            try
            {
                _datosActuales = _bll.ObtenerDatos(catalogo.Clave);
                DgvCatalogosSat.DataSource = _datosActuales;

                if (_datosActuales != null)
                {
                    DgvCatalogosSat.AutoSizeColumnsMode = _datosActuales.Columns.Count > 7
                        ? DataGridViewAutoSizeColumnsMode.AllCells
                        : DataGridViewAutoSizeColumnsMode.Fill;
                }

                AplicarFiltro();
            }
            catch (Exception ex)
            {
                _datosActuales = null;
                DgvCatalogosSat.DataSource = null;
                LblConteo.Text = "0 registros";
                Mensajes.Mostrar(ex, "Catálogos del SAT");
            }
        }

        private void TxtBuscar_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltro();
        }

        private void AplicarFiltro()
        {
            if (_datosActuales == null)
            {
                LblConteo.Text = "0 registros";
                return;
            }

            string texto = TxtBuscar.Text.Trim();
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

            LblConteo.Text = DgvCatalogosSat.Rows.Count + " registros";
        }

        private void BtnImportarExcel_Click(object sender, EventArgs e)
        {
            CatalogoSatOpcion catalogo = CmbCatalogosSat.SelectedItem as CatalogoSatOpcion;
            if (catalogo == null)
            {
                Mensajes.Advertencia("Seleccione primero el catálogo que desea actualizar.", "Catálogos del SAT");
                return;
            }

            if (openFileDialogExcel.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            if (!Mensajes.Confirmar("Se actualizará el catálogo '" + catalogo.Nombre +
                "' con el contenido del archivo seleccionado. ¿Desea continuar?", "Importar actualización"))
            {
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                ResultadoImportacionSat resultado = _bll.ImportarActualizacion(catalogo.Clave, openFileDialogExcel.FileName);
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

        private void DgvCatalogosSat_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !DgvCatalogosSat.Columns.Contains("Activo"))
            {
                return;
            }

            object valor = DgvCatalogosSat.Rows[e.RowIndex].Cells["Activo"].Value;
            if (valor is bool && !(bool)valor)
            {
                e.CellStyle.ForeColor = Color.Gray;
            }
        }
    }
}
