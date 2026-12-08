-- =============================================================================
-- Actualización para bases YA instaladas: alta a mitad de periodo.
-- Las bases nuevas ya traen estas fórmulas desde NomiMex_Instalacion.sql.
-- Un trabajador que ingresa a mitad del periodo ordinario cobra solo los días desde su ingreso:
-- DIAS_LABORABLES y DIAS_CONTRATADOS restan @DIAS_ANTES_INGRESO (dato que pone el sistema).
-- Idempotente: solo reemplaza la expresión anterior y conserva cualquier edición posterior del catálogo.
-- Ejecutar con la base seleccionada (por ejemplo: sqlcmd -d NomiMex -i este_archivo.sql).
-- =============================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRANSACTION;

UPDATE dbo.CatFormulaCalculo
   SET Descripcion = N'Días laborables del periodo: días del periodo menos los anteriores al ingreso (alta a mitad del periodo) y los descansos semanales',
       ExpresionCalculo = N'MAX(@DIAS_PERIODO - @DIAS_ANTES_INGRESO - @DESCANSOS, 0)'
 WHERE Nombre = N'DIAS_LABORABLES'
   AND ExpresionCalculo = N'MAX(@DIAS_PERIODO - @DESCANSOS, 0)';
PRINT CONCAT('DIAS_LABORABLES actualizadas: ', @@ROWCOUNT);

UPDATE dbo.CatFormulaCalculo
   SET Descripcion = N'Días laborables que cubre el contrato: días del periodo desde el ingreso x días por semana / 7, sin rebasar los laborables',
       ExpresionCalculo = N'SI(@TIENE_DIAS_SEMANA = 0, @DIAS_LABORABLES, MIN(@DIAS_LABORABLES, REDONDEAR((@DIAS_PERIODO - @DIAS_ANTES_INGRESO) * @DIAS_SEMANA / 7, 4)))'
 WHERE Nombre = N'DIAS_CONTRATADOS'
   AND ExpresionCalculo = N'SI(@TIENE_DIAS_SEMANA = 0, @DIAS_LABORABLES, MIN(@DIAS_LABORABLES, REDONDEAR(@DIAS_PERIODO * @DIAS_SEMANA / 7, 4)))';
PRINT CONCAT('DIAS_CONTRATADOS actualizadas: ', @@ROWCOUNT);

COMMIT TRANSACTION;
GO
