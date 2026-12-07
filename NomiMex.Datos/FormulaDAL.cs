using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace NomiMex.Datos
{
    /// <summary>
    /// Lee de la base las reglas con que se calcula el recibo: las fórmulas del motor (dbo.CatFormulaCalculo tipo RECIBO),
    /// los renglones automáticos del recibo (dbo.CatReciboRenglon) y los parámetros de cálculo (dbo.RelParametroCalculo).
    /// </summary>
    public class FormulaDAL
    {
        public const string TipoRecibo = "RECIBO";

        private const string ConsultaFormulas =
            "SELECT f.Nombre, f.ExpresionCalculo, f.Descripcion FROM dbo.CatFormulaCalculo f WITH (HOLDLOCK) " +
            "INNER JOIN dbo.CatTipoFormula tf WITH (HOLDLOCK) ON tf.TipoFormulaId = f.TipoFormulaId " +
            "WHERE f.Activa = 1 AND tf.Codigo = @Tipo ORDER BY f.Nombre";

        private const string ConsultaRenglones =
            "SELECT r.Orden, c.TipoConcepto, c.ClaveSAT, r.Descripcion, r.FormulaImporte, r.FormulaExento, r.VariableCantidad, r.CodigosOrigen " +
            "FROM dbo.CatReciboRenglon r WITH (HOLDLOCK) INNER JOIN dbo.CatConcepto c WITH (HOLDLOCK) ON c.ConceptoId = r.ConceptoId " +
            "WHERE r.Activo = 1 ORDER BY r.Orden, r.ReciboRenglonId";

        private const string ConsultaParametros =
            "SELECT Nombre, Valor, EmpresaId, PeriodoId, EmpleadoId FROM dbo.RelParametroCalculo WITH (HOLDLOCK) " +
            "WHERE Activo = 1 AND (EmpresaId IS NULL OR EmpresaId = @Empresa) AND (PeriodoId IS NULL OR PeriodoId = @Periodo)";

        /// <summary>Agrega a los parámetros del cálculo las fórmulas, los renglones y los parámetros aplicables a la empresa y al periodo.</summary>
        public void Cargar(ParametrosCalculoNomina p, int empresaId, int? periodoId)
        {
            p.Formulas = ListarFormulasRecibo();
            p.Renglones = ListarRenglones();
            p.Parametros = ListarParametros(empresaId, periodoId);
        }

        public List<FormulaCalculo> ListarFormulasRecibo()
        {
            return ListarFormulasRecibo(null, null);
        }

        private static List<FormulaCalculo> ListarFormulasRecibo(SqlConnection cn, SqlTransaction tx)
        {
            DataTable t = Consultar(cn, tx, ConsultaFormulas, AccesoDatos.Parametro("@Tipo", TipoRecibo));
            var lista = new List<FormulaCalculo>();
            foreach (DataRow f in t.Rows)
            {
                lista.Add(new FormulaCalculo
                {
                    Nombre = Fila.Obtener<string>(f, "Nombre"),
                    Expresion = Fila.Obtener<string>(f, "ExpresionCalculo"),
                    Descripcion = Fila.Obtener<string>(f, "Descripcion")
                });
            }
            return lista;
        }

        public List<RenglonRecibo> ListarRenglones()
        {
            return ListarRenglones(null, null);
        }

        private static List<RenglonRecibo> ListarRenglones(SqlConnection cn, SqlTransaction tx)
        {
            const string comprobar = "SELECT OBJECT_ID(N'dbo.CatReciboRenglon', N'U')";
            object existe = cn == null ? AccesoDatos.Escalar(comprobar) : AccesoDatos.Escalar(cn, tx, comprobar);
            if (existe == null || existe == System.DBNull.Value)
            {
                throw new ExcepcionDatos("La base de datos aún no tiene el motor de fórmulas del recibo (falta la tabla CatReciboRenglon). " +
                                         "Aplique el script de actualización de la base antes de calcular la nómina.", 0, true, null);
            }

            DataTable t = Consultar(cn, tx, ConsultaRenglones);
            var lista = new List<RenglonRecibo>();
            foreach (DataRow f in t.Rows)
            {
                lista.Add(new RenglonRecibo
                {
                    Orden = Fila.Obtener<int>(f, "Orden"),
                    TipoConcepto = Fila.Obtener<string>(f, "TipoConcepto"),
                    ClaveSAT = Fila.Obtener<string>(f, "ClaveSAT"),
                    Descripcion = Fila.Obtener<string>(f, "Descripcion"),
                    FormulaImporte = Fila.Obtener<string>(f, "FormulaImporte"),
                    FormulaExento = Fila.Obtener<string>(f, "FormulaExento"),
                    VariableCantidad = Fila.Obtener<string>(f, "VariableCantidad"),
                    CodigosOrigen = Fila.Obtener<string>(f, "CodigosOrigen")
                });
            }
            return lista;
        }

        /// <summary>Parámetros activos globales, de la empresa y del periodo (de todos sus trabajadores).</summary>
        public List<ParametroCalculo> ListarParametros(int empresaId, int? periodoId)
        {
            return ListarParametros(null, null, empresaId, periodoId);
        }

        private static List<ParametroCalculo> ListarParametros(SqlConnection cn, SqlTransaction tx, int empresaId, int? periodoId)
        {
            DataTable t = Consultar(cn, tx, ConsultaParametros,
                AccesoDatos.Parametro("@Empresa", empresaId),
                AccesoDatos.ParametroEntero("@Periodo", periodoId));
            var lista = new List<ParametroCalculo>();
            foreach (DataRow f in t.Rows)
            {
                lista.Add(new ParametroCalculo
                {
                    Nombre = Fila.Obtener<string>(f, "Nombre"),
                    Valor = Fila.Obtener<decimal>(f, "Valor"),
                    EmpresaId = Fila.Obtener<int?>(f, "EmpresaId"),
                    PeriodoId = Fila.Obtener<int?>(f, "PeriodoId"),
                    EmpleadoId = Fila.Obtener<int?>(f, "EmpleadoId")
                });
            }
            return lista;
        }

        internal static void ExigirReglasVigentes(SqlConnection cn, SqlTransaction tx, int empresaId, int periodoId,
                                                  IEnumerable<ParametrosCalculoNomina> calculadas)
        {
            List<ParametrosCalculoNomina> anteriores = calculadas.Distinct().ToList();
            if (anteriores.Count == 0 || anteriores.Any(p => p == null))
                throw new ExcepcionDatos("No se pudieron comprobar las reglas usadas en los recibos. Recargue la nómina.", 0, true, null);

            var actuales = new ParametrosCalculoNomina
            {
                Formulas = ListarFormulasRecibo(cn, tx),
                Renglones = ListarRenglones(cn, tx),
                Parametros = ListarParametros(cn, tx, empresaId, periodoId)
            };
            foreach (ParametrosCalculoNomina anterior in anteriores)
                ExigirCatalogoVigente(anterior, actuales);
        }

        private static void ExigirCatalogoVigente(ParametrosCalculoNomina anterior, ParametrosCalculoNomina actual)
        {
            if (anterior == null || actual == null ||
                anterior.Formulas == null || anterior.Renglones == null || anterior.Parametros == null ||
                actual.Formulas == null || actual.Renglones == null || actual.Parametros == null ||
                anterior.Formulas.Any(f => f == null) || actual.Formulas.Any(f => f == null) ||
                anterior.Renglones.Any(r => r == null) || actual.Renglones.Any(r => r == null) ||
                anterior.Parametros.Any(p => p == null) || actual.Parametros.Any(p => p == null))
                throw new ExcepcionDatos("No se pudieron comprobar las reglas usadas en los recibos. Recargue la nómina.", 0, true, null);

            bool formulas = anterior.Formulas.OrderBy(f => f.Nombre, StringComparer.Ordinal)
                .Select(f => new { f.Nombre, f.Expresion })
                .SequenceEqual(actual.Formulas.OrderBy(f => f.Nombre, StringComparer.Ordinal)
                    .Select(f => new { f.Nombre, f.Expresion }));
            bool renglones = anterior.Renglones.OrderBy(r => r.Orden)
                .Select(r => new
                {
                    r.Orden, r.TipoConcepto, r.ClaveSAT, r.Descripcion,
                    Importe = NormalizarVariable(r.FormulaImporte), Exento = NormalizarVariable(r.FormulaExento),
                    Cantidad = NormalizarVariable(r.VariableCantidad), r.CodigosOrigen
                })
                .SequenceEqual(actual.Renglones.OrderBy(r => r.Orden).Select(r => new
                {
                    r.Orden, r.TipoConcepto, r.ClaveSAT, r.Descripcion,
                    Importe = NormalizarVariable(r.FormulaImporte), Exento = NormalizarVariable(r.FormulaExento),
                    Cantidad = NormalizarVariable(r.VariableCantidad), r.CodigosOrigen
                }));
            bool parametros = anterior.Parametros.OrderBy(p => p.Nombre, StringComparer.Ordinal)
                .ThenBy(p => p.EmpresaId).ThenBy(p => p.PeriodoId).ThenBy(p => p.EmpleadoId).ThenBy(p => p.Valor)
                .Select(p => new { p.Nombre, p.Valor, p.EmpresaId, p.PeriodoId, p.EmpleadoId })
                .SequenceEqual(actual.Parametros.OrderBy(p => p.Nombre, StringComparer.Ordinal)
                    .ThenBy(p => p.EmpresaId).ThenBy(p => p.PeriodoId).ThenBy(p => p.EmpleadoId).ThenBy(p => p.Valor)
                    .Select(p => new { p.Nombre, p.Valor, p.EmpresaId, p.PeriodoId, p.EmpleadoId }));
            if (!formulas || !renglones || !parametros)
                throw new ExcepcionDatos("Las fórmulas, renglones o parámetros cambiaron durante el cálculo. Recargue la nómina.", 0, true, null);
        }

        private static string NormalizarVariable(string nombre)
        {
            return string.IsNullOrWhiteSpace(nombre) ? null : nombre.Trim().TrimStart('@');
        }

        private static DataTable Consultar(SqlConnection cn, SqlTransaction tx, string sql, params SqlParameter[] parametros)
        {
            return cn == null ? AccesoDatos.Consultar(sql, parametros) : AccesoDatos.Consultar(cn, tx, sql, parametros);
        }
    }
}
