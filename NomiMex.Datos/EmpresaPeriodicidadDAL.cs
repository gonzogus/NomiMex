using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using NomiMex.Entidades.Vistas;

namespace NomiMex.Datos
{
    /// <summary>Periodicidades de pago habilitadas por empresa (dbo.RelEmpresaPeriodicidad).</summary>
    public class EmpresaPeriodicidadDAL
    {
        private const string ConsultaPeriodicidades = @"
                SELECT rep.EmpresaPeriodicidadId, rep.EmpresaId, rep.PeriodicidadPagoId,
                       sp.Clave AS PeriodicidadClave, sp.Descripcion AS PeriodicidadDescripcion, rp.DiasBase,
                       rep.Descripcion, rep.CalculaSeptimoDia, rep.DiaInicio, rep.DiaFin, rep.DiaPago,
                       rep.DiaDescanso, rep.TrabajaDomingo, rep.PorcentajePrimaDominical, rep.Activo
                FROM dbo.RelEmpresaPeriodicidad rep
                INNER JOIN dbo.CatSatPeriodicidadPago sp ON sp.PeriodicidadPagoId = rep.PeriodicidadPagoId
                LEFT JOIN dbo.CatReglaPeriodicidadPago rp ON rp.PeriodicidadPagoId = rep.PeriodicidadPagoId
                WHERE rep.EmpresaId = @EmpresaId AND (@SoloActivas = 0 OR rep.Activo = 1)
                ORDER BY sp.Clave;";

        // Una periodicidad inactiva no puede usarse para procesar periodos abiertos.
        private const string DesactivarRetiradas = @"
                DECLARE @Conservar TABLE (PeriodicidadPagoId INT PRIMARY KEY);
                INSERT INTO @Conservar (PeriodicidadPagoId)
                SELECT DISTINCT TRY_CAST(value AS INT) FROM STRING_SPLIT(@Ids, N',') WHERE TRY_CAST(value AS INT) IS NOT NULL;

                IF EXISTS (
                    SELECT 1 FROM dbo.RelEmpresaPeriodicidad r
                    WHERE r.EmpresaId = @EmpresaId AND r.Activo = 1
                      AND r.PeriodicidadPagoId NOT IN (SELECT PeriodicidadPagoId FROM @Conservar)
                      AND (
                          EXISTS (SELECT 1 FROM dbo.CatEmpleado e
                                  INNER JOIN dbo.DocContratoEmpleado c ON c.EmpleadoId = e.EmpleadoId AND c.Activo = 1
                                  WHERE e.EmpresaId = r.EmpresaId AND e.Estatus <> 'BAJA' AND c.PeriodicidadPagoId = r.PeriodicidadPagoId)
                          OR EXISTS (SELECT 1 FROM dbo.ProcPeriodoNomina p
                                     WHERE p.EmpresaId = r.EmpresaId AND p.PeriodicidadPagoId = r.PeriodicidadPagoId
                                       AND p.Estatus NOT IN ('CERRADO', 'TIMBRADO', 'CANCELADO'))
                      ))
                    THROW 51030, 'No se puede retirar una periodicidad que usan empleados con contrato vigente o periodos sin cerrar.', 1;

                UPDATE dbo.RelEmpresaPeriodicidad
                   SET Activo = 0, FechaModificacion = GETDATE()
                 WHERE EmpresaId = @EmpresaId AND Activo = 1
                   AND PeriodicidadPagoId NOT IN (SELECT PeriodicidadPagoId FROM @Conservar);";

        private const string Upsert = @"
                IF EXISTS (SELECT 1 FROM dbo.RelEmpresaPeriodicidad WHERE EmpresaId = @EmpresaId AND PeriodicidadPagoId = @PeriodicidadPagoId)
                    UPDATE dbo.RelEmpresaPeriodicidad SET
                        Descripcion = @Descripcion, CalculaSeptimoDia = @CalculaSeptimoDia,
                        DiaInicio = @DiaInicio, DiaFin = @DiaFin, DiaPago = @DiaPago, DiaDescanso = @DiaDescanso,
                        TrabajaDomingo = @TrabajaDomingo, PorcentajePrimaDominical = @PorcentajePrimaDominical,
                        Activo = 1, FechaModificacion = GETDATE()
                    WHERE EmpresaId = @EmpresaId AND PeriodicidadPagoId = @PeriodicidadPagoId;
                ELSE
                    INSERT INTO dbo.RelEmpresaPeriodicidad (
                        EmpresaId, PeriodicidadPagoId, Descripcion, CalculaSeptimoDia,
                        DiaInicio, DiaFin, DiaPago, DiaDescanso, TrabajaDomingo, PorcentajePrimaDominical, Activo)
                    VALUES (
                        @EmpresaId, @PeriodicidadPagoId, @Descripcion, @CalculaSeptimoDia,
                        @DiaInicio, @DiaFin, @DiaPago, @DiaDescanso, @TrabajaDomingo, @PorcentajePrimaDominical, 1);";

