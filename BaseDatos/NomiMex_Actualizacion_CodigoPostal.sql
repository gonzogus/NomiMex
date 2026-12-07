-- Actualización para una base NomiMex existente, después de verificar un respaldo.
-- Ejecute contra la base correcta con sqlcmd y luego instale la aplicación actualizada:
-- sqlcmd -S <servidor> -E -b -f 65001 -d <base> -i NomiMex_Actualizacion_CodigoPostal.sql
-- La conversión conserva los valores anteriores 0 y 1. Para recuperar el valor SAT 2,
-- vuelva a importar el catálogo oficial completo; un valor previamente convertido a BIT
-- no permite distinguir los valores originales 1 y 2.
:ON ERROR EXIT
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

DECLARE @Tipo SYSNAME, @Nulo BIT;
SELECT @Tipo = TYPE_NAME(user_type_id), @Nulo = is_nullable
FROM sys.columns
WHERE object_id = OBJECT_ID(N'dbo.CatSatCodigoPostal', N'U')
  AND name = N'EstimuloFranjaFronteriza';

IF @Tipo IS NULL OR @Tipo NOT IN (N'bit', N'tinyint') OR @Nulo <> 0
    THROW 51120, 'La columna de estímulo postal no tiene el esquema esperado.', 1;

IF @Tipo = N'bit'
    ALTER TABLE dbo.CatSatCodigoPostal ALTER COLUMN EstimuloFranjaFronteriza TINYINT NOT NULL;

IF EXISTS (SELECT 1 FROM dbo.CatSatCodigoPostal WHERE EstimuloFranjaFronteriza NOT IN (0, 1, 2))
    THROW 51121, 'Existen valores de estímulo postal fuera del catálogo SAT; revíselos antes de actualizar.', 1;

IF NOT EXISTS (
    SELECT 1 FROM sys.check_constraints
    WHERE parent_object_id = OBJECT_ID(N'dbo.CatSatCodigoPostal', N'U')
      AND name = N'CK_CatSatCodigoPostal_Estimulo')
    ALTER TABLE dbo.CatSatCodigoPostal WITH CHECK
        ADD CONSTRAINT CK_CatSatCodigoPostal_Estimulo CHECK (EstimuloFranjaFronteriza IN (0, 1, 2));

COMMIT TRANSACTION;
