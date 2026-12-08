using NomiMex.Entidades.Catalogos;
using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Procesos;
using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace NomiMex.Datos
{
    /// <summary>Acceso a dbo.ProcPeriodoNomina, dbo.CatEjercicioFiscal y los festivos ligados a cada periodo (dbo.RelPeriodoDiaFestivo).</summary>
    public class PeriodoDAL
    {
        private const string SelectResumen =
            "SELECT pn.PeriodoId, pn.EmpresaId, emp.RazonSocial AS Empresa, pn.EjercicioId, ef.Anio, pn.PeriodicidadPagoId, " +
            "tp.Clave AS PeriodicidadClave, tp.Descripcion AS TipoPeriodo, " +
            "pn.NumeroPeriodo, pn.FechaInicio, pn.FechaFin, pn.FechaPago, pn.DiasPeriodo, pn.EsInicioMes, pn.EsFinMes, " +
            "pn.DiaDescanso, pn.CalculaSeptimoDia, pn.Estatus, " +
            "tot.TotalEmpleados, tot.SumaPercepciones, tot.SumaDeducciones, tot.SumaNeto, " +
            "(SELECT COUNT(1) FROM dbo.RelPeriodoDiaFestivo rf WHERE rf.PeriodoId = pn.PeriodoId) AS TotalFestivos " +
            "FROM dbo.ProcPeriodoNomina pn " +
            "INNER JOIN dbo.CatEmpresa emp ON emp.EmpresaId = pn.EmpresaId " +
            "INNER JOIN dbo.CatEjercicioFiscal ef ON ef.EjercicioId = pn.EjercicioId " +
            "INNER JOIN dbo.CatPeriodicidadPago tp ON tp.PeriodicidadPagoId = pn.PeriodicidadPagoId " +
            "OUTER APPLY (SELECT COUNT(*) AS TotalEmpleados, ISNULL(SUM(r.TotalPercepciones), 0) AS SumaPercepciones, " +
            "             ISNULL(SUM(r.TotalDeducciones), 0) AS SumaDeducciones, ISNULL(SUM(r.NetoPagar), 0) AS SumaNeto " +
            "             FROM dbo.DocReciboNomina r WHERE r.PeriodoId = pn.PeriodoId AND r.Estatus <> 'PRERECIBO') tot ";

        private const string EstatusAbiertos = "pn.Estatus IN ('CREADO','PRENOMINA') ";
        private const string ConsultaEjercicioBloqueado =
            "SELECT EjercicioId, Estatus FROM dbo.CatEjercicioFiscal WITH (UPDLOCK, HOLDLOCK) WHERE Anio = @Anio";
        private const string ConsultaAsignacionEspecial =
            "SELECT COUNT(1) FROM dbo.RelEmpresaPeriodicidad rep WITH (UPDLOCK, HOLDLOCK) " +
            "JOIN dbo.CatSatPeriodicidadPago pp ON pp.PeriodicidadPagoId = rep.PeriodicidadPagoId " +
            "WHERE rep.EmpresaId = @Empresa AND rep.PeriodicidadPagoId = @Tipo AND rep.Activo = 1 AND pp.Clave = '99'";
        private const string PeriodoSinCapturas =
            "p.Estatus = 'CREADO' AND p.IncidenciasInicializadas = 0 " +
            "AND NOT EXISTS (SELECT 1 FROM dbo.ProcIncidencias i WHERE i.IdPeriodo = p.PeriodoId) " +
            "AND NOT EXISTS (SELECT 1 FROM dbo.DocReciboNomina r WHERE r.PeriodoId = p.PeriodoId) " +
            "AND NOT EXISTS (SELECT 1 FROM dbo.ProcDiasSemanaPeriodo ds WHERE ds.PeriodoId = p.PeriodoId) " +
            "AND NOT EXISTS (SELECT 1 FROM dbo.RelEmpleadoConceptoExcluido x WHERE x.PeriodoId = p.PeriodoId) ";
        private const string AlcanceFestivos =
            "(@Empresa IS NULL OR p.EmpresaId = @Empresa) AND (@Ejercicio IS NULL OR p.EjercicioId = @Ejercicio) " +
            "AND (@Tipo IS NULL OR p.PeriodicidadPagoId = @Tipo) ";
        private const string EliminarFestivosSinCapturas =
            "DELETE rf FROM dbo.RelPeriodoDiaFestivo rf " +
            "JOIN dbo.ProcPeriodoNomina p WITH (UPDLOCK, HOLDLOCK) ON p.PeriodoId = rf.PeriodoId " +
            "WHERE " + AlcanceFestivos + "AND " + PeriodoSinCapturas;
        private const string InsertarFestivosSinCapturas =
            "INSERT dbo.RelPeriodoDiaFestivo (PeriodoId, DiaFestivoId) " +
            "SELECT p.PeriodoId, f.DiaFestivoId FROM dbo.ProcPeriodoNomina p WITH (UPDLOCK, HOLDLOCK) " +
            "JOIN dbo.CatDiaFestivo f ON f.Activo = 1 AND f.Fecha BETWEEN p.FechaInicio AND p.FechaFin " +
            "AND (f.EmpresaId IS NULL OR f.EmpresaId = p.EmpresaId) " +
            "WHERE " + AlcanceFestivos + "AND " + PeriodoSinCapturas;

        public List<PeriodoResumen> ListarPorEmpresa(int empresaId)
        {
            DataTable tabla = AccesoDatos.Consultar(
                SelectResumen + "WHERE pn.EmpresaId = @Empresa ORDER BY pn.FechaInicio DESC, pn.NumeroPeriodo DESC",
                AccesoDatos.Parametro("@Empresa", empresaId));
            return Mapear(tabla);
        }

        /// <summary>Periodos de un ejercicio fiscal para una empresa y periodicidad, con sus días festivos.</summary>
        public List<PeriodoResumen> ListarPorEmpresaTipo(int empresaId, int tipoPeriodoId, int anio)
        {
            DataTable tabla = AccesoDatos.Consultar(
                SelectResumen + "WHERE pn.EmpresaId = @Empresa AND pn.PeriodicidadPagoId = @Tipo AND ef.Anio = @Anio ORDER BY pn.NumeroPeriodo",
                AccesoDatos.Parametro("@Empresa", empresaId),
                AccesoDatos.Parametro("@Tipo", tipoPeriodoId),
                AccesoDatos.Parametro("@Anio", anio));
            List<PeriodoResumen> lista = Mapear(tabla);

            DataTable festivos = AccesoDatos.Consultar(
                "SELECT rf.PeriodoId, f.DiaFestivoId, f.EmpresaId, f.Fecha, f.Anio, f.Descripcion, f.Tipo, f.Activo " +
                "FROM dbo.RelPeriodoDiaFestivo rf " +
                "INNER JOIN dbo.CatDiaFestivo f ON f.DiaFestivoId = rf.DiaFestivoId " +
                "INNER JOIN dbo.ProcPeriodoNomina pn ON pn.PeriodoId = rf.PeriodoId " +
                "                INNER JOIN dbo.CatEjercicioFiscal ef ON ef.EjercicioId = pn.EjercicioId " +
                "WHERE pn.EmpresaId = @Empresa AND pn.PeriodicidadPagoId = @Tipo AND ef.Anio = @Anio ORDER BY f.Fecha",
                AccesoDatos.Parametro("@Empresa", empresaId),
                AccesoDatos.Parametro("@Tipo", tipoPeriodoId),
                AccesoDatos.Parametro("@Anio", anio));
            AsignarFestivos(lista, festivos);
            return lista;
        }

        public PeriodoResumen ObtenerPorId(int periodoId)
        {
            DataTable tabla = AccesoDatos.Consultar(SelectResumen + "WHERE pn.PeriodoId = @Id",
                AccesoDatos.Parametro("@Id", periodoId));
            if (tabla.Rows.Count == 0)
            {
                return null;
            }

            List<PeriodoResumen> lista = Mapear(tabla);
            DataTable festivos = AccesoDatos.Consultar(
                "SELECT rf.PeriodoId, f.DiaFestivoId, f.EmpresaId, f.Fecha, f.Anio, f.Descripcion, f.Tipo, f.Activo " +
                "FROM dbo.RelPeriodoDiaFestivo rf INNER JOIN dbo.CatDiaFestivo f ON f.DiaFestivoId = rf.DiaFestivoId " +
                "WHERE rf.PeriodoId = @Id ORDER BY f.Fecha",
                AccesoDatos.Parametro("@Id", periodoId));
            AsignarFestivos(lista, festivos);
            return lista[0];
        }

        /// <summary>Periodo cuyo rango de fechas contiene la fecha indicada (cualquier estatus).</summary>
        public int? ObtenerIdVigente(int empresaId, int tipoPeriodoId, DateTime fecha)
        {
            return IdPeriodo(
                "SELECT TOP 1 pn.PeriodoId FROM dbo.ProcPeriodoNomina pn " +
                "WHERE pn.EmpresaId = @Empresa AND pn.PeriodicidadPagoId = @Tipo AND @Fecha BETWEEN pn.FechaInicio AND pn.FechaFin " +
                "ORDER BY pn.FechaInicio DESC",
                empresaId, tipoPeriodoId, fecha);
        }

        /// <summary>Primer periodo abierto que inicia después de la fecha.</summary>
        public int? ObtenerIdSiguienteAbierto(int empresaId, int tipoPeriodoId, DateTime fecha)
        {
            return IdPeriodo(
                "SELECT TOP 1 pn.PeriodoId FROM dbo.ProcPeriodoNomina pn " +
                "WHERE pn.EmpresaId = @Empresa AND pn.PeriodicidadPagoId = @Tipo AND " + EstatusAbiertos + "AND pn.FechaInicio > @Fecha " +
                "ORDER BY pn.FechaInicio",
                empresaId, tipoPeriodoId, fecha);
        }

        /// <summary>Último periodo abierto (sin procesar) que terminó antes de la fecha.</summary>
        public int? ObtenerIdUltimoAbiertoAnterior(int empresaId, int tipoPeriodoId, DateTime fecha)
        {
            return IdPeriodo(
                "SELECT TOP 1 pn.PeriodoId FROM dbo.ProcPeriodoNomina pn " +
                "WHERE pn.EmpresaId = @Empresa AND pn.PeriodicidadPagoId = @Tipo AND " + EstatusAbiertos + "AND pn.FechaFin < @Fecha " +
                "ORDER BY pn.FechaFin DESC",
                empresaId, tipoPeriodoId, fecha);
        }

        /// <summary>
        /// Periodos abiertos anteriores a la fecha que quedaron sin procesar: los que preceden a un periodo ya procesado
        /// (en el primer uso del sistema, cuando aún no hay ninguno procesado, no se consideran pendientes).
        /// </summary>
        public int ContarAbiertosAnteriores(int empresaId, int tipoPeriodoId, DateTime fecha)
        {
            object r = AccesoDatos.Escalar(
                "SELECT COUNT(1) FROM dbo.ProcPeriodoNomina pn " +
                "WHERE pn.EmpresaId = @Empresa AND pn.PeriodicidadPagoId = @Tipo AND " + EstatusAbiertos + "AND pn.FechaFin < @Fecha " +
                "AND EXISTS (SELECT 1 FROM dbo.ProcPeriodoNomina x WHERE x.EmpresaId = pn.EmpresaId AND x.PeriodicidadPagoId = pn.PeriodicidadPagoId " +
                "            AND x.Estatus NOT IN ('CREADO','PRENOMINA','CANCELADO') AND x.FechaFin > pn.FechaFin)",
                AccesoDatos.Parametro("@Empresa", empresaId),
                AccesoDatos.Parametro("@Tipo", tipoPeriodoId),
                AccesoDatos.Parametro("@Fecha", fecha.Date));
            return Convert.ToInt32(r);
        }

        /// <summary>Fecha final del último periodo del ejercicio anterior; sirve de ancla para periodicidades catorcenales.</summary>
        public DateTime? ObtenerUltimaFechaFinEjercicio(int empresaId, int tipoPeriodoId, int anio)
        {
            object r = AccesoDatos.Escalar(
                "SELECT MAX(pn.FechaFin) FROM dbo.ProcPeriodoNomina pn " +
                "                INNER JOIN dbo.CatEjercicioFiscal ef ON ef.EjercicioId = pn.EjercicioId " +
                "WHERE pn.EmpresaId = @Empresa AND pn.PeriodicidadPagoId = @Tipo AND ef.Anio = @Anio",
                AccesoDatos.Parametro("@Empresa", empresaId),
                AccesoDatos.Parametro("@Tipo", tipoPeriodoId),
                AccesoDatos.Parametro("@Anio", anio));
            return r == null ? (DateTime?)null : Convert.ToDateTime(r);
        }

        /// <summary>Pasa el periodo de CREADO a PRENOMINA cuando comienza la captura de incidencias.</summary>
        public void MarcarPrenomina(int periodoId)
        {
            AccesoDatos.EjecutarComando(
                "UPDATE dbo.ProcPeriodoNomina SET Estatus = 'PRENOMINA' WHERE PeriodoId = @Id AND Estatus = 'CREADO'",
                AccesoDatos.Parametro("@Id", periodoId));
        }

        /// <summary>
        /// Guarda el calendario anual generado en una sola transacción: crea el ejercicio si no existe, inserta los periodos
        /// nuevos y actualiza y vincula festivos solo en periodos creados sin capturas ni recibos.
        /// </summary>
        public ResultadoGeneracionPeriodos GuardarCalendario(int empresaId, int tipoPeriodoId, int anio, IList<ProcPeriodoNomina> periodos)
        {
            return AccesoDatos.EjecutarEnTransaccion<ResultadoGeneracionPeriodos>(delegate (SqlConnection cn, SqlTransaction tx)
            {
                DataTable ejercicio = AccesoDatos.Consultar(cn, tx,
                    ConsultaEjercicioBloqueado,
                    AccesoDatos.Parametro("@Anio", anio));

                int ejercicioId;
                if (ejercicio.Rows.Count == 0)
                {
                    ejercicioId = Convert.ToInt32(AccesoDatos.Escalar(cn, tx,
                        "INSERT INTO dbo.CatEjercicioFiscal (Anio, Estatus) VALUES (@Anio, 'ABIERTO'); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                        AccesoDatos.Parametro("@Anio", anio)));
                }
                else
                {
                    if (Fila.Obtener<string>(ejercicio.Rows[0], "Estatus") != "ABIERTO")
                    {
                        throw new ExcepcionDatos("El ejercicio fiscal " + anio + " está cerrado.", 0, true, null);
                    }
                    ejercicioId = Fila.Obtener<int>(ejercicio.Rows[0], "EjercicioId");
                }

                ResultadoGeneracionPeriodos resultado = new ResultadoGeneracionPeriodos { Anio = anio, TotalPeriodos = periodos.Count };
                foreach (ProcPeriodoNomina p in periodos)
                {
                    DataTable existente = AccesoDatos.Consultar(cn, tx,
                        "SELECT p.PeriodoId, CASE WHEN " + PeriodoSinCapturas + "THEN 1 ELSE 0 END AS SePuedeActualizar " +
                        "FROM dbo.ProcPeriodoNomina p WITH (UPDLOCK, HOLDLOCK) " +
                        "WHERE p.EmpresaId = @Empresa AND p.EjercicioId = @Ejercicio AND p.PeriodicidadPagoId = @Tipo AND p.NumeroPeriodo = @Numero",
                        AccesoDatos.Parametro("@Empresa", empresaId),
                        AccesoDatos.Parametro("@Ejercicio", ejercicioId),
                        AccesoDatos.Parametro("@Tipo", tipoPeriodoId),
                        AccesoDatos.Parametro("@Numero", p.NumeroPeriodo));

                    if (existente.Rows.Count == 0)
                    {
                        AccesoDatos.EjecutarComando(cn, tx,
                            "INSERT INTO dbo.ProcPeriodoNomina (EmpresaId, EjercicioId, PeriodicidadPagoId, NumeroPeriodo, " +
                            "FechaInicio, FechaFin, FechaPago, DiasPeriodo, EsInicioMes, EsFinMes, DiaDescanso, CalculaSeptimoDia, Estatus) " +
                            "VALUES (@Empresa, @Ejercicio, @Tipo, @Numero, @Inicio, @Fin, @Pago, @Dias, @IniciaMes, @FinMes, @Descanso, @Septimo, 'CREADO')",
                            ParametrosPeriodo(empresaId, ejercicioId, tipoPeriodoId, p));
                        resultado.Creados++;
                    }
                    else if (Fila.Obtener<int>(existente.Rows[0], "SePuedeActualizar") == 1)
                    {
                        AccesoDatos.EjecutarComando(cn, tx,
                            "UPDATE dbo.ProcPeriodoNomina SET FechaInicio = @Inicio, FechaFin = @Fin, FechaPago = @Pago, DiasPeriodo = @Dias, " +
                            "EsInicioMes = @IniciaMes, EsFinMes = @FinMes, DiaDescanso = @Descanso, CalculaSeptimoDia = @Septimo " +
                            "WHERE EmpresaId = @Empresa AND EjercicioId = @Ejercicio AND PeriodicidadPagoId = @Tipo AND NumeroPeriodo = @Numero",
                            ParametrosPeriodo(empresaId, ejercicioId, tipoPeriodoId, p));
                        resultado.Actualizados++;
                    }
                    else
                    {
                        resultado.Omitidos++;
                    }
                }

                VincularFestivosSinCapturas(cn, tx, empresaId, ejercicioId, tipoPeriodoId);

                resultado.FestivosVinculados = Convert.ToInt32(AccesoDatos.Escalar(cn, tx,
                    "SELECT COUNT(1) FROM dbo.RelPeriodoDiaFestivo rf INNER JOIN dbo.ProcPeriodoNomina pn ON pn.PeriodoId = rf.PeriodoId " +
                    "WHERE pn.EmpresaId = @Empresa AND pn.EjercicioId = @Ejercicio AND pn.PeriodicidadPagoId = @Tipo",
                    AccesoDatos.Parametro("@Empresa", empresaId),
                    AccesoDatos.Parametro("@Ejercicio", ejercicioId),
                    AccesoDatos.Parametro("@Tipo", tipoPeriodoId)));
                return resultado;
            });
        }

        internal static void VincularFestivosSinCapturas(SqlConnection cn, SqlTransaction tx, int? empresaId, int? ejercicioId, int? tipoPeriodoId)
        {
            AccesoDatos.EjecutarComando(cn, tx,
                EliminarFestivosSinCapturas,
                AccesoDatos.ParametroEntero("@Empresa", empresaId), AccesoDatos.ParametroEntero("@Ejercicio", ejercicioId),
                AccesoDatos.ParametroEntero("@Tipo", tipoPeriodoId));
            AccesoDatos.EjecutarComando(cn, tx,
                InsertarFestivosSinCapturas,
                AccesoDatos.ParametroEntero("@Empresa", empresaId), AccesoDatos.ParametroEntero("@Ejercicio", ejercicioId),
                AccesoDatos.ParametroEntero("@Tipo", tipoPeriodoId));
        }

        private static SqlParameter[] ParametrosPeriodo(int empresaId, int ejercicioId, int tipoPeriodoId, ProcPeriodoNomina p)
        {
            return new[]
            {
                AccesoDatos.Parametro("@Empresa", empresaId),
                AccesoDatos.Parametro("@Ejercicio", ejercicioId),
                AccesoDatos.Parametro("@Tipo", tipoPeriodoId),
                AccesoDatos.Parametro("@Numero", p.NumeroPeriodo),
                AccesoDatos.Parametro("@Inicio", p.FechaInicio.Date),
                AccesoDatos.Parametro("@Fin", p.FechaFin.Date),
                AccesoDatos.Parametro("@Pago", p.FechaPago.Date),
                AccesoDatos.ParametroDecimal("@Dias", p.DiasPeriodo, 5, 2),
                AccesoDatos.Parametro("@IniciaMes", p.EsInicioMes),
                AccesoDatos.Parametro("@FinMes", p.EsFinMes),
                AccesoDatos.Parametro("@Descanso", p.DiaDescanso.HasValue ? (object)p.DiaDescanso.Value : null),
                AccesoDatos.Parametro("@Septimo", p.CalculaSeptimoDia)
            };
        }

        private static int? IdPeriodo(string sql, int empresaId, int tipoPeriodoId, DateTime fecha)
        {
            object r = AccesoDatos.Escalar(sql,
                AccesoDatos.Parametro("@Empresa", empresaId),
                AccesoDatos.Parametro("@Tipo", tipoPeriodoId),
                AccesoDatos.Parametro("@Fecha", fecha.Date));
            return r == null ? (int?)null : Convert.ToInt32(r);
        }

        private static List<PeriodoResumen> Mapear(DataTable tabla)
        {
            List<PeriodoResumen> lista = new List<PeriodoResumen>();
            foreach (DataRow fila in tabla.Rows)
            {
                lista.Add(new PeriodoResumen
                {
                    PeriodoId = Fila.Obtener<int>(fila, "PeriodoId"),
                    EmpresaId = Fila.Obtener<int>(fila, "EmpresaId"),
                    Empresa = Fila.Obtener<string>(fila, "Empresa"),
                    EjercicioId = Fila.Obtener<int>(fila, "EjercicioId"),
                    Anio = Fila.Obtener<int>(fila, "Anio"),
                    PeriodicidadPagoId = Fila.Obtener<int>(fila, "PeriodicidadPagoId"),
                    PeriodicidadClave = Fila.Obtener<string>(fila, "PeriodicidadClave"),
                    TipoPeriodo = Fila.Obtener<string>(fila, "TipoPeriodo"),
                    NumeroPeriodo = Fila.Obtener<int>(fila, "NumeroPeriodo"),
                    FechaInicio = Fila.Obtener<DateTime>(fila, "FechaInicio"),
                    FechaFin = Fila.Obtener<DateTime>(fila, "FechaFin"),
                    FechaPago = Fila.Obtener<DateTime>(fila, "FechaPago"),
                    DiasPeriodo = Fila.Obtener<decimal>(fila, "DiasPeriodo"),
                    EsInicioMes = Fila.Obtener<bool>(fila, "EsInicioMes"),
                    EsFinMes = Fila.Obtener<bool>(fila, "EsFinMes"),
                    DiaDescanso = Fila.Obtener<byte?>(fila, "DiaDescanso"),
                    CalculaSeptimoDia = Fila.Obtener<bool>(fila, "CalculaSeptimoDia"),
                    Estatus = Fila.Obtener<string>(fila, "Estatus"),
                    TotalEmpleados = Fila.Obtener<int>(fila, "TotalEmpleados"),
                    SumaPercepciones = Fila.Obtener<decimal>(fila, "SumaPercepciones"),
                    SumaDeducciones = Fila.Obtener<decimal>(fila, "SumaDeducciones"),
                    SumaNetoPagar = Fila.Obtener<decimal>(fila, "SumaNeto"),
                    TotalFestivos = Fila.Obtener<int>(fila, "TotalFestivos")
                });
            }
            return lista;
        }

        private static void AsignarFestivos(List<PeriodoResumen> periodos, DataTable festivos)
        {
            Dictionary<int, PeriodoResumen> porId = new Dictionary<int, PeriodoResumen>();
            foreach (PeriodoResumen p in periodos)
            {
                porId[p.PeriodoId] = p;
            }

            foreach (DataRow fila in festivos.Rows)
            {
                PeriodoResumen periodo;
                if (porId.TryGetValue(Fila.Obtener<int>(fila, "PeriodoId"), out periodo))
                {
                    periodo.Festivos.Add(new CatDiaFestivo
                    {
                        DiaFestivoId = Fila.Obtener<int>(fila, "DiaFestivoId"),
                        EmpresaId = Fila.Obtener<int?>(fila, "EmpresaId"),
                        Fecha = Fila.Obtener<DateTime>(fila, "Fecha"),
                        Anio = Fila.Obtener<int>(fila, "Anio"),
                        Descripcion = Fila.Obtener<string>(fila, "Descripcion"),
                        Tipo = Fila.Obtener<string>(fila, "Tipo"),
                        Activo = Fila.Obtener<bool>(fila, "Activo")
                    });
                }
            }
        }


        public int ObtenerEjercicioIdPorAnio(int anio)
        {
            object r = AccesoDatos.Escalar(
                "SELECT TOP (1) EjercicioId FROM dbo.CatEjercicioFiscal WHERE Anio = @Anio",
                AccesoDatos.Parametro("@Anio", anio));

            if (r == null)
            {
                throw new ExcepcionDatos("No existe el ejercicio fiscal " + anio + " en CatEjercicioFiscal.", 0, true, null);
            }

            return Convert.ToInt32(r);
        }

        /// <summary>Id de la periodicidad SAT 99, la de los periodos especiales o extraordinarios.</summary>
        public int ObtenerPeriodicidadEspecialId()
        {
            object r = AccesoDatos.Escalar("SELECT TOP (1) PeriodicidadPagoId FROM dbo.CatSatPeriodicidadPago WHERE Clave = N'99'");
            if (r == null || r == DBNull.Value)
            {
                throw new ExcepcionDatos("El catálogo de periodicidades no tiene la clave 99 (Otra periodicidad).", 0, true, null);
            }
            return Convert.ToInt32(r);
        }

        public int ObtenerSiguienteNumeroPeriodo99(int empresaId, int ejercicioId)
        {
            object r = AccesoDatos.Escalar(
                "SELECT ISNULL(MAX(pn.NumeroPeriodo), 0) + 1 " +
                "FROM dbo.ProcPeriodoNomina pn " +
                "INNER JOIN dbo.CatSatPeriodicidadPago per ON per.PeriodicidadPagoId = pn.PeriodicidadPagoId " +
                "WHERE pn.EmpresaId = @Empresa AND pn.EjercicioId = @Ejercicio AND per.Clave = '99'",
                AccesoDatos.Parametro("@Empresa", empresaId),
                AccesoDatos.Parametro("@Ejercicio", ejercicioId));

            return r == null ? 1 : Convert.ToInt32(r);
        }

        public int CrearPeriodoEspecial(
            int empresaId,
            int periodicidadPagoId,
            int anio,
            int numeroPeriodo,
            DateTime fechaInicio,
            DateTime fechaFin,
            DateTime fechaPago,
            decimal diasPeriodo,
            byte? diaDescanso,
            bool calculaSeptimoDia)
        {
            return AccesoDatos.EjecutarEnTransaccion<int>(delegate (SqlConnection cn, SqlTransaction tx)
            {
                DataTable ejercicio = AccesoDatos.Consultar(cn, tx,
                    ConsultaEjercicioBloqueado,
                    AccesoDatos.Parametro("@Anio", anio));
                if (ejercicio.Rows.Count == 0)
                {
                    throw new ExcepcionDatos("No existe el ejercicio fiscal " + anio + ".", 0, true, null);
                }
                if (Fila.Obtener<string>(ejercicio.Rows[0], "Estatus") != "ABIERTO")
                {
                    throw new ExcepcionDatos("El ejercicio fiscal " + anio + " está cerrado.", 0, true, null);
                }

                int asignada = Convert.ToInt32(AccesoDatos.Escalar(cn, tx, ConsultaAsignacionEspecial,
                    AccesoDatos.Parametro("@Empresa", empresaId),
                    AccesoDatos.Parametro("@Tipo", periodicidadPagoId)));
                if (asignada != 1)
                {
                    throw new ExcepcionDatos("La periodicidad SAT 99 ya no está activa o asignada a la empresa.", 0, true, null);
                }

                int ejercicioId = Fila.Obtener<int>(ejercicio.Rows[0], "EjercicioId");

                object objExiste = AccesoDatos.Escalar(
                    cn, tx,
                    "SELECT COUNT(1) FROM dbo.ProcPeriodoNomina " +
                    "WHERE EmpresaId = @Empresa AND EjercicioId = @Ejercicio AND PeriodicidadPagoId = @Tipo AND NumeroPeriodo = @Numero",
                    AccesoDatos.Parametro("@Empresa", empresaId),
                    AccesoDatos.Parametro("@Ejercicio", ejercicioId),
                    AccesoDatos.Parametro("@Tipo", periodicidadPagoId),
                    AccesoDatos.Parametro("@Numero", numeroPeriodo));

                if (Convert.ToInt32(objExiste) > 0)
                {
                    throw new ExcepcionDatos(
                        "Ya existe el periodo #" + numeroPeriodo + " para la periodicidad seleccionada en el ejercicio " + anio + ".",
                        0, true, null);
                }

                bool esInicioMes = fechaInicio.Day == 1 || fechaInicio.Month != fechaFin.Month;
                bool esFinMes = fechaFin.Day == DateTime.DaysInMonth(fechaFin.Year, fechaFin.Month) || fechaInicio.Month != fechaFin.Month;

                string sqlInsert =
                                 "INSERT INTO dbo.ProcPeriodoNomina " +
                                 "(EmpresaId, EjercicioId, PeriodicidadPagoId, NumeroPeriodo, FechaInicio, FechaFin, FechaPago, " +
                                 "FechaFinalPago, DiasPeriodo, EsInicioMes, EsFinMes, DiaDescanso, CalculaSeptimoDia, Estatus) " +
                                 "VALUES (@Empresa, @Ejercicio, @Tipo, @Numero, @Inicio, @Fin, @Pago, " +
                                 "@Pago, @Dias, @IniciaMes, @FinMes, @Descanso, @Septimo, 'CREADO'); " +
                                 "SELECT CAST(SCOPE_IDENTITY() AS INT);";

                object nuevoId = AccesoDatos.Escalar(
                    cn, tx, sqlInsert,
                    AccesoDatos.Parametro("@Empresa", empresaId),
                    AccesoDatos.Parametro("@Ejercicio", ejercicioId),
                    AccesoDatos.Parametro("@Tipo", periodicidadPagoId),
                    AccesoDatos.Parametro("@Numero", numeroPeriodo),
                    AccesoDatos.Parametro("@Inicio", fechaInicio.Date),
                    AccesoDatos.Parametro("@Fin", fechaFin.Date),
                    AccesoDatos.Parametro("@Pago", fechaPago.Date),
                    AccesoDatos.ParametroDecimal("@Dias", diasPeriodo, 5, 2),
                    AccesoDatos.Parametro("@IniciaMes", esInicioMes),
                    AccesoDatos.Parametro("@FinMes", esFinMes),
                    AccesoDatos.Parametro("@Descanso", diaDescanso.HasValue ? (object)diaDescanso.Value : null),
                    AccesoDatos.Parametro("@Septimo", calculaSeptimoDia));

                VincularFestivosSinCapturas(cn, tx, empresaId, ejercicioId, periodicidadPagoId);
                return Convert.ToInt32(nuevoId);
            });
        }


        public DataTable ListarEmpleadosParaPeriodoEspecial(int empresaId, int periodoId)
        {
            return AccesoDatos.Consultar(
                "SELECT e.EmpleadoId, e.NumeroEmpleado, " +
                "       LTRIM(RTRIM(e.ApellidoPaterno + ' ' + ISNULL(e.ApellidoMaterno, '') + ' ' + e.Nombres)) AS NombreCompleto, " +
                "       ISNULL(p.Descripcion, '') AS Puesto, " +
                "       CASE WHEN contrato.TipoRegimenId=6 THEN COALESCE(contrato.RemuneracionDiaria, imss.SalarioDiario, 0) " +
                "            ELSE ISNULL(imss.SalarioDiario, 0) END AS SalarioDiario, " +
                "       CASE WHEN EXISTS (SELECT 1 FROM dbo.DocReciboNomina r WHERE r.PeriodoId = @PeriodoId AND r.EmpleadoId = e.EmpleadoId AND r.Estatus <> 'CANCELADO') " +
                "            THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END AS YaAsignado " +
                "FROM dbo.CatEmpleado e " +
                "OUTER APPLY (SELECT TOP 1 c.PuestoId, c.TipoRegimenId, c.RemuneracionDiaria FROM dbo.DocContratoEmpleado c " +
                "             WHERE c.EmpleadoId=e.EmpleadoId AND c.Activo=1 ORDER BY c.FechaInicio DESC, c.EmpleadoContratoId DESC) contrato " +
                "LEFT JOIN dbo.CatPuesto p ON p.PuestoId = contrato.PuestoId " +
                "LEFT JOIN dbo.CatEmpleadoDatosIMSS imss ON imss.EmpleadoId = e.EmpleadoId " +
                "WHERE e.EmpresaId = @EmpresaId AND e.Estatus = 'ACTIVO' " +
                "ORDER BY e.NumeroEmpleado, e.ApellidoPaterno, e.Nombres",
                AccesoDatos.Parametro("@EmpresaId", empresaId),
                AccesoDatos.Parametro("@PeriodoId", periodoId));
        }

        /// <summary>
        /// Solo se asigna a quien la nómina podrá calcular: activo, de la empresa del periodo, con datos salariales para su
        /// régimen y ya ingresado a la fecha final. Así un trabajador asignado siempre aparece en la prenómina.
        /// </summary>
        private static void ExigirEmpleadoAsignable(SqlConnection cn, SqlTransaction tx, int periodoId, int empleadoId)
        {
            DataTable t = AccesoDatos.Consultar(
                cn, tx,
                "SELECT LTRIM(RTRIM(e.ApellidoPaterno + ' ' + ISNULL(e.ApellidoMaterno, '') + ' ' + e.Nombres)) AS Nombre, e.Estatus, " +
                "       CASE WHEN e.EmpresaId = pn.EmpresaId THEN 1 ELSE 0 END AS MismaEmpresa, " +
                "       CASE WHEN e.FechaIngreso <= pn.FechaFin THEN 1 ELSE 0 END AS YaIngreso, " +
                "       CASE WHEN d.EmpleadoId IS NULL THEN 0 ELSE 1 END AS TieneIMSS, " +
                "       contrato.TipoRegimenId, contrato.RemuneracionDiaria " +
                "FROM dbo.ProcPeriodoNomina pn " +
                "INNER JOIN dbo.CatEmpleado e ON e.EmpleadoId = @EmpleadoId " +
                "LEFT JOIN dbo.CatEmpleadoDatosIMSS d ON d.EmpleadoId = e.EmpleadoId " +
                "OUTER APPLY (SELECT TOP 1 c.TipoRegimenId, c.RemuneracionDiaria FROM dbo.DocContratoEmpleado c " +
                "             WHERE c.EmpleadoId=e.EmpleadoId AND c.Activo=1 ORDER BY c.FechaInicio DESC, c.EmpleadoContratoId DESC) contrato " +
                "WHERE pn.PeriodoId = @PeriodoId",
                AccesoDatos.Parametro("@PeriodoId", periodoId),
                AccesoDatos.Parametro("@EmpleadoId", empleadoId));

            if (t.Rows.Count == 0 || Fila.Obtener<int>(t.Rows[0], "MismaEmpresa") == 0)
            {
                throw new ExcepcionDatos("Uno de los empleados seleccionados no pertenece a la empresa del periodo.", 0, true, null);
            }

            string nombre = Fila.Obtener<string>(t.Rows[0], "Nombre");
            if (Fila.Obtener<string>(t.Rows[0], "Estatus") != EstatusEmpleado.Activo)
            {
                throw new ExcepcionDatos("No se puede asignar a " + nombre + ": el empleado no está activo.", 0, true, null);
            }
            bool tieneDatosCalculo = Fila.Obtener<int>(t.Rows[0], "TieneIMSS") == 1 ||
                (Fila.Obtener<int?>(t.Rows[0], "TipoRegimenId") == TipoRegimenSat.AsimiladoSociedadCivilId &&
                 Fila.Obtener<decimal?>(t.Rows[0], "RemuneracionDiaria") > 0m);
            if (!tieneDatosCalculo)
            {
                throw new ExcepcionDatos("No se puede asignar a " + nombre + ": capture los datos salariales requeridos para su régimen " +
                                         "en el catálogo de empleados.", 0, true, null);
            }
            if (Fila.Obtener<int>(t.Rows[0], "YaIngreso") == 0)
            {
                throw new ExcepcionDatos("No se puede asignar a " + nombre + ": su fecha de ingreso es posterior al fin del periodo.", 0, true, null);
            }
        }

        /// <summary>
        /// Asigna al trabajador al periodo especial con un recibo provisional en ceros (no paga días de sueldo: solo lo que
        /// después se capture). Devuelve false si ya estaba asignado.
        /// </summary>
        private static bool AsignarEmpleado(SqlConnection cn, SqlTransaction tx, int periodoId, int empleadoId)
        {
            object existe = AccesoDatos.Escalar(
                cn, tx,
                "SELECT COUNT(1) FROM dbo.DocReciboNomina WHERE PeriodoId = @PeriodoId AND EmpleadoId = @EmpleadoId AND Estatus <> 'CANCELADO'",
                AccesoDatos.Parametro("@PeriodoId", periodoId),
                AccesoDatos.Parametro("@EmpleadoId", empleadoId));
            if (Convert.ToInt32(existe) > 0)
            {
                return false;
            }

            ExigirEmpleadoAsignable(cn, tx, periodoId, empleadoId);

            AccesoDatos.EjecutarComando(
                cn, tx,
                "INSERT INTO dbo.DocReciboNomina " +
                "(PeriodoId, EmpleadoId, TipoNomina, SnapshotDiasPagados, SnapshotSalarioDiario, SnapshotSBC, " +
                " TotalPercepciones, TotalGravado, TotalExento, TotalOtrosPagos, TotalDeducciones, NetoPagar, Estatus) " +
                "SELECT @PeriodoId, e.EmpleadoId, 'E', 0, " +
                "CASE WHEN c.TipoRegimenId=6 THEN COALESCE(c.RemuneracionDiaria, d.SalarioDiario, 0) ELSE ISNULL(d.SalarioDiario, 0) END, " +
                "COALESCE(d.SBC, c.SalarioBaseCotizacion, 0), 0, 0, 0, 0, 0, 0, 'PRERECIBO' " +
                "FROM dbo.CatEmpleado e LEFT JOIN dbo.CatEmpleadoDatosIMSS d ON d.EmpleadoId=e.EmpleadoId " +
                "OUTER APPLY (SELECT TOP 1 c.TipoRegimenId, c.RemuneracionDiaria, c.SalarioBaseCotizacion FROM dbo.DocContratoEmpleado c " +
                "             WHERE c.EmpleadoId=e.EmpleadoId AND c.Activo=1 ORDER BY c.FechaInicio DESC, c.EmpleadoContratoId DESC) c " +
                "WHERE e.EmpleadoId = @EmpleadoId",
                AccesoDatos.Parametro("@PeriodoId", periodoId),
                AccesoDatos.Parametro("@EmpleadoId", empleadoId));
            return true;
        }

        private static void MarcarPrenominaSiCreado(SqlConnection cn, SqlTransaction tx, int periodoId)
        {
            AccesoDatos.EjecutarComando(
                cn, tx,
                "UPDATE dbo.ProcPeriodoNomina SET Estatus = 'PRENOMINA' WHERE PeriodoId = @PeriodoId AND Estatus = 'CREADO'",
                AccesoDatos.Parametro("@PeriodoId", periodoId));
        }

        /// <summary>
        /// Para los módulos que envían un concepto a un periodo (vacaciones, aguinaldo): si el periodo es especial (SAT 99) y
        /// el trabajador aún no está asignado, lo asigna en la misma transacción para que el concepto sí se pague. En un
        /// periodo ordinario no hace nada.
        /// </summary>
        internal static void AsignarSiPeriodoEspecial(SqlConnection cn, SqlTransaction tx, int periodoId, int empleadoId)
        {
            DataTable t = AccesoDatos.Consultar(
                cn, tx,
                "SELECT pn.Estatus, pp.Clave FROM dbo.ProcPeriodoNomina pn WITH (UPDLOCK, HOLDLOCK) " +
                "INNER JOIN dbo.CatSatPeriodicidadPago pp ON pp.PeriodicidadPagoId = pn.PeriodicidadPagoId " +
                "WHERE pn.PeriodoId = @PeriodoId",
                AccesoDatos.Parametro("@PeriodoId", periodoId));
            if (t.Rows.Count == 0 || Fila.Obtener<string>(t.Rows[0], "Clave") != ClavePeriodicidad.Otra)
            {
                return;
            }

            string estatus = Fila.Obtener<string>(t.Rows[0], "Estatus");
            if (estatus != EstatusPeriodo.Creado && estatus != EstatusPeriodo.Prenomina)
            {
                throw new ExcepcionDatos("El periodo especial ya no está abierto: no admite más conceptos ni trabajadores.", 0, true, null);
            }
            if (AsignarEmpleado(cn, tx, periodoId, empleadoId))
            {
                MarcarPrenominaSiCreado(cn, tx, periodoId);
            }
        }

        public int AsignarEmpleadosAPeriodoEspecial(int periodoId, int empresaId, IList<int> empleadoIds)
        {
            return AccesoDatos.EjecutarEnTransaccion<int>(delegate (SqlConnection cn, SqlTransaction tx)
            {
                DataTable dtPeriodo = AccesoDatos.Consultar(
                    cn, tx,
                    "SELECT p.PeriodoId, p.Estatus, pp.Clave FROM dbo.ProcPeriodoNomina p WITH (UPDLOCK, HOLDLOCK) " +
                    "JOIN dbo.CatSatPeriodicidadPago pp ON pp.PeriodicidadPagoId = p.PeriodicidadPagoId " +
                    "WHERE p.PeriodoId = @PeriodoId AND p.EmpresaId = @Empresa",
                    AccesoDatos.Parametro("@PeriodoId", periodoId), AccesoDatos.Parametro("@Empresa", empresaId));

                if (dtPeriodo.Rows.Count == 0)
                {
                    throw new ExcepcionDatos("El periodo no existe o no pertenece a la empresa seleccionada.", 0, true, null);
                }

                if (Fila.Obtener<string>(dtPeriodo.Rows[0], "Clave") != ClavePeriodicidad.Otra)
                    throw new ExcepcionDatos("Solo se pueden asignar empleados a periodos especiales.", 0, true, null);
                string estatusPeriodo = Fila.Obtener<string>(dtPeriodo.Rows[0], "Estatus");
                if (estatusPeriodo != EstatusPeriodo.Creado && estatusPeriodo != EstatusPeriodo.Prenomina)
                {
                    throw new ExcepcionDatos("Solo se pueden agregar empleados a periodos abiertos (CREADO o PRENOMINA).", 0, true, null);
                }

                int agregados = 0;
                foreach (int empleadoId in empleadoIds)
                {
                    if (empleadoId > 0 && AsignarEmpleado(cn, tx, periodoId, empleadoId))
                    {
                        agregados++;
                    }
                }

                if (agregados > 0 && estatusPeriodo == EstatusPeriodo.Creado)
                {
                    MarcarPrenominaSiCreado(cn, tx, periodoId);
                }

                return agregados;
            });
        }



    }
}
