using NomiMex.Entidades.Catalogos;
using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;

namespace NomiMex.Datos
{
    /// <summary>
    /// Acceso a los catálogos oficiales del SAT: consultas tipadas para selectores/combos,
    /// lectura completa para rejillas de consulta y actualización masiva transaccional desde archivos SAT.
    /// </summary>
    public class CatalogoSatDAL
    {
        private static readonly Regex IdentificadorValido = new Regex(
            @"^(?:\[?[A-Za-z0-9_]+\]?\.)?\[?[A-Za-z0-9_]+\]?$",
            RegexOptions.Compiled);

        #region Consultas Tipadas para Catálogos y Combos

        public List<ItemCatalogoSat> ListarRegimenesFiscales()
        {
            const string sql = @"
                SELECT RegimenFiscalId AS Id, Clave, Descripcion
                FROM dbo.CatSatRegimenFiscal
                WHERE Activo = 1
                ORDER BY Clave;";

            return ConsultarListaCatalogo(sql, leerIdEntero: true);
        }
        public List<ItemCatalogoSat> ListarRiesgosPuesto()
        {
            const string sql = @"
                SELECT RiesgoPuestoId AS Id, Clave, Descripcion
                FROM dbo.CatSatRiesgoPuesto
                WHERE Activo = 1
                ORDER BY Clave;";

            return ConsultarListaCatalogo(sql, leerIdEntero: true);
        }

        public List<ItemCatalogoSat> ListarEstados()
        {
            const string sql = @"
                SELECT Clave, Descripcion
                FROM dbo.CatSatEstado
                WHERE ClavePais = N'MEX'
                  AND Activo = 1
                ORDER BY Descripcion;";

            return ConsultarListaCatalogo(sql, leerIdEntero: false);
        }

        public List<ItemCatalogoSat> ListarPeriodicidadesPago()
        {
            const string sql = @"
                SELECT PeriodicidadPagoId AS Id, Clave, Descripcion
                FROM dbo.CatSatPeriodicidadPago
                WHERE Activo = 1
                ORDER BY Clave;";

            return ConsultarListaCatalogo(sql, leerIdEntero: true);
        }

        private static List<ItemCatalogoSat> ConsultarListaCatalogo(string sql, bool leerIdEntero)
        {
            DataTable dt = AccesoDatos.Consultar(sql);
            var lista = new List<ItemCatalogoSat>(dt.Rows.Count);

            foreach (DataRow row in dt.Rows)
            {
                lista.Add(new ItemCatalogoSat
                {
                    Id = leerIdEntero && row["Id"] != DBNull.Value ? Convert.ToInt32(row["Id"]) : 0,
                    Clave = row["Clave"] != DBNull.Value ? Convert.ToString(row["Clave"]).Trim() : string.Empty,
                    Descripcion = row["Descripcion"] != DBNull.Value ? Convert.ToString(row["Descripcion"]).Trim() : string.Empty
                });
            }

            return lista;
        }

        #endregion

        #region Consulta Genérica y Actualización Masiva desde Archivos SAT

        /// <summary>Devuelve el contenido completo del catálogo para mostrarlo en la rejilla de solo lectura.</summary>
        public DataTable Consultar(CatalogoSatDescriptor catalogo)
        {
            if (catalogo == null)
                throw new ArgumentNullException(nameof(catalogo));

            string tabla = Identificador(catalogo.Tabla);
            bool tieneId = !string.IsNullOrWhiteSpace(catalogo.ColumnaId);
            string orden = tieneId
                ? Identificador(catalogo.ColumnaId)
                : Identificador(catalogo.ColumnaClave);

            return AccesoDatos.Consultar($"SELECT * FROM {tabla} ORDER BY {orden}");
        }

