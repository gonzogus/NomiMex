using NomiMex.Entidades.Procesos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace NomiMex.Datos
{
    /// <summary>
    /// Bajas con finiquito o liquidación: datos del trabajador a la fecha de baja y registro transaccional en
    /// dbo.DocEmpleadoBaja, dbo.DocFiniquito y dbo.DocFiniquitoDetalle con sus efectos (estatus, contrato e INFONAVIT).
    /// </summary>
    public class FiniquitoDAL
    {
        private const string ConsultaVacacionesPendientes =
            "SELECT ISNULL(SUM(DiasDisponibles), 0) FROM dbo.ProcVacacionesSaldo " +
            "WHERE EmpleadoId=@Emp AND Activo=1 AND FechaAniversario<=@Baja AND (FechaExpiracion IS NULL OR FechaExpiracion>=@Baja)";

        private const string ConsultaAguinaldoPagado =
            "SELECT ISNULL(SUM(a.DiasProporcionales), 0) FROM dbo.ProcAguinaldo a " +
            "JOIN dbo.CatEjercicioFiscal e ON e.EjercicioId=a.EjercicioId WHERE a.EmpleadoId=@Emp AND e.Anio=@Anio";

        private const string ConsultaEmpleadoActivo =
            "SELECT FechaIngreso FROM dbo.CatEmpleado WITH (UPDLOCK,HOLDLOCK) " +
            "WHERE EmpleadoId=@Emp AND EmpresaId=@Empresa AND Estatus='ACTIVO'";

        private const string ConsultaNominaPendiente =
            "SELECT TOP 1 p.PeriodoId FROM dbo.ProcPeriodoNomina p WITH (UPDLOCK,HOLDLOCK) " +
            "JOIN dbo.DocReciboNomina r WITH (HOLDLOCK) ON r.PeriodoId=p.PeriodoId AND r.EmpleadoId=@Emp " +
            "WHERE p.EmpresaId=@Empresa AND p.Estatus IN ('EN_CALCULO','CALCULADO','AUTORIZADO') AND r.Estatus<>'CANCELADO'";

        // Una nómina cerrada que cubre días posteriores a la baja pagó sueldo que ya no corresponde
        private const string ConsultaCerradoPosterior =
            "SELECT TOP 1 p.PeriodoId FROM dbo.ProcPeriodoNomina p WITH (HOLDLOCK) " +
            "JOIN dbo.DocReciboNomina r WITH (HOLDLOCK) ON r.PeriodoId=p.PeriodoId AND r.EmpleadoId=@Emp " +
            "WHERE p.EmpresaId=@Empresa AND p.Estatus IN ('CERRADO','TIMBRADO') AND r.Estatus<>'CANCELADO' AND p.FechaFin>@Baja";

        // Último día cubierto por nóminas ordinarias cerradas: los días posteriores son los únicos que el finiquito puede pagar como sueldo
        private const string ConsultaUltimoDiaPagado =
            "SELECT MAX(p.FechaFin) FROM dbo.ProcPeriodoNomina p WITH (HOLDLOCK) " +
            "JOIN dbo.DocReciboNomina r WITH (HOLDLOCK) ON r.PeriodoId=p.PeriodoId AND r.EmpleadoId=@Emp " +
            "JOIN dbo.CatSatPeriodicidadPago pp ON pp.PeriodicidadPagoId=p.PeriodicidadPagoId " +
            "WHERE p.EmpresaId=@Empresa AND p.Estatus IN ('CERRADO','TIMBRADO') AND r.Estatus<>'CANCELADO' AND pp.Clave<>N'99'";

        private const string CerrarContrato =
            "UPDATE dbo.DocContratoEmpleado SET Activo=0, FechaFin=CASE WHEN FechaInicio>@Baja THEN FechaInicio ELSE @Baja END " +
            "WHERE EmpleadoId=@Emp AND Activo=1";

        // El aviso de retención INFONAVIT termina el día de la baja; si aún no iniciaba, queda sin vigencia
        private const string SuspenderInfonavit =
            "UPDATE dbo.ProcCreditoInfonavit SET Estatus='SUSPENDIDO', " +
            "FechaFin=CASE WHEN @Baja>=FechaInicio THEN @Baja ELSE FechaInicio END, " +
            "Activo=CASE WHEN @Baja>=FechaInicio THEN 1 ELSE 0 END " +
            "WHERE EmpleadoId=@Emp AND Activo=1 AND Estatus='ACTIVO' AND (FechaFin IS NULL OR FechaFin>@Baja)";

        private const string Auditar =
            "INSERT INTO dbo.LogSistema (Nivel,Modulo,Mensaje,DetalleTecnico,IdUsuario) VALUES ('INFO',N'FINIQUITOS',@Mensaje,@Detalle,@Usuario)";

        private const string ConsultaHistorial =
            "SELECT f.FiniquitoId, f.BajaId, f.EmpleadoId, e.NumeroEmpleado, " +
            "LTRIM(RTRIM(e.Nombres + N' ' + e.ApellidoPaterno + ISNULL(N' ' + e.ApellidoMaterno, N''))) AS NombreCompleto, " +
            "b.FechaBaja, b.TipoBaja, b.Observaciones, f.FechaCalculo, f.TotalBruto, f.ISRFiniquito, f.TotalNeto, f.Estatus " +
            "FROM dbo.DocFiniquito f JOIN dbo.DocEmpleadoBaja b ON b.BajaId=f.BajaId " +
            "JOIN dbo.CatEmpleado e ON e.EmpleadoId=f.EmpleadoId AND e.EmpresaId=@Empresa " +
            "WHERE (@Emp IS NULL OR f.EmpleadoId=@Emp) ORDER BY b.FechaBaja DESC, f.FiniquitoId DESC";

        /// <summary>Último día cubierto por una nómina ordinaria cerrada del trabajador; null si no tiene.</summary>
        public DateTime? ObtenerUltimoDiaPagado(int empresaId, int empleadoId)
        {
            object r = AccesoDatos.Escalar(ConsultaUltimoDiaPagado,
                AccesoDatos.Parametro("@Emp", empleadoId), AccesoDatos.Parametro("@Empresa", empresaId));
            return r == null ? (DateTime?)null : Convert.ToDateTime(r).Date;
        }

        /// <summary>Días naturales entre el último día pagado (o el ingreso) y la baja que aún no se pagan en nómina.</summary>
        public static int DiasSinPagar(DateTime ingreso, DateTime baja, DateTime? ultimoDiaPagado)
        {
            DateTime desde = ultimoDiaPagado.HasValue && ultimoDiaPagado.Value.Date >= ingreso.Date
                ? ultimoDiaPagado.Value.Date.AddDays(1) : ingreso.Date;
            return Math.Max((baja.Date - desde).Days + 1, 0);
        }

        /// <summary>Saldo de vacaciones de aniversarios cumplidos a la baja, días de vacaciones del año en curso y aguinaldo ya pagado.</summary>
        public DatosFiniquitoEmpleado ObtenerDatos(int empleadoId, DateTime fechaBaja, int aniosCumplidos)
        {
            AccesoDatos.EjecutarSP("dbo.sp_ActualizarSaldosVacacionesAniversario", AccesoDatos.Parametro("@EmpleadoId", empleadoId));
            return new DatosFiniquitoEmpleado
            {
                DiasVacacionesPendientes = Convert.ToDecimal(AccesoDatos.Escalar(ConsultaVacacionesPendientes,
                    AccesoDatos.Parametro("@Emp", empleadoId), AccesoDatos.Parametro("@Baja", fechaBaja.Date))),
                DiasVacacionesAnioEnCurso = Convert.ToDecimal(AccesoDatos.Escalar("SELECT dbo.fn_DiasVacaciones(@Anios)",
                    AccesoDatos.Parametro("@Anios", aniosCumplidos + 1))),
                DiasAguinaldoPagadosAnio = Convert.ToDecimal(AccesoDatos.Escalar(ConsultaAguinaldoPagado,
                    AccesoDatos.Parametro("@Emp", empleadoId), AccesoDatos.Parametro("@Anio", fechaBaja.Year)))
            };
        }

        /// <summary>
        /// Registra la baja y su finiquito en una transacción: valida que el trabajador siga activo, sin nóminas pendientes de
        /// cierre ni periodos cerrados posteriores a la baja; marca la baja, cierra el contrato y la retención INFONAVIT y audita.
        /// </summary>
        public int Registrar(int empresaId, ResultadoCalculoFiniquito f, string observaciones, int? usuarioId)
        {
            return AccesoDatos.EjecutarEnTransaccion(delegate (SqlConnection cn, SqlTransaction tx)
            {
                SqlParameter[] clave() => new[]
                {
                    AccesoDatos.Parametro("@Emp", f.EmpleadoId), AccesoDatos.Parametro("@Empresa", empresaId),
                    AccesoDatos.Parametro("@Baja", f.FechaBaja.Date)
                };
                object ingreso = AccesoDatos.Escalar(cn, tx, ConsultaEmpleadoActivo, clave());
                if (ingreso == null)
                    throw new ExcepcionDatos("El trabajador ya no está activo o no pertenece a la empresa seleccionada.", 0, true, null);
                if (Convert.ToDateTime(ingreso).Date != f.FechaIngreso.Date)
                    throw new ExcepcionDatos("La fecha de ingreso del trabajador cambió. Vuelva a calcular el finiquito.", 0, true, null);
                if (AccesoDatos.Escalar(cn, tx, ConsultaNominaPendiente, clave()) != null)
                    throw new ExcepcionDatos("El trabajador tiene una nómina calculada o autorizada pendiente de cierre. Ciérrela o revierta el cálculo antes de darlo de baja.", 0, true, null);
                if (AccesoDatos.Escalar(cn, tx, ConsultaCerradoPosterior, clave()) != null)
                    throw new ExcepcionDatos("Hay una nómina cerrada del trabajador que cubre días posteriores a la baja. Revise la fecha de baja.", 0, true, null);
                object pagado = AccesoDatos.Escalar(cn, tx, ConsultaUltimoDiaPagado, clave());
                int sinPagar = DiasSinPagar(f.FechaIngreso, f.FechaBaja, pagado == null ? (DateTime?)null : Convert.ToDateTime(pagado));
                if (f.DiasSueldoPendiente > sinPagar)
                    throw new ExcepcionDatos("Los días de sueldo pendiente (" + f.DiasSueldoPendiente.ToString("0.##") +
                        ") exceden los días que las nóminas cerradas aún no pagan (" + sinPagar + "). Vuelva a calcular el finiquito.", 0, true, null);

                int bajaId = Convert.ToInt32(AccesoDatos.Escalar(cn, tx,
                    "INSERT INTO dbo.DocEmpleadoBaja (EmpleadoId, FechaBaja, TipoBaja, Observaciones) " +
                    "OUTPUT INSERTED.BajaId VALUES (@Emp, @Baja, @Tipo, @Obs)",
                    AccesoDatos.Parametro("@Emp", f.EmpleadoId), AccesoDatos.Parametro("@Baja", f.FechaBaja.Date),
                    AccesoDatos.Parametro("@Tipo", f.TipoBaja), AccesoDatos.Parametro("@Obs", observaciones)));

                int finiquitoId = Convert.ToInt32(AccesoDatos.Escalar(cn, tx,
                    "INSERT INTO dbo.DocFiniquito (BajaId, EmpleadoId, TotalBruto, ISRFiniquito, TotalNeto, Estatus) " +
                    "OUTPUT INSERTED.FiniquitoId VALUES (@Baja, @Emp, @Bruto, @Isr, @Neto, 'CALCULADO')",
                    AccesoDatos.Parametro("@Baja", bajaId), AccesoDatos.Parametro("@Emp", f.EmpleadoId),
                    AccesoDatos.ParametroDecimal("@Bruto", f.TotalBruto, 18, 4),
                    AccesoDatos.ParametroDecimal("@Isr", f.IsrTotal, 18, 4),
                    AccesoDatos.ParametroDecimal("@Neto", f.TotalNeto, 18, 4)));

                foreach (FiniquitoDetalleItem d in f.Detalle)
                    AccesoDatos.EjecutarComando(cn, tx,
                        "INSERT INTO dbo.DocFiniquitoDetalle (FiniquitoId, Concepto, DiasBase, SalarioBase, ImporteBruto, ImporteExento, ImporteGravado) " +
                        "VALUES (@Fin, @Concepto, @Dias, @Salario, @Bruto, @Exento, @Gravado)",
                        AccesoDatos.Parametro("@Fin", finiquitoId), AccesoDatos.Parametro("@Concepto", d.Concepto),
                        AccesoDatos.ParametroDecimal("@Dias", d.DiasBase, 10, 4),
                        AccesoDatos.ParametroDecimal("@Salario", d.SalarioBase, 18, 4),
                        AccesoDatos.ParametroDecimal("@Bruto", d.ImporteBruto, 18, 4),
                        AccesoDatos.ParametroDecimal("@Exento", d.ImporteExento, 18, 4),
                        AccesoDatos.ParametroDecimal("@Gravado", d.ImporteGravado, 18, 4));

                AccesoDatos.EjecutarComando(cn, tx,
                    "UPDATE dbo.CatEmpleado SET Estatus='BAJA', FechaModificacion=GETDATE() WHERE EmpleadoId=@Emp AND EmpresaId=@Empresa", clave());
                AccesoDatos.EjecutarComando(cn, tx, CerrarContrato, clave());
                int infonavit = AccesoDatos.EjecutarComando(cn, tx, SuspenderInfonavit, clave());

                AccesoDatos.EjecutarComando(cn, tx, Auditar,
                    AccesoDatos.Parametro("@Mensaje", "Baja " + f.TipoBaja + " del empleado #" + f.EmpleadoId + " al " +
                        f.FechaBaja.ToString("yyyy-MM-dd") + " con finiquito #" + finiquitoId +
                        (infonavit > 0 ? "; retención INFONAVIT suspendida" : "")),
                    AccesoDatos.Parametro("@Detalle", "Bruto " + f.TotalBruto.ToString("0.00") + ", ISR " + f.IsrTotal.ToString("0.00") +
                        ", neto " + f.TotalNeto.ToString("0.00")),
                    AccesoDatos.ParametroEntero("@Usuario", usuarioId));
                return finiquitoId;
            });
        }

        public List<FiniquitoListado> Listar(int empresaId, int? empleadoId)
        {
            DataTable t = AccesoDatos.Consultar(ConsultaHistorial,
                AccesoDatos.Parametro("@Empresa", empresaId), AccesoDatos.ParametroEntero("@Emp", empleadoId));
            var lista = new List<FiniquitoListado>();
            foreach (DataRow r in t.Rows)
                lista.Add(new FiniquitoListado
                {
                    FiniquitoId = Fila.Obtener<int>(r, "FiniquitoId"),
                    BajaId = Fila.Obtener<int>(r, "BajaId"),
                    EmpleadoId = Fila.Obtener<int>(r, "EmpleadoId"),
                    NumeroEmpleado = Fila.Obtener<string>(r, "NumeroEmpleado"),
                    NombreCompleto = Fila.Obtener<string>(r, "NombreCompleto"),
                    FechaBaja = Fila.Obtener<DateTime>(r, "FechaBaja"),
                    TipoBaja = Fila.Obtener<string>(r, "TipoBaja"),
                    Observaciones = Fila.Obtener<string>(r, "Observaciones"),
                    FechaCalculo = Fila.Obtener<DateTime>(r, "FechaCalculo"),
                    TotalBruto = Fila.Obtener<decimal>(r, "TotalBruto"),
                    ISRFiniquito = Fila.Obtener<decimal>(r, "ISRFiniquito"),
                    TotalNeto = Fila.Obtener<decimal>(r, "TotalNeto"),
                    Estatus = Fila.Obtener<string>(r, "Estatus")
                });
            return lista;
        }

        public List<FiniquitoDetalleItem> ListarDetalle(int empresaId, int finiquitoId)
        {
            DataTable t = AccesoDatos.Consultar(
                "SELECT d.Concepto, d.DiasBase, d.SalarioBase, d.ImporteBruto, d.ImporteExento, d.ImporteGravado " +
                "FROM dbo.DocFiniquitoDetalle d JOIN dbo.DocFiniquito f ON f.FiniquitoId=d.FiniquitoId " +
                "JOIN dbo.CatEmpleado e ON e.EmpleadoId=f.EmpleadoId AND e.EmpresaId=@Empresa " +
                "WHERE d.FiniquitoId=@Fin ORDER BY d.DetalleFinId",
                AccesoDatos.Parametro("@Empresa", empresaId), AccesoDatos.Parametro("@Fin", finiquitoId));
            var lista = new List<FiniquitoDetalleItem>();
            foreach (DataRow r in t.Rows)
                lista.Add(new FiniquitoDetalleItem
                {
                    Concepto = Fila.Obtener<string>(r, "Concepto"),
                    DiasBase = Fila.Obtener<decimal?>(r, "DiasBase"),
                    SalarioBase = Fila.Obtener<decimal?>(r, "SalarioBase"),
                    ImporteBruto = Fila.Obtener<decimal>(r, "ImporteBruto"),
                    ImporteExento = Fila.Obtener<decimal>(r, "ImporteExento"),
                    ImporteGravado = Fila.Obtener<decimal>(r, "ImporteGravado")
                });
            return lista;
        }

        /// <summary>Avanza el estatus del finiquito: CALCULADO a REVISADO y REVISADO a PAGADO; queda auditado.</summary>
        public void CambiarEstatus(int empresaId, int finiquitoId, string nuevo, int? usuarioId)
        {
            AccesoDatos.EjecutarEnTransaccion(delegate (SqlConnection cn, SqlTransaction tx)
            {
                int filas = AccesoDatos.EjecutarComando(cn, tx,
                    "UPDATE f SET Estatus=@Nuevo FROM dbo.DocFiniquito f JOIN dbo.CatEmpleado e ON e.EmpleadoId=f.EmpleadoId AND e.EmpresaId=@Empresa " +
                    "WHERE f.FiniquitoId=@Fin AND ((@Nuevo='REVISADO' AND f.Estatus='CALCULADO') OR (@Nuevo='PAGADO' AND f.Estatus='REVISADO'))",
                    AccesoDatos.Parametro("@Nuevo", nuevo), AccesoDatos.Parametro("@Empresa", empresaId), AccesoDatos.Parametro("@Fin", finiquitoId));
                if (filas == 0)
                    throw new ExcepcionDatos("El finiquito no existe o su estatus no permite el cambio (Calculado → Revisado → Pagado).", 0, true, null);
                AccesoDatos.EjecutarComando(cn, tx, Auditar,
                    AccesoDatos.Parametro("@Mensaje", "Finiquito #" + finiquitoId + " cambia a " + nuevo),
                    AccesoDatos.Parametro("@Detalle", null), AccesoDatos.ParametroEntero("@Usuario", usuarioId));
            });
        }
    }
}
