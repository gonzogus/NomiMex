-- Preparación opcional del ejercicio 2027; ejecutar sobre la base de NomiMex ya instalada.
-- Corte de fuentes: 06/12/2026. No se anticipan ISR, subsidio, salarios ni UMA 2027.
-- INEGI: https://www.inegi.org.mx/contenidos/saladeprensa/boletines/2026/uma/uma2026.pdf
-- Jornada semanal 2027: transitorio tercero del decreto DOF 03/03/2026:
-- https://dof.gob.mx/nota_detalle.php?codigo=5781417&fecha=03/03/2026
-- La UMA 2026 sigue vigente hasta el 31/01/2027. Los demás valores deben cargarse
-- únicamente después de verificar las publicaciones oficiales y sus vigencias.
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRANSACTION;
BEGIN TRY
    IF EXISTS (SELECT 1 FROM dbo.CatUMA WITH (UPDLOCK, HOLDLOCK) WHERE Anio = 2026 AND
        (ValorDiario <> 117.31 OR ValorMensual <> 3566.22 OR ValorAnual <> 42794.64 OR
         VigenciaDesde <> '20260201' OR VigenciaHasta <> '20270131'))
        THROW 51021, 'La UMA 2026 existente difiere de INEGI. Revise el registro antes de preparar 2027; no se modificó.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.CatUMA WITH (UPDLOCK, HOLDLOCK) WHERE Anio = 2026)
        INSERT INTO dbo.CatUMA (Anio, ValorDiario, ValorMensual, ValorAnual, VigenciaDesde, VigenciaHasta)
        VALUES (2026, 117.31, 3566.22, 42794.64, '20260201', '20270131');

    -- No se sobrescribe una jornada que ya haya sido configurada.
    IF EXISTS (SELECT 1 FROM dbo.CatEjercicioFiscal WITH (UPDLOCK, HOLDLOCK)
               WHERE Anio = 2027 AND JornadaSemanalHoras <> 46)
        THROW 51022, 'La jornada semanal existente de 2027 no es 46 horas. Revise el ejercicio; no se modificó.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.CatEjercicioFiscal WITH (UPDLOCK, HOLDLOCK) WHERE Anio = 2027)
        INSERT INTO dbo.CatEjercicioFiscal (Anio, Estatus, JornadaSemanalHoras) VALUES (2027, 'ABIERTO', 46);

    EXEC dbo.sp_GenerarDiasFestivosLey @Anio = 2027;
    COMMIT;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK;
    THROW;
END CATCH;
GO

-- Una vez publicados, capture en las tablas existentes los datos oficiales de 2027:
-- CatTablaISR, CatTablaISRAnual, CatTablaSubsidioEmpleo, CatCuotaIMSS,
-- CatSalarioMinimo y CatUMA. Revise también las fórmulas RECIBO aplicables.
-- No ejecute sp_CargarDatosFiscales para extrapolar otro ejercicio.
PRINT 'Ejercicio y días festivos 2027 preparados. Faltan los datos fiscales oficiales de 2027 antes de calcular nómina.';
GO
