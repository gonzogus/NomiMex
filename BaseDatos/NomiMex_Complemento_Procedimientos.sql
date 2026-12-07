-- ==============================================================================
-- NomiMex - Paso 2 de 5: procedimientos almacenados que invoca la aplicación de escritorio
-- (autenticación, roles, correo, bitácora, días festivos, incidencias fijas, reversa y tarifas).
-- Ejecutar después de NomiMex_Instalacion.sql, sobre la base creada. Es idempotente (CREATE OR ALTER).
-- ==============================================================================
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET NOCOUNT ON;
GO

PRINT ' Creando procedimientos de la aplicación (sp_Auth_*, sp_Config_*, sp_Log_*, nómina)...';
GO

-- Procedimientos de Seguridad y RBAC
CREATE OR ALTER PROCEDURE dbo.sp_Auth_CrearUsuario
    @NombreUsuario NVARCHAR(50),
    @Email NVARCHAR(150),
    @NombreMostrar NVARCHAR(150),
    @Contrasena NVARCHAR(256),
    @RequiereCambioPwd BIT = 0,
    @UsuarioId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    IF LEN(ISNULL(@NombreUsuario, N'')) < 4
    BEGIN RAISERROR('NombreUsuario debe tener al menos 4 caracteres.', 16, 1); RETURN; END
    IF LEN(ISNULL(@Contrasena, N'')) < 10
    BEGIN RAISERROR('La contraseña debe tener al menos 10 caracteres.', 16, 1); RETURN; END
    IF @Email NOT LIKE '%_@_%._%'
    BEGIN RAISERROR('Email no tiene formato válido.', 16, 1); RETURN; END
    IF EXISTS (SELECT 1 FROM dbo.CatUsuario WHERE NombreUsuario = @NombreUsuario)
    BEGIN RAISERROR('NombreUsuario ya existe.', 16, 1); RETURN; END
    IF EXISTS (SELECT 1 FROM dbo.CatUsuario WHERE Email = @Email)
    BEGIN RAISERROR('Email ya existe.', 16, 1); RETURN; END

    DECLARE @Salt VARBINARY(32) = CRYPT_GEN_RANDOM(32);
    DECLARE @Hash VARBINARY(64) = dbo.fn_Auth_HashContrasena(@Contrasena, @Salt);

    INSERT INTO dbo.CatUsuario (NombreUsuario, Email, NombreMostrar, ContrasenaHash, ContrasenaSalt, RequiereCambioPwd)
    VALUES (@NombreUsuario, @Email, @NombreMostrar, @Hash, @Salt, @RequiereCambioPwd);

    SET @UsuarioId = SCOPE_IDENTITY();
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Auth_IniciarSesion
    @NombreUsuario NVARCHAR(50),
    @Contrasena    NVARCHAR(256),
    @IpOrigen      NVARCHAR(45)  = NULL,
    @UserAgent     NVARCHAR(300) = NULL,
    @TokenSesion   NVARCHAR(128) OUTPUT,
    @UsuarioId     INT           OUTPUT,
    @RequiereCambio BIT          OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT @UsuarioId = NULL, @TokenSesion = NULL, @RequiereCambio = NULL;
    DECLARE @Salt VARBINARY(32), @HashAlmacenado VARBINARY(64), @Activo BIT, @Bloqueado BIT;

    SELECT @UsuarioId = UsuarioId, @Salt = ContrasenaSalt, @HashAlmacenado = ContrasenaHash,
           @Activo = Activo, @Bloqueado = Bloqueado, @RequiereCambio = RequiereCambioPwd
    FROM dbo.CatUsuario WHERE NombreUsuario = @NombreUsuario;

    IF @UsuarioId IS NULL
    BEGIN
        INSERT INTO dbo.LogAuth (UsuarioId, Evento, Exitoso, Detalle, IpOrigen, UserAgent)
        VALUES (NULL, 'LOGIN_FALLIDO', 0, CONCAT('Usuario inexistente: ', @NombreUsuario), @IpOrigen, @UserAgent);
        RAISERROR('Credenciales inválidas.', 16, 1); RETURN;
    END

    IF @Activo = 0
    BEGIN
        INSERT INTO dbo.LogAuth (UsuarioId, Evento, Exitoso, Detalle, IpOrigen, UserAgent)
        VALUES (@UsuarioId, 'LOGIN_BLOQUEADO', 0, 'Cuenta inactiva.', @IpOrigen, @UserAgent);
        RAISERROR('El usuario está inactivo. Solicite al administrador que lo reactive.', 16, 1); RETURN;
    END

    IF @Bloqueado = 1
    BEGIN
        INSERT INTO dbo.LogAuth (UsuarioId, Evento, Exitoso, Detalle, IpOrigen, UserAgent)
        VALUES (@UsuarioId, 'LOGIN_BLOQUEADO', 0, 'Cuenta bloqueada.', @IpOrigen, @UserAgent);
        RAISERROR('El usuario está bloqueado por intentos fallidos. Solicite al administrador que lo desbloquee en Usuarios.', 16, 1); RETURN;
    END

    IF dbo.fn_Auth_HashContrasena(@Contrasena, @Salt) <> @HashAlmacenado
    BEGIN
        DECLARE @Intentos SMALLINT;
        UPDATE dbo.CatUsuario SET @Intentos = IntentosFallidos = IntentosFallidos + 1,
            Bloqueado = CASE WHEN IntentosFallidos + 1 >= 5 THEN 1 ELSE 0 END
        WHERE UsuarioId = @UsuarioId;

        INSERT INTO dbo.LogAuth (UsuarioId, Evento, Exitoso, Detalle, IpOrigen, UserAgent)
        VALUES (@UsuarioId, 'LOGIN_FALLIDO', 0, 'Contraseña incorrecta.', @IpOrigen, @UserAgent);

        IF @Intentos >= 5
        BEGIN
            INSERT INTO dbo.LogAuth (UsuarioId, Evento, Exitoso, Detalle, IpOrigen, UserAgent)
            VALUES (@UsuarioId, 'CUENTA_BLOQUEADA', 0, 'Bloqueo automático tras 5 intentos fallidos.', @IpOrigen, @UserAgent);
            RAISERROR('Credenciales inválidas. El usuario quedó bloqueado tras 5 intentos fallidos; solicite al administrador que lo desbloquee.', 16, 1); RETURN;
        END
        IF @Intentos >= 3
        BEGIN
            DECLARE @Restantes INT = 5 - @Intentos;
            RAISERROR('Credenciales inválidas. Le quedan %d intento(s) antes de que el usuario se bloquee.', 16, 1, @Restantes); RETURN;
        END
        RAISERROR('Credenciales inválidas.', 16, 1); RETURN;
    END

    -- Éxito
    UPDATE dbo.CatUsuario SET IntentosFallidos = 0, UltimoAccesoUtc = SYSUTCDATETIME() WHERE UsuarioId = @UsuarioId;
    SET @TokenSesion = CONVERT(NVARCHAR(36), NEWID()) + '-' + CONVERT(NVARCHAR(36), NEWID());
    DECLARE @TokenHash VARBINARY(64) = dbo.fn_Auth_HashToken(@TokenSesion);

    INSERT INTO dbo.ProcSesionUsuario (UsuarioId, TokenHash, ExpiraUtc, IpOrigen, UserAgent)
    VALUES (@UsuarioId, @TokenHash, DATEADD(MINUTE, 480, SYSUTCDATETIME()), @IpOrigen, @UserAgent);

    INSERT INTO dbo.LogAuth (UsuarioId, Evento, Exitoso, Detalle, IpOrigen, UserAgent)
    VALUES (@UsuarioId, 'LOGIN_EXITOSO', 1, 'Inicio de sesión completado.', @IpOrigen, @UserAgent);
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Auth_CerrarSesion
    @TokenSesion NVARCHAR(128)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @TokenHash VARBINARY(64) = dbo.fn_Auth_HashToken(@TokenSesion);
    UPDATE dbo.ProcSesionUsuario SET RevocadaUtc = SYSUTCDATETIME()
    WHERE TokenHash = @TokenHash AND RevocadaUtc IS NULL;
