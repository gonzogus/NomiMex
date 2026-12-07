-- ==============================================================================
-- OPCIONAL (pruebas): DATOS REALES DE MÁS FARMACIA (JOSE ANTONIO SAUTTO MARTINEZ)
-- No forma parte de la instalación (NomiMex_InstalarTodo.sql no lo ejecuta).
-- Ejecutar a mano, después de la instalación completa, sobre la base donde se quiera la empresa de ejemplo.
-- Validado contra el esquema exacto de NomiMex (Idempotente y con TRY-CATCH)
-- ==============================================================================
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

PRINT ' [OPCIONAL] CARGANDO EMPRESA REAL MÁS FARMACIA Y PLANTILLA DE TRABAJADORES...';
GO

DECLARE @Anio INT = YEAR(GETDATE());
DECLARE @RFC NVARCHAR(13) = N'SAMA510517S97';
DECLARE @EmpresaId INT = (SELECT EmpresaId FROM dbo.CatEmpresa WHERE RFC = @RFC);

-- Validar que existan los catálogos SAT requeridos antes de iniciar
DECLARE @RegimenEmpresaId INT = (SELECT TOP 1 RegimenFiscalId FROM dbo.CatSatRegimenFiscal WHERE Clave = N'612');
DECLARE @RegimenEmpleadoId INT = (SELECT TOP 1 RegimenFiscalId FROM dbo.CatSatRegimenFiscal WHERE Clave = N'605');
DECLARE @RiesgoClase1Id   INT = (SELECT TOP 1 RiesgoPuestoId FROM dbo.CatSatRiesgoPuesto WHERE Clave = N'1');
DECLARE @TipoContratoId   INT = (SELECT TOP 1 TipoContratoId FROM dbo.CatSatTipoContrato WHERE Clave = N'01');
DECLARE @TipoRegimenId    INT = (SELECT TOP 1 TipoRegimenId FROM dbo.CatSatTipoRegimen WHERE Clave = N'02');
DECLARE @TipoJornadaId    INT = (SELECT TOP 1 TipoJornadaId FROM dbo.CatSatTipoJornada WHERE Clave = N'01');
DECLARE @TipoSem          INT = (SELECT TOP 1 PeriodicidadPagoId FROM dbo.CatSatPeriodicidadPago WHERE Clave = N'02'); -- Semanal
DECLARE @TipoQui          INT = (SELECT TOP 1 PeriodicidadPagoId FROM dbo.CatSatPeriodicidadPago WHERE Clave = N'04'); -- Quincenal
DECLARE @TipoEsp          INT = (SELECT TOP 1 PeriodicidadPagoId FROM dbo.CatSatPeriodicidadPago WHERE Clave = N'99'); -- Otra Periodicidad

IF @RegimenEmpresaId IS NULL OR @RegimenEmpleadoId IS NULL OR @RiesgoClase1Id IS NULL
   OR @TipoContratoId IS NULL OR @TipoRegimenId IS NULL OR @TipoJornadaId IS NULL
   OR @TipoSem IS NULL OR @TipoQui IS NULL OR @TipoEsp IS NULL
BEGIN
    THROW 51099, 'Faltan registros base en los catálogos SAT (612, 605, Riesgo 1, Contrato 01, Régimen 02, Jornada 01 o Periodicidades 02/04/99). Ejecute primero NomiMex_Instalacion.sql y NomiMex_Semillas_SAT_2026.sql.', 1;
END

IF NOT EXISTS (SELECT 1 FROM dbo.CatSatCodigoPostal WHERE Clave = N'79560')
BEGIN
    THROW 51098, 'Falta el Código Postal 79560 en CatSatCodigoPostal. Ejecute primero NomiMex_Semillas_SAT_2026.sql.', 1;
END

