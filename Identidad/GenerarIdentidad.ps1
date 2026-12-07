<#
    Identidad gráfica de NomiMex. Dibuja la marca de forma vectorial y genera:
      - NomiMex.Presentacion\NomiMex.ico   icono de la aplicación (16 a 256 px)
      - NomiMex_Icono.png                  isotipo a 512 px
      - NomiMex_Isotipo.svg                isotipo vectorial
      - NomiMex_Logo_Horizontal.png        isotipo + nombre + lema, para fondos claros
      - NomiMex_Logo_Horizontal_Blanco.png el mismo para fondos oscuros
      - NomiMex_Logo_Vertical.png          isotipo sobre nombre y lema; es la imagen del inicio de sesión
      - NomiMex_Logo_Compacto.png          isotipo + nombre, sin lema; es la imagen del panel lateral

    Uso:  powershell -ExecutionPolicy Bypass -File Identidad\GenerarIdentidad.ps1
    El icono lo toma el proyecto al compilar. Las dos imágenes de las pantallas están incrustadas en sus .resx, al doble
    del tamaño de su control: si cambia la marca hay que volver a asignarlas en el diseñador (PicLogo de FrmLogin y
    PicLogoLateral de FrmPrincipal).
#>
param(
    [string]$Salida = $PSScriptRoot,
    [string]$Icono = (Join-Path $PSScriptRoot '..\NomiMex.Presentacion\NomiMex.ico')
)
$ErrorActionPreference = 'Stop'

Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @'
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

public static class IdentidadNomiMex
{
    // Paleta de la marca
    public static readonly Color Marino = Color.FromArgb(15, 44, 89);
    public static readonly Color MarinoClaro = Color.FromArgb(31, 82, 150);
    public static readonly Color MarinoOscuro = Color.FromArgb(9, 29, 63);
    public static readonly Color Verde = Color.FromArgb(11, 132, 92);       // sobre fondos claros
    public static readonly Color VerdeVivo = Color.FromArgb(40, 204, 143);  // sobre el marino
    public static readonly Color Renglones = Color.FromArgb(150, 181, 228);

    public const string Nombre1 = "Nomi";
    public const string Nombre2 = "Mex";
    public const string Lema = "Precisi\u00F3n fiscal en cada recibo.";
    public const string Fuente = "Century Gothic";
    public const string FuenteAlterna = "Segoe UI";

    // ---------- Geometría del isotipo, en un lienzo de 100 x 100 ----------

    const float CentroX = 50f, CentroY = 50f, Radio = 48f, CorteEsquina = 9f;

    static PointF[] Hexagono(float radio)
    {
        PointF[] v = new PointF[6];
        for (int i = 0; i < 6; i++)
        {
            double a = Math.PI / 180.0 * (-90 + 60 * i);
            v[i] = new PointF(CentroX + (float)(radio * Math.Cos(a)), CentroY + (float)(radio * Math.Sin(a)));
        }
        return v;
    }

    // Asta izquierda de la M con su hombro
    static readonly PointF[] Asta = { P(22.4f, 27.1f), P(32.7f, 27.1f), P(42.3f, 37.8f), P(35.7f, 44.7f), P(32.7f, 41.7f), P(32.7f, 73.1f), P(22.4f, 73.1f) };
    // Palomita: completa la M y sube hacia la derecha
    static readonly PointF[] Palomita = { P(37.8f, 47.3f), P(44.5f, 40.2f), P(51.8f, 48.0f), P(71.7f, 27.0f), P(80.0f, 27.0f), P(52.0f, 62.9f) };
    // Asta derecha, en verde
    static readonly PointF[] AstaVerde = { P(72.7f, 41.7f), P(72.7f, 73.1f), P(61.4f, 73.1f), P(54.3f, 65.4f) };
    // Renglones del recibo, detrás de la M
    static readonly PointF[][] Lineas =
    {
        new[] { P(38.7f, 27.1f), P(58.8f, 27.1f), P(58.8f, 29.9f), P(41.2f, 29.9f) },
        new[] { P(43.4f, 32.4f), P(58.8f, 32.4f), P(58.8f, 35.2f), P(45.9f, 35.2f) },
        new[] { P(36.2f, 59.9f), P(43.4f, 59.9f), P(45.9f, 62.7f), P(36.2f, 62.7f) },
        new[] { P(36.2f, 65.1f), P(48.2f, 65.1f), P(50.7f, 67.9f), P(36.2f, 67.9f) },
        new[] { P(36.2f, 70.3f), P(52.9f, 70.3f), P(55.4f, 73.1f), P(36.2f, 73.1f) }
    };