END
GO

/* ----------------------------------------------------------------------------
   SP 4: Cambiar la contraseña desde una sesión iniciada, validando primero la
   contraseña actual. Reinicia RequiereCambioPwd = 0.
---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_Auth_CambiarContrasena
    @UsuarioId        INT,
    @ContrasenaActual NVARCHAR(256),
    @NuevaContrasena  NVARCHAR(256)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Salt VARBINARY(32), @Hash VARBINARY(64), @Activo BIT, @Bloqueado BIT;
    SELECT @Salt = ContrasenaSalt, @Hash = ContrasenaHash, @Activo = Activo, @Bloqueado = Bloqueado
    FROM dbo.CatUsuario
    WHERE UsuarioId = @UsuarioId;

    IF @Salt IS NULL
    BEGIN RAISERROR('El usuario no existe.', 16, 1); RETURN; END

    IF @Activo = 0 OR @Bloqueado = 1
    BEGIN RAISERROR('El usuario está inactivo o bloqueado.', 16, 1); RETURN; END

    IF dbo.fn_Auth_HashContrasena(@ContrasenaActual, @Salt) <> @Hash
    BEGIN
        INSERT INTO dbo.LogAuth (UsuarioId, Evento, Exitoso, Detalle)
        VALUES (@UsuarioId, 'PWD_CAMBIO', 0, 'Contraseña actual incorrecta.');
        RAISERROR('La contraseña actual es incorrecta.', 16, 1);
        RETURN;
    END

    IF LEN(ISNULL(@NuevaContrasena, N'')) < 10
    BEGIN RAISERROR('La nueva contraseña debe tener al menos 10 caracteres.', 16, 1); RETURN; END

    IF dbo.fn_Auth_HashContrasena(@NuevaContrasena, @Salt) = @Hash
    BEGIN RAISERROR('La nueva contraseña debe ser diferente de la actual.', 16, 1); RETURN; END

    DECLARE @OuterTran INT = @@TRANCOUNT;
    IF @OuterTran = 0 BEGIN TRANSACTION;

    BEGIN TRY
        DECLARE @NuevaSalt VARBINARY(32) = CRYPT_GEN_RANDOM(32);

        UPDATE dbo.CatUsuario
        SET ContrasenaSalt    = @NuevaSalt,
            ContrasenaHash    = dbo.fn_Auth_HashContrasena(@NuevaContrasena, @NuevaSalt),
            RequiereCambioPwd = 0,
            FechaUpdateUtc    = SYSUTCDATETIME()
        WHERE UsuarioId = @UsuarioId;

        INSERT INTO dbo.LogAuth (UsuarioId, Evento, Exitoso, Detalle)
        VALUES (@UsuarioId, 'PWD_CAMBIO', 1, 'Contraseña actualizada desde sesión iniciada.');

        IF @OuterTran = 0 COMMIT;
    END TRY
    BEGIN CATCH
        IF @OuterTran = 0 AND XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

/* ----------------------------------------------------------------------------
   SP 1: Validar que el correo exista y pertenezca a un usuario activo.
---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_Auth_ValidarCorreoRecuperacion
    @Email         NVARCHAR(150),
    @UsuarioId     INT           OUTPUT,
    @NombreMostrar NVARCHAR(150) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT @UsuarioId = NULL, @NombreMostrar = NULL;

    SELECT @UsuarioId = UsuarioId, @NombreMostrar = NombreMostrar
    FROM dbo.CatUsuario
    WHERE Email = @Email AND Activo = 1 AND Bloqueado = 0;

    IF @UsuarioId IS NULL
    BEGIN
        RAISERROR('No existe una cuenta activa asociada a ese correo electrónico.', 16, 1);
        RETURN;
    END
END
GO

/* ----------------------------------------------------------------------------
   SP 2: Registrar un nuevo código temporal (vigencia 15 min por defecto) e
   invalidar los códigos previos no utilizados del mismo usuario.
   El código viaja en claro desde la capa de negocio; aquí sólo se guarda su
   hash (combinado con el UsuarioId para evitar colisiones entre usuarios).
---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_Auth_GenerarCodigoRecuperacion
    @Email           NVARCHAR(150),
    @Codigo          NVARCHAR(128),
    @MinutosVigencia INT           = 15,
    @IpSolicitud     NVARCHAR(45)  = NULL,
    @UsuarioId       INT           OUTPUT,
    @NombreMostrar   NVARCHAR(150) OUTPUT,
    @ExpiraUtc       DATETIME2(0)  OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT @UsuarioId = UsuarioId, @NombreMostrar = NombreMostrar
    FROM dbo.CatUsuario
    WHERE Email = @Email AND Activo = 1 AND Bloqueado = 0;

    IF @UsuarioId IS NULL
    BEGIN
        RAISERROR('No existe una cuenta activa asociada a ese correo electrónico.', 16, 1);
        RETURN;
    END

    IF @MinutosVigencia IS NULL OR @MinutosVigencia <= 0
        SET @MinutosVigencia = 15;

    DECLARE @TokenHash VARBINARY(64) = dbo.fn_Auth_HashToken(CONCAT(@Codigo, N'|', @UsuarioId));
    SET @ExpiraUtc = DATEADD(MINUTE, @MinutosVigencia, SYSUTCDATETIME());

    DECLARE @OuterTran INT = @@TRANCOUNT;
    IF @OuterTran = 0 BEGIN TRANSACTION;

    BEGIN TRY
        -- Invalida cualquier código previo vigente/no utilizado del usuario.
        UPDATE dbo.ProcRecuperacionContrasena
        SET Usado = 1, UsadoUtc = SYSUTCDATETIME()
        WHERE UsuarioId = @UsuarioId AND Usado = 0;

        INSERT INTO dbo.ProcRecuperacionContrasena (UsuarioId, TokenHash, ExpiraUtc, IpSolicitud)
        VALUES (@UsuarioId, @TokenHash, @ExpiraUtc, @IpSolicitud);

        INSERT INTO dbo.LogAuth (UsuarioId, Evento, Exitoso, Detalle, IpOrigen)
        VALUES (@UsuarioId, 'RECUP_SOLICITUD', 1, 'Código de recuperación generado.', @IpSolicitud);

        IF @OuterTran = 0 COMMIT;
    END TRY
    BEGIN CATCH
        IF @OuterTran = 0 AND XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

/* ----------------------------------------------------------------------------
   SP 3: Validar el código (vigente y Usado = 0), actualizar la contraseña
   cifrada, reiniciar RequiereCambioPwd = 0 y marcar el código como utilizado,
   todo dentro de una transacción. Revoca las sesiones activas por seguridad.
---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_Auth_RestablecerContrasena
    @Email           NVARCHAR(150),
    @Codigo          NVARCHAR(128),
    @NuevaContrasena NVARCHAR(256),
    @IpSolicitud     NVARCHAR(45) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @UsuarioId INT;
    SELECT @UsuarioId = UsuarioId
    FROM dbo.CatUsuario
    WHERE Email = @Email AND Activo = 1 AND Bloqueado = 0;

    IF @UsuarioId IS NULL
    BEGIN
        RAISERROR('No existe una cuenta activa asociada a ese correo electrónico.', 16, 1);
        RETURN;
    END

    IF LEN(ISNULL(@NuevaContrasena, N'')) < 10
    BEGIN
        RAISERROR('La nueva contraseña debe tener al menos 10 caracteres.', 16, 1);
        RETURN;
    END

    DECLARE @TokenHash VARBINARY(64) = dbo.fn_Auth_HashToken(CONCAT(@Codigo, N'|', @UsuarioId));
    DECLARE @RecuperacionId UNIQUEIDENTIFIER;

    SELECT @RecuperacionId = RecuperacionId
    FROM dbo.ProcRecuperacionContrasena
    WHERE UsuarioId = @UsuarioId AND TokenHash = @TokenHash
      AND Usado = 0 AND ExpiraUtc > SYSUTCDATETIME();

    IF @RecuperacionId IS NULL
    BEGIN
        INSERT INTO dbo.LogAuth (UsuarioId, Evento, Exitoso, Detalle, IpOrigen)
        VALUES (@UsuarioId, 'RECUP_FALLIDO', 0, 'Código inválido, expirado o ya utilizado.', @IpSolicitud);
        RAISERROR('El código es inválido, expiró o ya fue utilizado. Solicite uno nuevo.', 16, 1);
        RETURN;
    END

    DECLARE @OuterTran INT = @@TRANCOUNT;
    IF @OuterTran = 0 BEGIN TRANSACTION;

    BEGIN TRY
        DECLARE @Salt VARBINARY(32) = CRYPT_GEN_RANDOM(32);

        UPDATE dbo.CatUsuario
        SET ContrasenaSalt    = @Salt,
            ContrasenaHash    = dbo.fn_Auth_HashContrasena(@NuevaContrasena, @Salt),
            RequiereCambioPwd = 0,
            IntentosFallidos  = 0,
            Bloqueado         = 0,
            FechaUpdateUtc    = SYSUTCDATETIME()
        WHERE UsuarioId = @UsuarioId;

        -- Quema el token utilizado.
        UPDATE dbo.ProcRecuperacionContrasena
        SET Usado = 1, UsadoUtc = SYSUTCDATETIME()
        WHERE RecuperacionId = @RecuperacionId;

        -- Revoca sesiones abiertas: tras un reseteo deben volver a autenticarse.
        UPDATE dbo.ProcSesionUsuario
        SET RevocadaUtc = SYSUTCDATETIME()
        WHERE UsuarioId = @UsuarioId AND RevocadaUtc IS NULL;

        INSERT INTO dbo.LogAuth (UsuarioId, Evento, Exitoso, Detalle, IpOrigen)
        VALUES (@UsuarioId, 'RECUP_EXITO', 1, 'Contraseña restablecida con código de recuperación.', @IpSolicitud);

        IF @OuterTran = 0 COMMIT;
    END TRY
    BEGIN CATCH
        IF @OuterTran = 0 AND XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_AsignarRolUsuario
    @UsuarioId INT,
    @CodigoRol NVARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @RolId INT;
    SELECT @RolId = RolId FROM dbo.CatRol WHERE Codigo = @CodigoRol AND Activo = 1;
    IF @RolId IS NULL BEGIN RAISERROR('Rol %s no existe o está inactivo.', 16, 1, @CodigoRol); RETURN; END
    IF NOT EXISTS (SELECT 1 FROM dbo.CatUsuario WHERE UsuarioId = @UsuarioId)
        BEGIN RAISERROR('Usuario %d no existe.', 16, 1, @UsuarioId); RETURN; END
    IF NOT EXISTS (SELECT 1 FROM dbo.RelUsuarioRol WHERE UsuarioId = @UsuarioId AND RolId = @RolId)
        INSERT INTO dbo.RelUsuarioRol (UsuarioId, RolId) VALUES (@UsuarioId, @RolId);

    INSERT INTO dbo.LogAuth (UsuarioId, Evento, Exitoso, Detalle)
    VALUES (@UsuarioId, 'ROL_ASIGNADO', 1, CONCAT('Rol=', @CodigoRol));
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_QuitarRolUsuario
    @UsuarioId INT,
    @CodigoRol NVARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @RolId INT;
    SELECT @RolId = RolId FROM dbo.CatRol WHERE Codigo = @CodigoRol;
    IF @RolId IS NULL RETURN;
    DELETE FROM dbo.RelUsuarioRol WHERE UsuarioId = @UsuarioId AND RolId = @RolId;
    IF @@ROWCOUNT > 0
        INSERT INTO dbo.LogAuth (UsuarioId, Evento, Exitoso, Detalle)
        VALUES (@UsuarioId, 'ROL_REMOVIDO', 1, CONCAT('Rol=', @CodigoRol));
END
GO

/* ============================================================================
   CONFIGURACIÓN DE CORREO (SMTP)
============================================================================ */

