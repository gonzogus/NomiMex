using NomiMex.Negocio;
using System;
using System.Windows.Forms;

namespace NomiMex.Presentacion
{
    /// <summary>Alertas estándar de la aplicación (MessageBox) para errores de negocio, técnicos y confirmaciones.</summary>
    internal static class Mensajes
    {
        public static void Mostrar(Exception ex, string titulo)
        {
            ExcepcionNegocio negocio = ex as ExcepcionNegocio;
            if (negocio != null && !negocio.EsErrorTecnico)
            {
                MessageBox.Show(negocio.Message, titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (negocio != null)
            {
                MessageBox.Show(negocio.Message, titulo + " - Error de base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Ocurrió un error inesperado: " + ex.Message, titulo, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void Informacion(string mensaje, string titulo)
        {
            MessageBox.Show(mensaje, titulo, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Advertencia(string mensaje, string titulo)
        {
            MessageBox.Show(mensaje, titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static bool Confirmar(string mensaje, string titulo)
        {
            return MessageBox.Show(mensaje, titulo, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
                   == DialogResult.Yes;
        }

        public static DialogResult Pregunta(string mensaje, string titulo)
        {
            return MessageBox.Show(mensaje, titulo, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        }

        /// <summary>Pregunta de tres vías (Sí / No / Cancelar); el predeterminado es "Cancelar".</summary>
        public static DialogResult PreguntaConCancelar(string mensaje, string titulo)
        {
            return MessageBox.Show(mensaje, titulo, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button3);
        }

        public static void Exito(string mensaje, string titulo)
        {
            MessageBox.Show(mensaje, titulo, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Error(string mensaje, string titulo)
        {
            MessageBox.Show(mensaje, titulo, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>Confirmación estándar para bajas/eliminaciones; el botón predeterminado es "No".</summary>
        public static bool ConfirmarEliminacion(string elemento, string titulo)
        {
            return MessageBox.Show("¿Desea eliminar " + elemento + "?" + Environment.NewLine + Environment.NewLine +
                                   "Esta acción no se puede deshacer.", titulo, MessageBoxButtons.YesNo,
                                   MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        /// <summary>Confirmación para acciones críticas (cierre, reverso, timbrado, cancelación); el predeterminado es "No".</summary>
        public static bool ConfirmarAccionCritica(string mensaje, string titulo)
        {
            return MessageBox.Show(mensaje, titulo, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2)
                   == DialogResult.Yes;
        }

        /// <summary>Aviso uniforme cuando el rol no permite la acción solicitada.</summary>
        public static void SinPermiso(string titulo)
        {
            MessageBox.Show("Su rol no tiene permiso para realizar esta operación. Solicite el acceso al administrador del sistema.",
                titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
