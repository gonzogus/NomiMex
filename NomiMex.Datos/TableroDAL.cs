using NomiMex.Entidades.Vistas;
using System;
using System.Data;

namespace NomiMex.Datos
{
    /// <summary>Consulta de los indicadores del tablero de inicio (una sola ida a la base).</summary>
    public class TableroDAL
    {
        private const string Consulta =
            "DECLARE @Ultimo int = (SELECT TOP 1 p.PeriodoId FROM dbo.ProcPeriodoNomina p " +
            "    WHERE p.EmpresaId = @Empresa AND p.Estatus IN ('CERRADO', 'TIMBRADO') ORDER BY p.FechaPago DESC, p.PeriodoId DESC); " +
            "SELECT " +
            " (SELECT COUNT(*) FROM dbo.CatEmpleado e WHERE e.EmpresaId = @Empresa AND e.Estatus <> 'BAJA') AS EmpleadosActivos, " +
            " (SELECT COUNT(*) FROM dbo.ProcPeriodoNomina p WHERE p.EmpresaId = @Empresa AND p.FechaInicio <= CAST(GETDATE() AS date) " +
            "     AND p.Estatus NOT IN ('CERRADO', 'TIMBRADO', 'CANCELADO')) AS PeriodosAbiertos, " +
            " (SELECT ISNULL(SUM(r.NetoPagar), 0) FROM dbo.DocReciboNomina r WHERE r.PeriodoId = @Ultimo AND r.Estatus <> 'CANCELADO') AS NetoUltimoPeriodo, " +
            " (SELECT COUNT(*) FROM dbo.DocReciboNomina r WHERE r.PeriodoId = @Ultimo AND r.Estatus <> 'CANCELADO') AS TrabajadoresUltimoPeriodo, " +
            " (SELECT FechaPago FROM dbo.ProcPeriodoNomina WHERE PeriodoId = @Ultimo) AS FechaPagoUltimoPeriodo, " +
            " (SELECT COUNT(*) FROM dbo.DocCFDINomina c WHERE c.EmpresaId = @Empresa AND c.EstadoCFDI = 1) AS CfdiPendientes, " +
            " (SELECT COUNT(*) FROM dbo.DocCFDINomina c WHERE c.EmpresaId = @Empresa AND c.EstadoCFDI = 5) AS CfdiConError, " +
            " (SELECT MAX(h.VigenciaHasta) FROM dbo.HistEmpresaCSD h WHERE h.EmpresaId = @Empresa AND h.Activo = 1) AS VigenciaCsd, " +
            " (SELECT COUNT(*) FROM dbo.CatEmpleado e " +
            "     LEFT JOIN dbo.CatEmpleadoDatosFiscales f ON f.EmpleadoId = e.EmpleadoId " +
            "     LEFT JOIN dbo.CatEmpleadoDatosIMSS i ON i.EmpleadoId = e.EmpleadoId " +
            "     WHERE e.EmpresaId = @Empresa AND e.Estatus <> 'BAJA' AND (NULLIF(f.RFC, '') IS NULL OR NULLIF(f.CURP, '') IS NULL " +
            "       OR NULLIF(f.CodigoPostal, '') IS NULL OR f.RegimenFiscalSAT IS NULL OR NULLIF(i.NSS, '') IS NULL " +
            "       OR ISNULL(i.SalarioDiarioIntegrado, 0) <= 0)) AS ExpedientesIncompletos;";

        public IndicadoresTablero Obtener(int empresaId)
        {
            DataRow f = AccesoDatos.Consultar(Consulta, AccesoDatos.Parametro("@Empresa", empresaId)).Rows[0];
            return new IndicadoresTablero
            {
                EmpleadosActivos = Fila.Obtener<int>(f, "EmpleadosActivos"),
                PeriodosAbiertos = Fila.Obtener<int>(f, "PeriodosAbiertos"),
                NetoUltimoPeriodo = Fila.Obtener<decimal>(f, "NetoUltimoPeriodo"),
                TrabajadoresUltimoPeriodo = Fila.Obtener<int>(f, "TrabajadoresUltimoPeriodo"),
                FechaPagoUltimoPeriodo = Fila.Obtener<DateTime?>(f, "FechaPagoUltimoPeriodo"),
                CfdiPendientes = Fila.Obtener<int>(f, "CfdiPendientes"),
                CfdiConError = Fila.Obtener<int>(f, "CfdiConError"),
                VigenciaCsd = Fila.Obtener<DateTime?>(f, "VigenciaCsd"),
                ExpedientesIncompletos = Fila.Obtener<int>(f, "ExpedientesIncompletos")
            };
        }
    }
}
