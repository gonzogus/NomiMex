using System;

namespace NomiMex.Entidades.Procesos
{
    public class VacacionesSaldoItem
    {
        public int VacacionesSaldoId { get; set; }
        public int EmpleadoId { get; set; }
        public int AnioAntiguedad { get; set; }
        public decimal DiasCorrespondientes { get; set; }
        public decimal DiasDisfrutados { get; set; }
        public decimal DiasDisponibles { get; set; }
    }

    public class ResultadoCalculoVacaciones
    {
        public int EmpleadoId { get; set; }
        public decimal DiasSolicitados { get; set; }
        public decimal SalarioDiario { get; set; }
        public decimal PorcentajePrima { get; set; }
        public decimal ImporteVacaciones { get; set; }
        public decimal PrimaVacacionalTotal { get; set; }
        public decimal PrimaVacacionalExenta { get; set; }
        public decimal PrimaVacacionalGravada { get; set; }
        public decimal TopeExentoUMA { get; set; }
        /// <summary>ISR y neto si la prima se paga sola, en un periodo extraordinario (fórmulas ISR y PRIMA_VACACIONAL_NETO).</summary>
        public decimal IsrEstimado { get; set; }
        public decimal NetoEstimado { get; set; }
    }

    public class VacacionesPeriodoItem
    {
        public int PeriodoId { get; set; }
        public string Periodo { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public decimal Dias { get; set; }
    }

    /// <summary>Prima vacacional ya enviada a un periodo de nómina (incidencia SAT 021 del trabajador).</summary>
    public class VacacionesEnviadasItem
    {
        public int IncidenciaId { get; set; }
        public decimal Dias { get; set; }
        public decimal Prima { get; set; }
        public string Periodo { get; set; }
        public string EstatusPeriodo { get; set; }
        public string Observaciones { get; set; }
    }

    public class ResultadoCalculoAguinaldo
    {
        public int EmpleadoId { get; set; }
        /// <summary>Periodo usado para calcular; se requiere el mismo destino al enviar a nómina.</summary>
        public int? PeriodoId { get; set; }
        public int Ejercicio { get; set; }
        public DateTime FechaIngreso { get; set; }
        public DateTime FechaCorte { get; set; }
        /// <summary>Opción utilizada para descontar las faltas registradas en el cálculo.</summary>
        public bool DescontarFaltas { get; set; }
        public decimal DiasTrabajadosAnio { get; set; }
        public decimal DiasFaltas { get; set; }
        public decimal DiasAguinaldoLey { get; set; }
        public decimal DiasProporcionales { get; set; }
        public decimal SalarioDiario { get; set; }
        public decimal AguinaldoBruto { get; set; }
        public decimal AguinaldoExento { get; set; }
        public decimal AguinaldoGravado { get; set; }
        public decimal TopeExentoUMA { get; set; }
        /// <summary>ISR y neto si el aguinaldo se paga solo, en un periodo extraordinario (fórmulas ISR y AGUINALDO_NETO).</summary>
        public decimal IsrEstimado { get; set; }
        public decimal NetoEstimado { get; set; }
    }
}
