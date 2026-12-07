using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using NomiMex.Entidades.Catalogos;
using NomiMex.Entidades.Vistas;

namespace NomiMex.Datos
{
    /// <summary>Acceso a datos de empresas (dbo.CatEmpresa) y de sus certificados de sello digital (dbo.HistEmpresaCSD).</summary>
    public class EmpresaDAL
    {
        private readonly EmpresaPeriodicidadDAL _periodicidadDal = new EmpresaPeriodicidadDAL();

        private const string ConsultaEmpresas = @"
                SELECT 
                    e.EmpresaId, e.RazonSocial, e.NombreComercial, e.RFC, e.CURP,
                    e.RegistroPatronal, e.RegimenFiscalId, rf.Clave AS ClaveRegimenFiscal, rf.Descripcion AS DescripcionRegimenFiscal,
                    e.CodigoPostal, e.LugarExpedicion, e.ClaveEntidadFederativa, e.ClavePais, est.Descripcion AS DescripcionEstado,
                    e.Calle, e.NumeroExterior, e.NumeroInterior, e.Colonia, e.Municipio,
                    e.Telefono, e.Email, e.RiesgoPuestoId, rp.Clave AS ClaveRiesgoPuesto, rp.Descripcion AS DescripcionRiesgoPuesto,
                    e.PrimaRiesgoTrabajoPct, e.Activa, e.FechaAlta AS FechaRegistro,
                    csd.NoCertificado AS NoCertificadoCSD, csd.VigenciaDesde AS VigenciaDesdeCSD, csd.VigenciaHasta AS VigenciaHastaCSD
                FROM dbo.CatEmpresa e
                LEFT JOIN dbo.CatSatRegimenFiscal rf ON rf.RegimenFiscalId = e.RegimenFiscalId
                LEFT JOIN dbo.CatSatEstado est ON est.Clave = e.ClaveEntidadFederativa AND est.ClavePais = e.ClavePais
                LEFT JOIN dbo.CatSatRiesgoPuesto rp ON rp.RiesgoPuestoId = e.RiesgoPuestoId
                OUTER APPLY (
                    SELECT TOP 1 NoCertificado, VigenciaDesde, VigenciaHasta
                    FROM dbo.HistEmpresaCSD h
                    WHERE h.EmpresaId = e.EmpresaId AND h.Activo = 1
                    ORDER BY h.VigenciaHasta DESC
                ) csd
                WHERE (@SoloActivas = 0 OR e.Activa = 1)
                ORDER BY e.RazonSocial;";

        private const string InsertarEmpresa = @"
                INSERT INTO dbo.CatEmpresa (
                    RazonSocial, NombreComercial, RFC, CURP, RegistroPatronal,
                    RegimenFiscalId, CodigoPostal, LugarExpedicion, ClaveEntidadFederativa, ClavePais,
                    Calle, NumeroExterior, NumeroInterior, Colonia, Municipio,
                    Telefono, Email, RiesgoPuestoId, PrimaRiesgoTrabajoPct, Logo, Activa
                )
                VALUES (
                    @RazonSocial, @NombreComercial, @RFC, @CURP, @RegistroPatronal,
                    @RegimenFiscalId, @CodigoPostal, @LugarExpedicion, @ClaveEntidadFederativa, @ClavePais,
                    @Calle, @NumeroExterior, @NumeroInterior, @Colonia, @Municipio,
                    @Telefono, @Email, @RiesgoPuestoId, @PrimaRiesgoTrabajoPct, @Logo, @Activa
                );
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

        // Política empresarial base de ley (LFT) para que el motor de fórmulas tenga una vigencia desde el alta.
        private const string InsertarPoliticaBase = @"
                IF NOT EXISTS (SELECT 1 FROM dbo.CatPoliticaEmpresarial WHERE EmpresaId = @EmpresaId AND Activa = 1)
                BEGIN
                    INSERT INTO dbo.CatPoliticaEmpresarial (
                        EmpresaId, DiasAguinaldo, PorcentajePrimaVacacional,
                        FactorHoraExtraDoble, FactorHoraExtraTriple, LimiteHorasExtraSinGravar,
                        PorcentajePrimaDominical, Activa, FechaInicioVigencia
                    )
                    VALUES (
                        @EmpresaId, 15.00, 25.00,
                        2.00, 3.00, 9.00,
                        25.00, 1, DATEFROMPARTS(YEAR(GETDATE()), 1, 1)
                    );
                END";

