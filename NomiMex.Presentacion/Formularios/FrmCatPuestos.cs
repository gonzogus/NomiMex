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
    public partial class FrmCatPuestos : Form
    {
        private enum ModoFormulario
        {
            Visualizacion,
            Nuevo,
            Edicion
        }

        private readonly PuestoBLL _puestoBll = new PuestoBLL();
        private List<CatPuesto> _puestos = new List<CatPuesto>();
        private int _empresaId;
        private int _puestoIdSeleccionado;
        private ModoFormulario _modoActual = ModoFormulario.Visualizacion;

        private bool EnEdicion => _modoActual == ModoFormulario.Nuevo || _modoActual == ModoFormulario.Edicion;

        public FrmCatPuestos()
        {
            InitializeComponent();
            Icon = Marca.Icono;
        }

        private void FrmCatPuestos_Load(object sender, EventArgs e)
        {
            try
            {
                _empresaId = SesionActual.ExigirEmpresaSeleccionada();
                new PrerrequisitosNomina().ExigirEmpresaActiva(_empresaId);
                lblEmpresaActual.Text = SesionActual.NombreEmpresa;
                CargarPuestos();
                SeleccionarPrimerPuestoOVacio();
            }
            catch (Exception ex)
            {
                Enabled = false;
                Mensajes.Mostrar(ex, "Catálogo de puestos");
            }
        }

        private void CargarPuestos()
        {
            SesionActual.ExigirEmpresa(_empresaId);
            _puestos = _puestoBll.Listar(_empresaId, false);
            AplicarFiltro();
        }

        private void AplicarFiltro()
        {
            List<CatPuesto> filtrados = _puestoBll.Filtrar(_puestos, txtBuscar.Text);
            dgvPuestos.DataSource = filtrados;
            lblConteo.Text = filtrados.Count + " de " + _puestos.Count + " registros";
        }

        private void SeleccionarPrimerPuestoOVacio()
        {
            if (dgvPuestos.Rows.Count > 0)
            {
                dgvPuestos.ClearSelection();
                dgvPuestos.Rows[0].Selected = true;
                if (dgvPuestos.Rows[0].DataBoundItem is CatPuesto fila)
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

        private void SeleccionarPuestoPorId(int puestoId)
        {
            for (int i = 0; i < dgvPuestos.Rows.Count; i++)
            {
                if (dgvPuestos.Rows[i].DataBoundItem is CatPuesto fila && fila.PuestoId == puestoId)
                {
                    dgvPuestos.ClearSelection();
                    dgvPuestos.Rows[i].Selected = true;
                    CargarFormulario(fila);
                    EstablecerModoFormulario(ModoFormulario.Visualizacion);
                    return;
                }
            }
            SeleccionarPrimerPuestoOVacio();
        }

        private void CargarFormulario(CatPuesto puesto)
        {
            SesionActual.ExigirEmpresa(puesto.EmpresaId);
            _puestoIdSeleccionado = puesto.PuestoId;
            txtClave.Text = puesto.Clave;
            txtDescripcion.Text = puesto.Descripcion;
            txtSalarioMin.Text = puesto.SalarioBandaMin.HasValue ? puesto.SalarioBandaMin.Value.ToString("0.00##") : string.Empty;
            txtSalarioMax.Text = puesto.SalarioBandaMax.HasValue ? puesto.SalarioBandaMax.Value.ToString("0.00##") : string.Empty;
            chkActivo.Checked = puesto.Activo;
        }

        private void LimpiarFormulario()
        {
            _puestoIdSeleccionado = 0;
            txtClave.Clear();
            txtDescripcion.Clear();
            txtSalarioMin.Clear();
            txtSalarioMax.Clear();
            chkActivo.Checked = true;
            dgvPuestos.ClearSelection();
        }

        private void EstablecerModoFormulario(ModoFormulario modo)
        {
            _modoActual = modo;
            bool habilitarCampos = EnEdicion;
            bool puedeEscribir = ControlAcceso.Puede(ModuloSistema.Puestos, AccionSistema.Escribir);
            bool hayEmpresa = _empresaId > 0;
            bool haySeleccion = _puestoIdSeleccionado > 0;

            EnableControles(habilitarCampos);

            btnNuevo.Enabled = !habilitarCampos && puedeEscribir && hayEmpresa;
            btnGuardar.Enabled = habilitarCampos && puedeEscribir;
            btnEditar.Enabled = !habilitarCampos && haySeleccion && puedeEscribir;
            btnEliminar.Enabled = !habilitarCampos && haySeleccion && puedeEscribir;
            btnCancelarEdicion.Enabled = habilitarCampos;

            grpDatos.Text = modo switch
            {
                ModoFormulario.Nuevo => "Nuevo puesto",
                ModoFormulario.Edicion => "Editando puesto",
                _ => haySeleccion ? "Detalle del puesto" : "Sin selección"
            };
        }

        private void EnableControles(bool habilitar)
        {
            txtClave.Enabled = habilitar;
            txtDescripcion.Enabled = habilitar;
            txtSalarioMin.Enabled = habilitar;
            txtSalarioMax.Enabled = habilitar;
            chkActivo.Enabled = habilitar;
        }

        private CatPuesto LeerFormulario()
        {
            SesionActual.ExigirEmpresa(_empresaId);
            return new CatPuesto
            {
                PuestoId = _puestoIdSeleccionado,
                EmpresaId = _empresaId,
                Clave = txtClave.Text,
                Descripcion = txtDescripcion.Text,
                SalarioBandaMin = Validador.DecimalOpcional(txtSalarioMin.Text, "Salario mínimo"),
                SalarioBandaMax = Validador.DecimalOpcional(txtSalarioMax.Text, "Salario máximo"),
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
                Mensajes.Mostrar(ex, "Catálogo de puestos");
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                bool esNuevo = _puestoIdSeleccionado <= 0;
                CatPuesto modelo = LeerFormulario();
                _puestoBll.Guardar(modelo);

                string claveGuardada = modelo.Clave?.Trim();
                CargarPuestos();

                CatPuesto guardado = _puestos.FirstOrDefault(p =>
                    (!esNuevo && p.PuestoId == modelo.PuestoId) ||
                    (esNuevo && string.Equals(p.Clave, claveGuardada, StringComparison.OrdinalIgnoreCase)));

                if (guardado != null)
                {
                    SeleccionarPuestoPorId(guardado.PuestoId);
                }
                else
                {
                    SeleccionarPrimerPuestoOVacio();
                }

                Mensajes.Informacion(
                    esNuevo ? "El puesto se guardó correctamente." : "El puesto se actualizó correctamente.",
                    "Catálogo de puestos");
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Catálogo de puestos");
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (_puestoIdSeleccionado <= 0)
            {
                Mensajes.Advertencia("Seleccione un puesto de la lista para editar.", "Catálogo de puestos");
                return;
            }

            EstablecerModoFormulario(ModoFormulario.Edicion);
            txtClave.Focus();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_puestoIdSeleccionado <= 0)
                {
                    Mensajes.Advertencia("Seleccione un puesto de la lista.", "Catálogo de puestos");
                    return;
                }

                if (!Mensajes.ConfirmarAccionCritica("El puesto se marcará como inactivo (eliminación lógica). ¿Desea continuar?", "Catálogo de puestos"))
                {
                    return;
                }

                int idActual = _puestoIdSeleccionado;
                _puestoBll.DesactivarLogico(idActual);
                CargarPuestos();
                SeleccionarPuestoPorId(idActual);
                Mensajes.Informacion("El puesto se desactivó correctamente.", "Catálogo de puestos");
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Catálogo de puestos");
            }
        }

        private void btnCancelarEdicion_Click(object sender, EventArgs e)
        {
            try
            {
                int idPrevio = _puestoIdSeleccionado;
                if (idPrevio > 0)
                {
                    SeleccionarPuestoPorId(idPrevio);
                }
                else
                {
                    SeleccionarPrimerPuestoOVacio();
                }
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Catálogo de puestos");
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
                Mensajes.Mostrar(ex, "Catálogo de puestos");
            }
        }

        private void dgvPuestos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            try
            {
                if (EnEdicion)
                {
                    if (!Mensajes.Confirmar("Hay cambios sin guardar. ¿Desea descartarlos y consultar el puesto seleccionado?", "Catálogo de puestos"))
                    {
                        return;
                    }
                }

                if (dgvPuestos.Rows[e.RowIndex].DataBoundItem is not CatPuesto puesto)
                {
                    return;
                }

                CargarFormulario(puesto);
                EstablecerModoFormulario(ModoFormulario.Visualizacion);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Catálogo de puestos");
            }
        }

        private void dgvPuestos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            CatPuesto puesto = dgvPuestos.Rows[e.RowIndex].DataBoundItem as CatPuesto;
            if (puesto != null && !puesto.Activo)
            {
                e.CellStyle.ForeColor = Color.Gray;
            }
        }
    }
}
