using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace NomiMex.Datos
{
    /// <summary>
    /// CFDI de nómina (DocCFDINomina) de periodos cerrados: preparación y sellado, registro del timbre o del error del PAC,
    /// cancelación y bitácora (LogCFDIEvento). Los estados siguen CatEstadoCFDI: 1 pendiente, 2 timbrado, 3 cancelado,
    /// 4 en proceso de cancelación y 5 error.
    /// </summary>
    public class CfdiDAL
    {
        private const string Listado =
            "SELECT c.CFDIId, c.ReciboId, e.NumeroEmpleado, " +
            "CONCAT(e.ApellidoPaterno, ' ', ISNULL(e.ApellidoMaterno + ' ', ''), e.Nombres) AS NombreEmpleado, " +
            "COALESCE(r.SnapshotRFCReceptor, f.RFC) AS RFC, r.NetoPagar, c.EstadoCFDI, ec.Clave AS Estado, c.Serie, c.Folio, " +
            "c.FechaEmision, CAST(CASE WHEN c.SelloDigital IS NULL THEN 0 ELSE 1 END AS bit) AS Sellado, c.UUID, c.FechaTimbrado, " +
            "CAST(c.IntentosTimbrado AS int) AS IntentosTimbrado, c.PACMensaje " +
            "FROM dbo.DocCFDINomina c " +
            "INNER JOIN dbo.DocReciboNomina r ON r.ReciboId = c.ReciboId " +
            "INNER JOIN dbo.CatEmpleado e ON e.EmpleadoId = r.EmpleadoId " +
            "INNER JOIN dbo.CatEstadoCFDI ec ON ec.EstadoCFDIId = c.EstadoCFDI " +
            "LEFT JOIN dbo.CatEmpleadoDatosFiscales f ON f.EmpleadoId = e.EmpleadoId " +
            "WHERE r.PeriodoId = @Periodo AND c.EmpresaId = @Empresa " +
            "ORDER BY e.ApellidoPaterno, e.ApellidoMaterno, e.Nombres, c.CFDIId";

        // Bloquea el CFDI y valida que pueda sellarse. Un recibo ya timbrado solo admite un CFDI sustituto relacionado (04).
        private const string ValidarPreparacion =
            "DECLARE @Estado int, @Recibo int, @EstRecibo nvarchar(20), @EstPeriodo nvarchar(20); " +
            "SELECT @Estado = c.EstadoCFDI, @Recibo = c.ReciboId, @EstRecibo = r.Estatus, @EstPeriodo = p.Estatus " +
            "FROM dbo.DocCFDINomina c WITH (UPDLOCK, HOLDLOCK) " +
            "INNER JOIN dbo.DocReciboNomina r ON r.ReciboId = c.ReciboId " +
            "INNER JOIN dbo.ProcPeriodoNomina p ON p.PeriodoId = r.PeriodoId " +
            "WHERE c.CFDIId = @Id AND c.EmpresaId = @Empresa AND p.EmpresaId = @Empresa; " +
            "IF @Recibo IS NULL THROW 51060, N'El CFDI no existe en la empresa activa.', 1; " +
            "IF @Estado NOT IN (1, 5) THROW 51061, N'Solo se sellan CFDI pendientes o con error de timbrado.', 1; " +
            "IF @EstRecibo NOT IN ('AUTORIZADO', 'TIMBRADO') OR @EstPeriodo NOT IN ('CERRADO', 'TIMBRADO') " +
            "    THROW 51062, N'El recibo debe estar autorizado y su periodo cerrado.', 1; " +
            "IF EXISTS (SELECT 1 FROM dbo.DocCFDINomina o WHERE o.ReciboId = @Recibo AND o.CFDIId <> @Id AND o.EstadoCFDI IN (1, 5)) " +
            "    THROW 51063, N'El recibo tiene otro CFDI pendiente de timbrar.', 1; " +
            "IF EXISTS (SELECT 1 FROM dbo.DocCFDINomina o WHERE o.ReciboId = @Recibo AND o.CFDIId <> @Id AND o.EstadoCFDI IN (2, 4) " +
            "           AND NOT EXISTS (SELECT 1 FROM dbo.RelCFDIRelacionado x WHERE x.CFDIId = @Id AND x.UUIDRelacionado = o.UUID)) " +
            "    THROW 51064, N'El recibo ya está timbrado; solo se admite un CFDI que lo sustituya.', 1;";

        // Congela en el recibo los datos fiscales vigentes que aún no se hayan guardado.
        private const string CongelarSnapshots =
            "UPDATE r SET " +
            " SnapshotRFCEmisor = COALESCE(r.SnapshotRFCEmisor, em.RFC), " +
            " SnapshotNombreEmisor = COALESCE(r.SnapshotNombreEmisor, em.RazonSocial), " +
            " SnapshotRegimenFiscalEmisor = COALESCE(r.SnapshotRegimenFiscalEmisor, rf.Clave), " +
            " SnapshotRegistroPatronal = COALESCE(r.SnapshotRegistroPatronal, NULLIF(em.RegistroPatronal, '')), " +
            " SnapshotRfcPatronOrigen = COALESCE(r.SnapshotRfcPatronOrigen, NULLIF(em.RfcPatronOrigen, '')), " +
            " SnapshotOrigenRecurso = COALESCE(r.SnapshotOrigenRecurso, NULLIF(em.ClaveOrigenRecurso, '')), " +
            " SnapshotMontoRecursoPropio = COALESCE(r.SnapshotMontoRecursoPropio, em.MontoRecursoPropio), " +
            " SnapshotRFCReceptor = COALESCE(r.SnapshotRFCReceptor, f.RFC), " +
            " SnapshotNombreReceptor = COALESCE(r.SnapshotNombreReceptor, " +
            "     UPPER(LTRIM(RTRIM(CONCAT(e.Nombres, ' ', e.ApellidoPaterno, ' ' + e.ApellidoMaterno))))), " +
            " SnapshotCURPReceptor = COALESCE(r.SnapshotCURPReceptor, f.CURP), " +
            " SnapshotCodigoPostalReceptor = COALESCE(r.SnapshotCodigoPostalReceptor, f.CodigoPostal), " +
            " SnapshotRegimenFiscalReceptor = COALESCE(r.SnapshotRegimenFiscalReceptor, CAST(f.RegimenFiscalSAT AS nvarchar(3))), " +
            " SnapshotClaveEntFed = COALESCE(r.SnapshotClaveEntFed, f.ClaveEntidadFederativa, em.ClaveEntidadFederativa), " +
            " SnapshotNumEmpleado = COALESCE(r.SnapshotNumEmpleado, e.NumeroEmpleado), " +
            " SnapshotNSS = COALESCE(r.SnapshotNSS, i.NSS), " +
            " SnapshotFechaIngreso = COALESCE(r.SnapshotFechaIngreso, e.FechaIngreso), " +
            " SnapshotBanco = COALESCE(r.SnapshotBanco, b.Clave), " +
            " SnapshotCuentaBancaria = COALESCE(r.SnapshotCuentaBancaria, cta.CLABE) " +
            "FROM dbo.DocReciboNomina r " +
            "INNER JOIN dbo.DocCFDINomina c ON c.ReciboId = r.ReciboId " +
            "INNER JOIN dbo.CatEmpresa em ON em.EmpresaId = c.EmpresaId " +
            "INNER JOIN dbo.CatEmpleado e ON e.EmpleadoId = r.EmpleadoId " +
            "LEFT JOIN dbo.CatSatRegimenFiscal rf ON rf.RegimenFiscalId = em.RegimenFiscalId " +
            "LEFT JOIN dbo.CatEmpleadoDatosFiscales f ON f.EmpleadoId = e.EmpleadoId " +
            "LEFT JOIN dbo.CatEmpleadoDatosIMSS i ON i.EmpleadoId = e.EmpleadoId " +
            "OUTER APPLY (SELECT TOP 1 x.CLABE, x.BancoId FROM dbo.CatEmpleadoBancoCuenta x " +
            "             WHERE x.EmpleadoId = e.EmpleadoId AND x.Activa = 1 AND ISNULL(x.ClaveFormaPago, '03') IN ('03', '99') " +
            "             ORDER BY x.BancoCuentaId DESC) cta " +
            "LEFT JOIN dbo.CatSatBanco b ON b.BancoId = cta.BancoId " +
            "WHERE c.CFDIId = @Id;";

        // Nodos complementarios del complemento de nómina que el cálculo no desglosa. Se derivan una sola vez de las
        // incidencias capturadas y del detalle del recibo; los ya registrados se respetan.
        private const string CompletarNodos =
            "DECLARE @R int = (SELECT ReciboId FROM dbo.DocCFDINomina WHERE CFDIId = @Id); " +
            "DECLARE @P int, @Emp int, @SD decimal(18,4), @Ingreso date, @Fin date; " +
            "SELECT @P = PeriodoId, @Emp = EmpleadoId, @SD = SnapshotSalarioDiario, @Ingreso = SnapshotFechaIngreso, @Fin = SnapshotFechaFinalPago " +
            "FROM dbo.DocReciboNomina WHERE ReciboId = @R; " +
            // Subsidio para el empleo: el causado es al menos el entregado
            "INSERT INTO dbo.DocReciboOtroPago (DetalleId, SubsidioCausado) " +
            "SELECT d.DetalleId, d.ImporteGravado + d.ImporteExento FROM dbo.DocReciboDetalle d " +
            "WHERE d.ReciboId = @R AND d.TipoConcepto = 'O' AND d.ClaveConceptoSAT = '002' " +
            "  AND NOT EXISTS (SELECT 1 FROM dbo.DocReciboOtroPago o WHERE o.DetalleId = d.DetalleId); " +
            // Saldo a favor del ajuste anual compensado (otro pago 004): saldo determinado, su ejercicio y lo que queda por compensar
            "INSERT INTO dbo.DocReciboOtroPago (DetalleId, SaldoAFavor, Anio, RemanenteSalFav) " +
            "SELECT d.DetalleId, aj.DiferenciaFavorTrab, aj.Anio, " +
            "  CASE WHEN aj.DiferenciaFavorTrab > d.ImporteGravado + d.ImporteExento THEN aj.DiferenciaFavorTrab - (d.ImporteGravado + d.ImporteExento) ELSE 0 END " +
            "FROM dbo.DocReciboDetalle d " +
            "CROSS APPLY (SELECT TOP (1) x.DiferenciaFavorTrab, ej.Anio FROM dbo.ProcAjusteAnualISR x " +
            "             INNER JOIN dbo.CatEjercicioFiscal ej ON ej.EjercicioId = x.EjercicioId " +
            "             WHERE x.EmpleadoId = @Emp AND x.Aplicado = 1 AND x.DiferenciaFavorTrab > 0 AND ej.Anio < YEAR(@Fin) " +
            "             ORDER BY ej.Anio DESC) aj " +
            "WHERE d.ReciboId = @R AND d.TipoConcepto = 'O' AND d.ClaveConceptoSAT = '004' " +
            "  AND NOT EXISTS (SELECT 1 FROM dbo.DocReciboOtroPago o WHERE o.DetalleId = d.DetalleId); " +
            // Horas extra: horas y días capturados como incidencia; el tipo de horas viene del concepto de percepción
            "INSERT INTO dbo.DocReciboHorasExtra (DetalleId, Dias, TipoHoras, HorasExtra, ImportePagado) " +
            "SELECT d.DetalleId, " +
            "  CASE WHEN ISNULL(h.Dias, 0) > 0 THEN h.Dias ELSE CEILING(ISNULL(NULLIF(h.Horas, 0), ISNULL(d.Cantidad, 1)) / 3.0) END, " +
            "  ISNULL(th.Clave, '01'), CEILING(ISNULL(NULLIF(h.Horas, 0), ISNULL(NULLIF(d.Cantidad, 0), 1))), d.ImporteGravado + d.ImporteExento " +
            "FROM dbo.DocReciboDetalle d " +
            "LEFT JOIN dbo.CatConcepto cc ON cc.ClaveSAT = d.ClaveConceptoSAT AND cc.TipoConcepto = d.TipoConcepto " +
            "LEFT JOIN dbo.CatSatTipoHoras th ON th.TipoHorasId = cc.TipoHorasId " +
            "OUTER APPLY (SELECT COUNT(DISTINCT pi.FechaIncidencia) AS Dias, SUM(pi.CantidadOValor) AS Horas " +
            "             FROM dbo.ProcIncidencias pi INNER JOIN dbo.CatConcepto ci ON ci.ConceptoId = pi.IdConceptoSAT " +
            "             WHERE pi.IdPeriodo = @P AND pi.IdEmpleado = @Emp AND pi.Estatus = 'ACTIVA' " +
            "               AND ci.TipoConcepto = 'I' AND ci.ClaveSAT = '019') h " +
            "WHERE d.ReciboId = @R AND d.TipoConcepto = 'P' AND d.ClaveConceptoSAT = '019' " +
            "  AND d.ImporteGravado + d.ImporteExento > 0 " +
            "  AND NOT EXISTS (SELECT 1 FROM dbo.DocReciboHorasExtra x WHERE x.DetalleId = d.DetalleId); " +
            // Incapacidades del periodo (INC01-INC04; la incidencia genérica 006 es enfermedad general)
            "IF NOT EXISTS (SELECT 1 FROM dbo.DocReciboIncapacidad WHERE ReciboId = @R) " +
            "   AND EXISTS (SELECT 1 FROM dbo.DocReciboDetalle WHERE ReciboId = @R " +
            "               AND ((TipoConcepto = 'D' AND ClaveConceptoSAT = '006') OR (TipoConcepto = 'P' AND ClaveConceptoSAT = '014'))) " +
            "BEGIN " +
            "  DECLARE @Inc TABLE (Tipo nvarchar(2), Dias int); " +
            "  INSERT INTO @Inc SELECT CASE WHEN ci.ClaveSAT LIKE 'INC0[1-4]' THEN RIGHT(ci.ClaveSAT, 2) ELSE '02' END, " +
            "         CAST(CEILING(SUM(pi.CantidadOValor)) AS int) " +
            "  FROM dbo.ProcIncidencias pi INNER JOIN dbo.CatConcepto ci ON ci.ConceptoId = pi.IdConceptoSAT " +
            "  WHERE pi.IdPeriodo = @P AND pi.IdEmpleado = @Emp AND pi.Estatus = 'ACTIVA' AND ci.TipoConcepto = 'I' " +
            "    AND (ci.ClaveSAT LIKE 'INC0[1-4]' OR ci.ClaveSAT = '006') " +
            "  GROUP BY CASE WHEN ci.ClaveSAT LIKE 'INC0[1-4]' THEN RIGHT(ci.ClaveSAT, 2) ELSE '02' END " +
            "  HAVING SUM(pi.CantidadOValor) > 0; " +
            "  DECLARE @Descuento decimal(18,2) = (SELECT SUM(ImporteGravado + ImporteExento) FROM dbo.DocReciboDetalle " +
            "                                      WHERE ReciboId = @R AND TipoConcepto = 'D' AND ClaveConceptoSAT = '006'); " +
            "  INSERT INTO dbo.DocReciboIncapacidad (ReciboId, DiasIncapacidad, TipoIncapacidad, ImporteMonetario) " +
            "  SELECT @R, Dias, Tipo, CASE WHEN (SELECT COUNT(*) FROM @Inc) = 1 THEN @Descuento END FROM @Inc; " +
            "END; " +
            // Separación e indemnización (LISR art. 93 XIII y 96): acumulable hasta el último sueldo mensual ordinario
            "IF NOT EXISTS (SELECT 1 FROM dbo.DocReciboSeparacionIndemnizacion WHERE ReciboId = @R) " +
            "BEGIN " +
            "  DECLARE @Pagado decimal(18,2), @Gravado decimal(18,2); " +
            "  SELECT @Pagado = SUM(ImporteGravado + ImporteExento), @Gravado = SUM(ImporteGravado) FROM dbo.DocReciboDetalle " +
            "  WHERE ReciboId = @R AND TipoConcepto = 'P' AND ClaveConceptoSAT IN ('022', '023', '025'); " +
            "  IF @Pagado > 0 " +
            "  BEGIN " +
            "    DECLARE @Meses int = DATEDIFF(MONTH, @Ingreso, @Fin) - CASE WHEN DAY(@Fin) < DAY(@Ingreso) THEN 1 ELSE 0 END; " +
            "    DECLARE @Mensual decimal(18,2) = ROUND(ISNULL(@SD, 0) * 30, 2); " +
            "    DECLARE @Acumulable decimal(18,2) = CASE WHEN @Mensual < @Gravado THEN @Mensual ELSE @Gravado END; " +
            "    INSERT INTO dbo.DocReciboSeparacionIndemnizacion (ReciboId, TotalPagado, NumAniosServicio, UltimoSueldoMensOrd, " +
            "        IngresoAcumulable, IngresoNoAcumulable) " +
            "    VALUES (@R, @Pagado, CASE WHEN @Meses < 0 THEN 0 ELSE @Meses / 12 + CASE WHEN @Meses % 12 >= 6 THEN 1 ELSE 0 END END, " +
            "        @Mensual, @Acumulable, @Gravado - @Acumulable); " +
            "  END " +
            "END;";

        private const string Encabezado =
            "SELECT c.CFDIId, c.ReciboId, c.EmpresaId, c.EstadoCFDI, r.Estatus AS EstatusRecibo, p.Estatus AS EstatusPeriodo, " +
            "c.Serie, c.Folio, c.FechaEmision, c.NoCertificadoEmisor, " +
            "COALESCE(c.LugarExpedicionSnap, NULLIF(em.LugarExpedicion, ''), em.CodigoPostal) AS LugarExpedicion, " +
            "c.CadenaOriginal, c.SelloDigital, c.XMLTimbrado, c.UUID, " +
            "r.SnapshotRFCEmisor, r.SnapshotNombreEmisor, r.SnapshotRegimenFiscalEmisor, em.CURP AS EmisorCurp, " +
            "r.SnapshotRegistroPatronal, r.SnapshotRfcPatronOrigen, r.SnapshotOrigenRecurso, r.SnapshotMontoRecursoPropio, " +
            "r.SnapshotRFCReceptor, r.SnapshotNombreReceptor, r.SnapshotCodigoPostalReceptor, r.SnapshotRegimenFiscalReceptor, " +
            "r.SnapshotCURPReceptor, r.SnapshotNSS, r.SnapshotFechaIngreso, r.AntiguedadSemanas, r.SnapshotTipoContrato, " +
            "r.SnapshotSindicalizado, r.SnapshotTipoJornada, r.SnapshotTipoRegimen, r.SnapshotNumEmpleado, r.SnapshotDepartamento, " +
            "r.SnapshotPuesto, rp.Clave AS RiesgoPuesto, r.SnapshotPeriodicidadPago, r.SnapshotBanco, r.SnapshotCuentaBancaria, " +
            "r.SnapshotSBC, r.SnapshotSDI, r.SnapshotClaveEntFed, r.TipoNomina, r.SnapshotFechaPago, r.SnapshotFechaInicialPago, " +
            "r.SnapshotFechaFinalPago, r.SnapshotDiasPagados, r.TotalPercepciones, r.TotalDeducciones, r.TotalOtrosPagos " +
            "FROM dbo.DocCFDINomina c " +
            "INNER JOIN dbo.DocReciboNomina r ON r.ReciboId = c.ReciboId " +
            "INNER JOIN dbo.ProcPeriodoNomina p ON p.PeriodoId = r.PeriodoId " +
            "INNER JOIN dbo.CatEmpresa em ON em.EmpresaId = c.EmpresaId " +
            "LEFT JOIN dbo.CatEmpleadoDatosIMSS i ON i.EmpleadoId = r.EmpleadoId " +
            "LEFT JOIN dbo.CatSatRiesgoPuesto rp ON rp.RiesgoPuestoId = COALESCE(i.TipoRiesgo, em.RiesgoPuestoId) " +
            "WHERE c.CFDIId = @Id AND c.EmpresaId = @Empresa";

        private const string Partidas =
            "SELECT d.DetalleId, d.TipoConcepto, d.ClaveConceptoSAT, d.Descripcion, d.ImporteGravado, d.ImporteExento, " +
            "o.SubsidioCausado, o.SaldoAFavor, o.Anio, o.RemanenteSalFav, a.ValorMercado, a.PrecioAlOtorgarse " +
            "FROM dbo.DocReciboDetalle d " +
            "LEFT JOIN dbo.DocReciboOtroPago o ON o.DetalleId = d.DetalleId " +
            "LEFT JOIN dbo.DocReciboAccionesTitulos a ON a.DetalleId = d.DetalleId " +
            "WHERE d.ReciboId = @Recibo " +
            "ORDER BY CASE d.TipoConcepto WHEN 'P' THEN 0 WHEN 'D' THEN 1 ELSE 2 END, d.DetalleId; " +
            "SELECT h.DetalleId, h.Dias, h.TipoHoras, h.HorasExtra, h.ImportePagado FROM dbo.DocReciboHorasExtra h " +
            "INNER JOIN dbo.DocReciboDetalle d ON d.DetalleId = h.DetalleId WHERE d.ReciboId = @Recibo ORDER BY h.HorasExtraId; " +
            "SELECT DiasIncapacidad, TipoIncapacidad, ImporteMonetario FROM dbo.DocReciboIncapacidad " +
            "WHERE ReciboId = @Recibo ORDER BY IncapacidadReciboId; " +
            "SELECT TotalPagado, NumAniosServicio, UltimoSueldoMensOrd, IngresoAcumulable, IngresoNoAcumulable " +
            "FROM dbo.DocReciboSeparacionIndemnizacion WHERE ReciboId = @Recibo; " +
            "SELECT TotalUnaExhibicion, TotalParcialidad, MontoDiario, IngresoAcumulable, IngresoNoAcumulable " +
            "FROM dbo.DocReciboJubilacionPensionRetiro WHERE ReciboId = @Recibo; " +
            "SELECT TipoRelacion, UUIDRelacionado FROM dbo.RelCFDIRelacionado WHERE CFDIId = @Id ORDER BY TipoRelacion, UUIDRelacionado;";

        private const string GuardarSello =
            "UPDATE dbo.DocCFDINomina SET FechaEmision = @Fecha, LugarExpedicionSnap = @Lugar, NoCertificadoEmisor = @NoCertificado, " +
            "    CadenaOriginal = @Cadena, SelloDigital = @Sello, SubsidioCausado = @Subsidio, EstadoCFDI = 1, " +
            "    ProximoReintento = NULL, PACCodigoError = NULL " +
            "WHERE CFDIId = @Id; " +
            "MERGE dbo.DocCFDIConcepto AS t USING (SELECT @Id AS CFDIId) AS s ON t.CFDIId = s.CFDIId " +
            "WHEN MATCHED THEN UPDATE SET ValorUnitario = @SubTotal, Importe = @SubTotal, Descuento = @Descuento " +
            "WHEN NOT MATCHED THEN INSERT (CFDIId, ValorUnitario, Importe, Descuento) VALUES (@Id, @SubTotal, @SubTotal, @Descuento); " +
            "INSERT INTO dbo.LogCFDIEvento (CFDIId, TipoEvento, EstadoAnterior, EstadoNuevo, Detalle, Usuario) " +
            "VALUES (@Id, 'SELLADO', @EstadoAnterior, 'PENDIENTE', LEFT(CONCAT(N'Sellado con el certificado ', @NoCertificado, " +
            "    N'; serie ', ISNULL(@Serie, N'(sin serie)'), N' folio ', @Folio), 500), @Usuario);";

        private const string RegistrarTimbreSql =
            "DECLARE @Recibo int, @Periodo int; " +
            "SELECT @Recibo = c.ReciboId, @Periodo = r.PeriodoId FROM dbo.DocCFDINomina c WITH (UPDLOCK, HOLDLOCK) " +
            "INNER JOIN dbo.DocReciboNomina r ON r.ReciboId = c.ReciboId " +
            "WHERE c.CFDIId = @Id AND c.EmpresaId = @Empresa AND c.EstadoCFDI IN (1, 5) AND c.SelloDigital IS NOT NULL; " +
            "IF @Recibo IS NULL THROW 51065, N'El CFDI no está sellado y pendiente de timbrar en la empresa activa.', 1; " +
            "UPDATE dbo.DocCFDINomina SET EstadoCFDI = 2, UUID = @UUID, FechaTimbrado = @FechaTimbrado, SelloSAT = @SelloSAT, " +
            "    NoCertificadoSAT = @NoCertificadoSAT, RfcProvCertif = @RfcProv, CadenaOriginalSAT = @CadenaSAT, XMLTimbrado = @Xml, " +
            "    IntentosTimbrado = IntentosTimbrado + 1, UltimoIntentoTimbrado = GETDATE(), ProximoReintento = NULL, " +
            "    PACCodigoError = NULL, PACMensaje = NULL " +
            "WHERE CFDIId = @Id; " +
            "UPDATE dbo.DocReciboNomina SET Estatus = 'TIMBRADO' WHERE ReciboId = @Recibo AND Estatus = 'AUTORIZADO'; " +
            "IF NOT EXISTS (SELECT 1 FROM dbo.DocCFDINomina c INNER JOIN dbo.DocReciboNomina r ON r.ReciboId = c.ReciboId " +
            "               WHERE r.PeriodoId = @Periodo AND c.EstadoCFDI IN (1, 5)) " +
            "    UPDATE dbo.ProcPeriodoNomina SET Estatus = 'TIMBRADO' WHERE PeriodoId = @Periodo AND Estatus = 'CERRADO'; " +
            "INSERT INTO dbo.LogCFDIEvento (CFDIId, TipoEvento, EstadoAnterior, EstadoNuevo, Detalle, Usuario) " +
            "VALUES (@Id, 'TIMBRADO', 'PENDIENTE', 'TIMBRADO', CONCAT(N'UUID ', @UUID), @Usuario);";

        private const string RegistrarErrorSql =
            "DECLARE @Anterior nvarchar(20) = (SELECT ec.Clave FROM dbo.DocCFDINomina c WITH (UPDLOCK, HOLDLOCK) " +
            "    INNER JOIN dbo.CatEstadoCFDI ec ON ec.EstadoCFDIId = c.EstadoCFDI " +
            "    WHERE c.CFDIId = @Id AND c.EmpresaId = @Empresa AND c.EstadoCFDI IN (1, 5)); " +
            "IF @Anterior IS NULL THROW 51066, N'El CFDI no está pendiente de timbrar en la empresa activa.', 1; " +
            "UPDATE dbo.DocCFDINomina SET EstadoCFDI = 5, PACCodigoError = LEFT(@Codigo, 10), PACMensaje = LEFT(@Mensaje, 500), " +
            "    IntentosTimbrado = IntentosTimbrado + 1, UltimoIntentoTimbrado = GETDATE(), " +
            "    ProximoReintento = DATEADD(MINUTE, 15 * (IntentosTimbrado + 1), GETDATE()) " +
            "WHERE CFDIId = @Id; " +
            "INSERT INTO dbo.LogCFDIEvento (CFDIId, TipoEvento, EstadoAnterior, EstadoNuevo, Detalle, Usuario) " +
            "VALUES (@Id, 'ERROR_TIMBRADO', @Anterior, 'ERROR', LEFT(CONCAT(@Codigo, N' ', @Mensaje), 500), @Usuario);";

        private const string SolicitarCancelacionSql =
            "IF NOT EXISTS (SELECT 1 FROM dbo.DocCFDINomina WITH (UPDLOCK, HOLDLOCK) WHERE CFDIId = @Id AND EmpresaId = @Empresa AND EstadoCFDI = 2) " +
            "    THROW 51067, N'Solo se cancelan CFDI timbrados de la empresa activa.', 1; " +
            "DECLARE @Requiere bit = (SELECT RequiereSustitucion FROM dbo.CatSatMotivoCancelacion " +
            "    WHERE MotivoCancelacionId = @Motivo AND Activo = 1); " +
            "IF @Requiere IS NULL THROW 51068, N'El motivo de cancelación no es válido.', 1; " +
            "IF @Requiere = 1 AND NOT EXISTS (SELECT 1 FROM dbo.DocCFDINomina s INNER JOIN dbo.RelCFDIRelacionado x ON x.CFDIId = s.CFDIId " +
            "    INNER JOIN dbo.DocCFDINomina o ON o.CFDIId = @Id AND o.UUID = x.UUIDRelacionado " +
            "    WHERE s.UUID = @Sustitucion AND s.EmpresaId = @Empresa AND s.EstadoCFDI = 2) " +
            "    THROW 51069, N'El motivo 01 requiere el UUID de un CFDI timbrado que sustituya a este.', 1; " +
            "UPDATE dbo.DocCFDINomina SET EstadoCFDI = 4, MotivoCancelacion = @Motivo, " +
            "    UUIDSustitucion = CASE WHEN @Requiere = 1 THEN @Sustitucion END, IntentosCancelacion = IntentosCancelacion + 1 " +
            "WHERE CFDIId = @Id; " +
            "INSERT INTO dbo.LogCFDIEvento (CFDIId, TipoEvento, EstadoAnterior, EstadoNuevo, Detalle, Usuario) " +
            "VALUES (@Id, 'CANCELACION_SOLICITADA', 'TIMBRADO', 'EN_PROCESO', " +
            "    LEFT(CONCAT(N'Motivo ', (SELECT Clave FROM dbo.CatSatMotivoCancelacion WHERE MotivoCancelacionId = @Motivo), " +
            "    CASE WHEN @Requiere = 1 THEN CONCAT(N'; sustituye ', @Sustitucion) ELSE N'' END), 500), @Usuario);";

        private const string ResolverCancelacionSql =
            "IF NOT EXISTS (SELECT 1 FROM dbo.DocCFDINomina WITH (UPDLOCK, HOLDLOCK) WHERE CFDIId = @Id AND EmpresaId = @Empresa AND EstadoCFDI = 4) " +
            "    THROW 51070, N'El CFDI no tiene una cancelación en proceso en la empresa activa.', 1; " +
            "UPDATE dbo.DocCFDINomina SET EstadoCFDI = CASE WHEN @Aceptada = 1 THEN 3 ELSE 2 END, " +
            "    FechaCancelacion = CASE WHEN @Aceptada = 1 THEN GETDATE() END, " +
            "    AcuseCancelacionXML = @Acuse, " +
            "    MotivoCancelacion = CASE WHEN @Aceptada = 1 THEN MotivoCancelacion END, " +
            "    UUIDSustitucion = CASE WHEN @Aceptada = 1 THEN UUIDSustitucion END " +
            "WHERE CFDIId = @Id; " +
            "INSERT INTO dbo.LogCFDIEvento (CFDIId, TipoEvento, EstadoAnterior, EstadoNuevo, Detalle, Usuario) " +
            "VALUES (@Id, CASE WHEN @Aceptada = 1 THEN 'CANCELADO' ELSE 'CANCELACION_RECHAZADA' END, 'EN_PROCESO', " +
            "    CASE WHEN @Aceptada = 1 THEN 'CANCELADO' ELSE 'TIMBRADO' END, LEFT(@Detalle, 500), @Usuario);";

        private const string CrearSustitutoSql =
            "DECLARE @Recibo int, @Empresa2 int, @UUID uniqueidentifier; " +
            "SELECT @Recibo = ReciboId, @Empresa2 = EmpresaId, @UUID = UUID FROM dbo.DocCFDINomina WITH (UPDLOCK, HOLDLOCK) " +
            "WHERE CFDIId = @Id AND EmpresaId = @Empresa AND EstadoCFDI = 2; " +
            "IF @Recibo IS NULL THROW 51071, N'Solo se sustituye un CFDI timbrado de la empresa activa.', 1; " +
            "IF EXISTS (SELECT 1 FROM dbo.DocCFDINomina WHERE ReciboId = @Recibo AND EstadoCFDI IN (1, 5)) " +
            "    THROW 51072, N'El recibo ya tiene un CFDI pendiente de timbrar.', 1; " +
            "INSERT INTO dbo.DocCFDINomina (EmpresaId, ReciboId, EstadoCFDI) VALUES (@Empresa2, @Recibo, 1); " +
            "DECLARE @Nuevo int = SCOPE_IDENTITY(); " +
            "INSERT INTO dbo.RelCFDIRelacionado (CFDIId, TipoRelacion, UUIDRelacionado) VALUES (@Nuevo, '04', @UUID); " +
            "INSERT INTO dbo.LogCFDIEvento (CFDIId, TipoEvento, EstadoAnterior, EstadoNuevo, Detalle, Usuario) " +
            "VALUES (@Nuevo, 'SUSTITUTO_CREADO', NULL, 'PENDIENTE', CONCAT(N'Sustituye al UUID ', @UUID), @Usuario); " +
            "SELECT @Nuevo;";

        public List<CfdiNominaListado> ListarPorPeriodo(int empresaId, int periodoId)
        {
            DataTable t = AccesoDatos.Consultar(Listado,
                AccesoDatos.Parametro("@Empresa", empresaId),
                AccesoDatos.Parametro("@Periodo", periodoId));
            var lista = new List<CfdiNominaListado>();
            foreach (DataRow f in t.Rows)
            {
                lista.Add(new CfdiNominaListado
                {
                    CFDIId = Fila.Obtener<int>(f, "CFDIId"),
                    ReciboId = Fila.Obtener<int>(f, "ReciboId"),
                    NumeroEmpleado = Fila.Obtener<string>(f, "NumeroEmpleado"),
                    NombreEmpleado = Fila.Obtener<string>(f, "NombreEmpleado"),
                    RFC = Fila.Obtener<string>(f, "RFC"),
                    NetoPagar = Fila.Obtener<decimal>(f, "NetoPagar"),
                    EstadoCFDI = Fila.Obtener<int>(f, "EstadoCFDI"),
                    Estado = Fila.Obtener<string>(f, "Estado"),
                    Serie = Fila.Obtener<string>(f, "Serie"),
                    Folio = Fila.Obtener<string>(f, "Folio"),
                    FechaEmision = Fila.Obtener<DateTime?>(f, "FechaEmision"),
                    Sellado = Fila.Obtener<bool>(f, "Sellado"),
                    UUID = Fila.Obtener<Guid?>(f, "UUID"),
                    FechaTimbrado = Fila.Obtener<DateTime?>(f, "FechaTimbrado"),
                    IntentosTimbrado = Fila.Obtener<int>(f, "IntentosTimbrado"),
                    PACMensaje = Fila.Obtener<string>(f, "PACMensaje")
                });
            }
            return lista;
        }

        public List<CfdiEvento> ListarEventos(int empresaId, int cfdiId)
        {
            DataTable t = AccesoDatos.Consultar(
                "SELECT l.FechaEvento, l.TipoEvento, l.EstadoAnterior, l.EstadoNuevo, l.Detalle, l.Usuario FROM dbo.LogCFDIEvento l " +
                "INNER JOIN dbo.DocCFDINomina c ON c.CFDIId = l.CFDIId WHERE l.CFDIId = @Id AND c.EmpresaId = @Empresa " +
                "ORDER BY l.FechaEvento DESC, l.EventoId DESC",
                AccesoDatos.Parametro("@Id", cfdiId),
                AccesoDatos.Parametro("@Empresa", empresaId));
            var lista = new List<CfdiEvento>();
            foreach (DataRow f in t.Rows)
            {
                lista.Add(new CfdiEvento
                {
                    FechaEvento = Fila.Obtener<DateTime>(f, "FechaEvento"),
                    TipoEvento = Fila.Obtener<string>(f, "TipoEvento"),
                    EstadoAnterior = Fila.Obtener<string>(f, "EstadoAnterior"),
                    EstadoNuevo = Fila.Obtener<string>(f, "EstadoNuevo"),
                    Detalle = Fila.Obtener<string>(f, "Detalle"),
                    Usuario = Fila.Obtener<string>(f, "Usuario")
                });
            }
            return lista;
        }

        /// <summary>Certificado de sello digital activo y vigente de la empresa a la fecha indicada, o null.</summary>
        public CsdEmpresa ObtenerCsdVigente(int empresaId, DateTime fecha)
        {
            DataTable t = AccesoDatos.Consultar(
                "SELECT TOP 1 NoCertificado, VigenciaDesde, VigenciaHasta, CertificadoCSD, LlaveCSD, PasswordCSD_Encrypted, PasswordCSD_IV " +
                "FROM dbo.HistEmpresaCSD WHERE EmpresaId = @Empresa AND Activo = 1 AND @Fecha BETWEEN VigenciaDesde AND VigenciaHasta " +
                "ORDER BY VigenciaHasta DESC, CSDId DESC",
                AccesoDatos.Parametro("@Empresa", empresaId),
                new SqlParameter("@Fecha", SqlDbType.Date) { Value = fecha.Date });
            if (t.Rows.Count == 0) return null;
            DataRow f = t.Rows[0];
            return new CsdEmpresa
            {
                NoCertificado = Fila.Obtener<string>(f, "NoCertificado"),
                VigenciaDesde = Fila.Obtener<DateTime>(f, "VigenciaDesde"),
                VigenciaHasta = Fila.Obtener<DateTime>(f, "VigenciaHasta"),
                Certificado = Fila.Obtener<byte[]>(f, "CertificadoCSD"),
                Llave = Fila.Obtener<byte[]>(f, "LlaveCSD"),
                PasswordCifrado = Fila.Obtener<byte[]>(f, "PasswordCSD_Encrypted"),
                PasswordIV = Fila.Obtener<byte[]>(f, "PasswordCSD_IV")
            };
        }

        /// <summary>Certificado (.cer) con que se selló un CFDI, aunque ya no sea el activo.</summary>
        public byte[] ObtenerCertificado(int empresaId, string noCertificado)
        {
            DataTable t = AccesoDatos.Consultar(
                "SELECT TOP 1 CertificadoCSD FROM dbo.HistEmpresaCSD WHERE EmpresaId = @Empresa AND NoCertificado = @NoCertificado",
                AccesoDatos.Parametro("@Empresa", empresaId),
                AccesoDatos.Parametro("@NoCertificado", noCertificado ?? string.Empty));
            return t.Rows.Count == 0 ? null : Fila.Obtener<byte[]>(t.Rows[0], "CertificadoCSD");
        }

        public List<ItemCatalogo> ListarMotivosCancelacion()
        {
            DataTable t = AccesoDatos.Consultar(
                "SELECT MotivoCancelacionId, Clave, Descripcion, RequiereSustitucion FROM dbo.CatSatMotivoCancelacion " +
                "WHERE Activo = 1 AND (FechaFinVigencia IS NULL OR FechaFinVigencia >= CAST(GETDATE() AS date)) ORDER BY Clave");
            var lista = new List<ItemCatalogo>();
            foreach (DataRow f in t.Rows)
            {
                lista.Add(new ItemCatalogo
                {
                    Id = Fila.Obtener<int>(f, "MotivoCancelacionId"),
                    Clave = Fila.Obtener<string>(f, "Clave"),
                    Descripcion = Fila.Obtener<string>(f, "Descripcion")
                });
            }
            return lista;
        }

        public ComprobanteNomina ObtenerComprobante(int empresaId, int cfdiId)
        {
            return AccesoDatos.EjecutarEnTransaccion((cn, tx) => ObtenerComprobante(cn, tx, empresaId, cfdiId));
        }

        /// <summary>
        /// Arma el comprobante como quedaría al sellar (datos fiscales congelados y nodos completados) sin guardar nada ni
        /// consumir folio: todo ocurre en una transacción que se revierte.
        /// </summary>
        public ComprobanteNomina Prevalidar(int empresaId, int cfdiId)
        {
            return AccesoDatos.EjecutarYRevertir(delegate (SqlConnection cn, SqlTransaction tx)
            {
                AccesoDatos.EjecutarComando(cn, tx, ValidarPreparacion, AccesoDatos.Parametro("@Id", cfdiId), AccesoDatos.Parametro("@Empresa", empresaId));
                AccesoDatos.EjecutarComando(cn, tx, CongelarSnapshots, AccesoDatos.Parametro("@Id", cfdiId));
                AccesoDatos.EjecutarComando(cn, tx, CompletarNodos, AccesoDatos.Parametro("@Id", cfdiId));
                return ObtenerComprobante(cn, tx, empresaId, cfdiId);
            });
        }

        /// <summary>
        /// Prepara y sella el CFDI en una sola transacción: valida su estado, congela los datos fiscales del recibo, completa los
        /// nodos del complemento, asigna serie y folio (solo la primera vez) y guarda la cadena original y el sello que devuelve
        /// <paramref name="sellar"/>, que recibe el comprobante y debe asignarle Fecha, NoCertificado y LugarExpedicion.
        /// </summary>
        public void Preparar(int empresaId, int cfdiId, Func<ComprobanteNomina, Tuple<string, string>> sellar, string usuario)
        {
            if (sellar == null) throw new ArgumentNullException(nameof(sellar));
            AccesoDatos.EjecutarEnTransaccion(delegate (SqlConnection cn, SqlTransaction tx)
            {
                SqlParameter[] id = { AccesoDatos.Parametro("@Id", cfdiId), AccesoDatos.Parametro("@Empresa", empresaId) };
                AccesoDatos.EjecutarComando(cn, tx, ValidarPreparacion, Clonar(id));
                AccesoDatos.EjecutarComando(cn, tx, CongelarSnapshots, AccesoDatos.Parametro("@Id", cfdiId));
                AccesoDatos.EjecutarComando(cn, tx, CompletarNodos, AccesoDatos.Parametro("@Id", cfdiId));

                ComprobanteNomina c = ObtenerComprobante(cn, tx, empresaId, cfdiId);
                if (string.IsNullOrEmpty(c.Folio))
                {
                    ParametrosSistemaDAL.TomarFolioSiguiente(cn, tx, out string serie, out int folio);
                    c.Serie = string.IsNullOrWhiteSpace(serie) ? null : serie.Trim();
                    c.Folio = folio.ToString(System.Globalization.CultureInfo.InvariantCulture);
                    AccesoDatos.EjecutarComando(cn, tx,
                        "UPDATE dbo.DocCFDINomina SET Serie = @Serie, Folio = @Folio WHERE CFDIId = @Id",
                        AccesoDatos.Parametro("@Serie", (object)c.Serie ?? DBNull.Value),
                        AccesoDatos.Parametro("@Folio", c.Folio),
                        AccesoDatos.Parametro("@Id", cfdiId));
                }

                string anterior = c.EstadoCFDI == 5 ? "ERROR" : "PENDIENTE";
                Tuple<string, string> sello = sellar(c);
                decimal subsidio = 0m;
                foreach (PartidaCfdiNomina p in c.Partidas)
                {
                    if (p.TipoConcepto == 'O' && p.ClaveSAT == "002") subsidio += p.SubsidioCausado ?? p.Importe;
                }

                AccesoDatos.EjecutarComando(cn, tx, GuardarSello,
                    AccesoDatos.Parametro("@Id", cfdiId),
                    new SqlParameter("@Fecha", SqlDbType.DateTime) { Value = c.Fecha.Value },
                    AccesoDatos.Parametro("@Lugar", c.LugarExpedicion),
                    AccesoDatos.Parametro("@NoCertificado", c.NoCertificado),
                    new SqlParameter("@Cadena", SqlDbType.NVarChar, -1) { Value = sello.Item1 },
                    new SqlParameter("@Sello", SqlDbType.NVarChar, -1) { Value = sello.Item2 },
                    AccesoDatos.ParametroDecimal("@Subsidio", subsidio, 18, 4),
                    AccesoDatos.ParametroDecimal("@SubTotal", c.TotalPercepciones + c.TotalOtrosPagos, 18, 2),
                    AccesoDatos.ParametroDecimal("@Descuento", c.TotalDeducciones, 18, 2),
                    AccesoDatos.Parametro("@EstadoAnterior", anterior),
                    AccesoDatos.Parametro("@Serie", (object)c.Serie ?? DBNull.Value),
                    AccesoDatos.Parametro("@Folio", c.Folio),
                    AccesoDatos.Parametro("@Usuario", (object)usuario ?? DBNull.Value));
            });
        }

        public void RegistrarTimbre(int empresaId, int cfdiId, Guid uuid, DateTime fechaTimbrado, string selloSat, string noCertificadoSat,
            string rfcProvCertif, string cadenaSat, string xmlTimbrado, string usuario)
        {
            AccesoDatos.EjecutarEnTransaccion((cn, tx) => AccesoDatos.EjecutarComando(cn, tx, RegistrarTimbreSql,
                AccesoDatos.Parametro("@Id", cfdiId),
                AccesoDatos.Parametro("@Empresa", empresaId),
                AccesoDatos.Parametro("@UUID", uuid),
                new SqlParameter("@FechaTimbrado", SqlDbType.DateTime) { Value = fechaTimbrado },
                new SqlParameter("@SelloSAT", SqlDbType.NVarChar, -1) { Value = selloSat },
                AccesoDatos.Parametro("@NoCertificadoSAT", noCertificadoSat),
                AccesoDatos.Parametro("@RfcProv", rfcProvCertif),
                new SqlParameter("@CadenaSAT", SqlDbType.NVarChar, -1) { Value = (object)cadenaSat ?? DBNull.Value },
                new SqlParameter("@Xml", SqlDbType.NVarChar, -1) { Value = xmlTimbrado },
                AccesoDatos.Parametro("@Usuario", (object)usuario ?? DBNull.Value)));
        }

        public void RegistrarError(int empresaId, int cfdiId, string codigo, string mensaje, string usuario)
        {
            AccesoDatos.EjecutarEnTransaccion((cn, tx) => AccesoDatos.EjecutarComando(cn, tx, RegistrarErrorSql,
                AccesoDatos.Parametro("@Id", cfdiId),
                AccesoDatos.Parametro("@Empresa", empresaId),
                AccesoDatos.Parametro("@Codigo", (object)codigo ?? string.Empty),
                AccesoDatos.Parametro("@Mensaje", (object)mensaje ?? string.Empty),
                AccesoDatos.Parametro("@Usuario", (object)usuario ?? DBNull.Value)));
        }

        public void SolicitarCancelacion(int empresaId, int cfdiId, int motivoId, Guid? uuidSustitucion, string usuario)
        {
            AccesoDatos.EjecutarEnTransaccion((cn, tx) => AccesoDatos.EjecutarComando(cn, tx, SolicitarCancelacionSql,
                AccesoDatos.Parametro("@Id", cfdiId),
                AccesoDatos.Parametro("@Empresa", empresaId),
                AccesoDatos.Parametro("@Motivo", motivoId),
                new SqlParameter("@Sustitucion", SqlDbType.UniqueIdentifier) { Value = (object)uuidSustitucion ?? DBNull.Value },
                AccesoDatos.Parametro("@Usuario", (object)usuario ?? DBNull.Value)));
        }

        /// <summary>Resultado de la solicitud de cancelación: aceptada (estado 3) o rechazada por el receptor/SAT (vuelve a 2).</summary>
        public void ResolverCancelacion(int empresaId, int cfdiId, bool aceptada, string acuse, string detalle, string usuario)
        {
            AccesoDatos.EjecutarEnTransaccion((cn, tx) => AccesoDatos.EjecutarComando(cn, tx, ResolverCancelacionSql,
                AccesoDatos.Parametro("@Id", cfdiId),
                AccesoDatos.Parametro("@Empresa", empresaId),
                AccesoDatos.Parametro("@Aceptada", aceptada),
                new SqlParameter("@Acuse", SqlDbType.NVarChar, -1) { Value = (object)acuse ?? DBNull.Value },
                AccesoDatos.Parametro("@Detalle", (object)detalle ?? string.Empty),
                AccesoDatos.Parametro("@Usuario", (object)usuario ?? DBNull.Value)));
        }

        /// <summary>Crea un CFDI pendiente que sustituye (relación 04) a uno timbrado del mismo recibo. Devuelve su Id.</summary>
        public int CrearSustituto(int empresaId, int cfdiId, string usuario)
        {
            object id = AccesoDatos.EjecutarEnTransaccion((cn, tx) => AccesoDatos.Escalar(cn, tx, CrearSustitutoSql,
                AccesoDatos.Parametro("@Id", cfdiId),
                AccesoDatos.Parametro("@Empresa", empresaId),
                AccesoDatos.Parametro("@Usuario", (object)usuario ?? DBNull.Value)));
            return Convert.ToInt32(id);
        }

        private static SqlParameter[] Clonar(SqlParameter[] origen)
        {
            var copia = new SqlParameter[origen.Length];
            for (int i = 0; i < origen.Length; i++) copia[i] = AccesoDatos.Parametro(origen[i].ParameterName, origen[i].Value);
            return copia;
        }

        private static ComprobanteNomina ObtenerComprobante(SqlConnection cn, SqlTransaction tx, int empresaId, int cfdiId)
        {
            DataTable t = AccesoDatos.Consultar(cn, tx, Encabezado,
                AccesoDatos.Parametro("@Id", cfdiId),
                AccesoDatos.Parametro("@Empresa", empresaId));
            if (t.Rows.Count == 0)
            {
                throw new ExcepcionDatos("El CFDI no existe en la empresa activa.");
            }
            DataRow f = t.Rows[0];
            var c = new ComprobanteNomina
            {
                CFDIId = Fila.Obtener<int>(f, "CFDIId"),
                ReciboId = Fila.Obtener<int>(f, "ReciboId"),
                EmpresaId = Fila.Obtener<int>(f, "EmpresaId"),
                EstadoCFDI = Fila.Obtener<int>(f, "EstadoCFDI"),
                EstatusRecibo = Fila.Obtener<string>(f, "EstatusRecibo"),
                EstatusPeriodo = Fila.Obtener<string>(f, "EstatusPeriodo"),
                Serie = Fila.Obtener<string>(f, "Serie"),
                Folio = Fila.Obtener<string>(f, "Folio"),
                Fecha = Fila.Obtener<DateTime?>(f, "FechaEmision"),
                NoCertificado = Fila.Obtener<string>(f, "NoCertificadoEmisor"),
                LugarExpedicion = Fila.Obtener<string>(f, "LugarExpedicion"),
                CadenaOriginalGuardada = Fila.Obtener<string>(f, "CadenaOriginal"),
                SelloGuardado = Fila.Obtener<string>(f, "SelloDigital"),
                XmlTimbrado = Fila.Obtener<string>(f, "XMLTimbrado"),
                UUID = Fila.Obtener<Guid?>(f, "UUID"),
                EmisorRfc = Fila.Obtener<string>(f, "SnapshotRFCEmisor"),
                EmisorNombre = Fila.Obtener<string>(f, "SnapshotNombreEmisor"),
                EmisorRegimenFiscal = Fila.Obtener<string>(f, "SnapshotRegimenFiscalEmisor"),
                EmisorCurp = Fila.Obtener<string>(f, "EmisorCurp"),
                RegistroPatronal = Fila.Obtener<string>(f, "SnapshotRegistroPatronal"),
                RfcPatronOrigen = Fila.Obtener<string>(f, "SnapshotRfcPatronOrigen"),
                OrigenRecurso = Fila.Obtener<string>(f, "SnapshotOrigenRecurso"),
                MontoRecursoPropio = Fila.Obtener<decimal?>(f, "SnapshotMontoRecursoPropio"),
                ReceptorRfc = Fila.Obtener<string>(f, "SnapshotRFCReceptor"),
                ReceptorNombre = Fila.Obtener<string>(f, "SnapshotNombreReceptor"),
                ReceptorCodigoPostal = Fila.Obtener<string>(f, "SnapshotCodigoPostalReceptor"),
                ReceptorRegimenFiscal = Fila.Obtener<string>(f, "SnapshotRegimenFiscalReceptor"),
                ReceptorCurp = Fila.Obtener<string>(f, "SnapshotCURPReceptor"),
                NumSeguridadSocial = Fila.Obtener<string>(f, "SnapshotNSS"),
                FechaInicioRelLaboral = Fila.Obtener<DateTime?>(f, "SnapshotFechaIngreso"),
                AntiguedadSemanas = Fila.Obtener<int?>(f, "AntiguedadSemanas"),
                TipoContrato = Fila.Obtener<string>(f, "SnapshotTipoContrato"),
                Sindicalizado = Fila.Obtener<bool?>(f, "SnapshotSindicalizado"),
                TipoJornada = Fila.Obtener<string>(f, "SnapshotTipoJornada"),
                TipoRegimen = Fila.Obtener<string>(f, "SnapshotTipoRegimen"),
                NumEmpleado = Fila.Obtener<string>(f, "SnapshotNumEmpleado"),
                Departamento = Fila.Obtener<string>(f, "SnapshotDepartamento"),
                Puesto = Fila.Obtener<string>(f, "SnapshotPuesto"),
                RiesgoPuesto = Fila.Obtener<string>(f, "RiesgoPuesto"),
                PeriodicidadPago = Fila.Obtener<string>(f, "SnapshotPeriodicidadPago"),
                Banco = Fila.Obtener<string>(f, "SnapshotBanco"),
                CuentaBancaria = Fila.Obtener<string>(f, "SnapshotCuentaBancaria"),
                SalarioBaseCotApor = Fila.Obtener<decimal?>(f, "SnapshotSBC"),
                SalarioDiarioIntegrado = Fila.Obtener<decimal?>(f, "SnapshotSDI"),
                ClaveEntFed = Fila.Obtener<string>(f, "SnapshotClaveEntFed"),
                TipoNomina = Fila.Obtener<string>(f, "TipoNomina"),
                FechaPago = Fila.Obtener<DateTime>(f, "SnapshotFechaPago"),
                FechaInicialPago = Fila.Obtener<DateTime>(f, "SnapshotFechaInicialPago"),
                FechaFinalPago = Fila.Obtener<DateTime>(f, "SnapshotFechaFinalPago"),
                NumDiasPagados = Fila.Obtener<decimal>(f, "SnapshotDiasPagados"),
                TotalPercepciones = Fila.Obtener<decimal>(f, "TotalPercepciones"),
                TotalDeducciones = Fila.Obtener<decimal>(f, "TotalDeducciones"),
                TotalOtrosPagos = Fila.Obtener<decimal>(f, "TotalOtrosPagos")
            };

            DataSet ds = new DataSet();
            using (var cmd = new SqlCommand(Partidas, cn, tx))
            {
                cmd.Parameters.Add(AccesoDatos.Parametro("@Recibo", c.ReciboId));
                cmd.Parameters.Add(AccesoDatos.Parametro("@Id", cfdiId));
                using (var da = new SqlDataAdapter(cmd)) da.Fill(ds);
            }

            var porDetalle = new Dictionary<int, PartidaCfdiNomina>();
            foreach (DataRow p in ds.Tables[0].Rows)
            {
                var partida = new PartidaCfdiNomina
                {
                    DetalleId = Fila.Obtener<int>(p, "DetalleId"),
                    TipoConcepto = Fila.Obtener<string>(p, "TipoConcepto")[0],
                    ClaveSAT = Fila.Obtener<string>(p, "ClaveConceptoSAT"),
                    Concepto = Fila.Obtener<string>(p, "Descripcion"),
                    ImporteGravado = Fila.Obtener<decimal>(p, "ImporteGravado"),
                    ImporteExento = Fila.Obtener<decimal>(p, "ImporteExento"),
                    SubsidioCausado = Fila.Obtener<decimal?>(p, "SubsidioCausado"),
                    SaldoAFavor = Fila.Obtener<decimal?>(p, "SaldoAFavor"),
                    AnioSaldoAFavor = Fila.Obtener<short?>(p, "Anio"),
                    RemanenteSalFav = Fila.Obtener<decimal?>(p, "RemanenteSalFav"),
                    ValorMercado = Fila.Obtener<decimal?>(p, "ValorMercado"),
                    PrecioAlOtorgarse = Fila.Obtener<decimal?>(p, "PrecioAlOtorgarse")
                };
                c.Partidas.Add(partida);
                porDetalle[partida.DetalleId] = partida;
            }
            foreach (DataRow h in ds.Tables[1].Rows)
            {
                if (porDetalle.TryGetValue(Fila.Obtener<int>(h, "DetalleId"), out PartidaCfdiNomina partida))
                {
                    partida.HorasExtra.Add(new HorasExtraCfdiNomina
                    {
                        Dias = Fila.Obtener<int>(h, "Dias"),
                        TipoHoras = Fila.Obtener<string>(h, "TipoHoras"),
                        HorasExtra = Fila.Obtener<int>(h, "HorasExtra"),
                        ImportePagado = Fila.Obtener<decimal>(h, "ImportePagado")
                    });
                }
            }
            foreach (DataRow i in ds.Tables[2].Rows)
            {
                c.Incapacidades.Add(new IncapacidadCfdiNomina
                {
                    DiasIncapacidad = Fila.Obtener<int>(i, "DiasIncapacidad"),
                    TipoIncapacidad = Fila.Obtener<string>(i, "TipoIncapacidad"),
                    ImporteMonetario = Fila.Obtener<decimal?>(i, "ImporteMonetario")
                });
            }
            if (ds.Tables[3].Rows.Count > 0)
            {
                DataRow s = ds.Tables[3].Rows[0];
                c.Separacion = new SeparacionCfdiNomina
                {
                    TotalPagado = Fila.Obtener<decimal>(s, "TotalPagado"),
                    NumAniosServicio = Fila.Obtener<int>(s, "NumAniosServicio"),
                    UltimoSueldoMensOrd = Fila.Obtener<decimal>(s, "UltimoSueldoMensOrd"),
                    IngresoAcumulable = Fila.Obtener<decimal>(s, "IngresoAcumulable"),
                    IngresoNoAcumulable = Fila.Obtener<decimal>(s, "IngresoNoAcumulable")
                };
            }
            if (ds.Tables[4].Rows.Count > 0)
            {
                DataRow j = ds.Tables[4].Rows[0];
                c.Jubilacion = new JubilacionCfdiNomina
                {
                    TotalUnaExhibicion = Fila.Obtener<decimal?>(j, "TotalUnaExhibicion"),
                    TotalParcialidad = Fila.Obtener<decimal?>(j, "TotalParcialidad"),
                    MontoDiario = Fila.Obtener<decimal?>(j, "MontoDiario"),
                    IngresoAcumulable = Fila.Obtener<decimal>(j, "IngresoAcumulable"),
                    IngresoNoAcumulable = Fila.Obtener<decimal>(j, "IngresoNoAcumulable")
                };
            }
            foreach (DataRow r in ds.Tables[5].Rows)
            {
                c.Relacionados.Add(new CfdiRelacion
                {
                    TipoRelacion = Fila.Obtener<string>(r, "TipoRelacion"),
                    UUID = Fila.Obtener<Guid>(r, "UUIDRelacionado")
                });
            }
            return c;
        }
    }
}