        /// <summary>
        /// Aplica los renglones del archivo del SAT: actualiza los que ya existen por su clave e inserta los nuevos.
        /// Todo ocurre en una transacción, de modo que un error deja el catálogo sin cambios.
        /// Devuelve un arreglo con [insertados, actualizados].
        /// </summary>
        public int[] ActualizarMasivo(CatalogoSatDescriptor catalogo, List<CatalogoSatFila> filas)
        {
            if (catalogo == null)
                throw new ArgumentNullException(nameof(catalogo));

            if (filas == null)
                throw new ArgumentNullException(nameof(filas));

            string tabla = Identificador(catalogo.Tabla);
            bool tieneId = !string.IsNullOrWhiteSpace(catalogo.ColumnaId);
            string colId = tieneId ? Identificador(catalogo.ColumnaId) : null;
            string colClave = Identificador(catalogo.ColumnaClave);
            string colDescripcion = Identificador(catalogo.ColumnaDescripcion);

            string sqlUpdate = ConstruirUpdate(catalogo, tabla, colClave, colDescripcion);
            string sqlInsert = ConstruirInsert(catalogo, tabla, colId, colClave, colDescripcion);

            int nuevos = 0;
            int modificados = 0;

            AccesoDatos.EjecutarEnTransaccion(delegate (SqlConnection cn, SqlTransaction tx)
            {
                foreach (CatalogoSatFila fila in filas)
                {
                    if (fila == null || string.IsNullOrWhiteSpace(fila.Clave))
                        continue;

                    string claveNormalizada = fila.Clave.Trim();
                    bool existe = ExisteClave(cn, tx, tabla, colClave, claveNormalizada,
                        catalogo.Clave == "ESTADO" ? fila.ClavePais : null);

                    if (existe)
                    {
                        AccesoDatos.EjecutarComando(
                            cn,
                            tx,
                            sqlUpdate,
                            ParametrosFila(catalogo, fila, claveNormalizada, nuevoId: null));
                        modificados++;
                    }
                    else
                    {
                        int? nuevoId = tieneId ? (int?)SiguienteId(cn, tx, tabla, colId) : null;
                        AccesoDatos.EjecutarComando(
                            cn,
                            tx,
                            sqlInsert,
                            ParametrosFila(catalogo, fila, claveNormalizada, nuevoId));
                        nuevos++;
                    }
                    if (catalogo.Clave == "USO_CFDI")
                        SincronizarRegimenesUso(cn, tx, fila);
                }

            });

            return new[] { nuevos, modificados };
        }

        private static void SincronizarRegimenesUso(SqlConnection cn, SqlTransaction tx, CatalogoSatFila fila)
        {
            if (fila.RegimenesUsoCFDI == null || fila.RegimenesUsoCFDI.Count == 0)
                throw new ExcepcionDatos("Faltan los regímenes fiscales del uso CFDI " + fila.Clave + ".");
            foreach (string regimen in fila.RegimenesUsoCFDI)
            {
                object existe = AccesoDatos.Escalar(cn, tx,
                    "SELECT 1 FROM dbo.CatSatRegimenFiscal WHERE Clave = @Regimen",
                    AccesoDatos.Parametro("@Regimen", regimen));
                if (existe == null || existe == DBNull.Value)
                    throw new ExcepcionDatos("No existe el régimen fiscal " + regimen +
                        ". Importe primero el catálogo de regímenes fiscales.");
            }
            AccesoDatos.EjecutarComando(cn, tx,
                "DELETE FROM dbo.RelSatUsoCFDIRegimenFiscal WHERE ClaveUsoCFDI = @Uso",
                AccesoDatos.Parametro("@Uso", fila.Clave));
            foreach (string regimen in fila.RegimenesUsoCFDI)
                AccesoDatos.EjecutarComando(cn, tx,
                    "INSERT INTO dbo.RelSatUsoCFDIRegimenFiscal (ClaveUsoCFDI, ClaveRegimenFiscal) VALUES (@Uso, @Regimen)",
                    AccesoDatos.Parametro("@Uso", fila.Clave),
                    AccesoDatos.Parametro("@Regimen", regimen));
        }

