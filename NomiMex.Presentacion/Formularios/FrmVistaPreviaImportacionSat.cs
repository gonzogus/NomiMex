using NomiMex.Negocio;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace NomiMex.Presentacion.Formularios
{
    /// <summary>
    /// Muestra qué registros del catálogo SAT se insertarán o modificarán antes de tocar la base de datos.
    /// Devuelve DialogResult.OK solo cuando el usuario confirma "Aplicar cambios".
    /// </summary>
    public partial class FrmVistaPreviaImportacionSat : Form
    {
        private const int MaximoOmitidosMostrados = 40;
        private readonly VistaPreviaImportacionSat _vista;

        public FrmVistaPreviaImportacionSat()
        {
            InitializeComponent();
            Icon = Marca.Icono;
        }

        public FrmVistaPreviaImportacionSat(VistaPreviaImportacionSat vista) : this()
        {
            _vista = vista ?? throw new ArgumentNullException(nameof(vista));
            lblTitulo.Text = "Vista previa · " + vista.Catalogo;
            lblSubtitulo.Text = vista.Resumen();
            lnkOmitidos.Visible = vista.Lectura.Omitidos.Count > 0;
            lnkOmitidos.Text = string.Format("Ver {0:N0} renglón(es) omitido(s)", vista.Lectura.Omitidos.Count);
            btnAplicar.Enabled = vista.HayCambios;
            lblAviso.Text = ConstruirAviso(vista);
            cmbFiltro.SelectedIndex = 0;
        }

        private static string ConstruirAviso(VistaPreviaImportacionSat vista)
        {
            if (!vista.HayCambios)
                return "El catálogo ya coincide con el archivo: no hay registros nuevos ni modificados.";

            var partes = new List<string>
            {
                string.Format("Se insertarán {0:N0} y se actualizarán {1:N0} registro(s) en una sola transacción.", vista.Nuevos, vista.Modificados)
            };
            if (vista.ListaTruncada)
                partes.Add(string.Format("La lista muestra los primeros {0:N0} cambios.", vista.Cambios.Count));
            if (vista.AusentesEnArchivo > 0)
                partes.Add(string.Format("{0:N0} registro(s) activos que no vienen en el archivo se conservarán sin cambios.", vista.AusentesEnArchivo));
            return string.Join(" ", partes);
        }

        private void cmbFiltro_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_vista == null) return;
            IEnumerable<CambioCatalogoSat> cambios = _vista.Cambios;
            if (cmbFiltro.SelectedIndex == 1) cambios = cambios.Where(c => c.Tipo == CambioCatalogoSat.Nuevo);
            else if (cmbFiltro.SelectedIndex == 2) cambios = cambios.Where(c => c.Tipo == CambioCatalogoSat.Modificado);
            dgvCambios.DataSource = cambios.ToList();
        }

        private void dgvCambios_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colTipo.Index) return;
            string tipo = e.Value as string;
            if (tipo == CambioCatalogoSat.Nuevo)
            {
                e.Value = "Nuevo";
                e.CellStyle.ForeColor = Color.FromArgb(0, 135, 90);
                e.FormattingApplied = true;
            }
            else if (tipo == CambioCatalogoSat.Modificado)
            {
                e.Value = "Modificado";
                e.CellStyle.ForeColor = Color.FromArgb(180, 83, 9);
                e.FormattingApplied = true;
            }
        }

        private void lnkOmitidos_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            List<string> omitidos = _vista.Lectura.Omitidos;
            string texto = string.Join("\n", omitidos.Take(MaximoOmitidosMostrados));
            if (omitidos.Count > MaximoOmitidosMostrados)
                texto += string.Format("\n… y {0:N0} más.", omitidos.Count - MaximoOmitidosMostrados);
            Mensajes.Advertencia("Estos renglones del archivo no se importarán:\n\n" + texto, "Renglones omitidos");
        }

        private void btnAplicar_Click(object sender, EventArgs e)
        {
            if (_vista == null || !_vista.HayCambios) return;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
