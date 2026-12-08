using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace NomiMex.Datos
{
    /// <summary>
    /// Datos de entrada del cálculo de pre-recibos (tablas fiscales, política y trabajadores del periodo) y persistencia
    /// de los recibos: guardado del borrador de un trabajador y cierre transaccional del periodo.
    /// </summary>
    public class PreNominaDAL
    {
        // Neto de cada trabajador en el periodo ordinario inmediato anterior (misma empresa y periodicidad) que tenga recibos vigentes.
        private const string ConsultaNetosAnteriores =
            "DECLARE @Empresa int, @Periodicidad int, @Inicio date; " +
            "SELECT @Empresa = EmpresaId, @Periodicidad = PeriodicidadPagoId, @Inicio = FechaInicio FROM dbo.ProcPeriodoNomina WHERE PeriodoId = @Periodo; " +
            "DECLARE @Anterior int = (SELECT TOP 1 p.PeriodoId FROM dbo.ProcPeriodoNomina p " +
            "    WHERE p.EmpresaId = @Empresa AND p.PeriodicidadPagoId = @Periodicidad AND p.FechaFin < @Inicio " +
            "      AND EXISTS (SELECT 1 FROM dbo.DocReciboNomina r WHERE r.PeriodoId = p.PeriodoId AND r.Estatus <> 'CANCELADO') " +
            "    ORDER BY p.FechaFin DESC, p.PeriodoId DESC); " +
            "SELECT EmpleadoId, SUM(NetoPagar) AS NetoPagar FROM dbo.DocReciboNomina " +
            "WHERE PeriodoId = @Anterior AND Estatus <> 'CANCELADO' GROUP BY EmpleadoId;";

        /// <summary>Neto por empleado del periodo ordinario anterior, para detectar variaciones bruscas.</summary>
        public Dictionary<int, decimal> NetosPeriodoAnterior(int periodoId)
        {
            DataTable t = AccesoDatos.Consultar(ConsultaNetosAnteriores, AccesoDatos.Parametro("@Periodo", periodoId));
            var netos = new Dictionary<int, decimal>();
            foreach (DataRow f in t.Rows) netos[Fila.Obtener<int>(f, "EmpleadoId")] = Fila.Obtener<decimal>(f, "NetoPagar");
            return netos;
        }

        private const string ConsultaPolitica =
            "SELECT FactorHoraExtraDoble, FactorHoraExtraTriple, LimiteHorasExtraSinGravar, ExencionHorasExtraUMAsSemanal, " +
            "PorcentajePrimaDominical, ExencionPrimaDominicalUMAs, FactorDiaFestivoLaborado, DiasAguinaldo, PorcentajePrimaVacacional, " +
            "DiasPrimaAntiguedad, FactorTopePrimaAntiguedad, DiasIndemnizacion3Meses, DiasIndemnizacion20DiasAnio FROM dbo.CatPoliticaEmpresarial " +
            "WITH (HOLDLOCK) WHERE PoliticaId = dbo.fn_ObtenerPoliticaActiva(@Empresa, @Fecha)";

        private const string ConsultaBloqueoPoliticas =
            "SELECT PoliticaId FROM dbo.CatPoliticaEmpresarial WITH (HOLDLOCK) WHERE EmpresaId=@Empresa";

        private const string ConsultaISR =
            "SELECT Renglon, LimiteInferior, LimiteSuperior, CuotaFija, TasaExcedente FROM dbo.CatTablaISR WITH (HOLDLOCK) " +
            "WHERE EjercicioId = @Ejercicio ORDER BY Renglon";

        private const string ConsultaSubsidio =
            "SELECT HastaIngreso, MontoSubsidio, PermiteEntrega FROM dbo.CatTablaSubsidioEmpleo WITH (HOLDLOCK) " +
            "WHERE EjercicioId = @Ejercicio ORDER BY HastaIngreso";

        private const string ConsultaCuotasIMSS =
            "SELECT ClaveConcepto, PorcentajeObrero, BaseCalculo FROM dbo.CatCuotaIMSS WITH (HOLDLOCK) WHERE EjercicioId = @Ejercicio";

        private const string ConsultaValoresVigentes =
            "SELECT dbo.fn_ObtenerUMADiariaFecha(@FechaFin) AS UMA, " +
            "(SELECT TOP (1) ValorMensual FROM dbo.CatUMA WITH (HOLDLOCK) " +
            "WHERE @FechaPago BETWEEN VigenciaDesde AND VigenciaHasta ORDER BY VigenciaDesde DESC) AS UMAMensual, " +
            "dbo.fn_ObtenerSMGDiarioFecha(@FechaFin, 'GENERAL') AS SMG";

        private const string ConsultaBloqueoUMA =
            "SELECT UMAId FROM dbo.CatUMA WITH (HOLDLOCK) " +
            "WHERE CAST(@FechaFin AS date) BETWEEN VigenciaDesde AND VigenciaHasta " +
            "OR @FechaPago BETWEEN VigenciaDesde AND VigenciaHasta";

        private const string ConsultaBloqueoSalarioMinimo =
            "SELECT SMId FROM dbo.CatSalarioMinimo WITH (HOLDLOCK) " +
            "WHERE CAST(@FechaFin AS date) BETWEEN VigenciaDesde AND VigenciaHasta AND Zona='GENERAL'";

        private const string ConsultaJornadaEjercicio =
            "SELECT JornadaSemanalHoras FROM dbo.CatEjercicioFiscal WITH (HOLDLOCK) WHERE EjercicioId = @Ejercicio";

        private const string InsertarCabecera =
            "INSERT INTO dbo.DocReciboNomina (PeriodoId, EmpleadoId, TipoNomina, TotalPercepciones, TotalDeducciones, NetoPagar, " +
            "TotalGravado, TotalExento, AntiguedadSemanas, SnapshotFechaInicialPago, SnapshotFechaFinalPago, SnapshotFechaPago, " +
            "SnapshotDiasPagados, SnapshotTipoJornada, SnapshotPeriodicidadPago, SnapshotTipoRegimen, SnapshotTipoContrato, " +
            "SnapshotRegimenFiscalReceptor, SnapshotSalarioDiario, SnapshotSDI, SnapshotSBC, SnapshotPuesto, SnapshotDepartamento, " +
            "SnapshotTipoContratoDesc, Estatus, Notas) " +
            "SELECT pn.PeriodoId, e.EmpleadoId, CASE WHEN pp.Clave = N'99' THEN 'E' ELSE 'O' END, @Percepciones, @Deducciones, @Neto, @Gravado, @Exento, " +
            "DATEDIFF(WEEK, e.FechaIngreso, pn.FechaFin), pn.FechaInicio, pn.FechaFin, pn.FechaPago, @Dias, " +
            "j.Clave, pp.Clave, tr.Clave, tc.Clave, CAST(f.RegimenFiscalSAT AS NVARCHAR(3)), " +
            "@SD, @SDI, @SBC, pu.Descripcion, dep.Descripcion, tc.Descripcion, @Estatus, @Notas " +
            "FROM dbo.ProcPeriodoNomina pn " +
            "INNER JOIN dbo.CatSatPeriodicidadPago pp ON pp.PeriodicidadPagoId = pn.PeriodicidadPagoId " +
            "INNER JOIN dbo.CatEmpleado e ON e.EmpleadoId = @Empleado " +
            "OUTER APPLY (SELECT TOP 1 ec.TipoJornadaId, ec.TipoRegimenId, ec.TipoContratoId, ec.PuestoId, ec.DepartamentoId " +
            "             FROM dbo.DocContratoEmpleado ec WHERE ec.EmpleadoId = e.EmpleadoId AND ec.Activo = 1 " +
            "             ORDER BY ec.FechaInicio DESC) c " +
            "LEFT JOIN dbo.CatSatTipoJornada j ON j.TipoJornadaId = c.TipoJornadaId " +
            "LEFT JOIN dbo.CatTipoRegimen tr ON tr.TipoRegimenId = c.TipoRegimenId " +
            "LEFT JOIN dbo.CatTipoContrato tc ON tc.TipoContratoId = c.TipoContratoId " +
            "LEFT JOIN dbo.CatPuesto pu ON pu.PuestoId = c.PuestoId " +
            "LEFT JOIN dbo.CatDepartamento dep ON dep.DepartamentoId = c.DepartamentoId " +
                        "LEFT JOIN dbo.CatEmpleadoDatosFiscales f ON f.EmpleadoId = e.EmpleadoId " +
            "WHERE pn.PeriodoId = @Periodo; " +
            "SELECT CAST(SCOPE_IDENTITY() AS INT);";

        #region Datos de entrada del cálculo

        /// <summary>
        /// Tablas fiscales del ejercicio, UMA, salario mínimo y política de pagos vigente a la fecha fin del periodo, junto con las
        /// fórmulas y los renglones con que se calcula el recibo y los parámetros de cálculo aplicables a la empresa y al periodo.
        /// La UMA mensual del subsidio corresponde a la fecha de pago; la diaria al cierre del periodo.
        /// </summary>
        public ParametrosCalculoNomina ObtenerParametros(int empresaId, int ejercicioId, DateTime fechaFin, DateTime fechaPago, int? periodoId = null)
        {
            ParametrosCalculoNomina p = new ParametrosCalculoNomina();
            new FormulaDAL().Cargar(p, empresaId, periodoId);
            CargarValores(p, null, null, empresaId, ejercicioId, fechaFin, fechaPago);
            return p;
        }

        /// <summary>Jornada diaria estándar del ejercicio (jornada semanal de ley / 6); 0 si el ejercicio no la define.</summary>
        public decimal ObtenerJornadaDiariaEstandar(int ejercicioId)
        {
            return JornadaDiariaEstandar(null, null, ejercicioId);
        }

        private static decimal JornadaDiariaEstandar(SqlConnection cn, SqlTransaction tx, int ejercicioId)
        {
            object jornadaSemanal = Escalar(cn, tx, ConsultaJornadaEjercicio,
                AccesoDatos.Parametro("@Ejercicio", ejercicioId));
            if (jornadaSemanal == null || jornadaSemanal == System.DBNull.Value) return 0m;
            decimal semanal = System.Convert.ToDecimal(jornadaSemanal);
            return semanal > 0m ? System.Math.Round(semanal / 6m, 4, System.MidpointRounding.AwayFromZero) : 0m;
        }

        private static void CargarValores(ParametrosCalculoNomina p, SqlConnection cn, SqlTransaction tx,
            int empresaId, int ejercicioId, DateTime fechaFin, DateTime fechaPago)
        {
            DataTable isr = Consultar(cn, tx, ConsultaISR,
                AccesoDatos.Parametro("@Ejercicio", ejercicioId));
            foreach (DataRow f in isr.Rows)
            {
                p.TablaISR.Add(new TramoISR
                {
                    Renglon = Fila.Obtener<int>(f, "Renglon"),
                    LimiteInferior = Fila.Obtener<decimal>(f, "LimiteInferior"),
                    LimiteSuperior = Fila.Obtener<decimal>(f, "LimiteSuperior"),
                    CuotaFija = Fila.Obtener<decimal>(f, "CuotaFija"),
                    TasaExcedente = Fila.Obtener<decimal>(f, "TasaExcedente")
                });
            }

            DataTable subsidio = Consultar(cn, tx, ConsultaSubsidio,
                AccesoDatos.Parametro("@Ejercicio", ejercicioId));
            foreach (DataRow f in subsidio.Rows)
            {
                p.TablaSubsidio.Add(new TramoSubsidio
                {
                    HastaIngreso = Fila.Obtener<decimal>(f, "HastaIngreso"),
                    MontoSubsidio = Fila.Obtener<decimal>(f, "MontoSubsidio"),
                    PermiteEntrega = Fila.Obtener<bool>(f, "PermiteEntrega")
                });
            }

            DataTable imss = Consultar(cn, tx, ConsultaCuotasIMSS,
                AccesoDatos.Parametro("@Ejercicio", ejercicioId));
            foreach (DataRow f in imss.Rows)
            {
                p.CuotasIMSS.Add(new CuotaIMSSObrera
                {
                    ClaveConcepto = Fila.Obtener<string>(f, "ClaveConcepto"),
                    PorcentajeObrero = Fila.Obtener<decimal>(f, "PorcentajeObrero"),
                    BaseCalculo = Fila.Obtener<string>(f, "BaseCalculo")
                });
            }

            if (cn != null)
            {
                Consultar(cn, tx, ConsultaBloqueoUMA,
                    AccesoDatos.Parametro("@FechaFin", fechaFin), AccesoDatos.Parametro("@FechaPago", fechaPago));
                Consultar(cn, tx, ConsultaBloqueoSalarioMinimo, AccesoDatos.Parametro("@FechaFin", fechaFin));
            }
            DataTable valores = Consultar(cn, tx, ConsultaValoresVigentes,
                AccesoDatos.Parametro("@FechaFin", fechaFin),
                AccesoDatos.Parametro("@FechaPago", fechaPago));
            p.UMADiaria = Fila.Obtener<decimal>(valores.Rows[0], "UMA");
            p.UMAMensual = Fila.Obtener<decimal>(valores.Rows[0], "UMAMensual");
            p.SalarioMinimoGeneral = Fila.Obtener<decimal>(valores.Rows[0], "SMG");

            // Jornada diaria estándar del ejercicio = jornada semanal de ley / 6 (8 h en 2026 y 7.6667 h en 2027).
            decimal jornadaEstandar = JornadaDiariaEstandar(cn, tx, ejercicioId);
            if (jornadaEstandar > 0m) p.JornadaDiariaEstandar = jornadaEstandar;

            if (cn != null)
                Consultar(cn, tx, ConsultaBloqueoPoliticas, AccesoDatos.Parametro("@Empresa", empresaId));
            DataTable politica = Consultar(cn, tx, ConsultaPolitica,
                AccesoDatos.Parametro("@Empresa", empresaId),
                AccesoDatos.Parametro("@Fecha", fechaFin.Date));
            AplicarPolitica(p, politica);
        }

        private static DataTable Consultar(SqlConnection cn, SqlTransaction tx, string sql, params SqlParameter[] parametros)
        {
            return cn == null ? AccesoDatos.Consultar(sql, parametros) : AccesoDatos.Consultar(cn, tx, sql, parametros);
        }

        private static object Escalar(SqlConnection cn, SqlTransaction tx, string sql, params SqlParameter[] parametros)
        {
            return cn == null ? AccesoDatos.Escalar(sql, parametros) : AccesoDatos.Escalar(cn, tx, sql, parametros);
        }

        private static void AplicarPolitica(ParametrosCalculoNomina p, DataTable politica)
        {
            if (politica.Rows.Count > 0)
            {
                DataRow f = politica.Rows[0];
                p.FactorHoraExtraDoble = Fila.Obtener<decimal>(f, "FactorHoraExtraDoble");
                p.FactorHoraExtraTriple = Fila.Obtener<decimal>(f, "FactorHoraExtraTriple");
                p.LimiteHorasExtraSinGravar = Fila.Obtener<decimal>(f, "LimiteHorasExtraSinGravar");
                p.ExencionHorasExtraUMAsSemanal = Fila.Obtener<decimal>(f, "ExencionHorasExtraUMAsSemanal");
                p.PorcentajePrimaDominical = Fila.Obtener<decimal>(f, "PorcentajePrimaDominical");
                p.ExencionPrimaDominicalUMAs = Fila.Obtener<decimal>(f, "ExencionPrimaDominicalUMAs");
                p.FactorDiaFestivoLaborado = Fila.Obtener<decimal>(f, "FactorDiaFestivoLaborado");
                p.DiasAguinaldoPolitica = Fila.Obtener<decimal>(f, "DiasAguinaldo");
                p.PorcentajePrimaVacacionalPolitica = Fila.Obtener<decimal>(f, "PorcentajePrimaVacacional");
                p.DiasPrimaAntiguedadPolitica = Fila.Obtener<decimal>(f, "DiasPrimaAntiguedad");
                p.FactorTopePrimaAntiguedadPolitica = Fila.Obtener<decimal>(f, "FactorTopePrimaAntiguedad");
                p.DiasIndemnizacion3MesesPolitica = Fila.Obtener<decimal>(f, "DiasIndemnizacion3Meses");
                p.DiasIndemnizacion20DiasAnioPolitica = Fila.Obtener<decimal>(f, "DiasIndemnizacion20DiasAnio");
            }
        }

        /// <summary>
        /// Trabajadores que calcula la nómina del periodo (mismo criterio en pre-recibos, emisión y reportes): activos de la empresa, con datos
        /// IMSS y que pertenecen al periodo; en uno ordinario por su contrato vigente de esa periodicidad y en uno especial
        /// (SAT 99) por haber sido asignados a él. Si se indica el empleado, solo se consulta ese trabajador.
        /// </summary>
        private const string ColumnasCreditosCalculo =
            "inf.TipoDescuento, inf.MontoDescuento, ISNULL(inf.DiasVigentes, 0) AS DiasInfonavit, inf.SaldoPendiente AS SaldoInfonavit, " +
            "ISNULL(pr.Descuento, 0) AS DescuentoPrestamos, " +
            "ISNULL(fon.Descuento, 0) AS DescuentoFonacot, ";

        private const string OrigenesCreditosCalculo =
            "OUTER APPLY (SELECT TOP 1 TipoDescuento, MontoDescuento, SaldoPendiente, " +
            "             DATEDIFF(day, CASE WHEN FechaInicio > pn.FechaInicio THEN FechaInicio ELSE pn.FechaInicio END, " +
            "             CASE WHEN FechaFin < pn.FechaFin THEN FechaFin ELSE pn.FechaFin END) + 1 AS DiasVigentes " +
            "             FROM dbo.ProcCreditoInfonavit WITH (HOLDLOCK) " +
            "             WHERE EmpleadoId = e.EmpleadoId AND Activo = 1 AND Estatus IN ('ACTIVO','SUSPENDIDO') " +
            "             AND FechaInicio <= pn.FechaFin AND (FechaFin IS NULL OR FechaFin >= pn.FechaInicio) " +
            "             ORDER BY FechaInicio DESC, CreditoId DESC) inf " +
            "OUTER APPLY (SELECT SUM(CASE WHEN SaldoActual >= DescuentoPeriodo THEN DescuentoPeriodo ELSE SaldoActual END) AS Descuento " +
            "             FROM dbo.ProcCreditoFonacot WITH (HOLDLOCK) WHERE EmpleadoId = e.EmpleadoId AND Activo = 1 AND SaldoActual > 0 " +
            "             AND FechaInicio <= pn.FechaFin) fon " +
            "OUTER APPLY (SELECT SUM(CASE WHEN SaldoRestante >= DescuentoPorPeriodo THEN DescuentoPorPeriodo ELSE SaldoRestante END) AS Descuento " +
            "             FROM dbo.ProcPrestamo WITH (HOLDLOCK) WHERE EmpleadoId = e.EmpleadoId AND Estatus = 'ACTIVO' " +
            "             AND CAST(FechaAlta AS date) <= pn.FechaFin) pr ";

        private const string ConsultaSalariosCalculo =
            "SELECT CASE WHEN c.TipoRegimenId=6 THEN COALESCE(c.RemuneracionDiaria, d.SalarioDiario, 0) ELSE ISNULL(d.SalarioDiario, 0) END AS SalarioDiario, " +
            "COALESCE(d.SalarioDiarioIntegrado, c.SalarioDiarioIntegrado, 0) AS SalarioDiarioIntegrado, " +
            "COALESCE(d.SBC, c.SalarioBaseCotizacion, 0) AS SBC, c.TipoRegimenId " +
            "FROM dbo.CatEmpleado e WITH (HOLDLOCK) " +
            "LEFT JOIN dbo.CatEmpleadoDatosIMSS d WITH (HOLDLOCK) ON d.EmpleadoId=e.EmpleadoId " +
            "OUTER APPLY (SELECT TOP 1 ec.TipoRegimenId, ec.RemuneracionDiaria, ec.SalarioDiarioIntegrado, ec.SalarioBaseCotizacion " +
            "             FROM dbo.DocContratoEmpleado ec WITH (HOLDLOCK) WHERE ec.EmpleadoId=e.EmpleadoId AND ec.Activo=1 " +
            "             ORDER BY ec.FechaInicio DESC, ec.EmpleadoContratoId DESC) c WHERE e.EmpleadoId=@Empleado";

        private const string ConsultaPeriodoCalculo =
            "SELECT p.Estatus, p.EmpresaId, p.EjercicioId, ef.Anio, p.PeriodicidadPagoId, pp.Clave AS Periodicidad, " +
            "p.FechaInicio, p.FechaFin, p.FechaPago, p.DiasPeriodo, p.DiaDescanso, p.CalculaSeptimoDia, " +
            "(SELECT COUNT(1) FROM dbo.RelPeriodoDiaFestivo rf WITH (HOLDLOCK) WHERE rf.PeriodoId=p.PeriodoId) AS TotalFestivos " +
            "FROM dbo.ProcPeriodoNomina p WITH (UPDLOCK,HOLDLOCK) " +
            "JOIN dbo.CatEjercicioFiscal ef WITH (HOLDLOCK) ON ef.EjercicioId=p.EjercicioId " +
            "JOIN dbo.CatSatPeriodicidadPago pp WITH (HOLDLOCK) ON pp.PeriodicidadPagoId=p.PeriodicidadPagoId " +
            "WHERE p.PeriodoId=@Periodo";

        private static readonly string ConsultaEmpleadosElegibles =
            "SELECT e.EmpleadoId FROM dbo.CatEmpleado e WITH (HOLDLOCK) " +
            "JOIN dbo.ProcPeriodoNomina pn ON pn.PeriodoId=@Periodo AND pn.EmpresaId=e.EmpresaId " +
            "LEFT JOIN dbo.CatEmpleadoDatosIMSS d WITH (HOLDLOCK) ON d.EmpleadoId=e.EmpleadoId " +
            "OUTER APPLY (SELECT TOP 1 ec.TipoRegimenId, ec.RemuneracionDiaria FROM dbo.DocContratoEmpleado ec WITH (HOLDLOCK) " +
            "             WHERE ec.EmpleadoId=e.EmpleadoId AND ec.Activo=1 ORDER BY ec.FechaInicio DESC, ec.EmpleadoContratoId DESC) c " +
            "WHERE e.Estatus='ACTIVO' AND e.FechaIngreso<=pn.FechaFin AND " +
            "(d.EmpleadoId IS NOT NULL OR (c.TipoRegimenId=6 AND c.RemuneracionDiaria>0)) AND " +
            ConsultasPeriodo.EmpleadoPertenece("e", "pn", true);

        private static readonly string ConsultaJornadaCalculo =
            "SELECT e.FechaIngreso, " + ConsultasJornada.HorasJornada("e", true) + " AS HorasJornada, " +
            "COALESCE(ov.DiasSemana, ec.DiasLaboradosSemana, rj.DiasSemana) AS DiasSemana, " +
            "CASE WHEN ov.DiasSemana IS NULL THEN 0 ELSE 1 END AS DiasSemanaSoloPeriodo " +
            "FROM dbo.CatEmpleado e WITH (HOLDLOCK) " +
            "OUTER APPLY (SELECT TOP 1 c.DiasLaboradosSemana, c.TipoJornadaId FROM dbo.DocContratoEmpleado c WITH (HOLDLOCK) " +
            "WHERE c.EmpleadoId=e.EmpleadoId AND c.Activo=1 ORDER BY c.FechaInicio DESC) ec " +
            "LEFT JOIN dbo.CatReglaTipoJornada rj WITH (HOLDLOCK) ON rj.TipoJornadaId=ec.TipoJornadaId " +
            "LEFT JOIN dbo.ProcDiasSemanaPeriodo ov WITH (HOLDLOCK) ON ov.PeriodoId=@Periodo AND ov.EmpleadoId=e.EmpleadoId " +
            "WHERE e.EmpleadoId=@Empleado";

        public List<DatosEmpleadoCalculo> ListarEmpleadosCalculo(int empresaId, int periodoId, DateTime fechaFin, int? empleadoId)
        {
            DataTable t = AccesoDatos.Consultar(
                "SELECT e.EmpleadoId, e.NumeroEmpleado, " +
                "CONCAT(e.ApellidoPaterno, ' ', ISNULL(e.ApellidoMaterno + ' ', ''), e.Nombres) AS NombreCompleto, e.FechaIngreso, " +
                "d.NSS, CASE WHEN ec.TipoRegimenId=6 THEN COALESCE(ec.RemuneracionDiaria, d.SalarioDiario, 0) ELSE ISNULL(d.SalarioDiario, 0) END AS SalarioDiario, " +
                "COALESCE(d.SalarioDiarioIntegrado, ec.SalarioDiarioIntegrado, 0) AS SDI, " +
                "COALESCE(d.SBC, ec.SalarioBaseCotizacion, 0) AS SBC, ec.TipoRegimenId, f.RFC, f.CURP, " +
                ConsultasJornada.HorasJornada("e") + " AS HorasJornada, " +
                "COALESCE(ov.DiasSemana, ec.DiasLaboradosSemana, rj.DiasSemana) AS DiasSemana, " +
                "CASE WHEN ov.DiasSemana IS NULL THEN 0 ELSE 1 END AS DiasSemanaSoloPeriodo, " +
                "pu.Descripcion AS Puesto, dep.Descripcion AS Departamento, " +
                ColumnasCreditosCalculo +
                "ISNULL(dbo.fn_ResolverParametro('PORCENTAJE_PRIMA_VACACIONAL', e.EmpresaId, @Periodo, e.EmpleadoId), 0) AS PctPrimaVac, " +
                "ISNULL(dbo.fn_ResolverParametro('TOPE_UMA_AGUINALDO', e.EmpresaId, @Periodo, e.EmpleadoId), 0) AS TopeAgui, " +
                "ISNULL(dbo.fn_ResolverParametro('TOPE_UMA_PRIMA_VACACIONAL', e.EmpresaId, @Periodo, e.EmpleadoId), 0) AS TopePrimaVac " +
                "FROM dbo.CatEmpleado e " +
                "INNER JOIN dbo.ProcPeriodoNomina pn ON pn.PeriodoId = @Periodo AND pn.EmpresaId = e.EmpresaId " +
                "LEFT JOIN dbo.CatEmpleadoDatosIMSS d ON d.EmpleadoId = e.EmpleadoId " +
                "OUTER APPLY (SELECT TOP 1 c.PuestoId, c.DepartamentoId, c.DiasLaboradosSemana, c.TipoJornadaId, c.TipoRegimenId, " +
                "             c.RemuneracionDiaria, c.SalarioDiarioIntegrado, c.SalarioBaseCotizacion FROM dbo.DocContratoEmpleado c " +
                "             WHERE c.EmpleadoId = e.EmpleadoId AND c.Activo = 1 " +
                "             ORDER BY c.FechaInicio DESC) ec " +
                "LEFT JOIN dbo.CatReglaTipoJornada rj ON rj.TipoJornadaId = ec.TipoJornadaId " +
                "LEFT JOIN dbo.ProcDiasSemanaPeriodo ov ON ov.PeriodoId = @Periodo AND ov.EmpleadoId = e.EmpleadoId " +
                                "LEFT JOIN dbo.CatEmpleadoDatosFiscales f ON f.EmpleadoId = e.EmpleadoId " +
                "LEFT JOIN dbo.CatPuesto pu ON pu.PuestoId = ec.PuestoId " +
                "LEFT JOIN dbo.CatDepartamento dep ON dep.DepartamentoId = ec.DepartamentoId " +
                OrigenesCreditosCalculo +
                "WHERE e.EmpresaId = @Empresa AND e.Estatus = 'ACTIVO' AND e.FechaIngreso <= @Fin " +
                "AND (d.EmpleadoId IS NOT NULL OR (ec.TipoRegimenId=6 AND ec.RemuneracionDiaria>0)) " +
                "AND " + ConsultasPeriodo.EmpleadoPertenece("e", "pn") + " " +
                "AND (@Empleado IS NULL OR e.EmpleadoId = @Empleado) " +
                "ORDER BY e.ApellidoPaterno, e.ApellidoMaterno, e.Nombres",
                AccesoDatos.Parametro("@Empresa", empresaId),
                AccesoDatos.Parametro("@Periodo", periodoId),
                AccesoDatos.Parametro("@Fin", fechaFin.Date),
                AccesoDatos.ParametroEntero("@Empleado", empleadoId));

            List<DatosEmpleadoCalculo> lista = new List<DatosEmpleadoCalculo>();
            foreach (DataRow f in t.Rows)
            {
                lista.Add(new DatosEmpleadoCalculo
                {
                    EmpleadoId = Fila.Obtener<int>(f, "EmpleadoId"),
                    NumeroEmpleado = Fila.Obtener<string>(f, "NumeroEmpleado"),
                    NombreCompleto = Fila.Obtener<string>(f, "NombreCompleto"),
                    FechaIngreso = Fila.Obtener<DateTime>(f, "FechaIngreso"),
                    NSS = Fila.Obtener<string>(f, "NSS"),
                    RFC = Fila.Obtener<string>(f, "RFC"),
                    CURP = Fila.Obtener<string>(f, "CURP"),
                    TipoRegimenId = Fila.Obtener<int>(f, "TipoRegimenId"),
                    Puesto = Fila.Obtener<string>(f, "Puesto"),
                    Departamento = Fila.Obtener<string>(f, "Departamento"),
                    SalarioDiario = Fila.Obtener<decimal>(f, "SalarioDiario"),
                    SDI = Fila.Obtener<decimal>(f, "SDI"),
                    SBC = Fila.Obtener<decimal>(f, "SBC"),
                    HorasJornada = Fila.Obtener<decimal>(f, "HorasJornada"),
                    DiasLaboradosSemana = Fila.Obtener<int?>(f, "DiasSemana"),
                    DiasSemanaSoloPeriodo = Fila.Obtener<int>(f, "DiasSemanaSoloPeriodo") == 1,
                    TipoDescuentoInfonavit = Fila.Obtener<string>(f, "TipoDescuento"),
                    MontoDescuentoInfonavit = Fila.Obtener<decimal>(f, "MontoDescuento"),
                    DiasVigenciaInfonavit = Fila.Obtener<int>(f, "DiasInfonavit"),
                    SaldoInfonavit = Fila.Obtener<decimal?>(f, "SaldoInfonavit"),
                    DescuentoPrestamos = Fila.Obtener<decimal>(f, "DescuentoPrestamos"),
                    DescuentoFonacot = Fila.Obtener<decimal>(f, "DescuentoFonacot"),
                    PorcentajePrimaVacacional = Fila.Obtener<decimal>(f, "PctPrimaVac"),
                    TopeUMAAguinaldo = Fila.Obtener<decimal>(f, "TopeAgui"),
                    TopeUMAPrimaVacacional = Fila.Obtener<decimal>(f, "TopePrimaVac")
                });
            }
            return lista;
        }

        /// <summary>Identidad (número, nombre, RFC, CURP y NSS) de los trabajadores con recibo en el periodo, estén o no activos.</summary>
        public Dictionary<int, DatosEmpleadoCalculo> ListarIdentidadConRecibo(int periodoId)
        {
            DataTable t = AccesoDatos.Consultar(
                "SELECT e.EmpleadoId, e.NumeroEmpleado, " +
                "CONCAT(e.ApellidoPaterno, ' ', ISNULL(e.ApellidoMaterno + ' ', ''), e.Nombres) AS NombreCompleto, " +
                "f.RFC, f.CURP, d.NSS " +
                "FROM dbo.DocReciboNomina r                 INNER JOIN dbo.CatEmpleado e ON e.EmpleadoId = r.EmpleadoId " +
                                "LEFT JOIN dbo.CatEmpleadoDatosFiscales f ON f.EmpleadoId = e.EmpleadoId " +
                                "LEFT JOIN dbo.CatEmpleadoDatosIMSS d ON d.EmpleadoId = e.EmpleadoId " +
                "WHERE r.PeriodoId = @Periodo AND r.Estatus <> 'PRERECIBO' " +
                "ORDER BY e.ApellidoPaterno, e.ApellidoMaterno, e.Nombres",
                AccesoDatos.Parametro("@Periodo", periodoId));

            Dictionary<int, DatosEmpleadoCalculo> resultado = new Dictionary<int, DatosEmpleadoCalculo>();
            foreach (DataRow f in t.Rows)
            {
                int id = Fila.Obtener<int>(f, "EmpleadoId");
                resultado[id] = new DatosEmpleadoCalculo
                {
                    EmpleadoId = id,
                    NumeroEmpleado = Fila.Obtener<string>(f, "NumeroEmpleado"),
                    NombreCompleto = Fila.Obtener<string>(f, "NombreCompleto"),
                    RFC = Fila.Obtener<string>(f, "RFC"),
                    CURP = Fila.Obtener<string>(f, "CURP"),
                    NSS = Fila.Obtener<string>(f, "NSS")
                };
            }
            return resultado;
        }

        #endregion

        #region Días laborados por semana

        /// <summary>Ajusta los días por semana solo para el periodo (1 a 7); null quita el ajuste y vuelve al valor del contrato o de la jornada.</summary>
        public void GuardarDiasSemanaPeriodo(int periodoId, int empleadoId, int? dias)
        {
            if (dias.HasValue)
            {
                AccesoDatos.EjecutarComando(
                    "MERGE dbo.ProcDiasSemanaPeriodo AS d USING (SELECT @Periodo AS PeriodoId, @Empleado AS EmpleadoId) AS o " +
                    "ON d.PeriodoId = o.PeriodoId AND d.EmpleadoId = o.EmpleadoId " +
                    "WHEN MATCHED THEN UPDATE SET DiasSemana = @Dias " +
                    "WHEN NOT MATCHED THEN INSERT (PeriodoId, EmpleadoId, DiasSemana) VALUES (@Periodo, @Empleado, @Dias);",
                    AccesoDatos.Parametro("@Periodo", periodoId),
                    AccesoDatos.Parametro("@Empleado", empleadoId),
                    AccesoDatos.Parametro("@Dias", (byte)dias.Value));
                return;
            }

            AccesoDatos.EjecutarComando(
                "DELETE dbo.ProcDiasSemanaPeriodo WHERE PeriodoId = @Periodo AND EmpleadoId = @Empleado",
                AccesoDatos.Parametro("@Periodo", periodoId),
                AccesoDatos.Parametro("@Empleado", empleadoId));
        }

        /// <summary>
        /// Deja fijos los días por semana en el contrato vigente (null = según la jornada) y elimina el ajuste del periodo
        /// para que el nuevo valor sea el que se aplique. Devuelve false si el empleado no tiene contrato vigente.
        /// </summary>
        public bool GuardarDiasSemanaContrato(int periodoId, int empleadoId, int? dias)
        {
            return AccesoDatos.EjecutarEnTransaccion<bool>(delegate (SqlConnection cn, SqlTransaction tx)
            {
                int filas = AccesoDatos.EjecutarComando(cn, tx,
                    "UPDATE dbo.DocContratoEmpleado SET DiasLaboradosSemana = @Dias WHERE EmpleadoId = @Empleado AND Activo = 1",
                    AccesoDatos.Parametro("@Empleado", empleadoId),
                    AccesoDatos.ParametroEntero("@Dias", dias));
                AccesoDatos.EjecutarComando(cn, tx,
                    "DELETE dbo.ProcDiasSemanaPeriodo WHERE PeriodoId = @Periodo AND EmpleadoId = @Empleado",
                    AccesoDatos.Parametro("@Periodo", periodoId),
                    AccesoDatos.Parametro("@Empleado", empleadoId));
                return filas > 0;
            });
        }

        #endregion

        #region Persistencia

        /// <summary>
        /// Guarda el pre-recibo de un trabajador como borrador (estatus PRERECIBO) en una sola transacción: reemplaza la
        /// cabecera y el detalle anteriores del borrador. Devuelve el ReciboId.
        /// </summary>
        public int GuardarBorrador(PreReciboDTO pre)
        {
            return AccesoDatos.EjecutarEnTransaccion<int>(delegate (SqlConnection cn, SqlTransaction tx)
            {
                ExigirConceptosVigentes(cn, tx, pre.PeriodoId, new[] { pre }, pre.EmpleadoId);
                DataTable existente = AccesoDatos.Consultar(cn, tx,
                    "SELECT ReciboId, Estatus FROM dbo.DocReciboNomina WITH (UPDLOCK, HOLDLOCK) WHERE PeriodoId = @Periodo AND EmpleadoId = @Empleado",
                    AccesoDatos.Parametro("@Periodo", pre.PeriodoId),
                    AccesoDatos.Parametro("@Empleado", pre.EmpleadoId));

                if (existente.Rows.Count > 0)
                {
                    if (Fila.Obtener<string>(existente.Rows[0], "Estatus") != EstatusRecibo.Prerecibo)
                    {
                        throw new ExcepcionDatos("El trabajador ya tiene un recibo definitivo en el periodo y no puede modificarse.", 50000, true, null);
                    }
                    EliminarRecibo(cn, tx, Fila.Obtener<int>(existente.Rows[0], "ReciboId"));
                }
                return InsertarRecibo(cn, tx, pre, EstatusRecibo.Prerecibo);
            });
        }

        /// <summary>
        /// Persiste los recibos definitivos del periodo y lo cierra en una sola transacción: toma el periodo, reemplaza borradores,
        /// emite los recibos CALCULADOS, autoriza el periodo y ejecuta sp_CerrarPeriodo (amortiza préstamos, consolida acumulados
        /// y registra los CFDI pendientes, sin timbrarlos). Ante cualquier error se revierte todo.
        /// </summary>
        public void CerrarNomina(int periodoId, IList<PreReciboDTO> recibos, int? usuarioId, string comentario)
        {
            AccesoDatos.EjecutarEnTransaccion(delegate (SqlConnection cn, SqlTransaction tx)
            {
                Emitir(cn, tx, periodoId, recibos);
                AutorizarYCerrar(cn, tx, periodoId, true, usuarioId, comentario);
            });
        }

        /// <summary>Emite los recibos CALCULADOS del periodo sin autorizarlo ni cerrarlo (el periodo queda CALCULADO).</summary>
        public void EmitirNomina(int periodoId, IList<PreReciboDTO> recibos)
        {
            AccesoDatos.EjecutarEnTransaccion(delegate (SqlConnection cn, SqlTransaction tx)
            {
                Emitir(cn, tx, periodoId, recibos);
            });
        }

        // Toma el periodo abierto, reemplaza sus borradores por los recibos definitivos y lo deja CALCULADO
        private static void Emitir(SqlConnection cn, SqlTransaction tx, int periodoId, IList<PreReciboDTO> recibos)
        {
            int tomado = AccesoDatos.EjecutarComando(cn, tx,
                "UPDATE dbo.ProcPeriodoNomina SET Estatus = 'EN_CALCULO', UsuarioCalculando = SYSTEM_USER, FechaInicioCalculo = GETDATE() " +
                "WHERE PeriodoId = @Periodo AND Estatus IN ('CREADO','PRENOMINA')",
                AccesoDatos.Parametro("@Periodo", periodoId));
            if (tomado == 0)
            {
                throw new ExcepcionDatos("El periodo ya no está abierto: otro usuario lo procesó o lo está procesando.", 50000, true, null);
            }
            ExigirConceptosVigentes(cn, tx, periodoId, recibos, null, true);

            AccesoDatos.EjecutarComando(cn, tx,
                "DELETE rd FROM dbo.DocReciboDetalle rd INNER JOIN dbo.DocReciboNomina rn ON rn.ReciboId = rd.ReciboId " +
                "WHERE rn.PeriodoId = @Periodo",
                AccesoDatos.Parametro("@Periodo", periodoId));
            AccesoDatos.EjecutarComando(cn, tx,
                "DELETE FROM dbo.DocReciboNomina WHERE PeriodoId = @Periodo",
                AccesoDatos.Parametro("@Periodo", periodoId));

            foreach (PreReciboDTO pre in recibos)
            {
                InsertarRecibo(cn, tx, pre, EstatusRecibo.Calculado);
            }

            AccesoDatos.EjecutarComando(cn, tx,
                "UPDATE dbo.ProcPeriodoNomina SET Estatus = 'CALCULADO', UsuarioCalculando = NULL, FechaInicioCalculo = NULL " +
                "WHERE PeriodoId = @Periodo",
                AccesoDatos.Parametro("@Periodo", periodoId));
            AccesoDatos.EjecutarComando(cn, tx,
                "INSERT INTO dbo.LogCalculo (PeriodoId, Tipo, Mensaje) VALUES (@Periodo, 'NOMINA', CONCAT('Nómina calculada con las fórmulas del recibo por ', SYSTEM_USER))",
                AccesoDatos.Parametro("@Periodo", periodoId));
        }

        /// <summary>Autoriza (si aún está CALCULADO) y cierra un periodo cuyos recibos ya existen, en una sola transacción.</summary>
        public void CerrarPeriodoProcesado(int periodoId, bool autorizar, int? usuarioId, string comentario)
        {
            AccesoDatos.EjecutarEnTransaccion(delegate (SqlConnection cn, SqlTransaction tx)
            {
                AutorizarYCerrar(cn, tx, periodoId, autorizar, usuarioId, comentario);
            });
        }

        private static void AutorizarYCerrar(SqlConnection cn, SqlTransaction tx, int periodoId, bool autorizar, int? usuarioId, string comentario)
        {
            if (autorizar)
            {
                AccesoDatos.EjecutarSP(cn, tx, "dbo.sp_AutorizarPeriodo",
                    AccesoDatos.Parametro("@PeriodoId", periodoId),
                    AccesoDatos.ParametroEntero("@UsuarioId", usuarioId),
                    AccesoDatos.Parametro("@Comentario", comentario));
            }
            CreditoCierreDAL.Cerrar(cn, tx, periodoId);
        }

        private static void EliminarRecibo(SqlConnection cn, SqlTransaction tx, int reciboId)
        {
            AccesoDatos.EjecutarComando(cn, tx,
                "DELETE FROM dbo.DocReciboDetalle WHERE ReciboId = @Id", AccesoDatos.Parametro("@Id", reciboId));
            AccesoDatos.EjecutarComando(cn, tx,
                "DELETE FROM dbo.DocReciboNomina WHERE ReciboId = @Id", AccesoDatos.Parametro("@Id", reciboId));
        }

        private static void ExigirConceptosVigentes(SqlConnection cn, SqlTransaction tx, int periodoId,
            IList<PreReciboDTO> recibos, int? empleadoId, bool tomadoParaCalculo = false)
        {
            DataTable periodo = AccesoDatos.Consultar(cn, tx, ConsultaPeriodoCalculo,
                AccesoDatos.Parametro("@Periodo", periodoId));
            object estatus = periodo.Rows.Count == 1 ? periodo.Rows[0]["Estatus"] : null;
            if (!Equals(estatus, "CREADO") && !Equals(estatus, "PRENOMINA") &&
                !(tomadoParaCalculo && Equals(estatus, "EN_CALCULO")))
                throw new ExcepcionDatos("El periodo ya no admite guardar recibos.", 50000, true, null);
            int empresaId = Fila.Obtener<int>(periodo.Rows[0], "EmpresaId");
            DataTable elegibles = tomadoParaCalculo && Fila.Obtener<string>(periodo.Rows[0], "Periodicidad") != ClavePeriodicidad.Otra
                ? AccesoDatos.Consultar(cn, tx, ConsultaEmpleadosElegibles, AccesoDatos.Parametro("@Periodo", periodoId))
                : null;
            ExigirPlantillaVigente(recibos, elegibles, periodoId);
            ExigirPeriodoVigente(recibos, periodo.Rows[0]);
            FormulaDAL.ExigirReglasVigentes(cn, tx, empresaId, periodoId, recibos.Select(r => r.ReglasCalculo));
            var valores = new ParametrosCalculoNomina();
            CargarValores(valores, cn, tx, empresaId, Fila.Obtener<int>(periodo.Rows[0], "EjercicioId"),
                Fila.Obtener<DateTime>(periodo.Rows[0], "FechaFin"), Fila.Obtener<DateTime>(periodo.Rows[0], "FechaPago"));
            foreach (ParametrosCalculoNomina anterior in recibos.Select(r => r.ReglasCalculo).Distinct())
                ExigirValoresVigentes(anterior, valores);
            foreach (PreReciboDTO pre in recibos.OrderBy(r => r.EmpleadoId))
            {
                object empleado = AccesoDatos.Escalar(cn, tx,
                    "SELECT e.EmpleadoId FROM dbo.CatEmpleado e WITH (UPDLOCK,HOLDLOCK) " +
                    "JOIN dbo.ProcPeriodoNomina p ON p.EmpresaId=e.EmpresaId " +
                    "WHERE p.PeriodoId=@Periodo AND e.EmpleadoId=@Empleado AND e.Estatus='ACTIVO' " +
                    "AND e.FechaIngreso<=p.FechaFin AND " + ConsultasPeriodo.EmpleadoPertenece("e", "p"),
                    AccesoDatos.Parametro("@Periodo", periodoId), AccesoDatos.Parametro("@Empleado", pre.EmpleadoId));
                if (empleado == null)
                    throw new ExcepcionDatos("Un trabajador ya no está activo o no pertenece al periodo. Recargue la nómina.", 50000, true, null);
                DataTable salarios = AccesoDatos.Consultar(cn, tx, ConsultaSalariosCalculo,
                    AccesoDatos.Parametro("@Empleado", pre.EmpleadoId));
                ExigirSalariosVigentes(pre, salarios);
                DataTable jornada = AccesoDatos.Consultar(cn, tx, ConsultaJornadaCalculo,
                    AccesoDatos.Parametro("@Periodo", periodoId), AccesoDatos.Parametro("@Empleado", pre.EmpleadoId));
                ExigirJornadaVigente(pre, jornada);
            }
            Dictionary<int, IncidenciasEmpleado> incidencias = NominaDAL.ObtenerIncidenciasPorEmpleado(cn, tx, periodoId, empleadoId);
            Dictionary<int, HashSet<string>> exclusiones = ConceptoIncidenciaDAL.ListarExclusionesBasePeriodo(cn, tx, periodoId);
            DataTable invalidos = AccesoDatos.Consultar(cn, tx,
                "SELECT c.Descripcion AS Nombre FROM dbo.ProcIncidencias i JOIN dbo.CatConcepto c WITH (HOLDLOCK) ON c.ConceptoId=i.IdConceptoSAT " +
                "WHERE i.IdPeriodo=@Periodo AND i.Estatus='ACTIVA' AND (@Empleado IS NULL OR i.IdEmpleado=@Empleado) AND c.TipoConcepto<>'I' AND (c.Activo=0 OR c.EsIncidencia=0)",
                AccesoDatos.Parametro("@Periodo", periodoId), AccesoDatos.ParametroEntero("@Empleado", empleadoId));
            if (invalidos.Rows.Count > 0)
                throw new ExcepcionDatos("Una incidencia usa un concepto SAT inactivo. Recargue y revise la clasificación.", 50000, true, null);
            DataTable actuales = AccesoDatos.Consultar(cn, tx,
                "SELECT i.IdIncidencia,i.IdEmpleado,i.CantidadOValor,i.ImporteCalculado,c.Descripcion AS Nombre,c.TipoConcepto AS TipoMovimiento,c.EsGravado,c.ClaveSAT " +
                "FROM dbo.ProcIncidencias i JOIN dbo.CatConcepto c WITH (HOLDLOCK) ON c.ConceptoId=i.IdConceptoSAT AND c.TipoConcepto<>'I' " +
                "WHERE i.IdPeriodo=@Periodo AND i.Estatus='ACTIVA' AND (@Empleado IS NULL OR i.IdEmpleado=@Empleado) AND " + ConceptoIncidenciaDAL.NoCalculadoPorMotor,
                AccesoDatos.Parametro("@Periodo", periodoId), AccesoDatos.ParametroEntero("@Empleado", empleadoId));
            foreach (PreReciboDTO pre in recibos)
            {
                IncidenciasEmpleado incidencia;
                incidencias.TryGetValue(pre.EmpleadoId, out incidencia);
                HashSet<string> excluidos;
                exclusiones.TryGetValue(pre.EmpleadoId, out excluidos);
                ExigirDatosCalculoVigentes(pre, incidencia, excluidos);
                DataTable creditos = AccesoDatos.Consultar(cn, tx,
                    "SELECT " + ColumnasCreditosCalculo + "e.EmpleadoId FROM dbo.CatEmpleado e " +
                    "JOIN dbo.ProcPeriodoNomina pn ON pn.EmpresaId=e.EmpresaId AND pn.PeriodoId=@Periodo " +
                    OrigenesCreditosCalculo + "WHERE e.EmpleadoId=@Empleado",
                    AccesoDatos.Parametro("@Periodo", periodoId), AccesoDatos.Parametro("@Empleado", pre.EmpleadoId));
                ExigirCreditosVigentes(pre, creditos);
                var lineas = pre.Percepciones.Concat(pre.Deducciones).Where(c => c.IdIncidenciaConcepto.HasValue).ToList();
                var filas = actuales.Rows.Cast<DataRow>().Where(f => Fila.Obtener<int>(f, "IdEmpleado") == pre.EmpleadoId).ToList();
                bool coincide = filas.Count == lineas.Count && filas.All(f => lineas.Any(c =>
                    c.IdIncidenciaConcepto == Fila.Obtener<int>(f, "IdIncidencia") &&
                    c.Cantidad == Fila.Obtener<decimal>(f, "CantidadOValor") &&
                    c.Total == Fila.Obtener<decimal>(f, "ImporteCalculado") &&
                    c.Descripcion == Fila.Obtener<string>(f, "Nombre") &&
                    c.Clave == Fila.Obtener<string>(f, "ClaveSAT") &&
                    c.TipoConcepto == Fila.Obtener<string>(f, "TipoMovimiento") &&
                    (c.TipoConcepto != "P" || (c.ImporteGravado > 0m) == Fila.Obtener<bool>(f, "EsGravado"))));
                if (!coincide)
                    throw new ExcepcionDatos("Las incidencias cambiaron mientras se calculaba el recibo. Recargue el periodo e intente nuevamente.", 50000, true, null);
            }
        }

        private static void ExigirPlantillaVigente(IList<PreReciboDTO> recibos, DataTable elegibles, int periodoId)
        {
            if (recibos == null || recibos.Any(r => r == null || r.PeriodoId != periodoId || r.EmpleadoId <= 0) ||
                recibos.Select(r => r.EmpleadoId).Distinct().Count() != recibos.Count)
                throw new ExcepcionDatos("Los recibos no corresponden al periodo o contienen trabajadores repetidos. Recargue la nómina.", 50000, true, null);

            if (elegibles != null && !new HashSet<int>(recibos.Select(r => r.EmpleadoId))
                .SetEquals(elegibles.Rows.Cast<DataRow>().Select(f => Fila.Obtener<int>(f, "EmpleadoId"))))
                throw new ExcepcionDatos("La plantilla del periodo cambió durante el cálculo. Recargue la nómina antes de emitirla.", 50000, true, null);
        }

        private static void ExigirPeriodoVigente(IEnumerable<PreReciboDTO> recibos, DataRow actual)
        {
            foreach (PreReciboDTO pre in recibos)
            {
                PeriodoResumen anterior = pre.PeriodoCalculo;
                if (anterior == null ||
                    anterior.PeriodoId != pre.PeriodoId ||
                    anterior.EmpresaId != Fila.Obtener<int>(actual, "EmpresaId") ||
                    anterior.EjercicioId != Fila.Obtener<int>(actual, "EjercicioId") ||
                    anterior.Anio != Fila.Obtener<int>(actual, "Anio") ||
                    anterior.PeriodicidadPagoId != Fila.Obtener<int>(actual, "PeriodicidadPagoId") ||
                    anterior.PeriodicidadClave != Fila.Obtener<string>(actual, "Periodicidad") ||
                    anterior.FechaInicio.Date != Fila.Obtener<DateTime>(actual, "FechaInicio").Date ||
                    anterior.FechaFin.Date != Fila.Obtener<DateTime>(actual, "FechaFin").Date ||
                    anterior.FechaPago.Date != Fila.Obtener<DateTime>(actual, "FechaPago").Date ||
                    anterior.DiasPeriodo != Fila.Obtener<decimal>(actual, "DiasPeriodo") ||
                    anterior.DiaDescanso != Fila.Obtener<byte?>(actual, "DiaDescanso") ||
                    anterior.CalculaSeptimoDia != Fila.Obtener<bool>(actual, "CalculaSeptimoDia") ||
                    anterior.TotalFestivos != Fila.Obtener<int>(actual, "TotalFestivos"))
                    throw new ExcepcionDatos("Los datos del periodo cambiaron durante el cálculo. Recargue la nómina.", 50000, true, null);
            }
        }

        private static void ExigirValoresVigentes(ParametrosCalculoNomina anterior, ParametrosCalculoNomina actual)
        {
            if (anterior == null || actual == null ||
                anterior.TablaISR == null || actual.TablaISR == null ||
                anterior.TablaSubsidio == null || actual.TablaSubsidio == null ||
                anterior.CuotasIMSS == null || actual.CuotasIMSS == null ||
                anterior.TablaISR.Any(r => r == null) || actual.TablaISR.Any(r => r == null) ||
                anterior.TablaSubsidio.Any(r => r == null) || actual.TablaSubsidio.Any(r => r == null) ||
                anterior.CuotasIMSS.Any(r => r == null) || actual.CuotasIMSS.Any(r => r == null))
                throw new ExcepcionDatos("No se pudieron comprobar las tablas fiscales usadas en el cálculo. Recargue la nómina.", 50000, true, null);

            bool isr = anterior.TablaISR.OrderBy(r => r.Renglon)
                .Select(r => new { r.Renglon, r.LimiteInferior, r.LimiteSuperior, r.CuotaFija, r.TasaExcedente })
                .SequenceEqual(actual.TablaISR.OrderBy(r => r.Renglon)
                    .Select(r => new { r.Renglon, r.LimiteInferior, r.LimiteSuperior, r.CuotaFija, r.TasaExcedente }));
            bool subsidio = anterior.TablaSubsidio.OrderBy(r => r.HastaIngreso)
                .Select(r => new { r.HastaIngreso, r.MontoSubsidio, r.PermiteEntrega })
                .SequenceEqual(actual.TablaSubsidio.OrderBy(r => r.HastaIngreso)
                    .Select(r => new { r.HastaIngreso, r.MontoSubsidio, r.PermiteEntrega }));
            bool imss = anterior.CuotasIMSS.OrderBy(r => r.ClaveConcepto, StringComparer.Ordinal)
                .Select(r => new { r.ClaveConcepto, r.PorcentajeObrero, r.BaseCalculo })
                .SequenceEqual(actual.CuotasIMSS.OrderBy(r => r.ClaveConcepto, StringComparer.Ordinal)
                    .Select(r => new { r.ClaveConcepto, r.PorcentajeObrero, r.BaseCalculo }));
            if (!isr || !subsidio || !imss ||
                anterior.UMADiaria != actual.UMADiaria || anterior.UMAMensual != actual.UMAMensual ||
                anterior.SalarioMinimoGeneral != actual.SalarioMinimoGeneral ||
                anterior.JornadaDiariaEstandar != actual.JornadaDiariaEstandar ||
                anterior.FactorHoraExtraDoble != actual.FactorHoraExtraDoble ||
                anterior.FactorHoraExtraTriple != actual.FactorHoraExtraTriple ||
                anterior.LimiteHorasExtraSinGravar != actual.LimiteHorasExtraSinGravar ||
                anterior.ExencionHorasExtraUMAsSemanal != actual.ExencionHorasExtraUMAsSemanal ||
                anterior.PorcentajePrimaDominical != actual.PorcentajePrimaDominical ||
                anterior.ExencionPrimaDominicalUMAs != actual.ExencionPrimaDominicalUMAs ||
                anterior.FactorDiaFestivoLaborado != actual.FactorDiaFestivoLaborado ||
                anterior.DiasAguinaldoPolitica != actual.DiasAguinaldoPolitica ||
                anterior.PorcentajePrimaVacacionalPolitica != actual.PorcentajePrimaVacacionalPolitica ||
                anterior.DiasPrimaAntiguedadPolitica != actual.DiasPrimaAntiguedadPolitica ||
                anterior.FactorTopePrimaAntiguedadPolitica != actual.FactorTopePrimaAntiguedadPolitica ||
                anterior.DiasIndemnizacion3MesesPolitica != actual.DiasIndemnizacion3MesesPolitica ||
                anterior.DiasIndemnizacion20DiasAnioPolitica != actual.DiasIndemnizacion20DiasAnioPolitica)
                throw new ExcepcionDatos("Las tablas fiscales o la política cambiaron durante el cálculo. Recargue la nómina.", 50000, true, null);
        }

        private static void ExigirJornadaVigente(PreReciboDTO pre, DataTable jornada)
        {
            if (jornada.Rows.Count != 1 ||
                pre.FechaIngresoCalculo.Date != Fila.Obtener<DateTime>(jornada.Rows[0], "FechaIngreso").Date ||
                pre.HorasJornadaCalculo != Fila.Obtener<decimal>(jornada.Rows[0], "HorasJornada") ||
                pre.DiasSemana != Fila.Obtener<int?>(jornada.Rows[0], "DiasSemana") ||
                pre.DiasSemanaSoloPeriodo != Fila.Obtener<bool>(jornada.Rows[0], "DiasSemanaSoloPeriodo"))
                throw new ExcepcionDatos("La fecha de ingreso o la jornada cambiaron durante el cálculo. Recargue la nómina.", 50000, true, null);
        }

        private static void ExigirSalariosVigentes(PreReciboDTO pre, DataTable salarios)
        {
            if (salarios.Rows.Count != 1 ||
                pre.SalarioDiario != Fila.Obtener<decimal>(salarios.Rows[0], "SalarioDiario") ||
                pre.SDI != Fila.Obtener<decimal>(salarios.Rows[0], "SalarioDiarioIntegrado") ||
                pre.SBC != Fila.Obtener<decimal>(salarios.Rows[0], "SBC") ||
                pre.TipoRegimenId != Fila.Obtener<int>(salarios.Rows[0], "TipoRegimenId"))
                throw new ExcepcionDatos("Los salarios del trabajador cambiaron durante el cálculo. Recargue la nómina.", 50000, true, null);
        }

        private static void ExigirCreditosVigentes(PreReciboDTO pre, DataTable creditos)
        {
            CreditosCalculo antes = pre.CreditosCalculo;
            if (antes == null || creditos.Rows.Count != 1)
                throw new ExcepcionDatos("No se pudieron comprobar los créditos usados en el recibo. Recargue la nómina.", 50000, true, null);
            DataRow actual = creditos.Rows[0];
            if (antes.TipoInfonavit != Fila.Obtener<string>(actual, "TipoDescuento") ||
                antes.MontoInfonavit != Fila.Obtener<decimal>(actual, "MontoDescuento") ||
                antes.DiasInfonavit != Fila.Obtener<int>(actual, "DiasInfonavit") ||
                antes.SaldoInfonavit != Fila.Obtener<decimal?>(actual, "SaldoInfonavit") ||
                antes.AbonoFonacot != Fila.Obtener<decimal>(actual, "DescuentoFonacot") ||
                antes.AbonoPrestamos != Fila.Obtener<decimal>(actual, "DescuentoPrestamos"))
                throw new ExcepcionDatos("Los créditos cambiaron mientras se calculaba el recibo. Recargue la nómina.", 50000, true, null);
        }

        private static void ExigirDatosCalculoVigentes(PreReciboDTO pre, IncidenciasEmpleado actual, ISet<string> excluidos)
        {
            IncidenciasEmpleado antes = pre.IncidenciasCalculo;
            actual = actual ?? new IncidenciasEmpleado();
            if (antes == null || pre.ExclusionesCalculo == null ||
                antes.TotalActivas != actual.TotalActivas ||
                antes.DiasDescontados != actual.DiasDescontados ||
                antes.HorasExtraDobles != actual.HorasExtraDobles ||
                antes.HorasExtraTriples != actual.HorasExtraTriples ||
                antes.DiasFestivosLaborados != actual.DiasFestivosLaborados ||
                antes.DiasPrimaDominical != actual.DiasPrimaDominical ||
                antes.DiasAguinaldo != actual.DiasAguinaldo ||
                antes.DiasPrimaVacacional != actual.DiasPrimaVacacional ||
                antes.DiasVacacionesPeriodo != actual.DiasVacacionesPeriodo ||
                antes.DiasAntiguedad != actual.DiasAntiguedad ||
                antes.DiasIndemnizacion != actual.DiasIndemnizacion ||
                antes.Bonos != actual.Bonos || antes.Descuentos != actual.Descuentos || antes.ImportePTU != actual.ImportePTU ||
                !pre.ExclusionesCalculo.SetEquals(excluidos ?? new HashSet<string>()))
                throw new ExcepcionDatos("Las incidencias o exclusiones cambiaron mientras se calculaba el recibo. Recargue el periodo e intente nuevamente.", 50000, true, null);
        }

        private static int InsertarRecibo(SqlConnection cn, SqlTransaction tx, PreReciboDTO pre, string estatus)
        {
            object id = AccesoDatos.Escalar(cn, tx, InsertarCabecera,
                AccesoDatos.Parametro("@Periodo", pre.PeriodoId),
                AccesoDatos.Parametro("@Empleado", pre.EmpleadoId),
                AccesoDatos.ParametroDecimal("@Percepciones", pre.TotalPercepciones, 18, 2),
                AccesoDatos.ParametroDecimal("@Deducciones", pre.TotalDeducciones, 18, 2),
                AccesoDatos.ParametroDecimal("@Neto", pre.NetoPagar, 18, 2),
                AccesoDatos.ParametroDecimal("@Gravado", pre.TotalGravado, 18, 4),
                AccesoDatos.ParametroDecimal("@Exento", pre.TotalExento, 18, 4),
                AccesoDatos.ParametroDecimal("@Dias", pre.DiasPagados, 10, 4),
                AccesoDatos.ParametroDecimal("@SD", pre.SalarioDiario, 18, 4),
                AccesoDatos.ParametroDecimal("@SDI", pre.SDI, 18, 4),
                AccesoDatos.ParametroDecimal("@SBC", pre.SBC, 18, 4),
                AccesoDatos.Parametro("@Estatus", estatus),
                AccesoDatos.Parametro("@Notas", pre.Notas));
            if (id == null)
            {
                throw new ExcepcionDatos("No se pudo crear el recibo del trabajador " + pre.NumeroEmpleado + ": el periodo o el empleado ya no existen.");
            }
            int reciboId = Convert.ToInt32(id);

            foreach (PreReciboConceptoDTO c in pre.Percepciones)
            {
                InsertarDetalle(cn, tx, reciboId, c);
            }
            foreach (PreReciboConceptoDTO c in pre.Deducciones)
            {
                InsertarDetalle(cn, tx, reciboId, c);
            }
            return reciboId;
        }

        private static void InsertarDetalle(SqlConnection cn, SqlTransaction tx, int reciboId, PreReciboConceptoDTO c)
        {
            AccesoDatos.EjecutarComando(cn, tx,
                "INSERT INTO dbo.DocReciboDetalle (ReciboId, TipoConcepto, ClaveConceptoSAT, Descripcion, ImporteGravado, ImporteExento, Cantidad, EsIncidencia) " +
                "VALUES (@Recibo, @Tipo, @Clave, @Descripcion, @Gravado, @Exento, @Cantidad, @EsIncidencia)",
                AccesoDatos.Parametro("@Recibo", reciboId),
                AccesoDatos.Parametro("@Tipo", c.TipoConcepto),
                AccesoDatos.Parametro("@Clave", c.Clave),
                AccesoDatos.Parametro("@Descripcion", c.Descripcion),
                AccesoDatos.ParametroDecimal("@Gravado", c.ImporteGravado, 18, 2),
                AccesoDatos.ParametroDecimal("@Exento", c.ImporteExento, 18, 2),
                AccesoDatos.ParametroDecimal("@Cantidad", c.Cantidad, 18, 4),
                AccesoDatos.Parametro("@EsIncidencia", c.IdIncidenciaConcepto.HasValue));
        }

        #endregion
    }
}
