-- ==============================================================================
-- NomiMex - Instalación completa (único script): esquema, funciones, triggers y procedimientos de nómina,
-- procedimientos de la aplicación, catálogos SAT, fórmulas y parámetros de cálculo, y carga inicial.
-- Destino: instancia indicada al ejecutar sqlcmd | base indicada en BaseDatos
-- Taxonomía SAT: Cat, Proc, Doc, Rel, Log, Hist
-- VALIDACIÓN: solo se instala cuando la base indicada en BaseDatos NO existe. Si ya existe, el script
-- se detiene sin tocarla (nunca la elimina); para reinstalar, elimine o renombre antes esa base.
-- Ejecución:           sqlcmd -S <servidor> -E -b -f 65001 -v BaseDatos=NomiMex -i NomiMex_Instalacion.sql
-- La aplicación ("Configuración > Crear base de datos") ejecuta este mismo archivo (ConfiguracionBLL.CrearBaseDatosDesdeScripts).
-- Secciones en orden: 1. esquema y lógica de nómina   2. procedimientos de la aplicación   3. catálogos SAT y conceptos
--                     4. fórmulas y parámetros de cálculo   5. datos iniciales (reglas, tarifas, roles y usuario administrador)
-- ==============================================================================
:ON ERROR EXIT
USE master;
GO

DECLARE @NombreBase SYSNAME = N'$(BaseDatos)';
IF LEN(@NombreBase) = 0 OR LEN(@NombreBase) > 128 OR @NombreBase LIKE N'%[^A-Za-z0-9_]%'
    THROW 51000, 'BaseDatos debe contener solo letras ASCII, números o guion bajo.', 1;
IF DB_ID(@NombreBase) IS NOT NULL
    THROW 51001, 'La base de datos $(BaseDatos) ya existe. La instalación solo se ejecuta cuando la base no existe; no se modificó nada.', 1;
GO

PRINT 'Creando base de datos $(BaseDatos) (intercalación Modern_Spanish_CI_AS)...';
CREATE DATABASE [$(BaseDatos)] COLLATE Modern_Spanish_CI_AS;
GO

USE [$(BaseDatos)];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
GO

-- ==============================================================================
-- [BLOQUE-01] CATÁLOGOS OFICIALES SAT (CFDI 4.0 Y NÓMINA 1.2)
-- ==============================================================================
PRINT '[01/09] Creando catálogos oficiales del SAT...';
GO

CREATE TABLE dbo.CatSatPais (
    Clave NVARCHAR(3) NOT NULL PRIMARY KEY,
    Descripcion NVARCHAR(500) NOT NULL,
    FormatoCodigoPostal NVARCHAR(500) NULL,
    FormatoRegistroIdentidadTributaria NVARCHAR(500) NULL,
    ValidacionRegistroIdentidadTributaria NVARCHAR(500) NULL,
    Agrupaciones NVARCHAR(500) NULL,
    FechaInicioVigencia DATE NOT NULL,
    FechaFinVigencia DATE NULL,
    Activo BIT NOT NULL CONSTRAINT DF_CatSatPais_Activo DEFAULT 1,
    CONSTRAINT CK_CatSatPais_Vigencia CHECK (FechaFinVigencia IS NULL OR FechaFinVigencia >= FechaInicioVigencia)
);

CREATE TABLE dbo.CatSatEstado (
    Clave NVARCHAR(3) NOT NULL,
    ClavePais NVARCHAR(3) NOT NULL CONSTRAINT FK_CatSatEstado_Pais REFERENCES dbo.CatSatPais(Clave),
    Descripcion NVARCHAR(500) NOT NULL,
    FechaInicioVigencia DATE NOT NULL,
    FechaFinVigencia DATE NULL,
    Activo BIT NOT NULL CONSTRAINT DF_CatSatEstado_Activo DEFAULT 1,
    CONSTRAINT PK_CatSatEstado PRIMARY KEY (Clave, ClavePais),
    CONSTRAINT CK_CatSatEstado_Vigencia CHECK (FechaFinVigencia IS NULL OR FechaFinVigencia >= FechaInicioVigencia)
);

CREATE TABLE dbo.CatSatCodigoPostal (
    Clave NVARCHAR(5) NOT NULL PRIMARY KEY,
    ClaveEstado NVARCHAR(3) NOT NULL,
    ClavePais NVARCHAR(3) NOT NULL CONSTRAINT DF_CatSatCP_Pais DEFAULT N'MEX',
    ClaveMunicipio NVARCHAR(3) NULL,
    ClaveLocalidad NVARCHAR(2) NULL,
    EstimuloFranjaFronteriza TINYINT NOT NULL,
    FechaInicioVigencia DATE NOT NULL,
    FechaFinVigencia DATE NULL,
    DescripcionHusoHorario NVARCHAR(500) NULL,
    MesInicioHorarioVerano NVARCHAR(50) NULL,
    DiaInicioHorarioVerano NVARCHAR(50) NULL,
    DiaSemanaInicioHorarioVerano NVARCHAR(50) NULL,
    DiferenciaHorariaVerano NVARCHAR(20) NULL,
    MesInicioHorarioInvierno NVARCHAR(50) NULL,
    DiaInicioHorarioInvierno NVARCHAR(50) NULL,
    DiaSemanaInicioHorarioInvierno NVARCHAR(50) NULL,
    DiferenciaHorariaInvierno NVARCHAR(20) NULL,
    Activo BIT NOT NULL CONSTRAINT DF_CatSatCP_Activo DEFAULT 1,
    CONSTRAINT FK_CatSatCodigoPostal_Estado FOREIGN KEY (ClaveEstado, ClavePais) REFERENCES dbo.CatSatEstado(Clave, ClavePais),
    CONSTRAINT CK_CatSatCodigoPostal_Clave CHECK (LEN(Clave)=5 AND Clave NOT LIKE N'%[^0-9]%' COLLATE Latin1_General_100_BIN2),
    CONSTRAINT CK_CatSatCodigoPostal_Estimulo CHECK (EstimuloFranjaFronteriza IN (0, 1, 2)),
    CONSTRAINT CK_CatSatCodigoPostal_Vigencia CHECK (FechaFinVigencia IS NULL OR FechaFinVigencia >= FechaInicioVigencia)
);

CREATE TABLE dbo.CatSatRegimenFiscal (
    RegimenFiscalId INT NOT NULL CONSTRAINT PK_CatSatRegimenFiscal PRIMARY KEY,
    Clave NVARCHAR(3) NOT NULL,
    Descripcion NVARCHAR(500) NOT NULL,
    AplicaPersonaFisica BIT NOT NULL,
    AplicaPersonaMoral BIT NOT NULL,
    FechaInicioVigencia DATE NOT NULL,
    FechaFinVigencia DATE NULL,
    Activo BIT NOT NULL CONSTRAINT DF_CatSatRegimenFiscal_Activo DEFAULT 1,
    CONSTRAINT UQ_CatSatRegimenFiscal_Clave UNIQUE (Clave),
    CONSTRAINT CK_CatSatRegimenFiscal_Clave CHECK (LEN(Clave) BETWEEN 1 AND 3 AND Clave NOT LIKE N'%[^A-Z0-9]%' COLLATE Latin1_General_100_BIN2),
    CONSTRAINT CK_CatSatRegimenFiscal_Vigencia CHECK (FechaFinVigencia IS NULL OR FechaFinVigencia >= FechaInicioVigencia)
);

CREATE TABLE dbo.CatSatTipoJornada (
    TipoJornadaId INT NOT NULL CONSTRAINT PK_CatSatTipoJornada PRIMARY KEY,
    Clave NVARCHAR(2) NOT NULL,
    Descripcion NVARCHAR(500) NOT NULL,
    FechaInicioVigencia DATE NOT NULL,
    FechaFinVigencia DATE NULL,
    Activo BIT NOT NULL CONSTRAINT DF_CatSatTipoJornada_Activo DEFAULT 1,
    CONSTRAINT UQ_CatSatTipoJornada_Clave UNIQUE (Clave),
    CONSTRAINT CK_CatSatTipoJornada_Vigencia CHECK (FechaFinVigencia IS NULL OR FechaFinVigencia >= FechaInicioVigencia)
);

CREATE TABLE dbo.CatReglaTipoJornada (
    TipoJornadaId INT NOT NULL CONSTRAINT PK_CatReglaTipoJornada PRIMARY KEY
        CONSTRAINT FK_CatReglaTipoJornada_SAT REFERENCES dbo.CatSatTipoJornada(TipoJornadaId),
    Aplicacion NVARCHAR(200) NULL,
    HorasMaximasLegal DECIMAL(4,2) NULL,
    DiasSemana TINYINT NULL,
    CONSTRAINT CK_CatReglaTipoJornada_Horas CHECK (HorasMaximasLegal > 0 AND HorasMaximasLegal <= 24),
    CONSTRAINT CK_CatReglaTipoJornada_DiasSemana CHECK (DiasSemana IS NULL OR DiasSemana BETWEEN 1 AND 7)
);

CREATE TABLE dbo.CatSatPeriodicidadPago (
    PeriodicidadPagoId INT NOT NULL CONSTRAINT PK_CatSatPeriodicidadPago PRIMARY KEY,
    Clave NVARCHAR(2) NOT NULL,
    Descripcion NVARCHAR(500) NOT NULL,
    FechaInicioVigencia DATE NOT NULL,
    FechaFinVigencia DATE NULL,
    Activo BIT NOT NULL CONSTRAINT DF_CatSatPeriodicidadPago_Activo DEFAULT 1,
    CONSTRAINT UQ_CatSatPeriodicidadPago_Clave UNIQUE (Clave),
    CONSTRAINT CK_CatSatPeriodicidadPago_Vigencia CHECK (FechaFinVigencia IS NULL OR FechaFinVigencia >= FechaInicioVigencia)
);

CREATE TABLE dbo.CatReglaPeriodicidadPago (
    PeriodicidadPagoId INT NOT NULL CONSTRAINT PK_CatReglaPeriodicidadPago PRIMARY KEY
        CONSTRAINT FK_CatReglaPeriodicidadPago_SAT REFERENCES dbo.CatSatPeriodicidadPago(PeriodicidadPagoId),
    DiasBase DECIMAL(5,2) NULL,
    CONSTRAINT CK_CatReglaPeriodicidadPago_Dias CHECK (DiasBase > 0)
);

CREATE TABLE dbo.CatSatTipoRegimen (
    TipoRegimenId INT NOT NULL CONSTRAINT PK_CatSatTipoRegimen PRIMARY KEY,
    Clave NVARCHAR(2) NOT NULL,
    Descripcion NVARCHAR(500) NOT NULL,
    FechaInicioVigencia DATE NOT NULL,
    FechaFinVigencia DATE NULL,
    Activo BIT NOT NULL CONSTRAINT DF_CatSatTipoRegimen_Activo DEFAULT 1,
    CONSTRAINT UQ_CatSatTipoRegimen_Clave UNIQUE (Clave),
    CONSTRAINT CK_CatSatTipoRegimen_Vigencia CHECK (FechaFinVigencia IS NULL OR FechaFinVigencia >= FechaInicioVigencia)
);

CREATE TABLE dbo.CatSatRiesgoPuesto (
    RiesgoPuestoId INT NOT NULL CONSTRAINT PK_CatSatRiesgoPuesto PRIMARY KEY,
    Clave NVARCHAR(2) NOT NULL,
    Descripcion NVARCHAR(500) NOT NULL,
    FechaInicioVigencia DATE NOT NULL,
    FechaFinVigencia DATE NULL,
    Activo BIT NOT NULL CONSTRAINT DF_CatSatRiesgoPuesto_Activo DEFAULT 1,
    CONSTRAINT UQ_CatSatRiesgoPuesto_Clave UNIQUE (Clave),
    CONSTRAINT CK_CatSatRiesgoPuesto_Vigencia CHECK (FechaFinVigencia IS NULL OR FechaFinVigencia >= FechaInicioVigencia)
);

CREATE TABLE dbo.CatReglaRiesgoPuesto (
    RiesgoPuestoId INT NOT NULL CONSTRAINT PK_CatReglaRiesgoPuesto PRIMARY KEY
        CONSTRAINT FK_CatReglaRiesgoPuesto_SAT REFERENCES dbo.CatSatRiesgoPuesto(RiesgoPuestoId),
    Clase NVARCHAR(10) NULL,
    PrimaMedia DECIMAL(10,8) NULL,
    PrimaMinima DECIMAL(10,8) NULL,
    PrimaMaxima DECIMAL(10,8) NULL,
    CONSTRAINT CK_CatReglaRiesgoPuesto_Primas CHECK (PrimaMinima >= 0 AND PrimaMedia BETWEEN PrimaMinima AND PrimaMaxima AND PrimaMaxima <= 1)
);

CREATE TABLE dbo.CatSatMotivoCancelacion (
    MotivoCancelacionId INT NOT NULL CONSTRAINT PK_CatSatMotivoCancelacion PRIMARY KEY,
    Clave NVARCHAR(2) NOT NULL,
    Descripcion NVARCHAR(500) NOT NULL,
    RequiereSustitucion AS CONVERT(BIT, CASE WHEN Clave = N'01' THEN 1 ELSE 0 END) PERSISTED,
    FechaInicioVigencia DATE NOT NULL,
    FechaFinVigencia DATE NULL,
    Activo BIT NOT NULL CONSTRAINT DF_CatSatMotivoCancelacion_Activo DEFAULT 1,
    CONSTRAINT UQ_CatSatMotivoCancelacion_Clave UNIQUE (Clave),
    CONSTRAINT CK_CatSatMotivoCancelacion_Vigencia CHECK (FechaFinVigencia IS NULL OR FechaFinVigencia >= FechaInicioVigencia)
);

-- Fuente de claves y descripciones: https://wwwmat.sat.gob.mx/consultas/91447/nuevo-esquema-de-cancelacion
-- Se conserva la fecha de inicio de la semilla existente; la página no especifica vigencias.
INSERT INTO dbo.CatSatMotivoCancelacion (MotivoCancelacionId, Clave, Descripcion, FechaInicioVigencia, FechaFinVigencia, Activo) VALUES
(1, '01', N'Comprobantes emitidos con errores con relación', '2022-01-01', NULL, 1),
(2, '02', N'Comprobantes emitidos con errores sin relación', '2022-01-01', NULL, 1),
(3, '03', N'No se llevó a cabo la operación', '2022-01-01', NULL, 1),
(4, '04', N'Operación nominativa relacionada en una factura global', '2022-01-01', NULL, 1);

CREATE TABLE dbo.CatSatTipoIncapacidad (
    TipoIncapacidadId INT NOT NULL CONSTRAINT PK_CatSatTipoIncapacidad PRIMARY KEY,
    Clave NVARCHAR(2) NOT NULL,
    Descripcion NVARCHAR(500) NOT NULL,
    FechaInicioVigencia DATE NOT NULL,
    FechaFinVigencia DATE NULL,
    Activo BIT NOT NULL CONSTRAINT DF_CatSatTipoIncapacidad_Activo DEFAULT 1,
    CONSTRAINT UQ_CatSatTipoIncapacidad_Clave UNIQUE (Clave),
    CONSTRAINT CK_CatSatTipoIncapacidad_Vigencia CHECK (FechaFinVigencia IS NULL OR FechaFinVigencia >= FechaInicioVigencia)
);

CREATE TABLE dbo.CatReglaTipoIncapacidad (
    TipoIncapacidadId INT NOT NULL CONSTRAINT PK_CatReglaTipoIncapacidad PRIMARY KEY
        CONSTRAINT FK_CatReglaTipoIncapacidad_SAT REFERENCES dbo.CatSatTipoIncapacidad(TipoIncapacidadId),
    PorcentajePago DECIMAL(5,2) NULL,
    DiasEspera INT NOT NULL CONSTRAINT DF_CatReglaTipoIncapacidad_Espera DEFAULT 0,
    PagaPatron BIT NOT NULL CONSTRAINT DF_CatReglaTipoIncapacidad_Patron DEFAULT 0,
    CONSTRAINT CK_CatReglaTipoIncapacidad_Porcentaje CHECK (PorcentajePago BETWEEN 0 AND 100),
    CONSTRAINT CK_CatReglaTipoIncapacidad_Espera CHECK (DiasEspera >= 0)
);

CREATE TABLE dbo.CatEstadoCFDI (
    EstadoCFDIId INT PRIMARY KEY,
    Clave        NVARCHAR(20) NOT NULL,
    Descripcion  NVARCHAR(100) NOT NULL,
    Activo       BIT NOT NULL CONSTRAINT DF_CatEstadoCFDI_Activo DEFAULT 1,
    CONSTRAINT UQ_CatEstadoCFDI_Clave UNIQUE (Clave)
);

CREATE TABLE dbo.CatSatOrigenRecurso (
    OrigenRecursoId INT NOT NULL CONSTRAINT PK_CatSatOrigenRecurso PRIMARY KEY,
    Clave NVARCHAR(2) NOT NULL,
    Descripcion NVARCHAR(500) NOT NULL,
    FechaInicioVigencia DATE NOT NULL,
    FechaFinVigencia DATE NULL,
    Activo BIT NOT NULL CONSTRAINT DF_CatSatOrigenRecurso_Activo DEFAULT 1,
    CONSTRAINT UQ_CatSatOrigenRecurso_Clave UNIQUE (Clave),
    CONSTRAINT CK_CatSatOrigenRecurso_Vigencia CHECK (FechaFinVigencia IS NULL OR FechaFinVigencia >= FechaInicioVigencia)
);

CREATE TABLE dbo.CatSatTipoNomina (
    TipoNominaId INT NOT NULL CONSTRAINT PK_CatSatTipoNomina PRIMARY KEY,
    Clave NVARCHAR(1) NOT NULL,
    Descripcion NVARCHAR(500) NOT NULL,
    FechaInicioVigencia DATE NOT NULL,
    FechaFinVigencia DATE NULL,
    Activo BIT NOT NULL CONSTRAINT DF_CatSatTipoNomina_Activo DEFAULT 1,
    CONSTRAINT UQ_CatSatTipoNomina_Clave UNIQUE (Clave),
    CONSTRAINT CK_CatSatTipoNomina_Vigencia CHECK (FechaFinVigencia IS NULL OR FechaFinVigencia >= FechaInicioVigencia)
);

CREATE TABLE dbo.CatSatTipoHoras (
    TipoHorasId INT NOT NULL CONSTRAINT PK_CatSatTipoHoras PRIMARY KEY,
    Clave NVARCHAR(2) NOT NULL,
    Descripcion NVARCHAR(500) NOT NULL,
    FechaInicioVigencia DATE NOT NULL,
    FechaFinVigencia DATE NULL,
    Activo BIT NOT NULL CONSTRAINT DF_CatSatTipoHoras_Activo DEFAULT 1,
    CONSTRAINT UQ_CatSatTipoHoras_Clave UNIQUE (Clave),
    CONSTRAINT CK_CatSatTipoHoras_Vigencia CHECK (FechaFinVigencia IS NULL OR FechaFinVigencia >= FechaInicioVigencia)
);

CREATE TABLE dbo.CatSatBanco (
    BancoId INT NOT NULL CONSTRAINT PK_CatSatBanco PRIMARY KEY,
    Clave NVARCHAR(3) NOT NULL,
    Descripcion NVARCHAR(500) NOT NULL,
    RazonSocial NVARCHAR(500) NOT NULL,
    FechaInicioVigencia DATE NOT NULL,
    FechaFinVigencia DATE NULL,
    Activo BIT NOT NULL CONSTRAINT DF_CatSatBanco_Activo DEFAULT 1,
    CONSTRAINT UQ_CatSatBanco_Clave UNIQUE (Clave),
    CONSTRAINT CK_CatSatBanco_Vigencia CHECK (FechaFinVigencia IS NULL OR FechaFinVigencia >= FechaInicioVigencia)
);

CREATE TABLE dbo.CatSatMetodoPago (
    Clave NVARCHAR(3) NOT NULL PRIMARY KEY,
    Descripcion NVARCHAR(500) NOT NULL,
    FechaInicioVigencia DATE NOT NULL,
    FechaFinVigencia DATE NULL,
    Activo BIT NOT NULL CONSTRAINT DF_CatSatMetodoPago_Activo DEFAULT 1,
    CONSTRAINT CK_CatSatMetodoPago_Vigencia CHECK (FechaFinVigencia IS NULL OR FechaFinVigencia >= FechaInicioVigencia)
);

CREATE TABLE dbo.CatSatFormaPago (
    Clave NVARCHAR(2) NOT NULL PRIMARY KEY,
    Descripcion NVARCHAR(500) NOT NULL,
    Bancarizado NVARCHAR(30) NOT NULL,
    NumeroOperacion NVARCHAR(30) NULL,
    RFCEmisorCuentaOrdenante NVARCHAR(30) NULL,
    CuentaOrdenante NVARCHAR(30) NULL,
    PatronCuentaOrdenante NVARCHAR(1000) NULL,
    RFCEmisorCuentaBeneficiario NVARCHAR(30) NULL,
    CuentaBeneficiario NVARCHAR(30) NULL,
    PatronCuentaBeneficiario NVARCHAR(1000) NULL,
    TipoCadenaPago NVARCHAR(30) NULL,
    NombreBancoEmisorExtranjero NVARCHAR(100) NULL,
    FechaInicioVigencia DATE NOT NULL,
    FechaFinVigencia DATE NULL,
    Activo BIT NOT NULL CONSTRAINT DF_CatSatFormaPago_Activo DEFAULT 1,
    CONSTRAINT CK_CatSatFormaPago_Vigencia CHECK (FechaFinVigencia IS NULL OR FechaFinVigencia >= FechaInicioVigencia)
);

CREATE TABLE dbo.CatSatMoneda (
    Clave NVARCHAR(3) NOT NULL PRIMARY KEY,
    Descripcion NVARCHAR(500) NOT NULL,
    Decimales TINYINT NOT NULL,
    PorcentajeVariacion DECIMAL(10,4) NULL,
    FechaInicioVigencia DATE NOT NULL,
    FechaFinVigencia DATE NULL,
    Activo BIT NOT NULL CONSTRAINT DF_CatSatMoneda_Activo DEFAULT 1,
    CONSTRAINT CK_CatSatMoneda_Decimales CHECK (Decimales <= 6),
    CONSTRAINT CK_CatSatMoneda_Vigencia CHECK (FechaFinVigencia IS NULL OR FechaFinVigencia >= FechaInicioVigencia)
);

CREATE TABLE dbo.CatSatTipoDeComprobante (
    Clave NVARCHAR(1) NOT NULL PRIMARY KEY,
    Descripcion NVARCHAR(500) NOT NULL,
    ValorMaximo DECIMAL(24,6) NULL,
    ValorMaximoNS DECIMAL(24,6) NULL,
    ValorMaximoNdS DECIMAL(24,6) NULL,
    FechaInicioVigencia DATE NOT NULL,
    FechaFinVigencia DATE NULL,
    Activo BIT NOT NULL CONSTRAINT DF_CatSatTipoDeComprobante_Activo DEFAULT 1,
    CONSTRAINT CK_CatSatTipoDeComprobante_Vigencia CHECK (FechaFinVigencia IS NULL OR FechaFinVigencia >= FechaInicioVigencia)
);

CREATE TABLE dbo.CatSatExportacion (
    Clave NVARCHAR(2) NOT NULL PRIMARY KEY,
    Descripcion NVARCHAR(500) NOT NULL,
    FechaInicioVigencia DATE NOT NULL,
    FechaFinVigencia DATE NULL,
    Activo BIT NOT NULL CONSTRAINT DF_CatSatExportacion_Activo DEFAULT 1,
    CONSTRAINT CK_CatSatExportacion_Vigencia CHECK (FechaFinVigencia IS NULL OR FechaFinVigencia >= FechaInicioVigencia)
);

CREATE TABLE dbo.CatSatUsoCFDI (
    Clave NVARCHAR(4) NOT NULL PRIMARY KEY,
    Descripcion NVARCHAR(500) NOT NULL,
    AplicaPersonaFisica BIT NOT NULL,
    AplicaPersonaMoral BIT NOT NULL,
    FechaInicioVigencia DATE NOT NULL,
    FechaFinVigencia DATE NULL,
    Activo BIT NOT NULL CONSTRAINT DF_CatSatUsoCFDI_Activo DEFAULT 1,
    CONSTRAINT CK_CatSatUsoCFDI_Vigencia CHECK (FechaFinVigencia IS NULL OR FechaFinVigencia >= FechaInicioVigencia)
);

CREATE TABLE dbo.RelSatUsoCFDIRegimenFiscal (
    ClaveUsoCFDI NVARCHAR(4) NOT NULL REFERENCES dbo.CatSatUsoCFDI(Clave),
    ClaveRegimenFiscal NVARCHAR(3) NOT NULL REFERENCES dbo.CatSatRegimenFiscal(Clave),
    CONSTRAINT PK_RelSatUsoCFDIRegimenFiscal PRIMARY KEY (ClaveUsoCFDI, ClaveRegimenFiscal)
);

CREATE TABLE dbo.CatSatClaveProdServ (
    Clave NVARCHAR(8) NOT NULL PRIMARY KEY,
    Descripcion NVARCHAR(500) NOT NULL,
    IncluirIVATrasladado NVARCHAR(30) NOT NULL,
    IncluirIEPSTrasladado NVARCHAR(30) NOT NULL,
    ComplementoDebeIncluir NVARCHAR(500) NULL,
    FechaInicioVigencia DATE NOT NULL,
    FechaFinVigencia DATE NULL,
    EstimuloFranjaFronteriza BIT NOT NULL,
    PalabrasSimilares NVARCHAR(MAX) NULL,
    Activo BIT NOT NULL CONSTRAINT DF_CatSatClaveProdServ_Activo DEFAULT 1,
    CONSTRAINT CK_CatSatClaveProdServ_Vigencia CHECK (FechaFinVigencia IS NULL OR FechaFinVigencia >= FechaInicioVigencia)
);

CREATE TABLE dbo.CatSatClaveUnidad (
    Clave NVARCHAR(3) NOT NULL PRIMARY KEY,
    Nombre NVARCHAR(500) NOT NULL,
    Descripcion NVARCHAR(MAX) NULL,
    Nota NVARCHAR(MAX) NULL,
    FechaInicioVigencia DATE NOT NULL,
    FechaFinVigencia DATE NULL,
    Simbolo NVARCHAR(100) NULL,
    Activo BIT NOT NULL CONSTRAINT DF_CatSatClaveUnidad_Activo DEFAULT 1,
    CONSTRAINT CK_CatSatClaveUnidad_Vigencia CHECK (FechaFinVigencia IS NULL OR FechaFinVigencia >= FechaInicioVigencia)
);

CREATE TABLE dbo.CatSatObjetoImp (
    Clave NVARCHAR(2) NOT NULL PRIMARY KEY,
    Descripcion NVARCHAR(500) NOT NULL,
    FechaInicioVigencia DATE NOT NULL,
    FechaFinVigencia DATE NULL,
    Activo BIT NOT NULL CONSTRAINT DF_CatSatObjetoImp_Activo DEFAULT 1,
    CONSTRAINT CK_CatSatObjetoImp_Vigencia CHECK (FechaFinVigencia IS NULL OR FechaFinVigencia >= FechaInicioVigencia)
);

CREATE TABLE dbo.CatSatTipoRelacion (
    Clave NVARCHAR(2) NOT NULL PRIMARY KEY,
    Descripcion NVARCHAR(500) NOT NULL,
    FechaInicioVigencia DATE NOT NULL,
    FechaFinVigencia DATE NULL,
    Activo BIT NOT NULL CONSTRAINT DF_CatSatTipoRelacion_Activo DEFAULT 1,
    CONSTRAINT CK_CatSatTipoRelacion_Vigencia CHECK (FechaFinVigencia IS NULL OR FechaFinVigencia >= FechaInicioVigencia)
);

CREATE TABLE dbo.CatSatTipoPercepcion (
    TipoPercepcionId INT NOT NULL CONSTRAINT PK_CatSatTipoPercepcion PRIMARY KEY,
    Clave NVARCHAR(3) NOT NULL,
    Descripcion NVARCHAR(500) NOT NULL,
    FechaInicioVigencia DATE NOT NULL,
    FechaFinVigencia DATE NULL,
    Activo BIT NOT NULL CONSTRAINT DF_CatSatTipoPercepcion_Activo DEFAULT 1,
    CONSTRAINT UQ_CatSatTipoPercepcion_Clave UNIQUE (Clave),
    CONSTRAINT CK_CatSatTipoPercepcion_Vigencia CHECK (FechaFinVigencia IS NULL OR FechaFinVigencia >= FechaInicioVigencia)
);

CREATE TABLE dbo.CatSatTipoDeduccion (
    TipoDeduccionId INT NOT NULL CONSTRAINT PK_CatSatTipoDeduccion PRIMARY KEY,
    Clave NVARCHAR(3) NOT NULL,
    Descripcion NVARCHAR(500) NOT NULL,
    FechaInicioVigencia DATE NOT NULL,
    FechaFinVigencia DATE NULL,
    Activo BIT NOT NULL CONSTRAINT DF_CatSatTipoDeduccion_Activo DEFAULT 1,
    CONSTRAINT UQ_CatSatTipoDeduccion_Clave UNIQUE (Clave),
    CONSTRAINT CK_CatSatTipoDeduccion_Vigencia CHECK (FechaFinVigencia IS NULL OR FechaFinVigencia >= FechaInicioVigencia)
);

CREATE TABLE dbo.CatSatTipoOtroPago (
    TipoOtroPagoId INT NOT NULL CONSTRAINT PK_CatSatTipoOtroPago PRIMARY KEY,
    Clave NVARCHAR(3) NOT NULL,
    Descripcion NVARCHAR(500) NOT NULL,
    FechaInicioVigencia DATE NOT NULL,
    FechaFinVigencia DATE NULL,
    Activo BIT NOT NULL CONSTRAINT DF_CatSatTipoOtroPago_Activo DEFAULT 1,
    CONSTRAINT UQ_CatSatTipoOtroPago_Clave UNIQUE (Clave),
    CONSTRAINT CK_CatSatTipoOtroPago_Vigencia CHECK (FechaFinVigencia IS NULL OR FechaFinVigencia >= FechaInicioVigencia)
);

CREATE TABLE dbo.CatSatTipoContrato (
    TipoContratoId INT NOT NULL CONSTRAINT PK_CatSatTipoContrato PRIMARY KEY,
    Clave NVARCHAR(2) NOT NULL,
    Descripcion NVARCHAR(500) NOT NULL,
    FechaInicioVigencia DATE NOT NULL,
    FechaFinVigencia DATE NULL,
    Activo BIT NOT NULL CONSTRAINT DF_CatSatTipoContrato_Activo DEFAULT 1,
    CONSTRAINT UQ_CatSatTipoContrato_Clave UNIQUE (Clave),
    CONSTRAINT CK_CatSatTipoContrato_Vigencia CHECK (FechaFinVigencia IS NULL OR FechaFinVigencia >= FechaInicioVigencia)
);
GO

-- ==============================================================================
-- [BLOQUE-02] SEGURIDAD, RBAC Y CONFIGURACIÓN GLOBAL CONSOLIDADA (Cat / Rel / Log)
-- ==============================================================================
PRINT '[02/09] Creando tablas de seguridad, configuración y bitácoras...';
GO

CREATE TABLE dbo.CatRol (
    RolId       INT IDENTITY(1,1) PRIMARY KEY,
    Codigo      NVARCHAR(30) NOT NULL,
    Descripcion NVARCHAR(200) NOT NULL,
    Activo      BIT NOT NULL CONSTRAINT DF_CatRol_Activo DEFAULT 1,
    CONSTRAINT UQ_CatRol_Codigo UNIQUE (Codigo)
);

CREATE TABLE dbo.CatPermiso (
    PermisoId   INT IDENTITY(1,1) PRIMARY KEY,
    Codigo      NVARCHAR(60) NOT NULL,
    Descripcion NVARCHAR(200) NOT NULL,
    Modulo      NVARCHAR(40) NOT NULL,
    Activo      BIT NOT NULL CONSTRAINT DF_CatPermiso_Activo DEFAULT 1,
    CONSTRAINT UQ_CatPermiso_Codigo UNIQUE (Codigo)
);

CREATE TABLE dbo.CatUsuario (
    UsuarioId          INT IDENTITY(1,1) PRIMARY KEY,
    NombreUsuario      NVARCHAR(50)  NOT NULL,
    Email              NVARCHAR(150) NOT NULL,
    NombreMostrar      NVARCHAR(150) NOT NULL,
    ContrasenaHash     VARBINARY(64) NOT NULL,
    ContrasenaSalt     VARBINARY(32) NOT NULL,
    Activo             BIT NOT NULL CONSTRAINT DF_CatUsuario_Activo DEFAULT 1,
    Bloqueado          BIT NOT NULL CONSTRAINT DF_CatUsuario_Bloqueado DEFAULT 0,
    IntentosFallidos   SMALLINT NOT NULL CONSTRAINT DF_CatUsuario_Intentos DEFAULT 0,
    UltimoAccesoUtc    DATETIME2(0) NULL,
    RequiereCambioPwd  BIT NOT NULL CONSTRAINT DF_CatUsuario_CambioPwd DEFAULT 0,
    FechaAltaUtc       DATETIME2(0) NOT NULL CONSTRAINT DF_CatUsuario_FechaAlta DEFAULT SYSUTCDATETIME(),
    FechaUpdateUtc     DATETIME2(0) NOT NULL CONSTRAINT DF_CatUsuario_FechaUpdate DEFAULT SYSUTCDATETIME(),
    CONSTRAINT UQ_CatUsuario_NombreUsuario UNIQUE (NombreUsuario),
    CONSTRAINT UQ_CatUsuario_Email UNIQUE (Email),
    CONSTRAINT CK_CatUsuario_Intentos CHECK (IntentosFallidos >= 0)
);

CREATE TABLE dbo.RelRolPermiso (
    RolId     INT NOT NULL CONSTRAINT FK_RelRolPermiso_Rol REFERENCES dbo.CatRol(RolId),
    PermisoId INT NOT NULL CONSTRAINT FK_RelRolPermiso_Permiso REFERENCES dbo.CatPermiso(PermisoId),
    CONSTRAINT PK_RelRolPermiso PRIMARY KEY (RolId, PermisoId)
);

CREATE TABLE dbo.RelUsuarioRol (
    UsuarioId INT NOT NULL CONSTRAINT FK_RelUsuarioRol_Usuario REFERENCES dbo.CatUsuario(UsuarioId),
    RolId     INT NOT NULL CONSTRAINT FK_RelUsuarioRol_Rol REFERENCES dbo.CatRol(RolId),
    FechaAlta DATETIME NOT NULL CONSTRAINT DF_RelUsuarioRol_FechaAlta DEFAULT GETDATE(),
    CONSTRAINT PK_RelUsuarioRol PRIMARY KEY (UsuarioId, RolId)
);

CREATE TABLE dbo.CatConfiguracionCorreo (
    IdConfigCorreo          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CatConfiguracionCorreo PRIMARY KEY,
    ServidorSmtp            NVARCHAR(150)  NOT NULL,
    Puerto                  INT            NOT NULL CONSTRAINT DF_CatConfigCorreo_Puerto DEFAULT 587,
    UsaSsl                  BIT            NOT NULL CONSTRAINT DF_CatConfigCorreo_Ssl DEFAULT 1,
    CorreoRemitente         NVARCHAR(150)  NOT NULL,
    NombreMostrar           NVARCHAR(150)  NULL,
    UsuarioSmtp             NVARCHAR(150)  NULL,
    PasswordCifrado         NVARCHAR(512)  NULL,
    AsuntoDefaultRecibo     NVARCHAR(200)  NULL,
    CuerpoDefaultRecibo     NVARCHAR(MAX)  NULL,
    Activo                  BIT            NOT NULL CONSTRAINT DF_CatConfiguracionCorreo_Activo DEFAULT 1,
    FechaUltimaModificacion DATETIME2(0)   NOT NULL CONSTRAINT DF_CatConfiguracionCorreo_Fecha DEFAULT SYSUTCDATETIME(),
    CONSTRAINT CK_CatConfigCorreo_Puerto CHECK (Puerto BETWEEN 1 AND 65535)
);

CREATE TABLE dbo.CatParametrosSistema (
    IdParametro             INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CatParametrosSistema PRIMARY KEY,
    RutaRespaldosDefault    NVARCHAR(400)  NULL,
    RutaExportacionRecibos  NVARCHAR(400)  NULL,
    RutaArchivosSat         NVARCHAR(400)  NULL,
    DiasRetencionLogs       INT            NOT NULL CONSTRAINT DF_CatParametros_Retencion DEFAULT 90,
    ModoTimbradoPruebas     BIT            NOT NULL CONSTRAINT DF_CatParametros_ModoPruebas DEFAULT 1,
    PacProveedorNombre      NVARCHAR(100)  NULL,
    PacRFC                  NVARCHAR(13)   NULL,
    PacEndpointTimbrado     NVARCHAR(300)  NULL,
    PacEndpointCancelacion  NVARCHAR(300)  NULL,
    PacUsuario              NVARCHAR(100)  NULL,
    PacPasswordCifrado      NVARCHAR(512)  NULL,
    CfdiSerieDefault        NVARCHAR(25)   NOT NULL CONSTRAINT DF_CatParametros_Serie DEFAULT N'N',
    CfdiFolioSiguiente      INT            NOT NULL CONSTRAINT DF_CatParametros_Folio DEFAULT 1,
    SeguridadMaxIntentos    SMALLINT       NOT NULL CONSTRAINT DF_CatParametros_Intentos DEFAULT 5,
    SeguridadMinutosSesion  INT            NOT NULL CONSTRAINT DF_CatParametros_Sesion DEFAULT 480,
    ZonaHoraria             NVARCHAR(60)   NOT NULL CONSTRAINT DF_CatParametros_TZ DEFAULT N'America/Mexico_City',
    FechaUltimaModificacion DATETIME2(0)   NOT NULL CONSTRAINT DF_CatParametros_Fecha DEFAULT SYSUTCDATETIME(),
    CONSTRAINT CK_CatParametros_Retencion CHECK (DiasRetencionLogs BETWEEN 1 AND 3650)
);

CREATE TABLE dbo.ProcSesionUsuario (
    SesionId    UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_LogSesion_Id DEFAULT NEWSEQUENTIALID() PRIMARY KEY,
    UsuarioId   INT NOT NULL CONSTRAINT FK_LogSesion_Usuario REFERENCES dbo.CatUsuario(UsuarioId),
    TokenHash   VARBINARY(64) NOT NULL,
    CreadaUtc   DATETIME2(0) NOT NULL CONSTRAINT DF_LogSesion_Creada DEFAULT SYSUTCDATETIME(),
    ExpiraUtc   DATETIME2(0) NOT NULL,
    RevocadaUtc DATETIME2(0) NULL,
    IpOrigen    NVARCHAR(45) NULL,
    UserAgent   NVARCHAR(300) NULL,
    CONSTRAINT UQ_LogSesion_TokenHash UNIQUE (TokenHash),
    CONSTRAINT CK_ProcSesion_Expira CHECK (ExpiraUtc > CreadaUtc)
);

CREATE TABLE dbo.ProcRecuperacionContrasena (
    RecuperacionId UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_LogRecuperacion_Id DEFAULT NEWSEQUENTIALID() PRIMARY KEY,
    UsuarioId      INT NOT NULL CONSTRAINT FK_LogRecup_Usuario REFERENCES dbo.CatUsuario(UsuarioId),
    TokenHash      VARBINARY(64) NOT NULL,
    CreadoUtc      DATETIME2(0) NOT NULL CONSTRAINT DF_LogRecup_Creado DEFAULT SYSUTCDATETIME(),
    ExpiraUtc      DATETIME2(0) NOT NULL,
    Usado          BIT NOT NULL CONSTRAINT DF_LogRecup_Usado DEFAULT 0,
    UsadoUtc       DATETIME2(0) NULL,
    IpSolicitud    NVARCHAR(45) NULL,
    CONSTRAINT UQ_LogRecuperacion_TokenHash UNIQUE (TokenHash),
    CONSTRAINT CK_ProcRecuperacion_Expira CHECK (ExpiraUtc > CreadoUtc)
);

CREATE TABLE dbo.LogAuth (
    BitacoraAuthId INT IDENTITY(1,1) PRIMARY KEY,
    UsuarioId      INT NULL CONSTRAINT FK_LogAuth_Usuario REFERENCES dbo.CatUsuario(UsuarioId),
    Evento         NVARCHAR(40) NOT NULL,
    Exitoso        BIT NOT NULL,
    Detalle        NVARCHAR(500) NULL,
    IpOrigen       NVARCHAR(45) NULL,
    UserAgent      NVARCHAR(300) NULL,
    FechaUtc       DATETIME2(0) NOT NULL CONSTRAINT DF_LogAuth_Fecha DEFAULT SYSUTCDATETIME()
);

CREATE TABLE dbo.LogSistema (
    IdLog          BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_LogSistema PRIMARY KEY,
    FechaHora      DATETIME       NOT NULL CONSTRAINT DF_LogSistema_Fecha DEFAULT GETDATE(),
    Nivel          VARCHAR(12)    NOT NULL,
    Modulo         NVARCHAR(60)   NULL,
    Mensaje        NVARCHAR(1000) NOT NULL,
    DetalleTecnico NVARCHAR(MAX)  NULL,
    IdUsuario      INT            NULL CONSTRAINT FK_LogSistema_Usuario REFERENCES dbo.CatUsuario(UsuarioId),
    CONSTRAINT CK_LogSistema_Nivel CHECK (Nivel IN ('INFO', 'ADVERTENCIA', 'ERROR', 'SEGURIDAD'))
);
GO

-- ==============================================================================
-- [BLOQUE-03] EMPRESA, ESTRUCTURA ORGANIZACIONAL Y EMPLEADOS (Cat / Hist / Doc)
-- ==============================================================================
PRINT '[03/09] Creando entidades de empresa, estructura y empleados...';
GO

CREATE TABLE dbo.CatEmpresa (
    EmpresaId              INT IDENTITY(1,1) PRIMARY KEY,
    RazonSocial            NVARCHAR(200) NOT NULL,
    RFC                    NVARCHAR(13)  NOT NULL,
    CURP                   NVARCHAR(18)  NULL,
    RegistroPatronal       NVARCHAR(20)  NOT NULL,
    RegimenFiscalId        INT           NOT NULL CONSTRAINT FK_CatEmpresa_RegimenFiscal REFERENCES dbo.CatSatRegimenFiscal(RegimenFiscalId),
    CodigoPostal           NVARCHAR(5)   NOT NULL CONSTRAINT FK_CatEmpresa_CP REFERENCES dbo.CatSatCodigoPostal(Clave),
    LugarExpedicion        NVARCHAR(5)   NOT NULL CONSTRAINT FK_CatEmpresa_Expedicion REFERENCES dbo.CatSatCodigoPostal(Clave),
    ClaveEntidadFederativa NVARCHAR(3)   NULL,
    ClavePais              NVARCHAR(3)   NOT NULL CONSTRAINT DF_CatEmpresa_Pais DEFAULT N'MEX',
    ClaveOrigenRecurso     NVARCHAR(2)   NULL CONSTRAINT FK_CatEmpresa_OrigenRecurso REFERENCES dbo.CatSatOrigenRecurso(Clave),
    NombreComercial        NVARCHAR(200) NULL,
    Calle                  NVARCHAR(150) NULL,
    NumeroExterior         NVARCHAR(30)  NULL,
    NumeroInterior         NVARCHAR(30)  NULL,
    Colonia                NVARCHAR(120) NULL,
    Municipio              NVARCHAR(120) NULL,
    Telefono               NVARCHAR(30)  NULL,
    Email                  NVARCHAR(150) NULL,
    RfcPatronOrigen        NVARCHAR(13)  NULL,
    MontoRecursoPropio     DECIMAL(18,2) NULL,
    RiesgoPuestoId         INT           NULL CONSTRAINT FK_CatEmpresa_RiesgoPuesto REFERENCES dbo.CatSatRiesgoPuesto(RiesgoPuestoId),
    PrimaRiesgoTrabajoPct  DECIMAL(7,5)  NULL,
    Logo                   VARBINARY(MAX) NULL,
    Activa                 BIT           NOT NULL CONSTRAINT DF_CatEmpresa_Activa DEFAULT 1,
    FechaAlta              DATETIME      NOT NULL CONSTRAINT DF_CatEmpresa_FechaAlta DEFAULT GETDATE(),
    FechaModificacion      DATETIME      NULL,
    CONSTRAINT FK_CatEmpresa_Estado FOREIGN KEY (ClaveEntidadFederativa, ClavePais) REFERENCES dbo.CatSatEstado(Clave, ClavePais),
    CONSTRAINT UQ_CatEmpresa_RFC UNIQUE (RFC),
    CONSTRAINT CK_CatEmpresa_RFC CHECK (LEN(RFC) IN (12,13)),
    CONSTRAINT CK_CatEmpresa_CURP CHECK (CURP IS NULL OR LEN(CURP)=18),
    CONSTRAINT CK_CatEmpresa_RfcPatronOrigen CHECK (RfcPatronOrigen IS NULL OR LEN(RfcPatronOrigen) IN (12,13)),
    CONSTRAINT CK_CatEmpresa_MontoRecursoPropio CHECK (MontoRecursoPropio IS NULL OR MontoRecursoPropio >= 0),
    CONSTRAINT CK_CatEmpresa_PrimaRT CHECK (PrimaRiesgoTrabajoPct IS NULL OR PrimaRiesgoTrabajoPct BETWEEN 0.5 AND 15),
    CONSTRAINT CK_CatEmpresa_CP CHECK (LEN(CodigoPostal)=5 AND CodigoPostal NOT LIKE '%[^0-9]%')
);

CREATE TABLE dbo.HistEmpresaCSD (
    CSDId                 INT IDENTITY(1,1) PRIMARY KEY,
    EmpresaId             INT             NOT NULL CONSTRAINT FK_HistEmpresaCSD_Empresa REFERENCES dbo.CatEmpresa(EmpresaId),
    NoCertificado         NVARCHAR(20)    NOT NULL,
    CertificadoCSD        VARBINARY(MAX)  NOT NULL,
    LlaveCSD              VARBINARY(MAX)  NOT NULL,
    PasswordCSD_Encrypted VARBINARY(256)  NOT NULL,
    PasswordCSD_IV        VARBINARY(16)   NOT NULL,
    VigenciaDesde         DATE            NOT NULL,
    VigenciaHasta         DATE            NOT NULL,
    Activo                BIT             NOT NULL CONSTRAINT DF_HistEmpresaCSD_Activo DEFAULT 1,
    FechaAlta             DATETIME        NOT NULL CONSTRAINT DF_HistEmpresaCSD_FechaAlta DEFAULT GETDATE(),
    FechaBaja             DATETIME        NULL,
    MotivoBaja            NVARCHAR(200)   NULL,
    CONSTRAINT UQ_HistEmpresaCSD_NoCert UNIQUE (NoCertificado),
    CONSTRAINT CK_HistEmpresaCSD_Vigencia CHECK (VigenciaHasta >= VigenciaDesde)
);

CREATE TABLE dbo.CatCentroCosto (
    CentroCostoId INT IDENTITY(1,1) PRIMARY KEY,
    Clave         NVARCHAR(20)  NOT NULL,
    Descripcion   NVARCHAR(100) NOT NULL,
    Activo        BIT NOT NULL CONSTRAINT DF_CatCentroCosto_Activo DEFAULT 1,
    CONSTRAINT UQ_CatCentroCosto_Clave UNIQUE (Clave)
);

CREATE TABLE dbo.CatDepartamento (
    DepartamentoId INT IDENTITY(1,1) PRIMARY KEY,
    EmpresaId      INT NOT NULL CONSTRAINT FK_CatDepartamento_Empresa REFERENCES dbo.CatEmpresa(EmpresaId),
    Clave          NVARCHAR(20)  NOT NULL,
    Descripcion    NVARCHAR(100) NOT NULL,
    Activo         BIT NOT NULL CONSTRAINT DF_CatDepartamento_Activo DEFAULT 1,
    CONSTRAINT UQ_CatDepartamento_Clave UNIQUE (EmpresaId, Clave)
);

CREATE TABLE dbo.CatPuesto (
    PuestoId        INT IDENTITY(1,1) PRIMARY KEY,
    EmpresaId       INT NOT NULL CONSTRAINT FK_CatPuesto_Empresa REFERENCES dbo.CatEmpresa(EmpresaId),
    Clave           NVARCHAR(20)  NOT NULL,
    Descripcion     NVARCHAR(100) NOT NULL,
    SalarioBandaMin DECIMAL(18,4) NULL,
    SalarioBandaMax DECIMAL(18,4) NULL,
    Activo          BIT NOT NULL CONSTRAINT DF_CatPuesto_Activo DEFAULT 1,
    CONSTRAINT UQ_CatPuesto_Clave UNIQUE (EmpresaId, Clave),
    CONSTRAINT CK_CatPuesto_Bandas CHECK (SalarioBandaMin IS NULL OR SalarioBandaMax IS NULL OR SalarioBandaMin <= SalarioBandaMax)
);

CREATE TABLE dbo.CatTurno (
    TurnoId            INT IDENTITY(1,1) PRIMARY KEY,
    Descripcion        NVARCHAR(50) NOT NULL,
    Horas              DECIMAL(4,2) NOT NULL,
    TipoJornadaId      INT NULL CONSTRAINT FK_CatTurno_TipoJornada REFERENCES dbo.CatSatTipoJornada(TipoJornadaId),
    PeriodicidadPagoId INT NULL CONSTRAINT FK_CatTurno_Periodicidad REFERENCES dbo.CatSatPeriodicidadPago(PeriodicidadPagoId),
    HoraInicio         TIME NULL,
    HoraFin            TIME NULL,
    Activo             BIT NOT NULL CONSTRAINT DF_CatTurno_Activo DEFAULT 1,
    CONSTRAINT CK_CatTurno_Horas CHECK (Horas > 0 AND Horas <= 24)
);

CREATE TABLE dbo.RelEmpresaPeriodicidad (
    EmpresaPeriodicidadId    INT IDENTITY(1,1) PRIMARY KEY,
    EmpresaId                INT NOT NULL CONSTRAINT FK_RelEmpPer_Empresa REFERENCES dbo.CatEmpresa(EmpresaId),
    PeriodicidadPagoId       INT NOT NULL CONSTRAINT FK_RelEmpPer_Periodicidad REFERENCES dbo.CatSatPeriodicidadPago(PeriodicidadPagoId),
    Descripcion              NVARCHAR(100) NULL,
    CalculaSeptimoDia        BIT NOT NULL CONSTRAINT DF_RelEmpPer_SeptimoDia DEFAULT 1,
    DiaInicio                TINYINT NULL,
    DiaFin                   TINYINT NULL,
    DiaPago                  TINYINT NULL,
    DiaDescanso              TINYINT NULL,
    TrabajaDomingo           BIT NOT NULL CONSTRAINT DF_RelEmpPer_TrabDomingo DEFAULT 0,
    PorcentajePrimaDominical DECIMAL(5,2) NOT NULL CONSTRAINT DF_RelEmpPer_PrimaDom DEFAULT 25.00,
    Activo                   BIT NOT NULL CONSTRAINT DF_RelEmpPer_Activo DEFAULT 1,
    FechaAlta                DATETIME NOT NULL CONSTRAINT DF_RelEmpPer_FechaAlta DEFAULT GETDATE(),
    FechaModificacion        DATETIME NULL,
    CONSTRAINT UQ_RelEmpPer_EmpresaPeriodicidad UNIQUE (EmpresaId, PeriodicidadPagoId),
    CONSTRAINT CK_RelEmpPer_DiaInicio CHECK (DiaInicio IS NULL OR DiaInicio BETWEEN 1 AND 7),
    CONSTRAINT CK_RelEmpPer_DiaFin CHECK (DiaFin IS NULL OR DiaFin BETWEEN 1 AND 7),
    CONSTRAINT CK_RelEmpPer_DiaPago CHECK (DiaPago IS NULL OR DiaPago BETWEEN 1 AND 7),
    CONSTRAINT CK_RelEmpPer_DiaDescanso CHECK (DiaDescanso IS NULL OR DiaDescanso BETWEEN 1 AND 7),
    CONSTRAINT CK_RelEmpPer_PrimaDom CHECK (PorcentajePrimaDominical >= 25.00 AND PorcentajePrimaDominical <= 100.00)
);

CREATE TABLE dbo.CatDiaFestivo (
    DiaFestivoId INT IDENTITY(1,1) PRIMARY KEY,
    EmpresaId    INT NULL CONSTRAINT FK_CatDiaFestivo_Empresa REFERENCES dbo.CatEmpresa(EmpresaId),
    Fecha        DATE NOT NULL,
    Anio         AS YEAR(Fecha) PERSISTED,
    Descripcion  NVARCHAR(100) NOT NULL,
    Tipo         NVARCHAR(10) NOT NULL,
    Activo       BIT NOT NULL CONSTRAINT DF_CatDiaFestivo_Activo DEFAULT 1,
    FechaAlta    DATETIME NOT NULL CONSTRAINT DF_CatDiaFestivo_FechaAlta DEFAULT GETDATE(),
    CONSTRAINT CK_CatDiaFestivo_Tipo CHECK (Tipo IN ('LEY','EMPRESA')),
    CONSTRAINT CK_CatDiaFestivo_Alcance CHECK ((Tipo = 'LEY' AND EmpresaId IS NULL) OR (Tipo = 'EMPRESA' AND EmpresaId IS NOT NULL))
);

CREATE TABLE dbo.CatEjercicioFiscal (
    EjercicioId         INT IDENTITY(1,1) PRIMARY KEY,
    Anio                INT NOT NULL,
    Estatus             NVARCHAR(20) NOT NULL CONSTRAINT DF_CatEjercicioFiscal_Estatus DEFAULT 'ABIERTO',
    JornadaSemanalHoras DECIMAL(5,2) NOT NULL CONSTRAINT DF_CatEjercicioFiscal_Jornada DEFAULT 48,
    CONSTRAINT UQ_CatEjercicioFiscal_Anio UNIQUE (Anio),
    CONSTRAINT CK_CatEjercicioFiscal_Estatus CHECK (Estatus IN ('ABIERTO','CERRADO')),
    CONSTRAINT CK_CatEjercicioFiscal_Jornada CHECK (JornadaSemanalHoras BETWEEN 1 AND 48)
);

CREATE TABLE dbo.CatEmpleado (
    EmpleadoId        INT IDENTITY(1,1) PRIMARY KEY,
    EmpresaId         INT NOT NULL CONSTRAINT FK_CatEmpleado_Empresa REFERENCES dbo.CatEmpresa(EmpresaId),
    NumeroEmpleado    NVARCHAR(15) NOT NULL,
    Nombres           NVARCHAR(100) NOT NULL,
    ApellidoPaterno   NVARCHAR(100) NOT NULL,
    ApellidoMaterno   NVARCHAR(100) NULL,
    FechaIngreso      DATE NOT NULL,
    FechaNacimiento   DATE NULL,
    Sexo              CHAR(1) NULL,
    EstadoCivil       NVARCHAR(20) NULL,
    Nacionalidad      NVARCHAR(50) NULL CONSTRAINT DF_CatEmpleado_Nacionalidad DEFAULT 'MEXICANA',
    Estatus           NVARCHAR(20) NOT NULL CONSTRAINT DF_CatEmpleado_Estatus DEFAULT 'ACTIVO',
    TurnoId           INT NULL CONSTRAINT FK_CatEmpleado_Turno REFERENCES dbo.CatTurno(TurnoId),
    FechaAlta         DATETIME NOT NULL CONSTRAINT DF_CatEmpleado_FechaAlta DEFAULT GETDATE(),
    FechaModificacion DATETIME NULL,
    CONSTRAINT UQ_CatEmpleado_NumEmp UNIQUE (EmpresaId, NumeroEmpleado),
    CONSTRAINT CK_CatEmpleado_Numero CHECK (LEN(LTRIM(RTRIM(NumeroEmpleado))) BETWEEN 1 AND 15 AND NumeroEmpleado NOT LIKE N'%|%'),
    CONSTRAINT CK_CatEmpleado_Sexo CHECK (Sexo IS NULL OR Sexo IN ('H','M','X')),
    CONSTRAINT CK_CatEmpleado_EstadoCivil CHECK (EstadoCivil IS NULL OR EstadoCivil IN ('SOLTERO','CASADO','DIVORCIADO','VIUDO','UNION_LIBRE','CONCUBINATO')),
    CONSTRAINT CK_CatEmpleado_Estatus CHECK (Estatus IN ('ACTIVO','BAJA','INCAPACIDAD','SUSPENDIDO'))
);

CREATE TABLE dbo.CatEmpleadoDatosFiscales (
    EmpleadoId             INT PRIMARY KEY CONSTRAINT FK_CatEDF_Empleado REFERENCES dbo.CatEmpleado(EmpleadoId),
    RFC                    NVARCHAR(13) NOT NULL,
    CURP                   NVARCHAR(18) NOT NULL,
    RegimenFiscalSAT       INT NOT NULL CONSTRAINT FK_CatEDF_Regimen REFERENCES dbo.CatSatRegimenFiscal(RegimenFiscalId),
    CodigoPostal           NVARCHAR(5) NOT NULL CONSTRAINT FK_CatEDF_CP REFERENCES dbo.CatSatCodigoPostal(Clave),
    ClaveEntidadFederativa NVARCHAR(3) NULL,
    ClavePais              NVARCHAR(3) NOT NULL CONSTRAINT DF_CatEDF_Pais DEFAULT N'MEX',
    Email                  NVARCHAR(100) NULL,
    Telefono               NVARCHAR(20) NULL,
    CONSTRAINT FK_CatEDF_Estado FOREIGN KEY (ClaveEntidadFederativa, ClavePais) REFERENCES dbo.CatSatEstado(Clave, ClavePais),
    CONSTRAINT UQ_CatEDF_RFC UNIQUE (RFC),
    CONSTRAINT UQ_CatEDF_CURP UNIQUE (CURP),
    CONSTRAINT CK_CatEDF_RFC CHECK (LEN(RFC) IN (12,13)),
    CONSTRAINT CK_CatEDF_CURP CHECK (LEN(CURP)=18),
    CONSTRAINT CK_CatEDF_CP CHECK (LEN(CodigoPostal)=5 AND CodigoPostal NOT LIKE '%[^0-9]%'),
    CONSTRAINT CK_CatEDF_Email CHECK (Email IS NULL OR Email LIKE '%_@_%.__%')
);

CREATE TABLE dbo.CatEmpleadoDatosIMSS (
    EmpleadoId             INT PRIMARY KEY CONSTRAINT FK_CatEDI_Empleado REFERENCES dbo.CatEmpleado(EmpleadoId),
    NSS                    NVARCHAR(11) NOT NULL,
    SalarioDiario          DECIMAL(18,4) NOT NULL,
    SalarioDiarioIntegrado DECIMAL(18,4) NOT NULL,
    SBC                    DECIMAL(18,4) NOT NULL,
    TipoRiesgo             INT NOT NULL CONSTRAINT FK_CatEDI_Riesgo REFERENCES dbo.CatSatRiesgoPuesto(RiesgoPuestoId),
    CONSTRAINT UQ_CatEDI_NSS UNIQUE (NSS),
    CONSTRAINT CK_CatEDI_NSS CHECK (LEN(NSS)=11 AND NSS NOT LIKE '%[^0-9]%'),
    CONSTRAINT CK_CatEDI_Salarios CHECK (SalarioDiario > 0 AND SalarioDiarioIntegrado > 0 AND SBC > 0)
);

CREATE TABLE dbo.CatEmpleadoBancoCuenta (
    BancoCuentaId  INT IDENTITY(1,1) PRIMARY KEY,
    EmpleadoId     INT NOT NULL CONSTRAINT FK_CatEBC_Empleado REFERENCES dbo.CatEmpleado(EmpleadoId),
    BancoId        INT NULL CONSTRAINT FK_CatEBC_Banco REFERENCES dbo.CatSatBanco(BancoId),
    ClaveFormaPago NVARCHAR(2) NULL CONSTRAINT FK_CatEBC_FormaPago REFERENCES dbo.CatSatFormaPago(Clave),
    CLABE          CHAR(18) NOT NULL,
    Activa         BIT NOT NULL CONSTRAINT DF_CatEBC_Activa DEFAULT 1,
    CONSTRAINT CK_CatEBC_CLABE_Digits CHECK (CLABE NOT LIKE '%[^0-9]%')
);

CREATE TABLE dbo.DocContratoEmpleado (
    EmpleadoContratoId     INT IDENTITY(1,1) PRIMARY KEY,
    EmpleadoId             INT NOT NULL CONSTRAINT FK_DocContrato_Empleado REFERENCES dbo.CatEmpleado(EmpleadoId),
    TipoContratoId         INT NOT NULL CONSTRAINT FK_DocContrato_TipoContrato REFERENCES dbo.CatSatTipoContrato(TipoContratoId),
    DepartamentoId         INT NULL CONSTRAINT FK_DocContrato_Depto REFERENCES dbo.CatDepartamento(DepartamentoId),
    PuestoId               INT NULL CONSTRAINT FK_DocContrato_Puesto REFERENCES dbo.CatPuesto(PuestoId),
    CentroCostoId          INT NULL CONSTRAINT FK_DocContrato_CentroCosto REFERENCES dbo.CatCentroCosto(CentroCostoId),
    TipoJornadaId          INT NOT NULL CONSTRAINT DF_DocContrato_Jornada DEFAULT 1 CONSTRAINT FK_DocContrato_TipoJornada REFERENCES dbo.CatSatTipoJornada(TipoJornadaId),
    PeriodicidadPagoId     INT NOT NULL CONSTRAINT DF_DocContrato_Periodicidad DEFAULT 4 CONSTRAINT FK_DocContrato_Periodicidad REFERENCES dbo.CatSatPeriodicidadPago(PeriodicidadPagoId),
    TipoRegimenId          INT NOT NULL CONSTRAINT DF_DocContrato_Regimen DEFAULT 2 CONSTRAINT FK_DocContrato_TipoRegimen REFERENCES dbo.CatSatTipoRegimen(TipoRegimenId),
    RemuneracionDiaria     DECIMAL(18,4) NULL,
    SalarioBaseCotizacion  DECIMAL(18,4) NULL,
    SalarioDiarioIntegrado DECIMAL(18,4) NULL,
    ZonaSMG                NVARCHAR(10) NOT NULL CONSTRAINT DF_DocContrato_Zona DEFAULT 'GENERAL',
    DiasLaboradosSemana    TINYINT NULL,
    FechaInicio            DATE NOT NULL,
    FechaFin               DATE NULL,
    Activo                 BIT NOT NULL CONSTRAINT DF_DocContrato_Activo DEFAULT 1,
    CONSTRAINT CK_DocContrato_Zona CHECK (ZonaSMG IN ('GENERAL','ZFN')),
    CONSTRAINT CK_DocContrato_DiasSemana CHECK (DiasLaboradosSemana IS NULL OR DiasLaboradosSemana BETWEEN 1 AND 7),
    CONSTRAINT CK_DocContrato_Fechas CHECK (FechaFin IS NULL OR FechaFin >= FechaInicio),
    CONSTRAINT CK_DocContrato_Salarios CHECK ((SalarioBaseCotizacion IS NULL OR SalarioBaseCotizacion > 0) AND
        (SalarioDiarioIntegrado IS NULL OR SalarioDiarioIntegrado > 0)),
    CONSTRAINT CK_DocContrato_RemuneracionDiaria CHECK (RemuneracionDiaria IS NULL OR RemuneracionDiaria > 0)
);

CREATE TABLE dbo.DocMovimientoIMSS (
    MovimientoIMSSId INT IDENTITY(1,1) PRIMARY KEY,
    EmpleadoId       INT NOT NULL CONSTRAINT FK_DocMovIMSS_Empleado REFERENCES dbo.CatEmpleado(EmpleadoId),
    TipoMovimiento   NVARCHAR(20) NOT NULL,
    FechaMovimiento  DATE NOT NULL,
    SBCReportado     DECIMAL(18,4) NOT NULL,
    FolioLoteIDSE    NVARCHAR(40) NULL,
    EstatusEnvio     NVARCHAR(20) NOT NULL CONSTRAINT DF_DocMovIMSS_Estatus DEFAULT 'PENDIENTE',
    Observaciones    NVARCHAR(300) NULL,
    FechaRegistro    DATETIME NOT NULL CONSTRAINT DF_DocMovIMSS_Fecha DEFAULT GETDATE(),
    CONSTRAINT CK_DocMovIMSS_Tipo CHECK (TipoMovimiento IN ('ALTA','REINGRESO','MODIFICACION_SBC','BAJA')),
    CONSTRAINT CK_DocMovIMSS_Estatus CHECK (EstatusEnvio IN ('PENDIENTE','ENVIADO','ACEPTADO','RECHAZADO')),
    CONSTRAINT CK_DocMovIMSS_SBC CHECK (SBCReportado > 0)
);

CREATE TABLE dbo.HistEmpleadoSalario (
    SalarioHistId     INT IDENTITY(1,1) PRIMARY KEY,
    EmpleadoId        INT NOT NULL CONSTRAINT FK_HistSalario_Empleado REFERENCES dbo.CatEmpleado(EmpleadoId),
    FechaEfectiva     DATE NOT NULL,
    SalarioDiario     DECIMAL(18,4) NOT NULL,
    SDI               DECIMAL(18,4) NOT NULL,
    SBC               DECIMAL(18,4) NOT NULL,
    FactorIntegracion DECIMAL(10,6) NOT NULL,
    MotivoCambio      NVARCHAR(200) NULL,
    FechaRegistro     DATETIME NOT NULL CONSTRAINT DF_HistSalario_FechaReg DEFAULT GETDATE(),
    CONSTRAINT CK_HistEmpleadoSalario_Valores CHECK (SalarioDiario > 0 AND SDI > 0 AND SBC > 0 AND FactorIntegracion >= 1)
);

CREATE TABLE dbo.HistEmpleadoDatosFiscales (
    HistoricoId            INT IDENTITY(1,1) PRIMARY KEY,
    EmpleadoId             INT NOT NULL CONSTRAINT FK_HistEDF_Empleado REFERENCES dbo.CatEmpleado(EmpleadoId),
    RFC                    NVARCHAR(13) NULL,
    CURP                   NVARCHAR(18) NULL,
    RegimenFiscalSAT       INT NULL CONSTRAINT FK_HistEDF_Regimen REFERENCES dbo.CatSatRegimenFiscal(RegimenFiscalId),
    CodigoPostal           NVARCHAR(5) NULL,
    ClaveEntidadFederativa NVARCHAR(3) NULL,
    ClavePais              NVARCHAR(3) NOT NULL CONSTRAINT DF_HistEDF_Pais DEFAULT N'MEX',
    FechaDesde             DATE NOT NULL,
    FechaHasta             DATE NULL,
    UsuarioId              INT NULL CONSTRAINT FK_HistEDF_Usuario REFERENCES dbo.CatUsuario(UsuarioId),
    FechaRegistro          DATETIME NOT NULL CONSTRAINT DF_HistEDF_FechaReg DEFAULT GETDATE(),
    CONSTRAINT FK_HistEDF_Estado FOREIGN KEY (ClaveEntidadFederativa, ClavePais) REFERENCES dbo.CatSatEstado(Clave, ClavePais),
    CONSTRAINT CK_HistEDF_Vigencia CHECK (FechaHasta IS NULL OR FechaHasta >= FechaDesde)
);

CREATE TABLE dbo.LogAuditoriaSalario (
    AuditoriaId      INT IDENTITY(1,1) PRIMARY KEY,
    EmpleadoId       INT NOT NULL CONSTRAINT FK_LogSalario_Empleado REFERENCES dbo.CatEmpleado(EmpleadoId),
    FechaCambio      DATETIME NOT NULL CONSTRAINT DF_LogSalario_Fecha DEFAULT GETDATE(),
    UsuarioId        INT NULL CONSTRAINT FK_LogSalario_Usuario REFERENCES dbo.CatUsuario(UsuarioId),
    CampoModificado  NVARCHAR(50) NOT NULL,
    ValorAnterior    DECIMAL(18,4) NULL,
    ValorNuevo       DECIMAL(18,4) NOT NULL,
    MotivoCambio     NVARCHAR(200) NULL,
    IPOrigen         NVARCHAR(45) NULL,
    CONSTRAINT CK_LogSalario_Campo CHECK (CampoModificado IN ('SalarioDiario','RemuneracionDiaria','SDI','SBC','FactorIntegracion'))
);
GO

-- ==============================================================================
-- [BLOQUE-04] TABLAS FISCALES, POLÍTICAS Y MOTOR DE FÓRMULAS (Cat / Rel / Log)
-- ==============================================================================
PRINT '[04/09] Creando tablas fiscales, políticas y motor de fórmulas...';
GO

CREATE TABLE dbo.CatUMA (
    UMAId         INT IDENTITY(1,1) PRIMARY KEY,
    Anio          INT NOT NULL,
    ValorDiario   DECIMAL(12,4) NOT NULL,
    ValorMensual  DECIMAL(12,4) NOT NULL,
    ValorAnual    DECIMAL(12,4) NOT NULL,
    VigenciaDesde DATE NOT NULL,
    VigenciaHasta DATE NOT NULL,
    CONSTRAINT CK_CatUMA_Vigencia CHECK (VigenciaHasta >= VigenciaDesde),
    CONSTRAINT UQ_CatUMA_Anio UNIQUE (Anio),
    CONSTRAINT CK_CatUMA_Valores CHECK (ValorDiario > 0 AND ValorMensual > 0 AND ValorAnual > 0)
);

CREATE TABLE dbo.CatSalarioMinimo (
    SMId          INT IDENTITY(1,1) PRIMARY KEY,
    Anio          INT NOT NULL,
    Zona          NVARCHAR(10) NOT NULL,
    ValorDiario   DECIMAL(12,4) NOT NULL,
    VigenciaDesde DATE NOT NULL,
    VigenciaHasta DATE NOT NULL,
    CONSTRAINT CK_CatSalarioMinimo_Vigencia CHECK (VigenciaHasta >= VigenciaDesde),
    CONSTRAINT UQ_CatSalarioMinimo UNIQUE (Anio, Zona),
    CONSTRAINT CK_CatSalarioMinimo_Zona CHECK (Zona IN ('GENERAL','ZFN')),
    CONSTRAINT CK_CatSalarioMinimo_Valor CHECK (ValorDiario > 0)
);

CREATE TABLE dbo.CatTablaISR (
    TablaISRId     INT IDENTITY(1,1) PRIMARY KEY,
    EjercicioId    INT NOT NULL CONSTRAINT FK_CatTablaISR_Ejercicio REFERENCES dbo.CatEjercicioFiscal(EjercicioId),
    Renglon        INT NOT NULL,
    LimiteInferior DECIMAL(18,4) NOT NULL,
    LimiteSuperior DECIMAL(18,4) NOT NULL,
    CuotaFija      DECIMAL(18,4) NOT NULL,
    TasaExcedente  DECIMAL(10,8) NOT NULL,
    CONSTRAINT UQ_CatTablaISR UNIQUE (EjercicioId, Renglon),
    CONSTRAINT CK_CatTablaISR_Renglon CHECK (Renglon > 0),
    CONSTRAINT CK_CatTablaISR_Limites CHECK (LimiteSuperior >= LimiteInferior),
    CONSTRAINT CK_CatTablaISR_Valores CHECK (LimiteInferior >= 0 AND CuotaFija >= 0 AND TasaExcedente BETWEEN 0 AND 1)
);

CREATE TABLE dbo.CatTablaISRAnual (
    TablaISRAnualId INT IDENTITY PRIMARY KEY,
    EjercicioId     INT NOT NULL REFERENCES dbo.CatEjercicioFiscal(EjercicioId),
    Renglon         INT NOT NULL CHECK (Renglon > 0),
    LimiteInferior  DECIMAL(18,4) NOT NULL,
    LimiteSuperior  DECIMAL(18,4) NOT NULL,
    CuotaFija       DECIMAL(18,4) NOT NULL,
    TasaExcedente   DECIMAL(10,8) NOT NULL,
    CONSTRAINT UQ_CatTablaISRAnual UNIQUE (EjercicioId, Renglon),
    CONSTRAINT CK_CatTablaISRAnual_Valores CHECK (LimiteSuperior >= LimiteInferior AND LimiteInferior >= 0 AND CuotaFija >= 0 AND TasaExcedente BETWEEN 0 AND 1)
);

CREATE TABLE dbo.CatTablaSubsidioEmpleo (
    SubsidioId     INT IDENTITY(1,1) PRIMARY KEY,
    EjercicioId    INT NOT NULL CONSTRAINT FK_CatTablaSubsidio_Ejercicio REFERENCES dbo.CatEjercicioFiscal(EjercicioId),
    HastaIngreso   DECIMAL(18,4) NOT NULL,
    MontoSubsidio  DECIMAL(18,4) NOT NULL,
    PermiteEntrega BIT NOT NULL CONSTRAINT DF_CatTablaSubsidio_Entrega DEFAULT 0,
    CONSTRAINT UQ_CatTablaSubsidioEmpleo UNIQUE (EjercicioId, HastaIngreso),
    CONSTRAINT CK_CatTablaSubsidioEmpleo_Valores CHECK (HastaIngreso >= 0 AND MontoSubsidio >= 0)
);

CREATE TABLE dbo.CatCuotaIMSS (
    ConfigIMSSId       INT IDENTITY(1,1) PRIMARY KEY,
    EjercicioId        INT NOT NULL CONSTRAINT FK_CatCuotaIMSS_Ejercicio REFERENCES dbo.CatEjercicioFiscal(EjercicioId),
    ClaveConcepto      NVARCHAR(10)  NOT NULL,
    Descripcion        NVARCHAR(150) NOT NULL,
    PorcentajePatronal DECIMAL(10,8) NOT NULL,
    PorcentajeObrero   DECIMAL(10,8) NOT NULL,
    BaseCalculo        NVARCHAR(30)  NOT NULL,
    CONSTRAINT UQ_CatCuotaIMSS_Concepto UNIQUE (EjercicioId, ClaveConcepto),
    CONSTRAINT CK_CatCuotaIMSS_Base CHECK (BaseCalculo IN ('SBC','SBC_EXCEDENTE_3UMA','UMA_DIARIA_POR_TRAB')),
    CONSTRAINT CK_CatCuotaIMSS_Tasas CHECK (PorcentajePatronal BETWEEN 0 AND 1 AND PorcentajeObrero BETWEEN 0 AND 1)
);

CREATE TABLE dbo.CatTablaVacaciones (
    TablaVacId         INT IDENTITY(1,1) PRIMARY KEY,
    AniosServicioDesde INT NOT NULL,
    AniosServicioHasta INT NOT NULL,
    DiasVacaciones     INT NOT NULL,
    CONSTRAINT CK_CatTablaVac_Anios CHECK (AniosServicioHasta >= AniosServicioDesde),
    CONSTRAINT CK_CatTablaVac_Dias CHECK (DiasVacaciones >= 12)
);

CREATE TABLE dbo.CatPoliticaEmpresarial (
    PoliticaId                    INT IDENTITY(1,1) PRIMARY KEY,
    EmpresaId                     INT NOT NULL CONSTRAINT FK_CatPolitica_Empresa REFERENCES dbo.CatEmpresa(EmpresaId),
    DiasAguinaldo                 DECIMAL(10,4) NOT NULL CONSTRAINT DF_CatPol_DiasAgui DEFAULT 15.00,
    ExencionAguinaldoUMAs         DECIMAL(10,4) NOT NULL CONSTRAINT DF_CatPol_ExenAgui DEFAULT 30.00,
    PorcentajePrimaVacacional     DECIMAL(5,2)  NOT NULL CONSTRAINT DF_CatPol_PorcPV DEFAULT 25.00,
    ExencionPrimaVacacionalUMAs   DECIMAL(10,4) NOT NULL CONSTRAINT DF_CatPol_ExenPV DEFAULT 15.00,
    DiasPrimaAntiguedad           DECIMAL(10,4) NOT NULL CONSTRAINT DF_CatPol_DiasPA DEFAULT 12.00,
    FactorTopePrimaAntiguedad     DECIMAL(5,2)  NOT NULL CONSTRAINT DF_CatPol_TopePA DEFAULT 2.00,
    FactorHoraExtraDoble          DECIMAL(5,2)  NOT NULL CONSTRAINT DF_CatPol_FacHED DEFAULT 2.00,
    FactorHoraExtraTriple         DECIMAL(5,2)  NOT NULL CONSTRAINT DF_CatPol_FacHET DEFAULT 3.00,
    FactorDiaFestivoLaborado      DECIMAL(5,2)  NOT NULL CONSTRAINT DF_CatPol_FacFest DEFAULT 2.00,
    ExencionHorasExtraUMAsSemanal DECIMAL(10,4) NOT NULL CONSTRAINT DF_CatPol_ExenHE DEFAULT 5.00,
    LimiteHorasExtraSinGravar     DECIMAL(5,2)  NOT NULL CONSTRAINT DF_CatPol_LimHE DEFAULT 9.00,
    PorcentajeFondoAhorroEmpleado DECIMAL(5,2)  NOT NULL CONSTRAINT DF_CatPol_FAEmp DEFAULT 0.00,
    PorcentajeFondoAhorroEmpresa  DECIMAL(5,2)  NOT NULL CONSTRAINT DF_CatPol_FAPat DEFAULT 0.00,
    TopeExentoFondoAhorroSMG      DECIMAL(5,2)  NOT NULL CONSTRAINT DF_CatPol_TopeFA DEFAULT 1.30,
    PorcentajePrimaDominical      DECIMAL(5,2)  NOT NULL CONSTRAINT DF_CatPol_PorcPD DEFAULT 25.00,
    ExencionPrimaDominicalUMAs    DECIMAL(10,4) NOT NULL CONSTRAINT DF_CatPol_ExenPD DEFAULT 1.00,
    ExencionPTUUMAs               DECIMAL(10,4) NOT NULL CONSTRAINT DF_CatPol_ExenPTU DEFAULT 15.00,
    TopeExentoValesDespensaUMAs   DECIMAL(10,4) NOT NULL CONSTRAINT DF_CatPol_TopeVales DEFAULT 1.00,
    DiasIndemnizacion3Meses       DECIMAL(10,4) NOT NULL CONSTRAINT DF_CatPol_Indem90 DEFAULT 90.00,
    DiasIndemnizacion20DiasAnio   DECIMAL(10,4) NOT NULL CONSTRAINT DF_CatPol_Indem20 DEFAULT 20.00,
    FechaInicioVigencia           DATE NOT NULL CONSTRAINT DF_CatPol_FechaInicio DEFAULT GETDATE(),
    FechaFinVigencia              DATE NULL,
    Activa                        BIT NOT NULL CONSTRAINT DF_CatPol_Activa DEFAULT 1,
    FechaCreacion                 DATETIME NOT NULL CONSTRAINT DF_CatPol_FechaCreacion DEFAULT GETDATE(),
    CreadoPor                     NVARCHAR(100) NULL,
    CONSTRAINT UQ_CatPol_Vigencia UNIQUE (EmpresaId, FechaInicioVigencia),
    CONSTRAINT CK_CatPol_Aguinaldo CHECK (DiasAguinaldo >= 15.00),
    CONSTRAINT CK_CatPol_PrimaVac CHECK (PorcentajePrimaVacacional >= 25.00),
    CONSTRAINT CK_CatPol_PrimaAntig CHECK (DiasPrimaAntiguedad >= 12.00),
    CONSTRAINT CK_CatPol_PrimaDom CHECK (PorcentajePrimaDominical >= 25.00),
    CONSTRAINT CK_CatPol_Vigencia CHECK (FechaFinVigencia IS NULL OR FechaFinVigencia >= FechaInicioVigencia),
    CONSTRAINT CK_CatPolitica_Factores CHECK (FactorHoraExtraDoble >= 2 AND FactorHoraExtraTriple >= 3 AND FactorDiaFestivoLaborado >= 2
        AND PorcentajeFondoAhorroEmpleado BETWEEN 0 AND 100 AND PorcentajeFondoAhorroEmpresa BETWEEN 0 AND 100)
);

CREATE TABLE dbo.CatTipoFormula (
    TipoFormulaId    INT IDENTITY(1,1) PRIMARY KEY,
    Codigo           NVARCHAR(30) NOT NULL,
    Descripcion      NVARCHAR(200) NOT NULL,
    EjemploExpresion NVARCHAR(500) NULL,
    Activo           BIT NOT NULL CONSTRAINT DF_CatTipoFormula_Activo DEFAULT 1,
    CONSTRAINT UQ_CatTipoFormula_Codigo UNIQUE (Codigo)
);

CREATE TABLE dbo.CatFormulaCalculo (
    FormulaId            INT IDENTITY(1,1) PRIMARY KEY,
    TipoFormulaId        INT NOT NULL CONSTRAINT FK_CatFormula_Tipo REFERENCES dbo.CatTipoFormula(TipoFormulaId),
    Nombre               NVARCHAR(100) NOT NULL,
    Descripcion          NVARCHAR(300) NULL,
    ExpresionCalculo     NVARCHAR(1000) NOT NULL,
    ParametrosDefault    NVARCHAR(MAX) NULL,
    VariablesDisponibles NVARCHAR(500) NULL,
    RequiereAprobacion   BIT NOT NULL CONSTRAINT DF_CatFormula_Aprobacion DEFAULT 0,
    Activa               BIT NOT NULL CONSTRAINT DF_CatFormula_Activa DEFAULT 1,
    FechaCreacion        DATETIME NOT NULL CONSTRAINT DF_CatFormula_FechaCreacion DEFAULT GETDATE(),
    CreadoPor            NVARCHAR(100) NULL,
    CONSTRAINT UQ_CatFormulaCalculo_Nombre UNIQUE (Nombre)
);

CREATE TABLE dbo.CatConcepto (
    ConceptoId          INT IDENTITY(1,1) PRIMARY KEY,
    ClaveSAT            NVARCHAR(20) NOT NULL,
    TipoConcepto        CHAR(1)      NOT NULL,
    Descripcion         NVARCHAR(500) NOT NULL,
    EsGravado           BIT NOT NULL CONSTRAINT DF_CatConcepto_EsGravado DEFAULT 1,
    FormaCalculo        NVARCHAR(20) NULL,
    FactorMultiplicador DECIMAL(10,4) NOT NULL CONSTRAINT DF_CatConcepto_Factor DEFAULT 1,
    EsIncidencia        BIT NOT NULL CONSTRAINT DF_CatConcepto_EsIncidencia DEFAULT 0,
    EsBase              BIT NOT NULL CONSTRAINT DF_CatConcepto_EsBase DEFAULT 0,
    DisminuyeDias       BIT NOT NULL CONSTRAINT DF_CatConcepto_DisminuyeDias DEFAULT 0,
    TipoHorasId         INT NULL CONSTRAINT FK_CatConcepto_TipoHoras REFERENCES dbo.CatSatTipoHoras(TipoHorasId),
    TopeUMAAnual        DECIMAL(10,4) NULL,
    TipoPercepcionId    INT NULL CONSTRAINT FK_CatConcepto_Percepcion REFERENCES dbo.CatSatTipoPercepcion(TipoPercepcionId),
    TipoDeduccionId     INT NULL CONSTRAINT FK_CatConcepto_Deduccion REFERENCES dbo.CatSatTipoDeduccion(TipoDeduccionId),
    TipoOtroPagoId      INT NULL CONSTRAINT FK_CatConcepto_OtroPago REFERENCES dbo.CatSatTipoOtroPago(TipoOtroPagoId),
    FormulaId           INT NULL CONSTRAINT FK_CatConcepto_Formula REFERENCES dbo.CatFormulaCalculo(FormulaId),
    Activo              BIT NOT NULL CONSTRAINT DF_CatConcepto_Activo DEFAULT 1,
    ClaveUnidadSAT      NVARCHAR(3) NOT NULL CONSTRAINT DF_CatConcepto_Unidad DEFAULT N'ACT'
        CONSTRAINT FK_CatConcepto_Unidad REFERENCES dbo.CatSatClaveUnidad(Clave),
    CONSTRAINT UQ_CatConcepto_SAT UNIQUE (ClaveSAT, TipoConcepto),
    CONSTRAINT CK_CatConcepto_Tipo CHECK (TipoConcepto IN ('P','D','O','I')),
    CONSTRAINT CK_CatConcepto_Legal CHECK (TipoConcepto <> 'I' OR (FormaCalculo IS NOT NULL AND EsIncidencia = 0 AND EsBase = 0)),
    CONSTRAINT CK_CatConcepto_DisminuyeDias CHECK ((DisminuyeDias = 0 AND TipoHorasId IS NULL) OR TipoConcepto = 'I'),
    CONSTRAINT CK_CatConcepto_UnSoloCatSAT CHECK (
        (CASE WHEN TipoPercepcionId IS NOT NULL THEN 1 ELSE 0 END)
      + (CASE WHEN TipoDeduccionId  IS NOT NULL THEN 1 ELSE 0 END)
      + (CASE WHEN TipoOtroPagoId   IS NOT NULL THEN 1 ELSE 0 END) <= 1),
    CONSTRAINT CK_CatConcepto_CatCoherente CHECK (
        (TipoConcepto = 'P' AND TipoPercepcionId IS NOT NULL AND TipoDeduccionId IS NULL AND TipoOtroPagoId IS NULL)
     OR (TipoConcepto = 'D' AND TipoDeduccionId IS NOT NULL AND TipoPercepcionId IS NULL AND TipoOtroPagoId IS NULL)
     OR (TipoConcepto = 'O' AND TipoOtroPagoId IS NOT NULL AND TipoPercepcionId IS NULL AND TipoDeduccionId IS NULL)
     OR (TipoConcepto = 'I' AND TipoPercepcionId IS NULL AND TipoDeduccionId IS NULL AND TipoOtroPagoId IS NULL)),
    CONSTRAINT CK_CatConcepto_FormaCalculo CHECK (FormaCalculo IS NULL OR FormaCalculo IN ('MONTO_FIJO','DIAS','HORAS','PORCENTAJE_SD')),
    CONSTRAINT CK_CatConcepto_Incidencia CHECK (EsIncidencia = 0 OR (FormaCalculo IS NOT NULL AND FactorMultiplicador > 0 AND TipoConcepto IN ('P','D','O'))),
    CONSTRAINT CK_CatConcepto_Base CHECK (EsBase = 0 OR EsIncidencia = 0),
    CONSTRAINT CK_CatConcepto_FactorTope CHECK (FactorMultiplicador > 0 AND (TopeUMAAnual IS NULL OR TopeUMAAnual >= 0))
);

CREATE TABLE dbo.RelConceptoFormula (
    ConceptoFormulaId     INT IDENTITY(1,1) PRIMARY KEY,
    ConceptoId            INT NOT NULL CONSTRAINT FK_RelConcForm_Concepto REFERENCES dbo.CatConcepto(ConceptoId),
    FormulaId             INT NOT NULL CONSTRAINT FK_RelConcForm_Formula REFERENCES dbo.CatFormulaCalculo(FormulaId),
    PoliticaId            INT NULL CONSTRAINT FK_RelConcForm_Politica REFERENCES dbo.CatPoliticaEmpresarial(PoliticaId),
    ParametrosEspecificos NVARCHAR(MAX) NULL,
    OrdenEjecucion        SMALLINT NOT NULL CONSTRAINT DF_RelConcForm_Orden DEFAULT 1,
    Activa                BIT NOT NULL CONSTRAINT DF_RelConcForm_Activa DEFAULT 1,
    FechaCreacion         DATETIME NOT NULL CONSTRAINT DF_RelConcForm_FechaCreacion DEFAULT GETDATE(),
    CONSTRAINT UQ_RelConceptoFormula UNIQUE (ConceptoId, FormulaId, OrdenEjecucion)
);
-- Renglones automáticos del recibo de nómina. Cada renglón toma su importe, su parte exenta y la cantidad que muestra
-- de una fórmula de CatFormulaCalculo (tipo RECIBO) o de un dato del cálculo, por nombre.
CREATE TABLE dbo.CatReciboRenglon (
    ReciboRenglonId  INT IDENTITY(1,1) CONSTRAINT PK_CatReciboRenglon PRIMARY KEY,
    Orden            INT NOT NULL,
    ConceptoId       INT NOT NULL CONSTRAINT FK_CatReciboRenglon_Concepto REFERENCES dbo.CatConcepto(ConceptoId),
    Descripcion      NVARCHAR(200) NOT NULL,
    FormulaImporte   NVARCHAR(100) NOT NULL,
    FormulaExento    NVARCHAR(100) NULL,
    VariableCantidad NVARCHAR(100) NULL,
    CodigosOrigen    NVARCHAR(100) NULL,
    Activo           BIT NOT NULL CONSTRAINT DF_CatReciboRenglon_Activo DEFAULT 1,
    CONSTRAINT UQ_CatReciboRenglon_Orden UNIQUE (Orden)
);

CREATE TABLE dbo.LogAuditoriaPolitica (
    AuditoriaId       INT IDENTITY(1,1) PRIMARY KEY,
    TipoEntidad       NVARCHAR(50) NOT NULL,
    EntidadId         INT NOT NULL,
    Accion            NVARCHAR(20) NOT NULL,
    UsuarioId         INT NULL CONSTRAINT FK_LogPolAud_Usuario REFERENCES dbo.CatUsuario(UsuarioId),
    FechaAccion       DATETIME NOT NULL CONSTRAINT DF_LogPolAud_Fecha DEFAULT GETDATE(),
    ValoresAnteriores NVARCHAR(MAX) NULL,
    ValoresNuevos     NVARCHAR(MAX) NULL,
    Justificacion     NVARCHAR(500) NULL,
    IPOrigen          NVARCHAR(45) NULL,
    CONSTRAINT CK_LogPolAud_Accion CHECK (Accion IN ('INSERT','UPDATE','DELETE')),
    CONSTRAINT CK_LogPolAud_Tipo CHECK (TipoEntidad IN ('POLITICA','FORMULA','CONCEPTO_FORMULA'))
);
GO

-- ==============================================================================
-- [BLOQUE-05] PROCESOS TRANSACCIONALES Y RECIBOS CFDI (Proc / Doc / Rel / Log)
-- ==============================================================================
PRINT '[05/09] Creando tablas transaccionales de nómina, amortizaciones, dispersión y CFDI...';
GO

CREATE TABLE dbo.ProcPeriodoNomina (
    PeriodoId                 INT IDENTITY(1,1) PRIMARY KEY,
    EmpresaId                 INT NOT NULL CONSTRAINT FK_ProcPeriodo_Empresa REFERENCES dbo.CatEmpresa(EmpresaId),
    EjercicioId               INT NOT NULL CONSTRAINT FK_ProcPeriodo_Ejercicio REFERENCES dbo.CatEjercicioFiscal(EjercicioId),
    PeriodicidadPagoId        INT NOT NULL CONSTRAINT FK_ProcPeriodo_Periodicidad REFERENCES dbo.CatSatPeriodicidadPago(PeriodicidadPagoId),
    NumeroPeriodo             INT NOT NULL,
    FechaInicio               DATE NOT NULL,
    FechaFin                  DATE NOT NULL,
    FechaPago                 DATE NOT NULL,
    FechaFinalPago            DATE NULL,
    DiasPeriodo               DECIMAL(5,2) NOT NULL,
    EsInicioMes               BIT NOT NULL CONSTRAINT DF_ProcPeriodo_IniciaMes DEFAULT 0,
    EsFinMes                  BIT NOT NULL CONSTRAINT DF_ProcPeriodo_FinMes DEFAULT 0,
    DiaDescanso               TINYINT NULL,
    CalculaSeptimoDia         BIT NOT NULL CONSTRAINT DF_ProcPeriodo_Septimo DEFAULT 0,
    CalendarioIMSS            DATE NULL,
    IncidenciasInicializadas  BIT NOT NULL CONSTRAINT DF_ProcPeriodoNomina_IncidenciasInicializadas DEFAULT 0,
    Estatus                   NVARCHAR(20) NOT NULL CONSTRAINT DF_ProcPeriodo_Estatus DEFAULT 'CREADO',
    UsuarioCalculando         NVARCHAR(150) NULL,
    FechaInicioCalculo        DATETIME NULL,
    CONSTRAINT UQ_ProcPeriodoNomina UNIQUE (EmpresaId, EjercicioId, PeriodicidadPagoId, NumeroPeriodo),
    CONSTRAINT FK_ProcPeriodo_Asignacion FOREIGN KEY (EmpresaId, PeriodicidadPagoId) REFERENCES dbo.RelEmpresaPeriodicidad(EmpresaId, PeriodicidadPagoId),
    CONSTRAINT CK_ProcPeriodo_Numero CHECK (NumeroPeriodo > 0),
    CONSTRAINT CK_ProcPeriodo_Fechas CHECK (FechaInicio <= FechaFin AND FechaFin <= FechaPago),
    CONSTRAINT CK_ProcPeriodo_FechaFinalPago CHECK (FechaFinalPago IS NULL OR FechaFinalPago >= FechaPago),
    CONSTRAINT CK_ProcPeriodo_Dias CHECK (DiasPeriodo > 0),
    CONSTRAINT CK_ProcPeriodo_DiaDescanso CHECK (DiaDescanso IS NULL OR DiaDescanso BETWEEN 1 AND 7),
    CONSTRAINT CK_ProcPeriodo_Estatus CHECK (Estatus IN ('CREADO','PRENOMINA','EN_CALCULO','CALCULADO','AUTORIZADO','CERRADO','TIMBRADO','CANCELADO'))
);

CREATE TABLE dbo.RelPeriodoDiaFestivo (
    PeriodoId    INT NOT NULL CONSTRAINT FK_RelPeriodoFestivo_Periodo REFERENCES dbo.ProcPeriodoNomina(PeriodoId) ON DELETE CASCADE,
    DiaFestivoId INT NOT NULL CONSTRAINT FK_RelPeriodoFestivo_Festivo REFERENCES dbo.CatDiaFestivo(DiaFestivoId),
    CONSTRAINT PK_RelPeriodoDiaFestivo PRIMARY KEY (PeriodoId, DiaFestivoId)
);

CREATE TABLE dbo.RelParametroCalculo (
    ParametroId INT IDENTITY(1,1) CONSTRAINT PK_RelParametroCalculo PRIMARY KEY,
    Nombre      NVARCHAR(60)  NOT NULL,
    Valor       DECIMAL(18,6) NOT NULL,
    EmpresaId   INT NULL CONSTRAINT FK_RelParametroCalculo_Empresa  REFERENCES dbo.CatEmpresa(EmpresaId),
    PeriodoId   INT NULL CONSTRAINT FK_RelParametroCalculo_Periodo  REFERENCES dbo.ProcPeriodoNomina(PeriodoId),
    EmpleadoId  INT NULL CONSTRAINT FK_RelParametroCalculo_Empleado REFERENCES dbo.CatEmpleado(EmpleadoId),
    Activo      BIT NOT NULL CONSTRAINT DF_RelParametroCalculo_Activo DEFAULT 1,
    CONSTRAINT CK_RelParametroCalculo_Nombre CHECK (LEN(LTRIM(RTRIM(Nombre))) > 0)
);

CREATE TABLE dbo.RelEmpleadoIncidencia (
    IdEmpleadoIncidencia INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_RelEmpleadoIncidencia PRIMARY KEY,
    IdEmpleado           INT NOT NULL CONSTRAINT FK_RelEmpleadoIncidencia_Empleado REFERENCES dbo.CatEmpleado(EmpleadoId),
    IdConceptoSAT        INT NOT NULL CONSTRAINT FK_RelEmpleadoIncidencia_Concepto REFERENCES dbo.CatConcepto(ConceptoId),
    CantidadOValor       DECIMAL(18,4) NOT NULL CONSTRAINT CK_RelEmpleadoIncidencia_Cantidad CHECK (CantidadOValor >= 0),
    EsPermanente         BIT NOT NULL CONSTRAINT DF_RelEmpleadoIncidencia_EsPermanente DEFAULT 1,
    Observaciones        NVARCHAR(250) NULL,
    Activo               BIT NOT NULL CONSTRAINT DF_RelEmpleadoIncidencia_Activo DEFAULT 1,
    CONSTRAINT UQ_RelEmpleadoIncidencia UNIQUE (IdEmpleado, IdConceptoSAT)
);

CREATE TABLE dbo.RelEmpleadoConceptoExcluido (
    Id              INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_RelEmpleadoConceptoExcluido PRIMARY KEY,
    EmpleadoId      INT NOT NULL CONSTRAINT FK_RelEmpConcExcl_Empleado REFERENCES dbo.CatEmpleado(EmpleadoId),
    ConceptoId      INT NOT NULL CONSTRAINT FK_RelEmpConcExcl_Concepto REFERENCES dbo.CatConcepto(ConceptoId),
    PeriodoId       INT NULL CONSTRAINT FK_RelEmpConcExcl_Periodo REFERENCES dbo.ProcPeriodoNomina(PeriodoId),
    Motivo          NVARCHAR(250) NULL,
    FechaRegistro   DATETIME NOT NULL CONSTRAINT DF_RelEmpConcExcl_Fecha DEFAULT GETDATE(),
    UsuarioRegistro NVARCHAR(150) NULL CONSTRAINT DF_RelEmpConcExcl_Usuario DEFAULT SYSTEM_USER
);

CREATE TABLE dbo.ProcDiasSemanaPeriodo (
    PeriodoId   INT NOT NULL CONSTRAINT FK_ProcDiasSemanaPeriodo_Periodo REFERENCES dbo.ProcPeriodoNomina(PeriodoId),
    EmpleadoId  INT NOT NULL CONSTRAINT FK_ProcDiasSemanaPeriodo_Empleado REFERENCES dbo.CatEmpleado(EmpleadoId),
    DiasSemana  TINYINT NOT NULL CONSTRAINT CK_ProcDiasSemanaPeriodo_Dias CHECK (DiasSemana BETWEEN 1 AND 7),
    CONSTRAINT PK_ProcDiasSemanaPeriodo PRIMARY KEY (PeriodoId, EmpleadoId)
);

CREATE TABLE dbo.ProcIncidencias (
    IdIncidencia     INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ProcIncidencias PRIMARY KEY,
    IdPeriodo        INT NOT NULL CONSTRAINT FK_ProcIncidencias_Periodo REFERENCES dbo.ProcPeriodoNomina(PeriodoId),
    IdEmpleado       INT NOT NULL CONSTRAINT FK_ProcIncidencias_Empleado REFERENCES dbo.CatEmpleado(EmpleadoId),
    IdConceptoSAT    INT NOT NULL CONSTRAINT FK_ProcIncidencias_Concepto REFERENCES dbo.CatConcepto(ConceptoId),
    CantidadOValor   DECIMAL(18,4) NOT NULL CONSTRAINT CK_ProcIncidencias_Cantidad CHECK (CantidadOValor > 0),
    ImporteCalculado DECIMAL(18,2) NOT NULL,
    EsPermanente     BIT NOT NULL CONSTRAINT DF_ProcIncidencias_EsPermanente DEFAULT 0,
    Observaciones    NVARCHAR(300) NULL,
    FechaIncidencia  DATE NULL,
    Estatus          NVARCHAR(20) NOT NULL CONSTRAINT DF_ProcIncidencias_Estatus DEFAULT 'ACTIVA',
    CONSTRAINT CK_ProcIncidencias_Estatus CHECK (Estatus IN ('ACTIVA','CANCELADA','APLICADA')),
    CONSTRAINT CK_ProcIncidencias_Importe CHECK (ImporteCalculado > 0 OR (ImporteCalculado = 0 AND FechaIncidencia IS NOT NULL))
);

CREATE TABLE dbo.ProcIncapacidad (
    IncapacidadId     INT IDENTITY(1,1) PRIMARY KEY,
    EmpleadoId        INT NOT NULL CONSTRAINT FK_ProcIncapacidad_Empleado REFERENCES dbo.CatEmpleado(EmpleadoId),
    PeriodoId         INT NULL CONSTRAINT FK_ProcIncapacidad_Periodo REFERENCES dbo.ProcPeriodoNomina(PeriodoId),
    TipoIncapacidadId INT NOT NULL CONSTRAINT FK_ProcIncapacidad_Tipo REFERENCES dbo.CatSatTipoIncapacidad(TipoIncapacidadId),
    FolioIMSS         NVARCHAR(20) NULL,
    DiasIncapacidad   DECIMAL(5,2) NOT NULL,
    FechaInicio       DATE NOT NULL,
    FechaFin          DATE NOT NULL,
    PorcentajePago    DECIMAL(5,2) NOT NULL,
    ImportePagado     DECIMAL(18,2) NULL,
    CONSTRAINT CK_ProcIncapacidad_Dias CHECK (DiasIncapacidad > 0),
    CONSTRAINT CK_ProcIncapacidad_Fechas CHECK (FechaInicio <= FechaFin),
    CONSTRAINT CK_ProcIncapacidad_Valores CHECK (PorcentajePago BETWEEN 0 AND 100 AND (ImportePagado IS NULL OR ImportePagado >= 0))
);

CREATE TABLE dbo.ProcCreditoInfonavit (
    CreditoId       INT IDENTITY(1,1) PRIMARY KEY,
    EmpleadoId      INT NOT NULL CONSTRAINT FK_ProcCreditoInf_Empleado REFERENCES dbo.CatEmpleado(EmpleadoId),
    NumeroCredito   NVARCHAR(20) NOT NULL,
    TipoDescuento   NVARCHAR(20) NOT NULL,
    MontoDescuento  DECIMAL(18,4) NOT NULL,
    SaldoPendiente  DECIMAL(18,4) NULL CONSTRAINT DF_ProcCreditoInf_Saldo DEFAULT 0,
    ValorDescuento  DECIMAL(18,4) NULL,
    FechaInicio     DATE NOT NULL,
    FechaFin        DATE NULL,
    Activo          BIT NOT NULL CONSTRAINT DF_ProcCreditoInf_Activo DEFAULT 1,
    Estatus         NVARCHAR(20) NOT NULL CONSTRAINT DF_ProcCreditoInf_Estatus DEFAULT 'ACTIVO',
    CONSTRAINT UQ_ProcCreditoInf_Num UNIQUE (EmpleadoId, NumeroCredito),
    CONSTRAINT CK_ProcCreditoInf_Tipo CHECK (TipoDescuento IN ('CUOTA_FIJA','PORCENTAJE','VSM')),
    CONSTRAINT CK_ProcCreditoInf_Valores CHECK (MontoDescuento > 0 AND (SaldoPendiente IS NULL OR SaldoPendiente >= 0)),
    CONSTRAINT CK_ProcCreditoInf_Vigencia CHECK (FechaFin IS NULL OR FechaFin >= FechaInicio)
);

CREATE TABLE dbo.ProcCreditoFonacot (
    CreditoFONACOTId  INT IDENTITY(1,1) PRIMARY KEY,
    EmpleadoId        INT NOT NULL CONSTRAINT FK_ProcCreditoFon_Empleado REFERENCES dbo.CatEmpleado(EmpleadoId),
    NumeroCredito     NVARCHAR(20) NOT NULL,
    MontoOriginal     DECIMAL(18,2) NOT NULL,
    SaldoActual       DECIMAL(18,2) NOT NULL,
    DescuentoPeriodo  DECIMAL(18,2) NOT NULL,
    FechaInicio       DATE NOT NULL,
    FechaEstimadaPago DATE NULL,
    Activo            BIT NOT NULL CONSTRAINT DF_ProcCreditoFon_Activo DEFAULT 1,
    CONSTRAINT UQ_ProcCreditoFon_Num UNIQUE (NumeroCredito),
    CONSTRAINT CK_ProcCreditoFon_Saldo CHECK (SaldoActual >= 0),
    CONSTRAINT CK_ProcCreditoFon_Descuento CHECK (DescuentoPeriodo > 0)
);

CREATE TABLE dbo.ProcPrestamo (
    PrestamoId          INT IDENTITY(1,1) PRIMARY KEY,
    EmpleadoId          INT NOT NULL CONSTRAINT FK_ProcPrestamo_Empleado REFERENCES dbo.CatEmpleado(EmpleadoId),
    MontoTotal          DECIMAL(18,2) NOT NULL,
    SaldoRestante       DECIMAL(18,2) NOT NULL,
    DescuentoPorPeriodo DECIMAL(18,2) NOT NULL,
    NumPeriodos         INT NULL,
    Estatus             NVARCHAR(20) NOT NULL CONSTRAINT DF_ProcPrestamo_Estatus DEFAULT 'ACTIVO',
    FechaAlta           DATETIME NOT NULL CONSTRAINT DF_ProcPrestamo_FechaAlta DEFAULT GETDATE(),
    CONSTRAINT CK_ProcPrestamo_Estatus CHECK (Estatus IN ('ACTIVO','LIQUIDADO','CANCELADO')),
    CONSTRAINT CK_ProcPrestamo_Montos CHECK (MontoTotal > 0 AND SaldoRestante >= 0 AND DescuentoPorPeriodo > 0),
    CONSTRAINT CK_ProcPrestamo_Saldo CHECK (SaldoRestante <= MontoTotal AND (NumPeriodos IS NULL OR NumPeriodos > 0))
);

CREATE TABLE dbo.ProcAmortizacionCredito (
    AmortizacionId   INT IDENTITY(1,1) PRIMARY KEY,
    PeriodoId        INT NOT NULL CONSTRAINT FK_ProcAmort_Periodo REFERENCES dbo.ProcPeriodoNomina(PeriodoId),
    EmpleadoId       INT NOT NULL CONSTRAINT FK_ProcAmort_Empleado REFERENCES dbo.CatEmpleado(EmpleadoId),
    TipoCredito      NVARCHAR(20) NOT NULL,
    ReferenciaId     INT NOT NULL,
    SaldoAnterior    DECIMAL(18,4) NOT NULL,
    MontoDescontado  DECIMAL(18,4) NOT NULL,
    SaldoNuevo       DECIMAL(18,4) NOT NULL,
    FechaAplicacion  DATETIME NOT NULL CONSTRAINT DF_ProcAmort_Fecha DEFAULT GETDATE(),
    CONSTRAINT CK_ProcAmort_Tipo CHECK (TipoCredito IN ('INFONAVIT','FONACOT','PRESTAMO')),
    CONSTRAINT CK_ProcAmort_Montos CHECK (MontoDescontado >= 0 AND SaldoNuevo >= 0)
);

CREATE TABLE dbo.ProcVacacionesSaldo (
    SaldoVacacionesId INT IDENTITY(1,1) PRIMARY KEY,
    EmpleadoId        INT NOT NULL CONSTRAINT FK_ProcVacSaldo_Empleado REFERENCES dbo.CatEmpleado(EmpleadoId),
    AnioAniversario   INT NOT NULL,
    FechaAniversario  DATE NOT NULL,
    DiasDevengados    DECIMAL(5,2) NOT NULL,
    DiasConsumidos    DECIMAL(5,2) NOT NULL CONSTRAINT DF_ProcVacSaldo_Consumidos DEFAULT 0,
    DiasDisponibles   AS (DiasDevengados - DiasConsumidos) PERSISTED,
    FechaExpiracion   DATE NULL,
    Activo            BIT NOT NULL CONSTRAINT DF_ProcVacSaldo_Activo DEFAULT 1,
    CONSTRAINT UQ_ProcVacSaldo UNIQUE (EmpleadoId, AnioAniversario),
    CONSTRAINT CK_ProcVacSaldo_Consumidos CHECK (DiasConsumidos >= 0 AND DiasConsumidos <= DiasDevengados)
);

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

CREATE TABLE dbo.ProcAguinaldo (
    AguinaldoId        INT IDENTITY(1,1) PRIMARY KEY,
    EmpleadoId         INT NOT NULL CONSTRAINT FK_ProcAguinaldo_Empleado REFERENCES dbo.CatEmpleado(EmpleadoId),
    EjercicioId        INT NOT NULL CONSTRAINT FK_ProcAguinaldo_Ejercicio REFERENCES dbo.CatEjercicioFiscal(EjercicioId),
    DiasProporcionales DECIMAL(5,2) NOT NULL,
    MontoPagar         DECIMAL(18,2) NOT NULL,
    CONSTRAINT UQ_ProcAguinaldo UNIQUE (EmpleadoId, EjercicioId)
);

CREATE TABLE dbo.ProcBasePTU (
    EmpleadoId         INT NOT NULL REFERENCES dbo.CatEmpleado(EmpleadoId),
    EjercicioId        INT NOT NULL REFERENCES dbo.CatEjercicioFiscal(EjercicioId),
    DiasComputables    INT NOT NULL CHECK (DiasComputables BETWEEN 0 AND 366),
    SalarioBaseReparto DECIMAL(18,4) NOT NULL CHECK (SalarioBaseReparto >= 0),
    TopeIndividual     DECIMAL(18,4) NOT NULL CHECK (TopeIndividual >= 0),
    Elegible           BIT NOT NULL,
    Validado           BIT NOT NULL DEFAULT 0,
    Justificacion      NVARCHAR(500) NOT NULL,
    CONSTRAINT PK_ProcBasePTU PRIMARY KEY (EmpleadoId, EjercicioId)
);

CREATE TABLE dbo.ProcPTU (
    PTUId               INT IDENTITY(1,1) PRIMARY KEY,
    EmpleadoId          INT NOT NULL CONSTRAINT FK_ProcPTU_Empleado REFERENCES dbo.CatEmpleado(EmpleadoId),
    EjercicioId         INT NOT NULL CONSTRAINT FK_ProcPTU_Ejercicio REFERENCES dbo.CatEjercicioFiscal(EjercicioId),
    DiasTrabajadosAnio  INT NOT NULL,
    SalarioBaseAnual    DECIMAL(18,4) NOT NULL,
    MontoPorDias        DECIMAL(18,4) NOT NULL,
    MontoPorSalario     DECIMAL(18,4) NOT NULL,
    MontoTotal          DECIMAL(18,4) NOT NULL,
    MontoExento         DECIMAL(18,4) NOT NULL CONSTRAINT DF_ProcPTU_Exento DEFAULT 0,
    MontoGravado        DECIMAL(18,4) NOT NULL CONSTRAINT DF_ProcPTU_Gravado DEFAULT 0,
    FechaCalculo        DATETIME NOT NULL CONSTRAINT DF_ProcPTU_FechaCalc DEFAULT GETDATE(),
    CONSTRAINT UQ_ProcPTU UNIQUE (EmpleadoId, EjercicioId)
);

CREATE TABLE dbo.ProcAcumuladoMensual (
    AcumuladoId       INT IDENTITY(1,1) PRIMARY KEY,
    EmpleadoId        INT NOT NULL CONSTRAINT FK_ProcAcumulado_Empleado REFERENCES dbo.CatEmpleado(EmpleadoId),
    EjercicioId       INT NOT NULL CONSTRAINT FK_ProcAcumulado_Ejercicio REFERENCES dbo.CatEjercicioFiscal(EjercicioId),
    Mes               INT NOT NULL,
    BaseGravadaISR    DECIMAL(18,4) NOT NULL CONSTRAINT DF_ProcAcum_Gravada DEFAULT 0,
    BaseExentaISR     DECIMAL(18,4) NOT NULL CONSTRAINT DF_ProcAcum_Exenta DEFAULT 0,
    BaseIMSS          DECIMAL(18,4) NOT NULL CONSTRAINT DF_ProcAcum_BaseIMSS DEFAULT 0,
    SubsidioEntregado DECIMAL(18,4) NOT NULL CONSTRAINT DF_ProcAcum_Subsidio DEFAULT 0,
    ISRRetenido       DECIMAL(18,4) NOT NULL CONSTRAINT DF_ProcAcum_ISRRet DEFAULT 0,
    ISRPagadoExceso   DECIMAL(18,4) NOT NULL CONSTRAINT DF_ProcAcum_ISRExc DEFAULT 0,
    TotalPercepciones DECIMAL(18,4) NOT NULL CONSTRAINT DF_ProcAcum_Perc DEFAULT 0,
    TotalDeducciones  DECIMAL(18,4) NOT NULL CONSTRAINT DF_ProcAcum_Ded DEFAULT 0,
    CuotaObrera       DECIMAL(18,4) NOT NULL CONSTRAINT DF_ProcAcum_CuotaObr DEFAULT 0,
    CONSTRAINT UQ_ProcAcumuladoMensual UNIQUE (EmpleadoId, EjercicioId, Mes),
    CONSTRAINT CK_ProcAcumulado_Mes CHECK (Mes BETWEEN 1 AND 12)
);

CREATE TABLE dbo.ProcAjusteAnualISR (
    AjusteId            INT IDENTITY(1,1) PRIMARY KEY,
    EmpleadoId          INT NOT NULL CONSTRAINT FK_ProcAjusteISR_Empleado REFERENCES dbo.CatEmpleado(EmpleadoId),
    EjercicioId         INT NOT NULL CONSTRAINT FK_ProcAjusteISR_Ejercicio REFERENCES dbo.CatEjercicioFiscal(EjercicioId),
    BaseGravadaAnual    DECIMAL(18,4) NOT NULL,
    ISRDeterminado      DECIMAL(18,4) NOT NULL,
    ISRRetenidoEnAnio   DECIMAL(18,4) NOT NULL,
    SubsidioEntregado   DECIMAL(18,4) NOT NULL CONSTRAINT DF_ProcAjusteISR_Sub DEFAULT 0,
    DiferenciaFavorSAT  DECIMAL(18,4) NOT NULL CONSTRAINT DF_ProcAjusteISR_SAT DEFAULT 0,
    DiferenciaFavorTrab DECIMAL(18,4) NOT NULL CONSTRAINT DF_ProcAjusteISR_Trab DEFAULT 0,
    FechaCalculo        DATETIME NOT NULL CONSTRAINT DF_ProcAjusteISR_Fecha DEFAULT GETDATE(),
    Aplicado            BIT NOT NULL CONSTRAINT DF_ProcAjusteISR_Aplicado DEFAULT 0,
    CONSTRAINT UQ_ProcAjusteAnual UNIQUE (EmpleadoId, EjercicioId)
);

CREATE TABLE dbo.DocReciboNomina (
    ReciboId                       INT IDENTITY(1,1) PRIMARY KEY,
    PeriodoId                      INT NOT NULL CONSTRAINT FK_DocRecibo_Periodo REFERENCES dbo.ProcPeriodoNomina(PeriodoId),
    EmpleadoId                     INT NOT NULL CONSTRAINT FK_DocRecibo_Empleado REFERENCES dbo.CatEmpleado(EmpleadoId),
    NumFolioRecibo                 NVARCHAR(20) NULL,
    TipoNomina                     NVARCHAR(1) NULL CONSTRAINT DF_DocRecibo_TipoNomina DEFAULT 'O' CONSTRAINT FK_DocRecibo_TipoNomina REFERENCES dbo.CatSatTipoNomina(Clave),
    TotalPercepciones              DECIMAL(18,2) NOT NULL,
    TotalDeducciones               DECIMAL(18,2) NOT NULL,
    NetoPagar                      DECIMAL(18,2) NOT NULL,
    TotalGravado                   DECIMAL(18,4) NULL,
    TotalExento                    DECIMAL(18,4) NULL,
    AntiguedadSemanas              INT NULL,
    SnapshotFechaInicialPago       DATE NULL,
    SnapshotFechaFinalPago         DATE NULL,
    SnapshotFechaPago              DATE NULL,
    SnapshotDiasPagados            DECIMAL(10,4) NULL,
    SnapshotTipoJornada            NVARCHAR(2) NULL CONSTRAINT FK_DocRecibo_Jornada REFERENCES dbo.CatSatTipoJornada(Clave),
    SnapshotPeriodicidadPago       NVARCHAR(2) NULL CONSTRAINT FK_DocRecibo_Periodicidad REFERENCES dbo.CatSatPeriodicidadPago(Clave),
    SnapshotTipoRegimen            NVARCHAR(2) NULL CONSTRAINT FK_DocRecibo_Regimen REFERENCES dbo.CatSatTipoRegimen(Clave),
    SnapshotTipoContrato           NVARCHAR(2) NULL CONSTRAINT FK_DocRecibo_Contrato REFERENCES dbo.CatSatTipoContrato(Clave),
    SnapshotRegimenFiscalReceptor  NVARCHAR(3) NULL CONSTRAINT FK_DocRecibo_Fiscal REFERENCES dbo.CatSatRegimenFiscal(Clave),
    SnapshotBanco                  NVARCHAR(3) NULL CONSTRAINT FK_DocRecibo_Banco REFERENCES dbo.CatSatBanco(Clave),
    SnapshotCuentaBancaria         NVARCHAR(18) NULL,
    TotalSueldos                   DECIMAL(18,4) NULL,
    TotalSeparacionIndemnizacion   DECIMAL(18,4) NULL,
    TotalJubilacionPensionRetiro   DECIMAL(18,4) NULL,
    TotalOtrosPagos                DECIMAL(18,4) NOT NULL CONSTRAINT DF_DocRecibo_OtrosPagos DEFAULT 0,
    SnapshotSalarioDiario          DECIMAL(18,4) NULL,
    SnapshotSDI                    DECIMAL(18,4) NULL,
    SnapshotSBC                    DECIMAL(18,4) NULL,
    SnapshotPuesto                 NVARCHAR(100) NULL,
    SnapshotDepartamento           NVARCHAR(100) NULL,
    SnapshotTipoContratoDesc       NVARCHAR(500) NULL,
    SnapshotRegimenFiscalDesc      NVARCHAR(500) NULL,
    SnapshotRFCEmisor              NVARCHAR(13) NULL,
    SnapshotNombreEmisor           NVARCHAR(254) NULL,
    SnapshotRegimenFiscalEmisor    NVARCHAR(3) NULL REFERENCES dbo.CatSatRegimenFiscal(Clave),
    SnapshotRFCReceptor            NVARCHAR(13) NULL,
    SnapshotNombreReceptor         NVARCHAR(254) NULL,
    SnapshotCURPReceptor           NVARCHAR(18) NULL,
    SnapshotCodigoPostalReceptor   NVARCHAR(5) NULL REFERENCES dbo.CatSatCodigoPostal(Clave),
    SnapshotClaveEntFed            NVARCHAR(3) NULL,
    SnapshotNumEmpleado            NVARCHAR(15) NULL,
    SnapshotNSS                    NVARCHAR(15) NULL,
    SnapshotFechaIngreso           DATE NULL,
    SnapshotRegistroPatronal       NVARCHAR(20) NULL,
    SnapshotOrigenRecurso          NVARCHAR(2) NULL REFERENCES dbo.CatSatOrigenRecurso(Clave),
    SnapshotMontoRecursoPropio     DECIMAL(18,2) NULL,
    SnapshotSindicalizado          BIT NULL,
    SnapshotRfcPatronOrigen        NVARCHAR(13) NULL,
    FechaCalculo                   DATETIME NOT NULL CONSTRAINT DF_DocRecibo_FechaCalc DEFAULT GETDATE(),
    Estatus                        NVARCHAR(20) NOT NULL CONSTRAINT DF_DocRecibo_Estatus DEFAULT 'CALCULADO',
    Notas                          NVARCHAR(500) NULL,
    CONSTRAINT UQ_DocReciboNomina UNIQUE (PeriodoId, EmpleadoId),
    CONSTRAINT CK_DocRecibo_Estatus CHECK (Estatus IN ('PRERECIBO','CALCULADO','AUTORIZADO','TIMBRADO','CANCELADO')),
    CONSTRAINT CK_DocRecibo_FechasPago CHECK (SnapshotFechaInicialPago IS NULL OR SnapshotFechaInicialPago <= SnapshotFechaFinalPago),
    CONSTRAINT CK_DocRecibo_Importes CHECK (TotalPercepciones >= 0 AND TotalDeducciones >= 0 AND TotalOtrosPagos >= 0),
    CONSTRAINT CK_DocRecibo_Neto CHECK (NetoPagar = TotalPercepciones + TotalOtrosPagos - TotalDeducciones)
);

CREATE TABLE dbo.DocReciboDetalle (
    DetalleId        INT IDENTITY(1,1) PRIMARY KEY,
    ReciboId         INT NOT NULL CONSTRAINT FK_DocReciboDetalle_Recibo REFERENCES dbo.DocReciboNomina(ReciboId) ON DELETE CASCADE,
    TipoConcepto     CHAR(1) NOT NULL,
    ClaveConceptoSAT NVARCHAR(20) NOT NULL,
    Descripcion      NVARCHAR(100) NOT NULL,
    ImporteGravado   DECIMAL(18,2) NOT NULL CONSTRAINT DF_DocReciboDetalle_Gravado DEFAULT 0,
    ImporteExento    DECIMAL(18,2) NOT NULL CONSTRAINT DF_DocReciboDetalle_Exento DEFAULT 0,
    Cantidad         DECIMAL(18,4) NULL,
    EsIncidencia     BIT NOT NULL CONSTRAINT DF_DocReciboDetalle_EsIncidencia DEFAULT 0,
    CONSTRAINT CK_DocReciboDetalle_Tipo CHECK (TipoConcepto IN ('P','D','O')),
    CONSTRAINT FK_DocReciboDetalle_Concepto FOREIGN KEY (ClaveConceptoSAT, TipoConcepto) REFERENCES dbo.CatConcepto(ClaveSAT, TipoConcepto),
    CONSTRAINT CK_DocReciboDetalle_Importes CHECK (ImporteGravado >= 0 AND ImporteExento >= 0 AND (Cantidad IS NULL OR Cantidad >= 0)),
    CONSTRAINT CK_DocReciboDetalle_Descripcion CHECK (LEN(LTRIM(RTRIM(Descripcion))) BETWEEN 1 AND 100 AND Descripcion NOT LIKE N'%|%')
);

CREATE TABLE dbo.DocReciboHorasExtra (
    HorasExtraId  INT IDENTITY PRIMARY KEY,
    DetalleId     INT NOT NULL REFERENCES dbo.DocReciboDetalle(DetalleId),
    Dias          INT NOT NULL,
    TipoHoras     NVARCHAR(2) NOT NULL REFERENCES dbo.CatSatTipoHoras(Clave),
    HorasExtra    INT NOT NULL,
    ImportePagado DECIMAL(18,2) NOT NULL,
    CONSTRAINT CK_DocReciboHorasExtra_Valores CHECK (Dias > 0 AND HorasExtra > 0 AND ImportePagado >= 0)
);

CREATE TABLE dbo.DocReciboIncapacidad (
    IncapacidadReciboId INT IDENTITY PRIMARY KEY,
    ReciboId            INT NOT NULL REFERENCES dbo.DocReciboNomina(ReciboId),
    DiasIncapacidad     INT NOT NULL CHECK (DiasIncapacidad > 0),
    TipoIncapacidad     NVARCHAR(2) NOT NULL REFERENCES dbo.CatSatTipoIncapacidad(Clave),
    ImporteMonetario    DECIMAL(18,2) NULL CHECK (ImporteMonetario >= 0)
);

CREATE TABLE dbo.DocReciboOtroPago (
    DetalleId       INT NOT NULL PRIMARY KEY REFERENCES dbo.DocReciboDetalle(DetalleId),
    SubsidioCausado DECIMAL(18,2) NULL CHECK (SubsidioCausado >= 0),
    SaldoAFavor     DECIMAL(18,2) NULL CHECK (SaldoAFavor > 0),
    Anio            SMALLINT NULL CHECK (Anio BETWEEN 1900 AND 9999),
    RemanenteSalFav DECIMAL(18,2) NULL CHECK (RemanenteSalFav >= 0)
);

CREATE TABLE dbo.DocReciboAccionesTitulos (
    DetalleId         INT NOT NULL PRIMARY KEY REFERENCES dbo.DocReciboDetalle(DetalleId),
    ValorMercado      DECIMAL(24,6) NOT NULL CHECK (ValorMercado > 0),
    PrecioAlOtorgarse DECIMAL(24,6) NOT NULL CHECK (PrecioAlOtorgarse > 0)
);

CREATE TABLE dbo.DocReciboSeparacionIndemnizacion (
    ReciboId            INT NOT NULL PRIMARY KEY REFERENCES dbo.DocReciboNomina(ReciboId),
    TotalPagado         DECIMAL(18,2) NOT NULL CHECK (TotalPagado >= 0),
    NumAniosServicio    INT NOT NULL CHECK (NumAniosServicio >= 0),
    UltimoSueldoMensOrd DECIMAL(18,2) NOT NULL CHECK (UltimoSueldoMensOrd >= 0),
    IngresoAcumulable   DECIMAL(18,2) NOT NULL CHECK (IngresoAcumulable >= 0),
    IngresoNoAcumulable DECIMAL(18,2) NOT NULL CHECK (IngresoNoAcumulable >= 0)
);

CREATE TABLE dbo.DocReciboJubilacionPensionRetiro (
    ReciboId            INT NOT NULL PRIMARY KEY REFERENCES dbo.DocReciboNomina(ReciboId),
    TotalUnaExhibicion  DECIMAL(18,2) NULL CHECK (TotalUnaExhibicion >= 0),
    TotalParcialidad    DECIMAL(18,2) NULL CHECK (TotalParcialidad >= 0),
    MontoDiario         DECIMAL(18,2) NULL CHECK (MontoDiario >= 0),
    IngresoAcumulable   DECIMAL(18,2) NOT NULL CHECK (IngresoAcumulable >= 0),
    IngresoNoAcumulable DECIMAL(18,2) NOT NULL CHECK (IngresoNoAcumulable >= 0),
    CONSTRAINT CK_DocReciboJubilacion_Forma CHECK (
        (TotalUnaExhibicion IS NOT NULL AND TotalParcialidad IS NULL AND MontoDiario IS NULL)
        OR (TotalUnaExhibicion IS NULL AND TotalParcialidad IS NOT NULL AND MontoDiario IS NOT NULL))
);

CREATE TABLE dbo.RelReciboSubContratacion (
    ReciboId         INT NOT NULL REFERENCES dbo.DocReciboNomina(ReciboId),
    RfcLabora        NVARCHAR(13) NOT NULL,
    PorcentajeTiempo DECIMAL(6,3) NOT NULL CHECK (PorcentajeTiempo BETWEEN 0.001 AND 100),
    CONSTRAINT PK_RelReciboSubContratacion PRIMARY KEY (ReciboId, RfcLabora)
);

CREATE TABLE dbo.DocCFDINomina (
    CFDIId                INT IDENTITY(1,1) PRIMARY KEY,
    EmpresaId             INT NOT NULL CONSTRAINT FK_DocCFDI_Empresa REFERENCES dbo.CatEmpresa(EmpresaId),
    ReciboId              INT NOT NULL CONSTRAINT FK_DocCFDI_Recibo REFERENCES dbo.DocReciboNomina(ReciboId),
    Version               NVARCHAR(3)   NOT NULL CONSTRAINT DF_DocCFDI_Version DEFAULT '4.0',
    Serie                 NVARCHAR(25)  NULL,
    Folio                 NVARCHAR(40)  NULL,
    FormaPago             NVARCHAR(3)   NULL,
    MetodoPago            NVARCHAR(3)   NOT NULL CONSTRAINT DF_DocCFDI_Metodo DEFAULT 'PUE' CONSTRAINT FK_DocCFDI_Metodo REFERENCES dbo.CatSatMetodoPago(Clave),
    TipoDeComprobante     NVARCHAR(1)   NOT NULL CONSTRAINT DF_DocCFDI_Tipo DEFAULT 'N' CONSTRAINT FK_DocCFDI_Tipo REFERENCES dbo.CatSatTipoDeComprobante(Clave),
    UsoCFDI               NVARCHAR(4)   NOT NULL CONSTRAINT DF_DocCFDI_Uso DEFAULT 'CN01' CONSTRAINT FK_DocCFDI_Uso REFERENCES dbo.CatSatUsoCFDI(Clave),
    VersionNomina         NVARCHAR(3)   NOT NULL CONSTRAINT DF_DocCFDI_Nomina DEFAULT '1.2',
    Moneda                NVARCHAR(3)   NOT NULL CONSTRAINT DF_DocCFDI_Moneda DEFAULT 'MXN' CONSTRAINT FK_DocCFDI_Moneda REFERENCES dbo.CatSatMoneda(Clave),
    TipoCambio            DECIMAL(10,6) NULL,
    Exportacion           NVARCHAR(2)   NOT NULL CONSTRAINT DF_DocCFDI_Exportacion DEFAULT '01' CONSTRAINT FK_DocCFDI_Exportacion REFERENCES dbo.CatSatExportacion(Clave),
    FechaEmision          DATETIME      NULL,
    LugarExpedicionSnap   NVARCHAR(5)   NULL,
    SubsidioCausado       DECIMAL(18,4) NULL,
    UUID                  UNIQUEIDENTIFIER NULL,
    SelloDigital          NVARCHAR(MAX) NULL,
    SelloSAT              NVARCHAR(MAX) NULL,
    CadenaOriginal        NVARCHAR(MAX) NULL,
    CadenaOriginalSAT     NVARCHAR(MAX) NULL,
    NoCertificadoEmisor   NVARCHAR(20)  NULL,
    NoCertificadoSAT      NVARCHAR(20)  NULL,
    RfcProvCertif         NVARCHAR(13)  NULL,
    FechaTimbrado         DATETIME      NULL,
    XMLTimbrado           NVARCHAR(MAX) NULL,
    RutaPDF               NVARCHAR(500) NULL,
    EstadoCFDI            INT           NOT NULL CONSTRAINT DF_DocCFDI_Estado DEFAULT 1 CONSTRAINT FK_DocCFDI_Estado REFERENCES dbo.CatEstadoCFDI(EstadoCFDIId),
    FechaCancelacion      DATETIME      NULL,
    MotivoCancelacion     INT           NULL CONSTRAINT FK_DocCFDI_MotivoCanc REFERENCES dbo.CatSatMotivoCancelacion(MotivoCancelacionId),
    UUIDSustitucion       UNIQUEIDENTIFIER NULL,
    AcuseCancelacionXML   NVARCHAR(MAX) NULL,
    PACCodigoError        NVARCHAR(10)  NULL,
    PACMensaje            NVARCHAR(500) NULL,
    IntentosTimbrado      SMALLINT      NOT NULL CONSTRAINT DF_DocCFDI_IntentosTimb DEFAULT 0,
    IntentosCancelacion   SMALLINT      NOT NULL CONSTRAINT DF_DocCFDI_IntentosCanc DEFAULT 0,
    UltimoIntentoTimbrado DATETIME      NULL,
    ProximoReintento      DATETIME      NULL,
    BloquearReintentos    BIT           NOT NULL CONSTRAINT DF_DocCFDI_Bloquear DEFAULT 0,
    MotivoBloqueo         NVARCHAR(500) NULL,
    SyncNubeEstatus       NVARCHAR(20)  NOT NULL CONSTRAINT DF_DocCFDI_SyncEstatus DEFAULT 'PENDIENTE',
    SyncNubeFecha         DATETIME      NULL,
    CONSTRAINT CK_DocCFDI_Moneda CHECK (Moneda = 'MXN'),
    CONSTRAINT CK_DocCFDI_TipoCambio CHECK (TipoCambio IS NULL),
    CONSTRAINT CK_DocCFDI_Exportacion CHECK (Exportacion = '01'),
    CONSTRAINT CK_DocCFDI_Version CHECK (Version = '4.0' AND VersionNomina = '1.2'),
    CONSTRAINT CK_DocCFDI_Nomina CHECK (FormaPago IS NULL AND MetodoPago = 'PUE' AND TipoDeComprobante = 'N' AND UsoCFDI = 'CN01'),
    CONSTRAINT CK_DocCFDI_LugarExp CHECK (LugarExpedicionSnap IS NULL OR (LEN(LugarExpedicionSnap)=5 AND LugarExpedicionSnap NOT LIKE '%[^0-9]%')),
    CONSTRAINT CK_DocCFDI_RfcPAC CHECK (RfcProvCertif IS NULL OR LEN(RfcProvCertif) IN (12,13)),
    CONSTRAINT CK_DocCFDI_Intentos CHECK (IntentosTimbrado >= 0 AND IntentosCancelacion >= 0),
    CONSTRAINT CK_DocCFDI_TimbradoCompleto CHECK (EstadoCFDI NOT IN (2,3,4) OR (UUID IS NOT NULL AND FechaTimbrado IS NOT NULL AND XMLTimbrado IS NOT NULL))
);

CREATE TABLE dbo.RelCFDIRelacionado (
    CFDIId          INT NOT NULL REFERENCES dbo.DocCFDINomina(CFDIId),
    TipoRelacion    NVARCHAR(2) NOT NULL REFERENCES dbo.CatSatTipoRelacion(Clave),
    UUIDRelacionado UNIQUEIDENTIFIER NOT NULL,
    CONSTRAINT PK_RelCFDIRelacionado PRIMARY KEY (CFDIId, TipoRelacion, UUIDRelacionado)
);

CREATE TABLE dbo.DocCFDIConcepto (
    CFDIId        INT NOT NULL PRIMARY KEY REFERENCES dbo.DocCFDINomina(CFDIId),
    ClaveProdServ NVARCHAR(8) NOT NULL DEFAULT N'84111505' REFERENCES dbo.CatSatClaveProdServ(Clave),
    Cantidad      DECIMAL(18,6) NOT NULL DEFAULT 1 CHECK (Cantidad = 1),
    ClaveUnidad   NVARCHAR(3) NOT NULL DEFAULT N'ACT' REFERENCES dbo.CatSatClaveUnidad(Clave),
    Descripcion   NVARCHAR(100) NOT NULL DEFAULT N'Pago de nomina',
    ValorUnitario DECIMAL(18,2) NOT NULL,
    Importe       DECIMAL(18,2) NOT NULL,
    Descuento     DECIMAL(18,2) NOT NULL,
    ObjetoImp     NVARCHAR(2) NOT NULL DEFAULT N'01' REFERENCES dbo.CatSatObjetoImp(Clave),
    CONSTRAINT CK_DocCFDIConcepto_Nomina CHECK (ClaveProdServ = N'84111505' AND ClaveUnidad = N'ACT'
        AND ObjetoImp = N'01' AND Importe >= 0 AND ValorUnitario = Importe AND Descuento BETWEEN 0 AND Importe)
);

CREATE TABLE dbo.LogCFDIEvento (
    EventoId       INT IDENTITY(1,1) PRIMARY KEY,
    CFDIId         INT NOT NULL CONSTRAINT FK_LogCFDIEvento_CFDI REFERENCES dbo.DocCFDINomina(CFDIId),
    FechaEvento    DATETIME NOT NULL CONSTRAINT DF_LogCFDIEvento_Fecha DEFAULT GETDATE(),
    TipoEvento     NVARCHAR(30) NOT NULL,
    EstadoAnterior NVARCHAR(20) NULL,
    EstadoNuevo    NVARCHAR(20) NOT NULL,
    Detalle        NVARCHAR(500) NULL,
    Usuario        NVARCHAR(150) NULL CONSTRAINT DF_LogCFDIEvento_Usuario DEFAULT SYSTEM_USER
);

CREATE TABLE dbo.DocDispersionBancaria (
    DispersionId    INT IDENTITY(1,1) PRIMARY KEY,
    EmpresaId       INT NOT NULL CONSTRAINT FK_DocDisp_Empresa REFERENCES dbo.CatEmpresa(EmpresaId),
    PeriodoId       INT NOT NULL CONSTRAINT FK_DocDisp_Periodo REFERENCES dbo.ProcPeriodoNomina(PeriodoId),
    BancoEmisorId   INT NULL CONSTRAINT FK_DocDisp_Banco REFERENCES dbo.CatSatBanco(BancoId),
    FechaGeneracion DATETIME NOT NULL CONSTRAINT DF_DocDisp_Fecha DEFAULT GETDATE(),
    TotalRegistros  INT NOT NULL,
    MontoTotal      DECIMAL(18,2) NOT NULL,
    NombreArchivo   NVARCHAR(200) NULL,
    Estatus         NVARCHAR(20) NOT NULL CONSTRAINT DF_DocDisp_Estatus DEFAULT 'GENERADO',
    CONSTRAINT CK_DocDisp_Estatus CHECK (Estatus IN ('GENERADO','ENVIADO','APLICADO','CANCELADO'))
);

CREATE TABLE dbo.DocDispersionDetalle (
    DispersionDetId INT IDENTITY(1,1) PRIMARY KEY,
    DispersionId    INT NOT NULL CONSTRAINT FK_DocDispDet_Dispersion REFERENCES dbo.DocDispersionBancaria(DispersionId) ON DELETE CASCADE,
    ReciboId        INT NOT NULL CONSTRAINT FK_DocDispDet_Recibo REFERENCES dbo.DocReciboNomina(ReciboId),
    EmpleadoId      INT NOT NULL CONSTRAINT FK_DocDispDet_Empleado REFERENCES dbo.CatEmpleado(EmpleadoId),
    CLABE           CHAR(18) NOT NULL,
    MontoTransferir DECIMAL(18,2) NOT NULL,
    EstatusPago     NVARCHAR(20) NOT NULL CONSTRAINT DF_DocDispDet_Estatus DEFAULT 'PENDIENTE',
    ReferenciaBanco NVARCHAR(50) NULL,
    CONSTRAINT CK_DocDispDet_Estatus CHECK (EstatusPago IN ('PENDIENTE','PAGADO','RECHAZADO'))
);

CREATE TABLE dbo.DocEmpleadoBaja (
    BajaId        INT IDENTITY(1,1) PRIMARY KEY,
    EmpleadoId    INT NOT NULL CONSTRAINT FK_DocBaja_Empleado REFERENCES dbo.CatEmpleado(EmpleadoId),
    FechaBaja     DATE NOT NULL,
    TipoBaja      NVARCHAR(30) NOT NULL,
    Observaciones NVARCHAR(500) NULL,
    FechaRegistro DATETIME NOT NULL CONSTRAINT DF_DocBaja_FechaReg DEFAULT GETDATE(),
    CONSTRAINT CK_DocBaja_Tipo CHECK (TipoBaja IN ('VOLUNTARIA','JUSTIFICADA','INJUSTIFICADA','DEFUNCION','PENSION','RESCISION_PATRON'))
);

CREATE TABLE dbo.DocFiniquito (
    FiniquitoId  INT IDENTITY(1,1) PRIMARY KEY,
    BajaId       INT NOT NULL CONSTRAINT FK_DocFiniquito_Baja REFERENCES dbo.DocEmpleadoBaja(BajaId),
    EmpleadoId   INT NOT NULL CONSTRAINT FK_DocFiniquito_Empleado REFERENCES dbo.CatEmpleado(EmpleadoId),
    FechaCalculo DATETIME NOT NULL CONSTRAINT DF_DocFiniquito_Fecha DEFAULT GETDATE(),
    TotalBruto   DECIMAL(18,4) NOT NULL,
    ISRFiniquito DECIMAL(18,4) NOT NULL CONSTRAINT DF_DocFiniquito_ISR DEFAULT 0,
    TotalNeto    DECIMAL(18,4) NOT NULL,
    Estatus      NVARCHAR(20) NOT NULL CONSTRAINT DF_DocFiniquito_Estatus DEFAULT 'CALCULADO',
    CONSTRAINT CK_DocFiniquito_Estatus CHECK (Estatus IN ('CALCULADO','REVISADO','PAGADO'))
);

CREATE TABLE dbo.DocFiniquitoDetalle (
    DetalleFinId    INT IDENTITY(1,1) PRIMARY KEY,
    FiniquitoId     INT NOT NULL CONSTRAINT FK_DocFinDet_Finiquito REFERENCES dbo.DocFiniquito(FiniquitoId) ON DELETE CASCADE,
    Concepto        NVARCHAR(150) NOT NULL,
    DiasBase        DECIMAL(10,4) NULL,
    SalarioBase     DECIMAL(18,4) NULL,
    ImporteBruto    DECIMAL(18,4) NOT NULL,
    ImporteExento   DECIMAL(18,4) NOT NULL CONSTRAINT DF_DocFinDet_Exento DEFAULT 0,
    ImporteGravado  DECIMAL(18,4) NOT NULL CONSTRAINT DF_DocFinDet_Gravado DEFAULT 0,
    CONSTRAINT CK_DocFinDet_Cuadre CHECK (ImporteBruto >= 0 AND ImporteExento >= 0 AND ImporteGravado >= 0 AND ImporteBruto = ImporteExento + ImporteGravado)
);

CREATE TABLE dbo.LogCalculo (
    BitacoraId INT IDENTITY(1,1) PRIMARY KEY,
    PeriodoId  INT NULL CONSTRAINT FK_LogCalculo_Periodo REFERENCES dbo.ProcPeriodoNomina(PeriodoId),
    EmpleadoId INT NULL CONSTRAINT FK_LogCalculo_Empleado REFERENCES dbo.CatEmpleado(EmpleadoId),
    FechaHora  DATETIME NOT NULL CONSTRAINT DF_LogCalculo_Fecha DEFAULT GETDATE(),
    Tipo       NVARCHAR(30) NOT NULL,
    Mensaje    NVARCHAR(MAX) NOT NULL,
    Usuario    NVARCHAR(150) NOT NULL CONSTRAINT DF_LogCalculo_Usuario DEFAULT SYSTEM_USER
);
GO

-- ==============================================================================
-- [BLOQUE-06] ÍNDICES DE RENDIMIENTO Y SINÓNIMOS DE COMPATIBILIDAD
-- ==============================================================================
PRINT '[06/09] Creando índices de rendimiento y sinónimos...';
GO

CREATE UNIQUE INDEX UX_HistEmpresaCSD_UnoActivo ON dbo.HistEmpresaCSD(EmpresaId) WHERE Activo = 1;
CREATE INDEX IX_CatDepartamento_Empresa ON dbo.CatDepartamento(EmpresaId) INCLUDE (Clave, Descripcion, Activo);
CREATE INDEX IX_CatPuesto_Empresa ON dbo.CatPuesto(EmpresaId) INCLUDE (Clave, Descripcion, Activo);
CREATE INDEX IX_CatEmpleado_Estatus ON dbo.CatEmpleado(EmpresaId, Estatus) INCLUDE (NumeroEmpleado, FechaIngreso, TurnoId);
CREATE UNIQUE INDEX UX_CatEBC_UnaActiva ON dbo.CatEmpleadoBancoCuenta(EmpleadoId) WHERE Activa = 1;
CREATE UNIQUE INDEX UX_DocContrato_UnoActivo ON dbo.DocContratoEmpleado(EmpleadoId) WHERE Activo = 1;
CREATE INDEX IX_DocContrato_Busqueda ON dbo.DocContratoEmpleado(EmpleadoId, FechaInicio, FechaFin) INCLUDE (TipoJornadaId, PeriodicidadPagoId, SalarioBaseCotizacion, DiasLaboradosSemana) WHERE Activo = 1;
CREATE UNIQUE INDEX UX_CatDiaFestivo_Ley ON dbo.CatDiaFestivo(Fecha) WHERE EmpresaId IS NULL;
CREATE UNIQUE INDEX UX_CatDiaFestivo_Empresa ON dbo.CatDiaFestivo(EmpresaId, Fecha) WHERE EmpresaId IS NOT NULL;
CREATE INDEX IX_ProcPeriodo_Busqueda ON dbo.ProcPeriodoNomina(EmpresaId, Estatus, FechaInicio, FechaFin) INCLUDE (EjercicioId, PeriodicidadPagoId, NumeroPeriodo);
CREATE INDEX IX_ProcIncidencias_PeriodoEmp ON dbo.ProcIncidencias(IdPeriodo, IdEmpleado, IdConceptoSAT, FechaIncidencia) INCLUDE (CantidadOValor, ImporteCalculado, Estatus) WHERE Estatus = 'ACTIVA';
CREATE INDEX IX_RelParametroCalculo_Resolucion ON dbo.RelParametroCalculo(Nombre, Activo, EmpresaId, PeriodoId, EmpleadoId) INCLUDE (Valor);
CREATE UNIQUE INDEX UX_RelEmpConcExcl_Perm ON dbo.RelEmpleadoConceptoExcluido(EmpleadoId, ConceptoId) WHERE PeriodoId IS NULL;
CREATE UNIQUE INDEX UX_RelEmpConcExcl_Periodo ON dbo.RelEmpleadoConceptoExcluido(EmpleadoId, ConceptoId, PeriodoId) WHERE PeriodoId IS NOT NULL;
CREATE INDEX IX_DocRecibo_PeriodoEstatus ON dbo.DocReciboNomina(PeriodoId, Estatus) INCLUDE (EmpleadoId, TotalPercepciones, TotalDeducciones, NetoPagar);
CREATE INDEX IX_DocReciboDetalle_ReciboConcepto ON dbo.DocReciboDetalle(ReciboId, TipoConcepto, ClaveConceptoSAT) INCLUDE (ImporteGravado, ImporteExento);
CREATE UNIQUE INDEX UX_DocCFDI_UUID ON dbo.DocCFDINomina(UUID) WHERE UUID IS NOT NULL;
CREATE UNIQUE INDEX UX_DocCFDI_SerieFolio ON dbo.DocCFDINomina(EmpresaId, Serie, Folio) WHERE Serie IS NOT NULL AND Folio IS NOT NULL;
CREATE INDEX IX_DocCFDI_PendientesTimbrado ON dbo.DocCFDINomina(ReciboId, EstadoCFDI, ProximoReintento) WHERE EstadoCFDI IN (1, 5) AND BloquearReintentos = 0;
CREATE INDEX IX_CatTablaISR_Rango ON dbo.CatTablaISR(EjercicioId, LimiteInferior, LimiteSuperior) INCLUDE (CuotaFija, TasaExcedente, Renglon);
CREATE INDEX IX_CatTablaISRAnual_Rango ON dbo.CatTablaISRAnual(EjercicioId, LimiteInferior, LimiteSuperior) INCLUDE (CuotaFija, TasaExcedente, Renglon);
CREATE INDEX IX_CatTablaSubsidio_Rango ON dbo.CatTablaSubsidioEmpleo(EjercicioId, HastaIngreso) INCLUDE (MontoSubsidio, PermiteEntrega);
CREATE INDEX IX_ProcCreditoInfonavit_EmpActivo ON dbo.ProcCreditoInfonavit(EmpleadoId, Activo, Estatus) INCLUDE (TipoDescuento, MontoDescuento, SaldoPendiente, ValorDescuento);
CREATE INDEX IX_ProcCreditoFonacot_EmpActivo ON dbo.ProcCreditoFonacot(EmpleadoId, Activo, SaldoActual) INCLUDE (DescuentoPeriodo);
CREATE INDEX IX_ProcPrestamo_EmpActivo ON dbo.ProcPrestamo(EmpleadoId, Estatus) INCLUDE (DescuentoPorPeriodo, SaldoRestante);
CREATE INDEX IX_LogSistema_FechaNivel ON dbo.LogSistema(FechaHora, Nivel);
GO

CREATE SYNONYM dbo.CatPeriodicidadPago FOR dbo.CatSatPeriodicidadPago;
CREATE SYNONYM dbo.CatTipoContrato FOR dbo.CatSatTipoContrato;
CREATE SYNONYM dbo.CatTipoRegimen FOR dbo.CatSatTipoRegimen;
CREATE SYNONYM dbo.CatMotivoCancelacion FOR dbo.CatSatMotivoCancelacion;
CREATE SYNONYM dbo.CatOrigenRecurso FOR dbo.CatSatOrigenRecurso;
CREATE SYNONYM dbo.CatTipoNomina FOR dbo.CatSatTipoNomina;
CREATE SYNONYM dbo.CatTipoHoras FOR dbo.CatSatTipoHoras;
CREATE SYNONYM dbo.CatBanco FOR dbo.CatSatBanco;
CREATE SYNONYM dbo.CatTipoPercepcion FOR dbo.CatSatTipoPercepcion;
CREATE SYNONYM dbo.CatTipoDeduccion FOR dbo.CatSatTipoDeduccion;
CREATE SYNONYM dbo.CatTipoOtroPago FOR dbo.CatSatTipoOtroPago;
CREATE SYNONYM dbo.CatMetodoPago FOR dbo.CatSatFormaPago;
CREATE SYNONYM dbo.DocCFDIEvento FOR dbo.LogCFDIEvento;
CREATE SYNONYM dbo.LogSesionUsuario FOR dbo.ProcSesionUsuario;
CREATE SYNONYM dbo.LogRecuperacionContrasena FOR dbo.ProcRecuperacionContrasena;
GO

-- Semilla base de periodicidades SAT (incluyendo '99' - Otra Periodicidad)
MERGE dbo.CatSatPeriodicidadPago AS TARGET
USING (VALUES
    (1,  N'01', N'Diario',            '2017-01-01', NULL, 1),
    (2,  N'02', N'Semanal',           '2017-01-01', NULL, 1),
    (3,  N'03', N'Catorcenal',        '2017-01-01', NULL, 1),
    (4,  N'04', N'Quincenal',         '2017-01-01', NULL, 1),
    (5,  N'05', N'Mensual',           '2017-01-01', NULL, 1),
    (6,  N'06', N'Bimestral',         '2017-01-01', NULL, 1),
    (7,  N'07', N'Unidad obra',       '2017-01-01', NULL, 1),
    (8,  N'08', N'Comisión',          '2017-01-01', NULL, 1),
    (9,  N'09', N'Precio alzado',     '2017-01-01', NULL, 1),
    (10, N'10', N'Decenal',           '2017-01-01', NULL, 1),
    (99, N'99', N'Otra Periodicidad', '2017-01-01', NULL, 1)
) AS SOURCE (Id, Clave, Descripcion, FechaIni, FechaFin, Activo)
ON TARGET.PeriodicidadPagoId = SOURCE.Id
WHEN MATCHED THEN
    UPDATE SET Clave = SOURCE.Clave, Descripcion = SOURCE.Descripcion, Activo = SOURCE.Activo
WHEN NOT MATCHED THEN
    INSERT (PeriodicidadPagoId, Clave, Descripcion, FechaInicioVigencia, FechaFinVigencia, Activo)
    VALUES (SOURCE.Id, SOURCE.Clave, SOURCE.Descripcion, SOURCE.FechaIni, SOURCE.FechaFin, SOURCE.Activo);
GO

-- ==============================================================================
-- [BLOQUE-07] FUNCIONES DE CONSULTA (UMA, SALARIO MÍNIMO Y VACACIONES DE LEY)
-- ==============================================================================
PRINT '[07/09] Creando funciones de consulta...';
GO

CREATE OR ALTER FUNCTION dbo.fn_ObtenerUMADiariaFecha (@Fecha DATE) RETURNS DECIMAL(12,4) AS
BEGIN
    DECLARE @Valor DECIMAL(12,4);
    SELECT TOP (1) @Valor = ValorDiario FROM dbo.CatUMA WHERE @Fecha BETWEEN VigenciaDesde AND VigenciaHasta ORDER BY VigenciaDesde DESC;
    RETURN @Valor;
END
GO

CREATE OR ALTER FUNCTION dbo.fn_ObtenerSMGDiario (@Anio INT, @Zona NVARCHAR(10)) RETURNS DECIMAL(12,4) AS
BEGIN
    DECLARE @v DECIMAL(12,4);
    SELECT TOP 1 @v = ValorDiario FROM dbo.CatSalarioMinimo WHERE Anio = @Anio AND Zona = @Zona ORDER BY Anio DESC;
    RETURN @v;
END
GO

CREATE OR ALTER FUNCTION dbo.fn_ObtenerSMGDiarioFecha (@Fecha DATE, @Zona NVARCHAR(10)) RETURNS DECIMAL(12,4) AS
BEGIN
    DECLARE @Valor DECIMAL(12,4);
    SELECT TOP (1) @Valor = ValorDiario FROM dbo.CatSalarioMinimo WHERE @Fecha BETWEEN VigenciaDesde AND VigenciaHasta AND Zona = @Zona ORDER BY VigenciaDesde DESC;
    RETURN @Valor;
END
GO

CREATE OR ALTER FUNCTION dbo.fn_DiasVacaciones (@AniosAntiguedad INT) RETURNS DECIMAL(6,2) AS
BEGIN
    IF @AniosAntiguedad IS NULL OR @AniosAntiguedad < 1 RETURN 0.00;
    DECLARE @d DECIMAL(6,2);
    SELECT TOP (1) @d = CAST(DiasVacaciones AS DECIMAL(6,2))
    FROM dbo.CatTablaVacaciones
    WHERE @AniosAntiguedad BETWEEN AniosServicioDesde AND AniosServicioHasta;

    DECLARE @Minimo DECIMAL(6,2) = CASE
        WHEN @AniosAntiguedad = 1 THEN 12.00
        WHEN @AniosAntiguedad = 2 THEN 14.00
        WHEN @AniosAntiguedad = 3 THEN 16.00
        WHEN @AniosAntiguedad = 4 THEN 18.00
        WHEN @AniosAntiguedad = 5 THEN 20.00
        WHEN @AniosAntiguedad BETWEEN 6 AND 10 THEN 22.00
        WHEN @AniosAntiguedad BETWEEN 11 AND 15 THEN 24.00
        WHEN @AniosAntiguedad BETWEEN 16 AND 20 THEN 26.00
        WHEN @AniosAntiguedad BETWEEN 21 AND 25 THEN 28.00
        WHEN @AniosAntiguedad BETWEEN 26 AND 30 THEN 30.00
        ELSE 32.00
    END;
    RETURN CASE WHEN ISNULL(@d, 0) > @Minimo THEN @d ELSE @Minimo END;
END
GO

CREATE OR ALTER FUNCTION dbo.fn_Auth_HashContrasena (@Contrasena NVARCHAR(256), @Salt VARBINARY(32)) RETURNS VARBINARY(64) AS
BEGIN
    RETURN HASHBYTES('SHA2_512', CONVERT(VARBINARY(MAX), ISNULL(@Contrasena, N'')) + ISNULL(@Salt, 0x));
END
GO

CREATE OR ALTER FUNCTION dbo.fn_Auth_HashToken (@TokenPlano NVARCHAR(128)) RETURNS VARBINARY(64) AS
BEGIN
    RETURN HASHBYTES('SHA2_512', CONVERT(VARBINARY(MAX), ISNULL(@TokenPlano, N'')));
END
GO

CREATE OR ALTER FUNCTION dbo.fn_AniosCumplidos (@FechaIngreso DATE, @FechaCorte DATE) RETURNS INT AS
BEGIN
    IF @FechaIngreso IS NULL OR @FechaCorte IS NULL OR @FechaCorte < @FechaIngreso RETURN 0;
    RETURN DATEDIFF(YEAR, @FechaIngreso, @FechaCorte) - CASE WHEN DATEADD(YEAR, DATEDIFF(YEAR, @FechaIngreso, @FechaCorte), @FechaIngreso) > @FechaCorte THEN 1 ELSE 0 END;
END
GO

CREATE OR ALTER FUNCTION dbo.fn_ObtenerPoliticaActiva (@EmpresaId INT, @FechaRef DATE = NULL) RETURNS INT AS
BEGIN
    IF @FechaRef IS NULL SET @FechaRef = CAST(GETDATE() AS DATE);
    DECLARE @Pol INT;
    SELECT TOP 1 @Pol = PoliticaId FROM dbo.CatPoliticaEmpresarial
    WHERE EmpresaId = @EmpresaId AND Activa = 1 AND FechaInicioVigencia <= @FechaRef AND (FechaFinVigencia IS NULL OR FechaFinVigencia >= @FechaRef)
    ORDER BY FechaInicioVigencia DESC;
    RETURN ISNULL(@Pol, 0);
END
GO

CREATE OR ALTER FUNCTION dbo.fn_ObtenerDiasSemanaEmpleado (@EmpleadoId INT, @PeriodoId INT) RETURNS TINYINT AS
BEGIN
    RETURN COALESCE(
        (SELECT p.DiasSemana FROM dbo.ProcDiasSemanaPeriodo p WHERE p.PeriodoId = @PeriodoId AND p.EmpleadoId = @EmpleadoId),
        (SELECT TOP (1) COALESCE(c.DiasLaboradosSemana, r.DiasSemana)
           FROM dbo.DocContratoEmpleado c
           LEFT JOIN dbo.CatReglaTipoJornada r ON r.TipoJornadaId = c.TipoJornadaId
          WHERE c.EmpleadoId = @EmpleadoId AND c.Activo = 1 ORDER BY c.FechaInicio DESC));
END
GO

CREATE OR ALTER FUNCTION dbo.fn_ResolverParametro (@Nombre NVARCHAR(60), @EmpresaId INT, @PeriodoId INT, @EmpleadoId INT) RETURNS DECIMAL(18,6) AS
BEGIN
    RETURN (
        SELECT TOP (1) Valor FROM dbo.RelParametroCalculo
        WHERE Nombre = @Nombre AND Activo = 1
          AND (EmpleadoId = @EmpleadoId OR EmpleadoId IS NULL)
          AND (PeriodoId  = @PeriodoId  OR PeriodoId  IS NULL)
          AND (EmpresaId  = @EmpresaId  OR EmpresaId  IS NULL)
        ORDER BY CASE WHEN EmpleadoId IS NOT NULL THEN 0 ELSE 1 END,
                 CASE WHEN PeriodoId  IS NOT NULL THEN 0 ELSE 1 END,
                 CASE WHEN EmpresaId  IS NOT NULL THEN 0 ELSE 1 END);
END
GO

-- ==============================================================================
-- [BLOQUE-08] TRIGGERS DE INTEGRIDAD
-- ==============================================================================
PRINT '[08/09] Creando triggers de integridad...';
GO

CREATE OR ALTER TRIGGER dbo.trg_CatConcepto_MapeoSAT ON dbo.CatConcepto AFTER INSERT, UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1 FROM inserted i
        LEFT JOIN dbo.CatSatTipoPercepcion p ON p.TipoPercepcionId = i.TipoPercepcionId
        LEFT JOIN dbo.CatSatTipoDeduccion d ON d.TipoDeduccionId = i.TipoDeduccionId
        LEFT JOIN dbo.CatSatTipoOtroPago o ON o.TipoOtroPagoId = i.TipoOtroPagoId
        WHERE (i.TipoConcepto = 'P' AND i.ClaveSAT <> p.Clave)
           OR (i.TipoConcepto = 'D' AND i.ClaveSAT <> d.Clave)
           OR (i.TipoConcepto = 'O' AND i.ClaveSAT <> o.Clave))
        THROW 51020, 'Clave y referencia SAT no corresponden al mismo concepto.', 1;
END
GO

CREATE OR ALTER TRIGGER dbo.trg_ProcIncidencias_Integridad ON dbo.ProcIncidencias AFTER INSERT, UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1 FROM inserted i
        JOIN dbo.CatEmpleado e ON e.EmpleadoId = i.IdEmpleado
        JOIN dbo.ProcPeriodoNomina p ON p.PeriodoId = i.IdPeriodo
        JOIN dbo.CatConcepto c ON c.ConceptoId = i.IdConceptoSAT
        WHERE e.EmpresaId <> p.EmpresaId
           OR (i.FechaIncidencia IS NOT NULL AND i.FechaIncidencia NOT BETWEEN p.FechaInicio AND p.FechaFin)
           OR (c.TipoConcepto = 'I' AND i.FechaIncidencia IS NULL)
           OR (i.Estatus = 'ACTIVA' AND c.Activo = 0))
        THROW 51020, 'Incidencia con empresa, fecha o concepto inconsistente.', 1;
END
GO

CREATE OR ALTER TRIGGER dbo.trg_DocReciboDetalle_Inmutable ON dbo.DocReciboDetalle AFTER INSERT, UPDATE, DELETE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM (SELECT ReciboId FROM inserted UNION SELECT ReciboId FROM deleted) x
               JOIN dbo.DocReciboNomina r ON r.ReciboId = x.ReciboId
               WHERE r.Estatus IN ('TIMBRADO','CANCELADO'))
        THROW 51020, 'No se puede modificar el detalle de un recibo timbrado o cancelado.', 1;
END
GO

CREATE OR ALTER TRIGGER dbo.trg_DocCFDINomina_ValidarCSD ON dbo.DocCFDINomina AFTER INSERT, UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1 FROM inserted i JOIN dbo.DocReciboNomina r ON r.ReciboId = i.ReciboId
        JOIN dbo.ProcPeriodoNomina p ON p.PeriodoId = r.PeriodoId
        WHERE i.FechaTimbrado IS NOT NULL AND (
            i.FechaEmision IS NULL OR i.NoCertificadoEmisor IS NULL
            OR NOT EXISTS (SELECT 1 FROM dbo.HistEmpresaCSD c
                           WHERE c.EmpresaId = p.EmpresaId AND c.NoCertificado = i.NoCertificadoEmisor
                             AND CAST(i.FechaEmision AS DATE) BETWEEN c.VigenciaDesde AND c.VigenciaHasta)))
        THROW 51021, 'El certificado emisor no corresponde a la empresa o no estaba vigente al emitir.', 1;
END
GO

-- ==============================================================================
-- [BLOQUE-09] STORED PROCEDURES OPERATIVOS (OPTIMIZADOS Y SEGUROS)
-- ==============================================================================
PRINT '[09/09] Creando procedimientos almacenados...';
GO

CREATE OR ALTER PROCEDURE dbo.sp_EvaluarFormula
    @Expresion    NVARCHAR(1000),
    @SD           DECIMAL(18,4) = 0, @SDI DECIMAL(18,4) = 0, @SBC DECIMAL(18,4) = 0,
    @DIAS         DECIMAL(18,4) = 0, @HORAS DECIMAL(18,4) = 0, @UMA DECIMAL(18,4) = 0,
    @SMG          DECIMAL(18,4) = 0, @SALARIO_HORA DECIMAL(18,4) = 0,
    @PORCENTAJE   DECIMAL(18,6) = 0, @FACTOR DECIMAL(18,6) = 0, @TOPE_UMA DECIMAL(18,6) = 0,
    @Resultado    DECIMAL(18,4) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @ExprLimpia NVARCHAR(1000) = LTRIM(RTRIM(@Expresion));
    IF @ExprLimpia IS NULL OR LEN(@ExprLimpia) = 0
        THROW 51050, 'La expresión de la fórmula está vacía.', 1;
    IF @ExprLimpia LIKE N'%[^A-Za-z0-9_@. +()/*-]%' COLLATE Latin1_General_100_BIN2
        THROW 51051, 'La expresión de la fórmula contiene caracteres no permitidos.', 1;
    IF @ExprLimpia LIKE N'%[;''"]%' COLLATE Latin1_General_100_BIN2
        OR @ExprLimpia LIKE N'%--%'
        OR @ExprLimpia LIKE N'%/\*%'
        OR @ExprLimpia LIKE N'%\*/%'
        THROW 51051, 'La expresión de la fórmula contiene secuencias no permitidas.', 1;

    DECLARE @Idx INT = 1, @Nivel INT = 0, @Ch NCHAR(1);
    WHILE @Idx <= LEN(@ExprLimpia)
    BEGIN
        SET @Ch = SUBSTRING(@ExprLimpia, @Idx, 1);
        IF @Ch = N'(' SET @Nivel += 1;
        ELSE IF @Ch = N')'
        BEGIN
            SET @Nivel -= 1;
            IF @Nivel < 0 THROW 51052, 'Paréntesis desbalanceados en la expresión de la fórmula.', 1;
        END
        SET @Idx += 1;
    END
    IF @Nivel <> 0 THROW 51052, 'Paréntesis desbalanceados en la expresión de la fórmula.', 1;

    DECLARE @sql NVARCHAR(MAX) = N'SET @Resultado = (' + @ExprLimpia + N');';
    EXEC sys.sp_executesql @sql,
        N'@SD DECIMAL(18,4), @SDI DECIMAL(18,4), @SBC DECIMAL(18,4), @DIAS DECIMAL(18,4), @HORAS DECIMAL(18,4),
          @UMA DECIMAL(18,4), @SMG DECIMAL(18,4), @SALARIO_HORA DECIMAL(18,4), @PORCENTAJE DECIMAL(18,6),
          @FACTOR DECIMAL(18,6), @TOPE_UMA DECIMAL(18,6), @Resultado DECIMAL(18,4) OUTPUT',
        @SD=@SD, @SDI=@SDI, @SBC=@SBC, @DIAS=@DIAS, @HORAS=@HORAS, @UMA=@UMA, @SMG=@SMG,
        @SALARIO_HORA=@SALARIO_HORA, @PORCENTAJE=@PORCENTAJE, @FACTOR=@FACTOR, @TOPE_UMA=@TOPE_UMA,
        @Resultado=@Resultado OUTPUT;
    SET @Resultado = ROUND(ISNULL(@Resultado, 0), 4);
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_AutorizarPeriodo
    @PeriodoId INT, @UsuarioId INT = NULL, @Comentario NVARCHAR(300) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        UPDATE dbo.ProcPeriodoNomina WITH (UPDLOCK)
           SET Estatus = 'AUTORIZADO'
         WHERE PeriodoId = @PeriodoId AND Estatus = 'CALCULADO';

        IF @@ROWCOUNT <> 1
            THROW 51013, 'El periodo no está CALCULADO.', 1;

        UPDATE dbo.DocReciboNomina
           SET Estatus = 'AUTORIZADO'
         WHERE PeriodoId = @PeriodoId AND Estatus = 'CALCULADO';

        INSERT INTO dbo.LogCalculo(PeriodoId, Tipo, Mensaje)
        VALUES (@PeriodoId, N'NOMINA', CONCAT(N'Autorizado por ', ISNULL(CAST(@UsuarioId AS NVARCHAR(20)), N'SISTEMA'), N'. ', ISNULL(@Comentario, N'')));
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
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

        INSERT INTO dbo.LogCalculo (PeriodoId, Tipo, Mensaje) VALUES (@PeriodoId, 'NOMINA', 'Período cerrado, créditos amortizados y CFDI pendientes registrados; sin timbrado.');
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_ActualizarSaldosVacacionesAniversario
    @EmpleadoId INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @FechaIngreso DATE = (SELECT FechaIngreso FROM dbo.CatEmpleado WHERE EmpleadoId = @EmpleadoId);
    IF @FechaIngreso IS NULL RETURN;

    DECLARE @Hoy DATE = CAST(GETDATE() AS DATE);
    DECLARE @AniosCumplidos INT = DATEDIFF(YEAR, @FechaIngreso, @Hoy)
        - CASE WHEN DATEADD(YEAR, DATEDIFF(YEAR, @FechaIngreso, @Hoy), @FechaIngreso) > @Hoy THEN 1 ELSE 0 END;

    IF @AniosCumplidos < 1 RETURN;

    DECLARE @Anio INT = 1;
    WHILE @Anio <= @AniosCumplidos
    BEGIN
        DECLARE @DiasLey DECIMAL(5,2) = dbo.fn_DiasVacaciones(@Anio);
        DECLARE @FechaAniv DATE = DATEADD(YEAR, @Anio, @FechaIngreso);
        DECLARE @FechaExp  DATE = DATEADD(MONTH, 18, @FechaAniv);

        IF NOT EXISTS (
            SELECT 1
            FROM dbo.ProcVacacionesSaldo
            WHERE EmpleadoId = @EmpleadoId AND AnioAniversario = @Anio
        )
        BEGIN
            INSERT INTO dbo.ProcVacacionesSaldo (
                EmpleadoId, AnioAniversario, FechaAniversario, DiasDevengados, DiasConsumidos, FechaExpiracion, Activo
            )
            VALUES (@EmpleadoId, @Anio, @FechaAniv, @DiasLey, 0.00, @FechaExp, 1);
        END

        SET @Anio += 1;
    END
END
GO

-- ==============================================================================
-- Sección 2: procedimientos almacenados que invoca la aplicación de escritorio
-- (autenticación, roles, correo, bitácora, días festivos, incidencias fijas, reversa y tarifas).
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
    -- Política de seguridad configurada en CatParametrosSistema (por omisión 5 intentos y 480 minutos)
    DECLARE @MaxIntentos INT = ISNULL((SELECT TOP (1) SeguridadMaxIntentos FROM dbo.CatParametrosSistema ORDER BY IdParametro), 5),
            @MinutosSesion INT = ISNULL((SELECT TOP (1) SeguridadMinutosSesion FROM dbo.CatParametrosSistema ORDER BY IdParametro), 480);
    IF @MaxIntentos < 1 SET @MaxIntentos = 5;
    IF @MinutosSesion < 1 SET @MinutosSesion = 480;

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
            Bloqueado = CASE WHEN IntentosFallidos + 1 >= @MaxIntentos THEN 1 ELSE 0 END
        WHERE UsuarioId = @UsuarioId;

        INSERT INTO dbo.LogAuth (UsuarioId, Evento, Exitoso, Detalle, IpOrigen, UserAgent)
        VALUES (@UsuarioId, 'LOGIN_FALLIDO', 0, 'Contraseña incorrecta.', @IpOrigen, @UserAgent);

        IF @Intentos >= @MaxIntentos
        BEGIN
            INSERT INTO dbo.LogAuth (UsuarioId, Evento, Exitoso, Detalle, IpOrigen, UserAgent)
            VALUES (@UsuarioId, 'CUENTA_BLOQUEADA', 0, CONCAT('Bloqueo automático tras ', @MaxIntentos, ' intentos fallidos.'), @IpOrigen, @UserAgent);
            RAISERROR('Credenciales inválidas. El usuario quedó bloqueado tras %d intentos fallidos; solicite al administrador que lo desbloquee.', 16, 1, @MaxIntentos); RETURN;
        END
        IF @Intentos >= @MaxIntentos - 2
        BEGIN
            DECLARE @Restantes INT = @MaxIntentos - @Intentos;
            RAISERROR('Credenciales inválidas. Le quedan %d intento(s) antes de que el usuario se bloquee.', 16, 1, @Restantes); RETURN;
        END
        RAISERROR('Credenciales inválidas.', 16, 1); RETURN;
    END

    -- Éxito
    UPDATE dbo.CatUsuario SET IntentosFallidos = 0, UltimoAccesoUtc = SYSUTCDATETIME() WHERE UsuarioId = @UsuarioId;
    SET @TokenSesion = CONVERT(NVARCHAR(36), NEWID()) + '-' + CONVERT(NVARCHAR(36), NEWID());
    DECLARE @TokenHash VARBINARY(64) = dbo.fn_Auth_HashToken(@TokenSesion);

    INSERT INTO dbo.ProcSesionUsuario (UsuarioId, TokenHash, ExpiraUtc, IpOrigen, UserAgent)
    VALUES (@UsuarioId, @TokenHash, DATEADD(MINUTE, @MinutosSesion, SYSUTCDATETIME()), @IpOrigen, @UserAgent);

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
    SELECT r.IdEmpleado, r.CantidadOValor, r.Observaciones,
           CASE WHEN contrato.TipoRegimenId=6 THEN COALESCE(contrato.RemuneracionDiaria, d.SalarioDiario, 0)
                ELSE ISNULL(d.SalarioDiario, 0) END AS SalarioDiario,
           c.ConceptoId, c.ClaveSAT, c.TipoConcepto, c.Descripcion, c.EsGravado,
           c.FormaCalculo, c.FactorMultiplicador, c.EsIncidencia, c.EsBase, c.Activo
    FROM dbo.RelEmpleadoIncidencia r
    JOIN dbo.CatConcepto c ON c.ConceptoId = r.IdConceptoSAT
    JOIN dbo.CatEmpleado e ON e.EmpleadoId = r.IdEmpleado
    LEFT JOIN dbo.CatEmpleadoDatosIMSS d ON d.EmpleadoId = e.EmpleadoId
    OUTER APPLY (SELECT TOP 1 ec.TipoRegimenId, ec.RemuneracionDiaria FROM dbo.DocContratoEmpleado ec
                 WHERE ec.EmpleadoId=e.EmpleadoId AND ec.Activo=1 ORDER BY ec.FechaInicio DESC, ec.EmpleadoContratoId DESC) contrato
    JOIN dbo.ProcPeriodoNomina p ON p.PeriodoId = @PeriodoId
    WHERE r.Activo = 1 AND r.EsPermanente = 1 AND c.Activo = 1 AND c.EsIncidencia = 1 AND e.Estatus = 'ACTIVO'
      AND e.EmpresaId = p.EmpresaId AND e.FechaIngreso <= p.FechaFin
      AND (d.EmpleadoId IS NOT NULL OR (contrato.TipoRegimenId=6 AND contrato.RemuneracionDiaria>0))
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

-- ==============================================================================
-- Sección 3: SEMILLAS SAT 2026, CONCEPTOS BASE Y CATÁLOGOS COMPLEMENTARIOS
-- Esta sección deja los conceptos sin marcar como capturables; la sección 4 es la que los habilita como incidencia.
-- ==============================================================================
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

PRINT ' [1/2] GARANTIZANDO PAÍS, UNIDADES Y CATÁLOGOS OFICIALES SAT 2026...';
GO

BEGIN TRANSACTION;

-- 1.0 País base requerido por FK_CatSatEstado_Pais
MERGE dbo.CatSatPais AS Target
USING (VALUES
    (N'MEX', N'México', N'[0-9]{5}', '2017-01-01', 1)
) AS Source (Clave, Descripcion, FormatoCodigoPostal, FechaInicioVigencia, Activo)
ON Target.Clave = Source.Clave
WHEN NOT MATCHED THEN
    INSERT (Clave, Descripcion, FormatoCodigoPostal, FechaInicioVigencia, Activo)
    VALUES (Source.Clave, Source.Descripcion, Source.FormatoCodigoPostal, Source.FechaInicioVigencia, Source.Activo);

-- 1.1 Unidades SAT Base
MERGE dbo.CatSatClaveUnidad AS Target
USING (VALUES
    (N'ACT', N'Actividad', N'Unidad genérica para conceptos monetarios, bonos, comisiones y retenciones.', '2017-01-01'),
    (N'DAY', N'Día', N'Unidad de tiempo medida en días (sueldo, faltas, vacaciones, incapacidades).', '2017-01-01'),
    (N'HUR', N'Hora', N'Unidad de tiempo medida en horas (horas extra dobles/triples, retardos).', '2017-01-01'),
    (N'E48', N'Unidad de servicio', N'Unidad de servicio administrativo o operativo.', '2017-01-01')
) AS Source (Clave, Nombre, Descripcion, FechaInicioVigencia)
ON Target.Clave = Source.Clave
WHEN MATCHED THEN
    UPDATE SET Nombre = Source.Nombre, Descripcion = Source.Descripcion, Activo = 1
WHEN NOT MATCHED THEN
    INSERT (Clave, Nombre, Descripcion, FechaInicioVigencia, Activo)
    VALUES (Source.Clave, Source.Nombre, Source.Descripcion, Source.FechaInicioVigencia, 1);

-- 1.2 Régimen Fiscal (PK explícita RegimenFiscalId)
MERGE dbo.CatSatRegimenFiscal AS Target
USING (VALUES
    (601, N'601', N'General de Ley Personas Morales', 0, 1, '2017-01-01'),
    (603, N'603', N'Personas Morales con Fines no Lucrativos', 0, 1, '2017-01-01'),
    (605, N'605', N'Sueldos y Salarios e Ingresos Asimilados a Salarios', 1, 0, '2017-01-01'),
    (606, N'606', N'Arrendamiento', 1, 0, '2017-01-01'),
    (607, N'607', N'Régimen de Enajenación o Adquisición de Bienes', 1, 0, '2017-01-01'),
    (608, N'608', N'Demás ingresos', 1, 0, '2017-01-01'),
    (610, N'610', N'Residentes en el Extranjero sin Establecimiento Permanente en México', 1, 1, '2017-01-01'),
    (611, N'611', N'Ingresos por Dividendos (socios y accionistas)', 1, 0, '2017-01-01'),
    (612, N'612', N'Personas Físicas con Actividades Empresariales y Profesionales', 1, 0, '2017-01-01'),
    (614, N'614', N'Ingresos por intereses', 1, 0, '2017-01-01'),
    (615, N'615', N'Régimen de los ingresos por obtención de premios', 1, 0, '2017-01-01'),
    (616, N'616', N'Sin obligaciones fiscales', 1, 0, '2017-01-01'),
    (620, N'620', N'Sociedades Cooperativas de Producción que optan por diferir sus ingresos', 0, 1, '2017-01-01'),
    (621, N'621', N'Incorporación Fiscal', 1, 0, '2017-01-01'),
    (622, N'622', N'Actividades Agrícolas, Ganaderas, Silvícolas y Pesqueras', 1, 1, '2017-01-01'),
    (623, N'623', N'Opcional para Grupos de Sociedades', 0, 1, '2017-01-01'),
    (624, N'624', N'Coordinados', 0, 1, '2017-01-01'),
    (625, N'625', N'Régimen de las Actividades Empresariales con ingresos a través de Plataformas Tecnológicas', 1, 0, '2020-06-01'),
    (626, N'626', N'Régimen Simplificado de Confianza', 1, 1, '2022-01-01')
) AS Source (Id, Clave, Descripcion, AplicaPersonaFisica, AplicaPersonaMoral, FechaInicioVigencia)
ON Target.Clave = Source.Clave
WHEN MATCHED THEN
    UPDATE SET Descripcion = Source.Descripcion, AplicaPersonaFisica = Source.AplicaPersonaFisica, AplicaPersonaMoral = Source.AplicaPersonaMoral, Activo = 1
WHEN NOT MATCHED THEN
    INSERT (RegimenFiscalId, Clave, Descripcion, AplicaPersonaFisica, AplicaPersonaMoral, FechaInicioVigencia, Activo)
    VALUES (Source.Id, Source.Clave, Source.Descripcion, Source.AplicaPersonaFisica, Source.AplicaPersonaMoral, Source.FechaInicioVigencia, 1);

-- 1.3 Tipo de Nómina
MERGE dbo.CatSatTipoNomina AS Target
USING (VALUES
    (1, N'O', N'Nómina ordinaria', '2017-01-01'),
    (2, N'E', N'Nómina extraordinaria', '2017-01-01')
) AS Source (Id, Clave, Descripcion, FechaInicioVigencia)
ON Target.Clave = Source.Clave
WHEN MATCHED THEN
    UPDATE SET Descripcion = Source.Descripcion, Activo = 1
WHEN NOT MATCHED THEN
    INSERT (TipoNominaId, Clave, Descripcion, FechaInicioVigencia, Activo)
    VALUES (Source.Id, Source.Clave, Source.Descripcion, Source.FechaInicioVigencia, 1);

-- 1.4 Tipo de Jornada
MERGE dbo.CatSatTipoJornada AS Target
USING (VALUES
    (1,  N'01', N'Diurna', '2017-01-01'),
    (2,  N'02', N'Nocturna', '2017-01-01'),
    (3,  N'03', N'Mixta', '2017-01-01'),
    (4,  N'04', N'Por hora', '2017-01-01'),
    (5,  N'05', N'Reducida', '2017-01-01'),
    (6,  N'06', N'Continuada', '2017-01-01'),
    (7,  N'07', N'Partida', '2017-01-01'),
    (8,  N'08', N'Por turnos', '2017-01-01'),
    (99, N'99', N'Otra Jornada', '2017-01-01')
) AS Source (Id, Clave, Descripcion, FechaInicioVigencia)
ON Target.Clave = Source.Clave
WHEN MATCHED THEN
    UPDATE SET Descripcion = Source.Descripcion, Activo = 1
WHEN NOT MATCHED THEN
    INSERT (TipoJornadaId, Clave, Descripcion, FechaInicioVigencia, Activo)
    VALUES (Source.Id, Source.Clave, Source.Descripcion, Source.FechaInicioVigencia, 1);

-- 1.5 Tipo de Contrato y Tipo de Régimen (necesarios para DocContratoEmpleado)
MERGE dbo.CatSatTipoContrato AS Target
USING (VALUES
    (1,  N'01', N'Contrato de trabajo por tiempo indeterminado', '2017-01-01'),
    (2,  N'02', N'Contrato de trabajo para obra determinada', '2017-01-01'),
    (3,  N'03', N'Contrato de trabajo por tiempo determinado', '2017-01-01'),
    (4,  N'04', N'Contrato de trabajo por temporada', '2017-01-01'),
    (5,  N'05', N'Contrato de trabajo sujeto a prueba', '2017-01-01'),
    (6,  N'06', N'Contrato de trabajo con capacitación inicial', '2017-01-01'),
    (7,  N'07', N'Modalidad de contratación por pago de hora laborada', '2017-01-01'),
    (8,  N'08', N'Modalidad de trabajo por comisión laboral', '2017-01-01'),
    (9,  N'09', N'Modalidades de contratación donde no existe relación de trabajo', '2017-01-01'),
    (10, N'10', N'Jubilación, pensión, retiro.', '2017-01-01'),
    (99, N'99', N'Otro contrato', '2017-01-01')
) AS Source (Id, Clave, Descripcion, FechaInicioVigencia)
ON Target.Clave = Source.Clave
WHEN MATCHED THEN
    UPDATE SET Descripcion = Source.Descripcion, Activo = 1
WHEN NOT MATCHED THEN
    INSERT (TipoContratoId, Clave, Descripcion, FechaInicioVigencia, Activo)
    VALUES (Source.Id, Source.Clave, Source.Descripcion, Source.FechaInicioVigencia, 1);

MERGE dbo.CatSatTipoRegimen AS Target
USING (VALUES
    (2,  N'02', N'Sueldos (Incluye ingresos señalados en la fracción I del artículo 94 de LISR)', '2017-01-01'),
    (3,  N'03', N'Jubilados', '2017-01-01'),
    (4,  N'04', N'Pensionados', '2017-01-01'),
    (5,  N'05', N'Asimilados Miembros Sociedades Cooperativas Produccion', '2017-01-01'),
    (6,  N'06', N'Asimilados Integrantes Sociedades Asociaciones Civiles', '2017-01-01'),
    (7,  N'07', N'Asimilados Miembros consejos', '2017-01-01'),
    (8,  N'08', N'Asimilados comisionistas', '2017-01-01'),
    (9,  N'09', N'Asimilados Honorarios', '2017-01-01'),
    (10, N'10', N'Asimilados acciones', '2017-01-01'),
    (11, N'11', N'Asimilados otros', '2017-01-01'),
    (12, N'12', N'Jubilados o Pensionados', '2017-03-27'),
    (13, N'13', N'Indemnización o Separación', '2018-10-15'),
    (99, N'99', N'Otro Regimen', '2017-01-01')
) AS Source (Id, Clave, Descripcion, FechaInicioVigencia)
ON Target.Clave = Source.Clave
WHEN MATCHED THEN
    UPDATE SET Descripcion = Source.Descripcion, Activo = 1
WHEN NOT MATCHED THEN
    INSERT (TipoRegimenId, Clave, Descripcion, FechaInicioVigencia, Activo)
    VALUES (Source.Id, Source.Clave, Source.Descripcion, Source.FechaInicioVigencia, 1);

-- 1.6 Tipo de Percepción (PK explícita TipoPercepcionId)
MERGE dbo.CatSatTipoPercepcion AS Target
USING (VALUES
    (1,  N'001', N'Sueldos, Salarios Rayas y Jornales'),
    (2,  N'002', N'Gratificación Anual (Aguinaldo)'),
    (3,  N'003', N'Participación de los Trabajadores en las Utilidades PTU'),
    (4,  N'004', N'Reembolso de Gastos Médicos Dentales y Hospitalarios'),
    (5,  N'005', N'Fondo de Ahorro'),
    (6,  N'006', N'Caja de ahorro'),
    (9,  N'009', N'Contribuciones a Cargo del Trabajador Pagadas por el Patrón'),
    (10, N'010', N'Premios por puntualidad'),
    (11, N'011', N'Prima de Seguro de vida'),
    (12, N'012', N'Seguro de Gastos Médicos Mayores'),
    (13, N'013', N'Cuotas Sindicales Pagadas por el Patrón'),
    (14, N'014', N'Subsidios por incapacidad'),
    (15, N'015', N'Becas para trabajadores y/o hijos'),
    (19, N'019', N'Horas extra'),
    (20, N'020', N'Prima dominical'),
    (21, N'021', N'Prima vacacional'),
    (22, N'022', N'Prima por antigüedad'),
    (23, N'023', N'Pagos por separación'),
    (24, N'024', N'Seguro de retiro'),
    (25, N'025', N'Indemnizaciones'),
    (26, N'026', N'Reembolso por funeral'),
    (27, N'027', N'Cuotas de seguridad social pagadas por el patrón'),
    (28, N'028', N'Comisiones'),
    (29, N'029', N'Vales de despensa'),
    (30, N'030', N'Vales de restaurante'),
    (31, N'031', N'Vales de gasolina'),
    (32, N'032', N'Vales de ropa'),
    (33, N'033', N'Ayuda para renta'),
    (34, N'034', N'Ayuda para artículos escolares'),
    (35, N'035', N'Ayuda para anteojos'),
    (36, N'036', N'Ayuda para transporte'),
    (37, N'037', N'Ayuda para gastos de funeral'),
    (38, N'038', N'Otros ingresos por salarios'),
    (39, N'039', N'Jubilaciones, pensiones o haberes de retiro'),
    (44, N'044', N'Jubilaciones, pensiones o haberes de retiro en parcialidades'),
    (45, N'045', N'Ingresos en acciones o títulos valor que representan bienes'),
    (46, N'046', N'Ingresos asimilados a salarios'),
    (47, N'047', N'Alimentación diferentes a los establecidos en el Art 94 último párrafo LISR'),
    (48, N'048', N'Habitación'),
    (49, N'049', N'Premios por asistencia'),
    (50, N'050', N'Viáticos'),
    (51, N'051', N'Pagos por gratificaciones, primas, compensaciones, recompensas u otros a extrabajadores derivados de jubilación en parcialidades'),
    (52, N'052', N'Pagos que se realicen a extrabajadores que obtengan una jubilación en parcialidades derivados de la ejecución de resoluciones judicial o de un laudo'),
    (53, N'053', N'Pagos que se realicen a extrabajadores que obtengan una jubilación en una sola exhibición derivados de la ejecución de resoluciones judicial o de un laudo'),
    (54, N'054', N'Días de descanso laborados'),
    (55, N'055', N'Días festivos laborados')
) AS Source (Id, Clave, Descripcion)
ON Target.Clave = Source.Clave
WHEN MATCHED THEN
    UPDATE SET Descripcion = Source.Descripcion, Activo = 1
WHEN NOT MATCHED THEN
    INSERT (TipoPercepcionId, Clave, Descripcion, FechaInicioVigencia, Activo)
    VALUES (Source.Id, Source.Clave, Source.Descripcion, '2026-01-01', 1);

-- 1.7 Tipo de Deducción (PK explícita TipoDeduccionId)
MERGE dbo.CatSatTipoDeduccion AS Target
USING (VALUES
    (1,   N'001', N'Seguridad social'),
    (2,   N'002', N'ISR'),
    (3,   N'003', N'Aportaciones a retiro, cesantía en edad avanzada y vejez'),
    (4,   N'004', N'Otros'),
    (5,   N'005', N'Aportaciones a Fondo de vivienda'),
    (6,   N'006', N'Descuento por incapacidad'),
    (7,   N'007', N'Pensión alimenticia'),
    (8,   N'008', N'Renta'),
    (9,   N'009', N'Préstamos provenientes del Fondo Nacional de la Vivienda para los Trabajadores'),
    (10,  N'010', N'Pago por crédito de vivienda'),
    (11,  N'011', N'Pago de abonos INFONACOT'),
    (12,  N'012', N'Anticipo de salarios'),
    (13,  N'013', N'Pagos hechos con exceso al trabajador'),
    (14,  N'014', N'Errores'),
    (15,  N'015', N'Pérdidas'),
    (16,  N'016', N'Averías'),
    (17,  N'017', N'Adquisición de artículos producidos por la empresa o establecimiento'),
    (18,  N'018', N'Cuotas para la constitución y fomento de sociedades cooperativas y de cajas de ahorro'),
    (19,  N'019', N'Cuotas sindicales'),
    (20,  N'020', N'Ausencia (Ausentismo)'),
    (21,  N'021', N'Cuotas obrero patronales'),
    (22,  N'022', N'Impuestos Locales'),
    (23,  N'023', N'Aportaciones voluntarias'),
    (101, N'101', N'ISR Retenido de ejercicio anterior'),
    (107, N'107', N'Ajuste al Subsidio Causado')
) AS Source (Id, Clave, Descripcion)
ON Target.Clave = Source.Clave
WHEN MATCHED THEN
    UPDATE SET Descripcion = Source.Descripcion, Activo = 1
WHEN NOT MATCHED THEN
    INSERT (TipoDeduccionId, Clave, Descripcion, FechaInicioVigencia, Activo)
    VALUES (Source.Id, Source.Clave, Source.Descripcion, '2026-01-01', 1);

-- 1.8 Tipo de Otro Pago (PK explícita TipoOtroPagoId)
MERGE dbo.CatSatTipoOtroPago AS Target
USING (VALUES
    (1, N'001', N'Reintegro de ISR pagado en exceso (siempre que no haya sido enterado al SAT)'),
    (2, N'002', N'Subsidio para el empleo (efectivamente entregado al trabajador)'),
    (3, N'003', N'Viáticos (entregados al trabajador)'),
    (4, N'004', N'Aplicación de saldo a favor por compensación anual'),
    (5, N'005', N'Reintegro de ISR retenido en exceso de ejercicio anterior (siempre que no haya sido enterado al SAT)'),
    (6, N'006', N'Alimentos en bienes (Servicios de comedor y comida) Art 94 último párrafo LISR'),
    (7, N'007', N'ISR ajustado por subsidio'),
    (8, N'008', N'Subsidio efectivamente entregado que no correspondía (Aplica sólo cuando haya ajuste al cierre de mes en relación con el Apéndice 7 de la guía de llenado de nómina)'),
    (9, N'009', N'Reembolso de descuentos efectuados para el crédito de vivienda')
) AS Source (Id, Clave, Descripcion)
ON Target.Clave = Source.Clave
WHEN MATCHED THEN
    UPDATE SET Descripcion = Source.Descripcion, Activo = 1
WHEN NOT MATCHED THEN
    INSERT (TipoOtroPagoId, Clave, Descripcion, FechaInicioVigencia, Activo)
    VALUES (Source.Id, Source.Clave, Source.Descripcion, '2026-01-01', 1);

-- 1.9 Tipo de Incapacidad (PK explícita TipoIncapacidadId)
MERGE dbo.CatSatTipoIncapacidad AS Target
USING (VALUES
    (1, N'01', N'Riesgo de trabajo'),
    (2, N'02', N'Enfermedad en general'),
    (3, N'03', N'Maternidad'),
    (4, N'04', N'Licencia por cuidados médicos de hijos diagnosticados con cáncer')
) AS Source (Id, Clave, Descripcion)
ON Target.Clave = Source.Clave
WHEN MATCHED THEN
    UPDATE SET Descripcion = Source.Descripcion, Activo = 1
WHEN NOT MATCHED THEN
    INSERT (TipoIncapacidadId, Clave, Descripcion, FechaInicioVigencia, Activo)
    VALUES (Source.Id, Source.Clave, Source.Descripcion, '2026-01-01', 1);

-- 1.10 Estados de la República (con FechaInicioVigencia)
MERGE dbo.CatSatEstado AS Target
USING (VALUES
    (N'AGU', N'MEX', N'Aguascalientes'), (N'BCN', N'MEX', N'Baja California'),
    (N'BCS', N'MEX', N'Baja California Sur'), (N'CAM', N'MEX', N'Campeche'),
    (N'CHP', N'MEX', N'Chiapas'), (N'CHH', N'MEX', N'Chihuahua'),
    (N'COA', N'MEX', N'Coahuila'), (N'COL', N'MEX', N'Colima'),
    (N'CMX', N'MEX', N'Ciudad de México'), (N'DUR', N'MEX', N'Durango'),
    (N'GUA', N'MEX', N'Guanajuato'), (N'GRO', N'MEX', N'Guerrero'),
    (N'HID', N'MEX', N'Hidalgo'), (N'JAL', N'MEX', N'Jalisco'),
    (N'MEX', N'MEX', N'Estado de México'), (N'MIC', N'MEX', N'Michoacán'),
    (N'MOR', N'MEX', N'Morelos'), (N'NAY', N'MEX', N'Nayarit'),
    (N'NLE', N'MEX', N'Nuevo León'), (N'OAX', N'MEX', N'Oaxaca'),
    (N'PUE', N'MEX', N'Puebla'), (N'QUE', N'MEX', N'Querétaro'),
    (N'ROO', N'MEX', N'Quintana Roo'), (N'SLP', N'MEX', N'San Luis Potosí'),
    (N'SIN', N'MEX', N'Sinaloa'), (N'SON', N'MEX', N'Sonora'),
    (N'TAB', N'MEX', N'Tabasco'), (N'TAM', N'MEX', N'Tamaulipas'),
    (N'TLA', N'MEX', N'Tlaxcala'), (N'VER', N'MEX', N'Veracruz'),
    (N'YUC', N'MEX', N'Yucatán'), (N'ZAC', N'MEX', N'Zacatecas')
) AS Source (Clave, ClavePais, Descripcion)
ON Target.Clave = Source.Clave AND Target.ClavePais = Source.ClavePais
WHEN MATCHED THEN
    UPDATE SET Descripcion = Source.Descripcion, Activo = 1
WHEN NOT MATCHED THEN
    INSERT (Clave, ClavePais, Descripcion, FechaInicioVigencia, Activo)
    VALUES (Source.Clave, Source.ClavePais, Source.Descripcion, '2017-01-01', 1);

-- 1.11 Códigos Postales base requeridos por CatEmpresa y CatEmpleadoDatosFiscales
MERGE dbo.CatSatCodigoPostal AS Target
USING (VALUES
    (N'78000', N'SLP', N'MEX', 0, '2017-01-01'),
    (N'79560', N'SLP', N'MEX', 0, '2017-01-01')
) AS Source (Clave, ClaveEstado, ClavePais, EstimuloFranjaFronteriza, FechaInicioVigencia)
ON Target.Clave = Source.Clave
WHEN NOT MATCHED THEN
    INSERT (Clave, ClaveEstado, ClavePais, EstimuloFranjaFronteriza, FechaInicioVigencia, Activo)
    VALUES (Source.Clave, Source.ClaveEstado, Source.ClavePais, Source.EstimuloFranjaFronteriza, Source.FechaInicioVigencia, 1);

-- 1.12 Origen Recurso, Riesgo de Puesto, Estado CFDI, Tipo Horas y Catálogos CFDI Base
MERGE dbo.CatSatOrigenRecurso AS Target
USING (VALUES
    (1, N'IP', N'Ingresos propios', '2017-01-01'),
    (2, N'IF', N'Ingresos federales', '2017-01-01'),
    (3, N'IM', N'Ingresos mixtos', '2017-01-01')
) AS Source (Id, Clave, Descripcion, FechaInicioVigencia)
ON Target.Clave = Source.Clave
WHEN NOT MATCHED THEN
    INSERT (OrigenRecursoId, Clave, Descripcion, FechaInicioVigencia, Activo)
    VALUES (Source.Id, Source.Clave, Source.Descripcion, Source.FechaInicioVigencia, 1);

MERGE dbo.CatSatRiesgoPuesto AS Target
USING (VALUES
    (1, N'1', N'Clase I', '2017-01-01'),
    (2, N'2', N'Clase II', '2017-01-01'),
    (3, N'3', N'Clase III', '2017-01-01'),
    (4, N'4', N'Clase IV', '2017-01-01'),
    (5, N'5', N'Clase V', '2017-01-01')
) AS Source (Id, Clave, Descripcion, FechaInicioVigencia)
ON Target.Clave = Source.Clave
WHEN NOT MATCHED THEN
    INSERT (RiesgoPuestoId, Clave, Descripcion, FechaInicioVigencia, Activo)
    VALUES (Source.Id, Source.Clave, Source.Descripcion, Source.FechaInicioVigencia, 1);

MERGE dbo.CatEstadoCFDI AS Target
USING (VALUES
    (1, N'PENDIENTE',  N'Pendiente de timbrar'),
    (2, N'TIMBRADO',   N'Timbrado vigente ante SAT'),
    (3, N'CANCELADO',  N'Cancelado ante SAT'),
    (4, N'EN_PROCESO', N'En proceso de cancelación'),
    (5, N'ERROR',      N'Error de timbrado PAC')
) AS Source (Id, Clave, Descripcion)
ON Target.EstadoCFDIId = Source.Id
WHEN MATCHED THEN
    UPDATE SET Clave = Source.Clave, Descripcion = Source.Descripcion, Activo = 1
WHEN NOT MATCHED THEN
    INSERT (EstadoCFDIId, Clave, Descripcion, Activo)
    VALUES (Source.Id, Source.Clave, Source.Descripcion, 1);

MERGE dbo.CatSatTipoHoras AS Target
USING (VALUES
    (1, N'01', N'Dobles', '2017-01-01'),
    (2, N'02', N'Triples', '2017-01-01'),
    (3, N'03', N'Simples', '2017-01-01')
) AS Source (Id, Clave, Descripcion, FechaInicioVigencia)
ON Target.Clave = Source.Clave
WHEN NOT MATCHED THEN
    INSERT (TipoHorasId, Clave, Descripcion, FechaInicioVigencia, Activo)
    VALUES (Source.Id, Source.Clave, Source.Descripcion, Source.FechaInicioVigencia, 1);

MERGE dbo.CatSatMetodoPago AS Target
USING (VALUES (N'PUE', N'Pago en una sola exhibición', '2017-01-01')) AS Source (Clave, Descripcion, FechaInicioVigencia)
ON Target.Clave = Source.Clave
WHEN NOT MATCHED THEN
    INSERT (Clave, Descripcion, FechaInicioVigencia, Activo) VALUES (Source.Clave, Source.Descripcion, Source.FechaInicioVigencia, 1);

MERGE dbo.CatSatTipoDeComprobante AS Target
USING (VALUES (N'N', N'Nómina', '2017-01-01')) AS Source (Clave, Descripcion, FechaInicioVigencia)
ON Target.Clave = Source.Clave
WHEN NOT MATCHED THEN
    INSERT (Clave, Descripcion, FechaInicioVigencia, Activo) VALUES (Source.Clave, Source.Descripcion, Source.FechaInicioVigencia, 1);

MERGE dbo.CatSatUsoCFDI AS Target
USING (VALUES (N'CN01', N'Nómina', 1, 0, '2022-01-01')) AS Source (Clave, Descripcion, PF, PM, FechaInicioVigencia)
ON Target.Clave = Source.Clave
WHEN NOT MATCHED THEN
    INSERT (Clave, Descripcion, AplicaPersonaFisica, AplicaPersonaMoral, FechaInicioVigencia, Activo)
    VALUES (Source.Clave, Source.Descripcion, Source.PF, Source.PM, Source.FechaInicioVigencia, 1);

MERGE dbo.CatSatMoneda AS Target
USING (VALUES (N'MXN', N'Peso Mexicano', 2, '2017-01-01')) AS Source (Clave, Descripcion, Decimales, FechaInicioVigencia)
ON Target.Clave = Source.Clave
WHEN NOT MATCHED THEN
    INSERT (Clave, Descripcion, Decimales, FechaInicioVigencia, Activo)
    VALUES (Source.Clave, Source.Descripcion, Source.Decimales, Source.FechaInicioVigencia, 1);

MERGE dbo.CatSatExportacion AS Target
USING (VALUES (N'01', N'No aplica', '2022-01-01')) AS Source (Clave, Descripcion, FechaInicioVigencia)
ON Target.Clave = Source.Clave
WHEN NOT MATCHED THEN
    INSERT (Clave, Descripcion, FechaInicioVigencia, Activo) VALUES (Source.Clave, Source.Descripcion, Source.FechaInicioVigencia, 1);

COMMIT TRANSACTION;
GO

-- ==============================================================================
-- BLOQUE 2: CATÁLOGO MAESTRO DE CONCEPTOS BASE Y OPERATIVOS (dbo.CatConcepto)
-- Cumple 100% CK_CatConcepto_Legal, CK_CatConcepto_CatCoherente y CK_CatConcepto_Incidencia
-- ==============================================================================
PRINT ' [2/2] POBLANDO CATÁLOGO MAESTRO DE CONCEPTOS (dbo.CatConcepto)...';
GO

BEGIN TRANSACTION;

MERGE dbo.CatConcepto AS Target
USING (VALUES
    -- Percepciones (TipoConcepto = 'P') -> EsIncidencia = 0 para cumplir CK_CatConcepto_Incidencia / trg_CatConcepto_MapeoSAT
    (N'001', 'P', N'Sueldo Ordinario y Séptimo Día',        1, N'DIAS',          1.0000, 0, 1, 0, N'DAY'),
    (N'002', 'P', N'Gratificación Anual (Aguinaldo)',       1, N'DIAS',          1.0000, 0, 0, 0, N'DAY'),
    (N'003', 'P', N'PTU (Participación de Utilidades)',     1, N'MONTO_FIJO',    1.0000, 0, 0, 0, N'ACT'),
    (N'010', 'P', N'Premio por Puntualidad',                1, N'PORCENTAJE_SD', 0.1000, 0, 0, 0, N'ACT'),
    (N'019', 'P', N'Horas Extra (Dobles / Triples)',        1, N'HORAS',         2.0000, 0, 0, 0, N'HUR'),
    (N'020', 'P', N'Prima Dominical (25%)',                 1, N'DIAS',          0.2500, 0, 0, 0, N'DAY'),
    (N'021', 'P', N'Prima Vacacional (25%)',                1, N'DIAS',          0.2500, 0, 0, 0, N'DAY'),
    (N'022', 'P', N'Prima de Antigüedad',                   1, N'DIAS',          1.0000, 0, 0, 0, N'DAY'),
    (N'023', 'P', N'Pagos por Separación (20 días/año)',    1, N'DIAS',          1.0000, 0, 0, 0, N'DAY'),
    (N'025', 'P', N'Indemnizaciones Constitucionales',      1, N'DIAS',          1.0000, 0, 0, 0, N'DAY'),
    (N'028', 'P', N'Comisiones sobre Ventas',               1, N'MONTO_FIJO',    1.0000, 0, 0, 0, N'ACT'),
    (N'029', 'P', N'Vales de Despensa',                     0, N'MONTO_FIJO',    1.0000, 0, 0, 0, N'ACT'),
    (N'038', 'P', N'Otros Ingresos por Salarios / Bonos',   1, N'MONTO_FIJO',    1.0000, 0, 0, 0, N'ACT'),
    (N'049', 'P', N'Premio por Asistencia',                 1, N'PORCENTAJE_SD', 0.1000, 0, 0, 0, N'ACT'),
    (N'054', 'P', N'Días de Descanso Laborados',            1, N'DIAS',          2.0000, 0, 0, 0, N'DAY'),
    (N'055', 'P', N'Días Festivos Oficiales Laborados',     1, N'DIAS',          2.0000, 0, 0, 0, N'DAY'),

    -- Deducciones (TipoConcepto = 'D') -> DisminuyeDias = 0 para cumplir CK_CatConcepto_DisminuyeDias
    (N'001', 'D', N'Cuotas Obreras IMSS',                   0, N'MONTO_FIJO',    1.0000, 0, 1, 0, N'ACT'),
    (N'002', 'D', N'ISR Retenido del Periodo',              0, N'MONTO_FIJO',    1.0000, 0, 1, 0, N'ACT'),
    (N'004', 'D', N'Otros Descuentos / Préstamo Interno',   0, N'MONTO_FIJO',    1.0000, 0, 0, 0, N'ACT'),
    (N'006', 'D', N'Descuento por Incapacidad IMSS',        0, N'DIAS',          1.0000, 0, 0, 0, N'DAY'),
    (N'007', 'D', N'Pensión Alimenticia',                   0, N'MONTO_FIJO',    1.0000, 0, 0, 0, N'ACT'),
    (N'010', 'D', N'Pago por Crédito de Vivienda INFONAVIT',0, N'MONTO_FIJO',    1.0000, 0, 0, 0, N'ACT'),
    (N'011', 'D', N'Pago de Abonos Crédito FONACOT',        0, N'MONTO_FIJO',    1.0000, 0, 0, 0, N'ACT'),
    (N'012', 'D', N'Anticipo de Salarios',                  0, N'MONTO_FIJO',    1.0000, 0, 0, 0, N'ACT'),
    (N'020', 'D', N'Descuento por Ausentismo / Faltas',     0, N'DIAS',          1.0000, 0, 0, 0, N'DAY'),
    (N'107', 'D', N'Ajuste al Subsidio Causado',            0, N'MONTO_FIJO',    1.0000, 0, 0, 0, N'ACT'),

    -- Otros Pagos (TipoConcepto = 'O')
    (N'001', 'O', N'Reintegro de ISR Pagado en Exceso',     0, N'MONTO_FIJO',    1.0000, 0, 0, 0, N'ACT'),
    (N'002', 'O', N'Subsidio para el Empleo Entregado',     0, N'MONTO_FIJO',    1.0000, 0, 1, 0, N'ACT'),
    (N'007', 'O', N'ISR Ajustado por Subsidio',             0, N'MONTO_FIJO',    1.0000, 0, 0, 0, N'ACT'),
    (N'008', 'O', N'Subsidio Entregado que no Correspondía',0, N'MONTO_FIJO',    1.0000, 0, 0, 0, N'ACT'),

    -- Incidencias Operativas (TipoConcepto = 'I') -> EsIncidencia = 0 y EsBase = 0 para cumplir CK_CatConcepto_Legal
    (N'019', 'I', N'Incidencia de Horas Extra',             1, N'HORAS',         2.0000, 0, 0, 0, N'HUR'),
    (N'020', 'I', N'Incidencia de Falta / Retardo',         0, N'DIAS',          1.0000, 0, 0, 1, N'DAY'),
    (N'006', 'I', N'Incidencia de Incapacidad Médica',      0, N'DIAS',          1.0000, 0, 0, 1, N'DAY'),
    (N'021', 'I', N'Incidencia de Vacaciones Disfrutadas',  1, N'DIAS',          1.0000, 0, 0, 0, N'DAY')
) AS Source (
    ClaveSAT, TipoConcepto, Descripcion, EsGravado, FormaCalculo,
    FactorMultiplicador, EsIncidencia, EsBase, DisminuyeDias, ClaveUnidadSAT
)
ON Target.ClaveSAT = Source.ClaveSAT AND Target.TipoConcepto = Source.TipoConcepto
WHEN MATCHED THEN
    UPDATE SET
        Descripcion = Source.Descripcion,
        EsGravado = Source.EsGravado,
        FormaCalculo = Source.FormaCalculo,
        FactorMultiplicador = Source.FactorMultiplicador,
        EsIncidencia = Source.EsIncidencia,
        EsBase = Source.EsBase,
        DisminuyeDias = Source.DisminuyeDias,
        ClaveUnidadSAT = Source.ClaveUnidadSAT,
        TipoPercepcionId = CASE WHEN Source.TipoConcepto = 'P' THEN (SELECT TipoPercepcionId FROM dbo.CatSatTipoPercepcion WHERE Clave = Source.ClaveSAT) ELSE NULL END,
        TipoDeduccionId  = CASE WHEN Source.TipoConcepto = 'D' THEN (SELECT TipoDeduccionId  FROM dbo.CatSatTipoDeduccion  WHERE Clave = Source.ClaveSAT) ELSE NULL END,
        TipoOtroPagoId   = CASE WHEN Source.TipoConcepto = 'O' THEN (SELECT TipoOtroPagoId   FROM dbo.CatSatTipoOtroPago   WHERE Clave = Source.ClaveSAT) ELSE NULL END,
        Activo = 1
WHEN NOT MATCHED THEN
    INSERT (
        ClaveSAT, TipoConcepto, Descripcion, EsGravado, FormaCalculo,
        FactorMultiplicador, EsIncidencia, EsBase, DisminuyeDias, ClaveUnidadSAT,
        TipoPercepcionId, TipoDeduccionId, TipoOtroPagoId, Activo
    )
    VALUES (
        Source.ClaveSAT, Source.TipoConcepto, Source.Descripcion, Source.EsGravado, Source.FormaCalculo,
        Source.FactorMultiplicador, Source.EsIncidencia, Source.EsBase, Source.DisminuyeDias, Source.ClaveUnidadSAT,
        CASE WHEN Source.TipoConcepto = 'P' THEN (SELECT TipoPercepcionId FROM dbo.CatSatTipoPercepcion WHERE Clave = Source.ClaveSAT) ELSE NULL END,
        CASE WHEN Source.TipoConcepto = 'D' THEN (SELECT TipoDeduccionId  FROM dbo.CatSatTipoDeduccion  WHERE Clave = Source.ClaveSAT) ELSE NULL END,
        CASE WHEN Source.TipoConcepto = 'O' THEN (SELECT TipoOtroPagoId   FROM dbo.CatSatTipoOtroPago   WHERE Clave = Source.ClaveSAT) ELSE NULL END,
        1
    );

COMMIT TRANSACTION;
PRINT ' ✅ Semillas SAT 2026 y CatConcepto sincronizados correctamente.';
GO

-- =============================================================================
-- NomiMex - Sección 4: Semillas Oficiales SAT (Nómina 1.2 Rev. E / 2026) + Motor de Fórmulas
-- -----------------------------------------------------------------------------
-- 1. Siembra/actualiza catálogos oficiales SAT:
--    - CatSatTipoPercepcion (001 a 055)
--    - CatSatTipoDeduccion  (001 a 107)
--    - CatSatTipoOtroPago   (001 a 009)
--    - CatSatTipoIncapacidad(01 a 04)
-- 2. Sincroniza dbo.CatConcepto con sus claves SAT, unidades y tratamiento fiscal.
-- 3. Siembra/refresca CatTipoFormula, CatFormulaCalculo, RelConceptoFormula, CatReciboRenglon
--    y los parámetros globales en RelParametroCalculo.
--
-- MOTOR DE FÓRMULAS DEL RECIBO
--   El recibo de nómina se calcula con las fórmulas de tipo RECIBO de CatFormulaCalculo y con los renglones de
--   CatReciboRenglon. Para cambiar una regla basta cambiar la expresión de su fórmula (o el parámetro que usa).
--   - El nombre de la fórmula es la variable con que otras fórmulas la usan: @NOMBRE.
--   - Operadores: + - * / y paréntesis; comparaciones < <= > >= = <> (valen 1 si se cumplen, 0 si no).
--   - Funciones: SI(condición, valor_si, valor_no), MIN, MAX, REDONDEAR(valor, decimales), ABS, Y, O, NO.
--   - Tablas fiscales del ejercicio: TARIFA_ISR(base_mensual), SUBSIDIO_EMPLEO(base_mensual),
--     SUBSIDIO_ENTREGABLE(base_mensual), CUOTA_IMSS_OBRERA(sbc, días) y, en el ajuste anual, TARIFA_ISR_ANUAL(base_anual).
--   - Cualquier parámetro activo de RelParametroCalculo se usa por su nombre: @TOPE_UMA_EXENCION_SEPARACION.
--   - Datos que el sistema pone por trabajador y periodo (no pueden usarse como nombre de fórmula):
--       Periodo:     DIAS_PERIODO, DIAS_CALENDARIO_PERIODO, DIAS_ANTES_INGRESO, DESCANSOS, FESTIVOS_PERIODO, ES_ESPECIAL, ES_MENSUAL, ANIO_CALCULO, MES_CALCULO
--       Trabajador:  SD, SDI, SBC, HORAS_JORNADA, JORNADA_DIARIA, TIENE_DIAS_SEMANA, DIAS_SEMANA, ANIOS_SERVICIO,
--                    RETIENE_ISR, CALCULA_IMSS, APLICA_SUBSIDIO, INFONAVIT_CUOTA_FIJA, INFONAVIT_PORCENTAJE,
--                    INFONAVIT_VSM, INFONAVIT_DIAS_VIGENTES, INFONAVIT_SALDO, FONACOT_ABONO, PRESTAMOS_ABONO
--       Vigentes:    UMA, UMA_MENSUAL, SMG, PORCENTAJE_PRIMA_DOMINICAL, TOPE_UMA_PRIMA_DOMINICAL, FACTOR_HORAS_EXTRA_DOBLE,
--                    FACTOR_HORAS_EXTRA_TRIPLE, EXENCION_HORAS_EXTRA_UMAS_SEMANAL, LIMITE_HORAS_EXTRA_SIN_GRAVAR,
--                    FACTOR_DIA_FESTIVO_LABORADO, TOPE_UMA_AGUINALDO, PORCENTAJE_PRIMA_VACACIONAL,
--                    TOPE_UMA_PRIMA_VACACIONAL
--       Capturado:   DIAS_DESCONTADOS, HORAS_EXTRA_CAPTURADAS, HORAS_EXTRA_TRIPLES_CAPTURADAS, DIAS_FESTIVOS_LABORADOS,
--                    DIAS_PRIMA_DOMINICAL, BONOS, DESCUENTOS, DIAS_AGUINALDO, DIAS_PRIMA_VACACIONAL, DIAS_VACACIONES_PERIODO,
--                    DIAS_ANTIGUEDAD, DIAS_INDEMNIZACION, PTU_CAPTURADA, CONCEPTOS_GRAVADOS, CONCEPTOS_EXENTOS,
--                    CONCEPTOS_DEDUCCIONES
--       Totales:     PERCEPCIONES_GRAVADAS, PERCEPCIONES_EXENTAS (suma de los renglones de percepción del recibo
--                    más los conceptos capturados; es la base del ISR)
--   - El recibo toma además de las fórmulas DIAS_TRABAJADOS y DIAS_SEPTIMO los días que muestra.
--   - Módulo de Aguinaldo: calcula con las fórmulas AGUINALDO_* y con ISR. Además de SD, SDI, SBC, UMA, SMG y
--     RETIENE_ISR recibe DIAS_AGUINALDO_POLITICA (días de aguinaldo de la política de la empresa),
--     DIAS_TRANSCURRIDOS_ANIO (del ingreso o el 1 de enero a la fecha de corte), FALTAS_ANIO y DIAS_ANIO (365 o 366).
--     En ese módulo DIAS_AGUINALDO vale AGUINALDO_DIAS_PROPORCIONALES, PERCEPCIONES_GRAVADAS vale AGUINALDO_GRAVADO
--     y ES_ESPECIAL vale 1, porque estima el pago del aguinaldo solo, en un periodo extraordinario.
--   - Módulo de Vacaciones: calcula la prima con las fórmulas PRIMA_VACACIONAL*, VACACIONES_SUELDO e ISR.
--     DIAS_PRIMA_VACACIONAL son los días a disfrutar, PERCEPCIONES_GRAVADAS vale PRIMA_VACACIONAL_GRAVADO y
--     ES_ESPECIAL vale 1, porque estima el pago de la prima sola, en un periodo extraordinario.
--   - Módulo de Finiquito y Liquidación: calcula con las fórmulas FINIQUITO_* e ISR (Art. 174 sobre lo ordinario más
--     Art. 95 sobre la separación). Recibe SD, SDI, SBC, UMA, SMG, RETIENE_ISR, DIAS_SERVICIO, ES_RETIRO_VOLUNTARIO,
--     INDEMNIZA_3_MESES, INDEMNIZA_20_DIAS, DIAS_TRANSCURRIDOS_ANIO, FALTAS_ANIO, DIAS_ANIO,
--     AGUINALDO_DIAS_PAGADOS_ANIO, DIAS_VACACIONES_PENDIENTES, DIAS_DESDE_ANIVERSARIO, DIAS_VACACIONES_ANIO_EN_CURSO,
--     DIAS_SUELDO_PENDIENTE y la política vigente de la empresa: DIAS_AGUINALDO_POLITICA, PORCENTAJE_PRIMA_VACACIONAL,
--     DIAS_PRIMA_ANTIGUEDAD_POLITICA, FACTOR_TOPE_PRIMA_ANTIGUEDAD, DIAS_INDEMNIZACION_3_MESES_POLITICA y
--     DIAS_INDEMNIZACION_ANIO_POLITICA. En ese módulo DIAS_ANTIGUEDAD vale FINIQUITO_DIAS_PRIMA_ANTIGUEDAD,
--     DIAS_INDEMNIZACION vale FINIQUITO_DIAS_INDEMNIZACION, DIAS_AGUINALDO vale FINIQUITO_DIAS_AGUINALDO,
--     DIAS_PRIMA_VACACIONAL vale FINIQUITO_DIAS_VACACIONES, ANIOS_SERVICIO vale FINIQUITO_ANIOS_EXENCION,
--     PERCEPCIONES_GRAVADAS vale FINIQUITO_GRAVADO_ORDINARIO y ES_ESPECIAL vale 1.
--   - Módulo de PTU: al preparar la base calcula PTU_DIAS_COMPUTABLES, PTU_SALARIO_BASE, PTU_TOPE_INDIVIDUAL y
--     PTU_ELEGIBLE con SD, DIAS_RELACION_EJERCICIO (días con relación laboral en el ejercicio), FALTAS_EJERCICIO y
--     PTU_PROMEDIO_3_ANIOS. Al repartir recibe la base validada (PTU_DIAS, PTU_SALARIO, PTU_TOPE, PTU_ELEGIBLE_BASE),
--     PTU_MONTO_REPARTIR, PTU_SUMA_DIAS y PTU_SUMA_SALARIOS y calcula PTU_MONTO, PTU_EXENTO, PTU_GRAVADO, ISR y PTU_NETO;
--     ahí PTU_CAPTURADA vale PTU_MONTO, PERCEPCIONES_GRAVADAS vale PTU_GRAVADO y ES_ESPECIAL vale 1.
--   - Módulo de Ajuste anual de ISR: recibe BASE_GRAVADA_ANUAL, ISR_RETENIDO_ANUAL y SUBSIDIO_ENTREGADO_ANUAL
--     (acumulados mensuales de los periodos cerrados), INGRESOS_ANUALES, INICIO_ANTES_EJERCICIO y ACTIVO_DICIEMBRE, y
--     calcula AJUSTE_ANUAL_APLICA, ISR_ANUAL, AJUSTE_ANUAL_A_CARGO y AJUSTE_ANUAL_A_FAVOR con la tarifa anual.
--   - Integración salarial (alta y modificación de salario): las fórmulas INTEGRACION_* calculan el factor de
--     integración y el SDI con SD, UMA, DIAS_AGUINALDO_POLITICA, PORCENTAJE_PRIMA_VACACIONAL_POLITICA y
--     DIAS_VACACIONES_ANIO; el SBC se topa con TOPE_UMA_SBC.
--   - Incidencias capturadas (ProcIncidencias): su importe lo calcula la fórmula de CatConcepto.FormulaId (tipo
--     INCIDENCIA, o ARIT si solo usa sus datos). Recibe @CANTIDAD y, según la unidad (FormaCalculo), @DIAS, @HORAS,
--     @PORCENTAJE o @IMPORTE, además de @SD, @SALARIO_DIARIO, @HORAS_JORNADA, @SALARIO_HORA y @FACTOR
--     (FactorMultiplicador del concepto). RelConceptoFormula queda como referencia fiscal (importe y exento) del concepto.
--   Las fórmulas de tipo ARIT son reglas de referencia de los demás conceptos SAT; se usan como importe de incidencia
--   solo si sus variables son datos de la incidencia.
--
-- Es idempotente dentro de la instalación.
-- =============================================================================
SET NOCOUNT ON;
GO

-- =============================================================================
-- [1/6] CATÁLOGOS OFICIALES SAT (NÓMINA 1.2 REV. E / VIGENTES 2026)
-- =============================================================================
PRINT '[1/6] Sembrando catálogos oficiales SAT de Percepciones, Deducciones, Otros Pagos e Incapacidades...';
GO

-- 1A. c_TipoPercepcion
MERGE dbo.CatSatTipoPercepcion AS TARGET
USING (VALUES
    ( 1, N'001', N'Sueldos, Salarios Rayas y Jornales', '2017-01-01', NULL),
    ( 2, N'002', N'Gratificación Anual (Aguinaldo)', '2017-01-01', NULL),
    ( 3, N'003', N'Participación de los Trabajadores en las Utilidades PTU', '2017-01-01', NULL),
    ( 4, N'004', N'Reembolso de Gastos Médicos Dentales y Hospitalarios', '2017-01-01', NULL),
    ( 5, N'005', N'Fondo de Ahorro', '2017-01-01', NULL),
    ( 6, N'006', N'Caja de ahorro', '2017-01-01', NULL),
    ( 7, N'009', N'Contribuciones a Cargo del Trabajador Pagadas por el Patrón', '2017-01-01', NULL),
    ( 8, N'010', N'Premios por puntualidad', '2017-01-01', NULL),
    ( 9, N'011', N'Prima de Seguro de vida', '2017-01-01', NULL),
    (10, N'012', N'Seguro de Gastos Médicos Mayores', '2017-01-01', NULL),
    (11, N'013', N'Cuotas Sindicales Pagadas por el Patrón', '2017-01-01', NULL),
    (12, N'014', N'Subsidios por incapacidad', '2017-01-01', NULL),
    (13, N'015', N'Becas para trabajadores y/o hijos', '2017-01-01', NULL),
    (14, N'019', N'Horas extra', '2017-01-01', NULL),
    (15, N'020', N'Prima dominical', '2017-01-01', NULL),
    (16, N'021', N'Prima vacacional', '2017-01-01', NULL),
    (17, N'022', N'Prima por antigüedad', '2017-01-01', NULL),
    (18, N'023', N'Pagos por separación', '2017-01-01', NULL),
    (19, N'024', N'Seguro de retiro', '2017-01-01', NULL),
    (20, N'025', N'Indemnizaciones', '2017-01-01', NULL),
    (21, N'026', N'Reembolso por funeral', '2017-01-01', NULL),
    (22, N'027', N'Cuotas de seguridad social pagadas por el patrón', '2017-01-01', NULL),
    (23, N'028', N'Comisiones', '2017-01-01', NULL),
    (24, N'029', N'Vales de despensa', '2017-01-01', NULL),
    (25, N'030', N'Vales de restaurante', '2017-01-01', NULL),
    (26, N'031', N'Vales de gasolina', '2017-01-01', NULL),
    (27, N'032', N'Vales de ropa', '2017-01-01', NULL),
    (28, N'033', N'Ayuda para renta', '2017-01-01', NULL),
    (29, N'034', N'Ayuda para artículos escolares', '2017-01-01', NULL),
    (30, N'035', N'Ayuda para anteojos', '2017-01-01', NULL),
    (31, N'036', N'Ayuda para transporte', '2017-01-01', NULL),
    (32, N'037', N'Ayuda para gastos de funeral', '2017-01-01', NULL),
    (33, N'038', N'Otros ingresos por salarios', '2017-01-01', NULL),
    (34, N'039', N'Jubilaciones, pensiones o haberes de retiro', '2017-01-01', NULL),
    (35, N'044', N'Jubilaciones, pensiones o haberes de retiro en parcialidades', '2017-01-01', NULL),
    (36, N'045', N'Ingresos en acciones o títulos valor que representan bienes', '2017-01-01', NULL),
    (37, N'046', N'Ingresos asimilados a salarios', '2017-01-01', NULL),
    (38, N'047', N'Alimentación diferentes a los establecidos en el Art 94 último párrafo LISR', '2017-01-01', NULL),
    (39, N'048', N'Habitación', '2017-01-01', NULL),
    (40, N'049', N'Premios por asistencia', '2017-01-01', NULL),
    (41, N'050', N'Viáticos', '2017-01-01', NULL),
    (42, N'051', N'Pagos por gratificaciones, primas, compensaciones, recompensas u otros a extrabajadores derivados de jubilación en parcialidades', '2020-01-01', NULL),
    (43, N'052', N'Pagos que se realicen a extrabajadores que obtengan una jubilación en una sola exhibición derivados de la ejecución de una resolución judicial o de un laudo', '2020-01-01', NULL),
    (44, N'053', N'Pagos que se realicen a extrabajadores que obtengan una jubilación en parcialidades derivados de la ejecución de una resolución judicial o de un laudo', '2020-01-01', NULL),
    (45, N'054', N'Días de descanso laborados', '2026-01-01', NULL),
    (46, N'055', N'Días de descanso obligatorios laborados', '2026-01-01', NULL)
) AS SOURCE (Id, Clave, Descripcion, FechaIni, FechaFin)
ON TARGET.Clave = SOURCE.Clave
WHEN MATCHED THEN
    UPDATE SET Descripcion = SOURCE.Descripcion, FechaInicioVigencia = SOURCE.FechaIni, FechaFinVigencia = SOURCE.FechaFin, Activo = 1
WHEN NOT MATCHED THEN
    INSERT (TipoPercepcionId, Clave, Descripcion, FechaInicioVigencia, FechaFinVigencia, Activo)
    VALUES (SOURCE.Id, SOURCE.Clave, SOURCE.Descripcion, SOURCE.FechaIni, SOURCE.FechaFin, 1);
GO

-- 1B. c_TipoDeduccion
MERGE dbo.CatSatTipoDeduccion AS TARGET
USING (VALUES
    ( 1, N'001', N'Seguridad social', '2017-01-01', NULL),
    ( 2, N'002', N'ISR', '2017-01-01', NULL),
    ( 3, N'003', N'Aportaciones a retiro, cesantía en edad avanzada y vejez.', '2017-01-01', NULL),
    ( 4, N'004', N'Otros', '2017-01-01', NULL),
    ( 5, N'005', N'Aportaciones a Fondo de vivienda', '2017-01-01', NULL),
    ( 6, N'006', N'Descuento por incapacidad', '2017-01-01', NULL),
    ( 7, N'007', N'Pensión alimenticia', '2017-01-01', NULL),
    ( 8, N'008', N'Renta', '2017-01-01', NULL),
    ( 9, N'009', N'Préstamos provenientes del Fondo Nacional de la Vivienda para los Trabajadores', '2017-01-01', NULL),
    (10, N'010', N'Pago por crédito de vivienda', '2017-01-01', NULL),
    (11, N'011', N'Pago de abonos INFONACOT', '2017-01-01', NULL),
    (12, N'012', N'Anticipo de salarios', '2017-01-01', NULL),
    (13, N'013', N'Pagos hechos con exceso al trabajador', '2017-01-01', NULL),
    (14, N'014', N'Errores', '2017-01-01', NULL),
    (15, N'015', N'Pérdidas', '2017-01-01', NULL),
    (16, N'016', N'Averías', '2017-01-01', NULL),
    (17, N'017', N'Adquisición de artículos producidos por la empresa o establecimiento', '2017-01-01', NULL),
    (18, N'018', N'Cuotas para la constitución y fomento de sociedades cooperativas y de cajas de ahorro', '2017-01-01', NULL),
    (19, N'019', N'Cuotas sindicales', '2017-01-01', NULL),
    (20, N'020', N'Ausencia (Ausentismo)', '2017-01-01', NULL),
    (21, N'021', N'Cuotas obrero patronales', '2017-01-01', NULL),
    (22, N'022', N'Impuestos Locales', '2017-01-01', NULL),
    (23, N'023', N'Aportaciones voluntarias', '2017-01-01', NULL),
    (24, N'024', N'Ajuste en Gratificación Anual (Aguinaldo) Exento', '2017-01-01', NULL),
    (25, N'025', N'Ajuste en Gratificación Anual (Aguinaldo) Gravado', '2017-01-01', NULL),
    (26, N'026', N'Ajuste en Participación de los Trabajadores en las Utilidades PTU Exento', '2017-01-01', NULL),
    (27, N'027', N'Ajuste en Participación de los Trabajadores en las Utilidades PTU Gravado', '2017-01-01', NULL),
    (28, N'028', N'Ajuste en Reembolso de Gastos Médicos Dentales y Hospitalarios Exento', '2017-01-01', NULL),
    (29, N'029', N'Ajuste en Fondo de ahorro Exento', '2017-01-01', NULL),
    (30, N'030', N'Ajuste en Caja de ahorro Exento', '2017-01-01', NULL),
    (31, N'031', N'Ajuste en Contribuciones a Cargo del Trabajador Pagadas por el Patrón Exento', '2017-01-01', NULL),
    (32, N'032', N'Ajuste en Premios por puntualidad Gravado', '2017-01-01', NULL),
    (33, N'033', N'Ajuste en Prima de Seguro de vida Exento', '2017-01-01', NULL),
    (34, N'034', N'Ajuste en Seguro de Gastos Médicos Mayores Exento', '2017-01-01', NULL),
    (35, N'035', N'Ajuste en Cuotas Sindicales Pagadas por el Patrón Exento', '2017-01-01', NULL),
    (36, N'036', N'Ajuste en Subsidios por incapacidad Exento', '2017-01-01', NULL),
    (37, N'037', N'Ajuste en Becas para trabajadores y/o hijos Exento', '2017-01-01', NULL),
    (38, N'038', N'Ajuste en Horas extra Exento', '2017-01-01', NULL),
    (39, N'039', N'Ajuste en Horas extra Gravado', '2017-01-01', NULL),
    (40, N'040', N'Ajuste en Prima dominical Exento', '2017-01-01', NULL),
    (41, N'041', N'Ajuste en Prima dominical Gravado', '2017-01-01', NULL),
    (42, N'042', N'Ajuste en Prima vacacional Exento', '2017-01-01', NULL),
    (43, N'043', N'Ajuste en Prima vacacional Gravado', '2017-01-01', NULL),
    (44, N'044', N'Ajuste en Prima por antigüedad Exento', '2017-01-01', NULL),
    (45, N'045', N'Ajuste en Prima por antigüedad Gravado', '2017-01-01', NULL),
    (46, N'046', N'Ajuste en Pagos por separación Exento', '2017-01-01', NULL),
    (47, N'047', N'Ajuste en Pagos por separación Gravado', '2017-01-01', NULL),
    (48, N'048', N'Ajuste en Seguro de retiro Exento', '2017-01-01', NULL),
    (49, N'049', N'Ajuste en Indemnizaciones Exento', '2017-01-01', NULL),
    (50, N'050', N'Ajuste en Indemnizaciones Gravado', '2017-01-01', NULL),
    (51, N'051', N'Ajuste en Reembolso por funeral Exento', '2017-01-01', NULL),
    (52, N'052', N'Ajuste en Cuotas de seguridad social pagadas por el patrón Exento', '2017-01-01', NULL),
    (53, N'053', N'Ajuste en Comisiones Gravado', '2017-01-01', NULL),
    (54, N'054', N'Ajuste en Vales de despensa Exento', '2017-01-01', NULL),
    (55, N'055', N'Ajuste en Vales de restaurante Exento', '2017-01-01', NULL),
    (56, N'056', N'Ajuste en Vales de gasolina Exento', '2017-01-01', NULL),
    (57, N'057', N'Ajuste en Vales de ropa Exento', '2017-01-01', NULL),
    (58, N'058', N'Ajuste en Ayuda para renta Exento', '2017-01-01', NULL),
    (59, N'059', N'Ajuste en Ayuda para artículos escolares Exento', '2017-01-01', NULL),
    (60, N'060', N'Ajuste en Ayuda para anteojos Exento', '2017-01-01', NULL),
    (61, N'061', N'Ajuste en Ayuda para transporte Exento', '2017-01-01', NULL),
    (62, N'062', N'Ajuste en Ayuda para gastos de funeral Exento', '2017-01-01', NULL),
    (63, N'063', N'Ajuste en Otros ingresos por salarios Exento', '2017-01-01', NULL),
    (64, N'064', N'Ajuste en Otros ingresos por salarios Gravado', '2017-01-01', NULL),
    (65, N'065', N'Ajuste en Jubilaciones, pensiones o haberes de retiro en una sola exhibición Exento', '2017-01-01', NULL),
    (66, N'066', N'Ajuste en Jubilaciones, pensiones o haberes de retiro en una sola exhibición Gravado', '2017-01-01', NULL),
    (67, N'067', N'Ajuste en Pagos por separación Acumulable', '2017-01-01', NULL),
    (68, N'068', N'Ajuste en Pagos por separación No acumulable', '2017-01-01', NULL),
    (69, N'069', N'Ajuste en Jubilaciones, pensiones o haberes de retiro en parcialidades Exento', '2017-01-01', NULL),
    (70, N'070', N'Ajuste en Jubilaciones, pensiones o haberes de retiro en parcialidades Gravado', '2017-01-01', NULL),
    (71, N'071', N'Ajuste en Subsidio para el empleo (efectivamente entregado al trabajador)', '2017-01-01', NULL),
    (72, N'072', N'Ajuste en Ingresos en acciones o títulos valor que representan bienes Exento', '2017-01-01', NULL),
    (73, N'073', N'Ajuste en Ingresos en acciones o títulos valor que representan bienes Gravado', '2017-01-01', NULL),
    (74, N'074', N'Ajuste en Alimentación Exento', '2017-01-01', NULL),
    (75, N'075', N'Ajuste en Alimentación Gravado', '2017-01-01', NULL),
    (76, N'076', N'Ajuste en Habitación Exento', '2017-01-01', NULL),
    (77, N'077', N'Ajuste en Habitación Gravado', '2017-01-01', NULL),
    (78, N'078', N'Ajuste en Premios por asistencia', '2017-01-01', NULL),
    (79, N'079', N'Ajuste en Pagos distintos a los listados y que no deben considerarse como ingreso por sueldos, salarios o ingresos asimilados.', '2017-01-01', NULL),
    (80, N'080', N'Ajuste en Viáticos gravados', '2017-01-01', NULL),
    (81, N'081', N'Ajuste en Viáticos (entregados al trabajador)', '2017-01-01', NULL),
    (82, N'082', N'Ajuste en Fondo de ahorro Gravado', '2017-01-01', NULL),
    (83, N'083', N'Ajuste en Caja de ahorro Gravado', '2017-01-01', NULL),
    (84, N'084', N'Ajuste en Prima de Seguro de vida Gravado', '2017-01-01', NULL),
    (85, N'085', N'Ajuste en Seguro de Gastos Médicos Mayores Gravado', '2017-01-01', NULL),
    (86, N'086', N'Ajuste en Subsidios por incapacidad Gravado', '2017-01-01', NULL),
    (87, N'087', N'Ajuste en Becas para trabajadores y/o hijos Gravado', '2017-01-01', NULL),
    (88, N'088', N'Ajuste en Seguro de retiro Gravado', '2017-01-01', NULL),
    (89, N'089', N'Ajuste en Vales de despensa Gravado', '2017-01-01', NULL),
    (90, N'090', N'Ajuste en Vales de restaurante Gravado', '2017-01-01', NULL),
    (91, N'091', N'Ajuste en Vales de gasolina Gravado', '2017-01-01', NULL),
    (92, N'092', N'Ajuste en Vales de ropa Gravado', '2017-01-01', NULL),
    (93, N'093', N'Ajuste en Ayuda para renta Gravado', '2017-01-01', NULL),
    (94, N'094', N'Ajuste en Ayuda para artículos escolares Gravado', '2017-01-01', NULL),
    (95, N'095', N'Ajuste en Ayuda para anteojos Gravado', '2017-01-01', NULL),
    (96, N'096', N'Ajuste en Ayuda para transporte Gravado', '2017-01-01', NULL),
    (97, N'097', N'Ajuste en Ayuda para gastos de funeral Gravado', '2017-01-01', NULL),
    (98, N'098', N'Ajuste a ingresos asimilados a salarios gravados', '2017-01-01', NULL),
    (99, N'099', N'Ajuste a ingresos por sueldos y salarios gravados', '2017-01-01', NULL),
    (100,N'100', N'Ajuste en Viáticos exentos', '2017-01-01', NULL),
    (101,N'101', N'ISR Retenido de ejercicio anterior', '2017-01-01', NULL),
    (102,N'102', N'Ajuste a pagos por gratificaciones, primas, compensaciones, recompensas u otros a extrabajadores derivados de jubilación en parcialidades gravados', '2020-01-01', NULL),
    (103,N'103', N'Ajuste a pagos que se realicen a extrabajadores que obtengan una jubilación en parcialidades derivados de la ejecución de una resolución judicial o de un laudo gravados', '2020-01-01', NULL),
    (104,N'104', N'Ajuste a pagos que se realicen a extrabajadores que obtengan una jubilación en parcialidades derivados de la ejecución de una resolución judicial o de un laudo exentos', '2020-01-01', NULL),
    (105,N'105', N'Ajuste a pagos por gratificaciones, primas, compensaciones, recompensas u otros a extrabajadores derivados de jubilación en parcialidades exentos', '2020-01-01', NULL),
    (106,N'106', N'Ajuste a pagos por gratificaciones, primas, compensaciones, recompensas u otros a extrabajadores derivados de jubilación en una sola exhibición gravados', '2020-01-01', NULL),
    (107,N'107', N'Ajuste a pagos por gratificaciones, primas, compensaciones, recompensas u otros a extrabajadores derivados de jubilación en una sola exhibición exentos', '2020-01-01', NULL)
) AS SOURCE (Id, Clave, Descripcion, FechaIni, FechaFin)
ON TARGET.Clave = SOURCE.Clave
WHEN MATCHED THEN
    UPDATE SET Descripcion = SOURCE.Descripcion, FechaInicioVigencia = SOURCE.FechaIni, FechaFinVigencia = SOURCE.FechaFin, Activo = 1
WHEN NOT MATCHED THEN
    INSERT (TipoDeduccionId, Clave, Descripcion, FechaInicioVigencia, FechaFinVigencia, Activo)
    VALUES (SOURCE.Id, SOURCE.Clave, SOURCE.Descripcion, SOURCE.FechaIni, SOURCE.FechaFin, 1);
GO

-- 1C. c_TipoOtroPago
MERGE dbo.CatSatTipoOtroPago AS TARGET
USING (VALUES
    (1, N'001', N'Reintegro de ISR pagado en exceso (siempre que no haya sido enterado al SAT).', '2017-01-01', NULL),
    (2, N'002', N'Subsidio para el empleo (efectivamente entregado al trabajador).', '2017-01-01', NULL),
    (3, N'003', N'Viáticos (entregados al trabajador).', '2017-01-01', NULL),
    (4, N'004', N'Aplicación de saldo a favor por compensación anual.', '2017-01-01', NULL),
    (5, N'005', N'Reintegro de ISR retenido en exceso de ejercicio anterior (siempre que no haya sido enterado al SAT).', '2017-01-01', NULL),
    (6, N'006', N'Alimentos en bienes (Servicios de comedor y comida) Art 94 último párrafo LISR.', '2020-01-01', NULL),
    (7, N'007', N'ISR ajustado por subsidio.', '2020-01-01', NULL),
    (8, N'008', N'Subsidio efectivamente entregado que no correspondía (Aplica sólo cuando haya ajuste al cierre de mes en relación con el Apéndice 7 de la guía de llenado de nómina).', '2020-01-01', NULL),
    (9, N'009', N'Reembolso de descuentos efectuados para el crédito de vivienda.', '2020-01-01', NULL)
) AS SOURCE (Id, Clave, Descripcion, FechaIni, FechaFin)
ON TARGET.Clave = SOURCE.Clave
WHEN MATCHED THEN
    UPDATE SET Descripcion = SOURCE.Descripcion, FechaInicioVigencia = SOURCE.FechaIni, FechaFinVigencia = SOURCE.FechaFin, Activo = 1
WHEN NOT MATCHED THEN
    INSERT (TipoOtroPagoId, Clave, Descripcion, FechaInicioVigencia, FechaFinVigencia, Activo)
    VALUES (SOURCE.Id, SOURCE.Clave, SOURCE.Descripcion, SOURCE.FechaIni, SOURCE.FechaFin, 1);
GO

-- 1D. c_TipoIncapacidad
MERGE dbo.CatSatTipoIncapacidad AS TARGET
USING (VALUES
    (1, N'01', N'Riesgo de trabajo.', '2017-01-01', NULL),
    (2, N'02', N'Enfermedad en general.', '2017-01-01', NULL),
    (3, N'03', N'Maternidad.', '2017-01-01', NULL),
    (4, N'04', N'Licencia por cuidados médicos de hijos diagnosticados con cáncer.', '2020-01-01', NULL)
) AS SOURCE (Id, Clave, Descripcion, FechaIni, FechaFin)
ON TARGET.Clave = SOURCE.Clave
WHEN MATCHED THEN
    UPDATE SET Descripcion = SOURCE.Descripcion, FechaInicioVigencia = SOURCE.FechaIni, FechaFinVigencia = SOURCE.FechaFin, Activo = 1
WHEN NOT MATCHED THEN
    INSERT (TipoIncapacidadId, Clave, Descripcion, FechaInicioVigencia, FechaFinVigencia, Activo)
    VALUES (SOURCE.Id, SOURCE.Clave, SOURCE.Descripcion, SOURCE.FechaIni, SOURCE.FechaFin, 1);
GO

-- =============================================================================
-- [2/6] SINCRONIZAR TODOS LOS CONCEPTOS SAT EN dbo.CatConcepto
-- =============================================================================
PRINT '[2/6] Sincronizando dbo.CatConcepto contra los catálogos SAT...';
GO

-- 2A. Percepciones ('P')
INSERT INTO dbo.CatConcepto (
    ClaveSAT, TipoConcepto, Descripcion, EsGravado, FormaCalculo,
    FactorMultiplicador, EsIncidencia, EsBase, DisminuyeDias, TipoPercepcionId, Activo, ClaveUnidadSAT
)
SELECT
    p.Clave, 'P', LEFT(p.Descripcion, 500),
    CASE WHEN p.Clave IN ('004','005','006','011','012','013','014','015','024','026','027','029','030','031','032','033','034','035','036','037','047','048','050') THEN 0 ELSE 1 END,
    CASE WHEN p.Clave = '001' THEN NULL ELSE 'MONTO_FIJO' END,
    1.0,
    CASE WHEN p.Clave = '001' THEN 0 ELSE 1 END,
    CASE WHEN p.Clave = '001' THEN 1 ELSE 0 END,
    0, p.TipoPercepcionId, 1, N'ACT'
FROM dbo.CatSatTipoPercepcion p
WHERE NOT EXISTS (SELECT 1 FROM dbo.CatConcepto c WHERE c.ClaveSAT = p.Clave AND c.TipoConcepto = 'P');

-- 2B. Deducciones ('D')
INSERT INTO dbo.CatConcepto (
    ClaveSAT, TipoConcepto, Descripcion, EsGravado, FormaCalculo,
    FactorMultiplicador, EsIncidencia, EsBase, DisminuyeDias, TipoDeduccionId, Activo, ClaveUnidadSAT
)
SELECT
    d.Clave, 'D', LEFT(d.Descripcion, 500),
    1,
    CASE WHEN d.Clave IN ('001','002') THEN NULL ELSE 'MONTO_FIJO' END,
    1.0,
    CASE WHEN d.Clave IN ('001','002') THEN 0 ELSE 1 END,
    CASE WHEN d.Clave IN ('001','002') THEN 1 ELSE 0 END,
    0, d.TipoDeduccionId, 1, N'ACT'
FROM dbo.CatSatTipoDeduccion d
WHERE NOT EXISTS (SELECT 1 FROM dbo.CatConcepto c WHERE c.ClaveSAT = d.Clave AND c.TipoConcepto = 'D');

-- 2C. Otros Pagos ('O')
INSERT INTO dbo.CatConcepto (
    ClaveSAT, TipoConcepto, Descripcion, EsGravado, FormaCalculo,
    FactorMultiplicador, EsIncidencia, EsBase, DisminuyeDias, TipoOtroPagoId, Activo, ClaveUnidadSAT
)
SELECT
    o.Clave, 'O', LEFT(o.Descripcion, 500),
    0, NULL, 1.0, 0,
    CASE WHEN o.Clave = '002' THEN 1 ELSE 0 END,
    0, o.TipoOtroPagoId, 1, N'ACT'
FROM dbo.CatSatTipoOtroPago o
WHERE NOT EXISTS (SELECT 1 FROM dbo.CatConcepto c WHERE c.ClaveSAT = o.Clave AND c.TipoConcepto = 'O');

-- 2D. Incapacidades internas ('I') ligadas a c_TipoIncapacidad
INSERT INTO dbo.CatConcepto (
    ClaveSAT, TipoConcepto, Descripcion, EsGravado, FormaCalculo,
    FactorMultiplicador, EsIncidencia, EsBase, DisminuyeDias, Activo, ClaveUnidadSAT
)
SELECT
    N'INC' + ti.Clave, 'I', LEFT(N'Incapacidad: ' + ti.Descripcion, 500),
    0, 'DIAS', 1.0, 0, 0, 1, 1, N'DAY'
FROM dbo.CatSatTipoIncapacidad ti
WHERE NOT EXISTS (SELECT 1 FROM dbo.CatConcepto c WHERE c.ClaveSAT = N'INC' + ti.Clave AND c.TipoConcepto = 'I');
GO

-- =============================================================================
-- [3/6] CATÁLOGO DE FÓRMULAS DE CÁLCULO (BASE + AMPLIACIÓN SAT COMPLETA)
-- =============================================================================
PRINT '[3/6] Sembrando y actualizando CatTipoFormula y CatFormulaCalculo...';
GO

IF NOT EXISTS (SELECT 1 FROM dbo.CatTipoFormula WHERE Codigo = 'ARIT')
    INSERT INTO dbo.CatTipoFormula (Codigo, Descripcion, EjemploExpresion, Activo)
    VALUES ('ARIT', N'Expresión aritmética sobre variables de nómina', N'@DIAS * @SD * @PORCENTAJE / 100', 1);
IF NOT EXISTS (SELECT 1 FROM dbo.CatTipoFormula WHERE Codigo = 'RECIBO')
    INSERT INTO dbo.CatTipoFormula (Codigo, Descripcion, EjemploExpresion, Activo)
    VALUES ('RECIBO', N'Fórmula del motor del recibo de nómina (se evalúa al calcular)', N'MIN(@AGUINALDO, REDONDEAR(@TOPE_UMA_AGUINALDO * @UMA, 4))', 1);
IF NOT EXISTS (SELECT 1 FROM dbo.CatTipoFormula WHERE Codigo = 'INCIDENCIA')
    INSERT INTO dbo.CatTipoFormula (Codigo, Descripcion, EjemploExpresion, Activo)
    VALUES ('INCIDENCIA', N'Importe de una incidencia capturada (CatConcepto.FormulaId)', N'REDONDEAR(@DIAS * @SD * @FACTOR, 2)', 1);
GO

-- La fórmula de importe de cada concepto (CatConcepto.FormulaId) se conserva por nombre al refrescar el catálogo.
IF OBJECT_ID('tempdb..#FormulaConcepto') IS NOT NULL DROP TABLE #FormulaConcepto;
SELECT c.ConceptoId, f.Nombre
INTO #FormulaConcepto
FROM dbo.CatConcepto c JOIN dbo.CatFormulaCalculo f ON f.FormulaId = c.FormulaId;
UPDATE dbo.CatConcepto SET FormulaId = NULL WHERE FormulaId IS NOT NULL;
GO

DELETE FROM dbo.CatReciboRenglon;
DELETE FROM dbo.RelConceptoFormula;
DELETE FROM dbo.CatFormulaCalculo;
GO

DECLARE @TipoArit INT = (SELECT TipoFormulaId FROM dbo.CatTipoFormula WHERE Codigo = 'ARIT');

INSERT INTO dbo.CatFormulaCalculo (TipoFormulaId, Nombre, Descripcion, ExpresionCalculo, VariablesDisponibles, Activa)
VALUES
    -- === PERCEPCIONES (INGRESOS) ===
    (@TipoArit, N'Prima de antigüedad topada 2 SMG',
     N'Prima de antigüedad (LFT Art. 162/486): días (12/año) x tope de 2 Salarios Mínimos Generales',
     N'@DIAS * @SMG * @FACTOR', N'DIAS,SMG,FACTOR', 1),

    (@TipoArit, N'Pago por separación (20 días por año)',
     N'Indemnización por antigüedad en separación (LFT Art. 50-II): días (20/año) x salario diario',
     N'@DIAS * @SD', N'DIAS,SD', 1),

    (@TipoArit, N'Exención separación e indemnización',
     N'Exención fiscal por separación (LISR Art. 93-XIII): 90 UMA por año de servicio',
     N'@DIAS * @UMA * @TOPE_UMA', N'DIAS,UMA,TOPE_UMA', 1),

    (@TipoArit, N'Días de descanso laborados',
     N'Descanso semanal laborado (LFT Art. 73 / SAT 054): días x salario diario x factor adicional (2x)',
     N'@DIAS * @SD * @FACTOR', N'DIAS,SD,FACTOR', 1),

    (@TipoArit, N'Días de descanso obligatorios laborados',
     N'Día festivo oficial laborado (LFT Art. 75 / SAT 055): días x salario diario x factor adicional (2x)',
     N'@DIAS * @SD * @FACTOR', N'DIAS,SD,FACTOR', 1),

    (@TipoArit, N'Premio por puntualidad',
     N'Premio por puntualidad (SAT 010 / LSS Art. 27-VII): % sobre salario base del periodo',
     N'@DIAS * @SD * @PORCENTAJE / 100', N'DIAS,SD,PORCENTAJE', 1),

    (@TipoArit, N'Premio por asistencia',
     N'Premio por asistencia (SAT 049 / LSS Art. 27-VII): % sobre salario base del periodo',
     N'@DIAS * @SD * @PORCENTAJE / 100', N'DIAS,SD,PORCENTAJE', 1),

    (@TipoArit, N'Bono de productividad',
     N'Bono de productividad / desempeño (SAT 015): % sobre salario base del periodo',
     N'@DIAS * @SD * @PORCENTAJE / 100', N'DIAS,SD,PORCENTAJE', 1),

    (@TipoArit, N'Vales de despensa por día',
     N'Vales de despensa (SAT 029): días del periodo x UMA diaria x % de otorgamiento',
     N'@DIAS * @UMA * @PORCENTAJE / 100', N'DIAS,UMA,PORCENTAJE', 1),

    (@TipoArit, N'Vales de despensa tope exento IMSS',
     N'Tope de exención IMSS vales de despensa (LSS Art. 27-VI): hasta 40% de UMA diaria por día',
     N'@DIAS * @UMA * @TOPE_UMA', N'DIAS,UMA,TOPE_UMA', 1),

    (@TipoArit, N'Vales de restaurante por día',
     N'Vales de restaurante / comida (SAT 030): días laborados x UMA diaria x %',
     N'@DIAS * @UMA * @PORCENTAJE / 100', N'DIAS,UMA,PORCENTAJE', 1),

    (@TipoArit, N'Vales de gasolina por día',
     N'Vales de gasolina (SAT 031): días laborados x cuota diaria parametrizada en FACTOR',
     N'@DIAS * @FACTOR', N'DIAS,FACTOR', 1),

    (@TipoArit, N'Fondo de ahorro aportación patronal',
     N'Fondo de ahorro patrón (SAT 005 / LISR Art. 93-XI): días x salario diario x % aportación',
     N'@DIAS * @SD * @PORCENTAJE / 100', N'DIAS,SD,PORCENTAJE', 1),

    (@TipoArit, N'Tope exento fondo de ahorro SMG',
     N'Tope legal exento fondo de ahorro (LISR Art. 93-XI): 13% sobre hasta 1.3 SMG por día',
     N'@DIAS * @SMG * @FACTOR * @PORCENTAJE / 100', N'DIAS,SMG,FACTOR,PORCENTAJE', 1),

    (@TipoArit, N'Caja de ahorro aportación patronal',
     N'Caja de ahorro aportación patrón (SAT 006): días x salario diario x % aportación',
     N'@DIAS * @SD * @PORCENTAJE / 100', N'DIAS,SD,PORCENTAJE', 1),

    (@TipoArit, N'Subsidio por incapacidad empresa',
     N'Complemento patronal por incapacidad (SAT 014): días x salario diario x % cubierto',
     N'@DIAS * @SD * @PORCENTAJE / 100', N'DIAS,SD,PORCENTAJE', 1),

    (@TipoArit, N'Ayuda para renta por día',
     N'Ayuda para renta (SAT 033): días del periodo x cuota diaria parametrizada en FACTOR',
     N'@DIAS * @FACTOR', N'DIAS,FACTOR', 1),

    (@TipoArit, N'Ayuda para transporte por día',
     N'Ayuda para transporte (SAT 036): días laborados x cuota diaria parametrizada en FACTOR',
     N'@DIAS * @FACTOR', N'DIAS,FACTOR', 1),

    (@TipoArit, N'Alimentación en especie / comedor',
     N'Alimentación (SAT 047 / LSS Art. 27-V): días x UMA diaria x % de valor',
     N'@DIAS * @UMA * @PORCENTAJE / 100', N'DIAS,UMA,PORCENTAJE', 1),

    (@TipoArit, N'Habitación',
     N'Habitación (SAT 048 / LSS Art. 27-V): días x UMA diaria x % de valor',
     N'@DIAS * @UMA * @PORCENTAJE / 100', N'DIAS,UMA,PORCENTAJE', 1),

    -- === DEDUCCIONES (EGRESOS) ===
    (@TipoArit, N'Descuento por ausentismo',
     N'Descuento por faltas injustificadas (SAT 020): días de ausencia x salario diario',
     N'@DIAS * @SD', N'DIAS,SD', 1),

    (@TipoArit, N'Descuento por incapacidad',
     N'Descuento de días amparados por certificado IMSS (SAT 006): días x salario diario',
     N'@DIAS * @SD', N'DIAS,SD', 1),

    (@TipoArit, N'Descuento por retardo en horas',
     N'Descuento proporcional por retardos acumulados (SAT 020): horas x salario por hora',
     N'@HORAS * @SALARIO_HORA', N'HORAS,SALARIO_HORA', 1),

    (@TipoArit, N'Crédito INFONAVIT porcentaje SBC',
     N'Amortización crédito vivienda por % (SAT 010): días cotizados x SBC x % descuento',
     N'@DIAS * @SBC * @PORCENTAJE / 100', N'DIAS,SBC,PORCENTAJE', 1),

    (@TipoArit, N'Crédito INFONAVIT factor VSM/UMI',
     N'Amortización crédito vivienda en veces salario/UMI (SAT 010): días x SMG/UMI x factor',
     N'@DIAS * @SMG * @FACTOR', N'DIAS,SMG,FACTOR', 1),

    (@TipoArit, N'Pensión alimenticia porcentaje',
     N'Retención judicial de pensión alimenticia (SAT 007 / LFT Art. 110-V): % sobre base salarial',
     N'@DIAS * @SD * @PORCENTAJE / 100', N'DIAS,SD,PORCENTAJE', 1),

    (@TipoArit, N'Descuento por renta habitación empresa',
     N'Descuento por renta (SAT 008 / LFT Art. 110-II): días x SD x %',
     N'@DIAS * @SD * @PORCENTAJE / 100', N'DIAS,SD,PORCENTAJE', 1),

    (@TipoArit, N'Fondo de ahorro retención trabajador',
     N'Aportación obrera a fondo de ahorro (SAT 018 / LFT Art. 110-IV): días x SD x %',
     N'@DIAS * @SD * @PORCENTAJE / 100', N'DIAS,SD,PORCENTAJE', 1),

    (@TipoArit, N'Caja de ahorro retención trabajador',
     N'Aportación obrera a caja de ahorro (SAT 018 / LFT Art. 110-IV): días x SD x %',
     N'@DIAS * @SD * @PORCENTAJE / 100', N'DIAS,SD,PORCENTAJE', 1),

    (@TipoArit, N'Cuota sindical porcentaje',
     N'Cuota sindical ordinaria (SAT 019 / LFT Art. 110-VI): % sobre salario ordinario',
     N'@DIAS * @SD * @PORCENTAJE / 100', N'DIAS,SD,PORCENTAJE', 1),

    (@TipoArit, N'Aportación voluntaria AFORE / retiro',
     N'Aportaciones voluntarias al retiro (SAT 023): % sobre SBC del periodo',
     N'@DIAS * @SBC * @PORCENTAJE / 100', N'DIAS,SBC,PORCENTAJE', 1),

    (@TipoArit, N'Impuesto local sobre nómina / cedular',
     N'Retención de impuesto local cuando aplique por entidad (SAT 022): % sobre percepción gravada',
     N'@DIAS * @SD * @PORCENTAJE / 100', N'DIAS,SD,PORCENTAJE', 1);
GO

-- Fórmulas del motor del recibo. El nombre de cada una es la variable con que las demás la usan.
DECLARE @TipoRecibo INT = (SELECT TipoFormulaId FROM dbo.CatTipoFormula WHERE Codigo = 'RECIBO');

INSERT INTO dbo.CatFormulaCalculo (TipoFormulaId, Nombre, Descripcion, ExpresionCalculo, Activa)
SELECT @TipoRecibo, v.Nombre, v.Descripcion, v.Expresion, 1
FROM (VALUES
    -- === DÍAS PAGADOS ===
    (N'DIAS_LABORABLES',
     N'Días laborables del periodo: días del periodo menos los anteriores al ingreso (alta a mitad del periodo) y los descansos semanales',
     N'MAX(@DIAS_PERIODO - @DIAS_ANTES_INGRESO - @DESCANSOS, 0)'),
    (N'DIAS_CONTRATADOS',
     N'Días laborables que cubre el contrato: días del periodo desde el ingreso x días por semana / 7, sin rebasar los laborables',
     N'SI(@TIENE_DIAS_SEMANA = 0, @DIAS_LABORABLES, MIN(@DIAS_LABORABLES, REDONDEAR((@DIAS_PERIODO - @DIAS_ANTES_INGRESO) * @DIAS_SEMANA / 7, 4)))'),
    (N'DIAS_LABORABLES_PAGADOS',
     N'Días de sueldo: contratados menos faltas. Un periodo especial (SAT 99) no paga días de sueldo',
     N'SI(@ES_ESPECIAL = 1, 0, MAX(@DIAS_CONTRATADOS - @DIAS_DESCONTADOS, 0))'),
    (N'DIAS_SEPTIMO',
     N'Séptimo día proporcional (LFT Art. 69-72): descansos x días de sueldo / días laborables',
     N'SI(Y(@DESCANSOS > 0, @DIAS_LABORABLES > 0), REDONDEAR(@DESCANSOS * @DIAS_LABORABLES_PAGADOS / @DIAS_LABORABLES, 4), 0)'),
    (N'DIAS_TRABAJADOS',
     N'Días pagados del recibo: días de sueldo más séptimo día',
     N'@DIAS_LABORABLES_PAGADOS + @DIAS_SEPTIMO'),
    (N'DIAS_PAGADOS_RECIBO',
     N'Días pagados: días del periodo para régimen SAT 06; laborables y séptimo día en los demás',
     N'SI(@ES_ASIMILADO_06 = 1, @DIAS_ASIMILADO_06, @DIAS_TRABAJADOS)'),
    (N'ASIMILADO_06_IMPORTE',
     N'Remuneración diaria del régimen SAT 06 por los días calendario cubiertos en el periodo',
     N'REDONDEAR(@SALARIO_ASIMILADO_06 * @DIAS_ASIMILADO_06, 2)'),

    -- === SUELDO ===
    (N'SUELDO',
     N'Sueldo del periodo: salario diario x días de sueldo',
     N'REDONDEAR(@SD * @DIAS_LABORABLES_PAGADOS, 4)'),
    (N'VACACIONES_SUELDO_PERIODO',
     N'Sueldo de vacaciones incluido en el periodo ordinario',
     N'SI(@ES_ESPECIAL = 1, 0, REDONDEAR(@DIAS_VACACIONES_PERIODO * @SD, 2))'),
    (N'DIAS_SUELDO_SIN_VACACIONES',
     N'Días de sueldo ordinario que no se desglosan como vacaciones',
     N'@DIAS_LABORABLES_PAGADOS - @DIAS_VACACIONES_PERIODO'),
    (N'SUELDO_SIN_VACACIONES',
     N'Sueldo del periodo menos el sueldo de vacaciones desglosado',
     N'REDONDEAR(@SUELDO, 2) - @VACACIONES_SUELDO_PERIODO'),
    (N'SEPTIMO_DIA',
     N'Pago del séptimo día proporcional: salario diario x días de séptimo',
     N'REDONDEAR(@SD * @DIAS_SEPTIMO, 4)'),
    (N'ES_SALARIO_MINIMO',
     N'Trabajador que gana el salario mínimo general (LISR Art. 93-I y LSS Art. 36): salario diario sin rebasar el mínimo vigente',
     N'SI(Y(@SD > 0, @SD <= @SMG), 1, 0)'),
    (N'SUELDO_EXENTO',
     N'Sueldo exento de ISR: todo el sueldo si el trabajador gana el salario mínimo (LISR Art. 93-I)',
     N'SI(@ES_SALARIO_MINIMO = 1, @SUELDO_SIN_VACACIONES, 0)'),
    (N'VACACIONES_SUELDO_EXENTO',
     N'Sueldo de vacaciones exento de ISR si el trabajador gana el salario mínimo (LISR Art. 93-I)',
     N'SI(@ES_SALARIO_MINIMO = 1, @VACACIONES_SUELDO_PERIODO, 0)'),
    (N'SEPTIMO_DIA_EXENTO',
     N'Séptimo día exento de ISR si el trabajador gana el salario mínimo (LISR Art. 93-I)',
     N'SI(@ES_SALARIO_MINIMO = 1, @SEPTIMO_DIA, 0)'),
    (N'SALARIO_HORA',
     N'Salario por hora: salario diario entre las horas del turno o, si no tiene, la jornada diaria de ley',
     N'REDONDEAR(@SD / SI(@HORAS_JORNADA > 0, @HORAS_JORNADA, @JORNADA_DIARIA), 4)'),

    -- === HORAS EXTRA Y DÍAS FESTIVOS ===
    (N'HORAS_EXTRA_LIMITE_DOBLE',
     N'Horas que se pagan al doble en el periodo (LFT Art. 66-68): límite semanal de la política prorrateado al periodo',
     N'REDONDEAR(@LIMITE_HORAS_EXTRA_SIN_GRAVAR * (@DIAS_PERIODO / 7), 2)'),
    (N'HORAS_EXTRA_DOBLES',
     N'Horas extra al doble: las capturadas hasta el límite del periodo',
     N'MIN(@HORAS_EXTRA_CAPTURADAS, @HORAS_EXTRA_LIMITE_DOBLE)'),
    (N'HORAS_EXTRA_TRIPLES',
     N'Horas extra al triple (LFT Art. 68): las capturadas como triples más el excedente del límite de dobles',
     N'@HORAS_EXTRA_TRIPLES_CAPTURADAS + MAX(@HORAS_EXTRA_CAPTURADAS - @HORAS_EXTRA_LIMITE_DOBLE, 0)'),
    (N'HORAS_EXTRA_DOBLES_IMPORTE',
     N'Horas extra dobles (LFT Art. 67): horas x salario por hora x factor',
     N'REDONDEAR(@HORAS_EXTRA_DOBLES * @SALARIO_HORA * @FACTOR_HORAS_EXTRA_DOBLE, 4)'),
    (N'HORAS_EXTRA_TRIPLES_IMPORTE',
     N'Horas extra triples (LFT Art. 68): horas x salario por hora x factor; todo gravado',
     N'REDONDEAR(@HORAS_EXTRA_TRIPLES * @SALARIO_HORA * @FACTOR_HORAS_EXTRA_TRIPLE, 4)'),
    (N'TOPE_EXENTO_SEMANAL',
     N'Tope exento de horas extra y festivos (LISR Art. 93-I): UMA x veces por semana, prorrateado al periodo',
     N'REDONDEAR(@UMA * @EXENCION_HORAS_EXTRA_UMAS_SEMANAL * (@DIAS_PERIODO / 7), 4)'),
    (N'HORAS_EXTRA_EXENTO',
     N'Exención de horas extra dobles (LISR Art. 93-I): 50% hasta el tope, si no rebasan el límite semanal',
     N'SI(@HORAS_EXTRA_DOBLES <= @HORAS_EXTRA_LIMITE_DOBLE, MIN(REDONDEAR(@HORAS_EXTRA_DOBLES_IMPORTE * 0.5, 4), @TOPE_EXENTO_SEMANAL), 0)'),
    (N'DIAS_FESTIVOS_PAGADOS',
     N'Días festivos laborados que se pagan: sin rebasar los festivos del periodo',
     N'MIN(@DIAS_FESTIVOS_LABORADOS, @FESTIVOS_PERIODO)'),
    (N'FESTIVO_LABORADO',
     N'Pago adicional por día festivo laborado (LFT Art. 75): días x salario diario x factor',
     N'REDONDEAR(@DIAS_FESTIVOS_PAGADOS * @SD * @FACTOR_DIA_FESTIVO_LABORADO, 4)'),
    (N'FESTIVO_LABORADO_EXENTO',
     N'Exención del festivo laborado: 50% hasta lo que quede del tope semanal después de las horas extra',
     N'MIN(REDONDEAR(@FESTIVO_LABORADO * 0.5, 4), MAX(@TOPE_EXENTO_SEMANAL - @HORAS_EXTRA_EXENTO, 0))'),

    -- === PRIMAS, AGUINALDO Y SEPARACIÓN ===
    (N'PRIMA_DOMINICAL',
     N'Prima dominical (LFT Art. 71): domingos laborados x salario diario x %',
     N'REDONDEAR(@DIAS_PRIMA_DOMINICAL * @SD * @PORCENTAJE_PRIMA_DOMINICAL / 100, 4)'),
    (N'PRIMA_DOMINICAL_EXENTO',
     N'Exención de prima dominical (LISR Art. 93-XIV): hasta N UMA por domingo laborado',
     N'MIN(@PRIMA_DOMINICAL, REDONDEAR(@DIAS_PRIMA_DOMINICAL * @UMA * @TOPE_UMA_PRIMA_DOMINICAL, 4))'),
    (N'AGUINALDO',
     N'Aguinaldo (LFT Art. 87): días de aguinaldo x salario diario',
     N'REDONDEAR(@DIAS_AGUINALDO * @SD, 4)'),
    (N'AGUINALDO_TOPE_EXENTO',
     N'Tope exento de aguinaldo (LISR Art. 93-XIV): N UMA diarias',
     N'REDONDEAR(@TOPE_UMA_AGUINALDO * @UMA, 4)'),
    (N'AGUINALDO_EXENTO',
     N'Exención de aguinaldo: el aguinaldo hasta su tope exento',
     N'MIN(@AGUINALDO, @AGUINALDO_TOPE_EXENTO)'),
    (N'AGUINALDO_GRAVADO',
     N'Parte gravada del aguinaldo: el aguinaldo menos su exención',
     N'@AGUINALDO - @AGUINALDO_EXENTO'),

    -- === MÓDULO DE AGUINALDO (días que corresponden y estimación del pago) ===
    (N'AGUINALDO_DIAS_LEY',
     N'Días de aguinaldo por año completo: los de la política de la empresa, mínimo 15 (LFT Art. 87)',
     N'MAX(@DIAS_AGUINALDO_POLITICA, 15)'),
    (N'AGUINALDO_DIAS_EFECTIVOS',
     N'Días del año que cuentan para el aguinaldo: del ingreso (o el 1 de enero) a la fecha de corte, menos faltas',
     N'MAX(@DIAS_TRANSCURRIDOS_ANIO - @FALTAS_ANIO, 0)'),
    (N'AGUINALDO_DIAS_PROPORCIONALES',
     N'Días de aguinaldo proporcionales al tiempo trabajado en el año (LFT Art. 87)',
     N'REDONDEAR(@AGUINALDO_DIAS_EFECTIVOS / @DIAS_ANIO * @AGUINALDO_DIAS_LEY, 2)'),
    (N'AGUINALDO_NETO',
     N'Aguinaldo neto estimado si se paga solo, en un periodo extraordinario: aguinaldo menos ISR',
     N'REDONDEAR(@AGUINALDO_EXENTO, 2) + REDONDEAR(@AGUINALDO_GRAVADO, 2) - @ISR'),
    (N'PRIMA_VACACIONAL',
     N'Prima vacacional (LFT Art. 80): días de vacaciones x salario diario x %',
     N'REDONDEAR(@DIAS_PRIMA_VACACIONAL * @SD * @PORCENTAJE_PRIMA_VACACIONAL / 100, 4)'),
    (N'PRIMA_VACACIONAL_EXENTO',
     N'Exención de prima vacacional (LISR Art. 93-XIV): hasta N UMA diarias',
     N'MIN(@PRIMA_VACACIONAL, REDONDEAR(@TOPE_UMA_PRIMA_VACACIONAL * @UMA, 4))'),
    (N'PRIMA_VACACIONAL_GRAVADO',
     N'Parte gravada de la prima vacacional: la prima menos su exención',
     N'@PRIMA_VACACIONAL - @PRIMA_VACACIONAL_EXENTO'),

    -- === MÓDULO DE VACACIONES (referencia del sueldo y estimación del pago de la prima) ===
    (N'VACACIONES_SUELDO',
     N'Sueldo de los días de vacaciones (referencia): se paga como sueldo normal en el periodo ordinario',
     N'REDONDEAR(@DIAS_PRIMA_VACACIONAL * @SD, 2)'),
    (N'PRIMA_VACACIONAL_NETO',
     N'Prima vacacional neta estimada si se paga sola, en un periodo extraordinario: prima menos ISR',
     N'REDONDEAR(@PRIMA_VACACIONAL_EXENTO, 2) + REDONDEAR(@PRIMA_VACACIONAL_GRAVADO, 2) - @ISR'),
    (N'PRIMA_ANTIGUEDAD_SALARIO',
     N'Salario de la prima de antigüedad (LFT Art. 162, 485 y 486): salario diario con tope de N salarios mínimos',
     N'MIN(@SD, REDONDEAR(@SMG * @FACTOR_TOPE_PRIMA_ANTIGUEDAD, 2))'),
    (N'PRIMA_ANTIGUEDAD',
     N'Prima de antigüedad (LFT Art. 162): días x salario topado',
     N'REDONDEAR(@DIAS_ANTIGUEDAD * @PRIMA_ANTIGUEDAD_SALARIO, 4)'),
    (N'INDEMNIZACION',
     N'Indemnización por separación (LFT Art. 48, 50 y 89): días x salario diario integrado',
     N'REDONDEAR(@DIAS_INDEMNIZACION * @SDI, 4)'),
    (N'SEPARACION_EXENTO',
     N'Exención por separación (LISR Art. 93-XIII): N UMA por año de servicio, compartida entre prima de antigüedad e indemnización',
     N'MIN(@PRIMA_ANTIGUEDAD + @INDEMNIZACION, REDONDEAR(@ANIOS_SERVICIO * @TOPE_UMA_EXENCION_SEPARACION * @UMA, 4))'),
    (N'PRIMA_ANTIGUEDAD_EXENTO',
     N'Parte de la exención por separación que corresponde a la prima de antigüedad (a prorrata)',
     N'SI(@PRIMA_ANTIGUEDAD + @INDEMNIZACION > 0, REDONDEAR(@SEPARACION_EXENTO * @PRIMA_ANTIGUEDAD / (@PRIMA_ANTIGUEDAD + @INDEMNIZACION), 4), 0)'),
    (N'INDEMNIZACION_EXENTO',
     N'Parte de la exención por separación que corresponde a la indemnización',
     N'@SEPARACION_EXENTO - @PRIMA_ANTIGUEDAD_EXENTO'),
    (N'PRIMA_ANTIGUEDAD_GRAVADO',
     N'Parte gravada de la prima de antigüedad',
     N'@PRIMA_ANTIGUEDAD - @PRIMA_ANTIGUEDAD_EXENTO'),
    (N'INDEMNIZACION_GRAVADO',
     N'Parte gravada de la indemnización',
     N'@INDEMNIZACION - @INDEMNIZACION_EXENTO'),

    -- === MÓDULO DE FINIQUITOS Y LIQUIDACIONES (política empresarial vigente a la fecha de baja) ===
    (N'FINIQUITO_ANIOS_SERVICIO',
     N'Años de servicio con fracción: días del ingreso a la baja entre 365',
     N'REDONDEAR(@DIAS_SERVICIO / 365, 4)'),
    (N'FINIQUITO_ANIOS_EXENCION',
     N'Años de servicio de la exención (LISR Art. 93 último párrafo): la fracción de más de seis meses cuenta como año',
     N'REDONDEAR(MAX(@FINIQUITO_ANIOS_SERVICIO - 0.0001, 0), 0)'),
    (N'FINIQUITO_DIAS_PRIMA_ANTIGUEDAD',
     N'Días de prima de antigüedad (LFT Art. 162): días de la política por año; en retiro voluntario solo con 15 años o más',
     N'SI(O(@ES_RETIRO_VOLUNTARIO = 0, @FINIQUITO_ANIOS_SERVICIO >= 15), REDONDEAR(@FINIQUITO_ANIOS_SERVICIO * @DIAS_PRIMA_ANTIGUEDAD_POLITICA, 4), 0)'),
    (N'FINIQUITO_DIAS_INDEMNIZACION',
     N'Días de indemnización (LFT Art. 48 y 50): tres meses en despido injustificado y 20 días por año cuando procede',
     N'SI(@INDEMNIZA_3_MESES = 1, @DIAS_INDEMNIZACION_3_MESES_POLITICA, 0) + SI(@INDEMNIZA_20_DIAS = 1, REDONDEAR(@FINIQUITO_ANIOS_SERVICIO * @DIAS_INDEMNIZACION_ANIO_POLITICA, 4), 0)'),
    (N'FINIQUITO_DIAS_AGUINALDO',
     N'Días de aguinaldo proporcional pendientes (LFT Art. 87): proporcionales del año menos los ya pagados en el ejercicio',
     N'MAX(@AGUINALDO_DIAS_PROPORCIONALES - @AGUINALDO_DIAS_PAGADOS_ANIO, 0)'),
    (N'FINIQUITO_VACACIONES_PROPORCIONALES',
     N'Vacaciones proporcionales del año de servicio en curso (LFT Art. 79)',
     N'REDONDEAR(@DIAS_DESDE_ANIVERSARIO / @DIAS_ANIO * @DIAS_VACACIONES_ANIO_EN_CURSO, 2)'),
    (N'FINIQUITO_DIAS_VACACIONES',
     N'Días de vacaciones a pagar: saldo pendiente de aniversarios cumplidos más los proporcionales',
     N'@DIAS_VACACIONES_PENDIENTES + @FINIQUITO_VACACIONES_PROPORCIONALES'),
    (N'FINIQUITO_SUELDO_PENDIENTE',
     N'Sueldo de los días trabajados que no cubrió ninguna nómina',
     N'REDONDEAR(@DIAS_SUELDO_PENDIENTE * @SD, 2)'),
    (N'FINIQUITO_GRAVADO_ORDINARIO',
     N'Base del ISR de los pagos ordinarios del finiquito (RLISR Art. 174): sueldo, vacaciones, aguinaldo y prima vacacional gravados',
     N'REDONDEAR(@FINIQUITO_SUELDO_PENDIENTE, 2) + REDONDEAR(@VACACIONES_SUELDO, 2) + REDONDEAR(@AGUINALDO_GRAVADO, 2) + REDONDEAR(@PRIMA_VACACIONAL_GRAVADO, 2)'),
    (N'FINIQUITO_SEPARACION_GRAVADO',
     N'Pagos por separación gravados: prima de antigüedad e indemnización menos su exención',
     N'REDONDEAR(@PRIMA_ANTIGUEDAD_GRAVADO, 2) + REDONDEAR(@INDEMNIZACION_GRAVADO, 2)'),
    (N'FINIQUITO_INGRESO_ACUMULABLE',
     N'Ingreso acumulable por separación (LISR Art. 95): hasta el último sueldo mensual ordinario',
     N'MIN(@FINIQUITO_SEPARACION_GRAVADO, @ISR174_INGRESO_ORDINARIO)'),
    (N'FINIQUITO_INGRESO_NO_ACUMULABLE',
     N'Ingreso no acumulable por separación (LISR Art. 95): el excedente del último sueldo mensual ordinario',
     N'@FINIQUITO_SEPARACION_GRAVADO - @FINIQUITO_INGRESO_ACUMULABLE'),
    (N'FINIQUITO_TASA_SEPARACION',
     N'Tasa del último sueldo mensual ordinario (LISR Art. 96 penúltimo párrafo): ISR del sueldo entre el sueldo',
     N'SI(@ISR174_INGRESO_ORDINARIO > 0, REDONDEAR(TARIFA_ISR(@ISR174_INGRESO_ORDINARIO) / @ISR174_INGRESO_ORDINARIO, 6), 0)'),
    (N'FINIQUITO_ISR_SEPARACION',
     N'ISR de la separación: diferencia de tarifa por el acumulable más el no acumulable por la tasa del último sueldo',
     N'SI(O(@RETIENE_ISR = 0, @FINIQUITO_SEPARACION_GRAVADO <= 0), 0, REDONDEAR(TARIFA_ISR(@ISR174_INGRESO_ORDINARIO + @FINIQUITO_INGRESO_ACUMULABLE) - TARIFA_ISR(@ISR174_INGRESO_ORDINARIO) + @FINIQUITO_INGRESO_NO_ACUMULABLE * @FINIQUITO_TASA_SEPARACION, 2))'),
    (N'FINIQUITO_ISR',
     N'ISR total del finiquito: pagos ordinarios (Art. 174) más separación (Art. 95)',
     N'@ISR + @FINIQUITO_ISR_SEPARACION'),

    -- === INTEGRACIÓN DEL SALARIO (LSS Art. 27 y 28) ===
    (N'INTEGRACION_FACTOR',
     N'Factor de integración: 1 + días de aguinaldo / 365 + prima vacacional x días de vacaciones / 365 (política vigente)',
     N'REDONDEAR(1 + @DIAS_AGUINALDO_POLITICA / 365 + @PORCENTAJE_PRIMA_VACACIONAL_POLITICA / 100 * @DIAS_VACACIONES_ANIO / 365, 6)'),
    (N'INTEGRACION_SDI',
     N'Salario diario integrado: salario diario x factor de integración',
     N'REDONDEAR(@SD * @INTEGRACION_FACTOR, 4)'),
    (N'INTEGRACION_SBC',
     N'Salario base de cotización: SDI con tope de N UMA (LSS Art. 28)',
     N'MIN(@INTEGRACION_SDI, REDONDEAR(@TOPE_UMA_SBC * @UMA, 4))'),
    (N'BONOS_Y_GRATIFICACIONES',
     N'Bonos o gratificaciones capturados como incidencia; todo gravado',
     N'@BONOS'),

    -- === ISR Y SUBSIDIO ===
    (N'FACTOR_MES',
     N'Factor para llevar la base a mes: 1 en pagos mensuales y 30.4 entre días en periodos menores',
     N'SI(@ES_MENSUAL = 1, 1, REDONDEAR(30.4 / @DIAS_PERIODO, 6))'),
    (N'BASE_MENSUAL_ISR',
     N'Base gravable del periodo llevada a mes',
     N'REDONDEAR(@PERCEPCIONES_GRAVADAS * @FACTOR_MES, 4)'),
    (N'ISR_MENSUAL',
     N'ISR mensual (LISR Art. 96) sobre la tarifa vigente de CatTablaISR',
     N'TARIFA_ISR(@BASE_MENSUAL_ISR)'),
    (N'SUBSIDIO_MENSUAL',
     N'Subsidio mensual de CatTablaSubsidioEmpleo; enero 2026 usa 15.59% de la UMA mensual vigente',
     N'SI(@ES_ESPECIAL = 1, 0, SI(@APLICA_SUBSIDIO = 0, 0, SI(Y(@ANIO_CALCULO = 2026, @MES_CALCULO = 1, SUBSIDIO_EMPLEO(@BASE_MENSUAL_ISR) > 0), REDONDEAR(@UMA_MENSUAL * 0.1559, 2), SUBSIDIO_EMPLEO(@BASE_MENSUAL_ISR))))'),
    (N'ISR_ORDINARIO',
     N'ISR de un periodo ordinario: ISR mensual menos subsidio, regresado a los días del periodo',
     N'REDONDEAR(MAX(@ISR_MENSUAL - @SUBSIDIO_MENSUAL, 0) / @FACTOR_MES, 2)'),
    (N'ISR174_REMUNERACION_MENSUAL',
     N'Art. 174 RLISR, fracción I: remuneración gravada entre 365 por 30.4',
     N'REDONDEAR(REDONDEAR(@PERCEPCIONES_GRAVADAS, 4) * 30.4 / 365, 2)'),
    (N'ISR174_INGRESO_ORDINARIO',
     N'Art. 174 RLISR, fracción II: ingreso ordinario mensual del trabajador (salario diario x 30.4)',
     N'REDONDEAR(@SD * 30.4, 2)'),
    (N'ISR174_DIFERENCIA',
     N'Art. 174 RLISR, fracciones II y III: ISR con la remuneración menos ISR del ingreso ordinario',
     N'MAX(TARIFA_ISR(@ISR174_REMUNERACION_MENSUAL + @ISR174_INGRESO_ORDINARIO) - TARIFA_ISR(@ISR174_INGRESO_ORDINARIO), 0)'),
    (N'ISR174_TASA',
     N'Art. 174 RLISR, fracción V: tasa = diferencia de ISR entre la remuneración mensualizada (por ciento con 2 decimales)',
     N'SI(@ISR174_REMUNERACION_MENSUAL > 0, REDONDEAR(@ISR174_DIFERENCIA / @ISR174_REMUNERACION_MENSUAL, 4), 0)'),
    (N'ISR_ART174',
     N'Art. 174 RLISR, fracción IV: ISR = remuneración gravada x tasa',
     N'REDONDEAR(REDONDEAR(@PERCEPCIONES_GRAVADAS, 4) * @ISR174_TASA, 2)'),
    (N'ISR',
     N'ISR retenido: nada si el trabajador no retiene ISR; art. 174 en periodo especial; tarifa ordinaria en los demás',
     N'SI(@RETIENE_ISR = 0, 0, SI(@ES_ESPECIAL = 1, @ISR_ART174, @ISR_ORDINARIO))'),
    (N'SUBSIDIO',
     N'Excedente de subsidio entregable, únicamente cuando la tabla lo permite',
     N'SI(@ES_ESPECIAL = 1, 0, SI(O(@APLICA_SUBSIDIO = 0, SUBSIDIO_ENTREGABLE(@BASE_MENSUAL_ISR) = 0), 0, REDONDEAR(MAX(@SUBSIDIO_MENSUAL - @ISR_MENSUAL, 0) / @FACTOR_MES, 2)))'),

    -- === CUOTAS Y CRÉDITOS ===
    (N'CUOTA_OBRERA_IMSS',
     N'Cuota obrera IMSS sobre el SBC de los días pagados (CatCuotaIMSS); no se descuenta en periodo especial, si el trabajador no calcula IMSS ni si gana el salario mínimo (LSS Art. 36: la paga íntegra el patrón)',
     N'SI(O(@CALCULA_IMSS = 0, @ES_ESPECIAL = 1, @ES_SALARIO_MINIMO = 1), 0, CUOTA_IMSS_OBRERA(@SBC, REDONDEAR(@DIAS_TRABAJADOS, 2)))'),
    (N'INFONAVIT_PRORRATEO',
     N'Proporción del periodo cubierta por la vigencia del aviso INFONAVIT (alta, suspensión o baja a mitad del periodo)',
     N'SI(@DIAS_CALENDARIO_PERIODO > 0, MIN(@INFONAVIT_DIAS_VIGENTES / @DIAS_CALENDARIO_PERIODO, 1), 0)'),
    (N'INFONAVIT_BRUTO',
     N'Descuento INFONAVIT del periodo antes de topar al saldo: cuota fija, % del SBC o veces salario mínimo por los días pagados, prorrateado por la vigencia del aviso',
     N'REDONDEAR((@INFONAVIT_CUOTA_FIJA + @SBC * @DIAS_TRABAJADOS * @INFONAVIT_PORCENTAJE / 100 + @INFONAVIT_VSM * @SMG * @DIAS_TRABAJADOS) * @INFONAVIT_PRORRATEO, 4)'),
    (N'INFONAVIT',
     N'Crédito INFONAVIT: descuento del periodo sin rebasar el saldo pendiente del crédito; no se descuenta en periodo especial',
     N'SI(@ES_ESPECIAL = 1, 0, SI(@INFONAVIT_SALDO > 0, MIN(@INFONAVIT_BRUTO, @INFONAVIT_SALDO), @INFONAVIT_BRUTO))'),
    (N'FONACOT',
     N'Abono de créditos FONACOT del periodo; no se descuenta en periodo especial',
     N'SI(@ES_ESPECIAL = 1, 0, REDONDEAR(@FONACOT_ABONO, 2))'),
    (N'PRESTAMOS',
     N'Abono de préstamos de la empresa del periodo; no se descuenta en periodo especial',
     N'SI(@ES_ESPECIAL = 1, 0, REDONDEAR(@PRESTAMOS_ABONO, 4))'),
    (N'OTROS_DESCUENTOS',
     N'Descuentos capturados como incidencia',
     N'@DESCUENTOS'),

    -- === PARTICIPACIÓN DE LOS TRABAJADORES EN LAS UTILIDADES (PTU) ===
    -- Recibo: el importe llega como incidencia del concepto 003 (módulo de PTU o captura directa)
    (N'PTU',
     N'PTU pagada en el periodo (incidencia del concepto 003)',
     N'@PTU_CAPTURADA'),
    (N'PTU_TOPE_EXENTO',
     N'Exención de la PTU (LISR Art. 93-XIV): 15 UMA',
     N'REDONDEAR(@TOPE_UMA_PTU * @UMA, 4)'),
    (N'PTU_EXENTO',
     N'Parte exenta de la PTU',
     N'MIN(@PTU, @PTU_TOPE_EXENTO)'),
    (N'PTU_GRAVADO',
     N'Parte gravada de la PTU',
     N'@PTU - @PTU_EXENTO'),
    -- Módulo de PTU, base de cada trabajador (LFT Arts. 123, 124 y 127)
    (N'PTU_DIAS_COMPUTABLES',
     N'Días trabajados en el ejercicio: días con relación laboral menos faltas (LFT Art. 123)',
     N'MAX(@DIAS_RELACION_EJERCICIO - @FALTAS_EJERCICIO, 0)'),
    (N'PTU_SALARIO_BASE',
     N'Salario base del reparto: cuota diaria por días trabajados, sin prestaciones (LFT Art. 124)',
     N'REDONDEAR(@SD * @PTU_DIAS_COMPUTABLES, 2)'),
    (N'PTU_TOPE_INDIVIDUAL',
     N'Tope: tres meses de salario o el promedio de PTU de los últimos tres años, lo que más favorezca (LFT Art. 127-VIII)',
     N'MAX(REDONDEAR(@SD * @PTU_DIAS_TOPE_SALARIO, 2), @PTU_PROMEDIO_3_ANIOS)'),
    (N'PTU_ELEGIBLE',
     N'Participa si trabajó al menos los días mínimos del ejercicio (LFT Art. 127-VII, eventuales: 60 días)',
     N'SI(@PTU_DIAS_COMPUTABLES >= @PTU_DIAS_MINIMOS, 1, 0)'),
    -- Módulo de PTU, reparto: la mitad por días y la mitad por salarios (LFT Art. 123)
    (N'PTU_REPARTO_DIAS',
     N'Parte de la PTU que se reparte por días trabajados',
     N'SI(Y(@PTU_ELEGIBLE_BASE = 1, @PTU_SUMA_DIAS > 0), REDONDEAR(@PTU_MONTO_REPARTIR * @PORCENTAJE_PTU_DIAS / 100 / @PTU_SUMA_DIAS * @PTU_DIAS, 2), 0)'),
    (N'PTU_REPARTO_SALARIO',
     N'Parte de la PTU que se reparte en proporción a los salarios',
     N'SI(Y(@PTU_ELEGIBLE_BASE = 1, @PTU_SUMA_SALARIOS > 0), REDONDEAR(@PTU_MONTO_REPARTIR * (100 - @PORCENTAJE_PTU_DIAS) / 100 / @PTU_SUMA_SALARIOS * @PTU_SALARIO, 2), 0)'),
    (N'PTU_MONTO',
     N'PTU del trabajador con el tope individual; el excedente se suma al reparto del año siguiente (LFT Art. 127-VIII)',
     N'MIN(@PTU_REPARTO_DIAS + @PTU_REPARTO_SALARIO, @PTU_TOPE)'),
    (N'PTU_NETO',
     N'PTU neta estimada si se paga sola en un periodo extraordinario',
     N'REDONDEAR(@PTU_EXENTO, 2) + REDONDEAR(@PTU_GRAVADO, 2) - @ISR'),

    -- === AJUSTE ANUAL DE ISR (LISR Art. 97) ===
    (N'AJUSTE_ANUAL_APLICA',
     N'El patrón calcula el ajuste si el trabajador laboró desde el 1 de enero y hasta diciembre, no rebasó el tope de ingresos y no se le excluyó',
     N'SI(Y(@INICIO_ANTES_EJERCICIO = 1, @ACTIVO_DICIEMBRE = 1, @INGRESOS_ANUALES <= @TOPE_INGRESOS_AJUSTE_ANUAL, @AJUSTE_ANUAL_EXCLUIR = 0, @BASE_GRAVADA_ANUAL > 0), 1, 0)'),
    (N'ISR_ANUAL',
     N'ISR del ejercicio con la tarifa anual (LISR Art. 152) sobre los ingresos gravados del año',
     N'REDONDEAR(TARIFA_ISR_ANUAL(@BASE_GRAVADA_ANUAL), 2)'),
    (N'AJUSTE_ANUAL_DIFERENCIA',
     N'ISR del ejercicio menos el ISR retenido en el año',
     N'REDONDEAR(@ISR_ANUAL - @ISR_RETENIDO_ANUAL, 2)'),
    (N'AJUSTE_ANUAL_A_CARGO',
     N'Diferencia a cargo del trabajador: se retiene como ISR del ejercicio anterior (deducción 101)',
     N'SI(@AJUSTE_ANUAL_APLICA = 1, MAX(@AJUSTE_ANUAL_DIFERENCIA, 0), 0)'),
    (N'AJUSTE_ANUAL_A_FAVOR',
     N'Saldo a favor del trabajador: se compensa como otro pago 004',
     N'SI(@AJUSTE_ANUAL_APLICA = 1, MAX(-@AJUSTE_ANUAL_DIFERENCIA, 0), 0)')
) v (Nombre, Descripcion, Expresion);
GO

-- Fórmulas del importe de las incidencias capturadas (CatConcepto.FormulaId). Reciben la cantidad (@CANTIDAD y, según la
-- unidad del concepto, @DIAS, @HORAS, @PORCENTAJE o @IMPORTE), @SD, @HORAS_JORNADA, @SALARIO_HORA y @FACTOR del concepto.
DECLARE @TipoIncidencia INT = (SELECT TipoFormulaId FROM dbo.CatTipoFormula WHERE Codigo = 'INCIDENCIA');

INSERT INTO dbo.CatFormulaCalculo (TipoFormulaId, Nombre, Descripcion, ExpresionCalculo, VariablesDisponibles, Activa)
VALUES
    (@TipoIncidencia, N'INCIDENCIA_MONTO_FIJO', N'Monto capturado por el factor del concepto',
     N'REDONDEAR(@IMPORTE * @FACTOR, 2)', N'IMPORTE,FACTOR', 1),
    (@TipoIncidencia, N'INCIDENCIA_DIAS', N'Días capturados por sueldo diario y factor del concepto',
     N'REDONDEAR(@DIAS * @SD * @FACTOR, 2)', N'DIAS,SD,FACTOR', 1),
    (@TipoIncidencia, N'INCIDENCIA_HORAS', N'Horas capturadas por sueldo por hora (sueldo diario ÷ horas de la jornada) y factor',
     N'REDONDEAR(@HORAS * @SD / @HORAS_JORNADA * @FACTOR, 2)', N'HORAS,SD,HORAS_JORNADA,FACTOR', 1),
    (@TipoIncidencia, N'INCIDENCIA_PORCENTAJE_SD', N'Porcentaje capturado del sueldo diario por el factor del concepto',
     N'REDONDEAR(@PORCENTAJE * @SD / 100 * @FACTOR, 2)', N'PORCENTAJE,SD,FACTOR', 1);
GO

-- =============================================================================
-- [4/6] LIGAR TODAS LAS FÓRMULAS CON EL CATÁLOGO SAT (RelConceptoFormula)
-- =============================================================================
PRINT '[4/6] Ligando fórmulas a conceptos SAT en RelConceptoFormula...';
GO

INSERT INTO dbo.RelConceptoFormula (ConceptoId, FormulaId, OrdenEjecucion, Activa)
SELECT c.ConceptoId, f.FormulaId, m.Orden, 1
FROM (VALUES
    -- Percepciones ('P'). Las fórmulas en MAYÚSCULAS son las del motor del recibo.
    ('002', 'P', N'AGUINALDO',                               1),
    ('002', 'P', N'AGUINALDO_EXENTO',                        2),
    ('003', 'P', N'PTU',                                     1),
    ('003', 'P', N'PTU_EXENTO',                              2),
    ('005', 'P', N'Fondo de ahorro aportación patronal',     1),
    ('005', 'P', N'Tope exento fondo de ahorro SMG',         2),
    ('006', 'P', N'Caja de ahorro aportación patronal',      1),
    ('010', 'P', N'Premio por puntualidad',                  1),
    ('014', 'P', N'Subsidio por incapacidad empresa',        1),
    ('015', 'P', N'Bono de productividad',                   1),
    ('019', 'P', N'HORAS_EXTRA_DOBLES_IMPORTE',              1),
    ('019', 'P', N'HORAS_EXTRA_TRIPLES_IMPORTE',             2),
    ('020', 'P', N'PRIMA_DOMINICAL',                         1),
    ('020', 'P', N'PRIMA_DOMINICAL_EXENTO',                  2),
    ('021', 'P', N'PRIMA_VACACIONAL',                        1),
    ('021', 'P', N'PRIMA_VACACIONAL_EXENTO',                 2),
    ('022', 'P', N'PRIMA_ANTIGUEDAD',                        1),
    ('022', 'P', N'PRIMA_ANTIGUEDAD_EXENTO',                 2),
    ('022', 'P', N'Prima de antigüedad topada 2 SMG',        3),
    ('023', 'P', N'Pago por separación (20 días por año)',   1),
    ('023', 'P', N'Exención separación e indemnización',     2),
    ('025', 'P', N'INDEMNIZACION',                           1),
    ('025', 'P', N'INDEMNIZACION_EXENTO',                    2),
    ('029', 'P', N'Vales de despensa por día',               1),
    ('029', 'P', N'Vales de despensa tope exento IMSS',      2),
    ('030', 'P', N'Vales de restaurante por día',            1),
    ('031', 'P', N'Vales de gasolina por día',               1),
    ('033', 'P', N'Ayuda para renta por día',                1),
    ('036', 'P', N'Ayuda para transporte por día',           1),
    ('047', 'P', N'Alimentación en especie / comedor',       1),
    ('048', 'P', N'Habitación',                              1),
    ('049', 'P', N'Premio por asistencia',                   1),
    ('054', 'P', N'Días de descanso laborados',              1),
    ('055', 'P', N'Días de descanso obligatorios laborados', 1),

    -- Deducciones ('D')
    ('006', 'D', N'Descuento por incapacidad',               1),
    ('007', 'D', N'Pensión alimenticia porcentaje',          1),
    ('008', 'D', N'Descuento por renta habitación empresa',  1),
    ('010', 'D', N'Crédito INFONAVIT porcentaje SBC',        1),
    ('010', 'D', N'Crédito INFONAVIT factor VSM/UMI',        2),
    ('018', 'D', N'Fondo de ahorro retención trabajador',    1),
    ('018', 'D', N'Caja de ahorro retención trabajador',     2),
    ('019', 'D', N'Cuota sindical porcentaje',               1),
    ('020', 'D', N'Descuento por ausentismo',                1),
    ('020', 'D', N'Descuento por retardo en horas',          2),
    ('022', 'D', N'Impuesto local sobre nómina / cedular',   1),
    ('023', 'D', N'Aportación voluntaria AFORE / retiro',    1)
) m (ClaveSAT, TipoConcepto, Formula, Orden)
JOIN dbo.CatConcepto c
  ON c.ClaveSAT = m.ClaveSAT AND c.TipoConcepto = m.TipoConcepto
JOIN dbo.CatFormulaCalculo f
  ON f.Nombre = m.Formula;
GO

-- Renglones automáticos del recibo: concepto SAT, texto y la fórmula (o dato) de su importe, su parte exenta y su cantidad.
-- El renglón aparece cuando su importe redondeado a centavos es mayor a cero; lo gravado es el importe menos lo exento.
INSERT INTO dbo.CatReciboRenglon (Orden, ConceptoId, Descripcion, FormulaImporte, FormulaExento, VariableCantidad, CodigosOrigen)
SELECT r.Orden, c.ConceptoId, r.Descripcion, r.FormulaImporte, r.FormulaExento, r.VariableCantidad, r.CodigosOrigen
FROM (VALUES
    -- Percepciones y otros pagos
    ( 10, 'P', '001', N'Sueldos, Salarios Rayas y Jornales',                    N'SUELDO_SIN_VACACIONES',       N'SUELDO_EXENTO',             N'DIAS_SUELDO_SIN_VACACIONES', NULL),
    ( 12, 'P', '046', N'Ingresos asimilados a salarios (régimen SAT 06)',         N'ASIMILADO_06_IMPORTE',        NULL,                         N'DIAS_ASIMILADO_06',          NULL),
    ( 15, 'P', '001', N'Sueldo de vacaciones',                                  N'VACACIONES_SUELDO_PERIODO',   N'VACACIONES_SUELDO_EXENTO',  N'DIAS_VACACIONES_PERIODO', NULL),
    ( 20, 'P', '001', N'Séptimo día (proporcional)',                            N'SEPTIMO_DIA',                 N'SEPTIMO_DIA_EXENTO',        N'DIAS_SEPTIMO',            NULL),
    ( 30, 'P', '019', N'Horas Extra Dobles',                                    N'HORAS_EXTRA_DOBLES_IMPORTE',  N'HORAS_EXTRA_EXENTO',        N'HORAS_EXTRA_DOBLES',      N'HE_DOBLE'),
    ( 40, 'P', '019', N'Horas Extra Triples',                                   N'HORAS_EXTRA_TRIPLES_IMPORTE', NULL,                         N'HORAS_EXTRA_TRIPLES',     N'HE_TRIPLE'),
    ( 50, 'P', '020', N'Prima Dominical',                                       N'PRIMA_DOMINICAL',             N'PRIMA_DOMINICAL_EXENTO',    N'DIAS_PRIMA_DOMINICAL',    N'PRIMA_DOM'),
    ( 60, 'P', '002', N'Gratificación Anual (Aguinaldo)',                       N'AGUINALDO',                   N'AGUINALDO_EXENTO',          N'DIAS_AGUINALDO',          NULL),
    ( 65, 'P', '003', N'Participación de los Trabajadores en las Utilidades',   N'PTU',                         N'PTU_EXENTO',                NULL,                       NULL),
    ( 70, 'P', '021', N'Prima Vacacional',                                      N'PRIMA_VACACIONAL',            N'PRIMA_VACACIONAL_EXENTO',   N'DIAS_PRIMA_VACACIONAL',   NULL),
    ( 80, 'P', '022', N'Prima de Antigüedad',                                   N'PRIMA_ANTIGUEDAD',            N'PRIMA_ANTIGUEDAD_EXENTO',   N'DIAS_ANTIGUEDAD',         NULL),
    ( 90, 'P', '025', N'Indemnizaciones',                                       N'INDEMNIZACION',               N'INDEMNIZACION_EXENTO',      N'DIAS_INDEMNIZACION',      NULL),
    (100, 'P', '038', N'Pago adicional por día festivo laborado (Art. 75 LFT)', N'FESTIVO_LABORADO',            N'FESTIVO_LABORADO_EXENTO',   N'DIAS_FESTIVOS_PAGADOS',   N'DIAS_FESTIVOS'),
    (110, 'P', '038', N'Bono o gratificación',                                  N'BONOS_Y_GRATIFICACIONES',     NULL,                         NULL,                       N'BONO'),
    (120, 'O', '002', N'Subsidio para el Empleo Efectivamente Entregado',       N'SUBSIDIO',                    N'SUBSIDIO',                  NULL,                       NULL),
    -- Deducciones
    (200, 'D', '002', N'ISR Retenido',                                          N'ISR',                         NULL,                         NULL,                       NULL),
    (210, 'D', '001', N'Seguridad Social (Cuota Obrera IMSS)',                  N'CUOTA_OBRERA_IMSS',           NULL,                         NULL,                       NULL),
    (220, 'D', '010', N'Crédito INFONAVIT (Pago por crédito de vivienda)',      N'INFONAVIT',                   NULL,                         NULL,                       NULL),
    (230, 'D', '011', N'Pago de abonos INFONACOT',                              N'FONACOT',                     NULL,                         NULL,                       NULL),
    (240, 'D', '012', N'Anticipo / Préstamo Empresa (Anticipo de salarios)',    N'PRESTAMOS',                   NULL,                         NULL,                       NULL),
    (250, 'D', '004', N'Otros descuentos',                                      N'OTROS_DESCUENTOS',            NULL,                         NULL,                       N'DESCUENTO')
) r (Orden, TipoConcepto, ClaveSAT, Descripcion, FormulaImporte, FormulaExento, VariableCantidad, CodigosOrigen)
JOIN dbo.CatConcepto c
  ON c.ClaveSAT = r.ClaveSAT AND c.TipoConcepto = r.TipoConcepto;

IF (SELECT COUNT(*) FROM dbo.CatReciboRenglon) <> 21
    THROW 51060, 'No se pudieron sembrar todos los renglones del recibo: falta algún concepto SAT en CatConcepto.', 1;
GO

-- =============================================================================
-- [5/6] ACTUALIZAR UNIDADES DE MEDIDA, FACTORES Y FORMA DE CÁLCULO
-- =============================================================================
PRINT '[5/6] Configurando unidades de medida y reglas fiscales en CatConcepto...';
GO

-- Horas extra
UPDATE dbo.CatConcepto
SET EsIncidencia = 1, FormaCalculo = 'HORAS', FactorMultiplicador = 2, ClaveUnidadSAT = N'HUR'
WHERE TipoConcepto = 'P' AND ClaveSAT = '019';

-- Percepciones cuantificadas en DÍAS
UPDATE dbo.CatConcepto
SET EsIncidencia = 1, FormaCalculo = 'DIAS', ClaveUnidadSAT = N'DAY'
WHERE TipoConcepto = 'P'
  AND ClaveSAT IN ('002','005','006','010','014','015','020','021','022','023','025','029','030','031','033','036','047','048','049','054','055');

-- Deducciones cuantificadas en DÍAS
UPDATE dbo.CatConcepto
SET EsIncidencia = 1, FormaCalculo = 'DIAS', ClaveUnidadSAT = N'DAY'
WHERE TipoConcepto = 'D'
  AND ClaveSAT IN ('006','020');

-- Deducciones cuantificadas por PORCENTAJE_SD
UPDATE dbo.CatConcepto
SET EsIncidencia = 1, FormaCalculo = 'PORCENTAJE_SD', ClaveUnidadSAT = N'ACT'
WHERE TipoConcepto = 'D'
  AND ClaveSAT IN ('007','008','010','018','019','022','023');

-- Resto de Percepciones y Deducciones no base: capturables como incidencia (monto fijo si no tienen otra forma de cálculo)
UPDATE dbo.CatConcepto
SET EsIncidencia = 1, FormaCalculo = ISNULL(FormaCalculo, 'MONTO_FIJO')
WHERE TipoConcepto IN ('P','D')
  AND EsBase = 0
  AND EsIncidencia = 0;

-- PTU (003): importe que envía el módulo de PTU; el renglón del recibo separa la parte exenta (15 UMA)
UPDATE dbo.CatConcepto
SET EsIncidencia = 1, FormaCalculo = 'MONTO_FIJO', ClaveUnidadSAT = N'ACT'
WHERE TipoConcepto = 'P' AND ClaveSAT = '003';

-- Saldo a favor del ajuste anual (otro pago 004): lo registra el módulo de ajuste anual como importe fijo
UPDATE dbo.CatConcepto
SET EsIncidencia = 1, FormaCalculo = 'MONTO_FIJO', ClaveUnidadSAT = N'ACT'
WHERE TipoConcepto = 'O' AND ClaveSAT = '004';

-- Días de descanso y festivos laborados (SAT 054 y 055 - vigentes 2026, 100% gravados)
UPDATE dbo.CatConcepto
SET FactorMultiplicador = 2, EsGravado = 1
WHERE TipoConcepto = 'P' AND ClaveSAT IN ('054','055');
GO

-- Fórmula del importe de cada incidencia: la que ya tenía (por nombre) o la genérica de su unidad de captura.
UPDATE c SET FormulaId = f.FormulaId
FROM dbo.CatConcepto c
JOIN #FormulaConcepto x ON x.ConceptoId = c.ConceptoId
JOIN dbo.CatFormulaCalculo f ON f.Nombre = x.Nombre AND f.Activa = 1;

UPDATE c SET FormulaId = f.FormulaId
FROM dbo.CatConcepto c
JOIN dbo.CatFormulaCalculo f ON f.Nombre = N'INCIDENCIA_' + c.FormaCalculo AND f.Activa = 1
WHERE c.EsIncidencia = 1 AND c.FormulaId IS NULL;

IF EXISTS (SELECT 1 FROM dbo.CatConcepto WHERE EsIncidencia = 1 AND Activo = 1 AND FormulaId IS NULL)
    THROW 51061, 'Hay conceptos de incidencia sin fórmula de importe en CatFormulaCalculo.', 1;
DROP TABLE #FormulaConcepto;
GO

-- =============================================================================
-- [6/6] PARÁMETROS GLOBALES POR DEFECTO EN RelParametroCalculo
-- =============================================================================
PRINT '[6/6] Sembrando parámetros globales por defecto en RelParametroCalculo...';
GO

INSERT INTO dbo.RelParametroCalculo (Nombre, Valor, Activo)
SELECT v.Nombre, v.Valor, 1
FROM (VALUES
    ('PORCENTAJE_PRIMA_DOMINICAL',     CAST(25.00 AS DECIMAL(18,6))), -- LFT Art. 71
    ('TOPE_UMA_PRIMA_DOMINICAL',       CAST(1.00  AS DECIMAL(18,6))), -- LISR Art. 93-XIV
    ('FACTOR_HORAS_EXTRA_DOBLE',       CAST(2.00  AS DECIMAL(18,6))), -- LFT Art. 67
    ('FACTOR_HORAS_EXTRA_TRIPLE',      CAST(3.00  AS DECIMAL(18,6))), -- LFT Art. 68
    ('PORCENTAJE_PRIMA_VACACIONAL',    CAST(25.00 AS DECIMAL(18,6))), -- LFT Art. 80
    ('TOPE_UMA_AGUINALDO',             CAST(30.00 AS DECIMAL(18,6))), -- LISR Art. 93-XIV
    ('TOPE_UMA_PRIMA_VACACIONAL',      CAST(15.00 AS DECIMAL(18,6))), -- LISR Art. 93-XIV
    ('FACTOR_DIA_DESCANSO_LABORADO',   CAST(2.00  AS DECIMAL(18,6))), -- LFT Art. 73 (SAT 054)
    ('FACTOR_DIA_FESTIVO_LABORADO',    CAST(2.00  AS DECIMAL(18,6))), -- LFT Art. 75 (SAT 055)
    ('FACTOR_TOPE_PRIMA_ANTIGUEDAD',   CAST(2.00  AS DECIMAL(18,6))), -- LFT Art. 162/486 (2 SMG)
    ('TOPE_UMA_EXENCION_SEPARACION',   CAST(90.00 AS DECIMAL(18,6))), -- LISR Art. 93-XIII (90 UMA/año)
    ('TOPE_UMA_SBC',                   CAST(25.00 AS DECIMAL(18,6))), -- LSS Art. 28 (25 UMA)
    ('TOPE_UMA_PTU',                   CAST(15.00 AS DECIMAL(18,6))), -- LISR Art. 93-XIV (15 UMA)
    ('TOPE_UMA_VALES_DESPENSA_IMSS',   CAST(0.40  AS DECIMAL(18,6))), -- LSS Art. 27-VI (40% UMA)
    ('PORCENTAJE_VALES_DESPENSA',      CAST(10.00 AS DECIMAL(18,6))), -- Configurable por empresa
    ('PORCENTAJE_VALES_RESTAURANTE',   CAST(10.00 AS DECIMAL(18,6))), -- Configurable por empresa
    ('PORCENTAJE_FONDO_AHORRO',        CAST(13.00 AS DECIMAL(18,6))), -- LISR Art. 93-XI (máx 13%)
    ('PORCENTAJE_CAJA_AHORRO',         CAST(10.00 AS DECIMAL(18,6))), -- Configurable por empresa
    ('FACTOR_TOPE_FONDO_AHORRO_SMG',   CAST(1.30  AS DECIMAL(18,6))), -- LISR Art. 93-XI (1.3 SMG)
    ('PORCENTAJE_PREMIO_PUNTUALIDAD',  CAST(10.00 AS DECIMAL(18,6))), -- LSS Art. 27-VII (tope 10% SBC)
    ('PORCENTAJE_PREMIO_ASISTENCIA',   CAST(10.00 AS DECIMAL(18,6))), -- LSS Art. 27-VII (tope 10% SBC)
    ('PORCENTAJE_BONO_PRODUCTIVIDAD',  CAST(10.00 AS DECIMAL(18,6))), -- Configurable por empresa
    ('PORCENTAJE_CUOTA_SINDICAL',      CAST(2.00  AS DECIMAL(18,6))), -- Configurable por empresa
    ('PORCENTAJE_ALIMENTACION_IMSS',   CAST(20.00 AS DECIMAL(18,6))), -- LSS Art. 27-V (20% UMA)
    ('PORCENTAJE_HABITACION_IMSS',     CAST(20.00 AS DECIMAL(18,6))), -- LSS Art. 27-V (20% UMA)
    ('PTU_DIAS_MINIMOS',               CAST(60.00 AS DECIMAL(18,6))), -- LFT Art. 127-VII (eventuales)
    ('PTU_DIAS_TOPE_SALARIO',          CAST(90.00 AS DECIMAL(18,6))), -- LFT Art. 127-VIII (tres meses de salario)
    ('PORCENTAJE_PTU_DIAS',            CAST(50.00 AS DECIMAL(18,6))), -- LFT Art. 123 (mitad por días, mitad por salarios)
    ('TOPE_INGRESOS_AJUSTE_ANUAL',     CAST(400000.00 AS DECIMAL(18,6))), -- LISR Art. 97 (ingresos que obligan a declarar)
    ('AJUSTE_ANUAL_EXCLUIR',           CAST(0.00  AS DECIMAL(18,6)))  -- 1 por trabajador que presentará su propia declaración
) v (Nombre, Valor)
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.RelParametroCalculo p
    WHERE p.Nombre = v.Nombre
      AND p.EmpresaId IS NULL
      AND p.PeriodoId IS NULL
      AND p.EmpleadoId IS NULL
);
GO

-- =============================================================================
-- VERIFICACIÓN FINAL
-- =============================================================================
SELECT
    c.TipoConcepto,
    c.ClaveSAT,
    c.Descripcion       AS ConceptoSAT,
    c.FormaCalculo,
    c.ClaveUnidadSAT,
    rf.OrdenEjecucion,
    f.Nombre            AS FormulaAsignada,
    f.ExpresionCalculo,
    f.VariablesDisponibles
FROM dbo.CatConcepto c
LEFT JOIN dbo.RelConceptoFormula rf ON rf.ConceptoId = c.ConceptoId AND rf.Activa = 1
LEFT JOIN dbo.CatFormulaCalculo f   ON f.FormulaId = rf.FormulaId AND f.Activa = 1
WHERE c.TipoConcepto IN ('P','D','O')
ORDER BY c.TipoConcepto, c.ClaveSAT, rf.OrdenEjecucion;
GO

-- ==============================================================================
-- NomiMex - Sección 5: datos iniciales para operar la aplicación de escritorio
-- Es idempotente.
--   1. Reglas operativas y catálogos de apoyo (jornadas, periodicidades, riesgo, incapacidad, bancos,
--      formas de pago, motivos de cancelación, relaciones CFDI).
--   2. UMA, salarios mínimos y escala legal de vacaciones.
--   3. Roles y permisos.
--   4. Ejercicio fiscal del año en curso, días festivos de ley y tarifas ISR, subsidio e IMSS.
--   5. Usuario administrador inicial (rol SUPERADMIN).
-- Credenciales iniciales:  usuario = admin   contraseña = Admin#2026Nomi
-- (el sistema obliga a cambiarla en el primer inicio de sesión)
-- ==============================================================================
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

PRINT ' [1/5] Reglas operativas y catálogos de apoyo...';
GO

-- Reglas operativas ligadas a los catálogos SAT (solo para las claves que existan)
INSERT INTO dbo.CatReglaTipoJornada (TipoJornadaId, Aplicacion, HorasMaximasLegal)
SELECT v.Id, v.Aplicacion, v.Horas
FROM (VALUES
    (1,  N'Comprendida entre las 6:00 y las 20:00 horas (Máximo 8 horas diarias)', 8.00),
    (2,  N'Comprendida entre las 20:00 y las 6:00 horas (Máximo 7 horas diarias)', 7.00),
    (3,  N'Comprende periodos de tiempo de las jornadas diurna y nocturna (Máximo 7.5 horas)', 7.50),
    (4,  N'Pago por cada hora laborada pactada', 8.00),
    (5,  N'Jornada menor a la legal por acuerdo', 6.00),
    (6,  N'Se laboran las horas de corrido, con al menos media hora de descanso', 8.00),
    (7,  N'La jornada se divide en dos periodos', 8.00),
    (8,  N'Trabajadores que rotan de horario periódicamente', 8.00),
    (99, N'Cualquier esquema que no encaje en las descripciones anteriores', NULL)
) v (Id, Aplicacion, Horas)
INNER JOIN dbo.CatSatTipoJornada s ON s.TipoJornadaId = v.Id
WHERE NOT EXISTS (SELECT 1 FROM dbo.CatReglaTipoJornada r WHERE r.TipoJornadaId = v.Id);

INSERT INTO dbo.CatReglaPeriodicidadPago (PeriodicidadPagoId, DiasBase)
SELECT v.Id, v.DiasBase
FROM (VALUES (1, NULL), (2, 7.00), (3, 14.00), (4, 15.00), (5, 30.00), (6, NULL), (7, NULL), (8, NULL), (9, NULL), (10, 10.00), (99, NULL)) v (Id, DiasBase)
INNER JOIN dbo.CatSatPeriodicidadPago s ON s.PeriodicidadPagoId = v.Id
WHERE NOT EXISTS (SELECT 1 FROM dbo.CatReglaPeriodicidadPago r WHERE r.PeriodicidadPagoId = v.Id);

INSERT INTO dbo.CatReglaRiesgoPuesto (RiesgoPuestoId, Clase, PrimaMedia, PrimaMinima, PrimaMaxima)
SELECT v.Id, v.Clase, v.Media, v.Minima, v.Maxima
FROM (VALUES
    (1, 'I',   0.0054355, 0.00500, 0.15000),
    (2, 'II',  0.0113065, 0.00500, 0.15000),
    (3, 'III', 0.0259840, 0.00500, 0.15000),
    (4, 'IV',  0.0465325, 0.00500, 0.15000),
    (5, 'V',   0.0758875, 0.00500, 0.15000)
) v (Id, Clase, Media, Minima, Maxima)
INNER JOIN dbo.CatSatRiesgoPuesto s ON s.RiesgoPuestoId = v.Id
WHERE NOT EXISTS (SELECT 1 FROM dbo.CatReglaRiesgoPuesto r WHERE r.RiesgoPuestoId = v.Id);

INSERT INTO dbo.CatReglaTipoIncapacidad (TipoIncapacidadId, PorcentajePago, DiasEspera, PagaPatron)
SELECT v.Id, v.Porcentaje, v.DiasEspera, v.PagaPatron
FROM (VALUES (1, 100.00, 0, 0), (2, 60.00, 3, 1), (3, 100.00, 0, 0), (4, 60.00, 0, 0)) v (Id, Porcentaje, DiasEspera, PagaPatron)
INNER JOIN dbo.CatSatTipoIncapacidad s ON s.TipoIncapacidadId = v.Id
WHERE NOT EXISTS (SELECT 1 FROM dbo.CatReglaTipoIncapacidad r WHERE r.TipoIncapacidadId = v.Id);
GO

-- 10. Respaldo para instalaciones anteriores al sembrado en NomiMex_Instalacion.sql.
IF NOT EXISTS (SELECT 1 FROM dbo.CatSatMotivoCancelacion)
INSERT INTO dbo.CatSatMotivoCancelacion (MotivoCancelacionId, Clave, Descripcion, FechaInicioVigencia, FechaFinVigencia, Activo) VALUES
(1, '01', N'Comprobantes emitidos con errores con relación', '2022-01-01', NULL, 1),
(2, '02', N'Comprobantes emitidos con errores sin relación', '2022-01-01', NULL, 1),
(3, '03', N'No se llevó a cabo la operación', '2022-01-01', NULL, 1),
(4, '04', N'Operación nominativa relacionada en una factura global', '2022-01-01', NULL, 1);
GO

-- 13. CatSatBanco
IF NOT EXISTS (SELECT 1 FROM dbo.CatSatBanco)
INSERT INTO dbo.CatSatBanco (BancoId, Clave, Descripcion, RazonSocial, FechaInicioVigencia, FechaFinVigencia, Activo) VALUES
(2,'002',N'BANAMEX',N'Banco Nacional de México, S.A., Institución de Banca Múltiple, Grupo Financiero Banamex','2017-01-01',NULL,1),
(6,'006',N'BANCOMEXT',N'Banco Nacional de Comercio Exterior, Sociedad Nacional de Crédito, Institución de Banca de Desarrollo','2017-01-01',NULL,1),
(9,'009',N'BANOBRAS',N'Banco Nacional de Obras y Servicios Públicos, Sociedad Nacional de Crédito, Institución de Banca de Desarrollo','2017-01-01',NULL,1),
(12,'012',N'BBVA BANCOMER',N'BBVA Bancomer, S.A., Institución de Banca Múltiple, Grupo Financiero BBVA Bancomer','2017-01-01',NULL,1),
(14,'014',N'SANTANDER',N'Banco Santander (México), S.A., Institución de Banca Múltiple, Grupo Financiero Santander','2017-01-01',NULL,1),
(19,'019',N'BANJERCITO',N'Banco Nacional del Ejército, Fuerza Aérea y Armada, Sociedad Nacional de Crédito, Institución de Banca de Desarrollo','2017-01-01',NULL,1),
(21,'021',N'HSBC',N'HSBC México, S.A., institución De Banca Múltiple, Grupo Financiero HSBC','2017-01-01',NULL,1),
(30,'030',N'BAJIO',N'Banco del Bajío, S.A., Institución de Banca Múltiple','2017-01-01',NULL,1),
(32,'032',N'IXE',N'IXE Banco, S.A., Institución de Banca Múltiple, IXE Grupo Financiero','2017-01-01','2017-08-13',0),
(36,'036',N'INBURSA',N'Banco Inbursa, S.A., Institución de Banca Múltiple, Grupo Financiero Inbursa','2017-01-01',NULL,1),
(37,'037',N'INTERACCIONES',N'Banco Interacciones, S.A., Institución de Banca Múltiple','2017-01-01',NULL,1),
(42,'042',N'MIFEL',N'Banca Mifel, S.A., Institución de Banca Múltiple, Grupo Financiero Mifel','2017-01-01',NULL,1),
(44,'044',N'SCOTIABANK',N'Scotiabank Inverlat, S.A.','2017-01-01',NULL,1),
(58,'058',N'BANREGIO',N'Banco Regional de Monterrey, S.A., Institución de Banca Múltiple, Banregio Grupo Financiero','2017-01-01',NULL,1),
(59,'059',N'INVEX',N'Banco Invex, S.A., Institución de Banca Múltiple, Invex Grupo Financiero','2017-01-01',NULL,1),
(60,'060',N'BANSI',N'Bansi, S.A., Institución de Banca Múltiple','2017-01-01',NULL,1),
(62,'062',N'AFIRME',N'Banca Afirme, S.A., Institución de Banca Múltiple','2017-01-01',NULL,1),
(72,'072',N'BANORTE/IXE',N'Banco Mercantil del Norte, S.A., Institución de Banca Múltiple, Grupo Financiero Banorte','2017-01-01',NULL,1),
(102,'102',N'THE ROYAL BANK',N'The Royal Bank of Scotland México, S.A., Institución de Banca Múltiple','2017-01-01',NULL,1),
(103,'103',N'AMERICAN EXPRESS',N'American Express Bank (México), S.A., Institución de Banca Múltiple','2017-01-01',NULL,1),
(106,'106',N'BAMSA',N'Bank of America México, S.A., Institución de Banca Múltiple, Grupo Financiero Bank of America','2017-01-01',NULL,1),
(108,'108',N'TOKYO',N'Bank of Tokyo-Mitsubishi UFJ (México), S.A.','2017-01-01',NULL,1),
(110,'110',N'JP MORGAN',N'Banco J.P. Morgan, S.A., Institución de Banca Múltiple, J.P. Morgan Grupo Financiero','2017-01-01',NULL,1),
(112,'112',N'BMONEX',N'Banco Monex, S.A., Institución de Banca Múltiple','2017-01-01',NULL,1),
(113,'113',N'VE POR MAS',N'Banco Ve Por Mas, S.A. Institución de Banca Múltiple','2017-01-01',NULL,1),
(116,'116',N'ING',N'ING Bank (México), S.A., Institución de Banca Múltiple, ING Grupo Financiero','2017-01-01','2017-08-13',0),
(124,'124',N'DEUTSCHE',N'Deutsche Bank México, S.A., Institución de Banca Múltiple','2017-01-01',NULL,1),
(126,'126',N'CREDIT SUISSE',N'Banco Credit Suisse (México), S.A. Institución de Banca Múltiple, Grupo Financiero Credit Suisse (México)','2017-01-01',NULL,1),
(127,'127',N'AZTECA',N'Banco Azteca, S.A. Institución de Banca Múltiple','2017-01-01',NULL,1),
(128,'128',N'AUTOFIN',N'Banco Autofin México, S.A. Institución de Banca Múltiple','2017-01-01',NULL,1),
(129,'129',N'BARCLAYS',N'Barclays Bank México, S.A., Institución de Banca Múltiple, Grupo Financiero Barclays México','2017-01-01',NULL,1),
(130,'130',N'COMPARTAMOS',N'Banco Compartamos, S.A., Institución de Banca Múltiple','2017-01-01',NULL,1),
(131,'131',N'BANCO FAMSA',N'Banco Ahorro Famsa, S.A., Institución de Banca Múltiple','2017-01-01',NULL,1),
(132,'132',N'BMULTIVA',N'Banco Multiva, S.A., Institución de Banca Múltiple, Multivalores Grupo Financiero','2017-01-01',NULL,1),
(133,'133',N'ACTINVER',N'Banco Actinver, S.A. Institución de Banca Múltiple, Grupo Financiero Actinver','2017-01-01',NULL,1),
(134,'134',N'WAL-MART',N'Banco Wal-Mart de México Adelante, S.A., Institución de Banca Múltiple','2017-01-01',NULL,1),
(135,'135',N'NAFIN',N'Nacional Financiera, Sociedad Nacional de Crédito, Institución de Banca de Desarrollo','2017-01-01',NULL,1),
(136,'136',N'INTERBANCO',N'Inter Banco, S.A. Institución de Banca Múltiple','2017-01-01',NULL,1),
(137,'137',N'BANCOPPEL',N'BanCoppel, S.A., Institución de Banca Múltiple','2017-01-01',NULL,1),
(138,'138',N'ABC CAPITAL',N'ABC Capital, S.A., Institución de Banca Múltiple','2017-01-01',NULL,1),
(139,'139',N'UBS BANK',N'UBS Bank México, S.A., Institución de Banca Múltiple, UBS Grupo Financiero','2017-01-01',NULL,1),
(140,'140',N'CONSUBANCO',N'Consubanco, S.A. Institución de Banca Múltiple','2017-01-01',NULL,1),
(141,'141',N'VOLKSWAGEN',N'Volkswagen Bank, S.A., Institución de Banca Múltiple','2017-01-01',NULL,1),
(143,'143',N'CIBANCO',N'CIBanco, S.A.','2017-01-01',NULL,1),
(145,'145',N'BBASE',N'Banco Base, S.A., Institución de Banca Múltiple','2017-01-01',NULL,1),
(166,'166',N'BANSEFI',N'Banco del Ahorro Nacional y Servicios Financieros, Sociedad Nacional de Crédito, Institución de Banca de Desarrollo','2017-01-01',NULL,1),
(168,'168',N'HIPOTECARIA FEDERAL',N'Sociedad Hipotecaria Federal, Sociedad Nacional de Crédito, Institución de Banca de Desarrollo','2017-01-01',NULL,1),
(600,'600',N'MONEXCB',N'Monex Casa de Bolsa, S.A. de C.V. Monex Grupo Financiero','2017-01-01',NULL,1),
(601,'601',N'GBM',N'GBM Grupo Bursátil Mexicano, S.A. de C.V. Casa de Bolsa','2017-01-01',NULL,1),
(602,'602',N'MASARI',N'Masari Casa de Bolsa, S.A.','2017-01-01',NULL,1),
(605,'605',N'VALUE',N'Value, S.A. de C.V. Casa de Bolsa','2017-01-01',NULL,1),
(606,'606',N'ESTRUCTURADORES',N'Estructuradores del Mercado de Valores, S.A. de C.V., Casa de Bolsa','2017-01-01',NULL,1),
(607,'607',N'TIBER',N'Casa de Cambio Tiber, S.A. de C.V.','2017-01-01',NULL,1),
(608,'608',N'VECTOR',N'Vector Casa de Bolsa, S.A. de C.V.','2017-01-01',NULL,1),
(610,'610',N'B&B',N'B y B, Casa de Cambio, S.A. de C.V.','2017-01-01',NULL,1),
(614,'614',N'ACCIVAL',N'Acciones y Valores Banamex, S.A. de C.V., Casa de Bolsa','2017-01-01',NULL,1),
(615,'615',N'MERRILL LYNCH',N'Merrill Lynch México, S.A. de C.V. Casa de Bolsa','2017-01-01',NULL,1),
(616,'616',N'FINAMEX',N'Casa de Bolsa Finamex, S.A. de C.V.','2017-01-01',NULL,1),
(617,'617',N'VALMEX',N'Valores Mexicanos Casa de Bolsa, S.A. de C.V.','2017-01-01',NULL,1),
(618,'618',N'UNICA',N'Unica Casa de Cambio, S.A. de C.V.','2017-01-01',NULL,1),
(619,'619',N'MAPFRE',N'MAPFRE Tepeyac, S.A.','2017-01-01',NULL,1),
(620,'620',N'PROFUTURO',N'Profuturo G.N.P., S.A. de C.V., Afore','2017-01-01',NULL,1),
(621,'621',N'CB ACTINVER',N'Actinver Casa de Bolsa, S.A. de C.V.','2017-01-01',NULL,1),
(622,'622',N'OACTIN',N'OPERADORA ACTINVER, S.A. DE C.V.','2017-01-01',NULL,1),
(623,'623',N'SKANDIA',N'Skandia Vida, S.A. de C.V.','2017-01-01',NULL,1),
(626,'626',N'CBDEUTSCHE',N'Deutsche Securities, S.A. de C.V. CASA DE BOLSA','2017-01-01',NULL,1),
(627,'627',N'ZURICH',N'Zurich Compañía de Seguros, S.A.','2017-01-01',NULL,1),
(628,'628',N'ZURICHVI',N'Zurich Vida, Compañía de Seguros, S.A.','2017-01-01',NULL,1),
(629,'629',N'SU CASITA',N'Hipotecaria Su Casita, S.A. de C.V. SOFOM ENR','2017-01-01',NULL,1),
(630,'630',N'CB INTERCAM',N'Intercam Casa de Bolsa, S.A. de C.V.','2017-01-01',NULL,1),
(631,'631',N'CI BOLSA',N'CI Casa de Bolsa, S.A. de C.V.','2017-01-01',NULL,1),
(632,'632',N'BULLTICK C.B.',N'Bulltick Casa de Bolsa, S.A., de C.V.','2017-01-01',NULL,1),
(633,'633',N'STERLING',N'Sterling Casa de Cambio, S.A. de C.V.','2017-01-01',NULL,1),
(634,'634',N'FINCOMUN',N'Fincomún, Servicios Financieros Comunitarios, S.A. de C.V.','2017-01-01',NULL,1),
(636,'636',N'HDI SEGUROS',N'HDI Seguros, S.A. de C.V.','2017-01-01',NULL,1),
(637,'637',N'ORDER',N'OrderExpress Casa de Cambio, S.A. de C.V','2017-01-01',NULL,1),
(638,'638',N'AKALA',N'Akala, S.A. de C.V., Sociedad Financiera Popular','2017-01-01',NULL,1),
(640,'640',N'CB J.P. MORGAN',N'J.P. Morgan Casa de Bolsa, S.A. de C.V. J.P. Morgan Grupo Financiero','2017-01-01',NULL,1),
(642,'642',N'REFORMA',N'Operadora de Recursos Reforma, S.A. de C.V., S.F.P.','2017-01-01',NULL,1),
(646,'646',N'STP',N'Sistema de Transferencias y Pagos STP, S.A. de C.V.SOFOM ENR','2017-01-01',NULL,1),
(647,'647',N'TELECOMM',N'Telecomunicaciones de México, Organismo Público Descentralizado','2017-01-01',NULL,1),
(648,'648',N'EVERCORE',N'Evercore Casa de Bolsa, S.A. de C.V.','2017-01-01',NULL,1),
(649,'649',N'SKANDIA',N'Skandia Operadora de Fondos, S.A. de C.V.','2017-01-01',NULL,1),
(651,'651',N'SEGMTY',N'Seguros Monterrey New York Life, S.A de C.V.','2017-01-01',NULL,1),
(652,'652',N'ASEA',N'Solución Asea, S.A. de C.V., Sociedad Financiera Popular','2017-01-01',NULL,1),
(653,'653',N'KUSPIT',N'Kuspit Casa de Bolsa, S.A. de C.V.','2017-01-01',NULL,1),
(655,'655',N'SOFIEXPRESS',N'J.P. SOFIEXPRESS, S.A. de C.V., S.F.P.','2017-01-01',NULL,1),
(656,'656',N'UNAGRA',N'UNAGRA, S.A. de C.V., S.F.P.','2017-01-01',NULL,1),
(659,'659',N'OPCIONES EMPRESARIALES DEL NOROESTE',N'OPCIONES EMPRESARIALES DEL NORESTE, S.A. DE C.V., S.F.P.','2017-01-01',NULL,1),
(670,'670',N'LIBERTAD',N'Libertad Servicios Financieros, S.A. De C.V.','2017-01-01',NULL,1),
(901,'901',N'CLS',N'Cls Bank International','2017-01-01',NULL,1),
(902,'902',N'INDEVAL',N'SD. Indeval, S.A. de C.V.','2017-01-01',NULL,1);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.CatSatFormaPago)
INSERT INTO dbo.CatSatFormaPago (Clave, Descripcion, Bancarizado, FechaInicioVigencia) VALUES
(N'01', N'Efectivo', N'No', '2017-01-01'),
(N'02', N'Cheque nominativo', N'Sí', '2017-01-01'),
(N'03', N'Transferencia electrónica de fondos', N'Sí', '2017-01-01'),
(N'99', N'Por definir', N'No', '2017-01-01');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.RelSatUsoCFDIRegimenFiscal)
INSERT INTO dbo.RelSatUsoCFDIRegimenFiscal (ClaveUsoCFDI, ClaveRegimenFiscal) VALUES
(N'CN01', N'605');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.CatSatClaveProdServ)
INSERT INTO dbo.CatSatClaveProdServ (Clave, Descripcion, IncluirIVATrasladado, IncluirIEPSTrasladado, EstimuloFranjaFronteriza, FechaInicioVigencia) VALUES
(N'84111505', N'Servicios de contabilidad de sueldos y salarios', N'No', N'No', 0, '2017-01-01');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.CatSatObjetoImp)
INSERT INTO dbo.CatSatObjetoImp (Clave, Descripcion, FechaInicioVigencia) VALUES
(N'01', N'No objeto de impuesto', '2022-01-01'),
(N'02', N'Sí objeto de impuesto', '2022-01-01');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.CatSatTipoRelacion)
INSERT INTO dbo.CatSatTipoRelacion (Clave, Descripcion, FechaInicioVigencia) VALUES
(N'01', N'Nota de crédito de los documentos relacionados', '2017-01-01'),
(N'04', N'Sustitución de los CFDI previos', '2017-01-01');
GO

PRINT ' [2/5] UMA, salarios mínimos y escala de vacaciones...';
GO

-- 20. CatUMA
IF NOT EXISTS (SELECT 1 FROM dbo.CatUMA)
INSERT INTO dbo.CatUMA (Anio, ValorDiario, ValorMensual, ValorAnual, VigenciaDesde, VigenciaHasta) VALUES
(2022,  96.22, 2925.09, 35101.08, '2022-02-01', '2023-01-31'),
(2023, 103.74, 3153.70, 37844.40, '2023-02-01', '2024-01-31'),
(2024, 108.57, 3300.53, 39606.36, '2024-02-01', '2025-01-31'),
(2025, 113.14, 3439.46, 41273.52, '2025-02-01', '2026-01-31'),
(2026, 117.31, 3566.22, 42794.64, '2026-02-01', '2027-01-31');
GO

-- 21. CatSalarioMinimo
IF NOT EXISTS (SELECT 1 FROM dbo.CatSalarioMinimo)
INSERT INTO dbo.CatSalarioMinimo (Anio, Zona, ValorDiario, VigenciaDesde, VigenciaHasta) VALUES
(2023,'GENERAL',207.44,'2023-01-01','2023-12-31'),(2023,'ZFN',312.41,'2023-01-01','2023-12-31'),
(2024,'GENERAL',248.93,'2024-01-01','2024-12-31'),(2024,'ZFN',374.89,'2024-01-01','2024-12-31'),
(2025,'GENERAL',278.80,'2025-01-01','2025-12-31'),(2025,'ZFN',419.88,'2025-01-01','2025-12-31'),
(2026,'GENERAL',315.04,'2026-01-01','2026-12-31'),(2026,'ZFN',440.87,'2026-01-01','2026-12-31');
GO

-- 22. CatTablaVacaciones (Escala legal Vacaciones Dignas Art. 76 LFT)
IF NOT EXISTS (SELECT 1 FROM dbo.CatTablaVacaciones)
INSERT INTO dbo.CatTablaVacaciones (AniosServicioDesde, AniosServicioHasta, DiasVacaciones) VALUES
(1,1,12),(2,2,14),(3,3,16),(4,4,18),(5,5,20),
(6,10,22),(11,15,24),(16,20,26),(21,25,28),(26,30,30),(31,35,32),(36,99,34);
GO

PRINT ' [3/5] Roles y permisos...';
GO

-- 23. CatRol y CatPermiso
IF NOT EXISTS (SELECT 1 FROM dbo.CatRol)
INSERT INTO dbo.CatRol (Codigo, Descripcion, Activo) VALUES
('SUPERADMIN',    'Administrador con acceso total al sistema', 1),
('RH_NOMINA',     'Recursos Humanos - Cálculo y captura de nómina', 1),
('DIR_FINANZAS',  'Dirección de Finanzas - Autorización de nómina', 1),
('CONTABILIDAD',  'Contabilidad - Timbrado y consulta de CFDI', 1),
('CONSULTA',      'Solo consulta (dashboard/reportes)', 1);
GO

-- Permisos: uno por módulo y acción. El código MODULO.ACCION es el que usa ControlAcceso (NomiMex.Negocio) y el rol
-- SUPERADMIN siempre tiene acceso total. La asignación por rol (RelRolPermiso) se administra en "Permisos por rol".
DECLARE @Modulos TABLE (Modulo NVARCHAR(40) PRIMARY KEY, Nombre NVARCHAR(120) NOT NULL);
INSERT INTO @Modulos (Modulo, Nombre) VALUES
('EMPRESA',       N'empresas, política empresarial y certificados'),
('EMPLEADOS',     N'empleados, contratos, créditos, vacaciones y finiquitos'),
('PUESTOS',       N'catálogo de puestos'),
('DEPARTAMENTOS', N'catálogo de departamentos'),
('ESTADOS',       N'entidades federativas'),
('USUARIOS',      N'usuarios, roles y permisos'),
('NOMINA',        N'prenómina, cálculo, cierre, PTU y ajuste anual'),
('PERIODOS',      N'periodos y días festivos'),
('RECIBOS',       N'recibos, reportes y CFDI'),
('CONFIGURACION', N'configuración técnica, catálogos SAT y fórmulas'),
('CENTROSCOSTO',  N'catálogo de centros de costo');

DECLARE @Acciones TABLE (Accion NVARCHAR(20) PRIMARY KEY, Verbo NVARCHAR(40) NOT NULL);
INSERT INTO @Acciones (Accion, Verbo) VALUES
('CONSULTAR', N'Consultar'), ('ESCRIBIR', N'Capturar y modificar'), ('CALCULAR', N'Calcular'), ('AUTORIZAR', N'Autorizar y cerrar');

MERGE dbo.CatPermiso AS destino
USING (SELECT m.Modulo + '.' + a.Accion AS Codigo, a.Verbo + N' ' + m.Nombre AS Descripcion, m.Modulo
       FROM @Modulos m CROSS JOIN @Acciones a) AS origen
ON destino.Codigo = origen.Codigo
WHEN MATCHED THEN UPDATE SET Descripcion = origen.Descripcion, Modulo = origen.Modulo, Activo = 1
WHEN NOT MATCHED THEN INSERT (Codigo, Descripcion, Modulo, Activo) VALUES (origen.Codigo, origen.Descripcion, origen.Modulo, 1);

-- Permisos de versiones anteriores que ya no corresponden a un módulo y acción
DELETE rp FROM dbo.RelRolPermiso rp
JOIN dbo.CatPermiso p ON p.PermisoId = rp.PermisoId
WHERE NOT EXISTS (SELECT 1 FROM @Modulos m CROSS JOIN @Acciones a WHERE p.Codigo = m.Modulo + '.' + a.Accion);
DELETE p FROM dbo.CatPermiso p
WHERE NOT EXISTS (SELECT 1 FROM @Modulos m CROSS JOIN @Acciones a WHERE p.Codigo = m.Modulo + '.' + a.Accion);

-- Asignación inicial por rol; se siembra solo si aún no hay ninguna, para respetar lo que el administrador configure.
IF NOT EXISTS (SELECT 1 FROM dbo.RelRolPermiso)
BEGIN
    INSERT INTO dbo.RelRolPermiso (RolId, PermisoId)
    SELECT r.RolId, p.PermisoId
    FROM (VALUES
        ('RH_NOMINA', 'EMPRESA.CONSULTAR'), ('RH_NOMINA', 'EMPLEADOS.CONSULTAR'), ('RH_NOMINA', 'EMPLEADOS.ESCRIBIR'),
        ('RH_NOMINA', 'PUESTOS.CONSULTAR'), ('RH_NOMINA', 'PUESTOS.ESCRIBIR'),
        ('RH_NOMINA', 'DEPARTAMENTOS.CONSULTAR'), ('RH_NOMINA', 'DEPARTAMENTOS.ESCRIBIR'),
        ('RH_NOMINA', 'ESTADOS.CONSULTAR'), ('RH_NOMINA', 'ESTADOS.ESCRIBIR'),
        ('RH_NOMINA', 'NOMINA.CONSULTAR'), ('RH_NOMINA', 'NOMINA.ESCRIBIR'), ('RH_NOMINA', 'NOMINA.CALCULAR'),
        ('RH_NOMINA', 'PERIODOS.CONSULTAR'), ('RH_NOMINA', 'PERIODOS.ESCRIBIR'),
        ('RH_NOMINA', 'RECIBOS.CONSULTAR'), ('RH_NOMINA', 'CENTROSCOSTO.CONSULTAR'),

        ('DIR_FINANZAS', 'EMPRESA.CONSULTAR'), ('DIR_FINANZAS', 'EMPLEADOS.CONSULTAR'),
        ('DIR_FINANZAS', 'NOMINA.CONSULTAR'), ('DIR_FINANZAS', 'NOMINA.AUTORIZAR'),
        ('DIR_FINANZAS', 'PERIODOS.CONSULTAR'), ('DIR_FINANZAS', 'RECIBOS.CONSULTAR'),
        ('DIR_FINANZAS', 'CENTROSCOSTO.CONSULTAR'), ('DIR_FINANZAS', 'CENTROSCOSTO.ESCRIBIR'),

        ('CONTABILIDAD', 'EMPRESA.CONSULTAR'), ('CONTABILIDAD', 'NOMINA.CONSULTAR'),
        ('CONTABILIDAD', 'PERIODOS.CONSULTAR'), ('CONTABILIDAD', 'RECIBOS.CONSULTAR'),
        ('CONTABILIDAD', 'CENTROSCOSTO.CONSULTAR'), ('CONTABILIDAD', 'CENTROSCOSTO.ESCRIBIR'),

        ('CONSULTA', 'EMPRESA.CONSULTAR'), ('CONSULTA', 'EMPLEADOS.CONSULTAR'), ('CONSULTA', 'PUESTOS.CONSULTAR'),
        ('CONSULTA', 'DEPARTAMENTOS.CONSULTAR'), ('CONSULTA', 'ESTADOS.CONSULTAR'), ('CONSULTA', 'PERIODOS.CONSULTAR'),
        ('CONSULTA', 'RECIBOS.CONSULTAR'), ('CONSULTA', 'CENTROSCOSTO.CONSULTAR')
    ) v (Rol, Permiso)
    JOIN dbo.CatRol r ON r.Codigo = v.Rol
    JOIN dbo.CatPermiso p ON p.Codigo = v.Permiso;

    -- SUPERADMIN tiene acceso total por regla; se registra completo para que la matriz lo refleje.
    INSERT INTO dbo.RelRolPermiso (RolId, PermisoId)
    SELECT r.RolId, p.PermisoId FROM dbo.CatRol r CROSS JOIN dbo.CatPermiso p WHERE r.Codigo = 'SUPERADMIN';
END;
GO

PRINT ' [4/5] Ejercicio fiscal, días festivos de ley y tarifas del año en curso...';
GO

DECLARE @Anio INT = YEAR(GETDATE());

-- Se preparan el año en curso y el siguiente (ejercicio y festivos) para poder generar sus periodos con anticipación.
-- Reducción gradual de la jornada semanal: transitorio tercero del decreto DOF 03/03/2026.
DECLARE @AnioEjercicio INT = @Anio;
WHILE @AnioEjercicio <= @Anio + 1
BEGIN
    EXEC dbo.sp_GenerarDiasFestivosLey @Anio = @AnioEjercicio;

    IF NOT EXISTS (SELECT 1 FROM dbo.CatEjercicioFiscal WHERE Anio = @AnioEjercicio)
        INSERT INTO dbo.CatEjercicioFiscal (Anio, Estatus, JornadaSemanalHoras)
        VALUES (@AnioEjercicio, 'ABIERTO',
            CASE WHEN @AnioEjercicio >= 2030 THEN 40 WHEN @AnioEjercicio = 2029 THEN 42 WHEN @AnioEjercicio = 2028 THEN 44
                 WHEN @AnioEjercicio = 2027 THEN 46 ELSE 48 END);

    SET @AnioEjercicio += 1;
END;

IF @Anio = 2026 AND NOT EXISTS (SELECT 1 FROM dbo.CatTablaISR t
               INNER JOIN dbo.CatEjercicioFiscal e ON e.EjercicioId = t.EjercicioId
               WHERE e.Anio = @Anio)
BEGIN
    EXEC dbo.sp_CargarDatosFiscales @Anio = @Anio, @SoloSiVacio = 1;
END
ELSE IF @Anio <> 2026
    PRINT 'No se cargaron tarifas fiscales del año en curso: incorpore los datos oficiales antes de calcular nómina.';

-- Parámetros del sistema: numeración CFDI con serie A-Z y folio AA#### (año + consecutivo), p. ej. 260001-A.
IF NOT EXISTS (SELECT 1 FROM dbo.CatParametrosSistema)
    INSERT INTO dbo.CatParametrosSistema (CfdiSerieDefault, CfdiFolioSiguiente)
    VALUES (N'A', (@Anio % 100) * 10000 + 1);
GO

PRINT ' [5/5] Usuario administrador inicial...';
GO

IF NOT EXISTS (SELECT 1 FROM dbo.CatUsuario WHERE NombreUsuario = N'admin')
BEGIN
    DECLARE @UsuarioId INT;
    EXEC dbo.sp_Auth_CrearUsuario
        @NombreUsuario     = N'admin',
        @Email             = N'admin@nomimex.local',
        @NombreMostrar     = N'Administrador del Sistema',
        @Contrasena        = N'Admin#2026Nomi',
        @RequiereCambioPwd = 1,
        @UsuarioId         = @UsuarioId OUTPUT;

    EXEC dbo.sp_AsignarRolUsuario @UsuarioId = @UsuarioId, @CodigoRol = N'SUPERADMIN';
END
GO

PRINT ' Datos iniciales cargados. Usuario inicial: admin';
GO
