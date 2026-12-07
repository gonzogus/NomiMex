using System;
using System.Collections.Generic;
using System.Globalization;

namespace NomiMex.Negocio
{
    /// <summary>Datos que la CURP codifica y con los que se autocompleta el expediente.</summary>
    public class DatosCurp
    {
        public DateTime FechaNacimiento { get; set; }
        public string Sexo { get; set; }
        public string ClaveEntidadNacimiento { get; set; }
    }

    /// <summary>
    /// Revisión de identificadores oficiales más allá del formato: dígito verificador de CURP (RENAPO), NSS (IMSS, Luhn),
    /// homoclave del RFC (SAT) y CLABE (ABM), y coherencia RFC-CURP-fecha de nacimiento. Devuelve mensajes para el usuario
    /// (null o lista vacía cuando todo es correcto); el formato básico lo exige <see cref="Validador"/>.
    /// </summary>
    public static class ValidadorIdentidad
    {
        private const string TablaCurp = "0123456789ABCDEFGHIJKLMNÑOPQRSTUVWXYZ";
        private const string TablaRfc = "0123456789ABCDEFGHIJKLMN&OPQRSTUVWXYZ Ñ";
        private static readonly HashSet<string> RfcGenericos = new HashSet<string> { "XAXX010101000", "XEXX010101000" };

        public static string RevisarRfc(string rfc, bool soloPersonaFisica)
        {
            string valor = Normalizar(rfc);
            if (valor.Length == 0) return null;
            if (!Validador.EsRFCValido(valor, soloPersonaFisica))
                return soloPersonaFisica
                    ? "RFC inválido: deben ser 13 caracteres (4 letras, fecha AAMMDD y homoclave)."
                    : "RFC inválido: deben ser 12 o 13 caracteres con fecha AAMMDD.";
            if (RfcGenericos.Contains(valor)) return null;
            char? digito = DigitoRfc(valor);
            return digito.HasValue && digito.Value != valor[valor.Length - 1]
                ? "El dígito verificador del RFC no corresponde (se esperaba '" + digito.Value + "'). Verifíquelo contra la constancia de situación fiscal."
                : null;
        }

        public static string RevisarCurp(string curp)
        {
            string valor = Normalizar(curp);
            if (valor.Length == 0) return null;
            if (!Validador.EsCURPValida(valor)) return "CURP inválida: deben ser 18 caracteres con fecha AAMMDD y sexo H/M/X.";
            char? digito = DigitoCurp(valor);
            return digito.HasValue && digito.Value != valor[17]
                ? "El dígito verificador de la CURP no corresponde (se esperaba '" + digito.Value + "'). Verifíquela en RENAPO."
                : null;
        }

        public static string RevisarNss(string nss)
        {
            string valor = Normalizar(nss);
            if (valor.Length == 0) return null;
            if (!Validador.EsNSSValido(valor)) return "NSS inválido: deben ser exactamente 11 dígitos.";
            char digito = DigitoNss(valor);
            return digito != valor[10]
                ? "El dígito verificador del NSS no corresponde (se esperaba '" + digito + "'). Verifíquelo en la constancia del IMSS."
                : null;
        }

        public static string RevisarClabe(string clabe)
        {
            string valor = Normalizar(clabe);
            if (valor.Length == 0) return null;
            return Validador.EsCLABEValida(valor) ? null : "CLABE inválida: deben ser 18 dígitos con dígito verificador correcto.";
        }

