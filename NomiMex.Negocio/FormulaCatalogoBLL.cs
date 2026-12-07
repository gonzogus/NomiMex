using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NomiMex.Datos;
using NomiMex.Entidades.Catalogos;
using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Vistas;

namespace NomiMex.Negocio
{
    /// <summary>
    /// Mantenimiento de las reglas de cálculo: fórmulas (dbo.CatFormulaCalculo) y parámetros (dbo.RelParametroCalculo).
    /// Toda expresión se comprueba con el mismo analizador que usa el cálculo (<see cref="MotorFormulas"/>) antes de guardarse.
    /// </summary>
    public class FormulaCatalogoBLL : BllBase
    {
        public const string TipoRecibo = FormulaDAL.TipoRecibo;
        private const decimal ValorMaximo = 999999999999.999999m;

        private readonly FormulaCatalogoDAL _dal = new FormulaCatalogoDAL();

        public List<CatTipoFormula> ListarTipos()
        {
            ControlAcceso.Exigir(ModuloSistema.Configuracion, AccionSistema.Consultar);
            return Ejecutar(() => _dal.ListarTipos());
        }

        public List<CatFormulaCalculo> ListarFormulas()
        {
            ControlAcceso.Exigir(ModuloSistema.Configuracion, AccionSistema.Consultar);
            return Ejecutar(() => _dal.ListarFormulas());
        }

        /// <summary>Analiza la expresión sin guardarla; se usa para la validación en vivo del editor.</summary>
        public static ResultadoValidacionFormula Validar(string expresion)
        {
            var resultado = new ResultadoValidacionFormula { Variables = Variables(expresion) };
            try
            {
                new MotorFormulas(new[] { new FormulaCalculo { Nombre = "VALIDACION", Expresion = expresion } });
                resultado.Valida = true;
                resultado.Mensaje = resultado.Variables.Count == 0
                    ? "Expresión válida (sin variables)."
                    : "Expresión válida. Variables: " + string.Join(", ", resultado.Variables.Select(v => "@" + v));
            }
            catch (ExcepcionNegocio ex)
            {
                resultado.Mensaje = ex.Message.Replace("La fórmula 'VALIDACION' ", "La expresión ");
            }
            return resultado;
        }

        /// <summary>Variables (@NOMBRE) usadas en la expresión, sin repetir y en orden de aparición.</summary>
        public static List<string> Variables(string expresion)
        {
            if (string.IsNullOrEmpty(expresion)) return new List<string>();
            return Regex.Matches(expresion, @"@([A-Za-z_][A-Za-z0-9_]*)").Cast<Match>()
                .Select(m => m.Groups[1].Value.ToUpperInvariant()).Distinct().ToList();
        }

        /// <summary>¿El texto menciona la fórmula o variable <paramref name="nombre"/> (con o sin @)?</summary>
        public static bool Menciona(string texto, string nombre)
        {
            if (string.IsNullOrEmpty(texto) || string.IsNullOrEmpty(nombre)) return false;
            return Regex.IsMatch(texto, @"(?<![A-Za-z0-9_])@?" + Regex.Escape(nombre) + @"(?![A-Za-z0-9_])", RegexOptions.IgnoreCase);
        }

        /// <summary>Inserta o actualiza la fórmula y devuelve su Id.</summary>
        public int GuardarFormula(CatFormulaCalculo formula)
        {
            ControlAcceso.Exigir(ModuloSistema.Configuracion, AccionSistema.Escribir);
            if (formula == null) throw new ExcepcionNegocio("No hay fórmula que guardar.");

            string nombre = Validador.Requerido(formula.Nombre, "Nombre", 100).ToUpperInvariant();
            if (!MotorFormulas.EsNombreValido(nombre))
                throw new ExcepcionNegocio("El nombre solo admite letras sin acento, números y guion bajo, y debe empezar con letra: " +
                                           "se usa como variable (@" + nombre + ") en otras fórmulas.");
            Validador.SeleccionRequerida(formula.TipoFormulaId == 0 ? (int?)null : formula.TipoFormulaId, "Tipo de fórmula");
            string expresion = Validador.Requerido(formula.ExpresionCalculo, "Expresión", 1000);
            ResultadoValidacionFormula sintaxis = Validar(expresion);
            if (!sintaxis.Valida) throw new ExcepcionNegocio(sintaxis.Mensaje);
            if (sintaxis.Variables.Contains(nombre))
                throw new ExcepcionNegocio("La fórmula no puede usarse a sí misma (@" + nombre + "): provocaría un ciclo.");

            var datos = new CatFormulaCalculo
            {
                FormulaId = formula.FormulaId,
                TipoFormulaId = formula.TipoFormulaId,
                Nombre = nombre,
                Descripcion = Validador.Opcional(formula.Descripcion, "Descripción", 300),
                ExpresionCalculo = expresion,
                VariablesDisponibles = Validador.Opcional(formula.VariablesDisponibles, "Variables disponibles", 500),
                Activa = formula.Activa
            };

            return Ejecutar(() =>
            {
                if (_dal.ExisteNombreFormula(nombre, datos.FormulaId))
                    throw new ExcepcionNegocio("Ya existe otra fórmula llamada " + nombre + ".");

                List<CatFormulaCalculo> catalogo = _dal.ListarFormulas();
                CatTipoFormula tipo = _dal.ListarTipos().FirstOrDefault(t => t.TipoFormulaId == datos.TipoFormulaId);
                if (tipo == null) throw new ExcepcionNegocio("El tipo de fórmula seleccionado no existe o está inactivo.");

                if (datos.FormulaId > 0)
                {
                    CatFormulaCalculo original = catalogo.FirstOrDefault(f => f.FormulaId == datos.FormulaId);
                    if (original == null) throw new ExcepcionNegocio("La fórmula ya no existe; recargue el catálogo.");
                    ExigirSinUsos(original, datos);
                }

                if (tipo.Codigo == TipoRecibo && datos.Activa)
                {
                    // El cálculo carga todas las fórmulas RECIBO juntas: se comprueba que el conjunto resultante siga siendo válido
                    IEnumerable<FormulaCalculo> recibo = catalogo
                        .Where(f => f.Activa && f.TipoCodigo == TipoRecibo && f.FormulaId != datos.FormulaId)
                        .Select(f => new FormulaCalculo { Nombre = f.Nombre, Expresion = f.ExpresionCalculo })
                        .Concat(new[] { new FormulaCalculo { Nombre = datos.Nombre, Expresion = datos.ExpresionCalculo } });
                    new MotorFormulas(recibo);
                }

                if (datos.FormulaId > 0)
                {
                    _dal.ActualizarFormula(datos);
                    return datos.FormulaId;
                }
                return _dal.InsertarFormula(datos, DispersionBLL.Usuario());
            });
        }

