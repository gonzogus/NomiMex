using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;
using System.Data;

namespace NomiMex.Datos
{
    /// <summary>
    /// Vigencias de dbo.CatPoliticaEmpresarial. Una vigencia nueva cierra la anterior el día previo a su inicio y no puede
    /// afectar periodos cerrados ni nóminas pendientes de cierre; cada cambio queda auditado en dbo.LogSistema.
    /// </summary>
    public class PoliticaEmpresarialDAL
    {
        private const string Columnas =
            "PoliticaId, EmpresaId, FechaInicioVigencia, FechaFinVigencia, Activa, DiasAguinaldo, PorcentajePrimaVacacional, " +
            "DiasPrimaAntiguedad, FactorTopePrimaAntiguedad, FactorHoraExtraDoble, FactorHoraExtraTriple, FactorDiaFestivoLaborado, " +
            "PorcentajePrimaDominical, DiasIndemnizacion3Meses, DiasIndemnizacion20DiasAnio, CreadoPor, FechaCreacion";

        private const string ConsultaVigencias =
            "SELECT " + Columnas + " FROM dbo.CatPoliticaEmpresarial WHERE EmpresaId=@Empresa " +
            "ORDER BY FechaInicioVigencia DESC, PoliticaId DESC";

        // Todo el bloque corre en una transacción: bloquea las vigencias de la empresa y valida antes de escribir.
        private const string RegistrarVigencia =
            "IF NOT EXISTS (SELECT 1 FROM dbo.CatEmpresa WITH (UPDLOCK,HOLDLOCK) WHERE EmpresaId=@Empresa) " +
            "    THROW 51030, N'La empresa seleccionada ya no existe.', 1; " +
            "DECLARE @Bloqueo int = (SELECT COUNT(*) FROM dbo.CatPoliticaEmpresarial WITH (UPDLOCK,HOLDLOCK) WHERE EmpresaId=@Empresa); " +
            "IF EXISTS (SELECT 1 FROM dbo.ProcPeriodoNomina WITH (HOLDLOCK) WHERE EmpresaId=@Empresa " +
            "    AND Estatus IN ('CERRADO','TIMBRADO') AND FechaFin>=@Inicio) " +
            "    THROW 51031, N'La vigencia afectaría periodos ya cerrados. Use una fecha posterior al último periodo cerrado.', 1; " +
            "IF EXISTS (SELECT 1 FROM dbo.ProcPeriodoNomina WITH (HOLDLOCK) WHERE EmpresaId=@Empresa " +
            "    AND Estatus IN ('EN_CALCULO','CALCULADO','AUTORIZADO') AND FechaFin>=@Inicio) " +
            "    THROW 51032, N'Hay nóminas calculadas o autorizadas que la vigencia afectaría. Ciérrelas o revierta su cálculo antes.', 1; " +
            "IF EXISTS (SELECT 1 FROM dbo.CatPoliticaEmpresarial WHERE EmpresaId=@Empresa AND Activa=1 AND FechaInicioVigencia>@Inicio) " +
            "    THROW 51033, N'Ya existe una vigencia posterior a esa fecha; las vigencias se registran en orden cronológico.', 1; " +
            "DECLARE @Anterior int = (SELECT TOP 1 PoliticaId FROM dbo.CatPoliticaEmpresarial " +
            "    WHERE EmpresaId=@Empresa AND Activa=1 AND FechaInicioVigencia<=@Inicio ORDER BY FechaInicioVigencia DESC); " +
            "DECLARE @Antes nvarchar(max) = (SELECT * FROM dbo.CatPoliticaEmpresarial WHERE PoliticaId=@Anterior FOR JSON PATH, WITHOUT_ARRAY_WRAPPER); " +
            "DECLARE @Msg nvarchar(1000) = LEFT(@Mensaje, 1000); " +
            "DECLARE @Misma int = (SELECT PoliticaId FROM dbo.CatPoliticaEmpresarial WHERE EmpresaId=@Empresa AND FechaInicioVigencia=@Inicio); " +
            "UPDATE dbo.CatPoliticaEmpresarial SET FechaFinVigencia=DATEADD(DAY,-1,@Inicio) " +
            "WHERE EmpresaId=@Empresa AND Activa=1 AND FechaInicioVigencia<@Inicio AND (FechaFinVigencia IS NULL OR FechaFinVigencia>=@Inicio); " +
            "IF @Misma IS NOT NULL " +
            "BEGIN " +
            "    UPDATE dbo.CatPoliticaEmpresarial SET DiasAguinaldo=@Aguinaldo, PorcentajePrimaVacacional=@PrimaVacacional, " +
            "        DiasPrimaAntiguedad=@PrimaAntiguedad, FactorTopePrimaAntiguedad=@TopeAntiguedad, FactorHoraExtraDoble=@HEDoble, " +
            "        FactorHoraExtraTriple=@HETriple, FactorDiaFestivoLaborado=@Festivo, PorcentajePrimaDominical=@PrimaDominical, " +
            "        DiasIndemnizacion3Meses=@Indem3Meses, DiasIndemnizacion20DiasAnio=@Indem20Dias, Activa=1, FechaFinVigencia=NULL, " +
            "        CreadoPor=@Usuario " +
            "    WHERE PoliticaId=@Misma; " +
            "    SET @Msg = LEFT(N'Corrección de la vigencia del ' + CONVERT(nvarchar(10), @Inicio, 23) + N'. ' + @Msg, 1000); " +
            "END " +
            "ELSE " +
            "BEGIN " +
            "    INSERT INTO dbo.CatPoliticaEmpresarial (EmpresaId, DiasAguinaldo, ExencionAguinaldoUMAs, PorcentajePrimaVacacional, " +
            "        ExencionPrimaVacacionalUMAs, DiasPrimaAntiguedad, FactorTopePrimaAntiguedad, FactorHoraExtraDoble, FactorHoraExtraTriple, " +
            "        FactorDiaFestivoLaborado, ExencionHorasExtraUMAsSemanal, LimiteHorasExtraSinGravar, PorcentajeFondoAhorroEmpleado, " +
            "        PorcentajeFondoAhorroEmpresa, TopeExentoFondoAhorroSMG, PorcentajePrimaDominical, ExencionPrimaDominicalUMAs, " +
            "        ExencionPTUUMAs, TopeExentoValesDespensaUMAs, DiasIndemnizacion3Meses, DiasIndemnizacion20DiasAnio, " +
            "        FechaInicioVigencia, FechaFinVigencia, Activa, CreadoPor) " +
            "    SELECT @Empresa, @Aguinaldo, ISNULL(a.ExencionAguinaldoUMAs, 30), @PrimaVacacional, ISNULL(a.ExencionPrimaVacacionalUMAs, 15), " +
            "        @PrimaAntiguedad, @TopeAntiguedad, @HEDoble, @HETriple, @Festivo, ISNULL(a.ExencionHorasExtraUMAsSemanal, 5), " +
            "        ISNULL(a.LimiteHorasExtraSinGravar, 9), ISNULL(a.PorcentajeFondoAhorroEmpleado, 0), ISNULL(a.PorcentajeFondoAhorroEmpresa, 0), " +
            "        ISNULL(a.TopeExentoFondoAhorroSMG, 1.30), @PrimaDominical, ISNULL(a.ExencionPrimaDominicalUMAs, 1), " +
            "        ISNULL(a.ExencionPTUUMAs, 15), ISNULL(a.TopeExentoValesDespensaUMAs, 1), @Indem3Meses, @Indem20Dias, @Inicio, NULL, 1, @Usuario " +
            "    FROM (SELECT 1 AS Uno) u LEFT JOIN dbo.CatPoliticaEmpresarial a ON a.PoliticaId=@Anterior; " +
            "END " +
            "INSERT INTO dbo.LogSistema (Nivel,Modulo,Mensaje,DetalleTecnico,IdUsuario) " +
            "VALUES ('INFO',N'POLITICA_EMPRESARIAL',@Msg,@Antes,@UsuarioId);";

