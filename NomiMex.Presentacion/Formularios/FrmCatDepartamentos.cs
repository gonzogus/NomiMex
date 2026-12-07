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
    public partial class FrmCatDepartamentos : Form
    {
        private enum ModoFormulario
        {
            Visualizacion,
            Nuevo,
            Edicion
        }

        private readonly DepartamentoBLL _departamentoBll = new DepartamentoBLL();
        private List<CatDepartamento> _departamentos = new List<CatDepartamento>();
        private int _empresaId;
        private int _departamentoIdSeleccionado;
        private ModoFormulario _modoActual = ModoFormulario.Visualizacion;

        private bool EnEdicion => _modoActual == ModoFormulario.Nuevo || _modoActual == ModoFormulario.Edicion;

        public FrmCatDepartamentos()
        {
            InitializeComponent();
            Icon = Marca.Icono;
        }

        private void FrmCatDepartamentos_Load(object sender, EventArgs e)
        {
            try
            {
                _empresaId = SesionActual.ExigirEmpresaSeleccionada();
                new PrerrequisitosNomina().ExigirEmpresaActiva(_empresaId);
                lblEmpresaActual.Text = SesionActual.NombreEmpresa;
                CargarDepartamentos();
                SeleccionarPrimerDepartamentoOVacio();
            }
            catch (Exception ex)
            {
                Enabled = false;
                Mensajes.Mostrar(ex, "Catálogo de departamentos");
            }
        }

        private void CargarDepartamentos()
        {
            SesionActual.ExigirEmpresa(_empresaId);
            _departamentos = _departamentoBll.Listar(_empresaId, false);
            AplicarFiltro();
        }

        private void AplicarFiltro()
        {
            List<CatDepartamento> filtrados = _departamentoBll.Filtrar(_departamentos, txtBuscar.Text);
            dgvDepartamentos.DataSource = filtrados;
            lblConteo.Text = filtrados.Count + " de " + _departamentos.Count + " registros";
        }

        private void SeleccionarPrimerDepartamentoOVacio()
        {
            if (dgvDepartamentos.Rows.Count > 0)
            {
                dgvDepartamentos.ClearSelection();
                dgvDepartamentos.Rows[0].Selected = true;
                if (dgvDepartamentos.Rows[0].DataBoundItem is CatDepartamento fila)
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

        private void SeleccionarDepartamentoPorId(int departamentoId)
        {
            for (int i = 0; i < dgvDepartamentos.Rows.Count; i++)
            {
                if (dgvDepartamentos.Rows[i].DataBoundItem is CatDepartamento fila && fila.DepartamentoId == departamentoId)
                {
                    dgvDepartamentos.ClearSelection();
                    dgvDepartamentos.Rows[i].Selected = true;
                    CargarFormulario(fila);
                    EstablecerModoFormulario(ModoFormulario.Visualizacion);
                    return;
                }
            }
            SeleccionarPrimerDepartamentoOVacio();
        }

        private void CargarFormulario(CatDepartamento departamento)
        {
            SesionActual.ExigirEmpresa(departamento.EmpresaId);
            _departamentoIdSeleccionado = departamento.DepartamentoId;
            txtClave.Text = departamento.Clave;
            txtDescripcion.Text = departamento.Descripcion;
            chkActivo.Checked = departamento.Activo;
        }

        private void LimpiarFormulario()
        {
            _departamentoIdSeleccionado = 0;
            txtClave.Clear();
            txtDescripcion.Clear();
            chkActivo.Checked = true;
            dgvDepartamentos.ClearSelection();
        }

        private void EstablecerModoFormulario(ModoFormulario modo)
        {
            _modoActual = modo;
            bool habilitarCampos = EnEdicion;
            bool puedeEscribir = ControlAcceso.Puede(ModuloSistema.Departamentos, AccionSistema.Escribir);
            bool hayEmpresa = _empresaId > 0;
            bool haySeleccion = _departamentoIdSeleccionado > 0;

            EnableControles(habilitarCampos);

            btnNuevo.Enabled = !habilitarCampos && puedeEscribir && hayEmpresa;
            btnGuardar.Enabled = habilitarCampos && puedeEscribir;
            btnEditar.Enabled = !habilitarCampos && haySeleccion && puedeEscribir;
            btnEliminar.Enabled = !habilitarCampos && haySeleccion && puedeEscribir;
            btnCancelarEdicion.Enabled = habilitarCampos;

            grpDatos.Text = modo switch
            {
                ModoFormulario.Nuevo => "Nuevo departamento",
                ModoFormulario.Edicion => "Editando departamento",
                _ => haySeleccion ? "Detalle del departamento" : "Sin selección"
            };
        }

        private void EnableControles(bool habilitar)
        {
            txtClave.Enabled = habilitar;
            txtDescripcion.Enabled = habilitar;
            chkActivo.Enabled = habilitar;
        }

        private CatDepartamento LeerFormulario()
        {
            SesionActual.ExigirEmpresa(_empresaId);
            return new CatDepartamento
            {
                DepartamentoId = _departamentoIdSeleccionado,
                EmpresaId = _empresaId,
                Clave = txtClave.Text,
                Descripcion = txtDescripcion.Text,
                Activo = chkActivo.Checked
            };
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            try
            {
                SesionActual.ExigirEmpresa(_empresaId);
                LimpiarFormulario();
                EstablecerModoFormulario(ModoFormulario.Nuevo);
                txtClave.Focus();
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Catálogo de departamentos");
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                bool esNuevo = _departamentoIdSeleccionado <= 0;
                CatDepartamento modelo = LeerFormulario();
                _departamentoBll.Guardar(modelo);

                string claveGuardada = modelo.Clave?.Trim();
                CargarDepartamentos();

                CatDepartamento guardado = _departamentos.FirstOrDefault(d =>
                    (!esNuevo && d.DepartamentoId == modelo.DepartamentoId) ||
                    (esNuevo && string.Equals(d.Clave, claveGuardada, StringComparison.OrdinalIgnoreCase)));

                if (guardado != null)
                {
                    SeleccionarDepartamentoPorId(guardado.DepartamentoId);
                }
                else
                {
                    SeleccionarPrimerDepartamentoOVacio();
                }

                Mensajes.Informacion(
                    esNuevo ? "El departamento se guardó correctamente." : "El departamento se actualizó correctamente.",
                    "Catálogo de departamentos");
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Catálogo de departamentos");
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (_departamentoIdSeleccionado <= 0)
            {
                Mensajes.Advertencia("Seleccione un departamento de la lista para editar.", "Catálogo de departamentos");
                return;
            }

            EstablecerModoFormulario(ModoFormulario.Edicion);
            txtClave.Focus();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_departamentoIdSeleccionado <= 0)
                {
                    Mensajes.Advertencia("Seleccione un departamento de la lista.", "Catálogo de departamentos");
                    return;
                }

                if (!Mensajes.ConfirmarAccionCritica("El departamento se marcará como inactivo (eliminación lógica). ¿Desea continuar?", "Catálogo de departamentos"))
                {
                    return;
                }

                int idActual = _departamentoIdSeleccionado;
                _departamentoBll.DesactivarLogico(idActual);
                CargarDepartamentos();
                SeleccionarDepartamentoPorId(idActual);
                Mensajes.Informacion("El departamento se desactivó correctamente.", "Catálogo de departamentos");
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Catálogo de departamentos");
            }
        }

        private void btnCancelarEdicion_Click(object sender, EventArgs e)
        {
            try
            {
                int idPrevio = _departamentoIdSeleccionado;
                if (idPrevio > 0)
                {
                    SeleccionarDepartamentoPorId(idPrevio);
                }
                else
                {
                    SeleccionarPrimerDepartamentoOVacio();
                }
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Catálogo de departamentos");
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
                Mensajes.Mostrar(ex, "Catálogo de departamentos");
            }
        }

        private void dgvDepartamentos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            try
            {
                if (EnEdicion)
                {
                    if (!Mensajes.Confirmar("Hay cambios sin guardar. ¿Desea descartarlos y consultar el departamento seleccionado?", "Catálogo de departamentos"))
                    {
                        return;
                    }
                }

                if (dgvDepartamentos.Rows[e.RowIndex].DataBoundItem is not CatDepartamento departamento)
                {
                    return;
                }

                CargarFormulario(departamento);
                EstablecerModoFormulario(ModoFormulario.Visualizacion);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Catálogo de departamentos");
            }
        }

        private void dgvDepartamentos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            CatDepartamento departamento = dgvDepartamentos.Rows[e.RowIndex].DataBoundItem as CatDepartamento;
            if (departamento != null && !departamento.Activo)
            {
                e.CellStyle.ForeColor = Color.Gray;
            }
        }
    }
}
