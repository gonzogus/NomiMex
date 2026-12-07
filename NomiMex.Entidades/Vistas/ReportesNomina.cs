namespace NomiMex.Entidades.Vistas
{
    /// <summary>Renglón de la póliza contable del periodo, agrupado por centro de costo y concepto SAT.</summary>
    public class ResumenContableRenglon
    {
        /// <summary>Clave y descripción del centro de costo del contrato del trabajador en el periodo.</summary>
        public string CentroCosto { get; set; }
        public string TipoConcepto { get; set; }
        public string ClaveSAT { get; set; }
        public string Descripcion { get; set; }
        public int Trabajadores { get; set; }
        public decimal Gravado { get; set; }
        public decimal Exento { get; set; }
        public decimal Total { get; set; }

        public string Tipo
        {
            get
            {
                switch (TipoConcepto)
                {
                    case "P": return "Percepción";
                    case "D": return "Deducción";
                    case "O": return "Otro pago";
                    default: return TipoConcepto;
                }
            }
        }

        /// <summary>Cargo para percepciones y otros pagos (gasto); abono para deducciones (pasivo/retención).</summary>
        public decimal Cargo => TipoConcepto == "D" ? 0m : Total;
        public decimal Abono => TipoConcepto == "D" ? Total : 0m;
    }

    /// <summary>Acumulado anual de un trabajador a partir de ProcAcumuladoMensual.</summary>
    public class AcumuladoAnualEmpleado
    {
        public int EmpleadoId { get; set; }
        public string NumeroEmpleado { get; set; }
        public string NombreEmpleado { get; set; }
        public string RFC { get; set; }
        public int Meses { get; set; }
        public decimal TotalPercepciones { get; set; }
        public decimal BaseGravadaISR { get; set; }
        public decimal BaseExentaISR { get; set; }
        public decimal ISRRetenido { get; set; }
        public decimal SubsidioEntregado { get; set; }
        public decimal CuotaObrera { get; set; }
        public decimal TotalDeducciones { get; set; }
    }
}
