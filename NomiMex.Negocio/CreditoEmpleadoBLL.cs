using NomiMex.Datos;
using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;

namespace NomiMex.Negocio
{
    public class CreditoEmpleadoBLL : BllBase
    {
        private readonly CreditoEmpleadoDAL _dal = new CreditoEmpleadoDAL();
        private readonly EmpleadoDAL _empleados = new EmpleadoDAL();

        public List<CreditoEmpleado> Listar(int empleadoId)
        {
            ControlAcceso.Exigir(ModuloSistema.Empleados, AccionSistema.Consultar);
            int empresaId = ExigirEmpleado(empleadoId);
            return Ejecutar(() => _dal.Listar(empresaId, empleadoId));
        }

        public List<AmortizacionEmpleado> ListarAmortizaciones(int empleadoId)
        {
            ControlAcceso.Exigir(ModuloSistema.Empleados, AccionSistema.Consultar);
            int empresaId = ExigirEmpleado(empleadoId);
            return Ejecutar(() => _dal.ListarAmortizaciones(empresaId, empleadoId));
        }

        public void Registrar(CreditoEmpleado credito)
        {
            ControlAcceso.Exigir(ModuloSistema.Empleados, AccionSistema.Escribir);
            SesionActual.ExigirEmpresaSeleccionada();
            ValidarCaptura(credito);
            int empresaId = ExigirEmpleado(credito.EmpleadoId);
            Ejecutar(() => _dal.Registrar(empresaId, credito));
        }

        /// <summary>Cambia el descuento (y la modalidad INFONAVIT) de un crédito activo; queda auditado en la bitácora.</summary>
        public void Modificar(CreditoEmpleado credito)
        {
            ControlAcceso.Exigir(ModuloSistema.Empleados, AccionSistema.Escribir);
            if (credito == null) throw new ExcepcionNegocio("Seleccione el crédito a modificar.");
            Validador.SeleccionRequerida(credito.CreditoId, "Crédito");
            ExigirTipo(credito.Tipo);
            ExigirMonto(credito.Descuento, credito.Tipo == "INFONAVIT" ? 4 : 2, "descuento");
            if (credito.Tipo == "INFONAVIT" && credito.Modalidad != "CUOTA_FIJA" && credito.Modalidad != "PORCENTAJE" && credito.Modalidad != "VSM")
                throw new ExcepcionNegocio("Seleccione la modalidad indicada en el aviso INFONAVIT.");
            int empresaId = ExigirEmpleado(credito.EmpleadoId);
            Ejecutar(() => _dal.Modificar(empresaId, credito, UsuarioActual()));
        }

        /// <summary>Suspende un crédito desde la fecha indicada (INFONAVIT prorratea el periodo que la contiene).</summary>
        public void Suspender(string tipo, int creditoId, int empleadoId, DateTime fecha)
        {
            ControlAcceso.Exigir(ModuloSistema.Empleados, AccionSistema.Escribir);
            Validador.SeleccionRequerida(creditoId, "Crédito");
            ExigirTipo(tipo);
            ExigirFecha(fecha);
            int empresaId = ExigirEmpleado(empleadoId);
            Ejecutar(() => _dal.Suspender(empresaId, tipo, creditoId, empleadoId, fecha, UsuarioActual()));
        }

        /// <summary>Reanuda un crédito INFONAVIT o FONACOT suspendido desde la fecha indicada.</summary>
        public void Reanudar(string tipo, int creditoId, int empleadoId, DateTime fecha)
        {
            ControlAcceso.Exigir(ModuloSistema.Empleados, AccionSistema.Escribir);
            Validador.SeleccionRequerida(creditoId, "Crédito");
            if (tipo != "INFONAVIT" && tipo != "FONACOT")
                throw new ExcepcionNegocio("Solo se reanudan créditos INFONAVIT o FONACOT; un préstamo cancelado se registra de nuevo.");
            ExigirFecha(fecha);
            int empresaId = ExigirEmpleado(empleadoId);
            Ejecutar(() => _dal.Reanudar(empresaId, tipo, creditoId, empleadoId, fecha, UsuarioActual()));
        }

