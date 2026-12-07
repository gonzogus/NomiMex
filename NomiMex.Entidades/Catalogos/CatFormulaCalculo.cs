using System;

namespace NomiMex.Entidades.Catalogos
{
    /// <summary>Tipo de fórmula (dbo.CatTipoFormula): RECIBO, INCIDENCIA, ARIT…</summary>
    public class CatTipoFormula
    {
        public int TipoFormulaId { get; set; }
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public string EjemploExpresion { get; set; }

        public override string ToString() => Codigo + " — " + Descripcion;
    }

    /// <summary>Fórmula del catálogo dbo.CatFormulaCalculo, tal como se edita en el mantenimiento.</summary>
    public class CatFormulaCalculo
    {
        public int FormulaId { get; set; }
        public int TipoFormulaId { get; set; }
        public string TipoCodigo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string ExpresionCalculo { get; set; }
        public string VariablesDisponibles { get; set; }
        public bool Activa { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string CreadoPor { get; set; }
    }

    /// <summary>Parámetro de cálculo (dbo.RelParametroCalculo) con su alcance, para el mantenimiento.</summary>
    public class RelParametroCalculo
    {
        public int ParametroId { get; set; }
        public string Nombre { get; set; }
        public decimal Valor { get; set; }
        public int? EmpresaId { get; set; }
        public int? PeriodoId { get; set; }
        public int? EmpleadoId { get; set; }
        public bool Activo { get; set; }

        /// <summary>Descripción legible del alcance (Global, Empresa, Periodo …, Empleado …).</summary>
        public string Alcance { get; set; }

        /// <summary>Solo los parámetros globales o de empresa se editan aquí; los de periodo o empleado vienen de sus módulos.</summary>
        public bool Editable => !PeriodoId.HasValue && !EmpleadoId.HasValue;
    }
}
