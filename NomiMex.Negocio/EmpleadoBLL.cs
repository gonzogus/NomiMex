using NomiMex.Datos;
using NomiMex.Entidades.Catalogos;
using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Documentos;
using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;

namespace NomiMex.Negocio
{
    /// <summary>Reglas del catálogo de Empleados: validación del expediente, integración salarial y baja lógica.</summary>
    public class EmpleadoBLL : BllBase
    {
        private readonly EmpleadoDAL _dal = new EmpleadoDAL();
        private readonly CatalogoDAL _catalogoDal = new CatalogoDAL();
        private readonly PrerrequisitosNomina _prerrequisitos = new PrerrequisitosNomina();

        public List<EmpleadoListado> Listar(int? empresaId, bool soloActivos)
        {
            SesionActual.ExigirEmpresa(empresaId ?? 0);
            return Ejecutar(() => _dal.Listar(empresaId, soloActivos));
        }

        /// <summary>Empleados que procesará la nómina de un periodo (activos de la empresa con la periodicidad del periodo).</summary>
        public List<EmpleadoListado> ListarElegibles(int empresaId, int tipoPeriodoId, DateTime fechaFinPeriodo)
        {
            if (empresaId <= 0 || tipoPeriodoId <= 0)
            {
                return new List<EmpleadoListado>();
            }
            SesionActual.ExigirEmpresa(empresaId);
            return Ejecutar(() => _dal.ListarElegibles(empresaId, tipoPeriodoId, fechaFinPeriodo));
        }

        public List<EmpleadoListado> Filtrar(IEnumerable<EmpleadoListado> empleados, string texto)
        {
            return FiltroBusqueda.Filtrar(empleados, texto, e => e.NumeroEmpleado, e => e.NombreCompleto, e => e.RFC, e => e.CURP,
                e => e.NSS, e => e.Puesto, e => e.Departamento, e => e.Estatus, e => e.Empresa);
        }

        public EmpleadoExpediente ObtenerExpediente(int empleadoId)
        {
            SesionActual.ExigirEmpresaSeleccionada();
            EmpleadoExpediente expediente = Ejecutar(() => _dal.ObtenerExpediente(empleadoId));
            if (expediente == null)
            {
                throw new ExcepcionNegocio("El empleado seleccionado ya no existe.");
            }
            SesionActual.ExigirEmpresa(expediente.Empleado.EmpresaId);
            return expediente;
        }

        /// <summary>Situación de vacaciones, créditos, incapacidades y descanso del trabajador en la empresa activa.</summary>
        public SituacionEmpleado ObtenerSituacion(int empleadoId)
        {
            ControlAcceso.Exigir(ModuloSistema.Empleados, AccionSistema.Consultar);
            int empresaId = SesionActual.ExigirEmpresaSeleccionada();
            SituacionEmpleado situacion = Ejecutar(() => _dal.ObtenerSituacion(empresaId, empleadoId, DateTime.Today));
            if (situacion == null)
            {
                throw new ExcepcionNegocio("El empleado seleccionado ya no existe en la empresa activa.");
            }
            return situacion;
        }

