-- Actualización para una base existente. No reconstruye acumulados históricos.
-- Ejecute con sqlcmd contra la base correcta, después de respaldarla:
-- sqlcmd -S <servidor> -E -b -f 65001 -d <base> -i NomiMex_Actualizacion_Vacaciones_Acumulados.sql
-- Reemplaza sp_CerrarPeriodo con la versión de la instalación actual.
-- Instale también la aplicación actualizada. Las vacaciones ya registradas no se distribuyen automáticamente:
-- seleccione la prima en Vacaciones y use "Distribuir vacaciones ya registradas" para periodos ordinarios abiertos.
-- La distribución no vuelve a descontar el saldo ni envía otra prima. Recalcule los periodos afectados.
-- Las primas distribuidas y los aguinaldos con registro anual no se pueden quitar desde conceptos de nómina.
:ON ERROR EXIT
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
BEGIN TRANSACTION;

IF OBJECT_ID(N'dbo.ProcIncidencias', N'U') IS NULL OR OBJECT_ID(N'dbo.ProcAcumuladoMensual', N'U') IS NULL
    THROW 51100, 'La base no tiene el esquema de nómina esperado.', 1;

IF OBJECT_ID(N'dbo.ProcVacacionesPeriodo', N'U') IS NULL
    CREATE TABLE dbo.ProcVacacionesPeriodo (
        IncidenciaId INT NOT NULL CONSTRAINT FK_ProcVacPeriodo_Incidencia REFERENCES dbo.ProcIncidencias(IdIncidencia),
        PeriodoId INT NOT NULL CONSTRAINT FK_ProcVacPeriodo_Periodo REFERENCES dbo.ProcPeriodoNomina(PeriodoId),
        FechaInicio DATE NOT NULL,
        FechaFin DATE NOT NULL,
        Dias DECIMAL(6,2) NOT NULL,
        CONSTRAINT PK_ProcVacacionesPeriodo PRIMARY KEY (IncidenciaId, PeriodoId),
        CONSTRAINT CK_ProcVacPeriodo_Dias CHECK (Dias > 0),
        CONSTRAINT CK_ProcVacPeriodo_Fechas CHECK (FechaInicio <= FechaFin)
    );
IF COL_LENGTH(N'dbo.ProcVacacionesPeriodo', N'IncidenciaId') IS NULL
   OR COL_LENGTH(N'dbo.ProcVacacionesPeriodo', N'PeriodoId') IS NULL
   OR COL_LENGTH(N'dbo.ProcVacacionesPeriodo', N'FechaInicio') IS NULL
   OR COL_LENGTH(N'dbo.ProcVacacionesPeriodo', N'FechaFin') IS NULL
   OR COL_LENGTH(N'dbo.ProcVacacionesPeriodo', N'Dias') IS NULL
    THROW 51105, 'La tabla de distribución de vacaciones tiene una estructura incompatible.', 1;

DECLARE @TipoRecibo INT = (SELECT TipoFormulaId FROM dbo.CatTipoFormula WHERE Codigo = N'RECIBO' AND Activo = 1);
IF @TipoRecibo IS NULL OR NOT EXISTS (SELECT 1 FROM dbo.CatFormulaCalculo WHERE Nombre = N'SUELDO' AND Activa = 1)
    THROW 51101, 'Falta el catálogo activo de fórmulas del recibo.', 1;

DECLARE @Formulas TABLE (Nombre NVARCHAR(100), Descripcion NVARCHAR(300), Expresion NVARCHAR(1000));
INSERT @Formulas VALUES
    (N'VACACIONES_SUELDO_PERIODO', N'Sueldo de vacaciones incluido en el periodo ordinario',
     N'SI(@ES_ESPECIAL = 1, 0, REDONDEAR(@DIAS_VACACIONES_PERIODO * @SD, 2))'),
    (N'DIAS_SUELDO_SIN_VACACIONES', N'Días de sueldo ordinario que no se desglosan como vacaciones',
     N'@DIAS_LABORABLES_PAGADOS - @DIAS_VACACIONES_PERIODO'),
    (N'SUELDO_SIN_VACACIONES', N'Sueldo del periodo menos el sueldo de vacaciones desglosado',
     N'REDONDEAR(@SUELDO, 2) - @VACACIONES_SUELDO_PERIODO');

