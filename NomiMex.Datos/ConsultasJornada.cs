namespace NomiMex.Datos
{
    /// <summary>
    /// Fragmento SQL común para conocer las horas del turno de un trabajador. Devuelve 0 cuando no tiene turno;
    /// el motor del recibo aplica entonces la jornada estándar del ejercicio.
    /// </summary>
    internal static class ConsultasJornada
    {
        public static string HorasJornada(string aliasEmpleado, bool bloquear = false)
        {
            // Solo las horas del turno propio del trabajador. Si no tiene turno, el motor aplica la jornada diaria
            // estándar del ejercicio (jornada semanal de ley / 6), de modo que el salario por hora sigue la reforma 48->46 h.
            string bloqueo = bloquear ? " WITH (HOLDLOCK)" : string.Empty;
            return "COALESCE((SELECT t.Horas FROM dbo.CatTurno t" + bloqueo + " WHERE t.TurnoId = " + aliasEmpleado + ".TurnoId), 0)";
        }
    }
}
