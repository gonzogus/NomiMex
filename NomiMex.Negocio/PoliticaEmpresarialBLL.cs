using NomiMex.Datos;
using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace NomiMex.Negocio
{
    /// <summary>
    /// Vigencias de la política de prestaciones de cada empresa. Las fórmulas del catálogo (aguinaldo, prima vacacional,
    /// integración, finiquito, horas extra, festivos y prima dominical) toman la vigencia que corresponde a la fecha del cálculo.
    /// </summary>
    public class PoliticaEmpresarialBLL : BllBase
    {
        private readonly PoliticaEmpresarialDAL _dal = new PoliticaEmpresarialDAL();

        public List<PoliticaEmpresarial> Listar(int empresaId)
        {
            ControlAcceso.Exigir(ModuloSistema.Empresa, AccionSistema.Consultar);
            Validador.SeleccionRequerida(empresaId, "Empresa");
            return Ejecutar(() => _dal.Listar(empresaId));
        }

        /// <summary>
        /// Registra la política desde su fecha de inicio: cierra la vigencia anterior el día previo. No puede iniciar dentro de
        /// periodos cerrados ni de nóminas calculadas pendientes; si ya hay una vigencia que inicia ese día, la corrige.
        /// </summary>
        public void RegistrarVigencia(PoliticaEmpresarial politica)
        {
            ControlAcceso.Exigir(ModuloSistema.Empresa, AccionSistema.Escribir);
            Validar(politica);
            string usuario = SesionActual.HaySesion ? SesionActual.Usuario.NombreUsuario : null;
            int? usuarioId = SesionActual.HaySesion ? SesionActual.Usuario.UsuarioId : (int?)null;
            Ejecutar(() => _dal.RegistrarVigenciaNueva(politica, usuario, usuarioId, Describir(politica)));
        }

        /// <summary>Valida los mínimos de ley (LFT) y la escala de cada campo de la política.</summary>
        public static void Validar(PoliticaEmpresarial p)
        {
            if (p == null) throw new ExcepcionNegocio("Capture los datos de la política.");
            Validador.SeleccionRequerida(p.EmpresaId, "Empresa");
            if (p.FechaInicioVigencia.Date < new DateTime(2000, 1, 1) || p.FechaInicioVigencia.Date > new DateTime(2099, 12, 31))
                throw new ExcepcionNegocio("Indique una fecha de inicio de vigencia válida.");
            Rango(p.DiasAguinaldo, 15m, 365m, 4, "Los días de aguinaldo", "Art. 87 LFT: mínimo 15 días");
            Rango(p.PorcentajePrimaVacacional, 25m, 100m, 2, "La prima vacacional", "Art. 80 LFT: mínimo 25 %");
            Rango(p.DiasPrimaAntiguedad, 12m, 365m, 4, "Los días de prima de antigüedad por año", "Art. 162 LFT: mínimo 12 días");
            Rango(p.FactorTopePrimaAntiguedad, 2m, 99m, 2, "El tope de la prima de antigüedad (veces el salario mínimo)", "Art. 486 LFT: mínimo 2");
            Rango(p.FactorHoraExtraDoble, 2m, 10m, 2, "El factor de horas extra dobles", "Art. 67 LFT: mínimo 2");
            Rango(p.FactorHoraExtraTriple, 3m, 10m, 2, "El factor de horas extra triples", "Art. 68 LFT: mínimo 3");
            Rango(p.FactorDiaFestivoLaborado, 2m, 10m, 2, "El factor del día festivo laborado", "Art. 75 LFT: salario doble adicional");
            Rango(p.PorcentajePrimaDominical, 25m, 100m, 2, "La prima dominical", "Art. 71 LFT: mínimo 25 %");
            Rango(p.DiasIndemnizacion3Meses, 90m, 730m, 4, "La indemnización constitucional", "Art. 50 LFT: mínimo 90 días");
            Rango(p.DiasIndemnizacion20DiasAnio, 20m, 365m, 4, "Los días de indemnización por año", "Art. 50 LFT: mínimo 20 días");
            if (p.FactorHoraExtraTriple < p.FactorHoraExtraDoble)
                throw new ExcepcionNegocio("El factor de horas extra triples no puede ser menor que el de las dobles.");
        }

        private static void Rango(decimal valor, decimal minimo, decimal maximo, int decimales, string campo, string fundamento)
        {
            if (valor < minimo)
                throw new ExcepcionNegocio(campo + " no puede ser menor a " + minimo.ToString("0.##", CultureInfo.CurrentCulture) + " (" + fundamento + ").");
            if (valor > maximo)
                throw new ExcepcionNegocio(campo + " no puede exceder " + maximo.ToString("0.##", CultureInfo.CurrentCulture) + ".");
            if (decimal.Round(valor, decimales) != valor)
                throw new ExcepcionNegocio(campo + " admite como máximo " + decimales + " decimales.");
        }

        private static string Describir(PoliticaEmpresarial p)
        {
            CultureInfo c = CultureInfo.InvariantCulture;
            return "Política desde " + p.FechaInicioVigencia.ToString("yyyy-MM-dd", c) +
                ": aguinaldo " + p.DiasAguinaldo.ToString(c) + " días, prima vacacional " + p.PorcentajePrimaVacacional.ToString(c) +
                " %, prima de antigüedad " + p.DiasPrimaAntiguedad.ToString(c) + " días (tope " + p.FactorTopePrimaAntiguedad.ToString(c) +
                " SM), horas extra " + p.FactorHoraExtraDoble.ToString(c) + "/" + p.FactorHoraExtraTriple.ToString(c) +
                ", festivo " + p.FactorDiaFestivoLaborado.ToString(c) + ", prima dominical " + p.PorcentajePrimaDominical.ToString(c) +
                " %, indemnización " + p.DiasIndemnizacion3Meses.ToString(c) + " + " + p.DiasIndemnizacion20DiasAnio.ToString(c) + " días por año.";
        }
    }
}
