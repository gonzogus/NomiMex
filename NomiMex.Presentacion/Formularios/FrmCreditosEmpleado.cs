using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Vistas;
using NomiMex.Negocio;
using System;
using System.Windows.Forms;

namespace NomiMex.Presentacion.Formularios
{
    public partial class FrmCreditosEmpleado : Form
    {
        private const string Titulo = "Créditos y préstamos";
        private readonly int _empleadoId;
        private readonly string _nombreEmpleado;
        private readonly CreditoEmpleadoBLL _bll = new CreditoEmpleadoBLL();

        public FrmCreditosEmpleado(int empleadoId, string nombreEmpleado)
        {
            InitializeComponent();
            Icon = Marca.Icono;
            _empleadoId = empleadoId;
            _nombreEmpleado = nombreEmpleado;
        }

        private void FrmCreditosEmpleado_Load(object sender, EventArgs e)
        {
            try
            {
                SesionActual.ExigirEmpresaSeleccionada();
                lblEmpleado.Text = SesionActual.NombreEmpresa + " — " + _nombreEmpleado;
                cmbTipo.SelectedIndex = 0;
                cmbModalidad.SelectedIndex = 0;
                btnRegistrar.Enabled = ControlAcceso.Puede(ModuloSistema.Empleados, AccionSistema.Escribir);
                CargarDatos();
            }
            catch (Exception ex)
            {
                Enabled = false;
                Mensajes.Mostrar(ex, Titulo);
            }
        }

        private void CargarDatos()
        {
            dgvCreditos.DataSource = _bll.Listar(_empleadoId);
            dgvAmortizaciones.DataSource = _bll.ListarAmortizaciones(_empleadoId);
        }

        private void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            string tipo = cmbTipo.SelectedItem as string;
            bool infonavit = tipo == "INFONAVIT";
            bool prestamo = tipo == "PRESTAMO";
            txtNumero.Enabled = !prestamo;
            cmbModalidad.Enabled = infonavit;
            nudOriginal.Enabled = !infonavit;
            nudPeriodos.Enabled = prestamo;
            chkFechaFin.Enabled = !prestamo;
            if (prestamo) chkFechaFin.Checked = false;
            dtpFechaFin.Enabled = chkFechaFin.Enabled && chkFechaFin.Checked;
            lblDescuento.Text = infonavit ? "Dato del aviso (cuota / % / VSM):" : "Descuento por periodo:";
            chkFechaFin.Text = infonavit ? "Fecha final del aviso" : "Fecha estimada de pago";
        }

        private void chkFechaFin_CheckedChanged(object sender, EventArgs e)
        {
            dtpFechaFin.Enabled = chkFechaFin.Enabled && chkFechaFin.Checked;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            string tipo = cmbTipo.SelectedItem as string;
            var credito = new CreditoEmpleado
            {
                EmpleadoId = _empleadoId,
                Tipo = tipo,
                Numero = txtNumero.Text,
                Modalidad = cmbModalidad.SelectedItem as string,
                MontoOriginal = tipo == "INFONAVIT" ? (decimal?)null : nudOriginal.Value,
                Saldo = nudSaldo.Value,
                Descuento = nudDescuento.Value,
                FechaInicio = dtpInicio.Value.Date,
                FechaFin = chkFechaFin.Checked ? (DateTime?)dtpFechaFin.Value.Date : null,
                NumeroPeriodos = tipo == "PRESTAMO" && nudPeriodos.Value > 0 ? (int?)nudPeriodos.Value : null
            };
            if (!Mensajes.Confirmar(
                "Revise el aviso o convenio y la fecha de inicio. INFONAVIT se prorratea por días de vigencia; " +
                "FONACOT y préstamos aplican su abono completo desde el periodo que contiene la fecha de inicio. " +
                "El saldo INFONAVIT es solo seguimiento interno, no el saldo oficial. ¿Registrar el crédito?",
                Titulo))
                return;

            try
            {
                _bll.Registrar(credito);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, Titulo);
                return;
            }