        // Renombrar, desactivar o cambiar de tipo una fórmula en uso rompería el cálculo: se exige liberar antes sus usos
        private void ExigirSinUsos(CatFormulaCalculo original, CatFormulaCalculo nueva)
        {
            bool renombra = !string.Equals(original.Nombre, nueva.Nombre, StringComparison.OrdinalIgnoreCase);
            bool desactiva = original.Activa && !nueva.Activa;
            bool cambiaTipo = original.TipoFormulaId != nueva.TipoFormulaId;
            if (!renombra && !desactiva && !cambiaTipo) return;

            List<string> usos = _dal.ListarUsos(original.FormulaId)
                .Where(u => u.Value == null ? (desactiva || cambiaTipo) : Menciona(u.Value, original.Nombre))
                .Select(u => u.Key).Distinct().ToList();
            if (usos.Count == 0) return;

            string accion = renombra ? "renombrar" : desactiva ? "desactivar" : "cambiar de tipo";
            throw new ExcepcionNegocio("No se puede " + accion + " la fórmula " + original.Nombre + " porque está en uso por:\n• " +
                                       string.Join("\n• ", usos.Take(10)) + (usos.Count > 10 ? "\n• … y " + (usos.Count - 10) + " más" : "") +
                                       "\n\nActualice primero esos elementos o cree una fórmula nueva.");
        }

        /// <summary>Parámetros globales y, si <paramref name="empresaId"/> es mayor que cero, los de esa empresa (debe ser la activa).</summary>
        public List<RelParametroCalculo> ListarParametros(int empresaId)
        {
            ControlAcceso.Exigir(ModuloSistema.Configuracion, AccionSistema.Consultar);
            if (empresaId > 0) SesionActual.ExigirEmpresa(empresaId);
            return Ejecutar(() => _dal.ListarParametros(empresaId));
        }

        /// <summary>Inserta o actualiza un parámetro global o de la empresa activa y devuelve su Id.</summary>
        public int GuardarParametro(RelParametroCalculo parametro, int empresaId)
        {
            ControlAcceso.Exigir(ModuloSistema.Configuracion, AccionSistema.Escribir);
            if (empresaId > 0) SesionActual.ExigirEmpresa(empresaId);
            if (parametro == null) throw new ExcepcionNegocio("No hay parámetro que guardar.");
            if (!parametro.Editable)
                throw new ExcepcionNegocio("Los parámetros de periodo o de empleado se administran desde su propio módulo.");
            if (parametro.EmpresaId.HasValue && parametro.EmpresaId.Value != empresaId)
                throw new ExcepcionNegocio("Solo se pueden editar parámetros globales o de la empresa activa.");

            string nombre = Validador.Requerido(parametro.Nombre, "Nombre del parámetro", 60).TrimStart('@').ToUpperInvariant();
            if (!MotorFormulas.EsNombreValido(nombre))
                throw new ExcepcionNegocio("El nombre del parámetro solo admite letras sin acento, números y guion bajo, empezando con letra.");
            if (Math.Abs(parametro.Valor) > ValorMaximo || Math.Round(parametro.Valor, 6) != parametro.Valor)
                throw new ExcepcionNegocio("El valor debe caber en DECIMAL(18,6): hasta 12 enteros y 6 decimales.");

            var datos = new RelParametroCalculo
            {
                ParametroId = parametro.ParametroId,
                Nombre = nombre,
                Valor = parametro.Valor,
                EmpresaId = parametro.EmpresaId,
                Activo = parametro.Activo
            };
            return Ejecutar(() =>
            {
                if (_dal.ListarFormulas().Any(f => f.Activa && string.Equals(f.Nombre, nombre, StringComparison.OrdinalIgnoreCase)))
                    throw new ExcepcionNegocio("Ya hay una fórmula activa llamada " + nombre + "; el parámetro quedaría oculto por ella.");
                if (datos.Activo && _dal.ExisteParametroActivo(nombre, datos.EmpresaId, datos.ParametroId))
                    throw new ExcepcionNegocio("Ya existe un parámetro activo " + nombre + " con el mismo alcance; edite ese registro.");
                if (datos.ParametroId > 0)
                {
                    _dal.ActualizarParametro(datos);
                    return datos.ParametroId;
                }
                return _dal.InsertarParametro(datos);
            });
        }
    }

    public class ResultadoValidacionFormula
    {
        public bool Valida { get; set; }
        public string Mensaje { get; set; }
        public List<string> Variables { get; set; }
    }
}
