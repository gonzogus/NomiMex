using System;
using System.Collections.Generic;

namespace NomiMex.Entidades.Procesos
{
    /// <summary>Tipos de baja admitidos por dbo.DocEmpleadoBaja.</summary>
    public static class TipoBaja
    {
        public const string Voluntaria = "VOLUNTARIA";
        public const string Justificada = "JUSTIFICADA";
        public const string Injustificada = "INJUSTIFICADA";
        public const string Defuncion = "DEFUNCION";
        public const string Pension = "PENSION";
        public const string RescisionPatron = "RESCISION_PATRON";

        public static readonly string[] Todos = { Voluntaria, Justificada, Injustificada, Defuncion, Pension, RescisionPatron };
    }

    /// <summary>Estatus de dbo.DocFiniquito.</summary>
    public static class EstatusFiniquito
    {
        public const string Calculado = "CALCULADO";
        public const string Revisado = "REVISADO";
        public const string Pagado = "PAGADO";
    }

    /// <summary>Renglón del finiquito (dbo.DocFiniquitoDetalle).</summary>
    public class FiniquitoDetalleItem
    {
        public string Concepto { get; set; }
        public decimal? DiasBase { get; set; }
        public decimal? SalarioBase { get; set; }
        public decimal ImporteBruto { get; set; }
        public decimal ImporteExento { get; set; }
        public decimal ImporteGravado { get; set; }
    }

    /// <summary>Datos que el módulo de finiquitos reúne del trabajador a la fecha de baja.</summary>
    public class DatosFiniquitoEmpleado
    {
        public decimal DiasVacacionesPendientes { get; set; }
        public decimal DiasVacacionesAnioEnCurso { get; set; }
        public decimal DiasAguinaldoPagadosAnio { get; set; }
        public decimal FaltasAnio { get; set; }
        public bool RetieneIsr { get; set; }
    }

    /// <summary>Finiquito o liquidación calculado con las fórmulas FINIQUITO_* del catálogo.</summary>
    public class ResultadoCalculoFiniquito
    {
        public ResultadoCalculoFiniquito()
        {
            Detalle = new List<FiniquitoDetalleItem>();
            Advertencias = new List<string>();
        }

        public int EmpleadoId { get; set; }
        public DateTime FechaIngreso { get; set; }
        public DateTime FechaBaja { get; set; }
        public string TipoBaja { get; set; }
        public decimal DiasSueldoPendiente { get; set; }
        public bool Indemniza20DiasPorAnio { get; set; }
        public bool DescontarFaltas { get; set; }
        public decimal SalarioDiario { get; set; }
        public decimal SDI { get; set; }
        public decimal AniosServicio { get; set; }
        public List<FiniquitoDetalleItem> Detalle { get; set; }
        public decimal TotalBruto { get; set; }
        public decimal TotalExento { get; set; }
        public decimal TotalGravado { get; set; }
        public decimal IsrOrdinario { get; set; }
        public decimal IsrSeparacion { get; set; }
        public decimal IsrTotal { get; set; }
        public decimal TotalNeto { get; set; }
        public List<string> Advertencias { get; set; }
    }

    /// <summary>Finiquito registrado (dbo.DocFiniquito con su baja).</summary>
    public class FiniquitoListado
    {
        public int FiniquitoId { get; set; }
        public int BajaId { get; set; }
        public int EmpleadoId { get; set; }
        public string NumeroEmpleado { get; set; }
        public string NombreCompleto { get; set; }
        public DateTime FechaBaja { get; set; }
        public string TipoBaja { get; set; }
        public DateTime FechaCalculo { get; set; }
        public decimal TotalBruto { get; set; }
        public decimal ISRFiniquito { get; set; }
        public decimal TotalNeto { get; set; }
        public string Estatus { get; set; }
        public string Observaciones { get; set; }
    }
}
