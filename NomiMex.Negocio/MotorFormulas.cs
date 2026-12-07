using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace NomiMex.Negocio
{
    /// <summary>
    /// Evalúa las fórmulas de dbo.CatFormulaCalculo con las que se calcula el recibo de nómina. Una fórmula es una expresión
    /// aritmética cuyo nombre sirve de variable para las demás, de modo que cambiar una regla es cambiar su expresión:
    ///   - Variables: @NOMBRE. Puede ser un dato del trabajador o del periodo, otra fórmula o un parámetro de cálculo.
    ///   - Operadores: + - * / y paréntesis; comparaciones &lt; &lt;= &gt; &gt;= = &lt;&gt; (valen 1 si se cumplen y 0 si no).
    ///   - Funciones: SI(condición, valor_si, valor_no), MIN, MAX, REDONDEAR(valor, decimales), ABS, Y, O, NO y las que
    ///     aporte quien calcula (por ejemplo TARIFA_ISR). SI solo evalúa la rama que corresponde.
    /// Las fórmulas se evalúan solo cuando se necesitan y una sola vez por trabajador; el orden lo dan sus referencias.
    /// </summary>
    public sealed class MotorFormulas
    {
        private readonly Dictionary<string, Nodo> _formulas = new Dictionary<string, Nodo>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, string> _expresiones = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        public MotorFormulas(IEnumerable<FormulaCalculo> formulas)
        {
            foreach (FormulaCalculo f in formulas ?? Enumerable.Empty<FormulaCalculo>())
            {
                string nombre = (f.Nombre ?? string.Empty).Trim();
                if (!EsNombreValido(nombre))
                {
                    throw new ExcepcionNegocio("La fórmula '" + nombre + "' no tiene un nombre utilizable como variable: use solo letras " +
                                               "sin acento, números y guion bajo, empezando con letra.");
                }
                if (_formulas.ContainsKey(nombre))
                {
                    throw new ExcepcionNegocio("La fórmula '" + nombre + "' está repetida en el catálogo.");
                }
                _formulas[nombre] = new Analizador(nombre, f.Expresion).Analizar();
                _expresiones[nombre] = (f.Expresion ?? string.Empty).Trim();
            }
        }

        public bool Existe(string nombre)
        {
            return nombre != null && _formulas.ContainsKey(nombre.Trim());
        }

        public IEnumerable<string> Nombres
        {
            get { return _formulas.Keys; }
        }

        /// <summary>Nombres válidos: letras sin acento, dígitos y guion bajo, empezando con letra o guion bajo.</summary>
        public static bool EsNombreValido(string nombre)
        {
            if (string.IsNullOrEmpty(nombre) || !(EsLetra(nombre[0]) || nombre[0] == '_'))
            {
                return false;
            }
            return nombre.All(c => EsLetra(c) || (c >= '0' && c <= '9') || c == '_');
        }

        private static bool EsLetra(char c)
        {
            return (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z');
        }

        /// <summary>
        /// Prepara el cálculo de un trabajador. Una variable se busca primero en los datos, luego entre las fórmulas y al
        /// final entre los parámetros; <paramref name="funciones"/> resuelve las funciones que no son del motor.
        /// </summary>
        public Sesion CrearSesion(Func<string, decimal?> datos, Func<string, decimal?> parametros = null,
                                  Func<string, decimal[], decimal?> funciones = null)
        {
            return new Sesion(this, datos, parametros, funciones);
        }

        /// <summary>Valores ya calculados de un trabajador; cada fórmula se evalúa a lo más una vez.</summary>
        public sealed class Sesion
        {
            private readonly MotorFormulas _motor;
            private readonly Func<string, decimal?> _datos;
            private readonly Func<string, decimal?> _parametros;
            private readonly Func<string, decimal[], decimal?> _funciones;
            private readonly Dictionary<string, decimal> _valores = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            private readonly List<string> _enCurso = new List<string>();
            private readonly Dictionary<string, List<string>> _dependencias = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
            private readonly Dictionary<string, string> _origen = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            internal Sesion(MotorFormulas motor, Func<string, decimal?> datos, Func<string, decimal?> parametros,
                            Func<string, decimal[], decimal?> funciones)
            {
                _motor = motor;
                _datos = datos;
                _parametros = parametros;
                _funciones = funciones;
            }

            /// <summary>Valor de un dato, una fórmula o un parámetro.</summary>
            public decimal Valor(string nombre)
            {
                string n = (nombre ?? string.Empty).Trim();
                if (_enCurso.Count > 0)
                {
                    string padre = _enCurso[_enCurso.Count - 1];
                    if (!_dependencias.TryGetValue(padre, out List<string> usadas)) _dependencias[padre] = usadas = new List<string>();
                    if (!usadas.Contains(n, StringComparer.OrdinalIgnoreCase)) usadas.Add(n);
                }
                decimal valor;
                if (_valores.TryGetValue(n, out valor))
                {
                    return valor;
                }
                if (_enCurso.Contains(n, StringComparer.OrdinalIgnoreCase))
                {
                    throw new ExcepcionNegocio("Las fórmulas tienen una referencia circular: " + string.Join(" → ", _enCurso) + " → " + n + ".");
                }

                _enCurso.Add(n);
                try
                {
                    decimal? dato = _datos == null ? null : _datos(n);
                    Nodo formula;
                    if (dato.HasValue)
                    {
                        valor = dato.Value;
                        _origen[n] = "dato";
                    }
                    else if (_motor._formulas.TryGetValue(n, out formula))
                    {
                        valor = Evaluar(formula, n);
                        _origen[n] = "fórmula";
                    }
                    else
                    {
                        decimal? parametro = _parametros == null ? null : _parametros(n);
                        if (!parametro.HasValue)
                        {
                            string origen = _enCurso.Count > 1 ? " que usa la fórmula '" + _enCurso[_enCurso.Count - 2] + "'" : string.Empty;
                            throw new ExcepcionNegocio("No está definida la variable @" + n + origen + ": no es un dato del cálculo, " +
                                                       "ni una fórmula activa, ni un parámetro de cálculo.");
                        }
                        valor = parametro.Value;
                        _origen[n] = "parámetro";
                    }
                }
                finally
                {
                    _enCurso.RemoveAt(_enCurso.Count - 1);
                }

                _valores[n] = valor;
                return valor;
            }

            private decimal Evaluar(Nodo nodo, string formula)
            {
                try
                {
                    return nodo.Evaluar(this, formula);
                }
                catch (OverflowException)
                {
                    throw new ExcepcionNegocio("La fórmula '" + formula + "' produce un valor fuera del rango permitido.");
                }
            }

            internal decimal? FuncionExterna(string nombre, decimal[] argumentos)
            {
                return _funciones == null ? null : _funciones(nombre, argumentos);
            }

            /// <summary>
            /// Árbol en texto de cómo se obtuvo el valor de <paramref name="nombre"/> (ya evaluado): cada fórmula con su expresión,
            /// las variables que usó y el valor de cada una, indicando si es dato del trabajador, fórmula o parámetro de cálculo.
            /// </summary>
            public string Explicar(string nombre, int profundidadMaxima = 8)
            {
                var sb = new System.Text.StringBuilder();
                Explicar(sb, (nombre ?? string.Empty).Trim(), string.Empty, true, 0, profundidadMaxima,
                    new HashSet<string>(StringComparer.OrdinalIgnoreCase), true);
                return sb.ToString().TrimEnd();
            }

            private void Explicar(System.Text.StringBuilder sb, string n, string prefijo, bool ultimo, int nivel, int maximo,
                                  HashSet<string> expandidas, bool raiz)
            {
                decimal valor;
                string texto = _valores.TryGetValue(n, out valor) ? valor.ToString("#,##0.####", CultureInfo.CurrentCulture) : "(sin evaluar)";
                _origen.TryGetValue(n, out string origen);
                string conector = raiz ? string.Empty : (ultimo ? "└─ " : "├─ ");
                sb.Append(prefijo).Append(conector).Append('@').Append(n).Append(" = ").Append(texto);
                if (origen == "fórmula" && _motor._expresiones.TryGetValue(n, out string expresion))
                    sb.Append("    [fórmula: ").Append(expresion).Append(']');
                else if (origen != null)
                    sb.Append("    [").Append(origen).Append(']');
                sb.AppendLine();

                if (origen != "fórmula" || !_dependencias.TryGetValue(n, out List<string> usadas) || usadas.Count == 0) return;
                string prefijoHijos = raiz ? string.Empty : prefijo + (ultimo ? "   " : "│  ");
                if (!expandidas.Add(n) || nivel >= maximo)
                {
                    sb.Append(prefijoHijos).AppendLine("└─ (detalle mostrado antes)");
                    return;
                }
                for (int i = 0; i < usadas.Count; i++)
                    Explicar(sb, usadas[i], prefijoHijos, i == usadas.Count - 1, nivel + 1, maximo, expandidas, false);
            }
        }

        #region Árbol de la expresión

        private abstract class Nodo
        {
            public abstract decimal Evaluar(Sesion s, string formula);
        }

        private sealed class Numero : Nodo
        {
            private readonly decimal _valor;
            public Numero(decimal valor) { _valor = valor; }
            public override decimal Evaluar(Sesion s, string formula) { return _valor; }
        }

        private sealed class Variable : Nodo
        {
            private readonly string _nombre;
            public Variable(string nombre) { _nombre = nombre; }
            public override decimal Evaluar(Sesion s, string formula) { return s.Valor(_nombre); }
        }

        private sealed class Negativo : Nodo
        {
            private readonly Nodo _valor;
            public Negativo(Nodo valor) { _valor = valor; }
            public override decimal Evaluar(Sesion s, string formula) { return -_valor.Evaluar(s, formula); }
        }

        private sealed class Operacion : Nodo
        {
            private readonly string _operador;
            private readonly Nodo _a;
            private readonly Nodo _b;

            public Operacion(string operador, Nodo a, Nodo b)
            {
                _operador = operador;
                _a = a;
                _b = b;
            }

            public override decimal Evaluar(Sesion s, string formula)
            {
                decimal a = _a.Evaluar(s, formula);
                decimal b = _b.Evaluar(s, formula);
                switch (_operador)
                {
                    case "+": return a + b;
                    case "-": return a - b;
                    case "*": return a * b;
                    case "/":
                        if (b == 0m)
                        {
                            throw new ExcepcionNegocio("La fórmula '" + formula + "' divide entre cero. Proteja la división con SI(...).");
                        }
                        return a / b;
                    case "<": return a < b ? 1m : 0m;
                    case "<=": return a <= b ? 1m : 0m;
                    case ">": return a > b ? 1m : 0m;
                    case ">=": return a >= b ? 1m : 0m;
                    case "=": return a == b ? 1m : 0m;
                    default: return a != b ? 1m : 0m;
                }
            }
        }

        private sealed class Funcion : Nodo
        {
            private readonly string _nombre;
            private readonly Nodo[] _args;

            public Funcion(string nombre, Nodo[] args)
            {
                _nombre = nombre;
                _args = args;
            }

            public override decimal Evaluar(Sesion s, string formula)
            {
                switch (_nombre)
                {
                    case "SI":
                        return _args[0].Evaluar(s, formula) != 0m ? _args[1].Evaluar(s, formula) : _args[2].Evaluar(s, formula);
                    case "Y":
                        return _args.All(a => a.Evaluar(s, formula) != 0m) ? 1m : 0m;
                    case "O":
                        return _args.Any(a => a.Evaluar(s, formula) != 0m) ? 1m : 0m;
                    case "NO":
                        return _args[0].Evaluar(s, formula) == 0m ? 1m : 0m;
                }

                decimal[] v = _args.Select(a => a.Evaluar(s, formula)).ToArray();
                switch (_nombre)
                {
                    case "MIN": return v.Min();
                    case "MAX": return v.Max();
                    case "ABS": return Math.Abs(v[0]);
                    case "REDONDEAR":
                        if (v[1] != Math.Truncate(v[1]) || v[1] < 0m || v[1] > 10m)
                        {
                            throw new ExcepcionNegocio("La fórmula '" + formula + "' usa REDONDEAR con decimales no válidos (de 0 a 10).");
                        }
                        return Math.Round(v[0], (int)v[1], MidpointRounding.AwayFromZero);
                }

                decimal? externo = s.FuncionExterna(_nombre, v);
                if (!externo.HasValue)
                {
                    throw new ExcepcionNegocio("La fórmula '" + formula + "' usa la función " + _nombre + "(), que no existe o no admite " +
                                               v.Length + " argumento(s).");
                }
                return externo.Value;
            }
        }

        #endregion

        #region Análisis de la expresión

        private sealed class Analizador
        {
            private static readonly Dictionary<string, int[]> Aridad = new Dictionary<string, int[]>
            {
                { "SI", new[] { 3, 3 } }, { "NO", new[] { 1, 1 } }, { "ABS", new[] { 1, 1 } }, { "REDONDEAR", new[] { 2, 2 } },
                { "MIN", new[] { 1, int.MaxValue } }, { "MAX", new[] { 1, int.MaxValue } },
                { "Y", new[] { 1, int.MaxValue } }, { "O", new[] { 1, int.MaxValue } }
            };

            private readonly string _formula;
            private readonly string _texto;
            private int _pos;

            public Analizador(string formula, string expresion)
            {
                _formula = formula;
                _texto = expresion ?? string.Empty;
            }

            public Nodo Analizar()
            {
                if (_texto.Trim().Length == 0)
                {
                    throw Error("la expresión está vacía");
                }
                Nodo nodo = Comparacion();
                Espacios();
                if (_pos < _texto.Length)
                {
                    throw Error("sobra '" + _texto.Substring(_pos) + "'");
                }
                return nodo;
            }

            private Nodo Comparacion()
            {
                Nodo a = Suma();
                Espacios();
                foreach (string op in new[] { "<=", ">=", "<>", "<", ">", "=" })
                {
                    if (string.CompareOrdinal(_texto, _pos, op, 0, op.Length) == 0)
                    {
                        _pos += op.Length;
                        return new Operacion(op, a, Suma());
                    }
                }
                return a;
            }

            private Nodo Suma()
            {
                Nodo a = Producto();
                while (true)
                {
                    Espacios();
                    if (Toma('+')) a = new Operacion("+", a, Producto());
                    else if (Toma('-')) a = new Operacion("-", a, Producto());
                    else return a;
                }
            }

            private Nodo Producto()
            {
                Nodo a = Unario();
                while (true)
                {
                    Espacios();
                    if (Toma('*')) a = new Operacion("*", a, Unario());
                    else if (Toma('/')) a = new Operacion("/", a, Unario());
                    else return a;
                }
            }

            private Nodo Unario()
            {
                Espacios();
                if (Toma('-')) return new Negativo(Unario());
                if (Toma('+')) return Unario();
                return Primario();
            }

            private Nodo Primario()
            {
                Espacios();
                if (_pos >= _texto.Length)
                {
                    throw Error("la expresión está incompleta");
                }

                char c = _texto[_pos];
                if (c == '(')
                {
                    _pos++;
                    Nodo dentro = Comparacion();
                    Exige(')');
                    return dentro;
                }
                if (c >= '0' && c <= '9')
                {
                    int inicio = _pos;
                    while (_pos < _texto.Length && ((_texto[_pos] >= '0' && _texto[_pos] <= '9') || _texto[_pos] == '.')) _pos++;
                    decimal numero;
                    if (!decimal.TryParse(_texto.Substring(inicio, _pos - inicio), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out numero))
                    {
                        throw Error("'" + _texto.Substring(inicio, _pos - inicio) + "' no es un número válido");
                    }
                    return new Numero(numero);
                }
                if (c == '@')
                {
                    _pos++;
                    string variable = Identificador();
                    if (variable.Length == 0)
                    {
                        throw Error("falta el nombre de la variable después de @");
                    }
                    return new Variable(variable);
                }

                string nombre = Identificador();
                if (nombre.Length == 0)
                {
                    throw Error("carácter no permitido '" + c + "'");
                }
                Espacios();
                if (!Toma('('))
                {
                    throw Error("'" + nombre + "' no es una función; las variables se escriben con @ (por ejemplo @" + nombre + ")");
                }

                var argumentos = new List<Nodo>();
                Espacios();
                if (!Toma(')'))
                {
                    do
                    {
                        argumentos.Add(Comparacion());
                        Espacios();
                    }
                    while (Toma(','));
                    Exige(')');
                }

                string funcion = nombre.ToUpperInvariant();
                int[] aridad;
                if (Aridad.TryGetValue(funcion, out aridad) && (argumentos.Count < aridad[0] || argumentos.Count > aridad[1]))
                {
                    throw Error("la función " + funcion + "() no admite " + argumentos.Count + " argumento(s)");
                }
                return new Funcion(funcion, argumentos.ToArray());
            }

            private string Identificador()
            {
                int inicio = _pos;
                while (_pos < _texto.Length && (EsLetra(_texto[_pos]) || _texto[_pos] == '_' || (_pos > inicio && _texto[_pos] >= '0' && _texto[_pos] <= '9'))) _pos++;
                return _texto.Substring(inicio, _pos - inicio);
            }

            private void Espacios()
            {
                while (_pos < _texto.Length && char.IsWhiteSpace(_texto[_pos])) _pos++;
            }

            private bool Toma(char c)
            {
                if (_pos < _texto.Length && _texto[_pos] == c)
                {
                    _pos++;
                    return true;
                }
                return false;
            }

            private void Exige(char c)
            {
                Espacios();
                if (!Toma(c))
                {
                    throw Error("falta '" + c + "'");
                }
            }

            private ExcepcionNegocio Error(string detalle)
            {
                return new ExcepcionNegocio("La fórmula '" + _formula + "' no se puede interpretar: " + detalle + " (posición " + (_pos + 1) + ").");
            }
        }

        #endregion
    }
}