        private const string ActualizarEmpresa = @"
                UPDATE dbo.CatEmpresa SET
                    RazonSocial = @RazonSocial,
                    NombreComercial = @NombreComercial,
                    RFC = @RFC,
                    CURP = @CURP,
                    RegistroPatronal = @RegistroPatronal,
                    RegimenFiscalId = @RegimenFiscalId,
                    CodigoPostal = @CodigoPostal,
                    LugarExpedicion = @LugarExpedicion,
                    ClaveEntidadFederativa = @ClaveEntidadFederativa,
                    ClavePais = @ClavePais,
                    Calle = @Calle,
                    NumeroExterior = @NumeroExterior,
                    NumeroInterior = @NumeroInterior,
                    Colonia = @Colonia,
                    Municipio = @Municipio,
                    Telefono = @Telefono,
                    Email = @Email,
                    RiesgoPuestoId = @RiesgoPuestoId,
                    PrimaRiesgoTrabajoPct = @PrimaRiesgoTrabajoPct,
                    Activa = @Activa,
                    Logo = CASE WHEN @LogoModificado = 1 THEN @Logo ELSE Logo END
                WHERE EmpresaId = @EmpresaId;";

        // El certificado anterior se conserva en el historial con su fecha y motivo de baja.
        private const string ReemplazarCsd = @"
                UPDATE dbo.HistEmpresaCSD
                   SET Activo = 0, FechaBaja = GETDATE(), MotivoBaja = N'Reemplazado por el certificado ' + @NoCertificado
                 WHERE EmpresaId = @EmpresaId AND Activo = 1;

                INSERT INTO dbo.HistEmpresaCSD (
                    EmpresaId, NoCertificado, VigenciaDesde, VigenciaHasta,
                    CertificadoCSD, LlaveCSD, PasswordCSD_Encrypted, PasswordCSD_IV, Activo
                )
                VALUES (
                    @EmpresaId, @NoCertificado, @VigenciaDesde, @VigenciaHasta,
                    @ArchivoCer, @ArchivoKey, @PasswordCSD_Encrypted, @PasswordCSD_IV, 1
                );";

        public List<CatEmpresa> Listar(bool soloActivas = false)
        {
            DataTable tabla = AccesoDatos.Consultar(ConsultaEmpresas,
                new SqlParameter("@SoloActivas", SqlDbType.Bit) { Value = soloActivas });
            var lista = new List<CatEmpresa>();
            foreach (DataRow fila in tabla.Rows)
            {
                lista.Add(MapearEmpresa(fila));
            }
            return lista;
        }

        public byte[] ObtenerLogo(int empresaId)
        {
            return AccesoDatos.Escalar("SELECT Logo FROM dbo.CatEmpresa WHERE EmpresaId = @EmpresaId;",
                AccesoDatos.Parametro("@EmpresaId", empresaId)) as byte[];
        }

        public bool ExisteRfc(string rfc, int excluirEmpresaId = 0)
        {
            object total = AccesoDatos.Escalar(
                "SELECT COUNT(1) FROM dbo.CatEmpresa WHERE RFC = @RFC AND EmpresaId <> @ExcluirId;",
                new SqlParameter("@RFC", SqlDbType.NVarChar, 13) { Value = rfc.Trim().ToUpperInvariant() },
                AccesoDatos.Parametro("@ExcluirId", excluirEmpresaId));
            return Convert.ToInt32(total) > 0;
        }

        public string ObtenerEstadoPorCodigoPostal(string codigoPostal)
        {
            object estado = AccesoDatos.Escalar("SELECT TOP 1 ClaveEstado FROM dbo.CatSatCodigoPostal WHERE Clave = @CP;",
                new SqlParameter("@CP", SqlDbType.NVarChar, 5) { Value = codigoPostal.Trim() });
            return estado == null ? null : estado.ToString();
        }

