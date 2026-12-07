using NomiMex.Datos;
using NomiMex.Entidades.Catalogos;
using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace NomiMex.Negocio
{
    public class CatalogoSatBLL : BllBase
    {
        private readonly CatalogoSatDAL _dal = new CatalogoSatDAL();

        private static readonly List<CatalogoSatDescriptor> Catalogos = new List<CatalogoSatDescriptor>
        {
            // --- CATÁLOGOS DE NÓMINA 1.2 ---
            Definir("TIPO_PERCEPCION",    "c_TipoPercepcion - Tipo de Percepción",       "dbo.CatSatTipoPercepcion",    "TipoPercepcionId"),
            Definir("TIPO_DEDUCCION",     "c_TipoDeduccion - Tipo de Deducción",         "dbo.CatSatTipoDeduccion",     "TipoDeduccionId"),
            Definir("TIPO_OTRO_PAGO",     "c_TipoOtroPago - Tipo de Otro Pago",          "dbo.CatSatTipoOtroPago",      "TipoOtroPagoId"),
            Definir("TIPO_NOMINA",        "c_TipoNomina - Tipo de Nómina",               "dbo.CatSatTipoNomina",        "TipoNominaId"),
            Definir("PERIODICIDAD_PAGO",  "c_PeriodicidadPago - Periodicidad de Pago",   "dbo.CatSatPeriodicidadPago",  "PeriodicidadPagoId"),
            Definir("TIPO_CONTRATO",      "c_TipoContrato - Tipo de Contrato",           "dbo.CatSatTipoContrato",      "TipoContratoId"),
            Definir("TIPO_JORNADA",       "c_TipoJornada - Tipo de Jornada",             "dbo.CatSatTipoJornada",       "TipoJornadaId"),
            Definir("TIPO_REGIMEN",       "c_TipoRegimen - Tipo de Régimen",             "dbo.CatSatTipoRegimen",       "TipoRegimenId"),
            Definir("RIESGO_PUESTO",      "c_RiesgoPuesto - Riesgo de Puesto (IMSS)",    "dbo.CatSatRiesgoPuesto",      "RiesgoPuestoId"),
            Definir("TIPO_HORAS",         "c_TipoHoras - Tipo de Horas Extra",           "dbo.CatSatTipoHoras",         "TipoHorasId"),
            Definir("TIPO_INCAPACIDAD",   "c_TipoIncapacidad - Tipo de Incapacidad",     "dbo.CatSatTipoIncapacidad",   "TipoIncapacidadId"),
            Definir("ORIGEN_RECURSO",     "c_OrigenRecurso - Origen del Recurso",        "dbo.CatSatOrigenRecurso",     "OrigenRecursoId"),
            DefinirBanco(),

            // --- CATÁLOGOS DE CFDI 4.0 Y GEOGRÁFICOS ---
            Definir("REGIMEN_FISCAL",     "c_RegimenFiscal - Régimen Fiscal",            "dbo.CatSatRegimenFiscal",     "RegimenFiscalId"),
            DefinirClaveNatural("USO_CFDI",           "c_UsoCFDI - Uso de CFDI",                     "dbo.CatSatUsoCFDI"),
            DefinirClaveNatural("TIPO_COMPROBANTE",   "c_TipoDeComprobante - Tipo de Comprobante",   "dbo.CatSatTipoDeComprobante"),
            DefinirClaveNatural("METODO_PAGO",        "c_MetodoPago - Método de Pago",               "dbo.CatSatMetodoPago"),
            DefinirClaveNatural("FORMA_PAGO",         "c_FormaPago - Forma de Pago",                 "dbo.CatSatFormaPago"),
            DefinirClaveNatural("MONEDA",             "c_Moneda - Moneda",                           "dbo.CatSatMoneda"),
            DefinirClaveNatural("EXPORTACION",        "c_Exportacion - Exportación",                 "dbo.CatSatExportacion"),
            DefinirClaveNatural("OBJETO_IMP",         "c_ObjetoImp - Objeto de Impuesto",            "dbo.CatSatObjetoImp"),
            DefinirClaveNatural("TIPO_RELACION",      "c_TipoRelacion - Tipo de Relación",           "dbo.CatSatTipoRelacion"),
            Definir("MOTIVO_CANCELACION", "c_MotivoCancelacion - Motivo de Cancelación", "dbo.CatSatMotivoCancelacion", "MotivoCancelacionId"),
            DefinirClaveNatural("CLAVE_PROD_SERV",    "c_ClaveProdServ - Productos y Servicios",     "dbo.CatSatClaveProdServ"),
            DefinirClaveUnidad(),
            DefinirClaveNatural("PAIS",               "c_Pais - Países",                             "dbo.CatSatPais"),
            DefinirEstado(),
            DefinirCodigoPostal()
        };

        private static CatalogoSatDescriptor Definir(string clave, string nombre, string tabla, string columnaId)
        {
            return new CatalogoSatDescriptor
            {
                Clave = clave,
                Nombre = nombre,
                Tabla = tabla,
                ColumnaId = columnaId,
                ColumnaClave = "Clave",
                ColumnaDescripcion = "Descripcion",
                TieneVigencia = true,
                TieneActivo = true
            };
        }

        private static CatalogoSatDescriptor DefinirClaveNatural(string clave, string nombre, string tabla)
        {
            return new CatalogoSatDescriptor
            {
                Clave = clave,
                Nombre = nombre,
                Tabla = tabla,
                ColumnaId = null, // La llave primaria es la propia columna Clave
                ColumnaClave = "Clave",
                ColumnaDescripcion = "Descripcion",
                TieneVigencia = true,
                TieneActivo = true
            };
        }

        private static CatalogoSatDescriptor DefinirBanco()
        {
            CatalogoSatDescriptor banco = Definir("BANCO", "c_Banco - Bancos", "dbo.CatSatBanco", "BancoId");
            banco.ColumnaTextoExtra = "RazonSocial";
            return banco;
        }

        private static CatalogoSatDescriptor DefinirClaveUnidad()
        {
            return new CatalogoSatDescriptor
            {
                Clave = "CLAVE_UNIDAD",
                Nombre = "c_ClaveUnidad - Claves de Unidad",
                Tabla = "dbo.CatSatClaveUnidad",
                ColumnaId = null,
                ColumnaClave = "Clave",
                ColumnaDescripcion = "Nombre", // En SQL esta columna se llama Nombre
                ColumnaTextoExtra = "Descripcion",
                TieneVigencia = true,
                TieneActivo = true
            };
        }

        private static CatalogoSatDescriptor DefinirEstado()
        {
            return new CatalogoSatDescriptor
            {
                Clave = "ESTADO",
                Nombre = "c_Estado - Estados / Entidades Federativas",
                Tabla = "dbo.CatSatEstado",
                ColumnaId = null,
                ColumnaClave = "Clave",
                ColumnaDescripcion = "Descripcion",
                TieneVigencia = true,
                TieneActivo = true
            };
        }

        private static CatalogoSatDescriptor DefinirCodigoPostal()
        {
            return new CatalogoSatDescriptor
            {
                Clave = "CODIGO_POSTAL",
                Nombre = "c_CodigoPostal - Códigos Postales",
                Tabla = "dbo.CatSatCodigoPostal",
                ColumnaId = null,
                ColumnaClave = "Clave",
                ColumnaDescripcion = "ClaveEstado", // CatSatCodigoPostal no tiene Descripcion; usa ClaveEstado
                TieneVigencia = true,
                TieneActivo = true
            };
        }

        public List<CatalogoSatOpcion> ListarCatalogos()
        {
            ControlAcceso.Exigir(ModuloSistema.Configuracion, AccionSistema.Consultar);
            return Catalogos.Select(c => new CatalogoSatOpcion { Clave = c.Clave, Nombre = c.Nombre }).ToList();
        }

        public DataTable ObtenerDatos(string claveCatalogo)
        {
            ControlAcceso.Exigir(ModuloSistema.Configuracion, AccionSistema.Consultar);
            CatalogoSatDescriptor catalogo = Buscar(claveCatalogo);
            return Ejecutar(() => _dal.Consultar(catalogo));
        }

        /// <summary>Lee, valida y aplica el archivo en un solo paso (sin vista previa).</summary>
        public ResultadoImportacionSat ImportarActualizacion(string claveCatalogo, string rutaArchivo)
        {
            return AplicarImportacion(PrevisualizarImportacion(claveCatalogo, rutaArchivo));
        }

        /// <summary>
        /// Lee y valida el archivo del SAT y lo compara contra el catálogo actual sin modificar la base de datos:
        /// clasifica cada renglón como nuevo, modificado o sin cambios y cuenta los registros activos ausentes del archivo.
        /// </summary>
        public VistaPreviaImportacionSat PrevisualizarImportacion(string claveCatalogo, string rutaArchivo)
        {
            ControlAcceso.Exigir(ModuloSistema.Configuracion, AccionSistema.Escribir);
            CatalogoSatDescriptor catalogo = Buscar(claveCatalogo);
            ValidarArchivo(rutaArchivo);
            ExigirImportacionCompatible(catalogo);

            var vista = new VistaPreviaImportacionSat { ClaveCatalogo = catalogo.Clave, Catalogo = catalogo.Nombre };
            vista.Lectura = new ResultadoImportacionSat { Catalogo = catalogo.Nombre };
            DataTable entrantes;

            if (catalogo.Clave == "CODIGO_POSTAL")
            {
                const string encabezado = "c_CodigoPostal";
                DataTable parte1 = LeerHoja(rutaArchivo, "c_CodigoPostal_Parte_1", encabezado);
                DataTable parte2 = LeerHoja(rutaArchivo, "c_CodigoPostal_Parte_2", encabezado);
                vista.Tabla = MapearCodigosPostales(parte1, parte2, vista.Lectura);
                if (vista.Tabla.Rows.Count == 0) throw new ExcepcionNegocio("El archivo no contiene códigos postales válidos.");
                entrantes = vista.Tabla;
            }
            else if (catalogo.Clave == "CLAVE_PROD_SERV")
            {
                vista.Tabla = MapearProductos(LeerHoja(rutaArchivo, "c_ClaveProdServ", "c_ClaveProdServ"), vista.Lectura);
                if (vista.Tabla.Rows.Count == 0) throw new ExcepcionNegocio("El archivo no contiene productos o servicios.");
                entrantes = vista.Tabla;
            }
            else
            {
                string nombreHoja = catalogo.Nombre.Split(new[] { " - " }, StringSplitOptions.None)[0];
                vista.Filas = Mapear(LeerHoja(rutaArchivo, nombreHoja, nombreHoja), catalogo, vista.Lectura);
                if (vista.Filas.Count == 0)
                {
                    throw new ExcepcionNegocio("El archivo no contiene renglones válidos para el catálogo " + catalogo.Nombre +
                        ". Verifique que corresponde al catálogo seleccionado.");
                }
                entrantes = TablaComparable(catalogo, vista.Filas);
            }

            DataTable actual = Ejecutar(() => _dal.Consultar(catalogo));
            CompararConActual(vista, actual, entrantes, catalogo.ColumnaDescripcion, catalogo.Clave == "ESTADO");
            return vista;
        }

        /// <summary>Aplica en una sola transacción los renglones ya validados en la vista previa.</summary>
        public ResultadoImportacionSat AplicarImportacion(VistaPreviaImportacionSat vista)
        {
            ControlAcceso.Exigir(ModuloSistema.Configuracion, AccionSistema.Escribir);
            if (vista == null) throw new ExcepcionNegocio("No hay una vista previa de importación que aplicar.");
            if (vista.Aplicada) throw new ExcepcionNegocio("Esta vista previa ya se aplicó. Vuelva a seleccionar el archivo.");
            CatalogoSatDescriptor catalogo = Buscar(vista.ClaveCatalogo);
            ExigirImportacionCompatible(catalogo);

            int[] conteos;
            if (catalogo.Clave == "CODIGO_POSTAL" && vista.Tabla != null)
                conteos = Ejecutar(() => _dal.ActualizarCodigosPostales(vista.Tabla));
            else if (catalogo.Clave == "CLAVE_PROD_SERV" && vista.Tabla != null)
                conteos = Ejecutar(() => _dal.ActualizarProductos(vista.Tabla));
            else if (vista.Filas != null && vista.Filas.Count > 0)
                conteos = Ejecutar(() => _dal.ActualizarMasivo(catalogo, vista.Filas));
            else
                throw new ExcepcionNegocio("La vista previa no contiene renglones que aplicar.");

            vista.Aplicada = true;
            vista.Lectura.Insertados = conteos[0];
            vista.Lectura.Actualizados = conteos[1];
            return vista.Lectura;
        }

        private static void ValidarArchivo(string rutaArchivo)
        {
            if (string.IsNullOrWhiteSpace(rutaArchivo) || !File.Exists(rutaArchivo))
            {
                throw new ExcepcionNegocio("No se encontró el archivo seleccionado.");
            }
            if (!rutaArchivo.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) &&
                !rutaArchivo.EndsWith(".xls", StringComparison.OrdinalIgnoreCase))
            {
                throw new ExcepcionNegocio("El archivo debe tener extensión .xls o .xlsx (Excel publicado por el SAT).");
            }
        }

        /// <summary>
        /// Convierte los renglones mapeados a una tabla con los mismos nombres de columna del catálogo en la base
        /// y con los mismos valores que escribirá <see cref="CatalogoSatDAL.ActualizarMasivo"/>.
        /// </summary>
        private static DataTable TablaComparable(CatalogoSatDescriptor catalogo, List<CatalogoSatFila> filas)
        {
            var tabla = new DataTable();
            foreach (CatalogoSatFila fila in filas)
            {
                if (fila == null || string.IsNullOrWhiteSpace(fila.Clave)) continue;
                var valores = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase)
                {
                    { catalogo.ColumnaClave, fila.Clave.Trim() },
                    { catalogo.ColumnaDescripcion, fila.Descripcion ?? string.Empty }
                };
                if (catalogo.Clave == "ESTADO") valores["ClavePais"] = fila.ClavePais;
                if (catalogo.Clave == "REGIMEN_FISCAL" || catalogo.Clave == "USO_CFDI")
                {
                    valores["AplicaPersonaFisica"] = fila.AplicaPersonaFisica;
                    valores["AplicaPersonaMoral"] = fila.AplicaPersonaMoral;
                }
                if (catalogo.Clave == "FORMA_PAGO" && fila.FormaPago != null)
                {
                    CatalogoSatFormaPago f = fila.FormaPago;
                    valores["Bancarizado"] = f.Bancarizado;
                    valores["NumeroOperacion"] = f.NumeroOperacion;
                    valores["RFCEmisorCuentaOrdenante"] = f.RFCEmisorCuentaOrdenante;
                    valores["CuentaOrdenante"] = f.CuentaOrdenante;
                    valores["PatronCuentaOrdenante"] = f.PatronCuentaOrdenante;
                    valores["RFCEmisorCuentaBeneficiario"] = f.RFCEmisorCuentaBeneficiario;
                    valores["CuentaBeneficiario"] = f.CuentaBeneficiario;
                    valores["PatronCuentaBeneficiario"] = f.PatronCuentaBeneficiario;
                    valores["TipoCadenaPago"] = f.TipoCadenaPago;
                    valores["NombreBancoEmisorExtranjero"] = f.NombreBancoEmisorExtranjero;
                }
                if (catalogo.Clave == "PAIS" && fila.Pais != null)
                {
                    valores["FormatoCodigoPostal"] = fila.Pais.FormatoCodigoPostal;
                    valores["FormatoRegistroIdentidadTributaria"] = fila.Pais.FormatoRegistroIdentidadTributaria;
                    valores["ValidacionRegistroIdentidadTributaria"] = fila.Pais.ValidacionRegistroIdentidadTributaria;
                    valores["Agrupaciones"] = fila.Pais.Agrupaciones;
                }
                if (catalogo.Clave == "MONEDA")
                {
                    valores["Decimales"] = fila.DecimalesMoneda;
                    valores["PorcentajeVariacion"] = fila.PorcentajeVariacionMoneda;
                }
                if (catalogo.Clave == "CLAVE_UNIDAD")
                {
                    valores["Nota"] = string.IsNullOrEmpty(fila.NotaUnidad) ? null : fila.NotaUnidad;
                    valores["Simbolo"] = string.IsNullOrEmpty(fila.SimboloUnidad) ? null : fila.SimboloUnidad;
                }
                if (catalogo.Clave == "TIPO_COMPROBANTE")
                {
                    valores["ValorMaximo"] = fila.ValorMaximoComprobante;
                    valores["ValorMaximoNS"] = fila.ValorMaximoNS;
                    valores["ValorMaximoNdS"] = fila.ValorMaximoNdS;
                }
                if (!string.IsNullOrWhiteSpace(catalogo.ColumnaTextoExtra))
                {
                    valores[catalogo.ColumnaTextoExtra] = catalogo.Clave == "CLAVE_UNIDAD"
                        ? (string.IsNullOrWhiteSpace(fila.TextoExtra) ? null : fila.TextoExtra.Trim())
                        : (string.IsNullOrWhiteSpace(fila.TextoExtra) ? (fila.Descripcion ?? string.Empty) : fila.TextoExtra.Trim());
                }
                if (catalogo.TieneVigencia)
                {
                    valores["FechaInicioVigencia"] = fila.InicioVigencia.HasValue ? (object)fila.InicioVigencia.Value.Date : null;
                    valores["FechaFinVigencia"] = fila.FinVigencia.HasValue ? (object)fila.FinVigencia.Value.Date : null;
                }
                if (catalogo.TieneActivo) valores["Activo"] = fila.Activo;

                DataRow renglon = tabla.NewRow();
                foreach (KeyValuePair<string, object> par in valores)
                {
                    if (!tabla.Columns.Contains(par.Key)) tabla.Columns.Add(par.Key, typeof(object));
                    renglon[par.Key] = par.Value ?? DBNull.Value;
                }
                tabla.Rows.Add(renglon);
            }
            return tabla;
        }

        /// <summary>
        /// Clasifica cada renglón entrante contra el catálogo actual comparando solo las columnas que existen en ambas tablas.
        /// La columna "Clave" (más "ClavePais" en estados) identifica el registro. Las claves repetidas en el archivo se
        /// comparan contra la aparición anterior, igual que las aplicaría la actualización.
        /// </summary>
        internal static void CompararConActual(
            VistaPreviaImportacionSat vista,
            DataTable actual,
            DataTable entrantes,
            string columnaDescripcion,
            bool clavePorPais)
        {
            List<string> columnas = entrantes.Columns.Cast<DataColumn>()
                .Select(c => c.ColumnName)
                .Where(c => actual.Columns.Contains(c))
                .ToList();
            bool tieneActivo = actual.Columns.Contains("Activo");

            var existentes = new Dictionary<string, Dictionary<string, string>>(StringComparer.Ordinal);
            var activos = new HashSet<string>(StringComparer.Ordinal);
            foreach (DataRow renglon in actual.Rows)
            {
                string llave = Llave(renglon, clavePorPais);
                var valores = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (string columna in columnas) valores[columna] = Normalizar(renglon[columna]);
                existentes[llave] = valores;
                if (!tieneActivo || Normalizar(renglon["Activo"]) == "1") activos.Add(llave);
            }

            var vistos = new HashSet<string>(StringComparer.Ordinal);
            foreach (DataRow renglon in entrantes.Rows)
            {
                string llave = Llave(renglon, clavePorPais);
                var nuevos = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (string columna in columnas) nuevos[columna] = Normalizar(renglon[columna]);

                Dictionary<string, string> anteriores;
                CambioCatalogoSat cambio = null;
                string descripcionNueva = DescripcionDe(nuevos, renglon, columnaDescripcion);
                if (!existentes.TryGetValue(llave, out anteriores))
                {
                    vista.Nuevos++;
                    cambio = new CambioCatalogoSat
                    {
                        Tipo = CambioCatalogoSat.Nuevo,
                        Clave = Convert.ToString(renglon["Clave"], CultureInfo.InvariantCulture),
                        DescripcionNueva = descripcionNueva,
                        Detalle = string.Empty
                    };
                }
                else
                {
                    var diferencias = new List<string>();
                    foreach (string columna in columnas)
                    {
                        if (!string.Equals(anteriores[columna], nuevos[columna], StringComparison.Ordinal))
                            diferencias.Add(columna + ": «" + Recortar(anteriores[columna]) + "» → «" + Recortar(nuevos[columna]) + "»");
                    }
                    if (diferencias.Count == 0)
                    {
                        vista.SinCambios++;
                    }
                    else
                    {
                        vista.Modificados++;
                        cambio = new CambioCatalogoSat
                        {
                            Tipo = CambioCatalogoSat.Modificado,
                            Clave = Convert.ToString(renglon["Clave"], CultureInfo.InvariantCulture),
                            DescripcionActual = DescripcionDe(anteriores, null, columnaDescripcion),
                            DescripcionNueva = descripcionNueva,
                            Detalle = string.Join("; ", diferencias)
                        };
                    }
                }

                if (cambio != null && vista.Cambios.Count < VistaPreviaImportacionSat.MaximoCambiosListados)
                    vista.Cambios.Add(cambio);
                existentes[llave] = nuevos;
                vistos.Add(llave);
            }

            vista.AusentesEnArchivo = activos.Count(l => !vistos.Contains(l));
        }

        private static string Llave(DataRow renglon, bool clavePorPais)
        {
            string clave = Normalizar(renglon["Clave"]);
            return clavePorPais ? clave + "|" + Normalizar(renglon["ClavePais"]) : clave;
        }

        private static string DescripcionDe(Dictionary<string, string> valores, DataRow renglon, string columnaDescripcion)
        {
            string descripcion;
            if (valores.TryGetValue(columnaDescripcion ?? string.Empty, out descripcion)) return descripcion;
            if (renglon != null && renglon.Table.Columns.Contains(columnaDescripcion ?? string.Empty))
                return Normalizar(renglon[columnaDescripcion]);
            return string.Empty;
        }

        private static string Recortar(string valor)
        {
            return valor.Length <= 80 ? valor : valor.Substring(0, 77) + "...";
        }

        /// <summary>Representación textual estable para comparar valores de Excel y de SQL Server sin falsos cambios.</summary>
        internal static string Normalizar(object valor)
        {
            if (valor == null || valor == DBNull.Value) return string.Empty;
            if (valor is bool) return (bool)valor ? "1" : "0";
            if (valor is DateTime) return ((DateTime)valor).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            if (valor is decimal) return ((decimal)valor).ToString("0.############################", CultureInfo.InvariantCulture);
            if (valor is double || valor is float)
                return Convert.ToDecimal(valor, CultureInfo.InvariantCulture).ToString("0.############################", CultureInfo.InvariantCulture);
            if (valor is byte || valor is short || valor is int || valor is long)
                return Convert.ToInt64(valor, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
            return Convert.ToString(valor, CultureInfo.InvariantCulture).Trim();
        }

        private static void ExigirImportacionCompatible(CatalogoSatDescriptor catalogo)
        {
            switch (catalogo.Clave)
            {
                case "ESTADO":
                case "EXPORTACION":
                case "METODO_PAGO":
                case "OBJETO_IMP":
                case "TIPO_RELACION":
                case "CODIGO_POSTAL":
                case "TIPO_PERCEPCION":
                case "TIPO_DEDUCCION":
                case "TIPO_OTRO_PAGO":
                case "TIPO_NOMINA":
                case "PERIODICIDAD_PAGO":
                case "TIPO_CONTRATO":
                case "TIPO_JORNADA":
                case "TIPO_REGIMEN":
                case "RIESGO_PUESTO":
                case "TIPO_HORAS":
                case "TIPO_INCAPACIDAD":
                case "ORIGEN_RECURSO":
                case "BANCO":
                case "REGIMEN_FISCAL":
                case "FORMA_PAGO":
                case "PAIS":
                case "MONEDA":
                case "CLAVE_UNIDAD":
                case "TIPO_COMPROBANTE":
                case "USO_CFDI":
                case "CLAVE_PROD_SERV":
                    return;
                default:
                    throw new ExcepcionNegocio("La importación de " + catalogo.Nombre +
                        " aún no está habilitada: requiere validar sus columnas específicas antes de modificar el catálogo.");
            }
        }

        private static DataTable LeerHoja(string rutaArchivo, string nombreHoja, string encabezado)
        {
            try
            {
                return rutaArchivo.EndsWith(".xls", StringComparison.OrdinalIgnoreCase)
                    ? LectorExcelXls.LeerHoja(rutaArchivo, nombreHoja, encabezado)
                    : LectorExcelSat.LeerHoja(rutaArchivo, nombreHoja, encabezado);
            }
            catch (ExcepcionNegocio)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ExcepcionNegocio("No fue posible leer el archivo de Excel. Asegúrese de que no esté abierto " +
                    "y que sea un archivo Excel válido.", ex, true);
            }
        }

        private static DataTable MapearCodigosPostales(DataTable parte1, DataTable parte2, ResultadoImportacionSat resultado)
        {
            DataTable filas = CrearTablaCodigosPostales();
            HashSet<string> clavesVistas = new HashSet<string>(StringComparer.Ordinal);
            MapearParteCodigoPostal(parte1, "c_CodigoPostal_Parte_1", filas, clavesVistas, resultado);
            MapearParteCodigoPostal(parte2, "c_CodigoPostal_Parte_2", filas, clavesVistas, resultado);
            return filas;
        }

        private static DataTable CrearTablaCodigosPostales()
        {
            DataTable filas = new DataTable();
            filas.Columns.Add("Clave", typeof(string));
            filas.Columns.Add("ClaveEstado", typeof(string));
            filas.Columns.Add("ClavePais", typeof(string));
            filas.Columns.Add("ClaveMunicipio", typeof(string));
            filas.Columns.Add("ClaveLocalidad", typeof(string));
            filas.Columns.Add("EstimuloFranjaFronteriza", typeof(byte));
            filas.Columns.Add("FechaInicioVigencia", typeof(DateTime));
            filas.Columns.Add("FechaFinVigencia", typeof(DateTime));
            filas.Columns.Add("DescripcionHusoHorario", typeof(string));
            filas.Columns.Add("MesInicioHorarioVerano", typeof(string));
            filas.Columns.Add("DiaInicioHorarioVerano", typeof(string));
            filas.Columns.Add("DiaSemanaInicioHorarioVerano", typeof(string));
            filas.Columns.Add("DiferenciaHorariaVerano", typeof(string));
            filas.Columns.Add("MesInicioHorarioInvierno", typeof(string));
            filas.Columns.Add("DiaInicioHorarioInvierno", typeof(string));
            filas.Columns.Add("DiaSemanaInicioHorarioInvierno", typeof(string));
            filas.Columns.Add("DiferenciaHorariaInvierno", typeof(string));
            filas.Columns.Add("Activo", typeof(bool));
            return filas;
        }

        private static void MapearParteCodigoPostal(
            DataTable hoja,
            string nombreHoja,
            DataTable filas,
            HashSet<string> clavesVistas,
            ResultadoImportacionSat resultado)
        {
            string[] encabezados =
            {
                "c_CodigoPostal", "c_Estado", "c_Municipio", "c_Localidad",
                "Estímulo Franja Fronteriza", "Fecha inicio de vigencia", "Fecha fin de vigencia",
                "Referencias del Huso Horario"
            };
            string[] encabezadosHuso =
            {
                "Descripción del Huso Horario", "Mes_Inicio_Horario_Verano",
                "Día_Inicio_Horario_Verano", "Día_Inicio_Horario_Verano", "Diferencia_Horaria_Verano",
                "Mes_Inicio_Horario_Invierno", "Día_Inicio_Horario_Invierno",
                "Día_Inicio_Horario_Invierno", "Diferencia_Horaria_Invierno"
            };
            if (hoja == null || hoja.Columns.Count < 16)
            {
                throw new ExcepcionNegocio("La hoja " + nombreHoja + " no contiene todas las columnas requeridas.");
            }
            for (int i = 0; i < encabezados.Length; i++)
            {
                if (Normalizar(hoja.Columns[i].ColumnName) != Normalizar(encabezados[i]))
                {
                    throw new ExcepcionNegocio("La hoja " + nombreHoja + " no coincide con el formato oficial de códigos postales.");
                }
            }

            bool encabezadoHusoHorarioEncontrado = false;
            foreach (DataRow renglon in hoja.Rows)
            {
                resultado.RenglonesLeidos++;
                string claveOriginal = Valor(renglon, 0).Trim();
                if (claveOriginal.Length == 0)
                {
                    if (!encabezadoHusoHorarioEncontrado)
                    {
                        for (int i = 0; i < encabezadosHuso.Length; i++)
                        {
                            if (Normalizar(Valor(renglon, i + 7)) != Normalizar(encabezadosHuso[i]))
                                throw new ExcepcionNegocio("La hoja " + nombreHoja +
                                    " no contiene los encabezados de huso horario esperados.");
                        }
                        encabezadoHusoHorarioEncontrado = true;
                        continue;
                    }
                    throw new ExcepcionNegocio("Renglón " + resultado.RenglonesLeidos +
                        " de " + nombreHoja + ": falta el código postal.");
                }

                if (!encabezadoHusoHorarioEncontrado)
                    throw new ExcepcionNegocio("La hoja " + nombreHoja + " no contiene el encabezado del huso horario esperado antes de los datos.");

                if (nombreHoja == "c_CodigoPostal_Parte_1" &&
                    Normalizar(claveOriginal) == "continuaenccodigopostal2")
                {
                    continue;
                }

                string clave = NormalizarCodigoPostal(claveOriginal, resultado.RenglonesLeidos);
                string estado = Valor(renglon, 1).Trim();
                string estimuloTexto = Valor(renglon, 4).Trim();
                decimal estimulo;
                DateTime? inicio = ParsearFecha(Valor(renglon, 5));
                DateTime? fin = ParsearFecha(Valor(renglon, 6));
                if (!Regex.IsMatch(estado, @"^[A-Z]{3}$") ||
                    !decimal.TryParse(estimuloTexto, NumberStyles.Number, CultureInfo.InvariantCulture, out estimulo) ||
                    (estimulo != 0m && estimulo != 1m && estimulo != 2m) ||
                    !inicio.HasValue ||
                    (!string.IsNullOrWhiteSpace(Valor(renglon, 6)) && !fin.HasValue) ||
                    (fin.HasValue && fin.Value.Date < inicio.Value.Date))
                {
                    throw new ExcepcionNegocio("Renglón " + resultado.RenglonesLeidos + " de " + nombreHoja +
                        ": código postal, estado, estímulo o vigencia inválidos.");
                }
                if (!clavesVistas.Add(clave))
                {
                    throw new ExcepcionNegocio("El código postal " + clave + " está duplicado entre las hojas del archivo.");
                }

                DataRow fila = filas.NewRow();
                fila["Clave"] = clave;
                fila["ClaveEstado"] = estado;
                fila["ClavePais"] = "MEX";
                fila["ClaveMunicipio"] = NormalizarClaveGeografica(Valor(renglon, 2), 3, "municipio", resultado.RenglonesLeidos);
                fila["ClaveLocalidad"] = NormalizarClaveGeografica(Valor(renglon, 3), 2, "localidad", resultado.RenglonesLeidos);
                fila["EstimuloFranjaFronteriza"] = decimal.ToByte(estimulo);
                fila["FechaInicioVigencia"] = inicio.Value.Date;
                fila["FechaFinVigencia"] = fin.HasValue ? (object)fin.Value.Date : DBNull.Value;
                fila["DescripcionHusoHorario"] = ValorOpcional(renglon, 7);
                fila["MesInicioHorarioVerano"] = ValorOpcional(renglon, 8);
                fila["DiaInicioHorarioVerano"] = ValorOpcional(renglon, 9);
                fila["DiaSemanaInicioHorarioVerano"] = ValorOpcional(renglon, 10);
                fila["DiferenciaHorariaVerano"] = ValorOpcional(renglon, 11);
                fila["MesInicioHorarioInvierno"] = ValorOpcional(renglon, 12);
                fila["DiaInicioHorarioInvierno"] = ValorOpcional(renglon, 13);
                fila["DiaSemanaInicioHorarioInvierno"] = ValorOpcional(renglon, 14);
                fila["DiferenciaHorariaInvierno"] = ValorOpcional(renglon, 15);
                fila["Activo"] = !fin.HasValue || fin.Value.Date >= DateTime.Today;
                filas.Rows.Add(fila);
            }

            if (!encabezadoHusoHorarioEncontrado)
            {
                throw new ExcepcionNegocio("La hoja " + nombreHoja + " no contiene el encabezado del huso horario esperado.");
            }
        }

        private static string NormalizarCodigoPostal(string valor, int renglon)
        {
            if (Regex.IsMatch(valor, @"^[0-9]{5}$"))
                return valor;
            if (Regex.IsMatch(valor, @"^[0-9]{1,5}\.0+$"))
                return valor.Substring(0, valor.IndexOf('.')).PadLeft(5, '0');
            throw new ExcepcionNegocio("Renglón " + renglon +
                ": el código postal debe conservar sus cinco dígitos, incluidos los ceros iniciales.");
        }

        private static object NormalizarClaveGeografica(string valor, int longitud, string nombre, int renglon)
        {
            valor = valor.Trim();
            if (valor.Length == 0)
                return DBNull.Value;

            if (Regex.IsMatch(valor, "^[0-9]{" + longitud + "}$"))
                return valor;
            if (Regex.IsMatch(valor, "^[0-9]{1," + longitud + @"}\.0+$"))
                return valor.Substring(0, valor.IndexOf('.')).PadLeft(longitud, '0');

            throw new ExcepcionNegocio("Renglón " + renglon + ": la clave de " + nombre +
                " debe conservar sus " + longitud + " dígitos.");
        }

        private static object ValorOpcional(DataRow renglon, int columna)
        {
            string valor = Valor(renglon, columna).Trim();
            return valor.Length == 0 ? (object)DBNull.Value : valor;
        }

        private static DataTable MapearProductos(DataTable hoja, ResultadoImportacionSat resultado)
        {
            string[] nombres = { "c_ClaveProdServ", "Descripción", "Incluir IVA trasladado", "Incluir IEPS trasladado",
                "Complemento que debe incluir", "FechaInicioVigencia", "FechaFinVigencia",
                "Estímulo Franja Fronteriza", "Palabras similares" };
            int[] indices = nombres.Select(n => BuscarColumna(hoja, n)).ToArray();
            if (indices.Any(i => i < 0)) throw new ExcepcionNegocio("La hoja c_ClaveProdServ no contiene todas las columnas requeridas.");
            var filas = new DataTable();
            foreach (string campo in new[] { "Clave", "Descripcion", "IncluirIVATrasladado", "IncluirIEPSTrasladado", "ComplementoDebeIncluir" })
                filas.Columns.Add(campo, typeof(string));
            filas.Columns.Add("FechaInicioVigencia", typeof(DateTime));
            filas.Columns.Add("FechaFinVigencia", typeof(DateTime));
            filas.Columns.Add("EstimuloFranjaFronteriza", typeof(bool));
            filas.Columns.Add("PalabrasSimilares", typeof(string));
            filas.Columns.Add("Activo", typeof(bool));
            var claves = new HashSet<string>(StringComparer.Ordinal);
            foreach (DataRow origen in hoja.Rows)
            {
                resultado.RenglonesLeidos++;
                string clave = Valor(origen, indices[0]).Trim();
                if (Regex.IsMatch(clave, @"^[0-9]+(?:\.[0-9]+)?[Ee][+-]?[0-9]+$") || Regex.IsMatch(clave, @"^[0-9]+\.0+$"))
                {
                    decimal numero;
                    if (!decimal.TryParse(clave, NumberStyles.Float, CultureInfo.InvariantCulture, out numero) ||
                        numero < 0m || numero > 99999999m || decimal.Truncate(numero) != numero)
                        throw new ExcepcionNegocio("Renglón " + resultado.RenglonesLeidos + ": clave de producto inválida.");
                    clave = numero.ToString("00000000", CultureInfo.InvariantCulture);
                }
                string descripcion = Valor(origen, indices[1]).Trim();
                string iva = Valor(origen, indices[2]).Trim();
                string ieps = Valor(origen, indices[3]).Trim();
                string complemento = Valor(origen, indices[4]).Trim();
                string textoFin = Valor(origen, indices[6]).Trim();
                DateTime? inicio = ParsearFecha(Valor(origen, indices[5]));
                DateTime? fin = ParsearFecha(textoFin);
                decimal estimulo;
                if (!Regex.IsMatch(clave, @"^[0-9]{8}$") || !claves.Add(clave) ||
                    descripcion.Length == 0 || descripcion.Length > 500 || iva.Length == 0 || iva.Length > 30 ||
                    ieps.Length == 0 || ieps.Length > 30 || complemento.Length > 500 ||
                    !inicio.HasValue || (textoFin.Length > 0 && !fin.HasValue) ||
                    (fin.HasValue && fin.Value.Date < inicio.Value.Date) ||
                    !decimal.TryParse(Valor(origen, indices[7]).Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out estimulo) ||
                    (estimulo != 0m && estimulo != 1m))
                    throw new ExcepcionNegocio("Renglón " + resultado.RenglonesLeidos + ": producto, vigencia o estímulo no representable.");
                filas.Rows.Add(clave, descripcion, iva, ieps, complemento.Length == 0 ? (object)DBNull.Value : complemento,
                    inicio.Value.Date, fin.HasValue ? (object)fin.Value.Date : DBNull.Value, estimulo == 1m,
                    ValorOpcional(origen, indices[8]), !fin.HasValue || fin.Value.Date >= DateTime.Today);
            }
            return filas;
        }

        private static CatalogoSatDescriptor Buscar(string claveCatalogo)
        {
            CatalogoSatDescriptor catalogo = Catalogos.FirstOrDefault(c => c.Clave == claveCatalogo);
            if (catalogo == null)
            {
                throw new ExcepcionNegocio("Catálogo del SAT no reconocido.");
            }
            return catalogo;
        }

        private static List<CatalogoSatFila> Mapear(DataTable hoja, CatalogoSatDescriptor catalogo, ResultadoImportacionSat resultado)
        {
            string nombreHoja = catalogo.Nombre.Split(new[] { " - " }, StringSplitOptions.None)[0];
            int colClave = BuscarColumna(hoja, nombreHoja);
            int colDescripcion = BuscarColumna(hoja, catalogo.Clave == "ESTADO" ? "Nombre del estado" :
                catalogo.Clave == "CLAVE_UNIDAD" ? "Nombre" : "Descripción");
            int colPais = catalogo.Clave == "ESTADO" ? BuscarColumna(hoja, "c_Pais") : -1;
            int colRazonSocial = catalogo.Clave == "BANCO" ? BuscarColumna(hoja, "Nombre o razón social") : -1;
            int colFisica = catalogo.Clave == "REGIMEN_FISCAL" ? BuscarColumna(hoja, "Física") :
                catalogo.Clave == "USO_CFDI" ? BuscarColumna(hoja, "Aplica para tipo persona") : -1;
            int colMoral = catalogo.Clave == "REGIMEN_FISCAL" ? BuscarColumna(hoja, "Moral") :
                catalogo.Clave == "USO_CFDI" && colFisica >= 0 ? colFisica + 1 : -1;
            int colRegimenesUso = catalogo.Clave == "USO_CFDI" ? BuscarColumna(hoja, "Régimen Fiscal Receptor") : -1;
            int[] columnasFormaPago = catalogo.Clave == "FORMA_PAGO" ? BuscarColumnasFormaPago(hoja) : null;
            int[] columnasPais = catalogo.Clave == "PAIS" ? BuscarColumnasPais(hoja) : null;
            int colDecimales = catalogo.Clave == "MONEDA" ? BuscarColumna(hoja, "Decimales") : -1;
            int colVariacion = catalogo.Clave == "MONEDA" ? BuscarColumna(hoja, "Porcentaje variación") : -1;
            int colDescripcionUnidad = catalogo.Clave == "CLAVE_UNIDAD" ? BuscarColumna(hoja, "Descripción") : -1;
            int colNotaUnidad = catalogo.Clave == "CLAVE_UNIDAD" ? BuscarColumna(hoja, "Nota") : -1;
            int colSimboloUnidad = catalogo.Clave == "CLAVE_UNIDAD" ? BuscarColumna(hoja, "Símbolo") : -1;
            int colMaximo = catalogo.Clave == "TIPO_COMPROBANTE" ? BuscarColumna(hoja, "Valor máximo") : -1;
            int colInicio = BuscarColumnaVigencia(hoja, "inicio");
            int colFin = BuscarColumnaVigencia(hoja, "fin");
            bool vigenciaGlobal = colInicio < 0 && colFin < 0 &&
                hoja.ExtendedProperties.ContainsKey("InicioVigenciaGlobal") &&
                hoja.ExtendedProperties.ContainsKey("FinVigenciaGlobal");
            if (colClave < 0 || colDescripcion < 0 || (!vigenciaGlobal && (colInicio < 0 || colFin < 0)) ||
                (catalogo.Clave == "ESTADO" && colPais < 0) || (catalogo.Clave == "BANCO" && colRazonSocial < 0) ||
                (catalogo.Clave == "REGIMEN_FISCAL" && (colFisica < 0 || colMoral < 0)) ||
                (catalogo.Clave == "USO_CFDI" && (colFisica < 0 || colMoral >= hoja.Columns.Count || colRegimenesUso < 0 ||
                    hoja.Rows.Count == 0 || Valor(hoja.Rows[0], colFisica).Trim() != "Física" ||
                    Valor(hoja.Rows[0], colMoral).Trim() != "Moral" ||
                    !string.IsNullOrWhiteSpace(Valor(hoja.Rows[0], colClave)))) ||
                (catalogo.Clave == "MONEDA" && (colDecimales < 0 || colVariacion < 0)) ||
                (catalogo.Clave == "CLAVE_UNIDAD" && (colDescripcionUnidad < 0 || colNotaUnidad < 0 || colSimboloUnidad < 0)) ||
                (catalogo.Clave == "TIPO_COMPROBANTE" && (colMaximo < 0 || colMaximo + 1 >= hoja.Columns.Count)))
                throw new ExcepcionNegocio("La hoja " + nombreHoja + " no contiene todas las columnas requeridas.");

            List<CatalogoSatFila> filas = new List<CatalogoSatFila>();
            HashSet<string> clavesVistas = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (int indice = 0; indice < hoja.Rows.Count; indice++)
            {
                DataRow renglon = hoja.Rows[indice];
                resultado.RenglonesLeidos++;
                if (catalogo.Clave == "USO_CFDI" && indice == 0) continue;
                string clave = Valor(renglon, colClave);
                string descripcion = Valor(renglon, colDescripcion);

                clave = clave.Trim();
                if (catalogo.Clave == "REGIMEN_FISCAL" && Regex.IsMatch(clave, @"^[0-9]{3}\.0+$"))
                    clave = clave.Substring(0, clave.IndexOf('.'));
                if (catalogo.Clave == "FORMA_PAGO" && Regex.IsMatch(clave, @"^[0-9]{2}\.0+$"))
                    clave = clave.Substring(0, clave.IndexOf('.'));
                if (catalogo.Clave == "CLAVE_UNIDAD" && Regex.IsMatch(clave, @"^[0-9]{2}\.0+$"))
                    clave = clave.Substring(0, clave.IndexOf('.'));
                string pais = Valor(renglon, colPais).Trim();
                string razonSocial = Valor(renglon, colRazonSocial).Trim();
                string patron = catalogo.Clave == "ESTADO" ? @"^[A-Z0-9]{1,3}$" :
                    catalogo.Clave == "PAIS" || catalogo.Clave == "MONEDA" ? @"^[A-Z]{3}$" :
                    catalogo.Clave == "CLAVE_UNIDAD" ? @"^[A-Za-z0-9]{2,3}$" :
                    catalogo.Clave == "TIPO_COMPROBANTE" ? @"^[IETNP]$" :
                    catalogo.Clave == "USO_CFDI" ? @"^[A-Z]{1,2}[0-9]{2}$" :
                    catalogo.Clave == "METODO_PAGO" ? @"^[A-Z]{3}$" :
                    catalogo.Clave == "TIPO_NOMINA" ? @"^[OE]$" :
                    catalogo.Clave == "ORIGEN_RECURSO" ? @"^[A-Z]{2}$" :
                    catalogo.Clave == "RIESGO_PUESTO" ? @"^[0-9]{1,2}$" :
                    catalogo.Clave == "REGIMEN_FISCAL" || catalogo.Clave == "BANCO" || catalogo.Clave == "TIPO_PERCEPCION" ||
                    catalogo.Clave == "TIPO_DEDUCCION" || catalogo.Clave == "TIPO_OTRO_PAGO"
                        ? @"^[0-9]{3}$" : @"^[0-9]{2}$";
                if (!Regex.IsMatch(clave, patron) || string.IsNullOrWhiteSpace(descripcion) || descripcion.Trim().Length > 500 ||
                    (catalogo.Clave == "ESTADO" && !Regex.IsMatch(pais, @"^[A-Z0-9]{3}$")) ||
                    (catalogo.Clave == "BANCO" && (razonSocial.Length == 0 || razonSocial.Length > 500)))
                    throw new ExcepcionNegocio("Renglón " + resultado.RenglonesLeidos + ": clave, país o descripción inválidos. " +
                        "Conserve las claves como texto en Excel, incluidos los ceros iniciales.");
                if (!clavesVistas.Add(clave + "|" + pais))
                    throw new ExcepcionNegocio("El archivo contiene la clave duplicada " + clave + (pais.Length > 0 ? " / " + pais : "") + ".");

                string textoInicio = vigenciaGlobal ? Convert.ToString(hoja.ExtendedProperties["InicioVigenciaGlobal"]) : Valor(renglon, colInicio);
                string textoFin = vigenciaGlobal ? Convert.ToString(hoja.ExtendedProperties["FinVigenciaGlobal"]) : Valor(renglon, colFin);
                DateTime? inicio = ParsearFecha(textoInicio);
                DateTime? fin = ParsearFecha(textoFin);
                if (!inicio.HasValue || (!string.IsNullOrWhiteSpace(textoFin) && !fin.HasValue) ||
                    (fin.HasValue && fin.Value.Date < inicio.Value.Date))
                    throw new ExcepcionNegocio("Renglón " + resultado.RenglonesLeidos + ": vigencia inválida o incompleta.");
                byte decimales = 0;
                decimal? variacion = null;
                decimal? valorMaximo = null, valorNS = null, valorNdS = null;
                if (catalogo.Clave == "TIPO_COMPROBANTE")
                {
                    if (clave == "N")
                    {
                        if (Valor(renglon, colMaximo).Trim() != "NS" || Valor(renglon, colMaximo + 1).Trim() != "NdS" ||
                            indice + 1 >= hoja.Rows.Count)
                            throw new ExcepcionNegocio("Renglón " + resultado.RenglonesLeidos + ": faltan los valores NS y NdS de nómina.");
                        DataRow detalle = hoja.Rows[++indice];
                        resultado.RenglonesLeidos++;
                        string finDetalle = Valor(detalle, colFin);
                        if (!string.IsNullOrWhiteSpace(Valor(detalle, colClave)) ||
                            !string.IsNullOrWhiteSpace(Valor(detalle, colDescripcion)) ||
                            ParsearFecha(Valor(detalle, colInicio)) != inicio ||
                            (!string.IsNullOrWhiteSpace(finDetalle) && !ParsearFecha(finDetalle).HasValue) ||
                            ParsearFecha(finDetalle) != fin)
                            throw new ExcepcionNegocio("Renglón " + resultado.RenglonesLeidos + ": detalle de comprobante de nómina inválido.");
                        valorNS = LeerMaximoComprobante(Valor(detalle, colMaximo), resultado.RenglonesLeidos);
                        valorNdS = LeerMaximoComprobante(Valor(detalle, colMaximo + 1), resultado.RenglonesLeidos);
                    }
                    else
                    {
                        if (!string.IsNullOrWhiteSpace(Valor(renglon, colMaximo + 1)))
                            throw new ExcepcionNegocio("Renglón " + resultado.RenglonesLeidos + ": valor adicional de comprobante no reconocido.");
                        valorMaximo = LeerMaximoComprobante(Valor(renglon, colMaximo), resultado.RenglonesLeidos);
                    }
                }
                string simboloUnidad = Valor(renglon, colSimboloUnidad).Trim();
                if (simboloUnidad.Length > 100)
                    throw new ExcepcionNegocio("Renglón " + resultado.RenglonesLeidos + ": el símbolo de unidad excede el tamaño permitido.");
                if (catalogo.Clave == "MONEDA")
                {
                    if (!byte.TryParse(Valor(renglon, colDecimales).Trim(), NumberStyles.None,
                        CultureInfo.InvariantCulture, out decimales) || decimales > 6)
                        throw new ExcepcionNegocio("Renglón " + resultado.RenglonesLeidos + ": decimales de moneda inválidos.");
                    string textoVariacion = Valor(renglon, colVariacion).Trim();
                    decimal importe;
                    if (textoVariacion.Length > 0)
                    {
                        if (!decimal.TryParse(textoVariacion, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out importe) ||
                            importe > 999999.9999m || decimal.Round(importe, 4) != importe)
                            throw new ExcepcionNegocio("Renglón " + resultado.RenglonesLeidos + ": porcentaje de variación inválido.");
                        variacion = importe;
                    }
                }
                filas.Add(new CatalogoSatFila
                {
                    Clave = clave,
                    Descripcion = descripcion.Trim(),
                    ClavePais = pais,
                    TextoExtra = catalogo.Clave == "BANCO" ? razonSocial :
                        catalogo.Clave == "CLAVE_UNIDAD" ? Valor(renglon, colDescripcionUnidad).Trim() : null,
                    AplicaPersonaFisica = (catalogo.Clave == "REGIMEN_FISCAL" || catalogo.Clave == "USO_CFDI") && ParsearSiNo(Valor(renglon, colFisica), resultado.RenglonesLeidos),
                    AplicaPersonaMoral = (catalogo.Clave == "REGIMEN_FISCAL" || catalogo.Clave == "USO_CFDI") && ParsearSiNo(Valor(renglon, colMoral), resultado.RenglonesLeidos),
                    RegimenesUsoCFDI = catalogo.Clave == "USO_CFDI" ? LeerRegimenesUso(Valor(renglon, colRegimenesUso), resultado.RenglonesLeidos) : null,
                    FormaPago = columnasFormaPago == null ? null : MapearFormaPago(renglon, columnasFormaPago, resultado.RenglonesLeidos),
                    Pais = columnasPais == null ? null : MapearPais(renglon, columnasPais, resultado.RenglonesLeidos),
                    DecimalesMoneda = decimales,
                    PorcentajeVariacionMoneda = variacion,
                    NotaUnidad = catalogo.Clave == "CLAVE_UNIDAD" ? Valor(renglon, colNotaUnidad).Trim() : null,
                    SimboloUnidad = catalogo.Clave == "CLAVE_UNIDAD" ? simboloUnidad : null,
                    ValorMaximoComprobante = valorMaximo,
                    ValorMaximoNS = valorNS,
                    ValorMaximoNdS = valorNdS,
                    InicioVigencia = inicio,
                    FinVigencia = fin,
                    Activo = !fin.HasValue || fin.Value.Date >= DateTime.Today
                });
            }
            return filas;
        }

        private static decimal LeerMaximoComprobante(string texto, int renglon)
        {
            decimal valor;
            if (!decimal.TryParse(texto.Trim(), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out valor) ||
                valor < 0m || valor > 999999999999999999.999999m || decimal.Round(valor, 6) != valor)
                throw new ExcepcionNegocio("Renglón " + renglon + ": valor máximo de comprobante inválido.");
            return valor;
        }

        private static List<string> LeerRegimenesUso(string texto, int renglon)
        {
            var regimenes = new List<string>();
            var vistos = new HashSet<string>(StringComparer.Ordinal);
            foreach (string parte in texto.Split(','))
            {
                string clave = parte.Trim();
                if (Regex.IsMatch(clave, @"^[0-9]{3}\.0+$")) clave = clave.Substring(0, clave.IndexOf('.'));
                if (!Regex.IsMatch(clave, @"^[0-9]{3}$") || !vistos.Add(clave))
                    throw new ExcepcionNegocio("Renglón " + renglon + ": régimen fiscal de uso CFDI inválido o duplicado.");
                regimenes.Add(clave);
            }
            return regimenes;
        }

        private static bool ParsearSiNo(string texto, int renglon)
        {
            string valor = Normalizar(texto.Trim());
            if (valor == "si") return true;
            if (valor == "no") return false;
            throw new ExcepcionNegocio("Renglón " + renglon + ": la aplicación a persona física o moral debe ser Sí o No.");
        }

        private static int[] BuscarColumnasFormaPago(DataTable hoja)
        {
            string[] nombres =
            {
                "Bancarizado", "Número de operación", "RFC del Emisor de la cuenta ordenante", "Cuenta Ordenante",
                "Patrón para cuenta ordenante", "RFC del Emisor Cuenta de Beneficiario", "Cuenta de Benenficiario",
                "Patrón para cuenta Beneficiaria", "Tipo Cadena Pago",
                "Nombre del Banco emisor de la cuenta ordenante en caso de extranjero"
            };
            int[] columnas = nombres.Select(n => BuscarColumna(hoja, n)).ToArray();
            if (columnas[6] < 0) columnas[6] = BuscarColumna(hoja, "Cuenta de Beneficiario");
            if (columnas.Any(c => c < 0))
                throw new ExcepcionNegocio("La hoja c_FormaPago no contiene todas las columnas requeridas.");
            return columnas;
        }

        private static CatalogoSatFormaPago MapearFormaPago(DataRow fila, int[] columnas, int renglon)
        {
            string[] valores = columnas.Select(c => Valor(fila, c).Trim()).ToArray();
            int[] limites = { 30, 30, 30, 30, 1000, 30, 30, 1000, 30, 100 };
            for (int i = 0; i < valores.Length; i++)
            {
                if (valores[i].Length > limites[i] || (i == 0 && valores[i].Length == 0))
                    throw new ExcepcionNegocio("Renglón " + renglon + ": los datos de forma de pago son inválidos o exceden el tamaño permitido.");
                if (valores[i].Length == 0) valores[i] = null;
            }
            return new CatalogoSatFormaPago
            {
                Bancarizado = valores[0], NumeroOperacion = valores[1], RFCEmisorCuentaOrdenante = valores[2],
                CuentaOrdenante = valores[3], PatronCuentaOrdenante = valores[4], RFCEmisorCuentaBeneficiario = valores[5],
                CuentaBeneficiario = valores[6], PatronCuentaBeneficiario = valores[7], TipoCadenaPago = valores[8],
                NombreBancoEmisorExtranjero = valores[9]
            };
        }

        private static int[] BuscarColumnasPais(DataTable hoja)
        {
            string[] nombres =
            {
                "Formato de código postal", "Formato de Registro de Identidad Tributaria",
                "Validación del Registro de Identidad Tributaria", "Agrupaciones"
            };
            int[] columnas = nombres.Select(n => BuscarColumna(hoja, n)).ToArray();
            if (columnas.Any(c => c < 0))
                throw new ExcepcionNegocio("La hoja c_Pais no contiene todas las columnas requeridas.");
            return columnas;
        }

        private static CatalogoSatPais MapearPais(DataRow fila, int[] columnas, int renglon)
        {
            string[] valores = columnas.Select(c => Valor(fila, c).Trim()).ToArray();
            if (valores.Any(v => v.Length > 500))
                throw new ExcepcionNegocio("Renglón " + renglon + ": los datos del país exceden el tamaño permitido.");
            for (int i = 0; i < valores.Length; i++)
                if (valores[i].Length == 0) valores[i] = null;
            return new CatalogoSatPais
            {
                FormatoCodigoPostal = valores[0],
                FormatoRegistroIdentidadTributaria = valores[1],
                ValidacionRegistroIdentidadTributaria = valores[2],
                Agrupaciones = valores[3]
            };
        }

        private static string Valor(DataRow renglon, int columna)
        {
            if (columna < 0 || columna >= renglon.Table.Columns.Count)
            {
                return string.Empty;
            }
            object valor = renglon[columna];
            return valor == null || valor == DBNull.Value ? string.Empty : valor.ToString();
        }

        private static int BuscarColumna(DataTable hoja, string nombre)
        {
            for (int i = 0; i < hoja.Columns.Count; i++)
            {
                if (Normalizar(hoja.Columns[i].ColumnName) == Normalizar(nombre))
                    return i;
            }
            return -1;
        }

        private static int BuscarColumnaVigencia(DataTable hoja, string limite)
        {
            for (int i = 0; i < hoja.Columns.Count; i++)
            {
                string nombre = Normalizar(hoja.Columns[i].ColumnName);
                if (nombre.Contains(limite) && nombre.Contains("vigencia"))
                    return i;
            }
            return -1;
        }

        private static string Normalizar(string texto)
        {
            if (string.IsNullOrEmpty(texto))
            {
                return string.Empty;
            }
            string sinAcentos = new string(texto.Normalize(NormalizationForm.FormD)
                .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark).ToArray());
            StringBuilder sb = new StringBuilder();
            foreach (char c in sinAcentos.ToLowerInvariant())
            {
                if (char.IsLetterOrDigit(c))
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }

        private static DateTime? ParsearFecha(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return null;
            }
            texto = texto.Trim();

            DateTime fecha;
            if (DateTime.TryParse(texto, CultureInfo.GetCultureInfo("es-MX"), DateTimeStyles.None, out fecha) ||
                DateTime.TryParse(texto, CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha))
            {
                return fecha;
            }

            double serial;
            if (double.TryParse(texto, NumberStyles.Any, CultureInfo.InvariantCulture, out serial) && serial > 0 && serial < 60000)
            {
                try
                {
                    return DateTime.FromOADate(serial);
                }
                catch (ArgumentException)
                {
                    return null;
                }
            }
            return null;
        }

        public List<ItemCatalogoSat> ListarRegimenesFiscales()
        {
            return Ejecutar(() => _dal.ListarRegimenesFiscales());
        }

        public List<ItemCatalogoSat> ListarRiesgosPuesto()
        {
            return Ejecutar(() => _dal.ListarRiesgosPuesto());
        }

        public List<ItemCatalogoSat> ListarEstados()
        {
            return Ejecutar(() => _dal.ListarEstados());
        }

        public List<ItemCatalogoSat> ListarPeriodicidadesPago()
        {
            return Ejecutar(() => _dal.ListarPeriodicidadesPago());
        }

    }
}