        public List<PoliticaEmpresarial> Listar(int empresaId)
        {
            DataTable tabla = AccesoDatos.Consultar(ConsultaVigencias, AccesoDatos.Parametro("@Empresa", empresaId));
            var lista = new List<PoliticaEmpresarial>();
            foreach (DataRow f in tabla.Rows)
                lista.Add(new PoliticaEmpresarial
                {
                    PoliticaId = Fila.Obtener<int>(f, "PoliticaId"),
                    EmpresaId = Fila.Obtener<int>(f, "EmpresaId"),
                    FechaInicioVigencia = Fila.Obtener<DateTime>(f, "FechaInicioVigencia"),
                    FechaFinVigencia = Fila.Obtener<DateTime?>(f, "FechaFinVigencia"),
                    Activa = Fila.Obtener<bool>(f, "Activa"),
                    DiasAguinaldo = Fila.Obtener<decimal>(f, "DiasAguinaldo"),
                    PorcentajePrimaVacacional = Fila.Obtener<decimal>(f, "PorcentajePrimaVacacional"),
                    DiasPrimaAntiguedad = Fila.Obtener<decimal>(f, "DiasPrimaAntiguedad"),
                    FactorTopePrimaAntiguedad = Fila.Obtener<decimal>(f, "FactorTopePrimaAntiguedad"),
                    FactorHoraExtraDoble = Fila.Obtener<decimal>(f, "FactorHoraExtraDoble"),
                    FactorHoraExtraTriple = Fila.Obtener<decimal>(f, "FactorHoraExtraTriple"),
                    FactorDiaFestivoLaborado = Fila.Obtener<decimal>(f, "FactorDiaFestivoLaborado"),
                    PorcentajePrimaDominical = Fila.Obtener<decimal>(f, "PorcentajePrimaDominical"),
                    DiasIndemnizacion3Meses = Fila.Obtener<decimal>(f, "DiasIndemnizacion3Meses"),
                    DiasIndemnizacion20DiasAnio = Fila.Obtener<decimal>(f, "DiasIndemnizacion20DiasAnio"),
                    CreadoPor = Fila.Obtener<string>(f, "CreadoPor"),
                    FechaCreacion = Fila.Obtener<DateTime>(f, "FechaCreacion")
                });
            return lista;
        }

