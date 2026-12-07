using NomiMex.Datos;
using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace NomiMex.Negocio
{
    public class ReportesBLL : BllBase
    {
        private readonly ReporteDAL _reporteDal = new ReporteDAL();
        private readonly PeriodoDAL _periodoDal = new PeriodoDAL();
        private readonly NominaDAL _nominaDal = new NominaDAL();

        public List<PeriodoResumen> ListarPeriodos(int empresaId)
        {
            ControlAcceso.Exigir(ModuloSistema.Recibos, AccionSistema.Consultar);
            if (empresaId <= 0) throw new ExcepcionNegocio("Seleccione una empresa.");
            HashSet<int> ids = Ejecutar(() => _reporteDal.PeriodosConRecibos(empresaId));
            return Ejecutar(() => _periodoDal.ListarPorEmpresa(empresaId)).Where(p => ids.Contains(p.PeriodoId)).ToList();
        }

        public ListaRaya ObtenerListaRaya(int empresaId, int periodoId)
        {
            ControlAcceso.Exigir(ModuloSistema.Recibos, AccionSistema.Consultar);
            PeriodoResumen periodo = Ejecutar(() => _periodoDal.ObtenerPorId(periodoId));
            if (periodo == null || periodo.EmpresaId != empresaId)
                throw new ExcepcionNegocio("El periodo seleccionado no corresponde a la empresa.");
            List<ReciboListado> recibos = Ejecutar(() => _nominaDal.ListarRecibosParaReporte(periodoId));
            if (recibos.Count == 0)
                throw new ExcepcionNegocio("El periodo no tiene recibos vigentes para el reporte.");
            return new ListaRaya { Periodo = periodo, Recibos = recibos };
        }

        public List<ResumenContableRenglon> ObtenerResumenContable(int empresaId, int periodoId)
        {
            ControlAcceso.Exigir(ModuloSistema.Recibos, AccionSistema.Consultar);
            PeriodoResumen periodo = Ejecutar(() => _periodoDal.ObtenerPorId(periodoId));
            if (periodo == null || periodo.EmpresaId != empresaId)
                throw new ExcepcionNegocio("El periodo seleccionado no corresponde a la empresa.");
            return Ejecutar(() => _reporteDal.ResumenContable(periodoId));
        }

        public List<int> ListarEjerciciosAcumulados(int empresaId)
        {
            ControlAcceso.Exigir(ModuloSistema.Recibos, AccionSistema.Consultar);
            if (empresaId <= 0) throw new ExcepcionNegocio("Seleccione una empresa.");
            return Ejecutar(() => _reporteDal.EjerciciosConAcumulados(empresaId));
        }

        public List<AcumuladoAnualEmpleado> ObtenerAcumuladosAnuales(int empresaId, int anio)
        {
            ControlAcceso.Exigir(ModuloSistema.Recibos, AccionSistema.Consultar);
            if (empresaId <= 0) throw new ExcepcionNegocio("Seleccione una empresa.");
            if (anio < 2000 || anio > 2099) throw new ExcepcionNegocio("Seleccione un ejercicio válido.");
            return Ejecutar(() => _reporteDal.AcumuladosAnuales(empresaId, anio));
        }

        /// <summary>
        /// Envía el PDF y sus totales; solicita lectura y una respuesta, sin garantizar que el destinatario las envíe.
        /// </summary>
        public void EnviarListaRaya(string destinatario, byte[] pdf, string nombreArchivo, ListaRaya lista)
        {
            ControlAcceso.Exigir(ModuloSistema.Recibos, AccionSistema.Consultar);
            if (!Validador.EsCorreoValido(destinatario))
                throw new ExcepcionNegocio("Capture una dirección de correo válida.");
            if (pdf == null || pdf.Length == 0 || string.IsNullOrWhiteSpace(nombreArchivo))
                throw new ExcepcionNegocio("No se generó el archivo PDF de la lista de raya.");
            if (lista == null || lista.Periodo == null || lista.Recibos == null ||
                lista.Recibos.Count == 0 || lista.Recibos.Any(r => r == null))
                throw new ExcepcionNegocio("La lista de raya no contiene recibos válidos para el resumen.");

            string salto = Environment.NewLine;
            string cuerpo = "Se adjunta la lista de raya." + salto + salto +
                "Empresa: " + lista.Periodo.Empresa + salto +
                "Periodo: " + lista.Periodo.Descripcion + salto +
                (lista.EsProvisional ? "PROVISIONAL: solo incluye recibos guardados y puede estar incompleto." + salto : "") +
                salto +
                "Trabajadores: " + lista.Recibos.Count + salto +
                "Percepciones: $" + lista.TotalPercepciones.ToString("N2", CultureInfo.CurrentCulture) + " MXN" + salto +
                "Deducciones: $" + lista.TotalDeducciones.ToString("N2", CultureInfo.CurrentCulture) + " MXN" + salto +
                "Neto a pagar: $" + lista.TotalNeto.ToString("N2", CultureInfo.CurrentCulture) + " MXN" + salto + salto +
                "Por favor, confirme de recibido respondiendo a este correo.";
            ServicioCorreo.EnviarReporte(destinatario.Trim(), pdf, nombreArchivo, cuerpo);
        }
    }
}
