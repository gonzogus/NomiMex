using NomiMex.Entidades.Constantes;

namespace NomiMex.Negocio
{
    /// <summary>
    /// Etapas del proceso de nómina de un periodo según su estatus, para guiar al usuario en la pantalla de cálculo.
    /// </summary>
    public static class FlujoNomina
    {
        public const int PasoPeriodo = 1;
        public const int PasoIncidencias = 2;
        public const int PasoRevision = 3;
        public const int PasoCierre = 4;
        public const int PasoTimbrado = 5;
        public const int Terminado = 6;
        public const int Cancelado = 0;

        /// <summary>Etapa en curso: las anteriores se consideran concluidas.</summary>
        public static int PasoActual(string estatus)
        {
            switch (estatus)
            {
                case null:
                case "":
                    return PasoPeriodo;
                case EstatusPeriodo.Creado:
                    return PasoIncidencias;
                case EstatusPeriodo.Prenomina:
                    return PasoRevision;
                case EstatusPeriodo.EnCalculo:
                case EstatusPeriodo.Calculado:
                case EstatusPeriodo.Autorizado:
                    return PasoCierre;
                case EstatusPeriodo.Cerrado:
                    return PasoTimbrado;
                case EstatusPeriodo.Timbrado:
                    return Terminado;
                default:
                    return Cancelado;
            }
        }

        public static string SiguienteAccion(string estatus)
        {
            switch (estatus)
            {
                case null:
                case "":
                    return "Siguiente: seleccione la periodicidad y el periodo a procesar.";
                case EstatusPeriodo.Creado:
                    return "Siguiente: capture incidencias (botones + o carga masiva) o revise los pre-recibos.";
                case EstatusPeriodo.Prenomina:
                    return "Siguiente: ajuste conceptos (doble clic o menú contextual), Recalcular periodo y Cerrar nómina.";
                case EstatusPeriodo.EnCalculo:
                    return "El periodo se está procesando; espere a que termine y actualice.";
                case EstatusPeriodo.Calculado:
                    return "Siguiente: Cerrar nómina (autoriza y cierra) o Reabrir cálculo para corregir.";
                case EstatusPeriodo.Autorizado:
                    return "Siguiente: Cerrar nómina para emitir recibos definitivos.";
                case EstatusPeriodo.Cerrado:
                    return "Siguiente: timbre los CFDI del periodo en el módulo CFDI de nómina.";
                case EstatusPeriodo.Timbrado:
                    return "Proceso terminado: los CFDI del periodo están timbrados.";
                default:
                    return "Periodo " + estatus + ": no admite movimientos.";
            }
        }
    }
}
