using NomiMex.Entidades.Vistas;
using PdfSharp;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace NomiMex.Presentacion
{
    internal static class PdfListaRaya
    {
        private static readonly double[] Anchos = { 53, 225, 45, 136, 136, 136 };
        private const double Margen = 24;
        private const double AltoLinea = 11;

        public static byte[] Generar(ListaRaya lista)
        {
            if (lista == null || lista.Periodo == null || lista.Recibos == null || lista.Recibos.Count == 0)
                throw new ArgumentException("La lista de raya no contiene recibos.");

            using (var documento = new PdfDocument())
            using (var salida = new MemoryStream())
            {
                documento.Info.Title = "Lista de raya";
                var titulo = new XFont("Arial", 14, XFontStyleEx.Bold);
                var normal = new XFont("Arial", 8, XFontStyleEx.Regular);
                var negritas = new XFont("Arial", 8, XFontStyleEx.Bold);
                int indice = 0;
                bool totalImpreso = false;
                while (!totalImpreso)
                {
                    PdfPage pagina = documento.AddPage();
                    pagina.Size = PageSize.Letter;
                    pagina.Orientation = PageOrientation.Landscape;
                    using (XGraphics g = XGraphics.FromPdfPage(pagina))
                    {
                        double limite = pagina.Height.Point - Margen - 20;
                        double y = Encabezado(g, lista, titulo, normal, negritas, documento.PageCount);
                        double inicioFilas = y;
                        if (y + 20 > limite)
                            throw new InvalidOperationException("El encabezado de la lista de raya excede el tamaño de la página.");
                        while (indice < lista.Recibos.Count)
                        {
                            ReciboListado r = lista.Recibos[indice];
                            string[] valores = { r.NumeroEmpleado ?? "", r.NombreEmpleado ?? "",
                                r.DiasPagadosReporte.HasValue ? r.DiasPagadosReporte.Value.ToString("0.##") : "Sin dato",
                                r.TotalPercepciones.ToString("N2"), r.TotalDeducciones.ToString("N2"), r.NetoPagar.ToString("N2") };
                            List<string>[] lineas = PrepararLineas(g, normal, valores);
                            double alto = lineas.Max(l => l.Count) * AltoLinea + 6;
                            if (alto > limite - inicioFilas)
                                throw new InvalidOperationException("Un renglón de la lista de raya excede el tamaño de la página.");
                            if (y + alto > limite) break;
                            DibujarFila(g, normal, lineas, y, alto);
                            y += alto;
                            indice++;
                        }
                        if (indice == lista.Recibos.Count && y + 24 <= limite)
                        {
                            string[] totales = { "", "TOTAL (" + lista.Recibos.Count + ")", "",
                                lista.TotalPercepciones.ToString("N2", CultureInfo.CurrentCulture),
                                lista.TotalDeducciones.ToString("N2", CultureInfo.CurrentCulture),
                                lista.TotalNeto.ToString("N2", CultureInfo.CurrentCulture) };
                            List<string>[] lineas = PrepararLineas(g, negritas, totales);
                            double alto = lineas.Max(l => l.Count) * AltoLinea + 6;
                            if (y + alto <= limite)
                            {
                                DibujarFila(g, negritas, lineas, y, alto);
                                totalImpreso = true;
                            }
                        }
                    }
                }
                documento.Save(salida, false);
                return salida.ToArray();
            }
        }

        private static double Encabezado(XGraphics g, ListaRaya lista, XFont titulo, XFont normal, XFont negritas, int pagina)
        {
            PeriodoResumen p = lista.Periodo;
            g.DrawString("Lista de raya", titulo, XBrushes.Black, Margen, 35);
            double y = 52;
            foreach (string linea in Partir(g, negritas, p.Empresa ?? "", Anchos.Sum()))
            {
                g.DrawString(linea, negritas, XBrushes.Black, Margen, y);
                y += 12;
            }
            string descripcion = string.Format("{0} #{1}   {2:dd/MM/yyyy} - {3:dd/MM/yyyy}   Pago: {4:dd/MM/yyyy}",
                p.TipoPeriodo, p.NumeroPeriodo, p.FechaInicio, p.FechaFin, p.FechaPago);
            foreach (string linea in Partir(g, normal, descripcion, Anchos.Sum()))
            {
                g.DrawString(linea, normal, XBrushes.Black, Margen, y);
                y += 12;
            }
            g.DrawString("Estatus: " + p.Estatus +
                (lista.EsProvisional ? "  -  PROVISIONAL: solo recibos guardados; puede estar incompleto." : ""), negritas,
                lista.EsProvisional ? XBrushes.DarkRed : XBrushes.Black, Margen, y);
            if (!string.IsNullOrWhiteSpace(lista.Filtro))
            {
                y += 12;
                foreach (string linea in Partir(g, normal, "Filtro: " + lista.Filtro + "  (" + lista.Recibos.Count + " trabajador(es))", Anchos.Sum()))
                {
                    g.DrawString(linea, normal, XBrushes.Black, Margen, y);
                    y += 12;
                }
                y -= 12;
            }
            g.DrawString("Página " + pagina, normal, XBrushes.Black, new XRect(680, 21, 88, 14), XStringFormats.TopRight);
            y += 10;
            string[] encabezados = { "No.", "Trabajador", "Días", "Percepciones ($)", "Deducciones ($)", "Neto ($)" };
            double x = Margen;
            for (int i = 0; i < Anchos.Length; i++)
            {
                g.DrawRectangle(XPens.Gray, XBrushes.LightGray, x, y, Anchos[i], 20);
                g.DrawString(encabezados[i], negritas, XBrushes.Black, new XRect(x + 3, y + 2, Anchos[i] - 6, 16),
                    i < 2 ? XStringFormats.CenterLeft : XStringFormats.CenterRight);
                x += Anchos[i];
            }
            return y + 20;
        }

        private static List<string>[] PrepararLineas(XGraphics g, XFont font, string[] valores)
        {
            var resultado = new List<string>[valores.Length];
            for (int i = 0; i < valores.Length; i++)
                resultado[i] = Partir(g, font, valores[i], Anchos[i] - 6);
            return resultado;
        }

        private static List<string> Partir(XGraphics g, XFont font, string texto, double ancho)
        {
            var lineas = new List<string>();
            string linea = "";
            foreach (char caracter in texto.Replace('\r', ' ').Replace('\n', ' '))
            {
                string siguiente = linea + caracter;
                if (linea.Length > 0 && g.MeasureString(siguiente, font).Width > ancho)
                {
                    lineas.Add(linea);
                    linea = caracter.ToString();
                }
                else linea = siguiente;
            }
            lineas.Add(linea);
            return lineas;
        }

        private static void DibujarFila(XGraphics g, XFont font, List<string>[] lineas, double y, double alto)
        {
            double x = Margen;
            for (int i = 0; i < Anchos.Length; i++)
            {
                g.DrawRectangle(XPens.LightGray, x, y, Anchos[i], alto);
                for (int j = 0; j < lineas[i].Count; j++)
                    g.DrawString(lineas[i][j], font, XBrushes.Black,
                        new XRect(x + 3, y + 3 + j * AltoLinea, Anchos[i] - 6, AltoLinea),
                        i < 2 ? XStringFormats.CenterLeft : XStringFormats.CenterRight);
                x += Anchos[i];
            }
        }
    }
}
