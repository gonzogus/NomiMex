using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;
using System.Data;

namespace NomiMex.Datos
{
    public class ReporteDAL
    {
        public HashSet<int> PeriodosConRecibos(int empresaId)
        {
            DataTable tabla = AccesoDatos.Consultar(
                "SELECT DISTINCT p.PeriodoId FROM dbo.ProcPeriodoNomina p " +
                "JOIN dbo.DocReciboNomina r ON r.PeriodoId=p.PeriodoId " +
                "WHERE p.EmpresaId=@Empresa AND r.Estatus<>'CANCELADO'",
                AccesoDatos.Parametro("@Empresa", empresaId));
            var ids = new HashSet<int>();
            foreach (DataRow fila in tabla.Rows)
                ids.Add(Convert.ToInt32(fila["PeriodoId"]));
            return ids;
        }

        /// <summary>
        /// Póliza del periodo por centro de costo y concepto SAT. El centro de costo es el del contrato vigente del trabajador
        /// en el periodo; los trabajadores sin centro asignado se agrupan aparte.
        /// </summary>
        public List<ResumenContableRenglon> ResumenContable(int periodoId)
        {
            DataTable tabla = AccesoDatos.Consultar(
                "SELECT ISNULL(cc.Centro, N'(sin centro de costo)') AS CentroCosto, d.TipoConcepto, d.ClaveConceptoSAT, MAX(d.Descripcion) AS Descripcion, " +
                "COUNT(DISTINCT r.EmpleadoId) AS Trabajadores, SUM(d.ImporteGravado) AS Gravado, SUM(d.ImporteExento) AS Exento " +
                "FROM dbo.DocReciboDetalle d INNER JOIN dbo.DocReciboNomina r ON r.ReciboId = d.ReciboId " +
                "INNER JOIN dbo.ProcPeriodoNomina p ON p.PeriodoId = r.PeriodoId " +
                "OUTER APPLY (SELECT TOP (1) c.Clave + N' - ' + c.Descripcion AS Centro FROM dbo.DocContratoEmpleado ct " +
                "             INNER JOIN dbo.CatCentroCosto c ON c.CentroCostoId = ct.CentroCostoId " +
                "             WHERE ct.EmpleadoId = r.EmpleadoId AND ct.FechaInicio <= p.FechaFin AND (ct.FechaFin IS NULL OR ct.FechaFin >= p.FechaInicio) " +
                "             ORDER BY ct.FechaInicio DESC, ct.EmpleadoContratoId DESC) cc " +
                "WHERE r.PeriodoId = @Periodo AND r.Estatus <> 'CANCELADO' " +
                "GROUP BY ISNULL(cc.Centro, N'(sin centro de costo)'), d.TipoConcepto, d.ClaveConceptoSAT " +
                "ORDER BY CentroCosto, CASE d.TipoConcepto WHEN 'P' THEN 1 WHEN 'O' THEN 2 ELSE 3 END, d.ClaveConceptoSAT",
                AccesoDatos.Parametro("@Periodo", periodoId));
            var lista = new List<ResumenContableRenglon>();
            foreach (DataRow f in tabla.Rows)
            {
                decimal gravado = Fila.Obtener<decimal>(f, "Gravado"), exento = Fila.Obtener<decimal>(f, "Exento");
                lista.Add(new ResumenContableRenglon
                {
                    CentroCosto = Fila.Obtener<string>(f, "CentroCosto"),
                    TipoConcepto = Fila.Obtener<string>(f, "TipoConcepto"),
                    ClaveSAT = Fila.Obtener<string>(f, "ClaveConceptoSAT"),
                    Descripcion = Fila.Obtener<string>(f, "Descripcion"),
                    Trabajadores = Fila.Obtener<int>(f, "Trabajadores"),
                    Gravado = gravado,
                    Exento = exento,
                    Total = gravado + exento
                });
            }
            return lista;
        }

