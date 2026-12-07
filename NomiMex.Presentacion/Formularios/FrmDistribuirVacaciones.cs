using NomiMex.Entidades.Procesos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace NomiMex.Presentacion.Formularios
{
    internal sealed partial class FrmDistribuirVacaciones : Form
    {
        private readonly decimal _dias;

        internal List<VacacionesPeriodoItem> Distribucion { get; private set; }

        internal FrmDistribuirVacaciones(IList<VacacionesPeriodoItem> periodos, decimal dias)
        {
            InitializeComponent();
            Icon = Marca.Icono;
            _dias = dias;
            lblAviso.Text = "Indique los días que corresponden a cada periodo ordinario. La suma debe ser " + dias.ToString("0.##") + ".";
            foreach (VacacionesPeriodoItem item in periodos)
            {
                int fila = dgvPeriodos.Rows.Add(item.Periodo, periodos.Count == 1 ? dias.ToString("0.##") : "0");
                dgvPeriodos.Rows[fila].Tag = item;
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            dgvPeriodos.EndEdit();
            var seleccion = new List<VacacionesPeriodoItem>();
            foreach (DataGridViewRow fila in dgvPeriodos.Rows)
            {
                decimal cantidad;
                if (!decimal.TryParse(Convert.ToString(fila.Cells[1].Value), out cantidad) ||
                    cantidad < 0m || cantidad != Math.Round(cantidad, 2, MidpointRounding.AwayFromZero))
                {
                    Mensajes.Advertencia("Capture días no negativos con máximo dos decimales.", "Vacaciones");
                    return;
                }
                if (cantidad > 0m)
                {
                    var periodo = (VacacionesPeriodoItem)fila.Tag;
                    periodo.Dias = cantidad;
                    seleccion.Add(periodo);
                }
            }
            if (seleccion.Sum(p => p.Dias) != _dias)
            {
                Mensajes.Advertencia("La suma de los días distribuidos debe coincidir con los días solicitados.", "Vacaciones");
                return;
            }
            Distribucion = seleccion;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