IF EXISTS (SELECT 1 FROM @Formulas f JOIN dbo.CatFormulaCalculo c ON c.Nombre = f.Nombre
           WHERE c.TipoFormulaId <> @TipoRecibo OR c.Activa <> 1 OR c.ExpresionCalculo <> f.Expresion)
    THROW 51102, 'Una fórmula de vacaciones ya existe con otra definición; revise la configuración antes de actualizar.', 1;

INSERT dbo.CatFormulaCalculo (TipoFormulaId, Nombre, Descripcion, ExpresionCalculo, Activa)
SELECT @TipoRecibo, f.Nombre, f.Descripcion, f.Expresion, 1 FROM @Formulas f
WHERE NOT EXISTS (SELECT 1 FROM dbo.CatFormulaCalculo c WHERE c.Nombre = f.Nombre);

DECLARE @Concepto INT = (SELECT ConceptoId FROM dbo.CatConcepto WHERE TipoConcepto = 'P' AND ClaveSAT = N'001' AND Activo = 1);
IF @Concepto IS NULL OR NOT EXISTS (
    SELECT 1 FROM dbo.CatReciboRenglon WHERE Orden = 10 AND ConceptoId = @Concepto AND Activo = 1
      AND FormulaImporte IN (N'SUELDO', N'SUELDO_SIN_VACACIONES') AND FormulaExento IS NULL
      AND VariableCantidad IN (N'DIAS_LABORABLES_PAGADOS', N'DIAS_SUELDO_SIN_VACACIONES'))
    THROW 51103, 'El renglón de sueldo no coincide con la configuración esperada; revise antes de actualizar.', 1;
IF EXISTS (SELECT 1 FROM dbo.CatReciboRenglon WHERE Orden = 15
           AND (ConceptoId <> @Concepto OR FormulaImporte <> N'VACACIONES_SUELDO_PERIODO'
                OR ISNULL(VariableCantidad, N'') <> N'DIAS_VACACIONES_PERIODO' OR Activo <> 1
                OR FormulaExento IS NOT NULL OR CodigosOrigen IS NOT NULL))
    THROW 51104, 'El orden 15 ya está ocupado por otro renglón del recibo.', 1;

UPDATE dbo.CatReciboRenglon SET FormulaImporte = N'SUELDO_SIN_VACACIONES',
    VariableCantidad = N'DIAS_SUELDO_SIN_VACACIONES' WHERE Orden = 10;
IF NOT EXISTS (SELECT 1 FROM dbo.CatReciboRenglon WHERE Orden = 15)
    INSERT dbo.CatReciboRenglon (Orden, ConceptoId, Descripcion, FormulaImporte, FormulaExento, VariableCantidad, CodigosOrigen)
    VALUES (15, @Concepto, N'Sueldo de vacaciones', N'VACACIONES_SUELDO_PERIODO', NULL, N'DIAS_VACACIONES_PERIODO', NULL);