        /// <summary>
        /// Da de alta o actualiza la empresa, reemplaza su CSD si <paramref name="guardarCsd"/> y sincroniza sus periodicidades,
        /// todo en una sola transacción. Devuelve el Id de la empresa.
        /// </summary>
        public int Guardar(CatEmpresa e, bool guardarCsd, byte[] passwordCifrado, byte[] passwordIv)
        {
            if (e == null) throw new ArgumentNullException(nameof(e));
            return AccesoDatos.EjecutarEnTransaccion(delegate (SqlConnection cn, SqlTransaction tx)
            {
                int empresaId;
                if (e.EmpresaId == 0)
                {
                    empresaId = Convert.ToInt32(AccesoDatos.Escalar(cn, tx, InsertarEmpresa, ParametrosEmpresa(e, true)));
                    AccesoDatos.EjecutarComando(cn, tx, InsertarPoliticaBase, AccesoDatos.Parametro("@EmpresaId", empresaId));
                    e.EmpresaId = empresaId;
                }
                else
                {
                    empresaId = e.EmpresaId;
                    var parametros = new List<SqlParameter>(ParametrosEmpresa(e, true))
                    {
                        AccesoDatos.Parametro("@EmpresaId", empresaId),
                        new SqlParameter("@LogoModificado", SqlDbType.Bit) { Value = e.LogoModificado }
                    };
                    AccesoDatos.EjecutarComando(cn, tx, ActualizarEmpresa, parametros.ToArray());
                }

                if (guardarCsd)
                {
                    Reemplazar(cn, tx, empresaId, e.NoCertificadoCSD, e.VigenciaDesdeCSD.Value, e.VigenciaHastaCSD.Value,
                        e.ArchivoCer, e.ArchivoKey, passwordCifrado, passwordIv);
                }

                _periodicidadDal.Sincronizar(empresaId, e.Periodicidades, cn, tx);
                return empresaId;
            });
        }

        /// <summary>Registra el par .cer/.key como certificado activo de la empresa; el anterior queda en el historial.</summary>
        public void RegistrarCertificado(int empresaId, string noCertificado, DateTime vigenciaDesde, DateTime vigenciaHasta,
            byte[] cerBytes, byte[] keyBytes, byte[] passwordCifrado, byte[] passwordIv)
        {
            AccesoDatos.EjecutarEnTransaccion((cn, tx) => Reemplazar(cn, tx, empresaId, noCertificado, vigenciaDesde, vigenciaHasta,
                cerBytes, keyBytes, passwordCifrado, passwordIv));
        }

        /// <summary>Certificados activos de la empresa, sin contenido binario ni contraseña.</summary>
        public List<EmpresaCertificado> ListarCertificadosActivos(int empresaId)
        {
            DataTable tabla = AccesoDatos.Consultar(@"
                SELECT CSDId, EmpresaId, NoCertificado, VigenciaDesde, VigenciaHasta, Activo
                  FROM dbo.HistEmpresaCSD
                 WHERE EmpresaId = @EmpresaId AND Activo = 1
                 ORDER BY VigenciaHasta DESC;",
                AccesoDatos.Parametro("@EmpresaId", empresaId));
            var lista = new List<EmpresaCertificado>();
            foreach (DataRow fila in tabla.Rows)
            {
                lista.Add(new EmpresaCertificado
                {
                    CSDId = Fila.Obtener<int>(fila, "CSDId"),
                    EmpresaId = Fila.Obtener<int>(fila, "EmpresaId"),
                    NoCertificado = Fila.Obtener<string>(fila, "NoCertificado"),
                    VigenciaDesde = Fila.Obtener<DateTime>(fila, "VigenciaDesde"),
                    VigenciaHasta = Fila.Obtener<DateTime>(fila, "VigenciaHasta"),
                    Activo = Fila.Obtener<bool>(fila, "Activo")
                });
            }
            return lista;
        }

        public bool ExisteCertificado(string noCertificado)
        {
            object total = AccesoDatos.Escalar("SELECT COUNT(*) FROM dbo.HistEmpresaCSD WHERE NoCertificado = @NoCertificado;",
                new SqlParameter("@NoCertificado", SqlDbType.NVarChar, 20) { Value = noCertificado });
            return Convert.ToInt32(total) > 0;
        }

        public void EliminarLogico(int empresaId)
        {
            AccesoDatos.EjecutarComando("UPDATE dbo.CatEmpresa SET Activa = 0 WHERE EmpresaId = @EmpresaId;",
                AccesoDatos.Parametro("@EmpresaId", empresaId));
        }