        /// <summary>
        /// Actualiza e inserta el catálogo postal completo mediante una carga por lotes transaccional.
        /// La tabla temporal existe solo durante esta conexión; el esquema persistente no cambia.
        /// </summary>
        public int[] ActualizarCodigosPostales(DataTable filas)
        {
            if (filas == null)
                throw new ArgumentNullException(nameof(filas));
            if (filas.Rows.Count == 0)
                throw new ArgumentException("La importación requiere al menos un código postal.", nameof(filas));

            string crearTemporal = @"
                IF NOT EXISTS (
                    SELECT 1 FROM sys.columns
                    WHERE object_id = OBJECT_ID(N'dbo.CatSatCodigoPostal', N'U')
                      AND name = N'EstimuloFranjaFronteriza'
                      AND system_type_id = TYPE_ID(N'tinyint')
                      AND user_type_id = TYPE_ID(N'tinyint')
                      AND is_nullable = 0
                )
                    THROW 51120, 'CatSatCodigoPostal no tiene el esquema vigente; instale la base con los scripts actuales antes de importar.', 1;

                CREATE TABLE #CodigosPostalesFuente (
                    Clave NVARCHAR(5) NOT NULL PRIMARY KEY,
                    ClaveEstado NVARCHAR(3) NOT NULL,
                    ClavePais NVARCHAR(3) NOT NULL,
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
                    Activo BIT NOT NULL
                );";

            string aplicarCambios = @"
                DECLARE @Actualizados INT;
                DECLARE @Insertados INT;
                DECLARE @EstadosFaltantes NVARCHAR(1000);

                SELECT @EstadosFaltantes = STRING_AGG(faltantes.ClaveEstado, N', ') WITHIN GROUP (ORDER BY faltantes.ClaveEstado)
                FROM (
                    SELECT DISTINCT origen.ClaveEstado
                    FROM #CodigosPostalesFuente AS origen
                    WHERE NOT EXISTS (
                        SELECT 1 FROM dbo.CatSatEstado AS estado
                        WHERE estado.Clave = origen.ClaveEstado AND estado.ClavePais = origen.ClavePais)
                ) AS faltantes;

                IF @EstadosFaltantes IS NOT NULL
                BEGIN
                    DECLARE @Mensaje NVARCHAR(2048) = N'El archivo usa estados que no existen en el catálogo c_Estado (' +
                        @EstadosFaltantes + N'). Importe primero el catálogo c_Estado vigente del SAT y vuelva a intentar.';
                    THROW 51121, @Mensaje, 1;
                END;

                UPDATE destino WITH (UPDLOCK, HOLDLOCK)
                   SET ClaveEstado = origen.ClaveEstado,
                       ClavePais = origen.ClavePais,
                       ClaveMunicipio = origen.ClaveMunicipio,
                       ClaveLocalidad = origen.ClaveLocalidad,
                       EstimuloFranjaFronteriza = origen.EstimuloFranjaFronteriza,
                       FechaInicioVigencia = origen.FechaInicioVigencia,
                       FechaFinVigencia = origen.FechaFinVigencia,
                       DescripcionHusoHorario = origen.DescripcionHusoHorario,
                       MesInicioHorarioVerano = origen.MesInicioHorarioVerano,
                       DiaInicioHorarioVerano = origen.DiaInicioHorarioVerano,
                       DiaSemanaInicioHorarioVerano = origen.DiaSemanaInicioHorarioVerano,
                       DiferenciaHorariaVerano = origen.DiferenciaHorariaVerano,
                       MesInicioHorarioInvierno = origen.MesInicioHorarioInvierno,
                       DiaInicioHorarioInvierno = origen.DiaInicioHorarioInvierno,
                       DiaSemanaInicioHorarioInvierno = origen.DiaSemanaInicioHorarioInvierno,
                       DiferenciaHorariaInvierno = origen.DiferenciaHorariaInvierno,
                       Activo = origen.Activo
                FROM dbo.CatSatCodigoPostal AS destino
                INNER JOIN #CodigosPostalesFuente AS origen ON origen.Clave = destino.Clave;
                SET @Actualizados = @@ROWCOUNT;

