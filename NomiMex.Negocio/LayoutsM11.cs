using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace NomiMex.Negocio
{
    /// <summary>
    /// Archivos de intercambio de M11. Solo dan formato a importes ya calculados por el motor; no hacen cálculos de nómina.
    /// </summary>
    public static class LayoutsM11
    {
        /// <summary>
        /// Layout genérico de dispersión SPEI (CSV): CLABE, banco, beneficiario, RFC, importe, referencia y concepto.
        /// La mayoría de las bancas empresariales permiten importar este formato o mapearlo a su plantilla.
        /// </summary>
        public static string GenerarDispersion(IEnumerable<DispersionRenglon> renglones, string referencia, string concepto)
        {
            var sb = new StringBuilder();
            sb.AppendLine("CLABE,BANCO,BENEFICIARIO,RFC,IMPORTE,REFERENCIA,CONCEPTO");
            foreach (DispersionRenglon r in renglones)
            {
                if (!Validador.EsCLABEValida(r.CLABE))
                    throw new ExcepcionNegocio("La CLABE del trabajador " + r.NumeroEmpleado + " no es válida.");
                if (r.NetoPagar <= 0m)
                    throw new ExcepcionNegocio("El neto a pagar del trabajador " + r.NumeroEmpleado + " debe ser mayor que cero.");
                sb.AppendLine(string.Join(",",
                    r.CLABE,
                    r.BancoClave ?? r.CLABE.Substring(0, 3),
                    Campo(Limpiar(r.NombreEmpleado, 40, false)),
                    Campo((r.RFC ?? "").ToUpperInvariant()),
                    r.NetoPagar.ToString("0.00", CultureInfo.InvariantCulture),
                    Campo(Limpiar(referencia, 7, false)),
                    Campo(Limpiar(concepto, 40, false))));
            }
            return sb.ToString();
        }

        /// <summary>
        /// Lote IDSE en formato DISPMAG (registros de 168 posiciones): 08 reingreso/alta, 07 modificación de salario y 02 baja.
        /// </summary>
        public static string GenerarIdse(IEnumerable<MovimientoImss> movimientos, string guia)
        {
            string g = (guia ?? "").Trim();
            if (g.Length > 5 || !g.All(char.IsDigit)) throw new ExcepcionNegocio("La guía IMSS debe tener hasta 5 dígitos.");
            g = g.PadLeft(5, '0');
            var sb = new StringBuilder();
            foreach (MovimientoImss m in movimientos)
            {
                string linea = RegistroIdse(m, g);
                if (linea.Length != 168) throw new InvalidOperationException("Registro IDSE con longitud inválida.");
                sb.Append(linea).Append("\r\n");
            }
            return sb.ToString();
        }

        internal static string RegistroIdse(MovimientoImss m, string guia)
        {
            string rp = Alfanumerico(m.RegistroPatronal);
            if (rp.Length != 11) throw new ExcepcionNegocio("El registro patronal de la empresa debe tener 11 caracteres para IDSE.");
            string nss = (m.NSS ?? "").Trim();
            if (nss.Length != 11 || !nss.All(char.IsDigit))
                throw new ExcepcionNegocio("El trabajador " + m.NumeroEmpleado + " no tiene NSS de 11 dígitos.");
            string nombres = Fijo(m.ApellidoPaterno, 27) + Fijo(string.IsNullOrWhiteSpace(m.ApellidoMaterno) ? "" : m.ApellidoMaterno, 27) + Fijo(m.Nombres, 27);
            string fecha = m.FechaMovimiento.ToString("ddMMyyyy", CultureInfo.InvariantCulture);
            string clave = Fijo(m.NumeroEmpleado, 10);
            string curp = Fijo((m.CURP ?? "").ToUpperInvariant(), 18);

            if (m.TipoMovimiento == "BAJA")
                return rp + nss + nombres + new string(' ', 15) + fecha + new string(' ', 5) + "02" + guia + clave +
                       CausaBaja(m.TipoBaja) + new string(' ', 18) + "9";

            string sbc = Salario(m.SBCReportado);
            string tipoTrabajador = TipoTrabajador(m.TipoContratoSat);
            // Tipo de salario 0 (fijo) y jornada 0 (semana completa); IDSE valida estos valores contra el patrón.
            string comun = rp + nss + nombres + sbc + new string(' ', 6) + tipoTrabajador + "0" + "0" + fecha;
            if (m.TipoMovimiento == "MODIFICACION_SBC")
                return comun + new string(' ', 5) + "07" + guia + clave + " " + curp + "9";
            return comun + "000" + new string(' ', 2) + "08" + guia + clave + " " + curp + "9";
        }

        private static string Salario(decimal sbc)
        {
            decimal centavos = decimal.Round(sbc, 2, MidpointRounding.AwayFromZero) * 100m;
            if (centavos <= 0 || centavos > 999999m) throw new ExcepcionNegocio("El SBC reportado está fuera del rango del layout IDSE.");
            return ((long)centavos).ToString("000000", CultureInfo.InvariantCulture);
        }

        private static string TipoTrabajador(string tipoContratoSat)
        {
            switch (tipoContratoSat)
            {
                case "02":
                case "03":
                case "04":
                    return "2";
                default:
                    return "1";
            }
        }

        private static string CausaBaja(string tipoBaja)
        {
            switch (tipoBaja)
            {
                case "VOLUNTARIA": return "2";
                case "DEFUNCION": return "4";
                case "PENSION": return "A";
                case "RESCISION_PATRON": return "8";
                case "JUSTIFICADA": return "8";
                case "INJUSTIFICADA": return "6";
                default: return "6";
            }
        }

        private static string Fijo(string texto, int largo)
        {
            string t = Limpiar(texto, largo, true);
            return t.PadRight(largo);
        }

        /// <summary>Mayúsculas sin acentos ni símbolos; en IDSE la Ñ se representa con '#' y en bancos con 'N'.</summary>
        internal static string Limpiar(string texto, int largo, bool idse)
        {
            string t = (texto ?? "").Trim().ToUpperInvariant().Replace('Ñ', idse ? '#' : 'N');
            var sb = new StringBuilder();
            foreach (char c in t.Normalize(NormalizationForm.FormD))
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
                sb.Append(char.IsLetterOrDigit(c) || c == ' ' || c == '#' || c == '.' || c == '-' ? c : ' ');
            }
            string r = string.Join(" ", sb.ToString().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
            return r.Length > largo ? r.Substring(0, largo) : r;
        }

        private static string Alfanumerico(string texto)
        {
            return new string((texto ?? "").ToUpperInvariant().Where(char.IsLetterOrDigit).ToArray());
        }

        private static string Campo(string texto)
        {
            return "\"" + (texto ?? "").Replace("\"", "\"\"") + "\"";
        }
    }
}
