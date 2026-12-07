using System;
using System.Collections.Generic;
using NomiMex.Datos;
using NomiMex.Entidades.Catalogos;
using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Vistas;

namespace NomiMex.Negocio
{
    public class TurnoBLL : BllBase
    {
        private readonly TurnoDAL _dal = new TurnoDAL();

        public List<CatTurno> Listar()
        {
            ControlAcceso.Exigir(ModuloSistema.Empleados, AccionSistema.Consultar);
            return Ejecutar(() => _dal.Listar());
        }

        public List<ItemCatalogo> ListarJornadas()
        {
            ControlAcceso.Exigir(ModuloSistema.Configuracion, AccionSistema.Consultar);
            return Ejecutar(() => _dal.ListarJornadas());
        }

        public List<ItemCatalogo> ListarPeriodicidades()
        {
            ControlAcceso.Exigir(ModuloSistema.Configuracion, AccionSistema.Consultar);
            return Ejecutar(() => _dal.ListarPeriodicidades());
        }

        public int Guardar(CatTurno turno)
        {
            ControlAcceso.Exigir(ModuloSistema.Configuracion, AccionSistema.Escribir);
            if (turno == null) throw new ArgumentNullException(nameof(turno));
            turno.Descripcion = Validador.Requerido(turno.Descripcion, "Descripción del turno", 50);
            if (turno.Horas <= 0m || turno.Horas > 24m || decimal.Round(turno.Horas, 2) != turno.Horas)
                throw new ExcepcionNegocio("Las horas del turno deben ser mayores a cero, hasta 24 y con máximo dos decimales.");
            if (turno.HoraInicio.HasValue != turno.HoraFin.HasValue)
                throw new ExcepcionNegocio("Indique tanto la hora de inicio como la hora de fin, o deje ambas vacías.");
            if ((turno.HoraInicio.HasValue && (turno.HoraInicio.Value < TimeSpan.Zero || turno.HoraInicio.Value >= TimeSpan.FromDays(1))) ||
                (turno.HoraFin.HasValue && (turno.HoraFin.Value < TimeSpan.Zero || turno.HoraFin.Value >= TimeSpan.FromDays(1))))
                throw new ExcepcionNegocio("Las horas del turno deben estar dentro del día.");
            return Ejecutar(() => _dal.Guardar(turno));
        }
    }
}