            Mensajes.Informacion("Crédito registrado. Recargue la prenómina para aplicar los datos vigentes.", Titulo);
            try
            {
                CargarDatos();
                txtNumero.Clear();
                nudOriginal.Value = 0;
                nudSaldo.Value = 0;
                nudDescuento.Value = 0;
                nudPeriodos.Value = 0;
            }
            catch (Exception ex)
            {
                btnRegistrar.Enabled = false;
                Mensajes.Mostrar(ex, Titulo);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private CreditoEmpleado CreditoSeleccionado()
        {
            return dgvCreditos.CurrentRow == null ? null : dgvCreditos.CurrentRow.DataBoundItem as CreditoEmpleado;
        }

        private void dgvCreditos_SelectionChanged(object sender, EventArgs e)
        {
            CreditoEmpleado credito = CreditoSeleccionado();
            bool escribir = ControlAcceso.Puede(ModuloSistema.Empleados, AccionSistema.Escribir);
            bool activo = credito != null && credito.Estatus == "ACTIVO";
            btnModificar.Enabled = escribir && activo;
            btnSuspender.Enabled = escribir && activo;
            btnReanudar.Enabled = escribir && credito != null && credito.Estatus == "SUSPENDIDO";
            if (credito == null) return;
            cmbTipo.SelectedItem = credito.Tipo;
            if (credito.Modalidad != null) cmbModalidad.SelectedItem = credito.Modalidad;
            nudDescuento.Value = Math.Min(nudDescuento.Maximum, Math.Max(nudDescuento.Minimum, credito.Descuento));
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            CreditoEmpleado credito = CreditoSeleccionado();
            if (credito == null) return;
            var cambio = new CreditoEmpleado
            {
                EmpleadoId = _empleadoId,
                CreditoId = credito.CreditoId,
                Tipo = credito.Tipo,
                Modalidad = credito.Tipo == "INFONAVIT" ? cmbModalidad.SelectedItem as string : null,
                Descuento = nudDescuento.Value
            };
            if (!Mensajes.Confirmar("El nuevo descuento de " + credito.Tipo + " aplicará desde el siguiente cálculo de nómina; " +
                "los recibos cerrados no cambian. ¿Continuar?", Titulo))
                return;
            Aplicar(() => _bll.Modificar(cambio), "Descuento actualizado.");
        }

        private void btnSuspender_Click(object sender, EventArgs e)
        {
            CreditoEmpleado credito = CreditoSeleccionado();
            if (credito == null) return;
            string detalle = credito.Tipo == "INFONAVIT"
                ? "La retención termina el día anterior a la fecha efectiva y el periodo que la contiene se prorratea."
                : credito.Tipo == "FONACOT" ? "El abono deja de descontarse desde el siguiente cálculo; puede reanudarse."
                : "El préstamo se cancelará y no podrá reanudarse.";
            if (!Mensajes.Confirmar(detalle + " ¿Suspender a partir del " + dtpEfectiva.Value.ToShortDateString() + "?", Titulo))
                return;
            DateTime fecha = dtpEfectiva.Value.Date;
            Aplicar(() => _bll.Suspender(credito.Tipo, credito.CreditoId, _empleadoId, fecha), "Crédito suspendido.");
        }

        private void btnReanudar_Click(object sender, EventArgs e)
        {
            CreditoEmpleado credito = CreditoSeleccionado();
            if (credito == null) return;
            if (!Mensajes.Confirmar("¿Reanudar " + credito.Tipo + " a partir del " + dtpEfectiva.Value.ToShortDateString() + "?", Titulo))
                return;
            DateTime fecha = dtpEfectiva.Value.Date;
            Aplicar(() => _bll.Reanudar(credito.Tipo, credito.CreditoId, _empleadoId, fecha), "Crédito reanudado.");
        }

        private void Aplicar(Action accion, string exito)
        {
            try
            {
                accion();
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, Titulo);
                return;
            }
            Mensajes.Informacion(exito + " Recargue la prenómina para aplicar los datos vigentes.", Titulo);
            try
            {
                CargarDatos();
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, Titulo);
            }
        }
    }
}
