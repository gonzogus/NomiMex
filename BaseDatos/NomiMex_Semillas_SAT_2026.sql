-- ==============================================================================
-- NomiMex - Paso 3 de 5: SEMILLAS SAT 2026, CONCEPTOS BASE Y CATÁLOGOS COMPLEMENTARIOS
-- Compatible 100% con el DDL de NomiMex_Instalacion.sql
-- Ejecutar siempre seguido de NomiMex_Semillas_Formulas_SAT.sql (paso 4): este script deja los
-- conceptos sin marcar como capturables y el paso 4 es el que los habilita como incidencia.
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
    (N'DIF', N'MEX', N'Ciudad de México'), (N'DUR', N'MEX', N'Durango'),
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
