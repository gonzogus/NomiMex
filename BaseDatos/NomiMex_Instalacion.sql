-- ==============================================================================
-- NomiMex - Paso 1 de 5: esquema, funciones, triggers y procedimientos de nómina
-- Destino: instancia indicada al ejecutar sqlcmd | base indicada en BaseDatos
-- Taxonomía SAT: Cat, Proc, Doc, Rel, Log, Hist
-- VALIDACIÓN: solo se instala cuando la base indicada en BaseDatos NO existe. Si ya existe, el script
-- se detiene sin tocarla (nunca la elimina); para reinstalar, elimine o renombre antes esa base.
-- Instalación completa en un solo paso (recomendado): NomiMex_InstalarTodo.sql
-- Orden de la cadena:  1. NomiMex_Instalacion.sql               2. NomiMex_Complemento_Procedimientos.sql
--                      3. NomiMex_Semillas_SAT_2026.sql         4. NomiMex_Semillas_Formulas_SAT.sql
--                      5. NomiMex_DatosIniciales.sql
-- Solo este paso:      sqlcmd -S <servidor> -E -b -f 65001 -v BaseDatos=NomiMex -i NomiMex_Instalacion.sql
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
    CONSTRAINT CK_DocContrato_Salarios CHECK ((SalarioBaseCotizacion IS NULL OR SalarioBaseCotizacion > 0) AND (SalarioDiarioIntegrado IS NULL OR SalarioDiarioIntegrado > 0))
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
    CONSTRAINT CK_LogSalario_Campo CHECK (CampoModificado IN ('SalarioDiario','SDI','SBC','FactorIntegracion'))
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
    CONSTRAINT CK_CatConcepto_Incidencia CHECK (EsIncidencia = 0 OR (FormaCalculo IS NOT NULL AND FactorMultiplicador > 0 AND TipoConcepto IN ('P','D'))),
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
-- [BLOQUE-07] FUNCIONES DE VALIDACIÓN Y CÁLCULO FISCAL
-- ==============================================================================
PRINT '[07/09] Creando funciones de validación y cálculo...';
GO

CREATE OR ALTER FUNCTION dbo.fn_ValidarRFC (@RFC NVARCHAR(13)) RETURNS BIT AS
BEGIN
    IF @RFC IS NULL RETURN 0;
    DECLARE @Len INT = LEN(@RFC);
    IF @Len NOT IN (12, 13) RETURN 0;
    IF @Len = 13 AND @RFC NOT LIKE '[A-ZÑ&][A-ZÑ&][A-ZÑ&][A-ZÑ&][0-9][0-9][0-9][0-9][0-9][0-9][0-9A-Z][0-9A-Z][0-9A-Z]' RETURN 0;
    IF @Len = 12 AND @RFC NOT LIKE '[A-ZÑ&][A-ZÑ&][A-ZÑ&][0-9][0-9][0-9][0-9][0-9][0-9][0-9A-Z][0-9A-Z][0-9A-Z]' RETURN 0;
    DECLARE @FechaStr NVARCHAR(6) = CASE WHEN @Len = 13 THEN SUBSTRING(@RFC, 5, 6) ELSE SUBSTRING(@RFC, 4, 6) END;
    DECLARE @Mes INT = TRY_CAST(SUBSTRING(@FechaStr, 3, 2) AS INT);
    DECLARE @Dia INT = TRY_CAST(SUBSTRING(@FechaStr, 5, 2) AS INT);
    IF @Mes IS NULL OR @Dia IS NULL OR @Mes < 1 OR @Mes > 12 OR @Dia < 1 OR @Dia > 31 RETURN 0;
    RETURN 1;
END
GO

CREATE OR ALTER FUNCTION dbo.fn_ValidarCURP (@CURP NVARCHAR(18)) RETURNS BIT AS
BEGIN
    IF @CURP IS NULL OR LEN(@CURP) <> 18 RETURN 0;
    IF @CURP NOT LIKE '[A-Z][A-Z][A-Z][A-Z][0-9][0-9][0-9][0-9][0-9][0-9][HM][A-Z][A-Z][A-Z][A-Z][A-Z][0-9A-Z][0-9A-Z]' RETURN 0;
    DECLARE @Mes INT = TRY_CAST(SUBSTRING(@CURP, 7, 2) AS INT);
    DECLARE @Dia INT = TRY_CAST(SUBSTRING(@CURP, 9, 2) AS INT);
    IF @Mes IS NULL OR @Dia IS NULL OR @Mes < 1 OR @Mes > 12 OR @Dia < 1 OR @Dia > 31 RETURN 0;
    RETURN 1;
END
GO

CREATE OR ALTER FUNCTION dbo.fn_ValidarCLABE (@CLABE CHAR(18)) RETURNS BIT AS
BEGIN
    IF @CLABE IS NULL OR LEN(@CLABE) <> 18 OR @CLABE LIKE '%[^0-9]%' RETURN 0;
    DECLARE @i INT = 1, @suma INT = 0, @pesos NVARCHAR(17) = '37137137137137137';
    WHILE @i <= 17
    BEGIN
        SET @suma = @suma + (CAST(SUBSTRING(@CLABE, @i, 1) AS INT) * CAST(SUBSTRING(@pesos, @i, 1) AS INT)) % 10;
        SET @i = @i + 1;
    END
    RETURN CASE WHEN ((10 - (@suma % 10)) % 10) = CAST(SUBSTRING(@CLABE, 18, 1) AS INT) THEN 1 ELSE 0 END;
END
GO

CREATE OR ALTER FUNCTION dbo.fn_ObtenerUMADiaria (@Anio INT) RETURNS DECIMAL(12,4) AS
BEGIN
    DECLARE @v DECIMAL(12,4);
    SELECT TOP 1 @v = ValorDiario FROM dbo.CatUMA WHERE Anio = @Anio ORDER BY Anio DESC;
    RETURN @v;
END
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

