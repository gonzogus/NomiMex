using NomiMex.Entidades.Catalogos;
using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Vistas;
using NomiMex.Negocio;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace NomiMex.Presentacion.Formularios
{
    /// <summary>Matriz de permisos por rol (CatPermiso / RelRolPermiso): un renglón por módulo y una casilla por acción.</summary>
    public partial class FrmRolesPermisos : Form
    {
        private const string Titulo = "Permisos por rol";

        private readonly RolPermisoBLL _bll = new RolPermisoBLL();
        private BindingList<PermisoModuloFila> _filas = new BindingList<PermisoModuloFila>();
        private CatRol _rolActual;
        private bool _cargando;
        private bool _cambios;

        public FrmRolesPermisos()
        {
            InitializeComponent();
            Icon = Marca.Icono;
        }

        private void FrmRolesPermisos_Load(object sender, EventArgs e)
        {
            try
            {
                _cargando = true;
                cmbRol.DisplayMember = "Descripcion";
                cmbRol.DataSource = _bll.ListarRoles();
                _cargando = false;
                CargarMatriz();
            }
            catch (Exception ex)
            {
                Enabled = false;
                Mensajes.Mostrar(ex, Titulo);
            }
            finally { _cargando = false; }
        }

        private CatRol RolSeleccionado => cmbRol.SelectedItem as CatRol;

        private void CargarMatriz()
        {
            CatRol rol = RolSeleccionado;
            if (rol == null) return;
            _rolActual = rol;
            _cargando = true;
            try
            {
                _filas = new BindingList<PermisoModuloFila>(_bll.ObtenerMatriz(rol));
                dgvPermisos.DataSource = _filas;
                bool editable = !RolPermisoBLL.EsRolAdministrador(rol) && ControlAcceso.Puede(ModuloSistema.Usuarios, AccionSistema.Escribir);
                dgvPermisos.ReadOnly = !editable;
                colModulo.ReadOnly = true;
                dgvPermisos.DefaultCellStyle.ForeColor = editable ? SystemColors.ControlText : Color.Gray;
                MarcarCambios(false);
                lblEstado.Text = RolPermisoBLL.EsRolAdministrador(rol)
                    ? "SUPERADMIN tiene acceso total y no se puede restringir."
                    : editable ? "Rol " + rol.Codigo + ": " + _filas.Count(f => f.Consultar) + " módulo(s) con acceso."
                               : "Solo consulta: su rol no puede modificar permisos.";
            }
            finally { _cargando = false; }
        }

        private void MarcarCambios(bool hay)
        {
            _cambios = hay;
            btnGuardar.Enabled = hay;
            btnDeshacer.Enabled = hay;
            if (hay) lblEstado.Text = "Hay cambios sin guardar.";
        }

        private void cmbRol_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_cargando) return;
            try
            {
                if (_cambios && !Mensajes.Confirmar("Hay cambios sin guardar en el rol anterior. ¿Desea descartarlos?", Titulo))
                {
                    _cargando = true;
                    cmbRol.SelectedItem = _rolActual;
                    _cargando = false;
                    return;
                }
                CargarMatriz();
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
            finally { _cargando = false; }
        }

        // La casilla se confirma al hacer clic para que el renglón se ajuste de inmediato.
        private void dgvPermisos_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvPermisos.IsCurrentCellDirty) dgvPermisos.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void dgvPermisos_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_cargando || e.RowIndex < 0) return;
            PermisoModuloFila fila = _filas[e.RowIndex];
            string columna = dgvPermisos.Columns[e.ColumnIndex].Name;
            if (columna != colConsultar.Name && (fila.Escribir || fila.Calcular || fila.Autorizar))
                fila.Consultar = true;
            if (columna == colConsultar.Name && !fila.Consultar)
                fila.Escribir = fila.Calcular = fila.Autorizar = false;
            dgvPermisos.InvalidateRow(e.RowIndex);
            MarcarCambios(true);
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                dgvPermisos.EndEdit();
                _bll.Guardar(RolSeleccionado, _filas);
                CargarMatriz();
                Mensajes.Informacion("Los permisos del rol se guardaron.", Titulo);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }

        private void btnDeshacer_Click(object sender, EventArgs e)
        {
            try { CargarMatriz(); }
            catch (Exception ex) { Mensajes.Mostrar(ex, Titulo); }
        }
    }
}
