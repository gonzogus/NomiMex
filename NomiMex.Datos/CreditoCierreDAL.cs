using System;
using System.Data;
using System.Data.SqlClient;

namespace NomiMex.Datos
{
    internal static class CreditoCierreDAL
    {
        private const string ConsultaAmortizaciones =
            "SELECT r.EmpleadoId, e.NumeroEmpleado, r.Estatus, " +
            "ISNULL(d.Infonavit,0) AS Infonavit, ISNULL(d.Fonacot,0) AS Fonacot, ISNULL(d.Prestamo,0) AS Prestamo, " +
            "ISNULL(d.ManualInfonavit,0) AS ManualInfonavit, ISNULL(d.ManualFonacot,0) AS ManualFonacot, " +
            "ISNULL(d.ManualPrestamo,0) AS ManualPrestamo, " +
            "inf.Total AS CreditosInfonavit, inf.Saldo AS SaldoInfonavit, " +
            "fon.Total AS CreditosFonacot, ISNULL(fon.Abono,0) AS AbonoFonacot, " +
            "pre.Total AS PrestamosActivos, ISNULL(pre.Abono,0) AS AbonoPrestamos " +
            "FROM dbo.DocReciboNomina r " +
            "JOIN dbo.ProcPeriodoNomina p ON p.PeriodoId=r.PeriodoId " +
            "JOIN dbo.CatEmpleado e ON e.EmpleadoId=r.EmpleadoId AND e.EmpresaId=p.EmpresaId " +
            "OUTER APPLY (SELECT " +
            "SUM(CASE WHEN TipoConcepto='D' AND ClaveConceptoSAT='010' THEN ImporteGravado ELSE 0 END) AS Infonavit, " +
            "SUM(CASE WHEN TipoConcepto='D' AND ClaveConceptoSAT='011' THEN ImporteGravado ELSE 0 END) AS Fonacot, " +
            "SUM(CASE WHEN TipoConcepto='D' AND ClaveConceptoSAT='012' THEN ImporteGravado ELSE 0 END) AS Prestamo, " +
            "SUM(CASE WHEN TipoConcepto='D' AND ClaveConceptoSAT='010' AND EsIncidencia=1 THEN ImporteGravado ELSE 0 END) AS ManualInfonavit, " +
            "SUM(CASE WHEN TipoConcepto='D' AND ClaveConceptoSAT='011' AND EsIncidencia=1 THEN ImporteGravado ELSE 0 END) AS ManualFonacot, " +
            "SUM(CASE WHEN TipoConcepto='D' AND ClaveConceptoSAT='012' AND EsIncidencia=1 THEN ImporteGravado ELSE 0 END) AS ManualPrestamo " +
            "FROM dbo.DocReciboDetalle WHERE ReciboId=r.ReciboId) d " +
            "OUTER APPLY (SELECT COUNT(*) AS Total, MIN(c.SaldoPendiente) AS Saldo " +
            "FROM dbo.ProcCreditoInfonavit c WITH (UPDLOCK,HOLDLOCK) " +
            "WHERE c.EmpleadoId=r.EmpleadoId AND c.Activo=1 AND c.Estatus IN ('ACTIVO','SUSPENDIDO') " +
            "AND c.FechaInicio<=p.FechaFin AND (c.FechaFin IS NULL OR c.FechaFin>=p.FechaInicio)) inf " +
            "OUTER APPLY (SELECT COUNT(*) AS Total, " +
            "SUM(CASE WHEN f.SaldoActual>=f.DescuentoPeriodo THEN f.DescuentoPeriodo ELSE f.SaldoActual END) AS Abono " +
            "FROM dbo.ProcCreditoFonacot f WITH (UPDLOCK,HOLDLOCK) " +
            "WHERE f.EmpleadoId=r.EmpleadoId AND f.Activo=1 AND f.SaldoActual>0 AND f.FechaInicio<=p.FechaFin) fon " +
            "OUTER APPLY (SELECT COUNT(*) AS Total, " +
            "SUM(CASE WHEN pr.SaldoRestante>=pr.DescuentoPorPeriodo THEN pr.DescuentoPorPeriodo ELSE pr.SaldoRestante END) AS Abono " +
            "FROM dbo.ProcPrestamo pr WITH (UPDLOCK,HOLDLOCK) " +
            "WHERE pr.EmpleadoId=r.EmpleadoId AND pr.Estatus='ACTIVO' AND CAST(pr.FechaAlta AS date)<=p.FechaFin) pre " +
            "WHERE r.PeriodoId=@Periodo";

        // Un crédito sin saldo queda liquidado: deja de descontarse y de amortizarse en los periodos siguientes
        private const string ActualizarSaldoInfonavit =
            "UPDATE c SET SaldoPendiente=a.SaldoNuevo, " +
            "Estatus=CASE WHEN a.SaldoNuevo<=0 THEN 'LIQUIDADO' ELSE c.Estatus END, " +
            "Activo=CASE WHEN a.SaldoNuevo<=0 THEN 0 ELSE c.Activo END, " +
            "FechaFin=CASE WHEN a.SaldoNuevo<=0 THEN ISNULL(c.FechaFin, (SELECT p.FechaFin FROM dbo.ProcPeriodoNomina p WHERE p.PeriodoId=@Periodo)) ELSE c.FechaFin END " +
            "FROM dbo.ProcCreditoInfonavit c JOIN dbo.ProcAmortizacionCredito a " +
            "ON a.ReferenciaId=c.CreditoId AND a.TipoCredito='INFONAVIT' " +
            "WHERE a.PeriodoId=@Periodo AND a.SaldoAnterior>0 AND c.SaldoPendiente=a.SaldoAnterior";

