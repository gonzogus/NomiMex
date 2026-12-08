using NomiMex.Datos;
using NomiMex.Entidades.Catalogos;
using NomiMex.Entidades.Configuracion;
using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Documentos;
using NomiMex.Entidades.Seguridad;
using NomiMex.Entidades.Vistas;
using NomiMex.Negocio;
using NomiMex.Presentacion;
using NomiMex.Presentacion.Formularios;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace NomiMex.Fase1.Tests
{
    internal static class Program
    {
        private static int errores;

        [STAThread]
        private static int Main()
        {
            Probar("Tarifa ISR y límites", TarifaISR);
            Probar("Subsidio de enero y febrero", SubsidioEneroFebrero);
            Probar("Mes de pago distinto al corte", MesPagoDistinto);
            Probar("Exclusión y límite del subsidio", ExclusionSubsidio);
            Probar("Entrega de subsidio según tabla", EntregaSubsidio);
            Probar("Cuota IMSS y exclusión", CuotaIMSS);
            Probar("Expresión de subsidio editable", FormulaEditable);
            Probar("Jerarquía y duplicados de parámetros", ParametrosJerarquicos);
            Probar("Política de la empresa frente a parámetros de cálculo", PoliticaYParametrosEspecificos);
            Probar("Descuento INFONAVIT topado al saldo del crédito", InfonavitTopadoAlSaldo);
            Probar("Alta a mitad del periodo paga solo los días desde el ingreso", AltaAMitadDePeriodo);
            Probar("Sueldo pendiente del finiquito acotado a los días sin pagar", FiniquitoSueldoPendienteAcotado);
            Probar("La sesión expira según su duración configurada", SesionExpira);
            Probar("Cambios concurrentes en reglas y salarios", ReglasYSalariosVigentes);
            Probar("Plantilla completa y recibos del periodo", PlantillaVigente);
            Probar("Periodo y jornada usados en el cálculo", PeriodoYJornadaVigentes);
            Probar("Tablas fiscales y política usadas en el cálculo", ValoresFiscalesVigentes);
            Probar("Régimen SAT 06 sin datos IMSS", AsimiladoSociedadCivil);
            Probar("Salario mínimo exento y cuota obrera de la cédula IMSS", SalarioMinimoYCedulaImss);
            Probar("Incidencias y festivos en fórmulas editables", IncidenciasEnFormulas);
            Probar("Conciliación respeta fórmulas editadas", ConciliacionConFormulasEditadas);
            Probar("Importes y bases de fórmulas", ImportesDeFormulas);
            Probar("Datos fiscales incompletos", DatosFiscalesIncompletos);
            Probar("Fecha y ejercicio de pago", FechaPago);
            Probar("Contraseñas de usuarios nuevos y existentes", Contrasenas);
            Probar("Permisos y validaciones de respaldo", Respaldo);
            Probar("Protección del respaldo en curso", RespaldoEnCurso);
            Probar("Aviso de bloqueo por inactividad pendiente", BloqueoInactividad);
            Probar("Cierre de nómina sin timbrado", CierreSinTimbrado);
            Probar("Lectura de hoja SAT y ceros iniciales", LecturaCatalogoSat);
            Probar("Validación estricta del catálogo SAT", ValidacionCatalogoSat);
            Probar("Catálogos de nómina y vigencia global", CatalogosNominaSat);
            Probar("Importación de códigos postales en dos partes", CodigosPostalesSat);
            Probar("Vista previa de cambios del catálogo SAT", VistaPreviaCatalogoSat);
            Probar("Rejillas y enlace de periodicidades", RejillasEmpresa);
            Probar("Acceso visible a la política de prestaciones", AccesoPoliticaEmpresa);
            Probar("Rejillas de empleados y nómina", RejillasEmpleadosNomina);
            Probar("Consulta de recibos con columnas relevantes y legibles", RejillasConsultaRecibos);
            Probar("Conservación del turno al editar empleado", TurnoEmpleado);
            Probar("Cuenta bancaria y empresa del empleado", CuentaYEmpresaEmpleado);
            Probar("Permisos y avisos en procesos del empleado", ProcesosEmpleado);
            Probar("Selección persistente para periodos especiales", SeleccionEmpleadosPeriodo);
            Probar("Empresa requerida para incidencias y exclusiones", EmpresaIncidencias);
            Probar("Empresa y validación de periodos especiales", EmpresaPeriodosYFestivos);
            Probar("Empresa y opción de faltas en prestaciones", EmpresaPrestaciones);
            Probar("Rejillas y distribución de vacaciones", RejillasVacaciones);
            Probar("Selección de periodos de vacaciones", DialogoVacaciones);
            Probar("Aguinaldo según política y fórmula vigentes", AguinaldoConPolitica);
            Probar("Finiquito y liquidación con fórmulas y política", FiniquitoConFormulas);
            Probar("Integración salarial por fórmula", IntegracionSalarialPorFormula);
            Probar("Parámetros de prestaciones en el recibo", ParametrosPrestacionesRecibo);
            Probar("Registro y permisos de créditos", ValidacionCreditos);
            Probar("Diseño y enlace de créditos", FormularioCreditos);
            Probar("Cambios concurrentes en incidencias y exclusiones", DatosCalculoVigentes);
            Probar("Layouts de dispersión e IDSE", LayoutsDispersionIdse);
            Probar("Generación y sellado de CFDI de nómina", GeneradorCfdi);
            Probar("Dígitos verificadores y coherencia de identificadores", IdentificadoresOficiales);
            Probar("Lectura de la carga masiva de incidencias", LecturaCargaIncidencias);
            Probar("Alertas automáticas de la prenómina", AlertasPrenomina);
            Probar("Permisos por rol administrados en la base", PermisosPorRol);
            Probar("Timbrado y cancelación con Finkok", ClienteFinkok);
            Probar("Reparto de PTU con fórmulas y en el recibo", PtuConFormulas);
            Probar("Ajuste anual de ISR con tarifa anual", AjusteAnualConFormulas);
            Probar("Cancelación segura de horas extra agrupadas", HorasExtraAgrupadas);
            Probar("Aviso de pago en otro ejercicio", AvisoPagoOtroEjercicio);
            Probar("Validación y permisos de turnos", ValidacionTurnos);
            Probar("Etapas guiadas del proceso de nómina", EtapasFlujoNomina);
            Probar("Trabajadores elegibles y controles de nómina", TrabajadoresElegiblesYControlesNomina);
            Probar("Situación del trabajador en el expediente", SituacionTrabajador);
            Probar("Validación en vivo del editor de fórmulas", EditorFormulas);
            Probar("Filtros y subtotales de la lista de raya", FiltrosListaRaya);
            Probar("Homogeneidad de formularios", HomogeneidadFormularios);
            Probar("Ventana principal respeta la barra de tareas", VentanaPrincipalRespetaBarraTareas);
            Probar("Menú lateral agrupado en secciones plegables", MenuLateralPorSecciones);
            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("NOMIMEX_TEST_SQL")))
                Console.WriteLine("OMITIDA: integración SQL (defina NOMIMEX_TEST_SQL para tempdb).");
            else
            {
                Probar("Inserción y actualización SQL de catálogos SAT", IntegracionCatalogosSat);
                Probar("Incidencias SQL para el motor", IntegracionIncidenciasSql);
                Probar("Calendarios y festivos con capturas", IntegracionCalendarioSql);
                Probar("Alcance SQL de festivos y periodos especiales", IntegracionPeriodosYFestivosSql);
                Probar("Empresa y pertenencia en incidencias SQL", IntegracionEmpresaIncidenciasSql);
                Probar("Cancelación transaccional de incidencias", IntegracionCancelacionSql);
                Probar("Amortización segura al cerrar", IntegracionAmortizacionesSql);
                Probar("Registro y cambios de créditos en SQL", IntegracionCreditosSql);
                Probar("Bloqueo de créditos durante emisión", IntegracionBloqueoCreditosSql);
                Probar("Bloqueo de fórmulas y salarios durante emisión", IntegracionBloqueoReglasYSalariosSql);
                Probar("Bloqueo de plantilla durante emisión", IntegracionBloqueoPlantillaSql);
                Probar("Bloqueo de periodo y jornada durante emisión", IntegracionBloqueoPeriodoJornadaSql);
                Probar("Bloqueo de valores fiscales durante emisión", IntegracionBloqueoFiscalSql);
                Probar("Cierre SQL completo con rollback", IntegracionCierreCompletoSql);
                Probar("Faltas de aguinaldo por fecha y fracción", IntegracionFaltasAguinaldoSql);
                Probar("Política de aguinaldo por fecha y empresa", IntegracionPoliticaAguinaldoSql);
                Probar("Protección de prestaciones históricas", IntegracionProteccionPrestacionesSql);
                Probar("Cuenta bancaria y contrato históricos en SQL", IntegracionCuentaContratoSql);
                Probar("Bloqueo de periodo durante capturas", IntegracionBloqueoPeriodoSql);
            }

            Console.WriteLine(errores == 0 ? "Todas las pruebas pasaron." : errores + " prueba(s) fallaron.");
            return errores == 0 ? 0 : 1;
        }

        private static void Probar(string nombre, Action prueba)
        {
            try
            {
                prueba();
                Console.WriteLine("OK: " + nombre);
            }
            catch (Exception ex)
            {
                errores++;
                Console.Error.WriteLine("ERROR: " + nombre + ": " + ex);
            }
        }

        private static object InvocarEstatico(Type tipo, string metodo, params object[] argumentos)
        {
            try
            {
                return tipo.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
                    .Single(m => m.Name == metodo && m.GetParameters().Length == argumentos.Length)
                    .Invoke(null, argumentos);
            }
            catch (TargetInvocationException ex) when (ex.InnerException is ExcepcionNegocio)
            {
                throw ex.InnerException;
            }
        }

        private static CatalogoSatDescriptor DescriptorSat(string clave)
        {
            return (CatalogoSatDescriptor)InvocarEstatico(typeof(CatalogoSatBLL), "Buscar", clave);
        }

        private static List<CatalogoSatFila> MapearSat(DataTable tabla, string clave)
        {
            return (List<CatalogoSatFila>)InvocarEstatico(typeof(CatalogoSatBLL), "Mapear",
                tabla, DescriptorSat(clave), new ResultadoImportacionSat());
        }

        private static void IntegracionCatalogosSat()
        {
            var cadena = new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("NOMIMEX_TEST_SQL"));
            if (!string.Equals(cadena.InitialCatalog, "tempdb", StringComparison.OrdinalIgnoreCase))
                throw new Exception("Las pruebas SQL requieren una conexión explícita a tempdb.");
            using (var cn = new SqlConnection(cadena.ConnectionString))
            {
                cn.Open();
                const string comun = "Clave nvarchar(8) NOT NULL PRIMARY KEY, Descripcion nvarchar(500) NOT NULL, " +
                    "FechaInicioVigencia date NOT NULL, FechaFinVigencia date NULL, Activo bit NOT NULL";
                EjecutarSql(cn, "CREATE TABLE #Banco (BancoId int NOT NULL, " + comun + ", RazonSocial nvarchar(500) NOT NULL)");
                EjecutarSql(cn, "CREATE TABLE #Regimen (RegimenFiscalId int NOT NULL, " + comun +
                    ", AplicaPersonaFisica bit NOT NULL, AplicaPersonaMoral bit NOT NULL)");
                EjecutarSql(cn, "CREATE TABLE #Moneda (" + comun + ", Decimales tinyint NOT NULL, PorcentajeVariacion decimal(10,4) NULL)");
                EjecutarSql(cn, "CREATE TABLE #Pais (" + comun + ", FormatoCodigoPostal nvarchar(1000), " +
                    "FormatoRegistroIdentidadTributaria nvarchar(1000), ValidacionRegistroIdentidadTributaria nvarchar(1000), Agrupaciones nvarchar(1000))");
                EjecutarSql(cn, "CREATE TABLE #Forma (" + comun + ", Bancarizado nvarchar(30) NOT NULL, NumeroOperacion nvarchar(30), " +
                    "RFCEmisorCuentaOrdenante nvarchar(30), CuentaOrdenante nvarchar(30), PatronCuentaOrdenante nvarchar(1000), " +
                    "RFCEmisorCuentaBeneficiario nvarchar(30), CuentaBeneficiario nvarchar(30), PatronCuentaBeneficiario nvarchar(1000), " +
                    "TipoCadenaPago nvarchar(30), NombreBancoEmisorExtranjero nvarchar(100))");
                EjecutarSql(cn, "CREATE TABLE #Unidad (Clave nvarchar(3) NOT NULL PRIMARY KEY, Nombre nvarchar(500) NOT NULL, " +
                    "Descripcion nvarchar(max), Nota nvarchar(max), Simbolo nvarchar(100), " +
                    "FechaInicioVigencia date NOT NULL, FechaFinVigencia date NULL, Activo bit NOT NULL)");
                EjecutarSql(cn, "CREATE TABLE #Comprobante (" + comun +
                    ", ValorMaximo decimal(24,6), ValorMaximoNS decimal(24,6), ValorMaximoNdS decimal(24,6))");
                EjecutarSql(cn, "CREATE TABLE #Uso (" + comun +
                    ", AplicaPersonaFisica bit NOT NULL, AplicaPersonaMoral bit NOT NULL)");

                var fila = new CatalogoSatFila { Clave = "001", Descripcion = "Inicial", TextoExtra = "Banco A", InicioVigencia = new DateTime(2022, 1, 1), Activo = true };
                GuardarSatPrueba(cn, "BANCO", "#Banco", fila, 1, false);
                fila.TextoExtra = "Banco B";
                GuardarSatPrueba(cn, "BANCO", "#Banco", fila, null, true);
                ExigirSql(cn, "SELECT COUNT(*) FROM #Banco WHERE BancoId = 1 AND RazonSocial = 'Banco B'");

                fila = new CatalogoSatFila { Clave = "601", Descripcion = "Régimen", InicioVigencia = new DateTime(2022, 1, 1), Activo = true, AplicaPersonaFisica = true };
                GuardarSatPrueba(cn, "REGIMEN_FISCAL", "#Regimen", fila, 1, false);
                fila.AplicaPersonaFisica = false; fila.AplicaPersonaMoral = true;
                GuardarSatPrueba(cn, "REGIMEN_FISCAL", "#Regimen", fila, null, true);
                ExigirSql(cn, "SELECT COUNT(*) FROM #Regimen WHERE AplicaPersonaFisica = 0 AND AplicaPersonaMoral = 1");

                fila = new CatalogoSatFila { Clave = "MXN", Descripcion = "Peso", InicioVigencia = new DateTime(2022, 1, 1), Activo = true, DecimalesMoneda = 2 };
                GuardarSatPrueba(cn, "MONEDA", "#Moneda", fila, null, false);
                fila.DecimalesMoneda = 4; fila.PorcentajeVariacionMoneda = 12.5m;
                GuardarSatPrueba(cn, "MONEDA", "#Moneda", fila, null, true);
                ExigirSql(cn, "SELECT COUNT(*) FROM #Moneda WHERE Decimales = 4 AND PorcentajeVariacion = 12.5");

                fila = new CatalogoSatFila { Clave = "MEX", Descripcion = "México", InicioVigencia = new DateTime(2022, 1, 1), Activo = true, Pais = new CatalogoSatPais { Agrupaciones = "A" } };
                GuardarSatPrueba(cn, "PAIS", "#Pais", fila, null, false);
                fila.Pais.Agrupaciones = "B"; fila.Pais.FormatoCodigoPostal = "[0-9]{5}";
                GuardarSatPrueba(cn, "PAIS", "#Pais", fila, null, true);
                ExigirSql(cn, "SELECT COUNT(*) FROM #Pais WHERE Agrupaciones = 'B' AND FormatoCodigoPostal = '[0-9]{5}'");

                fila = new CatalogoSatFila { Clave = "01", Descripcion = "Forma", InicioVigencia = new DateTime(2022, 1, 1), Activo = true, FormaPago = new CatalogoSatFormaPago { Bancarizado = "No" } };
                GuardarSatPrueba(cn, "FORMA_PAGO", "#Forma", fila, null, false);
                fila.FormaPago.Bancarizado = "Sí"; fila.FormaPago.NumeroOperacion = "Opcional";
                GuardarSatPrueba(cn, "FORMA_PAGO", "#Forma", fila, null, true);
                ExigirSql(cn, "SELECT COUNT(*) FROM #Forma WHERE Bancarizado = N'Sí' AND NumeroOperacion = 'Opcional'");

                fila = new CatalogoSatFila { Clave = "18", Descripcion = "Unidad", InicioVigencia = new DateTime(2022, 1, 1), Activo = true };
                GuardarSatPrueba(cn, "CLAVE_UNIDAD", "#Unidad", fila, null, false);
                ExigirSql(cn, "SELECT COUNT(*) FROM #Unidad WHERE Descripcion IS NULL AND Nota IS NULL AND Simbolo IS NULL");
                fila.TextoExtra = "Descripción"; fila.NotaUnidad = "Nota"; fila.SimboloUnidad = "u";
                GuardarSatPrueba(cn, "CLAVE_UNIDAD", "#Unidad", fila, null, true);
                ExigirSql(cn, "SELECT COUNT(*) FROM #Unidad WHERE Descripcion = N'Descripción' AND Nota = 'Nota' AND Simbolo = 'u'");

                fila = new CatalogoSatFila { Clave = "N", Descripcion = "Nómina", InicioVigencia = new DateTime(2022, 1, 1),
                    Activo = true, ValorMaximoNS = 999999999999999999.999999m, ValorMaximoNdS = 2m };
                GuardarSatPrueba(cn, "TIPO_COMPROBANTE", "#Comprobante", fila, null, false);
                ExigirSql(cn, "SELECT COUNT(*) FROM #Comprobante WHERE ValorMaximo IS NULL AND ValorMaximoNS = 999999999999999999.999999 AND ValorMaximoNdS = 2");
                fila.ValorMaximoNS = 0m;
                GuardarSatPrueba(cn, "TIPO_COMPROBANTE", "#Comprobante", fila, null, true);
                ExigirSql(cn, "SELECT COUNT(*) FROM #Comprobante WHERE ValorMaximoNS = 0");

                fila = new CatalogoSatFila { Clave = "CN01", Descripcion = "Nómina", InicioVigencia = new DateTime(2022, 1, 1),
                    Activo = true, AplicaPersonaFisica = true };
                GuardarSatPrueba(cn, "USO_CFDI", "#Uso", fila, null, false);
                fila.AplicaPersonaMoral = true;
                GuardarSatPrueba(cn, "USO_CFDI", "#Uso", fila, null, true);
                ExigirSql(cn, "SELECT COUNT(*) FROM #Uso WHERE AplicaPersonaFisica = 1 AND AplicaPersonaMoral = 1");
            }
        }

        private static void EjecutarSql(SqlConnection cn, string sql)
        {
            using (var comando = new SqlCommand(sql, cn)) comando.ExecuteNonQuery();
        }

        private static void ExigirSql(SqlConnection cn, string sql)
        {
            using (var comando = new SqlCommand(sql, cn))
                if (Convert.ToInt32(comando.ExecuteScalar()) != 1) throw new Exception("La comprobación SQL no produjo el resultado esperado: " + sql);
        }

        private static void GuardarSatPrueba(SqlConnection cn, string clave, string tabla, CatalogoSatFila fila, int? id, bool actualizar)
        {
            CatalogoSatDescriptor descriptor = DescriptorSat(clave);
            string sql = actualizar
                ? (string)InvocarEstatico(typeof(CatalogoSatDAL), "ConstruirUpdate", descriptor, tabla, "Clave", descriptor.ColumnaDescripcion)
                : (string)InvocarEstatico(typeof(CatalogoSatDAL), "ConstruirInsert", descriptor, tabla, descriptor.ColumnaId, "Clave", descriptor.ColumnaDescripcion);
            var parametros = (SqlParameter[])InvocarEstatico(typeof(CatalogoSatDAL), "ParametrosFila", descriptor, fila, fila.Clave, id);
            using (var comando = new SqlCommand(sql, cn))
            {
                comando.Parameters.AddRange(parametros);
                if (comando.ExecuteNonQuery() != 1) throw new Exception("La operación SQL SAT no afectó un renglón.");
            }
        }

        private static void EscribirEntrada(ZipArchive archivo, string nombre, string contenido)
        {
            using (var escritor = new StreamWriter(archivo.CreateEntry(nombre).Open()))
                escritor.Write(contenido);
        }

        private static void LecturaCatalogoSat()
        {
            string ruta = Path.Combine(Path.GetTempPath(), "NomiMexSat-" + Guid.NewGuid().ToString("N") + ".xlsx");
            try
            {
                using (var archivo = new ZipArchive(new FileStream(ruta, FileMode.CreateNew), ZipArchiveMode.Create))
                {
                    EscribirEntrada(archivo, "xl/workbook.xml",
                        @"<workbook xmlns=""http://schemas.openxmlformats.org/spreadsheetml/2006/main"" xmlns:r=""http://schemas.openxmlformats.org/officeDocument/2006/relationships""><sheets><sheet name=""c_Otro"" sheetId=""1"" r:id=""rId1""/><sheet name=""c_TipoRelacion"" sheetId=""2"" r:id=""rId2""/></sheets></workbook>");
                    EscribirEntrada(archivo, "xl/_rels/workbook.xml.rels",
                        @"<Relationships xmlns=""http://schemas.openxmlformats.org/package/2006/relationships""><Relationship Id=""rId1"" Target=""worksheets/sheet1.xml""/><Relationship Id=""rId2"" Target=""/xl/worksheets/sheet2.xml""/></Relationships>");
                    EscribirEntrada(archivo, "xl/styles.xml",
                        @"<styleSheet xmlns=""http://schemas.openxmlformats.org/spreadsheetml/2006/main""><numFmts count=""1""><numFmt numFmtId=""166"" formatCode=""00""/></numFmts><cellXfs count=""2""><xf numFmtId=""0""/><xf numFmtId=""166""/></cellXfs></styleSheet>");
                    EscribirEntrada(archivo, "xl/worksheets/sheet1.xml",
                        @"<worksheet xmlns=""http://schemas.openxmlformats.org/spreadsheetml/2006/main""><sheetData><row r=""1""><c r=""A1"" t=""inlineStr""><is><t>Incorrecta</t></is></c></row></sheetData></worksheet>");
                    EscribirEntrada(archivo, "xl/worksheets/sheet2.xml",
                        @"<worksheet xmlns=""http://schemas.openxmlformats.org/spreadsheetml/2006/main""><sheetData>
<row r=""1""><c r=""A1"" t=""inlineStr""><is><t>Título</t></is></c></row>
<row r=""5""><c r=""A5"" t=""inlineStr""><is><t>c_TipoRelacion</t></is></c><c r=""B5"" t=""inlineStr""><is><t>Descripción</t></is></c><c r=""C5"" t=""inlineStr""><is><t>Fecha inicio de vigencia</t></is></c><c r=""D5"" t=""inlineStr""><is><t>Fecha fin de vigencia</t></is></c></row>
<row r=""6""><c r=""A6"" s=""1""><v>1.0</v></c><c r=""B6"" t=""inlineStr""><is><t>Nota de crédito</t></is></c><c r=""C6""><v>44562</v></c></row>
</sheetData></worksheet>");
                }

                Type lector = typeof(CatalogoSatBLL).Assembly.GetType("NomiMex.Negocio.LectorExcelSat");
                var tabla = (DataTable)InvocarEstatico(lector, "LeerHoja", ruta, "c_TipoRelacion");
                List<CatalogoSatFila> filas = MapearSat(tabla, "TIPO_RELACION");
                if (filas.Count != 1 || filas[0].Clave != "01" || filas[0].Descripcion != "Nota de crédito" ||
                    filas[0].InicioVigencia != new DateTime(2022, 1, 1))
                    throw new Exception("No se preservaron la hoja, la clave o la vigencia del SAT.");
                ExigeError(() => InvocarEstatico(lector, "LeerHoja", ruta, "c_Estado"), "no contiene la hoja");
            }
            finally
            {
                if (File.Exists(ruta)) File.Delete(ruta);
            }
        }

        private static void ValidacionCatalogoSat()
        {
            var tabla = new DataTable();
            foreach (string columna in new[] { "c_Estado", "c_Pais", "Nombre del estado", "Fecha inicio de vigencia", "Fecha fin de vigencia" })
                tabla.Columns.Add(columna);
            tabla.Rows.Add("BC", "CAN", "Columbia Británica", "44562", "");
            tabla.Rows.Add("BC", "MEX", "Otro estado", "44562", "");
            List<CatalogoSatFila> filas = MapearSat(tabla, "ESTADO");
            if (filas.Count != 2 || filas[0].ClavePais != "CAN" || filas[1].ClavePais != "MEX")
                throw new Exception("No se respetó la clave compuesta de estado y país.");
            tabla.Rows.Add("BC", "CAN", "Duplicado", "44562", "");
            ExigeError(() => MapearSat(tabla, "ESTADO"), "duplicada");
            tabla.Rows.RemoveAt(2);
            tabla.Rows[1][3] = "fecha inválida";
            ExigeError(() => MapearSat(tabla, "ESTADO"), "vigencia");
            tabla.Rows[1][3] = "44562";
            tabla.Rows[1][4] = "invalida";
            ExigeError(() => MapearSat(tabla, "ESTADO"), "vigencia");
            tabla.Rows[1][0] = "";
            tabla.Rows[1][2] = "";
            ExigeError(() => MapearSat(tabla, "ESTADO"), "inválidos");
            InvocarEstatico(typeof(CatalogoSatBLL), "ExigirImportacionCompatible", DescriptorSat("CODIGO_POSTAL"));
        }

        private static void VistaPreviaCatalogoSat()
        {
            var actual = new DataTable();
            actual.Columns.Add("Clave", typeof(string));
            actual.Columns.Add("Descripcion", typeof(string));
            actual.Columns.Add("FechaInicioVigencia", typeof(DateTime));
            actual.Columns.Add("PorcentajeVariacion", typeof(decimal));
            actual.Columns.Add("Activo", typeof(bool));
            actual.Columns.Add("SoloEnBase", typeof(string));
            actual.Rows.Add("001", "Sueldos", new DateTime(2022, 1, 1), 0.35m, true, "x");
            actual.Rows.Add("002", "Gratificación", new DateTime(2022, 1, 1), 0.3500m, true, "x");
            actual.Rows.Add("003", "Aguinaldo", new DateTime(2022, 1, 1), 1m, true, "x");
            actual.Rows.Add("004", "Baja", new DateTime(2022, 1, 1), 1m, false, "x");

            var entrantes = new DataTable();
            entrantes.Columns.Add("Clave", typeof(object));
            entrantes.Columns.Add("Descripcion", typeof(object));
            entrantes.Columns.Add("FechaInicioVigencia", typeof(object));
            entrantes.Columns.Add("PorcentajeVariacion", typeof(object));
            entrantes.Columns.Add("Activo", typeof(object));
            entrantes.Rows.Add("001", "Sueldos ", new DateTime(2022, 1, 1, 0, 0, 0), 0.350m, true);
            entrantes.Rows.Add("002", "Gratificación anual", new DateTime(2022, 1, 1), 0.35m, true);
            entrantes.Rows.Add("005", "Nueva", new DateTime(2026, 1, 1), DBNull.Value, true);
            entrantes.Rows.Add("005", "Nueva corregida", new DateTime(2026, 1, 1), DBNull.Value, true);

            var vista = new VistaPreviaImportacionSat();
            InvocarEstatico(typeof(CatalogoSatBLL), "CompararConActual", vista, actual, entrantes, "Descripcion", false);
            if (vista.Nuevos != 1 || vista.Modificados != 2 || vista.SinCambios != 1 || vista.AusentesEnArchivo != 1)
                throw new Exception(string.Format("Conteos inesperados: N={0} M={1} S={2} A={3}",
                    vista.Nuevos, vista.Modificados, vista.SinCambios, vista.AusentesEnArchivo));
            CambioCatalogoSat cambio = vista.Cambios.Single(c => c.Clave == "002");
            if (cambio.Tipo != CambioCatalogoSat.Modificado || cambio.DescripcionActual != "Gratificación" ||
                cambio.Detalle.IndexOf("Descripcion", StringComparison.Ordinal) < 0 ||
                cambio.Detalle.IndexOf("PorcentajeVariacion", StringComparison.Ordinal) >= 0)
                throw new Exception("El detalle del cambio no refleja solo la descripción: " + cambio.Detalle);
            if (!vista.HayCambios || vista.ListaTruncada)
                throw new Exception("La vista previa debe tener cambios completos listados.");

            var estados = new DataTable();
            estados.Columns.Add("Clave", typeof(string));
            estados.Columns.Add("ClavePais", typeof(string));
            estados.Columns.Add("Descripcion", typeof(string));
            estados.Rows.Add("AGU", "MEX", "Aguascalientes");
            var estadosArchivo = new DataTable();
            estadosArchivo.Columns.Add("Clave", typeof(object));
            estadosArchivo.Columns.Add("ClavePais", typeof(object));
            estadosArchivo.Columns.Add("Descripcion", typeof(object));
            estadosArchivo.Rows.Add("AGU", "MEX", "Aguascalientes");
            estadosArchivo.Rows.Add("AGU", "USA", "Augusta");
            var vistaEstados = new VistaPreviaImportacionSat();
            InvocarEstatico(typeof(CatalogoSatBLL), "CompararConActual", vistaEstados, estados, estadosArchivo, "Descripcion", true);
            if (vistaEstados.Nuevos != 1 || vistaEstados.SinCambios != 1 || vistaEstados.Modificados != 0)
                throw new Exception("Los estados deben distinguirse por clave y país.");
        }

        private static void CodigosPostalesSat()
        {
            DataTable parte1 = TablaCodigoPostalSat();
            DataTable parte2 = TablaCodigoPostalSat();
            AgregarEncabezadoHusoHorario(parte1);
            AgregarEncabezadoHusoHorario(parte2);
            parte1.Rows.Add("1000.0", "AGU", "123.0", "1.0", "2.0", "43472", "", "Tiempo del Centro",
                "", "", "", "-6.0", "", "", "", "-6.0");
            parte1.Rows.Add("00002", "AGU", "", "", "0.0", "43472", "", "Tiempo del Centro",
                "", "", "", "-6.0", "", "", "", "-6.0");
            parte2.Rows.Add("99999.0", "ZAC", "", "", "1.0", "43472", "", "Tiempo del Centro",
                "", "", "", "-6.0", "", "", "", "-6.0");

            var resultado = new ResultadoImportacionSat();
            DataTable filas = (DataTable)InvocarEstatico(typeof(CatalogoSatBLL), "MapearCodigosPostales",
                parte1, parte2, resultado);
            if (filas.Rows.Count != 3 || filas.Rows[0]["Clave"].ToString() != "01000" ||
                filas.Rows[1]["Clave"].ToString() != "00002" || filas.Rows[2]["Clave"].ToString() != "99999")
                throw new Exception("No se conservaron los códigos de cinco dígitos entre las dos partes.");
            if ((byte)filas.Rows[0]["EstimuloFranjaFronteriza"] != 2 ||
                (byte)filas.Rows[1]["EstimuloFranjaFronteriza"] != 0 ||
                (byte)filas.Rows[2]["EstimuloFranjaFronteriza"] != 1)
                throw new Exception("No se conservaron los valores SAT del estímulo fronterizo.");
            if (filas.Rows[0]["ClaveMunicipio"].ToString() != "123" ||
                filas.Rows[0]["ClaveLocalidad"].ToString() != "01")
                throw new Exception("No se normalizaron las claves geográficas numéricas del SAT.");
            if (filas.Rows[1]["ClaveMunicipio"] != DBNull.Value ||
                filas.Rows[0]["FechaInicioVigencia"] is DateTime fecha && fecha != new DateTime(2019, 1, 7) ||
                filas.Rows[0]["FechaFinVigencia"] != DBNull.Value)
                throw new Exception("No se conservaron los campos opcionales o la fecha de vigencia.");
            if (resultado.RenglonesLeidos != 5)
                throw new Exception("No se contabilizaron las filas de ambas partes.");

            parte2.Rows[0][11] = "Columna incorrecta";
            ExigeError(() => InvocarEstatico(typeof(CatalogoSatBLL), "MapearCodigosPostales",
                parte1, parte2, new ResultadoImportacionSat()), "encabezados de huso horario");
            parte2.Rows[0][11] = "Diferencia_Horaria_Verano";
            parte2.Rows[1][4] = "3";
            ExigeError(() => InvocarEstatico(typeof(CatalogoSatBLL), "MapearCodigosPostales",
                parte1, parte2, new ResultadoImportacionSat()), "estímulo");
            parte2.Rows[1][4] = "1.0";
            parte2.Rows[1][6] = "43471";
            ExigeError(() => InvocarEstatico(typeof(CatalogoSatBLL), "MapearCodigosPostales",
                parte1, parte2, new ResultadoImportacionSat()), "vigencia");
            parte2.Rows[1][6] = "";
            parte2.Rows[1][2] = "12";
            ExigeError(() => InvocarEstatico(typeof(CatalogoSatBLL), "MapearCodigosPostales",
                parte1, parte2, new ResultadoImportacionSat()), "municipio");
            parte2.Rows[1][2] = "";

            parte2.Rows.Add("00002", "AGU", "", "", "0.0", "43472", "", "Tiempo del Centro",
                "", "", "", "-6.0", "", "", "", "-6.0");
            ExigeError(() => InvocarEstatico(typeof(CatalogoSatBLL), "MapearCodigosPostales",
                parte1, parte2, new ResultadoImportacionSat()), "duplicado");

            parte2.Rows.RemoveAt(parte2.Rows.Count - 1);
            parte2.Rows.Add("1234", "ZAC", "", "", "0.0", "43472", "", "Tiempo del Centro",
                "", "", "", "-6.0", "", "", "", "-6.0");
            ExigeError(() => InvocarEstatico(typeof(CatalogoSatBLL), "MapearCodigosPostales",
                parte1, parte2, new ResultadoImportacionSat()), "cinco dígitos");
            parte2.Rows.RemoveAt(parte2.Rows.Count - 1);
            parte2.Rows.Add("1234.5", "ZAC", "", "", "0.0", "43472", "", "Tiempo del Centro",
                "", "", "", "-6.0", "", "", "", "-6.0");
            ExigeError(() => InvocarEstatico(typeof(CatalogoSatBLL), "MapearCodigosPostales",
                parte1, parte2, new ResultadoImportacionSat()), "cinco dígitos");
        }

        private static void CatalogosNominaSat()
        {
            var jornada = new DataTable();
            jornada.Columns.Add("c_TipoJornada");
            jornada.Columns.Add("Descripción");
            jornada.ExtendedProperties["InicioVigenciaGlobal"] = "2017-01-01";
            jornada.ExtendedProperties["FinVigenciaGlobal"] = "";
            jornada.Rows.Add("01", "Diurna");
            var filas = MapearSat(jornada, "TIPO_JORNADA");
            if (filas.Count != 1 || filas[0].Clave != "01" || filas[0].InicioVigencia != new DateTime(2017, 1, 1))
                throw new Exception("No se conservó la vigencia global o la clave de la jornada.");
            jornada.ExtendedProperties["InicioVigenciaGlobal"] = "";
            ExigeError(() => MapearSat(jornada, "TIPO_JORNADA"), "vigencia");

            var banco = new DataTable();
            foreach (string columna in new[] { "c_Banco", "Descripción", "Nombre o razón social",
                "Fecha inicio de vigencia", "Fecha fin de vigencia" })
                banco.Columns.Add(columna);
            banco.Rows.Add("002", "Banco", "Razón social", "2017-01-01", "");
            filas = MapearSat(banco, "BANCO");
            if (filas[0].TextoExtra != "Razón social") throw new Exception("No se conservó la razón social bancaria.");
            banco.Rows[0][2] = "";
            ExigeError(() => MapearSat(banco, "BANCO"), "inválidos");

            var riesgo = new DataTable();
            foreach (string columna in new[] { "c_RiesgoPuesto", "Descripción", "Fecha inicio de vigencia", "Fecha fin de vigencia" })
                riesgo.Columns.Add(columna);
            riesgo.Rows.Add("1", "Clase I", "2017-01-01", "");
            riesgo.Rows.Add("99", "No aplica", "2017-08-13", "");
            if (MapearSat(riesgo, "RIESGO_PUESTO").Count != 2)
                throw new Exception("No se respetaron las claves del catálogo de riesgos.");

            var regimen = new DataTable();
            foreach (string columna in new[] { "c_RegimenFiscal", "Descripción", "Física", "Moral",
                "Fecha de inicio de vigencia", "Fecha de fin de vigencia" })
                regimen.Columns.Add(columna);
            regimen.Rows.Add("601.0", "General", "No", "Sí", "2022-01-01", "");
            filas = MapearSat(regimen, "REGIMEN_FISCAL");
            if (filas[0].Clave != "601" || filas[0].AplicaPersonaFisica || !filas[0].AplicaPersonaMoral)
                throw new Exception("No se conservó el régimen fiscal y su aplicación.");
            regimen.Rows[0][2] = "Desconocido";
            ExigeError(() => MapearSat(regimen, "REGIMEN_FISCAL"), "Sí o No");

            var formaPago = new DataTable();
            foreach (string columna in new[] { "c_FormaPago", "Descripción", "Bancarizado", "Número de operación",
                "RFC del Emisor de la cuenta ordenante", "Cuenta Ordenante", "Patrón para cuenta ordenante",
                "RFC del Emisor Cuenta de Beneficiario", "Cuenta de Benenficiario", "Patrón para cuenta Beneficiaria",
                "Tipo Cadena Pago", "Nombre del Banco emisor de la cuenta ordenante en caso de extranjero",
                "Fecha inicio de vigencia", "Fecha fin de vigencia" })
                formaPago.Columns.Add(columna);
            formaPago.Rows.Add("12.0", "Efectivo", "No", "Opcional", "No", "No", "No", "No", "No", "No",
                "No", "No", "2022-01-01", "");
            filas = MapearSat(formaPago, "FORMA_PAGO");
            if (filas[0].Clave != "12" || filas[0].FormaPago.Bancarizado != "No" || filas[0].FormaPago.NumeroOperacion != "Opcional")
                throw new Exception("No se conservaron los campos de la forma de pago.");
            formaPago.Rows[0][2] = "";
            ExigeError(() => MapearSat(formaPago, "FORMA_PAGO"), "forma de pago");

            var pais = new DataTable();
            foreach (string columna in new[] { "c_Pais", "Descripción", "Formato de código postal",
                "Formato de Registro de Identidad Tributaria", "Validación del Registro de Identidad Tributaria", "Agrupaciones" })
                pais.Columns.Add(columna);
            Type lector = typeof(CatalogoSatBLL).Assembly.GetType("NomiMex.Negocio.LectorExcelSat");
            InvocarEstatico(lector, "RegistrarVigenciaGlobal", pais,
                new[] { "Fecha  inicio de vigencia del catálogo", "Fecha fin de vigencia del catálogo" },
                new[] { "2022-01-01", "" });
            pais.Rows.Add("MEX", "México", "[0-9]{5}", "", "", "");
            filas = MapearSat(pais, "PAIS");
            if (filas[0].Pais.FormatoCodigoPostal != "[0-9]{5}" || filas[0].InicioVigencia != new DateTime(2022, 1, 1))
                throw new Exception("No se preservaron el formato postal y la vigencia global del país.");

            var moneda = new DataTable();
            foreach (string columna in new[] { "c_Moneda", "Descripción", "Decimales", "Porcentaje variación",
                "Fecha inicio de vigencia", "Fecha fin de vigencia" })
                moneda.Columns.Add(columna);
            moneda.Rows.Add("MXN", "Peso mexicano", "2", "5.0", "2022-01-01", "");
            filas = MapearSat(moneda, "MONEDA");
            if (filas[0].DecimalesMoneda != 2 || filas[0].PorcentajeVariacionMoneda != 5m)
                throw new Exception("No se conservaron los datos de la moneda.");
            moneda.Rows[0][2] = "7";
            ExigeError(() => MapearSat(moneda, "MONEDA"), "decimales");

            var unidad = new DataTable();
            foreach (string columna in new[] { "c_ClaveUnidad", "Nombre", "Descripción", "Nota",
                "Fecha de inicio de vigencia", "Fecha de fin de vigencia", "Símbolo" })
                unidad.Columns.Add(columna);
            unidad.Rows.Add("18.0", "Tambor", "", "Nota", "2022-01-01", "", "u");
            filas = MapearSat(unidad, "CLAVE_UNIDAD");
            if (filas[0].Clave != "18" || filas[0].TextoExtra != "" || filas[0].NotaUnidad != "Nota")
                throw new Exception("No se preservaron los datos de unidad SAT.");

            var comprobante = new DataTable();
            foreach (string columna in new[] { "c_TipoDeComprobante", "Descripción", "Valor máximo", "Columna4",
                "Fecha inicio de vigencia", "Fecha fin de vigencia" })
                comprobante.Columns.Add(columna);
            comprobante.Rows.Add("N", "Nómina", "NS", "NdS", "2022-01-01", "");
            comprobante.Rows.Add("", "", "999999999999999999.999999", "2", "2022-01-01", "");
            filas = MapearSat(comprobante, "TIPO_COMPROBANTE");
            if (filas.Count != 1 || filas[0].ValorMaximoComprobante != null ||
                filas[0].ValorMaximoNS != 999999999999999999.999999m || filas[0].ValorMaximoNdS != 2m)
                throw new Exception("No se preservaron los máximos NS y NdS.");
            comprobante.Rows[1][3] = "2.1234567";
            ExigeError(() => MapearSat(comprobante, "TIPO_COMPROBANTE"), "máximo");

            var uso = new DataTable();
            foreach (string columna in new[] { "c_UsoCFDI", "Descripción", "Aplica para tipo persona", "Columna4",
                "Fecha inicio de vigencia", "Fecha fin de vigencia", "Régimen Fiscal Receptor" })
                uso.Columns.Add(columna);
            uso.Rows.Add("", "", "Física", "Moral", "", "", "");
            uso.Rows.Add("CN01", "Nómina", "Sí", "No", "2022-01-01", "", "605.0");
            filas = MapearSat(uso, "USO_CFDI");
            if (filas.Count != 1 || !filas[0].AplicaPersonaFisica || filas[0].AplicaPersonaMoral ||
                filas[0].RegimenesUsoCFDI.Single() != "605")
                throw new Exception("No se preservaron los regímenes del uso CFDI.");
            uso.Rows[1][6] = "605, 605";
            ExigeError(() => MapearSat(uso, "USO_CFDI"), "duplicado");

            var productos = new DataTable();
            foreach (string columna in new[] { "c_ClaveProdServ", "Descripción", "Incluir IVA trasladado", "Incluir IEPS trasladado",
                "Complemento que debe incluir", "FechaInicioVigencia", "FechaFinVigencia", "Estímulo Franja Fronteriza", "Palabras similares" })
                productos.Columns.Add(columna);
            productos.Rows.Add("1.01015E7", "Producto", "Opcional", "Opcional", "", "2022-01-01", "", "1.0", "");
            var mapeados = (DataTable)InvocarEstatico(typeof(CatalogoSatBLL), "MapearProductos", productos, new ResultadoImportacionSat());
            if ((string)mapeados.Rows[0]["Clave"] != "10101500" || !(bool)mapeados.Rows[0]["EstimuloFranjaFronteriza"])
                throw new Exception("No se preservó el producto SAT.");
            productos.Rows[0][7] = "2";
            ExigeError(() => InvocarEstatico(typeof(CatalogoSatBLL), "MapearProductos", productos, new ResultadoImportacionSat()), "estímulo");
        }

        private static DataTable TablaCodigoPostalSat()
        {
            var tabla = new DataTable();
            foreach (string columna in new[]
            {
                "c_CodigoPostal", "c_Estado", "c_Municipio", "c_Localidad",
                "Estímulo Franja Fronteriza", "Fecha inicio de vigencia", "Fecha fin de vigencia",
                "Referencias del Huso Horario", "Columna9", "Columna10", "Columna11",
                "Columna12", "Columna13", "Columna14", "Columna15", "Columna16"
            })
                tabla.Columns.Add(columna);
            return tabla;
        }

        private static void AgregarEncabezadoHusoHorario(DataTable tabla)
        {
            object[] encabezado = new object[tabla.Columns.Count];
            encabezado[7] = "Descripción del Huso Horario";
            encabezado[8] = "Mes_Inicio_Horario_Verano";
            encabezado[9] = "Día_Inicio_Horario_Verano";
            encabezado[10] = "Día_Inicio_Horario_Verano";
            encabezado[11] = "Diferencia_Horaria_Verano";
            encabezado[12] = "Mes_Inicio_Horario_Invierno";
            encabezado[13] = "Día_Inicio_Horario_Invierno";
            encabezado[14] = "Día_Inicio_Horario_Invierno";
            encabezado[15] = "Diferencia_Horaria_Invierno";
            tabla.Rows.Add(encabezado);
        }

        private static void HomogeneidadFormularios()
        {
            string raiz = AppDomain.CurrentDomain.BaseDirectory;
            while (raiz != null && !File.Exists(Path.Combine(raiz, "NomiMex.sln")))
                raiz = Path.GetDirectoryName(raiz.TrimEnd(Path.DirectorySeparatorChar));
            if (raiz == null) throw new Exception("No se encontró la raíz del repositorio.");
            string carpeta = Path.Combine(raiz, "NomiMex.Presentacion", "Formularios");
            var prefijos = new HashSet<string> { "bs", "btn", "chk", "clb", "cmb", "cms", "col", "dgv", "dtp", "err", "fbd", "grp",
                "lbl", "lnk", "lst", "mnu", "nud", "ofd", "pdg", "pic", "pnl", "ppd", "prn", "rdo", "spl", "tab", "tlp", "tmr", "txt" };
            var fallas = new List<string>();

            foreach (string disenador in Directory.GetFiles(carpeta, "*.Designer.cs"))
            {
                string formulario = Path.GetFileName(disenador).Replace(".Designer.cs", "");
                string diseno = File.ReadAllText(disenador);
                string codigo = File.ReadAllText(Path.Combine(carpeta, formulario + ".cs"));

                foreach (Match campo in Regex.Matches(diseno, @"^\s*(?:private|internal|public|protected) [\w\.]+ (\w+);", RegexOptions.Multiline))
                {
                    string nombre = campo.Groups[1].Value;
                    if (nombre != "components" && !prefijos.Contains(Regex.Match(nombre, "^[a-z]+").Value))
                        fallas.Add(formulario + ": prefijo no estándar en " + nombre);
                }

                if (!Regex.IsMatch(diseno, @"this\.Font = new (?:System\.Drawing\.)?Font\(""Segoe UI"""))
                    fallas.Add(formulario + ": la fuente del formulario no es Segoe UI");
                foreach (Match fuente in Regex.Matches(diseno + codigo, @"Font\(""([^""]+)"""))
                    if (fuente.Groups[1].Value != "Segoe UI")
                        fallas.Add(formulario + ": tipografía no institucional " + fuente.Groups[1].Value);
                if (!diseno.Contains("this.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(44)))), ((int)(((byte)(89)))))") ||
                    !diseno.Contains("this.lblTitulo.Text") ||
                    !diseno.Contains("this.pnlLineaEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))))"))
                    fallas.Add(formulario + ": falta el encabezado institucional");

                foreach (Match rejilla in Regex.Matches(diseno, @"^\s*private System\.Windows\.Forms\.DataGridView (\w+);", RegexOptions.Multiline))
                {
                    string dgv = rejilla.Groups[1].Value;
                    if (!EstiloRejilla(diseno, dgv, "AlternatingRowsDefaultCellStyle", 244, 246, 249) ||
                        !EstiloRejilla(diseno, dgv, "ColumnHeadersDefaultCellStyle", 15, 44, 89))
                        fallas.Add(formulario + ": estilo de rejilla no estándar en " + dgv);
                }

                foreach (Match manejador in Regex.Matches(codigo, @"void (\w+_\w+)\(object sender"))
                {
                    string nombre = manejador.Groups[1].Value;
                    if (!diseno.Contains(nombre) && Regex.Matches(codigo, @"\b" + nombre + @"\b").Count < 2)
                        fallas.Add(formulario + ": manejador sin enlazar " + nombre);
                }

                if (codigo.Contains("MessageBox.Show") || diseno.Contains("MessageBox.Show"))
                    fallas.Add(formulario + ": usa MessageBox.Show en lugar de Mensajes");
                if (Regex.IsMatch(codigo, @"\bSql(?:Connection|Command|DataAdapter)\b"))
                    fallas.Add(formulario + ": contiene acceso directo a SQL");

                var indices = Regex.Matches(diseno, @"this\.(\w+)\.TabIndex = (\d+);").Cast<Match>()
                    .GroupBy(m => m.Groups[1].Value).ToDictionary(g => g.Key, g => g.Last().Groups[2].Value);
                foreach (var padre in Regex.Matches(diseno, @"this\.(?:(\w+)\.)?Controls\.Add\(this\.(\w+)\);").Cast<Match>()
                    .GroupBy(m => m.Groups[1].Value))
                {
                    var repetidos = padre.Select(m => m.Groups[2].Value).Distinct().Where(indices.ContainsKey)
                        .GroupBy(h => indices[h]).Where(g => g.Count() > 1).Select(g => string.Join("/", g));
                    foreach (string grupo in repetidos)
                        fallas.Add(formulario + ": TabIndex repetido en " + (padre.Key == "" ? "el formulario" : padre.Key) + ": " + grupo);
                }
            }

            if (fallas.Count > 0)
                throw new Exception("Formularios fuera del estándar:" + Environment.NewLine + string.Join(Environment.NewLine, fallas));
        }

        private static bool EstiloRejilla(string diseno, string dgv, string estilo, int r, int g, int b)
        {
            string color = ".BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(" + r + ")))), ((int)(((byte)(" + g + ")))), ((int)(((byte)(" + b + ")))))";
            if (diseno.Contains("this." + dgv + "." + estilo + color))
                return true;
            Match variable = Regex.Match(diseno, @"this\." + dgv + @"\." + estilo + @" = (\w+);");
            return variable.Success && diseno.Contains(variable.Groups[1].Value + color);
        }

        private static void RejillasEmpresa()
        {
            FieldInfo cadena = typeof(ConexionBD).GetField("_cadenaConexion", BindingFlags.Static | BindingFlags.NonPublic);
            object anterior = cadena.GetValue(null);
            ConexionBD.CadenaConexion = "Data Source=localhost;Initial Catalog=NoUsar;Integrated Security=True";
            try
            {
                using (var formulario = new FrmCatEmpresa())
                {
                    const BindingFlags campos = BindingFlags.Instance | BindingFlags.NonPublic;
                    var empresas = (DataGridView)typeof(FrmCatEmpresa).GetField("dgvEmpresas", campos).GetValue(formulario);
                    var periodicidades = (DataGridView)typeof(FrmCatEmpresa).GetField("dgvPeriodicidades", campos).GetValue(formulario);
                    if (empresas.Columns.Count != 2 || empresas.Columns[0].DataPropertyName != "RFC" ||
                        empresas.Columns[1].DataPropertyName != "RazonSocial" || periodicidades.Columns.Count != 9)
                        throw new Exception("Las columnas no coinciden con la configuración anterior.");
                    typeof(FrmCatEmpresa).GetMethod("ConfigurarGridPeriodicidades", campos).Invoke(formulario, null);
                    for (int i = 3; i <= 6; i++)
                    {
                        var columna = (DataGridViewComboBoxColumn)periodicidades.Columns[i];
                        if (columna.ValueMember != "Valor" || columna.DisplayMember != "Nombre" ||
                            ((Array)columna.DataSource).Length != 7)
                            throw new Exception("El enlace de días de la periodicidad es incorrecto.");
                    }
                }

            }
            finally
            {
                cadena.SetValue(null, anterior);
            }
        }

        private static void AccesoPoliticaEmpresa()
        {
            using (var formulario = new FrmCatEmpresa())
            {
                var barra = formulario.Controls.Find("pnlToolbar", true).Single();
                var contenido = formulario.Controls.Find("splMain", true).Single();
                var politica = (Button)barra.Controls.Find("btnPolitica", false).Single();
                var controles = barra.Controls.Cast<Control>().ToArray();
                foreach (int ancho in new[] { 1080, 800, 560 })
                {
                    formulario.ClientSize = new System.Drawing.Size(ancho, 566);
                    formulario.PerformLayout();
                    barra.PerformLayout();
                    if (barra.Bounds.IntersectsWith(contenido.Bounds))
                        throw new Exception("La barra tapa el contenido de empresas con ancho " + ancho + ".");
                    for (int i = 0; i < controles.Length; i++)
                    {
                        Control control = controles[i];
                        if (!barra.ClientRectangle.Contains(control.Bounds))
                            throw new Exception("El control " + control.Name + " queda fuera de la barra con ancho " + ancho + ".");
                        for (int j = i + 1; j < controles.Length; j++)
                            if (control.Bounds.IntersectsWith(controles[j].Bounds))
                                throw new Exception("Los controles " + control.Name + " y " + controles[j].Name + " se superponen.");
                    }
                }
                if (politica.Text != "Política de prestaciones" ||
                    TextRenderer.MeasureText(politica.Text, politica.Font).Width + 12 > politica.ClientSize.Width)
                    throw new Exception("El acceso no identifica la política de prestaciones.");

                const BindingFlags campos = BindingFlags.Instance | BindingFlags.NonPublic;
                Type tipo = typeof(FrmCatEmpresa);
                MethodInfo modo = tipo.GetMethod("EstablecerModoEdicion", campos);
                modo.Invoke(formulario, new object[] { false });
                if (politica.Enabled)
                    throw new Exception("La política se habilita sin seleccionar una empresa.");
                tipo.GetField("_empresaIdActual", campos).SetValue(formulario, 1);
                modo.Invoke(formulario, new object[] { false });
                if (!politica.Enabled)
                    throw new Exception("La política no se habilita al seleccionar una empresa.");
                modo.Invoke(formulario, new object[] { true });
                if (politica.Enabled)
                    throw new Exception("La política se habilita durante la edición de la empresa.");
            }
        }

        private static void TurnoEmpleado()
        {
            FieldInfo cadena = typeof(ConexionBD).GetField("_cadenaConexion", BindingFlags.Static | BindingFlags.NonPublic);
            object anterior = cadena.GetValue(null);
            ConexionBD.CadenaConexion = "Data Source=localhost;Initial Catalog=NoUsar;Integrated Security=True";
            try
            {
                ConSesion("ADMIN", () =>
                {
                    typeof(SesionActual).GetMethod("SeleccionarEmpresa", BindingFlags.Static | BindingFlags.NonPublic)
                        .Invoke(null, new object[] { new NomiMex.Entidades.Catalogos.CatEmpresa { EmpresaId = 1, Activa = true } });
                    using (var formulario = new FrmCatEmpleados())
                    {
                        const BindingFlags campos = BindingFlags.Instance | BindingFlags.NonPublic;
                        Type tipo = typeof(FrmCatEmpleados);
                        tipo.GetField("_empresaId", campos).SetValue(formulario, 1);
                        tipo.GetField("_empleadoIdSeleccionado", campos).SetValue(formulario, 10);
                        tipo.GetField("_turnosTodos", campos).SetValue(formulario, new List<ItemCatalogo>
                        {
                            new ItemCatalogo { Id = 42, Descripcion = "Turno de prueba" },
                            new ItemCatalogo { Id = 43, Descripcion = "Turno histórico (inactivo)" }
                        });
                        tipo.GetMethod("MostrarTurnos", campos).Invoke(formulario, new object[] { 42 });
                        foreach (string nombre in new[] { "cmbEstatus", "cmbSexo", "cmbEstadoCivil", "cmbZonaSMG" })
                            ((ComboBox)tipo.GetField(nombre, campos).GetValue(formulario)).Items.Add(string.Empty);
                        ((TextBox)tipo.GetField("txtSalarioDiario", campos).GetValue(formulario)).Text = "500";
                        var expediente = (EmpleadoExpediente)tipo.GetMethod("LeerFormulario", campos).Invoke(formulario, null);
                        if (expediente.Empleado.TurnoId != 42)
                            throw new Exception("La edición elimina el turno existente.");
                        tipo.GetMethod("LimpiarFormulario", campos).Invoke(formulario, null);
                        ((TextBox)tipo.GetField("txtSalarioDiario", campos).GetValue(formulario)).Text = "500";
                        expediente = (EmpleadoExpediente)tipo.GetMethod("LeerFormulario", campos).Invoke(formulario, null);
                        if (expediente.Empleado.TurnoId.HasValue)
                            throw new Exception("El turno anterior se propagó a un empleado nuevo.");
                        tipo.GetMethod("MostrarTurnos", campos).Invoke(formulario, new object[] { 43 });
                        expediente = (EmpleadoExpediente)tipo.GetMethod("LeerFormulario", campos).Invoke(formulario, null);
                        if (expediente.Empleado.TurnoId != 43)
                            throw new Exception("No se conserva un turno histórico inactivo.");
                        tipo.GetMethod("MostrarTurnos", campos).Invoke(formulario, new object[] { null });
                        var combo = (ComboBox)tipo.GetField("cmbTurno", campos).GetValue(formulario);
                        if (combo.Items.Cast<ItemCatalogo>().Any(t => t.Id == 43))
                            throw new Exception("Un turno inactivo quedó disponible para otro empleado.");
                    }
                });
            }
            finally { cadena.SetValue(null, anterior); }
        }

        private static void RejillasEmpleadosNomina()
        {
            FieldInfo cadena = typeof(ConexionBD).GetField("_cadenaConexion", BindingFlags.Static | BindingFlags.NonPublic);
            object anterior = cadena.GetValue(null);
            ConexionBD.CadenaConexion = "Data Source=localhost;Initial Catalog=NoUsar;Integrated Security=True";
            try
            {
                using (var empleados = new FrmCatEmpleados())
                {
                    var lista = (DataGridView)empleados.Controls.Find("dgvEmpleados", true).Single();
                    var percepciones = (DataGridView)empleados.Controls.Find("dgvIncidenciasFijas", true).Single();
                    var deducciones = (DataGridView)empleados.Controls.Find("dgvDeduccionesFijas", true).Single();
                    if (lista.AutoGenerateColumns || lista.Columns.Count != 5 ||
                        lista.Columns[1].DataPropertyName != "NombreCompleto")
                        throw new Exception("La lista de empleados perdió sus columnas enlazadas.");
                    foreach (var grid in new[] { percepciones, deducciones })
                    {
                        if (grid.AutoGenerateColumns || grid.Columns.Count != 4 ||
                            grid.Columns[1].DataPropertyName != "CantidadTexto" ||
                            grid.Columns[1].DefaultCellStyle.Alignment != DataGridViewContentAlignment.MiddleRight ||
                            !(grid.Columns[3] is DataGridViewCheckBoxColumn) ||
                            grid.Columns[3].DataPropertyName != "Activo")
                            throw new Exception("La rejilla de conceptos fijos no conserva su configuración.");
                    }
                }

                using (var nomina = new FrmProcNomina())
                {
                    var periodos = (DataGridView)nomina.Controls.Find("dgvPeriodosFiscal", true).Single();
                    var percepciones = (DataGridView)nomina.Controls.Find("dgvPercepciones", true).Single();
                    var deducciones = (DataGridView)nomina.Controls.Find("dgvDeducciones", true).Single();
                    if (periodos.AutoGenerateColumns || periodos.Columns.Count != 4 ||
                        periodos.Columns[3].DataPropertyName != "EstatusGeneral" ||
                        periodos.Columns[1].DefaultCellStyle.Format != "dd/MM/yyyy")
                        throw new Exception("La rejilla de periodos no conserva su configuración.");
                    foreach (var grid in new[] { percepciones, deducciones })
                    {
                        if (grid.AutoGenerateColumns || grid.Columns.Count != 7 ||
                            grid.Columns[2].DataPropertyName != "CantidadTexto" ||
                            grid.Columns[5].DefaultCellStyle.Format != "C2" ||
                            grid.Columns[3].Visible || grid.Columns[4].Visible || grid.Columns[6].Visible)
                            throw new Exception("La rejilla del recibo no conserva sus columnas o visibilidad inicial.");
                    }
                    ((CheckBox)nomina.Controls.Find("chkVerImpuestos", true).Single()).Checked = true;
                    if (!percepciones.Columns[3].Visible || !deducciones.Columns[6].Visible)
                        throw new Exception("El control de impuestos no actualiza las dos rejillas.");
                }
            }
            finally { cadena.SetValue(null, anterior); }
        }

        private static void RejillasConsultaRecibos()
        {
            using (var formulario = new FrmDocRecibos())
            {
                var recibos = (DataGridView)formulario.Controls.Find("dgvRecibos", true).Single();
                var detalle = (DataGridView)formulario.Controls.Find("dgvDetalle", true).Single();
                if (recibos.AutoGenerateColumns || detalle.AutoGenerateColumns ||
                    !recibos.Columns.Cast<DataGridViewColumn>().Select(c => c.DataPropertyName)
                        .SequenceEqual(new[] { "NumeroEmpleado", "NombreEmpleado", "TotalPercepciones",
                            "TotalDeducciones", "NetoPagar", "Estatus" }) ||
                    !detalle.Columns.Cast<DataGridViewColumn>().Select(c => c.DataPropertyName)
                        .SequenceEqual(new[] { "TipoConceptoTexto", "Descripcion", "ImporteTotal" }))
                    throw new Exception("La consulta expone columnas internas o duplicadas en lugar del resumen del recibo.");

                foreach (int ancho in new[] { 1050, 850 })
                {
                    formulario.ClientSize = new System.Drawing.Size(ancho, 704);
                    formulario.PerformLayout();
                    foreach (var grid in new[] { recibos, detalle })
                    {
                        grid.PerformLayout();
                        foreach (DataGridViewColumn columna in grid.Columns)
                        {
                            int anchoEncabezado = TextRenderer.MeasureText(columna.HeaderText,
                                grid.ColumnHeadersDefaultCellStyle.Font).Width + 24;
                            if (columna.Width < anchoEncabezado || columna.MinimumWidth < anchoEncabezado ||
                                grid.ScrollBars != ScrollBars.Both)
                                throw new Exception("Un encabezado se comprime en la consulta: " + columna.HeaderText);
                            if (columna.ValueType == typeof(decimal) ||
                                columna.DataPropertyName.StartsWith("Total") ||
                                columna.DataPropertyName == "NetoPagar" || columna.DataPropertyName == "ImporteTotal")
                            {
                                if (columna.DefaultCellStyle.Format != "C2" ||
                                    columna.DefaultCellStyle.Alignment != DataGridViewContentAlignment.MiddleRight)
                                    throw new Exception("Un importe perdió su formato monetario en la consulta.");
                            }
                        }
                    }
                }

                detalle.BindingContext = new BindingContext();
                detalle.DataSource = new List<DocReciboDetalle>
                {
                    new DocReciboDetalle { TipoConcepto = "P", Descripcion = "Sueldo",
                        ImporteGravado = 800m, ImporteExento = 200m }
                };
                if (detalle.Columns.Count != 3 || detalle.Rows.Count != 1 ||
                    Convert.ToString(detalle.Rows[0].Cells["colTipoConcepto"].Value) != "Percepción" ||
                    Convert.ToString(detalle.Rows[0].Cells["colConcepto"].Value) != "Sueldo" ||
                    Convert.ToDecimal(detalle.Rows[0].Cells["colImporte"].Value) != 1000m)
                    throw new Exception("El detalle no enlaza el tipo, concepto e importe del recibo.");
            }
        }

        private static void RejillasVacaciones()
        {
            FieldInfo cadena = typeof(ConexionBD).GetField("_cadenaConexion", BindingFlags.Static | BindingFlags.NonPublic);
            object anterior = cadena.GetValue(null);
            ConexionBD.CadenaConexion = "Data Source=localhost;Initial Catalog=NoUsar;Integrated Security=True";
            try
            {
                using (var formulario = new FrmCalculoVacaciones())
                {
                    var saldos = (DataGridView)formulario.Controls.Find("dgvSaldos", true).Single();
                    var desglose = (DataGridView)formulario.Controls.Find("dgvDesglose", true).Single();
                    var enviadas = (DataGridView)formulario.Controls.Find("dgvEnviadas", true).Single();
                    if (saldos.AutoGenerateColumns || desglose.AutoGenerateColumns || enviadas.AutoGenerateColumns ||
                        !saldos.Columns.Cast<DataGridViewColumn>().Select(c => c.DataPropertyName)
                            .SequenceEqual(new[] { "AnioAntiguedad", "DiasCorrespondientes", "DiasDisfrutados", "DiasDisponibles" }) ||
                        !desglose.Columns.Cast<DataGridViewColumn>().Select(c => c.DataPropertyName)
                            .SequenceEqual(new[] { "Concepto", "Valor" }) ||
                        !enviadas.Columns.Cast<DataGridViewColumn>().Select(c => c.DataPropertyName)
                            .SequenceEqual(new[] { "Periodo", "Dias", "Prima", "EstatusPeriodo", "Observaciones" }) ||
                        saldos.Columns["DiasDisponibles"].DefaultCellStyle.Format != "N2" ||
                        enviadas.Columns["Prima"].DefaultCellStyle.Format != "C2" ||
                        enviadas.Columns["Observaciones"].MinimumWidth != 92)
                        throw new Exception("Las rejillas de vacaciones no conservan sus columnas y formatos.");
                    var panel = formulario.Controls.Find("pnlEnviadas", true).Single();
                    var boton = panel.Controls.OfType<Button>().Single(b => b.Text == "Distribuir vacaciones ya registradas");
                    panel.PerformLayout();
                    if (boton.Dock != DockStyle.Bottom || boton.Height != 32 ||
                        enviadas.Bounds.IntersectsWith(boton.Bounds))
                        throw new Exception("El control para distribuir vacaciones no conserva su posición.");
                }
            }
            finally { cadena.SetValue(null, anterior); }
        }

        private static void DialogoVacaciones()
        {
            Type tipo = typeof(FrmCalculoVacaciones).Assembly.GetType("NomiMex.Presentacion.Formularios.FrmDistribuirVacaciones", true);
            const BindingFlags miembros = BindingFlags.Instance | BindingFlags.NonPublic;
            var periodos = new List<NomiMex.Entidades.Procesos.VacacionesPeriodoItem>
            {
                new NomiMex.Entidades.Procesos.VacacionesPeriodoItem { PeriodoId = 1, Periodo = "Primero" },
                new NomiMex.Entidades.Procesos.VacacionesPeriodoItem { PeriodoId = 2, Periodo = "Segundo" },
                new NomiMex.Entidades.Procesos.VacacionesPeriodoItem { PeriodoId = 3, Periodo = "Tercero" }
            };
            Func<List<NomiMex.Entidades.Procesos.VacacionesPeriodoItem>, decimal, Form> crear = (lista, dias) =>
                (Form)Activator.CreateInstance(tipo, miembros, null, new object[] { lista, dias }, CultureInfo.CurrentCulture);
            using (Form dialogo = crear(periodos, 6m))
            {
                var grid = (DataGridView)dialogo.Controls.Find("dgvPeriodos", true).Single();
                var aviso = dialogo.Controls.Find("lblAviso", true).Single();
                var panel = dialogo.Controls.Find("pnlBotones", true).Single();
                var aceptar = (Button)dialogo.Controls.Find("btnAceptar", true).Single();
                dialogo.PerformLayout();
                if (grid.Rows.Count != 3 || Convert.ToString(grid.Rows[0].Cells[0].Value) != "Primero" ||
                    Convert.ToString(grid.Rows[0].Cells[1].Value) != "0" ||
                    grid.Bounds.IntersectsWith(aviso.Bounds) || grid.Bounds.IntersectsWith(panel.Bounds) ||
                    dialogo.AcceptButton != aceptar)
                    throw new Exception("Los periodos no se cargaron para distribuir las vacaciones.");
                grid.Rows[0].Cells[1].Value = 2.5m.ToString(CultureInfo.CurrentCulture);
                grid.Rows[1].Cells[1].Value = 3.5m.ToString(CultureInfo.CurrentCulture);
                typeof(Control).GetMethod("OnClick", miembros).Invoke(aceptar, new object[] { EventArgs.Empty });
                var seleccion = (List<NomiMex.Entidades.Procesos.VacacionesPeriodoItem>)
                    tipo.GetProperty("Distribucion", miembros).GetValue(dialogo);
                if (dialogo.DialogResult != DialogResult.OK || seleccion.Count != 2 ||
                    !ReferenceEquals(seleccion[0], periodos[0]) || !ReferenceEquals(seleccion[1], periodos[1]) ||
                    seleccion[0].Dias != 2.5m || seleccion[1].Dias != 3.5m)
                    throw new Exception("La distribución aceptada no conserva los periodos y días seleccionados.");
            }
            using (Form dialogo = crear(periodos.Take(1).ToList(), 4m))
            {
                var grid = (DataGridView)dialogo.Controls.Find("dgvPeriodos", true).Single();
                if (Convert.ToString(grid.Rows[0].Cells[1].Value) != 4m.ToString("0.##") ||
                    dialogo.CancelButton != dialogo.Controls.Find("btnCancelar", true).Single())
                    throw new Exception("El periodo único o la cancelación no conservan su comportamiento.");
                var aceptar = (Button)dialogo.Controls.Find("btnAceptar", true).Single();
                typeof(Control).GetMethod("OnClick", miembros).Invoke(aceptar, new object[] { EventArgs.Empty });
                var seleccion = (List<NomiMex.Entidades.Procesos.VacacionesPeriodoItem>)
                    tipo.GetProperty("Distribucion", miembros).GetValue(dialogo);
                if (dialogo.DialogResult != DialogResult.OK || seleccion.Count != 1 ||
                    !ReferenceEquals(seleccion[0], periodos[0]) || seleccion[0].Dias != 4m)
                    throw new Exception("El periodo único no devuelve los días solicitados.");
            }
            using (Form dialogo = crear(periodos, 6m))
            {
                var grid = (DataGridView)dialogo.Controls.Find("dgvPeriodos", true).Single();
                grid.Sort(grid.Columns[0], System.ComponentModel.ListSortDirection.Descending);
                if (Convert.ToString(grid.Rows[0].Cells[0].Value) != "Tercero")
                    throw new Exception("No fue posible ordenar los periodos en la prueba.");
                grid.Rows[0].Cells[1].Value = "2";
                grid.Rows[2].Cells[1].Value = "4";
                var aceptar = (Button)dialogo.Controls.Find("btnAceptar", true).Single();
                typeof(Control).GetMethod("OnClick", miembros).Invoke(aceptar, new object[] { EventArgs.Empty });
                var seleccion = (List<NomiMex.Entidades.Procesos.VacacionesPeriodoItem>)
                    tipo.GetProperty("Distribucion", miembros).GetValue(dialogo);
                if (dialogo.DialogResult != DialogResult.OK || seleccion.Count != 2 ||
                    !seleccion.Any(p => p.PeriodoId == 3 && p.Dias == 2m) ||
                    !seleccion.Any(p => p.PeriodoId == 1 && p.Dias == 4m))
                    throw new Exception("Los días se asignaron a otros periodos al ordenar la rejilla.");
            }
        }

        private static void CuentaYEmpresaEmpleado()
        {
            FieldInfo cadena = typeof(ConexionBD).GetField("_cadenaConexion", BindingFlags.Static | BindingFlags.NonPublic);
            object anterior = cadena.GetValue(null);
            ConexionBD.CadenaConexion = "Data Source=localhost;Initial Catalog=NoUsar;Integrated Security=True";
            try
            {
                ConSesion(RolesSistema.SuperAdmin, () =>
                {
                    typeof(SesionActual).GetMethod("SeleccionarEmpresa", BindingFlags.Static | BindingFlags.NonPublic)
                        .Invoke(null, new object[] { new NomiMex.Entidades.Catalogos.CatEmpresa { EmpresaId = 1, Activa = true } });
                    var bll = new EmpleadoBLL();
                    var expedienteAjeno = new EmpleadoExpediente();
                    expedienteAjeno.Empleado.EmpresaId = 2;
                    ExigeError(() => bll.Guardar(expedienteAjeno), "empresa seleccionada");
                    ExigeError(() => bll.Listar(2, false), "empresa seleccionada");

                    using (var formulario = new FrmCatEmpleados())
                    {
                        const BindingFlags campos = BindingFlags.Instance | BindingFlags.NonPublic;
                        Type tipo = typeof(FrmCatEmpleados);
                        tipo.GetField("_empresaId", campos).SetValue(formulario, 1);
                        tipo.GetField("_bancosTodos", campos).SetValue(formulario, new List<ItemCatalogo>
                        {
                            new ItemCatalogo { Id = 1, Clave = "001", Descripcion = "Banco activo" },
                            new ItemCatalogo { Id = 2, Clave = "002", Descripcion = "Banco anterior (inactivo)" }
                        });
                        tipo.GetField("_formasPagoTodas", campos).SetValue(formulario, new List<ItemCatalogo>
                        {
                            new ItemCatalogo { Clave = "03", Descripcion = "Transferencia" },
                            new ItemCatalogo { Clave = "04", Descripcion = "Forma histórica (inactivo)" }
                        });
                        tipo.GetField("_periodicidadesTodas", campos).SetValue(formulario, new List<ItemCatalogo>
                        {
                            new ItemCatalogo { Id = 1, Clave = "02", Descripcion = "Semanal" },
                            new ItemCatalogo { Id = 2, Clave = "04", Descripcion = "Quincenal (inactiva)" }
                        });
                        tipo.GetMethod("MostrarBanco", campos).Invoke(formulario, new object[] { 2 });
                        tipo.GetMethod("MostrarFormasPago", campos).Invoke(formulario, new object[] { "04" });
                        tipo.GetMethod("MostrarPeriodicidades", campos).Invoke(formulario, new object[] { 2 });
                        foreach (string nombre in new[] { "cmbEstatus", "cmbSexo", "cmbEstadoCivil", "cmbZonaSMG" })
                            ((ComboBox)tipo.GetField(nombre, campos).GetValue(formulario)).Items.Add(string.Empty);
                        ((TextBox)tipo.GetField("txtSalarioDiario", campos).GetValue(formulario)).Text = "500";
                        ((TextBox)tipo.GetField("txtCLABE", campos).GetValue(formulario)).Text = "012345678901234567";
                        var expediente = (EmpleadoExpediente)tipo.GetMethod("LeerFormulario", campos).Invoke(formulario, null);
                        if (expediente.Cuenta.BancoId != 2 || expediente.Cuenta.ClaveFormaPago != "04" ||
                            expediente.Contrato.PeriodicidadPagoId != 2)
                            throw new Exception("La edición perdió datos históricos de la cuenta o del contrato.");

                        tipo.GetMethod("LimpiarFormulario", campos).Invoke(formulario, null);
                        var bancos = (ComboBox)tipo.GetField("cmbBanco", campos).GetValue(formulario);
                        var formas = (ComboBox)tipo.GetField("cmbFormaPago", campos).GetValue(formulario);
                        var periodicidades = (ComboBox)tipo.GetField("cmbTipoPeriodo", campos).GetValue(formulario);
                        if (bancos.Items.Cast<ItemCatalogo>().Any(b => b.Id == 2) ||
                            formas.Items.Cast<ItemCatalogo>().Any(f => f.Clave == "04") ||
                            periodicidades.Items.Cast<ItemCatalogo>().Any(p => p.Id == 2))
                            throw new Exception("Una opción inactiva quedó disponible para otro empleado.");
                        ((TextBox)tipo.GetField("txtSalarioDiario", campos).GetValue(formulario)).Text = "500";
                        expediente = (EmpleadoExpediente)tipo.GetMethod("LeerFormulario", campos).Invoke(formulario, null);
                        if (expediente.Cuenta.BancoId.HasValue || expediente.Cuenta.ClaveFormaPago != null)
                            throw new Exception("La cuenta anterior se propagó a un empleado nuevo.");
                    }
                });
            }
            finally { cadena.SetValue(null, anterior); }
        }

        private static void ProcesosEmpleado()
        {
            FieldInfo cadena = typeof(ConexionBD).GetField("_cadenaConexion", BindingFlags.Static | BindingFlags.NonPublic);
            object anterior = cadena.GetValue(null);
            ConexionBD.CadenaConexion = "Data Source=localhost;Initial Catalog=NoUsar;Integrated Security=True";
            try
            {
                ConSesion(RolesSistema.Consulta, () =>
                {
                    using (var formulario = new FrmCatEmpleados())
                    {
                        const BindingFlags campos = BindingFlags.Instance | BindingFlags.NonPublic;
                        Type tipo = typeof(FrmCatEmpleados);
                        tipo.GetField("_empleadoIdSeleccionado", campos).SetValue(formulario, 1);
                        MethodInfo modo = tipo.GetMethod("EstablecerModoFormulario", campos);
                        modo.Invoke(formulario, new[] { Enum.Parse(modo.GetParameters()[0].ParameterType, "Visualizacion") });
                        var baja = formulario.Controls.Find("btnBajaFiniquito", true).Single();
                        var creditos = formulario.Controls.Find("btnCreditos", true).Single();
                        var descripcion = formulario.Controls.Find("lblDescSeparacion", true).Single();
                        if (baja.Enabled || !creditos.Enabled ||
                            descripcion.Text.IndexOf("finiquito o la liquidación", StringComparison.OrdinalIgnoreCase) < 0)
                            throw new Exception("Los permisos o avisos del proceso de baja son incorrectos.");

                        MethodInfo habilitarCampos = tipo.GetMethod("EnableControles", campos);
                        var salario = (TextBox)tipo.GetField("txtSalarioDiario", campos).GetValue(formulario);
                        var clabe = (TextBox)tipo.GetField("txtCLABE", campos).GetValue(formulario);
                        habilitarCampos.Invoke(formulario, new object[] { false });
                        if (!salario.Enabled || !salario.ReadOnly || salario.BackColor != System.Drawing.Color.White ||
                            !clabe.Enabled || !clabe.ReadOnly || clabe.BackColor != System.Drawing.Color.White)
                            throw new Exception("Los datos del empleado no se muestran legibles en modo de consulta.");
                        habilitarCampos.Invoke(formulario, new object[] { true });
                        if (salario.ReadOnly || clabe.ReadOnly)
                            throw new Exception("Los datos del empleado no se habilitan para edición.");
                    }
                });
            }
            finally { cadena.SetValue(null, anterior); }
        }

        private static void SeleccionEmpleadosPeriodo()
        {
            FieldInfo cadena = typeof(ConexionBD).GetField("_cadenaConexion", BindingFlags.Static | BindingFlags.NonPublic);
            object anterior = cadena.GetValue(null);
            ConexionBD.CadenaConexion = "Data Source=localhost;Initial Catalog=NoUsar;Integrated Security=True";
            try
            {
            var tabla = new DataTable();
            tabla.Columns.Add("EmpleadoId", typeof(int));
            tabla.Columns.Add("NumeroEmpleado", typeof(string));
            tabla.Columns.Add("NombreCompleto", typeof(string));
            tabla.Columns.Add("Puesto", typeof(string));
            tabla.Columns.Add("SalarioDiario", typeof(decimal));
            tabla.Columns.Add("YaAsignado", typeof(bool));
            tabla.Rows.Add(1, "1", "Ana", "Administración", 500m, false);
            tabla.Rows.Add(2, "2", "Bruno", "Ventas", 600m, true);
            tabla.Rows.Add(3, "3", "Carla [prueba] 50%", "Ventas", 700m, false);
            tabla.Rows.Add(4, "4", "D'Angelo *", "Ventas", 800m, false);

            using (var formulario = new FrmSeleccionarEmpleadoPeriodo(1, 1))
            {
                const BindingFlags campos = BindingFlags.Instance | BindingFlags.NonPublic;
                Type tipo = typeof(FrmSeleccionarEmpleadoPeriodo);
                var rejilla = (DataGridView)tipo.GetField("dgvEmpleados", campos).GetValue(formulario);
                rejilla.BindingContext = new BindingContext();
                tipo.GetMethod("MostrarEmpleados", campos).Invoke(formulario, new object[] { tabla });
                tabla.Rows[0]["Seleccionar"] = true;
                tabla.Rows[1]["Seleccionar"] = true;
                var buscar = (TextBox)tipo.GetField("txtBuscar", campos).GetValue(formulario);
                buscar.Text = "Carla [prueba]";
                if (tabla.DefaultView.Count != 1 || (int)tabla.DefaultView[0]["EmpleadoId"] != 3)
                    throw new Exception("El filtro no encontró un nombre con corchetes.");
                var seleccionados = (List<int>)tipo.GetMethod("ObtenerSeleccionados", campos).Invoke(formulario, null);
                if (!seleccionados.SequenceEqual(new[] { 1 }))
                    throw new Exception("El filtro descartó una selección o admitió un trabajador ya asignado.");

                buscar.Text = "%";
                if (tabla.DefaultView.Count != 1 || (int)tabla.DefaultView[0]["EmpleadoId"] != 3)
                    throw new Exception("El filtro trató el porcentaje como comodín.");
                buscar.Text = "D'Angelo *";
                if (tabla.DefaultView.Count != 1 || (int)tabla.DefaultView[0]["EmpleadoId"] != 4)
                    throw new Exception("El filtro no encontró el apóstrofo y el asterisco literales.");
                buscar.Text = string.Empty;
                var asignado = rejilla.Rows.Cast<DataGridViewRow>()
                    .Single(r => ((DataRowView)r.DataBoundItem).Row == tabla.Rows[1]);
                if (!asignado.Cells["colSeleccionar"].ReadOnly)
                    throw new Exception("El trabajador ya asignado permite editar la selección.");
            }
            }
            finally { cadena.SetValue(null, anterior); }
        }

        private static void EmpresaIncidencias()
        {
            ConSesion(RolesSistema.SuperAdmin, () =>
            {
                var bll = new ConceptoIncidenciaBLL();
                ExigeError(() => bll.Inicializar(1), "Seleccione una empresa");
                ExigeError(() => bll.ListarAsignadas(1), "Seleccione una empresa");
                ExigeError(() => bll.ObtenerExclusionesBase(1), "Seleccione una empresa");
                ExigeError(() => bll.Quitar(1, 1, 1, false), "Seleccione una empresa");
                ExigeError(() => bll.ExcluirConceptoPeriodo(1, 1, "D", "001", true), "Seleccione una empresa");
                typeof(SesionActual).GetMethod("SeleccionarEmpresa", BindingFlags.Static | BindingFlags.NonPublic)
                    .Invoke(null, new object[] { new NomiMex.Entidades.Catalogos.CatEmpresa { EmpresaId = 1, Activa = true } });
                ExigeError(() => bll.ExcluirConceptoPeriodo(1, 1, "P", "001", true), "conceptos base");
            });
        }

        private static void EmpresaPeriodosYFestivos()
        {
            ExigeError(() => InvocarEstatico(typeof(PeriodoBLL), "ExigirPeriodicidadEspecial", "02"), "SAT 99");
            ExigeError(() => InvocarEstatico(typeof(PeriodoBLL), "ExigirPeriodicidadEspecial", (object)null), "SAT 99");
            InvocarEstatico(typeof(PeriodoBLL), "ExigirPeriodicidadEspecial", "99");

            SinConexion(() => ConSesion(RolesSistema.SuperAdmin, () =>
            {
                var periodos = new PeriodoBLL();
                var festivos = new DiaFestivoBLL();
                ExigeError(() => periodos.ListarPorEmpresa(1), "Seleccione una empresa");
                ExigeError(() => periodos.ObtenerPorId(1), "Seleccione una empresa");
                ExigeError(() => periodos.GenerarEjercicio(1, 1, 2026), "Seleccione una empresa");
                ExigeError(() => festivos.Listar(2026, 1), "Seleccione una empresa");
                ExigeError(() => new EmpleadoBLL().ObtenerExpediente(1), "Seleccione una empresa");
                ExigeError(() => new IncidenciaBLL().ListarPorPeriodo(1), "Seleccione una empresa");
                ExigeError(() => new PreNominaBLL().QuitarIncidencia(1, 1, 1, null), "Seleccione una empresa");

                typeof(SesionActual).GetMethod("SeleccionarEmpresa", BindingFlags.Static | BindingFlags.NonPublic)
                    .Invoke(null, new object[] { new NomiMex.Entidades.Catalogos.CatEmpresa { EmpresaId = 1, Activa = true } });
                ExigeError(() => periodos.ListarPorEmpresa(2), "empresa seleccionada");
                ExigeError(() => periodos.ListarPorEmpresaTipo(2, 1, 2026), "empresa seleccionada");
                ExigeError(() => periodos.ObtenerConfiguracion(2, 1), "empresa seleccionada");
                ExigeError(() => periodos.DetectarPeriodo(2, 1, new DateTime(2026, 1, 1)), "empresa seleccionada");
                ExigeError(() => periodos.ObtenerSiguienteNumeroPeriodo99(2, 2026), "empresa seleccionada");
                ExigeError(() => periodos.ObtenerSiguienteNumeroPeriodo99(1, 0), "ejercicio fiscal");
                ExigeError(() => periodos.CrearPeriodoEspecial(2, 1, 2026, 1,
                    new DateTime(2026, 1, 1), new DateTime(2026, 1, 2), new DateTime(2026, 1, 2), 2m), "empresa seleccionada");
                ExigeError(() => periodos.CrearPeriodoEspecial(1, 1, 2026, 1,
                    new DateTime(2026, 12, 31), new DateTime(2027, 1, 1), new DateTime(2027, 1, 1), 2m), "ejercicio fiscal");
                ExigeError(() => periodos.CrearPeriodoEspecial(1, 1, 2026, 1,
                    new DateTime(2026, 1, 1), new DateTime(2026, 1, 2), new DateTime(2026, 1, 2), 1.001m), "dos decimales");
                ExigeError(() => periodos.CrearPeriodoEspecial(1, 1, 2026, 1,
                    new DateTime(2026, 1, 1), new DateTime(2026, 1, 2), new DateTime(2026, 1, 2), 1000m), "999.99");
                ExigeError(() => festivos.Listar(2026, 2), "empresa seleccionada");
                ExigeError(() => festivos.Agregar(new DateTime(2026, 1, 1), "Festivo", TipoDiaFestivo.Empresa, 2), "empresa seleccionada");
            }));
        }

        private static void EmpresaPrestaciones()
        {
            SinConexion(() => ConSesion(RolesSistema.SuperAdmin, () =>
            {
                var bll = new PrestacionesBLL();
                DateTime inicio = new DateTime(2026, 1, 1);
                ExigeError(() => bll.ObtenerEmpleadosActivos(1), "Seleccione una empresa");
                ExigeError(() => bll.ObtenerPeriodosAbiertos(1), "Seleccione una empresa");
                ExigeError(() => bll.ObtenerDatosLaboralesEmpleado(1), "Seleccione una empresa");
                ExigeError(() => bll.ListarSaldosVacaciones(1), "Seleccione una empresa");
                ExigeError(() => bll.ListarVacacionesEnviadas(1), "Seleccione una empresa");
                ExigeError(() => bll.ListarPeriodosVacaciones(1, inicio, inicio), "Seleccione una empresa");
                ExigeError(() => bll.CalcularVacaciones(1, 1m, inicio, null), "Seleccione una empresa");
                ExigeError(() => bll.CalcularAguinaldo(1, 2026, inicio, false), "Seleccione una empresa");

                typeof(SesionActual).GetMethod("SeleccionarEmpresa", BindingFlags.Static | BindingFlags.NonPublic)
                    .Invoke(null, new object[] { new NomiMex.Entidades.Catalogos.CatEmpresa { EmpresaId = 1, Activa = true } });
                ExigeError(() => bll.ObtenerEmpleadosActivos(2), "empresa seleccionada");
                ExigeError(() => bll.ObtenerPeriodosAbiertos(2), "empresa seleccionada");
                ExigeError(() => bll.CalcularAguinaldos(2, new[] { 1 }, 2026, inicio, false, null, null), "empresa seleccionada");

                using (var formulario = new FrmCalculoAguinaldo())
                {
                    var faltas = (CheckBox)formulario.Controls.Find("chkDescontarFaltas", true).Single();
                    if (faltas.Checked || faltas.Text.IndexOf("injustificad", StringComparison.OrdinalIgnoreCase) >= 0)
                        throw new Exception("No debe presumirse la justificación de las faltas.");
                    var grid = (DataGridView)formulario.Controls.Find("dgvResultados", true).Single();
                    if (grid.AutoGenerateColumns || grid.Columns["DiasFaltas"].DataPropertyName != "DiasFaltas" ||
                        grid.Columns["DiasTrabajadosAnio"].DataPropertyName != "DiasTrabajadosAnio" ||
                        grid.Columns["DiasFaltas"].DefaultCellStyle.Format != "0.##")
                        throw new Exception("La rejilla de aguinaldo perdió su enlace o formato fraccionario.");
                    grid.BindingContext = new BindingContext();
                    typeof(FrmCalculoAguinaldo).GetMethod("ConfigurarGrid", BindingFlags.Instance | BindingFlags.NonPublic)
                        .Invoke(formulario, null);
                    Type fila = typeof(FrmCalculoAguinaldo).GetNestedType("FilaCalculoAguinaldoVM", BindingFlags.NonPublic);
                    object item = Activator.CreateInstance(fila, true);
                    fila.GetProperty("Calculo").SetValue(item, new NomiMex.Entidades.Procesos.ResultadoCalculoAguinaldo
                    {
                        FechaIngreso = new DateTime(2026, 1, 1), DiasTrabajadosAnio = 200.5m, DiasFaltas = 1.5m
                    });
                    var resultados = (System.Collections.IList)typeof(FrmCalculoAguinaldo)
                        .GetField("_resultados", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(formulario);
                    resultados.Add(item);
                    IntPtr handle = grid.Handle;
                    if (grid.Rows.Count != 1 || Convert.ToDecimal(grid.Rows[0].Cells["DiasFaltas"].FormattedValue, CultureInfo.CurrentCulture) != 1.5m)
                        throw new Exception("La rejilla no muestra las faltas fraccionarias enlazadas.");
                }

            }));
        }

        private static NomiMex.Entidades.Procesos.ResultadoCalculoAguinaldo CalcularAguinaldoEnMemoria(ParametrosCalculoNomina parametros)
        {
            Type tipo = typeof(PrestacionesBLL).GetNestedType("BaseAguinaldo", BindingFlags.NonPublic);
            object datos = Activator.CreateInstance(tipo, true);
            tipo.GetField("EmpresaId").SetValue(datos, 1);
            tipo.GetField("PeriodoId").SetValue(datos, 17);
            tipo.GetField("Parametros").SetValue(datos, parametros);
            tipo.GetField("ExclusionesPeriodo").SetValue(datos,
                new Dictionary<int, HashSet<string>> { { 10, new HashSet<string> { "D|002" } } });
            tipo.GetField("Ejercicio").SetValue(datos, 2026);
            tipo.GetField("FechaCorte").SetValue(datos, new DateTime(2026, 12, 31));
            var expediente = new EmpleadoExpediente();
            expediente.Empleado.EmpresaId = 1;
            expediente.Empleado.EmpleadoId = 10;
            expediente.Empleado.FechaIngreso = new DateTime(2020, 1, 1);
            expediente.IMSS.SalarioDiario = 500m;
            expediente.IMSS.SalarioDiarioIntegrado = 500m;
            expediente.IMSS.SBC = 500m;
            MethodInfo metodo = typeof(PrestacionesBLL).GetMethods(BindingFlags.Instance | BindingFlags.NonPublic)
                .Single(m => m.Name == "CalcularAguinaldo" && m.GetParameters().Length == 3);
            return (NomiMex.Entidades.Procesos.ResultadoCalculoAguinaldo)metodo.Invoke(
                new PrestacionesBLL(), new object[] { datos, expediente, false });
        }

        private static NomiMex.Entidades.Procesos.ResultadoCalculoFiniquito CalcularFiniquitoEnMemoria(ParametrosCalculoNomina par,
            DateTime baja, string tipoBaja, bool indemniza20, NomiMex.Entidades.Procesos.DatosFiniquitoEmpleado acumulados = null)
        {
            var expediente = new EmpleadoExpediente();
            expediente.Empleado.EmpresaId = 1;
            expediente.Empleado.EmpleadoId = 10;
            expediente.Empleado.FechaIngreso = new DateTime(2020, 1, 1);
            expediente.IMSS.SalarioDiario = 500m;
            expediente.IMSS.SalarioDiarioIntegrado = 530m;
            expediente.IMSS.SBC = 530m;
            return (NomiMex.Entidades.Procesos.ResultadoCalculoFiniquito)InvocarEstatico(typeof(PrestacionesBLL), "CalcularFiniquito",
                par, 1, expediente, baja, tipoBaja, 0m, indemniza20, false,
                acumulados ?? new NomiMex.Entidades.Procesos.DatosFiniquitoEmpleado { RetieneIsr = true });
        }

        private static ParametrosCalculoNomina ParametrosFiniquito()
        {
            ParametrosCalculoNomina par = Parametros();
            par.DiasAguinaldoPolitica = 15m;
            par.PorcentajePrimaVacacionalPolitica = 25m;
            par.DiasPrimaAntiguedadPolitica = 12m;
            par.FactorTopePrimaAntiguedadPolitica = 2m;
            par.DiasIndemnizacion3MesesPolitica = 90m;
            par.DiasIndemnizacion20DiasAnioPolitica = 20m;
            return par;
        }

        private static void FiniquitoConFormulas()
        {
            ExigeError(() => InvocarEstatico(typeof(PrestacionesBLL), "ValidarTipoBaja",
                NomiMex.Entidades.Procesos.TipoBaja.Voluntaria, true), "20 días por año");
            ExigeError(() => InvocarEstatico(typeof(PrestacionesBLL), "ValidarTipoBaja", "OTRA", false), "tipo de baja");
            InvocarEstatico(typeof(PrestacionesBLL), "ValidarTipoBaja", NomiMex.Entidades.Procesos.TipoBaja.Injustificada, true);
            InvocarEstatico(typeof(PrestacionesBLL), "ValidarTipoBaja", NomiMex.Entidades.Procesos.TipoBaja.RescisionPatron, true);

            var baja = new DateTime(2026, 6, 30);
            ExigeError(() => CalcularFiniquitoEnMemoria(Parametros(), baja, NomiMex.Entidades.Procesos.TipoBaja.Voluntaria, false),
                "política empresarial vigente");

            // Renuncia con 6.5 años: sin prima de antigüedad ni indemnización; aguinaldo proporcional 181/365 x 15
            var voluntaria = CalcularFiniquitoEnMemoria(ParametrosFiniquito(), baja, NomiMex.Entidades.Procesos.TipoBaja.Voluntaria, false);
            if (voluntaria.Detalle.Any(d => d.Concepto == "Prima de antigüedad" || d.Concepto == "Indemnización"))
                throw new Exception("La renuncia con menos de 15 años no genera prima de antigüedad ni indemnización.");
            var aguinaldo = voluntaria.Detalle.Single(d => d.Concepto == "Aguinaldo proporcional");
            Igual(7.44m, aguinaldo.DiasBase.Value, "días de aguinaldo proporcional");
            Igual(3720m, aguinaldo.ImporteBruto, "aguinaldo proporcional");
            Igual(6.5014m, voluntaria.AniosServicio, "años de servicio");
            Igual(0m, voluntaria.IsrSeparacion, "ISR de separación sin separación");
            Igual(voluntaria.TotalBruto - voluntaria.IsrTotal, voluntaria.TotalNeto, "neto");

            // Despido injustificado: 90 días x SDI, prima de antigüedad 12 días por año y exención de 90 UMA por 7 años
            var despido = CalcularFiniquitoEnMemoria(ParametrosFiniquito(), baja, NomiMex.Entidades.Procesos.TipoBaja.Injustificada, false);
            var indemnizacion = despido.Detalle.Single(d => d.Concepto == "Indemnización");
            var prima = despido.Detalle.Single(d => d.Concepto == "Prima de antigüedad");
            Igual(90m, indemnizacion.DiasBase.Value, "días de indemnización");
            Igual(47700m, indemnizacion.ImporteBruto, "indemnización de tres meses");
            Igual(78.0168m, prima.DiasBase.Value, "días de prima de antigüedad");
            Igual(39008.40m, prima.ImporteBruto, "prima de antigüedad");
            Igual(73905.30m, indemnizacion.ImporteExento + prima.ImporteExento, "exención por separación");
            if (despido.IsrSeparacion <= 0m || despido.IsrTotal != despido.IsrOrdinario + despido.IsrSeparacion)
                throw new Exception("El ISR de la separación no se calculó con la fórmula FINIQUITO_ISR.");

            // Con los 20 días por año se suman 6.5014 x 20 días a los tres meses
            var liquidacion = CalcularFiniquitoEnMemoria(ParametrosFiniquito(), baja, NomiMex.Entidades.Procesos.TipoBaja.Injustificada, true);
            Igual(220.028m, liquidacion.Detalle.Single(d => d.Concepto == "Indemnización").DiasBase.Value, "días de liquidación");

            // Sin retención de ISR no hay impuesto; las fórmulas editadas cambian el resultado
            var sinIsr = CalcularFiniquitoEnMemoria(ParametrosFiniquito(), baja, NomiMex.Entidades.Procesos.TipoBaja.Injustificada, false,
                new NomiMex.Entidades.Procesos.DatosFiniquitoEmpleado());
            Igual(0m, sinIsr.IsrTotal, "ISR sin retención");
            ParametrosCalculoNomina editados = ParametrosFiniquito();
            editados.Formulas.Single(f => f.Nombre == "FINIQUITO_DIAS_INDEMNIZACION").Expresion = "100";
            var editado = CalcularFiniquitoEnMemoria(editados, baja, NomiMex.Entidades.Procesos.TipoBaja.Injustificada, false);
            Igual(53000m, editado.Detalle.Single(d => d.Concepto == "Indemnización").ImporteBruto, "fórmula editada");
            InvocarEstatico(typeof(PrestacionesBLL), "ExigirFiniquitoVigente", despido, despido);
            ExigeError(() => InvocarEstatico(typeof(PrestacionesBLL), "ExigirFiniquitoVigente", despido, editado), "Vuelva a calcularlo");
        }

        private static void IntegracionSalarialPorFormula()
        {
            ParametrosCalculoNomina par = Parametros();
            var datos = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
            {
                { "SD", 500m }, { "UMA", 117.31m }, { "DIAS_AGUINALDO_POLITICA", 15m },
                { "PORCENTAJE_PRIMA_VACACIONAL_POLITICA", 25m }, { "DIAS_VACACIONES_ANIO", 12m }
            };
            MotorFormulas.Sesion formulas = CalculadoraPreRecibo.CrearSesion(par,
                n => datos.TryGetValue(n, out decimal v) ? v : (decimal?)null, 1, null, 0);
            Igual(1.049315m, formulas.Valor("INTEGRACION_FACTOR"), "factor de integración");
            Igual(524.6575m, formulas.Valor("INTEGRACION_SDI"), "SDI");
            Igual(524.6575m, formulas.Valor("INTEGRACION_SBC"), "SBC sin tope");
            datos["SD"] = 10000m;
            formulas = CalculadoraPreRecibo.CrearSesion(par, n => datos.TryGetValue(n, out decimal v) ? v : (decimal?)null, 1, null, 0);
            Igual(2932.75m, formulas.Valor("INTEGRACION_SBC"), "SBC topado a 25 UMA");
        }

        private static NomiMex.Entidades.Procesos.ResultadoCalculoVacaciones CalcularVacacionesEnMemoria(ParametrosCalculoNomina parametros)
        {
            Type tipo = typeof(PrestacionesBLL).GetNestedType("BaseCalculo", BindingFlags.NonPublic);
            object datos = Activator.CreateInstance(tipo, true);
            tipo.GetField("EmpresaId").SetValue(datos, 1);
            tipo.GetField("PeriodoId").SetValue(datos, 17);
            tipo.GetField("Parametros").SetValue(datos, parametros);
            tipo.GetField("ExclusionesPeriodo").SetValue(datos,
                new Dictionary<int, HashSet<string>> { { 10, new HashSet<string> { "D|002" } } });
            var expediente = new EmpleadoExpediente();
            expediente.Empleado.EmpresaId = 1;
            expediente.Empleado.EmpleadoId = 10;
            expediente.IMSS.SalarioDiario = 500m;
            expediente.IMSS.SalarioDiarioIntegrado = 500m;
            expediente.IMSS.SBC = 500m;
            MethodInfo metodo = typeof(PrestacionesBLL).GetMethods(BindingFlags.Instance | BindingFlags.NonPublic)
                .Single(m => m.Name == "CalcularVacaciones" && m.GetParameters().Length == 3);
            try
            {
                return (NomiMex.Entidades.Procesos.ResultadoCalculoVacaciones)metodo.Invoke(
                    new PrestacionesBLL(), new object[] { datos, expediente, 10m });
            }
            catch (TargetInvocationException ex) when (ex.InnerException is ExcepcionNegocio)
            {
                throw ex.InnerException;
            }
        }

        private static void AguinaldoConPolitica()
        {
            ParametrosCalculoNomina par = Parametros();
            ExigeError(() => InvocarEstatico(typeof(PrestacionesBLL), "ExigirBaseAguinaldo",
                2026, null, par), "política empresarial vigente");
            par.DiasAguinaldoPolitica = 20m;
            ExigeError(() => InvocarEstatico(typeof(PrestacionesBLL), "ExigirBaseAguinaldo",
                2026, Periodo(new DateTime(2027, 12, 31)), par), "ejercicio del aguinaldo");
            InvocarEstatico(typeof(PrestacionesBLL), "ExigirBaseAguinaldo",
                2026, Periodo(new DateTime(2026, 12, 31)), par);

            par.Parametros.Add(new ParametroCalculo
            {
                Nombre = "TOPE_UMA_AGUINALDO", Valor = 5m, EmpresaId = 1, PeriodoId = 17, EmpleadoId = 10
            });
            var calculo = CalcularAguinaldoEnMemoria(par);
            Igual(20m, calculo.DiasAguinaldoLey, "días de la política");
            Igual(10000m, calculo.AguinaldoBruto, "aguinaldo de un año");
            Igual(586.55m, calculo.AguinaldoExento, "tope del trabajador");
            if (calculo.PeriodoId != 17 || calculo.DescontarFaltas)
                throw new Exception("El cálculo perdió su periodo o la opción de faltas.");
            ConSesion(RolesSistema.SuperAdmin, () =>
                ExigeError(() => new PrestacionesBLL().EnviarAguinaldoANomina(10, 18, calculo), "otro periodo"));
            InvocarEstatico(typeof(PrestacionesBLL), "ExigirAguinaldoVigente", calculo, calculo);

            par = Parametros();
            par.DiasAguinaldoPolitica = 20m;
            par.Formulas.Single(f => f.Nombre == "AGUINALDO_DIAS_LEY").Expresion = "@DIAS_AGUINALDO_POLITICA + 3";
            var editado = CalcularAguinaldoEnMemoria(par);
            Igual(23m, editado.DiasAguinaldoLey, "fórmula de días editada");
            Igual(11500m, editado.AguinaldoBruto, "importe con fórmula editada");
            ExigeError(() => InvocarEstatico(typeof(PrestacionesBLL), "ExigirAguinaldoVigente",
                calculo, editado), "vuelva a calcularlo");
        }

        private static void PoliticaYParametrosEspecificos()
        {
            PeriodoResumen periodo = Periodo(new DateTime(2026, 3, 31));
            periodo.EmpresaId = 1;
            periodo.PeriodoId = 5;
            var empleado = new DatosEmpleadoCalculo
            {
                EmpleadoId = 10, FechaIngreso = new DateTime(2020, 1, 1), SalarioDiario = 500m, SDI = 500m, SBC = 500m
            };
            var incidencias = new IncidenciasEmpleado { DiasPrimaDominical = 2m };
            Func<ParametrosCalculoNomina, decimal> prima = p =>
                Importe(CalculadoraPreRecibo.Calcular(periodo, p, empleado, incidencias).Percepciones, "P", "020");

            ParametrosCalculoNomina par = Parametros();
            Igual(250m, prima(par), "prima dominical con la política de ley");

            par = Parametros();
            par.PorcentajePrimaDominical = 30m;
            Igual(300m, prima(par), "la política de la empresa gana a la fila global");

            par = Parametros();
            par.PorcentajePrimaDominical = 30m;
            par.Parametros.Add(new ParametroCalculo { Nombre = "PORCENTAJE_PRIMA_DOMINICAL", Valor = 50m, EmpresaId = 1 });
            Igual(500m, prima(par), "el parámetro de la empresa gana a la política");

            par = Parametros();
            par.PorcentajePrimaDominical = 30m;
            par.Parametros.Add(new ParametroCalculo { Nombre = "PORCENTAJE_PRIMA_DOMINICAL", Valor = 0m, EmpresaId = 1, EmpleadoId = 10 });
            Igual(0m, prima(par), "un parámetro específico en cero se respeta");

            par = Parametros();
            par.PorcentajePrimaDominical = 30m;
            par.Parametros.Add(new ParametroCalculo { Nombre = "PORCENTAJE_PRIMA_DOMINICAL", Valor = 50m, EmpresaId = 2 });
            Igual(300m, prima(par), "un parámetro de otra empresa no aplica");

            // Los datos de la política que antes se tomaban solo de ella también admiten el parámetro específico
            par = Parametros();
            par.FactorDiaFestivoLaborado = 2m;
            periodo.TotalFestivos = 1;
            var festivos = new IncidenciasEmpleado { DiasFestivosLaborados = 1m };
            decimal normal = Importe(CalculadoraPreRecibo.Calcular(periodo, par, empleado, festivos).Percepciones, "P", "038");
            par = Parametros();
            par.Parametros.Add(new ParametroCalculo { Nombre = "FACTOR_DIA_FESTIVO_LABORADO", Valor = 3m, EmpresaId = 1 });
            par.FactorDiaFestivoLaborado = 2m;
            decimal triple = Importe(CalculadoraPreRecibo.Calcular(periodo, par, empleado, festivos).Percepciones, "P", "038");
            if (triple <= normal) throw new Exception("El parámetro de la empresa del factor de festivo laborado no se aplicó.");
        }

        private static void SesionExpira()
        {
            ConSesion(RolesSistema.SuperAdmin, () =>
            {
                SesionUsuario usuario = SesionActual.Usuario;
                usuario.ExpiraUtc = null;
                if (SesionActual.Expirada || !ControlAcceso.Puede(ModuloSistema.Empleados, AccionSistema.Consultar))
                    throw new Exception("Una sesión sin fecha de fin conocida no debe expirar.");

                usuario.ExpiraUtc = DateTime.UtcNow.AddMinutes(10);
                if (SesionActual.Expirada || !ControlAcceso.Puede(ModuloSistema.Empleados, AccionSistema.Consultar))
                    throw new Exception("Una sesión vigente no debe expirar.");

                usuario.ExpiraUtc = DateTime.UtcNow.AddSeconds(-1);
                if (!SesionActual.Expirada) throw new Exception("La sesión vencida debe marcarse como expirada.");
                if (ControlAcceso.Puede(ModuloSistema.Empleados, AccionSistema.Consultar))
                    throw new Exception("Una sesión expirada no debe conservar permisos, ni siquiera SUPERADMIN.");
                ExigeError(() => ControlAcceso.Exigir(ModuloSistema.Empleados, AccionSistema.Consultar), "sesión expiró");
            });
        }

        private static void InfonavitTopadoAlSaldo()
        {
            PeriodoResumen periodo = Periodo(new DateTime(2026, 1, 30));
            var empleado = new DatosEmpleadoCalculo
            {
                EmpleadoId = 1, FechaIngreso = new DateTime(2020, 1, 1), SalarioDiario = 300m, SDI = 300m, SBC = 300m,
                TipoDescuentoInfonavit = "CUOTA_FIJA", MontoDescuentoInfonavit = 800m, DiasVigenciaInfonavit = 30
            };
            Func<decimal?, decimal> descuento = saldo =>
            {
                empleado.SaldoInfonavit = saldo;
                return Importe(CalculadoraPreRecibo.Calcular(periodo, Parametros(), empleado, null).Deducciones, "D", "010");
            };
            Igual(800m, descuento(5000m), "saldo mayor que el descuento");
            Igual(500m, descuento(500m), "el último descuento no rebasa el saldo");
            Igual(120.5m, descuento(120.5m), "saldo menor que el descuento");
            Igual(800m, descuento(null), "saldo no capturado: no se topa");
        }

        private static void AltaAMitadDePeriodo()
        {
            ParametrosCalculoNomina par = Parametros();
            Func<PeriodoResumen, DateTime, decimal> sueldo = (periodo, ingreso) => Importe(
                CalculadoraPreRecibo.Calcular(periodo, par, new DatosEmpleadoCalculo
                {
                    EmpleadoId = 1, FechaIngreso = ingreso, SalarioDiario = 300m, SDI = 300m, SBC = 300m
                }, null).Percepciones, "P", "001");

            PeriodoResumen mensual = Periodo(new DateTime(2026, 1, 31));
            Igual(9000m, sueldo(mensual, new DateTime(2020, 1, 1)), "ingreso anterior al periodo");
            Igual(4800m, sueldo(mensual, new DateTime(2026, 1, 16)), "alta a mitad del periodo mensual: 16 días");

            // Semana lun 5 - dom 11 de enero con séptimo día: el alta del jueves 8 cobra 3 días de sueldo y su séptimo proporcional
            var semanal = new PeriodoResumen
            {
                Anio = 2026, FechaInicio = new DateTime(2026, 1, 5), FechaFin = new DateTime(2026, 1, 11), FechaPago = new DateTime(2026, 1, 11),
                DiasPeriodo = 7m, PeriodicidadClave = ClavePeriodicidad.Semanal, DiaDescanso = 7, CalculaSeptimoDia = true
            };
            Igual(2100m, sueldo(semanal, new DateTime(2020, 1, 1)), "semana completa: 6 días y séptimo");
            Igual(1200m, sueldo(semanal, new DateTime(2026, 1, 8)), "alta el jueves: 3 días y séptimo proporcional");
        }

        private static void FiniquitoSueldoPendienteAcotado()
        {
            var ingreso = new DateTime(2024, 3, 10);
            var baja = new DateTime(2026, 6, 20);
            Igual(0m, FiniquitoDAL.DiasSinPagar(ingreso, baja, baja), "baja el último día pagado");
            Igual(5m, FiniquitoDAL.DiasSinPagar(ingreso, baja, new DateTime(2026, 6, 15)), "días posteriores a la última nómina cerrada");
            Igual(0m, FiniquitoDAL.DiasSinPagar(ingreso, baja.AddDays(-30), baja), "no resulta negativo");
            Igual(11m, FiniquitoDAL.DiasSinPagar(new DateTime(2026, 6, 10), baja, null), "sin nóminas: desde el ingreso");
            Igual(11m, FiniquitoDAL.DiasSinPagar(new DateTime(2026, 6, 10), baja, new DateTime(2026, 6, 1)), "nómina anterior al ingreso");
        }

        private static void ParametrosPrestacionesRecibo()
        {
            PeriodoResumen periodo = Periodo(new DateTime(2026, 12, 31));
            periodo.EmpresaId = 1;
            periodo.PeriodoId = 17;
            var empleado = new DatosEmpleadoCalculo
            {
                EmpleadoId = 10, FechaIngreso = new DateTime(2020, 1, 1),
                SalarioDiario = 500m, SDI = 500m, SBC = 500m
            };
            var incidencias = new IncidenciasEmpleado
            {
                DiasAguinaldo = 10m, DiasPrimaVacacional = 10m
            };
            ParametrosCalculoNomina par = Parametros();
            par.Parametros.Add(new ParametroCalculo
            {
                Nombre = "TOPE_UMA_AGUINALDO", Valor = 5m, EmpresaId = 1, PeriodoId = 17, EmpleadoId = 10
            });
            par.Parametros.Add(new ParametroCalculo
            {
                Nombre = "PORCENTAJE_PRIMA_VACACIONAL", Valor = 40m, EmpresaId = 1, PeriodoId = 17, EmpleadoId = 10
            });
            par.Parametros.Add(new ParametroCalculo
            {
                Nombre = "TOPE_UMA_PRIMA_VACACIONAL", Valor = 2m, EmpresaId = 1, PeriodoId = 17, EmpleadoId = 10
            });
            PreReciboDTO recibo = CalculadoraPreRecibo.Calcular(periodo, par, empleado, incidencias);
            var aguinaldo = recibo.Percepciones.Single(c => c.Clave == "002");
            var prima = recibo.Percepciones.Single(c => c.Clave == "021");
            Igual(586.55m, aguinaldo.ImporteExento, "tope de aguinaldo del trabajador");
            Igual(2000m, prima.Total, "prima vacacional del trabajador");
            Igual(234.62m, prima.ImporteExento, "tope de prima del trabajador");
            var vacaciones = CalcularVacacionesEnMemoria(par);
            Igual(40m, vacaciones.PorcentajePrima, "porcentaje en vista de vacaciones");
            Igual(2m, vacaciones.TopeExentoUMA, "tope en vista de vacaciones");
            Igual(prima.Total, vacaciones.PrimaVacacionalTotal, "prima en vista y recibo");
            Igual(prima.ImporteExento, vacaciones.PrimaVacacionalExenta, "exención en vista y recibo");

            par = Parametros();
            par.Parametros.Add(new ParametroCalculo
            {
                Nombre = "TOPE_UMA_AGUINALDO", Valor = 0m, EmpresaId = 1, PeriodoId = 17, EmpleadoId = 10
            });
            recibo = CalculadoraPreRecibo.Calcular(periodo, par, empleado, incidencias);
            Igual(0m, recibo.Percepciones.Single(c => c.Clave == "002").ImporteExento, "tope cero configurado");

            par = Parametros();
            par.Parametros.RemoveAll(p => p.Nombre == "TOPE_UMA_AGUINALDO");
            ExigeError(() => CalculadoraPreRecibo.Calcular(periodo, par, empleado, incidencias), "TOPE_UMA_AGUINALDO");

            par = Parametros();
            par.Parametros.Add(new ParametroCalculo
            {
                Nombre = "PORCENTAJE_PRIMA_VACACIONAL", Valor = 0m, EmpresaId = 1, PeriodoId = 17, EmpleadoId = 10
            });
            vacaciones = CalcularVacacionesEnMemoria(par);
            Igual(0m, vacaciones.PrimaVacacionalTotal, "porcentaje cero configurado");

            par = Parametros();
            par.Formulas.Single(f => f.Nombre == "PRIMA_VACACIONAL").Expresion = "@DIAS_PRIMA_VACACIONAL * @SD / 2";
            vacaciones = CalcularVacacionesEnMemoria(par);
            Igual(2500m, vacaciones.PrimaVacacionalTotal, "fórmula de prima editada");

            par = Parametros();
            par.Parametros.RemoveAll(p => p.Nombre == "TOPE_UMA_PRIMA_VACACIONAL");
            ExigeError(() => CalcularVacacionesEnMemoria(par), "TOPE_UMA_PRIMA_VACACIONAL");
        }

        private static void ValidarCredito(CreditoEmpleado credito, string error = null)
        {
            MethodInfo metodo = typeof(CreditoEmpleadoBLL).GetMethod("ValidarCaptura", BindingFlags.Static | BindingFlags.NonPublic);
            try
            {
                metodo.Invoke(null, new object[] { credito });
                if (error != null) throw new Exception("Se aceptó un crédito inválido: " + error);
            }
            catch (TargetInvocationException ex) when (ex.InnerException is ExcepcionNegocio)
            {
                if (error == null || ex.InnerException.Message.IndexOf(error, StringComparison.OrdinalIgnoreCase) < 0)
                    throw;
            }
        }

        private static void ValidacionCreditos()
        {
            var credito = new CreditoEmpleado
            {
                EmpleadoId = 1, Tipo = "INFONAVIT", Numero = " 00123 ", Modalidad = "PORCENTAJE",
                Saldo = 15000.1234m, Descuento = 12.3456m, FechaInicio = new DateTime(2026, 1, 1)
            };
            ValidarCredito(credito);
            if (credito.Numero != "00123") throw new Exception("Se alteraron los ceros iniciales del folio.");
            credito.Saldo = null;
            ValidarCredito(credito, "saldo");
            credito.Saldo = 100m;
            credito.Modalidad = "DESCONOCIDA";
            ValidarCredito(credito, "modalidad");
            credito.Tipo = "FONACOT";
            credito.MontoOriginal = 200m;
            credito.Descuento = 10.001m;
            ValidarCredito(credito, "decimales");
            credito.Descuento = 10m;
            credito.Saldo = 201m;
            ValidarCredito(credito, "monto original");
            credito.Saldo = 100m;
            credito.FechaFin = new DateTime(2025, 12, 31);
            ValidarCredito(credito, "fecha");
            credito.FechaFin = null;
            ValidarCredito(credito);
            credito.Tipo = "PRESTAMO";
            credito.NumeroPeriodos = 0;
            ValidarCredito(credito, "periodos");
            credito.NumeroPeriodos = 5;
            ValidarCredito(credito);

            SinConexion(() => ConSesion(RolesSistema.Consulta, () =>
                ExigeError(() => new CreditoEmpleadoBLL().Registrar(credito), "permiso")));
        }

        private static void FormularioCreditos()
        {
            using (var formulario = new FrmCreditosEmpleado(1, "Empleado"))
            {
                var tipos = (ComboBox)formulario.Controls.Find("cmbTipo", true).Single();
                var modalidad = (ComboBox)formulario.Controls.Find("cmbModalidad", true).Single();
                var numero = (TextBox)formulario.Controls.Find("txtNumero", true).Single();
                var original = (NumericUpDown)formulario.Controls.Find("nudOriginal", true).Single();
                var periodos = (NumericUpDown)formulario.Controls.Find("nudPeriodos", true).Single();
                var creditos = (DataGridView)formulario.Controls.Find("dgvCreditos", true).Single();
                var amortizaciones = (DataGridView)formulario.Controls.Find("dgvAmortizaciones", true).Single();
                tipos.SelectedItem = "INFONAVIT";
                if (!modalidad.Enabled || original.Enabled || !numero.Enabled || periodos.Enabled)
                    throw new Exception("Los campos INFONAVIT no coinciden con la captura.");
                tipos.SelectedItem = "PRESTAMO";
                if (modalidad.Enabled || !original.Enabled || numero.Enabled || !periodos.Enabled)
                    throw new Exception("Los campos de préstamo no coinciden con la captura.");
                if (creditos.AutoGenerateColumns || amortizaciones.AutoGenerateColumns || !creditos.ReadOnly ||
                    !amortizaciones.ReadOnly || creditos.Columns.Cast<DataGridViewColumn>().All(c => c.DataPropertyName != "Saldo") ||
                    amortizaciones.Columns.Cast<DataGridViewColumn>().All(c => c.DataPropertyName != "Descuento"))
                    throw new Exception("Las rejillas de créditos no conservan sus columnas de solo lectura.");
            }
        }

        private static void DatosCalculoVigentes()
        {
            var pre = new PreReciboDTO
            {
                IncidenciasCalculo = new IncidenciasEmpleado
                {
                    TotalActivas = 2,
                    DiasDescontados = 1.5m,
                    HorasExtraDobles = 3m,
                    DiasVacacionesPeriodo = 2m
                },
                ExclusionesCalculo = new HashSet<string> { "D|001" }
            };
            var actual = new IncidenciasEmpleado
            {
                TotalActivas = 2,
                DiasDescontados = 1.5m,
                HorasExtraDobles = 3m,
                DiasVacacionesPeriodo = 2m
            };
            VerificarDatosCalculo(pre, actual, new HashSet<string> { "D|001" }, false);
            actual.DiasDescontados = 2m;
            VerificarDatosCalculo(pre, actual, new HashSet<string> { "D|001" }, true);
            actual.DiasDescontados = 1.5m;
            actual.DiasVacacionesPeriodo = 3m;
            VerificarDatosCalculo(pre, actual, new HashSet<string> { "D|001" }, true);
            actual.DiasVacacionesPeriodo = 2m;
            VerificarDatosCalculo(pre, actual, new HashSet<string>(), true);
            pre.IncidenciasCalculo = null;
            VerificarDatosCalculo(pre, actual, new HashSet<string> { "D|001" }, true);
        }

        private static void VerificarDatosCalculo(PreReciboDTO pre, IncidenciasEmpleado actual, ISet<string> exclusiones, bool debeRechazar)
        {
            MethodInfo metodo = typeof(PreNominaDAL).GetMethod("ExigirDatosCalculoVigentes", BindingFlags.Static | BindingFlags.NonPublic);
            try
            {
                metodo.Invoke(null, new object[] { pre, actual, exclusiones });
                if (debeRechazar) throw new Exception("No se detectó el cambio en los datos del cálculo.");
            }
            catch (TargetInvocationException ex) when (ex.InnerException is ExcepcionDatos)
            {
                var error = (ExcepcionDatos)ex.InnerException;
                if (!debeRechazar || !error.EsMensajeDeNegocio || error.Message.IndexOf("cambiaron", StringComparison.OrdinalIgnoreCase) < 0)
                    throw;
            }
        }

        private static void ParametrosJerarquicos()
        {
            const string nombre = "TOPE_UMA_EXENCION_SEPARACION";
            ParametrosCalculoNomina par = Parametros();
            par.Parametros.Add(new ParametroCalculo { Nombre = nombre, EmpresaId = 1, Valor = 80m });
            par.Parametros.Add(new ParametroCalculo { Nombre = nombre, EmpresaId = 1, PeriodoId = 2, Valor = 70m });
            par.Parametros.Add(new ParametroCalculo { Nombre = nombre, EmpresaId = 1, PeriodoId = 2, EmpleadoId = 3, Valor = 60m });
            Igual(60m, CalculadoraPreRecibo.CrearSesion(par, _ => null, 1, 2, 3).Valor(nombre), "parámetro por empleado");
            Igual(70m, CalculadoraPreRecibo.CrearSesion(par, _ => null, 1, 2, 4).Valor(nombre), "parámetro por periodo");
            Igual(80m, CalculadoraPreRecibo.CrearSesion(par, _ => null, 1, 5, 4).Valor(nombre), "parámetro por empresa");

            ParametrosCalculoNomina duplicado = Parametros();
            duplicado.Parametros.Add(new ParametroCalculo { Nombre = " " + nombre.ToLowerInvariant() + " ", Valor = 75m });
            ExigeError(() => CalculadoraPreRecibo.CrearSesion(duplicado, _ => null, 1, 2, 3), "repetido");
        }

        private static void ReglasYSalariosVigentes()
        {
            ParametrosCalculoNomina anterior = Parametros();
            PreReciboDTO pre = Calcular(Periodo(new DateTime(2026, 2, 28)), anterior, 300m);
            if (!ReferenceEquals(pre.ReglasCalculo, anterior))
                throw new Exception("El recibo no conservó las reglas con que se calculó.");

            ParametrosCalculoNomina actual = Parametros();
            VerificarReglas(anterior, actual, false);
            FormulaCalculo formula = actual.Formulas.Single(f => f.Nombre == "SUBSIDIO_MENSUAL");
            string expresion = formula.Expresion;
            formula.Expresion = "100";
            VerificarReglas(anterior, actual, true);
            formula.Expresion = expresion;
            actual.Renglones[0].FormulaImporte = "OTRA_FORMULA";
            VerificarReglas(anterior, actual, true);
            actual = Parametros();
            actual.Parametros[0].Valor += 1m;
            VerificarReglas(anterior, actual, true);
            actual = Parametros();
            actual.Formulas.RemoveAt(0);
            VerificarReglas(anterior, actual, true);

            var salarios = new DataTable();
            salarios.Columns.Add("SalarioDiario", typeof(decimal));
            salarios.Columns.Add("SalarioDiarioIntegrado", typeof(decimal));
            salarios.Columns.Add("SBC", typeof(decimal));
            salarios.Columns.Add("TipoRegimenId", typeof(int));
            salarios.Rows.Add(300m, 300m, 300m, 0);
            VerificarSalarios(pre, salarios, false);
            salarios.Rows[0]["SalarioDiarioIntegrado"] = 310m;
            VerificarSalarios(pre, salarios, true);
            salarios.Rows.Clear();
            VerificarSalarios(pre, salarios, true);
        }

        private static void VerificarReglas(ParametrosCalculoNomina anterior, ParametrosCalculoNomina actual, bool debeRechazar)
        {
            MethodInfo metodo = typeof(FormulaDAL).GetMethod("ExigirCatalogoVigente", BindingFlags.Static | BindingFlags.NonPublic);
            try
            {
                metodo.Invoke(null, new object[] { anterior, actual });
                if (debeRechazar) throw new Exception("No se detectó el cambio en las reglas del cálculo.");
            }
            catch (TargetInvocationException ex) when (ex.InnerException is ExcepcionDatos)
            {
                if (!debeRechazar || ex.InnerException.Message.IndexOf("cambiaron", StringComparison.OrdinalIgnoreCase) < 0)
                    throw;
            }
        }

        private static void VerificarSalarios(PreReciboDTO pre, DataTable salarios, bool debeRechazar)
        {
            MethodInfo metodo = typeof(PreNominaDAL).GetMethod("ExigirSalariosVigentes", BindingFlags.Static | BindingFlags.NonPublic);
            try
            {
                metodo.Invoke(null, new object[] { pre, salarios });
                if (debeRechazar) throw new Exception("No se detectó el cambio de salarios.");
            }
            catch (TargetInvocationException ex) when (ex.InnerException is ExcepcionDatos)
            {
                if (!debeRechazar || ex.InnerException.Message.IndexOf("salarios", StringComparison.OrdinalIgnoreCase) < 0)
                    throw;
            }
        }

        private static void PlantillaVigente()
        {
            var elegibles = new DataTable();
            elegibles.Columns.Add("EmpleadoId", typeof(int));
            elegibles.Rows.Add(10);
            elegibles.Rows.Add(20);
            var recibos = new List<PreReciboDTO>
            {
                new PreReciboDTO { PeriodoId = 1, EmpleadoId = 20 },
                new PreReciboDTO { PeriodoId = 1, EmpleadoId = 10 }
            };
            VerificarPlantilla(recibos, elegibles, false);
            recibos.RemoveAt(0);
            VerificarPlantilla(recibos, elegibles, true);
            VerificarPlantilla(recibos, null, false);
            recibos.Add(new PreReciboDTO { PeriodoId = 1, EmpleadoId = 10 });
            VerificarPlantilla(recibos, null, true);
            recibos[1].EmpleadoId = 20;
            recibos[1].PeriodoId = 2;
            VerificarPlantilla(recibos, elegibles, true);
        }

        private static void VerificarPlantilla(IList<PreReciboDTO> recibos, DataTable elegibles, bool debeRechazar)
        {
            MethodInfo metodo = typeof(PreNominaDAL).GetMethod("ExigirPlantillaVigente", BindingFlags.Static | BindingFlags.NonPublic);
            try
            {
                metodo.Invoke(null, new object[] { recibos, elegibles, 1 });
                if (debeRechazar) throw new Exception("No se detectó una plantilla o recibo incorrecto.");
            }
            catch (TargetInvocationException ex) when (ex.InnerException is ExcepcionDatos)
            {
                if (!debeRechazar) throw;
            }
        }

        private static void PeriodoYJornadaVigentes()
        {
            PeriodoResumen periodo = Periodo(new DateTime(2026, 2, 28));
            periodo.PeriodoId = 1;
            periodo.EmpresaId = 1;
            periodo.EjercicioId = 2;
            periodo.PeriodicidadPagoId = 3;
            periodo.DiaDescanso = 7;
            periodo.CalculaSeptimoDia = true;
            periodo.TotalFestivos = 1;
            PreReciboDTO pre = Calcular(periodo, Parametros(), 300m);
            var actual = new DataTable();
            actual.Columns.Add("EmpresaId", typeof(int));
            actual.Columns.Add("EjercicioId", typeof(int));
            actual.Columns.Add("Anio", typeof(int));
            actual.Columns.Add("PeriodicidadPagoId", typeof(int));
            actual.Columns.Add("Periodicidad", typeof(string));
            actual.Columns.Add("FechaInicio", typeof(DateTime));
            actual.Columns.Add("FechaFin", typeof(DateTime));
            actual.Columns.Add("FechaPago", typeof(DateTime));
            actual.Columns.Add("DiasPeriodo", typeof(decimal));
            actual.Columns.Add("DiaDescanso", typeof(byte));
            actual.Columns.Add("CalculaSeptimoDia", typeof(bool));
            actual.Columns.Add("TotalFestivos", typeof(int));
            DataRow fila = actual.Rows.Add(1, 2, 2026, 3, ClavePeriodicidad.Mensual,
                periodo.FechaInicio, periodo.FechaFin, periodo.FechaPago, 30m, (byte)7, true, 1);
            VerificarDatosVigentes("ExigirPeriodoVigente", false, new[] { pre }, fila);
            periodo.FechaPago = periodo.FechaPago.AddDays(1);
            fila["FechaPago"] = periodo.FechaPago;
            VerificarDatosVigentes("ExigirPeriodoVigente", true, new[] { pre }, fila);
            fila["FechaPago"] = pre.PeriodoCalculo.FechaPago;
            fila["TotalFestivos"] = 2;
            VerificarDatosVigentes("ExigirPeriodoVigente", true, new[] { pre }, fila);
            fila["TotalFestivos"] = 1;
            fila["DiaDescanso"] = DBNull.Value;
            VerificarDatosVigentes("ExigirPeriodoVigente", true, new[] { pre }, fila);

            var jornada = new DataTable();
            jornada.Columns.Add("FechaIngreso", typeof(DateTime));
            jornada.Columns.Add("HorasJornada", typeof(decimal));
            jornada.Columns.Add("DiasSemana", typeof(int));
            jornada.Columns.Add("DiasSemanaSoloPeriodo", typeof(bool));
            jornada.Rows.Add(pre.FechaIngresoCalculo, 0m, DBNull.Value, false);
            VerificarDatosVigentes("ExigirJornadaVigente", false, pre, jornada);
            jornada.Rows[0]["HorasJornada"] = 8m;
            VerificarDatosVigentes("ExigirJornadaVigente", true, pre, jornada);
            jornada.Rows[0]["HorasJornada"] = 0m;
            jornada.Rows[0]["DiasSemana"] = 5;
            VerificarDatosVigentes("ExigirJornadaVigente", true, pre, jornada);
            jornada.Rows[0]["DiasSemana"] = DBNull.Value;
            jornada.Rows[0]["FechaIngreso"] = pre.FechaIngresoCalculo.AddDays(1);
            VerificarDatosVigentes("ExigirJornadaVigente", true, pre, jornada);
        }

        private static void VerificarDatosVigentes(string nombre, bool debeRechazar, params object[] argumentos)
        {
            MethodInfo metodo = typeof(PreNominaDAL).GetMethod(nombre, BindingFlags.Static | BindingFlags.NonPublic);
            try
            {
                metodo.Invoke(null, argumentos);
                if (debeRechazar) throw new Exception("No se detectó el cambio en el periodo o la jornada.");
            }
            catch (TargetInvocationException ex) when (ex.InnerException is ExcepcionDatos)
            {
                if (!debeRechazar) throw;
            }
        }

        private static void ValoresFiscalesVigentes()
        {
            ParametrosCalculoNomina anterior = Parametros();
            ParametrosCalculoNomina actual = Parametros();
            VerificarDatosVigentes("ExigirValoresVigentes", false, anterior, actual);
            actual.TablaISR[0].CuotaFija += 1m;
            VerificarDatosVigentes("ExigirValoresVigentes", true, anterior, actual);
            actual = Parametros();
            actual.TablaSubsidio[0].PermiteEntrega = !actual.TablaSubsidio[0].PermiteEntrega;
            VerificarDatosVigentes("ExigirValoresVigentes", true, anterior, actual);
            actual = Parametros();
            actual.CuotasIMSS[0].PorcentajeObrero += 0.001m;
            VerificarDatosVigentes("ExigirValoresVigentes", true, anterior, actual);
            actual = Parametros();
            actual.UMAMensual += 1m;
            VerificarDatosVigentes("ExigirValoresVigentes", true, anterior, actual);
            actual = Parametros();
            actual.JornadaDiariaEstandar -= 0.1m;
            VerificarDatosVigentes("ExigirValoresVigentes", true, anterior, actual);
            actual = Parametros();
            actual.FactorHoraExtraTriple += 1m;
            VerificarDatosVigentes("ExigirValoresVigentes", true, anterior, actual);
            actual = Parametros();
            actual.DiasAguinaldoPolitica = 20m;
            VerificarDatosVigentes("ExigirValoresVigentes", true, anterior, actual);
        }

        private static void HorasExtraAgrupadas()
        {
            SinConexion(() => ConSesion(RolesSistema.SuperAdmin, () =>
            {
                typeof(SesionActual).GetMethod("SeleccionarEmpresa", BindingFlags.Static | BindingFlags.NonPublic)
                    .Invoke(null, new object[] { new NomiMex.Entidades.Catalogos.CatEmpresa { EmpresaId = 1, Activa = true } });
                var bll = new PreNominaBLL();
                var renglon = new PreReciboConceptoDTO
                {
                    TipoConcepto = "P",
                    Clave = CodigoIncidencia.HorasExtra,
                    IdsIncidenciasLegales = new List<int> { 1, 2 }
                };
                ExigeError(() => bll.QuitarConcepto(1, 1, renglon, null), "incidencia individual");
                renglon.IdsIncidenciasLegales.Clear();
                ExigeError(() => bll.QuitarConcepto(1, 1, renglon, null), "incidencia individual");
            }));
        }

        private static void AvisoPagoOtroEjercicio()
        {
            var config = new EmpresaPeriodicidad { DiaInicio = 1, DiaPago = 5 };
            List<PeriodoResumen> periodos = GeneradorPeriodos.Generar(ClavePeriodicidad.Semanal, 2026, config, null)
                .Select(p => new PeriodoResumen
                {
                    Anio = 2026,
                    NumeroPeriodo = p.NumeroPeriodo,
                    FechaPago = p.FechaPago,
                    Estatus = p.Estatus
                }).ToList();
            if (periodos.Count(p => p.FechaPago.Year != 2026) != 1)
                throw new Exception("El calendario de prueba no contiene exactamente un pago del ejercicio siguiente.");
            string aviso = (string)InvocarEstatico(typeof(FrmConfigPeriodos), "AdvertenciaPagoFueraEjercicio", periodos);
            if (aviso.IndexOf("1 periodo(s)", StringComparison.OrdinalIgnoreCase) < 0 ||
                aviso.IndexOf("cálculo aún no está habilitado", StringComparison.OrdinalIgnoreCase) < 0)
                throw new Exception("No se advirtió el periodo abierto que no admite cálculo.");
            periodos.Single(p => p.FechaPago.Year != 2026).Estatus = EstatusPeriodo.Cerrado;
            aviso = (string)InvocarEstatico(typeof(FrmConfigPeriodos), "AdvertenciaPagoFueraEjercicio", periodos);
            if (aviso.Length != 0) throw new Exception("Se advirtió un periodo que ya no está abierto.");
        }

        private static void ValidacionTurnos()
        {
            var bll = new TurnoBLL();
            ConSesion(RolesSistema.RHNomina, () =>
                ExigeError(() => bll.Guardar(new CatTurno()), "permiso"));
            ConSesion(RolesSistema.SuperAdmin, () =>
            {
                ExigeError(() => bll.Guardar(new CatTurno { Descripcion = "Turno", Horas = 0 }), "horas");
                ExigeError(() => bll.Guardar(new CatTurno { Descripcion = "Turno", Horas = 24.01m }), "horas");
                ExigeError(() => bll.Guardar(new CatTurno { Descripcion = "Turno", Horas = 8.001m }), "horas");
                ExigeError(() => bll.Guardar(new CatTurno
                    { Descripcion = "Turno", Horas = 8, HoraInicio = TimeSpan.FromHours(9) }), "inicio");
            });
            Type formulario = typeof(FrmCatEmpleados).Assembly.GetType("NomiMex.Presentacion.Formularios.FrmTurnos");
            var hora = new TimeSpan(0, 8, 15, 23, 123).Add(TimeSpan.FromTicks(4567));
            string texto = (string)InvocarEstatico(formulario, "MostrarHora", hora);
            TimeSpan? resultado = (TimeSpan?)InvocarEstatico(formulario, "LeerHora", texto, "Hora");
            if (resultado != hora) throw new Exception("La edición del turno perdió precisión de la hora.");
        }
        private static void TarifaISR()
        {
            List<TramoISR> tarifa = Parametros().TablaISR;
            Igual(620.2150m, CalculadoraPreRecibo.CalcularISRMensual(9000m, tarifa), "ISR mensual");
            Igual(1856.8470m, CalculadoraPreRecibo.CalcularISRMensual(17533.64m, tarifa), "último centavo del tramo");
            Igual(1856.8400m, CalculadoraPreRecibo.CalcularISRMensual(17533.65m, tarifa), "primer centavo del tramo siguiente");
            Igual(1856.8400m, CalculadoraPreRecibo.CalcularISRMensual(17533.645m, tarifa), "redondeo de base");
            ExigeError(() => CalculadoraPreRecibo.CalcularISRMensual(20000m, tarifa.Take(1)), "no cubre");
        }

        private static void SalarioMinimoYCedulaImss()
        {
            ParametrosCalculoNomina par = Parametros();
            par.SalarioMinimoGeneral = 315.04m;
            PeriodoResumen periodo = Periodo(new DateTime(2026, 3, 31));

            PreReciboDTO minimo = Calcular(periodo, par, 315.04m);
            Igual(0m, minimo.TotalGravado, "sueldo gravado del salario mínimo");
            Igual(Importe(minimo.Percepciones, "P", "001"), minimo.TotalExento, "sueldo exento del salario mínimo");
            Igual(0m, Importe(minimo.Deducciones, "D", "002"), "ISR del salario mínimo");
            Igual(0m, Importe(minimo.Deducciones, "D", "001"), "cuota obrera pagada por el patrón");

            PreReciboDTO superior = Calcular(periodo, par, 350m);
            if (superior.TotalGravado <= 0m || Importe(superior.Deducciones, "D", "002") <= 0m ||
                Importe(superior.Deducciones, "D", "001") <= 0m)
                throw new Exception("Un salario superior al mínimo debe gravar ISR y descontar la cuota obrera.");

            // Cédula del IMSS (EMA julio 2026): SDI 330.57 por 31 días; la cuota obrera mensual sin CEV (bimestral) es 128.10.
            decimal obrera = CalculadoraPreRecibo.CalcularCuotaObrera(330.57m, 117.31m, 31m,
                par.CuotasIMSS.Where(c => c.ClaveConcepto != "CEV"));
            Igual(128.10m, Math.Round(obrera, 2), "cuota obrera de la cédula del IMSS");
        }

        private static void AsimiladoSociedadCivil()
        {
            PeriodoResumen periodo = Periodo(new DateTime(2026, 3, 15));
            var empleado = new DatosEmpleadoCalculo
            {
                EmpleadoId = 1,
                TipoRegimenId = TipoRegimenSat.AsimiladoSociedadCivilId,
                FechaIngreso = new DateTime(2026, 3, 10),
                SalarioDiario = 100m
            };
            PreReciboDTO recibo = CalculadoraPreRecibo.Calcular(periodo, Parametros(), empleado, null);

            Igual(6m, recibo.DiasPagados, "días calendario desde la fecha de ingreso");
            Igual(600m, Importe(recibo.Percepciones, "P", "046"), "percepción de asimilados");
            Igual(0m, Importe(recibo.Percepciones, "P", "001"), "sueldo ordinario");
            Igual(0m, Importe(recibo.Deducciones, "D", "001"), "cuota obrera IMSS");
            Igual(0m, Importe(recibo.Percepciones, "O", "002"), "subsidio al empleo");

            periodo.PeriodicidadClave = ClavePeriodicidad.Otra;
            PreReciboDTO especial = CalculadoraPreRecibo.Calcular(periodo, Parametros(), empleado, null);
            Igual(0m, especial.DiasPagados, "días automáticos en periodo especial");
            Igual(0m, Importe(especial.Percepciones, "P", "046"), "percepción automática en periodo especial");
        }

        private static void SubsidioEneroFebrero()
        {
            ParametrosCalculoNomina enero = Parametros();
            enero.UMAMensual = 3439.46m;
            PreReciboDTO preEnero = Calcular(Periodo(new DateTime(2026, 1, 30)), enero, 300m);
            Igual(9000m, preEnero.TotalGravado, "base gravada");
            Igual(84.01m, Importe(preEnero.Deducciones, "D", "002"), "ISR enero");

            ParametrosCalculoNomina febrero = Parametros();
            PreReciboDTO preFebrero = Calcular(Periodo(new DateTime(2026, 2, 28)), febrero, 300m);
            Igual(84.57m, Importe(preFebrero.Deducciones, "D", "002"), "ISR febrero");
        }

        private static void MesPagoDistinto()
        {
            PeriodoResumen periodo = Periodo(new DateTime(2026, 1, 30));
            periodo.FechaPago = new DateTime(2026, 2, 1);
            PreReciboDTO recibo = Calcular(periodo, Parametros(), 300m);
            Igual(84.57m, Importe(recibo.Deducciones, "D", "002"), "ISR según mes de pago");
        }

        private static void ExclusionSubsidio()
        {
            PeriodoResumen periodo = Periodo(new DateTime(2026, 2, 28));
            ParametrosCalculoNomina par = Parametros();
            PreReciboDTO excluido = Calcular(periodo, par, 300m, new HashSet<string> { "O|002" });
            Igual(620.22m, Importe(excluido.Deducciones, "D", "002"), "ISR sin subsidio");
            Igual(0m, Importe(excluido.Percepciones, "O", "002"), "subsidio excluido");

            PreReciboDTO arriba = Calcular(periodo, par, 400m);
            PreReciboDTO arribaExcluido = Calcular(periodo, par, 400m, new HashSet<string> { "O|002" });
            Igual(Importe(arribaExcluido.Deducciones, "D", "002"), Importe(arriba.Deducciones, "D", "002"),
                "ingreso superior al límite");
        }

        private static void EntregaSubsidio()
        {
            PeriodoResumen periodo = Periodo(new DateTime(2026, 2, 28));
            ParametrosCalculoNomina par = Parametros();
            par.SalarioMinimoGeneral = 90m; // el caso modela un ingreso bajo que no es de salario mínimo
            PreReciboDTO noEntregado = Calcular(periodo, par, 100m);
            Igual(0m, Importe(noEntregado.Deducciones, "D", "002"), "ISR no negativo");
            Igual(0m, Importe(noEntregado.Percepciones, "O", "002"), "excedente no entregable");

            par.TablaSubsidio[0].PermiteEntrega = true;
            PreReciboDTO entregado = Calcular(periodo, par, 100m);
            Igual(381.48m, Importe(entregado.Percepciones, "O", "002"), "excedente entregable");
        }

        private static void FormulaEditable()
        {
            ParametrosCalculoNomina par = Parametros();
            par.Formulas.Single(f => f.Nombre == "SUBSIDIO_MENSUAL").Expresion = "100";
            PreReciboDTO recibo = Calcular(Periodo(new DateTime(2026, 2, 28)), par, 300m);
            Igual(520.22m, Importe(recibo.Deducciones, "D", "002"), "expresión modificada");
        }

        private static void IncidenciasEnFormulas()
        {
            PeriodoResumen periodo = Periodo(new DateTime(2026, 2, 28));
            periodo.TotalFestivos = 1;
            var empleado = new DatosEmpleadoCalculo
            {
                EmpleadoId = 1, FechaIngreso = new DateTime(2020, 1, 1), SalarioDiario = 300m, SDI = 300m, SBC = 300m
            };
            var par = Parametros();
            var sinLaborar = CalculadoraPreRecibo.Calcular(periodo, par, empleado, new IncidenciasEmpleado());
            Igual(0m, Importe(sinLaborar.Percepciones, "P", "038"), "festivo no laborado");

            var incidencias = new IncidenciasEmpleado { DiasFestivosLaborados = 1m };
            var conFestivo = CalculadoraPreRecibo.Calcular(periodo, par, empleado, incidencias);
            Igual(600m, Importe(conFestivo.Percepciones, "P", "038"), "festivo laborado");

            par = Parametros();
            par.Formulas.Single(f => f.Nombre == "FESTIVO_LABORADO").Expresion = "@DIAS_FESTIVOS_PAGADOS * @SD * 3";
            var formulaEditada = CalculadoraPreRecibo.Calcular(periodo, par, empleado, incidencias);
            Igual(900m, Importe(formulaEditada.Percepciones, "P", "038"), "expresión de festivo modificada");
        }

        private static void ConciliacionConFormulasEditadas()
        {
            PeriodoResumen periodo = Periodo(new DateTime(2026, 2, 28));
            ParametrosCalculoNomina par = Parametros();
            par.Formulas.Single(f => f.Nombre == "SUELDO").Expresion = "@SD * @DIAS_LABORABLES_PAGADOS * 1.2";
            PreReciboDTO pre = Calcular(periodo, par, 300m);
            var cabecera = new DocReciboNomina
            {
                TotalPercepciones = pre.TotalPercepciones, TotalDeducciones = pre.TotalDeducciones,
                NetoPagar = pre.NetoPagar, TotalGravado = pre.TotalGravado, TotalExento = pre.TotalExento,
                SnapshotSalarioDiario = pre.SalarioDiario, SnapshotDiasPagados = pre.DiasPagados
            };
            var detalles = pre.Percepciones.Concat(pre.Deducciones).Select(c => new DocReciboDetalle
            {
                TipoConcepto = c.TipoConcepto, ClaveConceptoSAT = c.Clave,
                ImporteGravado = c.ImporteGravado, ImporteExento = c.ImporteExento
            }).ToList();
            if (CalculadoraNomina.ConciliarRecibo(cabecera, detalles).Count != 0)
                throw new Exception("La conciliación rechazó un recibo íntegro calculado con una fórmula editada.");
            cabecera.TotalGravado += 1m;
            if (!CalculadoraNomina.ConciliarRecibo(cabecera, detalles).Any(p => p.Contains("gravado")))
                throw new Exception("La conciliación no detectó una base gravada alterada.");
        }

        private static void ImportesDeFormulas()
        {
            PeriodoResumen periodo = Periodo(new DateTime(2026, 2, 28));
            ParametrosCalculoNomina par = Parametros();
            par.Formulas.Single(f => f.Nombre == "PRIMA_DOMINICAL").Expresion = "0.005";
            par.Formulas.Single(f => f.Nombre == "PRIMA_DOMINICAL_EXENTO").Expresion = "0";
            PreReciboDTO pre = Calcular(periodo, par, 300m);
            Igual(pre.Percepciones.Where(c => c.TipoConcepto == "P").Sum(c => c.ImporteGravado),
                pre.TotalGravado, "base gravada redondeada por renglón");

            par = Parametros();
            par.Formulas.Single(f => f.Nombre == "SUELDO").Expresion = "-1";
            ExigeError(() => Calcular(periodo, par, 300m), "importes inválidos");
            par = Parametros();
            par.Formulas.Single(f => f.Nombre == "PRIMA_DOMINICAL").Expresion = "1";
            par.Formulas.Single(f => f.Nombre == "PRIMA_DOMINICAL_EXENTO").Expresion = "2";
            ExigeError(() => Calcular(periodo, par, 300m), "importes inválidos");
        }

        private static SqlConnection AbrirConexionTemporal()
        {
            var cadena = new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("NOMIMEX_TEST_SQL"));
            if (!string.Equals(cadena.InitialCatalog, "tempdb", StringComparison.OrdinalIgnoreCase))
                throw new Exception("Las pruebas SQL requieren una conexión explícita a tempdb.");
            var cn = new SqlConnection(cadena.ConnectionString);
            cn.Open();
            return cn;
        }

        private static string SqlTemporal(Type tipo, string campo)
        {
            FieldInfo propiedad = tipo.GetField(campo, BindingFlags.Static | BindingFlags.NonPublic);
            string sql = (string)(propiedad.IsLiteral ? propiedad.GetRawConstantValue() : propiedad.GetValue(null));
            return SqlTemporal(sql);
        }

        private static string SqlTemporal(string sql)
        {
            return sql.Replace("dbo.ProcIncidencias", "#Incidencias")
                .Replace("dbo.CatConcepto", "#Conceptos")
                .Replace("dbo.RelConceptoFormula", "#Formulas")
                .Replace("dbo.CatFormulaCalculo", "#FormulasCalculo")
                .Replace("dbo.ProcPeriodoNomina", "#Periodos")
                .Replace("dbo.CatEmpleadoDatosIMSS", "#DatosIMSS")
                .Replace("dbo.ProcAmortizacionCredito", "#Amortizaciones")
                .Replace("dbo.ProcVacacionesPeriodo", "#Vacaciones")
                .Replace("dbo.ProcAguinaldo", "#Aguinaldos")
                .Replace("dbo.ProcCreditoInfonavit", "#Infonavit")
                .Replace("dbo.ProcCreditoFonacot", "#Fonacot")
                .Replace("dbo.ProcPrestamo", "#Prestamos")
                .Replace("dbo.DocReciboDetalle", "#Detalles")
                .Replace("dbo.CatEmpleadoBancoCuenta", "#Cuentas")
                .Replace("dbo.CatEmpleado", "#Empleados")
                .Replace("dbo.CatEmpresa", "#Empresas")
                .Replace("dbo.CatEjercicioFiscal", "#Ejercicios")
                .Replace("dbo.RelEmpresaPeriodicidad", "#EmpresaPeriodicidades")
                .Replace("dbo.CatSatPeriodicidadPago", "#Periodicidades")
                .Replace("dbo.DocContratoEmpleado", "#Contratos")
                .Replace("dbo.RelPeriodoDiaFestivo", "#PeriodoFestivo")
                .Replace("dbo.CatDiaFestivo", "#Festivos")
                .Replace("dbo.DocReciboNomina", "#Recibos")
                .Replace("dbo.ProcDiasSemanaPeriodo", "#DiasSemana")
                .Replace("dbo.RelEmpleadoConceptoExcluido", "#Exclusiones")
                .Replace("dbo.ProcAcumuladoMensual", "#Acumulados")
                .Replace("dbo.DocCFDINomina", "#CFDI")
                .Replace("dbo.LogSistema", "#LogSistema")
                .Replace("dbo.LogCalculo", "#Logs");
        }

        private static string FuncionPoliticaTemporal(string sql, string tabla)
        {
            return sql.Replace("dbo.fn_ObtenerPoliticaActiva(@Empresa, @Fecha)",
                "(SELECT TOP (1) PoliticaId FROM " + tabla +
                " WHERE EmpresaId=@Empresa AND Activa=1 AND FechaInicioVigencia<=CAST(@Fecha AS date)" +
                " AND (FechaFinVigencia IS NULL OR FechaFinVigencia>=CAST(@Fecha AS date))" +
                " ORDER BY FechaInicioVigencia DESC)");
        }

        private static void IntegracionIncidenciasSql()
        {
            using (SqlConnection cn = AbrirConexionTemporal())
            {
                EjecutarSql(cn,
                    "CREATE TABLE #Conceptos (ConceptoId int, ClaveSAT nvarchar(20), TipoConcepto char(1), DisminuyeDias bit, FormaCalculo nvarchar(20)); " +
                    "CREATE TABLE #Incidencias (IdEmpleado int, IdPeriodo int, IdConceptoSAT int, CantidadOValor decimal(18,4), Estatus nvarchar(20), ImporteCalculado decimal(18,2) DEFAULT 0); " +
                    "CREATE TABLE #Formulas (ConceptoId int, Activa bit); " +
                    "INSERT #Conceptos VALUES (1,'020','I',1,'DIAS'),(2,'006','I',1,'DIAS'),(3,'019','I',0,'HORAS')," +
                    "(4,'HE_TRIPLE','I',0,'HORAS'),(5,'DIAS_FESTIVOS','I',0,'DIAS'),(6,'PRIMA_DOM','I',0,'DIAS')," +
                    "(7,'BONO','I',0,'MONTO_FIJO'),(8,'DESCUENTO','I',0,'MONTO_FIJO'),(9,'019','P',0,'HORAS')," +
                    "(10,'020','P',0,'DIAS'),(11,'002','P',0,'DIAS'),(12,'002','P',0,'DIAS'),(13,'003','P',0,'MONTO_FIJO'); " +
                    "INSERT #Formulas VALUES (9,1),(10,1),(11,1),(13,1); " +
                    "INSERT #Incidencias VALUES (10,1,13,4800,'ACTIVA',4800); " +
                    "INSERT #Incidencias (IdEmpleado, IdPeriodo, IdConceptoSAT, CantidadOValor, Estatus) VALUES (10,1,1,2,'ACTIVA'),(10,1,2,1,'ACTIVA'),(10,1,3,6,'ACTIVA')," +
                    "(10,1,4,2,'ACTIVA'),(10,1,5,1,'ACTIVA'),(10,1,6,2,'ACTIVA'),(10,1,7,300,'ACTIVA')," +
                    "(10,1,8,50,'ACTIVA'),(10,1,9,1,'ACTIVA'),(10,1,10,1,'ACTIVA'),(10,1,11,3,'ACTIVA')," +
                    "(10,1,12,8,'ACTIVA'),(10,1,1,99,'CANCELADA'),(20,1,1,20,'ACTIVA')");
                DataTable t = AccesoDatos.Consultar(cn, null, SqlTemporal(typeof(NominaDAL), "ConsultaIncidenciasPeriodo"),
                    AccesoDatos.Parametro("@Id", 1), AccesoDatos.ParametroEntero("@Empleado", 10));
                if (t.Rows.Count != 1 || Convert.ToInt32(t.Rows[0]["TotalActivas"]) != 12)
                    throw new Exception("El filtro incluyó incidencias canceladas, ajenas o percepciones sin fórmula.");
                DataRow fila = t.Rows[0];
                Igual(3m, Convert.ToDecimal(fila["DiasDescontados"]), "faltas e incapacidad");
                Igual(7m, Convert.ToDecimal(fila["HorasExtraDobles"]), "horas extra capturadas");
                Igual(2m, Convert.ToDecimal(fila["HorasExtraTriples"]), "horas triples");
                Igual(1m, Convert.ToDecimal(fila["DiasFestivos"]), "festivo laborado");
                Igual(3m, Convert.ToDecimal(fila["DiasPrimaDominical"]), "prima dominical");
                Igual(3m, Convert.ToDecimal(fila["DiasAguinaldo"]), "aguinaldo vinculado");
                Igual(300m, Convert.ToDecimal(fila["Bonos"]), "bonos");
                Igual(50m, Convert.ToDecimal(fila["Descuentos"]), "descuentos");
                Igual(4800m, Convert.ToDecimal(fila["ImportePTU"]), "importe de PTU enviado");
            }
        }

        private static void IntegracionCalendarioSql()
        {
            using (SqlConnection cn = AbrirConexionTemporal())
            {
                EjecutarSql(cn,
                    "CREATE TABLE #Periodos (PeriodoId int, EmpresaId int, EjercicioId int, PeriodicidadPagoId int, " +
                    "FechaInicio date, FechaFin date, Estatus nvarchar(20), IncidenciasInicializadas bit); " +
                    "CREATE TABLE #Incidencias (IdPeriodo int); CREATE TABLE #Recibos (PeriodoId int); " +
                    "CREATE TABLE #DiasSemana (PeriodoId int); CREATE TABLE #Exclusiones (PeriodoId int); " +
                    "CREATE TABLE #PeriodoFestivo (PeriodoId int, DiaFestivoId int); " +
                    "CREATE TABLE #Festivos (DiaFestivoId int, EmpresaId int NULL, Fecha date, Activo bit); " +
                    "INSERT #Periodos VALUES (1,1,1,1,'2026-01-01','2026-01-15','CREADO',0)," +
                    "(2,1,1,1,'2026-01-01','2026-01-15','PRENOMINA',1),(3,1,1,1,'2026-01-01','2026-01-15','CREADO',0)," +
                    "(4,1,1,1,'2026-01-01','2026-01-15','CREADO',1),(5,2,1,1,'2026-01-01','2026-01-15','CREADO',0)," +
                    "(6,1,1,1,'2026-01-01','2026-01-15','CREADO',0),(7,1,1,1,'2026-01-01','2026-01-15','CREADO',0)," +
                    "(8,1,1,1,'2026-01-01','2026-01-15','CREADO',0),(9,1,1,2,'2026-01-01','2026-01-15','CREADO',0); " +
                    "INSERT #Incidencias VALUES (3); INSERT #Recibos VALUES (6); INSERT #DiasSemana VALUES (7); INSERT #Exclusiones VALUES (8); " +
                    "INSERT #Festivos VALUES (1,NULL,'2026-01-01',0),(2,NULL,'2026-01-02',1); " +
                    "INSERT #PeriodoFestivo SELECT PeriodoId, 1 FROM #Periodos WHERE PeriodoId <> 9");
                foreach (string campo in new[] { "EliminarFestivosSinCapturas", "InsertarFestivosSinCapturas" })
                    AccesoDatos.EjecutarComando(cn, null, SqlTemporal(typeof(PeriodoDAL), campo),
                        AccesoDatos.ParametroEntero("@Empresa", 1), AccesoDatos.ParametroEntero("@Ejercicio", 1),
                        AccesoDatos.ParametroEntero("@Tipo", 1));
                ExigirSql(cn, "SELECT COUNT(*) FROM #PeriodoFestivo WHERE PeriodoId=1 AND DiaFestivoId=2");
                ExigirSql(cn, "SELECT CASE WHEN COUNT(*)=7 THEN 1 ELSE 0 END FROM #PeriodoFestivo WHERE PeriodoId BETWEEN 2 AND 8 AND DiaFestivoId=1");
                ExigirSql(cn, "SELECT CASE WHEN COUNT(*)=0 THEN 1 ELSE 0 END FROM #PeriodoFestivo WHERE PeriodoId BETWEEN 2 AND 8 AND DiaFestivoId=2");
                foreach (string campo in new[] { "EliminarFestivosSinCapturas", "InsertarFestivosSinCapturas" })
                    AccesoDatos.EjecutarComando(cn, null, SqlTemporal(typeof(PeriodoDAL), campo),
                        AccesoDatos.ParametroEntero("@Empresa", 1), AccesoDatos.ParametroEntero("@Ejercicio", 1),
                        AccesoDatos.ParametroEntero("@Tipo", 2));
                ExigirSql(cn, "SELECT COUNT(*) FROM #PeriodoFestivo WHERE PeriodoId=9 AND DiaFestivoId=2");
            }
        }

        private static void IntegracionPeriodosYFestivosSql()
        {
            using (SqlConnection cn = AbrirConexionTemporal())
            {
                EjecutarSql(cn,
                    "CREATE TABLE #Ejercicios (EjercicioId int, Anio int, Estatus nvarchar(20)); " +
                    "CREATE TABLE #Periodicidades (PeriodicidadPagoId int, Clave nvarchar(2)); " +
                    "CREATE TABLE #EmpresaPeriodicidades (EmpresaId int, PeriodicidadPagoId int, Activo bit); " +
                    "CREATE TABLE #Empresas (EmpresaId int, RazonSocial nvarchar(100)); " +
                    "CREATE TABLE #Festivos (DiaFestivoId int, EmpresaId int NULL, Fecha date, Anio int, " +
                    "Descripcion nvarchar(100), Tipo nvarchar(10), Activo bit); " +
                    "INSERT #Ejercicios VALUES (1,2026,'ABIERTO'),(2,2025,'CERRADO'); " +
                    "INSERT #Periodicidades VALUES (1,'02'),(2,'99'); " +
                    "INSERT #EmpresaPeriodicidades VALUES (1,1,1),(1,2,1),(2,2,0); " +
                    "INSERT #Empresas VALUES (1,'Empresa 1'),(2,'Empresa 2'); " +
                    "INSERT #Festivos VALUES (1,NULL,'2026-01-01',2026,'Ley','LEY',1)," +
                    "(2,1,'2026-01-02',2026,'Empresa 1','EMPRESA',1)," +
                    "(3,2,'2026-01-03',2026,'Empresa 2','EMPRESA',1)");

                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    string ejercicioSql = SqlTemporal(typeof(PeriodoDAL), "ConsultaEjercicioBloqueado");
                    DataTable abierto = AccesoDatos.Consultar(cn, tx, ejercicioSql, AccesoDatos.Parametro("@Anio", 2026));
                    DataTable cerrado = AccesoDatos.Consultar(cn, tx, ejercicioSql, AccesoDatos.Parametro("@Anio", 2025));
                    DataTable inexistente = AccesoDatos.Consultar(cn, tx, ejercicioSql, AccesoDatos.Parametro("@Anio", 2027));
                    if (abierto.Rows.Count != 1 || (string)abierto.Rows[0]["Estatus"] != "ABIERTO" ||
                        cerrado.Rows.Count != 1 || (string)cerrado.Rows[0]["Estatus"] != "CERRADO" || inexistente.Rows.Count != 0)
                        throw new Exception("La consulta del ejercicio no distingue ejercicio abierto, cerrado o inexistente.");

                    string asignacionSql = SqlTemporal(typeof(PeriodoDAL), "ConsultaAsignacionEspecial");
                    foreach (var caso in new[]
                    {
                        new { Empresa = 1, Tipo = 1, Esperado = 0 },
                        new { Empresa = 1, Tipo = 2, Esperado = 1 },
                        new { Empresa = 2, Tipo = 2, Esperado = 0 },
                        new { Empresa = 3, Tipo = 2, Esperado = 0 }
                    })
                    {
                        int actual = Convert.ToInt32(AccesoDatos.Escalar(cn, tx, asignacionSql,
                            AccesoDatos.Parametro("@Empresa", caso.Empresa), AccesoDatos.Parametro("@Tipo", caso.Tipo)));
                        if (actual != caso.Esperado) throw new Exception("Se aceptó una periodicidad ordinaria, inactiva o ajena.");
                    }

                    string listadoSql = SqlTemporal(typeof(DiaFestivoDAL), "ConsultaListado");
                    DataTable globales = AccesoDatos.Consultar(cn, tx, listadoSql,
                        AccesoDatos.Parametro("@Anio", 2026), AccesoDatos.ParametroEntero("@Empresa", null));
                    DataTable propios = AccesoDatos.Consultar(cn, tx, listadoSql,
                        AccesoDatos.Parametro("@Anio", 2026), AccesoDatos.ParametroEntero("@Empresa", 1));
                    if (globales.Rows.Count != 1 || (int)globales.Rows[0]["DiaFestivoId"] != 1 ||
                        propios.Rows.Count != 2 || propios.Rows.Cast<DataRow>().Any(r => (int)r["DiaFestivoId"] == 3))
                        throw new Exception("El listado expuso festivos de otra empresa.");

                    string cambiarSql = SqlTemporal(typeof(DiaFestivoDAL), "CambiarEstadoSql");
                    DataTable ajeno = AccesoDatos.Consultar(cn, tx, cambiarSql,
                        AccesoDatos.Parametro("@Activo", false), AccesoDatos.Parametro("@Id", 3), AccesoDatos.ParametroEntero("@Empresa", 1));
                    DataTable sinEmpresa = AccesoDatos.Consultar(cn, tx, cambiarSql,
                        AccesoDatos.Parametro("@Activo", false), AccesoDatos.Parametro("@Id", 2), AccesoDatos.ParametroEntero("@Empresa", null));
                    DataTable propio = AccesoDatos.Consultar(cn, tx, cambiarSql,
                        AccesoDatos.Parametro("@Activo", false), AccesoDatos.Parametro("@Id", 2), AccesoDatos.ParametroEntero("@Empresa", 1));
                    DataTable global = AccesoDatos.Consultar(cn, tx, cambiarSql,
                        AccesoDatos.Parametro("@Activo", false), AccesoDatos.Parametro("@Id", 1), AccesoDatos.ParametroEntero("@Empresa", null));
                    if (ajeno.Rows.Count != 0 || sinEmpresa.Rows.Count != 0 || propio.Rows.Count != 1 || (int)propio.Rows[0]["EmpresaId"] != 1 ||
                        global.Rows.Count != 1 || !global.Rows[0].IsNull("EmpresaId"))
                        throw new Exception("El cambio de estado no respetó el alcance del festivo.");
                    if (Convert.ToInt32(AccesoDatos.Escalar(cn, tx,
                        "SELECT COUNT(*) FROM #Festivos WHERE DiaFestivoId=3 AND Activo=1")) != 1)
                        throw new Exception("Se modificó el festivo de otra empresa.");
                    tx.Rollback();
                }
            }
        }

        private static void IntegracionEmpresaIncidenciasSql()
        {
            using (SqlConnection cn = AbrirConexionTemporal())
            {
                EjecutarSql(cn,
                    "CREATE TABLE #Periodos (PeriodoId int, EmpresaId int, PeriodicidadPagoId int, FechaInicio date, FechaFin date, DiasPeriodo decimal(6,2), Estatus nvarchar(20)); " +
                    "CREATE TABLE #Empleados (EmpleadoId int, EmpresaId int, Estatus nvarchar(20), FechaIngreso date); " +
                    "CREATE TABLE #DatosIMSS (EmpleadoId int); " +
                    "CREATE TABLE #Periodicidades (PeriodicidadPagoId int, Clave nvarchar(2)); " +
                    "CREATE TABLE #Contratos (EmpleadoContratoId int IDENTITY, EmpleadoId int, PeriodicidadPagoId int, Activo bit, " +
                    "FechaInicio date NULL, TipoRegimenId int NULL, RemuneracionDiaria decimal(18,4) NULL); " +
                    "CREATE TABLE #Recibos (PeriodoId int, EmpleadoId int, Estatus nvarchar(20)); " +
                    "CREATE TABLE #Exclusiones (EmpleadoId int, ConceptoId int, PeriodoId int NULL); " +
                    "CREATE TABLE #Conceptos (ConceptoId int, ClaveSAT nvarchar(20), TipoConcepto char(1), Descripcion nvarchar(100), " +
                    "EsGravado bit, FormaCalculo nvarchar(20), FactorMultiplicador decimal(10,4), EsIncidencia bit, EsBase bit, Activo bit, FormulaId int NULL); " +
                    "CREATE TABLE #FormulasCalculo (FormulaId int, Nombre nvarchar(100), ExpresionCalculo nvarchar(max), Activa bit); " +
                    "INSERT #FormulasCalculo VALUES (1,'INCIDENCIA_MONTO_FIJO','REDONDEAR(@IMPORTE * @FACTOR, 2)',1); " +
                    "CREATE TABLE #Incidencias (IdIncidencia int, IdPeriodo int, IdEmpleado int, IdConceptoSAT int, CantidadOValor decimal(18,4), " +
                    "ImporteCalculado decimal(18,2), EsPermanente bit, Observaciones nvarchar(300), Estatus nvarchar(20)); " +
                    "INSERT #Periodos VALUES (1,1,1,'2026-01-01','2026-01-15',15,'CREADO')," +
                    "(2,1,2,'2026-01-01','2026-01-15',15,'PRENOMINA'),(3,2,1,'2026-01-01','2026-01-15',15,'CREADO')," +
                    "(4,1,1,'2026-01-01','2026-01-15',15,'CERRADO'); " +
                    "INSERT #Empleados VALUES (10,1,'ACTIVO','2025-01-01'),(11,1,'ACTIVO','2025-01-01')," +
                    "(12,2,'ACTIVO','2025-01-01'),(13,1,'BAJA','2025-01-01'),(14,1,'ACTIVO','2026-02-01'); " +
                    "INSERT #DatosIMSS VALUES (10),(11),(12),(13),(14); INSERT #Periodicidades VALUES (1,'02'),(2,'99'); " +
                    "INSERT #Contratos (EmpleadoId,PeriodicidadPagoId,Activo) VALUES (10,1,1),(12,1,1),(13,1,1),(14,1,1); " +
                    "INSERT #Recibos VALUES (2,11,'PRERECIBO'),(2,10,'CANCELADO'); " +
                    "INSERT #Conceptos VALUES (1,'001','D','IMSS',1,'MONTO_FIJO',1,1,1,1,1)," +
                    "(2,'002','D','ISR',1,'MONTO_FIJO',1,1,1,1,1),(3,'010','P','Premio',1,'MONTO_FIJO',1,1,0,1,1)," +
                    "(4,'019','P','Horas',1,'HORAS',1,1,0,1,NULL),(5,'006','I','Incapacidad',1,'DIAS',1,1,0,1,NULL); " +
                    "INSERT #Exclusiones VALUES (10,1,NULL),(11,2,2),(12,1,NULL),(10,2,3); " +
                    "INSERT #Incidencias VALUES (1,1,10,3,1,100,0,NULL,'ACTIVA'),(2,1,10,2,1,50,0,NULL,'ACTIVA')," +
                    "(3,1,10,3,1,900,0,NULL,'CANCELADA'),(4,1,10,3,1,800,0,NULL,'APLICADA')," +
                    "(5,1,10,4,1,700,0,NULL,'ACTIVA'),(6,1,10,5,1,0,0,NULL,'ACTIVA'),(7,2,10,3,1,600,0,NULL,'ACTIVA')");

                string pertenencia = SqlTemporal(typeof(ConceptoIncidenciaDAL), "ConsultaEmpleadoPeriodo");
                foreach (var caso in new[]
                {
                    new { Periodo = 1, Empleado = 10, Esperado = 1 }, new { Periodo = 1, Empleado = 11, Esperado = 0 },
                    new { Periodo = 1, Empleado = 12, Esperado = 0 }, new { Periodo = 1, Empleado = 13, Esperado = 0 },
                    new { Periodo = 1, Empleado = 14, Esperado = 0 }, new { Periodo = 2, Empleado = 11, Esperado = 1 },
                    new { Periodo = 2, Empleado = 10, Esperado = 0 }
                })
                {
                    int actual = Convert.ToInt32(AccesoDatos.Escalar(cn, null, pertenencia,
                        AccesoDatos.Parametro("@Periodo", caso.Periodo), AccesoDatos.Parametro("@Empleado", caso.Empleado)));
                    if (actual != caso.Esperado) throw new Exception("Pertenencia incorrecta para el trabajador " + caso.Empleado + " y periodo " + caso.Periodo + ".");
                }

                foreach (Type dal in new[] { typeof(ConceptoIncidenciaDAL), typeof(IncidenciaDAL) })
                {
                    string periodo = SqlTemporal(dal, "ConsultaPeriodoAbierto");
                    DataTable ajeno = AccesoDatos.Consultar(cn, null, periodo,
                        AccesoDatos.Parametro("@Periodo", 1), AccesoDatos.Parametro("@Empresa", 2));
                    DataTable cerrado = AccesoDatos.Consultar(cn, null, periodo,
                        AccesoDatos.Parametro("@Periodo", 4), AccesoDatos.Parametro("@Empresa", 1));
                    if (ajeno.Rows.Count != 0 || cerrado.Rows.Count != 1 || (string)cerrado.Rows[0]["Estatus"] != "CERRADO")
                        throw new Exception("La consulta del periodo no conserva empresa y estatus.");
                }

                DataTable exclusiones = AccesoDatos.Consultar(cn, null, SqlTemporal(typeof(ConceptoIncidenciaDAL), "ConsultaExclusionesPeriodo"),
                    AccesoDatos.Parametro("@Periodo", 2));
                if (exclusiones.Rows.Count != 2 || exclusiones.Rows.Cast<DataRow>().Any(r => (int)r["EmpleadoId"] == 12))
                    throw new Exception("Las exclusiones incluyeron otra empresa o excluyeron un trabajador del periodo.");

                DataTable conceptos = AccesoDatos.Consultar(cn, null, SqlTemporal(typeof(ConceptoIncidenciaDAL), "ConsultaConceptosPeriodo"),
                    AccesoDatos.Parametro("@Periodo", 1));
                if (conceptos.Rows.Count != 2 || conceptos.Rows.Cast<DataRow>().Any(r => (int)r["IdIncidencia"] > 2))
                    throw new Exception("Los conceptos del periodo incluyen cancelados, aplicados o líneas del motor.");
            }
        }

        private static int CancelarEnPrueba(SqlConnection cn, SqlTransaction tx, int empresa, int periodo, int? empleado, int incidencia)
        {
            return AccesoDatos.EjecutarComando(cn, tx, SqlTemporal(typeof(IncidenciaDAL), "CancelarIncidenciaSql"),
                AccesoDatos.Parametro("@Empresa", empresa), AccesoDatos.Parametro("@Periodo", periodo),
                AccesoDatos.ParametroEntero("@Empleado", empleado), AccesoDatos.Parametro("@Id", incidencia));
        }

        private static void IntegracionCancelacionSql()
        {
            using (SqlConnection cn = AbrirConexionTemporal())
            {
                EjecutarSql(cn,
                    "CREATE TABLE #Empleados (EmpleadoId int, EmpresaId int); " +
                    "CREATE TABLE #Conceptos (ConceptoId int, TipoConcepto char(1)); " +
                    "CREATE TABLE #Incidencias (IdIncidencia int, IdEmpleado int, IdPeriodo int, IdConceptoSAT int, FechaIncidencia date NULL, Estatus nvarchar(20)); " +
                    "INSERT #Empleados VALUES (1,1),(2,2),(3,1); INSERT #Conceptos VALUES (1,'I'),(2,'P'); " +
                    "INSERT #Incidencias VALUES (1,1,10,1,'2026-01-01','ACTIVA'),(2,2,10,1,'2026-01-01','ACTIVA')," +
                    "(3,1,20,1,'2026-01-01','ACTIVA'),(4,1,10,2,'2026-01-01','ACTIVA')," +
                    "(5,1,10,1,'2026-01-01','CANCELADA'),(6,3,10,1,'2026-01-01','ACTIVA')," +
                    "(7,1,10,1,NULL,'ACTIVA'),(8,1,10,1,'2026-01-02','ACTIVA')");

                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    if (CancelarEnPrueba(cn, tx, 2, 10, 1, 1) != 0 ||
                        CancelarEnPrueba(cn, tx, 1, 20, 1, 1) != 0 ||
                        CancelarEnPrueba(cn, tx, 1, 10, 3, 1) != 0 ||
                        CancelarEnPrueba(cn, tx, 1, 10, null, 2) != 0 ||
                        CancelarEnPrueba(cn, tx, 1, 10, null, 4) != 0 ||
                        CancelarEnPrueba(cn, tx, 1, 10, null, 5) != 0 ||
                        CancelarEnPrueba(cn, tx, 1, 10, null, 7) != 0 ||
                        CancelarEnPrueba(cn, tx, 1, 10, 1, 1) != 1 ||
                        CancelarEnPrueba(cn, tx, 1, 10, 1, 6) != 0)
                        throw new Exception("La cancelación no respetó empresa, periodo, trabajador, estado o tipo.");
                    tx.Rollback();
                }
                ExigirSql(cn, "SELECT COUNT(*) FROM #Incidencias WHERE IdIncidencia=1 AND Estatus='ACTIVA'");
                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    if (CancelarEnPrueba(cn, tx, 1, 10, 1, 1) != 1 || CancelarEnPrueba(cn, tx, 1, 10, 1, 8) != 1)
                        throw new Exception("No se pudieron cancelar ambas incidencias del trabajador.");
                    tx.Commit();
                }
                ExigirSql(cn, "SELECT CASE WHEN COUNT(*)=2 THEN 1 ELSE 0 END FROM #Incidencias WHERE IdIncidencia IN (1,8) AND Estatus='CANCELADA'");
                ExigirSql(cn, "SELECT COUNT(*) FROM #Incidencias WHERE IdIncidencia=6 AND Estatus='ACTIVA'");
            }
        }

        private static void ValidarAmortizaciones(DataTable recibos, string error = null)
        {
            Type tipo = typeof(PreNominaDAL).Assembly.GetType("NomiMex.Datos.CreditoCierreDAL", true);
            try
            {
                tipo.GetMethod("ValidarAmortizaciones", BindingFlags.Static | BindingFlags.NonPublic)
                    .Invoke(null, new object[] { recibos });
                if (error != null) throw new Exception("No se rechazó: " + error);
            }
            catch (TargetInvocationException ex) when (ex.InnerException is ExcepcionDatos)
            {
                if (error == null || ex.InnerException.Message.IndexOf(error, StringComparison.OrdinalIgnoreCase) < 0)
                    throw ex.InnerException;
            }
        }

        private static void IntegracionAmortizacionesSql()
        {
            Type tipo = typeof(PreNominaDAL).Assembly.GetType("NomiMex.Datos.CreditoCierreDAL", true);
            using (SqlConnection cn = AbrirConexionTemporal())
            {
                EjecutarSql(cn,
                    "CREATE TABLE #Periodos (PeriodoId int, EmpresaId int, FechaInicio date, FechaFin date); " +
                    "CREATE TABLE #Empleados (EmpleadoId int, EmpresaId int, NumeroEmpleado nvarchar(15)); " +
                    "CREATE TABLE #Recibos (ReciboId int, PeriodoId int, EmpleadoId int, Estatus nvarchar(20)); " +
                    "CREATE TABLE #Detalles (ReciboId int, TipoConcepto char(1), ClaveConceptoSAT nvarchar(20), ImporteGravado decimal(18,2), EsIncidencia bit); " +
                    "CREATE TABLE #Infonavit (CreditoId int, EmpleadoId int, SaldoPendiente decimal(18,4) NULL, FechaInicio date, FechaFin date NULL, Activo bit, Estatus nvarchar(20)); " +
                    "CREATE TABLE #Fonacot (CreditoFONACOTId int, EmpleadoId int, SaldoActual decimal(18,2), DescuentoPeriodo decimal(18,2), FechaInicio date, Activo bit); " +
                    "CREATE TABLE #Prestamos (PrestamoId int, EmpleadoId int, SaldoRestante decimal(18,2), DescuentoPorPeriodo decimal(18,2), Estatus nvarchar(20), FechaAlta datetime); " +
                    "CREATE TABLE #Amortizaciones (PeriodoId int, ReferenciaId int, TipoCredito nvarchar(20), SaldoAnterior decimal(18,4), SaldoNuevo decimal(18,4)); " +
                    "INSERT #Periodos VALUES(1,1,'2026-01-01','2026-01-15'); INSERT #Empleados VALUES(1,1,'E1'); " +
                    "INSERT #Recibos VALUES(1,1,1,'AUTORIZADO'); " +
                    "INSERT #Detalles VALUES(1,'D','010',100,0),(1,'D','011',130,0),(1,'D','012',70,0); " +
                    "INSERT #Infonavit VALUES(1,1,1000,'2025-01-01',NULL,1,'ACTIVO'); " +
                    "INSERT #Fonacot VALUES(1,1,100,100,'2025-01-01',1),(2,1,30,50,'2025-01-01',1); " +
                    "INSERT #Prestamos VALUES(1,1,50,50,'ACTIVO','2025-01-01'),(2,1,20,30,'ACTIVO','2025-01-01')");

                Func<DataTable> consultar = () => AccesoDatos.Consultar(cn, null, SqlTemporal(tipo, "ConsultaAmortizaciones"),
                    AccesoDatos.Parametro("@Periodo", 1));
                ValidarAmortizaciones(consultar());
                EjecutarSql(cn, "UPDATE #Prestamos SET FechaAlta='2026-01-05' WHERE PrestamoId=1");
                ValidarAmortizaciones(consultar());
                EjecutarSql(cn, "UPDATE #Prestamos SET FechaAlta='2026-01-16' WHERE PrestamoId=1");
                ValidarAmortizaciones(consultar(), "préstamo no coincide");
                EjecutarSql(cn, "UPDATE #Prestamos SET FechaAlta='2025-01-01' WHERE PrestamoId=1");
                EjecutarSql(cn, "UPDATE #Prestamos SET DescuentoPorPeriodo=40 WHERE PrestamoId=1");
                ValidarAmortizaciones(consultar(), "préstamo no coincide");
                EjecutarSql(cn, "UPDATE #Prestamos SET DescuentoPorPeriodo=50 WHERE PrestamoId=1; UPDATE #Detalles SET EsIncidencia=1 WHERE ClaveConceptoSAT='011'");
                ValidarAmortizaciones(consultar(), "incidencia manual");
                EjecutarSql(cn, "UPDATE #Detalles SET EsIncidencia=0 WHERE ClaveConceptoSAT='011'; UPDATE #Infonavit SET FechaInicio='2026-01-05'");
                ValidarAmortizaciones(consultar());
                EjecutarSql(cn, "UPDATE #Infonavit SET FechaInicio='2026-01-16'");
                ValidarAmortizaciones(consultar(), "ya no hay un crédito activo");
                EjecutarSql(cn, "UPDATE #Infonavit SET FechaInicio='2025-01-01', Estatus='SUSPENDIDO', FechaFin='2026-01-10'");
                ValidarAmortizaciones(consultar());
                EjecutarSql(cn, "UPDATE #Infonavit SET Estatus='ACTIVO', FechaFin=NULL, SaldoPendiente=99");
                ValidarAmortizaciones(consultar(), "saldo INFONAVIT");
                EjecutarSql(cn, "UPDATE #Infonavit SET SaldoPendiente=1000; INSERT #Infonavit VALUES(2,1,500,'2025-01-01',NULL,1,'ACTIVO')");
                ValidarAmortizaciones(consultar(), "más de un crédito");
                EjecutarSql(cn, "UPDATE #Infonavit SET Activo=0 WHERE CreditoId=2; UPDATE #Recibos SET Estatus='CANCELADO'");
                ValidarAmortizaciones(consultar(), "recibo cancelado");
                EjecutarSql(cn, "UPDATE #Recibos SET Estatus='AUTORIZADO'; UPDATE #Infonavit SET Activo=0");
                ValidarAmortizaciones(consultar(), "ya no hay un crédito activo");
                EjecutarSql(cn, "UPDATE #Infonavit SET Activo=1 WHERE CreditoId=1");

                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    AccesoDatos.EjecutarComando(cn, tx,
                        "INSERT #Amortizaciones VALUES(1,1,'INFONAVIT',1000,900)");
                    AccesoDatos.EjecutarComando(cn, tx, SqlTemporal(tipo, "ActualizarSaldoInfonavit"),
                        AccesoDatos.Parametro("@Periodo", 1));
                    Igual(900m, Convert.ToDecimal(AccesoDatos.Escalar(cn, tx,
                        "SELECT SaldoPendiente FROM #Infonavit WHERE CreditoId=1")), "saldo amortizado");
                    tx.Rollback();
                }
                ExigirSql(cn, "SELECT CASE WHEN SaldoPendiente=1000 THEN 1 ELSE 0 END FROM #Infonavit WHERE CreditoId=1");
                ExigirSql(cn, "SELECT CASE WHEN COUNT(*)=0 THEN 1 ELSE 0 END FROM #Amortizaciones");

                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    AccesoDatos.EjecutarComando(cn, tx, "INSERT #Amortizaciones VALUES(1,1,'INFONAVIT',1000,0)");
                    AccesoDatos.EjecutarComando(cn, tx, SqlTemporal(tipo, "ActualizarSaldoInfonavit"),
                        AccesoDatos.Parametro("@Periodo", 1));
                    Igual(1m, Convert.ToDecimal(AccesoDatos.Escalar(cn, tx,
                        "SELECT CASE WHEN Estatus='LIQUIDADO' AND Activo=0 AND FechaFin='2026-01-15' AND SaldoPendiente=0 THEN 1 ELSE 0 END " +
                        "FROM #Infonavit WHERE CreditoId=1")), "crédito INFONAVIT liquidado al llegar a cero");
                    tx.Rollback();
                }
            }
        }

        private static void IntegracionCreditosSql()
        {
            Type dal = typeof(CreditoEmpleadoDAL);
            Type prenomina = typeof(PreNominaDAL);
            using (SqlConnection cn = AbrirConexionTemporal())
            {
                EjecutarSql(cn,
                    "CREATE TABLE #Empleados (EmpleadoId int, EmpresaId int, Estatus nvarchar(20)); " +
                    "CREATE TABLE #Periodos (PeriodoId int, EmpresaId int, NumeroPeriodo int, FechaInicio date, FechaFin date, FechaPago date, Estatus nvarchar(20)); " +
                    "CREATE TABLE #Recibos (PeriodoId int, EmpleadoId int, Estatus nvarchar(20)); " +
                    "CREATE TABLE #Infonavit (CreditoId int IDENTITY, EmpleadoId int, NumeroCredito nvarchar(20), TipoDescuento nvarchar(20), " +
                    "MontoDescuento decimal(18,4), SaldoPendiente decimal(18,4), FechaInicio date, FechaFin date NULL, Activo bit, Estatus nvarchar(20)); " +
                    "CREATE TABLE #Fonacot (CreditoFONACOTId int IDENTITY, EmpleadoId int, NumeroCredito nvarchar(20), MontoOriginal decimal(18,2), " +
                    "SaldoActual decimal(18,2), DescuentoPeriodo decimal(18,2), FechaInicio date, FechaEstimadaPago date NULL, Activo bit); " +
                    "CREATE TABLE #Prestamos (PrestamoId int IDENTITY, EmpleadoId int, MontoTotal decimal(18,2), SaldoRestante decimal(18,2), " +
                    "DescuentoPorPeriodo decimal(18,2), NumPeriodos int NULL, Estatus nvarchar(20), FechaAlta datetime); " +
                    "CREATE TABLE #Amortizaciones (AmortizacionId int IDENTITY, PeriodoId int, EmpleadoId int, TipoCredito nvarchar(20), ReferenciaId int, " +
                    "SaldoAnterior decimal(18,4), MontoDescontado decimal(18,4), SaldoNuevo decimal(18,4), FechaAplicacion datetime); " +
                    "INSERT #Empleados VALUES (1,1,'ACTIVO'),(2,2,'ACTIVO'); " +
                    "INSERT #Periodos VALUES(1,1,1,'2026-01-01','2026-01-30','2026-01-30','CREADO')," +
                    "(2,1,12,'2025-12-01','2025-12-31','2025-12-31','CERRADO'); " +
                    "INSERT #Recibos VALUES (2,1,'AUTORIZADO')");
                AccesoDatos.EjecutarComando(cn, null, SqlTemporal(dal, "InsertarInfonavit"),
                    AccesoDatos.Parametro("@Empleado", 1), AccesoDatos.Parametro("@Numero", "00123"),
                    AccesoDatos.Parametro("@Modalidad", "CUOTA_FIJA"), AccesoDatos.ParametroDecimal("@Descuento", 100m, 18, 4),
                    AccesoDatos.ParametroDecimal("@Saldo", 900m, 18, 4),
                    AccesoDatos.Parametro("@Inicio", new DateTime(2026, 1, 1)), AccesoDatos.Parametro("@Fin", null));
                AccesoDatos.EjecutarComando(cn, null, SqlTemporal(dal, "InsertarFonacot"),
                    AccesoDatos.Parametro("@Empleado", 1), AccesoDatos.Parametro("@Numero", "00045"),
                    AccesoDatos.ParametroDecimal("@Original", 1000m, 18, 2), AccesoDatos.ParametroDecimal("@Saldo", 900m, 18, 2),
                    AccesoDatos.ParametroDecimal("@Descuento", 200m, 18, 2),
                    AccesoDatos.Parametro("@Inicio", new DateTime(2026, 1, 1)), AccesoDatos.Parametro("@Fin", null));
                AccesoDatos.EjecutarComando(cn, null, SqlTemporal(dal, "InsertarPrestamo"),
                    AccesoDatos.Parametro("@Empleado", 1), AccesoDatos.ParametroDecimal("@Original", 700m, 18, 2),
                    AccesoDatos.ParametroDecimal("@Saldo", 350m, 18, 2), AccesoDatos.ParametroDecimal("@Descuento", 70m, 18, 2),
                    AccesoDatos.ParametroEntero("@Periodos", 5), AccesoDatos.Parametro("@Inicio", new DateTime(2026, 1, 1)));

                Func<string, int, DataTable> consultar = (campo, empresa) => AccesoDatos.Consultar(cn, null, SqlTemporal(dal, campo),
                    AccesoDatos.Parametro("@Empresa", empresa), AccesoDatos.Parametro("@Empleado", 1));
                DataTable lista = consultar("ConsultaCreditos", 1);
                if (lista.Rows.Count != 3 || consultar("ConsultaCreditos", 2).Rows.Count != 0 ||
                    !lista.Rows.Cast<DataRow>().Any(r => Fila.Obtener<string>(r, "Numero") == "00123"))
                    throw new Exception("La consulta de créditos perdió folios o incluyó otra empresa.");
                EjecutarSql(cn, "INSERT #Amortizaciones (PeriodoId,EmpleadoId,TipoCredito,ReferenciaId,SaldoAnterior,MontoDescontado,SaldoNuevo,FechaAplicacion) " +
                    "VALUES (2,1,'FONACOT',1,1000,100,900,'2025-12-31')");
                DataTable historial = consultar("ConsultaAmortizaciones", 1);
                if (historial.Rows.Count != 1 || (string)historial.Rows[0]["Referencia"] != "00045" ||
                    consultar("ConsultaAmortizaciones", 2).Rows.Count != 0)
                    throw new Exception("La bitácora no conservó la referencia o filtró mal la empresa.");

                object cerrado = AccesoDatos.Escalar(cn, null, SqlTemporal(dal, "ConsultaPeriodoCerrado"),
                    AccesoDatos.Parametro("@Empresa", 1), AccesoDatos.Parametro("@Empleado", 1),
                    AccesoDatos.Parametro("@Inicio", new DateTime(2025, 12, 15)));
                object posterior = AccesoDatos.Escalar(cn, null, SqlTemporal(dal, "ConsultaPeriodoCerrado"),
                    AccesoDatos.Parametro("@Empresa", 1), AccesoDatos.Parametro("@Empleado", 1),
                    AccesoDatos.Parametro("@Inicio", new DateTime(2026, 1, 1)));
                if (cerrado == null || posterior != null)
                    throw new Exception("No se protegieron las fechas de nóminas ya cerradas.");
                EjecutarSql(cn, "UPDATE #Periodos SET Estatus='CALCULADO' WHERE PeriodoId=1; INSERT #Recibos VALUES(1,1,'CALCULADO')");
                if (consultar("ConsultaPeriodosPendientes", 1).Rows.Count != 1 ||
                    consultar("ConsultaPeriodosPendientes", 2).Rows.Count != 0)
                    throw new Exception("No se detectó la nómina pendiente del empleado.");
                if (consultar("ConsultaEmpleadoActivo", 1).Rows.Count != 1 ||
                    consultar("ConsultaEmpleadoActivo", 2).Rows.Count != 0 ||
                    AccesoDatos.Escalar(cn, null, SqlTemporal(dal, "ConsultaInfonavitActivo"),
                        AccesoDatos.Parametro("@Empleado", 1)) == null)
                    throw new Exception("La captura no verifica al trabajador y su crédito INFONAVIT activo.");

                string sql = "SELECT " + SqlTemporal(prenomina, "ColumnasCreditosCalculo") +
                    "e.EmpleadoId FROM #Empleados e JOIN #Periodos pn ON pn.EmpresaId=e.EmpresaId AND pn.PeriodoId=1 " +
                    SqlTemporal(prenomina, "OrigenesCreditosCalculo") + "WHERE e.EmpleadoId=1";
                Func<DataTable> consultarCalculo = () => AccesoDatos.Consultar(cn, null, sql);
                var empleado = new DatosEmpleadoCalculo
                {
                    EmpleadoId = 1, FechaIngreso = new DateTime(2020, 1, 1), SalarioDiario = 300m, SDI = 300m, SBC = 300m,
                    TipoDescuentoInfonavit = "CUOTA_FIJA", MontoDescuentoInfonavit = 100m, DiasVigenciaInfonavit = 30, SaldoInfonavit = 900m,
                    DescuentoFonacot = 200m, DescuentoPrestamos = 70m
                };
                PreReciboDTO pre = CalculadoraPreRecibo.Calcular(Periodo(new DateTime(2026, 1, 30)), Parametros(), empleado, null);
                Igual(100m, Importe(pre.Deducciones, "D", "010"), "INFONAVIT con vigencia completa");
                VerificarCreditosCalculo(pre, consultarCalculo(), false);
                EjecutarSql(cn, "UPDATE #Infonavit SET FechaInicio='2026-01-16' WHERE CreditoId=1");
                VerificarCreditosCalculo(pre, consultarCalculo(), true);
                empleado.DiasVigenciaInfonavit = Convert.ToInt32(consultarCalculo().Rows[0]["DiasInfonavit"]);
                Igual(15m, empleado.DiasVigenciaInfonavit, "días de vigencia INFONAVIT");
                PreReciboDTO parcial = CalculadoraPreRecibo.Calcular(Periodo(new DateTime(2026, 1, 30)), Parametros(), empleado, null);
                Igual(50m, Importe(parcial.Deducciones, "D", "010"), "INFONAVIT prorrateado");
                VerificarCreditosCalculo(parcial, consultarCalculo(), false);
                EjecutarSql(cn, "UPDATE #Infonavit SET FechaInicio='2026-01-01' WHERE CreditoId=1");
                EjecutarSql(cn, "UPDATE #Infonavit SET TipoDescuento='PORCENTAJE' WHERE CreditoId=1");
                VerificarCreditosCalculo(pre, consultarCalculo(), true);
                EjecutarSql(cn, "UPDATE #Infonavit SET TipoDescuento='CUOTA_FIJA' WHERE CreditoId=1");
                EjecutarSql(cn, "UPDATE #Fonacot SET DescuentoPeriodo=210 WHERE CreditoFONACOTId=1");
                VerificarCreditosCalculo(pre, consultarCalculo(), true);
                EjecutarSql(cn, "UPDATE #Fonacot SET DescuentoPeriodo=200 WHERE CreditoFONACOTId=1; " +
                    "INSERT #Prestamos VALUES(1,100,100,50,NULL,'ACTIVO','2026-02-01')");
                VerificarCreditosCalculo(pre, consultarCalculo(), false);
                EjecutarSql(cn, "UPDATE #Prestamos SET FechaAlta='2026-01-15' WHERE PrestamoId=2");
                VerificarCreditosCalculo(pre, consultarCalculo(), true);

                EjecutarSql(cn, "CREATE TABLE #LogSistema (IdLog int IDENTITY, Nivel nvarchar(20), Modulo nvarchar(50), Mensaje nvarchar(1000), " +
                    "DetalleTecnico nvarchar(max), IdUsuario int NULL)");
                Action<string, DateTime> mover = (campo, fecha) => AccesoDatos.EjecutarComando(cn, null, SqlTemporal(dal, campo),
                    AccesoDatos.Parametro("@Id", 1), AccesoDatos.Parametro("@Empleado", 1), AccesoDatos.Parametro("@Fecha", fecha),
                    AccesoDatos.Parametro("@Mensaje", campo), AccesoDatos.ParametroEntero("@Usuario", 7));
                mover("SuspenderInfonavit", new DateTime(2026, 1, 11));
                Igual(10m, Convert.ToDecimal(consultarCalculo().Rows[0]["DiasInfonavit"]), "días INFONAVIT hasta la suspensión");
                ExigirSql(cn, "SELECT CASE WHEN Estatus='SUSPENDIDO' AND Activo=1 AND FechaFin='2026-01-10' THEN 1 ELSE 0 END FROM #Infonavit WHERE CreditoId=1");
                ExigeErrorDatos(() => mover("ReanudarInfonavit", new DateTime(2026, 1, 5)), "no está suspendido");
                mover("ReanudarInfonavit", new DateTime(2026, 1, 20));
                Igual(11m, Convert.ToDecimal(consultarCalculo().Rows[0]["DiasInfonavit"]), "días INFONAVIT desde la reanudación");
                AccesoDatos.EjecutarComando(cn, null, SqlTemporal(dal, "ModificarFonacot"),
                    AccesoDatos.Parametro("@Id", 1), AccesoDatos.Parametro("@Empleado", 1), AccesoDatos.Parametro("@Modalidad", null),
                    AccesoDatos.ParametroDecimal("@Descuento", 250m, 18, 2),
                    AccesoDatos.Parametro("@Mensaje", "ModificarFonacot"), AccesoDatos.ParametroEntero("@Usuario", 7));
                ExigirSql(cn, "SELECT CASE WHEN DescuentoPeriodo=250 THEN 1 ELSE 0 END FROM #Fonacot WHERE CreditoFONACOTId=1");
                mover("SuspenderFonacot", new DateTime(2026, 1, 20));
                ExigeErrorDatos(() => mover("SuspenderFonacot", new DateTime(2026, 1, 20)), "no está activo");
                mover("ReanudarFonacot", new DateTime(2026, 1, 25));
                mover("SuspenderPrestamo", new DateTime(2026, 1, 20));
                ExigirSql(cn, "SELECT CASE WHEN Estatus='CANCELADO' THEN 1 ELSE 0 END FROM #Prestamos WHERE PrestamoId=1");
                ExigirSql(cn, "SELECT CASE WHEN COUNT(*)=6 AND MIN(IdUsuario)=7 AND COUNT(DetalleTecnico)=6 " +
                    "AND SUM(CASE WHEN Modulo='CREDITOS' AND Nivel='INFO' THEN 1 ELSE 0 END)=6 THEN 1 ELSE 0 END FROM #LogSistema");
                mover("SuspenderInfonavit", new DateTime(2026, 1, 20));
                ExigirSql(cn, "SELECT CASE WHEN Activo=0 AND FechaFin=FechaInicio THEN 1 ELSE 0 END FROM #Infonavit WHERE CreditoId=1");
            }
        }

        private static void VerificarCreditosCalculo(PreReciboDTO pre, DataTable creditos, bool debeRechazar)
        {
            MethodInfo metodo = typeof(PreNominaDAL).GetMethod("ExigirCreditosVigentes", BindingFlags.Static | BindingFlags.NonPublic);
            try
            {
                metodo.Invoke(null, new object[] { pre, creditos });
                if (debeRechazar) throw new Exception("No se detectó el cambio en los créditos.");
            }
            catch (TargetInvocationException ex) when (ex.InnerException is ExcepcionDatos)
            {
                if (!debeRechazar || ex.InnerException.Message.IndexOf("créditos cambiaron", StringComparison.OrdinalIgnoreCase) < 0)
                    throw;
            }
        }

        private static void IntegracionBloqueoCreditosSql()
        {
            string prefijo = "##NomiMexCreditos_" + Guid.NewGuid().ToString("N");
            string periodos = prefijo + "_p";
            string empleados = prefijo + "_e";
            string infonavit = prefijo + "_i";
            string fonacot = prefijo + "_f";
            string prestamos = prefijo + "_r";
            using (SqlConnection primera = AbrirConexionTemporal())
            using (SqlConnection segunda = AbrirConexionTemporal())
            {
                EjecutarSql(primera,
                    "CREATE TABLE " + periodos + " (PeriodoId int, EmpresaId int, FechaInicio date, FechaFin date); " +
                    "CREATE TABLE " + empleados + " (EmpleadoId int, EmpresaId int); " +
                    "CREATE TABLE " + infonavit + " (CreditoId int, EmpleadoId int, TipoDescuento nvarchar(20), MontoDescuento decimal(18,4), " +
                    "SaldoPendiente decimal(18,4) NULL, FechaInicio date, FechaFin date NULL, Activo bit, Estatus nvarchar(20)); " +
                    "CREATE TABLE " + fonacot + " (EmpleadoId int, SaldoActual decimal(18,2), DescuentoPeriodo decimal(18,2), FechaInicio date, Activo bit); " +
                    "CREATE TABLE " + prestamos + " (EmpleadoId int, SaldoRestante decimal(18,2), DescuentoPorPeriodo decimal(18,2), FechaAlta datetime, Estatus nvarchar(20)); " +
                    "CREATE INDEX IX_I ON " + infonavit + "(EmpleadoId,Activo,Estatus); " +
                    "CREATE INDEX IX_F ON " + fonacot + "(EmpleadoId,Activo); " +
                    "CREATE INDEX IX_R ON " + prestamos + "(EmpleadoId,Estatus); " +
                    "INSERT " + periodos + " VALUES(1,1,'2026-01-01','2026-01-30'); " +
                    "INSERT " + empleados + " VALUES(1,1)");
                string origenes = SqlTemporal(typeof(PreNominaDAL), "OrigenesCreditosCalculo")
                    .Replace("#Infonavit", infonavit).Replace("#Fonacot", fonacot).Replace("#Prestamos", prestamos);
                string sql = "SELECT " + SqlTemporal(typeof(PreNominaDAL), "ColumnasCreditosCalculo") +
                    "e.EmpleadoId FROM " + empleados + " e JOIN " + periodos +
                    " pn ON pn.EmpresaId=e.EmpresaId AND pn.PeriodoId=1 " + origenes + "WHERE e.EmpleadoId=1";
                string insertar = "INSERT " + fonacot + " VALUES (1,900,200,'2026-01-01',1)";
                using (SqlTransaction tx = primera.BeginTransaction())
                {
                    if (AccesoDatos.Consultar(primera, tx, sql).Rows.Count != 1)
                        throw new Exception("No se pudieron leer los créditos en la emisión.");
                    bool bloqueado = false;
                    try { EjecutarSql(segunda, "SET LOCK_TIMEOUT 500; " + insertar); }
                    catch (SqlException ex) when (ex.Number == 1222) { bloqueado = true; }
                    if (!bloqueado) throw new Exception("Otra conexión insertó un crédito durante la emisión.");
                    tx.Commit();
                }
                EjecutarSql(segunda, insertar);
            }
            using (SqlConnection verificar = AbrirConexionTemporal())
            {
                foreach (string tabla in new[] { periodos, empleados, infonavit, fonacot, prestamos })
                    if (AccesoDatos.Escalar(verificar, null, "SELECT OBJECT_ID(@Nombre)",
                        AccesoDatos.Parametro("@Nombre", "tempdb.." + tabla)) != null)
                        throw new Exception("No se liberó una tabla temporal de la prueba de créditos.");
            }
        }

        private static void IntegracionBloqueoReglasYSalariosSql()
        {
            string prefijo = "##NomiMexReglas_" + Guid.NewGuid().ToString("N");
            string formulas = prefijo + "_f";
            string tipos = prefijo + "_t";
            string conceptos = prefijo + "_c";
            string renglones = prefijo + "_r";
            string parametros = prefijo + "_p";
            string salarios = prefijo + "_s";
            string empleadosSal = prefijo + "_e";
            string contratosSal = prefijo + "_k";
            using (SqlConnection primera = AbrirConexionTemporal())
            using (SqlConnection segunda = AbrirConexionTemporal())
            {
                EjecutarSql(primera,
                    "CREATE TABLE " + empleadosSal + " (EmpleadoId int); " +
                    "CREATE TABLE " + contratosSal + " (EmpleadoContratoId int IDENTITY, EmpleadoId int, Activo bit, FechaInicio date NULL, " +
                    "TipoRegimenId int NULL, RemuneracionDiaria decimal(18,4) NULL, SalarioDiarioIntegrado decimal(18,4) NULL, " +
                    "SalarioBaseCotizacion decimal(18,4) NULL); " +
                    "INSERT " + empleadosSal + " VALUES (1); " +
                    "CREATE TABLE " + tipos + " (TipoFormulaId int, Codigo nvarchar(30)); " +
                    "CREATE TABLE " + formulas + " (TipoFormulaId int, Nombre nvarchar(100), ExpresionCalculo nvarchar(1000), Descripcion nvarchar(300), Activa bit); " +
                    "CREATE TABLE " + conceptos + " (ConceptoId int, TipoConcepto char(1), ClaveSAT nvarchar(20)); " +
                    "CREATE TABLE " + renglones + " (ReciboRenglonId int, Orden int, ConceptoId int, Descripcion nvarchar(200), " +
                    "FormulaImporte nvarchar(100), FormulaExento nvarchar(100), VariableCantidad nvarchar(100), CodigosOrigen nvarchar(100), Activo bit); " +
                    "CREATE TABLE " + parametros + " (Nombre nvarchar(60), Valor decimal(18,6), EmpresaId int, PeriodoId int, EmpleadoId int, Activo bit); " +
                    "CREATE TABLE " + salarios + " (EmpleadoId int, SalarioDiario decimal(18,4), SalarioDiarioIntegrado decimal(18,4), SBC decimal(18,4)); " +
                    "INSERT " + tipos + " VALUES (1,'RECIBO'); INSERT " + formulas + " VALUES (1,'SUELDO','@SD','Sueldo',1); " +
                    "INSERT " + conceptos + " VALUES (1,'P','001'); INSERT " + renglones + " VALUES (1,1,1,'Sueldo','SUELDO',NULL,NULL,NULL,1); " +
                    "INSERT " + salarios + " VALUES (1,300,310,310)");
                string sqlFormulas = SqlTemporal(typeof(FormulaDAL), "ConsultaFormulas")
                    .Replace("#FormulasCalculo", formulas).Replace("dbo.CatTipoFormula", tipos);
                string sqlRenglones = SqlTemporal(typeof(FormulaDAL), "ConsultaRenglones")
                    .Replace("dbo.CatReciboRenglon", renglones).Replace("#Conceptos", conceptos);
                string sqlParametros = SqlTemporal(typeof(FormulaDAL), "ConsultaParametros")
                    .Replace("dbo.RelParametroCalculo", parametros);
                string sqlSalarios = SqlTemporal(typeof(PreNominaDAL), "ConsultaSalariosCalculo")
                    .Replace("#DatosIMSS", salarios).Replace("#Empleados", empleadosSal).Replace("#Contratos", contratosSal);
                using (SqlTransaction tx = primera.BeginTransaction())
                {
                    if (AccesoDatos.Consultar(primera, tx, sqlFormulas, AccesoDatos.Parametro("@Tipo", "RECIBO")).Rows.Count != 1 ||
                        AccesoDatos.Consultar(primera, tx, sqlRenglones).Rows.Count != 1 ||
                        AccesoDatos.Consultar(primera, tx, sqlParametros, AccesoDatos.Parametro("@Empresa", 1),
                            AccesoDatos.Parametro("@Periodo", 1)).Rows.Count != 0 ||
                        AccesoDatos.Consultar(primera, tx, sqlSalarios, AccesoDatos.Parametro("@Empleado", 1)).Rows.Count != 1)
                        throw new Exception("No se pudieron leer las reglas y salarios en la emisión.");

                    foreach (string cambio in new[]
                    {
                        "UPDATE " + formulas + " SET ExpresionCalculo='@SD*2'",
                        "UPDATE " + renglones + " SET FormulaImporte='OTRA'",
                        "INSERT " + parametros + " VALUES ('FACTOR',2,1,1,1,1)",
                        "UPDATE " + salarios + " SET SalarioDiario=320 WHERE EmpleadoId=1"
                    })
                    {
                        bool bloqueado = false;
                        try { EjecutarSql(segunda, "SET LOCK_TIMEOUT 500; " + cambio); }
                        catch (SqlException ex) when (ex.Number == 1222) { bloqueado = true; }
                        if (!bloqueado) throw new Exception("Otra conexión modificó las reglas o salarios durante la emisión.");
                    }
                    tx.Commit();
                }
                EjecutarSql(segunda, "UPDATE " + formulas + " SET ExpresionCalculo='@SD*2'; " +
                    "INSERT " + parametros + " VALUES ('FACTOR',2,1,1,1,1); " +
                    "UPDATE " + salarios + " SET SalarioDiario=320 WHERE EmpleadoId=1");
            }
            using (SqlConnection verificar = AbrirConexionTemporal())
            {
                foreach (string tabla in new[] { formulas, tipos, conceptos, renglones, parametros, salarios, empleadosSal, contratosSal })
                    if (AccesoDatos.Escalar(verificar, null, "SELECT OBJECT_ID(@Nombre)",
                        AccesoDatos.Parametro("@Nombre", "tempdb.." + tabla)) != null)
                        throw new Exception("No se liberó una tabla temporal de la prueba de reglas.");
            }
        }

        private static void IntegracionBloqueoPlantillaSql()
        {
            string prefijo = "##NomiMexPlantilla_" + Guid.NewGuid().ToString("N");
            string empleados = prefijo + "_e";
            string periodos = prefijo + "_p";
            string datos = prefijo + "_d";
            string contratos = prefijo + "_c";
            string periodicidades = prefijo + "_s";
            string recibos = prefijo + "_r";
            using (SqlConnection primera = AbrirConexionTemporal())
            using (SqlConnection segunda = AbrirConexionTemporal())
            {
                EjecutarSql(primera,
                    "CREATE TABLE " + empleados + " (EmpleadoId int PRIMARY KEY, EmpresaId int, Estatus varchar(20), FechaIngreso date); " +
                    "CREATE TABLE " + periodos + " (PeriodoId int PRIMARY KEY, EmpresaId int, PeriodicidadPagoId int, FechaFin date); " +
                    "CREATE TABLE " + datos + " (EmpleadoId int PRIMARY KEY); " +
                    "CREATE TABLE " + contratos + " (EmpleadoContratoId int IDENTITY, EmpleadoId int, PeriodicidadPagoId int, Activo bit, " +
                    "FechaInicio date NULL, TipoRegimenId int NULL, RemuneracionDiaria decimal(18,4) NULL); " +
                    "CREATE TABLE " + periodicidades + " (PeriodicidadPagoId int PRIMARY KEY, Clave nvarchar(10)); " +
                    "CREATE TABLE " + recibos + " (PeriodoId int, EmpleadoId int, Estatus varchar(20)); " +
                    "INSERT " + periodicidades + " VALUES (1,'04'),(2,'99'); " +
                    "INSERT " + periodos + " VALUES (1,1,1,'2026-01-31'),(2,1,2,'2026-01-31'); " +
                    "INSERT " + empleados + " VALUES (1,1,'ACTIVO','2026-01-01'),(2,1,'ACTIVO','2026-01-01')," +
                    "(3,1,'BAJA','2026-01-01'),(4,1,'ACTIVO','2026-02-01'),(5,2,'ACTIVO','2026-01-01')," +
                    "(6,1,'ACTIVO','2026-01-01'); " +
                    "INSERT " + datos + " VALUES (1),(2),(3),(4),(5); " +
                    "INSERT " + contratos + " (EmpleadoId,PeriodicidadPagoId,Activo) VALUES (1,1,1),(3,1,1),(4,1,1),(5,1,1),(6,1,1); " +
                    "INSERT " + recibos + " VALUES (2,1,'CANCELADO'),(2,2,'PRERECIBO')");
                string sql = SqlTemporal(typeof(PreNominaDAL), "ConsultaEmpleadosElegibles")
                    .Replace("#Empleados", empleados).Replace("#Periodos", periodos)
                    .Replace("#DatosIMSS", datos).Replace("#Contratos", contratos)
                    .Replace("#Periodicidades", periodicidades).Replace("#Recibos", recibos);
                DataTable especial = AccesoDatos.Consultar(primera, null, sql, AccesoDatos.Parametro("@Periodo", 2));
                if (especial.Rows.Count != 1 || Convert.ToInt32(especial.Rows[0]["EmpleadoId"]) != 2)
                    throw new Exception("La pertenencia al periodo especial no respetó sus recibos no cancelados.");

                EjecutarSql(segunda, "SET LOCK_TIMEOUT 500");
                using (SqlTransaction tx = primera.BeginTransaction())
                {
                    DataTable vigente = AccesoDatos.Consultar(primera, tx, sql, AccesoDatos.Parametro("@Periodo", 1));
                    if (vigente.Rows.Count != 1 || Convert.ToInt32(vigente.Rows[0]["EmpleadoId"]) != 1)
                        throw new Exception("La plantilla no respetó empresa, fecha, estatus, IMSS y contrato.");
                    Action<string> comprobarBloqueo = cambio =>
                    {
                        bool bloqueado = false;
                        using (SqlTransaction otra = segunda.BeginTransaction())
                        {
                            try
                            {
                                using (var comando = new SqlCommand(cambio, segunda, otra)) comando.ExecuteNonQuery();
                            }
                            catch (SqlException ex) when (ex.Number == 1222) { bloqueado = true; }
                            finally { otra.Rollback(); }
                        }
                        if (!bloqueado) throw new Exception("Otra conexión modificó la plantilla durante la emisión.");
                    };
                    comprobarBloqueo("UPDATE " + contratos + " SET Activo=0 WHERE EmpleadoId=1");
                    comprobarBloqueo("INSERT " + empleados + " VALUES (7,1,'ACTIVO','2026-01-01'); " +
                        "INSERT " + datos + " VALUES (7); INSERT " + contratos + " (EmpleadoId,PeriodicidadPagoId,Activo) VALUES (7,1,1)");
                    tx.Commit();
                }
                EjecutarSql(segunda, "INSERT " + empleados + " VALUES (7,1,'ACTIVO','2026-01-01'); " +
                    "INSERT " + datos + " VALUES (7); INSERT " + contratos + " (EmpleadoId,PeriodicidadPagoId,Activo) VALUES (7,1,1)");
                DataTable actualizada = AccesoDatos.Consultar(primera, null, sql, AccesoDatos.Parametro("@Periodo", 1));
                VerificarPlantilla(new List<PreReciboDTO> { new PreReciboDTO { PeriodoId = 1, EmpleadoId = 1 } }, actualizada, true);
                if (actualizada.Rows.Count != 2) throw new Exception("La plantilla no reflejó el alta posterior al cierre.");

                EjecutarSql(segunda, "INSERT " + periodos + " VALUES (3,3,1,'2026-01-31'); " +
                    "INSERT " + empleados + " VALUES (8,3,'ACTIVO','2026-01-01'); " +
                    "INSERT " + contratos + " (EmpleadoId,PeriodicidadPagoId,Activo) VALUES (8,1,1)");
                var ordinario = new PeriodoResumen { PeriodicidadClave = "04" };
                DataTable sinImss = AccesoDatos.Consultar(primera, null, sql, AccesoDatos.Parametro("@Periodo", 3));
                if (sinImss.Rows.Count != 0) throw new Exception("Un empleado sin datos IMSS no debe calcularse.");
                ExigeError(() => InvocarEstatico(typeof(PrerrequisitosNomina), "ExigirEmpleadosElegibles", ordinario, sinImss.Rows.Count), "datos salariales");
                EjecutarSql(segunda, "INSERT " + datos + " VALUES (8)");
                DataTable conImss = AccesoDatos.Consultar(primera, null, sql, AccesoDatos.Parametro("@Periodo", 3));
                if (conImss.Rows.Count != 1 || Convert.ToInt32(conImss.Rows[0]["EmpleadoId"]) != 8 ||
                    (int)InvocarEstatico(typeof(PrerrequisitosNomina), "ExigirEmpleadosElegibles", ordinario, conImss.Rows.Count) != 1)
                    throw new Exception("El empleado debe ser elegible tras capturar sus datos IMSS.");
            }
        }

        private static void IntegracionBloqueoPeriodoJornadaSql()
        {
            string prefijo = "##NomiMexEntrada_" + Guid.NewGuid().ToString("N");
            string empleados = prefijo + "_e";
            string periodos = prefijo + "_p";
            string ejercicios = prefijo + "_x";
            string periodicidades = prefijo + "_s";
            string festivos = prefijo + "_f";
            string contratos = prefijo + "_c";
            string reglas = prefijo + "_g";
            string ajustes = prefijo + "_a";
            string turnos = prefijo + "_t";
            using (SqlConnection primera = AbrirConexionTemporal())
            using (SqlConnection segunda = AbrirConexionTemporal())
            {
                EjecutarSql(primera,
                    "CREATE TABLE " + empleados + " (EmpleadoId int PRIMARY KEY, FechaIngreso date, TurnoId int); " +
                    "CREATE TABLE " + periodos + " (PeriodoId int PRIMARY KEY, Estatus varchar(20), EmpresaId int, EjercicioId int, " +
                    "PeriodicidadPagoId int, FechaInicio date, FechaFin date, FechaPago date, DiasPeriodo decimal(5,2), DiaDescanso tinyint, CalculaSeptimoDia bit); " +
                    "CREATE TABLE " + ejercicios + " (EjercicioId int PRIMARY KEY, Anio int); " +
                    "CREATE TABLE " + periodicidades + " (PeriodicidadPagoId int PRIMARY KEY, Clave nvarchar(10)); " +
                    "CREATE TABLE " + festivos + " (PeriodoId int, DiaFestivoId int, PRIMARY KEY (PeriodoId, DiaFestivoId)); " +
                    "CREATE TABLE " + contratos + " (EmpleadoId int, Activo bit, FechaInicio date, DiasLaboradosSemana int, TipoJornadaId int); " +
                    "CREATE TABLE " + reglas + " (TipoJornadaId int PRIMARY KEY, DiasSemana int); " +
                    "CREATE TABLE " + ajustes + " (PeriodoId int, EmpleadoId int, DiasSemana int, PRIMARY KEY (PeriodoId, EmpleadoId)); " +
                    "CREATE TABLE " + turnos + " (TurnoId int PRIMARY KEY, Horas decimal(5,2)); " +
                    "INSERT " + empleados + " VALUES (1,'2020-01-01',1); " +
                    "INSERT " + ejercicios + " VALUES (1,2026); INSERT " + periodicidades + " VALUES (1,'04'); " +
                    "INSERT " + periodos + " VALUES (1,'EN_CALCULO',1,1,1,'2026-01-01','2026-01-31','2026-01-31',30,7,1); " +
                    "INSERT " + contratos + " VALUES (1,1,'2020-01-01',NULL,1); " +
                    "INSERT " + reglas + " VALUES (1,5); INSERT " + turnos + " VALUES (1,8)");
                string sqlPeriodo = SqlTemporal(typeof(PreNominaDAL), "ConsultaPeriodoCalculo")
                    .Replace("#Periodos", periodos).Replace("#Ejercicios", ejercicios)
                    .Replace("#Periodicidades", periodicidades).Replace("#PeriodoFestivo", festivos);
                string sqlJornada = SqlTemporal(typeof(PreNominaDAL), "ConsultaJornadaCalculo")
                    .Replace("#Empleados", empleados).Replace("#Contratos", contratos).Replace("#DiasSemana", ajustes)
                    .Replace("dbo.CatReglaTipoJornada", reglas).Replace("dbo.CatTurno", turnos);
                var pre = new PreReciboDTO
                {
                    PeriodoId = 1,
                    EmpleadoId = 1,
                    FechaIngresoCalculo = new DateTime(2020, 1, 1),
                    HorasJornadaCalculo = 8m,
                    DiasSemana = 5,
                    PeriodoCalculo = new PeriodoResumen
                    {
                        PeriodoId = 1, EmpresaId = 1, EjercicioId = 1, Anio = 2026,
                        PeriodicidadPagoId = 1, PeriodicidadClave = "04",
                        FechaInicio = new DateTime(2026, 1, 1), FechaFin = new DateTime(2026, 1, 31),
                        FechaPago = new DateTime(2026, 1, 31), DiasPeriodo = 30m,
                        DiaDescanso = 7, CalculaSeptimoDia = true
                    }
                };
                EjecutarSql(segunda, "SET LOCK_TIMEOUT 500");
                using (SqlTransaction tx = primera.BeginTransaction())
                {
                    DataTable periodo = AccesoDatos.Consultar(primera, tx, sqlPeriodo, AccesoDatos.Parametro("@Periodo", 1));
                    DataTable jornada = AccesoDatos.Consultar(primera, tx, sqlJornada,
                        AccesoDatos.Parametro("@Periodo", 1), AccesoDatos.Parametro("@Empleado", 1));
                    VerificarDatosVigentes("ExigirPeriodoVigente", false, new[] { pre }, periodo.Rows[0]);
                    VerificarDatosVigentes("ExigirJornadaVigente", false, pre, jornada);
                    Action<string> comprobarBloqueo = cambio =>
                    {
                        bool bloqueado = false;
                        using (SqlTransaction otra = segunda.BeginTransaction())
                        {
                            try
                            {
                                using (var comando = new SqlCommand(cambio, segunda, otra)) comando.ExecuteNonQuery();
                            }
                            catch (SqlException ex) when (ex.Number == 1222) { bloqueado = true; }
                            finally { otra.Rollback(); }
                        }
                        if (!bloqueado) throw new Exception("Otra conexión modificó el periodo o la jornada durante la emisión.");
                    };
                    comprobarBloqueo("UPDATE " + periodos + " SET FechaPago='2026-02-01' WHERE PeriodoId=1");
                    comprobarBloqueo("INSERT " + festivos + " VALUES (1,1)");
                    comprobarBloqueo("UPDATE " + turnos + " SET Horas=7 WHERE TurnoId=1");
                    comprobarBloqueo("INSERT " + ajustes + " VALUES (1,1,6)");
                    tx.Commit();
                }
                EjecutarSql(segunda, "UPDATE " + turnos + " SET Horas=7 WHERE TurnoId=1; INSERT " + ajustes + " VALUES (1,1,6)");
                DataTable cambiada = AccesoDatos.Consultar(primera, null, sqlJornada,
                    AccesoDatos.Parametro("@Periodo", 1), AccesoDatos.Parametro("@Empleado", 1));
                VerificarDatosVigentes("ExigirJornadaVigente", true, pre, cambiada);
            }
        }

        private static void IntegracionBloqueoFiscalSql()
        {
            string prefijo = "##NomiMexFiscal_" + Guid.NewGuid().ToString("N");
            string isr = prefijo + "_i";
            string subsidio = prefijo + "_s";
            string imss = prefijo + "_c";
            string umas = prefijo + "_u";
            string salarios = prefijo + "_m";
            string politicas = prefijo + "_p";
            string ejercicios = prefijo + "_e";
            using (SqlConnection primera = AbrirConexionTemporal())
            using (SqlConnection segunda = AbrirConexionTemporal())
            {
                EjecutarSql(primera,
                    "CREATE TABLE " + isr + " (EjercicioId int, Renglon int, LimiteInferior decimal(18,4), LimiteSuperior decimal(18,4), " +
                    "CuotaFija decimal(18,4), TasaExcedente decimal(18,8), PRIMARY KEY (EjercicioId,Renglon)); " +
                    "CREATE TABLE " + subsidio + " (EjercicioId int, HastaIngreso decimal(18,4), MontoSubsidio decimal(18,4), " +
                    "PermiteEntrega bit, PRIMARY KEY (EjercicioId,HastaIngreso)); " +
                    "CREATE TABLE " + imss + " (EjercicioId int, ClaveConcepto varchar(20), PorcentajeObrero decimal(18,8), " +
                    "BaseCalculo varchar(30), PRIMARY KEY (EjercicioId,ClaveConcepto)); " +
                    "CREATE TABLE " + umas + " (UMAId int PRIMARY KEY, ValorDiario decimal(12,4), ValorMensual decimal(12,4), VigenciaDesde date, VigenciaHasta date); " +
                    "CREATE TABLE " + salarios + " (SMId int PRIMARY KEY, Zona varchar(10), ValorDiario decimal(12,4), VigenciaDesde date, VigenciaHasta date); " +
                    "CREATE TABLE " + politicas + " (PoliticaId int PRIMARY KEY, EmpresaId int, Activa bit, FechaInicioVigencia date, FechaFinVigencia date NULL, " +
                    "FactorHoraExtraDoble decimal(5,2), FactorHoraExtraTriple decimal(5,2), LimiteHorasExtraSinGravar decimal(5,2), " +
                    "ExencionHorasExtraUMAsSemanal decimal(10,4), PorcentajePrimaDominical decimal(5,2), ExencionPrimaDominicalUMAs decimal(10,4), " +
                    "FactorDiaFestivoLaborado decimal(5,2), DiasAguinaldo decimal(10,4), PorcentajePrimaVacacional decimal(5,2) DEFAULT 25, DiasPrimaAntiguedad decimal(10,4) DEFAULT 12, FactorTopePrimaAntiguedad decimal(5,2) DEFAULT 2, DiasIndemnizacion3Meses decimal(10,4) DEFAULT 90, DiasIndemnizacion20DiasAnio decimal(10,4) DEFAULT 20); " +
                    "CREATE TABLE " + ejercicios + " (EjercicioId int PRIMARY KEY, JornadaSemanalHoras decimal(5,2)); " +
                    "INSERT " + isr + " VALUES (1,1,0,1000,0,0.01); INSERT " + subsidio + " VALUES (1,1000,50,1); " +
                    "INSERT " + imss + " VALUES (1,'CEV',0.01,'SBC'); INSERT " + ejercicios + " VALUES (1,48); " +
                    "INSERT " + umas + " VALUES (1,113,3437.50,'2026-01-01','2026-01-31'),(2,117.31,3566.22,'2026-02-01','2026-12-31'); " +
                    "INSERT " + salarios + " VALUES (1,'GENERAL',315.04,'2026-01-01','2026-12-31'); " +
                    "INSERT " + politicas + " VALUES (1,1,1,'2026-01-01',NULL,2,3,9,5,25,1,2,15,25,12,2,90,20)");
                Func<string, string> consulta = campo => FuncionPoliticaTemporal(SqlTemporal(typeof(PreNominaDAL), campo)
                    .Replace("dbo.CatTablaISR", isr).Replace("dbo.CatTablaSubsidioEmpleo", subsidio)
                    .Replace("dbo.CatCuotaIMSS", imss).Replace("dbo.CatUMA", umas)
                    .Replace("dbo.CatSalarioMinimo", salarios).Replace("dbo.CatPoliticaEmpresarial", politicas)
                    .Replace("#Ejercicios", ejercicios)
                    .Replace("dbo.fn_ObtenerUMADiariaFecha(@FechaFin)",
                        "(SELECT TOP (1) ValorDiario FROM " + umas +
                        " WHERE CAST(@FechaFin AS date) BETWEEN VigenciaDesde AND VigenciaHasta ORDER BY VigenciaDesde DESC)")
                    .Replace("dbo.fn_ObtenerSMGDiarioFecha(@FechaFin, 'GENERAL')",
                        "(SELECT TOP (1) ValorDiario FROM " + salarios +
                        " WHERE CAST(@FechaFin AS date) BETWEEN VigenciaDesde AND VigenciaHasta AND Zona='GENERAL' ORDER BY VigenciaDesde DESC)"),
                    politicas);
                EjecutarSql(segunda, "SET LOCK_TIMEOUT 500");
                Action<string> comprobarBloqueo = cambio =>
                {
                    bool bloqueado = false;
                    using (SqlTransaction otra = segunda.BeginTransaction())
                    {
                        try
                        {
                            using (var comando = new SqlCommand(cambio, segunda, otra)) comando.ExecuteNonQuery();
                        }
                        catch (SqlException ex) when (ex.Number == 1222) { bloqueado = true; }
                        finally { otra.Rollback(); }
                    }
                    if (!bloqueado) throw new Exception("Otra conexión modificó los valores fiscales durante la emisión.");
                };
                using (SqlTransaction tx = primera.BeginTransaction())
                {
                    if (AccesoDatos.Consultar(primera, tx, consulta("ConsultaISR"), AccesoDatos.Parametro("@Ejercicio", 1)).Rows.Count != 1 ||
                        AccesoDatos.Consultar(primera, tx, consulta("ConsultaSubsidio"), AccesoDatos.Parametro("@Ejercicio", 1)).Rows.Count != 1 ||
                        AccesoDatos.Consultar(primera, tx, consulta("ConsultaCuotasIMSS"), AccesoDatos.Parametro("@Ejercicio", 1)).Rows.Count != 1 ||
                        AccesoDatos.Consultar(primera, tx, consulta("ConsultaJornadaEjercicio"), AccesoDatos.Parametro("@Ejercicio", 1)).Rows.Count != 1)
                        throw new Exception("No se pudieron leer las tablas fiscales.");
                    AccesoDatos.Consultar(primera, tx, consulta("ConsultaBloqueoUMA"),
                        AccesoDatos.Parametro("@FechaFin", new DateTime(2026, 1, 31, 14, 30, 0)),
                        AccesoDatos.Parametro("@FechaPago", new DateTime(2026, 2, 2)));
                    AccesoDatos.Consultar(primera, tx, consulta("ConsultaBloqueoSalarioMinimo"),
                        AccesoDatos.Parametro("@FechaFin", new DateTime(2026, 1, 31, 14, 30, 0)));
                    AccesoDatos.Consultar(primera, tx, consulta("ConsultaBloqueoPoliticas"),
                        AccesoDatos.Parametro("@Empresa", 1));
                    DataTable valores = AccesoDatos.Consultar(primera, tx, consulta("ConsultaValoresVigentes"),
                        AccesoDatos.Parametro("@FechaFin", new DateTime(2026, 1, 31, 14, 30, 0)),
                        AccesoDatos.Parametro("@FechaPago", new DateTime(2026, 2, 2)));
                    Igual(113m, Convert.ToDecimal(valores.Rows[0]["UMA"]), "UMA diaria por fecha de cierre");
                    Igual(3566.22m, Convert.ToDecimal(valores.Rows[0]["UMAMensual"]), "UMA mensual por fecha de pago");
                    Igual(315.04m, Convert.ToDecimal(valores.Rows[0]["SMG"]), "salario mínimo por fecha de cierre");
                    if (AccesoDatos.Consultar(primera, tx, consulta("ConsultaPolitica"),
                        AccesoDatos.Parametro("@Empresa", 1), AccesoDatos.Parametro("@Fecha", new DateTime(2026, 1, 31))).Rows.Count != 1)
                        throw new Exception("No se encontró la política fiscal de prueba.");
                    comprobarBloqueo("UPDATE " + isr + " SET CuotaFija=1 WHERE EjercicioId=1");
                    comprobarBloqueo("INSERT " + subsidio + " VALUES (1,2000,40,1)");
                    comprobarBloqueo("UPDATE " + imss + " SET PorcentajeObrero=0.02 WHERE EjercicioId=1");
                    comprobarBloqueo("UPDATE " + umas + " SET ValorDiario=115 WHERE UMAId=1");
                    comprobarBloqueo("UPDATE " + umas + " SET ValorMensual=3600 WHERE UMAId=2");
                    comprobarBloqueo("INSERT " + umas + " VALUES (3,120,3600,'2026-01-15','2026-01-31')");
                    comprobarBloqueo("UPDATE " + salarios + " SET ValorDiario=320 WHERE SMId=1");
                    comprobarBloqueo("INSERT " + salarios + " VALUES (2,'GENERAL',320,'2026-01-15','2026-12-31')");
                    comprobarBloqueo("UPDATE " + ejercicios + " SET JornadaSemanalHoras=46 WHERE EjercicioId=1");
                    comprobarBloqueo("UPDATE " + politicas + " SET DiasAguinaldo=20 WHERE PoliticaId=1");
                    comprobarBloqueo("INSERT " + politicas + " VALUES (2,1,1,'2026-01-15',NULL,2,3,9,5,25,1,2,20,25,12,2,90,20)");
                    tx.Commit();
                }
                using (SqlTransaction tx = primera.BeginTransaction())
                {
                    DateTime futuro = new DateTime(2027, 1, 31, 14, 30, 0);
                    if (AccesoDatos.Consultar(primera, tx, consulta("ConsultaBloqueoUMA"),
                        AccesoDatos.Parametro("@FechaFin", futuro), AccesoDatos.Parametro("@FechaPago", futuro)).Rows.Count != 0 ||
                        AccesoDatos.Consultar(primera, tx, consulta("ConsultaBloqueoSalarioMinimo"),
                        AccesoDatos.Parametro("@FechaFin", futuro)).Rows.Count != 0 ||
                        AccesoDatos.Consultar(primera, tx, consulta("ConsultaBloqueoPoliticas"),
                        AccesoDatos.Parametro("@Empresa", 2)).Rows.Count != 0)
                        throw new Exception("Los intervalos fiscales de prueba no están vacíos.");
                    comprobarBloqueo("INSERT " + umas + " VALUES (3,125,3800,'2027-01-01','2027-12-31')");
                    comprobarBloqueo("INSERT " + salarios + " VALUES (2,'GENERAL',330,'2027-01-01','2027-12-31')");
                    comprobarBloqueo("INSERT " + politicas + " VALUES (3,2,1,'2027-01-01',NULL,2,3,9,5,25,1,2,15,25,12,2,90,20)");
                    tx.Commit();
                }
                EjecutarSql(segunda, "UPDATE " + umas + " SET ValorMensual=3600 WHERE UMAId=2; " +
                    "INSERT " + politicas + " VALUES (2,1,1,'2026-01-15',NULL,2,3,9,5,25,1,2,20,25,12,2,90,20); " +
                    "INSERT " + umas + " VALUES (3,125,3800,'2027-01-01','2027-12-31'); " +
                    "INSERT " + salarios + " VALUES (2,'GENERAL',330,'2027-01-01','2027-12-31'); " +
                    "INSERT " + politicas + " VALUES (3,2,1,'2027-01-01',NULL,2,3,9,5,25,1,2,15,25,12,2,90,20)");
                DataTable cambiado = AccesoDatos.Consultar(primera, null, consulta("ConsultaValoresVigentes"),
                    AccesoDatos.Parametro("@FechaFin", new DateTime(2026, 1, 31)),
                    AccesoDatos.Parametro("@FechaPago", new DateTime(2026, 2, 2)));
                Igual(3600m, Convert.ToDecimal(cambiado.Rows[0]["UMAMensual"]), "UMA posterior al bloqueo");
                DataTable nuevaPolitica = AccesoDatos.Consultar(primera, null, consulta("ConsultaPolitica"),
                    AccesoDatos.Parametro("@Empresa", 1), AccesoDatos.Parametro("@Fecha", new DateTime(2026, 1, 31)));
                Igual(20m, Convert.ToDecimal(nuevaPolitica.Rows[0]["DiasAguinaldo"]), "política posterior al bloqueo");
            }
        }

        private static void IntegracionCierreCompletoSql()
        {
            Type tipo = typeof(PreNominaDAL).Assembly.GetType("NomiMex.Datos.CreditoCierreDAL", true);
            string instalacion = File.ReadAllText(RutaScript("NomiMex_Instalacion.sql"));
            string procedimiento = Entre(instalacion, "CREATE OR ALTER PROCEDURE dbo.sp_CerrarPeriodo", "\nGO");
            int inicio = procedimiento.IndexOf("\nAS", StringComparison.Ordinal);
            if (inicio < 0) throw new Exception("No se encontró el cuerpo de sp_CerrarPeriodo.");
            string cuerpo = SqlTemporal(procedimiento.Substring(inicio + 3));

            using (SqlConnection cn = AbrirConexionTemporal())
            {
                EjecutarSql(cn,
                    "CREATE TABLE #Periodos (PeriodoId int, EmpresaId int, FechaInicio date, FechaFin date, FechaPago date, Estatus nvarchar(20)); " +
                    "CREATE TABLE #Empleados (EmpleadoId int, EmpresaId int, NumeroEmpleado nvarchar(15)); " +
                    "CREATE TABLE #Recibos (ReciboId int, PeriodoId int, EmpleadoId int, Estatus nvarchar(20), " +
                    "TotalGravado decimal(18,4), TotalExento decimal(18,4), SnapshotSBC decimal(18,4), SnapshotDiasPagados decimal(10,4), " +
                    "TotalPercepciones decimal(18,2), TotalDeducciones decimal(18,2)); " +
                    "CREATE TABLE #Detalles (ReciboId int, TipoConcepto char(1), ClaveConceptoSAT nvarchar(20), " +
                    "ImporteGravado decimal(18,2), ImporteExento decimal(18,2), EsIncidencia bit); " +
                    "CREATE TABLE #Infonavit (CreditoId int, EmpleadoId int, SaldoPendiente decimal(18,4), " +
                    "FechaInicio date, FechaFin date NULL, Activo bit, Estatus nvarchar(20)); " +
                    "CREATE TABLE #Fonacot (CreditoFONACOTId int, EmpleadoId int, SaldoActual decimal(18,2), " +
                    "DescuentoPeriodo decimal(18,2), FechaInicio date, Activo bit); " +
                    "CREATE TABLE #Prestamos (PrestamoId int, EmpleadoId int, SaldoRestante decimal(18,2), DescuentoPorPeriodo decimal(18,2), Estatus nvarchar(20), FechaAlta datetime); " +
                    "CREATE TABLE #Amortizaciones (PeriodoId int, EmpleadoId int, TipoCredito nvarchar(20), ReferenciaId int, " +
                    "SaldoAnterior decimal(18,4), MontoDescontado decimal(18,4), SaldoNuevo decimal(18,4)); " +
                    "CREATE TABLE #Ejercicios (EjercicioId int, Anio int); " +
                    "CREATE TABLE #Acumulados (EmpleadoId int, EjercicioId int, Mes int, BaseGravadaISR decimal(18,4), " +
                    "BaseExentaISR decimal(18,4), BaseIMSS decimal(18,4), SubsidioEntregado decimal(18,4), ISRRetenido decimal(18,4), " +
                    "TotalPercepciones decimal(18,4), TotalDeducciones decimal(18,4), CuotaObrera decimal(18,4)); " +
                    "CREATE TABLE #CFDI (EmpresaId int, ReciboId int, SyncNubeEstatus nvarchar(20), EstadoCFDI int); " +
                    "CREATE TABLE #Logs (PeriodoId int, Tipo nvarchar(30), Mensaje nvarchar(max)); " +
                    "INSERT #Periodos VALUES(1,1,'2026-01-01','2026-01-15','2026-01-15','AUTORIZADO'); " +
                    "INSERT #Ejercicios VALUES(2026,2026); INSERT #Empleados VALUES(1,1,'E1'); " +
                    "INSERT #Recibos VALUES(1,1,1,'AUTORIZADO',1000,200,400,15,1200,300); " +
                    "INSERT #Detalles VALUES(1,'D','010',100,0,0),(1,'D','011',130,0,0),(1,'D','012',70,0,0); " +
                    "INSERT #Infonavit VALUES(1,1,1000,'2025-01-01',NULL,1,'ACTIVO'); " +
                    "INSERT #Fonacot VALUES(1,1,130,130,'2025-01-01',1); " +
                    "INSERT #Prestamos VALUES(1,1,70,70,'ACTIVO','2025-01-01')");

                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    DataTable recibos = AccesoDatos.Consultar(cn, tx, SqlTemporal(tipo, "ConsultaAmortizaciones"),
                        AccesoDatos.Parametro("@Periodo", 1));
                    ValidarAmortizaciones(recibos);
                    AccesoDatos.EjecutarComando(cn, tx, cuerpo, AccesoDatos.Parametro("@PeriodoId", 1));
                    AccesoDatos.EjecutarComando(cn, tx, SqlTemporal(tipo, "ActualizarSaldoInfonavit"),
                        AccesoDatos.Parametro("@Periodo", 1));
                    Igual(3m, Convert.ToDecimal(AccesoDatos.Escalar(cn, tx, "SELECT COUNT(*) FROM #Amortizaciones")), "amortizaciones");
                    Igual(900m, Convert.ToDecimal(AccesoDatos.Escalar(cn, tx, "SELECT SaldoPendiente FROM #Infonavit")), "saldo INFONAVIT");
                    Igual(0m, Convert.ToDecimal(AccesoDatos.Escalar(cn, tx, "SELECT SaldoActual FROM #Fonacot")), "saldo FONACOT");
                    Igual(0m, Convert.ToDecimal(AccesoDatos.Escalar(cn, tx, "SELECT SaldoRestante FROM #Prestamos")), "saldo préstamo");
                    Igual(6000m, Convert.ToDecimal(AccesoDatos.Escalar(cn, tx, "SELECT BaseIMSS FROM #Acumulados")), "acumulado IMSS");
                    if (!Equals(AccesoDatos.Escalar(cn, tx, "SELECT Estatus FROM #Periodos"), "CERRADO") ||
                        !Equals(AccesoDatos.Escalar(cn, tx, "SELECT Estatus FROM #Prestamos"), "LIQUIDADO") ||
                        !Equals(AccesoDatos.Escalar(cn, tx, "SELECT SyncNubeEstatus FROM #CFDI"), "PENDIENTE") ||
                        Convert.ToInt32(AccesoDatos.Escalar(cn, tx, "SELECT Activo FROM #Fonacot")) != 0)
                        throw new Exception("El cierre no actualizó los estados previstos sin timbrar.");
                    tx.Rollback();
                }
                ExigirSql(cn, "SELECT COUNT(*) FROM #Periodos WHERE Estatus='AUTORIZADO'");
                ExigirSql(cn, "SELECT COUNT(*) FROM #Infonavit WHERE SaldoPendiente=1000");
                ExigirSql(cn, "SELECT CASE WHEN COUNT(*)=0 THEN 1 ELSE 0 END FROM #Amortizaciones");
                ExigirSql(cn, "SELECT CASE WHEN COUNT(*)=0 THEN 1 ELSE 0 END FROM #Acumulados");
                ExigirSql(cn, "SELECT CASE WHEN COUNT(*)=0 THEN 1 ELSE 0 END FROM #CFDI");
                EjecutarSql(cn, "UPDATE #Detalles SET ImporteGravado=129 WHERE ClaveConceptoSAT='011'");
                bool rechazo = false;
                try { AccesoDatos.EjecutarComando(cn, null, cuerpo, AccesoDatos.Parametro("@PeriodoId", 1)); }
                catch (ExcepcionDatos ex) when (ex.EsMensajeDeNegocio && ex.Message.IndexOf("FONACOT", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    rechazo = true;
                }
                if (!rechazo) throw new Exception("El cierre aceptó un descuento FONACOT inconsistente.");
                ExigirSql(cn, "SELECT COUNT(*) FROM #Periodos WHERE Estatus='AUTORIZADO'");
                ExigirSql(cn, "SELECT COUNT(*) FROM #Prestamos WHERE SaldoRestante=70 AND Estatus='ACTIVO'");
                ExigirSql(cn, "SELECT COUNT(*) FROM #Fonacot WHERE SaldoActual=130 AND Activo=1");
                ExigirSql(cn, "SELECT CASE WHEN COUNT(*)=0 THEN 1 ELSE 0 END FROM #Amortizaciones");
                ExigirSql(cn, "SELECT CASE WHEN COUNT(*)=0 THEN 1 ELSE 0 END FROM #Acumulados");
                ExigirSql(cn, "SELECT CASE WHEN COUNT(*)=0 THEN 1 ELSE 0 END FROM #CFDI");
            }
        }

        private static void IntegracionFaltasAguinaldoSql()
        {
            using (SqlConnection cn = AbrirConexionTemporal())
            {
                EjecutarSql(cn,
                    "CREATE TABLE #Periodos (PeriodoId int, FechaInicio date, FechaFin date); " +
                    "CREATE TABLE #Conceptos (ConceptoId int, ClaveSAT nvarchar(20), TipoConcepto char(1), FormaCalculo nvarchar(20)); " +
                    "CREATE TABLE #Incidencias (IdEmpleado int, IdPeriodo int, IdConceptoSAT int, CantidadOValor decimal(18,4), FechaIncidencia date NULL, Estatus nvarchar(20)); " +
                    "INSERT #Periodos VALUES(1,'2026-01-01','2026-12-31'),(2,'2026-01-01','2026-01-31'); " +
                    "INSERT #Conceptos VALUES(1,'020','I','DIAS'),(2,'006','I','DIAS'),(3,'020','P','DIAS'),(4,'FALTA','I','DIAS'); " +
                    "INSERT #Incidencias VALUES(1,1,1,9,'2026-02-28','ACTIVA'),(1,1,1,0.5,'2026-03-01','ACTIVA')," +
                    "(1,1,4,1.25,'2026-08-31','APLICADA'),(1,1,1,9,'2026-09-01','ACTIVA')," +
                    "(1,1,2,9,'2026-04-01','ACTIVA'),(1,1,3,9,'2026-04-01','ACTIVA')," +
                    "(1,1,1,9,'2026-04-01','CANCELADA'),(2,1,1,9,'2026-04-01','ACTIVA')," +
                    "(1,2,1,9,NULL,'ACTIVA')");

                Func<int, DataTable> consultar = empleado => AccesoDatos.Consultar(cn, null,
                    SqlTemporal(typeof(PrestacionesDAL), "ConsultaFaltasAguinaldo"),
                    AccesoDatos.Parametro("@Emp", empleado),
                    AccesoDatos.Parametro("@Inicio", new DateTime(2026, 3, 1)),
                    AccesoDatos.Parametro("@Corte", new DateTime(2026, 8, 31)));
                MethodInfo leer = typeof(PrestacionesDAL).GetMethod("LeerFaltasAguinaldo", BindingFlags.Static | BindingFlags.NonPublic);
                Igual(1.75m, (decimal)leer.Invoke(null, new object[] { consultar(1) }), "faltas en intervalo");
                Igual(0m, (decimal)leer.Invoke(null, new object[] { consultar(3) }), "sin faltas");

                EjecutarSql(cn, "INSERT #Incidencias VALUES(1,1,1,1,NULL,'ACTIVA')");
                try
                {
                    leer.Invoke(null, new object[] { consultar(1) });
                    throw new Exception("Se aceptó una falta sin fecha dentro del intervalo.");
                }

                catch (TargetInvocationException ex) when (ex.InnerException is ExcepcionDatos)
                {
                    var error = (ExcepcionDatos)ex.InnerException;
                    if (!error.EsMensajeDeNegocio || error.Message.IndexOf("sin fecha", StringComparison.OrdinalIgnoreCase) < 0)
                        throw;
                }
            }
        }

        private static void IntegracionPoliticaAguinaldoSql()
        {
            using (SqlConnection cn = AbrirConexionTemporal())
            {
                EjecutarSql(cn,
                    "CREATE TABLE #Politicas (PoliticaId int, EmpresaId int, Activa bit, FechaInicioVigencia date, FechaFinVigencia date NULL, " +
                    "DiasAguinaldo decimal(10,4), FactorHoraExtraDoble decimal(5,2) DEFAULT 2, FactorHoraExtraTriple decimal(5,2) DEFAULT 3, " +
                    "LimiteHorasExtraSinGravar decimal(5,2) DEFAULT 9, ExencionHorasExtraUMAsSemanal decimal(10,4) DEFAULT 5, " +
                    "PorcentajePrimaDominical decimal(5,2) DEFAULT 25, ExencionPrimaDominicalUMAs decimal(10,4) DEFAULT 1, " +
                    "FactorDiaFestivoLaborado decimal(5,2) DEFAULT 2, PorcentajePrimaVacacional decimal(5,2) DEFAULT 25, DiasPrimaAntiguedad decimal(10,4) DEFAULT 12, FactorTopePrimaAntiguedad decimal(5,2) DEFAULT 2, DiasIndemnizacion3Meses decimal(10,4) DEFAULT 90, DiasIndemnizacion20DiasAnio decimal(10,4) DEFAULT 20); " +
                    "INSERT #Politicas (PoliticaId,EmpresaId,Activa,FechaInicioVigencia,FechaFinVigencia,DiasAguinaldo) VALUES " +
                    "(1,1,1,'2026-01-01','2026-06-30',15),(2,1,1,'2026-07-01',NULL,20)," +
                    "(3,1,0,'2026-09-01',NULL,50),(4,2,1,'2026-01-01',NULL,30)");

                string sql = FuncionPoliticaTemporal(SqlTemporal(typeof(PreNominaDAL), "ConsultaPolitica")
                    .Replace("dbo.CatPoliticaEmpresarial", "#Politicas"), "#Politicas");
                Func<int, DateTime, ParametrosCalculoNomina> cargar = (empresa, fecha) =>
                {
                    var parametros = Parametros();
                    DataTable filas = AccesoDatos.Consultar(cn, null, sql,
                        AccesoDatos.Parametro("@Empresa", empresa), AccesoDatos.Parametro("@Fecha", fecha));
                    InvocarEstatico(typeof(PreNominaDAL), "AplicarPolitica", parametros, filas);
                    return parametros;
                };

                ParametrosCalculoNomina anterior = cargar(1, new DateTime(2026, 6, 30));
                ParametrosCalculoNomina actual = cargar(1, new DateTime(2026, 12, 31));
                Igual(15m, anterior.DiasAguinaldoPolitica.Value, "política anterior");
                Igual(20m, actual.DiasAguinaldoPolitica.Value, "política posterior");
                Igual(30m, cargar(2, new DateTime(2026, 12, 31)).DiasAguinaldoPolitica.Value, "política de otra empresa");
                Igual(7500m, CalcularAguinaldoEnMemoria(anterior).AguinaldoBruto, "aguinaldo con política anterior");
                Igual(10000m, CalcularAguinaldoEnMemoria(actual).AguinaldoBruto, "aguinaldo con política posterior");

                ParametrosCalculoNomina sinPolitica = cargar(1, new DateTime(2025, 12, 31));
                ExigeError(() => InvocarEstatico(typeof(PrestacionesBLL), "ExigirBaseAguinaldo",
                    2026, null, sinPolitica), "política empresarial vigente");
            }
        }

        private static void IntegracionProteccionPrestacionesSql()
        {
            using (SqlConnection cn = AbrirConexionTemporal())
            {
                EjecutarSql(cn,
                    "CREATE TABLE #Periodos (PeriodoId int, EjercicioId int); " +
                    "CREATE TABLE #Conceptos (ConceptoId int, ClaveSAT nvarchar(20), TipoConcepto char(1)); " +
                    "CREATE TABLE #Incidencias (IdIncidencia int, IdPeriodo int, IdEmpleado int, IdConceptoSAT int, Observaciones nvarchar(300)); " +
                    "CREATE TABLE #Vacaciones (IncidenciaId int); CREATE TABLE #Aguinaldos (EmpleadoId int, EjercicioId int); " +
                    "INSERT #Periodos VALUES(1,2026); INSERT #Conceptos VALUES(1,'021','P'),(2,'002','P'); " +
                    "INSERT #Incidencias VALUES(1,1,1,1,NULL),(2,1,1,1,N'Vacaciones del 01/01/2026 al 02/01/2026')," +
                    "(3,1,1,1,N'Prima manual'),(4,1,1,2,N'Aguinaldo'),(5,1,2,2,N'Aguinaldo'); " +
                    "INSERT #Vacaciones VALUES(1); INSERT #Aguinaldos VALUES(1,2026)");
                Func<int, int, object> consultar = (id, empleado) => AccesoDatos.Escalar(cn, null,
                    SqlTemporal(typeof(ConceptoIncidenciaDAL), "ConsultaPrestacionRelacionada"),
                    AccesoDatos.Parametro("@Id", id), AccesoDatos.Parametro("@Periodo", 1),
                    AccesoDatos.Parametro("@Empleado", empleado));
                if (!Equals(consultar(1, 1), "VACACIONES") || !Equals(consultar(2, 1), "VACACIONES") ||
                    consultar(3, 1) != null || !Equals(consultar(4, 1), "AGUINALDO") ||
                    consultar(5, 2) != null || consultar(2, 2) != null)
                    throw new Exception("La protección no identificó correctamente los goces y aguinaldos vinculados.");
            }
        }

        private static void GuardarCuentaEnPrueba(SqlConnection cn, int empleado, int banco, string formaPago, string clabe)
        {
            AccesoDatos.EjecutarComando(cn, null, SqlTemporal(typeof(EmpleadoDAL), "GuardarCuentaSql"),
                AccesoDatos.Parametro("@Id", empleado), AccesoDatos.ParametroEntero("@Banco", banco),
                AccesoDatos.Parametro("@FormaPago", formaPago), AccesoDatos.Parametro("@CLABE", clabe));
        }

        private static void IntegracionCuentaContratoSql()
        {
            using (SqlConnection cn = AbrirConexionTemporal())
            {
                EjecutarSql(cn,
                    "CREATE TABLE #Cuentas (BancoCuentaId int IDENTITY, EmpleadoId int, BancoId int NULL, ClaveFormaPago nvarchar(3) NULL, CLABE nvarchar(18), Activa bit); " +
                    "CREATE TABLE #Contratos (EmpleadoId int, FechaInicio date, FechaFin date NULL, Activo bit); " +
                    "INSERT #Cuentas (EmpleadoId,BancoId,ClaveFormaPago,CLABE,Activa) VALUES " +
                    "(10,1,'03','111111111111111111',1),(10,2,'04','222222222222222222',0),(20,1,'03','333333333333333333',1); " +
                    "INSERT #Contratos VALUES (10,'2025-01-01',NULL,1),(10,'2023-01-01','2024-01-01',0)," +
                    "(11,DATEADD(DAY,10,CAST(GETDATE() AS date)),NULL,1),(20,'2025-01-01',NULL,1)");

                GuardarCuentaEnPrueba(cn, 10, 3, "03", "444444444444444444");
                ExigirSql(cn, "SELECT COUNT(*) FROM #Cuentas WHERE EmpleadoId=10 AND Activa=1 AND BancoId=3 AND CLABE='444444444444444444'");
                ExigirSql(cn, "SELECT COUNT(*) FROM #Cuentas WHERE EmpleadoId=10 AND Activa=0 AND BancoId=2 AND CLABE='222222222222222222'");

                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    AccesoDatos.EjecutarComando(cn, tx, SqlTemporal(typeof(EmpleadoDAL), "DesactivarCuentaSql"), AccesoDatos.Parametro("@Id", 10));
                    AccesoDatos.EjecutarComando(cn, tx, SqlTemporal(typeof(EmpleadoDAL), "CerrarContratoVigenteSql"), AccesoDatos.Parametro("@Id", 10));
                    tx.Rollback();
                }
                ExigirSql(cn, "SELECT COUNT(*) FROM #Cuentas WHERE EmpleadoId=10 AND Activa=1");
                ExigirSql(cn, "SELECT COUNT(*) FROM #Contratos WHERE EmpleadoId=10 AND Activo=1");

                AccesoDatos.EjecutarComando(cn, null, SqlTemporal(typeof(EmpleadoDAL), "DesactivarCuentaSql"), AccesoDatos.Parametro("@Id", 10));
                GuardarCuentaEnPrueba(cn, 10, 4, "03", "555555555555555555");
                ExigirSql(cn, "SELECT COUNT(*) FROM #Cuentas WHERE EmpleadoId=10 AND Activa=1 AND BancoId=4");
                ExigirSql(cn, "SELECT CASE WHEN COUNT(*)=2 THEN 1 ELSE 0 END FROM #Cuentas WHERE EmpleadoId=10 AND Activa=0");
                ExigirSql(cn, "SELECT COUNT(*) FROM #Cuentas WHERE EmpleadoId=20 AND Activa=1 AND BancoId=1");
                foreach (int empleado in new[] { 10, 11 })
                    AccesoDatos.EjecutarComando(cn, null, SqlTemporal(typeof(EmpleadoDAL), "CerrarContratoVigenteSql"),
                        AccesoDatos.Parametro("@Id", empleado));
                ExigirSql(cn, "SELECT COUNT(*) FROM #Contratos WHERE EmpleadoId=10 AND Activo=0 AND FechaFin=CAST(GETDATE() AS date)");
                ExigirSql(cn, "SELECT COUNT(*) FROM #Contratos WHERE EmpleadoId=10 AND FechaFin='2024-01-01' AND Activo=0");
                ExigirSql(cn, "SELECT COUNT(*) FROM #Contratos WHERE EmpleadoId=11 AND Activo=0 AND FechaFin=FechaInicio");
                ExigirSql(cn, "SELECT COUNT(*) FROM #Contratos WHERE EmpleadoId=20 AND Activo=1 AND FechaFin IS NULL");
            }
        }

        private static void IntegracionBloqueoPeriodoSql()
        {
            string tabla = "##NomiMexPeriodo_" + Guid.NewGuid().ToString("N");
            using (SqlConnection primera = AbrirConexionTemporal())
            using (SqlConnection segunda = AbrirConexionTemporal())
            {
                EjecutarSql(primera, "CREATE TABLE " + tabla + " (PeriodoId int PRIMARY KEY, EmpresaId int, Estatus nvarchar(20)); " +
                    "INSERT " + tabla + " VALUES (1,1,'PRENOMINA')");
                using (SqlTransaction tx = primera.BeginTransaction())
                {
                    string consulta = SqlTemporal(typeof(ConceptoIncidenciaDAL), "ConsultaPeriodoAbierto").Replace("#Periodos", tabla);
                    object estatus = AccesoDatos.Escalar(primera, tx, consulta,
                        AccesoDatos.Parametro("@Periodo", 1), AccesoDatos.Parametro("@Empresa", 1));
                    if (!Equals(estatus, "PRENOMINA")) throw new Exception("No se bloqueó el periodo esperado.");
                    bool bloqueado = false;
                    try
                    {
                        EjecutarSql(segunda, "SET LOCK_TIMEOUT 500; UPDATE " + tabla + " SET Estatus='CALCULADO' WHERE PeriodoId=1");
                    }
                    catch (SqlException ex) when (ex.Number == 1222)
                    {
                        bloqueado = true;
                    }
                    if (!bloqueado) throw new Exception("Otra conexión modificó el periodo durante la captura.");
                    tx.Commit();
                }
                if (AccesoDatos.EjecutarComando(segunda, null, "UPDATE " + tabla + " SET Estatus='CALCULADO' WHERE PeriodoId=1") != 1)
                    throw new Exception("El bloqueo no se liberó al confirmar.");
                using (SqlTransaction tx = primera.BeginTransaction())
                {
                    string consulta = SqlTemporal(typeof(PrestacionesDAL), "ConsultaBloqueoPeriodo").Replace("#Periodos", tabla);
                    if (AccesoDatos.Escalar(primera, tx, consulta, AccesoDatos.Parametro("@Periodo", 1)) == null)
                        throw new Exception("Vacaciones no bloqueó el periodo.");
                    bool bloqueado = false;
                    try { EjecutarSql(segunda, "SET LOCK_TIMEOUT 500; UPDATE " + tabla + " SET Estatus='CERRADO' WHERE PeriodoId=1"); }
                    catch (SqlException ex) when (ex.Number == 1222) { bloqueado = true; }
                    if (!bloqueado) throw new Exception("El periodo pudo cerrarse durante el registro de vacaciones.");
                    tx.Commit();
                }
            }
            using (SqlConnection verificar = AbrirConexionTemporal())
            {
                object existe = AccesoDatos.Escalar(verificar, null, "SELECT OBJECT_ID(@Nombre)",
                    AccesoDatos.Parametro("@Nombre", "tempdb.." + tabla));
                if (existe != null) throw new Exception("La tabla temporal global no se liberó al cerrar las conexiones.");
            }
        }

        private static void CuotaIMSS()
        {
            PeriodoResumen periodo = Periodo(new DateTime(2026, 2, 28));
            ParametrosCalculoNomina par = Parametros();
            Igual(213.75m, Importe(Calcular(periodo, par, 300m).Deducciones, "D", "001"), "cuota sin excedente");
            Igual(290.77m, Importe(Calcular(periodo, par, 400m).Deducciones, "D", "001"), "cuota con excedente");
            Igual(0m, Importe(Calcular(periodo, par, 400m, new HashSet<string> { "D|001" }).Deducciones, "D", "001"),
                "cuota excluida");
        }

        private static void DatosFiscalesIncompletos()
        {
            DateTime fecha = new DateTime(2026, 2, 28);
            ParametrosCalculoNomina par = Parametros();
            CalculadoraPreRecibo.ExigirDatosFiscales(par, 2026, fecha);

            par.TablaISR.RemoveAt(3);
            ExigeError(() => CalculadoraPreRecibo.ExigirDatosFiscales(par, 2026, fecha), "ISR");
            par = Parametros();
            par.TablaSubsidio.RemoveAt(par.TablaSubsidio.Count - 1);
            ExigeError(() => CalculadoraPreRecibo.ExigirDatosFiscales(par, 2026, fecha), "subsidio");
            par = Parametros();
            par.CuotasIMSS.RemoveAll(c => c.ClaveConcepto == "EM_EXC");
            ExigeError(() => CalculadoraPreRecibo.ExigirDatosFiscales(par, 2026, fecha), "IMSS");
            par = Parametros();
            par.CuotasIMSS.Single(c => c.ClaveConcepto == "EM_EXC").BaseCalculo = "DESCONOCIDA";
            ExigeError(() => CalculadoraPreRecibo.ExigirDatosFiscales(par, 2026, fecha), "IMSS");
            par = Parametros();
            par.UMAMensual = 0m;
            ExigeError(() => CalculadoraPreRecibo.ExigirDatosFiscales(par, 2026, fecha), "UMA");
            par = Parametros();
            par.SalarioMinimoGeneral = 0m;
            ExigeError(() => CalculadoraPreRecibo.ExigirDatosFiscales(par, 2026, fecha), "salario mínimo");

            par = Parametros();
            par.TablaISR.Clear();
            par.TablaSubsidio.Clear();
            par.CuotasIMSS.Clear();
            par.SalarioMinimoGeneral = 0m;
            PeriodoResumen sinDatos2027 = Periodo(new DateTime(2027, 1, 31));
            ExigeError(() => Calcular(sinDatos2027, par, 300m), "2027");
        }

        private static void FechaPago()
        {
            PeriodoResumen periodo = Periodo(new DateTime(2026, 12, 31));
            periodo.FechaPago = DateTime.MinValue;
            ExigeError(() => Calcular(periodo, Parametros(), 300m), "fecha de pago");
            periodo.FechaPago = new DateTime(2027, 1, 1);
            ExigeError(() => Calcular(periodo, Parametros(), 300m), "ejercicio distinto");

            periodo = Periodo(new DateTime(2026, 1, 30));
            periodo.FechaPago = new DateTime(2026, 2, 1);
            ParametrosCalculoNomina par = Parametros();
            par.UMAMensual = 0m;
            ExigeError(() => Calcular(periodo, par, 300m), "01/02/2026");
        }

        private static void Contrasenas()
        {
            ConSesion(RolesSistema.SuperAdmin, () =>
            {
                var bll = new UsuarioBLL();
                var usuario = new CatUsuario
                {
                    NombreUsuario = "prueba", NombreMostrar = "Prueba", Email = "prueba@example.test", Activo = true
                };
                var roles = new List<string> { RolesSistema.Consulta };
                ExigeError(() => bll.Guardar(usuario, "1234567890", "1234567890", roles), "mayúscula");
                usuario.UsuarioId = 2;
                ExigeError(() => bll.Guardar(usuario, "1234567890", "1234567890", roles), "mayúscula");
                ExigeError(() => bll.Guardar(usuario, "Contrasena1", "diferente", roles), "confirmación");
                string demasiadoLarga = "Ab1" + new string('a', 254);
                ExigeError(() => bll.Guardar(usuario, demasiadoLarga, demasiadoLarga, roles), "256");
            });
        }

        private static void Respaldo()
        {
            var bll = new ConfiguracionBLL();
            ExigeError(() => bll.CrearRespaldo(null), "permiso");
            ConSesion(RolesSistema.SuperAdmin, () =>
            {
                var config = new AppConfiguracion
                {
                    ServidorBaseDatos = "servidor-prueba",
                    NombreBaseDatos = "base_prueba",
                    Autenticacion = TipoAutenticacion.Windows
                };
                ExigeError(() => bll.CrearRespaldo(config), "Ruta de respaldos");
            });
        }

        private static void VentanaPrincipalRespetaBarraTareas()
        {
            using (var principal = new FrmPrincipal())
            {
                // Sin MaximizeBox Windows maximiza a pantalla completa y la barra de tareas tapa los botones inferiores.
                if (!principal.MaximizeBox) throw new Exception("FrmPrincipal debe conservar MaximizeBox para maximizar al área de trabajo.");
                if (principal.WindowState != FormWindowState.Maximized) throw new Exception("FrmPrincipal debe abrir maximizada.");
            }
        }

        private static void MenuLateralPorSecciones()
        {
            using (var principal = new FrmPrincipal())
            {
                BindingFlags campos = BindingFlags.Instance | BindingFlags.NonPublic;
                Func<string, Control> control = nombre => (Control)typeof(FrmPrincipal).GetField(nombre, campos).GetValue(principal);
                MethodInfo estado = typeof(Control).GetMethod("GetState", campos, null, new[] { typeof(int) }, null);
                Func<string, bool> visible = nombre => (bool)estado.Invoke(control(nombre), new object[] { 0x2 });
                Action<string> permitir = nombre => typeof(FrmPrincipal).GetMethod("Permitir", campos)
                    .Invoke(principal, new object[] { control(nombre), true });
                MethodInfo aplicar = typeof(FrmPrincipal).GetMethod("AplicarMenu", campos);
                var secciones = (System.Collections.IDictionary)typeof(FrmPrincipal).GetField("_secciones", campos).GetValue(principal);

                foreach (Control boton in control("pnlNav").Controls)
                {
                    if (!(boton is Button) || boton.Name == "btnNomina" || secciones.Contains(boton)) continue;
                    int veces = 0;
                    foreach (Button[] opciones in secciones.Values) veces += Array.IndexOf(opciones, boton) >= 0 ? 1 : 0;
                    if (veces != 1) throw new Exception(boton.Name + " debe pertenecer a exactamente una sección del menú.");
                }

                permitir("btnPeriodos");
                permitir("btnEmpleados");
                aplicar.Invoke(principal, null);
                if (!visible("btnPeriodos") || visible("btnEmpleados")) throw new Exception("La sección Nómina debe iniciar abierta y las demás plegadas.");
                if (visible("btnSeccionImss") || !visible("btnSeccionCatalogos")) throw new Exception("Las secciones sin opciones permitidas deben ocultarse.");
                if (visible("btnDispersion")) throw new Exception("Una opción sin permiso no debe mostrarse.");

                typeof(FrmPrincipal).GetMethod("btnSeccion_Click", campos).Invoke(principal, new object[] { control("btnSeccionCatalogos"), EventArgs.Empty });
                if (!visible("btnEmpleados") || visible("btnPeriodos")) throw new Exception("Abrir una sección debe plegar la anterior.");

                typeof(FrmPrincipal).GetMethod("MarcarBotonActivo", campos).Invoke(principal, new object[] { control("btnPeriodos") });
                if (!visible("btnPeriodos")) throw new Exception("La sección de la opción activa debe abrirse.");
            }
        }

        private static void RespaldoEnCurso()
        {
            using (var principal = new FrmPrincipal())
            using (var configuracion = new FrmConfiguracion(false))
            {
                BindingFlags campos = BindingFlags.Instance | BindingFlags.NonPublic;
                FieldInfo actual = typeof(FrmPrincipal).GetField("_formularioActual", campos);
                FieldInfo enCurso = typeof(FrmConfiguracion).GetField("_respaldoEnCurso", campos);
                MethodInfo cerrar = typeof(FrmPrincipal).GetMethod("CerrarFormularioActual", campos);
                actual.SetValue(principal, configuracion);
                enCurso.SetValue(configuracion, true);
                try
 {
                    cerrar.Invoke(principal, null);
                    throw new Exception("Se cerró la configuración durante el respaldo.");
                }
                catch (TargetInvocationException ex)
                {
                    if (!(ex.InnerException is ExcepcionNegocio) ||
                        ex.InnerException.Message.IndexOf("respaldo en curso", StringComparison.OrdinalIgnoreCase) < 0)
                        throw;
                }
                if (configuracion.IsDisposed) throw new Exception("La configuración fue destruida durante el respaldo.");

                enCurso.SetValue(configuracion, false);
                cerrar.Invoke(principal, null);
                if (!configuracion.IsDisposed) throw new Exception("La configuración no se cerró al terminar el respaldo.");
            }
        }

        private static void BloqueoInactividad()
        {
            using (var configuracion = new FrmConfiguracion(false))
            {
                var aviso = configuracion.Controls.Find("lblMinutosInactividad", true).Single();
                var campo = configuracion.Controls.Find("nudMinutosInactividad", true).Single();
                if (campo.Enabled || aviso.Text.IndexOf("pendiente", StringComparison.OrdinalIgnoreCase) < 0)
                    throw new Exception("La configuración presenta el bloqueo como disponible.");
                if (aviso.Right >= campo.Left) throw new Exception("El aviso de bloqueo se superpone al campo.");
            }
        }

        private static void CierreSinTimbrado()
        {
            ConexionBD.CadenaConexion = "SIN_CONEXION_DE_PRUEBA";
            try
            {
                using (var nomina = new FrmProcNomina())
                {
                    var cerrar = nomina.Controls.Find("btnCerrarNomina", true).Single();
                    if (cerrar.Text.IndexOf("timbrar", StringComparison.OrdinalIgnoreCase) >= 0)
                        throw new Exception("El cierre se presenta incorrectamente como timbrado.");
                }
            }
            finally { ConexionBD.CadenaConexion = null; }
        }

        // Permisos iniciales de cada rol, como los siembra NomiMex_DatosIniciales.sql (SUPERADMIN tiene acceso total por regla).
        private static readonly Dictionary<string, string[]> PermisosIniciales = new Dictionary<string, string[]>
        {
            { RolesSistema.Consulta, new[] { "EMPRESA.CONSULTAR", "EMPLEADOS.CONSULTAR", "PUESTOS.CONSULTAR", "DEPARTAMENTOS.CONSULTAR",
                "ESTADOS.CONSULTAR", "PERIODOS.CONSULTAR", "RECIBOS.CONSULTAR", "CENTROSCOSTO.CONSULTAR" } },
            { RolesSistema.RHNomina, new[] { "EMPRESA.CONSULTAR", "EMPLEADOS.CONSULTAR", "EMPLEADOS.ESCRIBIR", "PUESTOS.CONSULTAR",
                "PUESTOS.ESCRIBIR", "DEPARTAMENTOS.CONSULTAR", "DEPARTAMENTOS.ESCRIBIR", "ESTADOS.CONSULTAR", "ESTADOS.ESCRIBIR",
                "NOMINA.CONSULTAR", "NOMINA.ESCRIBIR", "NOMINA.CALCULAR", "PERIODOS.CONSULTAR", "PERIODOS.ESCRIBIR",
                "RECIBOS.CONSULTAR", "CENTROSCOSTO.CONSULTAR" } }
        };

        private static void ConSesion(string rol, Action prueba)
        {
            MethodInfo iniciar = typeof(SesionActual).GetMethod("Iniciar", BindingFlags.Static | BindingFlags.NonPublic);
            MethodInfo terminar = typeof(SesionActual).GetMethod("Terminar", BindingFlags.Static | BindingFlags.NonPublic);
            var sesion = new SesionUsuario { UsuarioId = 1 };
            sesion.Roles.Add(rol);
            string[] permisos;
            if (PermisosIniciales.TryGetValue(rol, out permisos)) sesion.Permisos.UnionWith(permisos);
            iniciar.Invoke(null, new object[] { sesion });
            try { prueba(); }
            finally { terminar.Invoke(null, null); }
        }

        private static void SinConexion(Action prueba)
        {
            FieldInfo campo = typeof(ConexionBD).GetField("_cadenaConexion", BindingFlags.Static | BindingFlags.NonPublic);
            object anterior = campo.GetValue(null);
            ConexionBD.CadenaConexion = "SIN_CONEXION_DE_PRUEBA";
            try { prueba(); }
            finally { campo.SetValue(null, anterior); }
        }

        private static PeriodoResumen Periodo(DateTime fechaFin)
        {
            return new PeriodoResumen
            {
                Anio = fechaFin.Year,
                FechaInicio = new DateTime(fechaFin.Year, fechaFin.Month, 1),
                FechaFin = fechaFin,
                FechaPago = fechaFin,
                DiasPeriodo = 30m,
                PeriodicidadClave = ClavePeriodicidad.Mensual
            };
        }

        private static PreReciboDTO Calcular(PeriodoResumen periodo, ParametrosCalculoNomina par, decimal salarioDiario,
            ISet<string> excluidos = null)
        {
            return CalculadoraPreRecibo.Calcular(periodo, par, new DatosEmpleadoCalculo
            {
                EmpleadoId = 1,
                FechaIngreso = new DateTime(2020, 1, 1),
                SalarioDiario = salarioDiario,
                SDI = salarioDiario,
                SBC = salarioDiario
            }, null, null, excluidos);
        }

        private static ParametrosCalculoNomina Parametros()
        {
            string formulasSql = File.ReadAllText(RutaScript("NomiMex_Instalacion.sql"));
            string formulas = Entre(formulasSql, "-- Fórmulas del motor del recibo.", ") v (Nombre, Descripcion, Expresion)");
            var par = new ParametrosCalculoNomina
            {
                UMADiaria = 117.31m,
                UMAMensual = 3566.22m,
                SalarioMinimoGeneral = 278.80m // anterior al 2026: los casos de prueba usan salarios de 300 y 400, por encima del mínimo
            };
            foreach (Match m in Regex.Matches(formulas,
                @"\(N'(?<nombre>[^']+)',\s*N'(?<descripcion>[^']*)',\s*N'(?<expresion>[^']*)'\s*\)"))
                par.Formulas.Add(new FormulaCalculo
                {
                    Nombre = m.Groups["nombre"].Value,
                    Descripcion = m.Groups["descripcion"].Value,
                    Expresion = m.Groups["expresion"].Value
                });
            if (par.Formulas.Count == 0) throw new Exception("No se pudieron leer las fórmulas RECIBO.");

            string renglones = Entre(formulasSql, "INSERT INTO dbo.CatReciboRenglon", ") r (Orden, TipoConcepto");
            foreach (Match m in Regex.Matches(renglones,
                @"\(\s*(?<orden>\d+),\s*'(?<tipo>[PDO])',\s*'(?<clave>[^']+)',\s*N'(?<descripcion>[^']*)',\s*" +
                @"N'(?<importe>[^']+)',\s*(?<exento>NULL|N'[^']+'),\s*(?<cantidad>NULL|N'[^']+'),\s*(?<origen>NULL|N'[^']+')"))
                par.Renglones.Add(new RenglonRecibo
                {
                    Orden = int.Parse(m.Groups["orden"].Value, CultureInfo.InvariantCulture),
                    TipoConcepto = m.Groups["tipo"].Value,
                    ClaveSAT = m.Groups["clave"].Value,
                    Descripcion = m.Groups["descripcion"].Value,
                    FormulaImporte = m.Groups["importe"].Value,
                    FormulaExento = TextoSql(m.Groups["exento"].Value),
                    VariableCantidad = TextoSql(m.Groups["cantidad"].Value),
                    CodigosOrigen = TextoSql(m.Groups["origen"].Value)
                });
            if (par.Renglones.Count != 21) throw new Exception("No se pudieron leer los 21 renglones del recibo.");

            string parametros = Entre(formulasSql, "INSERT INTO dbo.RelParametroCalculo", ") v (Nombre, Valor)");
            foreach (Match m in Regex.Matches(parametros, @"\('(?<nombre>[^']+)',\s*CAST\((?<valor>[\d.]+)\s+AS"))
                par.Parametros.Add(new ParametroCalculo { Nombre = m.Groups["nombre"].Value, Valor = Numero(m, "valor") });
            if (par.Parametros.Count == 0) throw new Exception("No se pudieron leer los parámetros globales.");

            string fiscalSql = File.ReadAllText(RutaScript("NomiMex_Instalacion.sql"));
            string tarifa = Entre(fiscalSql, "IF @Anio = 2026", "-- Tarifa ISR anual");
            foreach (Match m in Regex.Matches(tarifa,
                @"\(@EjercicioId,\s*(?<renglon>\d+),\s*(?<inferior>[\d.]+),\s*(?<superior>[\d.]+),\s*(?<cuota>[\d.]+),\s*(?<tasa>[\d.]+)\s*\)"))
                par.TablaISR.Add(new TramoISR
                {
                    Renglon = int.Parse(m.Groups["renglon"].Value, CultureInfo.InvariantCulture),
                    LimiteInferior = Numero(m, "inferior"),
                    LimiteSuperior = Numero(m, "superior"),
                    CuotaFija = Numero(m, "cuota"),
                    TasaExcedente = Numero(m, "tasa")
                });
            if (par.TablaISR.Count != 11) throw new Exception("No se pudo leer la tarifa mensual 2026.");

            string subsidio = Entre(fiscalSql, "-- Subsidio para el Empleo", "-- Cuotas IMSS e INFONAVIT");
            foreach (Match m in Regex.Matches(subsidio,
                @"\(@EjercicioId,\s*(?<hasta>[\d.]+),\s*(?<monto>[\d.]+),\s*(?<entrega>[01])\s*\)"))
                par.TablaSubsidio.Add(new TramoSubsidio
                {
                    HastaIngreso = Numero(m, "hasta"),
                    MontoSubsidio = Numero(m, "monto"),
                    PermiteEntrega = m.Groups["entrega"].Value == "1"
                });
            if (par.TablaSubsidio.Count != 2) throw new Exception("No se pudo leer la tabla de subsidio 2026.");

            string cuotas = Entre(fiscalSql, "-- Cuotas IMSS e INFONAVIT", "INSERT INTO dbo.LogCalculo");
            foreach (Match m in Regex.Matches(cuotas,
                @"\(@EjercicioId,\s*'(?<clave>[^']+)'\s*,\s*'[^']*'\s*,\s*[\d.]+\s*,\s*(?<tasa>[\d.]+)\s*,\s*'(?<base>[^']+)'\s*\)"))
                par.CuotasIMSS.Add(new CuotaIMSSObrera
                {
                    ClaveConcepto = m.Groups["clave"].Value,
                    PorcentajeObrero = Numero(m, "tasa"),
                    BaseCalculo = m.Groups["base"].Value
                });
            if (par.CuotasIMSS.Count == 0) throw new Exception("No se pudieron leer las cuotas IMSS.");
            return par;
        }

        private static string RutaScript(string nombre)
        {
            DirectoryInfo directorio = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            while (directorio != null)
            {
                string ruta = Path.Combine(directorio.FullName, "BaseDatos", nombre);
                if (File.Exists(ruta)) return ruta;
                directorio = directorio.Parent;
            }
            throw new FileNotFoundException("No se encontró el script de pruebas.", nombre);
        }

        private static string Entre(string texto, string inicio, string fin)
        {
            int desde = texto.IndexOf(inicio, StringComparison.Ordinal);
            int hasta = desde < 0 ? -1 : texto.IndexOf(fin, desde, StringComparison.Ordinal);
            if (desde < 0 || hasta < 0) throw new Exception("No se encontró la sección SQL: " + inicio);
            return texto.Substring(desde, hasta - desde);
        }

        private static string TextoSql(string texto)
        {
            return texto == "NULL" ? null : texto.Substring(2, texto.Length - 3);
        }

        private static decimal Numero(Match match, string grupo)
        {
            return decimal.Parse(match.Groups[grupo].Value, CultureInfo.InvariantCulture);
        }

        private static decimal Importe(IEnumerable<PreReciboConceptoDTO> conceptos, string tipo, string clave)
        {
            return conceptos.Where(c => c.TipoConcepto == tipo && c.Clave == clave).Sum(c => c.Total);
        }

        private static void Igual(decimal esperado, decimal actual, string concepto)
        {
            if (esperado != actual) throw new Exception(concepto + ": esperado " + esperado + ", obtenido " + actual + ".");
        }

        private static void LayoutsDispersionIdse()
        {
            MovimientoImss Mov(string tipo) => new MovimientoImss
            {
                RegistroPatronal = "Y12-34567-10-1", NSS = "12345678901", NumeroEmpleado = "001",
                ApellidoPaterno = "Muñoz", ApellidoMaterno = null, Nombres = "José Ángel", CURP = "MUAJ800101HDFXXX09",
                TipoContratoSat = "03", TipoBaja = "VOLUNTARIA", TipoMovimiento = tipo,
                FechaMovimiento = new DateTime(2026, 3, 9), SBCReportado = 456.789m
            };
            string[] lineas = LayoutsM11.GenerarIdse(new[] { Mov("ALTA"), Mov("MODIFICACION_SBC"), Mov("BAJA") }, "123")
                .Split(new[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
            if (lineas.Length != 3 || lineas.Any(l => l.Length != 168)) throw new Exception("Los registros IDSE deben medir 168 posiciones.");
            if (!lineas[0].StartsWith("Y1234567101" + "12345678901" + "MU#OZ")) throw new Exception("Registro patronal, NSS o Ñ incorrectos: " + lineas[0]);
            if (lineas[0].Substring(49, 27).Trim() != "" || lineas[0].Substring(76, 27).Trim() != "JOSE ANGEL") throw new Exception("Nombre IDSE incorrecto.");
            if (lineas[0].Substring(103, 6) != "045679" || lineas[0].Substring(115, 1) != "2") throw new Exception("SBC o tipo de trabajador incorrecto.");
            if (lineas[0].Substring(118, 8) != "09032026" || lineas[0].Substring(131, 7) != "0800123") throw new Exception("Fecha, tipo o guía de alta incorrectos.");
            if (lineas[1].Substring(131, 2) != "07" || lineas[2].Substring(131, 2) != "02" || lineas[2].Substring(148, 1) != "2")
                throw new Exception("Tipo de movimiento o causa de baja incorrectos.");
            ExigeError(() => LayoutsM11.GenerarIdse(new[] { Mov("ALTA") }, "12A"), "guía");
            var sinNss = Mov("ALTA"); sinNss.NSS = "123";
            ExigeError(() => LayoutsM11.GenerarIdse(new[] { sinNss }, "1"), "NSS");

            string csv = LayoutsM11.GenerarDispersion(new[]
            {
                new DispersionRenglon { NumeroEmpleado = "001", CLABE = "002180700000000008", BancoClave = "002",
                    NombreEmpleado = "Peña, Ana", RFC = "pean800101abc", NetoPagar = 4725.6m }
            }, "0000012", "NOMINA 15032026");
            string[] filas = csv.Split(new[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
            if (filas.Length != 2 || filas[1] != "002180700000000008,002,\"PENA ANA\",\"PEAN800101ABC\",4725.60,\"0000012\",\"NOMINA 15032026\"")
                throw new Exception("Layout de dispersión incorrecto: " + csv);
            ExigeError(() => LayoutsM11.GenerarDispersion(new[] { new DispersionRenglon { NumeroEmpleado = "9", CLABE = "12" } }, "1", "x"), "CLABE");
            ExigeError(() => LayoutsM11.GenerarDispersion(new[] { new DispersionRenglon { NumeroEmpleado = "9", CLABE = "002180700000000009", NetoPagar = 10m } }, "1", "x"), "CLABE");
            ExigeError(() => LayoutsM11.GenerarDispersion(new[] { new DispersionRenglon { NumeroEmpleado = "9", CLABE = "002180700000000008", NetoPagar = 0m } }, "1", "x"), "neto");
        }

        private static void ExigeErrorDatos(Action accion, string contenido)
        {
            try { accion(); }
            catch (Exception ex) when (ex is ExcepcionDatos || ex is SqlException)
            {
                if (ex.Message.IndexOf(contenido, StringComparison.OrdinalIgnoreCase) >= 0) return;
                throw new Exception("El error no contiene '" + contenido + "': " + ex.Message, ex);
            }
            throw new Exception("Se esperaba un error que contuviera '" + contenido + "'.");
        }

        private static void ExigeError(Action accion, string contenido)
        {
            try { accion(); }
            catch (ExcepcionNegocio ex)
            {
                if (ex.Message.IndexOf(contenido, StringComparison.OrdinalIgnoreCase) >= 0) return;
                throw new Exception("El error no contiene '" + contenido + "': " + ex.Message, ex);
            }
            throw new Exception("Se esperaba un error que contuviera '" + contenido + "'.");
        }

        private static ComprobanteNomina ComprobanteDePrueba()
        {
            var c = new ComprobanteNomina
            {
                ReciboId = 1, Serie = "NOM", Folio = "15", Fecha = new DateTime(2026, 1, 16, 10, 30, 0),
                NoCertificado = "30001000000500003416", LugarExpedicion = "79560",
                EmisorRfc = "EKU9003173C9", EmisorNombre = "ESCUELA KEMPER URGATE", EmisorRegimenFiscal = "601",
                RegistroPatronal = "B5510768108", ReceptorRfc = "XOJI740919U48", ReceptorNombre = "INGRID  XODAR JIMENEZ",
                ReceptorCodigoPostal = "76028", ReceptorRegimenFiscal = "605", ReceptorCurp = "XOJI740919MDFDMN07",
                NumSeguridadSocial = "12345678901", FechaInicioRelLaboral = new DateTime(2025, 1, 1), TipoContrato = "01",
                Sindicalizado = false, TipoJornada = "01", TipoRegimen = "02", NumEmpleado = "E1", Puesto = "Cajera",
                RiesgoPuesto = "1", PeriodicidadPago = "04", CuentaBancaria = "012180001234567897", SalarioBaseCotApor = 300m,
                SalarioDiarioIntegrado = 313.70m, ClaveEntFed = "SLP", TipoNomina = "O", FechaPago = new DateTime(2026, 1, 15),
                FechaInicialPago = new DateTime(2026, 1, 1), FechaFinalPago = new DateTime(2026, 1, 15), NumDiasPagados = 15m,
                TotalPercepciones = 4500m, TotalDeducciones = 350.25m, TotalOtrosPagos = 0m
            };
            c.Partidas.Add(new PartidaCfdiNomina { TipoConcepto = 'P', ClaveSAT = "001", Concepto = "Sueldo", ImporteGravado = 4500m });
            c.Partidas.Add(new PartidaCfdiNomina { TipoConcepto = 'D', ClaveSAT = "002", Concepto = "ISR", ImporteGravado = 230.25m });
            c.Partidas.Add(new PartidaCfdiNomina { TipoConcepto = 'D', ClaveSAT = "001", Concepto = "IMSS", ImporteGravado = 120m });
            c.Partidas.Add(new PartidaCfdiNomina { TipoConcepto = 'O', ClaveSAT = "002", Concepto = "Subsidio", SubsidioCausado = 0m });
            return c;
        }

        private static void GeneradorCfdi()
        {
            ComprobanteNomina c = ComprobanteDePrueba();
            System.Xml.XmlDocument doc = GeneradorCfdiNomina.Construir(c, "SELLO", "CERT");
            string cadena = GeneradorCfdiNomina.CadenaOriginal(doc);
            if (!cadena.StartsWith("||4.0|NOM|15|2026-01-16T10:30:00|30001000000500003416|4500.00|350.25|MXN|4149.75|N|01|PUE|79560|EKU9003173C9|", StringComparison.Ordinal))
                throw new Exception("Encabezado de cadena original inesperado: " + cadena);
            if (cadena.Contains("SELLO") || cadena.Contains("CERT") || cadena.Contains("XMLSchema"))
                throw new Exception("La cadena incluye atributos que el SAT excluye: " + cadena);
            if (!cadena.Contains("|INGRID XODAR JIMENEZ|") || !cadena.Contains("|P54W|") || !cadena.EndsWith("|001|001|Sueldo|4500.00|0.00|120.00|230.25|002|002|ISR|230.25|001|001|IMSS|120.00||", StringComparison.Ordinal))
                throw new Exception("Cadena original inesperada: " + cadena);
            if (cadena.Contains("OtroPago") || doc.GetElementsByTagName("OtrosPagos", GeneradorCfdiNomina.NsNomina).Count != 0)
                throw new Exception("Un subsidio en cero no debe generar OtrosPagos.");
            if (doc.DocumentElement.GetAttribute("Sello") != "SELLO") throw new Exception("No se conservó el sello en el XML.");
            if (doc.GetElementsByTagName("Receptor", GeneradorCfdiNomina.NsNomina)[0].Attributes["Banco"] != null)
                throw new Exception("Con CLABE no debe emitirse el banco.");

            var generador = new Org.BouncyCastle.Crypto.Generators.RsaKeyPairGenerator();
            generador.Init(new Org.BouncyCastle.Crypto.KeyGenerationParameters(new Org.BouncyCastle.Security.SecureRandom(), 2048));
            Org.BouncyCastle.Crypto.AsymmetricCipherKeyPair par = generador.GenerateKeyPair();
            string sello = GeneradorCfdiNomina.Sellar(cadena, par.Private);
            Org.BouncyCastle.Crypto.ISigner verificador = Org.BouncyCastle.Security.SignerUtilities.GetSigner("SHA256WITHRSA");
            verificador.Init(false, par.Public);
            byte[] datos = System.Text.Encoding.UTF8.GetBytes(cadena);
            verificador.BlockUpdate(datos, 0, datos.Length);
            if (!verificador.VerifySignature(Convert.FromBase64String(sello))) throw new Exception("El sello no verifica.");
            string xml = GeneradorCfdiNomina.Serializar(GeneradorCfdiNomina.Construir(c, sello, "CERT"));
            var leido = new System.Xml.XmlDocument();
            leido.LoadXml(xml);
            if (GeneradorCfdiNomina.CadenaOriginal(leido) != cadena) throw new Exception("La cadena del XML serializado difiere.");

            ComprobanteNomina descuadre = ComprobanteDePrueba();
            descuadre.TotalDeducciones = 350m;
            ExigeError(() => GeneradorCfdiNomina.Construir(descuadre), "no coincide");
            ComprobanteNomina sinNss = ComprobanteDePrueba();
            sinNss.NumSeguridadSocial = null;
            sinNss.ReceptorCodigoPostal = " ";
            ExigeError(() => GeneradorCfdiNomina.Construir(sinNss), "NSS del trabajador");
            ExigeError(() => GeneradorCfdiNomina.Construir(sinNss), "código postal fiscal");
            ComprobanteNomina extraordinaria = ComprobanteDePrueba();
            extraordinaria.TipoNomina = "E";
            ExigeError(() => GeneradorCfdiNomina.Construir(extraordinaria), "periodicidad 99");
            ComprobanteNomina regimen = ComprobanteDePrueba();
            regimen.ReceptorRegimenFiscal = "612";
            List<string> observaciones = GeneradorCfdiNomina.Revisar(regimen, false);
            if (observaciones.Count != 1 || !observaciones[0].Contains("605") || !observaciones[0].Contains("Empleados › Datos fiscales"))
                throw new Exception("La revisión previa debe indicar el régimen 605 y dónde corregirlo: " + string.Join(" | ", observaciones));
            if (GeneradorCfdiNomina.Revisar(ComprobanteDePrueba(), false).Count != 0)
                throw new Exception("Un comprobante correcto no debe tener observaciones.");

            ComprobanteNomina asimilado = ComprobanteDePrueba();
            asimilado.RegistroPatronal = null;
            asimilado.NumSeguridadSocial = null;
            asimilado.RiesgoPuesto = null;
            asimilado.FechaInicioRelLaboral = null;
            asimilado.SalarioDiarioIntegrado = 0m;
            asimilado.SalarioBaseCotApor = 0m;
            asimilado.TipoContrato = "09";
            asimilado.TipoRegimen = TipoRegimenSat.AsimiladoSociedadCivil;
            asimilado.TotalDeducciones = 230.25m;
            asimilado.Partidas.Clear();
            asimilado.Partidas.Add(new PartidaCfdiNomina { TipoConcepto = 'P', ClaveSAT = "046", Concepto = "Asimilados", ImporteGravado = 4500m });
            asimilado.Partidas.Add(new PartidaCfdiNomina { TipoConcepto = 'D', ClaveSAT = "002", Concepto = "ISR", ImporteGravado = 230.25m });
            GeneradorCfdiNomina.Construir(asimilado);
        }

        private static void IdentificadoresOficiales()
        {
            if (ValidadorIdentidad.RevisarRfc("EKU9003173C9", false) != null || ValidadorIdentidad.RevisarRfc("XOJI740919U48", true) != null)
                throw new Exception("Los RFC de prueba del SAT deben pasar el dígito verificador.");
            if (ValidadorIdentidad.RevisarRfc("XOJI740919U47", true) == null) throw new Exception("Un RFC con homoclave alterada debe observarse.");
            if (ValidadorIdentidad.RevisarCurp("SAMA510517HGTTRN06") != null) throw new Exception("La CURP válida no debe observarse.");
            if (ValidadorIdentidad.RevisarCurp("SAMA510517HGTTRN07") == null) throw new Exception("Una CURP con dígito alterado debe observarse.");
            if (ValidadorIdentidad.RevisarNss("12345678903") != null || ValidadorIdentidad.RevisarNss("12345678901") == null)
                throw new Exception("El NSS debe validarse con Luhn.");
            DatosCurp datos = ValidadorIdentidad.ExtraerDatosCurp("SAMA510517HGTTRN06");
            if (datos == null || datos.FechaNacimiento != new DateTime(1951, 5, 17) || datos.Sexo != "H" || datos.ClaveEntidadNacimiento != "GT")
                throw new Exception("No se extrajeron los datos de la CURP.");
            List<string> cruces = ValidadorIdentidad.RevisarCoherencia("SAMA510517S97", "SAMA510517HGTTRN06", new DateTime(1951, 5, 18), "M");
            if (cruces.Count != 2) throw new Exception("Debe observarse la fecha y el sexo distintos a la CURP: " + string.Join(" | ", cruces));
        }

        private static void LecturaCargaIncidencias()
        {
            string ruta = Path.Combine(Path.GetTempPath(), "carga_incidencias_" + Guid.NewGuid().ToString("N") + ".csv");
            try
            {
                File.WriteAllText(ruta, "NumEmpleado,Tipo,Clave,Fecha,Cantidad,Observaciones\r\n" +
                    "E001,i,020,02/11/2026,1,Falta\r\n" +
                    "E002,P,038,,500.50,Bono\r\n" +
                    ",D,004,31/02/2026,abc,Sin empleado\r\n\r\n", new System.Text.UTF8Encoding(true));
                List<RenglonCargaIncidencia> r = CargaIncidenciasBLL.LeerArchivo(ruta);
                if (r.Count != 3) throw new Exception("Se esperaban 3 renglones, se leyeron " + r.Count);
                if (r[0].Tipo != "I" || r[0].Fecha != new DateTime(2026, 11, 2) || r[0].Cantidad != 1m || r[0].ErrorLectura != null)
                    throw new Exception("Renglón 1 mal interpretado.");
                if (r[1].Cantidad != 500.50m || r[1].Fecha.HasValue || r[1].ErrorLectura != null) throw new Exception("Renglón 2 mal interpretado.");
                if (r[2].ErrorLectura == null || !r[2].ErrorLectura.Contains("número de empleado") || !r[2].ErrorLectura.Contains("fecha") ||
                    !r[2].ErrorLectura.Contains("cantidad"))
                    throw new Exception("El renglón 3 debe reportar sus tres errores: " + r[2].ErrorLectura);
            }
            finally { File.Delete(ruta); }

            // La plantilla en Excel (.xlsx) debe poder leerse de vuelta con los mismos valores
            string libro = Path.Combine(Path.GetTempPath(), "plantilla_" + Guid.NewGuid().ToString("N") + ".xlsx");
            try
            {
                CargaIncidenciasBLL.GuardarPlantilla(libro, new PeriodoResumen { FechaInicio = new DateTime(2026, 11, 2) });
                List<RenglonCargaIncidencia> r = CargaIncidenciasBLL.LeerArchivo(libro);
                if (r.Count != 5 || r.Any(x => x.ErrorLectura != null))
                    throw new Exception("La plantilla .xlsx no se leyó completa: " + r.Count + " renglones.");
                if (r[0].NumeroEmpleado != "E001" || r[0].Clave != "020" || r[0].Fecha != new DateTime(2026, 11, 2) || r[0].Cantidad != 1m ||
                    r[3].Tipo != "P" || r[3].Cantidad != 500m || r[3].Fecha.HasValue)
                    throw new Exception("La plantilla .xlsx cambió sus valores al leerse.");
            }
            finally { File.Delete(libro); }
        }

        private static void PermisosPorRol()
        {
            ConSesion(RolesSistema.Consulta, () =>
            {
                if (!ControlAcceso.Puede(ModuloSistema.Empleados, AccionSistema.Consultar) ||
                    ControlAcceso.Puede(ModuloSistema.Empleados, AccionSistema.Escribir) ||
                    ControlAcceso.PuedeAcceder(ModuloSistema.Nomina))
                    throw new Exception("El rol de consulta debe ver empleados sin modificarlos y sin acceso a la nómina.");
                ExigeError(() => ControlAcceso.Exigir(ModuloSistema.CentrosCosto, AccionSistema.Escribir), "permiso");
            });
            ConSesion(RolesSistema.SuperAdmin, () =>
            {
                if (!ControlAcceso.Puede(ModuloSistema.CentrosCosto, AccionSistema.Autorizar))
                    throw new Exception("SUPERADMIN debe tener acceso total aunque no tenga permisos cargados.");
                ExigeError(() => new RolPermisoBLL().Guardar(new CatRol { RolId = 1, Codigo = RolesSistema.SuperAdmin },
                    new List<PermisoModuloFila>()), "acceso total");
            });

            List<string> codigos = RolPermisoBLL.Normalizar(new[]
            {
                new PermisoModuloFila { Modulo = "Nomina", Escribir = true, Autorizar = true },
                new PermisoModuloFila { Modulo = "Recibos" },
                new PermisoModuloFila { Modulo = "CentrosCosto", Consultar = true }
            });
            if (!codigos.SequenceEqual(new[] { "NOMINA.CONSULTAR", "NOMINA.ESCRIBIR", "NOMINA.AUTORIZAR", "CENTROSCOSTO.CONSULTAR" }))
                throw new Exception("Cualquier acción debe incluir la consulta del módulo: " + string.Join(", ", codigos));
            ExigeError(() => RolPermisoBLL.Normalizar(new[] { new PermisoModuloFila { Modulo = "Inexistente", Consultar = true } }), "módulo desconocido");
        }

        // Base de cálculo de PrestacionesBLL (tipo anidado privado) con los parámetros indicados y sin consultar la base
        private static object BasePrestaciones(ParametrosCalculoNomina par)
        {
            Type tipo = typeof(PrestacionesBLL).GetNestedType("BaseCalculo", BindingFlags.NonPublic);
            object datosBase = Activator.CreateInstance(tipo, true);
            tipo.GetField("EmpresaId").SetValue(datosBase, 1);
            tipo.GetField("Parametros").SetValue(datosBase, par);
            tipo.GetField("ExclusionesPeriodo").SetValue(datosBase, new Dictionary<int, HashSet<string>>());
            return datosBase;
        }

        private static void PtuConFormulas()
        {
            ParametrosCalculoNomina par = Parametros();
            object datosBase = BasePrestaciones(par);
            var completo = new FilaPtu { EmpleadoId = 1, NumeroEmpleado = "E1", SalarioDiario = 500m, DiasRelacion = 365, Faltas = 5m };
            var eventual = new FilaPtu { EmpleadoId = 2, NumeroEmpleado = "E2", SalarioDiario = 300m, DiasRelacion = 100, Faltas = 50m };
            InvocarEstatico(typeof(PrestacionesBLL), "CalcularBasePtu", datosBase, completo, null, null);
            InvocarEstatico(typeof(PrestacionesBLL), "CalcularBasePtu", datosBase, eventual, null, null);
            if (completo.DiasComputables != 360 || !completo.Elegible) throw new Exception("Días computables o elegibilidad incorrectos.");
            Igual(180000m, completo.SalarioBaseReparto, "salario base del reparto");
            Igual(45000m, completo.TopeIndividual, "tope de tres meses de salario");
            if (eventual.DiasComputables != 50 || eventual.Elegible) throw new Exception("Con menos de 60 días no participa.");

            // La base validada por el usuario sustituye a lo calculado (días y participación)
            InvocarEstatico(typeof(PrestacionesBLL), "CalcularBasePtu", datosBase, eventual, (int?)100, (bool?)true);
            Igual(30000m, eventual.SalarioBaseReparto, "salario base con días validados");
            Igual(27000m, eventual.TopeIndividual, "tope con salario del trabajador");

            var bll = new PrestacionesBLL();
            MethodInfo estimar = typeof(PrestacionesBLL).GetMethod("EstimarPagoPtu", BindingFlags.Instance | BindingFlags.NonPublic);
            var reparto = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
            {
                { "PTU_MONTO_REPARTIR", 100000m }, { "PTU_SUMA_DIAS", 460m }, { "PTU_SUMA_SALARIOS", 210000m }
            };
            estimar.Invoke(bll, new object[] { datosBase, completo, reparto });
            estimar.Invoke(bll, new object[] { datosBase, eventual, reparto });
            Igual(39130.43m, completo.MontoPorDias, "mitad por días");
            Igual(42857.14m, completo.MontoPorSalario, "mitad por salarios");
            Igual(45000m, completo.MontoTotal, "PTU limitada al tope");
            Igual(10869.57m, eventual.MontoPorDias, "días del eventual");
            Igual(7142.86m, eventual.MontoPorSalario, "salario del eventual");
            Igual(18012.43m, eventual.MontoTotal, "PTU bajo el tope");
            Igual(1759.65m, eventual.MontoExento, "exención de 15 UMA");
            Igual(16252.78m, eventual.MontoGravado, "parte gravada");
            if (eventual.IsrEstimado <= 0m) throw new Exception("La PTU gravada debe causar ISR.");
            Igual(eventual.MontoTotal - eventual.IsrEstimado, eventual.NetoEstimado, "neto estimado");

            // En el recibo la PTU llega como incidencia 003 y su renglón separa la parte exenta
            PeriodoResumen periodo = Periodo(new DateTime(2026, 5, 31));
            var empleado = new DatosEmpleadoCalculo { EmpleadoId = 2, FechaIngreso = new DateTime(2020, 1, 1), SalarioDiario = 300m, SDI = 320m, SBC = 320m };
            PreReciboDTO recibo = CalculadoraPreRecibo.Calcular(periodo, par, empleado, new IncidenciasEmpleado { ImportePTU = eventual.MontoTotal });
            PreReciboConceptoDTO ptu = recibo.Percepciones.Single(c => c.TipoConcepto == "P" && c.Clave == "003");
            Igual(eventual.MontoExento, ptu.ImporteExento, "exento de PTU en el recibo");
            Igual(eventual.MontoGravado, ptu.ImporteGravado, "gravado de PTU en el recibo");

            // El saldo a favor del ajuste anual (otro pago 004) se paga completo, exento y fuera de la base del ISR
            var saldo = new NomiMex.Entidades.Procesos.ProcIncidenciaConcepto
            {
                IdIncidencia = 9, IdEmpleado = 2, CantidadOValor = 850m, ImporteCalculado = 850m,
                Concepto = new CatConcepto { ConceptoId = 163, ClaveSAT = "004", TipoConcepto = "O", Descripcion = "Saldo a favor", EsIncidencia = true, FormaCalculo = "MONTO_FIJO", FactorMultiplicador = 1m }
            };
            PreReciboDTO sinSaldo = CalculadoraPreRecibo.Calcular(periodo, par, empleado, new IncidenciasEmpleado());
            PreReciboDTO conSaldo = CalculadoraPreRecibo.Calcular(periodo, par, empleado, new IncidenciasEmpleado(), new[] { saldo });
            PreReciboConceptoDTO otro = conSaldo.Percepciones.Single(c => c.TipoConcepto == "O" && c.Clave == "004");
            Igual(850m, otro.ImporteExento, "saldo a favor exento");
            Igual(sinSaldo.TotalGravado, conSaldo.TotalGravado, "el saldo a favor no es ingreso gravable");
            Igual(sinSaldo.NetoPagar + 850m, conSaldo.NetoPagar, "el saldo a favor aumenta el neto");
            if (conSaldo.Deducciones.Any(c => c.Clave == "004")) throw new Exception("El otro pago no debe quedar en deducciones.");
        }

        private static void AjusteAnualConFormulas()
        {
            ParametrosCalculoNomina par = Parametros();
            string fiscalSql = File.ReadAllText(RutaScript("NomiMex_Instalacion.sql"));
            string anual = Entre(fiscalSql, "-- Tarifa ISR anual", "-- Subsidio para el Empleo");
            var tarifa = new List<TramoISR>();
            foreach (Match m in Regex.Matches(anual,
                @"\(@EjercicioId,\s*(?<renglon>\d+),\s*(?<inferior>[\d.]+),\s*(?<superior>[\d.]+),\s*(?<cuota>[\d.]+),\s*(?<tasa>[\d.]+)\s*\)"))
                tarifa.Add(new TramoISR
                {
                    Renglon = int.Parse(m.Groups["renglon"].Value, CultureInfo.InvariantCulture),
                    LimiteInferior = Numero(m, "inferior"), LimiteSuperior = Numero(m, "superior"),
                    CuotaFija = Numero(m, "cuota"), TasaExcedente = Numero(m, "tasa")
                });
            if (tarifa.Count != 11) throw new Exception("No se pudo leer la tarifa anual 2026.");
            par.Parametros.Add(new ParametroCalculo { Nombre = "AJUSTE_ANUAL_EXCLUIR", Valor = 1m, EmpleadoId = 4 });
            object datosBase = BasePrestaciones(par);
            Func<int, DateTime, DateTime?, decimal, decimal, FilaAjusteAnual> calcular = (id, ingreso, baja, gravado, retenido) =>
            {
                var f = new FilaAjusteAnual
                {
                    EmpleadoId = id, FechaIngreso = ingreso, FechaBaja = baja, BaseGravadaAnual = gravado,
                    IngresosAnuales = gravado + 10000m, IsrRetenido = retenido
                };
                InvocarEstatico(typeof(PrestacionesBLL), "CalcularAjuste", datosBase, tarifa, 2026, f);
                return f;
            };

            decimal isrAnual = Math.Round(CalculadoraPreRecibo.CalcularTarifa(300000m, tarifa, "anual"), 2, MidpointRounding.AwayFromZero);
            FilaAjusteAnual aCargo = calcular(1, new DateTime(2020, 1, 1), null, 300000m, isrAnual - 1500m);
            if (!aCargo.Aplica) throw new Exception("Un trabajador de todo el año con ingresos menores al tope debe tener ajuste.");
            Igual(isrAnual, aCargo.IsrAnual, "ISR con la tarifa anual");
            Igual(1500m, aCargo.ACargo, "diferencia a cargo");
            Igual(0m, aCargo.AFavor, "sin saldo a favor");

            FilaAjusteAnual aFavor = calcular(2, new DateTime(2020, 1, 1), new DateTime(2026, 12, 15), 300000m, isrAnual + 800m);
            Igual(800m, aFavor.AFavor, "saldo a favor");
            Igual(0m, aFavor.ACargo, "sin diferencia a cargo");

            FilaAjusteAnual nuevo = calcular(3, new DateTime(2026, 3, 1), null, 200000m, 0m);
            if (nuevo.Aplica || nuevo.ACargo != 0m || !nuevo.Motivo.Contains("ingresó después"))
                throw new Exception("Quien ingresó después del 1 de enero no tiene ajuste: " + nuevo.Motivo);
            FilaAjusteAnual excluido = calcular(4, new DateTime(2020, 1, 1), null, 200000m, 0m);
            if (excluido.Aplica || !excluido.Motivo.Contains("propia declaración"))
                throw new Exception("El parámetro AJUSTE_ANUAL_EXCLUIR del trabajador debe excluirlo: " + excluido.Motivo);
            FilaAjusteAnual alto = calcular(5, new DateTime(2020, 1, 1), null, 450000m, 0m);
            if (alto.Aplica || !alto.Motivo.Contains("rebasan"))
                throw new Exception("Con ingresos mayores al tope debe declarar por su cuenta: " + alto.Motivo);
            FilaAjusteAnual separado = calcular(6, new DateTime(2020, 1, 1), new DateTime(2026, 11, 30), 200000m, 0m);
            if (separado.Aplica || !separado.Motivo.Contains("diciembre"))
                throw new Exception("Quien dejó de laborar antes de diciembre no tiene ajuste: " + separado.Motivo);
        }

        private static void ClienteFinkok()
        {
            const string ns = "xmlns:senv=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:s0=\"apps.services.soap.core.views\"";
            var pac = new FinkokPac(FinkokPac.UrlTimbradoDemo, FinkokPac.UrlCancelacionDemo, "usuario@demo.mx", "clave<&>");
            var enviados = new List<string>();
            PropertyInfo transporte = typeof(FinkokPac).GetProperty("Transporte", BindingFlags.Instance | BindingFlags.NonPublic);

            // Respuesta real del ambiente demo con credenciales inválidas
            transporte.SetValue(pac, (Func<string, string, string, string>)((url, accion, sobre) =>
            {
                enviados.Add(accion + "|" + url + "|" + sobre);
                return "<senv:Envelope " + ns + " xmlns:tns=\"http://facturacion.finkok.com/stamp\"><senv:Body><tns:stampResponse><tns:stampResult>" +
                       "<s0:xml></s0:xml><s0:Incidencias><s0:Incidencia><s0:CodigoError>300</s0:CodigoError>" +
                       "<s0:MensajeIncidencia>El usuario o contraseña son inválidos</s0:MensajeIncidencia></s0:Incidencia></s0:Incidencias>" +
                       "</tns:stampResult></tns:stampResponse></senv:Body></senv:Envelope>";
            }));
            ResultadoPac rechazo = pac.Timbrar("<cfdi:Comprobante xmlns:cfdi=\"http://www.sat.gob.mx/cfd/4\" Total=\"10\"/>");
            if (rechazo.Exito || rechazo.Codigo != "300" || !rechazo.Mensaje.Contains("contraseña")) throw new Exception("No se interpretó el rechazo 300.");
            if (pac.ProbarCredenciales().Exito) throw new Exception("La prueba de credenciales debe fallar con el código 300.");
            var sobreTimbrado = new System.Xml.XmlDocument();
            sobreTimbrado.LoadXml(enviados[0].Split(new[] { '|' }, 3)[2]);
            string xmlEnviado = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(
                sobreTimbrado.GetElementsByTagName("xml", "http://facturacion.finkok.com/stamp")[0].InnerText));
            if (!enviados[0].StartsWith("stamp|" + FinkokPac.UrlTimbradoDemo, StringComparison.Ordinal) || !xmlEnviado.Contains("Total=\"10\"") ||
                sobreTimbrado.GetElementsByTagName("password", "http://facturacion.finkok.com/stamp")[0].InnerText != "clave<&>")
                throw new Exception("El sobre de timbrado no lleva el XML en Base64 o las credenciales escapadas.");

            // Timbrado exitoso: los datos salen del TimbreFiscalDigital del XML devuelto
            string timbrado = "<cfdi:Comprobante xmlns:cfdi=\"http://www.sat.gob.mx/cfd/4\" xmlns:tfd=\"http://www.sat.gob.mx/TimbreFiscalDigital\"><cfdi:Complemento>" +
                "<tfd:TimbreFiscalDigital Version=\"1.1\" UUID=\"6F1B6C1E-3C2A-4C5B-9C7E-1A2B3C4D5E6F\" FechaTimbrado=\"2026-12-07T10:15:30\" " +
                "RfcProvCertif=\"CVD110412TF6\" SelloCFD=\"abc\" NoCertificadoSAT=\"30001000000500003456\" SelloSAT=\"SATSELLO\"/></cfdi:Complemento></cfdi:Comprobante>";
            transporte.SetValue(pac, (Func<string, string, string, string>)((url, accion, sobre) =>
                "<senv:Envelope " + ns + " xmlns:tns=\"http://facturacion.finkok.com/stamp\"><senv:Body><tns:stampResponse><tns:stampResult>" +
                "<s0:xml>" + System.Security.SecurityElement.Escape(timbrado) + "</s0:xml><s0:UUID>6F1B6C1E-3C2A-4C5B-9C7E-1A2B3C4D5E6F</s0:UUID>" +
                "<s0:CodEstatus>Comprobante timbrado satisfactoriamente</s0:CodEstatus></tns:stampResult></tns:stampResponse></senv:Body></senv:Envelope>"));
            ResultadoPac ok = pac.Timbrar("<x/>");
            if (!ok.Exito || ok.UUID != new Guid("6F1B6C1E-3C2A-4C5B-9C7E-1A2B3C4D5E6F") || ok.FechaTimbrado != new DateTime(2026, 12, 7, 10, 15, 30) ||
                ok.SelloSAT != "SATSELLO" || ok.NoCertificadoSAT != "30001000000500003456" || ok.RfcProvCertif != "CVD110412TF6" || ok.XmlTimbrado != timbrado)
                throw new Exception("No se leyó el timbre fiscal del XML devuelto.");

            // Cancelación: llave PEM cifrada con la contraseña de Finkok y estatus 201 aceptado
            var generador = new Org.BouncyCastle.Crypto.Generators.RsaKeyPairGenerator();
            generador.Init(new Org.BouncyCastle.Crypto.KeyGenerationParameters(new Org.BouncyCastle.Security.SecureRandom(), 1024));
            var llave = (Org.BouncyCastle.Crypto.Parameters.RsaPrivateCrtKeyParameters)generador.GenerateKeyPair().Private;
            string pem = (string)InvocarEstatico(typeof(FinkokPac), "LlavePemCifrada", llave, "clave<&>");
            if (!pem.Contains("Proc-Type: 4,ENCRYPTED") || !pem.Contains("DEK-Info: DES-EDE3-CBC"))
                throw new Exception("La llave debe ir en PEM cifrada con DES-EDE3-CBC: " + pem.Substring(0, 80));
            var lector = new Org.BouncyCastle.OpenSsl.PemReader(new StringReader(pem), new ContrasenaPem("clave<&>"));
            var leida = (Org.BouncyCastle.Crypto.AsymmetricCipherKeyPair)lector.ReadObject();
            if (!((Org.BouncyCastle.Crypto.Parameters.RsaKeyParameters)leida.Private).Modulus.Equals(llave.Modulus))
                throw new Exception("La llave PEM no se descifra con la contraseña de Finkok.");

            Guid uuid = Guid.NewGuid();
            string sobreCancelacion = null;
            transporte.SetValue(pac, (Func<string, string, string, string>)((url, accion, sobre) =>
            {
                sobreCancelacion = accion + "|" + sobre;
                return "<senv:Envelope " + ns + " xmlns:tns=\"http://facturacion.finkok.com/cancel\"><senv:Body><tns:cancelResponse><tns:cancelResult>" +
                       "<s0:Folios><s0:Folio><s0:EstatusUUID>201</s0:EstatusUUID><s0:UUID>" + uuid.ToString().ToUpperInvariant() + "</s0:UUID>" +
                       "<s0:EstatusCancelacion>Cancelado sin aceptación</s0:EstatusCancelacion></s0:Folio></s0:Folios>" +
                       "<s0:Acuse>&lt;Acuse/&gt;</s0:Acuse><s0:RfcEmisor>EKU9003173C9</s0:RfcEmisor></tns:cancelResult></tns:cancelResponse></senv:Body></senv:Envelope>";
            }));
            var csd = new CsdCancelacion { CertificadoDer = new byte[] { 1, 2, 3 }, Llave = llave };
            ExigeError(() => pac.Cancelar("EKU9003173C9", uuid, "01", null, csd), "sustituye");
            ResultadoPac cancelado = pac.Cancelar("eku9003173c9", uuid, "02", Guid.NewGuid(), csd);
            if (!cancelado.Exito || cancelado.Acuse != "<Acuse/>" || !cancelado.Mensaje.Contains("Cancelado sin aceptación"))
                throw new Exception("No se interpretó la cancelación aceptada.");
            if (!sobreCancelacion.StartsWith("cancel|", StringComparison.Ordinal) || !sobreCancelacion.Contains("<can:taxpayer_id>EKU9003173C9<") ||
                !sobreCancelacion.Contains("Motivo=\"02\" FolioSustitucion=\"\"") || !sobreCancelacion.Contains("UUID=\"" + uuid.ToString().ToUpperInvariant() + "\""))
                throw new Exception("El sobre de cancelación no cumple el WSDL de Finkok: " + sobreCancelacion);

            string rechazada = "<senv:Envelope " + ns + "><senv:Body><cancelResult><s0:CodEstatus>Invalid Username or Password</s0:CodEstatus></cancelResult></senv:Body></senv:Envelope>";
            var r = (ResultadoPac)InvocarEstatico(typeof(FinkokPac), "LeerCancelacion", rechazada, uuid);
            if (r.Exito || !r.Mensaje.Contains("Invalid Username")) throw new Exception("Un rechazo sin folios no debe tomarse como cancelado.");
        }

        private sealed class ContrasenaPem : Org.BouncyCastle.OpenSsl.IPasswordFinder
        {
            private readonly string _clave;
            public ContrasenaPem(string clave) { _clave = clave; }
            public char[] GetPassword() { return _clave.ToCharArray(); }
        }

        private static void AlertasPrenomina()
        {
            var periodo = new PeriodoResumen { DiasPeriodo = 15, FechaInicio = new DateTime(2026, 11, 1), FechaFin = new DateTime(2026, 11, 15), PeriodicidadClave = "04" };
            var reglas = new ParametrosCalculoNomina { SalarioMinimoGeneral = 315.04m };
            var normal = new PreReciboDTO { EmpleadoId = 1, SalarioDiario = 400m, DiasPagados = 15m, TotalPercepciones = 6000m, TotalDeducciones = 900m, NetoPagar = 5100m, ReglasCalculo = reglas };
            var negativo = new PreReciboDTO { EmpleadoId = 2, SalarioDiario = 400m, DiasPagados = 15m, TotalPercepciones = 1000m, TotalDeducciones = 1200m, NetoPagar = -200m, ReglasCalculo = reglas };
            var bajoMinimo = new PreReciboDTO { EmpleadoId = 3, SalarioDiario = 300m, DiasPagados = 15m, TotalPercepciones = 4500m, TotalDeducciones = 100m, NetoPagar = 4400m, ReglasCalculo = reglas };
            var variacion = new PreReciboDTO { EmpleadoId = 4, SalarioDiario = 400m, DiasPagados = 0m, TotalPercepciones = 6000m, TotalDeducciones = 3500m, NetoPagar = 2500m, ReglasCalculo = reglas };
            AnalizadorPrenomina.Marcar(periodo, new[] { normal, negativo, bajoMinimo, variacion }, new Dictionary<int, decimal> { { 1, 5000m }, { 4, 5000m } });
            if (normal.NivelAlerta != AnalizadorPrenomina.SinAlerta) throw new Exception("Sin anomalías no debe alertar: " + normal.Alertas);
            if (negativo.NivelAlerta != AnalizadorPrenomina.Critica || bajoMinimo.NivelAlerta != AnalizadorPrenomina.Critica)
                throw new Exception("Neto negativo y salario bajo el mínimo son críticos.");
            if (variacion.NivelAlerta != AnalizadorPrenomina.Aviso || variacion.Alertas.Split('\n').Length != 3)
                throw new Exception("Sin días, descuentos > 50% y variación de -50% deben ser 3 avisos: " + variacion.Alertas);
        }

        private static void EtapasFlujoNomina()
        {
            var esperado = new Dictionary<string, int>
            {
                { string.Empty, FlujoNomina.PasoPeriodo },
                { EstatusPeriodo.Creado, FlujoNomina.PasoIncidencias },
                { EstatusPeriodo.Prenomina, FlujoNomina.PasoRevision },
                { EstatusPeriodo.Calculado, FlujoNomina.PasoCierre },
                { EstatusPeriodo.Autorizado, FlujoNomina.PasoCierre },
                { EstatusPeriodo.Cerrado, FlujoNomina.PasoTimbrado },
                { EstatusPeriodo.Timbrado, FlujoNomina.Terminado },
                { EstatusPeriodo.Cancelado, FlujoNomina.Cancelado }
            };
            foreach (KeyValuePair<string, int> caso in esperado)
                if (FlujoNomina.PasoActual(caso.Key) != caso.Value)
                    throw new Exception("Etapa incorrecta para '" + caso.Key + "'.");
            if (FlujoNomina.PasoActual(null) != FlujoNomina.PasoPeriodo ||
                FlujoNomina.SiguienteAccion(EstatusPeriodo.Calculado).IndexOf("Reabrir cálculo", StringComparison.Ordinal) < 0 ||
                FlujoNomina.SiguienteAccion(EstatusPeriodo.Cerrado).IndexOf("CFDI", StringComparison.Ordinal) < 0)
                throw new Exception("La siguiente acción sugerida no corresponde al estatus.");

            using (var formulario = new FrmProcNomina())
            {
                MethodInfo flujo = typeof(FrmProcNomina).GetMethod("ActualizarFlujo", BindingFlags.Instance | BindingFlags.NonPublic);
                flujo.Invoke(formulario, new object[] { EstatusPeriodo.Prenomina });
                Control revision = formulario.Controls.Find("lblPasoRevision", true).Single();
                Control incidencias = formulario.Controls.Find("lblPasoIncidencias", true).Single();
                if (!incidencias.Text.StartsWith("✓") || revision.Text.StartsWith("✓") || !revision.Font.Underline)
                    throw new Exception("La franja de etapas no marca concluidas y actual.");
            }
        }

        private static void TrabajadoresElegiblesYControlesNomina()
        {
            var ordinario = new PeriodoResumen
            {
                Estatus = EstatusPeriodo.Creado,
                PeriodicidadClave = "04",
                TipoPeriodo = "Quincenal"
            };
            var especial = new PeriodoResumen { PeriodicidadClave = ClavePeriodicidad.Otra };
            foreach (PeriodoResumen periodo in new[] { ordinario, especial })
            {
                bool rechazo = false;
                try
                {
                    InvocarEstatico(typeof(PrerrequisitosNomina), "ExigirEmpleadosElegibles", periodo, 0);
                }
                catch (ExcepcionNegocio ex)
                {
                    rechazo = true;
                    if (ex.Message.IndexOf("datos salariales", StringComparison.OrdinalIgnoreCase) < 0 ||
                        ex.Message.IndexOf("emplead", StringComparison.OrdinalIgnoreCase) < 0)
                        throw new Exception("El aviso debe explicar cómo corregir la falta de trabajadores: " + ex.Message);
                }
                if (!rechazo) throw new Exception("Un periodo sin trabajadores elegibles debe informar el problema.");
                if ((int)InvocarEstatico(typeof(PrerrequisitosNomina), "ExigirEmpleadosElegibles", periodo, 2) != 2)
                    throw new Exception("Un periodo con trabajadores elegibles debe conservar su cantidad.");
            }

            SinConexion(() => ConSesion(RolesSistema.SuperAdmin, () =>
            {
                using (var formulario = new FrmProcNomina())
                {
                    Type tipo = typeof(FrmProcNomina);
                    Action actualizar = () => tipo.GetMethod("ActualizarControles", BindingFlags.Instance | BindingFlags.NonPublic)
                        .Invoke(formulario, null);
                    Func<string, Control> control = nombre => formulario.Controls.Find(nombre, true).Single();
                    tipo.GetField("_periodoActual", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(formulario, ordinario);
                    actualizar();
                    if (!control("btnRecalcularPeriodo").Enabled ||
                        control("btnRecalcularPeriodo").Text != "Actualizar trabajadores")
                        throw new Exception("Un periodo abierto sin trabajadores debe permitir actualizar la lista.");
                    if (control("btnAgregarPercepcion").Enabled || control("btnAgregarDeduccion").Enabled ||
                        control("btnCargaIncidencias").Enabled || control("btnGuardarPreRecibos").Enabled ||
                        control("btnCerrarNomina").Enabled)
                        throw new Exception("No se deben operar ni cerrar recibos sin trabajadores.");

                    var trabajador = new PreReciboDTO { EmpleadoId = 1 };
                    tipo.GetField("_preRecibos", BindingFlags.Instance | BindingFlags.NonPublic)
                        .SetValue(formulario, new List<PreReciboDTO> { trabajador });
                    tipo.GetField("_preActual", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(formulario, trabajador);
                    foreach (string estatus in new[] { EstatusPeriodo.Creado, EstatusPeriodo.Prenomina })
                    {
                        ordinario.Estatus = estatus;
                        actualizar();
                        if (!control("btnRecalcularPeriodo").Enabled ||
                            control("btnRecalcularPeriodo").Text != "Recalcular Periodo" ||
                            !control("btnAgregarPercepcion").Enabled || !control("btnAgregarDeduccion").Enabled ||
                            !control("btnCargaIncidencias").Enabled || !control("btnGuardarPreRecibos").Enabled ||
                            !control("btnVistaPrevia").Enabled || !control("btnCerrarNomina").Enabled)
                            throw new Exception("Las acciones del periodo abierto con trabajador deben estar habilitadas.");
                    }

                    ordinario.Estatus = EstatusPeriodo.Cerrado;
                    actualizar();
                    if (control("btnRecalcularPeriodo").Enabled || control("btnAgregarPercepcion").Enabled ||
                        control("btnCargaIncidencias").Enabled || control("btnGuardarPreRecibos").Enabled ||
                        control("btnCerrarNomina").Enabled || !control("btnVistaPrevia").Enabled)
                        throw new Exception("Un periodo cerrado debe conservarse en solo lectura.");
                }
            }));

            SinConexion(() => ConSesion(RolesSistema.Consulta, () =>
            {
                using (var formulario = new FrmProcNomina())
                {
                    ordinario.Estatus = EstatusPeriodo.Creado;
                    Type tipo = typeof(FrmProcNomina);
                    tipo.GetField("_periodoActual", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(formulario, ordinario);
                    tipo.GetMethod("ActualizarControles", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(formulario, null);
                    if (formulario.Controls.Find("btnRecalcularPeriodo", true).Single().Enabled)
                        throw new Exception("Actualizar trabajadores debe respetar el permiso de escritura.");
                }
            }));
        }

        private static void SituacionTrabajador()
        {
            DateTime hoy = new DateTime(2026, 5, 15);
            var sinNovedad = new SituacionEmpleado
            {
                DiasVacacionesDisponibles = 12, CreditosInfonavit = 1, Prestamos = 2, SaldoCreditos = 1500m,
                Periodicidad = "Semanal", PeriodicidadConfigurada = true, DiaDescanso = 7, CalculaSeptimoDia = true
            };
            List<RenglonSituacion> renglones = EmpleadoBLL.DescribirSituacion(sinNovedad, hoy);
            string texto = string.Join("|", renglones.Select(r => r.Tema + ":" + r.Detalle));
            if (renglones.Any(r => r.Alerta) || texto.IndexOf("12 días", StringComparison.Ordinal) < 0 ||
                texto.IndexOf("INFONAVIT 1", StringComparison.Ordinal) < 0 || texto.IndexOf("Préstamos 2", StringComparison.Ordinal) < 0 ||
                texto.IndexOf("Domingo, heredado de Semanal", StringComparison.Ordinal) < 0 || texto.IndexOf("FONACOT", StringComparison.Ordinal) >= 0)
                throw new Exception("Resumen incorrecto: " + texto);

            var conAlertas = new SituacionEmpleado
            {
                IncapacidadVigenteHasta = hoy.AddDays(3), IncapacidadVigenteTipo = "Enfermedad general",
                Periodicidad = "Quincenal", PeriodicidadConfigurada = false
            };
            renglones = EmpleadoBLL.DescribirSituacion(conAlertas, hoy);
            if (!renglones.Single(r => r.Tema == "Incapacidad").Alerta || !renglones.Single(r => r.Tema == "Descanso").Alerta)
                throw new Exception("Incapacidad vigente y periodicidad sin configurar deben alertar.");
            if (EmpleadoBLL.DescribirSituacion(new SituacionEmpleado(), hoy).Single(r => r.Tema == "Descanso").Detalle.IndexOf("contrato", StringComparison.Ordinal) < 0)
                throw new Exception("Sin contrato activo debe explicarse el origen del descanso.");
        }

        private static void EditorFormulas()
        {
            ResultadoValidacionFormula valida = FormulaCatalogoBLL.Validar("MIN(@SALARIO_DIARIO * @DIAS_PAGADOS, @TOPE) + 1");
            if (!valida.Valida || !valida.Variables.SequenceEqual(new[] { "SALARIO_DIARIO", "DIAS_PAGADOS", "TOPE" }))
                throw new Exception("La expresión válida debe aceptarse con sus variables: " + valida.Mensaje);
            ResultadoValidacionFormula invalida = FormulaCatalogoBLL.Validar("(@SALARIO_DIARIO * 2");
            if (invalida.Valida || invalida.Mensaje.IndexOf("La expresión", StringComparison.Ordinal) != 0)
                throw new Exception("La expresión incompleta debe rechazarse con mensaje claro: " + invalida.Mensaje);
            if (!FormulaCatalogoBLL.Menciona("@ISR_TARIFA - 1", "ISR_TARIFA") || !FormulaCatalogoBLL.Menciona("MAX(isr_tarifa,0)", "ISR_TARIFA") ||
                FormulaCatalogoBLL.Menciona("@ISR_TARIFA_ANUAL", "ISR_TARIFA") || FormulaCatalogoBLL.Menciona("@X_ISR_TARIFA", "ISR_TARIFA"))
                throw new Exception("La detección de usos debe respetar los límites del nombre.");
        }

        private static void FiltrosListaRaya()
        {
            var recibos = new List<ReciboListado>
            {
                new ReciboListado { EmpleadoId = 1, NumeroEmpleado = "001", NombreEmpleado = "José Pérez", Departamento = "Ventas", CentroCosto = "CC1", TotalPercepciones = 1000m, TotalDeducciones = 100m, NetoPagar = 900m },
                new ReciboListado { EmpleadoId = 2, NumeroEmpleado = "002", NombreEmpleado = "Ana Ruiz", Departamento = "ventas", CentroCosto = null, TotalPercepciones = 500m, TotalDeducciones = 50m, NetoPagar = 450m },
                new ReciboListado { EmpleadoId = 3, NumeroEmpleado = "003", NombreEmpleado = "Luis Gómez", Departamento = null, CentroCosto = "CC1", TotalPercepciones = 300m, TotalDeducciones = 0m, NetoPagar = 300m }
            };
            if (FiltroListaRaya.Filtrar(recibos, "jose", null, null).Single().EmpleadoId != 1)
                throw new Exception("La búsqueda debe ignorar acentos y mayúsculas.");
            if (FiltroListaRaya.Filtrar(recibos, null, "VENTAS", FiltroListaRaya.Todos).Count != 2 ||
                FiltroListaRaya.Filtrar(recibos, null, FiltroListaRaya.Todos, FiltroListaRaya.SinCentroCosto).Single().EmpleadoId != 2)
                throw new Exception("Los filtros por departamento y centro de costo son incorrectos.");
            List<TotalGrupoListaRaya> porDepto = FiltroListaRaya.Totalizar(recibos, false);
            TotalGrupoListaRaya ventas = porDepto.Single(t => string.Equals(t.Grupo, "Ventas", StringComparison.OrdinalIgnoreCase));
            if (porDepto.Count != 2 || ventas.Trabajadores != 2 || ventas.Neto != 1350m ||
                porDepto.Single(t => t.Grupo == FiltroListaRaya.SinDepartamento).Percepciones != 300m)
                throw new Exception("Los subtotales por departamento son incorrectos.");
        }
    }
}
