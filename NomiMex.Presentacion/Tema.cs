using System.Drawing;

namespace NomiMex.Presentacion
{
    /// <summary>
    /// Paleta institucional de NomiMex. Los formularios fijan estos valores literalmente en su .Designer.cs para que el
    /// diseñador muestre el aspecto real; esta clase se usa solo para coloreado dinámico en tiempo de ejecución
    /// (estados de validación, resaltado de filas) y como referencia del estándar.
    /// </summary>
    internal static class Tema
    {
        public static readonly Color AzulMarino = Color.FromArgb(15, 44, 89);
        public static readonly Color VerdeEsmeralda = Color.FromArgb(0, 135, 90);
        public static readonly Color AzulAcero = Color.FromArgb(43, 108, 176);
        public static readonly Color GrisHumo = Color.FromArgb(244, 246, 249);
        public static readonly Color GrisCarbon = Color.FromArgb(30, 41, 59);

        public static readonly Color TextoSecundario = Color.FromArgb(100, 116, 139);
        public static readonly Color SubtituloEncabezado = Color.FromArgb(203, 213, 225);
        public static readonly Color Borde = Color.FromArgb(203, 213, 225);
        public static readonly Color LineaRejilla = Color.FromArgb(226, 232, 240);
        public static readonly Color Peligro = Color.FromArgb(185, 28, 28);
        public static readonly Color Advertencia = Color.FromArgb(180, 83, 9);
        public static readonly Color FondoError = Color.FromArgb(254, 226, 226);
        public static readonly Color FondoAdvertencia = Color.FromArgb(254, 243, 199);
        public static readonly Color FondoExito = Color.FromArgb(220, 252, 231);

        public const string Fuente = "Segoe UI";
    }
}
