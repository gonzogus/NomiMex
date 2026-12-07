using NomiMex.Entidades.Procesos;
using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace NomiMex.Datos
{
    public class PrestacionesDAL
    {
        public List<ItemCatalogo> ListarEmpleadosActivosPorEmpresa(int empresaId)
        {
            DataTable dt = AccesoDatos.Consultar(
                "SELECT EmpleadoId, NumeroEmpleado AS Clave, " +
                "CONCAT(ApellidoPaterno, ' ', ISNULL(ApellidoMaterno + ' ', ''), Nombres) AS Descripcion " +
                "FROM dbo.CatEmpleado " +
                "WHERE EmpresaId = @Emp AND Estatus = 'ACTIVO' " +
                "ORDER BY NumeroEmpleado",
                AccesoDatos.Parametro("@Emp", empresaId));

            var lista = new List<ItemCatalogo>();
            foreach (DataRow r in dt.Rows)
            {
                lista.Add(new ItemCatalogo
                {
                    Id = Fila.Obtener<int>(r, "EmpleadoId"),
                    Clave = Fila.Obtener<string>(r, "Clave"),
                    Descripcion = Fila.Obtener<string>(r, "Descripcion")?.Trim()
                });
            }
            return lista;
        }

        /// <summary>
        /// Periodos abiertos (CREADO o PRENOMINA) de la empresa a los que se puede enviar un concepto: primero los
        /// extraordinarios (SAT 99), con la clave indicada, y después los ordinarios con el nombre de su periodicidad;
        /// en cada grupo del más reciente al más antiguo.
        /// </summary>
        public List<ItemCatalogo> ListarPeriodosDestino(int empresaId, string claveExtraordinario)
        {
            DataTable dt = AccesoDatos.Consultar(
                "SELECT p.PeriodoId, CASE WHEN tp.Clave = N'99' THEN @Extra ELSE tp.Descripcion END AS Clave, " +
                "CONCAT('#', p.NumeroPeriodo, ' del ', CONVERT(VARCHAR(10), p.FechaInicio, 103), ' al ', CONVERT(VARCHAR(10), p.FechaFin, 103), " +
                "' (pago ', CONVERT(VARCHAR(10), p.FechaPago, 103), ')') AS Descripcion " +
                "FROM dbo.ProcPeriodoNomina p " +
                "INNER JOIN dbo.CatSatPeriodicidadPago tp ON tp.PeriodicidadPagoId = p.PeriodicidadPagoId " +
                "WHERE p.EmpresaId = @Emp AND p.Estatus IN ('CREADO','PRENOMINA') " +
                "ORDER BY CASE WHEN tp.Clave = N'99' THEN 0 ELSE 1 END, p.FechaInicio DESC, p.PeriodoId DESC",
                AccesoDatos.Parametro("@Emp", empresaId),
                AccesoDatos.Parametro("@Extra", claveExtraordinario));

            var lista = new List<ItemCatalogo>();
            foreach (DataRow r in dt.Rows)
            {
                lista.Add(new ItemCatalogo
                {
                    Id = Fila.Obtener<int>(r, "PeriodoId"),
                    Clave = Fila.Obtener<string>(r, "Clave"),
                    Descripcion = Fila.Obtener<string>(r, "Descripcion")
                });
            }
            return lista;
        }

        public (DateTime FechaIngreso, decimal SalarioDiario, string Puesto) ObtenerDatosLaboralesEmpleado(int empleadoId)
        {
            DataTable dt = AccesoDatos.Consultar(@"
                SELECT TOP 1
                    e.FechaIngreso,
                    ISNULL(d.SalarioDiario, 0) AS SalarioDiario,
                    ISNULL(p.Descripcion, N'Sin puesto') AS Puesto
                FROM dbo.CatEmpleado e
                LEFT JOIN dbo.CatEmpleadoDatosIMSS d ON d.EmpleadoId = e.EmpleadoId
                LEFT JOIN dbo.DocContratoEmpleado c ON c.EmpleadoId = e.EmpleadoId AND c.Activo = 1
                LEFT JOIN dbo.CatPuesto p ON p.PuestoId = c.PuestoId
                WHERE e.EmpleadoId = @Emp;",
                AccesoDatos.Parametro("@Emp", empleadoId));

            if (dt.Rows.Count == 0)
                return (DateTime.Today, 0m, string.Empty);

            DataRow r = dt.Rows[0];
            return (
                Fila.Obtener<DateTime>(r, "FechaIngreso"),
                Fila.Obtener<decimal>(r, "SalarioDiario"),
                Fila.Obtener<string>(r, "Puesto")
            );
        }

        public List<VacacionesSaldoItem> ListarSaldosVacaciones(int empleadoId)
        {
            AccesoDatos.EjecutarSP(
                "dbo.sp_ActualizarSaldosVacacionesAniversario",
                AccesoDatos.Parametro("@EmpleadoId", empleadoId));

            DataTable dt = AccesoDatos.Consultar(
                "SELECT SaldoVacacionesId, EmpleadoId, AnioAniversario, DiasDevengados, DiasConsumidos, DiasDisponibles " +
                "FROM dbo.ProcVacacionesSaldo " +
                "WHERE EmpleadoId = @Emp AND Activo = 1 " +
                "ORDER BY AnioAniversario ASC",
                AccesoDatos.Parametro("@Emp", empleadoId));

            var lista = new List<VacacionesSaldoItem>();
            foreach (DataRow row in dt.Rows)
            {
                lista.Add(new VacacionesSaldoItem
                {
                    VacacionesSaldoId = Fila.Obtener<int>(row, "SaldoVacacionesId"),
                    EmpleadoId = Fila.Obtener<int>(row, "EmpleadoId"),
                    AnioAntiguedad = Fila.Obtener<int>(row, "AnioAniversario"),
                    DiasCorrespondientes = Fila.Obtener<decimal>(row, "DiasDevengados"),
                    DiasDisfrutados = Fila.Obtener<decimal>(row, "DiasConsumidos"),
                    DiasDisponibles = Fila.Obtener<decimal>(row, "DiasDisponibles")
                });
            }
            return lista;
        }

        public List<VacacionesPeriodoItem> ListarPeriodosVacaciones(int empleadoId, DateTime inicio, DateTime fin)
        {
            DataTable t = AccesoDatos.Consultar(
                "SELECT p.PeriodoId, p.FechaInicio, p.FechaFin, " +
                "CONCAT(tp.Descripcion, ' #', p.NumeroPeriodo, ' (', CONVERT(VARCHAR(10), p.FechaInicio, 103), ' - ', " +
                "CONVERT(VARCHAR(10), p.FechaFin, 103), ')') AS Periodo " +
                "FROM dbo.ProcPeriodoNomina p JOIN dbo.CatSatPeriodicidadPago tp ON tp.PeriodicidadPagoId = p.PeriodicidadPagoId " +
                "JOIN dbo.CatEmpleado e ON e.EmpleadoId = @Emp AND e.EmpresaId = p.EmpresaId " +
                "WHERE tp.Clave <> '99' AND p.Estatus IN ('CREADO','PRENOMINA') " +
                "AND p.FechaInicio <= @Fin AND p.FechaFin >= @Inicio AND " + ConsultasPeriodo.EmpleadoPertenece("e", "p") +
                " ORDER BY p.FechaInicio, p.PeriodoId",
                AccesoDatos.Parametro("@Emp", empleadoId), AccesoDatos.Parametro("@Inicio", inicio.Date),
                AccesoDatos.Parametro("@Fin", fin.Date));
            var lista = new List<VacacionesPeriodoItem>();
            foreach (DataRow fila in t.Rows)
                lista.Add(new VacacionesPeriodoItem
                {
                    PeriodoId = Fila.Obtener<int>(fila, "PeriodoId"),
                    Periodo = Fila.Obtener<string>(fila, "Periodo"),
                    FechaInicio = Fila.Obtener<DateTime>(fila, "FechaInicio"),
                    FechaFin = Fila.Obtener<DateTime>(fila, "FechaFin")
                });
            return lista;
        }

        /// <summary>
        /// Primas vacacionales del trabajador ya enviadas a nómina (incidencias SAT 021), de la más reciente a la más antigua,
        /// con el periodo donde se pagan y su estatus.
        /// </summary>
        public List<VacacionesEnviadasItem> ListarVacacionesEnviadas(int empleadoId)
        {
            DataTable dt = AccesoDatos.Consultar(
                "SELECT i.IdIncidencia, i.CantidadOValor, i.ImporteCalculado, i.Observaciones, p.Estatus AS EstatusPeriodo, " +
                "CONCAT(CASE WHEN tp.Clave = N'99' THEN N'Extraordinario' ELSE tp.Descripcion END, ' #', p.NumeroPeriodo, ' (pago ', " +
                "CONVERT(VARCHAR(10), p.FechaPago, 103), ')') AS Periodo " +
                "FROM dbo.ProcIncidencias i " +
                "INNER JOIN dbo.CatConcepto c ON c.ConceptoId = i.IdConceptoSAT AND c.TipoConcepto = 'P' AND c.ClaveSAT = N'021' " +
                "INNER JOIN dbo.ProcPeriodoNomina p ON p.PeriodoId = i.IdPeriodo " +
                "INNER JOIN dbo.CatSatPeriodicidadPago tp ON tp.PeriodicidadPagoId = p.PeriodicidadPagoId " +
                "WHERE i.IdEmpleado = @Emp AND i.Estatus <> 'CANCELADA' " +
                "ORDER BY i.IdIncidencia DESC",
                AccesoDatos.Parametro("@Emp", empleadoId));

            var lista = new List<VacacionesEnviadasItem>();
            foreach (DataRow row in dt.Rows)
            {
                lista.Add(new VacacionesEnviadasItem
                {
                    IncidenciaId = Fila.Obtener<int>(row, "IdIncidencia"),
                    Dias = Fila.Obtener<decimal>(row, "CantidadOValor"),
                    Prima = Fila.Obtener<decimal>(row, "ImporteCalculado"),
                    Periodo = Fila.Obtener<string>(row, "Periodo"),
                    EstatusPeriodo = Fila.Obtener<string>(row, "EstatusPeriodo"),
                    Observaciones = Fila.Obtener<string>(row, "Observaciones")
                });
            }
            return lista;
        }

        public void RegistrarGoceVacaciones(
            int empleadoId,
            int periodoId,
            decimal diasSolicitados,
            decimal importePrima,
            DateTime fechaInicio,
            DateTime fechaFin,
            string observaciones,
            IList<VacacionesPeriodoItem> distribucion)
        {
            AccesoDatos.EjecutarEnTransaccion(delegate (SqlConnection cn, SqlTransaction tx)
            {
                BloquearPeriodos(cn, tx, distribucion, periodoId);
                BloquearEmpleado(cn, tx, empleadoId);
                object conceptoObj = AccesoDatos.Escalar(cn, tx,
                    "SELECT TOP 1 ConceptoId FROM dbo.CatConcepto WHERE ClaveSAT = '021' AND TipoConcepto = 'P' AND Activo = 1");
                if (conceptoObj == null)
                    throw new ExcepcionDatos("No está configurado el concepto SAT 021 (Prima vacacional) en CatConcepto.");
                int conceptoPrimaId = Convert.ToInt32(conceptoObj);

                object traslape = AccesoDatos.Escalar(cn, tx,
                    "SELECT TOP 1 v.IncidenciaId FROM dbo.ProcVacacionesPeriodo v WITH (UPDLOCK, HOLDLOCK) " +
                    "JOIN dbo.ProcIncidencias i ON i.IdIncidencia = v.IncidenciaId " +
                    "WHERE i.IdEmpleado = @Emp AND v.FechaInicio <= @Fin AND v.FechaFin >= @Inicio",
                    AccesoDatos.Parametro("@Emp", empleadoId), AccesoDatos.Parametro("@Inicio", fechaInicio.Date),
                    AccesoDatos.Parametro("@Fin", fechaFin.Date));
                if (traslape != null)
                    throw new ExcepcionDatos("Ya hay vacaciones registradas que se traslapan con las fechas indicadas.");

                object destinoAbierto = AccesoDatos.Escalar(cn, tx,
                    "SELECT p.PeriodoId FROM dbo.ProcPeriodoNomina p WITH (UPDLOCK, HOLDLOCK) " +
                    "JOIN dbo.CatEmpleado e ON e.EmpleadoId = @Emp AND e.EmpresaId = p.EmpresaId " +
                    "WHERE p.PeriodoId = @Periodo AND p.Estatus IN ('CREADO','PRENOMINA')",
                    AccesoDatos.Parametro("@Emp", empleadoId), AccesoDatos.Parametro("@Periodo", periodoId));
                if (destinoAbierto == null)
                    throw new ExcepcionDatos("El periodo destino de la prima ya no está abierto o no corresponde al trabajador.");
                ExigirDistribucion(cn, tx, empleadoId, fechaInicio, fechaFin, diasSolicitados, distribucion);

                PeriodoDAL.AsignarSiPeriodoEspecial(cn, tx, periodoId, empleadoId);

                DataTable saldos = AccesoDatos.Consultar(cn, tx,
                    "SELECT SaldoVacacionesId, DiasDisponibles FROM dbo.ProcVacacionesSaldo WITH (UPDLOCK, HOLDLOCK) " +
                    "WHERE EmpleadoId = @Emp AND Activo = 1 AND DiasDisponibles > 0 ORDER BY AnioAniversario ASC",
                    AccesoDatos.Parametro("@Emp", empleadoId));

                decimal restante = diasSolicitados;
                foreach (DataRow row in saldos.Rows)
                {
                    if (restante <= 0m) break;
                    int saldoId = Fila.Obtener<int>(row, "SaldoVacacionesId");
                    decimal disp = Fila.Obtener<decimal>(row, "DiasDisponibles");
                    decimal tomar = Math.Min(disp, restante);

                    AccesoDatos.EjecutarComando(cn, tx,
                        "UPDATE dbo.ProcVacacionesSaldo " +
                        "SET DiasConsumidos = DiasConsumidos + @Tomar " +
                        "WHERE SaldoVacacionesId = @Id",
                        AccesoDatos.ParametroDecimal("@Tomar", tomar, 6, 2),
                        AccesoDatos.Parametro("@Id", saldoId));

                    restante -= tomar;
                }

                if (restante > 0m)
                    throw new ExcepcionDatos("Saldo de vacaciones insuficiente para cubrir los días solicitados.");

                // El rango de vacaciones va siempre en las observaciones, seguido de lo que haya anotado el usuario
                string obsFinal = $"Vacaciones del {fechaInicio:dd/MM/yyyy} al {fechaFin:dd/MM/yyyy}";
                if (!string.IsNullOrWhiteSpace(observaciones)) obsFinal += ". " + observaciones.Trim();
                if (obsFinal.Length > 300) obsFinal = obsFinal.Substring(0, 300);

                // La prima puede pagarse en un periodo cuyas fechas no incluyan el inicio de las vacaciones (por ejemplo uno
                // extraordinario o el periodo anterior); en ese caso la incidencia va sin fecha, como los demás conceptos capturados
                object incidencia = AccesoDatos.Escalar(cn, tx,
                    "INSERT INTO dbo.ProcIncidencias (IdPeriodo, IdEmpleado, IdConceptoSAT, CantidadOValor, ImporteCalculado, EsPermanente, FechaIncidencia, Estatus, Observaciones) " +
                    "SELECT pn.PeriodoId, @Emp, @Concepto, @Dias, @Importe, 0, " +
                    "CASE WHEN @FechaIni BETWEEN pn.FechaInicio AND pn.FechaFin THEN @FechaIni ELSE NULL END, 'ACTIVA', @Obs " +
                    "FROM dbo.ProcPeriodoNomina pn " +
                    "WHERE pn.PeriodoId = @Periodo; SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    AccesoDatos.Parametro("@Periodo", periodoId),
                    AccesoDatos.Parametro("@Emp", empleadoId),
                    AccesoDatos.Parametro("@Concepto", conceptoPrimaId),
                    AccesoDatos.ParametroDecimal("@Dias", diasSolicitados, 18, 4),
                    AccesoDatos.ParametroDecimal("@Importe", importePrima, 18, 2),
                    AccesoDatos.Parametro("@FechaIni", fechaInicio.Date),
                    AccesoDatos.Parametro("@Obs", obsFinal));
                if (incidencia == null)
                    throw new ExcepcionDatos("No se pudo registrar la incidencia de prima vacacional.");
                InsertarDistribucion(cn, tx, Convert.ToInt32(incidencia), fechaInicio, fechaFin, distribucion);
            });
        }

        public void DistribuirVacacionesRegistradas(int empleadoId, int incidenciaId, DateTime fechaInicio, DateTime fechaFin,
                                                     IList<VacacionesPeriodoItem> distribucion)
        {
            AccesoDatos.EjecutarEnTransaccion(delegate (SqlConnection cn, SqlTransaction tx)
            {
                BloquearPeriodos(cn, tx, distribucion, null);
                BloquearEmpleado(cn, tx, empleadoId);
                object dias = AccesoDatos.Escalar(cn, tx,
                    "SELECT i.CantidadOValor FROM dbo.ProcIncidencias i WITH (UPDLOCK, HOLDLOCK) " +
                    "JOIN dbo.CatConcepto c ON c.ConceptoId=i.IdConceptoSAT AND c.TipoConcepto='P' AND c.ClaveSAT='021' " +
                    "WHERE i.IdIncidencia=@Id AND i.IdEmpleado=@Emp AND i.Estatus<>'CANCELADA' " +
                    "AND i.Observaciones LIKE N'Vacaciones del %' " +
                    "AND TRY_CONVERT(DATE, SUBSTRING(i.Observaciones, 16, 10), 103)=@Inicio " +
                    "AND TRY_CONVERT(DATE, SUBSTRING(i.Observaciones, 30, 10), 103)=@Fin",
                    AccesoDatos.Parametro("@Id", incidenciaId), AccesoDatos.Parametro("@Emp", empleadoId),
                    AccesoDatos.Parametro("@Inicio", fechaInicio.Date), AccesoDatos.Parametro("@Fin", fechaFin.Date));
                if (dias == null)
                    throw new ExcepcionDatos("La incidencia no es un goce registrado o las fechas no coinciden con sus observaciones.");
                object existente = AccesoDatos.Escalar(cn, tx,
                    "SELECT TOP 1 IncidenciaId FROM dbo.ProcVacacionesPeriodo WITH (UPDLOCK, HOLDLOCK) WHERE IncidenciaId=@Id",
                    AccesoDatos.Parametro("@Id", incidenciaId));
                if (existente != null)
                    throw new ExcepcionDatos("Esta incidencia ya tiene una distribución de vacaciones.");
                object traslape = AccesoDatos.Escalar(cn, tx,
                    "SELECT TOP 1 v.IncidenciaId FROM dbo.ProcVacacionesPeriodo v WITH (UPDLOCK, HOLDLOCK) " +
                    "JOIN dbo.ProcIncidencias i ON i.IdIncidencia = v.IncidenciaId " +
                    "WHERE i.IdEmpleado = @Emp AND v.FechaInicio <= @Fin AND v.FechaFin >= @Inicio",
                    AccesoDatos.Parametro("@Emp", empleadoId), AccesoDatos.Parametro("@Inicio", fechaInicio.Date),
                    AccesoDatos.Parametro("@Fin", fechaFin.Date));
                if (traslape != null)
                    throw new ExcepcionDatos("Ya hay vacaciones distribuidas que se traslapan con las fechas indicadas.");
                ExigirDistribucion(cn, tx, empleadoId, fechaInicio, fechaFin, Convert.ToDecimal(dias), distribucion);
                InsertarDistribucion(cn, tx, incidenciaId, fechaInicio, fechaFin, distribucion);
            });
        }

        private const string ConsultaBloqueoPeriodo =
            "SELECT PeriodoId FROM dbo.ProcPeriodoNomina WITH (UPDLOCK, HOLDLOCK) WHERE PeriodoId=@Periodo";

        private static void BloquearPeriodos(SqlConnection cn, SqlTransaction tx, IList<VacacionesPeriodoItem> distribucion, int? destino)
        {
            if (distribucion == null || distribucion.Count == 0 || distribucion.Any(d => d == null))
                throw new ExcepcionDatos("La distribución de vacaciones no es válida.");
            IEnumerable<int> ids = distribucion.Select(d => d.PeriodoId);
            if (destino.HasValue) ids = ids.Concat(new[] { destino.Value });
            foreach (int id in ids.Distinct().OrderBy(id => id))
                if (AccesoDatos.Escalar(cn, tx, ConsultaBloqueoPeriodo, AccesoDatos.Parametro("@Periodo", id)) == null)
                    throw new ExcepcionDatos("Un periodo de vacaciones ya no existe.");
        }

        private static void BloquearEmpleado(SqlConnection cn, SqlTransaction tx, int empleadoId)
        {
            object empleado = AccesoDatos.Escalar(cn, tx,
                "SELECT EmpleadoId FROM dbo.CatEmpleado WITH (UPDLOCK, HOLDLOCK) WHERE EmpleadoId=@Emp",
                AccesoDatos.Parametro("@Emp", empleadoId));
            if (empleado == null) throw new ExcepcionDatos("El trabajador no existe.");
        }

        private static void ExigirDistribucion(SqlConnection cn, SqlTransaction tx, int empleadoId, DateTime inicio, DateTime fin,
                                               decimal dias, IList<VacacionesPeriodoItem> distribucion)
        {
            if (distribucion == null || distribucion.Count == 0 ||
                distribucion.Any(d => d == null || d.PeriodoId <= 0 || d.Dias <= 0m || d.Dias != Math.Round(d.Dias, 2)) ||
                distribucion.Select(d => d.PeriodoId).Distinct().Count() != distribucion.Count ||
                distribucion.Sum(d => d.Dias) != dias)
                throw new ExcepcionDatos("La distribución debe contener todos los días, sin periodos repetidos.");
            foreach (VacacionesPeriodoItem reparto in distribucion.OrderBy(d => d.PeriodoId))
            {
                DataTable periodo = AccesoDatos.Consultar(cn, tx,
                    "SELECT p.FechaInicio, p.FechaFin FROM dbo.ProcPeriodoNomina p WITH (UPDLOCK, HOLDLOCK) " +
                    "JOIN dbo.CatSatPeriodicidadPago tp ON tp.PeriodicidadPagoId = p.PeriodicidadPagoId " +
                    "JOIN dbo.CatEmpleado e ON e.EmpleadoId = @Emp AND e.EmpresaId = p.EmpresaId " +
                    "WHERE p.PeriodoId = @Periodo AND tp.Clave <> '99' AND p.Estatus IN ('CREADO','PRENOMINA') " +
                    "AND p.FechaInicio <= @Fin AND p.FechaFin >= @Inicio AND " + ConsultasPeriodo.EmpleadoPertenece("e", "p"),
                    AccesoDatos.Parametro("@Emp", empleadoId), AccesoDatos.Parametro("@Periodo", reparto.PeriodoId),
                    AccesoDatos.Parametro("@Inicio", inicio.Date), AccesoDatos.Parametro("@Fin", fin.Date));
                if (periodo.Rows.Count != 1)
                    throw new ExcepcionDatos("Un periodo de la distribución ya no está abierto o no corresponde al trabajador y las fechas de vacaciones.");
                DateTime desde = Fila.Obtener<DateTime>(periodo.Rows[0], "FechaInicio");
                DateTime hasta = Fila.Obtener<DateTime>(periodo.Rows[0], "FechaFin");
                if (desde < inicio.Date) desde = inicio.Date;
                if (hasta > fin.Date) hasta = fin.Date;
                if (reparto.Dias > (hasta - desde).Days + 1)
                    throw new ExcepcionDatos("Los días asignados exceden los días del rango que coinciden con un periodo.");
            }
        }

        private static void InsertarDistribucion(SqlConnection cn, SqlTransaction tx, int incidenciaId, DateTime inicio, DateTime fin,
                                                 IList<VacacionesPeriodoItem> distribucion)
        {
            foreach (VacacionesPeriodoItem reparto in distribucion.OrderBy(d => d.PeriodoId))
                AccesoDatos.EjecutarComando(cn, tx,
                    "INSERT INTO dbo.ProcVacacionesPeriodo (IncidenciaId, PeriodoId, FechaInicio, FechaFin, Dias) " +
                    "VALUES (@Incidencia, @Periodo, @Inicio, @Fin, @Dias)",
                    AccesoDatos.Parametro("@Incidencia", incidenciaId), AccesoDatos.Parametro("@Periodo", reparto.PeriodoId),
                    AccesoDatos.Parametro("@Inicio", inicio.Date), AccesoDatos.Parametro("@Fin", fin.Date),
                    AccesoDatos.ParametroDecimal("@Dias", reparto.Dias, 6, 2));
        }

        private const string ConsultaFaltasAguinaldo =
            "SELECT ISNULL(SUM(CASE WHEN i.FechaIncidencia BETWEEN @Inicio AND @Corte THEN i.CantidadOValor ELSE 0 END),0) AS Dias, " +
            "ISNULL(SUM(CASE WHEN i.FechaIncidencia IS NULL THEN 1 ELSE 0 END),0) AS SinFecha " +
            "FROM dbo.ProcIncidencias i " +
            "JOIN dbo.CatConcepto c ON c.ConceptoId=i.IdConceptoSAT " +
            "JOIN dbo.ProcPeriodoNomina p ON p.PeriodoId=i.IdPeriodo " +
            "WHERE i.IdEmpleado=@Emp AND i.Estatus IN ('ACTIVA','APLICADA') " +
            "AND c.TipoConcepto='I' AND c.FormaCalculo='DIAS' AND c.ClaveSAT IN ('020','FALTA') " +
            "AND (i.FechaIncidencia BETWEEN @Inicio AND @Corte OR " +
            "(i.FechaIncidencia IS NULL AND p.FechaInicio<=@Corte AND p.FechaFin>=@Inicio))";

        public decimal ContarFaltasAguinaldo(int empleadoId, DateTime inicio, DateTime corte)
        {
            DataTable resultado = AccesoDatos.Consultar(ConsultaFaltasAguinaldo,
                AccesoDatos.Parametro("@Emp", empleadoId), AccesoDatos.Parametro("@Inicio", inicio.Date),
                AccesoDatos.Parametro("@Corte", corte.Date));
            return LeerFaltasAguinaldo(resultado);
        }

        private static decimal LeerFaltasAguinaldo(DataTable resultado)
        {
            if (Fila.Obtener<int>(resultado.Rows[0], "SinFecha") > 0)
                throw new ExcepcionDatos("Hay faltas sin fecha dentro del intervalo de aguinaldo. Revise las incidencias antes de descontarlas.", 0, true, null);
            return Fila.Obtener<decimal>(resultado.Rows[0], "Dias");
        }

        public void RegistrarAguinaldoEnPeriodo(
            int empleadoId,
            int periodoId,
            int ejercicio,
            decimal diasProporcionales,
            decimal importeBruto,
            string observaciones)
        {
            AccesoDatos.EjecutarEnTransaccion(delegate (SqlConnection cn, SqlTransaction tx)
            {
                object conceptoObj = AccesoDatos.Escalar(cn, tx,
                    "SELECT TOP 1 ConceptoId FROM dbo.CatConcepto WHERE ClaveSAT = '002' AND TipoConcepto = 'P' AND Activo = 1");
                if (conceptoObj == null)
                    throw new ExcepcionDatos("No está configurado el concepto SAT 002 (Aguinaldo) en CatConcepto.");
                int conceptoAguinaldoId = Convert.ToInt32(conceptoObj);

                object ejercicioObj = AccesoDatos.Escalar(cn, tx,
                    "SELECT p.EjercicioId FROM dbo.ProcPeriodoNomina p WITH (UPDLOCK, HOLDLOCK) " +
                    "JOIN dbo.CatEjercicioFiscal e ON e.EjercicioId = p.EjercicioId " +
                    "JOIN dbo.CatEmpleado emp ON emp.EmpleadoId = @Emp AND emp.EmpresaId = p.EmpresaId " +
                    "WHERE p.PeriodoId = @Periodo AND p.Estatus IN ('CREADO','PRENOMINA') AND e.Anio = @Anio",
                    AccesoDatos.Parametro("@Periodo", periodoId), AccesoDatos.Parametro("@Emp", empleadoId),
                    AccesoDatos.Parametro("@Anio", ejercicio));
                if (ejercicioObj == null)
                    throw new ExcepcionDatos("El periodo no está abierto o no corresponde a la empresa y ejercicio del aguinaldo.");
                int ejercicioId = Convert.ToInt32(ejercicioObj);

                object existente = AccesoDatos.Escalar(cn, tx,
                    "SELECT AguinaldoId FROM dbo.ProcAguinaldo WITH (UPDLOCK, HOLDLOCK) " +
                    "WHERE EmpleadoId = @Emp AND EjercicioId = @Ejercicio",
                    AccesoDatos.Parametro("@Emp", empleadoId), AccesoDatos.Parametro("@Ejercicio", ejercicioId));
                DataTable incidencias = AccesoDatos.Consultar(cn, tx,
                    "SELECT i.IdIncidencia, i.IdPeriodo FROM dbo.ProcIncidencias i WITH (UPDLOCK, HOLDLOCK) " +
                    "JOIN dbo.ProcPeriodoNomina p ON p.PeriodoId = i.IdPeriodo " +
                    "WHERE i.IdEmpleado = @Emp AND p.EjercicioId = @Ejercicio AND i.IdConceptoSAT = @Concepto AND i.Estatus <> 'CANCELADA'",
                    AccesoDatos.Parametro("@Emp", empleadoId), AccesoDatos.Parametro("@Ejercicio", ejercicioId),
                    AccesoDatos.Parametro("@Concepto", conceptoAguinaldoId));
                if (incidencias.Rows.Count > 1 ||
                    (incidencias.Rows.Count == 1 && Fila.Obtener<int>(incidencias.Rows[0], "IdPeriodo") != periodoId) ||
                    (existente != null && incidencias.Rows.Count == 0))
                    throw new ExcepcionDatos("Ya existe un aguinaldo para este trabajador y ejercicio; revise su registro antes de enviarlo.");

                PeriodoDAL.AsignarSiPeriodoEspecial(cn, tx, periodoId, empleadoId);

                if (existente == null)
                    AccesoDatos.EjecutarComando(cn, tx,
                        "INSERT INTO dbo.ProcAguinaldo (EmpleadoId, EjercicioId, DiasProporcionales, MontoPagar) " +
                        "VALUES (@Emp, @Ejercicio, @Dias, @Importe)",
                        AccesoDatos.Parametro("@Emp", empleadoId), AccesoDatos.Parametro("@Ejercicio", ejercicioId),
                        AccesoDatos.ParametroDecimal("@Dias", diasProporcionales, 5, 2),
                        AccesoDatos.ParametroDecimal("@Importe", importeBruto, 18, 2));
                else
                    AccesoDatos.EjecutarComando(cn, tx,
                        "UPDATE dbo.ProcAguinaldo SET DiasProporcionales = @Dias, MontoPagar = @Importe WHERE AguinaldoId = @Id",
                        AccesoDatos.Parametro("@Id", Convert.ToInt32(existente)),
                        AccesoDatos.ParametroDecimal("@Dias", diasProporcionales, 5, 2),
                        AccesoDatos.ParametroDecimal("@Importe", importeBruto, 18, 2));

                string sql = incidencias.Rows.Count == 0
                    ? "INSERT INTO dbo.ProcIncidencias (IdPeriodo, IdEmpleado, IdConceptoSAT, CantidadOValor, ImporteCalculado, EsPermanente, Estatus, Observaciones) " +
                      "VALUES (@Periodo, @Emp, @Concepto, @Dias, @Importe, 0, 'ACTIVA', @Obs)"
                    : "UPDATE dbo.ProcIncidencias SET CantidadOValor = @Dias, ImporteCalculado = @Importe, Observaciones = @Obs " +
                      "WHERE IdIncidencia = @Id AND IdPeriodo = @Periodo AND IdEmpleado = @Emp AND IdConceptoSAT = @Concepto";
                AccesoDatos.EjecutarComando(cn, tx, sql,
                    AccesoDatos.Parametro("@Periodo", periodoId), AccesoDatos.Parametro("@Emp", empleadoId),
                    AccesoDatos.Parametro("@Concepto", conceptoAguinaldoId),
                    AccesoDatos.Parametro("@Id", incidencias.Rows.Count == 0 ? 0 : Fila.Obtener<int>(incidencias.Rows[0], "IdIncidencia")),
                    AccesoDatos.ParametroDecimal("@Dias", diasProporcionales, 18, 4),
                    AccesoDatos.ParametroDecimal("@Importe", importeBruto, 18, 2),
                    AccesoDatos.Parametro("@Obs", observaciones ?? "Aguinaldo anual"));
            });
        }
    }
}
