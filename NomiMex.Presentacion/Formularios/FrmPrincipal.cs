using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Seguridad;
using NomiMex.Entidades.Vistas;
using NomiMex.Negocio;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace NomiMex.Presentacion.Formularios
{
    public partial class FrmPrincipal : Form
    {
        private static readonly Color ColorMenu = Color.FromArgb(15, 44, 89);
        private static readonly Color ColorMenuNomina = Color.FromArgb(20, 62, 122);
        private static readonly Color ColorMenuActivo = Color.FromArgb(0, 135, 90);
        private static readonly Color ColorSeccion = Color.FromArgb(148, 163, 184);
        private static readonly Color ColorSeccionAbierta = Color.White;
        private static readonly Color ColorSeccionActiva = Color.FromArgb(52, 211, 153);

        private readonly AutenticacionBLL _autenticacion = new AutenticacionBLL();
        private readonly TableroBLL _tablero = new TableroBLL();
        private readonly Dictionary<Button, Button[]> _secciones = new Dictionary<Button, Button[]>();
        private readonly Dictionary<Button, string> _titulosSeccion = new Dictionary<Button, string>();
        private readonly HashSet<Button> _permitidos = new HashSet<Button>();
        private Button _seccionAbierta;
        private Form _formularioActual;
        private Button _botonActivo;
        private bool _atendiendoExpiracion;

        public FrmPrincipal()
        {
            InitializeComponent();
            Icon = Marca.Icono;
            RegistrarSeccion(btnSeccionNomina, "NÓMINA", btnPeriodos, btnRecibos, btnCfdi, btnDispersion);
            RegistrarSeccion(btnSeccionPrestaciones, "PRESTACIONES", btnVacaciones, btnAguinaldo, btnPtu, btnAjusteAnual);
            RegistrarSeccion(btnSeccionImss, "IMSS", btnMovimientosImss);
            RegistrarSeccion(btnSeccionCatalogos, "CATÁLOGOS", btnEmpresa, btnEmpleados, btnPuestos, btnDepartamentos,
                btnCentrosCosto, btnTurnos, btnCatalogosSat);
            RegistrarSeccion(btnSeccionReportes, "REPORTES", btnReportes);
            RegistrarSeccion(btnSeccionAdministracion, "ADMINISTRACIÓN", btnUsuarios, btnPermisos, btnFormulas,
                btnBitacoras, btnConfiguracion);
            _seccionAbierta = btnSeccionNomina;
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            try
            {
                ConfigurarSesion();
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Menú principal");
            }
        }

        private void FrmPrincipal_Shown(object sender, EventArgs e)
        {
            if (!SesionActual.HayEmpresa) MostrarSelectorEmpresa();
        }

        private void MostrarSelectorEmpresa()
        {
            try
            {
                if (SesionActual.HayEmpresa) return;
                if (_formularioActual is FrmSeleccionarEmpresa)
                    return;
                var selector = new FrmSeleccionarEmpresa();
                selector.EmpresaSeleccionada += delegate
                {
                    CerrarFormularioActual();
                    ActualizarEmpresaActual();
                };
                AbrirFormulario(selector, "Seleccionar empresa", null, false);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Seleccionar empresa");
            }
        }

        #region Estado de la ventana

        // La ventana principal solo puede estar maximizada (Windows la ajusta al área de trabajo del escritorio en el que se
        // encuentra) o minimizada: no se restaura a un tamaño intermedio, no se mueve y no se redimensiona.
        // MaximizeBox se deja habilitado a propósito: sin ese estilo Windows maximiza a pantalla completa y tapa la barra de tareas.
        private const int WM_WINDOWPOSCHANGED = 0x0047;
        private const int WM_SYSCOMMAND = 0x0112;
        private const int SC_SIZE = 0xF000;
        private const int SC_MOVE = 0xF010;
        private const int SC_RESTORE = 0xF120;
        private bool _maximizacionPendiente;

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_SYSCOMMAND)
            {
                int comando = (int)(m.WParam.ToInt64() & 0xFFF0);
                bool restaurarMaximizada = comando == SC_RESTORE && WindowState == FormWindowState.Maximized;
                if (comando == SC_SIZE || comando == SC_MOVE || restaurarMaximizada)
                {
                    return;
                }
            }

            base.WndProc(ref m);

            // Respaldo para los caminos que no pasan por WM_SYSCOMMAND (por ejemplo el atajo Win + flecha abajo).
            if (m.Msg == WM_WINDOWPOSCHANGED && WindowState == FormWindowState.Normal && !_maximizacionPendiente)
            {
                _maximizacionPendiente = true;
                BeginInvoke(new Action(VolverAMaximizar));
            }
        }

        private void VolverAMaximizar()
        {
            _maximizacionPendiente = false;
            if (!IsDisposed && WindowState == FormWindowState.Normal)
            {
                WindowState = FormWindowState.Maximized;
            }
        }

        #endregion

        private void FrmPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                try
                {
                    ExigirSinOperacionPendiente();
                }
                catch (ExcepcionNegocio ex)
                {
                    e.Cancel = true;
                    Mensajes.Mostrar(ex, "Menú principal");
                    return;
                }
            }

            try
            {
                if (SesionActual.HaySesion)
                {
                    _autenticacion.CerrarSesion();
                }
            }
            catch (ExcepcionNegocio)
            {
                // Sin conexión al cerrar: el token de sesión expira por sí solo en el servidor.
            }
        }

        private void ConfigurarSesion()
        {
            SesionUsuario sesion = SesionActual.Usuario;
            lblUsuarioSesion.Text = sesion.NombreMostrar + "  (" + sesion.NombreUsuario + ")";
            lblRolSesion.Text = "Rol: " + sesion.RolesTexto;
            tmrSesion.Start();

            bool accesoNomina = ControlAcceso.PuedeAcceder(ModuloSistema.Nomina);
            bool accesoPeriodos = ControlAcceso.PuedeAcceder(ModuloSistema.Periodos);
            bool accesoEmpleados = ControlAcceso.PuedeAcceder(ModuloSistema.Empleados);
            bool accesoRecibos = ControlAcceso.PuedeAcceder(ModuloSistema.Recibos);
            bool accesoConfiguracion = ControlAcceso.PuedeAcceder(ModuloSistema.Configuracion);
            bool accesoUsuarios = ControlAcceso.PuedeAcceder(ModuloSistema.Usuarios);

            btnNomina.Visible = accesoNomina;
            lblSeccionPrincipal.Visible = accesoNomina;

            _permitidos.Clear();
            Permitir(btnPeriodos, accesoPeriodos);
            Permitir(btnRecibos, accesoRecibos);
            Permitir(btnCfdi, accesoRecibos);
            Permitir(btnDispersion, accesoNomina);

            Permitir(btnVacaciones, accesoEmpleados);
            Permitir(btnAguinaldo, accesoEmpleados);
            Permitir(btnPtu, accesoNomina);
            Permitir(btnAjusteAnual, accesoNomina);

            Permitir(btnMovimientosImss, accesoEmpleados);

            Permitir(btnEmpresa, ControlAcceso.PuedeAcceder(ModuloSistema.Empresa));
            Permitir(btnEmpleados, accesoEmpleados);
            Permitir(btnPuestos, ControlAcceso.PuedeAcceder(ModuloSistema.Puestos));
            Permitir(btnDepartamentos, ControlAcceso.PuedeAcceder(ModuloSistema.Departamentos));
            Permitir(btnCentrosCosto, ControlAcceso.PuedeAcceder(ModuloSistema.CentrosCosto));
            Permitir(btnTurnos, accesoConfiguracion);
            Permitir(btnCatalogosSat, accesoConfiguracion);

            Permitir(btnReportes, accesoRecibos);

            Permitir(btnUsuarios, accesoUsuarios);
            Permitir(btnPermisos, accesoUsuarios);
            Permitir(btnFormulas, accesoConfiguracion);
            Permitir(btnBitacoras, accesoConfiguracion);
            Permitir(btnConfiguracion, accesoConfiguracion);
            AplicarMenu();

            // Dashboard de Inicio
            lblTitulo.Text = "Inicio";
            lblBienvenidaTitulo.Text = "Bienvenido(a), " + sesion.NombreMostrar;
            btnAccesoRapidoNomina.Visible = accesoNomina;
            btnAccesoRapidoEmpleados.Visible = accesoEmpleados;
            btnAccesoRapidoRecibos.Visible = accesoRecibos;
            pnlInicio.Visible = true;
            ActualizarEmpresaActual();
        }

        private void ActualizarEmpresaActual()
        {
            bool hayEmpresa = SesionActual.HayEmpresa;
            lblSubtitulo.Text = hayEmpresa
                ? SesionActual.NombreEmpresa + "  |  " + SesionActual.RFCEmpresa
                : "Sin empresa seleccionada";
            Text = hayEmpresa ? "NomiMex - " + SesionActual.NombreEmpresa : "NomiMex - Seleccionar empresa";
            btnCerrarEmpresa.Enabled = hayEmpresa;
            btnNomina.Enabled = hayEmpresa;
            btnPeriodos.Enabled = hayEmpresa;
            btnPtu.Enabled = hayEmpresa;
            btnAjusteAnual.Enabled = hayEmpresa;
            btnVacaciones.Enabled = hayEmpresa;
            btnAguinaldo.Enabled = hayEmpresa;
            btnEmpleados.Enabled = hayEmpresa;
            btnPuestos.Enabled = hayEmpresa;
            btnDepartamentos.Enabled = hayEmpresa;
            btnRecibos.Enabled = hayEmpresa;
            btnReportes.Enabled = hayEmpresa;
            btnDispersion.Enabled = hayEmpresa;
            btnMovimientosImss.Enabled = hayEmpresa;
            btnCfdi.Enabled = hayEmpresa;
            btnAccesoRapidoNomina.Enabled = hayEmpresa;
            btnAccesoRapidoEmpleados.Enabled = hayEmpresa;
            btnAccesoRapidoRecibos.Enabled = hayEmpresa;
            lblBienvenidaSub.Text = hayEmpresa
                ? "Empresa: " + SesionActual.NombreEmpresa + ". Para trabajar con otra, use Cerrar empresa."
                : "Seleccione una empresa antes de abrir los módulos operativos.";
            ActualizarTablero();
        }

        // Tablero de inicio: indicadores de la empresa activa con color según su gravedad (0 normal, 1 aviso, 2 crítico).
        private void ActualizarTablero()
        {
            tlpIndicadores.Visible = SesionActual.HayEmpresa;
            if (!SesionActual.HayEmpresa) return;
            try
            {
                IndicadoresTablero i = _tablero.Obtener(SesionActual.EmpresaId.Value);
                Indicador(lblIndEmpleadosValor, lblIndEmpleadosDetalle, i.EmpleadosActivos.ToString("N0"), "trabajadores sin baja", 0);
                Indicador(lblIndPeriodosValor, lblIndPeriodosDetalle, i.PeriodosAbiertos.ToString("N0"), "ya iniciados y sin cerrar", i.PeriodosAbiertos > 1 ? 1 : 0);
                Indicador(lblIndNetoValor, lblIndNetoDetalle, i.NetoUltimoPeriodo.ToString("C2"),
                    i.FechaPagoUltimoPeriodo.HasValue
                        ? "pagado el " + i.FechaPagoUltimoPeriodo.Value.ToString("dd/MM/yyyy") + " a " + i.TrabajadoresUltimoPeriodo + " trabajador(es)"
                        : "aún no hay periodos cerrados", 0);
                Indicador(lblIndCfdiValor, lblIndCfdiDetalle, i.CfdiPendientes.ToString("N0"),
                    i.CfdiConError > 0 ? i.CfdiConError + " con error de timbrado" : "se timbran en CFDI de nómina",
                    i.CfdiConError > 0 ? 2 : i.CfdiPendientes > 0 ? 1 : 0);
                int? dias = i.VigenciaCsd.HasValue ? (int)(i.VigenciaCsd.Value.Date - DateTime.Today).TotalDays : (int?)null;
                Indicador(lblIndCsdValor, lblIndCsdDetalle, dias.HasValue ? (dias.Value < 0 ? "Vencido" : dias.Value + " días") : "Sin CSD",
                    i.VigenciaCsd.HasValue ? "vence el " + i.VigenciaCsd.Value.ToString("dd/MM/yyyy") : "cárguelo en Empresa › Certificados CSD",
                    !dias.HasValue || dias.Value <= 0 ? 2 : dias.Value <= 30 ? 1 : 0);
                Indicador(lblIndExpedientesValor, lblIndExpedientesDetalle, i.ExpedientesIncompletos.ToString("N0"),
                    "sin RFC, CURP, CP, régimen, NSS o SDI", i.ExpedientesIncompletos > 0 ? 1 : 0);
            }
            catch (Exception ex)
            {
                lblIndEmpleadosDetalle.Text = "No se pudieron leer los indicadores: " + ex.Message;
            }
        }

        private static void Indicador(Label valor, Label detalle, string texto, string descripcion, int gravedad)
        {
            valor.Text = texto;
            valor.ForeColor = gravedad == 2 ? Color.FromArgb(185, 28, 28) : gravedad == 1 ? Color.FromArgb(180, 83, 9) : Color.FromArgb(15, 44, 89);
            detalle.Text = descripcion;
        }

        private void AbrirFormulario(Form formulario, string titulo, Button boton, bool requiereEmpresa = true)
        {
            try
            {
                if (requiereEmpresa) SesionActual.ExigirEmpresaSeleccionada();
                CerrarFormularioActual();
            }
            catch
            {
                formulario.Dispose();
                throw;
            }
            formulario.TopLevel = false;
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.Dock = DockStyle.Fill;
            formulario.AccessibleName = titulo;

            pnlContenedor.Controls.Add(formulario);
            pnlInicio.Visible = false;
            formulario.BringToFront();
            formulario.Show();

            _formularioActual = formulario;
            lblTitulo.Text = "NomiMex";
            MarcarBotonActivo(boton);
        }

        private void CerrarFormularioActual()
        {
            ExigirSinOperacionPendiente();
            if (_formularioActual != null)
            {
                pnlContenedor.Controls.Remove(_formularioActual);
                _formularioActual.Dispose();
                _formularioActual = null;
            }
            MarcarBotonActivo(null);
            pnlInicio.Visible = true;
            lblTitulo.Text = "Inicio";
            ActualizarTablero();
        }

        private void ExigirSinOperacionPendiente()
        {
            FrmReportes reportes = _formularioActual as FrmReportes;
            if (reportes != null && reportes.EnvioEnCurso)
                throw new ExcepcionNegocio("Hay un envío de correo en curso. Espere a que termine antes de cerrar el formulario o la empresa.");
            FrmConfiguracion configuracion = _formularioActual as FrmConfiguracion;
            if (configuracion != null && configuracion.RespaldoEnCurso)
                throw new ExcepcionNegocio("Hay un respaldo en curso. Espere a que termine antes de cerrar el formulario o la sesión.");
        }

        private void MarcarBotonActivo(Button boton)
        {
            if (_botonActivo != null)
            {
                _botonActivo.BackColor = (_botonActivo == btnNomina) ? ColorMenuNomina : ColorMenu;
            }
            _botonActivo = boton;
            if (_botonActivo != null)
            {
                _botonActivo.BackColor = ColorMenuActivo;
                Button seccion = SeccionDe(_botonActivo);
                if (seccion != null) _seccionAbierta = seccion;
            }
            AplicarMenu();
        }

        #region Menú lateral por secciones

        private void RegistrarSeccion(Button encabezado, string titulo, params Button[] opciones)
        {
            _secciones.Add(encabezado, opciones);
            _titulosSeccion.Add(encabezado, titulo);
        }

        private void Permitir(Button opcion, bool permitido)
        {
            if (permitido) _permitidos.Add(opcion);
        }

        private Button SeccionDe(Button opcion)
        {
            foreach (KeyValuePair<Button, Button[]> seccion in _secciones)
            {
                if (Array.IndexOf(seccion.Value, opcion) >= 0) return seccion.Key;
            }
            return null;
        }

        // Acordeón: solo una sección abierta a la vez; las opciones sin permiso no se muestran y una sección sin opciones permitidas se oculta.
        private void AplicarMenu()
        {
            pnlNav.SuspendLayout();
            try
            {
                Button seccionActiva = _botonActivo == null ? null : SeccionDe(_botonActivo);
                foreach (KeyValuePair<Button, Button[]> seccion in _secciones)
                {
                    bool abierta = seccion.Key == _seccionAbierta;
                    bool algunaPermitida = false;
                    foreach (Button opcion in seccion.Value)
                    {
                        bool permitida = _permitidos.Contains(opcion);
                        algunaPermitida |= permitida;
                        opcion.Visible = permitida && abierta;
                    }
                    seccion.Key.Visible = algunaPermitida;
                    seccion.Key.Text = (abierta ? "▾  " : "▸  ") + _titulosSeccion[seccion.Key];
                    seccion.Key.ForeColor = seccion.Key == seccionActiva ? ColorSeccionActiva
                        : abierta ? ColorSeccionAbierta : ColorSeccion;
                }
            }
            finally
            {
                pnlNav.ResumeLayout(true);
            }
        }

        private void btnSeccion_Click(object sender, EventArgs e)
        {
            Button encabezado = (Button)sender;
            _seccionAbierta = _seccionAbierta == encabezado ? null : encabezado;
            AplicarMenu();
        }

        #endregion

        private void AbrirModuloNomina()
        {
            try
            {
                SesionActual.ExigirEmpresaSeleccionada();
                AbrirFormulario(new FrmProcNomina(), "Proceso de nómina", btnNomina);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Nómina");
            }
        }

        private void AbrirModuloEmpleados()
        {
            try
            {
                SesionActual.ExigirEmpresaSeleccionada();
                AbrirFormulario(new FrmCatEmpleados(), "Catálogo de empleados", btnEmpleados);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Empleados");
            }
        }

        private void AbrirModuloRecibos()
        {
            try
            {
                SesionActual.ExigirEmpresaSeleccionada();
                AbrirFormulario(new FrmDocRecibos(), "Recibos de nómina", btnRecibos);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Recibos");
            }
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            try
            {
                if (SesionActual.HayEmpresa) CerrarFormularioActual();
                else MostrarSelectorEmpresa();
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Inicio"); }
        }

        private void btnCerrarEmpresa_Click(object sender, EventArgs e)
        {
            try
            {
                if (!SesionActual.HayEmpresa) return;
                if (!Mensajes.ConfirmarAccionCritica("Se cerrará la empresa " + SesionActual.NombreEmpresa +
                    " y el formulario abierto. Los cambios sin guardar se descartarán.\n\n" +
                    "Su sesión seguirá abierta y podrá seleccionar otra empresa. ¿Desea continuar?", "Cerrar empresa"))
                    return;
                CerrarEmpresaActual();
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Cerrar empresa"); }
        }

        private void CerrarEmpresaActual()
        {
            CerrarFormularioActual();
            SesionActual.CerrarEmpresa();
            ActualizarEmpresaActual();
            MostrarSelectorEmpresa();
        }

        private void btnNomina_Click(object sender, EventArgs e)
        {
            AbrirModuloNomina();
        }

        private void btnAccesoRapidoNomina_Click(object sender, EventArgs e)
        {
            AbrirModuloNomina();
        }

        private void btnAccesoRapidoEmpleados_Click(object sender, EventArgs e)
        {
            AbrirModuloEmpleados();
        }

        private void btnAccesoRapidoRecibos_Click(object sender, EventArgs e)
        {
            AbrirModuloRecibos();
        }

        private void btnPeriodos_Click(object sender, EventArgs e)
        {
            try
            {
                SesionActual.ExigirEmpresaSeleccionada();
                AbrirFormulario(new FrmConfigPeriodos(), "Periodos y días festivos", btnPeriodos);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Periodos"); }
        }

        private void btnEmpresa_Click(object sender, EventArgs e)
        {
            try
            {
                var empresas = new FrmCatEmpresa();
                empresas.EmpresasActualizadas += delegate
                {
                    ActualizarEmpresaActual();
                    if (!SesionActual.HayEmpresa)
                        BeginInvoke(new Action(MostrarSelectorEmpresa));
                };
                AbrirFormulario(empresas, "Catálogo de empresas", btnEmpresa, false);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Empresas"); }
        }

        private void btnEmpleados_Click(object sender, EventArgs e)
        {
            AbrirModuloEmpleados();
        }

        private void btnPuestos_Click(object sender, EventArgs e)
        {
            try { AbrirFormulario(new FrmCatPuestos(), "Catálogo de puestos", btnPuestos); }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Puestos"); }
        }

        private void btnDepartamentos_Click(object sender, EventArgs e)
        {
            try { AbrirFormulario(new FrmCatDepartamentos(), "Catálogo de departamentos", btnDepartamentos); }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Departamentos"); }
        }

        private void btnCentrosCosto_Click(object sender, EventArgs e)
        {
            try { AbrirFormulario(new FrmCatCentrosCosto(), "Catálogo de centros de costo", btnCentrosCosto, false); }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Centros de costo"); }
        }

        private void btnPtu_Click(object sender, EventArgs e)
        {
            try { AbrirFormulario(new FrmPtu(), "Reparto de PTU", btnPtu); }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Reparto de PTU"); }
        }

        private void btnAjusteAnual_Click(object sender, EventArgs e)
        {
            try { AbrirFormulario(new FrmAjusteAnual(), "Ajuste anual de ISR", btnAjusteAnual); }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Ajuste anual de ISR"); }
        }

        private void btnPermisos_Click(object sender, EventArgs e)
        {
            try { AbrirFormulario(new FrmRolesPermisos(), "Permisos por rol", btnPermisos, false); }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Permisos por rol"); }
        }


        private void btnRecibos_Click(object sender, EventArgs e)
        {
            AbrirModuloRecibos();
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            try
            {
                FrmProcNomina nomina = _formularioActual as FrmProcNomina;
                AbrirFormulario(new FrmReportes(nomina == null ? null : nomina.PeriodoSeleccionadoParaReporte),
                    "Reportes", btnReportes);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Reportes"); }
        }

        private void btnDispersion_Click(object sender, EventArgs e)
        {
            try { AbrirFormulario(new FrmDispersion(), "Dispersión bancaria", btnDispersion); }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Dispersión bancaria"); }
        }

        private void btnMovimientosImss_Click(object sender, EventArgs e)
        {
            try { AbrirFormulario(new FrmMovimientosImss(), "Movimientos IMSS", btnMovimientosImss); }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Movimientos IMSS"); }
        }

        private void btnCfdi_Click(object sender, EventArgs e)
        {
            try { AbrirFormulario(new FrmCfdi(), "CFDI de nómina", btnCfdi); }
            catch (Exception ex) { Mensajes.Mostrar(ex, "CFDI de nómina"); }
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            try { AbrirFormulario(new FrmCatUsuarios(), "Usuarios y roles", btnUsuarios, false); }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Usuarios"); }
        }

        private void btnCatalogosSat_Click(object sender, EventArgs e)
        {
            try { AbrirFormulario(new FrmCatSatCatalogos(), "Catálogos del SAT", btnCatalogosSat, false); }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Catálogos del SAT"); }
        }

        private void btnConfiguracion_Click(object sender, EventArgs e)
        {
            try
            {
                using (FrmConfiguracion frm = new FrmConfiguracion(false))
                {
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Configuración");
            }
        }

        private void btnVacaciones_Click(object sender, EventArgs e)
        {
            try
            {
                SesionActual.ExigirEmpresaSeleccionada();
                using (FrmCalculoVacaciones frm = new FrmCalculoVacaciones())
                {
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Vacaciones"); }
        }

        private void btnAguinaldo_Click(object sender, EventArgs e)
        {
            try
            {
                SesionActual.ExigirEmpresaSeleccionada();
                using (FrmCalculoAguinaldo frm = new FrmCalculoAguinaldo())
                {
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Aguinaldo"); }
        }

        private void btnTurnos_Click(object sender, EventArgs e)
        {
            try
            {
                using (FrmTurnos frm = new FrmTurnos())
                {
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Turnos"); }
        }

        private void btnFormulas_Click(object sender, EventArgs e)
        {
            try
            {
                using (FrmFormulasCalculo frm = new FrmFormulasCalculo())
                {
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Fórmulas de cálculo"); }
        }

        private void btnBitacoras_Click(object sender, EventArgs e)
        {
            try
            {
                using (FrmBitacoras frm = new FrmBitacoras())
                {
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Bitácoras"); }
        }

        private void btnMiContrasena_Click(object sender, EventArgs e)
        {
            try
            {
                using (FrmCambiarContrasena frm = new FrmCambiarContrasena(ModoCambioContrasena.Voluntario))
                {
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Cambiar contraseña");
            }
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            if (!Mensajes.Confirmar("¿Desea cerrar la sesión actual?", "Cerrar sesión"))
            {
                return;
            }

            ReiniciarSesion();
        }

        // La sesión dura SeguridadMinutosSesion minutos desde el inicio; al vencer se cierra y se pide iniciar de nuevo
        private void tmrSesion_Tick(object sender, EventArgs e)
        {
            if (_atendiendoExpiracion || !SesionActual.Expirada) return;
            _atendiendoExpiracion = true;
            try
            {
                Mensajes.Advertencia("Su sesión expiró. Inicie sesión de nuevo para continuar.", "Sesión expirada");
                ReiniciarSesion();
            }
            finally
            {
                _atendiendoExpiracion = false;
            }
        }

        private void ReiniciarSesion()
        {
            try
            {
                CerrarFormularioActual();
                _autenticacion.CerrarSesion();
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Cerrar sesión");
            }

            if (SesionActual.HaySesion) return;
            ActualizarEmpresaActual();
            Hide();
            using (FrmLogin login = new FrmLogin())
            {
                if (login.ShowDialog() == DialogResult.OK)
                {
                    ConfigurarSesion();
                    Show();
                    MostrarSelectorEmpresa();
                }
                else
                {
                    Close();
                }
            }
        }
    }
}
