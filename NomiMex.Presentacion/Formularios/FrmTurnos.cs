using NomiMex.Entidades.Constantes;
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
                AyudaCombos.CargarCatalogo(cmbJornada, _bll.ListarJornadas());
                AyudaCombos.CargarCatalogo(cmbPeriodicidad, _bll.ListarPeriodicidades());
                Cargar();
                Limpiar();
            }
            catch (Exception ex) { Enabled = false; Mensajes.Mostrar(ex, "Turnos"); }
        }

        private void Cargar()
        {
            dgvTurnos.DataSource = _bll.Listar();
            dgvTurnos.ClearSelection();
        }

        private void Limpiar()
        {
            _turnoId = 0;
            txtDescripcion.Clear();
            nudHoras.Value = 8m;
            txtInicio.Clear();
            txtFin.Clear();
            chkActivo.Checked = true;
            AyudaCombos.SeleccionarId(cmbJornada, null);
            AyudaCombos.SeleccionarId(cmbPeriodicidad, null);
            dgvTurnos.ClearSelection();
        }

        private void GridTurnos_SelectionChanged(object sender, EventArgs e)
        {
            CatTurno turno = dgvTurnos.SelectedRows.Count == 0 ? null : dgvTurnos.SelectedRows[0].DataBoundItem as CatTurno;
            if (turno == null) return;
            _turnoId = turno.TurnoId;
            txtDescripcion.Text = turno.Descripcion;
            nudHoras.Value = turno.Horas;
            txtInicio.Text = MostrarHora(turno.HoraInicio);
            txtFin.Text = MostrarHora(turno.HoraFin);
            chkActivo.Checked = turno.Activo;
            AyudaCombos.SeleccionarId(cmbJornada, turno.TipoJornadaId);
            AyudaCombos.SeleccionarId(cmbPeriodicidad, turno.PeriodicidadPagoId);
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

        private void btnNuevo_Click(object sender, EventArgs e)
        {

            if (!Permisos.Verificar(ModuloSistema.Configuracion, AccionSistema.Escribir, "Turnos")) return;
            Limpiar();
            txtDescripcion.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {

            if (!Permisos.Verificar(ModuloSistema.Configuracion, AccionSistema.Escribir, "Turnos")) return;
            try
            {
                if (_turnoId > 0 && !Mensajes.Confirmar(
                    "Los turnos son globales. Los cambios afectan a todos los empleados que usan este turno. ¿Continuar?", "Turnos"))
                    return;
                _bll.Guardar(new CatTurno
                {
                    TurnoId = _turnoId,
                    Descripcion = txtDescripcion.Text,
                    Horas = nudHoras.Value,
                    TipoJornadaId = AyudaCombos.Id(cmbJornada),
                    PeriodicidadPagoId = AyudaCombos.Id(cmbPeriodicidad),
                    HoraInicio = LeerHora(txtInicio.Text, "Hora de inicio"),
                    HoraFin = LeerHora(txtFin.Text, "Hora de fin"),
                    Activo = chkActivo.Checked
                });
                Cargar();
                Limpiar();
                Mensajes.Informacion("Turno guardado.", "Turnos");
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Turnos"); }
        }
    }
}