        public int ContarActivas()
        {
            object res = AccesoDatos.Escalar("SELECT COUNT(1) FROM dbo.CatEmpresa WHERE Activa = 1;");
            return res == null ? 0 : Convert.ToInt32(res);
        }

        public bool EstaActiva(int empresaId)
        {
            object res = AccesoDatos.Escalar("SELECT Activa FROM dbo.CatEmpresa WHERE EmpresaId = @EmpresaId;",
                AccesoDatos.ParametroEntero("@EmpresaId", empresaId));
            return res != null && Convert.ToBoolean(res);
        }

        private static void Reemplazar(SqlConnection cn, SqlTransaction tx, int empresaId, string noCertificado, DateTime vigenciaDesde,
            DateTime vigenciaHasta, byte[] cerBytes, byte[] keyBytes, byte[] passwordCifrado, byte[] passwordIv)
        {
            AccesoDatos.EjecutarComando(cn, tx, ReemplazarCsd,
                AccesoDatos.Parametro("@EmpresaId", empresaId),
                new SqlParameter("@NoCertificado", SqlDbType.NVarChar, 20) { Value = noCertificado },
                new SqlParameter("@VigenciaDesde", SqlDbType.Date) { Value = vigenciaDesde.Date },
                new SqlParameter("@VigenciaHasta", SqlDbType.Date) { Value = vigenciaHasta.Date },
                new SqlParameter("@ArchivoCer", SqlDbType.VarBinary, -1) { Value = cerBytes },
                new SqlParameter("@ArchivoKey", SqlDbType.VarBinary, -1) { Value = keyBytes },
                new SqlParameter("@PasswordCSD_Encrypted", SqlDbType.VarBinary, 256) { Value = passwordCifrado },
                new SqlParameter("@PasswordCSD_IV", SqlDbType.VarBinary, 16) { Value = passwordIv });
        }

        private static SqlParameter[] ParametrosEmpresa(CatEmpresa e, bool incluirLogo)
        {
            var parametros = new List<SqlParameter>
            {
                new SqlParameter("@RazonSocial", SqlDbType.NVarChar, 200) { Value = e.RazonSocial.Trim() },
                new SqlParameter("@NombreComercial", SqlDbType.NVarChar, 200) { Value = (object)e.NombreComercial?.Trim() ?? DBNull.Value },
                new SqlParameter("@RFC", SqlDbType.NVarChar, 13) { Value = e.RFC.Trim().ToUpperInvariant() },
                new SqlParameter("@CURP", SqlDbType.NVarChar, 18) { Value = (object)e.CURP?.Trim().ToUpperInvariant() ?? DBNull.Value },
                new SqlParameter("@RegistroPatronal", SqlDbType.NVarChar, 20) { Value = (object)e.RegistroPatronal?.Trim().ToUpperInvariant() ?? DBNull.Value },
                new SqlParameter("@RegimenFiscalId", SqlDbType.Int) { Value = (object)e.RegimenFiscalId ?? DBNull.Value },
                new SqlParameter("@CodigoPostal", SqlDbType.NVarChar, 5) { Value = e.CodigoPostal.Trim() },
                new SqlParameter("@LugarExpedicion", SqlDbType.NVarChar, 5) { Value = e.LugarExpedicion.Trim() },
                new SqlParameter("@ClaveEntidadFederativa", SqlDbType.NVarChar, 3) { Value = (object)e.ClaveEntidadFederativa ?? DBNull.Value },
                new SqlParameter("@ClavePais", SqlDbType.NVarChar, 3) { Value = string.IsNullOrWhiteSpace(e.ClavePais) ? "MEX" : e.ClavePais.Trim().ToUpperInvariant() },
                new SqlParameter("@Calle", SqlDbType.NVarChar, 150) { Value = (object)e.Calle?.Trim() ?? DBNull.Value },
                new SqlParameter("@NumeroExterior", SqlDbType.NVarChar, 30) { Value = (object)e.NumeroExterior?.Trim() ?? DBNull.Value },
                new SqlParameter("@NumeroInterior", SqlDbType.NVarChar, 30) { Value = (object)e.NumeroInterior?.Trim() ?? DBNull.Value },
                new SqlParameter("@Colonia", SqlDbType.NVarChar, 120) { Value = (object)e.Colonia?.Trim() ?? DBNull.Value },
                new SqlParameter("@Municipio", SqlDbType.NVarChar, 120) { Value = (object)e.Municipio?.Trim() ?? DBNull.Value },
                new SqlParameter("@Telefono", SqlDbType.NVarChar, 30) { Value = (object)e.Telefono?.Trim() ?? DBNull.Value },
                new SqlParameter("@Email", SqlDbType.NVarChar, 150) { Value = (object)e.Email?.Trim() ?? DBNull.Value },
                new SqlParameter("@RiesgoPuestoId", SqlDbType.Int) { Value = (object)e.RiesgoPuestoId ?? DBNull.Value },
                new SqlParameter("@PrimaRiesgoTrabajoPct", SqlDbType.Decimal) { Precision = 7, Scale = 5, Value = (object)e.PrimaRiesgoTrabajoPct ?? DBNull.Value },
                new SqlParameter("@Activa", SqlDbType.Bit) { Value = e.Activa }
            };
            if (incluirLogo)
            {
                parametros.Add(new SqlParameter("@Logo", SqlDbType.VarBinary, -1) { Value = (object)e.Logo ?? DBNull.Value });
            }
            return parametros.ToArray();
        }

