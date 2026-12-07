using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace NomiMex.Presentacion
{
    /// <summary>Exporta las columnas visibles de una cuadrícula a CSV (UTF-8 con BOM, separador coma).</summary>
    internal static class ExportadorCsv
    {
        public static void Exportar(IWin32Window dueno, DataGridView grid, string nombreSugerido, string titulo)
        {
            if (grid == null || grid.Rows.Count == 0)
            {
                Mensajes.Informacion("No hay información para exportar.", titulo);
                return;
            }
            using (var dialogo = new SaveFileDialog { Filter = "Archivo CSV (*.csv)|*.csv", FileName = nombreSugerido, OverwritePrompt = true })
            {
                if (dialogo.ShowDialog(dueno) != DialogResult.OK) return;
                File.WriteAllText(dialogo.FileName, Generar(grid), new UTF8Encoding(true));
            }
            Mensajes.Informacion("Archivo CSV exportado correctamente.", titulo);
        }

        public static string Generar(DataGridView grid)
        {
            var columnas = grid.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).OrderBy(c => c.DisplayIndex).ToList();
            var sb = new StringBuilder();
            sb.AppendLine(string.Join(",", columnas.Select(c => Campo(c.HeaderText))));
            foreach (DataGridViewRow fila in grid.Rows)
            {
                if (fila.IsNewRow) continue;
                sb.AppendLine(string.Join(",", columnas.Select(c => Campo(Valor(fila.Cells[c.Index].Value)))));
            }
            return sb.ToString();
        }

        private static string Valor(object valor)
        {
            if (valor == null || valor == DBNull.Value) return "";
            if (valor is decimal d) return d.ToString("0.00####", CultureInfo.InvariantCulture);
            if (valor is DateTime f) return f.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            return Convert.ToString(valor, CultureInfo.InvariantCulture);
        }

        private static string Campo(string texto)
        {
            return "\"" + (texto ?? "").Replace("\"", "\"\"") + "\"";
        }
    }
}