        public List<int> EjerciciosConAcumulados(int empresaId)
        {
            DataTable tabla = AccesoDatos.Consultar(
                "SELECT DISTINCT ej.Anio FROM dbo.ProcAcumuladoMensual a " +
                "INNER JOIN dbo.CatEjercicioFiscal ej ON ej.EjercicioId = a.EjercicioId " +
                "INNER JOIN dbo.CatEmpleado e ON e.EmpleadoId = a.EmpleadoId " +
                "WHERE e.EmpresaId = @Empresa ORDER BY ej.Anio DESC",
                AccesoDatos.Parametro("@Empresa", empresaId));
            var anios = new List<int>();
            foreach (DataRow f in tabla.Rows) anios.Add(Convert.ToInt32(f["Anio"]));
            return anios;
        }

        public List<AcumuladoAnualEmpleado> AcumuladosAnuales(int empresaId, int anio)
        {
            DataTable tabla = AccesoDatos.Consultar(
                "SELECT e.EmpleadoId, e.NumeroEmpleado, " +
                "CONCAT(e.ApellidoPaterno, ' ', ISNULL(e.ApellidoMaterno + ' ', ''), e.Nombres) AS NombreEmpleado, f.RFC, " +
                "COUNT(*) AS Meses, SUM(a.TotalPercepciones) AS TotalPercepciones, SUM(a.BaseGravadaISR) AS BaseGravadaISR, " +
                "SUM(a.BaseExentaISR) AS BaseExentaISR, SUM(a.ISRRetenido) AS ISRRetenido, SUM(a.SubsidioEntregado) AS SubsidioEntregado, " +
                "SUM(a.CuotaObrera) AS CuotaObrera, SUM(a.TotalDeducciones) AS TotalDeducciones " +
                "FROM dbo.ProcAcumuladoMensual a " +
                "INNER JOIN dbo.CatEjercicioFiscal ej ON ej.EjercicioId = a.EjercicioId " +
                "INNER JOIN dbo.CatEmpleado e ON e.EmpleadoId = a.EmpleadoId " +
                "LEFT JOIN dbo.CatEmpleadoDatosFiscales f ON f.EmpleadoId = e.EmpleadoId " +
                "WHERE e.EmpresaId = @Empresa AND ej.Anio = @Anio " +
                "GROUP BY e.EmpleadoId, e.NumeroEmpleado, e.ApellidoPaterno, e.ApellidoMaterno, e.Nombres, f.RFC " +
                "ORDER BY e.ApellidoPaterno, e.ApellidoMaterno, e.Nombres, e.EmpleadoId",
                AccesoDatos.Parametro("@Empresa", empresaId), AccesoDatos.Parametro("@Anio", anio));
            var lista = new List<AcumuladoAnualEmpleado>();
            foreach (DataRow f in tabla.Rows)
                lista.Add(new AcumuladoAnualEmpleado
                {
                    EmpleadoId = Fila.Obtener<int>(f, "EmpleadoId"),
                    NumeroEmpleado = Fila.Obtener<string>(f, "NumeroEmpleado"),
                    NombreEmpleado = Fila.Obtener<string>(f, "NombreEmpleado"),
                    RFC = Fila.Obtener<string>(f, "RFC"),
                    Meses = Fila.Obtener<int>(f, "Meses"),
                    TotalPercepciones = Fila.Obtener<decimal>(f, "TotalPercepciones"),
                    BaseGravadaISR = Fila.Obtener<decimal>(f, "BaseGravadaISR"),
                    BaseExentaISR = Fila.Obtener<decimal>(f, "BaseExentaISR"),
                    ISRRetenido = Fila.Obtener<decimal>(f, "ISRRetenido"),
                    SubsidioEntregado = Fila.Obtener<decimal>(f, "SubsidioEntregado"),
                    CuotaObrera = Fila.Obtener<decimal>(f, "CuotaObrera"),
                    TotalDeducciones = Fila.Obtener<decimal>(f, "TotalDeducciones")
                });
            return lista;
        }
    }
}
