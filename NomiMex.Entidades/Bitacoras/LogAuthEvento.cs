using System;

namespace NomiMex.Entidades.Bitacoras
{
    /// <summary>Evento de la bitácora de accesos (dbo.LogAuth): inicios de sesión, fallos, bloqueos y recuperaciones.</summary>
    public class LogAuthEvento
    {
        public int BitacoraAuthId { get; set; }

        /// <summary>Fecha del evento convertida a la hora local del equipo (LogAuth guarda UTC).</summary>
        public DateTime FechaHora { get; set; }

        public int? UsuarioId { get; set; }
        public string NombreUsuario { get; set; }

        /// <summary>LOGIN_EXITOSO, LOGIN_FALLIDO, LOGIN_BLOQUEADO, CUENTA_BLOQUEADA, etc.</summary>
        public string Evento { get; set; }

        public bool Exitoso { get; set; }
        public string Detalle { get; set; }
        public string IpOrigen { get; set; }
        public string UserAgent { get; set; }

        public string Resultado => Exitoso ? "Exitoso" : "Fallido";
    }
}
