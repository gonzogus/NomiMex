using System;
using System.Collections.Generic;
using System.Data;
using NomiMex.Entidades.Catalogos;

namespace NomiMex.Datos
{
    /// <summary>
    /// Mantenimiento del catálogo de fórmulas (dbo.CatFormulaCalculo) y de los parámetros de cálculo (dbo.RelParametroCalculo).
    /// La lectura para calcular sigue en <see cref="FormulaDAL"/>.
    /// </summary>
    public class FormulaCatalogoDAL
    {
        public List<CatTipoFormula> ListarTipos()
        {
            DataTable t = AccesoDatos.Consultar(
                "SELECT TipoFormulaId, Codigo, Descripcion, EjemploExpresion FROM dbo.CatTipoFormula WHERE Activo = 1 ORDER BY Codigo");
            var lista = new List<CatTipoFormula>();
            foreach (DataRow f in t.Rows)
            {
                lista.Add(new CatTipoFormula
                {
                    TipoFormulaId = Fila.Obtener<int>(f, "TipoFormulaId"),
                    Codigo = Fila.Obtener<string>(f, "Codigo"),
                    Descripcion = Fila.Obtener<string>(f, "Descripcion"),
                    EjemploExpresion = Fila.Obtener<string>(f, "EjemploExpresion")
                });
            }
            return lista;
        }

        public List<CatFormulaCalculo> ListarFormulas()
        {
            DataTable t = AccesoDatos.Consultar(
                "SELECT f.FormulaId, f.TipoFormulaId, tf.Codigo AS TipoCodigo, f.Nombre, f.Descripcion, f.ExpresionCalculo, " +
                "f.VariablesDisponibles, f.Activa, f.FechaCreacion, f.CreadoPor " +
                "FROM dbo.CatFormulaCalculo f INNER JOIN dbo.CatTipoFormula tf ON tf.TipoFormulaId = f.TipoFormulaId " +
                "ORDER BY tf.Codigo, f.Nombre");
            var lista = new List<CatFormulaCalculo>();
            foreach (DataRow f in t.Rows)
            {
                lista.Add(new CatFormulaCalculo
                {
                    FormulaId = Fila.Obtener<int>(f, "FormulaId"),
                    TipoFormulaId = Fila.Obtener<int>(f, "TipoFormulaId"),
                    TipoCodigo = Fila.Obtener<string>(f, "TipoCodigo"),
                    Nombre = Fila.Obtener<string>(f, "Nombre"),
                    Descripcion = Fila.Obtener<string>(f, "Descripcion"),
                    ExpresionCalculo = Fila.Obtener<string>(f, "ExpresionCalculo"),
                    VariablesDisponibles = Fila.Obtener<string>(f, "VariablesDisponibles"),
                    Activa = Fila.Obtener<bool>(f, "Activa"),
                    FechaCreacion = Fila.Obtener<DateTime>(f, "FechaCreacion"),
                    CreadoPor = Fila.Obtener<string>(f, "CreadoPor")
                });
            }
            return lista;
        }

        public bool ExisteNombreFormula(string nombre, int formulaIdExcluida)
        {
            object n = AccesoDatos.Escalar("SELECT COUNT(1) FROM dbo.CatFormulaCalculo WHERE Nombre = @Nombre AND FormulaId <> @Id",
                AccesoDatos.Parametro("@Nombre", nombre), AccesoDatos.Parametro("@Id", formulaIdExcluida));
            return Convert.ToInt32(n) > 0;
        }

