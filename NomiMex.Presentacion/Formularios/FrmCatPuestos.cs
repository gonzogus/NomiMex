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
                LblEmpresaActual.Text = SesionActual.NombreEmpresa;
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
            List<CatPuesto> filtrados = _puestoBll.Filtrar(_puestos, TxtBuscar.Text);
            DgvPuestos.DataSource = filtrados;
            LblConteo.Text = filtrados.Count + " de " + _puestos.Count + " registros";
        }

        private void SeleccionarPrimerPuestoOVacio()
        {
            if (DgvPuestos.Rows.Count > 0)
            {
                DgvPuestos.ClearSelection();
                DgvPuestos.Rows[0].Selected = true;
                if (DgvPuestos.Rows[0].DataBoundItem is CatPuesto fila)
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
            for (int i = 0; i < DgvPuestos.Rows.Count; i++)
            {
                if (DgvPuestos.Rows[i].DataBoundItem is CatPuesto fila && fila.PuestoId == puestoId)
                {
                    DgvPuestos.ClearSelection();
                    DgvPuestos.Rows[i].Selected = true;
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
            TxtClave.Text = puesto.Clave;
            TxtDescripcion.Text = puesto.Descripcion;
            TxtSalarioMin.Text = puesto.SalarioBandaMin.HasValue ? puesto.SalarioBandaMin.Value.ToString("0.00##") : string.Empty;
            TxtSalarioMax.Text = puesto.SalarioBandaMax.HasValue ? puesto.SalarioBandaMax.Value.ToString("0.00##") : string.Empty;
            ChkActivo.Checked = puesto.Activo;
        }

        private void LimpiarFormulario()
        {
            _puestoIdSeleccionado = 0;
            TxtClave.Clear();
            TxtDescripcion.Clear();
            TxtSalarioMin.Clear();
            TxtSalarioMax.Clear();
            ChkActivo.Checked = true;
            DgvPuestos.ClearSelection();
        }

        private void EstablecerModoFormulario(ModoFormulario modo)
        {
            _modoActual = modo;
            bool habilitarCampos = EnEdicion;
            bool puedeEscribir = ControlAcceso.Puede(ModuloSistema.Puestos, AccionSistema.Escribir);
            bool hayEmpresa = _empresaId > 0;
            bool haySeleccion = _puestoIdSeleccionado > 0;

            EnableControles(habilitarCampos);

            BtnNuevo.Enabled = !habilitarCampos && puedeEscribir && hayEmpresa;
            BtnGuardar.Enabled = habilitarCampos && puedeEscribir;
            BtnEditar.Enabled = !habilitarCampos && haySeleccion && puedeEscribir;
            BtnEliminar.Enabled = !habilitarCampos && haySeleccion && puedeEscribir;
            BtnCancelarEdicion.Enabled = habilitarCampos;

            GrpDatos.Text = modo switch
            {
                ModoFormulario.Nuevo => "Nuevo puesto",
                ModoFormulario.Edicion => "Editando puesto",
                _ => haySeleccion ? "Detalle del puesto" : "Sin selección"
            };
        }

        private void EnableControles(bool habilitar)
        {
            TxtClave.Enabled = habilitar;
            TxtDescripcion.Enabled = habilitar;
            TxtSalarioMin.Enabled = habilitar;
            TxtSalarioMax.Enabled = habilitar;
            ChkActivo.Enabled = habilitar;
        }

        private CatPuesto LeerFormulario()
        {
            SesionActual.ExigirEmpresa(_empresaId);
            return new CatPuesto
            {
                PuestoId = _puestoIdSeleccionado,
                EmpresaId = _empresaId,
                Clave = TxtClave.Text,
                Descripcion = TxtDescripcion.Text,
                SalarioBandaMin = Validador.DecimalOpcional(TxtSalarioMin.Text, "Salario mínimo"),
                SalarioBandaMax = Validador.DecimalOpcional(TxtSalarioMax.Text, "Salario máximo"),
                Activo = ChkActivo.Checked
            };
        }

        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            try
            {
                SesionActual.ExigirEmpresa(_empresaId);
                LimpiarFormulario();
                EstablecerModoFormulario(ModoFormulario.Nuevo);
                TxtClave.Focus();
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Catálogo de puestos");
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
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

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (_puestoIdSeleccionado <= 0)
            {
                Mensajes.Advertencia("Seleccione un puesto de la lista para editar.", "Catálogo de puestos");
                return;
            }

            EstablecerModoFormulario(ModoFormulario.Edicion);
            TxtClave.Focus();
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_puestoIdSeleccionado <= 0)
                {
                    Mensajes.Advertencia("Seleccione un puesto de la lista.", "Catálogo de puestos");
                    return;
                }

                if (!Mensajes.Confirmar("El puesto se marcará como inactivo (eliminación lógica). ¿Desea continuar?", "Catálogo de puestos"))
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

        private void BtnCancelarEdicion_Click(object sender, EventArgs e)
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

        private void TxtBuscar_TextChanged(object sender, EventArgs e)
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

        private void DgvPuestos_CellClick(object sender, DataGridViewCellEventArgs e)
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

                if (DgvPuestos.Rows[e.RowIndex].DataBoundItem is not CatPuesto puesto)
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

        private void DgvPuestos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            CatPuesto puesto = DgvPuestos.Rows[e.RowIndex].DataBoundItem as CatPuesto;
            if (puesto != null && !puesto.Activo)
            {
                e.CellStyle.ForeColor = Color.Gray;
            }
        }
    }
}