        internal static void Cerrar(SqlConnection cn, SqlTransaction tx, int periodoId)
        {
            object periodo = AccesoDatos.Escalar(cn, tx,
                "SELECT PeriodoId FROM dbo.ProcPeriodoNomina WITH (UPDLOCK,HOLDLOCK) " +
                "WHERE PeriodoId=@Periodo AND Estatus='AUTORIZADO'", AccesoDatos.Parametro("@Periodo", periodoId));
            if (periodo == null)
                throw new ExcepcionDatos("El periodo ya no está autorizado para su cierre.", 0, true, null);

            object anteriores = AccesoDatos.Escalar(cn, tx,
                "SELECT COUNT(*) FROM dbo.ProcAmortizacionCredito WITH (UPDLOCK,HOLDLOCK) WHERE PeriodoId=@Periodo",
                AccesoDatos.Parametro("@Periodo", periodoId));
            if (Convert.ToInt32(anteriores) != 0)
                throw new ExcepcionDatos("El periodo ya tiene amortizaciones registradas. Revise la bitácora antes de cerrarlo.", 0, true, null);

            DataTable recibos = AccesoDatos.Consultar(cn, tx, ConsultaAmortizaciones, AccesoDatos.Parametro("@Periodo", periodoId));
            ValidarAmortizaciones(recibos);
            AccesoDatos.EjecutarSP(cn, tx, "dbo.sp_CerrarPeriodo", AccesoDatos.Parametro("@PeriodoId", periodoId));
            AccesoDatos.EjecutarComando(cn, tx, ActualizarSaldoInfonavit, AccesoDatos.Parametro("@Periodo", periodoId));
        }

        private static void ValidarAmortizaciones(DataTable recibos)
        {
            foreach (DataRow fila in recibos.Rows)
            {
                string empleado = Fila.Obtener<string>(fila, "NumeroEmpleado");
                decimal infonavit = Fila.Obtener<decimal>(fila, "Infonavit");
                decimal fonacot = Fila.Obtener<decimal>(fila, "Fonacot");
                decimal prestamo = Fila.Obtener<decimal>(fila, "Prestamo");
                int infActivos = Fila.Obtener<int>(fila, "CreditosInfonavit");
                int fonActivos = Fila.Obtener<int>(fila, "CreditosFonacot");
                int prestamosActivos = Fila.Obtener<int>(fila, "PrestamosActivos");
                string error = null;

                if (Fila.Obtener<string>(fila, "Estatus") == "CANCELADO" &&
                    ((infonavit > 0m && infActivos > 0) || (fonacot > 0m && fonActivos > 0) ||
                     (prestamo > 0m && prestamosActivos > 0)))
                    error = "el recibo cancelado contiene descuentos que afectarían créditos";
                else if (infonavit > Fila.Obtener<decimal>(fila, "ManualInfonavit") && infActivos == 0)
                    error = "el recibo descuenta INFONAVIT, pero ya no hay un crédito activo que amortizar";
                else if (fonacot > Fila.Obtener<decimal>(fila, "ManualFonacot") && fonActivos == 0)
                    error = "el recibo descuenta FONACOT, pero ya no hay créditos activos que amortizar";
                else if (prestamo > Fila.Obtener<decimal>(fila, "ManualPrestamo") && prestamosActivos == 0)
                    error = "el recibo descuenta préstamos, pero ya no hay préstamos activos que amortizar";
                else if (infonavit > 0m && infActivos > 0)
                {
                    decimal? saldo = Fila.Obtener<decimal?>(fila, "SaldoInfonavit");
                    if (infActivos != 1)
                        error = "hay más de un crédito INFONAVIT vigente en el periodo y el descuento no identifica a cuál corresponde";
                    else if (Fila.Obtener<decimal>(fila, "ManualInfonavit") > 0m)
                        error = "el descuento INFONAVIT mezcla una incidencia manual con un crédito registrado";
                    else if (!saldo.HasValue || saldo.Value <= 0m || infonavit > saldo.Value)
                        error = "el saldo INFONAVIT es desconocido, está liquidado o es menor que el descuento";
                }

                if (error == null && fonacot > 0m && fonActivos > 0)
                {
                    if (Fila.Obtener<decimal>(fila, "ManualFonacot") > 0m)
                        error = "el descuento FONACOT mezcla una incidencia manual con créditos registrados";
                    else if (fonacot != Fila.Obtener<decimal>(fila, "AbonoFonacot"))
                        error = "el descuento FONACOT no coincide con los abonos pendientes";
                }

                if (error == null && prestamo > 0m && prestamosActivos > 0)
                {
                    if (Fila.Obtener<decimal>(fila, "ManualPrestamo") > 0m)
                        error = "el descuento de préstamo mezcla una incidencia manual con préstamos registrados";
                    else if (prestamo != Fila.Obtener<decimal>(fila, "AbonoPrestamos"))
                        error = "el descuento de préstamo no coincide con los abonos pendientes";
                }

                if (error != null)
                    throw new ExcepcionDatos("No se puede cerrar la nómina del empleado " + empleado + ": " + error + ".", 0, true, null);
            }
        }
    }
}