        /// <summary>
        /// Registra una vigencia desde <see cref="PoliticaEmpresarial.FechaInicioVigencia"/>. Si ya existe una vigencia que inicia ese
        /// mismo día (y ningún periodo la ha cerrado) se corrige en su lugar.
        /// </summary>
        public void RegistrarVigenciaNueva(PoliticaEmpresarial p, string usuario, int? usuarioId, string mensaje)
        {
            AccesoDatos.EjecutarEnTransaccion((cn, tx) =>
                AccesoDatos.EjecutarComando(cn, tx, RegistrarVigencia,
                    AccesoDatos.Parametro("@Empresa", p.EmpresaId),
                    AccesoDatos.Parametro("@Inicio", p.FechaInicioVigencia.Date),
                    AccesoDatos.ParametroDecimal("@Aguinaldo", p.DiasAguinaldo, 10, 4),
                    AccesoDatos.ParametroDecimal("@PrimaVacacional", p.PorcentajePrimaVacacional, 5, 2),
                    AccesoDatos.ParametroDecimal("@PrimaAntiguedad", p.DiasPrimaAntiguedad, 10, 4),
                    AccesoDatos.ParametroDecimal("@TopeAntiguedad", p.FactorTopePrimaAntiguedad, 5, 2),
                    AccesoDatos.ParametroDecimal("@HEDoble", p.FactorHoraExtraDoble, 5, 2),
                    AccesoDatos.ParametroDecimal("@HETriple", p.FactorHoraExtraTriple, 5, 2),
                    AccesoDatos.ParametroDecimal("@Festivo", p.FactorDiaFestivoLaborado, 5, 2),
                    AccesoDatos.ParametroDecimal("@PrimaDominical", p.PorcentajePrimaDominical, 5, 2),
                    AccesoDatos.ParametroDecimal("@Indem3Meses", p.DiasIndemnizacion3Meses, 10, 4),
                    AccesoDatos.ParametroDecimal("@Indem20Dias", p.DiasIndemnizacion20DiasAnio, 10, 4),
                    AccesoDatos.Parametro("@Usuario", (object)usuario ?? DBNull.Value),
                    AccesoDatos.ParametroEntero("@UsuarioId", usuarioId),
                    AccesoDatos.Parametro("@Mensaje", mensaje)));
        }
    }
}