/* ----------------------------------------------------------------------------
   Devuelve la configuración SMTP activa (registro único de operación).
---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_Config_ObtenerCorreo
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (1)
        IdConfigCorreo, ServidorSmtp, Puerto, UsaSsl, CorreoRemitente, NombreMostrar,
        UsuarioSmtp, PasswordCifrado, AsuntoDefaultRecibo, CuerpoDefaultRecibo,
        Activo, FechaUltimaModificacion
    FROM dbo.CatConfiguracionCorreo
    ORDER BY Activo DESC, IdConfigCorreo DESC;
END
GO

/* ----------------------------------------------------------------------------
   Inserta o actualiza la configuración SMTP (registro único).
   Si @PasswordCifrado llega NULL se conserva la contraseña previamente guardada.
---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_Config_GuardarCorreo
    @IdConfigCorreo      INT            = NULL,
    @ServidorSmtp        NVARCHAR(150),
    @Puerto              INT,
    @UsaSsl              BIT,
    @CorreoRemitente     NVARCHAR(150),
    @NombreMostrar       NVARCHAR(150)  = NULL,
    @UsuarioSmtp         NVARCHAR(150)  = NULL,
    @PasswordCifrado     NVARCHAR(512)  = NULL,
    @AsuntoDefaultRecibo NVARCHAR(200)  = NULL,
    @CuerpoDefaultRecibo NVARCHAR(MAX)  = NULL,
    @Activo              BIT            = 1,
    @IdResultado         INT            OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF @IdConfigCorreo IS NULL
        SELECT @IdConfigCorreo = IdConfigCorreo
        FROM dbo.CatConfiguracionCorreo
        ORDER BY IdConfigCorreo ASC;

    IF @IdConfigCorreo IS NULL
    BEGIN
        INSERT INTO dbo.CatConfiguracionCorreo
            (ServidorSmtp, Puerto, UsaSsl, CorreoRemitente, NombreMostrar, UsuarioSmtp,
             PasswordCifrado, AsuntoDefaultRecibo, CuerpoDefaultRecibo, Activo, FechaUltimaModificacion)
        VALUES
            (@ServidorSmtp, @Puerto, @UsaSsl, @CorreoRemitente, @NombreMostrar, @UsuarioSmtp,
             @PasswordCifrado, @AsuntoDefaultRecibo, @CuerpoDefaultRecibo, @Activo, SYSUTCDATETIME());

        SET @IdResultado = CAST(SCOPE_IDENTITY() AS INT);
    END
    ELSE
    BEGIN
        UPDATE dbo.CatConfiguracionCorreo
        SET ServidorSmtp            = @ServidorSmtp,
            Puerto                  = @Puerto,
            UsaSsl                  = @UsaSsl,
            CorreoRemitente         = @CorreoRemitente,
            NombreMostrar           = @NombreMostrar,
            UsuarioSmtp             = @UsuarioSmtp,
            PasswordCifrado         = COALESCE(@PasswordCifrado, PasswordCifrado),
            AsuntoDefaultRecibo     = @AsuntoDefaultRecibo,
            CuerpoDefaultRecibo     = @CuerpoDefaultRecibo,
            Activo                  = @Activo,
            FechaUltimaModificacion = SYSUTCDATETIME()
        WHERE IdConfigCorreo = @IdConfigCorreo;

        SET @IdResultado = @IdConfigCorreo;
    END
END
GO

/* ============================================================================
   BITÁCORA DEL SISTEMA (LogSistema)
============================================================================ */

