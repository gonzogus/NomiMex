using NomiMex.Entidades.Constantes;
using NomiMex.Entidades.Seguridad;
using NomiMex.Entidades.Vistas;
using NomiMex.Negocio;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace NomiMex.Presentacion.Formularios
{
    public partial class FrmPrincipal : Form
    {
        private static readonly Color ColorMenu = Color.FromArgb(15, 44, 89);
        private static readonly Color ColorMenuNomina = Color.FromArgb(20, 62, 122);
        private static readonly Color ColorMenuActivo = Color.FromArgb(0, 135, 90);

        private readonly AutenticacionBLL _autenticacion = new AutenticacionBLL();
        private readonly TableroBLL _tablero = new TableroBLL();
        private Form _formularioActual;
        private Button _botonActivo;

        public FrmPrincipal()
        {
            InitializeComponent();
            Icon = Marca.Icono;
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
            LblUsuarioSesion.Text = sesion.NombreMostrar + "  (" + sesion.NombreUsuario + ")";
            LblRolSesion.Text = "Rol: " + sesion.RolesTexto;

            bool accesoNomina = ControlAcceso.PuedeAcceder(ModuloSistema.Nomina);
            bool accesoPeriodos = ControlAcceso.PuedeAcceder(ModuloSistema.Periodos);
            bool accesoEmpleados = ControlAcceso.PuedeAcceder(ModuloSistema.Empleados);
            bool accesoRecibos = ControlAcceso.PuedeAcceder(ModuloSistema.Recibos);

            // Módulo Principal (a la mano)
            BtnNomina.Visible = accesoNomina;
            BtnPeriodos.Visible = accesoPeriodos;
            BtnPtu.Visible = accesoNomina;
            BtnAjusteAnual.Visible = accesoNomina;
            LblSeccionPrincipal.Visible = BtnNomina.Visible || BtnPeriodos.Visible || BtnPtu.Visible;

            // Catálogos (sin Estados)
            BtnEmpresa.Visible = ControlAcceso.PuedeAcceder(ModuloSistema.Empresa);
            BtnEmpleados.Visible = accesoEmpleados;
            BtnPuestos.Visible = ControlAcceso.PuedeAcceder(ModuloSistema.Puestos);
            BtnDepartamentos.Visible = ControlAcceso.PuedeAcceder(ModuloSistema.Departamentos);
            BtnCentrosCosto.Visible = ControlAcceso.PuedeAcceder(ModuloSistema.CentrosCosto);
            LblSeccionCatalogos.Visible = BtnEmpresa.Visible || BtnEmpleados.Visible || BtnPuestos.Visible ||
                                          BtnDepartamentos.Visible || BtnCentrosCosto.Visible;

            // Documentos
            BtnRecibos.Visible = accesoRecibos;
            BtnReportes.Visible = accesoRecibos;
            BtnDispersion.Visible = accesoNomina;
            BtnMovimientosImss.Visible = accesoEmpleados;
            BtnCfdi.Visible = accesoRecibos;
            LblSeccionDocumentos.Visible = BtnRecibos.Visible || BtnReportes.Visible ||
                                           BtnDispersion.Visible || BtnMovimientosImss.Visible || BtnCfdi.Visible;

            // Administración y Configuración
            BtnUsuarios.Visible = ControlAcceso.PuedeAcceder(ModuloSistema.Usuarios);
            BtnPermisos.Visible = BtnUsuarios.Visible;
            LblSeccionAdministracion.Visible = BtnUsuarios.Visible;

            BtnCatalogosSat.Visible = ControlAcceso.PuedeAcceder(ModuloSistema.Configuracion);
            BtnConfiguracion.Visible = ControlAcceso.PuedeAcceder(ModuloSistema.Configuracion);
            LblSeccionConfiguracion.Visible = BtnCatalogosSat.Visible || BtnConfiguracion.Visible;

            // Dashboard de Inicio
            LblModulo.Text = "Inicio";
            LblBienvenidaTitulo.Text = "Bienvenido(a), " + sesion.NombreMostrar;
            BtnAccesoRapidoNomina.Visible = accesoNomina;
            BtnAccesoRapidoEmpleados.Visible = accesoEmpleados;
            BtnAccesoRapidoRecibos.Visible = accesoRecibos;
            PnlInicio.Visible = true;
            ActualizarEmpresaActual();
        }

        private void ActualizarEmpresaActual()
        {
            bool hayEmpresa = SesionActual.HayEmpresa;
            LblEmpresaSesion.Text = hayEmpresa
                ? SesionActual.NombreEmpresa + "  |  " + SesionActual.RFCEmpresa
                : "Sin empresa seleccionada";
            Text = hayEmpresa ? "NomiMex - " + SesionActual.NombreEmpresa : "NomiMex - Seleccionar empresa";
            BtnCerrarEmpresa.Enabled = hayEmpresa;
            BtnNomina.Enabled = hayEmpresa;
            BtnPeriodos.Enabled = hayEmpresa;
            BtnPtu.Enabled = hayEmpresa;
            BtnAjusteAnual.Enabled = hayEmpresa;
            BtnEmpleados.Enabled = hayEmpresa;
            BtnPuestos.Enabled = hayEmpresa;
            BtnDepartamentos.Enabled = hayEmpresa;
            BtnRecibos.Enabled = hayEmpresa;
            BtnReportes.Enabled = hayEmpresa;
            BtnDispersion.Enabled = hayEmpresa;
            BtnMovimientosImss.Enabled = hayEmpresa;
            BtnCfdi.Enabled = hayEmpresa;
            BtnAccesoRapidoNomina.Enabled = hayEmpresa;
            BtnAccesoRapidoEmpleados.Enabled = hayEmpresa;
            BtnAccesoRapidoRecibos.Enabled = hayEmpresa;
            LblBienvenidaSub.Text = hayEmpresa
                ? "Empresa: " + SesionActual.NombreEmpresa + ". Para trabajar con otra, use Cerrar empresa."
                : "Seleccione una empresa antes de abrir los módulos operativos.";
            ActualizarTablero();
        }

        // Tablero de inicio: indicadores de la empresa activa con color según su gravedad (0 normal, 1 aviso, 2 crítico).
        private void ActualizarTablero()
        {
            TlpIndicadores.Visible = SesionActual.HayEmpresa;
            if (!SesionActual.HayEmpresa) return;
            try
            {
                IndicadoresTablero i = _tablero.Obtener(SesionActual.EmpresaId.Value);
                Indicador(LblIndEmpleadosValor, LblIndEmpleadosDetalle, i.EmpleadosActivos.ToString("N0"), "trabajadores sin baja", 0);
                Indicador(LblIndPeriodosValor, LblIndPeriodosDetalle, i.PeriodosAbiertos.ToString("N0"), "ya iniciados y sin cerrar", i.PeriodosAbiertos > 1 ? 1 : 0);
                Indicador(LblIndNetoValor, LblIndNetoDetalle, i.NetoUltimoPeriodo.ToString("C2"),
                    i.FechaPagoUltimoPeriodo.HasValue
                        ? "pagado el " + i.FechaPagoUltimoPeriodo.Value.ToString("dd/MM/yyyy") + " a " + i.TrabajadoresUltimoPeriodo + " trabajador(es)"
                        : "aún no hay periodos cerrados", 0);
                Indicador(LblIndCfdiValor, LblIndCfdiDetalle, i.CfdiPendientes.ToString("N0"),
                    i.CfdiConError > 0 ? i.CfdiConError + " con error de timbrado" : "se timbran en CFDI de nómina",
                    i.CfdiConError > 0 ? 2 : i.CfdiPendientes > 0 ? 1 : 0);
                int? dias = i.VigenciaCsd.HasValue ? (int)(i.VigenciaCsd.Value.Date - DateTime.Today).TotalDays : (int?)null;
                Indicador(LblIndCsdValor, LblIndCsdDetalle, dias.HasValue ? (dias.Value < 0 ? "Vencido" : dias.Value + " días") : "Sin CSD",
                    i.VigenciaCsd.HasValue ? "vence el " + i.VigenciaCsd.Value.ToString("dd/MM/yyyy") : "cárguelo en Empresa › Certificados CSD",
                    !dias.HasValue || dias.Value <= 0 ? 2 : dias.Value <= 30 ? 1 : 0);
                Indicador(LblIndExpedientesValor, LblIndExpedientesDetalle, i.ExpedientesIncompletos.ToString("N0"),
                    "sin RFC, CURP, CP, régimen, NSS o SDI", i.ExpedientesIncompletos > 0 ? 1 : 0);
            }
            catch (Exception ex)
            {
                LblIndEmpleadosDetalle.Text = "No se pudieron leer los indicadores: " + ex.Message;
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

            PnlContenedor.Controls.Add(formulario);
            PnlInicio.Visible = false;
            formulario.BringToFront();
            formulario.Show();

            _formularioActual = formulario;
            LblModulo.Text = titulo;
            MarcarBotonActivo(boton);
        }

        private void CerrarFormularioActual()
        {
            ExigirSinOperacionPendiente();
            if (_formularioActual != null)
            {
                PnlContenedor.Controls.Remove(_formularioActual);
                _formularioActual.Dispose();
                _formularioActual = null;
            }
            MarcarBotonActivo(null);
            PnlInicio.Visible = true;
            LblModulo.Text = "Inicio";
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
                _botonActivo.BackColor = (_botonActivo == BtnNomina) ? ColorMenuNomina : ColorMenu;
            }
            _botonActivo = boton;
            if (_botonActivo != null)
            {
                _botonActivo.BackColor = ColorMenuActivo;
            }
        }

        private void AbrirModuloNomina()
        {
            try
            {
                SesionActual.ExigirEmpresaSeleccionada();
                AbrirFormulario(new FrmProcNomina(), "Proceso de nómina", BtnNomina);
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
                AbrirFormulario(new FrmCatEmpleados(), "Catálogo de empleados", BtnEmpleados);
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
                AbrirFormulario(new FrmDocRecibos(), "Recibos de nómina", BtnRecibos);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Recibos");
            }
        }

        private void BtnInicio_Click(object sender, EventArgs e)
        {
            try
            {
                if (SesionActual.HayEmpresa) CerrarFormularioActual();
                else MostrarSelectorEmpresa();
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Inicio"); }
        }

        private void BtnCerrarEmpresa_Click(object sender, EventArgs e)
        {
            try
            {
                if (!SesionActual.HayEmpresa) return;
                if (!Mensajes.Confirmar("Se cerrará la empresa " + SesionActual.NombreEmpresa +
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

        private void BtnNomina_Click(object sender, EventArgs e)
        {
            AbrirModuloNomina();
        }

        private void BtnAccesoRapidoNomina_Click(object sender, EventArgs e)
        {
            AbrirModuloNomina();
        }

        private void BtnAccesoRapidoEmpleados_Click(object sender, EventArgs e)
        {
            AbrirModuloEmpleados();
        }

        private void BtnAccesoRapidoRecibos_Click(object sender, EventArgs e)
        {
            AbrirModuloRecibos();
        }

        private void BtnPeriodos_Click(object sender, EventArgs e)
        {
            try
            {
                SesionActual.ExigirEmpresaSeleccionada();
                AbrirFormulario(new FrmConfigPeriodos(), "Periodos y días festivos", BtnPeriodos);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Periodos"); }
        }

        private void BtnEmpresa_Click(object sender, EventArgs e)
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
                AbrirFormulario(empresas, "Catálogo de empresas", BtnEmpresa, false);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Empresas"); }
        }

        private void BtnEmpleados_Click(object sender, EventArgs e)
        {
            AbrirModuloEmpleados();
        }

        private void BtnPuestos_Click(object sender, EventArgs e)
        {
            try { AbrirFormulario(new FrmCatPuestos(), "Catálogo de puestos", BtnPuestos); }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Puestos"); }
        }

        private void BtnDepartamentos_Click(object sender, EventArgs e)
        {
            try { AbrirFormulario(new FrmCatDepartamentos(), "Catálogo de departamentos", BtnDepartamentos); }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Departamentos"); }
        }

        private void BtnCentrosCosto_Click(object sender, EventArgs e)
        {
            try { AbrirFormulario(new FrmCatCentrosCosto(), "Catálogo de centros de costo", BtnCentrosCosto, false); }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Centros de costo"); }
        }

        private void BtnPtu_Click(object sender, EventArgs e)
        {
            try { AbrirFormulario(new FrmPtu(), "Reparto de PTU", BtnPtu); }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Reparto de PTU"); }
        }

        private void BtnAjusteAnual_Click(object sender, EventArgs e)
        {
            try { AbrirFormulario(new FrmAjusteAnual(), "Ajuste anual de ISR", BtnAjusteAnual); }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Ajuste anual de ISR"); }
        }

        private void BtnPermisos_Click(object sender, EventArgs e)
        {
            try { AbrirFormulario(new FrmRolesPermisos(), "Permisos por rol", BtnPermisos, false); }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Permisos por rol"); }
        }


        private void BtnRecibos_Click(object sender, EventArgs e)
        {
            AbrirModuloRecibos();
        }

        private void BtnReportes_Click(object sender, EventArgs e)
        {
            try
            {
                FrmProcNomina nomina = _formularioActual as FrmProcNomina;
                AbrirFormulario(new FrmReportes(nomina == null ? null : nomina.PeriodoSeleccionadoParaReporte),
                    "Reportes", BtnReportes);
            }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Reportes"); }
        }

        private void BtnDispersion_Click(object sender, EventArgs e)
        {
            try { AbrirFormulario(new FrmDispersion(), "Dispersión bancaria", BtnDispersion); }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Dispersión bancaria"); }
        }

        private void BtnMovimientosImss_Click(object sender, EventArgs e)
        {
            try { AbrirFormulario(new FrmMovimientosImss(), "Movimientos IMSS", BtnMovimientosImss); }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Movimientos IMSS"); }
        }

        private void BtnCfdi_Click(object sender, EventArgs e)
        {
            try { AbrirFormulario(new FrmCfdi(), "CFDI de nómina", BtnCfdi); }
            catch (Exception ex) { Mensajes.Mostrar(ex, "CFDI de nómina"); }
        }

        private void BtnUsuarios_Click(object sender, EventArgs e)
        {
            try { AbrirFormulario(new FrmCatUsuarios(), "Usuarios y roles", BtnUsuarios, false); }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Usuarios"); }
        }

        private void BtnCatalogosSat_Click(object sender, EventArgs e)
        {
            try { AbrirFormulario(new FrmCatSatCatalogos(), "Catálogos del SAT", BtnCatalogosSat, false); }
            catch (Exception ex) { Mensajes.Mostrar(ex, "Catálogos del SAT"); }
        }

        private void BtnConfiguracion_Click(object sender, EventArgs e)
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

        private void BtnMiContrasena_Click(object sender, EventArgs e)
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

        private void BtnCerrarSesion_Click(object sender, EventArgs e)
        {
            if (!Mensajes.Confirmar("¿Desea cerrar la sesión actual?", "Cerrar sesión"))
            {
                return;
            }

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
