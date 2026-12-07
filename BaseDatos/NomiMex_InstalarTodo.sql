-- ==============================================================================
-- NomiMex - Instalación completa en un solo paso (los 5 scripts, uno tras otro)
--
-- Ejecutar con sqlcmd DESDE la carpeta BaseDatos (las rutas de :r son relativas a ella):
--     cd BaseDatos
--     sqlcmd -S <servidor> -E -b -f 65001 -v BaseDatos=NomiMex -i NomiMex_InstalarTodo.sql
--
-- VALIDACIÓN: solo se instala cuando la base indicada en BaseDatos NO existe. Si ya existe, el paso 1
-- se detiene sin tocarla y los demás pasos no se ejecutan.
-- Si un paso falla, la ejecución se detiene y los siguientes no se ejecutan.
--
-- La aplicación ("Configuración > Crear base de datos") ejecuta estos mismos 5 scripts en el
-- mismo orden (ConfiguracionBLL.CrearBaseDatosDesdeScripts). Si se agrega o quita un paso,
-- actualice ambos lugares.
--
-- NomiMex_Mas-Farmacia.sql (empresa de ejemplo) NO forma parte de la instalación: es opcional
-- y se ejecuta a mano, después, sobre la base donde se quiera cargar.
-- ==============================================================================
:ON ERROR EXIT

PRINT '=== Paso 1/5: esquema, funciones, triggers y procedimientos de nómina ===';
GO
:r NomiMex_Instalacion.sql

PRINT '=== Paso 2/5: procedimientos de la aplicación ===';
GO
:r NomiMex_Complemento_Procedimientos.sql

PRINT '=== Paso 3/5: catálogos SAT y conceptos ===';
GO
:r NomiMex_Semillas_SAT_2026.sql

PRINT '=== Paso 4/5: fórmulas y parámetros de cálculo ===';
GO
:r NomiMex_Semillas_Formulas_SAT.sql

PRINT '=== Paso 5/5: carga inicial (reglas, tarifas, roles y usuario administrador) ===';
GO
:r NomiMex_DatosIniciales.sql

PRINT '=== NomiMex instalado en la base $(BaseDatos). Usuario inicial: admin ===';
GO
