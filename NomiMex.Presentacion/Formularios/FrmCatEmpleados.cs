using NomiMex.Entidades.Catalogos;
using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Relaciones;
using NomiMex.Entidades.Vistas;
using NomiMex.Negocio;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace NomiMex.Presentacion.Formularios
{
    public partial class FrmCatEmpleados : Form
    {
        private enum ModoFormulario
        {
            Visualizacion,
            Nuevo,
            Edicion
        }

        private readonly EmpleadoBLL _empleadoBll = new EmpleadoBLL();
        private readonly EmpresaBLL _empresaBll = new EmpresaBLL();
        private readonly CatalogoBLL _catalogoBll = new CatalogoBLL();
        private readonly EstadoBLL _estadoBll = new EstadoBLL();
        private readonly PuestoBLL _puestoBll = new PuestoBLL();
        private readonly DepartamentoBLL _departamentoBll = new DepartamentoBLL();
        private readonly CentroCostoBLL _centroCostoBll = new CentroCostoBLL();
        private readonly TurnoBLL _turnoBll = new TurnoBLL();
        private readonly ConceptoIncidenciaBLL _incidenciaFijaBll = new ConceptoIncidenciaBLL();

        private int _incidenciaFijaId;
        private bool _baseSeleccionada;
        private DataGridView _gridFijasActivo;
        private bool _sincronizandoSeleccionFija;
        private List<EmpleadoListado> _empleados = new List<EmpleadoListado>();
        private int _empresaId;
        private List<ItemCatalogo> _puestosTodos = new List<ItemCatalogo>();
        private List<ItemCatalogo> _departamentosTodos = new List<ItemCatalogo>();
        private List<ItemCatalogo> _centrosCostoTodos = new List<ItemCatalogo>();
        private List<ItemCatalogo> _turnosTodos = new List<ItemCatalogo>();
        private List<ItemCatalogo> _periodicidadesTodas = new List<ItemCatalogo>();
        private List<ItemCatalogo> _bancosTodos = new List<ItemCatalogo>();
        private List<ItemCatalogo> _formasPagoTodas = new List<ItemCatalogo>();
        private int _empleadoIdSeleccionado;
        private bool _regimenAnteriorAsimilado06;
        private bool _cuentaActiva;
        private ModoFormulario _modoActual = ModoFormulario.Visualizacion;

        private bool EnEdicion => _modoActual == ModoFormulario.Nuevo || _modoActual == ModoFormulario.Edicion;

        public FrmCatEmpleados()
        {
            InitializeComponent();
            Icon = Marca.Icono;
        }

        private void FrmCatEmpleados_Load(object sender, EventArgs e)
        {
            try
            {
                _empresaId = SesionActual.ExigirEmpresaSeleccionada();
                new PrerrequisitosNomina().ExigirEmpresaActiva(_empresaId);
                lblEmpresaActual.Text = SesionActual.NombreEmpresa;
                lblEmpresaFiltro.Text = SesionActual.NombreEmpresa;
                CargarCombos();
                cmbTipoRegimen.SelectedIndexChanged += cmbTipoRegimen_SelectedIndexChanged;
                CargarEmpleados();
                SeleccionarPrimerEmpleadoOVacio();
            }
            catch (Exception ex)
            {
                Enabled = false;
                Mensajes.Mostrar(ex, "Catálogo de empleados");
            }
        }

        private void CargarPeriodicidadesEmpresa()
        {
            _periodicidadesTodas = _empresaBll.ListarPeriodicidadesItems(_empresaId, false);
            MostrarPeriodicidades(null);
            List<ItemCatalogo> periodicidades = _periodicidadesTodas
                .Where(p => !p.Descripcion.EndsWith("(inactiva)")).ToList();
            if (periodicidades.Count == 1)
            {
                AyudaCombos.SeleccionarId(cmbTipoPeriodo, periodicidades[0].Id);
            }
        }

        private void MostrarPeriodicidades(int? seleccionado)
        {
            AyudaCombos.CargarCatalogo(cmbTipoPeriodo,
                _periodicidadesTodas.Where(p => !p.Descripcion.EndsWith("(inactiva)") || p.Id == seleccionado));
            AyudaCombos.SeleccionarId(cmbTipoPeriodo, seleccionado);
            if (seleccionado.HasValue && AyudaCombos.Id(cmbTipoPeriodo) != seleccionado)
                throw new ExcepcionNegocio("La periodicidad del contrato no existe en la configuración de la empresa.");
        }

        // Conserva los puestos y departamentos inactivos para mostrar contratos históricos.
        private void CargarDepartamentosPuestosEmpresa()
        {
            int empresaId = _empresaId;
            _puestosTodos = empresaId > 0
                ? _puestoBll.Listar(empresaId, false)
                    .Select(p => new ItemCatalogo { Id = p.PuestoId, Clave = p.Clave, Descripcion = p.Descripcion + (p.Activo ? string.Empty : " (inactivo)") })
                    .ToList()
                : new List<ItemCatalogo>();
            _departamentosTodos = empresaId > 0
                ? _departamentoBll.Listar(empresaId, false)
                    .Select(d => new ItemCatalogo { Id = d.DepartamentoId, Clave = d.Clave, Descripcion = d.Descripcion + (d.Activo ? string.Empty : " (inactivo)") })
                    .ToList()
                : new List<ItemCatalogo>();
            AyudaCombos.CargarCatalogo(cmbPuesto, _puestosTodos.Where(p => !p.Descripcion.EndsWith("(inactivo)")));
            AyudaCombos.CargarCatalogo(cmbDepartamento, _departamentosTodos.Where(d => !d.Descripcion.EndsWith("(inactivo)")));
            _centrosCostoTodos = _centroCostoBll.Listar(false)
                .Select(c => new ItemCatalogo { Id = c.CentroCostoId, Clave = c.Clave, Descripcion = c.Descripcion + (c.Activo ? string.Empty : " (inactivo)") })
                .ToList();
            AyudaCombos.CargarCatalogo(cmbCentroCosto, _centrosCostoTodos.Where(c => !c.Descripcion.EndsWith("(inactivo)")));
        }

        private void CargarCombos()
        {
            AyudaCombos.CargarTextos(cmbEstatus, _catalogoBll.ListarEstatusEmpleado(), false);
            AyudaCombos.CargarTextos(cmbSexo, _catalogoBll.ListarSexos(), true);
            AyudaCombos.CargarTextos(cmbEstadoCivil, _catalogoBll.ListarEstadosCiviles(), true);

            AyudaCombos.CargarCatalogo(cmbRegimenFiscal, _catalogoBll.ListarRegimenesFiscales());
            AyudaCombos.CargarEstados(cmbEstadoFiscal, _estadoBll.Listar(true));

            AyudaCombos.CargarCatalogo(cmbRiesgo, _catalogoBll.ListarRiesgosPuesto());
            _bancosTodos = _catalogoBll.ListarBancosConInactivos();
            _formasPagoTodas = _catalogoBll.ListarFormasPago();
            MostrarBanco(null);
            MostrarFormasPago(null);

            AyudaCombos.CargarCatalogo(cmbTipoContrato, _catalogoBll.ListarTiposContrato());
            AyudaCombos.CargarCatalogo(cmbTipoRegimen, _catalogoBll.ListarTiposRegimen());
            AyudaCombos.CargarCatalogo(cmbTipoJornada, _catalogoBll.ListarTiposJornada());
            CargarTurnos(null);
            CargarPeriodicidadesEmpresa();
            AyudaCombos.CargarDiasLaborados(cmbDiasSemana, "Según la jornada");
            AyudaCombos.CargarTextos(cmbZonaSMG, _catalogoBll.ListarZonasSMG(), false);

            CargarDepartamentosPuestosEmpresa();
            cmbConceptoFijo.DisplayMember = "Texto";
            cmbConceptoFijo.ValueMember = "ConceptoId";
            ActualizarComboConceptosFijos();
        }

        private void CargarTurnos(int? seleccionado)
        {
            _turnosTodos = _turnoBll.Listar()
                .Select(t => new ItemCatalogo
                {
                    Id = t.TurnoId,
                    Clave = t.TurnoId.ToString(),
                    Descripcion = t.Descripcion + " (" + t.Horas.ToString("0.##") + " h)" +
                        (t.Activo ? "" : " (inactivo)")
                }).ToList();
            MostrarTurnos(seleccionado);
        }

        private void MostrarTurnos(int? seleccionado)
        {
            AyudaCombos.CargarCatalogo(cmbTurno,
                _turnosTodos.Where(t => !t.Descripcion.EndsWith("(inactivo)") || t.Id == seleccionado));
            AyudaCombos.SeleccionarId(cmbTurno, seleccionado);
        }

        private void MostrarBanco(int? seleccionado)
        {
            AyudaCombos.CargarCatalogo(cmbBanco,
                _bancosTodos.Where(b => !b.Descripcion.EndsWith("(inactivo)") || b.Id == seleccionado));
            AyudaCombos.SeleccionarId(cmbBanco, seleccionado);
            if (seleccionado.HasValue && AyudaCombos.Id(cmbBanco) != seleccionado)
                throw new ExcepcionNegocio("El banco de la cuenta no existe en el catálogo SAT.");
        }

        private void MostrarFormasPago(string seleccionada)
        {
            var opciones = new List<ItemCatalogo> { new ItemCatalogo { Clave = string.Empty, Descripcion = "(Sin especificar)" } };
            opciones.AddRange(_formasPagoTodas.Where(f => !f.Descripcion.EndsWith("(inactivo)") || f.Clave == seleccionada));
            cmbFormaPago.DataSource = null;
            cmbFormaPago.DisplayMember = "Texto";
            cmbFormaPago.ValueMember = "Clave";
            cmbFormaPago.DataSource = opciones;
            AyudaCombos.SeleccionarClave(cmbFormaPago, seleccionada);
            if (!string.IsNullOrEmpty(seleccionada) && AyudaCombos.Clave(cmbFormaPago) != seleccionada)
                throw new ExcepcionNegocio("La forma de pago de la cuenta no existe en el catálogo SAT.");
        }

        private void btnCatalogoTurnos_Click(object sender, EventArgs e)
        {
            try
            {
                ControlAcceso.Exigir(ModuloSistema.Configuracion, AccionSistema.Escribir);
                int? seleccionado = AyudaCombos.Id(cmbTurno);
                using (var formulario = new FrmTurnos())
                    formulario.ShowDialog(this);
                CargarTurnos(seleccionado);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Turnos"); }
        }

        // El combo "Concepto SAT" muestra solo ingresos (P) o egresos (D) según la sub-pestaña activa (Percepciones/Deducciones).
        private void ActualizarComboConceptosFijos()
        {
            string tipo = tabConceptos.SelectedTab == tabDeduccionesFijas ? "D" : "P";
            cmbConceptoFijo.DataSource = _incidenciaFijaBll.ListarConceptos(tipo);
        }

        private void tabConceptos_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarComboConceptosFijos();
            _sincronizandoSeleccionFija = true;
            try
            {
                dgvIncidenciasFijas.ClearSelection();
                dgvDeduccionesFijas.ClearSelection();
            }
            finally { _sincronizandoSeleccionFija = false; }
            _gridFijasActivo = null;
            LimpiarIncidenciaFija();
        }

        private void CargarEmpleados()
        {
            SesionActual.ExigirEmpresa(_empresaId);
            _empleados = _empleadoBll.Listar(_empresaId, chkSoloActivos.Checked);
            AplicarFiltro();
        }

        private void AplicarFiltro()
        {
            List<EmpleadoListado> filtrados = _empleadoBll.Filtrar(_empleados, txtBuscar.Text);
            dgvEmpleados.DataSource = filtrados;
            lblConteo.Text = filtrados.Count + " de " + _empleados.Count + " registros";
        }

        private void SeleccionarPrimerEmpleadoOVacio()
        {
            if (dgvEmpleados.Rows.Count > 0)
            {
                dgvEmpleados.ClearSelection();
                dgvEmpleados.Rows[0].Selected = true;
                if (dgvEmpleados.Rows[0].DataBoundItem is EmpleadoListado fila)
                {
                    CargarFormulario(_empleadoBll.ObtenerExpediente(fila.EmpleadoId));
                }
            }
            else
            {
                LimpiarFormulario();
            }
            EstablecerModoFormulario(ModoFormulario.Visualizacion);
        }

        private void SeleccionarEmpleadoPorId(int empleadoId)
        {
            for (int i = 0; i < dgvEmpleados.Rows.Count; i++)
            {
                if (dgvEmpleados.Rows[i].DataBoundItem is EmpleadoListado fila && fila.EmpleadoId == empleadoId)
                {
                    dgvEmpleados.ClearSelection();
                    dgvEmpleados.Rows[i].Selected = true;
                    CargarFormulario(_empleadoBll.ObtenerExpediente(empleadoId));
                    EstablecerModoFormulario(ModoFormulario.Visualizacion);
                    return;
                }
            }
            SeleccionarPrimerEmpleadoOVacio();
        }

        private void LimpiarFormulario()
        {
            errValidacion.Clear();
            _empleadoIdSeleccionado = 0;
            _cuentaActiva = false;
            MostrarTurnos(null);
            dgvIncidenciasFijas.DataSource = new List<RelEmpleadoIncidencia>();
            dgvDeduccionesFijas.DataSource = new List<RelEmpleadoIncidencia>();
            _gridFijasActivo = null;
            LimpiarIncidenciaFija();
            CargarExclusionesBase();
            MostrarSituacion();

            txtNumeroEmpleado.Clear();
            AyudaCombos.SeleccionarTexto(cmbEstatus, EstatusEmpleado.Activo);
            txtNombres.Clear();
            txtApellidoPaterno.Clear();
            txtApellidoMaterno.Clear();
            dtpFechaIngreso.Value = DateTime.Today;
            dtpFechaNacimiento.Value = DateTime.Today.AddYears(-30);
            dtpFechaNacimiento.Checked = false;
            AyudaCombos.SeleccionarTexto(cmbSexo, null);
            AyudaCombos.SeleccionarTexto(cmbEstadoCivil, null);
            txtNacionalidad.Text = "MEXICANA";

            txtRFC.Clear();
            txtCURP.Clear();
            AyudaCombos.SeleccionarId(cmbRegimenFiscal, null);
            txtCodigoPostal.Clear();
            AyudaCombos.SeleccionarClave(cmbEstadoFiscal, null);
            txtEmail.Clear();
            txtTelefono.Clear();

            txtNSS.Clear();
            txtSalarioDiario.Clear();
            txtSDI.Clear();
            txtSBC.Clear();
            lblFactor.Text = "Factor de integración: -";
            AyudaCombos.SeleccionarId(cmbRiesgo, null);
            MostrarBanco(null);
            MostrarFormasPago(null);
            txtCLABE.Clear();

            AyudaCombos.SeleccionarId(cmbTipoContrato, null);
            AyudaCombos.SeleccionarId(cmbTipoRegimen, null);
            AyudaCombos.SeleccionarId(cmbTipoJornada, null);
            MostrarPeriodicidades(null);
            AyudaCombos.SeleccionarId(cmbDiasSemana, null);
            AyudaCombos.SeleccionarTexto(cmbZonaSMG, "GENERAL");
            dtpFechaInicioContrato.Value = DateTime.Today;
            AyudaCombos.SeleccionarId(cmbDepartamento, null);
            AyudaCombos.SeleccionarId(cmbCentroCosto, null);
            AyudaCombos.SeleccionarId(cmbPuesto, null);

            dgvEmpleados.ClearSelection();
            tabEmpleado.SelectedIndex = 0;
            ActualizarBotones();
        }

        private void EstablecerModoFormulario(ModoFormulario modo)
        {
            _modoActual = modo;
            bool habilitarCampos = EnEdicion;
            bool puedeEscribir = ControlAcceso.Puede(ModuloSistema.Empleados, AccionSistema.Escribir);
            bool haySeleccion = _empleadoIdSeleccionado > 0;
            bool habilitarProcesos = !habilitarCampos && haySeleccion;

            EnableControles(habilitarCampos);

            btnNuevo.Enabled = !habilitarCampos && puedeEscribir;
            btnGuardar.Enabled = habilitarCampos && puedeEscribir;
            btnEditar.Enabled = !habilitarCampos && haySeleccion && puedeEscribir;
            btnBajaFiniquito.Enabled = !habilitarCampos && haySeleccion && puedeEscribir;
            btnCancelar.Enabled = habilitarCampos;

            btnVacaciones.Enabled = habilitarProcesos;
            btnAguinaldo.Enabled = habilitarProcesos;
            btnCreditos.Enabled = habilitarProcesos;

            lblModo.Text = modo switch
            {
                ModoFormulario.Nuevo => "Nuevo empleado",
                ModoFormulario.Edicion => "Editando empleado",
                _ => haySeleccion ? "Visualizando empleado" : "Sin selección"
            };

            ActualizarBotonesIncidencias();
        }

        private void EnableControles(bool habilitar)
        {
            // Datos generales
            txtNumeroEmpleado.Enabled = habilitar;
            cmbEstatus.Enabled = habilitar;
            txtNombres.Enabled = habilitar;
            txtApellidoPaterno.Enabled = habilitar;
            txtApellidoMaterno.Enabled = habilitar;
            dtpFechaIngreso.Enabled = habilitar;
            dtpFechaNacimiento.Enabled = habilitar;
            cmbSexo.Enabled = habilitar;
            cmbEstadoCivil.Enabled = habilitar;
            txtNacionalidad.Enabled = habilitar;

            // Datos fiscales
            txtRFC.Enabled = habilitar;
            txtCURP.Enabled = habilitar;
            cmbRegimenFiscal.Enabled = habilitar;
            txtCodigoPostal.Enabled = habilitar;
            cmbEstadoFiscal.Enabled = habilitar;
            txtEmail.Enabled = habilitar;
            txtTelefono.Enabled = habilitar;

            // IMSS y salario
            txtNSS.Enabled = habilitar;
            txtSalarioDiario.Enabled = habilitar;
            cmbRiesgo.Enabled = habilitar;
            btnCalcularSDI.Enabled = habilitar;
            cmbBanco.Enabled = habilitar;
            cmbFormaPago.Enabled = habilitar;
            txtCLABE.Enabled = habilitar;

            // Contrato y puesto
            cmbTipoContrato.Enabled = habilitar;
            cmbTipoRegimen.Enabled = habilitar;
            cmbTipoJornada.Enabled = habilitar;
            cmbTurno.Enabled = habilitar;
            btnCatalogoTurnos.Enabled = ControlAcceso.Puede(ModuloSistema.Configuracion, AccionSistema.Escribir);
            cmbTipoPeriodo.Enabled = habilitar;
            cmbZonaSMG.Enabled = habilitar;
            dtpFechaInicioContrato.Enabled = habilitar;
            cmbDepartamento.Enabled = habilitar;
            cmbCentroCosto.Enabled = habilitar;
            cmbPuesto.Enabled = habilitar;
            cmbDiasSemana.Enabled = habilitar;
            btnDiasJornada.Enabled = habilitar;

            // Conceptos base que calcula el trabajador (IMSS, ISR, subsidio): editable al dar de alta o editar.
            chkCalculaIMSS.Enabled = habilitar;
            chkRetieneISR.Enabled = habilitar;
            chkAplicaSubsidio.Enabled = habilitar;
            ActualizarCamposPorRegimen(habilitar);

            // Conceptos / Incidencias fijas (solo aplican si el empleado ya existe guardado)
            bool habilitarFijas = habilitar && _empleadoIdSeleccionado > 0;
            cmbConceptoFijo.Enabled = habilitarFijas;
            nudCantidadFija.Enabled = habilitarFijas;
            txtObservacionesFija.Enabled = habilitarFijas;
            chkActivaFija.Enabled = habilitarFijas;
            dgvIncidenciasFijas.Enabled = _empleadoIdSeleccionado > 0;
            dgvDeduccionesFijas.Enabled = _empleadoIdSeleccionado > 0;
        }

        private void ActualizarBotones()
        {
            EstablecerModoFormulario(_modoActual);
        }

        private void ActualizarBotonesIncidencias()
        {
            bool puedeEscribir = ControlAcceso.Puede(ModuloSistema.Empleados, AccionSistema.Escribir);
            bool puedeEditarFijas = EnEdicion && puedeEscribir && _empleadoIdSeleccionado > 0;

            btnCatalogoSAT.Enabled = puedeEditarFijas;
            btnNuevaFija.Enabled = puedeEditarFijas;
            btnGuardarFija.Enabled = puedeEditarFijas && !_baseSeleccionada;
            btnDesactivarFija.Enabled = puedeEditarFijas && _incidenciaFijaId > 0 && !_baseSeleccionada;
        }

        private EmpleadoExpediente LeerFormulario()
        {
            SesionActual.ExigirEmpresa(_empresaId);
            EmpleadoExpediente x = new EmpleadoExpediente();
            int tipoRegimenId = AyudaCombos.Id(cmbTipoRegimen) ?? 0;

            x.Empleado.EmpleadoId = _empleadoIdSeleccionado;
            x.Empleado.EmpresaId = _empresaId;
            x.Empleado.TurnoId = AyudaCombos.Id(cmbTurno);
            x.Empleado.NumeroEmpleado = txtNumeroEmpleado.Text;
            x.Empleado.Estatus = AyudaCombos.Texto(cmbEstatus);
            x.Empleado.Nombres = txtNombres.Text;
            x.Empleado.ApellidoPaterno = txtApellidoPaterno.Text;
            x.Empleado.ApellidoMaterno = txtApellidoMaterno.Text;
            x.Empleado.FechaIngreso = dtpFechaIngreso.Value.Date;
            x.Empleado.FechaNacimiento = dtpFechaNacimiento.Checked ? dtpFechaNacimiento.Value.Date : (DateTime?)null;
            x.Empleado.Sexo = AyudaCombos.Texto(cmbSexo);
            x.Empleado.EstadoCivil = AyudaCombos.Texto(cmbEstadoCivil);
            x.Empleado.Nacionalidad = txtNacionalidad.Text;

            x.Fiscales.RFC = txtRFC.Text;
            x.Fiscales.CURP = txtCURP.Text;
            x.Fiscales.RegimenFiscalSAT = AyudaCombos.Id(cmbRegimenFiscal) ?? 0;
            x.Fiscales.CodigoPostal = txtCodigoPostal.Text;
            x.Fiscales.ClaveEntidadFederativa = AyudaCombos.Clave(cmbEstadoFiscal);
            x.Fiscales.Email = txtEmail.Text;
            x.Fiscales.Telefono = txtTelefono.Text;

            if (tipoRegimenId == TipoRegimenSat.AsimiladoSociedadCivilId)
                x.Contrato.RemuneracionDiaria = Validador.DecimalRequerido(txtSalarioDiario.Text, "Remuneración diaria");
            else
            {
                x.IMSS.NSS = txtNSS.Text;
                x.IMSS.SalarioDiario = Validador.DecimalRequerido(txtSalarioDiario.Text, "Salario diario");
                x.IMSS.TipoRiesgo = AyudaCombos.Id(cmbRiesgo) ?? 0;
            }

            x.Cuenta.BancoId = AyudaCombos.Id(cmbBanco);
            x.Cuenta.ClaveFormaPago = AyudaCombos.Clave(cmbFormaPago);
            x.Cuenta.CLABE = txtCLABE.Text;

            x.Contrato.TipoContratoId = AyudaCombos.Id(cmbTipoContrato) ?? 0;
            x.Contrato.TipoRegimenId = tipoRegimenId;
            x.Contrato.TipoJornadaId = AyudaCombos.Id(cmbTipoJornada) ?? 0;
            x.Contrato.PeriodicidadPagoId = AyudaCombos.Id(cmbTipoPeriodo) ?? 0;
            x.Contrato.ZonaSMG = AyudaCombos.Texto(cmbZonaSMG);
            x.Contrato.DiasLaboradosSemana = AyudaCombos.Id(cmbDiasSemana);
            x.Contrato.FechaInicio = dtpFechaInicioContrato.Value.Date;
            x.Contrato.DepartamentoId = AyudaCombos.Id(cmbDepartamento);
            x.Contrato.CentroCostoId = AyudaCombos.Id(cmbCentroCosto);
            x.Contrato.PuestoId = AyudaCombos.Id(cmbPuesto);
            return x;
        }

        private void CargarFormulario(EmpleadoExpediente x)
        {
            CatEmpleado e = x.Empleado;
            SesionActual.ExigirEmpresa(e.EmpresaId);
            _empleadoIdSeleccionado = e.EmpleadoId;
            MostrarTurnos(e.TurnoId);

            txtNumeroEmpleado.Text = e.NumeroEmpleado;
            AyudaCombos.SeleccionarTexto(cmbEstatus, e.Estatus);
            txtNombres.Text = e.Nombres;
            txtApellidoPaterno.Text = e.ApellidoPaterno;
            txtApellidoMaterno.Text = e.ApellidoMaterno;
            dtpFechaIngreso.Value = AjustarFecha(dtpFechaIngreso, e.FechaIngreso);
            if (e.FechaNacimiento.HasValue)
            {
                dtpFechaNacimiento.Value = AjustarFecha(dtpFechaNacimiento, e.FechaNacimiento.Value);
                dtpFechaNacimiento.Checked = true;
            }
            else
            {
                dtpFechaNacimiento.Checked = false;
            }
            AyudaCombos.SeleccionarTexto(cmbSexo, e.Sexo);
            AyudaCombos.SeleccionarTexto(cmbEstadoCivil, e.EstadoCivil);
            txtNacionalidad.Text = e.Nacionalidad;

            txtRFC.Text = x.Fiscales.RFC;
            txtCURP.Text = x.Fiscales.CURP;
            AyudaCombos.SeleccionarId(cmbRegimenFiscal, x.Fiscales.RegimenFiscalSAT);
            txtCodigoPostal.Text = x.Fiscales.CodigoPostal;
            AyudaCombos.SeleccionarClave(cmbEstadoFiscal, x.Fiscales.ClaveEntidadFederativa);
            txtEmail.Text = x.Fiscales.Email;
            txtTelefono.Text = x.Fiscales.Telefono;

            txtNSS.Text = x.IMSS.NSS;
            decimal remuneracionDiaria = x.Contrato.TipoRegimenId == TipoRegimenSat.AsimiladoSociedadCivilId
                ? x.Contrato.RemuneracionDiaria ?? x.IMSS.SalarioDiario
                : x.IMSS.SalarioDiario;
            txtSalarioDiario.Text = remuneracionDiaria > 0m ? remuneracionDiaria.ToString("0.00##") : string.Empty;
            txtSDI.Text = x.IMSS.SalarioDiarioIntegrado > 0m ? x.IMSS.SalarioDiarioIntegrado.ToString("N4") : string.Empty;
            txtSBC.Text = x.IMSS.SBC > 0m ? x.IMSS.SBC.ToString("N4") : string.Empty;
            decimal factor = CalculadoraNomina.ObtenerFactorIntegracion(x.IMSS.SalarioDiario, x.IMSS.SalarioDiarioIntegrado);
            lblFactor.Text = "Factor de integración: " + (factor > 0m ? factor.ToString("0.000000") : "-");
            AyudaCombos.SeleccionarId(cmbRiesgo, x.IMSS.TipoRiesgo);
            _cuentaActiva = x.Cuenta.Activa;
            MostrarBanco(x.Cuenta.BancoId);
            MostrarFormasPago(x.Cuenta.ClaveFormaPago);
            txtCLABE.Text = x.Cuenta.CLABE;

            AyudaCombos.SeleccionarId(cmbTipoContrato, x.Contrato.TipoContratoId);
            AyudaCombos.SeleccionarId(cmbTipoRegimen, x.Contrato.TipoRegimenId);
            AyudaCombos.SeleccionarId(cmbTipoJornada, x.Contrato.TipoJornadaId);
            MostrarPeriodicidades(x.Contrato.PeriodicidadPagoId > 0 ? x.Contrato.PeriodicidadPagoId : (int?)null);
            AyudaCombos.SeleccionarTexto(cmbZonaSMG, x.Contrato.ZonaSMG);
            AyudaCombos.SeleccionarId(cmbDiasSemana, x.Contrato.DiasLaboradosSemana);
            dtpFechaInicioContrato.Value = x.Contrato.FechaInicio == default(DateTime)
                ? DateTime.Today : AjustarFecha(dtpFechaInicioContrato, x.Contrato.FechaInicio);

            AsegurarElemento(cmbPuesto, _puestosTodos, x.Contrato.PuestoId);
            AsegurarElemento(cmbDepartamento, _departamentosTodos, x.Contrato.DepartamentoId);
            AyudaCombos.SeleccionarId(cmbDepartamento, x.Contrato.DepartamentoId);
            AsegurarElemento(cmbCentroCosto, _centrosCostoTodos, x.Contrato.CentroCostoId);
            AyudaCombos.SeleccionarId(cmbCentroCosto, x.Contrato.CentroCostoId);
            AyudaCombos.SeleccionarId(cmbPuesto, x.Contrato.PuestoId);

            CargarIncidenciasFijas();
            CargarExclusionesBase();
            ActualizarCamposPorRegimen(EnEdicion);
            MostrarObservaciones();
            MostrarSituacion();
        }

        private void cmbTipoRegimen_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool asimilado06 = AyudaCombos.Id(cmbTipoRegimen) == TipoRegimenSat.AsimiladoSociedadCivilId;
            if (_regimenAnteriorAsimilado06 && !asimilado06)
            {
                CargarExclusionesBase();
            }
            _regimenAnteriorAsimilado06 = asimilado06;
            ActualizarCamposPorRegimen(EnEdicion);
        }

        private void ActualizarCamposPorRegimen(bool habilitar)
        {
            bool asimilado06 = AyudaCombos.Id(cmbTipoRegimen) == TipoRegimenSat.AsimiladoSociedadCivilId;
            lblSalarioDiario.Text = asimilado06 ? "Remuneración diaria *" : "Salario diario *";
            lblNSS.Visible = txtNSS.Visible = !asimilado06;
            lblRiesgo.Visible = cmbRiesgo.Visible = !asimilado06;
            lblSDI.Visible = txtSDI.Visible = !asimilado06;
            lblSBC.Visible = txtSBC.Visible = !asimilado06;
            btnCalcularSDI.Visible = lblFactor.Visible = !asimilado06;
            chkCalculaIMSS.Visible = !asimilado06;
            chkAplicaSubsidio.Visible = !asimilado06;
            lblConceptosBase.Visible = !asimilado06;
            chkRetieneISR.Text = asimilado06 ? "Retiene ISR (obligatorio)" : "Retiene ISR";

            if (asimilado06)
            {
                chkCalculaIMSS.Checked = false;
                chkAplicaSubsidio.Checked = false;
                chkRetieneISR.Checked = true;
            }
            chkCalculaIMSS.Enabled = habilitar && !asimilado06;
            chkAplicaSubsidio.Enabled = habilitar && !asimilado06;
            chkRetieneISR.Enabled = habilitar && !asimilado06;
            txtNSS.Enabled = habilitar && !asimilado06;
            cmbRiesgo.Enabled = habilitar && !asimilado06;
            btnCalcularSDI.Enabled = habilitar && !asimilado06;
            tabIMSS.Text = asimilado06 ? "Remuneración y pago" : "IMSS y salario";
        }

        // Resumen de vacaciones, créditos, incapacidades y descanso heredado; un error aquí no impide editar el expediente.
        private void MostrarSituacion()
        {
            const string TextoTab = "Procesos y prestaciones";
            if (_empleadoIdSeleccionado <= 0)
            {
                lblSituacion.Text = "Seleccione un empleado guardado para ver vacaciones, créditos, incapacidades y día de descanso.";
                lblSituacion.ForeColor = Color.FromArgb(100, 116, 139);
                tabProcesos.Text = TextoTab;
                return;
            }

            try
            {
                List<RenglonSituacion> renglones = EmpleadoBLL.DescribirSituacion(
                    _empleadoBll.ObtenerSituacion(_empleadoIdSeleccionado), DateTime.Today);
                bool alerta = renglones.Any(r => r.Alerta);
                lblSituacion.Text = string.Join(Environment.NewLine,
                    renglones.Select(r => (r.Alerta ? "⚠ " : "• ") + r.Tema + ": " + r.Detalle));
                lblSituacion.ForeColor = alerta ? Color.FromArgb(185, 28, 28) : Color.FromArgb(30, 41, 59);
                tabProcesos.Text = alerta ? TextoTab + " ⚠" : TextoTab;
            }
            catch (Exception ex)
            {
                lblSituacion.Text = "No se pudo obtener la situación del trabajador: " + ex.Message;
                lblSituacion.ForeColor = Color.FromArgb(185, 28, 28);
                tabProcesos.Text = TextoTab;
            }
        }

        // Validación en tiempo real: marca con el ícono de error cada identificador con observaciones y autocompleta
        // entidad (por CP del SAT), fecha de nacimiento, sexo y raíz del RFC (por CURP).
        private void ValidarCampoIdentidad(object sender, EventArgs e)
        {
            if (!EnEdicion) return;
            try
            {
                if (sender == txtCodigoPostal) AutocompletarEntidad();
                if (sender == txtCURP) AutocompletarDesdeCurp();
                MostrarObservaciones();
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Catálogo de empleados");
            }
        }

        private void AutocompletarEntidad()
        {
            string cp = txtCodigoPostal.Text.Trim();
            if (!Validador.EsCodigoPostalValido(cp)) return;
            string entidad = _empresaBll.BuscarEstadoPorCodigoPostal(cp);
            if (entidad != null) AyudaCombos.SeleccionarClave(cmbEstadoFiscal, entidad);
        }

        private void AutocompletarDesdeCurp()
        {
            DatosCurp datos = ValidadorIdentidad.ExtraerDatosCurp(txtCURP.Text);
            if (datos == null) return;
            if (!dtpFechaNacimiento.Checked)
            {
                dtpFechaNacimiento.Value = AjustarFecha(dtpFechaNacimiento, datos.FechaNacimiento);
                dtpFechaNacimiento.Checked = true;
            }
            if (string.IsNullOrEmpty(AyudaCombos.Texto(cmbSexo))) AyudaCombos.SeleccionarTexto(cmbSexo, datos.Sexo);
            if (string.IsNullOrWhiteSpace(txtRFC.Text)) txtRFC.Text = txtCURP.Text.Trim().ToUpperInvariant().Substring(0, 10);
        }

        private void MostrarObservaciones()
        {
            errValidacion.SetError(txtRFC, ValidadorIdentidad.RevisarRfc(txtRFC.Text, true) ?? string.Empty);
            errValidacion.SetError(txtNSS, ValidadorIdentidad.RevisarNss(txtNSS.Text) ?? string.Empty);
            errValidacion.SetError(txtCLABE, ValidadorIdentidad.RevisarClabe(txtCLABE.Text) ?? string.Empty);

            var curp = new List<string>();
            string revisionCurp = ValidadorIdentidad.RevisarCurp(txtCURP.Text);
            if (revisionCurp != null) curp.Add(revisionCurp);
            curp.AddRange(ValidadorIdentidad.RevisarCoherencia(txtRFC.Text, txtCURP.Text,
                dtpFechaNacimiento.Checked ? dtpFechaNacimiento.Value.Date : (DateTime?)null, AyudaCombos.Texto(cmbSexo)));
            errValidacion.SetError(txtCURP, string.Join(Environment.NewLine, curp));

            string cp = txtCodigoPostal.Text.Trim();
            string errorCp = string.Empty;
            if (cp.Length > 0 && !Validador.EsCodigoPostalValido(cp)) errorCp = "El código postal debe tener 5 dígitos.";
            else if (cp.Length > 0 && EnEdicion && _empresaBll.BuscarEstadoPorCodigoPostal(cp) == null)
                errorCp = "El código postal no existe en el catálogo del SAT (c_CodigoPostal).";
            errValidacion.SetError(txtCodigoPostal, errorCp);
        }

        private void CargarExclusionesBase()
        {
            ExclusionesBaseEmpleado ex = _empleadoIdSeleccionado > 0
                ? _incidenciaFijaBll.ObtenerExclusionesBase(_empleadoIdSeleccionado)
                : new ExclusionesBaseEmpleado();
            chkCalculaIMSS.Checked = ex.CalculaIMSS;
            chkRetieneISR.Checked = ex.RetieneISR;
            chkAplicaSubsidio.Checked = ex.AplicaSubsidio;
        }

        private void CargarIncidenciasFijas()
        {
            List<RelEmpleadoIncidencia> asignadas = _incidenciaFijaBll.ListarAsignadas(_empleadoIdSeleccionado);
            dgvIncidenciasFijas.DataSource = asignadas.Where(r => r.TipoConcepto != "D").ToList();
            dgvDeduccionesFijas.DataSource = asignadas.Where(r => r.TipoConcepto == "D").ToList();
            dgvIncidenciasFijas.ClearSelection();
            dgvDeduccionesFijas.ClearSelection();
            _gridFijasActivo = null;
            LimpiarIncidenciaFija();
        }

        private void LimpiarIncidenciaFija()
        {
            _incidenciaFijaId = 0;
            _baseSeleccionada = false;
            nudCantidadFija.Value = 1m;
            txtObservacionesFija.Clear();
            chkActivaFija.Checked = true;
            ActualizarBotonesIncidencias();
        }

        private void btnNuevaFija_Click(object sender, EventArgs e)
        {
            _sincronizandoSeleccionFija = true;
            try
            {
                dgvIncidenciasFijas.ClearSelection();
                dgvDeduccionesFijas.ClearSelection();
            }
            finally { _sincronizandoSeleccionFija = false; }
            _gridFijasActivo = null;
            LimpiarIncidenciaFija();
        }

        private RelEmpleadoIncidencia FilaFijaSeleccionada()
        {
            DataGridView grid = _gridFijasActivo;
            if (grid == null || grid.SelectedRows.Count == 0)
            {
                return null;
            }
            return grid.SelectedRows[0].DataBoundItem as RelEmpleadoIncidencia;
        }

        private void dgvIncidenciasFijas_SelectionChanged(object sender, EventArgs e)
        {
            if (_sincronizandoSeleccionFija)
            {
                return;
            }
            DataGridView grid = sender as DataGridView;
            if (grid == null || grid.SelectedRows.Count == 0)
            {
                return;
            }
            _sincronizandoSeleccionFija = true;
            try
            {
                _gridFijasActivo = grid;
                DataGridView otro = grid == dgvIncidenciasFijas ? dgvDeduccionesFijas : dgvIncidenciasFijas;
                otro.ClearSelection();
            }
            finally { _sincronizandoSeleccionFija = false; }

            RelEmpleadoIncidencia r = grid.SelectedRows[0].DataBoundItem as RelEmpleadoIncidencia;
            if (r == null)
            {
                return;
            }
            // Los conceptos base los calcula el sistema: se muestran pero no se editan ni se quitan.
            _baseSeleccionada = r.EsBase;
            _incidenciaFijaId = r.EsBase ? 0 : r.IdEmpleadoIncidencia;
            if (!r.EsBase)
            {
                cmbConceptoFijo.SelectedValue = r.IdConceptoSAT;
                nudCantidadFija.Value = Math.Min(Math.Max(r.CantidadOValor, nudCantidadFija.Minimum), nudCantidadFija.Maximum);
                txtObservacionesFija.Text = r.Observaciones;
                chkActivaFija.Checked = r.Activo;
            }
            ActualizarBotonesIncidencias();
        }

        private void btnCatalogoSAT_Click(object sender, EventArgs e)
        {
            try
            {
                string tipo = tabConceptos.SelectedTab == tabDeduccionesFijas ? "D" : "P";
                using (FrmSeleccionarConceptoSAT selector = new FrmSeleccionarConceptoSAT(tipo))
                {
                    if (selector.ShowDialog(this) != DialogResult.OK)
                    {
                        return;
                    }
                    ActualizarComboConceptosFijos();
                    cmbConceptoFijo.SelectedValue = selector.ConceptoSeleccionado.ConceptoId;
                }
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Catálogo SAT");
            }
        }

        private void cmbConceptoFijo_SelectedIndexChanged(object sender, EventArgs e)
        {
            CatConcepto concepto = cmbConceptoFijo.SelectedItem as CatConcepto;
            lblCantidadFija.Text = ConceptoIncidenciaBLL.EtiquetaCantidad(concepto);
        }

        private void btnGuardarFija_Click(object sender, EventArgs e)
        {
            try
            {
                CatConcepto c = cmbConceptoFijo.SelectedItem as CatConcepto;
                _incidenciaFijaBll.GuardarAsignada(new RelEmpleadoIncidencia
                {
                    IdEmpleadoIncidencia = _incidenciaFijaId,
                    IdEmpleado = _empleadoIdSeleccionado,
                    IdConceptoSAT = c == null ? 0 : c.ConceptoId,
                    CantidadOValor = nudCantidadFija.Value,
                    EsPermanente = true,
                    Observaciones = txtObservacionesFija.Text,
                    Activo = chkActivaFija.Checked
                });
                CargarIncidenciasFijas();
                Mensajes.Informacion("El concepto asignado se guardó. No modifica periodos ya inicializados.", "Conceptos del empleado");
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Conceptos del empleado");
            }
        }

        private void btnDesactivarFija_Click(object sender, EventArgs e)
        {
            try
            {
                RelEmpleadoIncidencia r = FilaFijaSeleccionada();
                if (r == null)
                {
                    throw new ExcepcionNegocio("Seleccione un concepto asignado.");
                }
                if (!Mensajes.Confirmar("¿Quitar el concepto del empleado? No cambiará periodos ya inicializados.", "Conceptos del empleado"))
                {
                    return;
                }
                _incidenciaFijaBll.DesactivarAsignada(_empleadoIdSeleccionado, r.IdEmpleadoIncidencia);
                CargarIncidenciasFijas();
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Conceptos del empleado");
            }
        }

        // Si el puesto/departamento del empleado ya está inactivo no aparece en la lista; se agrega para poder mostrarlo.
        private static void AsegurarElemento(ComboBox combo, List<ItemCatalogo> todos, int? id)
        {
            List<ItemCatalogo> actuales = combo.DataSource as List<ItemCatalogo>;
            if (actuales == null || !id.HasValue || actuales.Any(i => i.Id == id.Value))
            {
                return;
            }

            ItemCatalogo faltante = todos.FirstOrDefault(i => i.Id == id.Value);
            if (faltante != null)
            {
                List<ItemCatalogo> nueva = new List<ItemCatalogo>(actuales) { faltante };
                combo.DataSource = nueva;
            }
        }

        private static DateTime AjustarFecha(DateTimePicker picker, DateTime fecha)
        {
            if (fecha < picker.MinDate)
            {
                return picker.MinDate;
            }
            return fecha > picker.MaxDate ? picker.MaxDate : fecha;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            try
            {
                LimpiarFormulario();
                EstablecerModoFormulario(ModoFormulario.Nuevo);
                tabEmpleado.SelectedIndex = 0;
                txtNumeroEmpleado.Focus();
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Catálogo de empleados");
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                bool esNuevo = _empleadoIdSeleccionado <= 0;
                EmpleadoExpediente expediente = LeerFormulario();
                List<string> avisos = _empleadoBll.RevisarIdentificadores(expediente);
                if (avisos.Count > 0 && !Mensajes.Confirmar("Se detectaron observaciones en el expediente:" + Environment.NewLine +
                        "• " + string.Join(Environment.NewLine + "• ", avisos) + Environment.NewLine + Environment.NewLine +
                        "¿Desea guardar de todos modos?", "Catálogo de empleados"))
                    return;
                if (_cuentaActiva && string.IsNullOrWhiteSpace(expediente.Cuenta.CLABE))
                {
                    if (!Mensajes.ConfirmarAccionCritica("Al quitar la CLABE se desactivará la cuenta bancaria actual. ¿Desea continuar?",
                            "Catálogo de empleados"))
                        return;
                    expediente.Cuenta.BancoId = null;
                    expediente.Cuenta.ClaveFormaPago = null;
                }
                int idGuardado = _empleadoBll.Guardar(expediente);
                bool asimilado06 = expediente.Contrato.TipoRegimenId == TipoRegimenSat.AsimiladoSociedadCivilId;
                if (!asimilado06)
                {
                    _incidenciaFijaBll.GuardarExclusionesBase(idGuardado, new ExclusionesBaseEmpleado
                    {
                        CalculaIMSS = chkCalculaIMSS.Checked,
                        RetieneISR = chkRetieneISR.Checked,
                        AplicaSubsidio = chkAplicaSubsidio.Checked
                    });
                }

                CargarEmpleados();
                SeleccionarEmpleadoPorId(idGuardado);
                Mensajes.Informacion(
                    esNuevo ? "El empleado se guardó correctamente." : "El empleado se actualizó correctamente.",
                    "Catálogo de empleados");
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Catálogo de empleados");
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (_empleadoIdSeleccionado <= 0)
            {
                Mensajes.Advertencia("Seleccione un empleado de la lista para editar.", "Catálogo de empleados");
                return;
            }

            EstablecerModoFormulario(ModoFormulario.Edicion);
            tabEmpleado.SelectedIndex = 0;
            txtNumeroEmpleado.Focus();
        }

        private void btnBajaFiniquito_Click(object sender, EventArgs e)
        {
            try
            {
                if (_empleadoIdSeleccionado <= 0)
                {
                    Mensajes.Advertencia("Seleccione un empleado de la lista.", "Catálogo de empleados");
                    return;
                }

                int idActual = _empleadoIdSeleccionado;
                EmpleadoListado fila = dgvEmpleados.CurrentRow == null ? null : dgvEmpleados.CurrentRow.DataBoundItem as EmpleadoListado;
                string nombre = fila != null && fila.EmpleadoId == idActual
                    ? fila.NumeroEmpleado + " - " + fila.NombreCompleto
                    : "Empleado " + idActual;
                bool activo = AyudaCombos.Texto(cmbEstatus) == EstatusEmpleado.Activo;

                using (var frm = new FrmFiniquito(idActual, nombre, activo))
                {
                    frm.ShowDialog(this);
                    if (!frm.BajaRegistrada) return;
                }
                CargarEmpleados();
                SeleccionarEmpleadoPorId(idActual);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Catálogo de empleados");
            }
        }

        private void btnDiasJornada_Click(object sender, EventArgs e)
        {
            try
            {
                using (var dialogo = new FrmJornadas())
                {
                    dialogo.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, Text);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            try
            {
                int idPrevio = _empleadoIdSeleccionado;
                if (!string.IsNullOrEmpty(txtBuscar.Text))
                {
                    txtBuscar.Clear();
                }
                else
                {
                    AplicarFiltro();
                }

                if (idPrevio > 0)
                {
                    SeleccionarEmpleadoPorId(idPrevio);
                }
                else
                {
                    SeleccionarPrimerEmpleadoOVacio();
                }
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Catálogo de empleados");
            }
        }

        private void btnCalcularSDI_Click(object sender, EventArgs e)
        {
            try
            {
                int empresaId = _empresaId;
                decimal salarioDiario = Validador.DecimalRequerido(txtSalarioDiario.Text, "Salario diario");
                IntegracionSalarial integracion = _empleadoBll.CalcularIntegracion(empresaId, dtpFechaIngreso.Value, salarioDiario);

                txtSDI.Text = integracion.SDI.ToString("N4");
                txtSBC.Text = integracion.SBC.ToString("N4");
                lblFactor.Text = "Factor de integración: " + integracion.FactorIntegracion.ToString("0.000000") +
                                 "   UMA: " + integracion.UMADiaria.ToString("N2");
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Integración salarial");
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            try
            {
                AplicarFiltro();
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Catálogo de empleados");
            }
        }

        private void chkSoloActivos_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                CargarEmpleados();
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Catálogo de empleados");
            }
        }

        private void dgvEmpleados_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            try
            {
                if (EnEdicion)
                {
                    if (!Mensajes.Confirmar("Hay cambios sin guardar. ¿Desea descartarlos y consultar el empleado seleccionado?", "Catálogo de empleados"))
                    {
                        return;
                    }
                }

                if (dgvEmpleados.Rows[e.RowIndex].DataBoundItem is not EmpleadoListado fila)
                {
                    return;
                }

                CargarFormulario(_empleadoBll.ObtenerExpediente(fila.EmpleadoId));
                EstablecerModoFormulario(ModoFormulario.Visualizacion);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Catálogo de empleados");
            }
        }

        private void dgvEmpleados_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            EmpleadoListado fila = dgvEmpleados.Rows[e.RowIndex].DataBoundItem as EmpleadoListado;
            if (fila != null && fila.Estatus == EstatusEmpleado.Baja)
            {
                e.CellStyle.ForeColor = Color.Gray;
            }
        }

        #region Prestaciones de ley (IMSS, ISR, subsidio)   


        // Manejadores de los procesos administrativos:
        private void btnVacaciones_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmCalculoVacaciones(_empleadoIdSeleccionado))
            {
                frm.ShowDialog(this);
            }
            MostrarSituacion();
        }

        private void btnAguinaldo_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmCalculoAguinaldo())
            {
                frm.ShowDialog(this);
            }
        }

        private void btnCreditos_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmCreditosEmpleado(_empleadoIdSeleccionado,
                txtNumeroEmpleado.Text + " - " + txtNombres.Text + " " + txtApellidoPaterno.Text + " " + txtApellidoMaterno.Text))
            {
                frm.ShowDialog(this);
            }
            MostrarSituacion();
        }

        #endregion
    }
}
