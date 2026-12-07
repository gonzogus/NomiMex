using System;

namespace NomiMex.Entidades.Vistas
{
    /// <summary>Renglón de un archivo de carga masiva de incidencias y su resultado de validación o aplicación.</summary>
    public class RenglonCargaIncidencia
    {
        public int Linea { get; set; }
        public string NumeroEmpleado { get; set; }
        /// <summary>I = incidencia legal (faltas, incapacidades, horas extra); P = percepción; D = deducción.</summary>
        public string Tipo { get; set; }
        public string Clave { get; set; }
        public DateTime? Fecha { get; set; }
        public decimal Cantidad { get; set; }
        public string Observaciones { get; set; }

        public int EmpleadoId { get; set; }
        public string NombreEmpleado { get; set; }
        public int ConceptoId { get; set; }
        public string Concepto { get; set; }

        /// <summary>LISTO, ERROR o APLICADO.</summary>
        public string Estado { get; set; }
        public string Mensaje { get; set; }
        /// <summary>Error de formato detectado al leer el archivo (no se corrige al volver a validar).</summary>
        public string ErrorLectura { get; set; }
    }
}
