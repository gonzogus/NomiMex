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
    public partial class FrmCatUsuarios : Form
    {
        private readonly UsuarioBLL _usuarioBll = new UsuarioBLL();
        private List<CatUsuario> _usuarios = new List<CatUsuario>();
        private int _usuarioIdSeleccionado;

        public FrmCatUsuarios()
        {
            InitializeComponent();
            Icon = Marca.Icono;
        }

        private void FrmCatUsuarios_Load(object sender, EventArgs e)
        {
            try
            {
                foreach (CatRol rol in _usuarioBll.ListarRoles())
                {
                    clbRoles.Items.Add(rol.Codigo);
                }
                CargarUsuarios();
                LimpiarFormulario();
                if (DgvUsuarios.Rows.Count > 0)
                {
                    DgvUsuarios.Rows[0].Selected = true;
                    DgvUsuarios_CellClick(DgvUsuarios, new DataGridViewCellEventArgs(0, 0));
                }
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Usuarios y roles");
            }
        }

        private void CargarUsuarios()
        {
            _usuarios = _usuarioBll.Listar();
            AplicarFiltro();
        }

        private void AplicarFiltro()
        {
            List<CatUsuario> filtrados = _usuarioBll.Filtrar(_usuarios, TxtBuscar.Text);
            DgvUsuarios.DataSource = filtrados;
            LblConteo.Text = filtrados.Count + " de " + _usuarios.Count + " registros";
        }

        private void LimpiarFormulario()
        {
            _usuarioIdSeleccionado = 0;
            TxtUsuario.Clear();
            TxtNombreMostrar.Clear();
            TxtEmail.Clear();
            TxtContrasena.Clear();
            TxtConfirmacion.Clear();
            ChkRequiereCambio.Checked = false;
            ChkActivo.Checked = true;
            ChkBloqueado.Checked = false;
            for (int i = 0; i < clbRoles.Items.Count; i++)
            {
                clbRoles.SetItemChecked(i, false);
            }
            DgvUsuarios.ClearSelection();
            ActualizarBotones();
            TxtUsuario.Focus();
        }

        private void ActualizarBotones()
        {
            bool puedeEscribir = ControlAcceso.Puede(ModuloSistema.Usuarios, AccionSistema.Escribir);
            bool haySeleccion = _usuarioIdSeleccionado > 0;
            BtnGuardar.Enabled = puedeEscribir && !haySeleccion;
            BtnEditar.Enabled = puedeEscribir && haySeleccion;
            BtnEliminar.Enabled = puedeEscribir && haySeleccion;
            TxtUsuario.ReadOnly = haySeleccion;
            GrpDatos.Text = haySeleccion ? "Editando usuario" : "Nuevo usuario";
        }

        private CatUsuario LeerFormulario()
        {
            return new CatUsuario
            {
                UsuarioId = _usuarioIdSeleccionado,
                NombreUsuario = TxtUsuario.Text,
                NombreMostrar = TxtNombreMostrar.Text,
                Email = TxtEmail.Text,
                RequiereCambioPwd = ChkRequiereCambio.Checked,
                Activo = ChkActivo.Checked,
                Bloqueado = ChkBloqueado.Checked
            };
        }

        private List<string> LeerRoles()
        {
            return clbRoles.CheckedItems.Cast<string>().ToList();
        }

        private void Guardar(string mensajeExito)
        {
            try
            {
                _usuarioBll.Guardar(LeerFormulario(), TxtContrasena.Text, TxtConfirmacion.Text, LeerRoles());
                CargarUsuarios();
                LimpiarFormulario();
                Mensajes.Informacion(mensajeExito, "Usuarios y roles");
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Usuarios y roles");
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            Guardar("El usuario se guardó correctamente.");
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            Guardar("El usuario se actualizó correctamente.");
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_usuarioIdSeleccionado <= 0)
                {
                    Mensajes.Advertencia("Seleccione un usuario de la lista.", "Usuarios y roles");
                    return;
                }

                if (!Mensajes.Confirmar("El usuario se marcará como inactivo y se cerrarán sus sesiones (eliminación lógica). ¿Desea continuar?", "Usuarios y roles"))
                {
                    return;
                }

                _usuarioBll.DesactivarLogico(_usuarioIdSeleccionado);
                CargarUsuarios();
                LimpiarFormulario();
                Mensajes.Informacion("El usuario se desactivó correctamente.", "Usuarios y roles");
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Usuarios y roles");
            }
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            TxtBuscar.Clear();
            AplicarFiltro();
            LimpiarFormulario();
        }

        private void TxtBuscar_TextChanged(object sender, EventArgs e)
        {
            try
            {
                AplicarFiltro();
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Usuarios y roles");
            }
        }

        private void DgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            CatUsuario usuario = DgvUsuarios.Rows[e.RowIndex].DataBoundItem as CatUsuario;
            if (usuario == null)
            {
                return;
            }

            _usuarioIdSeleccionado = usuario.UsuarioId;
            TxtUsuario.Text = usuario.NombreUsuario;
            TxtNombreMostrar.Text = usuario.NombreMostrar;
            TxtEmail.Text = usuario.Email;
            TxtContrasena.Clear();
            TxtConfirmacion.Clear();
            ChkRequiereCambio.Checked = usuario.RequiereCambioPwd;
            ChkActivo.Checked = usuario.Activo;
            ChkBloqueado.Checked = usuario.Bloqueado;

            string[] codigos = (usuario.RolesTexto ?? string.Empty).Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < clbRoles.Items.Count; i++)
            {
                clbRoles.SetItemChecked(i, codigos.Contains((string)clbRoles.Items[i]));
            }
            ActualizarBotones();
        }

        private void DgvUsuarios_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            CatUsuario usuario = DgvUsuarios.Rows[e.RowIndex].DataBoundItem as CatUsuario;
            if (usuario == null)
            {
                return;
            }

            if (!usuario.Activo)
            {
                e.CellStyle.ForeColor = Color.Gray;
            }

            if (DgvUsuarios.Columns[e.ColumnIndex] == colUltimoAcceso && usuario.UltimoAccesoUtc.HasValue)
            {
                DateTime local = DateTime.SpecifyKind(usuario.UltimoAccesoUtc.Value, DateTimeKind.Utc).ToLocalTime();
                e.Value = local.ToString("dd/MM/yyyy HH:mm");
                e.FormattingApplied = true;
            }
        }
    }
}
