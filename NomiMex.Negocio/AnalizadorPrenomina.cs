using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace NomiMex.Negocio
{
    /// <summary>
    /// Revisión automática de la prenómina antes de autorizar: marca en cada pre-recibo las anomalías típicas (neto no positivo,
    /// salario bajo el mínimo, periodo sin días pagados, descuentos excesivos y variación brusca contra el periodo anterior).
    /// No modifica importes: solo informa para que el usuario revise.
    /// </summary>
    public static class AnalizadorPrenomina
    {
        public const int SinAlerta = 0;
        public const int Aviso = 1;
        public const int Critica = 2;

        public const decimal ProporcionMaximaDescuentos = 0.50m;
        public const decimal VariacionMaximaNeto = 0.30m;

        /// <param name="netosAnteriores">Neto del periodo ordinario anterior por empleado (vacío si no hay o es periodo especial).</param>
        public static void Marcar(PeriodoResumen periodo, IEnumerable<PreReciboDTO> preRecibos, IDictionary<int, decimal> netosAnteriores)
        {
            foreach (PreReciboDTO p in preRecibos)
            {
                var alertas = new List<string>();
                int nivel = SinAlerta;
                void Agregar(int n, string texto) { alertas.Add(texto); nivel = Math.Max(nivel, n); }

                if (p.NetoPagar <= 0m && p.TotalPercepciones > 0m)
                    Agregar(Critica, "El neto a pagar es " + p.NetoPagar.ToString("C2", CultureInfo.CurrentCulture) + ": las deducciones igualan o superan las percepciones.");
                decimal smg = p.ReglasCalculo != null ? p.ReglasCalculo.SalarioMinimoGeneral : 0m;
                if (smg > 0m && p.SalarioDiario > 0m && p.SalarioDiario < smg)
                    Agregar(Critica, "El salario diario (" + p.SalarioDiario.ToString("C2", CultureInfo.CurrentCulture) + ") es menor al salario mínimo (" +
                        smg.ToString("C2", CultureInfo.CurrentCulture) + ").");
                if (periodo != null && !periodo.EsEspecial && p.DiasPagados <= 0m)
                    Agregar(Aviso, "No tiene días pagados en el periodo (faltas, incapacidades o ingreso posterior).");
                if (p.TotalPercepciones > 0m && p.TotalDeducciones > p.TotalPercepciones * ProporcionMaximaDescuentos && p.NetoPagar > 0m)
                    Agregar(Aviso, "Las deducciones representan " + (p.TotalDeducciones / p.TotalPercepciones).ToString("P0", CultureInfo.CurrentCulture) +
                        " de las percepciones (revise créditos y descuentos; LFT art. 110).");
                if (netosAnteriores != null && netosAnteriores.TryGetValue(p.EmpleadoId, out decimal anterior) && anterior > 0m && p.NetoPagar > 0m)
                {
                    decimal variacion = (p.NetoPagar - anterior) / anterior;
                    if (Math.Abs(variacion) > VariacionMaximaNeto)
                        Agregar(Aviso, "El neto varía " + variacion.ToString("+0%;-0%", CultureInfo.CurrentCulture) + " respecto al periodo anterior (" +
                            anterior.ToString("C2", CultureInfo.CurrentCulture) + ").");
                }

                p.NivelAlerta = nivel;
                p.Alertas = alertas.Count == 0 ? null : string.Join(Environment.NewLine, alertas);
            }
        }
    }
}
