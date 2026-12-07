using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security;
using System.Text;

namespace NomiMex.Negocio
{
    /// <summary>
    /// Libro de Excel (.xlsx, Office Open XML) de una sola hoja: encabezado en negritas con filtro y fijo al desplazarse,
    /// importes con separador de miles y dos decimales, fechas como fecha de Excel y texto tal cual (sin fórmulas).
    /// </summary>
    public static class GeneradorXlsx
    {
        private const int EstiloEncabezado = 1;
        private const int EstiloImporte = 2;
        private const int EstiloFecha = 3;
        private const int EstiloEntero = 4;
        private const int EstiloTitulo = 5;

        /// <summary>
        /// Genera el libro. <paramref name="titulo"/> es opcional: si se indica, ocupa la primera fila y el encabezado pasa a la
        /// segunda. Cada fila debe tener tantos valores como encabezados; null o DBNull se dejan en blanco.
        /// </summary>
        public static byte[] Generar(string hoja, string titulo, IList<string> encabezados, IEnumerable<object[]> filas)
        {
            if (encabezados == null || encabezados.Count == 0)
                throw new ExcepcionNegocio("No hay columnas para exportar.");
            string nombreHoja = NombreHoja(hoja);
            List<object[]> datos = (filas ?? Enumerable.Empty<object[]>()).ToList();
            if (datos.Any(f => f == null || f.Length != encabezados.Count))
                throw new ExcepcionNegocio("Cada renglón exportado debe tener " + encabezados.Count + " valores.");

            using (var memoria = new MemoryStream())
            {
                using (var zip = new ZipArchive(memoria, ZipArchiveMode.Create, true))
                {
                    Escribir(zip, "[Content_Types].xml",
                        "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">" +
                        "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/>" +
                        "<Default Extension=\"xml\" ContentType=\"application/xml\"/>" +
                        "<Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/>" +
                        "<Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>" +
                        "<Override PartName=\"/xl/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml\"/>" +
                        "</Types>");
                    Escribir(zip, "_rels/.rels",
                        "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
                        "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/>" +
                        "</Relationships>");
                    Escribir(zip, "xl/workbook.xml",
                        "<workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" " +
                        "xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">" +
                        "<sheets><sheet name=\"" + Xml(nombreHoja) + "\" sheetId=\"1\" r:id=\"rId1\"/></sheets>" +
                        "<definedNames><definedName name=\"_xlnm._FilterDatabase\" localSheetId=\"0\" hidden=\"1\">'" +
                        Xml(nombreHoja.Replace("'", "''")) + "'!" + Rango(encabezados.Count, datos.Count, titulo) + "</definedName></definedNames>" +
                        "</workbook>");
                    Escribir(zip, "xl/_rels/workbook.xml.rels",
                        "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
                        "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet1.xml\"/>" +
                        "<Relationship Id=\"rId2\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles\" Target=\"styles.xml\"/>" +
                        "</Relationships>");
                    Escribir(zip, "xl/styles.xml", Estilos());
                    Escribir(zip, "xl/worksheets/sheet1.xml", Hoja(titulo, encabezados, datos));
                }
                return memoria.ToArray();
            }
        }

        public static void Guardar(string ruta, string hoja, string titulo, IList<string> encabezados, IEnumerable<object[]> filas)
        {
            File.WriteAllBytes(ruta, Generar(hoja, titulo, encabezados, filas));
        }

