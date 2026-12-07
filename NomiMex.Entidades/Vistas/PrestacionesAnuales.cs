using System;

namespace NomiMex.Entidades.Vistas
{
    /// <summary>
    /// Trabajador en el reparto de PTU de un ejercicio: datos de origen, base validada (dbo.ProcBasePTU), reparto calculado
    /// (dbo.ProcPTU) y, si ya se envió, el periodo de nómina donde se paga.
    /// </summary>
    public class FilaPtu
    {
        /// <summary>Marca de la pantalla para enviar o retirar el renglón.</summary>
        public bool Seleccionado { get; set; }
        public int EmpleadoId { get; set; }
        public string NumeroEmpleado { get; set; }
        public string NombreCompleto { get; set; }
        public DateTime FechaIngreso { get; set; }
        public DateTime? FechaBaja { get; set; }
        public decimal SalarioDiario { get; set; }
        /// <summary>Días con relación laboral dentro del ejercicio (del ingreso o 1 de enero a la baja o 31 de diciembre).</summary>
        public int DiasRelacion { get; set; }
        public decimal Faltas { get; set; }
        public decimal PromedioPtu3Anios { get; set; }

        public bool TieneBase { get; set; }
        public int DiasComputables { get; set; }
        public decimal SalarioBaseReparto { get; set; }
        public decimal TopeIndividual { get; set; }
        public bool Elegible { get; set; }
        public bool Validado { get; set; }
        public string Justificacion { get; set; }

        public bool TieneReparto { get; set; }
        public decimal MontoPorDias { get; set; }
        public decimal MontoPorSalario { get; set; }
        public decimal MontoTotal { get; set; }
        public decimal MontoExento { get; set; }
        public decimal MontoGravado { get; set; }
        public decimal IsrEstimado { get; set; }
        public decimal NetoEstimado { get; set; }

        /// <summary>Periodo al que se envió la PTU (texto) o null si no se ha enviado.</summary>
        public string PeriodoEnvio { get; set; }
        public bool PeriodoEnvioAbierto { get; set; }

        public bool Enviado => !string.IsNullOrEmpty(PeriodoEnvio);
        public string Estado => Enviado ? "Enviada: " + PeriodoEnvio : TieneReparto ? "Calculada" : TieneBase ? (Validado ? "Base validada" : "Base por validar") : "Sin base";
    }

    /// <summary>
    /// Ajuste anual de ISR de un trabajador (dbo.ProcAjusteAnualISR) con los acumulados del ejercicio y, si ya se aplicó,
    /// el periodo de nómina donde se retiene o compensa.
    /// </summary>
    public class FilaAjusteAnual
    {
        /// <summary>Marca de la pantalla para aplicar o retirar el renglón.</summary>
        public bool Seleccionado { get; set; }
        public int EmpleadoId { get; set; }
        public string NumeroEmpleado { get; set; }
        public string NombreCompleto { get; set; }
        public DateTime FechaIngreso { get; set; }
        public DateTime? FechaBaja { get; set; }
        public int MesesAcumulados { get; set; }
        public decimal IngresosAnuales { get; set; }
        public decimal BaseGravadaAnual { get; set; }
        public decimal IsrRetenido { get; set; }
        public decimal SubsidioEntregado { get; set; }

        public bool Aplica { get; set; }
        public string Motivo { get; set; }
        public decimal IsrAnual { get; set; }
        public decimal ACargo { get; set; }
        public decimal AFavor { get; set; }
        public bool Calculado { get; set; }

        public string PeriodoAplicacion { get; set; }
        public bool PeriodoAplicacionAbierto { get; set; }

        public bool Aplicado => !string.IsNullOrEmpty(PeriodoAplicacion);
        public string Estado => Aplicado ? "Aplicado: " + PeriodoAplicacion : !Aplica ? (Motivo ?? "No aplica") : Calculado ? "Calculado" : "Por guardar";
    }
}
