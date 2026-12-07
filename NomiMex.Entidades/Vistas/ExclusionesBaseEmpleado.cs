namespace NomiMex.Entidades.Vistas
{
    /// <summary>
    /// Conceptos base (IMSS, ISR, subsidio) que un trabajador calcula o no. Refleja las filas permanentes
    /// (PeriodoId NULL) de dbo.RelEmpleadoConceptoExcluido para la ficha del empleado.
    /// </summary>
    public class ExclusionesBaseEmpleado
    {
        public bool CalculaIMSS { get; set; } = true;
        public bool RetieneISR { get; set; } = true;
        public bool AplicaSubsidio { get; set; } = true;
    }
}