        /// <summary>Renglones legibles del resumen; marca como alerta lo que requiere atención antes de la nómina.</summary>
        public static List<RenglonSituacion> DescribirSituacion(SituacionEmpleado s, DateTime hoy)
        {
            var renglones = new List<RenglonSituacion>();
            if (s == null)
            {
                return renglones;
            }

            renglones.Add(new RenglonSituacion("Vacaciones",
                s.DiasVacacionesDisponibles > 0
                    ? s.DiasVacacionesDisponibles.ToString("0.##") + " días disponibles"
                    : "Sin días disponibles", false));

            if (s.CreditosActivos == 0)
            {
                renglones.Add(new RenglonSituacion("Créditos", "Sin créditos ni préstamos activos", false));
            }
            else
            {
                var partes = new List<string>();
                if (s.CreditosInfonavit > 0) partes.Add("INFONAVIT " + s.CreditosInfonavit);
                if (s.CreditosFonacot > 0) partes.Add("FONACOT " + s.CreditosFonacot);
                if (s.Prestamos > 0) partes.Add("Préstamos " + s.Prestamos);
                renglones.Add(new RenglonSituacion("Créditos",
                    string.Join(" · ", partes) + " (saldo " + s.SaldoCreditos.ToString("C2") + ")", false));
            }

            if (s.IncapacidadVigenteHasta.HasValue && s.IncapacidadVigenteHasta.Value.Date >= hoy.Date)
            {
                renglones.Add(new RenglonSituacion("Incapacidad",
                    "Vigente hasta el " + DiaSemanaISO.Texto(s.IncapacidadVigenteHasta.Value) +
                    (string.IsNullOrWhiteSpace(s.IncapacidadVigenteTipo) ? string.Empty : " (" + s.IncapacidadVigenteTipo + ")"), true));
            }
            else
            {
                renglones.Add(new RenglonSituacion("Incapacidad",
                    s.IncapacidadesAnio == 0
                        ? "Sin incapacidades en " + hoy.Year
                        : s.IncapacidadesAnio + " en " + hoy.Year + " (" + s.DiasIncapacidadAnio.ToString("0.##") + " días)", false));
            }

            if (string.IsNullOrWhiteSpace(s.Periodicidad))
            {
                renglones.Add(new RenglonSituacion("Descanso", "Sin contrato activo: no hay periodicidad de la cual heredar el descanso", true));
            }
            else if (!s.PeriodicidadConfigurada)
            {
                renglones.Add(new RenglonSituacion("Descanso",
                    "La periodicidad " + s.Periodicidad + " no está configurada en la empresa", true));
            }
            else if (!s.DiaDescanso.HasValue)
            {
                renglones.Add(new RenglonSituacion("Descanso",
                    "Heredado de " + s.Periodicidad + ": sin día de descanso fijo" + (s.CalculaSeptimoDia ? " (séptimo día activo)" : string.Empty), s.CalculaSeptimoDia));
            }
            else
            {
                renglones.Add(new RenglonSituacion("Descanso",
                    DiaSemanaISO.Nombre(s.DiaDescanso) + ", heredado de " + s.Periodicidad +
                    (s.CalculaSeptimoDia ? " · paga séptimo día" : string.Empty) +
                    (s.TrabajaDomingo ? " · labora domingo (prima dominical)" : string.Empty), false));
            }
            return renglones;
        }

        /// <summary>
        /// Calcula factor de integración, SDI y SBC con las fórmulas INTEGRACION_* del catálogo y la política empresarial
        /// vigente hoy (días de aguinaldo y prima vacacional), los días de vacaciones de la antigüedad y la UMA vigente.
        /// </summary>
        public IntegracionSalarial CalcularIntegracion(int empresaId, DateTime fechaIngreso, decimal salarioDiario)
        {
            if (empresaId <= 0)
            {
                throw new ExcepcionNegocio("Seleccione la empresa del empleado para integrar el salario.");
            }
            SesionActual.ExigirEmpresa(empresaId);
            if (salarioDiario <= 0m)
            {
                throw new ExcepcionNegocio("El salario diario debe ser mayor a cero.");
            }

            DateTime fecha = DateTime.Today;
            int aniosServicio = Math.Max(1, AniosCumplidos(fechaIngreso, fecha));
            ParametrosIntegracion p = Ejecutar(() => _catalogoDal.ObtenerParametrosIntegracion(empresaId, aniosServicio, fecha));
            if (p.UMADiaria <= 0m)
            {
                throw new ExcepcionNegocio("No hay UMA vigente al " + fecha.ToString("dd/MM/yyyy") + " para topar el SBC.");
            }

            var parametros = new ParametrosCalculoNomina();
            Ejecutar(() => new FormulaDAL().Cargar(parametros, empresaId, null));
            var datos = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
            {
                { "SD", salarioDiario },
                { "UMA", p.UMADiaria },
                { "DIAS_AGUINALDO_POLITICA", p.DiasAguinaldo },
                { "PORCENTAJE_PRIMA_VACACIONAL_POLITICA", p.PrimaVacacionalPorcentaje },
                { "DIAS_VACACIONES_ANIO", p.DiasVacaciones }
            };
            MotorFormulas.Sesion formulas = CalculadoraPreRecibo.CrearSesion(parametros,
                nombre => datos.TryGetValue(nombre, out decimal valor) ? valor : (decimal?)null, empresaId, null, 0);

            return new IntegracionSalarial
            {
                SalarioDiario = salarioDiario,
                FactorIntegracion = formulas.Valor("INTEGRACION_FACTOR"),
                SDI = formulas.Valor("INTEGRACION_SDI"),
                SBC = formulas.Valor("INTEGRACION_SBC"),
                UMADiaria = p.UMADiaria
            };
        }

