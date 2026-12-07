-- ==============================================================================
-- NomiMex - Paso 5 de 5: datos iniciales para operar la aplicación de escritorio
-- Ejecutar al final, sobre una base creada por NomiMex_Instalacion.sql y después de
-- NomiMex_Complemento_Procedimientos.sql, NomiMex_Semillas_SAT_2026.sql y NomiMex_Semillas_Formulas_SAT.sql.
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
