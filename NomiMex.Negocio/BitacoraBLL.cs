using System;
using System.Collections.Generic;
using NomiMex.Datos;
using NomiMex.Entidades.Bitacoras;
using NomiMex.Entidades.Constantes;

namespace NomiMex.Negocio
{
    /// <summary>Consulta y depuración de las bitácoras del sistema (LogSistema) y de accesos (LogAuth).</summary>
    public class BitacoraBLL : BllBase
    {
        /// <summary>Tope de filas por consulta de accesos para mantener ágil la rejilla.</summary>
        public const int MaximoAccesos = 5000;

        private readonly LogSistemaDAL _dal = new LogSistemaDAL();

        public List<string> ListarModulos()
        {
            ControlAcceso.Exigir(ModuloSistema.Configuracion, AccionSistema.Consultar);
            return Ejecutar(() => _dal.ListarModulos());
        }

        /// <summary>Eventos de LogSistema entre dos fechas (inclusive, por día). <paramref name="nivel"/> null = todos.</summary>
        public List<LogSistema> ConsultarSistema(DateTime desde, DateTime hasta, string nivel, string modulo)
        {
            ControlAcceso.Exigir(ModuloSistema.Configuracion, AccionSistema.Consultar);
            ValidarRango(desde, hasta);
            if (!string.IsNullOrEmpty(nivel) && !EsNivelValido(nivel))
                throw new ExcepcionNegocio("El nivel de bitácora indicado no es válido.");
            return Ejecutar(() => _dal.Consultar(desde.Date, hasta.Date, nivel, string.IsNullOrWhiteSpace(modulo) ? null : modulo.Trim()));
        }

        /// <summary>Eventos de LogAuth entre dos fechas locales (inclusive, por día), opcionalmente solo fallidos o por usuario.</summary>
        public List<LogAuthEvento> ConsultarAccesos(DateTime desde, DateTime hasta, bool soloFallidos, string usuario)
        {
            ControlAcceso.Exigir(ModuloSistema.Configuracion, AccionSistema.Consultar);
            ValidarRango(desde, hasta);
            string filtro = Validador.Opcional(usuario, "Usuario", 50);
            DateTime desdeUtc = DateTime.SpecifyKind(desde.Date, DateTimeKind.Local).ToUniversalTime();
            DateTime hastaUtc = DateTime.SpecifyKind(hasta.Date.AddDays(1), DateTimeKind.Local).ToUniversalTime();
            return Ejecutar(() => _dal.ConsultarAccesos(desdeUtc, hastaUtc, soloFallidos, filtro, MaximoAccesos));
        }

        /// <summary>Elimina de ambas bitácoras los eventos con más de <paramref name="diasRetencion"/> días.</summary>
        public ResultadoDepuracionBitacoras Depurar(int diasRetencion)
        {
            ControlAcceso.Exigir(ModuloSistema.Configuracion, AccionSistema.Escribir);
            if (diasRetencion < 1 || diasRetencion > 3650)
                throw new ExcepcionNegocio("Los días de retención deben estar entre 1 y 3650.");
            return Ejecutar(() => new ResultadoDepuracionBitacoras
            {
                EventosSistema = _dal.Depurar(diasRetencion),
                EventosAcceso = _dal.DepurarAccesos(diasRetencion)
            });
        }

        public static bool EsNivelValido(string nivel)
        {
            return nivel == NivelLog.Info || nivel == NivelLog.Advertencia || nivel == NivelLog.Error || nivel == NivelLog.Seguridad;
        }

        private static void ValidarRango(DateTime desde, DateTime hasta)
        {
            if (desde.Date > hasta.Date)
                throw new ExcepcionNegocio("La fecha inicial no puede ser posterior a la fecha final.");
        }
    }

    public class ResultadoDepuracionBitacoras
    {
        public int EventosSistema { get; set; }
        public int EventosAcceso { get; set; }
    }
}
