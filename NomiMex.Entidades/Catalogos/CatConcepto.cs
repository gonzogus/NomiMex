namespace NomiMex.Entidades.Catalogos
{
    /// <summary>
    /// Tabla dbo.CatConcepto: catálogo oficial de Ingresos y Deducciones (SAT). Es la única fuente de conceptos de
    /// incidencia. Los conceptos marcados con <see cref="EsIncidencia"/> se pueden capturar manualmente como percepción
    /// o deducción del periodo; su importe lo da la fórmula vinculada (<see cref="FormulaId"/>, dbo.CatFormulaCalculo), que
    /// recibe la cantidad capturada en la unidad de <see cref="FormaCalculo"/> y el <see cref="FactorMultiplicador"/>.
    /// </summary>
    public class CatConcepto
    {
        public int ConceptoId { get; set; }
        public string ClaveSAT { get; set; }

        /// <summary>P = Percepción, D = Deducción, O = Otro pago.</summary>
        public string TipoConcepto { get; set; }

        public string Descripcion { get; set; }
        public bool EsGravado { get; set; }

        /// <summary>MONTO_FIJO, DIAS, HORAS o PORCENTAJE_SD. Nulo cuando el concepto no se captura como incidencia.</summary>
        public string FormaCalculo { get; set; }

        public decimal FactorMultiplicador { get; set; }

        /// <summary>Fórmula de dbo.CatFormulaCalculo que calcula el importe de la incidencia (columna CatConcepto.FormulaId).</summary>
        public int? FormulaId { get; set; }

        /// <summary>Nombre de la fórmula del importe; nulo si no tiene fórmula activa vinculada.</summary>
        public string FormulaNombre { get; set; }

        /// <summary>Expresión de la fórmula del importe; nula si no tiene fórmula activa vinculada.</summary>
        public string FormulaExpresion { get; set; }

        /// <summary>Verdadero cuando el concepto SAT se ofrece para capturar incidencias de percepción o deducción.</summary>
        public bool EsIncidencia { get; set; }

        /// <summary>Concepto que calcula el motor de nómina en cada recibo (sueldo, IMSS, ISR, subsidio): no se captura ni se quita.</summary>
        public bool EsBase { get; set; }

        public bool Activo { get; set; }

        /// <summary>Texto de presentación en combos: "ClaveSAT - Descripción".</summary>
        public string Texto
        {
            get { return ClaveSAT + " - " + Descripcion; }
        }

        /// <summary>Estado para listados del catálogo: habilitado para capturarse o pendiente de definir su regla.</summary>
        public string EstadoTexto
        {
            get { return !EsIncidencia ? "Sin regla de cálculo" : string.IsNullOrWhiteSpace(FormulaExpresion) ? "Sin fórmula vinculada" : "Habilitado"; }
        }
    }
}
