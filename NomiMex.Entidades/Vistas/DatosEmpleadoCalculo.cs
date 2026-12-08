using System;

namespace NomiMex.Entidades.Vistas
{
    /// <summary>Datos del trabajador que intervienen en el cálculo del pre-recibo (salarios, deducciones fijas e identidad).</summary>
    public class DatosEmpleadoCalculo
    {
        public int EmpleadoId { get; set; }
        public string NumeroEmpleado { get; set; }
        public string NombreCompleto { get; set; }
        public DateTime FechaIngreso { get; set; }
        public string RFC { get; set; }
        public string CURP { get; set; }
        public string NSS { get; set; }
        public string Puesto { get; set; }
        public string Departamento { get; set; }
        public int TipoRegimenId { get; set; }

        public decimal SalarioDiario { get; set; }
        public decimal SDI { get; set; }
        public decimal SBC { get; set; }

        /// <summary>Horas de la jornada del trabajador (turno o tipo de jornada); 0 si no hay ninguna configurada.</summary>
        public decimal HorasJornada { get; set; }

        /// <summary>Días laborados por semana vigentes en el periodo (ajuste del periodo, empleado o jornada); nulo = jornada completa.</summary>
        public int? DiasLaboradosSemana { get; set; }

        /// <summary>Verdadero si los días por semana provienen de un ajuste solo para este periodo y no del contrato.</summary>
        public bool DiasSemanaSoloPeriodo { get; set; }

        /// <summary>CUOTA_FIJA, PORCENTAJE o VSM del crédito INFONAVIT activo; nulo si no tiene.</summary>
        public string TipoDescuentoInfonavit { get; set; }

        public decimal MontoDescuentoInfonavit { get; set; }

        /// <summary>Días naturales del periodo cubiertos por la vigencia del aviso INFONAVIT (prorrateo de altas, suspensiones y bajas).</summary>
        public int DiasVigenciaInfonavit { get; set; }

        /// <summary>Descuento de préstamos internos activos para el periodo (sin rebasar el saldo restante).</summary>
        public decimal DescuentoPrestamos { get; set; }

        /// <summary>Abono FONACOT del periodo: suma, por crédito activo con saldo, del menor entre el saldo y el descuento pactado.</summary>
        public decimal DescuentoFonacot { get; set; }

        /// <summary>
        /// Saldo vigente del crédito INFONAVIT que se descuenta en el periodo; null si el trabajador no tiene crédito o el saldo
        /// no se capturó (el descuento no se topa).
        /// </summary>
        public decimal? SaldoInfonavit { get; set; }

        /// <summary>% de prima vacacional resuelto (override empresa/periodo/empleado).</summary>
        public decimal PorcentajePrimaVacacional { get; set; }

        /// <summary>Tope de exención de aguinaldo (UMA) resuelto.</summary>
        public decimal TopeUMAAguinaldo { get; set; }

        /// <summary>Tope de exención de prima vacacional (UMA) resuelto.</summary>
        public decimal TopeUMAPrimaVacacional { get; set; }
    }
}
