using NomiMex.Entidades.Catalogos;
using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Procesos;
using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace NomiMex.Datos
{
    /// <summary>
    /// Acceso a las incidencias legales (faltas, retardos, horas extra...) del periodo. Viven en dbo.ProcIncidencias como
    /// movimientos de un concepto TipoConcepto 'I' de dbo.CatConcepto; la unidad de captura sale de FormaCalculo del concepto.
    /// </summary>
    public class IncidenciaDAL
    {
        private const string ColumnasListado =
            "SELECT i.IdIncidencia AS IncidenciaId, i.IdEmpleado AS EmpleadoId, e.NumeroEmpleado, " +
            "CONCAT(e.ApellidoPaterno, ' ', ISNULL(e.ApellidoMaterno + ' ', ''), e.Nombres) AS NombreEmpleado, " +
            "t.ClaveSAT AS Codigo, t.Descripcion AS TipoIncidencia, i.CantidadOValor AS Cantidad, " +
            "CASE t.FormaCalculo WHEN 'HORAS' THEN 'HORA' WHEN 'MONTO_FIJO' THEN 'MONTO' ELSE 'DIA' END AS Unidad, " +
            "i.FechaIncidencia, i.Estatus, i.Observaciones " +
            "FROM dbo.ProcIncidencias i " +
            "INNER JOIN dbo.CatEmpleado e ON e.EmpleadoId = i.IdEmpleado " +
            "INNER JOIN dbo.CatConcepto t ON t.ConceptoId = i.IdConceptoSAT AND t.TipoConcepto = 'I' ";

        public List<IncidenciaListado> ListarPorPeriodo(int periodoId)
        {
            DataTable tabla = AccesoDatos.Consultar(
                ColumnasListado +
                "WHERE i.IdPeriodo = @Periodo ORDER BY i.FechaIncidencia DESC, i.IdIncidencia DESC",
                AccesoDatos.Parametro("@Periodo", periodoId));

            List<IncidenciaListado> lista = new List<IncidenciaListado>();
            foreach (DataRow fila in tabla.Rows)
            {
                lista.Add(Leer(fila));
            }
            return lista;
        }

        /// <summary>Incidencias activas de un trabajador en el periodo (las que intervienen en su pre-recibo).</summary>
        public List<IncidenciaListado> ListarActivasPorEmpleado(int periodoId, int empleadoId)
        {
            DataTable tabla = AccesoDatos.Consultar(
                ColumnasListado +
                "WHERE i.IdPeriodo = @Periodo AND i.IdEmpleado = @Empleado AND i.Estatus = 'ACTIVA' " +
                "ORDER BY i.FechaIncidencia, i.IdIncidencia",
                AccesoDatos.Parametro("@Periodo", periodoId),
                AccesoDatos.Parametro("@Empleado", empleadoId));

            List<IncidenciaListado> lista = new List<IncidenciaListado>();
            foreach (DataRow fila in tabla.Rows)
            {
                lista.Add(Leer(fila));
            }
            return lista;
        }

        private static IncidenciaListado Leer(DataRow fila)
        {
            return new IncidenciaListado
            {
                IncidenciaId = Fila.Obtener<int>(fila, "IncidenciaId"),
                EmpleadoId = Fila.Obtener<int>(fila, "EmpleadoId"),
                NumeroEmpleado = Fila.Obtener<string>(fila, "NumeroEmpleado"),
                NombreEmpleado = Fila.Obtener<string>(fila, "NombreEmpleado"),
                TipoIncidencia = Fila.Obtener<string>(fila, "TipoIncidencia"),
                Codigo = Fila.Obtener<string>(fila, "Codigo"),
                Cantidad = Fila.Obtener<decimal>(fila, "Cantidad"),
                Unidad = Fila.Obtener<string>(fila, "Unidad"),
                FechaIncidencia = Fila.Obtener<DateTime>(fila, "FechaIncidencia"),
                Estatus = Fila.Obtener<string>(fila, "Estatus"),
                Observaciones = Fila.Obtener<string>(fila, "Observaciones")
            };
        }

        public int Insertar(ProcIncidencia i, int empresaId, CatTipoIncidencia tipo)
        {
            return AccesoDatos.EjecutarEnTransaccion((cn, tx) =>
            {
                DataRow periodo = ExigirPeriodoAbierto(cn, tx, i.PeriodoId.Value, empresaId);
                DateTime inicio = Fila.Obtener<DateTime>(periodo, "FechaInicio");
                DateTime fin = Fila.Obtener<DateTime>(periodo, "FechaFin");
                if (i.FechaIncidencia.Date < inicio || i.FechaIncidencia.Date > fin)
                    throw new ExcepcionDatos("La fecha de la incidencia ya no está dentro del periodo.", 0, true, null);
                if (i.Unidad == UnidadIncidencia.Dia && i.Cantidad > Fila.Obtener<decimal>(periodo, "DiasPeriodo"))
                    throw new ExcepcionDatos("Los días de la incidencia exceden los días del periodo.", 0, true, null);

                object conceptoValido = AccesoDatos.Escalar(cn, tx,
                    "SELECT COUNT(1) FROM dbo.CatConcepto WITH (HOLDLOCK) WHERE ConceptoId = @Tipo " +
                    "AND TipoConcepto = 'I' AND Activo = 1 AND ClaveSAT = @Codigo AND DisminuyeDias = @Disminuye " +
                    "AND CASE WHEN TipoHorasId IS NOT NULL OR (ClaveSAT = '019' AND FormaCalculo = 'HORAS') " +
                    "THEN 1 ELSE 0 END = @Horas",
                    AccesoDatos.Parametro("@Tipo", i.TipoIncidenciaId), AccesoDatos.Parametro("@Codigo", tipo.Codigo),
                    AccesoDatos.Parametro("@Disminuye", tipo.DisminuyeDias), AccesoDatos.Parametro("@Horas", tipo.GeneraHorasExtra));
                if (Convert.ToInt32(conceptoValido) != 1)
                    throw new ExcepcionDatos("El tipo de incidencia cambió o dejó de estar activo. Actualice el catálogo.", 0, true, null);

                object empleadoValido = AccesoDatos.Escalar(cn, tx,
                    "SELECT COUNT(1) FROM dbo.ProcPeriodoNomina pn " +
                    "JOIN dbo.CatEmpleado e WITH (UPDLOCK, HOLDLOCK) ON e.EmpresaId = pn.EmpresaId " +
                    "AND e.Estatus = 'ACTIVO' AND e.FechaIngreso <= pn.FechaFin " +
                    "LEFT JOIN dbo.CatEmpleadoDatosIMSS d WITH (HOLDLOCK) ON d.EmpleadoId = e.EmpleadoId " +
                    "OUTER APPLY (SELECT TOP 1 c.TipoRegimenId, c.RemuneracionDiaria FROM dbo.DocContratoEmpleado c WITH (HOLDLOCK) " +
                    "             WHERE c.EmpleadoId=e.EmpleadoId AND c.Activo=1 ORDER BY c.FechaInicio DESC, c.EmpleadoContratoId DESC) c " +
                    "WHERE pn.PeriodoId = @Periodo AND e.EmpleadoId = @Empleado AND " +
                    "(d.EmpleadoId IS NOT NULL OR (c.TipoRegimenId=6 AND c.RemuneracionDiaria>0)) AND " +
                    ConsultasPeriodo.EmpleadoPertenece("e", "pn"),
                    AccesoDatos.Parametro("@Periodo", i.PeriodoId.Value), AccesoDatos.Parametro("@Empleado", i.EmpleadoId));
                if (Convert.ToInt32(empleadoValido) != 1)
                    throw new ExcepcionDatos("El empleado ya no está activo o no pertenece a este periodo.", 0, true, null);

                if (tipo.Codigo == CodigoIncidencia.DiaFestivoLaborado)
                {
                    object festivo = AccesoDatos.Escalar(cn, tx,
                        "SELECT COUNT(1) FROM dbo.RelPeriodoDiaFestivo rf WITH (HOLDLOCK) " +
                        "JOIN dbo.CatDiaFestivo f WITH (HOLDLOCK) ON f.DiaFestivoId = rf.DiaFestivoId " +
                        "WHERE rf.PeriodoId = @Periodo AND f.Fecha = @Fecha",
                        AccesoDatos.Parametro("@Periodo", i.PeriodoId.Value), AccesoDatos.Parametro("@Fecha", i.FechaIncidencia.Date));
                    if (Convert.ToInt32(festivo) == 0 || i.Cantidad > 1m)
                        throw new ExcepcionDatos("El festivo cambió o la cantidad excede un día por fecha.", 0, true, null);
                    object duplicado = AccesoDatos.Escalar(cn, tx,
                        "SELECT COUNT(1) FROM dbo.ProcIncidencias WITH (UPDLOCK, HOLDLOCK) " +
                        "WHERE IdPeriodo = @Periodo AND IdEmpleado = @Empleado AND IdConceptoSAT = @Tipo " +
                        "AND FechaIncidencia = @Fecha AND Estatus = 'ACTIVA'",
                        AccesoDatos.Parametro("@Periodo", i.PeriodoId.Value), AccesoDatos.Parametro("@Empleado", i.EmpleadoId),
                        AccesoDatos.Parametro("@Tipo", i.TipoIncidenciaId), AccesoDatos.Parametro("@Fecha", i.FechaIncidencia.Date));
                    if (Convert.ToInt32(duplicado) > 0)
                        throw new ExcepcionDatos("Ya existe un festivo laborado para ese trabajador y fecha.", 0, true, null);
                }

                // El importe de la incidencia legal lo resuelve el motor de fórmulas del recibo.
                object id = AccesoDatos.Escalar(cn, tx,
                    "INSERT INTO dbo.ProcIncidencias (IdEmpleado, IdPeriodo, IdConceptoSAT, CantidadOValor, ImporteCalculado, FechaIncidencia, Estatus, Observaciones) " +
                    "VALUES (@Empleado, @Periodo, @Tipo, @Cantidad, 0, @Fecha, 'ACTIVA', @Obs); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    AccesoDatos.Parametro("@Empleado", i.EmpleadoId), AccesoDatos.Parametro("@Periodo", i.PeriodoId.Value),
                    AccesoDatos.Parametro("@Tipo", i.TipoIncidenciaId), AccesoDatos.ParametroDecimal("@Cantidad", i.Cantidad, 18, 4),
                    AccesoDatos.Parametro("@Fecha", i.FechaIncidencia.Date), AccesoDatos.Parametro("@Obs", i.Observaciones));
                AccesoDatos.EjecutarComando(cn, tx,
                    "UPDATE dbo.ProcPeriodoNomina SET Estatus = 'PRENOMINA' WHERE PeriodoId = @Periodo AND Estatus = 'CREADO'",
                    AccesoDatos.Parametro("@Periodo", i.PeriodoId.Value));
                return Convert.ToInt32(id);
            });
        }

        private const string ConsultaPeriodoAbierto =
            "SELECT Estatus, FechaInicio, FechaFin, DiasPeriodo FROM dbo.ProcPeriodoNomina WITH (UPDLOCK, HOLDLOCK) " +
            "WHERE PeriodoId = @Periodo AND EmpresaId = @Empresa";

        private static DataRow ExigirPeriodoAbierto(SqlConnection cn, SqlTransaction tx, int periodoId, int empresaId)
        {
            DataTable periodo = AccesoDatos.Consultar(cn, tx,
                ConsultaPeriodoAbierto,
                AccesoDatos.Parametro("@Periodo", periodoId), AccesoDatos.Parametro("@Empresa", empresaId));
            if (periodo.Rows.Count == 0)
                throw new ExcepcionDatos("El periodo no existe o no pertenece a la empresa seleccionada.", 0, true, null);
            string estatus = Fila.Obtener<string>(periodo.Rows[0], "Estatus");
            if (estatus != EstatusPeriodo.Creado && estatus != EstatusPeriodo.Prenomina)
                throw new ExcepcionDatos("El periodo ya no admite cambios.", 0, true, null);
            return periodo.Rows[0];
        }

        private const string CancelarIncidenciaSql =
            "UPDATE i SET Estatus = 'CANCELADA' FROM dbo.ProcIncidencias i " +
            "JOIN dbo.CatEmpleado e ON e.EmpleadoId = i.IdEmpleado AND e.EmpresaId = @Empresa " +
            "JOIN dbo.CatConcepto c ON c.ConceptoId = i.IdConceptoSAT AND c.TipoConcepto = 'I' " +
            "WHERE i.IdIncidencia = @Id AND i.IdPeriodo = @Periodo AND (@Empleado IS NULL OR i.IdEmpleado = @Empleado) " +
            "AND i.Estatus = 'ACTIVA' AND i.FechaIncidencia IS NOT NULL";

        private static bool CancelarIncidencia(SqlConnection cn, SqlTransaction tx, int empresaId, int periodoId, int? empleadoId, int incidenciaId)
        {
            return AccesoDatos.EjecutarComando(cn, tx,
                CancelarIncidenciaSql,
                AccesoDatos.Parametro("@Empresa", empresaId), AccesoDatos.Parametro("@Id", incidenciaId),
                AccesoDatos.Parametro("@Periodo", periodoId), AccesoDatos.ParametroEntero("@Empleado", empleadoId)) == 1;
        }

        /// <summary>Cancela una incidencia activa del periodo y la empresa indicados.</summary>
        public bool Cancelar(int empresaId, int periodoId, int incidenciaId)
        {
            return AccesoDatos.EjecutarEnTransaccion((cn, tx) =>
            {
                ExigirPeriodoAbierto(cn, tx, periodoId, empresaId);
                return CancelarIncidencia(cn, tx, empresaId, periodoId, null, incidenciaId);
            });
        }

        public void CancelarGrupo(int empresaId, int periodoId, int empleadoId, IList<int> ids)
        {
            AccesoDatos.EjecutarEnTransaccion((cn, tx) =>
            {
                ExigirPeriodoAbierto(cn, tx, periodoId, empresaId);
                foreach (int id in ids)
                {
                    if (!CancelarIncidencia(cn, tx, empresaId, periodoId, empleadoId, id))
                        throw new ExcepcionDatos("Una incidencia ya no pertenece al trabajador y periodo.", 50000, true, null);
                }
            });
        }
    }
}
