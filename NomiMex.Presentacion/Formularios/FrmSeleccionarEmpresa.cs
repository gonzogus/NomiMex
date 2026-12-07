using NomiMex.Entidades.Catalogos;
using NomiMex.Entidades.Constantes;
using NomiMex.Negocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace NomiMex.Presentacion.Formularios
{
    public partial class FrmSeleccionarEmpresa : Form
    {
        private readonly EmpresaBLL _empresaBll = new EmpresaBLL();
        private List<CatEmpresa> _empresas = new List<CatEmpresa>();

        public event EventHandler EmpresaSeleccionada;

        public FrmSeleccionarEmpresa()
        {
            InitializeComponent();
            Icon = Marca.Icono;
        }

        private void FrmSeleccionarEmpresa_Load(object sender, EventArgs e)
        {
            btnNueva.Enabled = ControlAcceso.Puede(ModuloSistema.Empresa, AccionSistema.Escribir);
            if (CargarEmpresas() && _empresas.Count == 0 && btnNueva.Enabled)
                BeginInvoke(new Action(CrearEmpresa));
        }

        private bool CargarEmpresas()
        {
            try
            {
                ControlAcceso.Exigir(ModuloSistema.Empresa, AccionSistema.Consultar);
                _empresas = _empresaBll.Listar(true);
                Filtrar();
                lblEstado.Text = _empresas.Count == 0
                    ? (btnNueva.Enabled ? "No hay empresas activas. Registre una empresa para comenzar."
                        : "No hay empresas activas. Solicite a un administrador que registre o active una empresa.")
                    : "Abra una empresa. Todos los módulos operativos usarán esa misma empresa.";
                return true;
            }
            catch (Exception ex)
            {
                dgvEmpresas.DataSource = null;
                btnSeleccionar.Enabled = false;
                lblEstado.Text = "No se pudo cargar la lista de empresas.";
                Mensajes.Mostrar(ex, Text);
                return false;
            }
        }

        private void Filtrar()
        {
            string texto = txtBuscar.Text.Trim();
            dgvEmpresas.DataSource = _empresas.Where(e => e.RazonSocial.IndexOf(texto, StringComparison.OrdinalIgnoreCase) >= 0 ||
                e.RFC.IndexOf(texto, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            dgvEmpresas.ClearSelection();
            btnSeleccionar.Enabled = false;
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            Filtrar();
        }

        private void dgvEmpresas_SelectionChanged(object sender, EventArgs e)
        {
            btnSeleccionar.Enabled = dgvEmpresas.SelectedRows.Count > 0;
        }

        private void dgvEmpresas_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) Seleccionar();
        }

        private void btnSeleccionar_Click(object sender, EventArgs e)
        {
            Seleccionar();
        }

        private void btnNueva_Click(object sender, EventArgs e)
        {
            CrearEmpresa();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarEmpresas();
        }

        private void Seleccionar()
        {
            try
            {
                CatEmpresa empresa = dgvEmpresas.SelectedRows.Count == 0 ? null : dgvEmpresas.SelectedRows[0].DataBoundItem as CatEmpresa;
                if (empresa == null) throw new ExcepcionNegocio("Seleccione una empresa de la lista.");
                _empresaBll.SeleccionarParaSesion(empresa.EmpresaId);
                EmpresaSeleccionada?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Text); }
        }

        private void CrearEmpresa()
        {
            try
            {
                ControlAcceso.Exigir(ModuloSistema.Empresa, AccionSistema.Escribir);
                using (var formulario = new FrmCatEmpresa(true))
                    formulario.ShowDialog(this);
                CargarEmpresas();
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, Text); }
        }
    }
}