CREATE OR ALTER FUNCTION dbo.fn_FactorIntegracion (@AniosServicio INT, @DiasAguinaldo DECIMAL(10,4), @PrimaVacacional DECIMAL(10,4), @OtrasPrestacionesDiarias DECIMAL(18,4) = 0, @SalarioDiario DECIMAL(18,4) = 1.0) RETURNS DECIMAL(12,6) AS
BEGIN
    DECLARE @diasVac DECIMAL(10,4) = dbo.fn_DiasVacaciones(@AniosServicio);
    DECLARE @FactorBase DECIMAL(12,6) = 1.0 + (@PrimaVacacional/100.0 * @diasVac/365.0) + (@DiasAguinaldo/365.0);
    DECLARE @FactorOtras DECIMAL(12,6) = CASE WHEN @SalarioDiario > 0 THEN @OtrasPrestacionesDiarias / @SalarioDiario ELSE 0 END;
    RETURN @FactorBase + @FactorOtras;
END
GO

CREATE OR ALTER FUNCTION dbo.fn_CalcularISRMensual (@BaseMensualGravable DECIMAL(18,4), @EjercicioId INT) RETURNS DECIMAL(18,4) AS
BEGIN
    IF @BaseMensualGravable IS NULL OR @BaseMensualGravable < 0 RETURN NULL;
    IF @BaseMensualGravable = 0 RETURN 0;
    SET @BaseMensualGravable = ROUND(@BaseMensualGravable, 2);
    DECLARE @CF DECIMAL(18,4), @LI DECIMAL(18,4), @Tasa DECIMAL(10,8);
    SELECT TOP 1 @CF = CuotaFija, @LI = LimiteInferior, @Tasa = TasaExcedente
    FROM dbo.CatTablaISR WHERE EjercicioId = @EjercicioId AND @BaseMensualGravable BETWEEN LimiteInferior AND LimiteSuperior ORDER BY Renglon;
    RETURN ROUND((@CF + (@BaseMensualGravable - @LI) * @Tasa), 4);
END
GO

-- ISR de una remuneración extraordinaria (aguinaldo, PTU, primas...) con el procedimiento opcional del art. 174 del
-- Reglamento de la LISR, sobre la tarifa mensual vigente del ejercicio (CatTablaISR). Solo lo usa el motor SQL heredado
-- (sp_CalcularNomina); el recibo lo calcula con las fórmulas ISR174_* e ISR_ART174 de CatFormulaCalculo:
--   I.   remuneración gravada / 365 x 30.4
--   II.  ISR de (I + ingreso ordinario mensual)      III. menos el ISR del ingreso ordinario mensual
--   V.   tasa = III / I, en por ciento con dos decimales
--   IV.  ISR = remuneración gravada x tasa
-- El ingreso ordinario mensual es el salario diario x 30.4.
CREATE OR ALTER FUNCTION dbo.fn_CalcularISRArt174 (@RemuneracionGravada DECIMAL(18,4), @SalarioDiario DECIMAL(18,4), @EjercicioId INT) RETURNS DECIMAL(18,2) AS
BEGIN
    DECLARE @Mensualizada DECIMAL(18,2) = ROUND(@RemuneracionGravada * 30.4 / 365, 2);
    IF @Mensualizada IS NULL OR @Mensualizada <= 0 RETURN 0;
    DECLARE @Ordinario DECIMAL(18,2) = ROUND(ISNULL(@SalarioDiario, 0) * 30.4, 2);
    DECLARE @Diferencia DECIMAL(18,4) = ISNULL(dbo.fn_CalcularISRMensual(@Mensualizada + @Ordinario, @EjercicioId), 0)
                                      - ISNULL(dbo.fn_CalcularISRMensual(@Ordinario, @EjercicioId), 0);
    IF @Diferencia < 0 SET @Diferencia = 0;
    DECLARE @Tasa DECIMAL(10,4) = ROUND(@Diferencia / @Mensualizada, 4);
    RETURN ROUND(@RemuneracionGravada * @Tasa, 2);
END
GO

CREATE OR ALTER FUNCTION dbo.fn_CalcularISRAnual (@BaseAnualGravable DECIMAL(18,4), @EjercicioId INT) RETURNS DECIMAL(18,4) AS
BEGIN
    IF @BaseAnualGravable IS NULL OR @BaseAnualGravable < 0 RETURN NULL;
    IF @BaseAnualGravable = 0 RETURN 0;
    SET @BaseAnualGravable = ROUND(@BaseAnualGravable, 2);
    DECLARE @CF DECIMAL(18,4), @LI DECIMAL(18,4), @Tasa DECIMAL(10,8);
    SELECT @CF = CuotaFija, @LI = LimiteInferior, @Tasa = TasaExcedente
    FROM dbo.CatTablaISRAnual WHERE EjercicioId = @EjercicioId AND @BaseAnualGravable BETWEEN LimiteInferior AND LimiteSuperior;
    RETURN ROUND(@CF + (@BaseAnualGravable - @LI) * @Tasa, 4);
END
GO

CREATE OR ALTER FUNCTION dbo.fn_CalcularSubsidioEmpleo (@BaseMensualGravable DECIMAL(18,4), @EjercicioId INT) RETURNS DECIMAL(18,4) AS
BEGIN
    DECLARE @s DECIMAL(18,4);
    SELECT TOP 1 @s = MontoSubsidio FROM dbo.CatTablaSubsidioEmpleo WHERE EjercicioId = @EjercicioId AND @BaseMensualGravable <= HastaIngreso ORDER BY HastaIngreso;
    RETURN ROUND(@s, 4);
END
GO

CREATE OR ALTER FUNCTION dbo.fn_CuotaIMSS_Obrero (@SBC DECIMAL(18,4), @EjercicioId INT, @Fecha DATE, @DiasPeriodo DECIMAL(5,2)) RETURNS DECIMAL(18,4) AS
BEGIN
    DECLARE @UMADia DECIMAL(12,4) = dbo.fn_ObtenerUMADiariaFecha(@Fecha);
    DECLARE @SBCPer DECIMAL(18,4) = @SBC * @DiasPeriodo;
    DECLARE @Excedente DECIMAL(18,4) = CASE WHEN @SBC > 3.0*@UMADia THEN (@SBC - 3.0*@UMADia)*@DiasPeriodo ELSE 0 END;
    DECLARE @Total DECIMAL(18,4) = 0;
    SELECT @Total = SUM(PorcentajeObrero * CASE BaseCalculo WHEN 'SBC_EXCEDENTE_3UMA' THEN @Excedente WHEN 'UMA_DIARIA_POR_TRAB' THEN @UMADia * @DiasPeriodo ELSE @SBCPer END)
    FROM dbo.CatCuotaIMSS WHERE EjercicioId = @EjercicioId AND ClaveConcepto IN ('EM_EXC','EM_DIN','EM_GMP','IV','CEV') AND PorcentajeObrero > 0;
    RETURN ROUND(ISNULL(@Total, 0), 4);