    static PointF P(float x, float y) { return new PointF(x, y); }

    static PointF Hacia(PointF desde, PointF hasta, float distancia)
    {
        float dx = hasta.X - desde.X, dy = hasta.Y - desde.Y;
        float largo = (float)Math.Sqrt(dx * dx + dy * dy);
        return new PointF(desde.X + dx / largo * distancia, desde.Y + dy / largo * distancia);
    }

    static GraphicsPath Redondeado(PointF[] v, float corte)
    {
        GraphicsPath p = new GraphicsPath();
        int n = v.Length;
        for (int i = 0; i < n; i++)
        {
            PointF b = v[i];
            PointF e = Hacia(b, v[(i + n - 1) % n], corte), s = Hacia(b, v[(i + 1) % n], corte);
            PointF c1 = new PointF(e.X + 2f / 3f * (b.X - e.X), e.Y + 2f / 3f * (b.Y - e.Y));
            PointF c2 = new PointF(s.X + 2f / 3f * (b.X - s.X), s.Y + 2f / 3f * (b.Y - s.Y));
            p.AddBezier(e, c1, c2, s);
        }
        p.CloseFigure();
        return p;
    }

    static PointF[] Escalar(PointF[] puntos, float factor)
    {
        PointF[] r = new PointF[puntos.Length];
        for (int i = 0; i < puntos.Length; i++)
            r[i] = new PointF(CentroX + (puntos[i].X - CentroX) * factor, CentroY + (puntos[i].Y - CentroY) * factor);
        return r;
    }

    /// <summary>
    /// Dibuja el isotipo en el rectángulo indicado. Detalle 0: tamaños muy pequeños (trazos más gruesos, sin renglones);
    /// 1: sin renglones; 2: completo.
    /// </summary>
    public static void DibujarIsotipo(Graphics g, RectangleF destino, int detalle)
    {
        GraphicsState estado = g.Save();
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.TranslateTransform(destino.X, destino.Y);
        g.ScaleTransform(destino.Width / 100f, destino.Height / 100f);

        float radio = detalle == 0 ? 49.5f : Radio;
        using (GraphicsPath fondo = Redondeado(Hexagono(radio), CorteEsquina))
        using (LinearGradientBrush relleno = new LinearGradientBrush(new PointF(30f, 0f), new PointF(70f, 100f), MarinoClaro, MarinoOscuro))
        {
            g.FillPath(relleno, fondo);
        }
        if (detalle > 0)
        {
            // Filo claro: separa el icono de los fondos oscuros
            using (GraphicsPath filo = Redondeado(Hexagono(radio - 1.1f), CorteEsquina - 0.6f))
            using (Pen pluma = new Pen(Color.FromArgb(detalle == 1 ? 84 : 56, 255, 255, 255), detalle == 1 ? 2.2f : 1.2f))
            {
                g.DrawPath(pluma, filo);
            }
        }

        float factor = detalle == 0 ? 1.16f : detalle == 1 ? 1.08f : 1f;
        if (detalle == 2)
        {
            using (SolidBrush b = new SolidBrush(Renglones))
                foreach (PointF[] linea in Lineas) g.FillPolygon(b, linea);
        }
        using (SolidBrush verde = new SolidBrush(VerdeVivo)) g.FillPolygon(verde, Escalar(AstaVerde, factor));
        g.FillPolygon(Brushes.White, Escalar(Asta, factor));
        g.FillPolygon(Brushes.White, Escalar(Palomita, factor));
        g.Restore(estado);
    }

