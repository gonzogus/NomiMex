using NomiMex.Negocio;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace NomiMex.Presentacion
{
    /// <summary>
    /// Exporta las columnas visibles de una cuadrícula, en el orden en que se ven: a Excel (.xlsx, opción predeterminada)
    /// o a CSV (UTF-8 con BOM, separador coma) según el tipo que el usuario elija al guardar.
    /// </summary>
    internal static class ExportadorTabla
    {
        private const string Filtro = "Libro de Excel (*.xlsx)|*.xlsx|Archivo CSV (*.csv)|*.csv";

        /// <param name="nombreSugerido">Nombre del archivo sin extensión.</param>
        public static void Exportar(IWin32Window dueno, DataGridView grid, string nombreSugerido, string titulo)
        {
            if (grid == null || grid.Rows.Count == 0)
            {
                Mensajes.Informacion("No hay información para exportar.", titulo);
                return;
            }
            using (var dialogo = new SaveFileDialog { Filter = Filtro, FilterIndex = 1, FileName = nombreSugerido, OverwritePrompt = true })
            {
                if (dialogo.ShowDialog(dueno) != DialogResult.OK) return;
                bool csv = string.Equals(Path.GetExtension(dialogo.FileName), ".csv", StringComparison.OrdinalIgnoreCase);
                if (csv)
                    File.WriteAllText(dialogo.FileName, GenerarCsv(grid), new UTF8Encoding(true));
                else
                    GeneradorXlsx.Guardar(dialogo.FileName, titulo, titulo, Encabezados(grid), Filas(grid));
                Mensajes.Informacion((csv ? "Archivo CSV" : "Libro de Excel") + " exportado correctamente.", titulo);
            }
        }

        public static string GenerarCsv(DataGridView grid)
        {
            var sb = new StringBuilder();
            sb.AppendLine(string.Join(",", Encabezados(grid).Select(Campo)));
            foreach (object[] fila in Filas(grid))
                sb.AppendLine(string.Join(",", fila.Select(v => Campo(ValorCsv(v)))));
            return sb.ToString();
        }

        private static List<DataGridViewColumn> Columnas(DataGridView grid)
        {
            return grid.Columns.Cast<DataGridViewColumn>()
                .Where(c => c.Visible && !(c is DataGridViewButtonColumn) && !(c is DataGridViewImageColumn))
                .OrderBy(c => c.DisplayIndex).ToList();
        }

        private static List<string> Encabezados(DataGridView grid)
        {
            return Columnas(grid).Select(c => c.HeaderText).ToList();
        }

        private static IEnumerable<object[]> Filas(DataGridView grid)
        {
            List<DataGridViewColumn> columnas = Columnas(grid);
            foreach (DataGridViewRow fila in grid.Rows)
            {
                if (fila.IsNewRow || !fila.Visible) continue;
                yield return columnas.Select(c => fila.Cells[c.Index].Value).ToArray();
            }
        }

        private static string ValorCsv(object valor)
        {
            if (valor == null || valor == DBNull.Value) return "";
            if (valor is decimal d) return d.ToString("0.00####", CultureInfo.InvariantCulture);
            if (valor is DateTime f) return f.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            if (valor is bool b) return b ? "Sí" : "No";
            return Convert.ToString(valor, CultureInfo.InvariantCulture);
        }

        private static string Campo(string texto)
        {
            return "\"" + (texto ?? "").Replace("\"", "\"\"") + "\"";
        }
    }
}
