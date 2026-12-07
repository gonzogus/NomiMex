using System;

namespace NomiMex.Entidades.Catalogos
{
    /// <summary>
    /// Tabla dbo.CatSatEstado (catálogo oficial SAT c_Estado).
    /// </summary>
    public class CatSatEstado
    {
        public string Clave { get; set; }
        public string ClavePais { get; set; } = "MEX";
        public string Descripcion { get; set; }
        public DateTime FechaInicioVigencia { get; set; }
        public DateTime? FechaFinVigencia { get; set; }
        public bool Activo { get; set; } = true;

        /// <summary>Texto amigable para ComboBox (ej. "SLP - San Luis Potosí").</summary>
        public string TextoMostrar => string.IsNullOrWhiteSpace(Clave)
            ? Descripcion
            : $"{Clave} - {Descripcion}";
    }
}
