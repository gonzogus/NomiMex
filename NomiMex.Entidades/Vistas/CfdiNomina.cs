using System;
using System.Collections.Generic;

namespace NomiMex.Entidades.Vistas
{
    /// <summary>Renglón de la bandeja de CFDI de nómina de un periodo (DocCFDINomina).</summary>
    public class CfdiNominaListado
    {
        public int CFDIId { get; set; }
        public int ReciboId { get; set; }
        public string NumeroEmpleado { get; set; }
        public string NombreEmpleado { get; set; }
        public string RFC { get; set; }
        public decimal NetoPagar { get; set; }
        public int EstadoCFDI { get; set; }
        public string Estado { get; set; }
        public string Serie { get; set; }
        public string Folio { get; set; }
        public DateTime? FechaEmision { get; set; }
        public bool Sellado { get; set; }
        public Guid? UUID { get; set; }
        public DateTime? FechaTimbrado { get; set; }
        public int IntentosTimbrado { get; set; }
        public string PACMensaje { get; set; }
    }

    /// <summary>Evento de la bitácora de un CFDI (LogCFDIEvento).</summary>
    public class CfdiEvento
    {
        public DateTime FechaEvento { get; set; }
        public string TipoEvento { get; set; }
        public string EstadoAnterior { get; set; }
        public string EstadoNuevo { get; set; }
        public string Detalle { get; set; }
        public string Usuario { get; set; }
    }

    /// <summary>Certificado de sello digital activo de la empresa, con la llave y la contraseña cifrada.</summary>
    public class CsdEmpresa
    {
        public string NoCertificado { get; set; }
        public DateTime VigenciaDesde { get; set; }
        public DateTime VigenciaHasta { get; set; }
        public byte[] Certificado { get; set; }
        public byte[] Llave { get; set; }
        public byte[] PasswordCifrado { get; set; }
        public byte[] PasswordIV { get; set; }
    }

    /// <summary>Datos de un recibo autorizado con que se construye el CFDI 4.0 con complemento de nómina 1.2.</summary>
    public class ComprobanteNomina
    {
        public int CFDIId { get; set; }
        public int ReciboId { get; set; }
        public int EmpresaId { get; set; }
        public int EstadoCFDI { get; set; }
        public string EstatusRecibo { get; set; }
        public string EstatusPeriodo { get; set; }

        // Comprobante
        public string Serie { get; set; }
        public string Folio { get; set; }
        public DateTime? Fecha { get; set; }
        public string NoCertificado { get; set; }
        public string LugarExpedicion { get; set; }
        public string CadenaOriginalGuardada { get; set; }
        public string SelloGuardado { get; set; }
        public string XmlTimbrado { get; set; }
        public Guid? UUID { get; set; }
        public List<CfdiRelacion> Relacionados { get; } = new List<CfdiRelacion>();

        // Emisor
        public string EmisorRfc { get; set; }
        public string EmisorNombre { get; set; }
        public string EmisorRegimenFiscal { get; set; }
        public string EmisorCurp { get; set; }
        public string RegistroPatronal { get; set; }
        public string RfcPatronOrigen { get; set; }
        public string OrigenRecurso { get; set; }
        public decimal? MontoRecursoPropio { get; set; }

        // Receptor
        public string ReceptorRfc { get; set; }
        public string ReceptorNombre { get; set; }
        public string ReceptorCodigoPostal { get; set; }
        public string ReceptorRegimenFiscal { get; set; }
        public string ReceptorCurp { get; set; }
        public string NumSeguridadSocial { get; set; }
        public DateTime? FechaInicioRelLaboral { get; set; }
        public int? AntiguedadSemanas { get; set; }
        public string TipoContrato { get; set; }
        public bool? Sindicalizado { get; set; }
        public string TipoJornada { get; set; }
        public string TipoRegimen { get; set; }
        public string NumEmpleado { get; set; }
        public string Departamento { get; set; }
        public string Puesto { get; set; }
        public string RiesgoPuesto { get; set; }
        public string PeriodicidadPago { get; set; }
        public string Banco { get; set; }
        public string CuentaBancaria { get; set; }
        public decimal? SalarioBaseCotApor { get; set; }
        public decimal? SalarioDiarioIntegrado { get; set; }
        public string ClaveEntFed { get; set; }

        // Nómina
        public string TipoNomina { get; set; }
        public DateTime FechaPago { get; set; }
        public DateTime FechaInicialPago { get; set; }
        public DateTime FechaFinalPago { get; set; }
        public decimal NumDiasPagados { get; set; }
        public decimal TotalPercepciones { get; set; }
        public decimal TotalDeducciones { get; set; }
        public decimal TotalOtrosPagos { get; set; }

        public List<PartidaCfdiNomina> Partidas { get; } = new List<PartidaCfdiNomina>();
        public List<IncapacidadCfdiNomina> Incapacidades { get; } = new List<IncapacidadCfdiNomina>();
        public SeparacionCfdiNomina Separacion { get; set; }
        public JubilacionCfdiNomina Jubilacion { get; set; }
    }

    /// <summary>CFDI relacionado (RelCFDIRelacionado), p. ej. 04 sustitución de un CFDI previo.</summary>
    public class CfdiRelacion
    {
        public string TipoRelacion { get; set; }
        public Guid UUID { get; set; }
    }

    /// <summary>Percepción (P), deducción (D) u otro pago (O) del recibo con sus nodos hijos.</summary>
    public class PartidaCfdiNomina
    {
        public int DetalleId { get; set; }
        public char TipoConcepto { get; set; }
        public string ClaveSAT { get; set; }
        public string Concepto { get; set; }
        public decimal ImporteGravado { get; set; }
        public decimal ImporteExento { get; set; }
        public decimal? SubsidioCausado { get; set; }
        public decimal? SaldoAFavor { get; set; }
        public short? AnioSaldoAFavor { get; set; }
        public decimal? RemanenteSalFav { get; set; }
        public decimal? ValorMercado { get; set; }
        public decimal? PrecioAlOtorgarse { get; set; }
        public List<HorasExtraCfdiNomina> HorasExtra { get; } = new List<HorasExtraCfdiNomina>();
        public decimal Importe => ImporteGravado + ImporteExento;
    }

    public class HorasExtraCfdiNomina
    {
        public int Dias { get; set; }
        public string TipoHoras { get; set; }
        public int HorasExtra { get; set; }
        public decimal ImportePagado { get; set; }
    }

    public class IncapacidadCfdiNomina
    {
        public int DiasIncapacidad { get; set; }
        public string TipoIncapacidad { get; set; }
        public decimal? ImporteMonetario { get; set; }
    }

    public class SeparacionCfdiNomina
    {
        public decimal TotalPagado { get; set; }
        public int NumAniosServicio { get; set; }
        public decimal UltimoSueldoMensOrd { get; set; }
        public decimal IngresoAcumulable { get; set; }
        public decimal IngresoNoAcumulable { get; set; }
    }

    public class JubilacionCfdiNomina
    {
        public decimal? TotalUnaExhibicion { get; set; }
        public decimal? TotalParcialidad { get; set; }
        public decimal? MontoDiario { get; set; }
        public decimal IngresoAcumulable { get; set; }
        public decimal IngresoNoAcumulable { get; set; }
    }
}
