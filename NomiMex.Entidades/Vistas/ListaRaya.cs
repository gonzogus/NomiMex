using NomiMex.Entidades.Constantes;
using System.Collections.Generic;
using System.Linq;

namespace NomiMex.Entidades.Vistas
{
    public class ListaRaya
    {
        public PeriodoResumen Periodo { get; set; }
        public List<ReciboListado> Recibos { get; set; } = new List<ReciboListado>();

        /// <summary>Descripción del filtro aplicado; null cuando la lista contiene todos los recibos del periodo.</summary>
        public string Filtro { get; set; }

        public decimal TotalPercepciones => Recibos.Sum(r => r.TotalPercepciones);
        public decimal TotalDeducciones => Recibos.Sum(r => r.TotalDeducciones);
        public decimal TotalNeto => Recibos.Sum(r => r.NetoPagar);

        public bool EsProvisional
        {
            get
            {
                return (Periodo.Estatus != EstatusPeriodo.Autorizado && Periodo.Estatus != EstatusPeriodo.Cerrado &&
                        Periodo.Estatus != EstatusPeriodo.Timbrado) ||
                       Recibos.Any(r => r.Estatus != EstatusRecibo.Autorizado && r.Estatus != EstatusRecibo.Timbrado);
            }
        }
    }
}