        public List<EmpresaPeriodicidad> ListarPorEmpresa(int empresaId)
        {
            return ListarPorEmpresa(empresaId, true);
        }

        public List<EmpresaPeriodicidad> ListarPorEmpresa(int empresaId, bool soloActivas)
        {
            DataTable tabla = AccesoDatos.Consultar(ConsultaPeriodicidades,
                AccesoDatos.Parametro("@EmpresaId", empresaId),
                new SqlParameter("@SoloActivas", SqlDbType.Bit) { Value = soloActivas });
            var lista = new List<EmpresaPeriodicidad>();
            foreach (DataRow fila in tabla.Rows)
            {
                lista.Add(new EmpresaPeriodicidad
                {
                    EmpresaPeriodicidadId = Fila.Obtener<int>(fila, "EmpresaPeriodicidadId"),
                    EmpresaId = Fila.Obtener<int>(fila, "EmpresaId"),
                    PeriodicidadPagoId = Fila.Obtener<int>(fila, "PeriodicidadPagoId"),
                    PeriodicidadClave = Fila.Obtener<string>(fila, "PeriodicidadClave"),
                    PeriodicidadDescripcion = Fila.Obtener<string>(fila, "PeriodicidadDescripcion"),
                    DiasBase = Fila.Obtener<decimal>(fila, "DiasBase"),
                    Descripcion = Fila.Obtener<string>(fila, "Descripcion"),
                    CalculaSeptimoDia = Fila.Obtener<bool>(fila, "CalculaSeptimoDia"),
                    DiaInicio = Fila.Obtener<byte?>(fila, "DiaInicio"),
                    DiaFin = Fila.Obtener<byte?>(fila, "DiaFin"),
                    DiaPago = Fila.Obtener<byte?>(fila, "DiaPago"),
                    DiaDescanso = Fila.Obtener<byte?>(fila, "DiaDescanso"),
                    TrabajaDomingo = Fila.Obtener<bool>(fila, "TrabajaDomingo"),
                    PorcentajePrimaDominical = Fila.Obtener<decimal>(fila, "PorcentajePrimaDominical"),
                    Activo = Fila.Obtener<bool>(fila, "Activo")
                });
            }
            return lista;
        }

        /// <summary>Activa o actualiza las periodicidades recibidas y desactiva las retiradas dentro de la transacción indicada.</summary>
        internal void Sincronizar(int empresaId, List<EmpresaPeriodicidad> periodicidades, SqlConnection cn, SqlTransaction tx)
        {
            if (periodicidades == null) throw new ArgumentNullException(nameof(periodicidades));

            var ids = new List<string>();
            foreach (EmpresaPeriodicidad p in periodicidades)
            {
                ids.Add(p.PeriodicidadPagoId.ToString(CultureInfo.InvariantCulture));
            }

            AccesoDatos.EjecutarComando(cn, tx, DesactivarRetiradas,
                AccesoDatos.Parametro("@EmpresaId", empresaId),
                new SqlParameter("@Ids", SqlDbType.NVarChar, -1) { Value = string.Join(",", ids) });

            foreach (EmpresaPeriodicidad p in periodicidades)
            {
                AccesoDatos.EjecutarComando(cn, tx, Upsert,
                    AccesoDatos.Parametro("@EmpresaId", empresaId),
                    AccesoDatos.Parametro("@PeriodicidadPagoId", p.PeriodicidadPagoId),
                    new SqlParameter("@Descripcion", SqlDbType.NVarChar, 100)
                    {
                        Value = string.IsNullOrWhiteSpace(p.Descripcion) ? (object)DBNull.Value : p.Descripcion.Trim()
                    },
                    new SqlParameter("@CalculaSeptimoDia", SqlDbType.Bit) { Value = p.CalculaSeptimoDia },
                    new SqlParameter("@DiaInicio", SqlDbType.TinyInt) { Value = (object)p.DiaInicio ?? DBNull.Value },
                    new SqlParameter("@DiaFin", SqlDbType.TinyInt) { Value = (object)p.DiaFin ?? DBNull.Value },
                    new SqlParameter("@DiaPago", SqlDbType.TinyInt) { Value = (object)p.DiaPago ?? DBNull.Value },
                    new SqlParameter("@DiaDescanso", SqlDbType.TinyInt) { Value = (object)p.DiaDescanso ?? DBNull.Value },
                    new SqlParameter("@TrabajaDomingo", SqlDbType.Bit) { Value = p.TrabajaDomingo },
                    new SqlParameter("@PorcentajePrimaDominical", SqlDbType.Decimal) { Precision = 5, Scale = 2, Value = p.PorcentajePrimaDominical });
            }
        }
    }
}
