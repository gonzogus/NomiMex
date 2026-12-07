namespace NomiMex.Datos
{
    /// <summary>
    /// Fragmento SQL común con la regla de pertenencia de un trabajador a un periodo de nómina, la que aplica el cálculo del recibo:
    /// en un periodo ordinario pertenece quien tiene contrato vigente de la periodicidad del periodo; en un periodo especial
    /// (periodicidad SAT 99) pertenece quien fue asignado al periodo, es decir, quien tiene en él un recibo no cancelado.
    /// </summary>
    internal static class ConsultasPeriodo
    {
        public static string EmpleadoPertenece(string aliasEmpleado, string aliasPeriodo, bool bloquear = false)
        {
            string bloqueo = bloquear ? " WITH (HOLDLOCK)" : string.Empty;
            return "(CASE WHEN EXISTS (SELECT 1 FROM dbo.CatSatPeriodicidadPago ppx " +
                   "WHERE ppx.PeriodicidadPagoId = " + aliasPeriodo + ".PeriodicidadPagoId AND ppx.Clave = N'99') " +
                   "THEN CASE WHEN EXISTS (SELECT 1 FROM dbo.DocReciboNomina rx" + bloqueo + " WHERE rx.PeriodoId = " + aliasPeriodo + ".PeriodoId " +
                   "AND rx.EmpleadoId = " + aliasEmpleado + ".EmpleadoId AND rx.Estatus <> 'CANCELADO') THEN 1 ELSE 0 END " +
                   "ELSE CASE WHEN EXISTS (SELECT 1 FROM dbo.DocContratoEmpleado cx" + bloqueo + " WHERE cx.EmpleadoId = " + aliasEmpleado + ".EmpleadoId " +
                   "AND cx.Activo = 1 AND cx.PeriodicidadPagoId = " + aliasPeriodo + ".PeriodicidadPagoId) THEN 1 ELSE 0 END END = 1)";
        }
    }
}
