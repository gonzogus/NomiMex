using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using ExcelDataReader;

namespace NomiMex.Negocio
{
    internal static class LectorExcelXls
    {
        public static DataTable LeerHoja(string ruta, string nombreHoja, string encabezado)
        {
            using (var archivo = new FileStream(ruta, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (IExcelDataReader lector = ExcelReaderFactory.CreateBinaryReader(archivo))
            {
                do
                {
                    if (string.Equals(lector.Name, nombreHoja, StringComparison.OrdinalIgnoreCase))
                        return LeerDatos(lector, encabezado);
                } while (lector.NextResult());
            }
            throw new ExcepcionNegocio("El archivo no contiene la hoja " + nombreHoja + " del catálogo seleccionado.");
        }

        private static DataTable LeerDatos(IExcelDataReader lector, string encabezado)
        {
            var tabla = new DataTable();
            string[] anterior = null;
            bool encontrado = false;
            while (lector.Read())
            {
                string[] valores = new string[lector.FieldCount];
                for (int i = 0; i < valores.Length; i++)
                    valores[i] = Texto(lector, i);
                if (!encontrado)
                {
                    if (anterior != null)
                        LectorExcelSat.RegistrarVigenciaGlobal(tabla, anterior, valores);
                    if (valores.Any(v => string.Equals(v.Trim(), encabezado, StringComparison.OrdinalIgnoreCase)))
                    {
                        for (int i = 0; i < valores.Length; i++)
                        {
                            string nombre = string.IsNullOrWhiteSpace(valores[i]) ? "Columna" + (i + 1) : valores[i].Trim();
                            string unico = nombre;
                            int sufijo = 2;
                            while (tabla.Columns.Contains(unico)) unico = nombre + "_" + sufijo++;
                            tabla.Columns.Add(unico);
                        }
                        encontrado = true;
                    }
                    anterior = valores;
                    continue;
                }

                if (valores.All(string.IsNullOrWhiteSpace)) continue;
                DataRow fila = tabla.NewRow();
                for (int i = 0; i < valores.Length; i++) fila[i] = valores[i];
                tabla.Rows.Add(fila);
            }
            if (!encontrado)
                throw new ExcepcionNegocio("No se encontró el encabezado " + encabezado + " en la hoja seleccionada.");
            return tabla;
        }

        private static string Texto(IExcelDataReader lector, int columna)
        {
            object valor = lector.GetValue(columna);
            if (valor == null) return string.Empty;
            if (valor is DateTime fecha)
                return fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            if (valor is double numero)
            {
                string formato = lector.GetNumberFormatString(columna);
                if (!string.IsNullOrEmpty(formato) && formato.All(c => c == '0') && Math.Truncate(numero) == numero)
                    return numero.ToString(formato, CultureInfo.InvariantCulture);
                return numero.ToString("R", CultureInfo.InvariantCulture);
            }
            return Convert.ToString(valor, CultureInfo.InvariantCulture) ?? string.Empty;
        }
    }
}
