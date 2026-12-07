using System.Drawing;
using System.IO;

namespace NomiMex.Presentacion
{
    /// <summary>Identidad de la aplicación en las ventanas: el icono de NomiMex.</summary>
    internal static class Marca
    {
        private const string RecursoIcono = "NomiMex.Presentacion.NomiMex.ico";
        private static Icon _icono;

        /// <summary>
        /// Icono de la aplicación con todos sus tamaños (el mismo del ejecutable). Cada ventana lo asigna en su constructor;
        /// si no se pudo cargar devuelve null y la ventana conserva el icono genérico.
        /// </summary>
        public static Icon Icono
        {
            get
            {
                if (_icono == null)
                {
                    using (Stream recurso = typeof(Marca).Assembly.GetManifestResourceStream(RecursoIcono))
                    {
                        if (recurso != null)
                        {
                            _icono = new Icon(recurso);
                        }
                    }
                }
                return _icono;
            }
        }
    }
}
