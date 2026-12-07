namespace NomiMex.Presentacion.Formularios
{
    partial class FrmCatCentrosCosto
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.PnlLista = new System.Windows.Forms.Panel();
            this.DgvCentrosCosto = new System.Windows.Forms.DataGridView();
            this.colClave = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDescripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActivo = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.PnlBusqueda = new System.Windows.Forms.Panel();
            this.LblConteo = new System.Windows.Forms.Label();
            this.TxtBuscar = new System.Windows.Forms.TextBox();
            this.LblBuscar = new System.Windows.Forms.Label();
            this.PnlFormulario = new System.Windows.Forms.Panel();
            this.GrpDatos = new System.Windows.Forms.GroupBox();
            this.LblObligatorios = new System.Windows.Forms.Label();
            this.ChkActivo = new System.Windows.Forms.CheckBox();
            this.TxtDescripcion = new System.Windows.Forms.TextBox();
            this.LblDescripcion = new System.Windows.Forms.Label();
            this.TxtClave = new System.Windows.Forms.TextBox();
            this.LblClave = new System.Windows.Forms.Label();
            this.LblAlcanceActual = new System.Windows.Forms.Label();
            this.LblAlcance = new System.Windows.Forms.Label();
            this.PnlBotones = new System.Windows.Forms.Panel();
            this.BtnNuevo = new System.Windows.Forms.Button();
            this.BtnCancelarEdicion = new System.Windows.Forms.Button();
            this.BtnEliminar = new System.Windows.Forms.Button();
            this.BtnEditar = new System.Windows.Forms.Button();
            this.BtnGuardar = new System.Windows.Forms.Button();
            this.PnlEncabezado = new System.Windows.Forms.Panel();
            this.LblSubtitulo = new System.Windows.Forms.Label();
            this.LblTitulo = new System.Windows.Forms.Label();
            this.PnlLista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvCentrosCosto)).BeginInit();
            this.PnlBusqueda.SuspendLayout();
            this.PnlFormulario.SuspendLayout();
            this.GrpDatos.SuspendLayout();
            this.PnlBotones.SuspendLayout();
            this.PnlEncabezado.SuspendLayout();
            this.SuspendLayout();
            // 
            // PnlLista
            // 
            this.PnlLista.Controls.Add(this.DgvCentrosCosto);
            this.PnlLista.Controls.Add(this.PnlBusqueda);
            this.PnlLista.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PnlLista.Location = new System.Drawing.Point(340, 64);
            this.PnlLista.Name = "PnlLista";
            this.PnlLista.Padding = new System.Windows.Forms.Padding(15);
            this.PnlLista.Size = new System.Drawing.Size(710, 640);
            this.PnlLista.TabIndex = 0;
            // 
            // DgvCentrosCosto
            // 
            this.DgvCentrosCosto.AllowUserToAddRows = false;
            this.DgvCentrosCosto.AllowUserToDeleteRows = false;
            this.DgvCentrosCosto.AllowUserToResizeRows = false;
            this.DgvCentrosCosto.AutoGenerateColumns = false;
            this.DgvCentrosCosto.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DgvCentrosCosto.BackgroundColor = System.Drawing.Color.White;
            this.DgvCentrosCosto.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.DgvCentrosCosto.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DgvCentrosCosto.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.DgvCentrosCosto.ColumnHeadersHeight = 34;
            this.DgvCentrosCosto.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.DgvCentrosCosto.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colClave, this.colDescripcion, this.colActivo});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DgvCentrosCosto.DefaultCellStyle = dataGridViewCellStyle4;
            this.DgvCentrosCosto.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DgvCentrosCosto.EnableHeadersVisualStyles = false;
            this.DgvCentrosCosto.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.DgvCentrosCosto.Location = new System.Drawing.Point(15, 59);
            this.DgvCentrosCosto.MultiSelect = false;
            this.DgvCentrosCosto.Name = "DgvCentrosCosto";
            this.DgvCentrosCosto.ReadOnly = true;
            this.DgvCentrosCosto.RowHeadersVisible = false;
            this.DgvCentrosCosto.RowTemplate.Height = 28;
            this.DgvCentrosCosto.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DgvCentrosCosto.Size = new System.Drawing.Size(680, 566);
            this.DgvCentrosCosto.TabIndex = 1;
            this.DgvCentrosCosto.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvCentrosCosto_CellClick);
            this.DgvCentrosCosto.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.DgvCentrosCosto_CellFormatting);
            // 
            // columnas de centros de costo
            // 
            this.colClave.DataPropertyName = "Clave";
            this.colClave.FillWeight = 25F;
            this.colClave.HeaderText = "Clave";
            this.colClave.Name = "colClave";
            this.colDescripcion.DataPropertyName = "Descripcion";
            this.colDescripcion.FillWeight = 60F;
            this.colDescripcion.HeaderText = "Descripción";
            this.colDescripcion.Name = "colDescripcion";
            this.colActivo.DataPropertyName = "Activo";
            this.colActivo.FillWeight = 15F;
            this.colActivo.HeaderText = "Activo";
            this.colActivo.Name = "colActivo";
            // 
            // PnlBusqueda
            // 
            this.PnlBusqueda.Controls.Add(this.LblConteo);
            this.PnlBusqueda.Controls.Add(this.TxtBuscar);
            this.PnlBusqueda.Controls.Add(this.LblBuscar);
            this.PnlBusqueda.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlBusqueda.Location = new System.Drawing.Point(15, 15);
            this.PnlBusqueda.Name = "PnlBusqueda";
            this.PnlBusqueda.Size = new System.Drawing.Size(680, 44);
            this.PnlBusqueda.TabIndex = 0;
            // 
            // LblConteo
            // 
            this.LblConteo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.LblConteo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.LblConteo.Location = new System.Drawing.Point(422, 12);
            this.LblConteo.Name = "LblConteo";
            this.LblConteo.Size = new System.Drawing.Size(250, 20);
            this.LblConteo.TabIndex = 2;
            this.LblConteo.Text = "0 registros";
            this.LblConteo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // TxtBuscar
            // 
            this.TxtBuscar.Location = new System.Drawing.Point(74, 9);
            this.TxtBuscar.Name = "TxtBuscar";
            this.TxtBuscar.Size = new System.Drawing.Size(330, 23);
            this.TxtBuscar.TabIndex = 1;
            this.TxtBuscar.TextChanged += new System.EventHandler(this.TxtBuscar_TextChanged);
            // 
            // LblBuscar
            // 
            this.LblBuscar.AutoSize = true;
            this.LblBuscar.Location = new System.Drawing.Point(9, 12);
            this.LblBuscar.Name = "LblBuscar";
            this.LblBuscar.Size = new System.Drawing.Size(45, 15);
            this.LblBuscar.TabIndex = 0;
            this.LblBuscar.Text = "Buscar:";
            // 
            // PnlFormulario
            // 
            this.PnlFormulario.BackColor = System.Drawing.Color.White;
            this.PnlFormulario.Controls.Add(this.GrpDatos);
            this.PnlFormulario.Controls.Add(this.PnlBotones);
            this.PnlFormulario.Dock = System.Windows.Forms.DockStyle.Left;
            this.PnlFormulario.Location = new System.Drawing.Point(0, 64);
            this.PnlFormulario.Name = "PnlFormulario";
            this.PnlFormulario.Padding = new System.Windows.Forms.Padding(15);
            this.PnlFormulario.Size = new System.Drawing.Size(340, 640);
            this.PnlFormulario.TabIndex = 1;
            // 
            // GrpDatos
            // 
            this.GrpDatos.Controls.Add(this.LblObligatorios);
            this.GrpDatos.Controls.Add(this.ChkActivo);
            this.GrpDatos.Controls.Add(this.TxtDescripcion);
            this.GrpDatos.Controls.Add(this.LblDescripcion);
            this.GrpDatos.Controls.Add(this.TxtClave);
            this.GrpDatos.Controls.Add(this.LblClave);
            this.GrpDatos.Controls.Add(this.LblAlcanceActual);
            this.GrpDatos.Controls.Add(this.LblAlcance);
            this.GrpDatos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.GrpDatos.Location = new System.Drawing.Point(15, 15);
            this.GrpDatos.Name = "GrpDatos";
            this.GrpDatos.Size = new System.Drawing.Size(310, 452);
            this.GrpDatos.TabIndex = 0;
            this.GrpDatos.TabStop = false;
            this.GrpDatos.Text = "Detalle del centro de costo";
            // 
            // LblObligatorios
            // 
            this.LblObligatorios.AutoSize = true;
            this.LblObligatorios.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.LblObligatorios.Location = new System.Drawing.Point(15, 218);
            this.LblObligatorios.Name = "LblObligatorios";
            this.LblObligatorios.Size = new System.Drawing.Size(125, 15);
            this.LblObligatorios.TabIndex = 7;
            this.LblObligatorios.Text = "* Campos obligatorios";
            // 
            // ChkActivo
            // 
            this.ChkActivo.AutoSize = true;
            this.ChkActivo.Checked = true;
            this.ChkActivo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ChkActivo.Location = new System.Drawing.Point(15, 188);
            this.ChkActivo.Name = "ChkActivo";
            this.ChkActivo.Size = new System.Drawing.Size(60, 19);
            this.ChkActivo.TabIndex = 6;
            this.ChkActivo.Text = "Activo";
            this.ChkActivo.UseVisualStyleBackColor = true;
            // 
            // TxtDescripcion
            // 
            this.TxtDescripcion.Location = new System.Drawing.Point(15, 158);
            this.TxtDescripcion.MaxLength = 100;
            this.TxtDescripcion.Name = "TxtDescripcion";
            this.TxtDescripcion.Size = new System.Drawing.Size(280, 23);
            this.TxtDescripcion.TabIndex = 5;
            // 
            // LblDescripcion
            // 
            this.LblDescripcion.AutoSize = true;
            this.LblDescripcion.Location = new System.Drawing.Point(15, 138);
            this.LblDescripcion.Name = "LblDescripcion";
            this.LblDescripcion.Size = new System.Drawing.Size(77, 15);
            this.LblDescripcion.TabIndex = 4;
            this.LblDescripcion.Text = "Descripción *";
            // 
            // TxtClave
            // 
            this.TxtClave.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.TxtClave.Location = new System.Drawing.Point(15, 103);
            this.TxtClave.MaxLength = 20;
            this.TxtClave.Name = "TxtClave";
            this.TxtClave.Size = new System.Drawing.Size(280, 23);
            this.TxtClave.TabIndex = 3;
            // 
            // LblClave
            // 
            this.LblClave.AutoSize = true;
            this.LblClave.Location = new System.Drawing.Point(15, 83);
            this.LblClave.Name = "LblClave";
            this.LblClave.Size = new System.Drawing.Size(44, 15);
            this.LblClave.TabIndex = 2;
            this.LblClave.Text = "Clave *";
            // 
            // LblAlcanceActual
            // 
            this.LblAlcanceActual.AutoEllipsis = true;
            this.LblAlcanceActual.Location = new System.Drawing.Point(15, 48);
            this.LblAlcanceActual.Name = "LblAlcanceActual";
            this.LblAlcanceActual.Size = new System.Drawing.Size(280, 23);
            this.LblAlcanceActual.Text = "Todas las empresas (catálogo general)";
            // 
            // LblAlcance
            // 
            this.LblAlcance.AutoSize = true;
            this.LblAlcance.Location = new System.Drawing.Point(15, 28);
            this.LblAlcance.Name = "LblAlcance";
            this.LblAlcance.Size = new System.Drawing.Size(60, 15);
            this.LblAlcance.TabIndex = 0;
            this.LblAlcance.Text = "Alcance";
            // 
            // PnlBotones
            // 
            this.PnlBotones.Controls.Add(this.BtnNuevo);
            this.PnlBotones.Controls.Add(this.BtnCancelarEdicion);
            this.PnlBotones.Controls.Add(this.BtnEliminar);
            this.PnlBotones.Controls.Add(this.BtnEditar);
            this.PnlBotones.Controls.Add(this.BtnGuardar);
            this.PnlBotones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.PnlBotones.Location = new System.Drawing.Point(15, 467);
            this.PnlBotones.Name = "PnlBotones";
            this.PnlBotones.Size = new System.Drawing.Size(310, 158);
            this.PnlBotones.TabIndex = 1;
            // 
            // BtnNuevo
            // 
            this.BtnNuevo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(108)))), ((int)(((byte)(176)))));
            this.BtnNuevo.CausesValidation = false;
            this.BtnNuevo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnNuevo.FlatAppearance.BorderSize = 0;
            this.BtnNuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnNuevo.ForeColor = System.Drawing.Color.White;
            this.BtnNuevo.Location = new System.Drawing.Point(0, 10);
            this.BtnNuevo.Name = "BtnNuevo";
            this.BtnNuevo.Size = new System.Drawing.Size(150, 40);
            this.BtnNuevo.TabIndex = 0;
            this.BtnNuevo.Text = "Nuevo";
            this.BtnNuevo.UseVisualStyleBackColor = false;
            this.BtnNuevo.Click += new System.EventHandler(this.BtnNuevo_Click);
            // 
            // BtnCancelarEdicion
            // 
            this.BtnCancelarEdicion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.BtnCancelarEdicion.CausesValidation = false;
            this.BtnCancelarEdicion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnCancelarEdicion.FlatAppearance.BorderSize = 0;
            this.BtnCancelarEdicion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnCancelarEdicion.ForeColor = System.Drawing.Color.White;
            this.BtnCancelarEdicion.Location = new System.Drawing.Point(0, 106);
            this.BtnCancelarEdicion.Name = "BtnCancelarEdicion";
            this.BtnCancelarEdicion.Size = new System.Drawing.Size(310, 40);
            this.BtnCancelarEdicion.TabIndex = 4;
            this.BtnCancelarEdicion.Text = "Cancelar";
            this.BtnCancelarEdicion.UseVisualStyleBackColor = false;
            this.BtnCancelarEdicion.Click += new System.EventHandler(this.BtnCancelarEdicion_Click);
            // 
            // BtnEliminar
            // 
            this.BtnEliminar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.BtnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnEliminar.FlatAppearance.BorderSize = 0;
            this.BtnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnEliminar.ForeColor = System.Drawing.Color.White;
            this.BtnEliminar.Location = new System.Drawing.Point(160, 58);
            this.BtnEliminar.Name = "BtnEliminar";
            this.BtnEliminar.Size = new System.Drawing.Size(150, 40);
            this.BtnEliminar.TabIndex = 3;
            this.BtnEliminar.Text = "Eliminar";
            this.BtnEliminar.UseVisualStyleBackColor = false;
            this.BtnEliminar.Click += new System.EventHandler(this.BtnEliminar_Click);
            // 
            // BtnEditar
            // 
            this.BtnEditar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.BtnEditar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnEditar.FlatAppearance.BorderSize = 0;
            this.BtnEditar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnEditar.ForeColor = System.Drawing.Color.White;
            this.BtnEditar.Location = new System.Drawing.Point(0, 58);
            this.BtnEditar.Name = "BtnEditar";
            this.BtnEditar.Size = new System.Drawing.Size(150, 40);
            this.BtnEditar.TabIndex = 2;
            this.BtnEditar.Text = "Editar";
            this.BtnEditar.UseVisualStyleBackColor = false;
            this.BtnEditar.Click += new System.EventHandler(this.BtnEditar_Click);
            // 
            // BtnGuardar
            // 
            this.BtnGuardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.BtnGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnGuardar.FlatAppearance.BorderSize = 0;
            this.BtnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnGuardar.ForeColor = System.Drawing.Color.White;
            this.BtnGuardar.Location = new System.Drawing.Point(160, 10);
            this.BtnGuardar.Name = "BtnGuardar";
            this.BtnGuardar.Size = new System.Drawing.Size(150, 40);
            this.BtnGuardar.TabIndex = 1;
            this.BtnGuardar.Text = "Guardar";
            this.BtnGuardar.UseVisualStyleBackColor = false;
            this.BtnGuardar.Click += new System.EventHandler(this.BtnGuardar_Click);
            // 
            // PnlEncabezado
            // 
            this.PnlEncabezado.BackColor = System.Drawing.Color.White;
            this.PnlEncabezado.Controls.Add(this.LblSubtitulo);
            this.PnlEncabezado.Controls.Add(this.LblTitulo);
            this.PnlEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlEncabezado.Location = new System.Drawing.Point(0, 0);
            this.PnlEncabezado.Name = "PnlEncabezado";
            this.PnlEncabezado.Size = new System.Drawing.Size(1050, 64);
            this.PnlEncabezado.TabIndex = 2;
            // 
            // LblSubtitulo
            // 
            this.LblSubtitulo.AutoSize = true;
            this.LblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.LblSubtitulo.Location = new System.Drawing.Point(21, 38);
            this.LblSubtitulo.Name = "LblSubtitulo";
            this.LblSubtitulo.Size = new System.Drawing.Size(282, 15);
            this.LblSubtitulo.TabIndex = 1;
            this.LblSubtitulo.Text = "Clasificación contable del costo de la nómina; se asigna en el contrato del trabajador.";
            // 
            // LblTitulo
            // 
            this.LblTitulo.AutoSize = true;
            this.LblTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.LblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.LblTitulo.Location = new System.Drawing.Point(20, 8);
            this.LblTitulo.Name = "LblTitulo";
            this.LblTitulo.Size = new System.Drawing.Size(144, 25);
            this.LblTitulo.TabIndex = 0;
            this.LblTitulo.Text = "Centros de costo";
            // 
            // FrmCatCentrosCosto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1050, 704);
            this.Controls.Add(this.PnlLista);
            this.Controls.Add(this.PnlFormulario);
            this.Controls.Add(this.PnlEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmCatCentrosCosto";
            this.Text = "Catálogo de centros de costo";
            this.Load += new System.EventHandler(this.FrmCatCentrosCosto_Load);
            this.PnlLista.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DgvCentrosCosto)).EndInit();
            this.PnlBusqueda.ResumeLayout(false);
            this.PnlBusqueda.PerformLayout();
            this.PnlFormulario.ResumeLayout(false);
            this.GrpDatos.ResumeLayout(false);
            this.GrpDatos.PerformLayout();
            this.PnlBotones.ResumeLayout(false);
            this.PnlEncabezado.ResumeLayout(false);
            this.PnlEncabezado.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel PnlLista;
        private System.Windows.Forms.DataGridView DgvCentrosCosto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colClave;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDescripcion;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colActivo;
        private System.Windows.Forms.Panel PnlBusqueda;
        private System.Windows.Forms.Label LblConteo;
        private System.Windows.Forms.TextBox TxtBuscar;
        private System.Windows.Forms.Label LblBuscar;
        private System.Windows.Forms.Panel PnlFormulario;
        private System.Windows.Forms.GroupBox GrpDatos;
        private System.Windows.Forms.Label LblObligatorios;
        private System.Windows.Forms.CheckBox ChkActivo;
        private System.Windows.Forms.TextBox TxtDescripcion;
        private System.Windows.Forms.Label LblDescripcion;
        private System.Windows.Forms.TextBox TxtClave;
        private System.Windows.Forms.Label LblClave;
        private System.Windows.Forms.Label LblAlcanceActual;
        private System.Windows.Forms.Label LblAlcance;
        private System.Windows.Forms.Panel PnlBotones;
        private System.Windows.Forms.Button BtnNuevo;
        private System.Windows.Forms.Button BtnCancelarEdicion;
        private System.Windows.Forms.Button BtnEliminar;
        private System.Windows.Forms.Button BtnEditar;
        private System.Windows.Forms.Button BtnGuardar;
        private System.Windows.Forms.Panel PnlEncabezado;
        private System.Windows.Forms.Label LblSubtitulo;
        private System.Windows.Forms.Label LblTitulo;
    }
}
