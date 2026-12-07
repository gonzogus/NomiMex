using NomiMex.Entidades.Vistas;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using NomiMex.Entidades.Catalogos;
using NomiMex.Entidades.Constantes;
using NomiMex.Negocio;

namespace NomiMex.Presentacion.Formularios
{
    public partial class FrmCatEmpresa : Form
    {
        private readonly EmpresaBLL _empresaBll;
        private readonly CatalogoSatBLL _catalogoSatBll;

        private List<CatEmpresa> _empresas = new List<CatEmpresa>();
        private BindingList<EmpresaPeriodicidad> _periodicidadesEdicion = new BindingList<EmpresaPeriodicidad>();

        private int _empresaIdActual;
        private byte[] _logoBytes;
        private bool _logoModificado;
        private byte[] _cerBytes;
        private byte[] _keyBytes;
        private bool _enEdicion;
        private readonly bool _crearAlAbrir;
        private readonly bool _puedeEscribir;

        public event EventHandler EmpresasActualizadas;

        public FrmCatEmpresa() : this(false)
        {
        }

        public FrmCatEmpresa(bool crearAlAbrir)
        {
            InitializeComponent();
            Icon = Marca.Icono;
            _crearAlAbrir = crearAlAbrir;
            _empresaBll = new EmpresaBLL();
            _catalogoSatBll = new CatalogoSatBLL();
            _puedeEscribir = ControlAcceso.Puede(ModuloSistema.Empresa, AccionSistema.Escribir);
        }

