using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Documentos;
using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;

namespace NomiMex.Negocio
{
    /// <summary>
    /// Utilidades puras de nómina (sin acceso a datos ni importes de conceptos): neto, factor de integración, descansos
    /// del periodo y conciliación de los recibos. Los importes de cada concepto se calculan solo con CatFormulaCalculo.
    /// </summary>
    public static class CalculadoraNomina
    {
        public const decimal Tolerancia = 0.05m;

        public static decimal Redondear(decimal valor)
        {
            return Math.Round(valor, 2, MidpointRounding.AwayFromZero);
        }

        /// <summary>Factor de integración implícito en un SDI ya calculado (SDI / salario diario); 0 si no hay salario.</summary>
        public static decimal ObtenerFactorIntegracion(decimal salarioDiario, decimal sdi)
        {
            return salarioDiario > 0m ? Math.Round(sdi / salarioDiario, 6, MidpointRounding.AwayFromZero) : 0m;
        }

        public static decimal CalcularNeto(decimal totalPercepciones, decimal totalDeducciones)
        {
            return Redondear(totalPercepciones - totalDeducciones);
        }

        /// <summary>Días de descanso (p. ej. domingos) que contiene el periodo cuando se calcula el séptimo día; 0 si no aplica.</summary>
        public static int ContarDescansos(PeriodoResumen periodo)
        {
            return ContarDescansos(periodo, periodo.FechaInicio);
        }

        /// <summary>Descansos del periodo a partir de <paramref name="desde"/> (la fecha de ingreso cuando el alta es a mitad del periodo).</summary>
        public static int ContarDescansos(PeriodoResumen periodo, DateTime desde)
        {
            if (!periodo.CalculaSeptimoDia || !periodo.DiaDescanso.HasValue)
            {
                return 0;
            }
            DateTime inicio = desde.Date > periodo.FechaInicio.Date ? desde.Date : periodo.FechaInicio.Date;
            return DiaSemanaISO.Contar(inicio, periodo.FechaFin, periodo.DiaDescanso.Value);
        }

        /// <summary>
        /// Días del periodo anteriores al ingreso del trabajador (alta a mitad del periodo ordinario); 0 si ingresó antes del
        /// periodo o si es un periodo especial. Nunca rebasa los días del periodo.
        /// </summary>
        public static decimal DiasAntesDeIngreso(PeriodoResumen periodo, DateTime fechaIngreso)
        {
            if (periodo.EsEspecial || fechaIngreso.Date <= periodo.FechaInicio.Date)
            {
                return 0m;
            }
            decimal diasDesdeIngreso = fechaIngreso.Date > periodo.FechaFin.Date ? 0m : (periodo.FechaFin.Date - fechaIngreso.Date).Days + 1m;
            return Math.Min(Math.Max(periodo.DiasPeriodo - diasDesdeIngreso, 0m), periodo.DiasPeriodo);
        }

        /// <summary>
        /// Concilia un recibo contra sus propios conceptos y devuelve las inconsistencias encontradas
        /// (lista vacía si el recibo es coherente).
        /// </summary>
        public static List<string> ConciliarRecibo(DocReciboNomina recibo, IList<DocReciboDetalle> detalles)
        {
            List<string> problemas = new List<string>();
            decimal percepciones = 0m, otrosPagos = 0m, deducciones = 0m, gravado = 0m, exento = 0m;

            foreach (DocReciboDetalle d in detalles)
            {
                if (d.ImporteGravado < 0m || d.ImporteExento < 0m || (d.TipoConcepto == "D" && d.ImporteExento != 0m))
                    problemas.Add("El concepto " + d.ClaveConceptoSAT + " tiene importes inválidos.");
                decimal importe = d.ImporteGravado + d.ImporteExento;
                if (d.TipoConcepto == "P")
                {
                    percepciones += importe;
                    gravado += d.ImporteGravado;
                    exento += d.ImporteExento;
                }
                else if (d.TipoConcepto == "O")
                {
                    otrosPagos += importe;
                }
                else if (d.TipoConcepto == "D")
                {
                    deducciones += importe;
                }
            }

            // Hay recibos que incluyen el subsidio (otro pago) dentro de TotalPercepciones; se aceptan ambas formas.
            if (Math.Abs((percepciones + otrosPagos) - recibo.TotalPercepciones) > Tolerancia &&
                Math.Abs(percepciones - recibo.TotalPercepciones) > Tolerancia)
            {
                problemas.Add("El total de percepciones (" + recibo.TotalPercepciones.ToString("N2") + ") no coincide con la suma de sus conceptos (" +
                              (percepciones + otrosPagos).ToString("N2") + ").");
            }

            if (Math.Abs(deducciones - recibo.TotalDeducciones) > Tolerancia)
            {
                problemas.Add("El total de deducciones (" + recibo.TotalDeducciones.ToString("N2") + ") no coincide con la suma de sus conceptos (" +
                              deducciones.ToString("N2") + ").");
            }

            if (recibo.TotalGravado.HasValue && Math.Abs(recibo.TotalGravado.Value - gravado) > Tolerancia)
                problemas.Add("El total gravado no coincide con los conceptos de percepción.");
            if (recibo.TotalExento.HasValue && Math.Abs(recibo.TotalExento.Value - exento) > Tolerancia)
                problemas.Add("El total exento no coincide con los conceptos de percepción.");

            if (Math.Abs(CalcularNeto(recibo.TotalPercepciones, recibo.TotalDeducciones) - recibo.NetoPagar) > Tolerancia)
            {
                problemas.Add("El neto a pagar (" + recibo.NetoPagar.ToString("N2") + ") no es percepciones menos deducciones.");
            }

            if (recibo.NetoPagar < 0m)
            {
                problemas.Add("El neto a pagar es negativo (" + recibo.NetoPagar.ToString("N2") + "): las deducciones superan las percepciones.");
            }

            return problemas;
        }
    }
}

