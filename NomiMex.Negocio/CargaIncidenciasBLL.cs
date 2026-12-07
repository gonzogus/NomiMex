using ExcelDataReader;
using NomiMex.Datos;
using NomiMex.Entidades.Catalogos;
using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace NomiMex.Negocio
{
    /// <summary>
    /// Carga masiva de incidencias del periodo desde CSV o Excel. Cada renglón se registra con la misma regla que la captura
    /// individual (IncidenciaBLL para incidencias legales, ConceptoIncidenciaBLL para percepciones y deducciones), de modo que
    /// los importes siguen saliendo de las fórmulas configuradas.
    /// </summary>
    public class CargaIncidenciasBLL : BllBase
    {
        public const string Listo = "LISTO";
        public const string Error = "ERROR";
        public const string Aplicado = "APLICADO";
        private const string ClaveVacaciones = "021";

        private static readonly string[] Encabezados = { "NumEmpleado", "Tipo", "Clave", "Fecha", "Cantidad", "Observaciones" };
        private static readonly string[] FormatosFecha = { "dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd", "dd-MM-yyyy", "dd/MM/yy" };

        private readonly PeriodoDAL _periodoDal = new PeriodoDAL();
        private readonly PreNominaBLL _preNomina = new PreNominaBLL();
        private readonly IncidenciaBLL _incidencias = new IncidenciaBLL();
        private readonly ConceptoIncidenciaBLL _conceptos = new ConceptoIncidenciaBLL();
        private readonly CatalogoBLL _catalogo = new CatalogoBLL();

        /// <summary>Plantilla CSV (UTF-8) con encabezados y renglones de ejemplo.</summary>
        public static string GenerarPlantilla(PeriodoResumen periodo)
        {
            var sb = new StringBuilder();
            sb.AppendLine(string.Join(",", Encabezados));
            foreach (object[] r in RenglonesEjemplo(periodo))
                sb.AppendLine(string.Join(",", r.Select(v => Convert.ToString(v, CultureInfo.InvariantCulture))));
            return sb.ToString();
        }

        /// <summary>Guarda la plantilla en Excel (.xlsx) o, si la extensión es .csv, en CSV.</summary>
        public static void GuardarPlantilla(string ruta, PeriodoResumen periodo)
        {
            if (string.Equals(Path.GetExtension(ruta), ".csv", StringComparison.OrdinalIgnoreCase))
                File.WriteAllText(ruta, GenerarPlantilla(periodo), new UTF8Encoding(true));
            else
                GeneradorXlsx.Guardar(ruta, "Incidencias", null, Encabezados, RenglonesEjemplo(periodo));
        }

        // La fecha va como texto dd/MM/yyyy para que Excel no la convierta según la configuración regional.
        private static List<object[]> RenglonesEjemplo(PeriodoResumen periodo)
        {
            string fecha = (periodo != null ? periodo.FechaInicio : DateTime.Today).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            return new List<object[]>
            {
                new object[] { "E001", "I", "020", fecha, 1m, "Falta injustificada" },
                new object[] { "E001", "I", "019", fecha, 2m, "Horas extra" },
                new object[] { "E002", "I", "INC02", fecha, 3m, "Incapacidad por enfermedad general" },
                new object[] { "E002", "P", "038", "", 500m, "Bono de productividad" },
                new object[] { "E003", "D", "004", "", 250m, "Descuento por faltante de caja" }
            };
        }

        /// <summary>Claves que se pueden usar en el archivo, para mostrarlas como referencia.</summary>
        public List<string> ListarClavesDisponibles()
        {
            var claves = new List<string>();
            claves.AddRange(_catalogo.ListarTiposIncidencia().Where(t => t.Activo && t.Codigo != ClaveVacaciones)
                .Select(t => "I  " + t.Codigo + "  " + t.Descripcion));
            foreach (string tipo in new[] { "P", "D" })
                claves.AddRange(_conceptos.ListarConceptos(tipo).Where(c => !c.EsBase)
                    .OrderBy(c => c.ClaveSAT).Select(c => tipo + "  " + c.ClaveSAT + "  " + c.Descripcion));
            return claves;
        }

        /// <summary>Lee el archivo (CSV, XLS o XLSX): seis columnas en el orden de la plantilla; el encabezado es opcional.</summary>
        public static List<RenglonCargaIncidencia> LeerArchivo(string ruta)
        {
            if (string.IsNullOrWhiteSpace(ruta) || !File.Exists(ruta)) throw new ExcepcionNegocio("Seleccione un archivo existente.");
            string extension = Path.GetExtension(ruta).ToLowerInvariant();
            var renglones = new List<RenglonCargaIncidencia>();
            try
            {
                using (FileStream archivo = File.Open(ruta, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (IExcelDataReader lector = extension == ".csv"
                    ? ExcelReaderFactory.CreateCsvReader(archivo, new ExcelReaderConfiguration { FallbackEncoding = Encoding.UTF8 })
                    : ExcelReaderFactory.CreateReader(archivo))
                {
                    int linea = 0;
                    while (lector.Read())
                    {
                        linea++;
                        object[] valores = new object[Math.Max(lector.FieldCount, Encabezados.Length)];
                        for (int i = 0; i < lector.FieldCount; i++) valores[i] = lector.GetValue(i);
                        if (valores.All(v => v == null || string.IsNullOrWhiteSpace(Convert.ToString(v, CultureInfo.InvariantCulture)))) continue;
                        if (linea == 1 && string.Equals(Texto(valores[0]), Encabezados[0], StringComparison.OrdinalIgnoreCase)) continue;
                        renglones.Add(Interpretar(linea, valores));
                    }
                }
            }
            catch (IOException ex)
            {
                throw new ExcepcionNegocio("No se pudo leer el archivo (¿está abierto en otro programa?): " + ex.Message);
            }
            catch (ExcelDataReader.Exceptions.ExcelReaderException ex)
            {
                throw new ExcepcionNegocio("El archivo no tiene un formato de Excel o CSV válido: " + ex.Message);
            }
            if (renglones.Count == 0) throw new ExcepcionNegocio("El archivo no contiene renglones de incidencias.");
            if (renglones.Count > 5000) throw new ExcepcionNegocio("El archivo excede 5,000 renglones; divídalo en varias cargas.");
            return renglones;
        }

        /// <summary>Valida cada renglón contra el periodo, los trabajadores que lo integran y el catálogo de conceptos.</summary>
        public List<RenglonCargaIncidencia> Previsualizar(int periodoId, List<RenglonCargaIncidencia> renglones)
        {
            ControlAcceso.Exigir(ModuloSistema.Nomina, AccionSistema.Escribir);
            PeriodoResumen periodo = ExigirPeriodoAbierto(periodoId);
            Dictionary<string, PreReciboDTO> trabajadores = _preNomina.ListarPreRecibos(periodoId)
                .GroupBy(p => p.NumeroEmpleado.Trim().ToUpperInvariant()).ToDictionary(g => g.Key, g => g.First());
            Dictionary<string, CatTipoIncidencia> legales = _catalogo.ListarTiposIncidencia().Where(t => t.Activo)
                .GroupBy(t => t.Codigo.ToUpperInvariant()).ToDictionary(g => g.Key, g => g.First());
            var conceptos = new Dictionary<string, CatConcepto>();
            foreach (string tipo in new[] { "P", "D" })
                foreach (CatConcepto c in _conceptos.ListarConceptos(tipo).Where(c => !c.EsBase))
                    conceptos[tipo + "|" + c.ClaveSAT.ToUpperInvariant()] = c;

            var vistos = new HashSet<string>();
            foreach (RenglonCargaIncidencia r in renglones)
            {
                if (r.Estado == Aplicado) continue;
                if (r.ErrorLectura != null)
                {
                    r.Estado = Error;
                    r.Mensaje = r.ErrorLectura;
                    continue;
                }
                var errores = new List<string>();
                PreReciboDTO trabajador;
                if (!trabajadores.TryGetValue((r.NumeroEmpleado ?? string.Empty).Trim().ToUpperInvariant(), out trabajador))
                    errores.Add("El empleado " + r.NumeroEmpleado + " no pertenece a la nómina de este periodo.");
                else
                {
                    r.EmpleadoId = trabajador.EmpleadoId;
                    r.NombreEmpleado = trabajador.NombreCompleto;
                }

                string clave = (r.Clave ?? string.Empty).Trim().ToUpperInvariant();
                if (r.Tipo == "I")
                {
                    CatTipoIncidencia legal;
                    if (clave == ClaveVacaciones)
                        errores.Add("Las vacaciones se registran en el módulo de Vacaciones, que controla el saldo y la prima.");
                    else if (!legales.TryGetValue(clave, out legal))
                        errores.Add("La clave de incidencia '" + r.Clave + "' no existe o está inactiva.");
                    else
                    {
                        r.ConceptoId = legal.TipoIncidenciaId;
                        r.Concepto = legal.Descripcion;
                        if (!r.Fecha.HasValue) errores.Add("Las incidencias (tipo I) requieren la fecha.");
                        else if (r.Fecha.Value.Date < periodo.FechaInicio.Date || r.Fecha.Value.Date > periodo.FechaFin.Date)
                            errores.Add(string.Format("La fecha debe estar dentro del periodo ({0:dd/MM/yyyy} al {1:dd/MM/yyyy}).", periodo.FechaInicio, periodo.FechaFin));
                    }
                }
                else if (r.Tipo == "P" || r.Tipo == "D")
                {
                    CatConcepto concepto;
                    if (!conceptos.TryGetValue(r.Tipo + "|" + clave, out concepto))
                        errores.Add("No hay un concepto " + (r.Tipo == "P" ? "de percepción" : "de deducción") + " activo con la clave '" + r.Clave + "'.");
                    else
                    {
                        r.ConceptoId = concepto.ConceptoId;
                        r.Concepto = concepto.Descripcion;
                    }
                }
                else errores.Add("El tipo debe ser I (incidencia), P (percepción) o D (deducción).");

                if (r.Cantidad <= 0m) errores.Add("La cantidad debe ser mayor a cero.");
                string llave = r.NumeroEmpleado + "|" + r.Tipo + "|" + clave + "|" + (r.Fecha.HasValue ? r.Fecha.Value.ToString("yyyyMMdd") : "");
                if (errores.Count == 0 && !vistos.Add(llave))
                    errores.Add("Renglón duplicado en el archivo (mismo empleado, clave y fecha).");

                r.Estado = errores.Count == 0 ? Listo : Error;
                r.Mensaje = errores.Count == 0 ? "Listo para aplicar" : string.Join(" ", errores);
            }
            return renglones;
        }

        /// <summary>Registra los renglones válidos; cada uno se aplica por separado y su resultado queda en Estado/Mensaje.</summary>
        public List<RenglonCargaIncidencia> Aplicar(int periodoId, List<RenglonCargaIncidencia> renglones)
        {
            Previsualizar(periodoId, renglones);
            List<CatTipoIncidencia> legales = _catalogo.ListarTiposIncidencia();
            foreach (RenglonCargaIncidencia r in renglones.Where(x => x.Estado == Listo))
            {
                try
                {
                    string aviso = null;
                    if (r.Tipo == "I")
                    {
                        CatTipoIncidencia tipo = legales.Single(t => t.TipoIncidenciaId == r.ConceptoId);
                        aviso = _incidencias.Registrar(periodoId, r.EmpleadoId, tipo, r.Cantidad, IncidenciaBLL.UnidadSugerida(tipo),
                            r.Fecha.Value, r.Observaciones);
                    }
                    else
                    {
                        _conceptos.Registrar(periodoId, r.EmpleadoId, r.ConceptoId, r.Cantidad, r.Observaciones, false);
                    }
                    r.Estado = Aplicado;
                    r.Mensaje = aviso ?? "Registrado";
                }
                catch (ExcepcionNegocio ex)
                {
                    r.Estado = Error;
                    r.Mensaje = ex.Message;
                }
            }
            return renglones;
        }

        private PeriodoResumen ExigirPeriodoAbierto(int periodoId)
        {
            SesionActual.ExigirEmpresaSeleccionada();
            PeriodoResumen periodo = Ejecutar(() => _periodoDal.ObtenerPorId(periodoId));
            if (periodo == null) throw new ExcepcionNegocio("El periodo seleccionado ya no existe.");
            SesionActual.ExigirEmpresa(periodo.EmpresaId);
            if (!periodo.EstaAbierto) throw new ExcepcionNegocio("El periodo ya no admite incidencias.");
            return periodo;
        }

        private static RenglonCargaIncidencia Interpretar(int linea, object[] v)
        {
            var r = new RenglonCargaIncidencia
            {
                Linea = linea,
                NumeroEmpleado = Texto(v[0]),
                Tipo = (Texto(v[1]) ?? string.Empty).ToUpperInvariant(),
                Clave = Texto(v[2]),
                Observaciones = Texto(v[5])
            };
            var errores = new List<string>();
            if (string.IsNullOrEmpty(r.NumeroEmpleado)) errores.Add("Falta el número de empleado.");
            if (string.IsNullOrEmpty(r.Clave)) errores.Add("Falta la clave.");
            if (v[3] is DateTime fecha) r.Fecha = fecha.Date;
            else if (v[3] is double serial) r.Fecha = DateTime.FromOADate(serial).Date;
            else if (!string.IsNullOrEmpty(Texto(v[3])))
            {
                if (DateTime.TryParseExact(Texto(v[3]), FormatosFecha, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime f)) r.Fecha = f;
                else errores.Add("La fecha '" + Texto(v[3]) + "' no tiene formato dd/mm/aaaa.");
            }
            if (v[4] is double numero) r.Cantidad = Convert.ToDecimal(numero);
            else if (!decimal.TryParse(Texto(v[4]), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal cantidad) &&
                     !decimal.TryParse(Texto(v[4]), NumberStyles.Number, CultureInfo.CurrentCulture, out cantidad))
                errores.Add("La cantidad '" + Texto(v[4]) + "' no es un número.");
            else r.Cantidad = cantidad;
            if (r.Observaciones != null && r.Observaciones.Length > 250) r.Observaciones = r.Observaciones.Substring(0, 250);
            if (errores.Count > 0)
            {
                r.ErrorLectura = string.Join(" ", errores);
                r.Estado = Error;
                r.Mensaje = r.ErrorLectura;
            }
            return r;
        }

        private static string Texto(object valor)
        {
            string texto = valor == null ? null : Convert.ToString(valor, CultureInfo.InvariantCulture).Trim();
            return string.IsNullOrEmpty(texto) ? null : texto;
        }
    }
}