    static int DetallePara(int lado) { return lado <= 24 ? 0 : lado < 64 ? 1 : 2; }

    /// <summary>Isotipo de lado x lado pixeles, dibujado en grande y reducido para que los bordes queden limpios.</summary>
    public static Bitmap CrearIsotipo(int lado)
    {
        return CrearIsotipo(lado, DetallePara(lado));
    }

    public static Bitmap CrearIsotipo(int lado, int detalle)
    {
        int factor = Math.Max(1, (int)Math.Ceiling(768.0 / lado));
        using (Bitmap grande = new Bitmap(lado * factor, lado * factor, PixelFormat.Format32bppArgb))
        {
            using (Graphics g = Graphics.FromImage(grande))
            {
                g.Clear(Color.Transparent);
                DibujarIsotipo(g, new RectangleF(0, 0, grande.Width, grande.Height), detalle);
            }
            return Reducir(grande, lado, lado);
        }
    }

    static Bitmap Reducir(Bitmap origen, int ancho, int alto)
    {
        Bitmap actual = origen;
        // Reducción a mitades: evita el dentado de una reducción muy grande en un solo paso
        while (actual.Width / 2 >= ancho && actual.Width % 2 == 0 && actual.Height % 2 == 0)
        {
            Bitmap mitad = Copiar(actual, actual.Width / 2, actual.Height / 2);
            if (actual != origen) actual.Dispose();
            actual = mitad;
        }
        if (actual.Width == ancho && actual.Height == alto && actual != origen) return actual;
        Bitmap final = Copiar(actual, ancho, alto);
        if (actual != origen) actual.Dispose();
        return final;
    }

    static Bitmap Copiar(Bitmap origen, int ancho, int alto)
    {
        Bitmap b = new Bitmap(ancho, alto, PixelFormat.Format32bppArgb);
        using (Graphics g = Graphics.FromImage(b))
        using (ImageAttributes atributos = new ImageAttributes())
        {
            atributos.SetWrapMode(WrapMode.TileFlipXY);
            g.CompositingMode = CompositingMode.SourceCopy;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.DrawImage(origen, new Rectangle(0, 0, ancho, alto), 0, 0, origen.Width, origen.Height, GraphicsUnit.Pixel, atributos);
        }
        return b;
    }

    // ---------- Icono de Windows ----------

    public static readonly int[] TamanosIcono = { 16, 20, 24, 32, 40, 48, 64, 96, 128, 256 };

    public static void GuardarIcono(string ruta)
    {
        List<byte[]> imagenes = new List<byte[]>();
        foreach (int lado in TamanosIcono)
        {
            using (Bitmap b = CrearIsotipo(lado)) imagenes.Add(lado >= 64 ? Png(b) : Dib(b));   // PNG en los grandes: archivo más ligero
        }
        using (FileStream fs = File.Create(ruta))
        using (BinaryWriter w = new BinaryWriter(fs))
        {
            w.Write((short)0); w.Write((short)1); w.Write((short)TamanosIcono.Length);
            int posicion = 6 + 16 * TamanosIcono.Length;
            for (int i = 0; i < TamanosIcono.Length; i++)
            {
                byte lado = (byte)(TamanosIcono[i] >= 256 ? 0 : TamanosIcono[i]);
                w.Write(lado); w.Write(lado); w.Write((byte)0); w.Write((byte)0);
                w.Write((short)1); w.Write((short)32);
                w.Write(imagenes[i].Length); w.Write(posicion);
                posicion += imagenes[i].Length;
            }
            foreach (byte[] imagen in imagenes) w.Write(imagen);
        }
    }