        /// <summary>
        /// Textos que pueden mencionar la fórmula: expresiones de otras fórmulas activas, renglones activos del recibo y
        /// conceptos o relaciones que la usan por Id. Cada elemento es "origen|texto"; el negocio decide si la menciona.
        /// </summary>
        public List<KeyValuePair<string, string>> ListarUsos(int formulaId)
        {
            DataTable t = AccesoDatos.Consultar(
                "SELECT N'Fórmula ' + Nombre AS Origen, ExpresionCalculo AS Texto FROM dbo.CatFormulaCalculo WHERE Activa = 1 AND FormulaId <> @Id " +
                "UNION ALL SELECT N'Renglón del recibo ' + Descripcion, CONCAT(FormulaImporte, N' ', FormulaExento, N' ', VariableCantidad) " +
                "FROM dbo.CatReciboRenglon WHERE Activo = 1 " +
                "UNION ALL SELECT N'Concepto ' + ClaveSAT + N' ' + Descripcion, NULL FROM dbo.CatConcepto WHERE FormulaId = @Id " +
                "UNION ALL SELECT N'Relación concepto-fórmula ' + CONVERT(NVARCHAR(12), ConceptoFormulaId), NULL " +
                "FROM dbo.RelConceptoFormula WHERE Activa = 1 AND FormulaId = @Id",
                AccesoDatos.Parametro("@Id", formulaId));
            var lista = new List<KeyValuePair<string, string>>();
            foreach (DataRow f in t.Rows)
                lista.Add(new KeyValuePair<string, string>(Fila.Obtener<string>(f, "Origen"), Fila.Obtener<string>(f, "Texto")));
            return lista;
        }

        public int InsertarFormula(CatFormulaCalculo f, string usuario)
        {
            object id = AccesoDatos.Escalar(
                "INSERT INTO dbo.CatFormulaCalculo (TipoFormulaId, Nombre, Descripcion, ExpresionCalculo, VariablesDisponibles, Activa, CreadoPor) " +
                "VALUES (@Tipo, @Nombre, @Descripcion, @Expresion, @Variables, @Activa, @Usuario); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                AccesoDatos.Parametro("@Tipo", f.TipoFormulaId),
                AccesoDatos.Parametro("@Nombre", f.Nombre),
                AccesoDatos.Parametro("@Descripcion", (object)f.Descripcion ?? DBNull.Value),
                AccesoDatos.Parametro("@Expresion", f.ExpresionCalculo),
                AccesoDatos.Parametro("@Variables", (object)f.VariablesDisponibles ?? DBNull.Value),
                AccesoDatos.Parametro("@Activa", f.Activa),
                AccesoDatos.Parametro("@Usuario", (object)usuario ?? DBNull.Value));
            return Convert.ToInt32(id);
        }

        public void ActualizarFormula(CatFormulaCalculo f)
        {
            int filas = AccesoDatos.EjecutarComando(
                "UPDATE dbo.CatFormulaCalculo SET TipoFormulaId = @Tipo, Nombre = @Nombre, Descripcion = @Descripcion, " +
                "ExpresionCalculo = @Expresion, VariablesDisponibles = @Variables, Activa = @Activa WHERE FormulaId = @Id",
                AccesoDatos.Parametro("@Tipo", f.TipoFormulaId),
                AccesoDatos.Parametro("@Nombre", f.Nombre),
                AccesoDatos.Parametro("@Descripcion", (object)f.Descripcion ?? DBNull.Value),
                AccesoDatos.Parametro("@Expresion", f.ExpresionCalculo),
                AccesoDatos.Parametro("@Variables", (object)f.VariablesDisponibles ?? DBNull.Value),
                AccesoDatos.Parametro("@Activa", f.Activa),
                AccesoDatos.Parametro("@Id", f.FormulaId));
            if (filas == 0) throw new ExcepcionDatos("La fórmula ya no existe; recargue el catálogo.", 0, true, null);
        }

