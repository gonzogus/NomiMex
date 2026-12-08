using NomiMex.Entidades.Catalogos;
using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Documentos;
using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace NomiMex.Datos
{
    /// <summary>
    /// Acceso a la información del empleado. El alta/edición/baja afecta varias tablas
    /// (CatEmpleado, DatosFiscales, DatosIMSS, contrato, cuenta bancaria, histórico y auditoría salarial)
    /// y por eso se ejecuta siempre dentro de una SqlTransaction.
    /// </summary>
    public class EmpleadoDAL
    {
        private const string SelectListado =
            "SELECT e.EmpleadoId, e.EmpresaId, emp.RazonSocial AS Empresa, e.NumeroEmpleado, " +
            "CONCAT(e.ApellidoPaterno, ' ', ISNULL(e.ApellidoMaterno + ' ', ''), e.Nombres) AS NombreCompleto, " +
            "e.FechaIngreso, e.Estatus, f.RFC, f.CURP, i.NSS, " +
            "CASE WHEN ec.TipoRegimenId = 6 THEN COALESCE(ec.RemuneracionDiaria, i.SalarioDiario) ELSE i.SalarioDiario END AS SD, " +
            "dep.Descripcion AS Departamento, pu.Descripcion AS Puesto, tc.Descripcion AS TipoContrato, tp.Descripcion AS TipoPeriodo " +
            "FROM dbo.CatEmpleado e " +
            "INNER JOIN dbo.CatEmpresa emp ON emp.EmpresaId = e.EmpresaId " +
            "LEFT JOIN dbo.CatEmpleadoDatosFiscales f ON f.EmpleadoId = e.EmpleadoId " +
            "LEFT JOIN dbo.CatEmpleadoDatosIMSS i ON i.EmpleadoId = e.EmpleadoId " +
            "LEFT JOIN dbo.DocContratoEmpleado ec ON ec.EmpleadoId = e.EmpleadoId AND ec.Activo = 1 " +
            "LEFT JOIN dbo.CatDepartamento dep ON dep.DepartamentoId = ec.DepartamentoId " +
            "LEFT JOIN dbo.CatPuesto pu ON pu.PuestoId = ec.PuestoId " +
            "LEFT JOIN dbo.CatTipoContrato tc ON tc.TipoContratoId = ec.TipoContratoId " +
            "LEFT JOIN dbo.CatPeriodicidadPago tp ON tp.PeriodicidadPagoId = ec.PeriodicidadPagoId ";

        public List<EmpleadoListado> Listar(int? empresaId, bool soloActivos)
        {
            DataTable tabla = AccesoDatos.Consultar(
                SelectListado +
                "WHERE (@EmpresaId IS NULL OR e.EmpresaId = @EmpresaId) AND (@SoloActivos = 0 OR e.Estatus = 'ACTIVO') " +
                "ORDER BY e.ApellidoPaterno, e.ApellidoMaterno, e.Nombres",
                AccesoDatos.ParametroEntero("@EmpresaId", empresaId),
                AccesoDatos.Parametro("@SoloActivos", soloActivos));
            return MapearListado(tabla);
        }

        private static List<EmpleadoListado> MapearListado(DataTable tabla)
        {
            List<EmpleadoListado> lista = new List<EmpleadoListado>();
            foreach (DataRow fila in tabla.Rows)
            {
                lista.Add(new EmpleadoListado
                {
                    EmpleadoId = Fila.Obtener<int>(fila, "EmpleadoId"),
                    EmpresaId = Fila.Obtener<int>(fila, "EmpresaId"),
                    Empresa = Fila.Obtener<string>(fila, "Empresa"),
                    NumeroEmpleado = Fila.Obtener<string>(fila, "NumeroEmpleado"),
                    NombreCompleto = Fila.Obtener<string>(fila, "NombreCompleto"),
                    FechaIngreso = Fila.Obtener<DateTime>(fila, "FechaIngreso"),
                    Estatus = Fila.Obtener<string>(fila, "Estatus"),
                    RFC = Fila.Obtener<string>(fila, "RFC"),
                    CURP = Fila.Obtener<string>(fila, "CURP"),
                    NSS = Fila.Obtener<string>(fila, "NSS"),
                    SD = Fila.Obtener<decimal?>(fila, "SD"),
                    Departamento = Fila.Obtener<string>(fila, "Departamento"),
                    Puesto = Fila.Obtener<string>(fila, "Puesto"),
                    TipoContrato = Fila.Obtener<string>(fila, "TipoContrato"),
                    TipoPeriodo = Fila.Obtener<string>(fila, "TipoPeriodo")
                });
            }
            return lista;
        }

        /// <summary>
        /// Empleados que procesará la nómina de un periodo: activos, con datos salariales para su régimen, contrato vigente
        /// de la periodicidad y que ya habían ingresado a la fecha final del periodo.
        /// </summary>
        public List<EmpleadoListado> ListarElegibles(int empresaId, int tipoPeriodoId, DateTime fechaFinPeriodo)
        {
            DataTable tabla = AccesoDatos.Consultar(
                SelectListado +
                "WHERE e.EmpresaId = @Empresa AND e.Estatus = 'ACTIVO' AND ec.PeriodicidadPagoId = @Tipo " +
                "AND (i.EmpleadoId IS NOT NULL OR (ec.TipoRegimenId = 6 AND ec.RemuneracionDiaria > 0)) " +
                "AND e.FechaIngreso <= @Fin " +
                "ORDER BY e.ApellidoPaterno, e.ApellidoMaterno, e.Nombres",
                AccesoDatos.Parametro("@Empresa", empresaId),
                AccesoDatos.Parametro("@Tipo", tipoPeriodoId),
                AccesoDatos.Parametro("@Fin", fechaFinPeriodo.Date));
            return MapearListado(tabla);
        }

        /// <summary>
        /// Indica si la nómina procesará al trabajador: activo, con datos salariales para su régimen, ya ingresado a la fecha
        /// final y perteneciente al periodo (contrato vigente o, en un periodo especial, asignado a él).
        /// </summary>
        public bool EsElegibleEnPeriodo(int periodoId, int empleadoId)
        {
            object r = AccesoDatos.Escalar(
                "SELECT COUNT(1) FROM dbo.ProcPeriodoNomina pn " +
                "INNER JOIN dbo.CatEmpleado e ON e.EmpresaId = pn.EmpresaId AND e.Estatus = 'ACTIVO' AND e.FechaIngreso <= pn.FechaFin " +
                "LEFT JOIN dbo.CatEmpleadoDatosIMSS d ON d.EmpleadoId = e.EmpleadoId " +
                "OUTER APPLY (SELECT TOP 1 c.TipoRegimenId, c.RemuneracionDiaria FROM dbo.DocContratoEmpleado c " +
                "             WHERE c.EmpleadoId=e.EmpleadoId AND c.Activo=1 ORDER BY c.FechaInicio DESC, c.EmpleadoContratoId DESC) c " +
                "WHERE pn.PeriodoId = @Periodo AND e.EmpleadoId = @Empleado " +
                "AND (d.EmpleadoId IS NOT NULL OR (c.TipoRegimenId = 6 AND c.RemuneracionDiaria > 0)) AND " +
                ConsultasPeriodo.EmpleadoPertenece("e", "pn"),
                AccesoDatos.Parametro("@Periodo", periodoId),
                AccesoDatos.Parametro("@Empleado", empleadoId));
            return Convert.ToInt32(r) > 0;
        }

        /// <summary>Empleados activos asignados a la combinación Empresa + Periodicidad (sin considerar fechas de un periodo).</summary>
        public int ContarActivosPorPeriodicidad(int empresaId, int tipoPeriodoId)
        {
            object r = AccesoDatos.Escalar(
                "SELECT COUNT(1) FROM dbo.CatEmpleado e " +
                "INNER JOIN dbo.DocContratoEmpleado c ON c.EmpleadoId = e.EmpleadoId AND c.Activo = 1 " +
                "WHERE e.EmpresaId = @Empresa AND e.Estatus = 'ACTIVO' AND c.PeriodicidadPagoId = @Tipo",
                AccesoDatos.Parametro("@Empresa", empresaId),
                AccesoDatos.Parametro("@Tipo", tipoPeriodoId));
            return Convert.ToInt32(r);
        }

        public int? ObtenerEmpresaId(int empleadoId)
        {
            object empresa = AccesoDatos.Escalar(
                "SELECT EmpresaId FROM dbo.CatEmpleado WHERE EmpleadoId = @Id",
                AccesoDatos.Parametro("@Id", empleadoId));
            return empresa == null ? (int?)null : Convert.ToInt32(empresa);
        }

        public EmpleadoExpediente ObtenerExpediente(int empleadoId)
        {
            EmpleadoExpediente x = new EmpleadoExpediente();

            DataTable t = AccesoDatos.Consultar(
                "SELECT EmpleadoId, EmpresaId, NumeroEmpleado, Nombres, ApellidoPaterno, ApellidoMaterno, FechaIngreso, " +
                "FechaNacimiento, Sexo, EstadoCivil, Nacionalidad, Estatus, TurnoId, FechaAlta, FechaModificacion " +
                "FROM dbo.CatEmpleado WHERE EmpleadoId = @Id",
                AccesoDatos.Parametro("@Id", empleadoId));
            if (t.Rows.Count == 0)
            {
                return null;
            }

            DataRow f = t.Rows[0];
            x.Empleado = new CatEmpleado
            {
                EmpleadoId = Fila.Obtener<int>(f, "EmpleadoId"),
                EmpresaId = Fila.Obtener<int>(f, "EmpresaId"),
                NumeroEmpleado = Fila.Obtener<string>(f, "NumeroEmpleado"),
                Nombres = Fila.Obtener<string>(f, "Nombres"),
                ApellidoPaterno = Fila.Obtener<string>(f, "ApellidoPaterno"),
                ApellidoMaterno = Fila.Obtener<string>(f, "ApellidoMaterno"),
                FechaIngreso = Fila.Obtener<DateTime>(f, "FechaIngreso"),
                FechaNacimiento = Fila.Obtener<DateTime?>(f, "FechaNacimiento"),
                Sexo = Fila.Obtener<string>(f, "Sexo"),
                EstadoCivil = Fila.Obtener<string>(f, "EstadoCivil"),
                Nacionalidad = Fila.Obtener<string>(f, "Nacionalidad"),
                Estatus = Fila.Obtener<string>(f, "Estatus"),
                TurnoId = Fila.Obtener<int?>(f, "TurnoId"),
                FechaAlta = Fila.Obtener<DateTime>(f, "FechaAlta"),
                FechaModificacion = Fila.Obtener<DateTime?>(f, "FechaModificacion")
            };

            t = AccesoDatos.Consultar(
                "SELECT EmpleadoId, RFC, CURP, RegimenFiscalSAT, CodigoPostal, ClaveEntidadFederativa, Email, Telefono " +
                "FROM dbo.CatEmpleadoDatosFiscales WHERE EmpleadoId = @Id", AccesoDatos.Parametro("@Id", empleadoId));
            if (t.Rows.Count > 0)
            {
                f = t.Rows[0];
                x.Fiscales = new CatEmpleadoDatosFiscales
                {
                    EmpleadoId = empleadoId,
                    RFC = Fila.Obtener<string>(f, "RFC"),
                    CURP = Fila.Obtener<string>(f, "CURP"),
                    RegimenFiscalSAT = Fila.Obtener<int>(f, "RegimenFiscalSAT"),
                    CodigoPostal = Fila.Obtener<string>(f, "CodigoPostal"),
                    ClaveEntidadFederativa = Fila.Obtener<string>(f, "ClaveEntidadFederativa"),
                    Email = Fila.Obtener<string>(f, "Email"),
                    Telefono = Fila.Obtener<string>(f, "Telefono")
                };
            }

            t = AccesoDatos.Consultar(
                "SELECT EmpleadoId, NSS, SalarioDiario, SalarioDiarioIntegrado, SBC, TipoRiesgo " +
                "FROM dbo.CatEmpleadoDatosIMSS WHERE EmpleadoId = @Id", AccesoDatos.Parametro("@Id", empleadoId));
            if (t.Rows.Count > 0)
            {
                f = t.Rows[0];
                x.IMSS = new CatEmpleadoDatosIMSS
                {
                    EmpleadoId = empleadoId,
                    NSS = Fila.Obtener<string>(f, "NSS"),
                    SalarioDiario = Fila.Obtener<decimal>(f, "SalarioDiario"),
                    SalarioDiarioIntegrado = Fila.Obtener<decimal>(f, "SalarioDiarioIntegrado"),
                    SBC = Fila.Obtener<decimal>(f, "SBC"),
                    TipoRiesgo = Fila.Obtener<int>(f, "TipoRiesgo")
                };
            }

            t = AccesoDatos.Consultar(
                "SELECT TOP 1 EmpleadoContratoId, EmpleadoId, TipoContratoId, DepartamentoId, PuestoId, CentroCostoId, " +
                "TipoJornadaId, PeriodicidadPagoId, TipoRegimenId, RemuneracionDiaria, SalarioBaseCotizacion, SalarioDiarioIntegrado, ZonaSMG, DiasLaboradosSemana, " +
                "FechaInicio, FechaFin, Activo FROM dbo.DocContratoEmpleado WHERE EmpleadoId = @Id " +
                "ORDER BY Activo DESC, FechaInicio DESC, EmpleadoContratoId DESC",
                AccesoDatos.Parametro("@Id", empleadoId));
            if (t.Rows.Count > 0)
            {
                f = t.Rows[0];
                x.Contrato = new DocContratoEmpleado
                {
                    EmpleadoContratoId = Fila.Obtener<int>(f, "EmpleadoContratoId"),
                    EmpleadoId = empleadoId,
                    TipoContratoId = Fila.Obtener<int>(f, "TipoContratoId"),
                    DepartamentoId = Fila.Obtener<int?>(f, "DepartamentoId"),
                    PuestoId = Fila.Obtener<int?>(f, "PuestoId"),
                    CentroCostoId = Fila.Obtener<int?>(f, "CentroCostoId"),
                    TipoJornadaId = Fila.Obtener<int>(f, "TipoJornadaId"),
                    PeriodicidadPagoId = Fila.Obtener<int>(f, "PeriodicidadPagoId"),
                    TipoRegimenId = Fila.Obtener<int>(f, "TipoRegimenId"),
                    RemuneracionDiaria = Fila.Obtener<decimal?>(f, "RemuneracionDiaria"),
                    SalarioBaseCotizacion = Fila.Obtener<decimal?>(f, "SalarioBaseCotizacion"),
                    SalarioDiarioIntegrado = Fila.Obtener<decimal?>(f, "SalarioDiarioIntegrado"),
                    ZonaSMG = Fila.Obtener<string>(f, "ZonaSMG"),
                    DiasLaboradosSemana = Fila.Obtener<int?>(f, "DiasLaboradosSemana"),
                    FechaInicio = Fila.Obtener<DateTime>(f, "FechaInicio"),
                    FechaFin = Fila.Obtener<DateTime?>(f, "FechaFin"),
                    Activo = Fila.Obtener<bool>(f, "Activo")
                };
            }

            t = AccesoDatos.Consultar(
                "SELECT TOP 1 BancoCuentaId, EmpleadoId, BancoId, ClaveFormaPago, CLABE, Activa FROM dbo.CatEmpleadoBancoCuenta " +
                "WHERE EmpleadoId = @Id AND Activa = 1 ORDER BY BancoCuentaId DESC", AccesoDatos.Parametro("@Id", empleadoId));
            if (t.Rows.Count > 0)
            {
                f = t.Rows[0];
                x.Cuenta = new CatEmpleadoBancoCuenta
                {
                    BancoCuentaId = Fila.Obtener<int>(f, "BancoCuentaId"),
                    EmpleadoId = empleadoId,
                    BancoId = Fila.Obtener<int?>(f, "BancoId"),
                    ClaveFormaPago = Fila.Obtener<string>(f, "ClaveFormaPago"),
                    CLABE = (Fila.Obtener<string>(f, "CLABE") ?? string.Empty).Trim(),
                    Activa = Fila.Obtener<bool>(f, "Activa")
                };
            }

            return x;
        }

        public bool ExisteNumeroEmpleado(int empresaId, string numeroEmpleado, int excluirEmpleadoId)
        {
            object r = AccesoDatos.Escalar(
                "SELECT COUNT(1) FROM dbo.CatEmpleado WHERE EmpresaId = @Empresa AND NumeroEmpleado = @Numero AND EmpleadoId <> @Id",
                AccesoDatos.Parametro("@Empresa", empresaId),
                AccesoDatos.Parametro("@Numero", numeroEmpleado),
                AccesoDatos.Parametro("@Id", excluirEmpleadoId));
            return Convert.ToInt32(r) > 0;
        }

        /// <summary>
        /// Guarda el expediente completo en una transacción. Registra histórico y auditoría salarial cuando cambian
        /// el salario diario, el SDI o el SBC. Devuelve el EmpleadoId.
        /// </summary>
        public int Guardar(EmpleadoExpediente x, int? usuarioId, decimal factorIntegracion)
        {
            return AccesoDatos.EjecutarEnTransaccion<int>(delegate (SqlConnection cn, SqlTransaction tx)
            {
                CatEmpleado e = x.Empleado;
                bool esNuevo = e.EmpleadoId == 0;
                decimal? sdPrevio = null, sdiPrevio = null, sbcPrevio = null;
                decimal? remuneracionPrevia = null;

                if (e.TurnoId.HasValue)
                {
                    AccesoDatos.Escalar(cn, tx, @"
                        IF NOT EXISTS (
                            SELECT 1 FROM dbo.CatTurno t WITH (UPDLOCK, HOLDLOCK)
                            WHERE t.TurnoId = @Turno
                              AND (t.Activo = 1 OR EXISTS (
                                  SELECT 1 FROM dbo.CatEmpleado e
                                  WHERE e.EmpleadoId = @Id AND e.EmpresaId = @Empresa AND e.TurnoId = t.TurnoId))
                              AND (t.TipoJornadaId IS NULL OR t.TipoJornadaId = @Jornada)
                              AND (t.PeriodicidadPagoId IS NULL OR t.PeriodicidadPagoId = @Periodicidad))
                            THROW 51133, 'El turno está inactivo o no corresponde a la jornada y periodicidad del contrato.', 1;
                        SELECT 1;",
                        AccesoDatos.ParametroEntero("@Turno", e.TurnoId),
                        AccesoDatos.Parametro("@Id", e.EmpleadoId),
                        AccesoDatos.Parametro("@Empresa", e.EmpresaId),
                        AccesoDatos.Parametro("@Jornada", x.Contrato.TipoJornadaId),
                        AccesoDatos.Parametro("@Periodicidad", x.Contrato.PeriodicidadPagoId));
                }

                if (esNuevo)
                {
                    object id = AccesoDatos.Escalar(cn, tx,
                        "INSERT INTO dbo.CatEmpleado (EmpresaId, NumeroEmpleado, Nombres, ApellidoPaterno, ApellidoMaterno, FechaIngreso, " +
                        "FechaNacimiento, Sexo, EstadoCivil, Nacionalidad, Estatus, TurnoId) " +
                        "VALUES (@Empresa, @Numero, @Nombres, @Paterno, @Materno, @Ingreso, @Nacimiento, @Sexo, @EstadoCivil, @Nacionalidad, @Estatus, @Turno); " +
                        "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                        ParametrosEmpleado(e));
                    e.EmpleadoId = Convert.ToInt32(id);
                }
                else
                {
                    DataTable previo = AccesoDatos.Consultar(cn, tx,
                        "SELECT SalarioDiario, SalarioDiarioIntegrado, SBC FROM dbo.CatEmpleadoDatosIMSS WHERE EmpleadoId = @Id",
                        AccesoDatos.Parametro("@Id", e.EmpleadoId));
                    if (previo.Rows.Count > 0)
                    {
                        sdPrevio = Fila.Obtener<decimal>(previo.Rows[0], "SalarioDiario");
                        sdiPrevio = Fila.Obtener<decimal>(previo.Rows[0], "SalarioDiarioIntegrado");
                        sbcPrevio = Fila.Obtener<decimal>(previo.Rows[0], "SBC");
                    }
                    DataTable remuneracion = AccesoDatos.Consultar(cn, tx,
                        "SELECT TOP 1 RemuneracionDiaria FROM dbo.DocContratoEmpleado " +
                        "WHERE EmpleadoId = @Id AND Activo = 1 ORDER BY FechaInicio DESC, EmpleadoContratoId DESC",
                        AccesoDatos.Parametro("@Id", e.EmpleadoId));
                    if (remuneracion.Rows.Count > 0)
                        remuneracionPrevia = Fila.Obtener<decimal?>(remuneracion.Rows[0], "RemuneracionDiaria");

                    int afectadas = AccesoDatos.EjecutarComando(cn, tx,
                        "UPDATE dbo.CatEmpleado SET EmpresaId = @Empresa, NumeroEmpleado = @Numero, Nombres = @Nombres, " +
                        "ApellidoPaterno = @Paterno, ApellidoMaterno = @Materno, FechaIngreso = @Ingreso, FechaNacimiento = @Nacimiento, " +
                        "Sexo = @Sexo, EstadoCivil = @EstadoCivil, Nacionalidad = @Nacionalidad, Estatus = @Estatus, TurnoId = @Turno " +
                        "WHERE EmpleadoId = @Id AND EmpresaId = @Empresa",
                        ParametrosEmpleado(e));
                    if (afectadas == 0)
                    {
                        throw new ExcepcionDatos("El empleado ya no existe o no pertenece a la empresa seleccionada.", 0, true, null);
                    }
                }

                int empleadoId = e.EmpleadoId;
                GuardarFiscales(cn, tx, empleadoId, x.Fiscales);
                bool asimilado06 = x.Contrato.TipoRegimenId == TipoRegimenSat.AsimiladoSociedadCivilId;
                if (!asimilado06)
                    GuardarIMSS(cn, tx, empleadoId, x.IMSS);
                GuardarContrato(cn, tx, empleadoId, x.Contrato, x.IMSS, e.Estatus);
                GuardarCuenta(cn, tx, empleadoId, x.Cuenta);

                if (asimilado06)
                {
                    if (esNuevo || remuneracionPrevia != x.Contrato.RemuneracionDiaria)
                        RegistrarAuditoria(cn, tx, empleadoId, usuarioId, "RemuneracionDiaria", remuneracionPrevia,
                            x.Contrato.RemuneracionDiaria.Value,
                            esNuevo ? "Alta de empleado asimilado SAT 06" : "Actualización de remuneración diaria SAT 06");
                }
                else if (esNuevo || sdPrevio != x.IMSS.SalarioDiario ||
                         sdiPrevio != x.IMSS.SalarioDiarioIntegrado || sbcPrevio != x.IMSS.SBC)
                {
                    RegistrarHistorialSalario(cn, tx, empleadoId, x.IMSS, factorIntegracion, usuarioId,
                        sdPrevio, sdiPrevio, sbcPrevio, esNuevo ? "Alta de empleado" : "Actualización desde el catálogo de empleados");
                }

                return empleadoId;
            });
        }

        private static SqlParameter[] ParametrosEmpleado(CatEmpleado e)
        {
            return new[]
            {
                AccesoDatos.Parametro("@Id", e.EmpleadoId),
                AccesoDatos.Parametro("@Empresa", e.EmpresaId),
                AccesoDatos.Parametro("@Numero", e.NumeroEmpleado),
                AccesoDatos.Parametro("@Nombres", e.Nombres),
                AccesoDatos.Parametro("@Paterno", e.ApellidoPaterno),
                AccesoDatos.Parametro("@Materno", e.ApellidoMaterno),
                AccesoDatos.Parametro("@Ingreso", e.FechaIngreso.Date),
                AccesoDatos.Parametro("@Nacimiento", e.FechaNacimiento.HasValue ? (object)e.FechaNacimiento.Value.Date : null),
                AccesoDatos.Parametro("@Sexo", e.Sexo),
                AccesoDatos.Parametro("@EstadoCivil", e.EstadoCivil),
                AccesoDatos.Parametro("@Nacionalidad", e.Nacionalidad),
                AccesoDatos.Parametro("@Estatus", e.Estatus),
                AccesoDatos.ParametroEntero("@Turno", e.TurnoId)
            };
        }

        private static void GuardarFiscales(SqlConnection cn, SqlTransaction tx, int empleadoId, CatEmpleadoDatosFiscales d)
        {
            AccesoDatos.EjecutarComando(cn, tx,
                "IF EXISTS (SELECT 1 FROM dbo.CatEmpleadoDatosFiscales WHERE EmpleadoId = @Id) " +
                "UPDATE dbo.CatEmpleadoDatosFiscales SET RFC = @RFC, CURP = @CURP, RegimenFiscalSAT = @Regimen, CodigoPostal = @CP, " +
                "ClaveEntidadFederativa = @Entidad, Email = @Email, Telefono = @Telefono WHERE EmpleadoId = @Id " +
                "ELSE INSERT INTO dbo.CatEmpleadoDatosFiscales (EmpleadoId, RFC, CURP, RegimenFiscalSAT, CodigoPostal, ClaveEntidadFederativa, Email, Telefono) " +
                "VALUES (@Id, @RFC, @CURP, @Regimen, @CP, @Entidad, @Email, @Telefono)",
                AccesoDatos.Parametro("@Id", empleadoId),
                AccesoDatos.Parametro("@RFC", d.RFC),
                AccesoDatos.Parametro("@CURP", d.CURP),
                AccesoDatos.Parametro("@Regimen", d.RegimenFiscalSAT),
                AccesoDatos.Parametro("@CP", d.CodigoPostal),
                AccesoDatos.Parametro("@Entidad", d.ClaveEntidadFederativa),
                AccesoDatos.Parametro("@Email", d.Email),
                AccesoDatos.Parametro("@Telefono", d.Telefono));
        }

        private static void GuardarIMSS(SqlConnection cn, SqlTransaction tx, int empleadoId, CatEmpleadoDatosIMSS d)
        {
            AccesoDatos.EjecutarComando(cn, tx,
                "IF EXISTS (SELECT 1 FROM dbo.CatEmpleadoDatosIMSS WHERE EmpleadoId = @Id) " +
                "UPDATE dbo.CatEmpleadoDatosIMSS SET NSS = @NSS, SalarioDiario = @SD, SalarioDiarioIntegrado = @SDI, SBC = @SBC, TipoRiesgo = @Riesgo WHERE EmpleadoId = @Id " +
                "ELSE INSERT INTO dbo.CatEmpleadoDatosIMSS (EmpleadoId, NSS, SalarioDiario, SalarioDiarioIntegrado, SBC, TipoRiesgo) " +
                "VALUES (@Id, @NSS, @SD, @SDI, @SBC, @Riesgo)",
                AccesoDatos.Parametro("@Id", empleadoId),
                AccesoDatos.Parametro("@NSS", d.NSS),
                AccesoDatos.ParametroDecimal("@SD", d.SalarioDiario, 18, 4),
                AccesoDatos.ParametroDecimal("@SDI", d.SalarioDiarioIntegrado, 18, 4),
                AccesoDatos.ParametroDecimal("@SBC", d.SBC, 18, 4),
                AccesoDatos.Parametro("@Riesgo", d.TipoRiesgo));
        }

        private static void GuardarContrato(SqlConnection cn, SqlTransaction tx, int empleadoId, DocContratoEmpleado c,
                                            CatEmpleadoDatosIMSS imss, string estatusEmpleado)
        {
            if (estatusEmpleado == EstatusEmpleado.Baja)
            {
                CerrarContratoVigente(cn, tx, empleadoId);
                return;
            }

            AccesoDatos.EjecutarComando(cn, tx,
                "IF EXISTS (SELECT 1 FROM dbo.DocContratoEmpleado WHERE EmpleadoId = @Id AND Activo = 1) " +
                "UPDATE dbo.DocContratoEmpleado SET TipoContratoId = @TipoContrato, DepartamentoId = @Depto, PuestoId = @Puesto, CentroCostoId = @CentroCosto, " +
                "TipoJornadaId = @Jornada, PeriodicidadPagoId = @Periodicidad, " +
                "TipoRegimenId = @Regimen, RemuneracionDiaria = @Remuneracion, SalarioBaseCotizacion = @SBC, SalarioDiarioIntegrado = @SDI, ZonaSMG = @Zona, " +
                "DiasLaboradosSemana = @DiasSemana, " +
                "FechaInicio = @Inicio, FechaFin = NULL WHERE EmpleadoId = @Id AND Activo = 1 " +
                "ELSE INSERT INTO dbo.DocContratoEmpleado (EmpleadoId, TipoContratoId, DepartamentoId, PuestoId, CentroCostoId, TipoJornadaId, " +
                "PeriodicidadPagoId, TipoRegimenId, RemuneracionDiaria, SalarioBaseCotizacion, SalarioDiarioIntegrado, ZonaSMG, DiasLaboradosSemana, FechaInicio, Activo) " +
                "VALUES (@Id, @TipoContrato, @Depto, @Puesto, @CentroCosto, @Jornada, @Periodicidad, " +
                "@Regimen, @Remuneracion, @SBC, @SDI, @Zona, @DiasSemana, @Inicio, 1)",
                AccesoDatos.Parametro("@Id", empleadoId),
                AccesoDatos.Parametro("@TipoContrato", c.TipoContratoId),
                AccesoDatos.ParametroEntero("@Depto", c.DepartamentoId),
                AccesoDatos.ParametroEntero("@Puesto", c.PuestoId),
                AccesoDatos.ParametroEntero("@CentroCosto", c.CentroCostoId),
                AccesoDatos.Parametro("@Periodicidad", c.PeriodicidadPagoId),
                AccesoDatos.Parametro("@Jornada", c.TipoJornadaId),
                AccesoDatos.Parametro("@Regimen", c.TipoRegimenId),
                AccesoDatos.ParametroDecimal("@Remuneracion", c.RemuneracionDiaria, 18, 4),
                AccesoDatos.ParametroDecimal("@SBC", c.TipoRegimenId == TipoRegimenSat.AsimiladoSociedadCivilId
                    ? c.SalarioBaseCotizacion : imss.SBC, 18, 4),
                AccesoDatos.ParametroDecimal("@SDI", c.TipoRegimenId == TipoRegimenSat.AsimiladoSociedadCivilId
                    ? c.SalarioDiarioIntegrado : imss.SalarioDiarioIntegrado, 18, 4),
                AccesoDatos.Parametro("@Zona", string.IsNullOrEmpty(c.ZonaSMG) ? "GENERAL" : c.ZonaSMG),
                AccesoDatos.ParametroEntero("@DiasSemana", c.DiasLaboradosSemana),
                AccesoDatos.Parametro("@Inicio", c.FechaInicio.Date));

        }

        private const string CerrarContratoVigenteSql =
            "UPDATE dbo.DocContratoEmpleado SET Activo = 0, " +
            "FechaFin = CASE WHEN FechaInicio > CAST(GETDATE() AS DATE) THEN FechaInicio ELSE CAST(GETDATE() AS DATE) END " +
            "WHERE EmpleadoId = @Id AND Activo = 1";

        private static void CerrarContratoVigente(SqlConnection cn, SqlTransaction tx, int empleadoId)
        {
            AccesoDatos.EjecutarComando(cn, tx,
                CerrarContratoVigenteSql,
                AccesoDatos.Parametro("@Id", empleadoId));
        }

        private const string DesactivarCuentaSql =
            "UPDATE dbo.CatEmpleadoBancoCuenta SET Activa = 0 WHERE EmpleadoId = @Id AND Activa = 1";

        private const string GuardarCuentaSql =
            "IF EXISTS (SELECT 1 FROM dbo.CatEmpleadoBancoCuenta WHERE EmpleadoId = @Id AND Activa = 1) " +
            "UPDATE dbo.CatEmpleadoBancoCuenta SET BancoId = @Banco, ClaveFormaPago = @FormaPago, CLABE = @CLABE WHERE EmpleadoId = @Id AND Activa = 1 " +
            "ELSE INSERT INTO dbo.CatEmpleadoBancoCuenta (EmpleadoId, BancoId, ClaveFormaPago, CLABE, Activa) " +
            "VALUES (@Id, @Banco, @FormaPago, @CLABE, 1)";

        private static void GuardarCuenta(SqlConnection cn, SqlTransaction tx, int empleadoId, CatEmpleadoBancoCuenta c)
        {
            if (c == null)
            {
                return;
            }
            if (string.IsNullOrWhiteSpace(c.CLABE))
            {
                AccesoDatos.EjecutarComando(cn, tx,
                    DesactivarCuentaSql,
                    AccesoDatos.Parametro("@Id", empleadoId));
                return;
            }

            AccesoDatos.EjecutarComando(cn, tx,
                GuardarCuentaSql,
                AccesoDatos.Parametro("@Id", empleadoId),
                AccesoDatos.ParametroEntero("@Banco", c.BancoId),
                AccesoDatos.Parametro("@FormaPago", string.IsNullOrWhiteSpace(c.ClaveFormaPago) ? null : c.ClaveFormaPago.Trim()),
                AccesoDatos.Parametro("@CLABE", c.CLABE));
        }

        private static void RegistrarHistorialSalario(SqlConnection cn, SqlTransaction tx, int empleadoId, CatEmpleadoDatosIMSS imss,
                                                      decimal factor, int? usuarioId, decimal? sdPrevio, decimal? sdiPrevio,
                                                      decimal? sbcPrevio, string motivo)
        {
            AccesoDatos.EjecutarComando(cn, tx,
                "INSERT INTO dbo.HistEmpleadoSalario (EmpleadoId, FechaEfectiva, SalarioDiario, SDI, SBC, FactorIntegracion, MotivoCambio) " +
                "VALUES (@Id, CAST(GETDATE() AS DATE), @SD, @SDI, @SBC, @Factor, @Motivo)",
                AccesoDatos.Parametro("@Id", empleadoId),
                AccesoDatos.ParametroDecimal("@SD", imss.SalarioDiario, 18, 4),
                AccesoDatos.ParametroDecimal("@SDI", imss.SalarioDiarioIntegrado, 18, 4),
                AccesoDatos.ParametroDecimal("@SBC", imss.SBC, 18, 4),
                AccesoDatos.ParametroDecimal("@Factor", factor, 10, 6),
                AccesoDatos.Parametro("@Motivo", motivo));

            RegistrarAuditoria(cn, tx, empleadoId, usuarioId, "SalarioDiario", sdPrevio, imss.SalarioDiario, motivo);
            RegistrarAuditoria(cn, tx, empleadoId, usuarioId, "SDI", sdiPrevio, imss.SalarioDiarioIntegrado, motivo);
            RegistrarAuditoria(cn, tx, empleadoId, usuarioId, "SBC", sbcPrevio, imss.SBC, motivo);
        }

        private static void RegistrarAuditoria(SqlConnection cn, SqlTransaction tx, int empleadoId, int? usuarioId,
                                               string campo, decimal? anterior, decimal nuevo, string motivo)
        {
            if (anterior.HasValue && anterior.Value == nuevo)
            {
                return;
            }

            AccesoDatos.EjecutarComando(cn, tx,
                "INSERT INTO dbo.LogAuditoriaSalario (EmpleadoId, UsuarioId, CampoModificado, ValorAnterior, ValorNuevo, MotivoCambio) " +
                "VALUES (@Id, @Usuario, @Campo, @Anterior, @Nuevo, @Motivo)",
                AccesoDatos.Parametro("@Id", empleadoId),
                AccesoDatos.ParametroEntero("@Usuario", usuarioId),
                AccesoDatos.Parametro("@Campo", campo),
                AccesoDatos.ParametroDecimal("@Anterior", anterior, 18, 4),
                AccesoDatos.ParametroDecimal("@Nuevo", nuevo, 18, 4),
                AccesoDatos.Parametro("@Motivo", motivo));
        }

        private const string ConsultaSituacion =
            "SELECT " +
            "(SELECT COALESCE(SUM(v.DiasDisponibles),0) FROM dbo.ProcVacacionesSaldo v " +
            " WHERE v.EmpleadoId=e.EmpleadoId AND v.Activo=1 AND (v.FechaExpiracion IS NULL OR v.FechaExpiracion>=@Hoy)) AS DiasVacaciones, " +
            "(SELECT COUNT(*) FROM dbo.ProcCreditoInfonavit i WHERE i.EmpleadoId=e.EmpleadoId AND i.Activo=1 AND i.Estatus='ACTIVO') AS Infonavit, " +
            "(SELECT COUNT(*) FROM dbo.ProcCreditoFonacot f WHERE f.EmpleadoId=e.EmpleadoId AND f.Activo=1) AS Fonacot, " +
            "(SELECT COUNT(*) FROM dbo.ProcPrestamo p WHERE p.EmpleadoId=e.EmpleadoId AND p.Estatus='ACTIVO') AS Prestamos, " +
            "(SELECT COALESCE(SUM(s.Saldo),0) FROM (" +
            "  SELECT COALESCE(i.SaldoPendiente,0) AS Saldo FROM dbo.ProcCreditoInfonavit i WHERE i.EmpleadoId=e.EmpleadoId AND i.Activo=1 AND i.Estatus='ACTIVO' " +
            "  UNION ALL SELECT f.SaldoActual FROM dbo.ProcCreditoFonacot f WHERE f.EmpleadoId=e.EmpleadoId AND f.Activo=1 " +
            "  UNION ALL SELECT p.SaldoRestante FROM dbo.ProcPrestamo p WHERE p.EmpleadoId=e.EmpleadoId AND p.Estatus='ACTIVO') s) AS SaldoCreditos, " +
            "inc.FechaFin AS IncapacidadHasta, inc.Tipo AS IncapacidadTipo, " +
            "(SELECT COUNT(*) FROM dbo.ProcIncapacidad x WHERE x.EmpleadoId=e.EmpleadoId AND YEAR(x.FechaInicio)=YEAR(@Hoy)) AS IncapacidadesAnio, " +
            "(SELECT COALESCE(SUM(x.DiasIncapacidad),0) FROM dbo.ProcIncapacidad x WHERE x.EmpleadoId=e.EmpleadoId AND YEAR(x.FechaInicio)=YEAR(@Hoy)) AS DiasIncapacidadAnio, " +
            "per.Descripcion AS Periodicidad, CAST(CASE WHEN rep.EmpresaPeriodicidadId IS NULL THEN 0 ELSE 1 END AS bit) AS Configurada, " +
            "rep.DiaDescanso, COALESCE(rep.CalculaSeptimoDia, CAST(0 AS bit)) AS CalculaSeptimoDia, COALESCE(rep.TrabajaDomingo, CAST(0 AS bit)) AS TrabajaDomingo " +
            "FROM dbo.CatEmpleado e " +
            "OUTER APPLY (SELECT TOP 1 c.PeriodicidadPagoId FROM dbo.DocContratoEmpleado c WHERE c.EmpleadoId=e.EmpleadoId AND c.Activo=1 " +
            "  ORDER BY c.FechaInicio DESC, c.EmpleadoContratoId DESC) con " +
            "LEFT JOIN dbo.CatSatPeriodicidadPago per ON per.PeriodicidadPagoId=con.PeriodicidadPagoId " +
            "LEFT JOIN dbo.RelEmpresaPeriodicidad rep ON rep.EmpresaId=e.EmpresaId AND rep.PeriodicidadPagoId=con.PeriodicidadPagoId AND rep.Activo=1 " +
            "OUTER APPLY (SELECT TOP 1 x.FechaFin, t.Descripcion AS Tipo FROM dbo.ProcIncapacidad x " +
            "  JOIN dbo.CatSatTipoIncapacidad t ON t.TipoIncapacidadId=x.TipoIncapacidadId " +
            "  WHERE x.EmpleadoId=e.EmpleadoId AND x.FechaInicio<=@Hoy AND x.FechaFin>=@Hoy ORDER BY x.FechaFin DESC) inc " +
            "WHERE e.EmpleadoId=@Empleado AND e.EmpresaId=@Empresa";

        /// <summary>Resumen de solo lectura del expediente: no actualiza saldos ni registra movimientos.</summary>
        public SituacionEmpleado ObtenerSituacion(int empresaId, int empleadoId, DateTime hoy)
        {
            DataTable t = AccesoDatos.Consultar(ConsultaSituacion,
                AccesoDatos.Parametro("@Empresa", empresaId),
                AccesoDatos.Parametro("@Empleado", empleadoId),
                AccesoDatos.Parametro("@Hoy", hoy.Date));
            if (t.Rows.Count == 0)
            {
                return null;
            }

            DataRow f = t.Rows[0];
            return new SituacionEmpleado
            {
                DiasVacacionesDisponibles = Fila.Obtener<decimal>(f, "DiasVacaciones"),
                CreditosInfonavit = Fila.Obtener<int>(f, "Infonavit"),
                CreditosFonacot = Fila.Obtener<int>(f, "Fonacot"),
                Prestamos = Fila.Obtener<int>(f, "Prestamos"),
                SaldoCreditos = Fila.Obtener<decimal>(f, "SaldoCreditos"),
                IncapacidadVigenteHasta = Fila.Obtener<DateTime?>(f, "IncapacidadHasta"),
                IncapacidadVigenteTipo = Fila.Obtener<string>(f, "IncapacidadTipo"),
                IncapacidadesAnio = Fila.Obtener<int>(f, "IncapacidadesAnio"),
                DiasIncapacidadAnio = Fila.Obtener<decimal>(f, "DiasIncapacidadAnio"),
                Periodicidad = Fila.Obtener<string>(f, "Periodicidad"),
                PeriodicidadConfigurada = Fila.Obtener<bool>(f, "Configurada"),
                DiaDescanso = Fila.Obtener<byte?>(f, "DiaDescanso"),
                CalculaSeptimoDia = Fila.Obtener<bool>(f, "CalculaSeptimoDia"),
                TrabajaDomingo = Fila.Obtener<bool>(f, "TrabajaDomingo")
            };
        }
    }
}
