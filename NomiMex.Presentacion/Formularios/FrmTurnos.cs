using System;
using System.Globalization;
using System.Windows.Forms;
using NomiMex.Entidades.Catalogos;
using NomiMex.Negocio;

namespace NomiMex.Presentacion.Formularios
{
    internal partial class FrmTurnos : Form
    {
        private readonly TurnoBLL _bll = new TurnoBLL();
        private int _turnoId;

        public FrmTurnos()
        {
            InitializeComponent();
            Icon = Marca.Icono;
        }

        private void FrmTurnos_Load(object sender, EventArgs e)
        {
            try
            {
                AyudaCombos.CargarCatalogo(CmbJornada, _bll.ListarJornadas());
                AyudaCombos.CargarCatalogo(CmbPeriodicidad, _bll.ListarPeriodicidades());
                Cargar();
                Limpiar();
            }
            catch (Exception ex) { Enabled = false; Mensajes.Mostrar(ex, "Turnos"); }
        }

        private void Cargar()
        {
            DgvTurnos.DataSource = _bll.Listar();
            DgvTurnos.ClearSelection();
        }

        private void Limpiar()
        {
            _turnoId = 0;
            TxtDescripcion.Clear();
            NudHoras.Value = 8m;
            TxtInicio.Clear();
            TxtFin.Clear();
            ChkActivo.Checked = true;
            AyudaCombos.SeleccionarId(CmbJornada, null);
            AyudaCombos.SeleccionarId(CmbPeriodicidad, null);
            DgvTurnos.ClearSelection();
        }

        private void GridTurnos_SelectionChanged(object sender, EventArgs e)
        {
            CatTurno turno = DgvTurnos.SelectedRows.Count == 0 ? null : DgvTurnos.SelectedRows[0].DataBoundItem as CatTurno;
            if (turno == null) return;
            _turnoId = turno.TurnoId;
            TxtDescripcion.Text = turno.Descripcion;
            NudHoras.Value = turno.Horas;
            TxtInicio.Text = MostrarHora(turno.HoraInicio);
            TxtFin.Text = MostrarHora(turno.HoraFin);
            ChkActivo.Checked = turno.Activo;
            AyudaCombos.SeleccionarId(CmbJornada, turno.TipoJornadaId);
            AyudaCombos.SeleccionarId(CmbPeriodicidad, turno.PeriodicidadPagoId);
        }

        private static string MostrarHora(TimeSpan? hora)
        {
            if (!hora.HasValue) return "";
            return hora.Value.Ticks % TimeSpan.TicksPerMinute == 0
                ? hora.Value.ToString(@"hh\:mm")
                : hora.Value.ToString(@"hh\:mm\:ss\.fffffff");
        }

        private static TimeSpan? LeerHora(string texto, string nombre)
        {
            texto = texto.Trim();
            if (texto.Length == 0) return null;
            TimeSpan valor;
            if (!TimeSpan.TryParseExact(texto, new[] { @"hh\:mm", @"hh\:mm\:ss", @"hh\:mm\:ss\.fffffff" },
                    CultureInfo.InvariantCulture, out valor) ||
                valor < TimeSpan.Zero || valor >= TimeSpan.FromDays(1))
                throw new ExcepcionNegocio(nombre + ": use una hora de 24 horas en formato HH:mm o HH:mm:ss.fffffff.");
            return valor;
        }

        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            Limpiar();
            TxtDescripcion.Focus();
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_turnoId > 0 && !Mensajes.Confirmar(
                    "Los turnos son globales. Los cambios afectan a todos los empleados que usan este turno. ¿Continuar?", "Turnos"))
                    return;
                _bll.Guardar(new CatTurno
                {
                    TurnoId = _turnoId,
                    Descripcion = TxtDescripcion.Text,
                    Horas = NudHoras.Value,
                    TipoJornadaId = AyudaCombos.Id(CmbJornada),
                    PeriodicidadPagoId = AyudaCombos.Id(CmbPeriodicidad),
                    HoraInicio = LeerHora(TxtInicio.Text, "Hora de inicio"),
                    HoraFin = LeerHora(TxtFin.Text, "Hora de fin"),
                    Activo = ChkActivo.Checked
                });
                Cargar();
                Limpiar();
                Mensajes.Informacion("Turno guardado.", "Turnos");
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Turnos"); }
        }
    }
}
