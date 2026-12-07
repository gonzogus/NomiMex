using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Vistas;
using NomiMex.Negocio;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace NomiMex.Presentacion.Formularios
{
    /// <summary>
    /// Configuración y generación anual de periodos de la empresa seleccionada y sus periodicidades.
    /// El catálogo muestra los días festivos de ley y los de esa empresa.
    /// Es independiente del proceso de nómina: aquí no se calcula nada, solo se prepara el calendario.
    /// </summary>
    public partial class FrmConfigPeriodos : Form
    {
        private const string Titulo = "Periodos y días festivos";
        private const int TipoFestivoLey = 1;
        private const int TipoFestivoEmpresa = 2;

        private readonly EmpresaBLL _empresaBll = new EmpresaBLL();
        private readonly PeriodoBLL _periodoBll = new PeriodoBLL();
        private readonly DiaFestivoBLL _festivoBll = new DiaFestivoBLL();
        private readonly PrerrequisitosNomina _prerrequisitos = new PrerrequisitosNomina();
        private bool _cargando;
        private int _empresaId;

        public FrmConfigPeriodos()
        {
            InitializeComponent();
            Icon = Marca.Icono;
        }

        private void FrmConfigPeriodos_Load(object sender, EventArgs e)
        {
            try
            {
                _empresaId = SesionActual.ExigirEmpresaSeleccionada();
                _prerrequisitos.ExigirEmpresaActiva(_empresaId);
                LblEmpresaActual.Text = SesionActual.NombreEmpresa;
                LblEmpresaActualFestivo.Text = SesionActual.NombreEmpresa;

                _cargando = true;
                NudEjercicio.Value = DateTime.Today.Year;
                NudAnioFestivo.Value = DateTime.Today.Year;

                AyudaCombos.CargarCatalogo(CmbTipoPeriodo, new List<ItemCatalogo>());
                AyudaCombos.CargarDiasSemana(CmbDiaInicio, false);
                AyudaCombos.CargarDiasSemana(CmbDiaFin, false);
                AyudaCombos.CargarDiasSemana(CmbDiaPago, false);
                AyudaCombos.CargarDiasSemana(CmbDiaDescanso, true);

                CmbTipoFestivo.DataSource = new List<ItemCatalogo>
                {
                    new ItemCatalogo { Id = TipoFestivoLey, Descripcion = "De ley (aplica a todas las empresas)" },
                    new ItemCatalogo { Id = TipoFestivoEmpresa, Descripcion = "De empresa (solo a la empresa seleccionada)" }
                };
                CmbTipoFestivo.DisplayMember = "Texto";
                CmbTipoFestivo.ValueMember = "Id";
                CmbTipoFestivo.SelectedIndex = 0;
                ActualizarDestinoFestivo();

                bool puedeEscribir = ControlAcceso.Puede(ModuloSistema.Periodos, AccionSistema.Escribir);
                GrpConfiguracion.Enabled = puedeEscribir;
                GrpNuevoFestivo.Enabled = puedeEscribir;
                BtnGenerarLey.Enabled = puedeEscribir;
                _cargando = false;

                ActualizarPeriodicidades();
                CargarFestivos();
            }
            catch (Exception ex)
            {
                _cargando = false;
                Enabled = false;
                Mensajes.Mostrar(ex, Titulo);
            }
        }

        #region Periodos del ejercicio

        private int EmpresaSeleccionada()
        {
            SesionActual.ExigirEmpresa(_empresaId);
            return _empresaId;
        }

        private ItemCatalogo PeriodicidadSeleccionada()
        {
            ItemCatalogo item = CmbTipoPeriodo.SelectedItem as ItemCatalogo;
            return item == null || item.Id <= 0 ? null : item;
        }

        // Paso 2: solo se ofrecen las periodicidades asignadas a la empresa
        private void ActualizarPeriodicidades()
        {
            int empresaId = EmpresaSeleccionada();
            List<ItemCatalogo> periodicidades = _empresaBll.ListarPeriodicidadesItems(empresaId);

            _cargando = true;
            AyudaCombos.CargarCatalogo(CmbTipoPeriodo, periodicidades);
            if (periodicidades.Count > 0)
            {
                CmbTipoPeriodo.SelectedIndex = 1;
            }
            _cargando = false;

            CargarConfiguracion();
        }

        private void CargarConfiguracion()
        {
            int empresaId = EmpresaSeleccionada();
            ItemCatalogo tipo = PeriodicidadSeleccionada();
            bool puedeEscribir = ControlAcceso.Puede(ModuloSistema.Periodos, AccionSistema.Escribir);

            if (empresaId <= 0 || tipo == null)
            {
                BtnGuardarConfig.Enabled = false;
                BtnGenerar.Enabled = false;
                CmbDiaInicio.Enabled = false;
                CmbDiaPago.Enabled = false;
                LblNotaConfig.Text = empresaId > 0
                    ? "La empresa no tiene periodicidades de pago asignadas: edítela en el Catálogo de empresas y asigne al menos una."
                    : "Seleccione una de las periodicidades de la empresa.";
                DgvPeriodos.DataSource = new List<PeriodoResumen>();
                LblResultado.Text = LblNotaConfig.Text;
                return;
            }

            EmpresaPeriodicidad config = _periodoBll.ObtenerConfiguracion(empresaId, tipo.Id);
            bool porSemana = GeneradorPeriodos.EsPorSemana(tipo.Clave);

            _cargando = true;
            AyudaCombos.SeleccionarDia(CmbDiaInicio, config.DiaInicio ?? (byte)1);
            AyudaCombos.SeleccionarDia(CmbDiaPago, config.DiaPago ?? (byte)5);
            AyudaCombos.SeleccionarDia(CmbDiaDescanso, config.DiaDescanso);
            ChkCalculaSeptimo.Checked = config.CalculaSeptimoDia;
            _cargando = false;
            ActualizarDiaFin();

            CmbDiaInicio.Enabled = porSemana;
            CmbDiaPago.Enabled = porSemana;
            BtnGuardarConfig.Enabled = puedeEscribir;
            BtnGenerar.Enabled = puedeEscribir && GeneradorPeriodos.EsSoportada(tipo.Clave);
            LblNotaConfig.Text = DescribirRegla(tipo.Clave);
            CargarPeriodos();
        }

        private static string DescribirRegla(string clave)
        {
            switch (clave)
            {
                case ClavePeriodicidad.Semanal:
                    return "Semanal: 52 o 53 periodos. Cada semana inicia en el día de inicio y termina el día anterior; se paga el primer " +
                           "día de pago posterior al cierre. Cada periodo pertenece al ejercicio en que termina.";
                case ClavePeriodicidad.Catorcenal:
                    return "Catorcenal: 26 periodos de 14 días que continúan el calendario del ejercicio anterior; se paga el primer día de pago posterior al cierre.";
                case ClavePeriodicidad.Quincenal:
                    return "Quincenal: 24 periodos exactos. 1ra quincena del día 1 al 15 (inicio de mes) y 2da del 16 al último día real del mes " +
                           "(fin de mes: 28, 29, 30 o 31). Se paga el último día de cada quincena.";
                case ClavePeriodicidad.Mensual:
                    return "Mensual: 12 periodos, del día 1 al último día real de cada mes. Se paga el último día del mes.";
                case ClavePeriodicidad.Decenal:
                    return "Decenal: 36 periodos (1-10, 11-20 y 21-fin de mes). Se paga el último día de cada periodo.";
                default:
                    return "La generación automática no está disponible para esta periodicidad.";
            }
        }

        private void ActualizarDiaFin()
        {
            byte? inicio = AyudaCombos.Dia(CmbDiaInicio);
            AyudaCombos.SeleccionarDia(CmbDiaFin, inicio.HasValue ? (byte?)GeneradorPeriodos.DiaFinSemana(inicio.Value) : null);
        }

        private void CargarPeriodos()
        {
            int empresaId = EmpresaSeleccionada();
            ItemCatalogo tipo = PeriodicidadSeleccionada();
            if (empresaId <= 0 || tipo == null)
            {
                return;
            }

            int anio = (int)NudEjercicio.Value;
            List<PeriodoResumen> periodos = _periodoBll.ListarPorEmpresaTipo(empresaId, tipo.Id, anio);
            DgvPeriodos.DataSource = periodos;
            DgvPeriodos.ClearSelection();

            LblResultado.Text = periodos.Count == 0
                ? "No hay periodos generados para el ejercicio " + anio + ". Use 'Generar periodos del ejercicio'."
                : string.Format("Ejercicio {0}: {1} periodos de {2}  |  {3} con días festivos ({4} festivos vinculados)  |  {5} abiertos",
                    anio, periodos.Count, tipo.Descripcion, periodos.Count(p => p.TotalFestivos > 0), periodos.Sum(p => p.TotalFestivos),
                    periodos.Count(p => p.EstaAbierto));
            string aviso = AdvertenciaPagoFueraEjercicio(periodos);
            if (aviso.Length > 0) LblResultado.Text += Environment.NewLine + aviso;
        }

        private static string AdvertenciaPagoFueraEjercicio(IEnumerable<PeriodoResumen> periodos)
        {
            int total = periodos.Count(p => p.EstaAbierto && p.FechaPago.Year != p.Anio);
            return total == 0 ? string.Empty : "Atención: " + total +
                " periodo(s) abierto(s) tienen pago en otro ejercicio; ese cálculo aún no está habilitado.";
        }

        private EmpresaPeriodicidad LeerConfiguracion()
        {
            return new EmpresaPeriodicidad
            {
                EmpresaId = EmpresaSeleccionada(),
                PeriodicidadPagoId = PeriodicidadSeleccionada() == null ? 0 : PeriodicidadSeleccionada().Id,
                DiaInicio = AyudaCombos.Dia(CmbDiaInicio),
                DiaPago = AyudaCombos.Dia(CmbDiaPago),
                DiaDescanso = AyudaCombos.Dia(CmbDiaDescanso),
                CalculaSeptimoDia = ChkCalculaSeptimo.Checked
            };
        }

        private void CmbTipoPeriodo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_cargando)
            {
                return;
            }

            try
            {
                CargarConfiguracion();
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, Titulo);
            }
        }

        private void NudEjercicio_ValueChanged(object sender, EventArgs e)
        {
            if (_cargando)
            {
                return;
            }

            try
            {
                CargarPeriodos();
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, Titulo);
            }
        }

        private void CmbDiaInicio_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_cargando)
            {
                ActualizarDiaFin();
            }
        }

        private void BtnGuardarConfig_Click(object sender, EventArgs e)
        {
            try
            {
                _periodoBll.GuardarConfiguracion(LeerConfiguracion());
                Mensajes.Informacion("La configuración se guardó. Los periodos ya generados no cambian hasta que vuelva a generar el ejercicio.", Titulo);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, Titulo);
            }
        }

        private void BtnGenerar_Click(object sender, EventArgs e)
        {
            try
            {
                ItemCatalogo tipo = PeriodicidadSeleccionada();
                if (EmpresaSeleccionada() <= 0 || tipo == null)
                {
                    Mensajes.Advertencia("Seleccione una periodicidad de la empresa.", Titulo);
                    return;
                }

                int anio = (int)NudEjercicio.Value;
                if (!Mensajes.Confirmar("Se generarán todos los periodos " + tipo.Descripcion.ToLowerInvariant() + " del ejercicio " + anio +
                                        " con la configuración mostrada y se vincularán sus días festivos.\n\n" +
                                        "Los periodos con prenómina iniciada, capturas, recibos o ya procesados no se modifican. ¿Desea continuar?", Titulo))
                {
                    return;
                }

                Cursor = Cursors.WaitCursor;
                _periodoBll.GuardarConfiguracion(LeerConfiguracion());
                ResultadoGeneracionPeriodos r = _periodoBll.GenerarEjercicio(EmpresaSeleccionada(), tipo.Id, anio);
                CargarPeriodos();

                string mensaje = string.Format(
                    "Ejercicio {0}: {1} periodos.\n\nNuevos: {2}\nActualizados: {3}\nOmitidos (en proceso o con capturas): {4}\nDías festivos vinculados: {5}",
                    r.Anio, r.TotalPeriodos, r.Creados, r.Actualizados, r.Omitidos, r.FestivosVinculados);
                string aviso = AdvertenciaPagoFueraEjercicio((List<PeriodoResumen>)DgvPeriodos.DataSource);
                if (aviso.Length > 0) Mensajes.Advertencia(mensaje + "\n\n" + aviso, Titulo);
                else Mensajes.Informacion(mensaje, Titulo);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, Titulo);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void TabConfig_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                // Al volver a la pestaña de periodos se refleja cualquier cambio en el catálogo de festivos
                if (TabConfig.SelectedTab == TabPeriodos && !_cargando)
                {
                    CargarPeriodos();
                }
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, Titulo);
            }
        }

        #endregion

        #region Días festivos

        private void CargarFestivos()
        {
            int empresaId = EmpresaSeleccionada();
            DgvFestivos.DataSource = _festivoBll.Listar((int)NudAnioFestivo.Value, empresaId);
            DgvFestivos.ClearSelection();
        }

        private DiaFestivoListado FestivoSeleccionado()
        {
            return DgvFestivos.SelectedRows.Count == 0 ? null : DgvFestivos.SelectedRows[0].DataBoundItem as DiaFestivoListado;
        }

        private void NudAnioFestivo_ValueChanged(object sender, EventArgs e)
        {
            if (_cargando)
            {
                return;
            }

            try
            {
                CargarFestivos();
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, Titulo);
            }
        }

        private void CmbTipoFestivo_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarDestinoFestivo();
        }

        private void ActualizarDestinoFestivo()
        {
            LblEmpresaDestinoFestivo.Text = AyudaCombos.Id(CmbTipoFestivo) == TipoFestivoEmpresa
                ? SesionActual.NombreEmpresa : "Todas las empresas (festivo de ley)";
        }

        private void BtnGenerarLey_Click(object sender, EventArgs e)
        {
            try
            {
                int anio = (int)NudAnioFestivo.Value;
                int total = _festivoBll.GenerarFestivosLey(anio);
                CargarFestivos();
                Mensajes.Informacion("El año " + anio + " tiene " + total + " día(s) festivo(s) de ley. Solo se actualizaron periodos sin capturas.", Titulo);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, Titulo);
            }
        }

        private void BtnAgregarFestivo_Click(object sender, EventArgs e)
        {
            try
            {
                string tipo = AyudaCombos.Id(CmbTipoFestivo) == TipoFestivoEmpresa ? TipoDiaFestivo.Empresa : TipoDiaFestivo.Ley;
                int empresaId = EmpresaSeleccionada();
                _festivoBll.Agregar(DtpFechaFestivo.Value, TxtDescripcionFestivo.Text, tipo,
                    tipo == TipoDiaFestivo.Empresa ? (int?)empresaId : null);

                TxtDescripcionFestivo.Clear();
                if ((int)NudAnioFestivo.Value != DtpFechaFestivo.Value.Year)
                {
                    NudAnioFestivo.Value = DtpFechaFestivo.Value.Year;
                }
                else
                {
                    CargarFestivos();
                }
                Mensajes.Informacion("El día festivo se agregó. Solo se vinculó a periodos sin capturas.", Titulo);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, Titulo);
            }
        }

        private void BtnCambiarEstadoFestivo_Click(object sender, EventArgs e)
        {
            try
            {
                DiaFestivoListado festivo = FestivoSeleccionado();
                if (festivo == null)
                {
                    Mensajes.Advertencia("Seleccione un día festivo de la lista.", Titulo);
                    return;
                }

                _festivoBll.CambiarEstado(festivo.DiaFestivoId, !festivo.Activo);
                CargarFestivos();
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, Titulo);
            }
        }

        private void DgvFestivos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DiaFestivoListado festivo = DgvFestivos.Rows[e.RowIndex].DataBoundItem as DiaFestivoListado;
            if (festivo != null && !festivo.Activo)
            {
                e.CellStyle.ForeColor = Color.Gray;
            }
        }

        #endregion
    }
}
