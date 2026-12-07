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
            List<CatCentroCosto> filtrados = _centroCostoBll.Filtrar(_centrosCosto, txtBuscar.Text);
            dgvCentrosCosto.DataSource = filtrados;
            lblConteo.Text = filtrados.Count + " de " + _centrosCosto.Count + " registros";
        }

        private void SeleccionarPrimeroOVacio()
        {
            if (dgvCentrosCosto.Rows.Count > 0)
            {
                dgvCentrosCosto.ClearSelection();
                dgvCentrosCosto.Rows[0].Selected = true;
                if (dgvCentrosCosto.Rows[0].DataBoundItem is CatCentroCosto fila)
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
            for (int i = 0; i < dgvCentrosCosto.Rows.Count; i++)
            {
                if (dgvCentrosCosto.Rows[i].DataBoundItem is CatCentroCosto fila && fila.CentroCostoId == centroCostoId)
                {
                    dgvCentrosCosto.ClearSelection();
                    dgvCentrosCosto.Rows[i].Selected = true;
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
            txtClave.Text = centroCosto.Clave;
            txtDescripcion.Text = centroCosto.Descripcion;
            chkActivo.Checked = centroCosto.Activo;
        }

        private void LimpiarFormulario()
        {
            _centroCostoIdSeleccionado = 0;
            txtClave.Clear();
            txtDescripcion.Clear();
            chkActivo.Checked = true;
            dgvCentrosCosto.ClearSelection();
        }

        private void EstablecerModoFormulario(ModoFormulario modo)
        {
            _modoActual = modo;
            bool habilitarCampos = EnEdicion;
            bool puedeEscribir = ControlAcceso.Puede(ModuloSistema.CentrosCosto, AccionSistema.Escribir);
            bool haySeleccion = _centroCostoIdSeleccionado > 0;

            EnableControles(habilitarCampos);

            btnNuevo.Enabled = !habilitarCampos && puedeEscribir;
            btnGuardar.Enabled = habilitarCampos && puedeEscribir;
            btnEditar.Enabled = !habilitarCampos && haySeleccion && puedeEscribir;
            btnEliminar.Enabled = !habilitarCampos && haySeleccion && puedeEscribir;
            btnCancelarEdicion.Enabled = habilitarCampos;

            grpDatos.Text = modo switch
            {
                ModoFormulario.Nuevo => "Nuevo centro de costo",
                ModoFormulario.Edicion => "Editando centro de costo",
                _ => haySeleccion ? "Detalle del centro de costo" : "Sin selección"
            };
        }

        private void EnableControles(bool habilitar)
        {
            txtClave.Enabled = habilitar;
            txtDescripcion.Enabled = habilitar;
            chkActivo.Enabled = habilitar;
        }

        private CatCentroCosto LeerFormulario()
        {
            return new CatCentroCosto
            {
                CentroCostoId = _centroCostoIdSeleccionado,
                Clave = txtClave.Text,
                Descripcion = txtDescripcion.Text,
                Activo = chkActivo.Checked
            };
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            try
            {
                LimpiarFormulario();
                EstablecerModoFormulario(ModoFormulario.Nuevo);
                txtClave.Focus();
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Catálogo de centros de costo");
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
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

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (_centroCostoIdSeleccionado <= 0)
            {
                Mensajes.Advertencia("Seleccione un centro de costo de la lista para editar.", "Catálogo de centros de costo");
                return;
            }

            EstablecerModoFormulario(ModoFormulario.Edicion);
            txtClave.Focus();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_centroCostoIdSeleccionado <= 0)
                {
                    Mensajes.Advertencia("Seleccione un centro de costo de la lista.", "Catálogo de centros de costo");
                    return;
                }

                if (!Mensajes.ConfirmarAccionCritica("El centro de costo se marcará como inactivo (eliminación lógica). ¿Desea continuar?", "Catálogo de centros de costo"))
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

        private void btnCancelarEdicion_Click(object sender, EventArgs e)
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

        private void txtBuscar_TextChanged(object sender, EventArgs e)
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

        private void dgvCentrosCosto_CellClick(object sender, DataGridViewCellEventArgs e)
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

                if (dgvCentrosCosto.Rows[e.RowIndex].DataBoundItem is not CatCentroCosto centroCosto)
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

        private void dgvCentrosCosto_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            CatCentroCosto centroCosto = dgvCentrosCosto.Rows[e.RowIndex].DataBoundItem as CatCentroCosto;
            if (centroCosto != null && !centroCosto.Activo)
            {
                e.CellStyle.ForeColor = Color.Gray;
            }
        }
    }
}