END
GO

CREATE OR ALTER FUNCTION dbo.fn_CuotaIMSS_Patron (@SBC DECIMAL(18,4), @EjercicioId INT, @Fecha DATE, @DiasPeriodo DECIMAL(5,2)) RETURNS DECIMAL(18,4) AS
BEGIN
    DECLARE @UMADia DECIMAL(12,4) = dbo.fn_ObtenerUMADiariaFecha(@Fecha);
    DECLARE @SBCPer DECIMAL(18,4) = @SBC * @DiasPeriodo;
    DECLARE @Excedente DECIMAL(18,4) = CASE WHEN @SBC > 3.0*@UMADia THEN (@SBC - 3.0*@UMADia)*@DiasPeriodo ELSE 0 END;
    DECLARE @Total DECIMAL(18,4) = 0;
    SELECT @Total = SUM(PorcentajePatronal * CASE BaseCalculo WHEN 'UMA_DIARIA_POR_TRAB' THEN @UMADia * @DiasPeriodo WHEN 'SBC_EXCEDENTE_3UMA' THEN @Excedente ELSE @SBCPer END)
    FROM dbo.CatCuotaIMSS WHERE EjercicioId = @EjercicioId AND PorcentajePatronal > 0;
    RETURN ROUND(ISNULL(@Total, 0), 4);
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

CREATE OR ALTER FUNCTION dbo.fn_CalcularAntiguedadAnios (@FechaIngreso DATE, @FechaCorte DATE) RETURNS DECIMAL(10,4) AS
BEGIN
    IF @FechaCorte IS NULL OR @FechaIngreso IS NULL OR @FechaCorte < @FechaIngreso RETURN 0;
    RETURN ROUND(CAST(DATEDIFF(DAY, @FechaIngreso, @FechaCorte) AS DECIMAL(10,4)) / 365.25, 4);
END
GO

CREATE OR ALTER FUNCTION dbo.fn_ObtenerSalarioVigente (@EmpleadoId INT, @FechaRef DATE) RETURNS DECIMAL(18,4) AS
BEGIN
    DECLARE @SD DECIMAL(18,4);
    SELECT TOP 1 @SD = SalarioDiario FROM dbo.HistEmpleadoSalario WHERE EmpleadoId = @EmpleadoId AND FechaEfectiva <= @FechaRef ORDER BY FechaEfectiva DESC;
    IF @SD IS NULL SELECT @SD = SalarioDiario FROM dbo.CatEmpleadoDatosIMSS WHERE EmpleadoId = @EmpleadoId;
    RETURN ISNULL(@SD, 0);
END
GO

CREATE OR ALTER FUNCTION dbo.fn_ExencionAguinaldo (@MontoAguinaldo DECIMAL(18,4), @Anio INT) RETURNS DECIMAL(18,4) AS
BEGIN
    DECLARE @Tope DECIMAL(18,4) = dbo.fn_ObtenerUMADiaria(@Anio) * 30.0;
    RETURN CASE WHEN @MontoAguinaldo > @Tope THEN @Tope ELSE @MontoAguinaldo END;
END
GO

CREATE OR ALTER FUNCTION dbo.fn_ExencionPrimaVacacional (@MontoPrimaVac DECIMAL(18,4), @Anio INT) RETURNS DECIMAL(18,4) AS
BEGIN
    DECLARE @Tope DECIMAL(18,4) = dbo.fn_ObtenerUMADiaria(@Anio) * 15.0;
    RETURN CASE WHEN @MontoPrimaVac > @Tope THEN @Tope ELSE @MontoPrimaVac END;
END
GO

CREATE OR ALTER FUNCTION dbo.fn_ExencionSeparacion (@Monto DECIMAL(18,4), @AniosServicio DECIMAL(10,4), @Anio INT) RETURNS DECIMAL(18,4) AS
BEGIN
    DECLARE @Tope DECIMAL(18,4) = dbo.fn_ObtenerUMADiaria(@Anio) * 90.0 * @AniosServicio;
    RETURN CASE WHEN @Monto > @Tope THEN @Tope ELSE @Monto END;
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

CREATE OR ALTER FUNCTION dbo.fn_ContarDiaSemana (@Desde DATE, @Hasta DATE, @DiaSemanaISO TINYINT) RETURNS INT AS
BEGIN
    IF @Desde IS NULL OR @Hasta IS NULL OR @DiaSemanaISO IS NULL OR @Hasta < @Desde RETURN 0;
    DECLARE @Dias INT = DATEDIFF(DAY, @Desde, @Hasta) + 1;
    DECLARE @DiaInicial INT = (DATEDIFF(DAY, '19000101', @Desde) % 7) + 1;
    DECLARE @Salto INT = ((@DiaSemanaISO - @DiaInicial) + 7) % 7;
    RETURN CASE WHEN @Salto >= @Dias THEN 0 ELSE ((@Dias - @Salto - 1) / 7) + 1 END;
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

