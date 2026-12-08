using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace NomiMex.Datos
{
    /// <summary>
    /// Autoriza y cierra periodos y consulta sus recibos. El cierre se comparte con prenómina para validar las amortizaciones
    /// dentro de la misma transacción. El cálculo del recibo lo hacen las fórmulas.
    /// </summary>
    public class NominaDAL
    {
        public void AutorizarPeriodo(int periodoId, int? usuarioId, string comentario)
        {
            AccesoDatos.EjecutarSP("dbo.sp_AutorizarPeriodo",
                AccesoDatos.Parametro("@PeriodoId", periodoId),
                AccesoDatos.ParametroEntero("@UsuarioId", usuarioId),
                AccesoDatos.Parametro("@Comentario", comentario));
        }

        public void CerrarPeriodo(int periodoId)
        {
            new PreNominaDAL().CerrarPeriodoProcesado(periodoId, false, null, null);
        }

        public void ReversarCalculo(int periodoId, int? usuarioId, string motivo)
        {
            AccesoDatos.EjecutarSP("dbo.sp_ReversarCalculo",
                AccesoDatos.Parametro("@PeriodoId", periodoId),
                AccesoDatos.ParametroEntero("@UsuarioId", usuarioId),
                AccesoDatos.Parametro("@Motivo", motivo));
        }

        /// <summary>
        /// Empleados que calculará la nómina del periodo: activos, con datos salariales para su régimen y que pertenecen al
        /// periodo (por contrato vigente de la periodicidad o, en un periodo especial, por haber sido asignados a él).
        /// </summary>
        public int ContarEmpleadosElegibles(int periodoId)
        {
            object r = AccesoDatos.Escalar(
                "SELECT COUNT(1) FROM dbo.ProcPeriodoNomina pn " +
                "INNER JOIN dbo.CatEmpleado e ON e.EmpresaId = pn.EmpresaId AND e.Estatus = 'ACTIVO' AND e.FechaIngreso <= pn.FechaFin " +
                "LEFT JOIN dbo.CatEmpleadoDatosIMSS d ON d.EmpleadoId = e.EmpleadoId " +
                "OUTER APPLY (SELECT TOP 1 c.TipoRegimenId, c.RemuneracionDiaria FROM dbo.DocContratoEmpleado c " +
                "             WHERE c.EmpleadoId=e.EmpleadoId AND c.Activo=1 ORDER BY c.FechaInicio DESC, c.EmpleadoContratoId DESC) c " +
                "WHERE pn.PeriodoId = @Id AND " + FiltroDatosCalculoEmpleado + " AND " +
                ConsultasPeriodo.EmpleadoPertenece("e", "pn"),
                AccesoDatos.Parametro("@Id", periodoId));
            return Convert.ToInt32(r);
        }

        private static string FiltroDatosCalculoEmpleado
        {
            get { return "(d.EmpleadoId IS NOT NULL OR (c.TipoRegimenId = 6 AND c.RemuneracionDiaria > 0))"; }
        }

        public int ContarFestivosPrecargados(int periodoId)
        {
            object r = AccesoDatos.Escalar(
                "SELECT COUNT(1) FROM dbo.ProcIncidencias i JOIN dbo.CatConcepto c ON c.ConceptoId = i.IdConceptoSAT " +
                "WHERE i.IdPeriodo = @Periodo AND i.Estatus = 'ACTIVA' AND i.FechaIncidencia IS NULL " +
                "AND c.TipoConcepto = 'P' AND c.ClaveSAT = '055' AND i.Observaciones = N'Día festivo laborado (precargado)'",
                AccesoDatos.Parametro("@Periodo", periodoId));
            return Convert.ToInt32(r);
        }

        /// <summary>Totales de incidencias activas por empleado, con el mismo criterio que usa el cálculo de la nómina.</summary>
        public Dictionary<int, IncidenciasEmpleado> ObtenerIncidenciasPorEmpleado(int periodoId)
        {
            return ObtenerIncidenciasPorEmpleado(periodoId, null);
        }

        private const string ConsultaIncidenciasPeriodo =
                "SELECT i.IdEmpleado AS EmpleadoId, COUNT(1) AS TotalActivas, " +
                "ISNULL(SUM(CASE WHEN c.DisminuyeDias = 1 AND c.FormaCalculo = 'DIAS' THEN i.CantidadOValor ELSE 0 END), 0) AS DiasDescontados, " +
                "ISNULL(SUM(CASE WHEN (c.ClaveSAT = '019' AND c.TipoConcepto IN ('P','I')) " +
                "OR (c.ClaveSAT = 'HE_DOBLE' AND c.TipoConcepto = 'I') THEN i.CantidadOValor ELSE 0 END), 0) AS HorasExtraDobles, " +
                "ISNULL(SUM(CASE WHEN c.ClaveSAT = 'HE_TRIPLE' AND c.TipoConcepto = 'I' THEN i.CantidadOValor ELSE 0 END), 0) AS HorasExtraTriples, " +
                "ISNULL(SUM(CASE WHEN c.ClaveSAT = 'DIAS_FESTIVOS' AND c.TipoConcepto = 'I' THEN i.CantidadOValor ELSE 0 END), 0) AS DiasFestivos, " +
                "ISNULL(SUM(CASE WHEN (c.ClaveSAT = '020' AND c.TipoConcepto = 'P') OR " +
                "(c.ClaveSAT = 'PRIMA_DOM' AND c.TipoConcepto = 'I') THEN i.CantidadOValor ELSE 0 END), 0) AS DiasPrimaDominical, " +
                "ISNULL(SUM(CASE WHEN c.ClaveSAT = '002' AND c.TipoConcepto = 'P' THEN i.CantidadOValor ELSE 0 END), 0) AS DiasAguinaldo, " +
                "ISNULL(SUM(CASE WHEN c.ClaveSAT = '021' AND c.TipoConcepto = 'P' THEN i.CantidadOValor ELSE 0 END), 0) AS DiasPrimaVac, " +
                "ISNULL(SUM(CASE WHEN c.ClaveSAT = '022' AND c.TipoConcepto = 'P' THEN i.CantidadOValor ELSE 0 END), 0) AS DiasAntiguedad, " +
                "ISNULL(SUM(CASE WHEN c.ClaveSAT = '025' AND c.TipoConcepto = 'P' THEN i.CantidadOValor ELSE 0 END), 0) AS DiasIndemniz, " +
                "ISNULL(SUM(CASE WHEN c.ClaveSAT = 'BONO' AND c.TipoConcepto = 'I' THEN i.CantidadOValor ELSE 0 END), 0) AS Bonos, " +
                "ISNULL(SUM(CASE WHEN c.ClaveSAT = 'DESCUENTO' AND c.TipoConcepto = 'I' THEN i.CantidadOValor ELSE 0 END), 0) AS Descuentos, " +
                "ISNULL(SUM(CASE WHEN c.ClaveSAT = '003' AND c.TipoConcepto = 'P' THEN i.ImporteCalculado ELSE 0 END), 0) AS ImportePTU " +
                "FROM dbo.ProcIncidencias i INNER JOIN dbo.CatConcepto c ON c.ConceptoId = i.IdConceptoSAT " +
                "WHERE i.IdPeriodo = @Id AND i.Estatus = 'ACTIVA' AND (@Empleado IS NULL OR i.IdEmpleado = @Empleado) " +
                "AND (c.TipoConcepto = 'I' OR EXISTS (SELECT 1 FROM dbo.RelConceptoFormula rf WHERE rf.ConceptoId = c.ConceptoId AND rf.Activa = 1)) " +
                "GROUP BY i.IdEmpleado";

        /// <summary>Totales de incidencias activas del periodo; si se indica el empleado solo se consulta ese trabajador.</summary>
        public Dictionary<int, IncidenciasEmpleado> ObtenerIncidenciasPorEmpleado(int periodoId, int? empleadoId)
        {
            return ObtenerIncidenciasPorEmpleado(null, null, periodoId, empleadoId);
        }

        internal static Dictionary<int, IncidenciasEmpleado> ObtenerIncidenciasPorEmpleado(
            SqlConnection cn, SqlTransaction tx, int periodoId, int? empleadoId)
        {
            DataTable t = Consultar(cn, tx,
                ConsultaIncidenciasPeriodo,
                AccesoDatos.Parametro("@Id", periodoId),
                AccesoDatos.ParametroEntero("@Empleado", empleadoId));

            Dictionary<int, IncidenciasEmpleado> resultado = new Dictionary<int, IncidenciasEmpleado>();
            foreach (DataRow fila in t.Rows)
            {
                int id = Fila.Obtener<int>(fila, "EmpleadoId");
                resultado[id] = new IncidenciasEmpleado
                {
                    EmpleadoId = id,
                    TotalActivas = Fila.Obtener<int>(fila, "TotalActivas"),
                    DiasDescontados = Fila.Obtener<decimal>(fila, "DiasDescontados"),
                    HorasExtraDobles = Fila.Obtener<decimal>(fila, "HorasExtraDobles"),
                    HorasExtraTriples = Fila.Obtener<decimal>(fila, "HorasExtraTriples"),
                    DiasFestivosLaborados = Fila.Obtener<decimal>(fila, "DiasFestivos"),
                    DiasPrimaDominical = Fila.Obtener<decimal>(fila, "DiasPrimaDominical"),
                    DiasAguinaldo = Fila.Obtener<decimal>(fila, "DiasAguinaldo"),
                    DiasPrimaVacacional = Fila.Obtener<decimal>(fila, "DiasPrimaVac"),
                    DiasAntiguedad = Fila.Obtener<decimal>(fila, "DiasAntiguedad"),
                    DiasIndemnizacion = Fila.Obtener<decimal>(fila, "DiasIndemniz"),
                    Bonos = Fila.Obtener<decimal>(fila, "Bonos"),
                    Descuentos = Fila.Obtener<decimal>(fila, "Descuentos"),
                    ImportePTU = Fila.Obtener<decimal>(fila, "ImportePTU")
                };
            }

            DataTable vacaciones = Consultar(cn, tx,
                "SELECT i.IdEmpleado, SUM(v.Dias) AS Dias " +
                "FROM dbo.ProcVacacionesPeriodo v JOIN dbo.ProcIncidencias i ON i.IdIncidencia = v.IncidenciaId " +
                "WHERE v.PeriodoId = @Periodo AND (@Empleado IS NULL OR i.IdEmpleado = @Empleado) GROUP BY i.IdEmpleado",
                AccesoDatos.Parametro("@Periodo", periodoId), AccesoDatos.ParametroEntero("@Empleado", empleadoId));
            foreach (DataRow fila in vacaciones.Rows)
            {
                int id = Fila.Obtener<int>(fila, "IdEmpleado");
                IncidenciasEmpleado inc;
                if (!resultado.TryGetValue(id, out inc))
                    resultado[id] = inc = new IncidenciasEmpleado { EmpleadoId = id };
                inc.DiasVacacionesPeriodo = Fila.Obtener<decimal>(fila, "Dias");
            }
            return resultado;
        }

        private static DataTable Consultar(SqlConnection cn, SqlTransaction tx, string sql, params SqlParameter[] parametros)
        {
            return cn == null ? AccesoDatos.Consultar(sql, parametros) : AccesoDatos.Consultar(cn, tx, sql, parametros);
        }

        public Dictionary<int, int> ObtenerDiasSemanaPorEmpleado(int periodoId)
        {
            DataTable t = AccesoDatos.Consultar(
                "SELECT r.EmpleadoId, dbo.fn_ObtenerDiasSemanaEmpleado(r.EmpleadoId, r.PeriodoId) AS DiasSemana " +
                "FROM dbo.DocReciboNomina r WHERE r.PeriodoId = @Id",
                AccesoDatos.Parametro("@Id", periodoId));

            Dictionary<int, int> resultado = new Dictionary<int, int>();
            foreach (DataRow fila in t.Rows)
            {
                int? dias = Fila.Obtener<int?>(fila, "DiasSemana");
                if (dias.HasValue)
                {
                    resultado[Fila.Obtener<int>(fila, "EmpleadoId")] = dias.Value;
                }
            }
            return resultado;
        }

        /// <summary>% de prima dominical resuelto (override empresa/periodo/empleado) para un trabajador; NULL si no hay parámetro.</summary>
        public decimal? ResolverPorcentajePrimaDominical(int empresaId, int periodoId, int empleadoId)
        {
            object v = AccesoDatos.Escalar(
                "SELECT dbo.fn_ResolverParametro('PORCENTAJE_PRIMA_DOMINICAL', @Empresa, @Periodo, @Empleado)",
                AccesoDatos.Parametro("@Empresa", empresaId),
                AccesoDatos.Parametro("@Periodo", periodoId),
                AccesoDatos.Parametro("@Empleado", empleadoId));
            return (v == null || v == System.DBNull.Value) ? (decimal?)null : System.Convert.ToDecimal(v);
        }

        /// <summary>Factor de pago por festivo laborado y porcentaje de prima dominical de la política vigente (valores de ley si no hay).</summary>
        public void ObtenerParametrosPago(int empresaId, DateTime fecha, out decimal factorFestivo, out decimal porcentajePrimaDominical)
        {
            DataTable t = AccesoDatos.Consultar(
                "SELECT FactorDiaFestivoLaborado, PorcentajePrimaDominical FROM dbo.CatPoliticaEmpresarial " +
                "WHERE PoliticaId = dbo.fn_ObtenerPoliticaActiva(@Empresa, @Fecha)",
                AccesoDatos.Parametro("@Empresa", empresaId),
                AccesoDatos.Parametro("@Fecha", fecha.Date));

            factorFestivo = 2m;
            porcentajePrimaDominical = 25m;
            if (t.Rows.Count > 0)
            {
                factorFestivo = Fila.Obtener<decimal>(t.Rows[0], "FactorDiaFestivoLaborado");
                porcentajePrimaDominical = Fila.Obtener<decimal>(t.Rows[0], "PorcentajePrimaDominical");
            }
        }

        /// <summary>Cantidad de renglones cargados de ISR, subsidio e IMSS para el ejercicio del periodo.</summary>
        public void ContarTablasFiscales(int periodoId, out int renglonesISR, out int renglonesSubsidio, out int conceptosIMSS)
        {
            DataTable t = AccesoDatos.Consultar(
                "SELECT (SELECT COUNT(1) FROM                 dbo.CatTablaISR x WHERE x.EjercicioId = pn.EjercicioId) AS ISR, " +
                                "       (SELECT COUNT(1) FROM dbo.CatTablaSubsidioEmpleo x WHERE x.EjercicioId = pn.EjercicioId) AS Subsidio, " +
                                "       (SELECT COUNT(1) FROM dbo.CatCuotaIMSS x WHERE x.EjercicioId = pn.EjercicioId) AS IMSS " +
                "FROM dbo.ProcPeriodoNomina pn WHERE pn.PeriodoId = @Id",
                AccesoDatos.Parametro("@Id", periodoId));

            renglonesISR = 0;
            renglonesSubsidio = 0;
            conceptosIMSS = 0;
            if (t.Rows.Count > 0)
            {
                renglonesISR = Fila.Obtener<int>(t.Rows[0], "ISR");
                renglonesSubsidio = Fila.Obtener<int>(t.Rows[0], "Subsidio");
                conceptosIMSS = Fila.Obtener<int>(t.Rows[0], "IMSS");
            }
        }

        /// <summary>Incidencias activas del periodo cuyo empleado ya no está activo (no se calcularán).</summary>
        public int ContarIncidenciasSinEmpleadoActivo(int periodoId)
        {
            object r = AccesoDatos.Escalar(
                "SELECT COUNT(1) FROM dbo.ProcIncidencias i INNER JOIN dbo.CatEmpleado e ON e.EmpleadoId = i.IdEmpleado " +
                "INNER JOIN dbo.CatConcepto c ON c.ConceptoId = i.IdConceptoSAT AND c.TipoConcepto = 'I' " +
                "WHERE i.IdPeriodo = @Id AND i.Estatus = 'ACTIVA' AND e.Estatus <> 'ACTIVO'",
                AccesoDatos.Parametro("@Id", periodoId));
            return Convert.ToInt32(r);
        }

        public List<ReciboListado> ListarRecibos(int periodoId)
        {
            return ListarRecibos(periodoId, false);
        }

        public List<ReciboListado> ListarRecibosParaReporte(int periodoId)
        {
            return ListarRecibos(periodoId, true);
        }

        private List<ReciboListado> ListarRecibos(int periodoId, bool reporte)
        {
            DataTable tabla = AccesoDatos.Consultar(
                "SELECT r.ReciboId, r.PeriodoId, r.EmpleadoId, e.NumeroEmpleado, " +
                "CONCAT(e.ApellidoPaterno, ' ', ISNULL(e.ApellidoMaterno + ' ', ''), e.Nombres) AS NombreEmpleado, " +
                "r.SnapshotPuesto AS Puesto, r.SnapshotDepartamento AS Departamento, ISNULL(r.SnapshotDiasPagados, 0) AS Dias, " +
                "r.SnapshotSalarioDiario AS SalarioDiario, r.SnapshotDiasPagados AS DiasReporte, " +
                "r.TotalPercepciones, r.TotalDeducciones, r.NetoPagar, r.Estatus, r.FechaCalculo" +
                (reporte ? ", cc.Centro AS CentroCosto " : " ") +
                "FROM dbo.DocReciboNomina r INNER JOIN dbo.CatEmpleado e ON e.EmpleadoId = r.EmpleadoId " +
                (reporte
                    ? "INNER JOIN dbo.ProcPeriodoNomina p ON p.PeriodoId = r.PeriodoId " +
                      "OUTER APPLY (SELECT TOP (1) c.Clave + N' - ' + c.Descripcion AS Centro FROM dbo.DocContratoEmpleado ct " +
                      "             INNER JOIN dbo.CatCentroCosto c ON c.CentroCostoId = ct.CentroCostoId " +
                      "             WHERE ct.EmpleadoId = r.EmpleadoId AND ct.FechaInicio <= p.FechaFin AND (ct.FechaFin IS NULL OR ct.FechaFin >= p.FechaInicio) " +
                      "             ORDER BY ct.FechaInicio DESC, ct.EmpleadoContratoId DESC) cc "
                    : "") +
                "WHERE r.PeriodoId = @Id AND " + (reporte ? "r.Estatus <> 'CANCELADO'" : "r.Estatus <> 'PRERECIBO'") +
                " ORDER BY e.ApellidoPaterno, e.ApellidoMaterno, e.Nombres" + (reporte ? ", e.EmpleadoId" : ""),
                AccesoDatos.Parametro("@Id", periodoId));

            List<ReciboListado> lista = new List<ReciboListado>();
            foreach (DataRow fila in tabla.Rows)
            {
                lista.Add(new ReciboListado
                {
                    ReciboId = Fila.Obtener<int>(fila, "ReciboId"),
                    PeriodoId = Fila.Obtener<int>(fila, "PeriodoId"),
                    EmpleadoId = Fila.Obtener<int>(fila, "EmpleadoId"),
                    NumeroEmpleado = Fila.Obtener<string>(fila, "NumeroEmpleado"),
                    NombreEmpleado = Fila.Obtener<string>(fila, "NombreEmpleado"),
                    Puesto = Fila.Obtener<string>(fila, "Puesto"),
                    Departamento = Fila.Obtener<string>(fila, "Departamento"),
                    CentroCosto = reporte ? Fila.Obtener<string>(fila, "CentroCosto") : null,
                    SnapshotDiasPagados = Fila.Obtener<decimal>(fila, "Dias"),
                    DiasPagadosReporte = Fila.Obtener<decimal?>(fila, "DiasReporte"),
                    SnapshotSalarioDiario = Fila.Obtener<decimal?>(fila, "SalarioDiario"),
                    TotalPercepciones = Fila.Obtener<decimal>(fila, "TotalPercepciones"),
                    TotalDeducciones = Fila.Obtener<decimal>(fila, "TotalDeducciones"),
                    NetoPagar = Fila.Obtener<decimal>(fila, "NetoPagar"),
                    Estatus = Fila.Obtener<string>(fila, "Estatus"),
                    FechaCalculo = Fila.Obtener<DateTime>(fila, "FechaCalculo")
                });
            }
            return lista;
        }
    }
}
