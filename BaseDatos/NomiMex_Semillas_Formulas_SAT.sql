-- =============================================================================
-- NomiMex - Paso 4 de 5: Semillas Oficiales SAT (Nómina 1.2 Rev. E / 2026) + Motor de Fórmulas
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
--       Periodo:     DIAS_PERIODO, DIAS_CALENDARIO_PERIODO, DESCANSOS, FESTIVOS_PERIODO, ES_ESPECIAL, ES_MENSUAL, ANIO_CALCULO, MES_CALCULO
--       Trabajador:  SD, SDI, SBC, HORAS_JORNADA, JORNADA_DIARIA, TIENE_DIAS_SEMANA, DIAS_SEMANA, ANIOS_SERVICIO,
--                    RETIENE_ISR, CALCULA_IMSS, APLICA_SUBSIDIO, INFONAVIT_CUOTA_FIJA, INFONAVIT_PORCENTAJE,
--                    INFONAVIT_VSM, INFONAVIT_DIAS_VIGENTES, FONACOT_ABONO, PRESTAMOS_ABONO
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
-- Es 100% idempotente. Ejecutar en UTF-8 con BOM:
--     sqlcmd -S .\SQLEXPRESS -E -I -f 65001 -d NomiMex -i NomiMex_Semillas_Formulas_SAT.sql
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
     N'Días laborables del periodo: días del periodo menos los descansos semanales',
     N'MAX(@DIAS_PERIODO - @DESCANSOS, 0)'),
    (N'DIAS_CONTRATADOS',
     N'Días laborables que cubre el contrato: días del periodo x días por semana / 7, sin rebasar los laborables',
     N'SI(@TIENE_DIAS_SEMANA = 0, @DIAS_LABORABLES, MIN(@DIAS_LABORABLES, REDONDEAR(@DIAS_PERIODO * @DIAS_SEMANA / 7, 4)))'),
    (N'DIAS_LABORABLES_PAGADOS',
     N'Días de sueldo: contratados menos faltas. Un periodo especial (SAT 99) no paga días de sueldo',
     N'SI(@ES_ESPECIAL = 1, 0, MAX(@DIAS_CONTRATADOS - @DIAS_DESCONTADOS, 0))'),
    (N'DIAS_SEPTIMO',
     N'Séptimo día proporcional (LFT Art. 69-72): descansos x días de sueldo / días laborables',
     N'SI(Y(@DESCANSOS > 0, @DIAS_LABORABLES > 0), REDONDEAR(@DESCANSOS * @DIAS_LABORABLES_PAGADOS / @DIAS_LABORABLES, 4), 0)'),
    (N'DIAS_TRABAJADOS',
     N'Días pagados del recibo: días de sueldo más séptimo día',
     N'@DIAS_LABORABLES_PAGADOS + @DIAS_SEPTIMO'),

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
     N'Cuota obrera IMSS sobre el SBC de los días pagados (CatCuotaIMSS); no aplica en periodo especial ni si el trabajador no calcula IMSS',
     N'SI(O(@CALCULA_IMSS = 0, @ES_ESPECIAL = 1), 0, CUOTA_IMSS_OBRERA(@SBC, REDONDEAR(@DIAS_TRABAJADOS, 2)))'),
    (N'INFONAVIT_PRORRATEO',
     N'Proporción del periodo cubierta por la vigencia del aviso INFONAVIT (alta, suspensión o baja a mitad del periodo)',
     N'SI(@DIAS_CALENDARIO_PERIODO > 0, MIN(@INFONAVIT_DIAS_VIGENTES / @DIAS_CALENDARIO_PERIODO, 1), 0)'),
    (N'INFONAVIT',
     N'Crédito INFONAVIT: cuota fija, % del SBC o veces salario mínimo por los días pagados, prorrateado por la vigencia del aviso; no se descuenta en periodo especial',
     N'SI(@ES_ESPECIAL = 1, 0, REDONDEAR((@INFONAVIT_CUOTA_FIJA + @SBC * @DIAS_TRABAJADOS * @INFONAVIT_PORCENTAJE / 100 + @INFONAVIT_VSM * @SMG * @DIAS_TRABAJADOS) * @INFONAVIT_PRORRATEO, 4))'),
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
    ( 10, 'P', '001', N'Sueldos, Salarios Rayas y Jornales',                    N'SUELDO_SIN_VACACIONES',       NULL,                         N'DIAS_SUELDO_SIN_VACACIONES', NULL),
    ( 15, 'P', '001', N'Sueldo de vacaciones',                                  N'VACACIONES_SUELDO_PERIODO',   NULL,                         N'DIAS_VACACIONES_PERIODO', NULL),
    ( 20, 'P', '001', N'Séptimo día (proporcional)',                            N'SEPTIMO_DIA',                 NULL,                         N'DIAS_SEPTIMO',            NULL),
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

IF (SELECT COUNT(*) FROM dbo.CatReciboRenglon) <> 20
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