                INSERT INTO dbo.CatSatCodigoPostal (
                    Clave, ClaveEstado, ClavePais, ClaveMunicipio, ClaveLocalidad,
                    EstimuloFranjaFronteriza, FechaInicioVigencia, FechaFinVigencia,
                    DescripcionHusoHorario, MesInicioHorarioVerano, DiaInicioHorarioVerano,
                    DiaSemanaInicioHorarioVerano, DiferenciaHorariaVerano,
                    MesInicioHorarioInvierno, DiaInicioHorarioInvierno,
                    DiaSemanaInicioHorarioInvierno, DiferenciaHorariaInvierno, Activo)
                SELECT origen.Clave, origen.ClaveEstado, origen.ClavePais, origen.ClaveMunicipio,
                       origen.ClaveLocalidad, origen.EstimuloFranjaFronteriza,
                       origen.FechaInicioVigencia, origen.FechaFinVigencia,
                       origen.DescripcionHusoHorario, origen.MesInicioHorarioVerano,
                       origen.DiaInicioHorarioVerano, origen.DiaSemanaInicioHorarioVerano,
                       origen.DiferenciaHorariaVerano, origen.MesInicioHorarioInvierno,
                       origen.DiaInicioHorarioInvierno, origen.DiaSemanaInicioHorarioInvierno,
                       origen.DiferenciaHorariaInvierno, origen.Activo
                FROM #CodigosPostalesFuente AS origen
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM dbo.CatSatCodigoPostal AS destino WITH (UPDLOCK, HOLDLOCK)
                    WHERE destino.Clave = origen.Clave
                );
                SET @Insertados = @@ROWCOUNT;

                SELECT @Insertados AS Insertados, @Actualizados AS Actualizados;";

