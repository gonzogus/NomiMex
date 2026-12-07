using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Xml.Linq;

namespace NomiMex.Negocio
{
    /// <summary>
    /// Lector mínimo de archivos .xlsx (Office Open XML) sin dependencias externas: abre el libro como paquete ZIP,
    /// resuelve la tabla de cadenas compartidas y lee la hoja y el encabezado del catálogo solicitado.
    /// </summary>
    internal static class LectorExcelSat
    {
        private const string NsMain = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";

        public static DataTable LeerHoja(string ruta, string nombreHoja)
        {
            return LeerHoja(ruta, nombreHoja, nombreHoja);
        }

        public static DataTable LeerHoja(string ruta, string nombreHoja, string encabezado)
        {
            using (FileStream fs = new FileStream(ruta, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (ZipArchive zip = new ZipArchive(fs, ZipArchiveMode.Read))
            {
                string[] cadenas = LeerCadenasCompartidas(zip);
                Dictionary<int, string> formatos = LeerFormatosEnteros(zip);
                string rutaHoja = ResolverHoja(zip, nombreHoja);
                ZipArchiveEntry hoja = zip.GetEntry(rutaHoja);
                if (hoja == null)
                {
                    throw new ExcepcionNegocio("El archivo de Excel no contiene hojas de datos.");
                }
                return LeerHoja(hoja, cadenas, formatos, encabezado);
            }
        }

        private static string[] LeerCadenasCompartidas(ZipArchive zip)
        {
            ZipArchiveEntry entrada = zip.GetEntry("xl/sharedStrings.xml");
            if (entrada == null)
            {
                return new string[0];
            }

            List<string> cadenas = new List<string>();
            using (Stream s = entrada.Open())
            {
                XDocument doc = XDocument.Load(s);
                foreach (XElement si in doc.Root.Elements())
                {
                    cadenas.Add(TextoDeElemento(si));
                }
            }
            return cadenas.ToArray();
        }

        // Une todos los nodos <t> de un <si>, incluidos los fragmentos con formato enriquecido (<r><t>).
        private static string TextoDeElemento(XElement elemento)
        {
            return string.Concat(elemento.Descendants(XName.Get("t", NsMain)).Select(t => t.Value));
        }

        private static Dictionary<int, string> LeerFormatosEnteros(ZipArchive zip)
        {
            var resultado = new Dictionary<int, string>();
            ZipArchiveEntry estilos = zip.GetEntry("xl/styles.xml");
            if (estilos == null) return resultado;
            using (Stream s = estilos.Open())
            {
                XDocument doc = XDocument.Load(s);
                var formatos = doc.Descendants(XName.Get("numFmt", NsMain))
                    .Where(e => e.Attribute("numFmtId") != null && e.Attribute("formatCode") != null)
                    .ToDictionary(e => (int)e.Attribute("numFmtId"), e => (string)e.Attribute("formatCode"));
                XElement estilosCelda = doc.Root.Element(XName.Get("cellXfs", NsMain));
                if (estilosCelda == null) return resultado;
                int indice = 0;
                foreach (XElement estilo in estilosCelda.Elements(XName.Get("xf", NsMain)))
                {
                    int id;
                    string formato;
                    if (int.TryParse((string)estilo.Attribute("numFmtId"), out id) &&
                        formatos.TryGetValue(id, out formato) && formato.Length > 0 && formato.All(c => c == '0'))
                        resultado[indice] = formato;
                    indice++;
                }
            }
            return resultado;
        }

        private static string ResolverHoja(ZipArchive zip, string nombreHoja)
        {
            ZipArchiveEntry libro = zip.GetEntry("xl/workbook.xml");
            ZipArchiveEntry relaciones = zip.GetEntry("xl/_rels/workbook.xml.rels");
            if (libro == null || relaciones == null)
            {
                throw new ExcepcionNegocio("El libro de Excel no contiene sus hojas o relaciones.");
            }

            string idRelacion;
            using (Stream s = libro.Open())
            {
                XDocument doc = XDocument.Load(s);
                XElement propiedades = doc.Root.Element(XName.Get("workbookPr", NsMain));
                string sistemaFechas = propiedades == null ? null : (string)propiedades.Attribute("date1904");
                if (sistemaFechas == "1" || string.Equals(sistemaFechas, "true", StringComparison.OrdinalIgnoreCase))
                    throw new ExcepcionNegocio("El sistema de fechas 1904 del libro no es compatible con esta importación.");
                XElement hoja = doc.Descendants(XName.Get("sheet", NsMain))
                    .FirstOrDefault(h => string.Equals((string)h.Attribute("name"), nombreHoja, StringComparison.OrdinalIgnoreCase));
                XAttribute id = hoja == null ? null : hoja.Attributes().FirstOrDefault(a => a.Name.LocalName == "id");
                idRelacion = id == null ? null : id.Value;
            }
            if (idRelacion == null)
            {
                throw new ExcepcionNegocio("El archivo no contiene la hoja " + nombreHoja + " del catálogo seleccionado.");
            }

            string destino = DestinoDeRelacion(relaciones, idRelacion);
            if (string.IsNullOrWhiteSpace(destino))
                throw new ExcepcionNegocio("La hoja " + nombreHoja + " no tiene una relación válida en el libro.");
            return destino.StartsWith("/", StringComparison.Ordinal)
                ? destino.TrimStart('/')
                : "xl/" + destino;
        }

        private static string DestinoDeRelacion(ZipArchiveEntry relaciones, string idRelacion)
        {
            using (Stream s = relaciones.Open())
            {
                XDocument doc = XDocument.Load(s);
                XElement relacion = doc.Root.Elements()
                    .FirstOrDefault(e => (string)e.Attribute("Id") == idRelacion);
                return relacion == null || string.Equals((string)relacion.Attribute("TargetMode"), "External", StringComparison.OrdinalIgnoreCase)
                    ? null : (string)relacion.Attribute("Target");
            }
        }

        private static DataTable LeerHoja(ZipArchiveEntry hoja, string[] cadenas, Dictionary<int, string> formatos, string nombreHoja)
        {
            DataTable tabla = new DataTable();
            using (Stream s = hoja.Open())
            {
                XDocument doc = XDocument.Load(s);
                List<XElement> renglones = doc.Descendants(XName.Get("row", NsMain)).ToList();
                int indiceEncabezado = renglones.FindIndex(r =>
                    ValoresDeRenglon(r, cadenas, formatos).Any(v => string.Equals(v.Trim(), nombreHoja, StringComparison.OrdinalIgnoreCase)));
                if (indiceEncabezado < 0)
                    throw new ExcepcionNegocio("No se encontró el encabezado " + nombreHoja + " en la hoja seleccionada.");

                string[] encabezados = ValoresDeRenglon(renglones[indiceEncabezado], cadenas, formatos);
                for (int i = 0; i < encabezados.Length; i++)
                {
                    string nombre = string.IsNullOrWhiteSpace(encabezados[i]) ? "Columna" + (i + 1) : encabezados[i].Trim();
                    tabla.Columns.Add(NombreUnico(tabla, nombre));
                }

                for (int r = 1; r <= indiceEncabezado; r++)
                    RegistrarVigenciaGlobal(tabla,
                        ValoresDeRenglon(renglones[r - 1], cadenas, formatos),
                        ValoresDeRenglon(renglones[r], cadenas, formatos));

                for (int r = indiceEncabezado + 1; r < renglones.Count; r++)
                {
                    string[] valores = ValoresDeRenglon(renglones[r], cadenas, formatos);
                    if (valores.All(string.IsNullOrWhiteSpace))
                    {
                        continue;
                    }
                    DataRow fila = tabla.NewRow();
                    for (int c = 0; c < tabla.Columns.Count && c < valores.Length; c++)
                    {
                        fila[c] = valores[c] ?? string.Empty;
                    }
                    tabla.Rows.Add(fila);
                }
            }
            return tabla;
        }

        internal static void RegistrarVigenciaGlobal(DataTable tabla, string[] encabezados, string[] valores)
        {
            for (int i = 0; i < encabezados.Length && i < valores.Length; i++)
            {
                string nombre = encabezados[i].Trim();
                if (!nombre.StartsWith("Fecha", StringComparison.OrdinalIgnoreCase) ||
                    nombre.IndexOf("vigencia", StringComparison.OrdinalIgnoreCase) < 0)
                    continue;
                if (nombre.IndexOf("inicio", StringComparison.OrdinalIgnoreCase) >= 0)
                    tabla.ExtendedProperties["InicioVigenciaGlobal"] = valores[i];
                else if (nombre.IndexOf("fin", StringComparison.OrdinalIgnoreCase) >= 0)
                    tabla.ExtendedProperties["FinVigenciaGlobal"] = valores[i];
            }
        }

        private static string NombreUnico(DataTable tabla, string nombre)
        {
            string candidato = nombre;
            int sufijo = 2;
            while (tabla.Columns.Contains(candidato))
            {
                candidato = nombre + "_" + sufijo++;
            }
            return candidato;
        }

        // Expande las celdas de un renglón respetando su referencia (A, B, C...) para no perder columnas vacías.
        private static string[] ValoresDeRenglon(XElement renglon, string[] cadenas, Dictionary<int, string> formatos)
        {
            Dictionary<int, string> porColumna = new Dictionary<int, string>();
            int maxima = -1;
            foreach (XElement celda in renglon.Elements(XName.Get("c", NsMain)))
            {
                int indice = IndiceColumna(celda);
                if (indice < 0)
                {
                    continue;
                }
                porColumna[indice] = ValorDeCelda(celda, cadenas, formatos);
                if (indice > maxima)
                {
                    maxima = indice;
                }
            }

            string[] valores = new string[maxima + 1];
            for (int i = 0; i <= maxima; i++)
            {
                string valor;
                valores[i] = porColumna.TryGetValue(i, out valor) ? valor : string.Empty;
            }
            return valores;
        }

        private static string ValorDeCelda(XElement celda, string[] cadenas, Dictionary<int, string> formatos)
        {
            string tipo = (string)celda.Attribute("t");
            if (tipo == "inlineStr")
            {
                return TextoDeElemento(celda);
            }

            XElement valor = celda.Element(XName.Get("v", NsMain));
            if (valor == null)
            {
                return string.Empty;
            }
            if (tipo == "s")
            {
                int indice;
                if (int.TryParse(valor.Value, out indice) && indice >= 0 && indice < cadenas.Length)
                {
                    return cadenas[indice];
                }
                return string.Empty;
            }
            int estilo;
            string formato;
            decimal numero;
            if ((tipo == null || tipo == "n") && int.TryParse((string)celda.Attribute("s"), out estilo) &&
                formatos.TryGetValue(estilo, out formato) &&
                decimal.TryParse(valor.Value, NumberStyles.Number, CultureInfo.InvariantCulture, out numero) &&
                numero >= 0 && decimal.Truncate(numero) == numero)
                return numero.ToString(formato, CultureInfo.InvariantCulture);
            return valor.Value;
        }

        private static int IndiceColumna(XElement celda)
        {
            string referencia = (string)celda.Attribute("r");
            if (string.IsNullOrEmpty(referencia))
            {
                return -1;
            }
            int indice = 0;
            foreach (char c in referencia)
            {
                if (c >= 'A' && c <= 'Z')
                {
                    indice = indice * 26 + (c - 'A' + 1);
                }
                else if (c >= 'a' && c <= 'z')
                {
                    indice = indice * 26 + (c - 'a' + 1);
                }
                else
                {
                    break;
                }
            }
            return indice - 1;
        }
    }
}
