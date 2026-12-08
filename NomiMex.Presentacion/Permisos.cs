using NomiMex.Entidades.Constantes;
using NomiMex.Negocio;
using System.Windows.Forms;

namespace NomiMex.Presentacion
{
    /// <summary>
    /// Aplicación uniforme de permisos (dbo.CatPermiso) en la UI: las acciones que el rol no puede ejecutar se
    /// deshabilitan y muestran el motivo en un ToolTip. La validación definitiva la repite la capa de negocio.
    /// </summary>
    internal static class Permisos
    {
        private const string MotivoSinPermiso = "Su rol no tiene permiso para esta acción.";

        public static bool Aplicar(ModuloSistema modulo, AccionSistema accion, ToolTip ayuda, params Control[] controles)
        {
            bool puede = ControlAcceso.Puede(modulo, accion);
            foreach (Control control in controles)
            {
                if (control == null)
                {
                    continue;
                }
                if (!puede)
                {
                    control.Enabled = false;
                    if (ayuda != null)
                    {
                        ayuda.SetToolTip(control, MotivoSinPermiso);
                    }
                }
            }
            return puede;
        }

        public static bool Aplicar(ModuloSistema modulo, AccionSistema accion, params Control[] controles)
        {
            return Aplicar(modulo, accion, null, controles);
        }

        /// <summary>Verifica el permiso antes de ejecutar una acción; si no lo tiene, avisa con el mensaje estándar.</summary>
        public static bool Verificar(ModuloSistema modulo, AccionSistema accion, string titulo)
        {
            if (ControlAcceso.Puede(modulo, accion))
            {
                return true;
            }
            if (SesionActual.Expirada)
            {
                Mensajes.Advertencia("La sesión expiró. Cierre sesión e inicie de nuevo para continuar.", titulo);
                return false;
            }
            Mensajes.SinPermiso(titulo);
            return false;
        }
    }
}
