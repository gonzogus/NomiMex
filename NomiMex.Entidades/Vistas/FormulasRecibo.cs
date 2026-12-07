namespace NomiMex.Entidades.Vistas
{
    /// <summary>Fórmula del motor del recibo (dbo.CatFormulaCalculo): su nombre es la variable con que otras fórmulas la usan.</summary>
    public class FormulaCalculo
    {
        public string Nombre { get; set; }
        public string Expresion { get; set; }
        public string Descripcion { get; set; }
    }

    /// <summary>
    /// Renglón automático del recibo (dbo.CatReciboRenglon): concepto SAT, texto y las fórmulas o datos de donde salen su
    /// importe, su parte exenta y la cantidad que se muestra.
    /// </summary>
    public class RenglonRecibo
    {
        public int Orden { get; set; }
        public string TipoConcepto { get; set; }
        public string ClaveSAT { get; set; }
        public string Descripcion { get; set; }
        public string FormulaImporte { get; set; }
        public string FormulaExento { get; set; }
        public string VariableCantidad { get; set; }
        public string CodigosOrigen { get; set; }
    }

    /// <summary>Fórmula de dbo.CatFormulaCalculo (tipo INCIDENCIA o ARIT) que puede dar el importe de una incidencia.</summary>
    public class FormulaIncidencia
    {
        public int FormulaId { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Expresion { get; set; }
        public string Tipo { get; set; }

        public string Texto
        {
            get { return Nombre + "  →  " + Expresion; }
        }
    }

    /// <summary>
    /// Parámetro de cálculo (dbo.RelParametroCalculo). El más específico gana: empleado, luego periodo, luego empresa y al
    /// final el global, igual que dbo.fn_ResolverParametro.
    /// </summary>
    public class ParametroCalculo
    {
        public string Nombre { get; set; }
        public decimal Valor { get; set; }
        public int? EmpresaId { get; set; }
        public int? PeriodoId { get; set; }
        public int? EmpleadoId { get; set; }
    }
}
