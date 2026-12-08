using NomiMex.Entidades.Catalogos;
using NomiMex.Entidades.Procesos;
using NomiMex.Entidades.Relaciones;
using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace NomiMex.Datos
{
    /// <summary>
    /// Acceso a datos de las incidencias por concepto SAT. Única fuente de conceptos: dbo.CatConcepto (catálogo oficial
    /// de ingresos y deducciones). Las asignaciones individuales viven en dbo.RelEmpleadoIncidencia y los movimientos
    /// del periodo en dbo.ProcIncidencias.
    /// </summary>
    public class ConceptoIncidenciaDAL
    {
        internal const string ColumnasConcepto =
            "c.ConceptoId, c.ClaveSAT, c.TipoConcepto, c.Descripcion, c.EsGravado, c.FormaCalculo, c.FactorMultiplicador, c.EsIncidencia, c.EsBase, c.Activo, " +
            "c.FormulaId, (SELECT fi.Nombre FROM dbo.CatFormulaCalculo fi WHERE fi.FormulaId = c.FormulaId AND fi.Activa = 1) AS FormulaNombre, " +
            "(SELECT fi.ExpresionCalculo FROM dbo.CatFormulaCalculo fi WHERE fi.FormulaId = c.FormulaId AND fi.Activa = 1) AS FormulaExpresion";

        internal static CatConcepto LeerConcepto(DataRow f)
        {
            return new CatConcepto
            {
                FormulaId = Fila.Obtener<int?>(f, "FormulaId"),
                FormulaNombre = Fila.Obtener<string>(f, "FormulaNombre"),
                FormulaExpresion = Fila.Obtener<string>(f, "FormulaExpresion"),
                ConceptoId = Fila.Obtener<int>(f, "ConceptoId"),
                ClaveSAT = Fila.Obtener<string>(f, "ClaveSAT"),
                TipoConcepto = Fila.Obtener<string>(f, "TipoConcepto"),
                Descripcion = Fila.Obtener<string>(f, "Descripcion"),
                EsGravado = Fila.Obtener<bool>(f, "EsGravado"),
                FormaCalculo = Fila.Obtener<string>(f, "FormaCalculo"),
                FactorMultiplicador = Fila.Obtener<decimal>(f, "FactorMultiplicador"),
                EsIncidencia = Fila.Obtener<bool>(f, "EsIncidencia"),
                EsBase = Fila.Obtener<bool>(f, "EsBase"),
                Activo = Fila.Obtener<bool>(f, "Activo")
            };
        }

        internal const string SelectConcepto = "SELECT " + ColumnasConcepto + " FROM dbo.CatConcepto c ";

        /// <summary>Conceptos SAT capturables como incidencia (percepción o deducción).</summary>
        public List<CatConcepto> ListarConceptos()
        {
            DataTable t = AccesoDatos.Consultar(
                SelectConcepto + "WHERE c.EsIncidencia = 1 AND c.TipoConcepto IN ('P','D') ORDER BY c.TipoConcepto, c.ClaveSAT");
            var lista = new List<CatConcepto>();
            foreach (DataRow f in t.Rows) lista.Add(LeerConcepto(f));
            return lista;
        }

        /// <summary>Catálogo SAT completo de percepciones y deducciones activas (sin los conceptos base del motor).</summary>
        public List<CatConcepto> ListarCatalogo()
        {
            DataTable t = AccesoDatos.Consultar(
                SelectConcepto + "WHERE c.Activo = 1 AND c.EsBase = 0 AND c.TipoConcepto IN ('P','D') ORDER BY c.TipoConcepto, c.ClaveSAT");
            var lista = new List<CatConcepto>();
            foreach (DataRow f in t.Rows) lista.Add(LeerConcepto(f));
            return lista;
        }

        /// <summary>Define la regla de cálculo de un concepto SAT y lo habilita para capturarse como incidencia.</summary>
        public void HabilitarConcepto(int conceptoId, string formaCalculo, decimal factor, bool esGravado, int formulaId)
        {
            int filas = AccesoDatos.EjecutarComando(
                "UPDATE dbo.CatConcepto SET FormaCalculo = @Forma, FactorMultiplicador = @Factor, EsGravado = @Gravado, EsIncidencia = 1, " +
                "FormulaId = @Formula " +
                "WHERE ConceptoId = @Id AND Activo = 1 AND EsBase = 0 AND TipoConcepto IN ('P','D') " +
                "AND EXISTS (SELECT 1 FROM dbo.CatFormulaCalculo f JOIN dbo.CatTipoFormula t ON t.TipoFormulaId = f.TipoFormulaId " +
                "WHERE f.FormulaId = @Formula AND f.Activa = 1 AND t.Codigo IN ('INCIDENCIA','ARIT'))",
                AccesoDatos.Parametro("@Forma", formaCalculo), AccesoDatos.ParametroDecimal("@Factor", factor, 10, 4),
                AccesoDatos.Parametro("@Gravado", esGravado), AccesoDatos.Parametro("@Formula", formulaId),
                AccesoDatos.Parametro("@Id", conceptoId));
            if (filas != 1)
                throw new ExcepcionDatos("El concepto no existe, está inactivo, lo calcula el motor de nómina o la fórmula ya no está activa.",
                    50000, true, null);
        }

        /// <summary>Fórmulas activas que pueden dar el importe de una incidencia (tipos INCIDENCIA y ARIT de dbo.CatFormulaCalculo).</summary>
        public List<FormulaIncidencia> ListarFormulasIncidencia()
        {
            DataTable t = AccesoDatos.Consultar(
                "SELECT f.FormulaId, f.Nombre, f.Descripcion, f.ExpresionCalculo, t.Codigo FROM dbo.CatFormulaCalculo f " +
                "JOIN dbo.CatTipoFormula t ON t.TipoFormulaId = f.TipoFormulaId " +
                "WHERE f.Activa = 1 AND t.Codigo IN ('INCIDENCIA','ARIT') " +
                "ORDER BY CASE t.Codigo WHEN 'INCIDENCIA' THEN 0 ELSE 1 END, f.Nombre");
            var lista = new List<FormulaIncidencia>();
            foreach (DataRow f in t.Rows)
                lista.Add(new FormulaIncidencia
                {
                    FormulaId = Fila.Obtener<int>(f, "FormulaId"),
                    Nombre = Fila.Obtener<string>(f, "Nombre"),
                    Descripcion = Fila.Obtener<string>(f, "Descripcion"),
                    Expresion = Fila.Obtener<string>(f, "ExpresionCalculo"),
                    Tipo = Fila.Obtener<string>(f, "Codigo")
                });
            return lista;
        }

        public List<RelEmpleadoIncidencia> ListarAsignadas(int empleadoId)
        {
            DataTable t = AccesoDatos.Consultar(
                "SELECT r.IdEmpleadoIncidencia, r.IdEmpleado, r.IdConceptoSAT, r.CantidadOValor, r.EsPermanente, r.Observaciones, r.Activo, " +
                "c.EsBase, c.TipoConcepto, c.ClaveSAT + ' - ' + c.Descripcion AS Concepto " +
                "FROM dbo.RelEmpleadoIncidencia r JOIN dbo.CatConcepto c ON c.ConceptoId = r.IdConceptoSAT " +
                "WHERE r.IdEmpleado = @Empleado ORDER BY c.EsBase DESC, r.IdEmpleadoIncidencia",
                AccesoDatos.Parametro("@Empleado", empleadoId));
            var lista = new List<RelEmpleadoIncidencia>();
            foreach (DataRow f in t.Rows)
                lista.Add(new RelEmpleadoIncidencia
                {
                    IdEmpleadoIncidencia = Fila.Obtener<int>(f, "IdEmpleadoIncidencia"),
                    IdEmpleado = empleadoId,
                    IdConceptoSAT = Fila.Obtener<int>(f, "IdConceptoSAT"),
                    Concepto = Fila.Obtener<string>(f, "Concepto"),
                    TipoConcepto = Fila.Obtener<string>(f, "TipoConcepto"),
                    EsBase = Fila.Obtener<bool>(f, "EsBase"),
                    CantidadOValor = Fila.Obtener<decimal>(f, "CantidadOValor"),
                    EsPermanente = Fila.Obtener<bool>(f, "EsPermanente"),
                    Observaciones = Fila.Obtener<string>(f, "Observaciones"),
                    Activo = Fila.Obtener<bool>(f, "Activo")
                });
            return lista;
        }

        /// <summary>
        /// Percepciones que el motor calcula por su cuenta a partir de la cantidad capturada (horas extra, prima dominical,
        /// aguinaldo, prima vacacional, prima de antigüedad e indemnización): no viajan como línea de incidencia del recibo.
        /// </summary>
        internal const string NoCalculadoPorMotor =
            "NOT (c.TipoConcepto = 'P' AND c.ClaveSAT IN ('019','020','002','003','021','022','025'))";

        private const string ConsultaConceptosPeriodo =
            "SELECT i.IdIncidencia, i.IdPeriodo, i.IdEmpleado, i.IdConceptoSAT, i.CantidadOValor, i.ImporteCalculado, i.EsPermanente, i.Observaciones, " +
            ColumnasConcepto + " FROM dbo.ProcIncidencias i JOIN dbo.CatConcepto c ON c.ConceptoId = i.IdConceptoSAT AND c.TipoConcepto <> 'I' " +
            "WHERE i.IdPeriodo = @Periodo AND i.Estatus = 'ACTIVA' AND " + NoCalculadoPorMotor + " ORDER BY i.IdIncidencia";

        public List<ProcIncidenciaConcepto> ListarPeriodo(int periodoId)
        {
            DataTable t = AccesoDatos.Consultar(
                ConsultaConceptosPeriodo,
                AccesoDatos.Parametro("@Periodo", periodoId));
            var lista = new List<ProcIncidenciaConcepto>();
            foreach (DataRow f in t.Rows)
                lista.Add(new ProcIncidenciaConcepto
                {
                    IdIncidencia = Fila.Obtener<int>(f, "IdIncidencia"),
                    IdPeriodo = periodoId,
                    IdEmpleado = Fila.Obtener<int>(f, "IdEmpleado"),
                    IdConceptoSAT = Fila.Obtener<int>(f, "IdConceptoSAT"),
                    CantidadOValor = Fila.Obtener<decimal>(f, "CantidadOValor"),
                    ImporteCalculado = Fila.Obtener<decimal>(f, "ImporteCalculado"),
                    EsPermanente = Fila.Obtener<bool>(f, "EsPermanente"),
                    Observaciones = Fila.Obtener<string>(f, "Observaciones"),
                    Concepto = LeerConcepto(f)
                });
            return lista;
        }

        // El bloqueo del periodo serializa precarga, captura, eliminación y cierre.
        private const string ConsultaPeriodoAbierto =
            "SELECT Estatus FROM dbo.ProcPeriodoNomina WITH (UPDLOCK,HOLDLOCK) WHERE PeriodoId = @Periodo AND EmpresaId = @Empresa";

        private static void ExigirPeriodoAbierto(SqlConnection cn, SqlTransaction tx, int empresaId, int periodoId)
        {
            object estatus = AccesoDatos.Escalar(cn, tx,
                ConsultaPeriodoAbierto,
                AccesoDatos.Parametro("@Periodo", periodoId), AccesoDatos.Parametro("@Empresa", empresaId));
            if (!Equals(estatus, "CREADO") && !Equals(estatus, "PRENOMINA"))
                throw new ExcepcionDatos("El periodo no pertenece a la empresa seleccionada o ya no admite cambios.", 50000, true, null);
        }

        public void Inicializar(int empresaId, int periodoId, Func<CatConcepto, decimal, decimal, decimal, decimal> calcular)
        {
            AccesoDatos.EjecutarEnTransaccion((cn, tx) =>
            {
                ExigirPeriodoAbierto(cn, tx, empresaId, periodoId);
                bool inicializado = Convert.ToBoolean(AccesoDatos.Escalar(cn, tx,
                    "SELECT IncidenciasInicializadas FROM dbo.ProcPeriodoNomina WHERE PeriodoId = @Periodo",
                    AccesoDatos.Parametro("@Periodo", periodoId)));
                if (inicializado) return;

                DataTable existentes = AccesoDatos.Consultar(cn, tx,
                    "SELECT 1 FROM dbo.ProcIncidencias WHERE IdPeriodo = @Periodo AND FechaIncidencia IS NULL",
                    AccesoDatos.Parametro("@Periodo", periodoId));
                if (existentes.Rows.Count == 0)
                {
                    DataTable fijas = AccesoDatos.Consultar(cn, tx,
                        "EXEC dbo.sp_ListarIncidenciasFijasAplicables @PeriodoId = @Periodo",
                        AccesoDatos.Parametro("@Periodo", periodoId));
                    var horasPorEmpleado = new Dictionary<int, decimal>();
                    var conceptos = new Dictionary<int, CatConcepto>();
                    foreach (DataRow f in AccesoDatos.Consultar(cn, tx, SelectConcepto + "WHERE c.EsIncidencia = 1").Rows)
                    {
                        CatConcepto leido = LeerConcepto(f);
                        conceptos[leido.ConceptoId] = leido;
                    }
                    foreach (DataRow f in fijas.Rows)
                    {
                        CatConcepto c;
                        if (!conceptos.TryGetValue(Fila.Obtener<int>(f, "ConceptoId"), out c))
                            throw new ExcepcionDatos("Una incidencia permanente usa un concepto que ya no está habilitado.", 50000, true, null);
                        decimal cantidad = Fila.Obtener<decimal>(f, "CantidadOValor");
                        int empleadoId = Fila.Obtener<int>(f, "IdEmpleado");
                        decimal horas;
                        if (!horasPorEmpleado.TryGetValue(empleadoId, out horas))
                            horasPorEmpleado[empleadoId] = horas = HorasJornada(cn, tx, empleadoId);
                        Insertar(cn, tx, new ProcIncidenciaConcepto
                        {
                            IdPeriodo = periodoId,
                            IdEmpleado = empleadoId,
                            IdConceptoSAT = c.ConceptoId,
                            CantidadOValor = cantidad,
                            ImporteCalculado = calcular(c, cantidad, Fila.Obtener<decimal>(f, "SalarioDiario"), horas),
                            EsPermanente = true,
                            Observaciones = Fila.Obtener<string>(f, "Observaciones")
                        });
                    }
                }
                AccesoDatos.EjecutarComando(cn, tx,
                    "UPDATE dbo.ProcPeriodoNomina SET IncidenciasInicializadas = 1, " +
                    "Estatus = CASE WHEN EXISTS(SELECT 1 FROM dbo.ProcIncidencias WHERE IdPeriodo=@Periodo) THEN 'PRENOMINA' ELSE Estatus END " +
                    "WHERE PeriodoId = @Periodo",
                    AccesoDatos.Parametro("@Periodo", periodoId));
            });
        }

        private static void Insertar(SqlConnection cn, SqlTransaction tx, ProcIncidenciaConcepto i)
        {
            AccesoDatos.EjecutarComando(cn, tx,
                "INSERT dbo.ProcIncidencias(IdPeriodo,IdEmpleado,IdConceptoSAT,CantidadOValor,ImporteCalculado,EsPermanente,Observaciones) " +
                "VALUES(@Periodo,@Empleado,@Concepto,@Cantidad,@Importe,@Permanente,@Obs)",
                AccesoDatos.Parametro("@Periodo", i.IdPeriodo), AccesoDatos.Parametro("@Empleado", i.IdEmpleado),
                AccesoDatos.Parametro("@Concepto", i.IdConceptoSAT),
                AccesoDatos.ParametroDecimal("@Cantidad", i.CantidadOValor, 18, 4),
                AccesoDatos.ParametroDecimal("@Importe", i.ImporteCalculado, 18, 2),
                AccesoDatos.Parametro("@Permanente", i.EsPermanente), AccesoDatos.Parametro("@Obs", i.Observaciones));
        }

        private static decimal HorasJornada(SqlConnection cn, SqlTransaction tx, int empleadoId)
        {
            object horas = AccesoDatos.Escalar(cn, tx,
                "SELECT " + ConsultasJornada.HorasJornada("e") + " FROM dbo.CatEmpleado e WHERE e.EmpleadoId = @Empleado",
                AccesoDatos.Parametro("@Empleado", empleadoId));
            return horas == null ? 0m : Convert.ToDecimal(horas);
        }

        /// <summary>Sueldo diario base y horas de la jornada del trabajador; horas en 0 si no tiene turno ni jornada con horas.</summary>
        public BaseCalculoEmpleado ObtenerBaseCalculo(int empleadoId)
        {
            DataTable t = AccesoDatos.Consultar(
                "SELECT CASE WHEN c.TipoRegimenId=6 THEN COALESCE(c.RemuneracionDiaria, d.SalarioDiario, 0) " +
                "            ELSE ISNULL(d.SalarioDiario, 0) END AS SalarioDiario, " +
                ConsultasJornada.HorasJornada("e") + " AS HorasJornada " +
                "FROM dbo.CatEmpleado e LEFT JOIN dbo.CatEmpleadoDatosIMSS d ON d.EmpleadoId=e.EmpleadoId " +
                "OUTER APPLY (SELECT TOP 1 c.TipoRegimenId, c.RemuneracionDiaria FROM dbo.DocContratoEmpleado c " +
                "             WHERE c.EmpleadoId=e.EmpleadoId AND c.Activo=1 ORDER BY c.FechaInicio DESC, c.EmpleadoContratoId DESC) c " +
                "WHERE e.EmpleadoId=@Empleado AND (d.EmpleadoId IS NOT NULL OR (c.TipoRegimenId=6 AND c.RemuneracionDiaria>0))",
                AccesoDatos.Parametro("@Empleado", empleadoId));
            if (t.Rows.Count != 1) return null;
            return new BaseCalculoEmpleado
            {
                SalarioDiario = Fila.Obtener<decimal>(t.Rows[0], "SalarioDiario"),
                HorasJornada = Fila.Obtener<decimal>(t.Rows[0], "HorasJornada")
            };
        }

        public void Registrar(int empresaId, ProcIncidenciaConcepto i, RelEmpleadoIncidencia permanente,
            Func<CatConcepto, decimal, decimal, decimal, decimal> calcular)
        {
            AccesoDatos.EjecutarEnTransaccion((cn, tx) =>
            {
                ExigirPeriodoAbierto(cn, tx, empresaId, i.IdPeriodo);
                DataTable entrada = AccesoDatos.Consultar(cn, tx,
                    "SELECT CASE WHEN contrato.TipoRegimenId=6 THEN COALESCE(contrato.RemuneracionDiaria, d.SalarioDiario, 0) " +
                    "            ELSE ISNULL(d.SalarioDiario, 0) END AS SalarioDiario, " + ColumnasConcepto +
                    " FROM dbo.CatConcepto c " +
                    "JOIN dbo.CatEmpleado e ON e.EmpleadoId = @Empleado " +
                    "LEFT JOIN dbo.CatEmpleadoDatosIMSS d ON d.EmpleadoId = e.EmpleadoId " +
                    "OUTER APPLY (SELECT TOP 1 ec.TipoRegimenId, ec.RemuneracionDiaria FROM dbo.DocContratoEmpleado ec " +
                    "             WHERE ec.EmpleadoId=e.EmpleadoId AND ec.Activo=1 ORDER BY ec.FechaInicio DESC, ec.EmpleadoContratoId DESC) contrato " +
                    "JOIN dbo.ProcPeriodoNomina p ON p.PeriodoId = @Periodo " +
                    "WHERE c.ConceptoId = @Concepto AND c.Activo = 1 AND c.EsIncidencia = 1 AND e.Estatus = 'ACTIVO' " +
                    "AND e.EmpresaId = p.EmpresaId AND e.FechaIngreso <= p.FechaFin " +
                    "AND (d.EmpleadoId IS NOT NULL OR (contrato.TipoRegimenId=6 AND contrato.RemuneracionDiaria>0)) " +
                    "AND " + ConsultasPeriodo.EmpleadoPertenece("e", "p"),
                    AccesoDatos.Parametro("@Empleado", i.IdEmpleado), AccesoDatos.Parametro("@Periodo", i.IdPeriodo),
                    AccesoDatos.Parametro("@Concepto", i.IdConceptoSAT));
                if (entrada.Rows.Count != 1)
                    throw new ExcepcionDatos("El concepto o empleado ya no está activo para este periodo.", 50000, true, null);
                CatConcepto concepto = LeerConcepto(entrada.Rows[0]);
                i.ImporteCalculado = calcular(concepto, i.CantidadOValor,
                    Fila.Obtener<decimal>(entrada.Rows[0], "SalarioDiario"), HorasJornada(cn, tx, i.IdEmpleado));
                Insertar(cn, tx, i);
                if (permanente != null) GuardarAsignada(cn, tx, permanente);
                AccesoDatos.EjecutarComando(cn, tx,
                    "UPDATE dbo.ProcPeriodoNomina SET Estatus = 'PRENOMINA', IncidenciasInicializadas = 1 WHERE PeriodoId = @Periodo",
                    AccesoDatos.Parametro("@Periodo", i.IdPeriodo));
            });
        }

        /// <summary>Inicio de las observaciones de las incidencias que registran los módulos de PTU y de ajuste anual.</summary>
        public const string PrefijoPtu = "PTU del ejercicio ";
        public const string PrefijoAjusteAnual = "Ajuste anual de ISR ";

        private const string ConsultaPrestacionRelacionada =
            "SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.ProcVacacionesPeriodo v WHERE v.IncidenciaId=i.IdIncidencia) " +
            "OR (c.TipoConcepto='P' AND c.ClaveSAT='021' AND i.Observaciones LIKE N'Vacaciones del %') THEN 'VACACIONES' " +
            "WHEN c.TipoConcepto='P' AND c.ClaveSAT='002' AND EXISTS " +
            "(SELECT 1 FROM dbo.ProcAguinaldo a JOIN dbo.ProcPeriodoNomina p ON p.EjercicioId=a.EjercicioId " +
            "WHERE p.PeriodoId=i.IdPeriodo AND a.EmpleadoId=i.IdEmpleado) THEN 'AGUINALDO' " +
            "WHEN c.TipoConcepto='P' AND c.ClaveSAT='003' AND i.Observaciones LIKE N'" + PrefijoPtu + "%' THEN 'PTU' " +
            "WHEN c.TipoConcepto IN ('D','O') AND c.ClaveSAT IN ('101','004') AND i.Observaciones LIKE N'" + PrefijoAjusteAnual + "%' THEN 'AJUSTE' END " +
            "FROM dbo.ProcIncidencias i JOIN dbo.CatConcepto c ON c.ConceptoId=i.IdConceptoSAT " +
            "WHERE i.IdIncidencia=@Id AND i.IdPeriodo=@Periodo AND i.IdEmpleado=@Empleado";

        /// <summary>Quita la incidencia del periodo y, si se indica, también de la configuración permanente del empleado.</summary>
        public void Quitar(int empresaId, int periodoId, int empleadoId, int incidenciaId, bool tambienPermanente)
        {
            AccesoDatos.EjecutarEnTransaccion((cn, tx) =>
            {
                ExigirPeriodoAbierto(cn, tx, empresaId, periodoId);
                object conceptoId = AccesoDatos.Escalar(cn, tx,
                    "SELECT IdConceptoSAT FROM dbo.ProcIncidencias WHERE IdIncidencia=@Id AND IdPeriodo=@Periodo AND IdEmpleado=@Empleado AND FechaIncidencia IS NULL AND Estatus='ACTIVA'",
                    AccesoDatos.Parametro("@Id", incidenciaId), AccesoDatos.Parametro("@Periodo", periodoId),
                    AccesoDatos.Parametro("@Empleado", empleadoId));
                object prestacion = AccesoDatos.Escalar(cn, tx,
                    ConsultaPrestacionRelacionada,
                    AccesoDatos.Parametro("@Id", incidenciaId), AccesoDatos.Parametro("@Periodo", periodoId),
                    AccesoDatos.Parametro("@Empleado", empleadoId));
                if (Equals(prestacion, "VACACIONES"))
                    throw new ExcepcionDatos("No se puede quitar esta prima desde conceptos: puede estar vinculada al saldo de vacaciones. Revise el goce registrado.", 50000, true, null);
                if (Equals(prestacion, "AGUINALDO"))
                    throw new ExcepcionDatos("No se puede quitar este concepto: existe un aguinaldo anual registrado. Puede recalcularlo en el mismo periodo.", 50000, true, null);
                if (Equals(prestacion, "PTU") || Equals(prestacion, "AJUSTE"))
                    throw new ExcepcionDatos("Este concepto lo envió el módulo de " + (Equals(prestacion, "PTU") ? "PTU" : "ajuste anual de ISR") +
                        "; retírelo desde ese módulo para que su registro quede consistente.", 50000, true, null);
                int filas = AccesoDatos.EjecutarComando(cn, tx,
                    "DELETE dbo.ProcIncidencias WHERE IdIncidencia = @Id AND IdPeriodo = @Periodo AND IdEmpleado = @Empleado AND FechaIncidencia IS NULL AND Estatus = 'ACTIVA'",
                    AccesoDatos.Parametro("@Id", incidenciaId), AccesoDatos.Parametro("@Periodo", periodoId),
                    AccesoDatos.Parametro("@Empleado", empleadoId));
                if (filas != 1) throw new ExcepcionDatos("La incidencia ya no pertenece a este trabajador y periodo.", 50000, true, null);
                if (tambienPermanente && conceptoId != null && conceptoId != DBNull.Value)
                    AccesoDatos.EjecutarComando(cn, tx,
                        "UPDATE dbo.RelEmpleadoIncidencia SET Activo = 0 WHERE IdEmpleado = @Empleado AND IdConceptoSAT = @Concepto",
                        AccesoDatos.Parametro("@Empleado", empleadoId), AccesoDatos.Parametro("@Concepto", conceptoId));
            });
        }

        private static void ExigirEmpleadoDeEmpresa(SqlConnection cn, SqlTransaction tx, int empresaId, int empleadoId)
        {
            object existe = AccesoDatos.Escalar(cn, tx,
                "SELECT COUNT(1) FROM dbo.CatEmpleado WITH (UPDLOCK,HOLDLOCK) WHERE EmpleadoId = @Empleado AND EmpresaId = @Empresa",
                AccesoDatos.Parametro("@Empleado", empleadoId), AccesoDatos.Parametro("@Empresa", empresaId));
            if (Convert.ToInt32(existe) != 1)
                throw new ExcepcionDatos("El empleado no existe o no pertenece a la empresa seleccionada.", 50000, true, null);
        }

        public void GuardarAsignada(RelEmpleadoIncidencia r, int empresaId)
        {
            AccesoDatos.EjecutarEnTransaccion((cn, tx) =>
            {
                ExigirEmpleadoDeEmpresa(cn, tx, empresaId, r.IdEmpleado);
                GuardarAsignada(cn, tx, r);
            });
        }

        // Upsert por (empleado, concepto): una asignación individual por concepto SAT.
        private static void GuardarAsignada(SqlConnection cn, SqlTransaction tx, RelEmpleadoIncidencia r)
        {
            AccesoDatos.EjecutarComando(cn, tx,
                "MERGE dbo.RelEmpleadoIncidencia WITH (HOLDLOCK) AS t " +
                "USING (SELECT @Empleado AS IdEmpleado, @Concepto AS IdConceptoSAT) AS s " +
                "ON t.IdEmpleado = s.IdEmpleado AND t.IdConceptoSAT = s.IdConceptoSAT " +
                "WHEN MATCHED THEN UPDATE SET CantidadOValor=@Cantidad, EsPermanente=@Permanente, Observaciones=@Obs, Activo=@Activo " +
                "WHEN NOT MATCHED THEN INSERT(IdEmpleado,IdConceptoSAT,CantidadOValor,EsPermanente,Observaciones,Activo) " +
                "VALUES(@Empleado,@Concepto,@Cantidad,@Permanente,@Obs,@Activo);",
                AccesoDatos.Parametro("@Empleado", r.IdEmpleado), AccesoDatos.Parametro("@Concepto", r.IdConceptoSAT),
                AccesoDatos.ParametroDecimal("@Cantidad", r.CantidadOValor, 18, 4),
                AccesoDatos.Parametro("@Permanente", r.EsPermanente),
                AccesoDatos.Parametro("@Obs", r.Observaciones), AccesoDatos.Parametro("@Activo", r.Activo));
        }

        /// <summary>
        /// Conceptos base excluidos por trabajador aplicables al periodo (permanentes o del propio periodo), por empleado.
        /// La clave de cada concepto es "TipoConcepto|ClaveSAT" (p. ej. "D|001" IMSS, "D|002" ISR, "O|002" subsidio).
        /// </summary>
        private const string ConsultaExclusionesPeriodo =
            "SELECT x.EmpleadoId, c.TipoConcepto, c.ClaveSAT " +
            "FROM dbo.RelEmpleadoConceptoExcluido x JOIN dbo.CatConcepto c ON c.ConceptoId = x.ConceptoId " +
            "JOIN dbo.CatEmpleado e ON e.EmpleadoId = x.EmpleadoId " +
            "JOIN dbo.ProcPeriodoNomina p ON p.EmpresaId = e.EmpresaId AND p.PeriodoId = @Periodo " +
            "WHERE x.PeriodoId IS NULL OR x.PeriodoId = @Periodo";

        public Dictionary<int, HashSet<string>> ListarExclusionesBasePeriodo(int periodoId)
        {
            return LeerExclusionesBasePeriodo(AccesoDatos.Consultar(
                ConsultaExclusionesPeriodo, AccesoDatos.Parametro("@Periodo", periodoId)));
        }

        internal static Dictionary<int, HashSet<string>> ListarExclusionesBasePeriodo(SqlConnection cn, SqlTransaction tx, int periodoId)
        {
            return LeerExclusionesBasePeriodo(AccesoDatos.Consultar(cn, tx,
                ConsultaExclusionesPeriodo, AccesoDatos.Parametro("@Periodo", periodoId)));
        }

        private static Dictionary<int, HashSet<string>> LeerExclusionesBasePeriodo(DataTable t)
        {
            var dic = new Dictionary<int, HashSet<string>>();
            foreach (DataRow f in t.Rows)
            {
                int emp = Fila.Obtener<int>(f, "EmpleadoId");
                HashSet<string> set;
                if (!dic.TryGetValue(emp, out set)) dic[emp] = set = new HashSet<string>();
                set.Add(Fila.Obtener<string>(f, "TipoConcepto") + "|" + Fila.Obtener<string>(f, "ClaveSAT"));
            }
            return dic;
        }

        /// <summary>Exclusiones base permanentes (PeriodoId NULL) del trabajador, para la ficha del empleado.</summary>
        public ExclusionesBaseEmpleado ObtenerExclusionesBase(int empleadoId)
        {
            DataTable t = AccesoDatos.Consultar(
                "SELECT c.TipoConcepto, c.ClaveSAT " +
                "FROM dbo.RelEmpleadoConceptoExcluido x JOIN dbo.CatConcepto c ON c.ConceptoId = x.ConceptoId " +
                "WHERE x.EmpleadoId = @Empleado AND x.PeriodoId IS NULL",
                AccesoDatos.Parametro("@Empleado", empleadoId));
            var r = new ExclusionesBaseEmpleado();
            foreach (DataRow f in t.Rows)
            {
                string key = Fila.Obtener<string>(f, "TipoConcepto") + "|" + Fila.Obtener<string>(f, "ClaveSAT");
                if (key == "D|001") r.CalculaIMSS = false;
                else if (key == "D|002") r.RetieneISR = false;
                else if (key == "O|002") r.AplicaSubsidio = false;
            }
            return r;
        }

        /// <summary>Persiste las exclusiones base permanentes del trabajador (upsert/borrado por concepto).</summary>
        public void GuardarExclusionesBase(int empleadoId, ExclusionesBaseEmpleado e, int empresaId)
        {
            AccesoDatos.EjecutarEnTransaccion((cn, tx) =>
            {
                ExigirEmpleadoDeEmpresa(cn, tx, empresaId, empleadoId);
                AplicarExclusionPermanente(cn, tx, empleadoId, "D", "001", !e.CalculaIMSS);
                AplicarExclusionPermanente(cn, tx, empleadoId, "D", "002", !e.RetieneISR);
                AplicarExclusionPermanente(cn, tx, empleadoId, "O", "002", !e.AplicaSubsidio);
            });
        }

        private static void AplicarExclusionPermanente(SqlConnection cn, SqlTransaction tx, int empleadoId, string tipo, string clave, bool excluir)
        {
            if (excluir)
            {
                ExigirConceptoBase(cn, tx, tipo, clave);
                AccesoDatos.EjecutarComando(cn, tx,
                    "INSERT INTO dbo.RelEmpleadoConceptoExcluido (EmpleadoId, ConceptoId, PeriodoId) " +
                    "SELECT @Empleado, c.ConceptoId, NULL FROM dbo.CatConcepto c " +
                    "WHERE c.TipoConcepto = @Tipo AND c.ClaveSAT = @Clave AND NOT EXISTS (" +
                    "  SELECT 1 FROM dbo.RelEmpleadoConceptoExcluido x WHERE x.EmpleadoId = @Empleado AND x.ConceptoId = c.ConceptoId AND x.PeriodoId IS NULL)",
                    AccesoDatos.Parametro("@Empleado", empleadoId), AccesoDatos.Parametro("@Tipo", tipo), AccesoDatos.Parametro("@Clave", clave));
            }
            else
                AccesoDatos.EjecutarComando(cn, tx,
                    "DELETE x FROM dbo.RelEmpleadoConceptoExcluido x JOIN dbo.CatConcepto c ON c.ConceptoId = x.ConceptoId " +
                    "WHERE x.EmpleadoId = @Empleado AND x.PeriodoId IS NULL AND c.TipoConcepto = @Tipo AND c.ClaveSAT = @Clave",
                    AccesoDatos.Parametro("@Empleado", empleadoId), AccesoDatos.Parametro("@Tipo", tipo), AccesoDatos.Parametro("@Clave", clave));
        }

        private static void ExigirConceptoBase(SqlConnection cn, SqlTransaction tx, string tipo, string clave)
        {
            object existe = AccesoDatos.Escalar(cn, tx,
                "SELECT COUNT(1) FROM dbo.CatConcepto WITH (HOLDLOCK) WHERE TipoConcepto = @Tipo AND ClaveSAT = @Clave",
                AccesoDatos.Parametro("@Tipo", tipo), AccesoDatos.Parametro("@Clave", clave));
            if (Convert.ToInt32(existe) != 1)
                throw new ExcepcionDatos("El concepto base no existe en el catálogo.", 50000, true, null);
        }

        private static readonly string ConsultaEmpleadoPeriodo =
            "SELECT COUNT(1) FROM dbo.ProcPeriodoNomina p " +
            "JOIN dbo.CatEmpleado e WITH (UPDLOCK,HOLDLOCK) ON e.EmpresaId = p.EmpresaId AND e.Estatus = 'ACTIVO' AND e.FechaIngreso <= p.FechaFin " +
            "LEFT JOIN dbo.CatEmpleadoDatosIMSS d WITH (HOLDLOCK) ON d.EmpleadoId = e.EmpleadoId " +
            "OUTER APPLY (SELECT TOP 1 c.TipoRegimenId, c.RemuneracionDiaria FROM dbo.DocContratoEmpleado c WITH (HOLDLOCK) " +
            "             WHERE c.EmpleadoId=e.EmpleadoId AND c.Activo=1 ORDER BY c.FechaInicio DESC, c.EmpleadoContratoId DESC) c " +
            "WHERE p.PeriodoId = @Periodo AND e.EmpleadoId = @Empleado " +
            "AND (d.EmpleadoId IS NOT NULL OR (c.TipoRegimenId=6 AND c.RemuneracionDiaria>0)) AND " +
            ConsultasPeriodo.EmpleadoPertenece("e", "p");

        /// <summary>Excluye (o restaura) un concepto base para un trabajador solo en el periodo indicado.</summary>
        public void ExcluirConceptoPeriodo(int empresaId, int periodoId, int empleadoId, string tipo, string clave, bool excluir)
        {
            AccesoDatos.EjecutarEnTransaccion((cn, tx) =>
            {
                ExigirPeriodoAbierto(cn, tx, empresaId, periodoId);
                object pertenece = AccesoDatos.Escalar(cn, tx, ConsultaEmpleadoPeriodo,
                    AccesoDatos.Parametro("@Periodo", periodoId), AccesoDatos.Parametro("@Empleado", empleadoId));
                if (Convert.ToInt32(pertenece) != 1)
                    throw new ExcepcionDatos("El empleado ya no está activo o no pertenece a este periodo.", 50000, true, null);
                ExigirConceptoBase(cn, tx, tipo, clave);

                if (excluir)
                    AccesoDatos.EjecutarComando(cn, tx,
                        "INSERT INTO dbo.RelEmpleadoConceptoExcluido (EmpleadoId, ConceptoId, PeriodoId) " +
                        "SELECT @Empleado, c.ConceptoId, @Periodo FROM dbo.CatConcepto c " +
                        "WHERE c.TipoConcepto = @Tipo AND c.ClaveSAT = @Clave AND NOT EXISTS (" +
                        "  SELECT 1 FROM dbo.RelEmpleadoConceptoExcluido x WHERE x.EmpleadoId = @Empleado AND x.ConceptoId = c.ConceptoId AND x.PeriodoId = @Periodo)",
                        AccesoDatos.Parametro("@Empleado", empleadoId), AccesoDatos.Parametro("@Periodo", periodoId),
                        AccesoDatos.Parametro("@Tipo", tipo), AccesoDatos.Parametro("@Clave", clave));
                else
                    AccesoDatos.EjecutarComando(cn, tx,
                        "DELETE x FROM dbo.RelEmpleadoConceptoExcluido x JOIN dbo.CatConcepto c ON c.ConceptoId = x.ConceptoId " +
                        "WHERE x.EmpleadoId = @Empleado AND x.PeriodoId = @Periodo AND c.TipoConcepto = @Tipo AND c.ClaveSAT = @Clave",
                        AccesoDatos.Parametro("@Empleado", empleadoId), AccesoDatos.Parametro("@Periodo", periodoId),
                        AccesoDatos.Parametro("@Tipo", tipo), AccesoDatos.Parametro("@Clave", clave));
            });
        }

        /// <summary>Fórmula(s) de cálculo del concepto desde la BD (dbo.RelConceptoFormula/dbo.CatFormulaCalculo); null si no tiene.</summary>
        public string ObtenerFormulaConcepto(int conceptoId)
        {
            DataTable t = AccesoDatos.Consultar(
                "SELECT f.ExpresionCalculo, f.VariablesDisponibles FROM dbo.RelConceptoFormula rf " +
                "JOIN dbo.CatFormulaCalculo f ON f.FormulaId = rf.FormulaId AND f.Activa = 1 " +
                "WHERE rf.ConceptoId = @Concepto AND rf.Activa = 1 ORDER BY rf.OrdenEjecucion",
                AccesoDatos.Parametro("@Concepto", conceptoId));
            if (t.Rows.Count == 0) return null;
            var partes = new List<string>();
            foreach (DataRow f in t.Rows)
            {
                partes.Add(Fila.Obtener<string>(f, "ExpresionCalculo"));
            }
            return string.Join("   |   ", partes);
        }
    }
}
