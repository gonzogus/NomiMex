using NomiMex.Entidades.Documentos;
using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.IO;
using System.Linq;

namespace NomiMex.Presentacion
{
    /// <summary>
    /// Dibuja el recibo de nómina con el formato clásico tipo PDF (dos recibos por hoja tamaño Carta si se invoca por par,
    /// o un recibo en la mitad superior de la página). Lo comparten la consulta de recibos y el pre-recibo.
    /// </summary>
    internal static class ImpresorRecibo
    {
        public static void Dibujar(PrintPageEventArgs e, ReciboImpresion r)
        {
            DibujarEnBloque(e.Graphics, r, e.MarginBounds.Left, e.MarginBounds.Top, e.MarginBounds.Width);
            e.HasMorePages = false;
        }

        /// <summary>
        /// Permite imprimir uno o dos recibos en la misma página (mitad superior y mitad inferior),
        /// replicando exactamente la distribución de "Recibos de nomina semana 46.pdf".
        /// </summary>
        public static void DibujarDoble(PrintPageEventArgs e, ReciboImpresion superior, ReciboImpresion inferior = null)
        {
            float x = e.MarginBounds.Left;
            float y = e.MarginBounds.Top;
            float ancho = e.MarginBounds.Width;
            float mitadAlto = e.MarginBounds.Height / 2f;

            DibujarEnBloque(e.Graphics, superior, x, y, ancho);

            if (inferior != null)
            {
                // Línea punteada opcional de corte a mitad de hoja
                using (Pen corte = new Pen(Color.Gray, 0.6f) { DashStyle = DashStyle.Dash })
                {
                    e.Graphics.DrawLine(corte, x, y + mitadAlto - 4f, x + ancho, y + mitadAlto - 4f);
                }

                DibujarEnBloque(e.Graphics, inferior, x, y + mitadAlto + 8f, ancho);
            }
        }

