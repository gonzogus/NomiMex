using NomiMex.Entidades.Catalogos;
using NomiMex.Entidades.Constantes;
using NomiMex.Negocio;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace NomiMex.Presentacion.Formularios
{
    public partial class FrmCatCentrosCosto : Form
    {
        private enum ModoFormulario
        {
            Visualizacion,
            Nuevo,
            Edicion
        }

        private readonly CentroCostoBLL _centroCostoBll = new CentroCostoBLL();
        private List<CatCentroCosto> _centrosCosto = new List<CatCentroCosto>();
        private int _centroCostoIdSeleccionado;
        private ModoFormulario _modoActual = ModoFormulario.Visualizacion;

        private bool EnEdicion => _modoActual == ModoFormulario.Nuevo || _modoActual == ModoFormulario.Edicion;

        public FrmCatCentrosCosto()
        {
            InitializeComponent();
            Icon = Marca.Icono;
        }

        private void FrmCatCentrosCosto_Load(object sender, EventArgs e)
        {
            try
            {
                CargarCentrosCosto();
                SeleccionarPrimeroOVacio();
            }
            catch (Exception ex)
            {
                Enabled = false;
                Mensajes.Mostrar(ex, "Catálogo de centros de costo");
            }
        }

        private void CargarCentrosCosto()
        {
            _centrosCosto = _centroCostoBll.Listar(false);
            AplicarFiltro();
        }

        private void AplicarFiltro()
        {
            List<CatCentroCosto> filtrados = _centroCostoBll.Filtrar(_centrosCosto, TxtBuscar.Text);
            DgvCentrosCosto.DataSource = filtrados;
            LblConteo.Text = filtrados.Count + " de " + _centrosCosto.Count + " registros";
        }

        private void SeleccionarPrimeroOVacio()
        {
            if (DgvCentrosCosto.Rows.Count > 0)
            {
                DgvCentrosCosto.ClearSelection();
                DgvCentrosCosto.Rows[0].Selected = true;
                if (DgvCentrosCosto.Rows[0].DataBoundItem is CatCentroCosto fila)
                {
                    CargarFormulario(fila);
                }
            }
            else
            {
                LimpiarFormulario();
            }
            EstablecerModoFormulario(ModoFormulario.Visualizacion);
        }

        private void SeleccionarPorId(int centroCostoId)
        {
            for (int i = 0; i < DgvCentrosCosto.Rows.Count; i++)
            {
                if (DgvCentrosCosto.Rows[i].DataBoundItem is CatCentroCosto fila && fila.CentroCostoId == centroCostoId)
                {
                    DgvCentrosCosto.ClearSelection();
                    DgvCentrosCosto.Rows[i].Selected = true;
                    CargarFormulario(fila);
                    EstablecerModoFormulario(ModoFormulario.Visualizacion);
                    return;
                }
            }
            SeleccionarPrimeroOVacio();
        }

        private void CargarFormulario(CatCentroCosto centroCosto)
        {
            _centroCostoIdSeleccionado = centroCosto.CentroCostoId;
            TxtClave.Text = centroCosto.Clave;
            TxtDescripcion.Text = centroCosto.Descripcion;
            ChkActivo.Checked = centroCosto.Activo;
        }

        private void LimpiarFormulario()
        {
            _centroCostoIdSeleccionado = 0;
            TxtClave.Clear();
            TxtDescripcion.Clear();
            ChkActivo.Checked = true;
            DgvCentrosCosto.ClearSelection();
        }

        private void EstablecerModoFormulario(ModoFormulario modo)
        {
            _modoActual = modo;
            bool habilitarCampos = EnEdicion;
            bool puedeEscribir = ControlAcceso.Puede(ModuloSistema.CentrosCosto, AccionSistema.Escribir);
            bool haySeleccion = _centroCostoIdSeleccionado > 0;

            EnableControles(habilitarCampos);

            BtnNuevo.Enabled = !habilitarCampos && puedeEscribir;
            BtnGuardar.Enabled = habilitarCampos && puedeEscribir;
            BtnEditar.Enabled = !habilitarCampos && haySeleccion && puedeEscribir;
            BtnEliminar.Enabled = !habilitarCampos && haySeleccion && puedeEscribir;
            BtnCancelarEdicion.Enabled = habilitarCampos;

            GrpDatos.Text = modo switch
            {
                ModoFormulario.Nuevo => "Nuevo centro de costo",
                ModoFormulario.Edicion => "Editando centro de costo",
                _ => haySeleccion ? "Detalle del centro de costo" : "Sin selección"
            };
        }

        private void EnableControles(bool habilitar)
        {
            TxtClave.Enabled = habilitar;
            TxtDescripcion.Enabled = habilitar;
            ChkActivo.Enabled = habilitar;
        }

        private CatCentroCosto LeerFormulario()
        {
            return new CatCentroCosto
            {
                CentroCostoId = _centroCostoIdSeleccionado,
                Clave = TxtClave.Text,
                Descripcion = TxtDescripcion.Text,
                Activo = ChkActivo.Checked
            };
        }

        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            try
            {
                LimpiarFormulario();
                EstablecerModoFormulario(ModoFormulario.Nuevo);
                TxtClave.Focus();
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Catálogo de centros de costo");
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                bool esNuevo = _centroCostoIdSeleccionado <= 0;
                CatCentroCosto modelo = LeerFormulario();
                _centroCostoBll.Guardar(modelo);

                string claveGuardada = modelo.Clave?.Trim();
                CargarCentrosCosto();

                CatCentroCosto guardado = _centrosCosto.FirstOrDefault(d =>
                    (!esNuevo && d.CentroCostoId == modelo.CentroCostoId) ||
                    (esNuevo && string.Equals(d.Clave, claveGuardada, StringComparison.OrdinalIgnoreCase)));

                if (guardado != null)
                {
                    SeleccionarPorId(guardado.CentroCostoId);
                }
                else
                {
                    SeleccionarPrimeroOVacio();
                }

                Mensajes.Informacion(
                    esNuevo ? "El centro de costo se guardó correctamente." : "El centro de costo se actualizó correctamente.",
                    "Catálogo de centros de costo");
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Catálogo de centros de costo");
            }
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (_centroCostoIdSeleccionado <= 0)
            {
                Mensajes.Advertencia("Seleccione un centro de costo de la lista para editar.", "Catálogo de centros de costo");
                return;
            }

            EstablecerModoFormulario(ModoFormulario.Edicion);
            TxtClave.Focus();
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_centroCostoIdSeleccionado <= 0)
                {
                    Mensajes.Advertencia("Seleccione un centro de costo de la lista.", "Catálogo de centros de costo");
                    return;
                }

                if (!Mensajes.Confirmar("El centro de costo se marcará como inactivo (eliminación lógica). ¿Desea continuar?", "Catálogo de centros de costo"))
                {
                    return;
                }

                int idActual = _centroCostoIdSeleccionado;
                _centroCostoBll.DesactivarLogico(idActual);
                CargarCentrosCosto();
                SeleccionarPorId(idActual);
                Mensajes.Informacion("El centro de costo se desactivó correctamente.", "Catálogo de centros de costo");
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Catálogo de centros de costo");
            }
        }

        private void BtnCancelarEdicion_Click(object sender, EventArgs e)
        {
            try
            {
                int idPrevio = _centroCostoIdSeleccionado;
                if (idPrevio > 0)
                {
                    SeleccionarPorId(idPrevio);
                }
                else
                {
                    SeleccionarPrimeroOVacio();
                }
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Catálogo de centros de costo");
            }
        }

        private void TxtBuscar_TextChanged(object sender, EventArgs e)
        {
            try
            {
                AplicarFiltro();
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Catálogo de centros de costo");
            }
        }

        private void DgvCentrosCosto_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            try
            {
                if (EnEdicion)
                {
                    if (!Mensajes.Confirmar("Hay cambios sin guardar. ¿Desea descartarlos y consultar el centro de costo seleccionado?", "Catálogo de centros de costo"))
                    {
                        return;
                    }
                }

                if (DgvCentrosCosto.Rows[e.RowIndex].DataBoundItem is not CatCentroCosto centroCosto)
                {
                    return;
                }

                CargarFormulario(centroCosto);
                EstablecerModoFormulario(ModoFormulario.Visualizacion);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Catálogo de centros de costo");
            }
        }

        private void DgvCentrosCosto_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            CatCentroCosto centroCosto = DgvCentrosCosto.Rows[e.RowIndex].DataBoundItem as CatCentroCosto;
            if (centroCosto != null && !centroCosto.Activo)
            {
                e.CellStyle.ForeColor = Color.Gray;
            }
        }
    }
}