GO
CREATE OR ALTER PROCEDURE dbo.sp_CerrarPeriodo
    @PeriodoId INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.ProcPeriodoNomina WITH (UPDLOCK,HOLDLOCK) WHERE PeriodoId = @PeriodoId AND Estatus = 'AUTORIZADO')
            THROW 51013, 'El periodo no está AUTORIZADO.', 1;

        DECLARE @InicioPeriodo DATE, @FinPeriodo DATE;
        SELECT @InicioPeriodo = FechaInicio, @FinPeriodo = FechaFin FROM dbo.ProcPeriodoNomina WHERE PeriodoId = @PeriodoId;

        UPDATE dbo.ProcPeriodoNomina SET Estatus = 'CERRADO' WHERE PeriodoId = @PeriodoId;

        -- Solo se amortiza lo que el recibo descontó. Qué se descuenta en cada periodo lo deciden las fórmulas del recibo
        -- (por ejemplo, un periodo especial no descuenta préstamos ni FONACOT), así que el cierre sigue al recibo.

        INSERT INTO dbo.ProcAmortizacionCredito (PeriodoId, EmpleadoId, TipoCredito, ReferenciaId, SaldoAnterior, MontoDescontado, SaldoNuevo)
        SELECT @PeriodoId, p.EmpleadoId, 'PRESTAMO', p.PrestamoId, p.SaldoRestante,
               CASE WHEN p.SaldoRestante >= p.DescuentoPorPeriodo THEN p.DescuentoPorPeriodo ELSE p.SaldoRestante END,
               p.SaldoRestante - CASE WHEN p.SaldoRestante >= p.DescuentoPorPeriodo THEN p.DescuentoPorPeriodo ELSE p.SaldoRestante END
        FROM dbo.ProcPrestamo p
        INNER JOIN dbo.DocReciboNomina rn ON rn.EmpleadoId = p.EmpleadoId AND rn.PeriodoId = @PeriodoId
        WHERE p.Estatus = 'ACTIVO' AND CAST(p.FechaAlta AS DATE) <= @FinPeriodo
          AND EXISTS (SELECT 1 FROM dbo.DocReciboDetalle d
                      WHERE d.ReciboId = rn.ReciboId AND d.TipoConcepto = 'D' AND d.ClaveConceptoSAT = N'012' AND d.ImporteGravado > 0);

        UPDATE p
           SET p.SaldoRestante = a.SaldoNuevo,
               p.Estatus = CASE WHEN a.SaldoNuevo <= 0 THEN 'LIQUIDADO' ELSE 'ACTIVO' END
        FROM dbo.ProcPrestamo p
        INNER JOIN dbo.ProcAmortizacionCredito a ON a.ReferenciaId = p.PrestamoId AND a.TipoCredito = 'PRESTAMO' AND a.PeriodoId = @PeriodoId;

        -- Si el recibo descontó FONACOT, debe ser exactamente lo que marcan los créditos vigentes
        IF EXISTS (
            SELECT 1
            FROM dbo.DocReciboNomina rn
            OUTER APPLY (SELECT SUM(d.ImporteGravado) AS Importe FROM dbo.DocReciboDetalle d
                         WHERE d.ReciboId = rn.ReciboId AND d.TipoConcepto = 'D' AND d.ClaveConceptoSAT = N'011') rec
            OUTER APPLY (SELECT SUM(CASE WHEN f.SaldoActual >= f.DescuentoPeriodo THEN f.DescuentoPeriodo ELSE f.SaldoActual END) AS Importe
                         FROM dbo.ProcCreditoFonacot f
                         WHERE f.EmpleadoId = rn.EmpleadoId AND f.Activo = 1 AND f.SaldoActual > 0 AND f.FechaInicio <= @FinPeriodo) cal
            WHERE rn.PeriodoId = @PeriodoId AND rn.Estatus <> 'CANCELADO'
              AND ISNULL(rec.Importe, 0) > 0
              AND ISNULL(rec.Importe, 0) <> ISNULL(cal.Importe, 0))
            THROW 51014, 'El descuento FONACOT (011) de un recibo no coincide con sus créditos vigentes. Recalcule el periodo.', 1;

        INSERT INTO dbo.ProcAmortizacionCredito (PeriodoId, EmpleadoId, TipoCredito, ReferenciaId, SaldoAnterior, MontoDescontado, SaldoNuevo)
        SELECT @PeriodoId, f.EmpleadoId, 'FONACOT', f.CreditoFONACOTId, f.SaldoActual,
               CASE WHEN f.SaldoActual >= f.DescuentoPeriodo THEN f.DescuentoPeriodo ELSE f.SaldoActual END,
               f.SaldoActual - CASE WHEN f.SaldoActual >= f.DescuentoPeriodo THEN f.DescuentoPeriodo ELSE f.SaldoActual END
        FROM dbo.ProcCreditoFonacot f
        INNER JOIN dbo.DocReciboNomina rn ON rn.EmpleadoId = f.EmpleadoId AND rn.PeriodoId = @PeriodoId
        WHERE f.Activo = 1 AND f.SaldoActual > 0 AND f.FechaInicio <= @FinPeriodo
          AND EXISTS (SELECT 1 FROM dbo.DocReciboDetalle d
                      WHERE d.ReciboId = rn.ReciboId AND d.TipoConcepto = 'D' AND d.ClaveConceptoSAT = N'011' AND d.ImporteGravado > 0);

        UPDATE f
           SET f.SaldoActual = a.SaldoNuevo,
               f.Activo = CASE WHEN a.SaldoNuevo <= 0 THEN 0 ELSE 1 END
        FROM dbo.ProcCreditoFonacot f
        INNER JOIN dbo.ProcAmortizacionCredito a ON a.ReferenciaId = f.CreditoFONACOTId AND a.TipoCredito = 'FONACOT' AND a.PeriodoId = @PeriodoId;

        INSERT INTO dbo.ProcAmortizacionCredito (PeriodoId, EmpleadoId, TipoCredito, ReferenciaId, SaldoAnterior, MontoDescontado, SaldoNuevo)
        SELECT @PeriodoId, c.EmpleadoId, 'INFONAVIT', c.CreditoId, ISNULL(c.SaldoPendiente, 0), rd.Importe,
               CASE WHEN ISNULL(c.SaldoPendiente, 0) > rd.Importe THEN c.SaldoPendiente - rd.Importe ELSE 0 END
        FROM dbo.DocReciboNomina rn
        CROSS APPLY (SELECT SUM(ImporteGravado) AS Importe FROM dbo.DocReciboDetalle WHERE ReciboId = rn.ReciboId AND ClaveConceptoSAT = '010' AND TipoConcepto = 'D') rd
        -- El aviso vigente en el periodo (activo o suspendido a mitad del periodo) es el que se amortiza
        CROSS APPLY (SELECT TOP (1) i.CreditoId, i.EmpleadoId, i.SaldoPendiente FROM dbo.ProcCreditoInfonavit i
                     WHERE i.EmpleadoId = rn.EmpleadoId AND i.Activo = 1 AND i.Estatus IN ('ACTIVO', 'SUSPENDIDO')
                       AND i.FechaInicio <= @FinPeriodo AND (i.FechaFin IS NULL OR i.FechaFin >= @InicioPeriodo)
                     ORDER BY i.FechaInicio DESC, i.CreditoId DESC) c
        WHERE rn.PeriodoId = @PeriodoId AND ISNULL(rd.Importe, 0) > 0;

        IF NOT EXISTS (
            SELECT 1 FROM dbo.ProcPeriodoNomina p
            JOIN dbo.CatEjercicioFiscal e ON e.Anio = YEAR(p.FechaPago)
            WHERE p.PeriodoId = @PeriodoId)
            THROW 51015, 'No existe el ejercicio fiscal correspondiente al año de la fecha de pago.', 1;

        MERGE dbo.ProcAcumuladoMensual WITH (HOLDLOCK) AS destino
        USING (
            SELECT rn.EmpleadoId, ejercicio.EjercicioId, MONTH(pn.FechaPago) AS Mes,
                   SUM(ISNULL(rn.TotalGravado, 0)) AS Gravado,
                   SUM(ISNULL(rn.TotalExento, 0)) AS Exento,
                   SUM(ISNULL(rn.SnapshotSBC * rn.SnapshotDiasPagados, 0)) AS BaseIMSS,
                   SUM(ISNULL(d.Subsidio, 0)) AS Subsidio,
                   SUM(ISNULL(d.ISR, 0)) AS ISR,
                   SUM(rn.TotalPercepciones) AS Percepciones,
                   SUM(rn.TotalDeducciones) AS Deducciones,
                   SUM(ISNULL(d.IMSS, 0)) AS IMSS
            FROM dbo.DocReciboNomina rn
            INNER JOIN dbo.ProcPeriodoNomina pn ON pn.PeriodoId = rn.PeriodoId
            INNER JOIN dbo.CatEjercicioFiscal ejercicio ON ejercicio.Anio = YEAR(pn.FechaPago)
            OUTER APPLY (
                SELECT SUM(CASE WHEN TipoConcepto = 'O' AND ClaveConceptoSAT = '002' THEN ImporteExento ELSE 0 END) AS Subsidio,
                       SUM(CASE WHEN TipoConcepto = 'D' AND ClaveConceptoSAT = '002' THEN ImporteGravado ELSE 0 END) AS ISR,
                       SUM(CASE WHEN TipoConcepto = 'D' AND ClaveConceptoSAT = '001' THEN ImporteGravado ELSE 0 END) AS IMSS
                FROM dbo.DocReciboDetalle WHERE ReciboId = rn.ReciboId
            ) d
            WHERE rn.PeriodoId = @PeriodoId AND rn.Estatus = 'AUTORIZADO'
            GROUP BY rn.EmpleadoId, ejercicio.EjercicioId, MONTH(pn.FechaPago)
        ) AS origen
        ON destino.EmpleadoId = origen.EmpleadoId AND destino.EjercicioId = origen.EjercicioId AND destino.Mes = origen.Mes
        WHEN MATCHED THEN UPDATE SET
            BaseGravadaISR = destino.BaseGravadaISR + origen.Gravado,
            BaseExentaISR = destino.BaseExentaISR + origen.Exento,
            BaseIMSS = destino.BaseIMSS + origen.BaseIMSS,
            SubsidioEntregado = destino.SubsidioEntregado + origen.Subsidio,
            ISRRetenido = destino.ISRRetenido + origen.ISR,
            TotalPercepciones = destino.TotalPercepciones + origen.Percepciones,
            TotalDeducciones = destino.TotalDeducciones + origen.Deducciones,
            CuotaObrera = destino.CuotaObrera + origen.IMSS
        WHEN NOT MATCHED THEN
            INSERT (EmpleadoId, EjercicioId, Mes, BaseGravadaISR, BaseExentaISR, BaseIMSS, SubsidioEntregado,
                    ISRRetenido, TotalPercepciones, TotalDeducciones, CuotaObrera)
            VALUES (origen.EmpleadoId, origen.EjercicioId, origen.Mes, origen.Gravado, origen.Exento, origen.BaseIMSS,
                    origen.Subsidio, origen.ISR, origen.Percepciones, origen.Deducciones, origen.IMSS);

        INSERT INTO dbo.DocCFDINomina (EmpresaId, ReciboId, SyncNubeEstatus, EstadoCFDI)
        SELECT e.EmpresaId, rn.ReciboId, 'PENDIENTE', 1
        FROM dbo.DocReciboNomina rn
        JOIN dbo.CatEmpleado e ON e.EmpleadoId = rn.EmpleadoId
        WHERE rn.PeriodoId = @PeriodoId AND NOT EXISTS (SELECT 1 FROM dbo.DocCFDINomina WHERE ReciboId = rn.ReciboId);

        INSERT INTO dbo.LogCalculo (PeriodoId, Tipo, Mensaje) VALUES (@PeriodoId, 'NOMINA', 'Período cerrado, créditos amortizados y CFDIs generados.');
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO


COMMIT TRANSACTION;
PRINT 'Actualización de vacaciones y acumulados completada.';
GO
