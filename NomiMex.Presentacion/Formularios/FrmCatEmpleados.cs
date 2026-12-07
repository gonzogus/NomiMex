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
                LblEmpresaActual.Text = SesionActual.NombreEmpresa;
                LblEmpresaFiltro.Text = SesionActual.NombreEmpresa;
                CargarCombos();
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
                AyudaCombos.SeleccionarId(CmbTipoPeriodo, periodicidades[0].Id);
            }
        }

        private void MostrarPeriodicidades(int? seleccionado)
        {
            AyudaCombos.CargarCatalogo(CmbTipoPeriodo,
                _periodicidadesTodas.Where(p => !p.Descripcion.EndsWith("(inactiva)") || p.Id == seleccionado));
            AyudaCombos.SeleccionarId(CmbTipoPeriodo, seleccionado);
            if (seleccionado.HasValue && AyudaCombos.Id(CmbTipoPeriodo) != seleccionado)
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
            AyudaCombos.CargarCatalogo(CmbPuesto, _puestosTodos.Where(p => !p.Descripcion.EndsWith("(inactivo)")));
            AyudaCombos.CargarCatalogo(CmbDepartamento, _departamentosTodos.Where(d => !d.Descripcion.EndsWith("(inactivo)")));
            _centrosCostoTodos = _centroCostoBll.Listar(false)
                .Select(c => new ItemCatalogo { Id = c.CentroCostoId, Clave = c.Clave, Descripcion = c.Descripcion + (c.Activo ? string.Empty : " (inactivo)") })
                .ToList();
            AyudaCombos.CargarCatalogo(CmbCentroCosto, _centrosCostoTodos.Where(c => !c.Descripcion.EndsWith("(inactivo)")));
        }

        private void CargarCombos()
        {
            AyudaCombos.CargarTextos(CmbEstatus, _catalogoBll.ListarEstatusEmpleado(), false);
            AyudaCombos.CargarTextos(CmbSexo, _catalogoBll.ListarSexos(), true);
            AyudaCombos.CargarTextos(CmbEstadoCivil, _catalogoBll.ListarEstadosCiviles(), true);

            AyudaCombos.CargarCatalogo(CmbRegimenFiscal, _catalogoBll.ListarRegimenesFiscales());
            AyudaCombos.CargarEstados(CmbEstadoFiscal, _estadoBll.Listar(true));

            AyudaCombos.CargarCatalogo(CmbRiesgo, _catalogoBll.ListarRiesgosPuesto());
            _bancosTodos = _catalogoBll.ListarBancosConInactivos();
            _formasPagoTodas = _catalogoBll.ListarFormasPago();
            MostrarBanco(null);
            MostrarFormasPago(null);

            AyudaCombos.CargarCatalogo(CmbTipoContrato, _catalogoBll.ListarTiposContrato());
            AyudaCombos.CargarCatalogo(CmbTipoRegimen, _catalogoBll.ListarTiposRegimen());
            AyudaCombos.CargarCatalogo(CmbTipoJornada, _catalogoBll.ListarTiposJornada());
            CargarTurnos(null);
            CargarPeriodicidadesEmpresa();
            AyudaCombos.CargarDiasLaborados(CmbDiasSemana, "Según la jornada");
            AyudaCombos.CargarTextos(CmbZonaSMG, _catalogoBll.ListarZonasSMG(), false);

            CargarDepartamentosPuestosEmpresa();
            CmbConceptoFijo.DisplayMember = "Texto";
            CmbConceptoFijo.ValueMember = "ConceptoId";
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
            AyudaCombos.CargarCatalogo(CmbTurno,
                _turnosTodos.Where(t => !t.Descripcion.EndsWith("(inactivo)") || t.Id == seleccionado));
            AyudaCombos.SeleccionarId(CmbTurno, seleccionado);
        }

        private void MostrarBanco(int? seleccionado)
        {
            AyudaCombos.CargarCatalogo(CmbBanco,
                _bancosTodos.Where(b => !b.Descripcion.EndsWith("(inactivo)") || b.Id == seleccionado));
            AyudaCombos.SeleccionarId(CmbBanco, seleccionado);
            if (seleccionado.HasValue && AyudaCombos.Id(CmbBanco) != seleccionado)
                throw new ExcepcionNegocio("El banco de la cuenta no existe en el catálogo SAT.");
        }

        private void MostrarFormasPago(string seleccionada)
        {
            var opciones = new List<ItemCatalogo> { new ItemCatalogo { Clave = string.Empty, Descripcion = "(Sin especificar)" } };
            opciones.AddRange(_formasPagoTodas.Where(f => !f.Descripcion.EndsWith("(inactivo)") || f.Clave == seleccionada));
            CmbFormaPago.DataSource = null;
            CmbFormaPago.DisplayMember = "Texto";
            CmbFormaPago.ValueMember = "Clave";
            CmbFormaPago.DataSource = opciones;
            AyudaCombos.SeleccionarClave(CmbFormaPago, seleccionada);
            if (!string.IsNullOrEmpty(seleccionada) && AyudaCombos.Clave(CmbFormaPago) != seleccionada)
                throw new ExcepcionNegocio("La forma de pago de la cuenta no existe en el catálogo SAT.");
        }

        private void BtnCatalogoTurnos_Click(object sender, EventArgs e)
        {
            try
            {
                ControlAcceso.Exigir(ModuloSistema.Configuracion, AccionSistema.Escribir);
                int? seleccionado = AyudaCombos.Id(CmbTurno);
                using (var formulario = new FrmTurnos())
                    formulario.ShowDialog(this);
                CargarTurnos(seleccionado);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Turnos"); }
        }

        // El combo "Concepto SAT" muestra solo ingresos (P) o egresos (D) según la sub-pestaña activa (Percepciones/Deducciones).
        private void ActualizarComboConceptosFijos()
        {
            string tipo = TabConceptos.SelectedTab == TabDeduccionesFijas ? "D" : "P";
            CmbConceptoFijo.DataSource = _incidenciaFijaBll.ListarConceptos(tipo);
        }

        private void TabConceptos_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarComboConceptosFijos();
            _sincronizandoSeleccionFija = true;
            try
            {
                DgvIncidenciasFijas.ClearSelection();
                DgvDeduccionesFijas.ClearSelection();
            }
            finally { _sincronizandoSeleccionFija = false; }
            _gridFijasActivo = null;
            LimpiarIncidenciaFija();
        }

        private void CargarEmpleados()
        {
            SesionActual.ExigirEmpresa(_empresaId);
            _empleados = _empleadoBll.Listar(_empresaId, ChkSoloActivos.Checked);
            AplicarFiltro();
        }

        private void AplicarFiltro()
        {
            List<EmpleadoListado> filtrados = _empleadoBll.Filtrar(_empleados, TxtBuscar.Text);
            DgvEmpleados.DataSource = filtrados;
            LblConteo.Text = filtrados.Count + " de " + _empleados.Count + " registros";
        }

        private void SeleccionarPrimerEmpleadoOVacio()
        {
            if (DgvEmpleados.Rows.Count > 0)
            {
                DgvEmpleados.ClearSelection();
                DgvEmpleados.Rows[0].Selected = true;
                if (DgvEmpleados.Rows[0].DataBoundItem is EmpleadoListado fila)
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
            for (int i = 0; i < DgvEmpleados.Rows.Count; i++)
            {
                if (DgvEmpleados.Rows[i].DataBoundItem is EmpleadoListado fila && fila.EmpleadoId == empleadoId)
                {
                    DgvEmpleados.ClearSelection();
                    DgvEmpleados.Rows[i].Selected = true;
                    CargarFormulario(_empleadoBll.ObtenerExpediente(empleadoId));
                    EstablecerModoFormulario(ModoFormulario.Visualizacion);
                    return;
                }
            }
            SeleccionarPrimerEmpleadoOVacio();
        }

        private void LimpiarFormulario()
        {
            ErrValidacion.Clear();
            _empleadoIdSeleccionado = 0;
            _cuentaActiva = false;
            MostrarTurnos(null);
            DgvIncidenciasFijas.DataSource = new List<RelEmpleadoIncidencia>();
            DgvDeduccionesFijas.DataSource = new List<RelEmpleadoIncidencia>();
            _gridFijasActivo = null;
            LimpiarIncidenciaFija();
            CargarExclusionesBase();

            TxtNumeroEmpleado.Clear();
            AyudaCombos.SeleccionarTexto(CmbEstatus, EstatusEmpleado.Activo);
            TxtNombres.Clear();
            TxtApellidoPaterno.Clear();
            TxtApellidoMaterno.Clear();
            DtpFechaIngreso.Value = DateTime.Today;
            DtpFechaNacimiento.Value = DateTime.Today.AddYears(-30);
            DtpFechaNacimiento.Checked = false;
            AyudaCombos.SeleccionarTexto(CmbSexo, null);
            AyudaCombos.SeleccionarTexto(CmbEstadoCivil, null);
            TxtNacionalidad.Text = "MEXICANA";

            TxtRFC.Clear();
            TxtCURP.Clear();
            AyudaCombos.SeleccionarId(CmbRegimenFiscal, null);
            TxtCodigoPostal.Clear();
            AyudaCombos.SeleccionarClave(CmbEstadoFiscal, null);
            TxtEmail.Clear();
            TxtTelefono.Clear();

            TxtNSS.Clear();
            TxtSalarioDiario.Clear();
            TxtSDI.Clear();
            TxtSBC.Clear();
            LblFactor.Text = "Factor de integración: -";
            AyudaCombos.SeleccionarId(CmbRiesgo, null);
            MostrarBanco(null);
            MostrarFormasPago(null);
            TxtCLABE.Clear();

            AyudaCombos.SeleccionarId(CmbTipoContrato, null);
            AyudaCombos.SeleccionarId(CmbTipoRegimen, null);
            AyudaCombos.SeleccionarId(CmbTipoJornada, null);
            MostrarPeriodicidades(null);
            AyudaCombos.SeleccionarId(CmbDiasSemana, null);
            AyudaCombos.SeleccionarTexto(CmbZonaSMG, "GENERAL");
            DtpFechaInicioContrato.Value = DateTime.Today;
            AyudaCombos.SeleccionarId(CmbDepartamento, null);
            AyudaCombos.SeleccionarId(CmbCentroCosto, null);
            AyudaCombos.SeleccionarId(CmbPuesto, null);

            DgvEmpleados.ClearSelection();
            TabEmpleado.SelectedIndex = 0;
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

            BtnNuevo.Enabled = !habilitarCampos && puedeEscribir;
            BtnGuardar.Enabled = habilitarCampos && puedeEscribir;
            BtnEditar.Enabled = !habilitarCampos && haySeleccion && puedeEscribir;
            BtnBajaFiniquito.Enabled = !habilitarCampos && haySeleccion && puedeEscribir;
            BtnCancelar.Enabled = habilitarCampos;

            BtnVacaciones.Enabled = habilitarProcesos;
            BtnAguinaldo.Enabled = habilitarProcesos;
            BtnCreditos.Enabled = habilitarProcesos;

            LblModo.Text = modo switch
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
            TxtNumeroEmpleado.Enabled = habilitar;
            CmbEstatus.Enabled = habilitar;
            TxtNombres.Enabled = habilitar;
            TxtApellidoPaterno.Enabled = habilitar;
            TxtApellidoMaterno.Enabled = habilitar;
            DtpFechaIngreso.Enabled = habilitar;
            DtpFechaNacimiento.Enabled = habilitar;
            CmbSexo.Enabled = habilitar;
            CmbEstadoCivil.Enabled = habilitar;
            TxtNacionalidad.Enabled = habilitar;

            // Datos fiscales
            TxtRFC.Enabled = habilitar;
            TxtCURP.Enabled = habilitar;
            CmbRegimenFiscal.Enabled = habilitar;
            TxtCodigoPostal.Enabled = habilitar;
            CmbEstadoFiscal.Enabled = habilitar;
            TxtEmail.Enabled = habilitar;
            TxtTelefono.Enabled = habilitar;

            // IMSS y salario
            TxtNSS.Enabled = habilitar;
            TxtSalarioDiario.Enabled = habilitar;
            CmbRiesgo.Enabled = habilitar;
            BtnCalcularSDI.Enabled = habilitar;
            CmbBanco.Enabled = habilitar;
            CmbFormaPago.Enabled = habilitar;
            TxtCLABE.Enabled = habilitar;

            // Contrato y puesto
            CmbTipoContrato.Enabled = habilitar;
            CmbTipoRegimen.Enabled = habilitar;
            CmbTipoJornada.Enabled = habilitar;
            CmbTurno.Enabled = habilitar;
            BtnCatalogoTurnos.Enabled = ControlAcceso.Puede(ModuloSistema.Configuracion, AccionSistema.Escribir);
            CmbTipoPeriodo.Enabled = habilitar;
            CmbZonaSMG.Enabled = habilitar;
            DtpFechaInicioContrato.Enabled = habilitar;
            CmbDepartamento.Enabled = habilitar;
            CmbCentroCosto.Enabled = habilitar;
            CmbPuesto.Enabled = habilitar;
            CmbDiasSemana.Enabled = habilitar;
            BtnDiasJornada.Enabled = habilitar;

            // Conceptos base que calcula el trabajador (IMSS, ISR, subsidio): editable al dar de alta o editar.
            ChkCalculaIMSS.Enabled = habilitar;
            ChkRetieneISR.Enabled = habilitar;
            ChkAplicaSubsidio.Enabled = habilitar;

            // Conceptos / Incidencias fijas (solo aplican si el empleado ya existe guardado)
            bool habilitarFijas = habilitar && _empleadoIdSeleccionado > 0;
            CmbConceptoFijo.Enabled = habilitarFijas;
            NudCantidadFija.Enabled = habilitarFijas;
            TxtObservacionesFija.Enabled = habilitarFijas;
            ChkActivaFija.Enabled = habilitarFijas;
            DgvIncidenciasFijas.Enabled = _empleadoIdSeleccionado > 0;
            DgvDeduccionesFijas.Enabled = _empleadoIdSeleccionado > 0;
        }

        private void ActualizarBotones()
        {
            EstablecerModoFormulario(_modoActual);
        }

        private void ActualizarBotonesIncidencias()
        {
            bool puedeEscribir = ControlAcceso.Puede(ModuloSistema.Empleados, AccionSistema.Escribir);
            bool puedeEditarFijas = EnEdicion && puedeEscribir && _empleadoIdSeleccionado > 0;

            BtnCatalogoSAT.Enabled = puedeEditarFijas;
            BtnNuevaFija.Enabled = puedeEditarFijas;
            BtnGuardarFija.Enabled = puedeEditarFijas && !_baseSeleccionada;
            BtnDesactivarFija.Enabled = puedeEditarFijas && _incidenciaFijaId > 0 && !_baseSeleccionada;
        }

        private EmpleadoExpediente LeerFormulario()
        {
            SesionActual.ExigirEmpresa(_empresaId);
            EmpleadoExpediente x = new EmpleadoExpediente();

            x.Empleado.EmpleadoId = _empleadoIdSeleccionado;
            x.Empleado.EmpresaId = _empresaId;
            x.Empleado.TurnoId = AyudaCombos.Id(CmbTurno);
            x.Empleado.NumeroEmpleado = TxtNumeroEmpleado.Text;
            x.Empleado.Estatus = AyudaCombos.Texto(CmbEstatus);
            x.Empleado.Nombres = TxtNombres.Text;
            x.Empleado.ApellidoPaterno = TxtApellidoPaterno.Text;
            x.Empleado.ApellidoMaterno = TxtApellidoMaterno.Text;
            x.Empleado.FechaIngreso = DtpFechaIngreso.Value.Date;
            x.Empleado.FechaNacimiento = DtpFechaNacimiento.Checked ? DtpFechaNacimiento.Value.Date : (DateTime?)null;
            x.Empleado.Sexo = AyudaCombos.Texto(CmbSexo);
            x.Empleado.EstadoCivil = AyudaCombos.Texto(CmbEstadoCivil);
            x.Empleado.Nacionalidad = TxtNacionalidad.Text;

            x.Fiscales.RFC = TxtRFC.Text;
            x.Fiscales.CURP = TxtCURP.Text;
            x.Fiscales.RegimenFiscalSAT = AyudaCombos.Id(CmbRegimenFiscal) ?? 0;
            x.Fiscales.CodigoPostal = TxtCodigoPostal.Text;
            x.Fiscales.ClaveEntidadFederativa = AyudaCombos.Clave(CmbEstadoFiscal);
            x.Fiscales.Email = TxtEmail.Text;
            x.Fiscales.Telefono = TxtTelefono.Text;

            x.IMSS.NSS = TxtNSS.Text;
            x.IMSS.SalarioDiario = Validador.DecimalRequerido(TxtSalarioDiario.Text, "Salario diario");
            x.IMSS.TipoRiesgo = AyudaCombos.Id(CmbRiesgo) ?? 0;

            x.Cuenta.BancoId = AyudaCombos.Id(CmbBanco);
            x.Cuenta.ClaveFormaPago = AyudaCombos.Clave(CmbFormaPago);
            x.Cuenta.CLABE = TxtCLABE.Text;

            x.Contrato.TipoContratoId = AyudaCombos.Id(CmbTipoContrato) ?? 0;
            x.Contrato.TipoRegimenId = AyudaCombos.Id(CmbTipoRegimen) ?? 0;
            x.Contrato.TipoJornadaId = AyudaCombos.Id(CmbTipoJornada) ?? 0;
            x.Contrato.PeriodicidadPagoId = AyudaCombos.Id(CmbTipoPeriodo) ?? 0;
            x.Contrato.ZonaSMG = AyudaCombos.Texto(CmbZonaSMG);
            x.Contrato.DiasLaboradosSemana = AyudaCombos.Id(CmbDiasSemana);
            x.Contrato.FechaInicio = DtpFechaInicioContrato.Value.Date;
            x.Contrato.DepartamentoId = AyudaCombos.Id(CmbDepartamento);
            x.Contrato.CentroCostoId = AyudaCombos.Id(CmbCentroCosto);
            x.Contrato.PuestoId = AyudaCombos.Id(CmbPuesto);
            return x;
        }

        private void CargarFormulario(EmpleadoExpediente x)
        {
            CatEmpleado e = x.Empleado;
            SesionActual.ExigirEmpresa(e.EmpresaId);
            _empleadoIdSeleccionado = e.EmpleadoId;
            MostrarTurnos(e.TurnoId);

            TxtNumeroEmpleado.Text = e.NumeroEmpleado;
            AyudaCombos.SeleccionarTexto(CmbEstatus, e.Estatus);
            TxtNombres.Text = e.Nombres;
            TxtApellidoPaterno.Text = e.ApellidoPaterno;
            TxtApellidoMaterno.Text = e.ApellidoMaterno;
            DtpFechaIngreso.Value = AjustarFecha(DtpFechaIngreso, e.FechaIngreso);
            if (e.FechaNacimiento.HasValue)
            {
                DtpFechaNacimiento.Value = AjustarFecha(DtpFechaNacimiento, e.FechaNacimiento.Value);
                DtpFechaNacimiento.Checked = true;
            }
            else
            {
                DtpFechaNacimiento.Checked = false;
            }
            AyudaCombos.SeleccionarTexto(CmbSexo, e.Sexo);
            AyudaCombos.SeleccionarTexto(CmbEstadoCivil, e.EstadoCivil);
            TxtNacionalidad.Text = e.Nacionalidad;

            TxtRFC.Text = x.Fiscales.RFC;
            TxtCURP.Text = x.Fiscales.CURP;
            AyudaCombos.SeleccionarId(CmbRegimenFiscal, x.Fiscales.RegimenFiscalSAT);
            TxtCodigoPostal.Text = x.Fiscales.CodigoPostal;
            AyudaCombos.SeleccionarClave(CmbEstadoFiscal, x.Fiscales.ClaveEntidadFederativa);
            TxtEmail.Text = x.Fiscales.Email;
            TxtTelefono.Text = x.Fiscales.Telefono;

            TxtNSS.Text = x.IMSS.NSS;
            TxtSalarioDiario.Text = x.IMSS.SalarioDiario > 0m ? x.IMSS.SalarioDiario.ToString("0.00##") : string.Empty;
            TxtSDI.Text = x.IMSS.SalarioDiarioIntegrado > 0m ? x.IMSS.SalarioDiarioIntegrado.ToString("N4") : string.Empty;
            TxtSBC.Text = x.IMSS.SBC > 0m ? x.IMSS.SBC.ToString("N4") : string.Empty;
            decimal factor = CalculadoraNomina.ObtenerFactorIntegracion(x.IMSS.SalarioDiario, x.IMSS.SalarioDiarioIntegrado);
            LblFactor.Text = "Factor de integración: " + (factor > 0m ? factor.ToString("0.000000") : "-");
            AyudaCombos.SeleccionarId(CmbRiesgo, x.IMSS.TipoRiesgo);
            _cuentaActiva = x.Cuenta.Activa;
            MostrarBanco(x.Cuenta.BancoId);
            MostrarFormasPago(x.Cuenta.ClaveFormaPago);
            TxtCLABE.Text = x.Cuenta.CLABE;

            AyudaCombos.SeleccionarId(CmbTipoContrato, x.Contrato.TipoContratoId);
            AyudaCombos.SeleccionarId(CmbTipoRegimen, x.Contrato.TipoRegimenId);
            AyudaCombos.SeleccionarId(CmbTipoJornada, x.Contrato.TipoJornadaId);
            MostrarPeriodicidades(x.Contrato.PeriodicidadPagoId > 0 ? x.Contrato.PeriodicidadPagoId : (int?)null);
            AyudaCombos.SeleccionarTexto(CmbZonaSMG, x.Contrato.ZonaSMG);
            AyudaCombos.SeleccionarId(CmbDiasSemana, x.Contrato.DiasLaboradosSemana);
            DtpFechaInicioContrato.Value = x.Contrato.FechaInicio == default(DateTime)
                ? DateTime.Today : AjustarFecha(DtpFechaInicioContrato, x.Contrato.FechaInicio);

            AsegurarElemento(CmbPuesto, _puestosTodos, x.Contrato.PuestoId);
            AsegurarElemento(CmbDepartamento, _departamentosTodos, x.Contrato.DepartamentoId);
            AyudaCombos.SeleccionarId(CmbDepartamento, x.Contrato.DepartamentoId);
            AsegurarElemento(CmbCentroCosto, _centrosCostoTodos, x.Contrato.CentroCostoId);
            AyudaCombos.SeleccionarId(CmbCentroCosto, x.Contrato.CentroCostoId);
            AyudaCombos.SeleccionarId(CmbPuesto, x.Contrato.PuestoId);

            CargarIncidenciasFijas();
            CargarExclusionesBase();
            MostrarObservaciones();
        }

        // Validación en tiempo real: marca con el ícono de error cada identificador con observaciones y autocompleta
        // entidad (por CP del SAT), fecha de nacimiento, sexo y raíz del RFC (por CURP).
        private void ValidarCampoIdentidad(object sender, EventArgs e)
        {
            if (!EnEdicion) return;
            try
            {
                if (sender == TxtCodigoPostal) AutocompletarEntidad();
                if (sender == TxtCURP) AutocompletarDesdeCurp();
                MostrarObservaciones();
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Catálogo de empleados");
            }
        }

        private void AutocompletarEntidad()
        {
            string cp = TxtCodigoPostal.Text.Trim();
            if (!Validador.EsCodigoPostalValido(cp)) return;
            string entidad = _empresaBll.BuscarEstadoPorCodigoPostal(cp);
            if (entidad != null) AyudaCombos.SeleccionarClave(CmbEstadoFiscal, entidad);
        }

        private void AutocompletarDesdeCurp()
        {
            DatosCurp datos = ValidadorIdentidad.ExtraerDatosCurp(TxtCURP.Text);
            if (datos == null) return;
            if (!DtpFechaNacimiento.Checked)
            {
                DtpFechaNacimiento.Value = AjustarFecha(DtpFechaNacimiento, datos.FechaNacimiento);
                DtpFechaNacimiento.Checked = true;
            }
            if (string.IsNullOrEmpty(AyudaCombos.Texto(CmbSexo))) AyudaCombos.SeleccionarTexto(CmbSexo, datos.Sexo);
            if (string.IsNullOrWhiteSpace(TxtRFC.Text)) TxtRFC.Text = TxtCURP.Text.Trim().ToUpperInvariant().Substring(0, 10);
        }

        private void MostrarObservaciones()
        {
            ErrValidacion.SetError(TxtRFC, ValidadorIdentidad.RevisarRfc(TxtRFC.Text, true) ?? string.Empty);
            ErrValidacion.SetError(TxtNSS, ValidadorIdentidad.RevisarNss(TxtNSS.Text) ?? string.Empty);
            ErrValidacion.SetError(TxtCLABE, ValidadorIdentidad.RevisarClabe(TxtCLABE.Text) ?? string.Empty);

            var curp = new List<string>();
            string revisionCurp = ValidadorIdentidad.RevisarCurp(TxtCURP.Text);
            if (revisionCurp != null) curp.Add(revisionCurp);
            curp.AddRange(ValidadorIdentidad.RevisarCoherencia(TxtRFC.Text, TxtCURP.Text,
                DtpFechaNacimiento.Checked ? DtpFechaNacimiento.Value.Date : (DateTime?)null, AyudaCombos.Texto(CmbSexo)));
            ErrValidacion.SetError(TxtCURP, string.Join(Environment.NewLine, curp));

            string cp = TxtCodigoPostal.Text.Trim();
            string errorCp = string.Empty;
            if (cp.Length > 0 && !Validador.EsCodigoPostalValido(cp)) errorCp = "El código postal debe tener 5 dígitos.";
            else if (cp.Length > 0 && EnEdicion && _empresaBll.BuscarEstadoPorCodigoPostal(cp) == null)
                errorCp = "El código postal no existe en el catálogo del SAT (c_CodigoPostal).";
            ErrValidacion.SetError(TxtCodigoPostal, errorCp);
        }

        private void CargarExclusionesBase()
        {
            ExclusionesBaseEmpleado ex = _empleadoIdSeleccionado > 0
                ? _incidenciaFijaBll.ObtenerExclusionesBase(_empleadoIdSeleccionado)
                : new ExclusionesBaseEmpleado();
            ChkCalculaIMSS.Checked = ex.CalculaIMSS;
            ChkRetieneISR.Checked = ex.RetieneISR;
            ChkAplicaSubsidio.Checked = ex.AplicaSubsidio;
        }

        private void CargarIncidenciasFijas()
        {
            List<RelEmpleadoIncidencia> asignadas = _incidenciaFijaBll.ListarAsignadas(_empleadoIdSeleccionado);
            DgvIncidenciasFijas.DataSource = asignadas.Where(r => r.TipoConcepto != "D").ToList();
            DgvDeduccionesFijas.DataSource = asignadas.Where(r => r.TipoConcepto == "D").ToList();
            DgvIncidenciasFijas.ClearSelection();
            DgvDeduccionesFijas.ClearSelection();
            _gridFijasActivo = null;
            LimpiarIncidenciaFija();
        }

        private void LimpiarIncidenciaFija()
        {
            _incidenciaFijaId = 0;
            _baseSeleccionada = false;
            NudCantidadFija.Value = 1m;
            TxtObservacionesFija.Clear();
            ChkActivaFija.Checked = true;
            ActualizarBotonesIncidencias();
        }

        private void BtnNuevaFija_Click(object sender, EventArgs e)
        {
            _sincronizandoSeleccionFija = true;
            try
            {
                DgvIncidenciasFijas.ClearSelection();
                DgvDeduccionesFijas.ClearSelection();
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

        private void DgvIncidenciasFijas_SelectionChanged(object sender, EventArgs e)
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
                DataGridView otro = grid == DgvIncidenciasFijas ? DgvDeduccionesFijas : DgvIncidenciasFijas;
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
                CmbConceptoFijo.SelectedValue = r.IdConceptoSAT;
                NudCantidadFija.Value = Math.Min(Math.Max(r.CantidadOValor, NudCantidadFija.Minimum), NudCantidadFija.Maximum);
                TxtObservacionesFija.Text = r.Observaciones;
                ChkActivaFija.Checked = r.Activo;
            }
            ActualizarBotonesIncidencias();
        }

        private void BtnCatalogoSAT_Click(object sender, EventArgs e)
        {
            try
            {
                string tipo = TabConceptos.SelectedTab == TabDeduccionesFijas ? "D" : "P";
                using (FrmSeleccionarConceptoSAT selector = new FrmSeleccionarConceptoSAT(tipo))
                {
                    if (selector.ShowDialog(this) != DialogResult.OK)
                    {
                        return;
                    }
                    ActualizarComboConceptosFijos();
                    CmbConceptoFijo.SelectedValue = selector.ConceptoSeleccionado.ConceptoId;
                }
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Catálogo SAT");
            }
        }

        private void CmbConceptoFijo_SelectedIndexChanged(object sender, EventArgs e)
        {
            CatConcepto concepto = CmbConceptoFijo.SelectedItem as CatConcepto;
            LblCantidadFija.Text = ConceptoIncidenciaBLL.EtiquetaCantidad(concepto);
        }

        private void BtnGuardarFija_Click(object sender, EventArgs e)
        {
            try
            {
                CatConcepto c = CmbConceptoFijo.SelectedItem as CatConcepto;
                _incidenciaFijaBll.GuardarAsignada(new RelEmpleadoIncidencia
                {
                    IdEmpleadoIncidencia = _incidenciaFijaId,
                    IdEmpleado = _empleadoIdSeleccionado,
                    IdConceptoSAT = c == null ? 0 : c.ConceptoId,
                    CantidadOValor = NudCantidadFija.Value,
                    EsPermanente = true,
                    Observaciones = TxtObservacionesFija.Text,
                    Activo = ChkActivaFija.Checked
                });
                CargarIncidenciasFijas();
                Mensajes.Informacion("El concepto asignado se guardó. No modifica periodos ya inicializados.", "Conceptos del empleado");
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Conceptos del empleado");
            }
        }

        private void BtnDesactivarFija_Click(object sender, EventArgs e)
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

        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            try
            {
                LimpiarFormulario();
                EstablecerModoFormulario(ModoFormulario.Nuevo);
                TabEmpleado.SelectedIndex = 0;
                TxtNumeroEmpleado.Focus();
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Catálogo de empleados");
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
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
                    if (!Mensajes.Confirmar("Al quitar la CLABE se desactivará la cuenta bancaria actual. ¿Desea continuar?",
                            "Catálogo de empleados"))
                        return;
                    expediente.Cuenta.BancoId = null;
                    expediente.Cuenta.ClaveFormaPago = null;
                }
                int idGuardado = _empleadoBll.Guardar(expediente);
                _incidenciaFijaBll.GuardarExclusionesBase(idGuardado, new ExclusionesBaseEmpleado
                {
                    CalculaIMSS = ChkCalculaIMSS.Checked,
                    RetieneISR = ChkRetieneISR.Checked,
                    AplicaSubsidio = ChkAplicaSubsidio.Checked
                });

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

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (_empleadoIdSeleccionado <= 0)
            {
                Mensajes.Advertencia("Seleccione un empleado de la lista para editar.", "Catálogo de empleados");
                return;
            }

            EstablecerModoFormulario(ModoFormulario.Edicion);
            TabEmpleado.SelectedIndex = 0;
            TxtNumeroEmpleado.Focus();
        }

        private void BtnBajaFiniquito_Click(object sender, EventArgs e)
        {
            try
            {
                if (_empleadoIdSeleccionado <= 0)
                {
                    Mensajes.Advertencia("Seleccione un empleado de la lista.", "Catálogo de empleados");
                    return;
                }

                int idActual = _empleadoIdSeleccionado;
                EmpleadoListado fila = DgvEmpleados.CurrentRow == null ? null : DgvEmpleados.CurrentRow.DataBoundItem as EmpleadoListado;
                string nombre = fila != null && fila.EmpleadoId == idActual
                    ? fila.NumeroEmpleado + " - " + fila.NombreCompleto
                    : "Empleado " + idActual;
                bool activo = AyudaCombos.Texto(CmbEstatus) == EstatusEmpleado.Activo;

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

        private void BtnDiasJornada_Click(object sender, EventArgs e)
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

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            try
            {
                int idPrevio = _empleadoIdSeleccionado;
                if (!string.IsNullOrEmpty(TxtBuscar.Text))
                {
                    TxtBuscar.Clear();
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

        private void BtnCalcularSDI_Click(object sender, EventArgs e)
        {
            try
            {
                int empresaId = _empresaId;
                decimal salarioDiario = Validador.DecimalRequerido(TxtSalarioDiario.Text, "Salario diario");
                IntegracionSalarial integracion = _empleadoBll.CalcularIntegracion(empresaId, DtpFechaIngreso.Value, salarioDiario);

                TxtSDI.Text = integracion.SDI.ToString("N4");
                TxtSBC.Text = integracion.SBC.ToString("N4");
                LblFactor.Text = "Factor de integración: " + integracion.FactorIntegracion.ToString("0.000000") +
                                 "   UMA: " + integracion.UMADiaria.ToString("N2");
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Integración salarial");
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
                Mensajes.Mostrar(ex, "Catálogo de empleados");
            }
        }

        private void ChkSoloActivos_CheckedChanged(object sender, EventArgs e)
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

        private void DgvEmpleados_CellClick(object sender, DataGridViewCellEventArgs e)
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

                if (DgvEmpleados.Rows[e.RowIndex].DataBoundItem is not EmpleadoListado fila)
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

        private void DgvEmpleados_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            EmpleadoListado fila = DgvEmpleados.Rows[e.RowIndex].DataBoundItem as EmpleadoListado;
            if (fila != null && fila.Estatus == EstatusEmpleado.Baja)
            {
                e.CellStyle.ForeColor = Color.Gray;
            }
        }

        #region Prestaciones de ley (IMSS, ISR, subsidio)   


        // Manejadores de los procesos administrativos:
        private void BtnVacaciones_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmCalculoVacaciones(_empleadoIdSeleccionado))
            {
                frm.ShowDialog(this);
            }
        }

        private void BtnAguinaldo_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmCalculoAguinaldo())
            {
                frm.ShowDialog(this);
            }
        }

        private void BtnCreditos_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmCreditosEmpleado(_empleadoIdSeleccionado,
                TxtNumeroEmpleado.Text + " - " + TxtNombres.Text + " " + TxtApellidoPaterno.Text + " " + TxtApellidoMaterno.Text))
            {
                frm.ShowDialog(this);
            }
        }

        #endregion
    }
}