        private static string Hoja(string titulo, IList<string> encabezados, List<object[]> filas)
        {
            bool conTitulo = !string.IsNullOrWhiteSpace(titulo);
            int filaEncabezado = conTitulo ? 2 : 1;
            var sb = new StringBuilder();
            sb.Append("<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">");
            sb.Append("<sheetViews><sheetView workbookViewId=\"0\"><pane ySplit=\"").Append(filaEncabezado)
              .Append("\" topLeftCell=\"A").Append(filaEncabezado + 1).Append("\" activePane=\"bottomLeft\" state=\"frozen\"/></sheetView></sheetViews>");
            sb.Append("<cols>");
            for (int c = 0; c < encabezados.Count; c++)
            {
                int ancho = Math.Max((encabezados[c] ?? "").Length, filas.Count == 0 ? 0 : filas.Max(f => Texto(f[c]).Length));
                sb.Append("<col min=\"").Append(c + 1).Append("\" max=\"").Append(c + 1).Append("\" width=\"")
                  .Append(Math.Min(Math.Max(ancho + 2, 8), 60).ToString(CultureInfo.InvariantCulture)).Append("\" customWidth=\"1\"/>");
            }
            sb.Append("</cols><sheetData>");

            if (conTitulo)
                sb.Append("<row r=\"1\">").Append(CeldaTexto("A1", titulo, EstiloTitulo)).Append("</row>");
            sb.Append("<row r=\"").Append(filaEncabezado).Append("\">");
            for (int c = 0; c < encabezados.Count; c++)
                sb.Append(CeldaTexto(Columna(c) + filaEncabezado, encabezados[c], EstiloEncabezado));
            sb.Append("</row>");

            for (int f = 0; f < filas.Count; f++)
            {
                int numero = filaEncabezado + 1 + f;
                sb.Append("<row r=\"").Append(numero).Append("\">");
                for (int c = 0; c < encabezados.Count; c++)
                    sb.Append(Celda(Columna(c) + numero, filas[f][c]));
                sb.Append("</row>");
            }
            sb.Append("</sheetData>");
            sb.Append("<autoFilter ref=\"").Append(Rango(encabezados.Count, filas.Count, titulo).Replace("$", "")).Append("\"/>");
            sb.Append("</worksheet>");
            return sb.ToString();
        }

        private static string Celda(string referencia, object valor)
        {
            if (valor == null || valor is DBNull) return string.Empty;
            switch (valor)
            {
                case decimal d: return Numero(referencia, d.ToString(CultureInfo.InvariantCulture), EstiloImporte);
                case double x: return Numero(referencia, x.ToString("R", CultureInfo.InvariantCulture), EstiloImporte);
                case float x: return Numero(referencia, x.ToString("R", CultureInfo.InvariantCulture), EstiloImporte);
                case int i: return Numero(referencia, i.ToString(CultureInfo.InvariantCulture), EstiloEntero);
                case long i: return Numero(referencia, i.ToString(CultureInfo.InvariantCulture), EstiloEntero);
                case short i: return Numero(referencia, i.ToString(CultureInfo.InvariantCulture), EstiloEntero);
                case byte i: return Numero(referencia, i.ToString(CultureInfo.InvariantCulture), EstiloEntero);
                case DateTime f: return Numero(referencia, f.ToOADate().ToString("R", CultureInfo.InvariantCulture), EstiloFecha);
                case bool b: return CeldaTexto(referencia, b ? "Sí" : "No", 0);
                default: return CeldaTexto(referencia, Convert.ToString(valor, CultureInfo.CurrentCulture), 0);
            }
        }

        private static string Numero(string referencia, string valor, int estilo)
        {
            return "<c r=\"" + referencia + "\" s=\"" + estilo + "\"><v>" + valor + "</v></c>";
        }

        private static string CeldaTexto(string referencia, string texto, int estilo)
        {
            return "<c r=\"" + referencia + "\" t=\"inlineStr\"" + (estilo > 0 ? " s=\"" + estilo + "\"" : "") +
                   "><is><t xml:space=\"preserve\">" + Xml(texto) + "</t></is></c>";
        }

        private static string Texto(object valor)
        {
            if (valor == null || valor is DBNull) return string.Empty;
            if (valor is decimal d) return d.ToString("N2", CultureInfo.CurrentCulture);
            if (valor is DateTime f) return f.ToString("dd/MM/yyyy", CultureInfo.CurrentCulture);
            return Convert.ToString(valor, CultureInfo.CurrentCulture) ?? string.Empty;
        }

        private static string Estilos()
        {
            return "<styleSheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">" +
                   "<numFmts count=\"1\"><numFmt numFmtId=\"164\" formatCode=\"dd/mm/yyyy\"/></numFmts>" +
                   "<fonts count=\"3\"><font><sz val=\"10\"/><name val=\"Segoe UI\"/></font>" +
                   "<font><b/><sz val=\"10\"/><color rgb=\"FFFFFFFF\"/><name val=\"Segoe UI\"/></font>" +
                   "<font><b/><sz val=\"12\"/><color rgb=\"FF0F2C59\"/><name val=\"Segoe UI\"/></font></fonts>" +
                   "<fills count=\"3\"><fill><patternFill patternType=\"none\"/></fill><fill><patternFill patternType=\"gray125\"/></fill>" +
                   "<fill><patternFill patternType=\"solid\"><fgColor rgb=\"FF0F2C59\"/><bgColor indexed=\"64\"/></patternFill></fill></fills>" +
                   "<borders count=\"1\"><border><left/><right/><top/><bottom/><diagonal/></border></borders>" +
                   "<cellStyleXfs count=\"1\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\"/></cellStyleXfs>" +
                   "<cellXfs count=\"6\">" +
                   "<xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\"/>" +
                   "<xf numFmtId=\"0\" fontId=\"1\" fillId=\"2\" borderId=\"0\" xfId=\"0\" applyFont=\"1\" applyFill=\"1\"/>" +
                   "<xf numFmtId=\"4\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\"/>" +
                   "<xf numFmtId=\"164\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\"/>" +
                   "<xf numFmtId=\"1\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\"/>" +
                   "<xf numFmtId=\"0\" fontId=\"2\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyFont=\"1\"/>" +
                   "</cellXfs></styleSheet>";
        }

        private static string Rango(int columnas, int filas, string titulo)
        {
            int inicio = string.IsNullOrWhiteSpace(titulo) ? 1 : 2;
            return "$A$" + inicio + ":$" + Columna(columnas - 1) + "$" + (inicio + Math.Max(filas, 1));
        }

        /// <summary>Letra de la columna de Excel (0 → A, 25 → Z, 26 → AA).</summary>
        public static string Columna(int indice)
        {
            string letras = string.Empty;
            for (int n = indice + 1; n > 0; n = (n - 1) / 26)
                letras = (char)('A' + (n - 1) % 26) + letras;
            return letras;
        }

        private static string NombreHoja(string hoja)
        {
            string limpio = new string((hoja ?? "Hoja1").Where(c => "[]:*?/\\".IndexOf(c) < 0).ToArray()).Trim();
            if (limpio.Length == 0) limpio = "Hoja1";
            return limpio.Length > 31 ? limpio.Substring(0, 31) : limpio;
        }

        // XML 1.0 no admite caracteres de control; se omiten para que Excel pueda abrir el libro.
        private static string Xml(string texto)
        {
            var limpio = new StringBuilder();
            foreach (char c in texto ?? string.Empty)
                if (c == '\t' || c == '\n' || c == '\r' || c >= 0x20) limpio.Append(c);
            return SecurityElement.Escape(limpio.ToString());
        }

        private static void Escribir(ZipArchive zip, string ruta, string contenido)
        {
            ZipArchiveEntry entrada = zip.CreateEntry(ruta, CompressionLevel.Optimal);
            using (var escritor = new StreamWriter(entrada.Open(), new UTF8Encoding(false)))
            {
                escritor.Write("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
                escritor.Write(contenido);
            }
        }
    }
}