        private static int? UsuarioActual()
        {
            return SesionActual.HaySesion ? SesionActual.Usuario.UsuarioId : (int?)null;
        }

        private static void ExigirTipo(string tipo)
        {
            if (tipo != "INFONAVIT" && tipo != "FONACOT" && tipo != "PRESTAMO")
                throw new ExcepcionNegocio("Seleccione el tipo de crédito.");
        }

        private static void ExigirFecha(DateTime fecha)
        {
            if (fecha.Date < new DateTime(1753, 1, 1))
                throw new ExcepcionNegocio("Indique una fecha efectiva válida.");
        }

        private int ExigirEmpleado(int empleadoId)
        {
            Validador.SeleccionRequerida(empleadoId, "Empleado");
            int empresaActiva = SesionActual.ExigirEmpresaSeleccionada();
            int? empresaEmpleado = Ejecutar(() => _empleados.ObtenerEmpresaId(empleadoId));
            if (!empresaEmpleado.HasValue)
                throw new ExcepcionNegocio("El empleado seleccionado ya no existe.");
            SesionActual.ExigirEmpresa(empresaEmpleado.Value);
            return empresaActiva;
        }

        private static void ValidarCaptura(CreditoEmpleado credito)
        {
            if (credito == null) throw new ExcepcionNegocio("Capture los datos del crédito.");
            Validador.SeleccionRequerida(credito.EmpleadoId, "Empleado");
            if (credito.Tipo != "INFONAVIT" && credito.Tipo != "FONACOT" && credito.Tipo != "PRESTAMO")
                throw new ExcepcionNegocio("Seleccione el tipo de crédito.");
            if (credito.FechaInicio.Date < new DateTime(1753, 1, 1))
                throw new ExcepcionNegocio("Indique una fecha de inicio válida.");
            if (credito.FechaFin.HasValue && credito.FechaFin.Value.Date < credito.FechaInicio.Date)
                throw new ExcepcionNegocio("La fecha final o estimada no puede ser anterior al inicio.");
            if (!credito.Saldo.HasValue)
                throw new ExcepcionNegocio("Capture el saldo pendiente conocido para poder registrar y conciliar los descuentos.");

            int escala = credito.Tipo == "INFONAVIT" ? 4 : 2;
            ExigirMonto(credito.Saldo.Value, escala, "saldo");
            ExigirMonto(credito.Descuento, escala, "descuento");
            if (credito.Tipo == "INFONAVIT")
            {
                credito.Numero = Validador.Requerido(credito.Numero, "Número de crédito", 20);
                if (credito.Modalidad != "CUOTA_FIJA" && credito.Modalidad != "PORCENTAJE" && credito.Modalidad != "VSM")
                    throw new ExcepcionNegocio("Seleccione la modalidad indicada en el aviso INFONAVIT.");
            }
            else
            {
                if (!credito.MontoOriginal.HasValue)
                    throw new ExcepcionNegocio("Capture el monto original.");
                ExigirMonto(credito.MontoOriginal.Value, 2, "monto original");
                if (credito.Saldo.Value > credito.MontoOriginal.Value)
                    throw new ExcepcionNegocio("El saldo no puede exceder el monto original.");
                if (credito.Tipo == "FONACOT")
                    credito.Numero = Validador.Requerido(credito.Numero, "Número de crédito", 20);
                else if (credito.NumeroPeriodos.HasValue && credito.NumeroPeriodos.Value <= 0)
                    throw new ExcepcionNegocio("El número de periodos debe ser positivo.");
            }
        }

        private static void ExigirMonto(decimal monto, int escala, string campo)
        {
            decimal maximo = escala == 4 ? 999999999999.9999m : 999999999999.99m;
            if (monto <= 0m || monto > maximo || decimal.Round(monto, escala) != monto)
                throw new ExcepcionNegocio("El " + campo + " debe ser positivo y tener como máximo " + escala + " decimales.");
        }
    }
}