        private static void DibujarEnBloque(Graphics g, ReciboImpresion r, float x, float yInicio, float ancho)
        {
            float y = yInicio;
            float mitad = ancho / 2f;

            using (Font fTitulo = new Font("Arial", 13f, FontStyle.Bold))
            using (Font fPatron = new Font("Arial", 9.5f, FontStyle.Bold | FontStyle.Italic))
            using (Font fBold = new Font("Arial", 8.5f, FontStyle.Bold))
            using (Font fNormal = new Font("Arial", 8.5f, FontStyle.Regular))
            using (Font fPequena = new Font("Arial", 7.2f, FontStyle.Regular))
            using (Font fLegal = new Font("Arial", 6.8f, FontStyle.Regular))
            using (Brush negro = new SolidBrush(Color.Black))
            using (Brush gris = new SolidBrush(Color.FromArgb(60, 60, 60)))
            using (Pen bordeGrueso = new Pen(Color.Black, 1.1f))
            using (Pen lineaFina = new Pen(Color.Black, 0.75f))
            using (StringFormat derecha = new StringFormat { Alignment = StringAlignment.Far })
            using (StringFormat centro = new StringFormat { Alignment = StringAlignment.Center })
            {
                // -----------------------------------------------------------------
                // 1. ENCABEZADO: Logo a la izquierda, Título y Patrón a la derecha
                // -----------------------------------------------------------------
                DibujarLogoIzquierda(g, r.EmpresaLogo, x, y, 165f, 46f);

                float xCentroDer = x + 170f;
                float anchoCentroDer = ancho - 170f;
                g.DrawString("Recibo de Nomina", fTitulo, negro, new RectangleF(xCentroDer, y, anchoCentroDer, 20f), centro);
                g.DrawString(r.Empresa ?? string.Empty, fPatron, negro, new RectangleF(xCentroDer, y + 20f, anchoCentroDer, 16f), centro);

                string datosPatron = string.IsNullOrWhiteSpace(r.RegistroPatronal)
                    ? "RFC: " + r.EmpresaRFC
                    : "RFC: " + r.EmpresaRFC + "   Reg. Pat.: " + r.RegistroPatronal;
                g.DrawString(datosPatron, fBold, negro, new RectangleF(xCentroDer, y + 36f, anchoCentroDer, 15f), centro);

                y += 54f;

                // -----------------------------------------------------------------
                // 2. RECUADRO DATOS DEL EMPLEADO Y PERIODO
                // -----------------------------------------------------------------
                float altoCajaEmp = 64f;
                g.DrawRectangle(bordeGrueso, x, y, ancho, altoCajaEmp);

                // Fila 1: No. Empleado | Nombre Completo | R.F.C.
                g.DrawString(r.NumeroEmpleado ?? string.Empty, fBold, negro, x + 6f, y + 5f);
                g.DrawString(r.NombreEmpleado ?? string.Empty, fBold, negro, x + 48f, y + 5f);
                g.DrawString("R.F.C.  " + r.EmpleadoRFC, fBold, negro, new RectangleF(x, y + 5f, ancho - 8f, 15f), derecha);

                // Fila 2: Puesto | Días | Periodo #N
                g.DrawString("Puesto:", fNormal, negro, x + 48f, y + 22f);
                g.DrawString(r.Recibo.SnapshotPuesto ?? string.Empty, fBold, negro, x + 98f, y + 22f);

                // Uso de string.Format para evitar error de sobrecarga ToString(string) en tipos Nullable<decimal>
                g.DrawString(string.Format("Días:   {0:0.##}", r.Recibo.SnapshotDiasPagados), fNormal, negro, x + mitad + 35f, y + 22f);
                g.DrawString(string.Format("Periodo #{0}", r.NumeroPeriodo), fBold, negro, new RectangleF(x, y + 22f, ancho - 8f, 15f), derecha);

                // Fila 3: Salario diario | Periodicidad y Fechas del periodo
                g.DrawString(string.Format("Salario diario:  {0:C2}", r.Recibo.SnapshotSalarioDiario), fNormal, negro, x + 48f, y + 39f);

                string fechasRango = string.Format("{0}   {1:dd/MMM/yyyy}  al  {2:dd/MMM/yyyy}",
                    r.TipoPeriodo, r.FechaInicioPeriodo, r.FechaFinPeriodo);
                g.DrawString(fechasRango, fNormal, negro, new RectangleF(x, y + 39f, ancho - 8f, 15f), derecha);

                y += altoCajaEmp + 4f;

                // -----------------------------------------------------------------
                // 3. TABLA DIVIDIDA: PERCEPCIONES (Izquierda) | DEDUCCIONES (Derecha)
                // -----------------------------------------------------------------
                List<DocReciboDetalle> percepciones = r.Detalles.Where(d => d.TipoConcepto != "D").ToList();
                List<DocReciboDetalle> deducciones = r.Detalles.Where(d => d.TipoConcepto == "D").ToList();

                float yTablaInicio = y;

                g.DrawString("PERCEPCIONES", fBold, negro, new RectangleF(x, y, mitad, 15f), centro);
                g.DrawString("DEDUCCIONES", fBold, negro, new RectangleF(x + mitad, y, mitad, 15f), centro);
                y += 16f;

                g.DrawString("Concepto", fNormal, negro, x + 36f, y);
                g.DrawString("Importe", fNormal, negro, new RectangleF(x, y, mitad - 10f, 15f), derecha);

                g.DrawString("Concepto", fNormal, negro, x + mitad + 36f, y);
                g.DrawString("Importe", fNormal, negro, new RectangleF(x + mitad, y, mitad - 10f, 15f), derecha);
                y += 15f;

                g.DrawLine(lineaFina, x, y, x + ancho, y);
                y += 4f;

                float yIzq = y;
                float yDer = y;

                foreach (DocReciboDetalle p in percepciones)
                {
                    yIzq = DibujarRenglonConcepto(g, p, x, yIzq, mitad - 8f, fNormal, fPequena, negro, derecha);
                }

                foreach (DocReciboDetalle d in deducciones)
                {
                    yDer = DibujarRenglonConcepto(g, d, x + mitad, yDer, mitad - 8f, fNormal, fPequena, negro, derecha);
                }

                float yFinConceptos = Math.Max(Math.Max(yIzq, yDer), y + 95f);

                g.DrawLine(lineaFina, x + mitad, yTablaInicio, x + mitad, yFinConceptos + 38f);

                y = yFinConceptos + 4f;

                // -----------------------------------------------------------------
                // 4. SUMAS Y NETO A PAGAR
                // -----------------------------------------------------------------
                g.DrawLine(lineaFina, x + mitad - 85f, y, x + mitad - 8f, y);
                g.DrawLine(lineaFina, x + ancho - 85f, y, x + ancho - 8f, y);
                y += 3f;

                g.DrawString("Suma Percepciones", fBold, negro, x + mitad - 195f, y);
                g.DrawString(string.Format("{0:C2}", r.Recibo.TotalPercepciones), fBold, negro, new RectangleF(x, y, mitad - 8f, 15f), derecha);

                g.DrawString("Suma deducciones", fBold, negro, x + ancho - 195f, y);
                g.DrawString(string.Format("{0:C2}", r.Recibo.TotalDeducciones), fBold, negro, new RectangleF(x + mitad, y, mitad - 8f, 15f), derecha);
                y += 18f;

                g.DrawString("Neto a pagar", fBold, negro, x + ancho - 195f, y);
                g.DrawString(string.Format("{0:C2}", r.Recibo.NetoPagar), fBold, negro, new RectangleF(x + mitad, y, mitad - 8f, 15f), derecha);

                g.DrawLine(lineaFina, x + ancho - 85f, y + 15f, x + ancho - 8f, y + 15f);
                g.DrawLine(lineaFina, x + ancho - 85f, y + 17.5f, x + ancho - 8f, y + 17.5f);

                y += 22f;

                if (!string.IsNullOrWhiteSpace(r.Recibo.Notas))
                {
                    g.DrawString("Notas: " + r.Recibo.Notas.Trim(), fPequena, gris, new RectangleF(x + 4f, y, ancho - 8f, 22f));
                    y += 22f;
                }

                // -----------------------------------------------------------------
                // 5. PIE DE RECIBO: Leyenda de conformidad y Firma del empleado
                // -----------------------------------------------------------------
                string leyenda = "Recibí de la empresa arriba mencionada, la cantidad neta a que este documento se refiere,\n" +
                                 "estando conforme con las percepciones y deducciones que en el aparecen especificados.";
                g.DrawString(leyenda, fLegal, negro, x + 4f, y + 4f);

                float xFirmaIni = x + mitad + 35f;
                float xFirmaFin = x + ancho - 25f;
                g.DrawLine(lineaFina, xFirmaIni, y + 16f, xFirmaFin, y + 16f);
                g.DrawString("Firma del empleado", fNormal, negro,
                    new RectangleF(xFirmaIni, y + 19f, xFirmaFin - xFirmaIni, 15f), centro);
            }
        }

