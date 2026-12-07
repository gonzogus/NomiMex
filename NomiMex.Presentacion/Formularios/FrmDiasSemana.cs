using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Vistas;
using NomiMex.Negocio;
using System.Windows.Forms;

namespace NomiMex.Presentacion.Formularios
{
    /// <summary>
    /// Captura los días que el trabajador labora por semana (no es una incidencia): se puede ajustar solo para el periodo en
    /// proceso o dejar fijo en el empleado; sin valor se aplican los de su tipo de jornada.
    /// </summary>
    internal sealed partial class FrmDiasSemana : Form
    {
        public FrmDiasSemana(PreReciboDTO pre, PeriodoResumen periodo)
        {
            InitializeComponent();
            Icon = Marca.Icono;
            LblEncabezado.Text = pre.NombreCompleto + "\nVigente: " + DescribirActual(pre);
            AyudaCombos.CargarDiasLaborados(cmbDias, "Según contrato / jornada (quita el ajuste del periodo)");
            AyudaCombos.SeleccionarId(cmbDias, pre.DiasSemana);
            rdoPeriodo.Text = "Solo para el Periodo #" + periodo.NumeroPeriodo;
            rdoFijo.Text = "Dejar fijo en el empleado (aplica en todos los periodos siguientes)";
            rdoFijo.Enabled = ControlAcceso.Puede(ModuloSistema.Empleados, AccionSistema.Escribir);
        }

        /// <summary>Verdadero si el valor se guarda fijo en el empleado; falso si solo aplica al periodo.</summary>
        public bool Fijo
        {
            get { return rdoFijo.Checked; }
        }

        /// <summary>
        /// Días por semana a guardar (7 = jornada completa). Nulo regresa a los de su contrato o jornada: en el periodo quita
        /// el ajuste y en el empleado deja el valor sin definir.
        /// </summary>
        public int? Dias
        {
            get { return AyudaCombos.Id(cmbDias); }
        }

        private static string DescribirActual(PreReciboDTO pre)
        {
            string dias = pre.DiasSemana.HasValue && pre.DiasSemana.Value < 7
                ? pre.DiasSemana.Value + (pre.DiasSemana.Value == 1 ? " día por semana" : " días por semana")
                : "jornada completa";
            return dias + (pre.DiasSemanaSoloPeriodo ? " (ajuste solo de este periodo)" : string.Empty);
        }
    }
}
