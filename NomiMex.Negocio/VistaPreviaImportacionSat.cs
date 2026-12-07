using NomiMex.Entidades.Vistas;
using System.Collections.Generic;
using System.Data;

namespace NomiMex.Negocio
{
    /// <summary>Un renglón del archivo del SAT que se insertará o modificará al aplicar la importación.</summary>
    public class CambioCatalogoSat
    {
        public const string Nuevo = "NUEVO";
        public const string Modificado = "MODIFICADO";

        public string Tipo { get; set; }
        public string Clave { get; set; }
        public string DescripcionActual { get; set; }
        public string DescripcionNueva { get; set; }

        /// <summary>Campos que cambian, con valor anterior → nuevo (vacío en los registros nuevos).</summary>
        public string Detalle { get; set; }
    }

    /// <summary>
    /// Resultado de leer un archivo del SAT y compararlo con el catálogo actual, antes de modificar la base de datos.
    /// Conserva los renglones ya validados para que <see cref="CatalogoSatBLL.AplicarImportacion"/> no vuelva a leer el Excel.
    /// </summary>
    public class VistaPreviaImportacionSat
    {
        /// <summary>Máximo de cambios que se listan; los conteos siempre son completos.</summary>
        public const int MaximoCambiosListados = 5000;

        public VistaPreviaImportacionSat()
        {
            Cambios = new List<CambioCatalogoSat>();
            Lectura = new ResultadoImportacionSat();
        }

        public string ClaveCatalogo { get; set; }
        public string Catalogo { get; set; }
        public int Nuevos { get; set; }
        public int Modificados { get; set; }
        public int SinCambios { get; set; }

        /// <summary>Registros vigentes en la base que no vienen en el archivo; la importación no los modifica.</summary>
        public int AusentesEnArchivo { get; set; }

        public List<CambioCatalogoSat> Cambios { get; private set; }

        /// <summary>Renglones leídos y omitidos durante la lectura del archivo.</summary>
        public ResultadoImportacionSat Lectura { get; internal set; }

        public bool HayCambios => Nuevos + Modificados > 0;
        public bool ListaTruncada => Nuevos + Modificados > Cambios.Count;
        public bool Aplicada { get; internal set; }

        internal List<CatalogoSatFila> Filas { get; set; }
        internal DataTable Tabla { get; set; }

        public string Resumen()
        {
            string texto = string.Format("Renglones leídos: {0:N0}   ·   Nuevos: {1:N0}   ·   Modificados: {2:N0}   ·   Sin cambios: {3:N0}",
                Lectura.RenglonesLeidos, Nuevos, Modificados, SinCambios);
            if (AusentesEnArchivo > 0) texto += string.Format("   ·   Activos en BD no incluidos en el archivo: {0:N0}", AusentesEnArchivo);
            if (Lectura.Omitidos.Count > 0) texto += string.Format("   ·   Omitidos: {0:N0}", Lectura.Omitidos.Count);
            return texto;
        }
    }
}