-- MOTOR SQL HEREDADO. La aplicación ya no lo usa: el recibo se calcula con las fórmulas de CatFormulaCalculo (tipo RECIBO)
-- y CatReciboRenglon. Este procedimiento conserva las reglas fijas anteriores y NO sigue los cambios que se hagan a las fórmulas.
CREATE OR ALTER PROCEDURE dbo.sp_CalcularNomina
    @PeriodoId INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    SET TRANSACTION ISOLATION LEVEL READ COMMITTED;

    DECLARE @EstatusActual NVARCHAR(20), @EstatusPrevio NVARCHAR(20);
    DECLARE @EmpresaId INT, @EjercicioId INT, @PeriodicidadId INT, @DiasPeriodo DECIMAL(5,2);
    DECLARE @FechaInicio DATE, @FechaFin DATE, @FechaPago DATE, @DiaDescanso TINYINT, @CalculaSeptimo BIT, @Anio INT;

    SELECT
        @EstatusActual   = Estatus,
        @EmpresaId       = EmpresaId,
        @EjercicioId     = EjercicioId,
        @PeriodicidadId  = PeriodicidadPagoId,
        @DiasPeriodo     = DiasPeriodo,
        @FechaInicio     = FechaInicio,
        @FechaFin        = FechaFin,
        @FechaPago       = FechaPago,
        @DiaDescanso     = DiaDescanso,
        @CalculaSeptimo  = CalculaSeptimoDia
    FROM dbo.ProcPeriodoNomina
    WHERE PeriodoId = @PeriodoId;

    IF @@ROWCOUNT = 0
        THROW 50000, 'El período no existe.', 1;

    IF @EstatusActual = 'CALCULADO'
        THROW 50000, 'El período ya fue procesado (CALCULADO). Reábralo antes de recalcular.', 1;

    IF @EstatusActual NOT IN ('CREADO', 'PRENOMINA', 'EN_CALCULO')
        THROW 50000, 'Estatus de período inválido para cálculo.', 1;

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.CatEmpresa emp
        INNER JOIN dbo.RelEmpresaPeriodicidad rep
            ON rep.EmpresaId = emp.EmpresaId
           AND rep.PeriodicidadPagoId = @PeriodicidadId
           AND rep.Activo = 1
        WHERE emp.EmpresaId = @EmpresaId
          AND emp.Activa = 1
    )
        THROW 51010, 'La empresa no está activa o no tiene asignada la periodicidad del periodo.', 1;

    DECLARE @EsPeriodicidadEspecial BIT = 0;
    SELECT @EsPeriodicidadEspecial = CASE WHEN p.Clave = N'99' THEN 1 ELSE 0 END
    FROM dbo.CatSatPeriodicidadPago p
    WHERE p.PeriodicidadPagoId = @PeriodicidadId;

    CREATE TABLE #Elegibles (
        EmpleadoId INT NOT NULL PRIMARY KEY,
        SD DECIMAL(18,4) NOT NULL,
        SDI DECIMAL(18,4) NOT NULL,
        SBC DECIMAL(18,4) NOT NULL,
        FechaIngreso DATE NOT NULL,
        HorasTurno DECIMAL(6,4) NULL,
        DiasSemanaContrato TINYINT NULL,
        DiasSemanaJornada TINYINT NULL,
        NotasPrevias NVARCHAR(500) NULL
    );

    -- En un periodo especial (SAT 99) participan los trabajadores asignados al periodo que tienen algo capturado o
    -- asignado (aguinaldo, primas, bonos...): solo eso se paga, sin sueldo, séptimo día, cuotas, créditos ni subsidio.
    INSERT INTO #Elegibles (
        EmpleadoId, SD, SDI, SBC, FechaIngreso, HorasTurno,
        DiasSemanaContrato, DiasSemanaJornada, NotasPrevias
    )
    SELECT
        e.EmpleadoId,
        d.SalarioDiario,
        d.SalarioDiarioIntegrado,
        d.SBC,
        e.FechaIngreso,
        NULLIF(t.Horas, 0),
        c.DiasLaboradosSemana,
        r.DiasSemana,
        rn.Notas
    FROM dbo.CatEmpleado e
    INNER JOIN dbo.CatEmpleadoDatosIMSS d ON d.EmpleadoId = e.EmpleadoId
    LEFT JOIN dbo.CatTurno t ON t.TurnoId = e.TurnoId
    LEFT JOIN dbo.DocContratoEmpleado c ON c.EmpleadoId = e.EmpleadoId AND c.Activo = 1
    LEFT JOIN dbo.CatReglaTipoJornada r ON r.TipoJornadaId = c.TipoJornadaId
    LEFT JOIN dbo.DocReciboNomina rn ON rn.PeriodoId = @PeriodoId AND rn.EmpleadoId = e.EmpleadoId
    WHERE e.EmpresaId = @EmpresaId
      AND e.Estatus = 'ACTIVO'
      AND e.FechaIngreso <= @FechaFin
      AND (
            (@EsPeriodicidadEspecial = 1 AND rn.ReciboId IS NOT NULL AND rn.Estatus <> 'CANCELADO'
                AND EXISTS (SELECT 1
                            FROM dbo.ProcIncidencias ix
                            INNER JOIN dbo.CatConcepto cx ON cx.ConceptoId = ix.IdConceptoSAT AND cx.TipoConcepto IN ('P', 'D')
                            WHERE ix.IdPeriodo = @PeriodoId AND ix.IdEmpleado = e.EmpleadoId AND ix.Estatus = 'ACTIVA'))
            OR (@EsPeriodicidadEspecial = 0 AND c.EmpleadoContratoId IS NOT NULL AND c.PeriodicidadPagoId = @PeriodicidadId)
          );

    IF NOT EXISTS (SELECT 1 FROM #Elegibles)
        THROW 51011, 'No existen empleados activos elegibles para calcular en este periodo.', 1;

    SET @EstatusPrevio = CASE WHEN @EstatusActual = 'EN_CALCULO' THEN 'PRENOMINA' ELSE @EstatusActual END;

    UPDATE dbo.ProcPeriodoNomina
       SET Estatus = 'EN_CALCULO',
           UsuarioCalculando = SYSTEM_USER,
           FechaInicioCalculo = GETDATE()
     WHERE PeriodoId = @PeriodoId
       AND (
             Estatus IN ('CREADO', 'PRENOMINA')
             OR (Estatus = 'EN_CALCULO' AND DATEDIFF(MINUTE, FechaInicioCalculo, GETDATE()) >= 30)
           );

    IF @@ROWCOUNT = 0
        THROW 50000, 'Período bloqueado en cálculo por otro usuario.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT @Anio = Anio
        FROM dbo.CatEjercicioFiscal
        WHERE EjercicioId = @EjercicioId;

        DECLARE @JornadaDiaria DECIMAL(6,4) = ISNULL(
            (SELECT JornadaSemanalHoras FROM dbo.CatEjercicioFiscal WHERE EjercicioId = @EjercicioId), 48
        ) / 6.0;

        DECLARE @UMADia DECIMAL(12,4) = dbo.fn_ObtenerUMADiariaFecha(@FechaFin);
        IF @UMADia IS NULL OR @UMADia <= 0
            THROW 51010, 'Falta UMA vigente.', 1;

        DECLARE @SMGGeneral DECIMAL(12,4) = ISNULL(dbo.fn_ObtenerSMGDiarioFecha(@FechaFin, N'GENERAL'), 0);

        DECLARE @FactHED DECIMAL(5,2) = 2.00,
                @FactHET DECIMAL(5,2) = 3.00,
                @LimHE DECIMAL(5,2) = 9.00,
                @ExenHEUMAs DECIMAL(10,4) = 5.00,
                @PorcPD DECIMAL(5,2) = 25.00,
                @ExenPDUMAs DECIMAL(10,4) = 1.00;

        SELECT
            @FactHED    = FactorHoraExtraDoble,
            @FactHET    = FactorHoraExtraTriple,
            @LimHE      = LimiteHorasExtraSinGravar,
            @ExenHEUMAs = ExencionHorasExtraUMAsSemanal,
            @PorcPD     = PorcentajePrimaDominical,
            @ExenPDUMAs = ExencionPrimaDominicalUMAs
        FROM dbo.CatPoliticaEmpresarial
        WHERE PoliticaId = dbo.fn_ObtenerPoliticaActiva(@EmpresaId, @FechaFin);

        DECLARE @Descansos INT = CASE
            WHEN @CalculaSeptimo = 1 AND @DiaDescanso IS NOT NULL
            THEN dbo.fn_ContarDiaSemana(@FechaInicio, @FechaFin, @DiaDescanso)
            ELSE 0
        END;

        DECLARE @DiasLaborables DECIMAL(10,4) = CASE
            WHEN @DiasPeriodo - @Descansos > 0 THEN @DiasPeriodo - @Descansos
            ELSE 0
        END;

        DECLARE @LimiteHEDoble DECIMAL(10,2) = @LimHE * (@DiasPeriodo / 7.0);
        DECLARE @TopeExSemanal DECIMAL(18,4) = @UMADia * @ExenHEUMAs * (@DiasPeriodo / 7.0);
        DECLARE @FactorMes DECIMAL(10,6) = 30.4167 / @DiasPeriodo;

        DELETE rd
        FROM dbo.DocReciboDetalle rd
        INNER JOIN dbo.DocReciboNomina rn ON rn.ReciboId = rd.ReciboId
        WHERE rn.PeriodoId = @PeriodoId;

        DELETE FROM dbo.DocReciboNomina
        WHERE PeriodoId = @PeriodoId;

        CREATE TABLE #IncEmp (
            EmpleadoId INT NOT NULL PRIMARY KEY,
            Faltas DECIMAL(10,2) NOT NULL,
            HEDTotal DECIMAL(10,2) NOT NULL,
            DiasPrimaDom DECIMAL(10,2) NOT NULL,
            ConceptosGravados DECIMAL(18,2) NOT NULL,
            ConceptosExentos DECIMAL(18,2) NOT NULL,
            ConceptosDeduccion DECIMAL(18,2) NOT NULL
        );

        INSERT INTO #IncEmp (
            EmpleadoId, Faltas, HEDTotal, DiasPrimaDom,
            ConceptosGravados, ConceptosExentos, ConceptosDeduccion
        )
        SELECT
            el.EmpleadoId,
            ISNULL(SUM(CASE WHEN c.DisminuyeDias = 1 AND c.FormaCalculo = 'DIAS' THEN i.CantidadOValor ELSE 0 END), 0),
            ISNULL(SUM(CASE WHEN c.ClaveSAT = N'019' AND c.TipoConcepto = 'P' THEN i.CantidadOValor ELSE 0 END), 0),
            ISNULL(SUM(CASE WHEN c.ClaveSAT = N'020' AND c.TipoConcepto = 'P' THEN i.CantidadOValor ELSE 0 END), 0),
            ISNULL(SUM(CASE WHEN c.TipoConcepto = 'P' AND c.EsGravado = 1 AND NOT (c.ClaveSAT IN (N'019', N'020')) THEN i.ImporteCalculado ELSE 0 END), 0),
            ISNULL(SUM(CASE WHEN c.TipoConcepto = 'P' AND c.EsGravado = 0 AND NOT (c.ClaveSAT IN (N'019', N'020')) THEN i.ImporteCalculado ELSE 0 END), 0),
            ISNULL(SUM(CASE WHEN c.TipoConcepto = 'D' THEN i.ImporteCalculado ELSE 0 END), 0)
        FROM #Elegibles el
        LEFT JOIN dbo.ProcIncidencias i
            ON i.IdEmpleado = el.EmpleadoId
           AND i.IdPeriodo = @PeriodoId
           AND i.Estatus = 'ACTIVA'
        LEFT JOIN dbo.CatConcepto c
            ON c.ConceptoId = i.IdConceptoSAT
        GROUP BY el.EmpleadoId;

        CREATE TABLE #CalculoRecibo (
            EmpleadoId INT NOT NULL PRIMARY KEY,
            SD DECIMAL(18,4) NOT NULL,
            SDI DECIMAL(18,4) NOT NULL,
            SBC DECIMAL(18,4) NOT NULL,
            FechaIngreso DATE NOT NULL,
            DiasTrab DECIMAL(10,4) NOT NULL,
            SueldoDias DECIMAL(18,4) NOT NULL,
            PagoSeptimo DECIMAL(18,4) NOT NULL,
            ImpHED DECIMAL(18,4) NOT NULL,
            ImpHET DECIMAL(18,4) NOT NULL,
            ExHE DECIMAL(18,4) NOT NULL,
            ImpPD DECIMAL(18,4) NOT NULL,
            ExPD DECIMAL(18,4) NOT NULL,
            ConceptosGravados DECIMAL(18,2) NOT NULL,
            ConceptosExentos DECIMAL(18,2) NOT NULL,
            ConceptosDeduccion DECIMAL(18,2) NOT NULL,
            TotalGravado DECIMAL(18,4) NOT NULL,
            TotalExento DECIMAL(18,4) NOT NULL,
            TotalPerc DECIMAL(18,2) NOT NULL,
            ISRPer DECIMAL(18,4) NOT NULL,
            SubPer DECIMAL(18,4) NOT NULL,
            CuoObr DECIMAL(18,4) NOT NULL,
            DescINFO DECIMAL(18,4) NOT NULL,
            DescFONA DECIMAL(18,4) NOT NULL,
            DescPrest DECIMAL(18,4) NOT NULL,
            TotalDed DECIMAL(18,2) NOT NULL,
            Neto DECIMAL(18,2) NOT NULL,
            NotasPrevias NVARCHAR(500) NULL
        );

        ;WITH BaseEmp AS (
            SELECT
                el.EmpleadoId, el.SD, el.SDI, el.SBC, el.FechaIngreso, el.NotasPrevias,
                ISNULL(ie.Faltas, 0) AS Faltas,
                ISNULL(ie.HEDTotal, 0) AS HEDTotal,
                ISNULL(ie.DiasPrimaDom, 0) AS DiasPrimaDom,
                ISNULL(ie.ConceptosGravados, 0) AS ConceptosGravados,
                ISNULL(ie.ConceptosExentos, 0) AS ConceptosExentos,
                ISNULL(ie.ConceptosDeduccion, 0) AS ConceptosDeduccion,
                COALESCE(dsp.DiasSemana, el.DiasSemanaContrato, el.DiasSemanaJornada) AS DiasSemana,
                COALESCE(el.HorasTurno, @JornadaDiaria) AS HorasJornada
            FROM #Elegibles el
            LEFT JOIN #IncEmp ie ON ie.EmpleadoId = el.EmpleadoId
            LEFT JOIN dbo.ProcDiasSemanaPeriodo dsp ON dsp.PeriodoId = @PeriodoId AND dsp.EmpleadoId = el.EmpleadoId
        ),
        DiasYHoras AS (
            SELECT
                b.*,
                CASE
                    WHEN @EsPeriodicidadEspecial = 1 THEN 0
                    WHEN b.DiasSemana IS NULL OR ROUND(@DiasPeriodo * b.DiasSemana / 7.0, 4) >= @DiasLaborables
                    THEN @DiasLaborables
                    ELSE ROUND(@DiasPeriodo * b.DiasSemana / 7.0, 4)
                END AS DiasContratados,
                CASE WHEN b.HEDTotal > @LimiteHEDoble THEN @LimiteHEDoble ELSE b.HEDTotal END AS HED,
                CASE WHEN b.HEDTotal > @LimiteHEDoble THEN b.HEDTotal - @LimiteHEDoble ELSE 0 END AS HET,
                b.SD / NULLIF(b.HorasJornada, 0) AS SalarioHora
            FROM BaseEmp b
        ),
        ImportesBase AS (
            SELECT
                dh.*,
                CASE WHEN dh.DiasContratados - dh.Faltas < 0 THEN 0 ELSE dh.DiasContratados - dh.Faltas END AS DiasLabPag
            FROM DiasYHoras dh
        ),
        PercepcionesCalculadas AS (
            SELECT
                ib.*,
                CASE
                    WHEN @Descansos > 0 AND @DiasLaborables > 0
                    THEN @Descansos * ib.DiasLabPag / @DiasLaborables
                    ELSE 0
                END AS DiasSeptimo,
                ib.SD * ib.DiasLabPag AS SueldoDias,
                ib.SD * (CASE WHEN @Descansos > 0 AND @DiasLaborables > 0 THEN @Descansos * ib.DiasLabPag / @DiasLaborables ELSE 0 END) AS PagoSeptimo,
                ib.HED * ib.SalarioHora * @FactHED AS ImpHED,
                ib.HET * ib.SalarioHora * @FactHET AS ImpHET,
                CASE
                    WHEN (ib.HED * ib.SalarioHora * @FactHED) * 0.5 > @TopeExSemanal
                    THEN @TopeExSemanal
                    ELSE (ib.HED * ib.SalarioHora * @FactHED) * 0.5
                END AS ExHE,
                ib.DiasPrimaDom * ib.SD * @PorcPD / 100.0 AS ImpPD,
                CASE
                    WHEN (ib.DiasPrimaDom * ib.SD * @PorcPD / 100.0) > (ib.DiasPrimaDom * @UMADia * @ExenPDUMAs)
                    THEN ib.DiasPrimaDom * @UMADia * @ExenPDUMAs
                    ELSE (ib.DiasPrimaDom * ib.SD * @PorcPD / 100.0)
                END AS ExPD
            FROM ImportesBase ib
        ),
        TotalesPerc AS (
            SELECT
                pc.*,
                pc.DiasLabPag + pc.DiasSeptimo AS DiasTrab,
                pc.SueldoDias + pc.PagoSeptimo AS SalarioBase,
                (pc.ImpHED + pc.ImpHET) - pc.ExHE AS GrHE,
                ROUND(
                    (pc.SueldoDias + pc.PagoSeptimo)
                    + pc.ImpHED + pc.ImpHET + pc.ImpPD
                    + pc.ConceptosGravados + pc.ConceptosExentos,
                    2
                ) AS TotalPerc
            FROM PercepcionesCalculadas pc
        ),
        ImpuestosYCreditos AS (
            SELECT
                tp.*,
                tp.SalarioBase + tp.GrHE + (tp.ImpPD - tp.ExPD) + tp.ConceptosGravados AS TotalGravado,
                tp.ExHE + tp.ExPD + tp.ConceptosExentos AS TotalExento,
                (tp.SalarioBase + tp.GrHE + (tp.ImpPD - tp.ExPD) + tp.ConceptosGravados) * @FactorMes AS BaseMes,
                -- La cuota obrera y los abonos de créditos se descuentan en los periodos ordinarios; uno especial no los repite
                CASE WHEN @EsPeriodicidadEspecial = 1 THEN 0 ELSE dbo.fn_CuotaIMSS_Obrero(tp.SBC, @EjercicioId, @FechaFin, tp.DiasTrab) END AS CuoObr,
                CASE WHEN @EsPeriodicidadEspecial = 1 THEN 0 ELSE ISNULL(inf.DescINFO, 0) END AS DescINFO,
                CASE WHEN @EsPeriodicidadEspecial = 1 THEN 0 ELSE ISNULL(fon.DescFONA, 0) END AS DescFONA,
                CASE WHEN @EsPeriodicidadEspecial = 1 THEN 0 ELSE ISNULL(pre.DescPrest, 0) END AS DescPrest
            FROM TotalesPerc tp
            OUTER APPLY (
                SELECT TOP (1)
                    ROUND(CASE c.TipoDescuento
                        WHEN N'CUOTA_FIJA' THEN c.MontoDescuento
                        WHEN N'PORCENTAJE' THEN tp.SBC * tp.DiasTrab * c.MontoDescuento / 100.0
                        WHEN N'VSM'        THEN c.MontoDescuento * @SMGGeneral * tp.DiasTrab
                        ELSE 0 END, 2) AS DescINFO
                FROM dbo.ProcCreditoInfonavit c
                WHERE c.EmpleadoId = tp.EmpleadoId AND c.Activo = 1 AND c.Estatus = 'ACTIVO'
                ORDER BY c.CreditoId
            ) inf
            OUTER APPLY (
                SELECT SUM(CASE WHEN f.SaldoActual >= f.DescuentoPeriodo THEN f.DescuentoPeriodo ELSE f.SaldoActual END) AS DescFONA
                FROM dbo.ProcCreditoFonacot f
                WHERE f.EmpleadoId = tp.EmpleadoId AND f.Activo = 1 AND f.SaldoActual > 0
            ) fon
            OUTER APPLY (
                SELECT SUM(CASE WHEN p.SaldoRestante >= p.DescuentoPorPeriodo THEN p.DescuentoPorPeriodo ELSE p.SaldoRestante END) AS DescPrest
                FROM dbo.ProcPrestamo p
                WHERE p.EmpleadoId = tp.EmpleadoId AND p.Estatus = 'ACTIVO'
            ) pre
        ),
        ISRCalculado AS (
            SELECT
                iyc.*,
                dbo.fn_CalcularISRMensual(iyc.BaseMes, @EjercicioId) AS ISRMes,
                CASE WHEN @EsPeriodicidadEspecial = 1 THEN 0 ELSE dbo.fn_CalcularSubsidioEmpleo(iyc.BaseMes, @EjercicioId) END AS SubMes,
                (
                    SELECT TOP (1) s.PermiteEntrega
                    FROM dbo.CatTablaSubsidioEmpleo s
                    WHERE s.EjercicioId = @EjercicioId AND iyc.BaseMes <= s.HastaIngreso
                    ORDER BY s.HastaIngreso
                ) AS Entrega
            FROM ImpuestosYCreditos iyc
        ),
        -- ISR del periodo. Ordinario: tarifa mensualizada menos subsidio. Especial (SAT 99): art. 174 del Reglamento de la
        -- LISR sobre lo gravado capturado, solo si el trabajador retiene ISR (ficha del empleado o exclusión del periodo).
        ISRDelPeriodo AS (
            SELECT
                ic.*,
                CASE
                    WHEN @EsPeriodicidadEspecial = 0 THEN
                        ROUND(
                            (CASE WHEN ISNULL(ic.ISRMes, 0) - ISNULL(ic.SubMes, 0) < 0 THEN 0 ELSE ISNULL(ic.ISRMes, 0) - ISNULL(ic.SubMes, 0) END)
                            / @FactorMes,
                            2
                        )
                    WHEN EXISTS (SELECT 1
                                 FROM dbo.RelEmpleadoConceptoExcluido x
                                 INNER JOIN dbo.CatConcepto cx ON cx.ConceptoId = x.ConceptoId AND cx.TipoConcepto = 'D' AND cx.ClaveSAT = N'002'
                                 WHERE x.EmpleadoId = ic.EmpleadoId AND (x.PeriodoId IS NULL OR x.PeriodoId = @PeriodoId))
                    THEN 0
                    ELSE dbo.fn_CalcularISRArt174(ic.TotalGravado, ic.SD, @EjercicioId)
                END AS ISRRetenido
            FROM ISRCalculado ic
        )
        INSERT INTO #CalculoRecibo (
            EmpleadoId, SD, SDI, SBC, FechaIngreso, DiasTrab, SueldoDias, PagoSeptimo,
            ImpHED, ImpHET, ExHE, ImpPD, ExPD, ConceptosGravados, ConceptosExentos, ConceptosDeduccion,
            TotalGravado, TotalExento, TotalPerc, ISRPer, SubPer, CuoObr,
            DescINFO, DescFONA, DescPrest, TotalDed, Neto, NotasPrevias
        )
        SELECT
            ic.EmpleadoId, ic.SD, ic.SDI, ic.SBC, ic.FechaIngreso, ic.DiasTrab,
            ic.SueldoDias, ic.PagoSeptimo, ic.ImpHED, ic.ImpHET, ic.ExHE, ic.ImpPD, ic.ExPD,
            ic.ConceptosGravados, ic.ConceptosExentos, ic.ConceptosDeduccion,
            ic.TotalGravado, ic.TotalExento, ic.TotalPerc,
            ic.ISRRetenido AS ISRPer,
            CASE
                WHEN ic.Entrega = 1 AND ISNULL(ic.SubMes, 0) > ISNULL(ic.ISRMes, 0)
                THEN ROUND((ISNULL(ic.SubMes, 0) - ISNULL(ic.ISRMes, 0)) / @FactorMes, 2)
                ELSE 0
            END AS SubPer,
            ic.CuoObr, ic.DescINFO, ic.DescFONA, ic.DescPrest,
            ROUND(ic.ISRRetenido + ic.CuoObr + ic.DescINFO + ic.DescFONA + ic.DescPrest + ic.ConceptosDeduccion, 2) AS TotalDed,
            ROUND(
                ic.TotalPerc
                + CASE
                    WHEN ic.Entrega = 1 AND ISNULL(ic.SubMes, 0) > ISNULL(ic.ISRMes, 0)
                    THEN ROUND((ISNULL(ic.SubMes, 0) - ISNULL(ic.ISRMes, 0)) / @FactorMes, 2)
                    ELSE 0
                  END
                - ROUND(ic.ISRRetenido + ic.CuoObr + ic.DescINFO + ic.DescFONA + ic.DescPrest + ic.ConceptosDeduccion, 2),
                2
            ) AS Neto,
            ic.NotasPrevias
        FROM ISRDelPeriodo ic;

        CREATE TABLE #RecibosInsertados (
            ReciboId INT NOT NULL PRIMARY KEY,
            EmpleadoId INT NOT NULL UNIQUE
        );

        INSERT INTO dbo.DocReciboNomina (
            PeriodoId, EmpleadoId, TotalPercepciones, TotalDeducciones, NetoPagar, TipoNomina,
            TotalGravado, TotalExento, TotalOtrosPagos, AntiguedadSemanas,
            SnapshotFechaInicialPago, SnapshotFechaFinalPago, SnapshotFechaPago, SnapshotDiasPagados,
            SnapshotSalarioDiario, SnapshotSDI, SnapshotSBC, Notas
        )
        OUTPUT inserted.ReciboId, inserted.EmpleadoId INTO #RecibosInsertados (ReciboId, EmpleadoId)
        SELECT
            @PeriodoId, cr.EmpleadoId, cr.TotalPerc, cr.TotalDed, cr.Neto,
            CASE WHEN @EsPeriodicidadEspecial = 1 THEN N'E' ELSE N'O' END,
            cr.TotalGravado, cr.TotalExento, cr.SubPer, DATEDIFF(DAY, cr.FechaIngreso, @FechaFin) / 7,
            @FechaInicio, @FechaFin, @FechaPago, cr.DiasTrab,
            cr.SD, cr.SDI, cr.SBC, cr.NotasPrevias
        FROM #CalculoRecibo cr;

        INSERT INTO dbo.DocReciboDetalle (ReciboId, TipoConcepto, ClaveConceptoSAT, Descripcion, ImporteGravado, ImporteExento)
        SELECT ri.ReciboId, v.TipoConcepto, v.ClaveConceptoSAT, v.Descripcion, v.ImporteGravado, v.ImporteExento
        FROM #CalculoRecibo cr
        INNER JOIN #RecibosInsertados ri ON ri.EmpleadoId = cr.EmpleadoId
        CROSS APPLY (
            SELECT N'P', N'001', N'Sueldos, Salarios Rayas y Jornales', cr.SueldoDias, 0 WHERE cr.SueldoDias > 0
            UNION ALL
            SELECT N'P', N'001', N'Séptimo día (proporcional)', cr.PagoSeptimo, 0 WHERE cr.PagoSeptimo > 0
            UNION ALL
            SELECT N'P', N'019', N'Horas Extra Dobles', cr.ImpHED - cr.ExHE, cr.ExHE WHERE cr.ImpHED > 0
            UNION ALL
            SELECT N'P', N'019', N'Horas Extra Triples', cr.ImpHET, 0 WHERE cr.ImpHET > 0
            UNION ALL
            SELECT N'P', N'020', N'Prima Dominical', cr.ImpPD - cr.ExPD, cr.ExPD WHERE cr.ImpPD > 0
            UNION ALL
            SELECT N'P', N'038', N'Otras percepciones gravadas (incidencias)', cr.ConceptosGravados, 0 WHERE cr.ConceptosGravados > 0
            UNION ALL
            SELECT N'P', N'038', N'Otras percepciones exentas (incidencias)', 0, cr.ConceptosExentos WHERE cr.ConceptosExentos > 0
            UNION ALL
            SELECT N'O', N'002', N'Subsidio para el Empleo Efectivamente Entregado', 0, cr.SubPer WHERE cr.SubPer > 0
            UNION ALL
            SELECT N'D', N'002', N'ISR Retenido', cr.ISRPer, 0 WHERE cr.ISRPer > 0
            UNION ALL
            SELECT N'D', N'001', N'Seguridad Social (Cuota Obrera IMSS)', cr.CuoObr, 0 WHERE cr.CuoObr > 0
            UNION ALL
            SELECT N'D', N'010', N'Crédito INFONAVIT', cr.DescINFO, 0 WHERE cr.DescINFO > 0
            UNION ALL
            SELECT N'D', N'011', N'Pago de abonos INFONACOT', cr.DescFONA, 0 WHERE cr.DescFONA > 0
            UNION ALL
            SELECT N'D', N'012', N'Anticipo / Préstamo Empresa', cr.DescPrest, 0 WHERE cr.DescPrest > 0
            UNION ALL
            SELECT N'D', N'004', N'Otras deducciones (incidencias)', cr.ConceptosDeduccion, 0 WHERE cr.ConceptosDeduccion > 0
        ) v (TipoConcepto, ClaveConceptoSAT, Descripcion, ImporteGravado, ImporteExento);

        UPDATE dbo.ProcPeriodoNomina
           SET Estatus = 'CALCULADO',
               UsuarioCalculando = NULL,
               FechaInicioCalculo = NULL
         WHERE PeriodoId = @PeriodoId;

        INSERT INTO dbo.LogCalculo (PeriodoId, Tipo, Mensaje)
        VALUES (@PeriodoId, N'NOMINA', N'Nómina calculada exitosamente (modo conjunto).');

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        UPDATE dbo.ProcPeriodoNomina
           SET Estatus = @EstatusPrevio,
               UsuarioCalculando = NULL,
               FechaInicioCalculo = NULL
         WHERE PeriodoId = @PeriodoId;

        THROW;
    END CATCH
END;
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