/* ----------------------------------------------------------------------------
   Inserta un evento en la bitácora. Valida el nivel permitido.
---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_Log_Insertar
    @Nivel          VARCHAR(12),
    @Modulo         NVARCHAR(60)   = NULL,
    @Mensaje        NVARCHAR(1000),
    @DetalleTecnico NVARCHAR(MAX)  = NULL,
    @IdUsuario      INT            = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Nivel NOT IN ('INFO', 'ADVERTENCIA', 'ERROR', 'SEGURIDAD')
        SET @Nivel = 'INFO';

    IF @IdUsuario IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CatUsuario WHERE UsuarioId = @IdUsuario)
        SET @IdUsuario = NULL;

    INSERT INTO dbo.LogSistema (Nivel, Modulo, Mensaje, DetalleTecnico, IdUsuario)
    VALUES (@Nivel, @Modulo, LEFT(ISNULL(@Mensaje, N''), 1000), @DetalleTecnico, @IdUsuario);
END
GO

/* ----------------------------------------------------------------------------
   Consulta la bitácora con filtros opcionales por rango de fechas, nivel y módulo.
   @Nivel = NULL o 'TODOS' devuelve todos los niveles.
---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_Log_Consultar
    @FechaInicio DATETIME     = NULL,
    @FechaFin    DATETIME     = NULL,
    @Nivel       VARCHAR(12)  = NULL,
    @Modulo      NVARCHAR(60) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Nivel = 'TODOS' SET @Nivel = NULL;

    SELECT
        l.IdLog, l.FechaHora, l.Nivel, l.Modulo, l.Mensaje, l.DetalleTecnico,
        l.IdUsuario, u.NombreUsuario
    FROM dbo.LogSistema l
    LEFT JOIN dbo.CatUsuario u ON u.UsuarioId = l.IdUsuario
    WHERE (@FechaInicio IS NULL OR l.FechaHora >= @FechaInicio)
      AND (@FechaFin    IS NULL OR l.FechaHora <  DATEADD(DAY, 1, CAST(@FechaFin AS DATE)))
      AND (@Nivel       IS NULL OR l.Nivel  = @Nivel)
      AND (@Modulo      IS NULL OR l.Modulo = @Modulo)
    ORDER BY l.FechaHora DESC, l.IdLog DESC;
END
GO

/* ----------------------------------------------------------------------------
   Depura los registros de bitácora anteriores a @DiasRetencion días.
   Devuelve el número de filas eliminadas.
---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_Log_Depurar
    @DiasRetencion INT,
    @Eliminados    INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF @DiasRetencion IS NULL OR @DiasRetencion < 1
        SET @DiasRetencion = 90;

    DECLARE @Limite DATETIME = DATEADD(DAY, -@DiasRetencion, GETDATE());

    DELETE FROM dbo.LogSistema
    WHERE FechaHora < @Limite;

    SET @Eliminados = @@ROWCOUNT;
END
GO

-- sp_GenerarDiasFestivosLey (Genera los días de descanso obligatorio del Art. 74 LFT para un año; idempotente)
-- Fechas: 1-ene; 1er lunes de febrero; 3er lunes de marzo; 1-may; 16-sep; 3er lunes de noviembre;
-- 1-oct cada seis anios desde 2024 para la transmision del Ejecutivo; 25-dic conforme al texto vigente consultado.
-- Las jornadas electorales y demás festivos locales se capturan como festivos de ley o de empresa desde la aplicación.
CREATE OR ALTER PROCEDURE dbo.sp_GenerarDiasFestivosLey
    @Anio INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @Anio IS NULL OR @Anio < 2000 OR @Anio > 2100
    BEGIN
        RAISERROR('El año %d no es válido para generar días festivos (2000-2100).', 16, 1, @Anio);
        RETURN;
    END

    DECLARE @Feb DATE = DATEFROMPARTS(@Anio, 2, 1);
    DECLARE @Mar DATE = DATEFROMPARTS(@Anio, 3, 1);
    DECLARE @Nov DATE = DATEFROMPARTS(@Anio, 11, 1);

    -- Primer lunes de cada mes: 1900-01-01 fue lunes, por lo que (DATEDIFF % 7) = 0 identifica a los lunes
    DECLARE @PrimerLunesFeb DATE = DATEADD(DAY, (7 - (DATEDIFF(DAY, '19000101', @Feb) % 7)) % 7, @Feb);
    DECLARE @PrimerLunesMar DATE = DATEADD(DAY, (7 - (DATEDIFF(DAY, '19000101', @Mar) % 7)) % 7, @Mar);
    DECLARE @PrimerLunesNov DATE = DATEADD(DAY, (7 - (DATEDIFF(DAY, '19000101', @Nov) % 7)) % 7, @Nov);

    DECLARE @Festivos TABLE (Fecha DATE NOT NULL, Descripcion NVARCHAR(100) NOT NULL);
    INSERT INTO @Festivos (Fecha, Descripcion) VALUES
        (DATEFROMPARTS(@Anio, 1, 1),  N'Año Nuevo'),
        (@PrimerLunesFeb,             N'Día de la Constitución (primer lunes de febrero)'),
        (DATEADD(DAY, 14, @PrimerLunesMar), N'Natalicio de Benito Juárez (tercer lunes de marzo)'),
        (DATEFROMPARTS(@Anio, 5, 1),  N'Día del Trabajo'),
        (DATEFROMPARTS(@Anio, 9, 16), N'Día de la Independencia'),
        (DATEADD(DAY, 14, @PrimerLunesNov), N'Día de la Revolución (tercer lunes de noviembre)'),
        (DATEFROMPARTS(@Anio, 12, 25), N'Navidad');

    IF (@Anio - 1994) % 6 = 0
        INSERT INTO @Festivos (Fecha, Descripcion)
        VALUES (DATEFROMPARTS(@Anio, CASE WHEN @Anio >= 2024 THEN 10 ELSE 12 END, 1), N'Transmisión del Poder Ejecutivo Federal');

    INSERT INTO dbo.CatDiaFestivo (EmpresaId, Fecha, Descripcion, Tipo, Activo)
    SELECT NULL, f.Fecha, f.Descripcion, 'LEY', 1
    FROM @Festivos f
    WHERE NOT EXISTS (SELECT 1 FROM dbo.CatDiaFestivo x WHERE x.EmpresaId IS NULL AND x.Fecha = f.Fecha);
END
GO

-- sp_VincularFestivosPeriodos (Cruza el catálogo de festivos con los periodos: FechaFestivo BETWEEN FechaInicio AND FechaFin)
-- Parámetros en NULL = sin filtro. Solo se recalculan periodos aún abiertos (CREADO/PRENOMINA) para no alterar nóminas procesadas.
CREATE OR ALTER PROCEDURE dbo.sp_VincularFestivosPeriodos
    @EmpresaId    INT = NULL,
    @EjercicioId  INT = NULL,
    @PeriodicidadPagoId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;
    BEGIN TRY
        DELETE rpf
        FROM dbo.RelPeriodoDiaFestivo rpf
        INNER JOIN dbo.ProcPeriodoNomina p ON p.PeriodoId = rpf.PeriodoId
        WHERE p.Estatus IN ('CREADO','PRENOMINA')
          AND (@EmpresaId IS NULL OR p.EmpresaId = @EmpresaId)
          AND (@EjercicioId IS NULL OR p.EjercicioId = @EjercicioId)
          AND (@PeriodicidadPagoId IS NULL OR p.PeriodicidadPagoId = @PeriodicidadPagoId);

        INSERT INTO dbo.RelPeriodoDiaFestivo (PeriodoId, DiaFestivoId)
        SELECT p.PeriodoId, f.DiaFestivoId
        FROM dbo.ProcPeriodoNomina p
        INNER JOIN dbo.CatDiaFestivo f
                ON f.Activo = 1
               AND f.Fecha BETWEEN p.FechaInicio AND p.FechaFin
               AND (f.EmpresaId IS NULL OR f.EmpresaId = p.EmpresaId)
        WHERE p.Estatus IN ('CREADO','PRENOMINA')
          AND (@EmpresaId IS NULL OR p.EmpresaId = @EmpresaId)
          AND (@EjercicioId IS NULL OR p.EjercicioId = @EjercicioId)
          AND (@PeriodicidadPagoId IS NULL OR p.PeriodicidadPagoId = @PeriodicidadPagoId);

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

-- Precarga para un periodo limpio los conceptos permanentes y activos asignados a cada trabajador elegible.
CREATE OR ALTER PROCEDURE dbo.sp_ListarIncidenciasFijasAplicables
    @PeriodoId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT r.IdEmpleado, r.CantidadOValor, r.Observaciones, d.SalarioDiario,
           c.ConceptoId, c.ClaveSAT, c.TipoConcepto, c.Descripcion, c.EsGravado,
           c.FormaCalculo, c.FactorMultiplicador, c.EsIncidencia, c.EsBase, c.Activo
    FROM dbo.RelEmpleadoIncidencia r
    JOIN dbo.CatConcepto c ON c.ConceptoId = r.IdConceptoSAT
    JOIN dbo.CatEmpleado e ON e.EmpleadoId = r.IdEmpleado
    JOIN dbo.CatEmpleadoDatosIMSS d ON d.EmpleadoId = e.EmpleadoId
    JOIN dbo.ProcPeriodoNomina p ON p.PeriodoId = @PeriodoId
    WHERE r.Activo = 1 AND r.EsPermanente = 1 AND c.Activo = 1 AND c.EsIncidencia = 1 AND e.Estatus = 'ACTIVO'
      AND e.EmpresaId = p.EmpresaId AND e.FechaIngreso <= p.FechaFin
      AND EXISTS (SELECT 1 FROM dbo.DocContratoEmpleado ec
                  WHERE ec.EmpleadoId = e.EmpleadoId AND ec.Activo = 1 AND ec.PeriodicidadPagoId = p.PeriodicidadPagoId);
END;
GO

-- sp_ReversarCalculo (Reabre la prenómina de un periodo CALCULADO: elimina sus recibos para poder corregir incidencias y reprocesar)
CREATE OR ALTER PROCEDURE dbo.sp_ReversarCalculo
    @PeriodoId  INT,
    @UsuarioId  INT = NULL,
    @Motivo     NVARCHAR(300) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;
    BEGIN TRY
    IF NOT EXISTS (SELECT 1 FROM dbo.ProcPeriodoNomina WITH (UPDLOCK,HOLDLOCK) WHERE PeriodoId = @PeriodoId AND Estatus = 'CALCULADO')
    BEGIN
        THROW 51013, 'Solo puede reabrirse un periodo CALCULADO.', 1;
    END

        DELETE n FROM dbo.DocReciboAccionesTitulos n
          INNER JOIN dbo.DocReciboDetalle rd ON rd.DetalleId = n.DetalleId
          INNER JOIN dbo.DocReciboNomina rn ON rn.ReciboId = rd.ReciboId WHERE rn.PeriodoId = @PeriodoId;
        DELETE n FROM dbo.DocReciboHorasExtra n
          INNER JOIN dbo.DocReciboDetalle rd ON rd.DetalleId = n.DetalleId
          INNER JOIN dbo.DocReciboNomina rn ON rn.ReciboId = rd.ReciboId WHERE rn.PeriodoId = @PeriodoId;
        DELETE n FROM dbo.DocReciboOtroPago n
          INNER JOIN dbo.DocReciboDetalle rd ON rd.DetalleId = n.DetalleId
          INNER JOIN dbo.DocReciboNomina rn ON rn.ReciboId = rd.ReciboId WHERE rn.PeriodoId = @PeriodoId;
        DELETE n FROM dbo.DocReciboIncapacidad n
          INNER JOIN dbo.DocReciboNomina rn ON rn.ReciboId = n.ReciboId WHERE rn.PeriodoId = @PeriodoId;
        DELETE n FROM dbo.DocReciboJubilacionPensionRetiro n
          INNER JOIN dbo.DocReciboNomina rn ON rn.ReciboId = n.ReciboId WHERE rn.PeriodoId = @PeriodoId;
        DELETE n FROM dbo.DocReciboSeparacionIndemnizacion n
          INNER JOIN dbo.DocReciboNomina rn ON rn.ReciboId = n.ReciboId WHERE rn.PeriodoId = @PeriodoId;
        DELETE n FROM dbo.RelReciboSubContratacion n
          INNER JOIN dbo.DocReciboNomina rn ON rn.ReciboId = n.ReciboId WHERE rn.PeriodoId = @PeriodoId;

        DELETE rd FROM dbo.DocReciboDetalle rd
          INNER JOIN dbo.DocReciboNomina rn ON rn.ReciboId = rd.ReciboId
         WHERE rn.PeriodoId = @PeriodoId;
        DELETE FROM dbo.DocReciboNomina WHERE PeriodoId = @PeriodoId;

        UPDATE dbo.ProcPeriodoNomina SET Estatus = 'PRENOMINA' WHERE PeriodoId = @PeriodoId;

        INSERT INTO dbo.LogCalculo (PeriodoId, Tipo, Mensaje)
        VALUES (@PeriodoId, 'NOMINA',
                CONCAT('Cálculo reversado por usuario ', ISNULL(CAST(@UsuarioId AS NVARCHAR(20)), SYSTEM_USER),
                       ISNULL(N'. Motivo: ' + @Motivo, '')));
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

-- sp_CargarDatosFiscales (Carga paramétrica de tablas anuales).
-- Reemplaza las cuatro tablas fiscales del ejercicio; no ejecutarlo sobre datos existentes sin respaldo y revisión.
-- @SoloSiVacio = 1 protege la instalación inicial contra datos parciales o concurrentes.
CREATE OR ALTER PROCEDURE dbo.sp_CargarDatosFiscales
    @Anio INT,
    @SoloSiVacio BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @Anio IS NULL OR @Anio <> 2026
        THROW 51020, 'Solo están preparadas las semillas fiscales de 2026. Capture y revise los datos oficiales del ejercicio solicitado.', 1;

    DECLARE @EjercicioId INT;
    SELECT @EjercicioId = EjercicioId FROM dbo.CatEjercicioFiscal WHERE Anio = @Anio;
    IF @EjercicioId IS NULL
    BEGIN
        RAISERROR('No existe EjercicioFiscal para el año %d.', 16, 1, @Anio);
        RETURN;
    END

    BEGIN TRANSACTION;
    BEGIN TRY
        IF @SoloSiVacio = 1 AND
           (EXISTS (SELECT 1 FROM dbo.CatTablaISR WITH (UPDLOCK, HOLDLOCK) WHERE EjercicioId = @EjercicioId)
            OR EXISTS (SELECT 1 FROM dbo.CatTablaISRAnual WITH (UPDLOCK, HOLDLOCK) WHERE EjercicioId = @EjercicioId)
            OR EXISTS (SELECT 1 FROM dbo.CatTablaSubsidioEmpleo WITH (UPDLOCK, HOLDLOCK) WHERE EjercicioId = @EjercicioId)
            OR EXISTS (SELECT 1 FROM dbo.CatCuotaIMSS WITH (UPDLOCK, HOLDLOCK) WHERE EjercicioId = @EjercicioId))
            THROW 51023, 'Existen datos fiscales de 2026. Revise las tablas antes de cargar; no se reemplazaron.', 1;

        DELETE FROM dbo.CatTablaISR            WHERE EjercicioId = @EjercicioId;
        DELETE FROM dbo.CatTablaISRAnual       WHERE EjercicioId = @EjercicioId;
        DELETE FROM dbo.CatTablaSubsidioEmpleo WHERE EjercicioId = @EjercicioId;
        DELETE FROM dbo.CatCuotaIMSS           WHERE EjercicioId = @EjercicioId;

        -- Tarifa ISR mensual (Art. 96 LISR)
        IF @Anio = 2026
        BEGIN
            -- Anexo 8 de la RMF 2026, apartados B.V y C.II (DOF 28/12/2025).
            INSERT INTO dbo.CatTablaISR (EjercicioId, Renglon, LimiteInferior, LimiteSuperior, CuotaFija, TasaExcedente) VALUES
            (@EjercicioId,  1,       0.01,       844.59,       0.00, 0.01920000),
            (@EjercicioId,  2,     844.60,      7168.51,      16.22, 0.06400000),
            (@EjercicioId,  3,    7168.52,     12598.02,     420.95, 0.10880000),
            (@EjercicioId,  4,   12598.03,     14644.64,    1011.68, 0.16000000),
            (@EjercicioId,  5,   14644.65,     17533.64,    1339.14, 0.17920000),
            (@EjercicioId,  6,   17533.65,     35362.83,    1856.84, 0.21360000),
            (@EjercicioId,  7,   35362.84,     55736.68,    5665.16, 0.23520000),
            (@EjercicioId,  8,   55736.69,    106410.50,   10457.09, 0.30000000),
            (@EjercicioId,  9,  106410.51,    141880.66,   25659.23, 0.32000000),
            (@EjercicioId, 10,  141880.67,    425641.99,   37009.69, 0.34000000),
            (@EjercicioId, 11,  425642.00, 99999999999999.9999, 133488.54, 0.35000000);

            -- Tarifa ISR anual (Art. 152 LISR)
            INSERT INTO dbo.CatTablaISRAnual (EjercicioId, Renglon, LimiteInferior, LimiteSuperior, CuotaFija, TasaExcedente) VALUES
            (@EjercicioId,  1,       0.01,     10135.11,       0.00, 0.01920000),
            (@EjercicioId,  2,   10135.12,     86022.11,     194.59, 0.06400000),
            (@EjercicioId,  3,   86022.12,    151176.19,    5051.37, 0.10880000),
            (@EjercicioId,  4,  151176.20,    175735.66,   12140.13, 0.16000000),
            (@EjercicioId,  5,  175735.67,    210403.69,   16069.64, 0.17920000),
            (@EjercicioId,  6,  210403.70,    424353.97,   22282.14, 0.21360000),
            (@EjercicioId,  7,  424353.98,    668840.14,   67981.92, 0.23520000),
            (@EjercicioId,  8,  668840.15,   1276925.98,  125485.07, 0.30000000),
            (@EjercicioId,  9, 1276925.99,   1702567.97,  307910.81, 0.32000000),
            (@EjercicioId, 10, 1702567.98,   5107703.92,  444116.23, 0.34000000),
            (@EjercicioId, 11, 5107703.93, 99999999999999.9999, 1601862.46, 0.35000000);
        END

        -- Subsidio para el Empleo
        IF @Anio = 2026
        BEGIN
            -- Decreto DOF 31/12/2025: desde febrero 15.02% de UMA mensual; enero se resuelve en la fórmula.
            INSERT INTO dbo.CatTablaSubsidioEmpleo (EjercicioId, HastaIngreso, MontoSubsidio, PermiteEntrega) VALUES
            (@EjercicioId, 11492.66, 535.65, 0),
            (@EjercicioId, 99999999999999.9999, 0, 0);
        END
        -- Cuotas IMSS e INFONAVIT
        INSERT INTO dbo.CatCuotaIMSS (EjercicioId, ClaveConcepto, Descripcion, PorcentajePatronal, PorcentajeObrero, BaseCalculo) VALUES
        (@EjercicioId,'EM_CF', 'E y M – Cuota Fija (20.40% UMA diaria)',  0.20400000, 0.00000000, 'UMA_DIARIA_POR_TRAB'),
        (@EjercicioId,'EM_EXC','E y M – Excedente sobre 3 UMAs',          0.01100000, 0.00400000, 'SBC_EXCEDENTE_3UMA'),
        (@EjercicioId,'EM_DIN','E y M – Prestaciones en Dinero',          0.00700000, 0.00250000, 'SBC'),
        (@EjercicioId,'EM_GMP','E y M – Gastos Médicos Pensionados',      0.01050000, 0.00375000, 'SBC'),
        (@EjercicioId,'IV',    'Invalidez y Vida',                        0.01750000, 0.00625000, 'SBC'),
        (@EjercicioId,'GUA',   'Guarderías y Prestaciones Sociales',      0.01000000, 0.00000000, 'SBC'),
        (@EjercicioId,'RET',   'Retiro (aportación a AFORE)',             0.02000000, 0.00000000, 'SBC'),
        (@EjercicioId,'CEV',   'Cesantía en Edad Avanzada y Vejez',       0.03150000, 0.01125000, 'SBC'),
        (@EjercicioId,'RT',    'Riesgo de Trabajo',                       0.00504000, 0.00000000, 'SBC'),
        (@EjercicioId,'INFO',  'INFONAVIT – Aportación Patronal 5%',      0.05000000, 0.00000000, 'SBC');

        INSERT INTO dbo.LogCalculo (Tipo, Mensaje)
        VALUES ('FISCAL', CONCAT('Datos fiscales cargados exitosamente para ejercicio ', @Anio));

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

PRINT ' Procedimientos de la aplicación creados.';
GO