        /// <summary>
        /// Observaciones no bloqueantes del expediente: dígitos verificadores de RFC, CURP y NSS, CLABE y coherencia
        /// RFC-CURP-fecha de nacimiento-sexo. El formato básico se exige al guardar.
        /// </summary>
        public List<string> RevisarIdentificadores(EmpleadoExpediente x)
        {
            var avisos = new List<string>();
            if (x == null) return avisos;
            void Agregar(string aviso) { if (!string.IsNullOrEmpty(aviso)) avisos.Add(aviso); }
            Agregar(ValidadorIdentidad.RevisarRfc(x.Fiscales?.RFC, true));
            Agregar(ValidadorIdentidad.RevisarCurp(x.Fiscales?.CURP));
            Agregar(ValidadorIdentidad.RevisarNss(x.IMSS?.NSS));
            Agregar(ValidadorIdentidad.RevisarClabe(x.Cuenta?.CLABE));
            avisos.AddRange(ValidadorIdentidad.RevisarCoherencia(x.Fiscales?.RFC, x.Fiscales?.CURP, x.Empleado?.FechaNacimiento, x.Empleado?.Sexo));
            return avisos;
        }

        public int Guardar(EmpleadoExpediente x)
        {
            ControlAcceso.Exigir(ModuloSistema.Empleados, AccionSistema.Escribir);
            if (x == null || x.Empleado == null || x.Fiscales == null || x.IMSS == null || x.Contrato == null)
            {
                throw new ExcepcionNegocio("El expediente del empleado está incompleto.");
            }

            CatEmpleado e = x.Empleado;
            CatEmpleadoDatosFiscales f = x.Fiscales;
            CatEmpleadoDatosIMSS i = x.IMSS;
            DocContratoEmpleado c = x.Contrato;
            CatEmpleadoBancoCuenta cuenta = x.Cuenta;

            // Datos generales
            e.EmpresaId = Validador.SeleccionRequerida(e.EmpresaId, "Empresa");
            SesionActual.ExigirEmpresa(e.EmpresaId);
            e.NumeroEmpleado = Validador.Requerido(e.NumeroEmpleado, "No. de empleado", 15).ToUpperInvariant();
            if (e.NumeroEmpleado.IndexOf('|') >= 0)
            {
                throw new ExcepcionNegocio("El No. de empleado no puede contener el carácter '|'.");
            }
            e.Nombres = Validador.Requerido(e.Nombres, "Nombre(s)", 100);
            e.ApellidoPaterno = Validador.Requerido(e.ApellidoPaterno, "Apellido paterno", 100);
            e.ApellidoMaterno = Validador.Opcional(e.ApellidoMaterno, "Apellido materno", 100);
            e.Nacionalidad = Validador.Opcional(e.Nacionalidad, "Nacionalidad", 50);
            e.Sexo = Validador.Opcional(e.Sexo, "Sexo", 1);
            e.EstadoCivil = Validador.Opcional(e.EstadoCivil, "Estado civil", 20);
            if (string.IsNullOrEmpty(e.Estatus))
            {
                e.Estatus = EstatusEmpleado.Activo;
            }

            if (e.FechaIngreso.Date > DateTime.Today)
            {
                throw new ExcepcionNegocio("La fecha de ingreso no puede ser posterior a hoy.");
            }
            if (e.FechaNacimiento.HasValue && AniosCumplidos(e.FechaNacimiento.Value, e.FechaIngreso) < 15)
            {
                throw new ExcepcionNegocio("El empleado debe tener al menos 15 años cumplidos a la fecha de ingreso (Art. 22 LFT).");
            }

            // Datos fiscales
            f.RFC = Validador.RFC(f.RFC, "RFC", true, true);
            f.CURP = Validador.CURP(f.CURP, "CURP", true);
            f.RegimenFiscalSAT = Validador.SeleccionRequerida(f.RegimenFiscalSAT, "Régimen fiscal");
            f.CodigoPostal = Validador.CodigoPostal(f.CodigoPostal, "Código postal fiscal", true);
            f.ClaveEntidadFederativa = Validador.Opcional(f.ClaveEntidadFederativa, "Estado", 3);
            f.Email = Validador.Correo(f.Email, "Correo electrónico", false, 100);
            f.Telefono = Validador.Opcional(f.Telefono, "Teléfono", 20);

            // Contrato
            c.TipoContratoId = Validador.SeleccionRequerida(c.TipoContratoId, "Tipo de contrato");
            c.PeriodicidadPagoId = Validador.SeleccionRequerida(c.PeriodicidadPagoId, "Tipo de periodo de pago");
            c.TipoJornadaId = Validador.SeleccionRequerida(c.TipoJornadaId, "Tipo de jornada");
            c.TipoRegimenId = Validador.SeleccionRequerida(c.TipoRegimenId, "Régimen de contratación");
            bool asimilado06 = c.TipoRegimenId == TipoRegimenSat.AsimiladoSociedadCivilId;
            if (asimilado06)
            {
                if (!c.RemuneracionDiaria.HasValue || c.RemuneracionDiaria.Value <= 0m)
                    throw new ExcepcionNegocio("La remuneración diaria del régimen SAT 06 debe ser mayor a cero.");
            }
            else
            {
                i.NSS = Validador.NSS(i.NSS, "NSS");
                i.TipoRiesgo = Validador.SeleccionRequerida(i.TipoRiesgo, "Clase de riesgo");
                if (i.SalarioDiario <= 0m)
                    throw new ExcepcionNegocio("El salario diario debe ser mayor a cero.");
                c.RemuneracionDiaria = null;
            }
            if (c.DiasLaboradosSemana.HasValue && (c.DiasLaboradosSemana.Value < 1 || c.DiasLaboradosSemana.Value > 7))
            {
                throw new ExcepcionNegocio("Los días laborados por semana deben estar entre 1 y 7.");
            }
            if (c.FechaInicio == default(DateTime))
            {
                c.FechaInicio = e.FechaIngreso;
            }
            if (c.FechaInicio.Date < e.FechaIngreso.Date)
            {
                throw new ExcepcionNegocio("El contrato no puede iniciar antes de la fecha de ingreso.");
            }

            // Paso 1 y 2 del flujo: el empleado pertenece a una empresa activa y su periodicidad debe estar habilitada para ella
            if (e.Estatus != EstatusEmpleado.Baja)
            {
                _prerrequisitos.ExigirPeriodicidadDeEmpresa(e.EmpresaId, c.PeriodicidadPagoId);
            }
            if (string.IsNullOrEmpty(c.ZonaSMG))
            {
                c.ZonaSMG = "GENERAL";
            }

            decimal salarioDiario = asimilado06 ? c.RemuneracionDiaria.Value : i.SalarioDiario;
            decimal salarioMinimo = asimilado06 ? 0m : Ejecutar(() => _catalogoDal.ObtenerSalarioMinimoDiario(DateTime.Today.Year, c.ZonaSMG));
            if (salarioMinimo > 0m && salarioDiario < salarioMinimo)
            {
                throw new ExcepcionNegocio("El salario diario no puede ser menor al salario mínimo vigente (" +
                                           salarioMinimo.ToString("C2") + " zona " + c.ZonaSMG + ").");
            }

            // Cuenta bancaria (opcional)
            if (cuenta != null && !string.IsNullOrWhiteSpace(cuenta.CLABE))
            {
                cuenta.CLABE = cuenta.CLABE.Trim();
                if (!Validador.EsCLABEValida(cuenta.CLABE))
                {
                    throw new ExcepcionNegocio("La CLABE interbancaria no es válida (18 dígitos con dígito verificador correcto).");
                }
                if (!cuenta.BancoId.HasValue || cuenta.BancoId.Value <= 0)
                {
                    throw new ExcepcionNegocio("Seleccione el banco de la cuenta CLABE.");
                }
            }
            else if (cuenta != null && (cuenta.BancoId.HasValue || !string.IsNullOrWhiteSpace(cuenta.ClaveFormaPago)))
            {
                throw new ExcepcionNegocio("Capture la CLABE o quite el banco y la forma de pago.");
            }

            if (Ejecutar(() => _dal.ExisteNumeroEmpleado(e.EmpresaId, e.NumeroEmpleado, e.EmpleadoId)))
            {
                throw new ExcepcionNegocio("Ya existe un empleado con el número '" + e.NumeroEmpleado + "' en la empresa seleccionada.");
            }

            decimal factorIntegracion = 0m;
            if (!asimilado06)
            {
                // El SDI y el SBC siempre se recalculan en el servidor de negocio; no se confía en lo capturado en pantalla.
                IntegracionSalarial integracion = CalcularIntegracion(e.EmpresaId, e.FechaIngreso, i.SalarioDiario);
                i.SalarioDiarioIntegrado = integracion.SDI;
                i.SBC = integracion.SBC;
                factorIntegracion = integracion.FactorIntegracion;
            }

            int? usuarioId = SesionActual.HaySesion ? SesionActual.Usuario.UsuarioId : (int?)null;
            int idGuardado = Ejecutar(() => _dal.Guardar(x, usuarioId, factorIntegracion));
            return idGuardado;
        }

        private static int AniosCumplidos(DateTime desde, DateTime hasta)
        {
            int anios = hasta.Year - desde.Year;
            if (hasta.Date < desde.Date.AddYears(anios))
            {
                anios--;
            }
            return anios;
        }
    }
}