            return AccesoDatos.EjecutarEnTransaccion(delegate (SqlConnection cn, SqlTransaction tx)
            {
                AccesoDatos.EjecutarComando(cn, tx, crearTemporal);
                using (SqlBulkCopy carga = new SqlBulkCopy(cn, SqlBulkCopyOptions.TableLock, tx))
                {
                    carga.DestinationTableName = "#CodigosPostalesFuente";
                    carga.BulkCopyTimeout = 1200;
                    foreach (DataColumn columna in filas.Columns)
                    {
                        carga.ColumnMappings.Add(columna.ColumnName, columna.ColumnName);
                    }
                    carga.WriteToServer(filas);
                }

                using (SqlCommand comando = new SqlCommand(aplicarCambios, cn, tx))
                {
                    comando.CommandTimeout = 1200;
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        if (!lector.Read())
                            throw new ExcepcionDatos("La importación postal no devolvió el resultado de la carga.", 0, false, null);
                        return new[] { lector.GetInt32(0), lector.GetInt32(1) };
                    }
                }
            });
        }

        public int[] ActualizarProductos(DataTable filas)
        {
            if (filas == null) throw new ArgumentNullException(nameof(filas));
            if (filas.Rows.Count == 0) throw new ArgumentException("La importación requiere productos o servicios.", nameof(filas));
            const string crear = @"
                CREATE TABLE #ProductosFuente (
                    Clave NVARCHAR(8) NOT NULL PRIMARY KEY, Descripcion NVARCHAR(500) NOT NULL,
                    IncluirIVATrasladado NVARCHAR(30) NOT NULL, IncluirIEPSTrasladado NVARCHAR(30) NOT NULL,
                    ComplementoDebeIncluir NVARCHAR(500) NULL, FechaInicioVigencia DATE NOT NULL,
                    FechaFinVigencia DATE NULL, EstimuloFranjaFronteriza BIT NOT NULL,
                    PalabrasSimilares NVARCHAR(MAX) NULL, Activo BIT NOT NULL);";
            const string aplicar = @"
                DECLARE @Actualizados INT, @Insertados INT;
                UPDATE destino WITH (UPDLOCK, HOLDLOCK)
                SET Descripcion = origen.Descripcion, IncluirIVATrasladado = origen.IncluirIVATrasladado,
                    IncluirIEPSTrasladado = origen.IncluirIEPSTrasladado, ComplementoDebeIncluir = origen.ComplementoDebeIncluir,
                    FechaInicioVigencia = origen.FechaInicioVigencia, FechaFinVigencia = origen.FechaFinVigencia,
                    EstimuloFranjaFronteriza = origen.EstimuloFranjaFronteriza,
                    PalabrasSimilares = origen.PalabrasSimilares, Activo = origen.Activo
                FROM dbo.CatSatClaveProdServ destino INNER JOIN #ProductosFuente origen ON destino.Clave = origen.Clave;
                SET @Actualizados = @@ROWCOUNT;
                INSERT dbo.CatSatClaveProdServ (Clave, Descripcion, IncluirIVATrasladado, IncluirIEPSTrasladado,
                    ComplementoDebeIncluir, FechaInicioVigencia, FechaFinVigencia, EstimuloFranjaFronteriza, PalabrasSimilares, Activo)
                SELECT origen.Clave, origen.Descripcion, origen.IncluirIVATrasladado, origen.IncluirIEPSTrasladado,
                    origen.ComplementoDebeIncluir, origen.FechaInicioVigencia, origen.FechaFinVigencia,
                    origen.EstimuloFranjaFronteriza, origen.PalabrasSimilares, origen.Activo
                FROM #ProductosFuente origen
                WHERE NOT EXISTS (SELECT 1 FROM dbo.CatSatClaveProdServ destino WITH (UPDLOCK, HOLDLOCK) WHERE destino.Clave = origen.Clave);
                SET @Insertados = @@ROWCOUNT;
                SELECT @Insertados, @Actualizados;";
            return AccesoDatos.EjecutarEnTransaccion((cn, tx) =>
            {
                AccesoDatos.EjecutarComando(cn, tx, crear);
                using (var carga = new SqlBulkCopy(cn, SqlBulkCopyOptions.TableLock, tx))
                {
                    carga.DestinationTableName = "#ProductosFuente";
                    carga.BulkCopyTimeout = 1200;
                    foreach (DataColumn columna in filas.Columns) carga.ColumnMappings.Add(columna.ColumnName, columna.ColumnName);
                    carga.WriteToServer(filas);
                }
                using (var comando = new SqlCommand(aplicar, cn, tx))
                {
                    comando.CommandTimeout = 1200;
                    using (var lector = comando.ExecuteReader())
                    {
                        if (!lector.Read()) throw new ExcepcionDatos("La importación de productos no devolvió resultados.");
                        return new[] { lector.GetInt32(0), lector.GetInt32(1) };
                    }
                }
            });
        }

        private static bool ExisteClave(SqlConnection cn, SqlTransaction tx, string tabla, string colClave, string clave, string pais)
        {
            string condicionPais = pais == null ? string.Empty : " AND ClavePais = @Pais";
            object resultado = AccesoDatos.Escalar(
                cn,
                tx,
                $"SELECT 1 FROM {tabla} WITH (UPDLOCK, HOLDLOCK) WHERE {colClave} = @Clave{condicionPais}",
                AccesoDatos.Parametro("@Clave", clave),
                AccesoDatos.Parametro("@Pais", pais));

            return resultado != null && resultado != DBNull.Value;
        }

        private static int SiguienteId(SqlConnection cn, SqlTransaction tx, string tabla, string colId)
        {
            object resultado = AccesoDatos.Escalar(
                cn,
                tx,
                $"SELECT ISNULL(MAX({colId}), 0) + 1 FROM {tabla}");

            return Convert.ToInt32(resultado);
        }

        private static string ConstruirUpdate(CatalogoSatDescriptor catalogo, string tabla, string colClave, string colDescripcion)
        {
            var asignaciones = new List<string> { $"{colDescripcion} = @Descripcion" };

            if (catalogo.Clave == "REGIMEN_FISCAL" || catalogo.Clave == "USO_CFDI")
            {
                asignaciones.Add("AplicaPersonaFisica = @Fisica");
                asignaciones.Add("AplicaPersonaMoral = @Moral");
            }
            if (catalogo.Clave == "FORMA_PAGO")
            {
                foreach (string campo in CamposFormaPago)
                    asignaciones.Add(campo + " = @" + campo);
            }
            if (catalogo.Clave == "PAIS")
            {
                foreach (string campo in CamposPais)
                    asignaciones.Add(campo + " = @" + campo);
            }
            if (catalogo.Clave == "MONEDA")
            {
                asignaciones.Add("Decimales = @Decimales");
                asignaciones.Add("PorcentajeVariacion = @Variacion");
            }
            if (catalogo.Clave == "CLAVE_UNIDAD")
            {
                asignaciones.Add("Nota = @NotaUnidad");
                asignaciones.Add("Simbolo = @SimboloUnidad");
            }
            if (catalogo.Clave == "TIPO_COMPROBANTE")
            {
                asignaciones.Add("ValorMaximo = @ValorMaximo");
                asignaciones.Add("ValorMaximoNS = @ValorMaximoNS");
                asignaciones.Add("ValorMaximoNdS = @ValorMaximoNdS");
            }
            if (!string.IsNullOrWhiteSpace(catalogo.ColumnaTextoExtra))
            {
                asignaciones.Add($"{Identificador(catalogo.ColumnaTextoExtra)} = @TextoExtra");
            }
            if (catalogo.TieneVigencia)
            {
                asignaciones.Add("FechaInicioVigencia = @Inicio");
                asignaciones.Add("FechaFinVigencia = @Fin");
            }
            if (catalogo.TieneActivo)
            {
                asignaciones.Add("Activo = @Activo");
            }

            string condicionPais = catalogo.Clave == "ESTADO" ? " AND ClavePais = @Pais" : string.Empty;
            return $"UPDATE {tabla} SET {string.Join(", ", asignaciones)} WHERE {colClave} = @Clave{condicionPais}";
        }

        private static string ConstruirInsert(
            CatalogoSatDescriptor catalogo,
            string tabla,
            string colId,
            string colClave,
            string colDescripcion)
        {
            var columnas = new List<string>();
            var valores = new List<string>();

            if (!string.IsNullOrWhiteSpace(colId))
            {
                columnas.Add(colId);
                valores.Add("@Id");
            }

            columnas.Add(colClave);
            valores.Add("@Clave");

            columnas.Add(colDescripcion);
            valores.Add("@Descripcion");

            if (catalogo.Clave == "REGIMEN_FISCAL" || catalogo.Clave == "USO_CFDI")
            {
                columnas.Add("AplicaPersonaFisica");
                columnas.Add("AplicaPersonaMoral");
                valores.Add("@Fisica");
                valores.Add("@Moral");
            }
            if (catalogo.Clave == "FORMA_PAGO")
            {
                foreach (string campo in CamposFormaPago)
                {
                    columnas.Add(campo);
                    valores.Add("@" + campo);
                }
            }
            if (catalogo.Clave == "PAIS")
            {
                foreach (string campo in CamposPais)
                {
                    columnas.Add(campo);
                    valores.Add("@" + campo);
                }
            }
            if (catalogo.Clave == "MONEDA")
            {
                columnas.Add("Decimales");
                columnas.Add("PorcentajeVariacion");
                valores.Add("@Decimales");
                valores.Add("@Variacion");
            }
            if (catalogo.Clave == "CLAVE_UNIDAD")
            {
                columnas.Add("Nota");
                columnas.Add("Simbolo");
                valores.Add("@NotaUnidad");
                valores.Add("@SimboloUnidad");
            }
            if (catalogo.Clave == "TIPO_COMPROBANTE")
            {
                columnas.Add("ValorMaximo");
                columnas.Add("ValorMaximoNS");
                columnas.Add("ValorMaximoNdS");
                valores.Add("@ValorMaximo");
                valores.Add("@ValorMaximoNS");
                valores.Add("@ValorMaximoNdS");
            }
            if (catalogo.Clave == "ESTADO")
            {
                columnas.Add("ClavePais");
                valores.Add("@Pais");
            }
            if (!string.IsNullOrWhiteSpace(catalogo.ColumnaTextoExtra))
            {
                columnas.Add(Identificador(catalogo.ColumnaTextoExtra));
                valores.Add("@TextoExtra");
            }
            if (catalogo.TieneVigencia)
            {
                columnas.Add("FechaInicioVigencia");
                columnas.Add("FechaFinVigencia");
                valores.Add("@Inicio");
                valores.Add("@Fin");
            }
            if (catalogo.TieneActivo)
            {
                columnas.Add("Activo");
                valores.Add("@Activo");
            }

            return $"INSERT INTO {tabla} ({string.Join(", ", columnas)}) VALUES ({string.Join(", ", valores)})";
        }

        private static SqlParameter[] ParametrosFila(
            CatalogoSatDescriptor catalogo,
            CatalogoSatFila fila,
            string claveNormalizada,
            int? nuevoId)
        {
            var parametros = new List<SqlParameter>
            {
                AccesoDatos.Parametro("@Clave", claveNormalizada),
                AccesoDatos.Parametro("@Descripcion", fila.Descripcion ?? string.Empty)
            };

            if (catalogo.Clave == "ESTADO")
                parametros.Add(AccesoDatos.Parametro("@Pais", fila.ClavePais));

            if (catalogo.Clave == "REGIMEN_FISCAL" || catalogo.Clave == "USO_CFDI")
            {
                parametros.Add(AccesoDatos.Parametro("@Fisica", fila.AplicaPersonaFisica));
                parametros.Add(AccesoDatos.Parametro("@Moral", fila.AplicaPersonaMoral));
            }
            if (catalogo.Clave == "FORMA_PAGO")
            {
                CatalogoSatFormaPago f = fila.FormaPago;
                if (f == null) throw new ExcepcionDatos("Faltan los datos de la forma de pago.");
                parametros.Add(AccesoDatos.Parametro("@Bancarizado", f.Bancarizado));
                parametros.Add(AccesoDatos.Parametro("@NumeroOperacion", f.NumeroOperacion));
                parametros.Add(AccesoDatos.Parametro("@RFCEmisorCuentaOrdenante", f.RFCEmisorCuentaOrdenante));
                parametros.Add(AccesoDatos.Parametro("@CuentaOrdenante", f.CuentaOrdenante));
                parametros.Add(AccesoDatos.Parametro("@PatronCuentaOrdenante", f.PatronCuentaOrdenante));
                parametros.Add(AccesoDatos.Parametro("@RFCEmisorCuentaBeneficiario", f.RFCEmisorCuentaBeneficiario));
                parametros.Add(AccesoDatos.Parametro("@CuentaBeneficiario", f.CuentaBeneficiario));
                parametros.Add(AccesoDatos.Parametro("@PatronCuentaBeneficiario", f.PatronCuentaBeneficiario));
                parametros.Add(AccesoDatos.Parametro("@TipoCadenaPago", f.TipoCadenaPago));
                parametros.Add(AccesoDatos.Parametro("@NombreBancoEmisorExtranjero", f.NombreBancoEmisorExtranjero));
            }
            if (catalogo.Clave == "PAIS")
            {
                CatalogoSatPais p = fila.Pais;
                if (p == null) throw new ExcepcionDatos("Faltan los datos del país.");
                parametros.Add(AccesoDatos.Parametro("@FormatoCodigoPostal", p.FormatoCodigoPostal));
                parametros.Add(AccesoDatos.Parametro("@FormatoRegistroIdentidadTributaria", p.FormatoRegistroIdentidadTributaria));
                parametros.Add(AccesoDatos.Parametro("@ValidacionRegistroIdentidadTributaria", p.ValidacionRegistroIdentidadTributaria));
                parametros.Add(AccesoDatos.Parametro("@Agrupaciones", p.Agrupaciones));
            }
            if (catalogo.Clave == "MONEDA")
            {
                parametros.Add(AccesoDatos.Parametro("@Decimales", fila.DecimalesMoneda));
                parametros.Add(AccesoDatos.ParametroDecimal("@Variacion", fila.PorcentajeVariacionMoneda, 10, 4));
            }
            if (catalogo.Clave == "CLAVE_UNIDAD")
            {
                parametros.Add(AccesoDatos.Parametro("@NotaUnidad", string.IsNullOrEmpty(fila.NotaUnidad) ? null : fila.NotaUnidad));
                parametros.Add(AccesoDatos.Parametro("@SimboloUnidad", string.IsNullOrEmpty(fila.SimboloUnidad) ? null : fila.SimboloUnidad));
            }
            if (catalogo.Clave == "TIPO_COMPROBANTE")
            {
                parametros.Add(AccesoDatos.ParametroDecimal("@ValorMaximo", fila.ValorMaximoComprobante, 24, 6));
                parametros.Add(AccesoDatos.ParametroDecimal("@ValorMaximoNS", fila.ValorMaximoNS, 24, 6));
                parametros.Add(AccesoDatos.ParametroDecimal("@ValorMaximoNdS", fila.ValorMaximoNdS, 24, 6));
            }
            if (nuevoId.HasValue)
            {
                parametros.Add(AccesoDatos.ParametroEntero("@Id", nuevoId.Value));
            }

            if (!string.IsNullOrWhiteSpace(catalogo.ColumnaTextoExtra))
            {
                string textoExtra = catalogo.Clave == "CLAVE_UNIDAD"
                    ? (string.IsNullOrWhiteSpace(fila.TextoExtra) ? null : fila.TextoExtra.Trim())
                    : (string.IsNullOrWhiteSpace(fila.TextoExtra) ? (fila.Descripcion ?? string.Empty) : fila.TextoExtra.Trim());

                parametros.Add(AccesoDatos.Parametro("@TextoExtra", textoExtra));
            }

            if (catalogo.TieneVigencia)
            {
                parametros.Add(ParametroFecha("@Inicio", fila.InicioVigencia));
                parametros.Add(ParametroFecha("@Fin", fila.FinVigencia));
            }

            if (catalogo.TieneActivo)
            {
                parametros.Add(AccesoDatos.Parametro("@Activo", fila.Activo));
            }

            return parametros.ToArray();
        }

        private static SqlParameter ParametroFecha(string nombre, DateTime? valor)
        {
            return new SqlParameter(nombre, SqlDbType.Date)
            {
                Value = valor.HasValue ? (object)valor.Value.Date : DBNull.Value
            };
        }

        private static readonly string[] CamposFormaPago =
        {
            "Bancarizado", "NumeroOperacion", "RFCEmisorCuentaOrdenante", "CuentaOrdenante", "PatronCuentaOrdenante",
            "RFCEmisorCuentaBeneficiario", "CuentaBeneficiario", "PatronCuentaBeneficiario",
            "TipoCadenaPago", "NombreBancoEmisorExtranjero"
        };
        private static readonly string[] CamposPais =
        {
            "FormatoCodigoPostal", "FormatoRegistroIdentidadTributaria",
            "ValidacionRegistroIdentidadTributaria", "Agrupaciones"
        };

        private static string Identificador(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre) || !IdentificadorValido.IsMatch(nombre.Trim()))
            {
                throw new ExcepcionDatos("Identificador de catálogo no válido: " + nombre, 0, false, null);
            }
            return nombre.Trim();
        }

        #endregion
    }
}
