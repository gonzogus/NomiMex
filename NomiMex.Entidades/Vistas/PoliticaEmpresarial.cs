using System;

namespace NomiMex.Entidades.Vistas
{
    /// <summary>
    /// Vigencia de la política de prestaciones de una empresa (dbo.CatPoliticaEmpresarial). Las fórmulas del catálogo leen
    /// estos valores según la fecha del cálculo; una vigencia nueva cierra la anterior el día previo a su inicio. Los topes fiscales
    /// (exenciones en UMA y horas extra sin gravar) se conservan de la vigencia anterior: no son prestaciones de la empresa.
    /// </summary>
    public class PoliticaEmpresarial
    {
        public int PoliticaId { get; set; }
        public int EmpresaId { get; set; }
        public DateTime FechaInicioVigencia { get; set; }
        public DateTime? FechaFinVigencia { get; set; }
        public bool Activa { get; set; }
        public decimal DiasAguinaldo { get; set; }
        public decimal PorcentajePrimaVacacional { get; set; }
        public decimal DiasPrimaAntiguedad { get; set; }
        public decimal FactorTopePrimaAntiguedad { get; set; }
        public decimal FactorHoraExtraDoble { get; set; }
        public decimal FactorHoraExtraTriple { get; set; }
        public decimal FactorDiaFestivoLaborado { get; set; }
        public decimal PorcentajePrimaDominical { get; set; }
        public decimal DiasIndemnizacion3Meses { get; set; }
        public decimal DiasIndemnizacion20DiasAnio { get; set; }
        public string CreadoPor { get; set; }
        public DateTime FechaCreacion { get; set; }

        public string Vigencia
        {
            get
            {
                return FechaInicioVigencia.ToString("dd/MM/yyyy") + " - " +
                    (FechaFinVigencia.HasValue ? FechaFinVigencia.Value.ToString("dd/MM/yyyy") : "vigente");
            }
        }
    }
}
