using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Vistas;
using NomiMex.Negocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace NomiMex.Presentacion.Formularios
{
    /// <summary>
    /// Vigencias de la política de prestaciones de una empresa (aguinaldo, primas, horas extra e indemnizaciones) que leen las
    /// fórmulas del catálogo. Seleccionar una vigencia la usa como base de la captura.
    /// </summary>
    public partial class FrmPoliticaEmpresarial : Form
    {
        private const string Titulo = "Política de prestaciones";
        private readonly PoliticaEmpresarialBLL _bll = new PoliticaEmpresarialBLL();
        private readonly int _empresaId;

        public FrmPoliticaEmpresarial(int empresaId, string nombreEmpresa)
        {
            InitializeComponent();
            Icon = Marca.Icono;
            _empresaId = empresaId;
            lblSubtitulo.Text = nombreEmpresa;
            bool puedeEscribir = ControlAcceso.Puede(ModuloSistema.Empresa, AccionSistema.Escribir);
            grpCaptura.Enabled = puedeEscribir;
            dtpInicio.Value = new DateTime(DateTime.Today.Year, 1, 1);
        }

        private void FrmPoliticaEmpresarial_Load(object sender, EventArgs e)
        {
            Cargar();
        }

        private void Cargar()
        {
            try
            {
                List<PoliticaEmpresarial> vigencias = _bll.Listar(_empresaId);
                dgvVigencias.DataSource = vigencias;
                PoliticaEmpresarial actual = vigencias.FirstOrDefault(v => v.Activa);
                if (actual != null) MostrarEnCaptura(actual);
                else btnMinimosLey_Click(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, Titulo);
            }
        }

        private void dgvVigencias_SelectionChanged(object sender, EventArgs e)
        {
            PoliticaEmpresarial seleccion = dgvVigencias.CurrentRow?.DataBoundItem as PoliticaEmpresarial;
            if (seleccion != null) MostrarEnCaptura(seleccion);
        }

        private void MostrarEnCaptura(PoliticaEmpresarial p)
        {
            Asignar(nudAguinaldo, p.DiasAguinaldo);
            Asignar(nudPrimaVacacional, p.PorcentajePrimaVacacional);
            Asignar(nudPrimaAntiguedad, p.DiasPrimaAntiguedad);
            Asignar(nudTopeAntiguedad, p.FactorTopePrimaAntiguedad);
            Asignar(nudHEDoble, p.FactorHoraExtraDoble);
            Asignar(nudHETriple, p.FactorHoraExtraTriple);
            Asignar(nudFestivo, p.FactorDiaFestivoLaborado);
            Asignar(nudPrimaDominical, p.PorcentajePrimaDominical);
            Asignar(nudIndem3Meses, p.DiasIndemnizacion3Meses);
            Asignar(nudIndem20Dias, p.DiasIndemnizacion20DiasAnio);
        }

        private static void Asignar(NumericUpDown control, decimal valor)
        {
            control.Value = Math.Min(control.Maximum, Math.Max(control.Minimum, valor));
        }

        private void btnMinimosLey_Click(object sender, EventArgs e)
        {
            foreach (NumericUpDown control in new[] { nudAguinaldo, nudPrimaVacacional, nudPrimaAntiguedad, nudTopeAntiguedad,
                nudHEDoble, nudHETriple, nudFestivo, nudPrimaDominical, nudIndem3Meses, nudIndem20Dias })
                control.Value = control.Minimum;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                var politica = new PoliticaEmpresarial
                {
                    EmpresaId = _empresaId,
                    FechaInicioVigencia = dtpInicio.Value.Date,
                    DiasAguinaldo = nudAguinaldo.Value,
                    PorcentajePrimaVacacional = nudPrimaVacacional.Value,
                    DiasPrimaAntiguedad = nudPrimaAntiguedad.Value,
                    FactorTopePrimaAntiguedad = nudTopeAntiguedad.Value,
                    FactorHoraExtraDoble = nudHEDoble.Value,
                    FactorHoraExtraTriple = nudHETriple.Value,
                    FactorDiaFestivoLaborado = nudFestivo.Value,
                    PorcentajePrimaDominical = nudPrimaDominical.Value,
                    DiasIndemnizacion3Meses = nudIndem3Meses.Value,
                    DiasIndemnizacion20DiasAnio = nudIndem20Dias.Value
                };
                PoliticaEmpresarialBLL.Validar(politica);
                if (!Mensajes.Confirmar("La política aplicará a los cálculos desde el " + politica.FechaInicioVigencia.ToString("dd/MM/yyyy") +
                    " y la vigencia anterior se cerrará el día previo.\n\n¿Desea registrarla?", Titulo))
                    return;
                _bll.RegistrarVigencia(politica);
                Cargar();
                Mensajes.Informacion("Política registrada.", Titulo);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, Titulo);
            }
        }
    }
}
