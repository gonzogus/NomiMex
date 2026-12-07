using System;
using System.Collections.Generic;

namespace NomiMex.Entidades.Vistas
{
    /// <summary>Renglón de catálogo SAT ya extraído del archivo de Excel y listo para insertarse o actualizarse.</summary>
    public class CatalogoSatFila
    {
        public string Clave { get; set; }
        public string Descripcion { get; set; }
        public string ClavePais { get; set; }
        public string TextoExtra { get; set; }
        public bool AplicaPersonaFisica { get; set; }
        public bool AplicaPersonaMoral { get; set; }
        public CatalogoSatFormaPago FormaPago { get; set; }
        public CatalogoSatPais Pais { get; set; }
        public byte DecimalesMoneda { get; set; }
        public decimal? PorcentajeVariacionMoneda { get; set; }
        public string NotaUnidad { get; set; }
        public string SimboloUnidad { get; set; }
        public decimal? ValorMaximoComprobante { get; set; }
        public decimal? ValorMaximoNS { get; set; }
        public decimal? ValorMaximoNdS { get; set; }
        public List<string> RegimenesUsoCFDI { get; set; }
        public DateTime? InicioVigencia { get; set; }
        public DateTime? FinVigencia { get; set; }
        public bool Activo { get; set; }
    }
}
