using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace NomiMex.Negocio
{
    /// <summary>Filtros y subtotales de la lista de raya consultada (no vuelve a leer la base).</summary>
    public static class FiltroListaRaya
    {
        public const string Todos = "(Todos)";
        public const string SinDepartamento = "(sin departamento)";
        public const string SinCentroCosto = "(sin centro de costo)";

        public static string GrupoDepartamento(ReciboListado r)
        {
            return string.IsNullOrWhiteSpace(r.Departamento) ? SinDepartamento : r.Departamento.Trim();
        }

        public static string GrupoCentroCosto(ReciboListado r)
        {
            return string.IsNullOrWhiteSpace(r.CentroCosto) ? SinCentroCosto : r.CentroCosto.Trim();
        }

        /// <summary>Opciones de un filtro: "(Todos)" seguido de los valores presentes en la lista, en orden alfabético.</summary>
        public static List<string> Opciones(IEnumerable<ReciboListado> recibos, bool porCentro)
        {
            var opciones = new List<string> { Todos };
            if (recibos == null) return opciones;
            Func<ReciboListado, string> grupo = porCentro ? (Func<ReciboListado, string>)GrupoCentroCosto : GrupoDepartamento;
            opciones.AddRange(recibos.Where(r => r != null).Select(grupo).Distinct(StringComparer.CurrentCultureIgnoreCase)
                .OrderBy(g => g, StringComparer.CurrentCultureIgnoreCase));
            return opciones;
        }

        /// <summary>
        /// Recibos que cumplen todos los criterios. El texto busca en número, nombre y puesto sin distinguir mayúsculas ni
        /// acentos; departamento y centro vacíos o "(Todos)" no filtran.
        /// </summary>
        public static List<ReciboListado> Filtrar(IEnumerable<ReciboListado> recibos, string texto, string departamento, string centroCosto)
        {
            if (recibos == null) return new List<ReciboListado>();
            string buscado = Normalizar(texto);
            bool porDepartamento = !string.IsNullOrWhiteSpace(departamento) && departamento != Todos;
            bool porCentro = !string.IsNullOrWhiteSpace(centroCosto) && centroCosto != Todos;
            return recibos.Where(r => r != null &&
                    (buscado.Length == 0 || Normalizar(r.NumeroEmpleado).Contains(buscado) ||
                     Normalizar(r.NombreEmpleado).Contains(buscado) || Normalizar(r.Puesto).Contains(buscado)) &&
                    (!porDepartamento || string.Equals(GrupoDepartamento(r), departamento.Trim(), StringComparison.CurrentCultureIgnoreCase)) &&
                    (!porCentro || string.Equals(GrupoCentroCosto(r), centroCosto.Trim(), StringComparison.CurrentCultureIgnoreCase)))
                .ToList();
        }

        /// <summary>Subtotales por departamento o por centro de costo, ordenados por nombre del grupo.</summary>
        public static List<TotalGrupoListaRaya> Totalizar(IEnumerable<ReciboListado> recibos, bool porCentro)
        {
            if (recibos == null) return new List<TotalGrupoListaRaya>();
            Func<ReciboListado, string> grupo = porCentro ? (Func<ReciboListado, string>)GrupoCentroCosto : GrupoDepartamento;
            return recibos.Where(r => r != null)
                .GroupBy(grupo, StringComparer.CurrentCultureIgnoreCase)
                .Select(g => new TotalGrupoListaRaya
                {
                    Grupo = g.Key,
                    Trabajadores = g.Select(r => r.EmpleadoId).Distinct().Count(),
                    Percepciones = g.Sum(r => r.TotalPercepciones),
                    Deducciones = g.Sum(r => r.TotalDeducciones),
                    Neto = g.Sum(r => r.NetoPagar)
                })
                .OrderBy(t => t.Grupo, StringComparer.CurrentCultureIgnoreCase)
                .ToList();
        }

        /// <summary>Copia de la lista con solo los recibos filtrados y la descripción del filtro, para PDF y exportación.</summary>
        public static ListaRaya Subconjunto(ListaRaya lista, List<ReciboListado> recibos, string texto, string departamento, string centroCosto)
        {
            if (lista == null) throw new ArgumentNullException(nameof(lista));
            var partes = new List<string>();
            if (!string.IsNullOrWhiteSpace(departamento) && departamento != Todos) partes.Add("Departamento: " + departamento.Trim());
            if (!string.IsNullOrWhiteSpace(centroCosto) && centroCosto != Todos) partes.Add("Centro de costo: " + centroCosto.Trim());
            if (!string.IsNullOrWhiteSpace(texto)) partes.Add("Búsqueda: \"" + texto.Trim() + "\"");
            return new ListaRaya
            {
                Periodo = lista.Periodo,
                Recibos = recibos ?? new List<ReciboListado>(),
                Filtro = partes.Count == 0 ? null : string.Join("   ", partes)
            };
        }

        private static string Normalizar(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return string.Empty;
            string descompuesto = texto.Trim().ToUpperInvariant().Normalize(System.Text.NormalizationForm.FormD);
            return new string(descompuesto.Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark).ToArray());
        }
    }
}