BEGIN TRY
    BEGIN TRANSACTION;

    -- 1. Empresa activa: MÁS FARMACIA (JOSE ANTONIO SAUTTO MARTINEZ, Régimen 612)
    IF @EmpresaId IS NULL
    BEGIN
        INSERT INTO dbo.CatEmpresa (
            RazonSocial, NombreComercial, RFC, CURP, RegistroPatronal,
            RegimenFiscalId, CodigoPostal, LugarExpedicion,
            ClaveEntidadFederativa, ClaveOrigenRecurso, RiesgoPuestoId, PrimaRiesgoTrabajoPct, Activa
        )
        VALUES (
            N'JOSE ANTONIO SAUTTO MARTINEZ',
            N'MÁS FARMACIA',
            @RFC,
            N'SAMA510517HGTTRN06',
            N'H33-11004-10-0',
            @RegimenEmpresaId,
            N'79560',
            N'79560',
            N'SLP',
            N'IP',
            @RiesgoClase1Id,
            0.50000,
            1
        );
        SET @EmpresaId = CAST(SCOPE_IDENTITY() AS INT);
    END
    ELSE
    BEGIN
        UPDATE dbo.CatEmpresa
        SET NombreComercial = ISNULL(NombreComercial, N'MÁS FARMACIA'),
            RiesgoPuestoId = ISNULL(RiesgoPuestoId, @RiesgoClase1Id),
            Activa = 1,
            FechaModificacion = GETDATE()
        WHERE EmpresaId = @EmpresaId;
    END

    -- 2. Periodicidades de la empresa (1:N) con sus reglas de generación
    IF NOT EXISTS (SELECT 1 FROM dbo.RelEmpresaPeriodicidad WHERE EmpresaId = @EmpresaId AND PeriodicidadPagoId = @TipoSem)
        INSERT INTO dbo.RelEmpresaPeriodicidad (
            EmpresaId, PeriodicidadPagoId, Descripcion, CalculaSeptimoDia, DiaInicio, DiaFin, DiaPago, DiaDescanso,
            TrabajaDomingo, PorcentajePrimaDominical, Activo
        )
        VALUES (@EmpresaId, @TipoSem, N'Semanal', 1, 7, 6, 6, 7, 1, 25.00, 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.RelEmpresaPeriodicidad WHERE EmpresaId = @EmpresaId AND PeriodicidadPagoId = @TipoQui)
        INSERT INTO dbo.RelEmpresaPeriodicidad (
            EmpresaId, PeriodicidadPagoId, Descripcion, CalculaSeptimoDia, DiaInicio, DiaFin, DiaPago, DiaDescanso, Activo
        )
        VALUES (@EmpresaId, @TipoQui, N'Quincenal', 0, NULL, NULL, NULL, 7, 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.RelEmpresaPeriodicidad WHERE EmpresaId = @EmpresaId AND PeriodicidadPagoId = @TipoEsp)
        INSERT INTO dbo.RelEmpresaPeriodicidad (
            EmpresaId, PeriodicidadPagoId, Descripcion, CalculaSeptimoDia, Activo
        )
        VALUES (@EmpresaId, @TipoEsp, N'Otra Periodicidad', 0, 1);

    -- 3. Turnos base
    IF NOT EXISTS (SELECT 1 FROM dbo.CatTurno WHERE Descripcion = N'Turno Diurno Semanal' AND PeriodicidadPagoId = @TipoSem)
        INSERT INTO dbo.CatTurno (Descripcion, Horas, TipoJornadaId, PeriodicidadPagoId, HoraInicio, HoraFin, Activo)
        VALUES (N'Turno Diurno Semanal', 8.00, @TipoJornadaId, @TipoSem, '08:00:00', '16:00:00', 1);

    IF NOT EXISTS (SELECT 1 FROM dbo.CatTurno WHERE Descripcion = N'Turno Diurno Quincenal' AND PeriodicidadPagoId = @TipoQui)
        INSERT INTO dbo.CatTurno (Descripcion, Horas, TipoJornadaId, PeriodicidadPagoId, HoraInicio, HoraFin, Activo)
        VALUES (N'Turno Diurno Quincenal', 8.00, @TipoJornadaId, @TipoQui, '09:00:00', '17:00:00', 1);

    DECLARE @TurnoSemId INT = (SELECT TOP 1 TurnoId FROM dbo.CatTurno WHERE Descripcion = N'Turno Diurno Semanal' AND PeriodicidadPagoId = @TipoSem);
    DECLARE @TurnoQuiId INT = (SELECT TOP 1 TurnoId FROM dbo.CatTurno WHERE Descripcion = N'Turno Diurno Quincenal' AND PeriodicidadPagoId = @TipoQui);

    -- 4. Estructura organizacional de MÁS FARMACIA
    IF NOT EXISTS (SELECT 1 FROM dbo.CatDepartamento WHERE EmpresaId = @EmpresaId AND Clave = N'SMR')
        INSERT INTO dbo.CatDepartamento (EmpresaId, Clave, Descripcion) VALUES (@EmpresaId, N'SMR', N'Santa María del Río');

    IF NOT EXISTS (SELECT 1 FROM dbo.CatPuesto WHERE EmpresaId = @EmpresaId AND Clave = N'MOSTRADOR')
        INSERT INTO dbo.CatPuesto (EmpresaId, Clave, Descripcion) VALUES (@EmpresaId, N'MOSTRADOR', N'Empleado de Mostrador');

    IF NOT EXISTS (SELECT 1 FROM dbo.CatPuesto WHERE EmpresaId = @EmpresaId AND Clave = N'ENC_FARM')
        INSERT INTO dbo.CatPuesto (EmpresaId, Clave, Descripcion) VALUES (@EmpresaId, N'ENC_FARM', N'Encargado de Farmacia');

    DECLARE @DeptoId INT = (SELECT DepartamentoId FROM dbo.CatDepartamento WHERE EmpresaId = @EmpresaId AND Clave = N'SMR');

    -- 5. Empleados reales de MÁS FARMACIA
    DECLARE @UMAVig DECIMAL(12,4) = COALESCE(dbo.fn_ObtenerUMADiaria(@Anio), dbo.fn_ObtenerUMADiariaFecha(GETDATE()), 117.31);
    DECLARE @TopeSBC DECIMAL(18,4) = 25 * @UMAVig;

    DECLARE @Emp TABLE (
        Numero NVARCHAR(15) PRIMARY KEY,
        Nombres NVARCHAR(100), Paterno NVARCHAR(100), Materno NVARCHAR(100),
        Ingreso DATE, Nacimiento DATE, RFC NVARCHAR(13), CURP NVARCHAR(18), NSS NVARCHAR(11),
        SD DECIMAL(18,4), PeriodicidadPagoId INT, TurnoId INT, PuestoClave NVARCHAR(20),
        Anios INT, Factor DECIMAL(12,6)
    );

    INSERT INTO @Emp (Numero, Nombres, Paterno, Materno, Ingreso, Nacimiento, RFC, CURP, NSS, SD, PeriodicidadPagoId, TurnoId, PuestoClave) VALUES
     (N'001', N'María Alejandra',  N'Ventura',   N'Hernández', '2015-11-06', '1995-11-12', N'VEHA951112XXX', N'VEHA951112MXXXXX00', N'00000000001', 315.04, @TipoSem, @TurnoSemId, N'MOSTRADOR'),
     (N'002', N'María Oralia',     N'Hernández', N'del Cruz',  '2024-04-07', '1989-12-06', N'HECO891206XXX', N'HECO891206MXXXXX00', N'00000000002', 315.04, @TipoSem, @TurnoSemId, N'MOSTRADOR'),
     (N'003', N'Alicia',           N'Hernández', N'Ventura',   '2025-04-13', '1981-02-09', N'HEVA810209XXX', N'HEVA810209MXXXXX00', N'00000000003', 315.04, @TipoSem, @TurnoSemId, N'MOSTRADOR'),
     (N'011', N'María Guadalupe',  N'Hernández', N'Ventura',   '2007-03-14', '1977-05-01', N'HEVM770501XXX', N'HEVM770501MSPXXX00', N'41937716946', 350.00, @TipoQui, @TurnoQuiId, N'ENC_FARM');

    UPDATE @Emp
    SET Anios = dbo.fn_AniosCumplidos(Ingreso, CAST(GETDATE() AS DATE));

    UPDATE @Emp
    SET Factor = dbo.fn_FactorIntegracion(Anios, 15, 25, 0, SD);

    INSERT INTO dbo.CatEmpleado (EmpresaId, NumeroEmpleado, Nombres, ApellidoPaterno, ApellidoMaterno, FechaIngreso, FechaNacimiento, Sexo, TurnoId, Estatus)
    SELECT @EmpresaId, e.Numero, e.Nombres, e.Paterno, e.Materno, e.Ingreso, e.Nacimiento, 'M', e.TurnoId, 'ACTIVO'
    FROM @Emp e
    WHERE NOT EXISTS (SELECT 1 FROM dbo.CatEmpleado x WHERE x.EmpresaId = @EmpresaId AND x.NumeroEmpleado = e.Numero);

    INSERT INTO dbo.CatEmpleadoDatosFiscales (EmpleadoId, RFC, CURP, RegimenFiscalSAT, CodigoPostal, ClaveEntidadFederativa)
    SELECT m.EmpleadoId, e.RFC, e.CURP, @RegimenEmpleadoId, N'79560', N'SLP'
    FROM @Emp e
    INNER JOIN dbo.CatEmpleado m ON m.EmpresaId = @EmpresaId AND m.NumeroEmpleado = e.Numero
    WHERE NOT EXISTS (SELECT 1 FROM dbo.CatEmpleadoDatosFiscales f WHERE f.EmpleadoId = m.EmpleadoId);

    INSERT INTO dbo.CatEmpleadoDatosIMSS (EmpleadoId, NSS, SalarioDiario, SalarioDiarioIntegrado, SBC, TipoRiesgo)
    SELECT m.EmpleadoId, e.NSS, e.SD, ROUND(e.SD * e.Factor, 4),
           CASE WHEN ROUND(e.SD * e.Factor, 4) > @TopeSBC THEN @TopeSBC ELSE ROUND(e.SD * e.Factor, 4) END,
           @RiesgoClase1Id
    FROM @Emp e
    INNER JOIN dbo.CatEmpleado m ON m.EmpresaId = @EmpresaId AND m.NumeroEmpleado = e.Numero
    WHERE NOT EXISTS (SELECT 1 FROM dbo.CatEmpleadoDatosIMSS i WHERE i.EmpleadoId = m.EmpleadoId);

    INSERT INTO dbo.DocContratoEmpleado (
        EmpleadoId, TipoContratoId, DepartamentoId, PuestoId, TipoJornadaId, PeriodicidadPagoId,
        TipoRegimenId, SalarioBaseCotizacion, SalarioDiarioIntegrado, ZonaSMG, FechaInicio, Activo
    )
    SELECT m.EmpleadoId, @TipoContratoId, @DeptoId, p.PuestoId, @TipoJornadaId, e.PeriodicidadPagoId,
           @TipoRegimenId, i.SBC, i.SalarioDiarioIntegrado, N'GENERAL', e.Ingreso, 1
    FROM @Emp e
    INNER JOIN dbo.CatEmpleado m ON m.EmpresaId = @EmpresaId AND m.NumeroEmpleado = e.Numero
    INNER JOIN dbo.CatEmpleadoDatosIMSS i ON i.EmpleadoId = m.EmpleadoId
    INNER JOIN dbo.CatPuesto p ON p.EmpresaId = @EmpresaId AND p.Clave = e.PuestoClave
    WHERE NOT EXISTS (SELECT 1 FROM dbo.DocContratoEmpleado c WHERE c.EmpleadoId = m.EmpleadoId AND c.Activo = 1);

    INSERT INTO dbo.HistEmpleadoSalario (EmpleadoId, FechaEfectiva, SalarioDiario, SDI, SBC, FactorIntegracion, MotivoCambio)
    SELECT m.EmpleadoId, e.Ingreso, i.SalarioDiario, i.SalarioDiarioIntegrado, i.SBC, e.Factor, N'Alta de empleado (MÁS FARMACIA)'
    FROM @Emp e
    INNER JOIN dbo.CatEmpleado m ON m.EmpresaId = @EmpresaId AND m.NumeroEmpleado = e.Numero
    INNER JOIN dbo.CatEmpleadoDatosIMSS i ON i.EmpleadoId = m.EmpleadoId
    WHERE NOT EXISTS (SELECT 1 FROM dbo.HistEmpleadoSalario h WHERE h.EmpleadoId = m.EmpleadoId);

    COMMIT TRANSACTION;
    PRINT ' ✅ Datos reales de MÁS FARMACIA (JOSE ANTONIO SAUTTO MARTINEZ) cargados correctamente.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH
GO

SELECT 'Empresa' AS Dato, RazonSocial AS Detalle, CAST(COUNT(*) AS NVARCHAR(20)) AS Total
FROM dbo.CatEmpresa WHERE RFC = N'SAMA510517S97' GROUP BY RazonSocial
UNION ALL
SELECT 'Periodicidades', N'Semanal, Quincenal, Otra', CAST(COUNT(*) AS NVARCHAR(20))
FROM dbo.RelEmpresaPeriodicidad ep INNER JOIN dbo.CatEmpresa e ON e.EmpresaId = ep.EmpresaId WHERE e.RFC = N'SAMA510517S97' AND ep.Activo = 1
UNION ALL
SELECT 'Empleados', N'Plantilla activa Santa María del Río', CAST(COUNT(*) AS NVARCHAR(20))
FROM dbo.CatEmpleado emp INNER JOIN dbo.CatEmpresa e ON e.EmpresaId = emp.EmpresaId WHERE e.RFC = N'SAMA510517S97';
GO