        /// <summary>Coherencia entre RFC, CURP, fecha de nacimiento y sexo de una persona física.</summary>
        public static List<string> RevisarCoherencia(string rfc, string curp, DateTime? fechaNacimiento, string sexo)
        {
            var avisos = new List<string>();
            string r = Normalizar(rfc), c = Normalizar(curp);
            bool curpValida = Validador.EsCURPValida(c);
            if (r.Length == 13 && curpValida && !RfcGenericos.Contains(r) && r.Substring(0, 10) != c.Substring(0, 10))
                avisos.Add("Las primeras 10 posiciones del RFC (" + r.Substring(0, 10) + ") no coinciden con las de la CURP (" + c.Substring(0, 10) + ").");
            DatosCurp datos = curpValida ? ExtraerDatosCurp(c) : null;
            if (datos != null && fechaNacimiento.HasValue && fechaNacimiento.Value.Date != datos.FechaNacimiento)
                avisos.Add("La fecha de nacimiento no coincide con la CURP (" + datos.FechaNacimiento.ToString("dd/MM/yyyy") + ").");
            if (datos != null && !string.IsNullOrWhiteSpace(sexo) && datos.Sexo != "X" && !string.Equals(sexo.Trim(), datos.Sexo, StringComparison.OrdinalIgnoreCase))
                avisos.Add("El sexo capturado no coincide con la CURP (" + datos.Sexo + ").");
            return avisos;
        }

        /// <summary>Fecha de nacimiento, sexo y entidad de nacimiento codificados en una CURP válida; null si no es válida.</summary>
        public static DatosCurp ExtraerDatosCurp(string curp)
        {
            string c = Normalizar(curp);
            if (!Validador.EsCURPValida(c)) return null;
            int anio = int.Parse(c.Substring(4, 2), CultureInfo.InvariantCulture);
            // La posición 17 distingue el siglo: dígito para nacidos antes de 2000, letra a partir de 2000.
            anio += char.IsDigit(c[16]) ? 1900 : 2000;
            int mes = int.Parse(c.Substring(6, 2), CultureInfo.InvariantCulture);
            int dia = int.Parse(c.Substring(8, 2), CultureInfo.InvariantCulture);
            if (dia > DateTime.DaysInMonth(anio, mes)) return null;
            return new DatosCurp { FechaNacimiento = new DateTime(anio, mes, dia), Sexo = c.Substring(10, 1), ClaveEntidadNacimiento = c.Substring(11, 2) };
        }

        /// <summary>Dígito verificador RENAPO: suma de valor × (18 - posición) de los primeros 17 caracteres, módulo 10.</summary>
        public static char? DigitoCurp(string curp)
        {
            string c = Normalizar(curp);
            if (c.Length < 17) return null;
            int suma = 0;
            for (int i = 0; i < 17; i++)
            {
                int valor = TablaCurp.IndexOf(c[i]);
                if (valor < 0) return null;
                suma += valor * (18 - i);
            }
            return (char)('0' + (10 - suma % 10) % 10);
        }

        /// <summary>Dígito verificador IMSS (Luhn): se duplican las posiciones pares de los primeros 10 dígitos.</summary>
        public static char DigitoNss(string nss)
        {
            int suma = 0;
            for (int i = 0; i < 10; i++)
            {
                int d = nss[i] - '0';
                if (i % 2 == 1) d *= 2;
                suma += d > 9 ? d - 9 : d;
            }
            return (char)('0' + (10 - suma % 10) % 10);
        }

        /// <summary>Dígito verificador de la homoclave (SAT): módulo 11 sobre los 12 primeros caracteres (persona moral con espacio inicial).</summary>
        public static char? DigitoRfc(string rfc)
        {
            string r = Normalizar(rfc);
            if (r.Length == 12) r = " " + r;
            if (r.Length != 13) return null;
            int suma = 0;
            for (int i = 0; i < 12; i++)
            {
                int valor = TablaRfc.IndexOf(r[i]);
                if (valor < 0) return null;
                suma += valor * (13 - i);
            }
            int residuo = suma % 11;
            if (residuo == 0) return '0';
            int digito = 11 - residuo;
            return digito == 10 ? 'A' : (char)('0' + digito);
        }

        private static string Normalizar(string valor) => (valor ?? string.Empty).Trim().ToUpperInvariant();
    }
}
