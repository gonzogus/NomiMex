using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace NomiMex.Datos
{
    /// <summary>
    /// Prestaciones anuales de la empresa: reparto de PTU (dbo.ProcBasePTU, dbo.ProcPTU) y ajuste anual de ISR
    /// (dbo.ProcAjusteAnualISR, con los acumulados de dbo.ProcAcumuladoMensual). El pago se registra como incidencia del
    /// periodo de nómina destino (ProcIncidencias) con observaciones que empiezan con
    /// <see cref="ConceptoIncidenciaDAL.PrefijoPtu"/> o <see cref="ConceptoIncidenciaDAL.PrefijoAjusteAnual"/> y el año.
    /// </summary>
    public class PrestacionesAnualesDAL
    {
        private const string NombreEmpleado = "CONCAT(e.ApellidoPaterno, ' ', ISNULL(e.ApellidoMaterno + ' ', ''), e.Nombres)";

        // Baja que terminó la relación laboral vigente: la de DocEmpleadoBaja o, si no se registró, el fin del último contrato
        private const string BajaEmpleado =
            "OUTER APPLY (SELECT COALESCE((SELECT MAX(x.FechaBaja) FROM dbo.DocEmpleadoBaja x WHERE x.EmpleadoId = e.EmpleadoId AND x.FechaBaja >= e.FechaIngreso), " +
            "             CASE WHEN e.Estatus = 'BAJA' THEN (SELECT MAX(ct.FechaFin) FROM dbo.DocContratoEmpleado ct WHERE ct.EmpleadoId = e.EmpleadoId) END) AS FechaBaja) b ";

        // Periodo (no cancelado) donde está la incidencia que pagó la prestación; @Tipos y @Claves acotan el concepto
        private static string PeriodoEnvio(string condicionConcepto)
        {
            return "OUTER APPLY (SELECT TOP (1) CONCAT(tp.Descripcion, ' #', p.NumeroPeriodo, ' (pago ', CONVERT(VARCHAR(10), p.FechaPago, 103), ')') AS Periodo, " +
                   "             CASE WHEN p.Estatus IN ('CREADO','PRENOMINA') THEN 1 ELSE 0 END AS Abierto " +
                   "             FROM dbo.ProcIncidencias i INNER JOIN dbo.CatConcepto c ON c.ConceptoId = i.IdConceptoSAT " +
                   "             INNER JOIN dbo.ProcPeriodoNomina p ON p.PeriodoId = i.IdPeriodo " +
                   "             INNER JOIN dbo.CatSatPeriodicidadPago tp ON tp.PeriodicidadPagoId = p.PeriodicidadPagoId " +
                   "             WHERE i.IdEmpleado = e.EmpleadoId AND i.Estatus <> 'CANCELADA' AND p.Estatus <> 'CANCELADO' " +
                   "               AND " + condicionConcepto + " AND i.Observaciones LIKE @Prefijo + N'%' " +
                   "             ORDER BY i.IdIncidencia DESC) env ";
        }

        private const string ConceptoPtu = "c.TipoConcepto = 'P' AND c.ClaveSAT = '003'";
        private const string ConceptosAjuste = "((c.TipoConcepto = 'D' AND c.ClaveSAT = '101') OR (c.TipoConcepto = 'O' AND c.ClaveSAT = '004'))";

        public static string PrefijoPtu(int anio)
        {
            return ConceptoIncidenciaDAL.PrefijoPtu + anio;
        }

        public static string PrefijoAjuste(int anio)
        {
            return ConceptoIncidenciaDAL.PrefijoAjusteAnual + anio;
        }

        #region PTU

        /// <summary>Trabajadores de la empresa con relación laboral en el ejercicio, con su base y reparto guardados.</summary>
        public List<FilaPtu> ListarPtu(int empresaId, int anio)
        {
            DataTable t = AccesoDatos.Consultar(
                "DECLARE @Ini DATE = DATEFROMPARTS(@Anio, 1, 1), @Fin DATE = DATEFROMPARTS(@Anio, 12, 31); " +
                "DECLARE @Ej INT = (SELECT EjercicioId FROM dbo.CatEjercicioFiscal WHERE Anio = @Anio); " +
                "SELECT e.EmpleadoId, e.NumeroEmpleado, " + NombreEmpleado + " AS Nombre, e.FechaIngreso, b.FechaBaja, " +
                "  COALESCE(h.SalarioDiario, imss.SalarioDiario, 0) AS SalarioDiario, ISNULL(f.Faltas, 0) AS Faltas, ISNULL(pr.Promedio, 0) AS Promedio, " +
                "  bp.DiasComputables, bp.SalarioBaseReparto, bp.TopeIndividual, bp.Elegible, bp.Validado, bp.Justificacion, " +
                "  ptu.MontoPorDias, ptu.MontoPorSalario, ptu.MontoTotal, ptu.MontoExento, ptu.MontoGravado, env.Periodo, env.Abierto " +
                "FROM dbo.CatEmpleado e " +
                "LEFT JOIN dbo.CatEmpleadoDatosIMSS imss ON imss.EmpleadoId = e.EmpleadoId " + BajaEmpleado +
                "OUTER APPLY (SELECT TOP (1) x.SalarioDiario FROM dbo.HistEmpleadoSalario x WHERE x.EmpleadoId = e.EmpleadoId AND x.FechaEfectiva <= @Fin " +
                "             ORDER BY x.FechaEfectiva DESC, x.SalarioHistId DESC) h " +
                "OUTER APPLY (SELECT SUM(i.CantidadOValor) AS Faltas FROM dbo.ProcIncidencias i " +
                "             INNER JOIN dbo.CatConcepto c ON c.ConceptoId = i.IdConceptoSAT " +
                "             INNER JOIN dbo.ProcPeriodoNomina p ON p.PeriodoId = i.IdPeriodo " +
                "             WHERE i.IdEmpleado = e.EmpleadoId AND i.Estatus IN ('ACTIVA','APLICADA') AND c.TipoConcepto = 'I' AND c.FormaCalculo = 'DIAS' " +
                "               AND c.ClaveSAT IN ('020','FALTA') " +
                "               AND (i.FechaIncidencia BETWEEN @Ini AND @Fin OR (i.FechaIncidencia IS NULL AND p.FechaFin BETWEEN @Ini AND @Fin))) f " +
                "OUTER APPLY (SELECT AVG(x.MontoTotal) AS Promedio FROM dbo.ProcPTU x INNER JOIN dbo.CatEjercicioFiscal ej ON ej.EjercicioId = x.EjercicioId " +
                "             WHERE x.EmpleadoId = e.EmpleadoId AND ej.Anio BETWEEN @Anio - 3 AND @Anio - 1) pr " +
                "LEFT JOIN dbo.ProcBasePTU bp ON bp.EmpleadoId = e.EmpleadoId AND bp.EjercicioId = @Ej " +
                "LEFT JOIN dbo.ProcPTU ptu ON ptu.EmpleadoId = e.EmpleadoId AND ptu.EjercicioId = @Ej " + PeriodoEnvio(ConceptoPtu) +
                "WHERE e.EmpresaId = @Empresa AND e.FechaIngreso <= @Fin AND (b.FechaBaja IS NULL OR b.FechaBaja >= @Ini) " +
                "ORDER BY e.ApellidoPaterno, e.ApellidoMaterno, e.Nombres, e.EmpleadoId",
                AccesoDatos.Parametro("@Empresa", empresaId), AccesoDatos.Parametro("@Anio", anio),
                AccesoDatos.Parametro("@Prefijo", PrefijoPtu(anio)));

            var lista = new List<FilaPtu>();
            DateTime inicio = new DateTime(anio, 1, 1), fin = new DateTime(anio, 12, 31);
            foreach (DataRow r in t.Rows)
            {
                var fila = new FilaPtu
                {
                    EmpleadoId = Fila.Obtener<int>(r, "EmpleadoId"),
                    NumeroEmpleado = Fila.Obtener<string>(r, "NumeroEmpleado"),
                    NombreCompleto = Fila.Obtener<string>(r, "Nombre"),
                    FechaIngreso = Fila.Obtener<DateTime>(r, "FechaIngreso"),
                    FechaBaja = Fila.Obtener<DateTime?>(r, "FechaBaja"),
                    SalarioDiario = Fila.Obtener<decimal>(r, "SalarioDiario"),
                    Faltas = Fila.Obtener<decimal>(r, "Faltas"),
                    PromedioPtu3Anios = Fila.Obtener<decimal>(r, "Promedio"),
                    TieneBase = r["DiasComputables"] != DBNull.Value,
                    TieneReparto = r["MontoTotal"] != DBNull.Value,
                    PeriodoEnvio = Fila.Obtener<string>(r, "Periodo"),
                    PeriodoEnvioAbierto = Fila.Obtener<int?>(r, "Abierto") == 1
                };
                DateTime desde = fila.FechaIngreso.Date > inicio ? fila.FechaIngreso.Date : inicio;
                DateTime hasta = fila.FechaBaja.HasValue && fila.FechaBaja.Value.Date < fin ? fila.FechaBaja.Value.Date : fin;
                fila.DiasRelacion = hasta >= desde ? (hasta - desde).Days + 1 : 0;
                if (fila.TieneBase)
                {
                    fila.DiasComputables = Fila.Obtener<int>(r, "DiasComputables");
                    fila.SalarioBaseReparto = Fila.Obtener<decimal>(r, "SalarioBaseReparto");
                    fila.TopeIndividual = Fila.Obtener<decimal>(r, "TopeIndividual");
                    fila.Elegible = Fila.Obtener<bool>(r, "Elegible");
                    fila.Validado = Fila.Obtener<bool>(r, "Validado");
                    fila.Justificacion = Fila.Obtener<string>(r, "Justificacion");
                }
                if (fila.TieneReparto)
                {
                    fila.MontoPorDias = Fila.Obtener<decimal>(r, "MontoPorDias");
                    fila.MontoPorSalario = Fila.Obtener<decimal>(r, "MontoPorSalario");
                    fila.MontoTotal = Fila.Obtener<decimal>(r, "MontoTotal");
                    fila.MontoExento = Fila.Obtener<decimal>(r, "MontoExento");
                    fila.MontoGravado = Fila.Obtener<decimal>(r, "MontoGravado");
                }
                lista.Add(fila);
            }
            return lista;
        }

        /// <summary>Guarda la base del reparto de los trabajadores de la empresa; borra el reparto anterior, que ya no corresponde.</summary>
        public void GuardarBasePtu(int empresaId, int anio, IEnumerable<FilaPtu> filas)
        {
            AccesoDatos.EjecutarEnTransaccion(delegate (SqlConnection cn, SqlTransaction tx)
            {
                int ejercicioId = EjercicioDelReparto(cn, tx, empresaId, anio);
                AccesoDatos.EjecutarComando(cn, tx,
                    "DELETE x FROM dbo.ProcPTU x INNER JOIN dbo.CatEmpleado e ON e.EmpleadoId = x.EmpleadoId WHERE x.EjercicioId = @Ej AND e.EmpresaId = @Empresa; " +
                    "DELETE x FROM dbo.ProcBasePTU x INNER JOIN dbo.CatEmpleado e ON e.EmpleadoId = x.EmpleadoId WHERE x.EjercicioId = @Ej AND e.EmpresaId = @Empresa;",
                    AccesoDatos.Parametro("@Ej", ejercicioId), AccesoDatos.Parametro("@Empresa", empresaId));
                foreach (FilaPtu f in filas)
                {
                    int insertados = AccesoDatos.EjecutarComando(cn, tx,
                        "INSERT INTO dbo.ProcBasePTU (EmpleadoId, EjercicioId, DiasComputables, SalarioBaseReparto, TopeIndividual, Elegible, Validado, Justificacion) " +
                        "SELECT @Emp, @Ej, @Dias, @Salario, @Tope, @Elegible, @Validado, @Justificacion FROM dbo.CatEmpleado WHERE EmpleadoId = @Emp AND EmpresaId = @Empresa",
                        AccesoDatos.Parametro("@Emp", f.EmpleadoId), AccesoDatos.Parametro("@Ej", ejercicioId), AccesoDatos.Parametro("@Empresa", empresaId),
                        AccesoDatos.Parametro("@Dias", f.DiasComputables),
                        AccesoDatos.ParametroDecimal("@Salario", f.SalarioBaseReparto, 18, 4),
                        AccesoDatos.ParametroDecimal("@Tope", f.TopeIndividual, 18, 4),
                        AccesoDatos.Parametro("@Elegible", f.Elegible), AccesoDatos.Parametro("@Validado", f.Validado),
                        AccesoDatos.Parametro("@Justificacion", f.Justificacion));
                    if (insertados != 1) throw new ExcepcionDatos("Un trabajador de la base de PTU no pertenece a la empresa.", 0, true, null);
                }
            });
        }

        /// <summary>Reemplaza el reparto de PTU del ejercicio de los trabajadores de la empresa.</summary>
        public void GuardarRepartoPtu(int empresaId, int anio, IEnumerable<FilaPtu> filas)
        {
            AccesoDatos.EjecutarEnTransaccion(delegate (SqlConnection cn, SqlTransaction tx)
            {
                int ejercicioId = EjercicioDelReparto(cn, tx, empresaId, anio);
                AccesoDatos.EjecutarComando(cn, tx,
                    "DELETE x FROM dbo.ProcPTU x INNER JOIN dbo.CatEmpleado e ON e.EmpleadoId = x.EmpleadoId WHERE x.EjercicioId = @Ej AND e.EmpresaId = @Empresa",
                    AccesoDatos.Parametro("@Ej", ejercicioId), AccesoDatos.Parametro("@Empresa", empresaId));
                foreach (FilaPtu f in filas)
                {
                    int insertados = AccesoDatos.EjecutarComando(cn, tx,
                        "INSERT INTO dbo.ProcPTU (EmpleadoId, EjercicioId, DiasTrabajadosAnio, SalarioBaseAnual, MontoPorDias, MontoPorSalario, " +
                        "MontoTotal, MontoExento, MontoGravado) " +
                        "SELECT @Emp, @Ej, @Dias, @Salario, @PorDias, @PorSalario, @Total, @Exento, @Gravado " +
                        "FROM dbo.ProcBasePTU WHERE EmpleadoId = @Emp AND EjercicioId = @Ej AND Elegible = 1",
                        AccesoDatos.Parametro("@Emp", f.EmpleadoId), AccesoDatos.Parametro("@Ej", ejercicioId),
                        AccesoDatos.Parametro("@Dias", f.DiasComputables),
                        AccesoDatos.ParametroDecimal("@Salario", f.SalarioBaseReparto, 18, 4),
                        AccesoDatos.ParametroDecimal("@PorDias", f.MontoPorDias, 18, 4),
                        AccesoDatos.ParametroDecimal("@PorSalario", f.MontoPorSalario, 18, 4),
                        AccesoDatos.ParametroDecimal("@Total", f.MontoTotal, 18, 4),
                        AccesoDatos.ParametroDecimal("@Exento", f.MontoExento, 18, 4),
                        AccesoDatos.ParametroDecimal("@Gravado", f.MontoGravado, 18, 4));
                    if (insertados != 1) throw new ExcepcionDatos("La base de PTU cambió mientras se calculaba el reparto. Vuelva a calcularlo.", 0, true, null);
                }
            });
        }

        // Ejercicio del reparto, bloqueado mientras se reemplaza; no se puede cambiar si ya se envió PTU a la nómina
        private static int EjercicioDelReparto(SqlConnection cn, SqlTransaction tx, int empresaId, int anio)
        {
            object ej = AccesoDatos.Escalar(cn, tx, "SELECT EjercicioId FROM dbo.CatEjercicioFiscal WITH (UPDLOCK, HOLDLOCK) WHERE Anio = @Anio",
                AccesoDatos.Parametro("@Anio", anio));
            if (ej == null) throw new ExcepcionDatos("No existe el ejercicio fiscal " + anio + " en CatEjercicioFiscal.", 0, true, null);
            object enviados = AccesoDatos.Escalar(cn, tx,
                "SELECT COUNT(1) FROM dbo.ProcIncidencias i INNER JOIN dbo.CatConcepto c ON c.ConceptoId = i.IdConceptoSAT " +
                "INNER JOIN dbo.CatEmpleado e ON e.EmpleadoId = i.IdEmpleado " +
                "INNER JOIN dbo.ProcPeriodoNomina p ON p.PeriodoId = i.IdPeriodo " +
                "WHERE e.EmpresaId = @Empresa AND i.Estatus <> 'CANCELADA' AND p.Estatus <> 'CANCELADO' AND " + ConceptoPtu +
                " AND i.Observaciones LIKE @Prefijo + N'%'",
                AccesoDatos.Parametro("@Empresa", empresaId), AccesoDatos.Parametro("@Prefijo", PrefijoPtu(anio)));
            if (Convert.ToInt32(enviados) > 0)
                throw new ExcepcionDatos("Ya se envió PTU del ejercicio " + anio + " a la nómina de " + enviados +
                    " trabajador(es). Retírela de los periodos abiertos antes de cambiar la base o el reparto.", 0, true, null);
            return Convert.ToInt32(ej);
        }

        /// <summary>
        /// Registra la PTU calculada del trabajador (dbo.ProcPTU) como incidencia del concepto 003 en el periodo abierto. Si ya
        /// estaba en ese periodo se actualiza; si está en otro, debe retirarse primero. Devuelve el importe registrado.
        /// </summary>
        public decimal RegistrarPtuEnPeriodo(int empleadoId, int periodoId, int anio)
        {
            return AccesoDatos.EjecutarEnTransaccion<decimal>(delegate (SqlConnection cn, SqlTransaction tx)
            {
                DataTable ptu = AccesoDatos.Consultar(cn, tx,
                    "SELECT x.MontoTotal FROM dbo.ProcPTU x WITH (UPDLOCK, HOLDLOCK) INNER JOIN dbo.CatEjercicioFiscal ej ON ej.EjercicioId = x.EjercicioId " +
                    "WHERE x.EmpleadoId = @Emp AND ej.Anio = @Anio",
                    AccesoDatos.Parametro("@Emp", empleadoId), AccesoDatos.Parametro("@Anio", anio));
                decimal monto = ptu.Rows.Count == 0 ? 0m : Math.Round(Fila.Obtener<decimal>(ptu.Rows[0], "MontoTotal"), 2, MidpointRounding.AwayFromZero);
                if (monto <= 0m) throw new ExcepcionDatos("El trabajador no tiene PTU calculada del ejercicio " + anio + ".", 0, true, null);
                RegistrarIncidencia(cn, tx, empleadoId, periodoId, "P", "003", ConceptoPtu, PrefijoPtu(anio), monto,
                    PrefijoPtu(anio) + " (" + monto.ToString("N2") + ")");
                return monto;
            });
        }

        public void RetirarPtu(int empresaId, int empleadoId, int anio)
        {
            Retirar(empresaId, empleadoId, anio, ConceptoPtu, PrefijoPtu(anio), null);
        }

        #endregion

        #region Ajuste anual de ISR

        /// <summary>Trabajadores de la empresa con acumulados en el ejercicio y su ajuste anual guardado.</summary>
        public List<FilaAjusteAnual> ListarAjusteAnual(int empresaId, int anio)
        {
            DataTable t = AccesoDatos.Consultar(
                "SELECT e.EmpleadoId, e.NumeroEmpleado, " + NombreEmpleado + " AS Nombre, e.FechaIngreso, b.FechaBaja, " +
                "  a.Meses, a.Gravado, a.Exento, a.ISR, a.Subsidio, aj.ISRDeterminado, aj.DiferenciaFavorSAT, aj.DiferenciaFavorTrab, " +
                "  env.Periodo, env.Abierto " +
                "FROM dbo.CatEmpleado e " + BajaEmpleado +
                "OUTER APPLY (SELECT COUNT(1) AS Meses, SUM(m.BaseGravadaISR) AS Gravado, SUM(m.BaseExentaISR) AS Exento, " +
                "             SUM(m.ISRRetenido) AS ISR, SUM(m.SubsidioEntregado) AS Subsidio " +
                "             FROM dbo.ProcAcumuladoMensual m INNER JOIN dbo.CatEjercicioFiscal ej ON ej.EjercicioId = m.EjercicioId " +
                "             WHERE m.EmpleadoId = e.EmpleadoId AND ej.Anio = @Anio) a " +
                "LEFT JOIN dbo.ProcAjusteAnualISR aj ON aj.EmpleadoId = e.EmpleadoId " +
                "  AND aj.EjercicioId = (SELECT EjercicioId FROM dbo.CatEjercicioFiscal WHERE Anio = @Anio) " + PeriodoEnvio(ConceptosAjuste) +
                "WHERE e.EmpresaId = @Empresa AND a.Meses > 0 " +
                "ORDER BY e.ApellidoPaterno, e.ApellidoMaterno, e.Nombres, e.EmpleadoId",
                AccesoDatos.Parametro("@Empresa", empresaId), AccesoDatos.Parametro("@Anio", anio),
                AccesoDatos.Parametro("@Prefijo", PrefijoAjuste(anio)));
            var lista = new List<FilaAjusteAnual>();
            foreach (DataRow r in t.Rows)
            {
                decimal gravado = Fila.Obtener<decimal>(r, "Gravado");
                var fila = new FilaAjusteAnual
                {
                    EmpleadoId = Fila.Obtener<int>(r, "EmpleadoId"),
                    NumeroEmpleado = Fila.Obtener<string>(r, "NumeroEmpleado"),
                    NombreCompleto = Fila.Obtener<string>(r, "Nombre"),
                    FechaIngreso = Fila.Obtener<DateTime>(r, "FechaIngreso"),
                    FechaBaja = Fila.Obtener<DateTime?>(r, "FechaBaja"),
                    MesesAcumulados = Fila.Obtener<int>(r, "Meses"),
                    BaseGravadaAnual = gravado,
                    IngresosAnuales = gravado + Fila.Obtener<decimal>(r, "Exento"),
                    IsrRetenido = Fila.Obtener<decimal>(r, "ISR"),
                    SubsidioEntregado = Fila.Obtener<decimal>(r, "Subsidio"),
                    Calculado = r["ISRDeterminado"] != DBNull.Value,
                    PeriodoAplicacion = Fila.Obtener<string>(r, "Periodo"),
                    PeriodoAplicacionAbierto = Fila.Obtener<int?>(r, "Abierto") == 1
                };
                if (fila.Calculado)
                {
                    fila.Aplica = true;
                    fila.IsrAnual = Fila.Obtener<decimal>(r, "ISRDeterminado");
                    fila.ACargo = Fila.Obtener<decimal>(r, "DiferenciaFavorSAT");
                    fila.AFavor = Fila.Obtener<decimal>(r, "DiferenciaFavorTrab");
                }
                lista.Add(fila);
            }
            return lista;
        }

        /// <summary>Tarifa anual de ISR del ejercicio (dbo.CatTablaISRAnual, LISR Art. 152).</summary>
        public List<TramoISR> ObtenerTarifaAnual(int anio)
        {
            DataTable t = AccesoDatos.Consultar(
                "SELECT t.Renglon, t.LimiteInferior, t.LimiteSuperior, t.CuotaFija, t.TasaExcedente FROM dbo.CatTablaISRAnual t " +
                "INNER JOIN dbo.CatEjercicioFiscal ej ON ej.EjercicioId = t.EjercicioId WHERE ej.Anio = @Anio ORDER BY t.Renglon",
                AccesoDatos.Parametro("@Anio", anio));
            var tarifa = new List<TramoISR>();
            foreach (DataRow r in t.Rows)
                tarifa.Add(new TramoISR
                {
                    Renglon = Fila.Obtener<int>(r, "Renglon"),
                    LimiteInferior = Fila.Obtener<decimal>(r, "LimiteInferior"),
                    LimiteSuperior = Fila.Obtener<decimal>(r, "LimiteSuperior"),
                    CuotaFija = Fila.Obtener<decimal>(r, "CuotaFija"),
                    TasaExcedente = Fila.Obtener<decimal>(r, "TasaExcedente")
                });
            return tarifa;
        }

        /// <summary>
        /// Guarda el ajuste de cada trabajador. Los ya aplicados en un periodo se conservan; los que dejaron de aplicar se borran.
        /// </summary>
        public void GuardarAjusteAnual(int empresaId, int anio, IEnumerable<FilaAjusteAnual> filas)
        {
            AccesoDatos.EjecutarEnTransaccion(delegate (SqlConnection cn, SqlTransaction tx)
            {
                object ej = AccesoDatos.Escalar(cn, tx, "SELECT EjercicioId FROM dbo.CatEjercicioFiscal WHERE Anio = @Anio", AccesoDatos.Parametro("@Anio", anio));
                if (ej == null) throw new ExcepcionDatos("No existe el ejercicio fiscal " + anio + " en CatEjercicioFiscal.", 0, true, null);
                foreach (FilaAjusteAnual f in filas)
                {
                    AccesoDatos.EjecutarComando(cn, tx,
                        "IF EXISTS (SELECT 1 FROM dbo.CatEmpleado WHERE EmpleadoId = @Emp AND EmpresaId = @Empresa) " +
                        "AND NOT EXISTS (SELECT 1 FROM dbo.ProcIncidencias i INNER JOIN dbo.CatConcepto c ON c.ConceptoId = i.IdConceptoSAT " +
                        "  INNER JOIN dbo.ProcPeriodoNomina p ON p.PeriodoId = i.IdPeriodo " +
                        "  WHERE i.IdEmpleado = @Emp AND i.Estatus <> 'CANCELADA' AND p.Estatus <> 'CANCELADO' AND " + ConceptosAjuste +
                        "  AND i.Observaciones LIKE @Prefijo + N'%') " +
                        "BEGIN " +
                        "  DELETE FROM dbo.ProcAjusteAnualISR WHERE EmpleadoId = @Emp AND EjercicioId = @Ej; " +
                        "  IF @Aplica = 1 INSERT INTO dbo.ProcAjusteAnualISR (EmpleadoId, EjercicioId, BaseGravadaAnual, ISRDeterminado, " +
                        "    ISRRetenidoEnAnio, SubsidioEntregado, DiferenciaFavorSAT, DiferenciaFavorTrab, Aplicado) " +
                        "  VALUES (@Emp, @Ej, @Base, @IsrAnual, @Retenido, @Subsidio, @ACargo, @AFavor, 0); " +
                        "END",
                        AccesoDatos.Parametro("@Emp", f.EmpleadoId), AccesoDatos.Parametro("@Empresa", empresaId),
                        AccesoDatos.Parametro("@Ej", Convert.ToInt32(ej)), AccesoDatos.Parametro("@Prefijo", PrefijoAjuste(anio)),
                        AccesoDatos.Parametro("@Aplica", f.Aplica),
                        AccesoDatos.ParametroDecimal("@Base", f.BaseGravadaAnual, 18, 4),
                        AccesoDatos.ParametroDecimal("@IsrAnual", f.IsrAnual, 18, 4),
                        AccesoDatos.ParametroDecimal("@Retenido", f.IsrRetenido, 18, 4),
                        AccesoDatos.ParametroDecimal("@Subsidio", f.SubsidioEntregado, 18, 4),
                        AccesoDatos.ParametroDecimal("@ACargo", f.ACargo, 18, 4),
                        AccesoDatos.ParametroDecimal("@AFavor", f.AFavor, 18, 4));
                }
            });
        }

        /// <summary>
        /// Registra el ajuste del trabajador en el periodo abierto: la diferencia a cargo como deducción 101 (ISR retenido de
        /// ejercicio anterior) o el saldo a favor como otro pago 004. Devuelve el importe registrado.
        /// </summary>
        public decimal AplicarAjusteEnPeriodo(int empleadoId, int periodoId, int anio)
        {
            return AccesoDatos.EjecutarEnTransaccion<decimal>(delegate (SqlConnection cn, SqlTransaction tx)
            {
                DataTable aj = AccesoDatos.Consultar(cn, tx,
                    "SELECT x.AjusteId, x.DiferenciaFavorSAT, x.DiferenciaFavorTrab FROM dbo.ProcAjusteAnualISR x WITH (UPDLOCK, HOLDLOCK) " +
                    "INNER JOIN dbo.CatEjercicioFiscal ej ON ej.EjercicioId = x.EjercicioId WHERE x.EmpleadoId = @Emp AND ej.Anio = @Anio",
                    AccesoDatos.Parametro("@Emp", empleadoId), AccesoDatos.Parametro("@Anio", anio));
                if (aj.Rows.Count == 0) throw new ExcepcionDatos("El trabajador no tiene ajuste anual calculado del ejercicio " + anio + ".", 0, true, null);
                decimal aCargo = Math.Round(Fila.Obtener<decimal>(aj.Rows[0], "DiferenciaFavorSAT"), 2, MidpointRounding.AwayFromZero);
                decimal aFavor = Math.Round(Fila.Obtener<decimal>(aj.Rows[0], "DiferenciaFavorTrab"), 2, MidpointRounding.AwayFromZero);
                if (aCargo <= 0m && aFavor <= 0m) throw new ExcepcionDatos("El ajuste anual del trabajador no tiene diferencia que aplicar.", 0, true, null);

                object anioPago = AccesoDatos.Escalar(cn, tx, "SELECT YEAR(FechaPago) FROM dbo.ProcPeriodoNomina WHERE PeriodoId = @Periodo",
                    AccesoDatos.Parametro("@Periodo", periodoId));
                if (anioPago == null || Convert.ToInt32(anioPago) <= anio)
                    throw new ExcepcionDatos("El ajuste anual del ejercicio " + anio + " se aplica en un periodo pagado en " + (anio + 1) + " o después.", 0, true, null);

                decimal monto = aCargo > 0m ? aCargo : aFavor;
                string obs = PrefijoAjuste(anio) + (aCargo > 0m ? " a cargo (" : " a favor (") + monto.ToString("N2") + ")";
                RegistrarIncidencia(cn, tx, empleadoId, periodoId, aCargo > 0m ? "D" : "O", aCargo > 0m ? "101" : "004",
                    ConceptosAjuste, PrefijoAjuste(anio), monto, obs);
                AccesoDatos.EjecutarComando(cn, tx, "UPDATE dbo.ProcAjusteAnualISR SET Aplicado = 1 WHERE AjusteId = @Id",
                    AccesoDatos.Parametro("@Id", Fila.Obtener<int>(aj.Rows[0], "AjusteId")));
                return monto;
            });
        }

        public void RetirarAjuste(int empresaId, int empleadoId, int anio)
        {
            Retirar(empresaId, empleadoId, anio, ConceptosAjuste, PrefijoAjuste(anio),
                "UPDATE x SET Aplicado = 0 FROM dbo.ProcAjusteAnualISR x INNER JOIN dbo.CatEjercicioFiscal ej ON ej.EjercicioId = x.EjercicioId " +
                "WHERE x.EmpleadoId = @Emp AND ej.Anio = @Anio");
        }

        #endregion

        #region Registro en la nómina

        // Inserta o actualiza la incidencia de la prestación en el periodo abierto (de la empresa del trabajador)
        private static void RegistrarIncidencia(SqlConnection cn, SqlTransaction tx, int empleadoId, int periodoId, string tipo, string clave,
                                                string conceptosPrestacion, string prefijo, decimal monto, string observaciones)
        {
            object concepto = AccesoDatos.Escalar(cn, tx,
                "SELECT TOP (1) ConceptoId FROM dbo.CatConcepto WHERE TipoConcepto = @Tipo AND ClaveSAT = @Clave AND Activo = 1",
                AccesoDatos.Parametro("@Tipo", tipo), AccesoDatos.Parametro("@Clave", clave));
            if (concepto == null) throw new ExcepcionDatos("No está activo el concepto SAT " + tipo + " " + clave + " en CatConcepto.", 0, true, null);

            object periodo = AccesoDatos.Escalar(cn, tx,
                "SELECT p.PeriodoId FROM dbo.ProcPeriodoNomina p WITH (UPDLOCK, HOLDLOCK) " +
                "INNER JOIN dbo.CatEmpleado e ON e.EmpleadoId = @Emp AND e.EmpresaId = p.EmpresaId " +
                "WHERE p.PeriodoId = @Periodo AND p.Estatus IN ('CREADO','PRENOMINA')",
                AccesoDatos.Parametro("@Periodo", periodoId), AccesoDatos.Parametro("@Emp", empleadoId));
            if (periodo == null) throw new ExcepcionDatos("El periodo destino no está abierto o no es de la empresa del trabajador.", 0, true, null);

            DataTable previas = AccesoDatos.Consultar(cn, tx,
                "SELECT i.IdIncidencia, i.IdPeriodo, i.IdConceptoSAT FROM dbo.ProcIncidencias i WITH (UPDLOCK, HOLDLOCK) " +
                "INNER JOIN dbo.CatConcepto c ON c.ConceptoId = i.IdConceptoSAT " +
                "INNER JOIN dbo.ProcPeriodoNomina p ON p.PeriodoId = i.IdPeriodo " +
                "WHERE i.IdEmpleado = @Emp AND i.Estatus <> 'CANCELADA' AND p.Estatus <> 'CANCELADO' AND " + conceptosPrestacion +
                " AND i.Observaciones LIKE @Prefijo + N'%'",
                AccesoDatos.Parametro("@Emp", empleadoId), AccesoDatos.Parametro("@Prefijo", prefijo));
            foreach (DataRow r in previas.Rows)
                if (Fila.Obtener<int>(r, "IdPeriodo") != periodoId)
                    throw new ExcepcionDatos("Ya se registró en otro periodo de nómina. Retírelo de ese periodo antes de enviarlo a otro.", 0, true, null);

            PeriodoDAL.AsignarSiPeriodoEspecial(cn, tx, periodoId, empleadoId);
            AccesoDatos.EjecutarComando(cn, tx,
                "DELETE FROM dbo.ProcIncidencias WHERE IdPeriodo = @Periodo AND IdEmpleado = @Emp AND Estatus = 'ACTIVA' " +
                "AND IdIncidencia IN (SELECT i.IdIncidencia FROM dbo.ProcIncidencias i INNER JOIN dbo.CatConcepto c ON c.ConceptoId = i.IdConceptoSAT " +
                "  WHERE i.IdPeriodo = @Periodo AND i.IdEmpleado = @Emp AND " + conceptosPrestacion + " AND i.Observaciones LIKE @Prefijo + N'%'); " +
                "INSERT INTO dbo.ProcIncidencias (IdPeriodo, IdEmpleado, IdConceptoSAT, CantidadOValor, ImporteCalculado, EsPermanente, Estatus, Observaciones) " +
                "VALUES (@Periodo, @Emp, @Concepto, @Monto, @Monto, 0, 'ACTIVA', @Obs);",
                AccesoDatos.Parametro("@Periodo", periodoId), AccesoDatos.Parametro("@Emp", empleadoId),
                AccesoDatos.Parametro("@Concepto", Convert.ToInt32(concepto)), AccesoDatos.Parametro("@Prefijo", prefijo),
                AccesoDatos.ParametroDecimal("@Monto", monto, 18, 2), AccesoDatos.Parametro("@Obs", observaciones));
        }

        // Quita la incidencia de la prestación de un periodo abierto; si está en un periodo cerrado ya no se puede retirar
        private static void Retirar(int empresaId, int empleadoId, int anio, string conceptosPrestacion, string prefijo, string despues)
        {
            AccesoDatos.EjecutarEnTransaccion(delegate (SqlConnection cn, SqlTransaction tx)
            {
                DataTable previas = AccesoDatos.Consultar(cn, tx,
                    "SELECT i.IdIncidencia, p.Estatus FROM dbo.ProcIncidencias i WITH (UPDLOCK, HOLDLOCK) " +
                    "INNER JOIN dbo.CatConcepto c ON c.ConceptoId = i.IdConceptoSAT " +
                    "INNER JOIN dbo.ProcPeriodoNomina p WITH (UPDLOCK, HOLDLOCK) ON p.PeriodoId = i.IdPeriodo " +
                    "INNER JOIN dbo.CatEmpleado e ON e.EmpleadoId = i.IdEmpleado AND e.EmpresaId = @Empresa " +
                    "WHERE i.IdEmpleado = @Emp AND i.Estatus <> 'CANCELADA' AND p.Estatus <> 'CANCELADO' AND " + conceptosPrestacion +
                    " AND i.Observaciones LIKE @Prefijo + N'%'",
                    AccesoDatos.Parametro("@Empresa", empresaId), AccesoDatos.Parametro("@Emp", empleadoId), AccesoDatos.Parametro("@Prefijo", prefijo));
                if (previas.Rows.Count == 0) throw new ExcepcionDatos("No está registrado en ningún periodo de nómina.", 0, true, null);
                foreach (DataRow r in previas.Rows)
                {
                    string estatus = Fila.Obtener<string>(r, "Estatus");
                    if (estatus != "CREADO" && estatus != "PRENOMINA")
                        throw new ExcepcionDatos("Ya se pagó en un periodo con estatus " + estatus + "; no se puede retirar.", 0, true, null);
                    AccesoDatos.EjecutarComando(cn, tx, "DELETE FROM dbo.ProcIncidencias WHERE IdIncidencia = @Id",
                        AccesoDatos.Parametro("@Id", Fila.Obtener<int>(r, "IdIncidencia")));
                }
                if (despues != null)
                    AccesoDatos.EjecutarComando(cn, tx, despues, AccesoDatos.Parametro("@Emp", empleadoId), AccesoDatos.Parametro("@Anio", anio));
            });
        }

        #endregion
    }
}
