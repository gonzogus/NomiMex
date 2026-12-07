using NomiMex.Negocio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace NomiMex.Presentacion.Formularios
{
    public partial class FrmSeleccionarEmpleadoPeriodo : Form
    {
        private readonly int _empresaId;
        private readonly int _periodoId;
        private readonly PeriodoBLL _periodoBll = new PeriodoBLL();
        private DataTable _tablaEmpleados;

        public IList<int> EmpleadoIdsSeleccionados { get; private set; }

        public FrmSeleccionarEmpleadoPeriodo(int empresaId, int periodoId)
        {
            InitializeComponent();
            Icon = Marca.Icono;
            _empresaId = empresaId;
            _periodoId = periodoId;
            EmpleadoIdsSeleccionados = new List<int>();
        }

        private void FrmSeleccionarEmpleadoPeriodo_Load(object sender, EventArgs e)
        {
            CargarEmpleadosDisponibles();
        }

        private void CargarEmpleadosDisponibles()
        {
            try
            {
                SesionActual.ExigirEmpresa(_empresaId);
                MostrarEmpleados(_periodoBll.ListarEmpleadosParaPeriodoEspecial(_empresaId, _periodoId));
            }
            catch (Exception ex)
            {
                Enabled = false;
                Mensajes.Mostrar(ex, "Proceso de nómina");
            }
        }

        private void MostrarEmpleados(DataTable empleados)
        {
            _tablaEmpleados = empleados;
            if (!_tablaEmpleados.Columns.Contains("Seleccionar"))
                _tablaEmpleados.Columns.Add(new DataColumn("Seleccionar", typeof(bool)) { DefaultValue = false });

            foreach (DataRow row in _tablaEmpleados.Rows)
            {
                if (row["Seleccionar"] == DBNull.Value || YaAsignado(row))
                    row["Seleccionar"] = false;
            }

            dgvEmpleados.AutoGenerateColumns = false;
            colSeleccionar.DataPropertyName = "Seleccionar";
            colEmpleadoId.DataPropertyName = ResolverColumna(_tablaEmpleados, "EmpleadoId", "IdEmpleado");
            colNumeroEmpleado.DataPropertyName = ResolverColumna(_tablaEmpleados, "NumeroEmpleado", "Clave");
            colNombreCompleto.DataPropertyName = ResolverColumna(_tablaEmpleados, "NombreCompleto", "Nombre");
            colPuesto.DataPropertyName = ResolverColumna(_tablaEmpleados, "Puesto", "NombrePuesto");
            colSalarioDiario.DataPropertyName = ResolverColumna(_tablaEmpleados, "SalarioDiario", "SD");
            dgvEmpleados.DataSource = _tablaEmpleados;
        }

        private static bool YaAsignado(DataRow row)
        {
            return row["YaAsignado"] is bool asignado && asignado;
        }

        private static string ResolverColumna(DataTable tabla, params string[] candidatos)
        {
            foreach (string nombre in candidatos)
            {
                if (!string.IsNullOrWhiteSpace(nombre) && tabla.Columns.Contains(nombre))
                {
                    return nombre;
                }
            }
            return candidatos.Length > 0 ? candidatos[0] : string.Empty;
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            if (_tablaEmpleados == null)
            {
                return;
            }

            dgvEmpleados.EndEdit();
            string filtro = EscaparFiltro(txtBuscar.Text.Trim());
            DataView vista = _tablaEmpleados.DefaultView;

            if (string.IsNullOrWhiteSpace(filtro))
            {
                vista.RowFilter = string.Empty;
                return;
            }

            List<string> condiciones = new List<string>();
            if (_tablaEmpleados.Columns.Contains(colNumeroEmpleado.DataPropertyName))
                condiciones.Add($"CONVERT([{colNumeroEmpleado.DataPropertyName}], 'System.String') LIKE '%{filtro}%'");
            if (_tablaEmpleados.Columns.Contains(colNombreCompleto.DataPropertyName))
                condiciones.Add($"[{colNombreCompleto.DataPropertyName}] LIKE '%{filtro}%'");
            if (_tablaEmpleados.Columns.Contains(colPuesto.DataPropertyName))
                condiciones.Add($"[{colPuesto.DataPropertyName}] LIKE '%{filtro}%'");

            vista.RowFilter = string.Join(" OR ", condiciones);
        }

        private static string EscaparFiltro(string texto)
        {
            var filtro = new StringBuilder();
            foreach (char caracter in texto)
            {
                switch (caracter)
                {
                    case '\'': filtro.Append("''"); break;
                    case '[': filtro.Append("[[]"); break;
                    case ']': filtro.Append("[]]"); break;
                    case '*': filtro.Append("[*]"); break;
                    case '%': filtro.Append("[%]"); break;
                    default: filtro.Append(caracter); break;
                }
            }
            return filtro.ToString();
        }

        private void dgvEmpleados_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvEmpleados.IsCurrentCellDirty)
            {
                dgvEmpleados.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvEmpleados_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dgvEmpleados.Rows)
            {
                var datos = row.DataBoundItem as DataRowView;
                row.Cells[colSeleccionar.Name].ReadOnly = datos != null && YaAsignado(datos.Row);
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            dgvEmpleados.EndEdit();
            List<int> seleccionados = ObtenerSeleccionados();

            if (seleccionados.Count == 0)
            {
                MessageBox.Show(
                    "Seleccione al menos un empleado para asignar al periodo.",
                    "Proceso de nómina",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            EmpleadoIdsSeleccionados = seleccionados;
            DialogResult = DialogResult.OK;
            Close();
        }

        private List<int> ObtenerSeleccionados()
        {
            List<int> seleccionados = new List<int>();
            foreach (DataRow row in _tablaEmpleados.Rows)
            {
                if (row.RowState != DataRowState.Deleted && row["Seleccionar"] is bool marcado && marcado &&
                    !YaAsignado(row) && int.TryParse(Convert.ToString(row[colEmpleadoId.DataPropertyName]), out int id) && id > 0)
                    seleccionados.Add(id);
            }

            var actual = dgvEmpleados.CurrentRow == null ? null : dgvEmpleados.CurrentRow.DataBoundItem as DataRowView;
            if (seleccionados.Count == 0 && actual != null && !YaAsignado(actual.Row) &&
                int.TryParse(Convert.ToString(actual.Row[colEmpleadoId.DataPropertyName]), out int actualId) && actualId > 0)
                seleccionados.Add(actualId);
            return seleccionados;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}