    static byte[] Png(Bitmap b)
    {
        using (MemoryStream ms = new MemoryStream()) { b.Save(ms, ImageFormat.Png); return ms.ToArray(); }
    }

    // Mapa de bits de icono: 32 bits con canal alfa, filas de abajo hacia arriba, seguido de la máscara de transparencia
    static byte[] Dib(Bitmap b)
    {
        int lado = b.Width, filaMascara = ((lado + 31) / 32) * 4;
        byte[] pixeles = new byte[lado * lado * 4];
        BitmapData datos = b.LockBits(new Rectangle(0, 0, lado, lado), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        try
        {
            for (int y = 0; y < lado; y++)
                Marshal.Copy(new IntPtr(datos.Scan0.ToInt64() + (long)y * datos.Stride), pixeles, y * lado * 4, lado * 4);
        }
        finally { b.UnlockBits(datos); }

        using (MemoryStream ms = new MemoryStream())
        using (BinaryWriter w = new BinaryWriter(ms))
        {
            w.Write(40); w.Write(lado); w.Write(lado * 2); w.Write((short)1); w.Write((short)32);
            w.Write(0); w.Write(pixeles.Length + filaMascara * lado); w.Write(0); w.Write(0); w.Write(0); w.Write(0);
            for (int y = lado - 1; y >= 0; y--) w.Write(pixeles, y * lado * 4, lado * 4);
            for (int y = lado - 1; y >= 0; y--)
            {
                byte[] fila = new byte[filaMascara];
                for (int x = 0; x < lado; x++)
                    if (pixeles[(y * lado + x) * 4 + 3] == 0) fila[x / 8] |= (byte)(0x80 >> (x % 8));
                w.Write(fila);
            }
            w.Flush();
            return ms.ToArray();
        }
    }

    // ---------- Logotipos (isotipo + nombre) ----------

    static FontFamily FamiliaDeMarca()
    {
        foreach (string nombre in new[] { Fuente, FuenteAlterna })
        {
            try
            {
                FontFamily f = new FontFamily(nombre);
                if (f.IsStyleAvailable(FontStyle.Bold)) return f;
            }
            catch (ArgumentException) { }
        }
        return FontFamily.GenericSansSerif;
    }

    static GraphicsPath Texto(string texto, FontFamily familia, FontStyle estilo, float em)
    {
        GraphicsPath p = new GraphicsPath();
        p.AddString(texto, familia, (int)estilo, em, new PointF(0, 0), StringFormat.GenericTypographic);
        return p;
    }

    static void Mover(GraphicsPath p, float dx, float dy, float escala)
    {
        using (Matrix m = new Matrix())
        {
            m.Translate(dx, dy);
            m.Scale(escala, escala);
            p.Transform(m);
        }
    }

    /// <summary>
    /// Logotipo. <paramref name="vertical"/>: isotipo arriba y nombre abajo; si no, isotipo a la izquierda.
    /// <paramref name="fondoOscuro"/>: nombre en blanco y verde vivo. <paramref name="altoIsotipo"/> en pixeles.
    /// </summary>
    public static Bitmap CrearLogo(bool vertical, bool conLema, bool fondoOscuro, int altoIsotipo)
    {
        const int Muestreo = 2;
        float h = altoIsotipo * Muestreo;
        FontFamily familia = FamiliaDeMarca();
        Color colorNombre = fondoOscuro ? Color.White : Marino;
        Color colorMex = fondoOscuro ? VerdeVivo : Verde;
        Color colorLema = fondoOscuro ? Color.FromArgb(214, 226, 244) : Marino;

        float em = vertical ? h * 0.50f : h * (conLema ? 0.56f : 0.60f);
        using (GraphicsPath nombre = Texto(Nombre1 + Nombre2, familia, FontStyle.Bold, em))
        using (GraphicsPath mex = Texto(Nombre2, familia, FontStyle.Bold, em))
        using (GraphicsPath lema = Texto(Lema, familia, FontStyle.Regular, em))
        {
            RectangleF cajaNombre = nombre.GetBounds();
            float corte = cajaNombre.Right - mex.GetBounds().Width - em * 0.02f;   // donde termina "Nomi" y empieza "Mex"

            // El lema se ajusta al ancho del nombre
            RectangleF cajaLema = lema.GetBounds();
            float escalaLema = cajaNombre.Width / cajaLema.Width;
            float altoLema = conLema ? cajaLema.Height * escalaLema : 0f;
            float separaLema = conLema ? em * 0.16f : 0f;
            float altoTexto = cajaNombre.Height + separaLema + altoLema;

            float margen = h * 0.04f;
            float separa = vertical ? h * 0.16f : h * 0.20f;
            float ancho, alto, xIso, yIso, xTexto, yTexto;
            if (vertical)
            {
                ancho = Math.Max(h, cajaNombre.Width) + 2 * margen;
                alto = h + separa + altoTexto + 2 * margen;
                xIso = (ancho - h) / 2f; yIso = margen;
                xTexto = (ancho - cajaNombre.Width) / 2f; yTexto = margen + h + separa;
            }
            else
            {
                ancho = h + separa + cajaNombre.Width + 2 * margen;
                alto = h + 2 * margen;
                xIso = margen; yIso = margen;
                xTexto = margen + h + separa; yTexto = margen + (h - altoTexto) / 2f;
            }

            int anchoPx = (int)Math.Ceiling(ancho / Muestreo) * Muestreo, altoPx = (int)Math.Ceiling(alto / Muestreo) * Muestreo;
            using (Bitmap grande = new Bitmap(anchoPx, altoPx, PixelFormat.Format32bppArgb))
            {
                using (Graphics g = Graphics.FromImage(grande))
                {
                    g.Clear(Color.Transparent);
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    DibujarIsotipo(g, new RectangleF(xIso, yIso, h, h), 2);

                    float dx = xTexto - cajaNombre.X, dy = yTexto - cajaNombre.Y;
                    Mover(nombre, dx, dy, 1f);
                    float xCorte = corte + dx;
                    using (SolidBrush b = new SolidBrush(colorNombre))
                    {
                        g.SetClip(new RectangleF(0, 0, xCorte, altoPx));
                        g.FillPath(b, nombre);
                    }
                    using (SolidBrush b = new SolidBrush(colorMex))
                    {
                        g.SetClip(new RectangleF(xCorte, 0, anchoPx - xCorte, altoPx));
                        g.FillPath(b, nombre);
                    }
                    g.ResetClip();
                    if (conLema)
                    {
                        Mover(lema, xTexto - cajaLema.X * escalaLema, yTexto + cajaNombre.Height + separaLema - cajaLema.Y * escalaLema, escalaLema);
                        using (SolidBrush b = new SolidBrush(colorLema)) g.FillPath(b, lema);
                    }
                }
                return Copiar(grande, anchoPx / Muestreo, altoPx / Muestreo);
            }
        }
    }

    // ---------- Isotipo vectorial ----------

    static string N(float v) { return v.ToString("0.##", CultureInfo.InvariantCulture); }

    static string Puntos(PointF[] puntos)
    {
        StringBuilder sb = new StringBuilder();
        foreach (PointF p in puntos) sb.Append(sb.Length > 0 ? " " : "").Append(N(p.X)).Append(',').Append(N(p.Y));
        return sb.ToString();
    }

    static string TrazoRedondeado(PointF[] v, float corte)
    {
        StringBuilder sb = new StringBuilder();
        int n = v.Length;
        for (int i = 0; i < n; i++)
        {
            PointF b = v[i];
            PointF e = Hacia(b, v[(i + n - 1) % n], corte), s = Hacia(b, v[(i + 1) % n], corte);
            sb.Append(i == 0 ? "M" : " L").Append(N(e.X)).Append(' ').Append(N(e.Y));
            sb.Append(" Q").Append(N(b.X)).Append(' ').Append(N(b.Y)).Append(' ').Append(N(s.X)).Append(' ').Append(N(s.Y));
        }
        return sb.Append(" Z").ToString();
    }

    static string Hex(Color c) { return "#" + c.R.ToString("X2") + c.G.ToString("X2") + c.B.ToString("X2"); }

    public static void GuardarSvg(string ruta)
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 100 100\" width=\"512\" height=\"512\">");
        sb.AppendLine("  <title>NomiMex</title>");
        sb.AppendLine("  <defs><linearGradient id=\"fondo\" gradientUnits=\"userSpaceOnUse\" x1=\"30\" y1=\"0\" x2=\"70\" y2=\"100\">" +
                      "<stop offset=\"0\" stop-color=\"" + Hex(MarinoClaro) + "\"/><stop offset=\"1\" stop-color=\"" + Hex(MarinoOscuro) + "\"/></linearGradient></defs>");
        sb.AppendLine("  <path d=\"" + TrazoRedondeado(Hexagono(Radio), CorteEsquina) + "\" fill=\"url(#fondo)\"/>");
        sb.AppendLine("  <path d=\"" + TrazoRedondeado(Hexagono(Radio - 1.1f), CorteEsquina - 0.6f) + "\" fill=\"none\" stroke=\"#FFFFFF\" stroke-opacity=\"0.22\" stroke-width=\"1.2\"/>");
        sb.AppendLine("  <g fill=\"" + Hex(Renglones) + "\">");
        foreach (PointF[] linea in Lineas) sb.AppendLine("    <polygon points=\"" + Puntos(linea) + "\"/>");
        sb.AppendLine("  </g>");
        sb.AppendLine("  <polygon points=\"" + Puntos(AstaVerde) + "\" fill=\"" + Hex(VerdeVivo) + "\"/>");
        sb.AppendLine("  <polygon points=\"" + Puntos(Asta) + "\" fill=\"#FFFFFF\"/>");
        sb.AppendLine("  <polygon points=\"" + Puntos(Palomita) + "\" fill=\"#FFFFFF\"/>");
        sb.AppendLine("</svg>");
        File.WriteAllText(ruta, sb.ToString(), new UTF8Encoding(false));
    }

    static void GuardarPng(Bitmap b, string ruta)
    {
        using (b) b.Save(ruta, ImageFormat.Png);
    }

    public static void GenerarTodo(string carpeta, string rutaIcono)
    {
        Directory.CreateDirectory(carpeta);
        GuardarIcono(rutaIcono);
        GuardarPng(CrearIsotipo(512), Path.Combine(carpeta, "NomiMex_Icono.png"));
        GuardarSvg(Path.Combine(carpeta, "NomiMex_Isotipo.svg"));
        GuardarPng(CrearLogo(false, true, false, 256), Path.Combine(carpeta, "NomiMex_Logo_Horizontal.png"));
        GuardarPng(CrearLogo(false, true, true, 256), Path.Combine(carpeta, "NomiMex_Logo_Horizontal_Blanco.png"));
        GuardarPng(CrearLogo(true, true, false, 210), Path.Combine(carpeta, "NomiMex_Logo_Vertical.png"));
        GuardarPng(CrearLogo(false, false, false, 104), Path.Combine(carpeta, "NomiMex_Logo_Compacto.png"));
    }
}
'@

$Salida = [IO.Path]::GetFullPath($Salida)
$Icono = [IO.Path]::GetFullPath($Icono)
[IdentidadNomiMex]::GenerarTodo($Salida, $Icono)
"Identidad generada en $Salida"
"Icono de la aplicación: $Icono"