        private static CatEmpresa MapearEmpresa(DataRow fila)
        {
            return new CatEmpresa
            {
                EmpresaId = Fila.Obtener<int>(fila, "EmpresaId"),
                RazonSocial = Fila.Obtener<string>(fila, "RazonSocial"),
                NombreComercial = Fila.Obtener<string>(fila, "NombreComercial"),
                RFC = Fila.Obtener<string>(fila, "RFC"),
                CURP = Fila.Obtener<string>(fila, "CURP"),
                RegistroPatronal = Fila.Obtener<string>(fila, "RegistroPatronal"),
                RegimenFiscalId = Fila.Obtener<int?>(fila, "RegimenFiscalId"),
                ClaveRegimenFiscal = Fila.Obtener<string>(fila, "ClaveRegimenFiscal"),
                DescripcionRegimenFiscal = Fila.Obtener<string>(fila, "DescripcionRegimenFiscal"),
                CodigoPostal = Fila.Obtener<string>(fila, "CodigoPostal"),
                LugarExpedicion = Fila.Obtener<string>(fila, "LugarExpedicion"),
                ClaveEntidadFederativa = Fila.Obtener<string>(fila, "ClaveEntidadFederativa"),
                ClavePais = Fila.Obtener<string>(fila, "ClavePais") ?? "MEX",
                DescripcionEstado = Fila.Obtener<string>(fila, "DescripcionEstado"),
                Calle = Fila.Obtener<string>(fila, "Calle"),
                NumeroExterior = Fila.Obtener<string>(fila, "NumeroExterior"),
                NumeroInterior = Fila.Obtener<string>(fila, "NumeroInterior"),
                Colonia = Fila.Obtener<string>(fila, "Colonia"),
                Municipio = Fila.Obtener<string>(fila, "Municipio"),
                Telefono = Fila.Obtener<string>(fila, "Telefono"),
                Email = Fila.Obtener<string>(fila, "Email"),
                RiesgoPuestoId = Fila.Obtener<int?>(fila, "RiesgoPuestoId"),
                ClaveRiesgoPuesto = Fila.Obtener<string>(fila, "ClaveRiesgoPuesto"),
                DescripcionRiesgoPuesto = Fila.Obtener<string>(fila, "DescripcionRiesgoPuesto"),
                PrimaRiesgoTrabajoPct = Fila.Obtener<decimal?>(fila, "PrimaRiesgoTrabajoPct"),
                Activa = Fila.Obtener<bool>(fila, "Activa"),
                FechaRegistro = Fila.Obtener<DateTime>(fila, "FechaRegistro"),
                NoCertificadoCSD = Fila.Obtener<string>(fila, "NoCertificadoCSD"),
                VigenciaDesdeCSD = Fila.Obtener<DateTime?>(fila, "VigenciaDesdeCSD"),
                VigenciaHastaCSD = Fila.Obtener<DateTime?>(fila, "VigenciaHastaCSD")
            };
        }
    }
}