        private static void DibujarLogoIzquierda(Graphics g, byte[] logo, float x, float y, float anchoMax, float altoMax)
        {
            if (logo == null || logo.Length == 0)
            {
                return;
            }

            try
            {
                using (MemoryStream ms = new MemoryStream(logo))
                using (Image imagen = Image.FromStream(ms))
                {
                    float escala = Math.Min(anchoMax / imagen.Width, altoMax / imagen.Height);
                    float w = imagen.Width * escala;
                    float h = imagen.Height * escala;
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.DrawImage(imagen, x, y, w, h);
                }
            }
            catch (ArgumentException)
            {
            }
        }

        private static float DibujarRenglonConcepto(Graphics g, DocReciboDetalle d, float x, float y, float anchoColumna,
                                                    Font fuente, Font fClave, Brush negro, StringFormat derecha)
        {
            float anchoTexto = anchoColumna - 115f;
            SizeF medida = g.MeasureString(d.Descripcion ?? string.Empty, fuente, (int)anchoTexto);
            float alto = Math.Max(15f, medida.Height + 2f);

            g.DrawString(d.ClaveConceptoSAT ?? string.Empty, fClave, negro, x + 6f, y + 1f);
            g.DrawString(d.Descripcion ?? string.Empty, fuente, negro, new RectangleF(x + 36f, y, anchoTexto, alto));
            g.DrawString(string.Format("{0:C2}", d.ImporteTotal), fuente, negro, new RectangleF(x, y, anchoColumna, 15f), derecha);

            return y + alto;
        }
    }
}