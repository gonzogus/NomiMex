using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace NomiMex.Datos
{
    public class CreditoEmpleadoDAL
    {
        private const string ConsultaCreditos =
            "SELECT c.* FROM (" +
            "SELECT EmpleadoId, CreditoId, N'INFONAVIT' AS Tipo, NumeroCredito AS Numero, TipoDescuento AS Modalidad, " +
            "CAST(NULL AS decimal(18,4)) AS MontoOriginal, SaldoPendiente AS Saldo, MontoDescuento AS Descuento, " +
            "FechaInicio, FechaFin, CAST(NULL AS int) AS NumeroPeriodos, CASE WHEN Activo=1 OR Estatus<>'ACTIVO' THEN Estatus ELSE N'INACTIVO' END AS Estatus " +
            "FROM dbo.ProcCreditoInfonavit WHERE EmpleadoId=@Empleado " +
            "UNION ALL SELECT EmpleadoId, CreditoFONACOTId, N'FONACOT', NumeroCredito, NULL, MontoOriginal, SaldoActual, " +
            "DescuentoPeriodo, FechaInicio, FechaEstimadaPago, NULL, " +
            "CASE WHEN Activo=1 THEN N'ACTIVO' WHEN SaldoActual<=0 THEN N'LIQUIDADO' ELSE N'SUSPENDIDO' END " +
            "FROM dbo.ProcCreditoFonacot WHERE EmpleadoId=@Empleado " +
            "UNION ALL SELECT EmpleadoId, PrestamoId, N'PRESTAMO', NULL, NULL, MontoTotal, SaldoRestante, " +
            "DescuentoPorPeriodo, CAST(FechaAlta AS date), NULL, NumPeriodos, Estatus " +
            "FROM dbo.ProcPrestamo WHERE EmpleadoId=@Empleado) c " +
            "JOIN dbo.CatEmpleado e ON e.EmpleadoId=c.EmpleadoId AND e.EmpresaId=@Empresa " +
            "ORDER BY c.FechaInicio DESC, c.CreditoId DESC";

        private const string ConsultaAmortizaciones =
            "SELECT a.PeriodoId, p.NumeroPeriodo, p.FechaPago, a.FechaAplicacion, a.TipoCredito, " +
            "CASE WHEN a.TipoCredito='INFONAVIT' THEN COALESCE(i.NumeroCredito, CONCAT(N'#',a.ReferenciaId)) " +
            "WHEN a.TipoCredito='FONACOT' THEN COALESCE(f.NumeroCredito, CONCAT(N'#',a.ReferenciaId)) " +
            "ELSE CONCAT(N'#',a.ReferenciaId) END AS Referencia, a.SaldoAnterior, a.MontoDescontado, a.SaldoNuevo " +
            "FROM dbo.ProcAmortizacionCredito a " +
            "JOIN dbo.ProcPeriodoNomina p ON p.PeriodoId=a.PeriodoId AND p.EmpresaId=@Empresa " +
            "JOIN dbo.CatEmpleado e ON e.EmpleadoId=a.EmpleadoId AND e.EmpresaId=@Empresa " +
            "LEFT JOIN dbo.ProcCreditoInfonavit i ON a.TipoCredito='INFONAVIT' AND i.CreditoId=a.ReferenciaId AND i.EmpleadoId=a.EmpleadoId " +
            "LEFT JOIN dbo.ProcCreditoFonacot f ON a.TipoCredito='FONACOT' AND f.CreditoFONACOTId=a.ReferenciaId AND f.EmpleadoId=a.EmpleadoId " +
            "WHERE a.EmpleadoId=@Empleado ORDER BY a.FechaAplicacion DESC, a.AmortizacionId DESC";

        private const string ConsultaPeriodosPendientes =
            "SELECT TOP 1 p.PeriodoId FROM dbo.ProcPeriodoNomina p WITH (UPDLOCK,HOLDLOCK) " +
            "JOIN dbo.DocReciboNomina r WITH (HOLDLOCK) ON r.PeriodoId=p.PeriodoId AND r.EmpleadoId=@Empleado " +
            "WHERE p.EmpresaId=@Empresa AND p.Estatus IN ('EN_CALCULO','CALCULADO','AUTORIZADO') AND r.Estatus<>'CANCELADO'";

        private const string ConsultaPeriodoCerrado =
            "SELECT TOP 1 p.PeriodoId FROM dbo.ProcPeriodoNomina p WITH (HOLDLOCK) " +
            "JOIN dbo.DocReciboNomina r WITH (HOLDLOCK) ON r.PeriodoId=p.PeriodoId AND r.EmpleadoId=@Empleado " +
            "WHERE p.EmpresaId=@Empresa AND p.Estatus IN ('CERRADO','TIMBRADO') AND r.Estatus<>'CANCELADO' AND p.FechaFin>=@Inicio";

        private const string ConsultaEmpleadoActivo =
            "SELECT EmpleadoId FROM dbo.CatEmpleado WITH (UPDLOCK,HOLDLOCK) " +
            "WHERE EmpleadoId=@Empleado AND EmpresaId=@Empresa AND Estatus='ACTIVO'";

        private const string ConsultaInfonavitActivo =
            "SELECT TOP 1 CreditoId FROM dbo.ProcCreditoInfonavit WITH (UPDLOCK,HOLDLOCK) " +
            "WHERE EmpleadoId=@Empleado AND Activo=1 AND Estatus='ACTIVO'";

        // Un aviso suspendido sigue vigente hasta su fecha final: otro crédito no puede empezar antes de que termine.
        private const string ConsultaInfonavitTraslape =
            "SELECT TOP 1 CreditoId FROM dbo.ProcCreditoInfonavit WITH (UPDLOCK,HOLDLOCK) " +
            "WHERE EmpleadoId=@Empleado AND Activo=1 AND Estatus='SUSPENDIDO' AND FechaFin>=@Inicio";

        private const string Auditar =
            "INSERT INTO dbo.LogSistema (Nivel,Modulo,Mensaje,DetalleTecnico,IdUsuario) " +
            "VALUES ('INFO',N'CREDITOS',@Mensaje,@Antes,@Usuario);";

        private const string ModificarInfonavit =
            "DECLARE @Antes nvarchar(max) = (SELECT * FROM dbo.ProcCreditoInfonavit WHERE CreditoId=@Id FOR JSON PATH, WITHOUT_ARRAY_WRAPPER); " +
            "UPDATE dbo.ProcCreditoInfonavit SET TipoDescuento=@Modalidad, MontoDescuento=@Descuento " +
            "WHERE CreditoId=@Id AND EmpleadoId=@Empleado AND Activo=1 AND Estatus='ACTIVO'; " +
            "IF @@ROWCOUNT=0 THROW 51020, N'El crédito INFONAVIT no está activo.', 1; " + Auditar;

        private const string ModificarFonacot =
            "DECLARE @Antes nvarchar(max) = (SELECT * FROM dbo.ProcCreditoFonacot WHERE CreditoFONACOTId=@Id FOR JSON PATH, WITHOUT_ARRAY_WRAPPER); " +
            "UPDATE dbo.ProcCreditoFonacot SET DescuentoPeriodo=@Descuento " +
            "WHERE CreditoFONACOTId=@Id AND EmpleadoId=@Empleado AND Activo=1; " +
            "IF @@ROWCOUNT=0 THROW 51020, N'El crédito FONACOT no está activo.', 1; " + Auditar;

        private const string ModificarPrestamo =
            "DECLARE @Antes nvarchar(max) = (SELECT * FROM dbo.ProcPrestamo WHERE PrestamoId=@Id FOR JSON PATH, WITHOUT_ARRAY_WRAPPER); " +
            "UPDATE dbo.ProcPrestamo SET DescuentoPorPeriodo=@Descuento " +
            "WHERE PrestamoId=@Id AND EmpleadoId=@Empleado AND Estatus='ACTIVO'; " +
            "IF @@ROWCOUNT=0 THROW 51020, N'El préstamo no está activo.', 1; " + Auditar;

        // La retención termina el día anterior a la suspensión; si nunca llegó a aplicarse, el aviso queda sin vigencia.
        private const string SuspenderInfonavit =
            "DECLARE @Antes nvarchar(max) = (SELECT * FROM dbo.ProcCreditoInfonavit WHERE CreditoId=@Id FOR JSON PATH, WITHOUT_ARRAY_WRAPPER); " +
            "UPDATE dbo.ProcCreditoInfonavit SET Estatus='SUSPENDIDO', " +
            "FechaFin=CASE WHEN @Fecha>FechaInicio THEN DATEADD(day,-1,@Fecha) ELSE FechaInicio END, " +
            "Activo=CASE WHEN @Fecha>FechaInicio THEN 1 ELSE 0 END " +
            "WHERE CreditoId=@Id AND EmpleadoId=@Empleado AND Activo=1 AND Estatus='ACTIVO' AND (FechaFin IS NULL OR FechaFin>=@Fecha); " +
            "IF @@ROWCOUNT=0 THROW 51020, N'El crédito INFONAVIT no está activo en la fecha indicada.', 1; " + Auditar;

        private const string SuspenderFonacot =
            "DECLARE @Antes nvarchar(max) = (SELECT * FROM dbo.ProcCreditoFonacot WHERE CreditoFONACOTId=@Id FOR JSON PATH, WITHOUT_ARRAY_WRAPPER); " +
            "UPDATE dbo.ProcCreditoFonacot SET Activo=0 WHERE CreditoFONACOTId=@Id AND EmpleadoId=@Empleado AND Activo=1; " +
            "IF @@ROWCOUNT=0 THROW 51020, N'El crédito FONACOT no está activo.', 1; " + Auditar;

        private const string SuspenderPrestamo =
            "DECLARE @Antes nvarchar(max) = (SELECT * FROM dbo.ProcPrestamo WHERE PrestamoId=@Id FOR JSON PATH, WITHOUT_ARRAY_WRAPPER); " +
            "UPDATE dbo.ProcPrestamo SET Estatus='CANCELADO' WHERE PrestamoId=@Id AND EmpleadoId=@Empleado AND Estatus='ACTIVO'; " +
            "IF @@ROWCOUNT=0 THROW 51020, N'El préstamo no está activo.', 1; " + Auditar;

        private const string ReanudarInfonavit =
            "DECLARE @Antes nvarchar(max) = (SELECT * FROM dbo.ProcCreditoInfonavit WHERE CreditoId=@Id FOR JSON PATH, WITHOUT_ARRAY_WRAPPER); " +
            "UPDATE dbo.ProcCreditoInfonavit SET Estatus='ACTIVO', Activo=1, FechaInicio=@Fecha, FechaFin=NULL " +
            "WHERE CreditoId=@Id AND EmpleadoId=@Empleado AND Estatus='SUSPENDIDO' AND FechaFin<@Fecha; " +
            "IF @@ROWCOUNT=0 THROW 51020, N'El crédito no está suspendido o la reanudación es anterior al fin de la suspensión.', 1; " + Auditar;

        private const string ReanudarFonacot =
            "DECLARE @Antes nvarchar(max) = (SELECT * FROM dbo.ProcCreditoFonacot WHERE CreditoFONACOTId=@Id FOR JSON PATH, WITHOUT_ARRAY_WRAPPER); " +
            "UPDATE dbo.ProcCreditoFonacot SET Activo=1 WHERE CreditoFONACOTId=@Id AND EmpleadoId=@Empleado AND Activo=0 AND SaldoActual>0; " +
            "IF @@ROWCOUNT=0 THROW 51020, N'El crédito FONACOT no está suspendido o ya fue liquidado.', 1; " + Auditar;

        private const string InsertarInfonavit =
            "INSERT INTO dbo.ProcCreditoInfonavit (EmpleadoId,NumeroCredito,TipoDescuento,MontoDescuento,SaldoPendiente,FechaInicio,FechaFin,Activo,Estatus) " +
            "VALUES (@Empleado,@Numero,@Modalidad,@Descuento,@Saldo,@Inicio,@Fin,1,'ACTIVO')";

        private const string InsertarFonacot =
            "INSERT INTO dbo.ProcCreditoFonacot (EmpleadoId,NumeroCredito,MontoOriginal,SaldoActual,DescuentoPeriodo,FechaInicio,FechaEstimadaPago,Activo) " +
            "VALUES (@Empleado,@Numero,@Original,@Saldo,@Descuento,@Inicio,@Fin,1)";

        private const string InsertarPrestamo =
            "INSERT INTO dbo.ProcPrestamo (EmpleadoId,MontoTotal,SaldoRestante,DescuentoPorPeriodo,NumPeriodos,Estatus,FechaAlta) " +
            "VALUES (@Empleado,@Original,@Saldo,@Descuento,@Periodos,'ACTIVO',@Inicio)";

        public List<CreditoEmpleado> Listar(int empresaId, int empleadoId)
        {
            DataTable tabla = AccesoDatos.Consultar(ConsultaCreditos,
                AccesoDatos.Parametro("@Empresa", empresaId), AccesoDatos.Parametro("@Empleado", empleadoId));
            var lista = new List<CreditoEmpleado>();
            foreach (DataRow f in tabla.Rows)
                lista.Add(new CreditoEmpleado
                {
                    EmpleadoId = empleadoId, CreditoId = Fila.Obtener<int>(f, "CreditoId"),
                    Tipo = Fila.Obtener<string>(f, "Tipo"), Numero = Fila.Obtener<string>(f, "Numero"),
                    Modalidad = Fila.Obtener<string>(f, "Modalidad"), MontoOriginal = Fila.Obtener<decimal?>(f, "MontoOriginal"),
                    Saldo = Fila.Obtener<decimal?>(f, "Saldo"), Descuento = Fila.Obtener<decimal>(f, "Descuento"),
                    FechaInicio = Fila.Obtener<DateTime>(f, "FechaInicio"), FechaFin = Fila.Obtener<DateTime?>(f, "FechaFin"),
                    NumeroPeriodos = Fila.Obtener<int?>(f, "NumeroPeriodos"), Estatus = Fila.Obtener<string>(f, "Estatus")
                });
            return lista;
        }

        public List<AmortizacionEmpleado> ListarAmortizaciones(int empresaId, int empleadoId)
        {
            DataTable tabla = AccesoDatos.Consultar(ConsultaAmortizaciones,
                AccesoDatos.Parametro("@Empresa", empresaId), AccesoDatos.Parametro("@Empleado", empleadoId));
            var lista = new List<AmortizacionEmpleado>();
            foreach (DataRow f in tabla.Rows)
                lista.Add(new AmortizacionEmpleado
                {
                    PeriodoId = Fila.Obtener<int>(f, "PeriodoId"), NumeroPeriodo = Fila.Obtener<int>(f, "NumeroPeriodo"),
                    FechaPago = Fila.Obtener<DateTime>(f, "FechaPago"), FechaAplicacion = Fila.Obtener<DateTime>(f, "FechaAplicacion"),
                    Tipo = Fila.Obtener<string>(f, "TipoCredito"), Referencia = Fila.Obtener<string>(f, "Referencia"),
                    SaldoAnterior = Fila.Obtener<decimal>(f, "SaldoAnterior"),
                    Descuento = Fila.Obtener<decimal>(f, "MontoDescontado"), SaldoNuevo = Fila.Obtener<decimal>(f, "SaldoNuevo")
                });
            return lista;
        }

        public void Registrar(int empresaId, CreditoEmpleado credito)
        {
            AccesoDatos.EjecutarEnTransaccion((cn, tx) =>
            {
                if (AccesoDatos.Escalar(cn, tx, ConsultaPeriodosPendientes,
                    AccesoDatos.Parametro("@Empresa", empresaId), AccesoDatos.Parametro("@Empleado", credito.EmpleadoId)) != null)
                    throw new ExcepcionDatos("El trabajador tiene una nómina calculada o autorizada pendiente de cierre. Ciérrela o revierta el cálculo antes de registrar un crédito.", 0, true, null);
                if (AccesoDatos.Escalar(cn, tx, ConsultaPeriodoCerrado,
                    AccesoDatos.Parametro("@Empresa", empresaId), AccesoDatos.Parametro("@Empleado", credito.EmpleadoId),
                    AccesoDatos.Parametro("@Inicio", credito.FechaInicio.Date)) != null)
                    throw new ExcepcionDatos("La fecha de inicio afectaría un periodo ya cerrado del trabajador. No se modifican nóminas históricas.", 0, true, null);

                object empleado = AccesoDatos.Escalar(cn, tx, ConsultaEmpleadoActivo,
                    AccesoDatos.Parametro("@Empleado", credito.EmpleadoId), AccesoDatos.Parametro("@Empresa", empresaId));
                if (empleado == null)
                    throw new ExcepcionDatos("El empleado no existe, está inactivo o no pertenece a la empresa seleccionada.", 0, true, null);

                if (credito.Tipo == "INFONAVIT")
                {
                    object activo = AccesoDatos.Escalar(cn, tx, ConsultaInfonavitActivo,
                        AccesoDatos.Parametro("@Empleado", credito.EmpleadoId));
                    if (activo != null)
                        throw new ExcepcionDatos("El empleado ya tiene un crédito INFONAVIT activo; el cierre no puede identificar varios créditos.", 0, true, null);
                    if (AccesoDatos.Escalar(cn, tx, ConsultaInfonavitTraslape,
                        AccesoDatos.Parametro("@Empleado", credito.EmpleadoId), AccesoDatos.Parametro("@Inicio", credito.FechaInicio.Date)) != null)
                        throw new ExcepcionDatos("El nuevo crédito INFONAVIT empieza antes de que termine la vigencia de un aviso suspendido.", 0, true, null);
                    AccesoDatos.EjecutarComando(cn, tx, InsertarInfonavit,
                        AccesoDatos.Parametro("@Empleado", credito.EmpleadoId), AccesoDatos.Parametro("@Numero", credito.Numero),
                        AccesoDatos.Parametro("@Modalidad", credito.Modalidad),
                        AccesoDatos.ParametroDecimal("@Descuento", credito.Descuento, 18, 4),
                        AccesoDatos.ParametroDecimal("@Saldo", credito.Saldo, 18, 4),
                        AccesoDatos.Parametro("@Inicio", credito.FechaInicio.Date), AccesoDatos.Parametro("@Fin", credito.FechaFin?.Date));
                }
                else if (credito.Tipo == "FONACOT")
                    AccesoDatos.EjecutarComando(cn, tx, InsertarFonacot,
                        AccesoDatos.Parametro("@Empleado", credito.EmpleadoId), AccesoDatos.Parametro("@Numero", credito.Numero),
                        AccesoDatos.ParametroDecimal("@Original", credito.MontoOriginal, 18, 2),
                        AccesoDatos.ParametroDecimal("@Saldo", credito.Saldo, 18, 2),
                        AccesoDatos.ParametroDecimal("@Descuento", credito.Descuento, 18, 2),
                        AccesoDatos.Parametro("@Inicio", credito.FechaInicio.Date), AccesoDatos.Parametro("@Fin", credito.FechaFin?.Date));
                else if (credito.Tipo == "PRESTAMO")
                    AccesoDatos.EjecutarComando(cn, tx, InsertarPrestamo,
                        AccesoDatos.Parametro("@Empleado", credito.EmpleadoId),
                        AccesoDatos.ParametroDecimal("@Original", credito.MontoOriginal, 18, 2),
                        AccesoDatos.ParametroDecimal("@Saldo", credito.Saldo, 18, 2),
                        AccesoDatos.ParametroDecimal("@Descuento", credito.Descuento, 18, 2),
                        AccesoDatos.ParametroEntero("@Periodos", credito.NumeroPeriodos),
                        AccesoDatos.Parametro("@Inicio", credito.FechaInicio.Date));
                else
                    throw new ExcepcionDatos("El tipo de crédito no es válido.", 0, true, null);
            });
        }

        /// <summary>
        /// Cambia el descuento de un crédito activo (nuevo aviso de retención, cédula o convenio). Aplica desde el primer periodo
        /// que se calcule después del cambio; los recibos cerrados conservan lo que descontaron y el estado previo queda en la bitácora.
        /// </summary>
        public void Modificar(int empresaId, CreditoEmpleado credito, int? usuarioId)
        {
            string sql = credito.Tipo == "INFONAVIT" ? ModificarInfonavit
                : credito.Tipo == "FONACOT" ? ModificarFonacot
                : credito.Tipo == "PRESTAMO" ? ModificarPrestamo : null;
            if (sql == null) throw new ExcepcionDatos("El tipo de crédito no es válido.", 0, true, null);
            AccesoDatos.EjecutarEnTransaccion((cn, tx) =>
            {
                ExigirSinNominaPendiente(cn, tx, empresaId, credito.EmpleadoId, null);
                AccesoDatos.EjecutarComando(cn, tx, sql,
                    AccesoDatos.Parametro("@Id", credito.CreditoId), AccesoDatos.Parametro("@Empleado", credito.EmpleadoId),
                    AccesoDatos.Parametro("@Modalidad", credito.Modalidad),
                    AccesoDatos.ParametroDecimal("@Descuento", credito.Descuento, 18, (byte)(credito.Tipo == "INFONAVIT" ? 4 : 2)),
                    AccesoDatos.Parametro("@Mensaje", "Modificación de " + credito.Tipo + " #" + credito.CreditoId + ": nuevo descuento " +
                        credito.Descuento.ToString(System.Globalization.CultureInfo.InvariantCulture) +
                        (credito.Tipo == "INFONAVIT" ? " (" + credito.Modalidad + ")" : "")),
                    AccesoDatos.ParametroEntero("@Usuario", usuarioId));
            });
        }

        /// <summary>
        /// Suspende un crédito. INFONAVIT deja de retenerse desde <paramref name="fecha"/> (el periodo que la contiene se prorratea);
        /// FONACOT y préstamos dejan de descontarse desde el siguiente cálculo. El historial de amortizaciones no se altera.
        /// </summary>
        public void Suspender(int empresaId, string tipo, int creditoId, int empleadoId, DateTime fecha, int? usuarioId)
        {
            string sql = tipo == "INFONAVIT" ? SuspenderInfonavit
                : tipo == "FONACOT" ? SuspenderFonacot
                : tipo == "PRESTAMO" ? SuspenderPrestamo : null;
            if (sql == null) throw new ExcepcionDatos("El tipo de crédito no es válido.", 0, true, null);
            AccesoDatos.EjecutarEnTransaccion((cn, tx) =>
            {
                ExigirSinNominaPendiente(cn, tx, empresaId, empleadoId, fecha.Date);
                AccesoDatos.EjecutarComando(cn, tx, sql,
                    AccesoDatos.Parametro("@Id", creditoId), AccesoDatos.Parametro("@Empleado", empleadoId),
                    AccesoDatos.Parametro("@Fecha", fecha.Date),
                    AccesoDatos.Parametro("@Mensaje", "Suspensión de " + tipo + " #" + creditoId + " a partir del " + fecha.ToString("yyyy-MM-dd")),
                    AccesoDatos.ParametroEntero("@Usuario", usuarioId));
            });
        }

        /// <summary>
        /// Reanuda un crédito suspendido desde <paramref name="fecha"/>: INFONAVIT reinicia su vigencia (aviso de reanudación)
        /// y FONACOT vuelve a descontar su abono a partir del siguiente cálculo.
        /// </summary>
        public void Reanudar(int empresaId, string tipo, int creditoId, int empleadoId, DateTime fecha, int? usuarioId)
        {
            string sql = tipo == "INFONAVIT" ? ReanudarInfonavit : tipo == "FONACOT" ? ReanudarFonacot : null;
            if (sql == null) throw new ExcepcionDatos("Solo se reanudan créditos INFONAVIT o FONACOT; un préstamo cancelado se registra de nuevo.", 0, true, null);
            AccesoDatos.EjecutarEnTransaccion((cn, tx) =>
            {
                ExigirSinNominaPendiente(cn, tx, empresaId, empleadoId, fecha.Date);
                if (tipo == "INFONAVIT" && AccesoDatos.Escalar(cn, tx, ConsultaInfonavitActivo, AccesoDatos.Parametro("@Empleado", empleadoId)) != null)
                    throw new ExcepcionDatos("El empleado ya tiene otro crédito INFONAVIT activo.", 0, true, null);
                AccesoDatos.EjecutarComando(cn, tx, sql,
                    AccesoDatos.Parametro("@Id", creditoId), AccesoDatos.Parametro("@Empleado", empleadoId),
                    AccesoDatos.Parametro("@Fecha", fecha.Date),
                    AccesoDatos.Parametro("@Mensaje", "Reanudación de " + tipo + " #" + creditoId + " a partir del " + fecha.ToString("yyyy-MM-dd")),
                    AccesoDatos.ParametroEntero("@Usuario", usuarioId));
            });
        }

        private static void ExigirSinNominaPendiente(SqlConnection cn, SqlTransaction tx, int empresaId, int empleadoId, DateTime? fecha)
        {
            if (AccesoDatos.Escalar(cn, tx, ConsultaEmpleadoActivo,
                AccesoDatos.Parametro("@Empleado", empleadoId), AccesoDatos.Parametro("@Empresa", empresaId)) == null)
                throw new ExcepcionDatos("El empleado no existe, está inactivo o no pertenece a la empresa seleccionada.", 0, true, null);
            if (AccesoDatos.Escalar(cn, tx, ConsultaPeriodosPendientes,
                AccesoDatos.Parametro("@Empresa", empresaId), AccesoDatos.Parametro("@Empleado", empleadoId)) != null)
                throw new ExcepcionDatos("El trabajador tiene una nómina calculada o autorizada pendiente de cierre. Ciérrela o revierta el cálculo antes de cambiar sus créditos.", 0, true, null);
            if (fecha.HasValue && AccesoDatos.Escalar(cn, tx, ConsultaPeriodoCerrado,
                AccesoDatos.Parametro("@Empresa", empresaId), AccesoDatos.Parametro("@Empleado", empleadoId),
                AccesoDatos.Parametro("@Inicio", fecha.Value)) != null)
                throw new ExcepcionDatos("La fecha afectaría un periodo ya cerrado del trabajador. No se modifican nóminas históricas.", 0, true, null);
        }
    }
}