        private void FrmCatEmpresa_Load(object sender, EventArgs e)
        {
            try
            {
                ConfigurarGridPeriodicidades();
                CargarCatalogosSat();
                CargarEmpresas();
                EstablecerModoEdicion(false);
                if (_crearAlAbrir && Permisos.Verificar(ModuloSistema.Empresa, AccionSistema.Escribir, "Empresas"))
                    btnNuevo_Click(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Empresas");
            }
        }

        private void ConfigurarGridPeriodicidades()
        {
            var diasSemana = new[]
            {
                new { Valor = (byte)1, Nombre = "1 - Lunes" },
                new { Valor = (byte)2, Nombre = "2 - Martes" },
                new { Valor = (byte)3, Nombre = "3 - Miércoles" },
                new { Valor = (byte)4, Nombre = "4 - Jueves" },
                new { Valor = (byte)5, Nombre = "5 - Viernes" },
                new { Valor = (byte)6, Nombre = "6 - Sábado" },
                new { Valor = (byte)7, Nombre = "7 - Domingo" }
            };

            colDiaInicio.DataSource = diasSemana;
            colDiaFin.DataSource = diasSemana;
            colDiaPago.DataSource = diasSemana;
            colDiaDescanso.DataSource = diasSemana;
            dgvPeriodicidades.DataSource = _periodicidadesEdicion;
        }

        private void CargarCatalogosSat()
        {
            EnlazarCatalogo(cmbRegimenFiscal, _catalogoSatBll.ListarRegimenesFiscales(), nameof(ItemCatalogoSat.Id));
            EnlazarCatalogo(cmbRiesgoPuesto, _catalogoSatBll.ListarRiesgosPuesto(), nameof(ItemCatalogoSat.Id));
            EnlazarCatalogo(cmbEstado, _catalogoSatBll.ListarEstados(), nameof(ItemCatalogoSat.Clave));
            EnlazarCatalogo(cmbPeriodicidadAgregar, _catalogoSatBll.ListarPeriodicidadesPago(), nameof(ItemCatalogoSat.Id));
        }

        // Los miembros se asignan antes que el origen de datos para que el enlace se valide una sola vez.
        private static void EnlazarCatalogo(ComboBox combo, List<ItemCatalogoSat> datos, string miembroValor)
        {
            combo.DataSource = null;
            combo.DisplayMember = nameof(ItemCatalogoSat.DescripcionCompleta);
            combo.ValueMember = miembroValor;
            combo.DataSource = datos;
        }

        private void CargarEmpresas(int seleccionarId = 0)
        {
            _empresas = _empresaBll.Listar(chkSoloActivas.Checked);
            AplicarFiltroEmpresas(seleccionarId);
        }

        private void AplicarFiltroEmpresas(int seleccionarId = 0)
        {
            string filtro = txtBuscar.Text.Trim();
            var filtradas = string.IsNullOrEmpty(filtro)
                ? _empresas
                : _empresas.Where(e =>
                    e.RazonSocial.IndexOf(filtro, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    e.RFC.IndexOf(filtro, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

            dgvEmpresas.DataSource = filtradas;

            if (filtradas.Count == 0)
            {
                LimpiarFormulario();
                return;
            }

            if (seleccionarId > 0)
            {
                for (int i = 0; i < filtradas.Count; i++)
                {
                    if (filtradas[i].EmpresaId == seleccionarId)
                    {
                        dgvEmpresas.Rows[i].Selected = true;
                        dgvEmpresas.CurrentCell = dgvEmpresas.Rows[i].Cells[0];
                        break;
                    }
                }
            }
        }

        private void CargarEmpresaEnFormulario(CatEmpresa emp)
        {
            if (emp == null)
            {
                LimpiarFormulario();
                return;
            }

            _empresaIdActual = emp.EmpresaId;
            txtRazonSocial.Text = emp.RazonSocial;
            txtNombreComercial.Text = emp.NombreComercial ?? string.Empty;
            txtRfc.Text = emp.RFC;
            txtCurp.Text = emp.CURP ?? string.Empty;
            if (emp.RegimenFiscalId.HasValue) cmbRegimenFiscal.SelectedValue = emp.RegimenFiscalId.Value;
            txtTelefono.Text = emp.Telefono ?? string.Empty;
            txtEmail.Text = emp.Email ?? string.Empty;
            chkActiva.Checked = emp.Activa;

            txtRegistroPatronal.Text = emp.RegistroPatronal ?? string.Empty;
            if (emp.RiesgoPuestoId.HasValue) cmbRiesgoPuesto.SelectedValue = emp.RiesgoPuestoId.Value;
            nudPrimaRiesgo.Value = emp.PrimaRiesgoTrabajoPct ?? 0.50000m;
            txtCodigoPostal.Text = emp.CodigoPostal;
            txtLugarExpedicion.Text = emp.LugarExpedicion;
            if (!string.IsNullOrEmpty(emp.ClaveEntidadFederativa)) cmbEstado.SelectedValue = emp.ClaveEntidadFederativa;
            txtMunicipio.Text = emp.Municipio ?? string.Empty;
            txtColonia.Text = emp.Colonia ?? string.Empty;
            txtCalle.Text = emp.Calle ?? string.Empty;
            txtNumExt.Text = emp.NumeroExterior ?? string.Empty;
            txtNumInt.Text = emp.NumeroInterior ?? string.Empty;

            EstablecerLogo(_empresaBll.ObtenerLogo(emp.EmpresaId), modificado: false);

            var periodicidades = _empresaBll.ListarPeriodicidades(emp.EmpresaId);
            _periodicidadesEdicion = new BindingList<EmpresaPeriodicidad>(periodicidades);
            dgvPeriodicidades.DataSource = _periodicidadesEdicion;

            _cerBytes = null;
            _keyBytes = null;
            txtRutaCer.Clear();
            txtRutaKey.Clear();
            txtPasswordKey.Clear();

            if (!string.IsNullOrEmpty(emp.NoCertificadoCSD))
            {
                lblCsdEstado.Text = $"CSD Vigente: {emp.NoCertificadoCSD} ({emp.VigenciaDesdeCSD:dd/MM/yyyy} - {emp.VigenciaHastaCSD:dd/MM/yyyy})";
                lblCsdEstado.ForeColor = emp.VigenciaHastaCSD < DateTime.Now ? Color.Firebrick : Color.FromArgb(0, 135, 90);
            }
            else
            {
                lblCsdEstado.Text = "Sin certificado CSD configurado";
                lblCsdEstado.ForeColor = Color.DarkGoldenrod;
            }
        }

        private void LimpiarFormulario()
        {
            _empresaIdActual = 0;
            txtRazonSocial.Clear();
            txtNombreComercial.Clear();
            txtRfc.Clear();
            txtCurp.Clear();
            if (cmbRegimenFiscal.Items.Count > 0) cmbRegimenFiscal.SelectedIndex = 0;
            txtTelefono.Clear();
            txtEmail.Clear();
            chkActiva.Checked = true;

            txtRegistroPatronal.Clear();
            if (cmbRiesgoPuesto.Items.Count > 0) cmbRiesgoPuesto.SelectedIndex = 0;
            nudPrimaRiesgo.Value = 0.50000m;
            txtCodigoPostal.Clear();
            txtLugarExpedicion.Clear();
            if (cmbEstado.Items.Count > 0) cmbEstado.SelectedIndex = 0;
            txtMunicipio.Clear();
            txtColonia.Clear();
            txtCalle.Clear();
            txtNumExt.Clear();
            txtNumInt.Clear();

            EstablecerLogo(null, modificado: false);

            _periodicidadesEdicion = new BindingList<EmpresaPeriodicidad>();
            dgvPeriodicidades.DataSource = _periodicidadesEdicion;

            _cerBytes = null;
            _keyBytes = null;
            txtRutaCer.Clear();
            txtRutaKey.Clear();
            txtPasswordKey.Clear();
            lblCsdEstado.Text = "Sin certificado CSD configurado";
            lblCsdEstado.ForeColor = Color.FromArgb(15, 44, 89);
        }

        private void EstablecerModoEdicion(bool editar)
        {
            _enEdicion = editar;
            btnNuevo.Enabled = _puedeEscribir && !editar;
            btnEditar.Enabled = _puedeEscribir && !editar && _empresaIdActual > 0;
            btnEliminar.Enabled = _puedeEscribir && !editar && _empresaIdActual > 0;
            btnPolitica.Enabled = !editar && _empresaIdActual > 0;
            btnGuardar.Enabled = editar;
            btnCancelar.Enabled = editar;
            dgvEmpresas.Enabled = !editar;
            if (!editar) errValidacion.Clear();

            HabilitarControlesTab(tabGenerales, editar);
            HabilitarControlesTab(tabPatronales, editar);
            HabilitarControlesTab(tabNomina, editar);
            HabilitarControlesTab(tabCsd, editar);
            dgvPeriodicidades.ReadOnly = !editar;
            if (dgvPeriodicidades.Columns.Count > 0)
                dgvPeriodicidades.Columns[0].ReadOnly = true;
        }

        private static void HabilitarControlesTab(Control contenedor, bool habilitar)
        {
            foreach (Control ctrl in contenedor.Controls)
            {
                if (ctrl is TextBox tb) tb.ReadOnly = !habilitar || tb.Name.StartsWith("txtRuta");
                else if (ctrl is ComboBox || ctrl is NumericUpDown || ctrl is CheckBox || ctrl is Button)
                    ctrl.Enabled = habilitar;
                else if (ctrl is Panel)
                    HabilitarControlesTab(ctrl, habilitar);
            }
        }

        private void EstablecerLogo(byte[] bytes, bool modificado)
        {
            _logoBytes = bytes;
            _logoModificado = modificado;

            var anterior = picLogo.Image;
            picLogo.Image = null;
            anterior?.Dispose();

            if (bytes != null && bytes.Length > 0)
            {
                using var ms = new MemoryStream(bytes);
                picLogo.Image = Image.FromStream(ms);
            }
        }

        private CatEmpresa LeerFormulario()
        {
            dgvPeriodicidades.EndEdit();
            return new CatEmpresa
            {
                EmpresaId = _empresaIdActual,
                RazonSocial = txtRazonSocial.Text,
                NombreComercial = string.IsNullOrWhiteSpace(txtNombreComercial.Text) ? null : txtNombreComercial.Text,
                RFC = txtRfc.Text,
                CURP = string.IsNullOrWhiteSpace(txtCurp.Text) ? null : txtCurp.Text,
                RegimenFiscalId = cmbRegimenFiscal.SelectedValue as int?,
                Telefono = string.IsNullOrWhiteSpace(txtTelefono.Text) ? null : txtTelefono.Text,
                Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text,
                Activa = chkActiva.Checked,
                RegistroPatronal = string.IsNullOrWhiteSpace(txtRegistroPatronal.Text) ? null : txtRegistroPatronal.Text,
                RiesgoPuestoId = cmbRiesgoPuesto.SelectedValue as int?,
                PrimaRiesgoTrabajoPct = nudPrimaRiesgo.Value,
                CodigoPostal = txtCodigoPostal.Text,
                LugarExpedicion = txtLugarExpedicion.Text,
                ClaveEntidadFederativa = cmbEstado.SelectedValue?.ToString(),
                ClavePais = "MEX",
                Municipio = string.IsNullOrWhiteSpace(txtMunicipio.Text) ? null : txtMunicipio.Text,
                Colonia = string.IsNullOrWhiteSpace(txtColonia.Text) ? null : txtColonia.Text,
                Calle = string.IsNullOrWhiteSpace(txtCalle.Text) ? null : txtCalle.Text,
                NumeroExterior = string.IsNullOrWhiteSpace(txtNumExt.Text) ? null : txtNumExt.Text,
                NumeroInterior = string.IsNullOrWhiteSpace(txtNumInt.Text) ? null : txtNumInt.Text,
                Logo = _logoBytes,
                LogoModificado = _logoModificado,
                ArchivoCer = _cerBytes,
                ArchivoKey = _keyBytes,
                PasswordCSDPlano = txtPasswordKey.Text,
                Periodicidades = _periodicidadesEdicion.ToList()
            };
        }

        private void dgvEmpresas_SelectionChanged(object sender, EventArgs e)
        {
            if (_enEdicion) return;
            var emp = dgvEmpresas.CurrentRow?.DataBoundItem as CatEmpresa;
            CargarEmpresaEnFormulario(emp);
            btnEditar.Enabled = _puedeEscribir && emp != null;
            btnEliminar.Enabled = _puedeEscribir && emp != null && emp.Activa;
            btnPolitica.Enabled = emp != null;
        }

        private void btnPolitica_Click(object sender, EventArgs e)
        {
            var emp = dgvEmpresas.CurrentRow?.DataBoundItem as CatEmpresa;
            if (emp == null || _enEdicion) return;
            using (var dialogo = new FrmPoliticaEmpresarial(emp.EmpresaId, emp.RazonSocial))
                dialogo.ShowDialog(this);
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            EstablecerModoEdicion(true);
            tabDatos.SelectedTab = tabGenerales;
            txtRazonSocial.Focus();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (_empresaIdActual <= 0) return;
            EstablecerModoEdicion(true);
            txtRazonSocial.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                var empresa = LeerFormulario();
                int idGuardado = _empresaBll.Guardar(empresa);
                EstablecerModoEdicion(false);
                CargarEmpresas(idGuardado);
                Mensajes.Exito("Empresa guardada correctamente.", "Empresas");
                EmpresasActualizadas?.Invoke(this, EventArgs.Empty);
                if (_crearAlAbrir)
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Empresas");
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (_crearAlAbrir)
            {
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }
            EstablecerModoEdicion(false);
            var emp = dgvEmpresas.CurrentRow?.DataBoundItem as CatEmpresa;
            CargarEmpresaEnFormulario(emp);
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_empresaIdActual <= 0) return;
            if (!Mensajes.ConfirmarAccionCritica("¿Desea dar de baja la empresa seleccionada?" + Environment.NewLine +
                "La empresa quedará inactiva y no podrá usarse en nuevos periodos.", "Empresas"))
                return;

            try
            {
                _empresaBll.EliminarLogico(_empresaIdActual);
                CargarEmpresas();
                EmpresasActualizadas?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                Mensajes.Mostrar(ex, "Empresas");
            }
        }

        private void txtIdentificador_TextChanged(object sender, EventArgs e)
        {
            if (!_enEdicion) return;
            errValidacion.SetError(txtRfc, ValidadorIdentidad.RevisarRfc(txtRfc.Text, false) ?? string.Empty);
            errValidacion.SetError(txtCurp, ValidadorIdentidad.RevisarCurp(txtCurp.Text) ?? string.Empty);
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e) => AplicarFiltroEmpresas();

        private void chkSoloActivas_CheckedChanged(object sender, EventArgs e) => CargarEmpresas();

        private void txtCodigoPostal_Leave(object sender, EventArgs e)
        {
            if (!_enEdicion) return;
            string cp = txtCodigoPostal.Text.Trim();
            if (cp.Length != 5) return;

            if (string.IsNullOrWhiteSpace(txtLugarExpedicion.Text))
                txtLugarExpedicion.Text = cp;

            string claveEstado = _empresaBll.BuscarEstadoPorCodigoPostal(cp);
            if (!string.IsNullOrEmpty(claveEstado))
                cmbEstado.SelectedValue = claveEstado;
        }

        private void btnAgregarPeriodicidad_Click(object sender, EventArgs e)
        {
            if (cmbPeriodicidadAgregar.SelectedItem == null) return;

            ItemCatalogoSat item = (ItemCatalogoSat)cmbPeriodicidadAgregar.SelectedItem;
            int id = item.Id;
            if (_periodicidadesEdicion.Any(p => p.PeriodicidadPagoId == id))
            {
                Mensajes.Informacion("Esa periodicidad ya está agregada a la empresa.", "Empresas");
                return;
            }

            var nueva = _empresaBll.CrearConfiguracionPredeterminada(id, item.Clave, item.Descripcion);
            _periodicidadesEdicion.Add(nueva);
        }

        private void btnQuitarPeriodicidad_Click(object sender, EventArgs e)
        {
            if (dgvPeriodicidades.CurrentRow?.DataBoundItem is EmpresaPeriodicidad sel)
                _periodicidadesEdicion.Remove(sel);
        }

        private void btnCargarLogo_Click(object sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Filter = "Imágenes (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg",
                Title = "Seleccionar logotipo de la empresa"
            };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                byte[] bytes = File.ReadAllBytes(dlg.FileName);
                EstablecerLogo(bytes, modificado: true);
            }
        }

        private void btnQuitarLogo_Click(object sender, EventArgs e) => EstablecerLogo(null, modificado: true);

        private void btnBuscarCer_Click(object sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog { Filter = "Certificado SAT (*.cer)|*.cer" };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                txtRutaCer.Text = dlg.FileName;
                _cerBytes = File.ReadAllBytes(dlg.FileName);
            }
        }

        private void btnBuscarKey_Click(object sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog { Filter = "Llave Privada SAT (*.key)|*.key" };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                txtRutaKey.Text = dlg.FileName;
                _keyBytes = File.ReadAllBytes(dlg.FileName);
            }
        }
    }
}