        /// <summary>Parámetros globales y los de la empresa indicada (incluidos los de sus periodos y empleados, solo lectura).</summary>
        public List<RelParametroCalculo> ListarParametros(int empresaId)
        {
            DataTable t = AccesoDatos.Consultar(
                "SELECT p.ParametroId, p.Nombre, p.Valor, p.EmpresaId, p.PeriodoId, p.EmpleadoId, p.Activo, " +
                "CASE WHEN p.EmpleadoId IS NOT NULL THEN N'Empleado ' + ISNULL(e.NumeroEmpleado, CONVERT(NVARCHAR(12), p.EmpleadoId)) " +
                "     WHEN p.PeriodoId IS NOT NULL THEN N'Periodo ' + CONVERT(NVARCHAR(12), p.PeriodoId) " +
                "     WHEN p.EmpresaId IS NOT NULL THEN N'Empresa activa' ELSE N'Global' END AS Alcance " +
                "FROM dbo.RelParametroCalculo p LEFT JOIN dbo.CatEmpleado e ON e.EmpleadoId = p.EmpleadoId " +
                "WHERE p.EmpresaId IS NULL AND p.PeriodoId IS NULL AND p.EmpleadoId IS NULL OR p.EmpresaId = @Empresa " +
                "ORDER BY p.Nombre, CASE WHEN p.EmpresaId IS NULL THEN 0 ELSE 1 END, p.PeriodoId, p.EmpleadoId",
                AccesoDatos.Parametro("@Empresa", empresaId));
            var lista = new List<RelParametroCalculo>();
            foreach (DataRow f in t.Rows)
            {
                lista.Add(new RelParametroCalculo
                {
                    ParametroId = Fila.Obtener<int>(f, "ParametroId"),
                    Nombre = Fila.Obtener<string>(f, "Nombre"),
                    Valor = Fila.Obtener<decimal>(f, "Valor"),
                    EmpresaId = Fila.Obtener<int?>(f, "EmpresaId"),
                    PeriodoId = Fila.Obtener<int?>(f, "PeriodoId"),
                    EmpleadoId = Fila.Obtener<int?>(f, "EmpleadoId"),
                    Activo = Fila.Obtener<bool>(f, "Activo"),
                    Alcance = Fila.Obtener<string>(f, "Alcance")
                });
            }
            return lista;
        }

        /// <summary>¿Hay otro parámetro activo con el mismo nombre y exactamente el mismo alcance global/empresa?</summary>
        public bool ExisteParametroActivo(string nombre, int? empresaId, int parametroIdExcluido)
        {
            object n = AccesoDatos.Escalar(
                "SELECT COUNT(1) FROM dbo.RelParametroCalculo WHERE Activo = 1 AND Nombre = @Nombre AND ParametroId <> @Id " +
                "AND PeriodoId IS NULL AND EmpleadoId IS NULL AND ((@Empresa IS NULL AND EmpresaId IS NULL) OR EmpresaId = @Empresa)",
                AccesoDatos.Parametro("@Nombre", nombre),
                AccesoDatos.Parametro("@Id", parametroIdExcluido),
                AccesoDatos.ParametroEntero("@Empresa", empresaId));
            return Convert.ToInt32(n) > 0;
        }

        public int InsertarParametro(RelParametroCalculo p)
        {
            object id = AccesoDatos.Escalar(
                "INSERT INTO dbo.RelParametroCalculo (Nombre, Valor, EmpresaId, Activo) VALUES (@Nombre, @Valor, @Empresa, @Activo); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                AccesoDatos.Parametro("@Nombre", p.Nombre),
                AccesoDatos.ParametroDecimal("@Valor", p.Valor, 18, 6),
                AccesoDatos.ParametroEntero("@Empresa", p.EmpresaId),
                AccesoDatos.Parametro("@Activo", p.Activo));
            return Convert.ToInt32(id);
        }

        /// <summary>Actualiza valor y vigencia; el nombre y el alcance no cambian para no mover reglas ya usadas.</summary>
        public void ActualizarParametro(RelParametroCalculo p)
        {
            int filas = AccesoDatos.EjecutarComando(
                "UPDATE dbo.RelParametroCalculo SET Valor = @Valor, Activo = @Activo " +
                "WHERE ParametroId = @Id AND PeriodoId IS NULL AND EmpleadoId IS NULL",
                AccesoDatos.ParametroDecimal("@Valor", p.Valor, 18, 6),
                AccesoDatos.Parametro("@Activo", p.Activo),
                AccesoDatos.Parametro("@Id", p.ParametroId));
            if (filas == 0) throw new ExcepcionDatos("El parámetro ya no existe o no se edita desde aquí; recargue la lista.", 0, true, null);
        }
    }
}
