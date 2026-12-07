using NomiMex.Entidades.Documentos;
using NomiMex.Entidades.Vistas;
using NomiMex.Negocio;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;

namespace NomiMex.Presentacion.Formularios
{
    public partial class FrmDocRecibos : Form
    {
        private readonly EmpresaBLL _empresaBll = new EmpresaBLL();
        private readonly ReciboBLL _reciboBll = new ReciboBLL();

        private List<ReciboListado> _recibos = new List<ReciboListado>();
        private ReciboImpresion _reciboImpresion;
        private bool _cargando;
        private int _empresaId;

        public FrmDocRecibos()
        {
            InitializeComponent();
            Icon = Marca.Icono;
        }

        private void FrmDocRecibos_Load(object sender, EventArgs e)
        {
            try
            {
                _empresaId = SesionActual.ExigirEmpresaSeleccionada();
                new PrerrequisitosNomina().ExigirEmpresaActiva(_empresaId);
                LblEmpresaActual.Text = SesionActual.NombreEmpresa;

                _cargando = true;
                AyudaCombos.CargarCatalogo(CmbTipoPeriodo, new List<ItemCatalogo>());
                _cargando = false;

                CargarPeriodicidades();
                CargarPeriodos();
            }
            catch (Exception ex)
            {
                _cargando = false;
                Enabled = false;
                Mensajes.Mostrar(ex, "Recibos de nómina");
            }
        }

        // Solo se ofrecen las periodicidades asignadas a la empresa (sin selección = todas)
        private void CargarPeriodicidades()
        {
            int empresaId = _empresaId;
            _cargando = true;
            AyudaCombos.CargarCatalogo(CmbTipoPeriodo, _empresaBll.ListarPeriodicidadesItems(empresaId));
            _cargando = false;
        }

        private void CargarPeriodos()
        {
            int empresaId = _empresaId;
            SesionActual.ExigirEmpresa(empresaId);
            List<PeriodoResumen> periodos = _reciboBll.ListarPeriodosConRecibos(empresaId, AyudaCombos.Id(CmbTipoPeriodo));

            _cargando = true;
            CmbPeriodo.DisplayMember = "Descripcion";
            CmbPeriodo.ValueMember = "PeriodoId";
            CmbPeriodo.DataSource = periodos;
            CmbPeriodo.SelectedIndex = periodos.Count > 0 ? 0 : -1;
            _cargando = false;

            CargarRecibos();
        }

        private void CargarRecibos()
        {
            PeriodoResumen periodo = CmbPeriodo.SelectedItem as PeriodoResumen;
            if (periodo != null) SesionActual.ExigirEmpresa(periodo.EmpresaId);
            _recibos = periodo == null ? new List<ReciboListado>() : _reciboBll.ListarPorPeriodo(periodo.PeriodoId);
            AplicarFiltro();
        }

        private void AplicarFiltro()
        {
            List<ReciboListado> filtrados = _reciboBll.Filtrar(_recibos, TxtBuscar.Text);
            DgvRecibos.DataSource = filtrados;
            DgvRecibos.ClearSelection();
            DgvDetalle.DataSource = new List<DocReciboDetalle>();
            LblDatosRecibo.Text = "Seleccione un recibo para ver su detalle.";

            LblTotales.Text = string.Format("{0} recibo(s)   Percepciones: {1:C2}   Deducciones: {2:C2}   Neto: {3:C2}",
                filtrados.Count, filtrados.Sum(r => r.TotalPercepciones), filtrados.Sum(r => r.TotalDeducciones), filtrados.Sum(r => r.NetoPagar));
            ActualizarBotones();
        }

        private void ActualizarBotones()
        {
            bool haySeleccion = ReciboSeleccionado() != null;
            BtnVistaPrevia.Enabled = haySeleccion;
            BtnImprimir.Enabled = haySeleccion;
        }

        private ReciboListado ReciboSeleccionado()
        {
            if (DgvRecibos.CurrentRow == null || !DgvRecibos.CurrentRow.Selected)
            {
                return null;
            }
            return DgvRecibos.CurrentRow.DataBoundItem as ReciboListado;
        }

        private void CmbTipoPeriodo_SelectedIndexChanged(object sender, EventArgs e)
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
                Mensajes.Mostrar(ex, "Recibos de nómina");
            }
        }

        private void CmbPeriodo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_cargando)
            {
                return;
            }

            try
            {
                CargarRecibos();
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Recibos de nómina");
            }
        }

        private void TxtBuscar_TextChanged(object sender, EventArgs e)
        {
            try
            {
                AplicarFiltro();
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Recibos de nómina");
            }
        }

        private void DgvRecibos_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                ReciboListado recibo = ReciboSeleccionado();
                ActualizarBotones();
                if (recibo == null)
                {
                    return;
                }

                DgvDetalle.DataSource = _reciboBll.ListarDetalle(recibo.ReciboId);
                LblDatosRecibo.Text = string.Format("{0} - {1}{2}{3} / {4}{2}Percepciones {5:C2}  Deducciones {6:C2}{2}Neto a pagar {7:C2}",
                    recibo.NumeroEmpleado, recibo.NombreEmpleado, Environment.NewLine, recibo.Puesto, recibo.Departamento,
                    recibo.TotalPercepciones, recibo.TotalDeducciones, recibo.NetoPagar);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Recibos de nómina");
            }
        }

        private void BtnVistaPrevia_Click(object sender, EventArgs e)
        {
            try
            {
                if (!CargarReciboSeleccionado())
                {
                    return;
                }
                ppdRecibo.ShowDialog(this);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Vista previa del recibo");
            }
        }

        private void BtnImprimir_Click(object sender, EventArgs e)
        {
            try
            {
                if (!CargarReciboSeleccionado())
                {
                    return;
                }

                if (pdgRecibo.ShowDialog(this) == DialogResult.OK)
                {
                    prnRecibo.Print();
                }
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Impresión del recibo");
            }
        }

        private bool CargarReciboSeleccionado()
        {
            ReciboListado recibo = ReciboSeleccionado();
            if (recibo == null)
            {
                Mensajes.Advertencia("Seleccione un recibo de la lista.", "Recibos de nómina");
                return false;
            }

            _reciboImpresion = _reciboBll.ObtenerRecibo(recibo.ReciboId);
            return true;
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            ReciboImpresion r = _reciboImpresion;
            if (r == null)
            {
                e.Cancel = true;
                return;
            }

            ImpresorRecibo.Dibujar(e, r);
        }
    }
}
