namespace SimulatorForms
{
    partial class FormPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.vuelosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cargarVuelosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listaVuelosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.simulacionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.parametrosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.simularToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.companiasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.informeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblControlador = new System.Windows.Forms.Label();
            this.lnkCerrarSesion = new System.Windows.Forms.LinkLabel();
            this.pnlTabs = new System.Windows.Forms.Panel();
            this.btnPestanaVuelos = new System.Windows.Forms.Button();
            this.btnPestanaCompanias = new System.Windows.Forms.Button();
            this.btnPestanaParametros = new System.Windows.Forms.Button();
            this.pnlLinea = new System.Windows.Forms.Panel();
            this.pnlVuelos = new System.Windows.Forms.Panel();
            this.dgvVuelos = new System.Windows.Forms.DataGridView();
            this.lblVacio = new System.Windows.Forms.Label();
            this.lblAviso = new System.Windows.Forms.Label();
            this.pnlBarra = new System.Windows.Forms.Panel();
            this.btnCargar = new System.Windows.Forms.Button();
            this.btnAbrirSimulacion = new System.Windows.Forms.Button();
            this.pnlCompanias = new System.Windows.Forms.Panel();
            this.dgvCompanias = new System.Windows.Forms.DataGridView();
            this.lblVacioCompanias = new System.Windows.Forms.Label();
            this.lblMensajeCompania = new System.Windows.Forms.Label();
            this.pnlCompaniasBarra = new System.Windows.Forms.Panel();
            this.lblNombreCompania = new System.Windows.Forms.Label();
            this.txtNombreCompania = new System.Windows.Forms.TextBox();
            this.lblTelefonoCompania = new System.Windows.Forms.Label();
            this.txtTelefonoCompania = new System.Windows.Forms.TextBox();
            this.lblEmailCompania = new System.Windows.Forms.Label();
            this.txtEmailCompania = new System.Windows.Forms.TextBox();
            this.btnAñadirCompania = new System.Windows.Forms.Button();
            this.pnlParametros = new System.Windows.Forms.Panel();
            this.lblDistancia = new System.Windows.Forms.Label();
            this.txtDistancia = new System.Windows.Forms.TextBox();
            this.lblExplDistancia = new System.Windows.Forms.Label();
            this.lblErrDistancia = new System.Windows.Forms.Label();
            this.lblSeparacion = new System.Windows.Forms.Label();
            this.txtSeparacion = new System.Windows.Forms.TextBox();
            this.lblExplSeparacion = new System.Windows.Forms.Label();
            this.lblErrSeparacion = new System.Windows.Forms.Label();
            this.lblCiclo = new System.Windows.Forms.Label();
            this.txtCiclo = new System.Windows.Forms.TextBox();
            this.lblExplCiclo = new System.Windows.Forms.Label();
            this.lblErrCiclo = new System.Windows.Forms.Label();
            this.btnGuardarParametros = new System.Windows.Forms.Button();
            this.lblGuardado = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.pnlTabs.SuspendLayout();
            this.pnlVuelos.SuspendLayout();
            this.pnlBarra.SuspendLayout();
            this.pnlCompanias.SuspendLayout();
            this.pnlCompaniasBarra.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCompanias)).BeginInit();
            this.pnlParametros.SuspendLayout();
            this.SuspendLayout();
            //
            // menuStrip1
            //
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.vuelosToolStripMenuItem,
            this.simulacionToolStripMenuItem,
            this.companiasToolStripMenuItem,
            this.salirToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(900, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            //
            // vuelosToolStripMenuItem
            //
            this.vuelosToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cargarVuelosToolStripMenuItem,
            this.listaVuelosToolStripMenuItem});
            this.vuelosToolStripMenuItem.Name = "vuelosToolStripMenuItem";
            this.vuelosToolStripMenuItem.Size = new System.Drawing.Size(53, 20);
            this.vuelosToolStripMenuItem.Text = "Vuelos";
            //
            // cargarVuelosToolStripMenuItem
            //
            this.cargarVuelosToolStripMenuItem.Name = "cargarVuelosToolStripMenuItem";
            this.cargarVuelosToolStripMenuItem.Size = new System.Drawing.Size(220, 22);
            this.cargarVuelosToolStripMenuItem.Text = "Cargar fichero de vuelos...";
            this.cargarVuelosToolStripMenuItem.Click += new System.EventHandler(this.cargarVuelosToolStripMenuItem_Click);
            //
            // listaVuelosToolStripMenuItem
            //
            this.listaVuelosToolStripMenuItem.Name = "listaVuelosToolStripMenuItem";
            this.listaVuelosToolStripMenuItem.Size = new System.Drawing.Size(220, 22);
            this.listaVuelosToolStripMenuItem.Text = "Lista de vuelos";
            this.listaVuelosToolStripMenuItem.Click += new System.EventHandler(this.listaVuelosToolStripMenuItem_Click);
            //
            // simulacionToolStripMenuItem
            //
            this.simulacionToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.parametrosToolStripMenuItem,
            this.simularToolStripMenuItem,
            this.informeToolStripMenuItem});
            this.simulacionToolStripMenuItem.Name = "simulacionToolStripMenuItem";
            this.simulacionToolStripMenuItem.Size = new System.Drawing.Size(76, 20);
            this.simulacionToolStripMenuItem.Text = "Simulación";
            //
            // parametrosToolStripMenuItem
            //
            this.parametrosToolStripMenuItem.Name = "parametrosToolStripMenuItem";
            this.parametrosToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.parametrosToolStripMenuItem.Text = "Parámetros...";
            this.parametrosToolStripMenuItem.Click += new System.EventHandler(this.parametrosToolStripMenuItem_Click);
            //
            // simularToolStripMenuItem
            //
            this.simularToolStripMenuItem.Name = "simularToolStripMenuItem";
            this.simularToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.simularToolStripMenuItem.Text = "Simular";
            this.simularToolStripMenuItem.Click += new System.EventHandler(this.simularToolStripMenuItem_Click);
            //
            // informeToolStripMenuItem
            //
            this.informeToolStripMenuItem.Name = "informeToolStripMenuItem";
            this.informeToolStripMenuItem.Size = new System.Drawing.Size(240, 22);
            this.informeToolStripMenuItem.Text = "Informe de cambios de velocidad...";
            this.informeToolStripMenuItem.Click += new System.EventHandler(this.informeToolStripMenuItem_Click);
            //
            // companiasToolStripMenuItem
            //
            this.companiasToolStripMenuItem.Name = "companiasToolStripMenuItem";
            this.companiasToolStripMenuItem.Size = new System.Drawing.Size(80, 20);
            this.companiasToolStripMenuItem.Text = "Compañías";
            this.companiasToolStripMenuItem.Click += new System.EventHandler(this.companiasToolStripMenuItem_Click);
            //
            // salirToolStripMenuItem
            //
            this.salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            this.salirToolStripMenuItem.Size = new System.Drawing.Size(41, 20);
            this.salirToolStripMenuItem.Text = "Salir";
            this.salirToolStripMenuItem.Click += new System.EventHandler(this.salirToolStripMenuItem_Click);
            //
            // pnlTop
            //
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Controls.Add(this.lblLogo);
            this.pnlTop.Controls.Add(this.lblTitulo);
            this.pnlTop.Controls.Add(this.lblControlador);
            this.pnlTop.Controls.Add(this.lnkCerrarSesion);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 24);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(900, 56);
            this.pnlTop.TabIndex = 1;
            //
            // lblLogo
            //
            this.lblLogo.AutoSize = true;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI Symbol", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLogo.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblLogo.Location = new System.Drawing.Point(16, 8);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(40, 32);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "✈";
            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41);
            this.lblTitulo.Location = new System.Drawing.Point(56, 16);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(183, 25);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "Deconflicting Tool";
            //
            // lblControlador
            //
            this.lblControlador.AutoSize = true;
            this.lblControlador.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41);
            this.lblControlador.Location = new System.Drawing.Point(600, 20);
            this.lblControlador.Name = "lblControlador";
            this.lblControlador.Size = new System.Drawing.Size(80, 15);
            this.lblControlador.TabIndex = 2;
            this.lblControlador.Text = "Controlador:";
            //
            // lnkCerrarSesion
            //
            this.lnkCerrarSesion.ActiveLinkColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lnkCerrarSesion.AutoSize = true;
            this.lnkCerrarSesion.LinkColor = System.Drawing.Color.FromArgb(110, 117, 126);
            this.lnkCerrarSesion.Location = new System.Drawing.Point(776, 20);
            this.lnkCerrarSesion.Name = "lnkCerrarSesion";
            this.lnkCerrarSesion.Size = new System.Drawing.Size(92, 15);
            this.lnkCerrarSesion.TabIndex = 3;
            this.lnkCerrarSesion.TabStop = true;
            this.lnkCerrarSesion.Text = "Cerrar sesión";
            this.lnkCerrarSesion.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkCerrarSesion_LinkClicked);
            //
            // pnlTabs
            //
            this.pnlTabs.BackColor = System.Drawing.Color.White;
            this.pnlTabs.Controls.Add(this.btnPestanaVuelos);
            this.pnlTabs.Controls.Add(this.btnPestanaCompanias);
            this.pnlTabs.Controls.Add(this.btnPestanaParametros);
            this.pnlTabs.Controls.Add(this.pnlLinea);
            this.pnlTabs.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTabs.Location = new System.Drawing.Point(0, 80);
            this.pnlTabs.Name = "pnlTabs";
            this.pnlTabs.Size = new System.Drawing.Size(900, 44);
            this.pnlTabs.TabIndex = 2;
            //
            // btnPestanaVuelos
            //
            this.btnPestanaVuelos.FlatAppearance.BorderSize = 0;
            this.btnPestanaVuelos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPestanaVuelos.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPestanaVuelos.Location = new System.Drawing.Point(16, 0);
            this.btnPestanaVuelos.Name = "btnPestanaVuelos";
            this.btnPestanaVuelos.Size = new System.Drawing.Size(100, 40);
            this.btnPestanaVuelos.TabIndex = 0;
            this.btnPestanaVuelos.Text = "Vuelos";
            this.btnPestanaVuelos.UseVisualStyleBackColor = true;
            this.btnPestanaVuelos.Click += new System.EventHandler(this.btnPestanaVuelos_Click);
            //
            // btnPestanaCompanias
            //
            this.btnPestanaCompanias.FlatAppearance.BorderSize = 0;
            this.btnPestanaCompanias.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPestanaCompanias.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPestanaCompanias.Location = new System.Drawing.Point(124, 0);
            this.btnPestanaCompanias.Name = "btnPestanaCompanias";
            this.btnPestanaCompanias.Size = new System.Drawing.Size(110, 40);
            this.btnPestanaCompanias.TabIndex = 1;
            this.btnPestanaCompanias.Text = "Compañías";
            this.btnPestanaCompanias.UseVisualStyleBackColor = true;
            this.btnPestanaCompanias.Click += new System.EventHandler(this.btnPestanaCompanias_Click);
            //
            // btnPestanaParametros
            //
            this.btnPestanaParametros.FlatAppearance.BorderSize = 0;
            this.btnPestanaParametros.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPestanaParametros.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPestanaParametros.Location = new System.Drawing.Point(244, 0);
            this.btnPestanaParametros.Name = "btnPestanaParametros";
            this.btnPestanaParametros.Size = new System.Drawing.Size(120, 40);
            this.btnPestanaParametros.TabIndex = 2;
            this.btnPestanaParametros.Text = "Parámetros";
            this.btnPestanaParametros.UseVisualStyleBackColor = true;
            this.btnPestanaParametros.Click += new System.EventHandler(this.btnPestanaParametros_Click);
            //
            // pnlLinea
            //
            this.pnlLinea.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.pnlLinea.Location = new System.Drawing.Point(16, 40);
            this.pnlLinea.Name = "pnlLinea";
            this.pnlLinea.Size = new System.Drawing.Size(100, 3);
            this.pnlLinea.TabIndex = 3;
            //
            // pnlVuelos
            //
            this.pnlVuelos.BackColor = System.Drawing.Color.FromArgb(246, 247, 249);
            this.pnlVuelos.Controls.Add(this.dgvVuelos);
            this.pnlVuelos.Controls.Add(this.lblVacio);
            this.pnlVuelos.Controls.Add(this.lblAviso);
            this.pnlVuelos.Controls.Add(this.pnlBarra);
            this.pnlVuelos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlVuelos.Location = new System.Drawing.Point(0, 124);
            this.pnlVuelos.Name = "pnlVuelos";
            this.pnlVuelos.Size = new System.Drawing.Size(900, 452);
            this.pnlVuelos.TabIndex = 4;
            //
            // dgvVuelos
            //
            this.dgvVuelos.AllowUserToAddRows = false;
            this.dgvVuelos.AllowUserToDeleteRows = false;
            this.dgvVuelos.AllowUserToResizeRows = false;
            this.dgvVuelos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVuelos.BackgroundColor = System.Drawing.Color.White;
            this.dgvVuelos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvVuelos.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvVuelos.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvVuelos.ColumnHeadersHeight = 34;
            this.dgvVuelos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvVuelos.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(238, 241, 245);
            this.dgvVuelos.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvVuelos.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(73, 80, 87);
            this.dgvVuelos.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvVuelos.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvVuelos.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41);
            this.dgvVuelos.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            this.dgvVuelos.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(33, 37, 41);
            this.dgvVuelos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvVuelos.EnableHeadersVisualStyles = false;
            this.dgvVuelos.GridColor = System.Drawing.Color.FromArgb(233, 236, 239);
            this.dgvVuelos.Location = new System.Drawing.Point(0, 64);
            this.dgvVuelos.MultiSelect = false;
            this.dgvVuelos.Name = "dgvVuelos";
            this.dgvVuelos.ReadOnly = true;
            this.dgvVuelos.RowHeadersVisible = false;
            this.dgvVuelos.RowTemplate.Height = 30;
            this.dgvVuelos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvVuelos.TabIndex = 1;
            //
            // lblVacio
            //
            this.lblVacio.BackColor = System.Drawing.Color.White;
            this.lblVacio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblVacio.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVacio.ForeColor = System.Drawing.Color.FromArgb(110, 117, 126);
            this.lblVacio.Location = new System.Drawing.Point(0, 64);
            this.lblVacio.Name = "lblVacio";
            this.lblVacio.Size = new System.Drawing.Size(900, 365);
            this.lblVacio.TabIndex = 2;
            this.lblVacio.Text = "Carga un fichero de vuelos para empezar";
            this.lblVacio.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblAviso
            //
            this.lblAviso.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblAviso.ForeColor = System.Drawing.Color.FromArgb(110, 117, 126);
            this.lblAviso.Location = new System.Drawing.Point(0, 429);
            this.lblAviso.Name = "lblAviso";
            this.lblAviso.Padding = new System.Windows.Forms.Padding(16, 6, 0, 0);
            this.lblAviso.Size = new System.Drawing.Size(900, 23);
            this.lblAviso.TabIndex = 3;
            //
            // pnlBarra
            //
            this.pnlBarra.Controls.Add(this.btnCargar);
            this.pnlBarra.Controls.Add(this.btnAbrirSimulacion);
            this.pnlBarra.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBarra.Location = new System.Drawing.Point(0, 0);
            this.pnlBarra.Name = "pnlBarra";
            this.pnlBarra.Size = new System.Drawing.Size(900, 64);
            this.pnlBarra.TabIndex = 0;
            //
            // btnCargar
            //
            this.btnCargar.BackColor = System.Drawing.Color.White;
            this.btnCargar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(206, 212, 218);
            this.btnCargar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCargar.Location = new System.Drawing.Point(16, 14);
            this.btnCargar.Name = "btnCargar";
            this.btnCargar.Size = new System.Drawing.Size(160, 36);
            this.btnCargar.TabIndex = 0;
            this.btnCargar.Text = "Cargar fichero…";
            this.btnCargar.UseVisualStyleBackColor = false;
            this.btnCargar.Click += new System.EventHandler(this.btnCargar_Click);
            //
            // btnAbrirSimulacion
            //
            this.btnAbrirSimulacion.BackColor = System.Drawing.Color.FromArgb(33, 37, 41);
            this.btnAbrirSimulacion.FlatAppearance.BorderSize = 0;
            this.btnAbrirSimulacion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAbrirSimulacion.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAbrirSimulacion.ForeColor = System.Drawing.Color.White;
            this.btnAbrirSimulacion.Location = new System.Drawing.Point(708, 14);
            this.btnAbrirSimulacion.Name = "btnAbrirSimulacion";
            this.btnAbrirSimulacion.Size = new System.Drawing.Size(176, 36);
            this.btnAbrirSimulacion.TabIndex = 1;
            this.btnAbrirSimulacion.Text = "Abrir simulación →";
            this.btnAbrirSimulacion.UseVisualStyleBackColor = false;
            this.btnAbrirSimulacion.Click += new System.EventHandler(this.btnAbrirSimulacion_Click);
            //
            // pnlCompanias
            //
            this.pnlCompanias.BackColor = System.Drawing.Color.FromArgb(246, 247, 249);
            this.pnlCompanias.Controls.Add(this.dgvCompanias);
            this.pnlCompanias.Controls.Add(this.lblVacioCompanias);
            this.pnlCompanias.Controls.Add(this.lblMensajeCompania);
            this.pnlCompanias.Controls.Add(this.pnlCompaniasBarra);
            this.pnlCompanias.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCompanias.Location = new System.Drawing.Point(0, 124);
            this.pnlCompanias.Name = "pnlCompanias";
            this.pnlCompanias.Size = new System.Drawing.Size(900, 452);
            this.pnlCompanias.TabIndex = 5;
            this.pnlCompanias.Visible = false;
            //
            // dgvCompanias
            //
            this.dgvCompanias.AllowUserToAddRows = false;
            this.dgvCompanias.AllowUserToDeleteRows = false;
            this.dgvCompanias.AllowUserToResizeRows = false;
            this.dgvCompanias.AutoGenerateColumns = false;
            this.dgvCompanias.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCompanias.BackgroundColor = System.Drawing.Color.White;
            this.dgvCompanias.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCompanias.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvCompanias.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvCompanias.ColumnHeadersHeight = 34;
            this.dgvCompanias.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvCompanias.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(238, 241, 245);
            this.dgvCompanias.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvCompanias.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(73, 80, 87);
            this.dgvCompanias.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvCompanias.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvCompanias.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41);
            this.dgvCompanias.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            this.dgvCompanias.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(33, 37, 41);
            this.dgvCompanias.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCompanias.EnableHeadersVisualStyles = false;
            this.dgvCompanias.GridColor = System.Drawing.Color.FromArgb(233, 236, 239);
            this.dgvCompanias.Location = new System.Drawing.Point(0, 64);
            this.dgvCompanias.MultiSelect = false;
            this.dgvCompanias.Name = "dgvCompanias";
            this.dgvCompanias.ReadOnly = true;
            this.dgvCompanias.RowHeadersVisible = false;
            this.dgvCompanias.RowTemplate.Height = 30;
            this.dgvCompanias.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCompanias.TabIndex = 1;
            this.dgvCompanias.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCompanias_CellContentClick);
            //
            // lblVacioCompanias
            //
            this.lblVacioCompanias.BackColor = System.Drawing.Color.White;
            this.lblVacioCompanias.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblVacioCompanias.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVacioCompanias.ForeColor = System.Drawing.Color.FromArgb(110, 117, 126);
            this.lblVacioCompanias.Location = new System.Drawing.Point(0, 64);
            this.lblVacioCompanias.Name = "lblVacioCompanias";
            this.lblVacioCompanias.Size = new System.Drawing.Size(900, 365);
            this.lblVacioCompanias.TabIndex = 2;
            this.lblVacioCompanias.Text = "Todavía no hay compañías. Añade la primera arriba.";
            this.lblVacioCompanias.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblMensajeCompania
            //
            this.lblMensajeCompania.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblMensajeCompania.ForeColor = System.Drawing.Color.FromArgb(110, 117, 126);
            this.lblMensajeCompania.Location = new System.Drawing.Point(0, 429);
            this.lblMensajeCompania.Name = "lblMensajeCompania";
            this.lblMensajeCompania.Padding = new System.Windows.Forms.Padding(16, 6, 0, 0);
            this.lblMensajeCompania.Size = new System.Drawing.Size(900, 23);
            this.lblMensajeCompania.TabIndex = 3;
            //
            // pnlCompaniasBarra
            //
            this.pnlCompaniasBarra.Controls.Add(this.lblNombreCompania);
            this.pnlCompaniasBarra.Controls.Add(this.txtNombreCompania);
            this.pnlCompaniasBarra.Controls.Add(this.lblTelefonoCompania);
            this.pnlCompaniasBarra.Controls.Add(this.txtTelefonoCompania);
            this.pnlCompaniasBarra.Controls.Add(this.lblEmailCompania);
            this.pnlCompaniasBarra.Controls.Add(this.txtEmailCompania);
            this.pnlCompaniasBarra.Controls.Add(this.btnAñadirCompania);
            this.pnlCompaniasBarra.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCompaniasBarra.Location = new System.Drawing.Point(0, 0);
            this.pnlCompaniasBarra.Name = "pnlCompaniasBarra";
            this.pnlCompaniasBarra.Size = new System.Drawing.Size(900, 64);
            this.pnlCompaniasBarra.TabIndex = 0;
            //
            // lblNombreCompania
            //
            this.lblNombreCompania.AutoSize = true;
            this.lblNombreCompania.ForeColor = System.Drawing.Color.FromArgb(110, 117, 126);
            this.lblNombreCompania.Location = new System.Drawing.Point(16, 6);
            this.lblNombreCompania.Name = "lblNombreCompania";
            this.lblNombreCompania.Size = new System.Drawing.Size(55, 15);
            this.lblNombreCompania.TabIndex = 0;
            this.lblNombreCompania.Text = "Compañía";
            //
            // txtNombreCompania
            //
            this.txtNombreCompania.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNombreCompania.Location = new System.Drawing.Point(16, 26);
            this.txtNombreCompania.Name = "txtNombreCompania";
            this.txtNombreCompania.Size = new System.Drawing.Size(170, 23);
            this.txtNombreCompania.TabIndex = 1;
            //
            // lblTelefonoCompania
            //
            this.lblTelefonoCompania.AutoSize = true;
            this.lblTelefonoCompania.ForeColor = System.Drawing.Color.FromArgb(110, 117, 126);
            this.lblTelefonoCompania.Location = new System.Drawing.Point(202, 6);
            this.lblTelefonoCompania.Name = "lblTelefonoCompania";
            this.lblTelefonoCompania.Size = new System.Drawing.Size(55, 15);
            this.lblTelefonoCompania.TabIndex = 2;
            this.lblTelefonoCompania.Text = "Teléfono";
            //
            // txtTelefonoCompania
            //
            this.txtTelefonoCompania.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTelefonoCompania.Location = new System.Drawing.Point(202, 26);
            this.txtTelefonoCompania.Name = "txtTelefonoCompania";
            this.txtTelefonoCompania.Size = new System.Drawing.Size(150, 23);
            this.txtTelefonoCompania.TabIndex = 3;
            //
            // lblEmailCompania
            //
            this.lblEmailCompania.AutoSize = true;
            this.lblEmailCompania.ForeColor = System.Drawing.Color.FromArgb(110, 117, 126);
            this.lblEmailCompania.Location = new System.Drawing.Point(368, 6);
            this.lblEmailCompania.Name = "lblEmailCompania";
            this.lblEmailCompania.Size = new System.Drawing.Size(36, 15);
            this.lblEmailCompania.TabIndex = 4;
            this.lblEmailCompania.Text = "Email";
            //
            // txtEmailCompania
            //
            this.txtEmailCompania.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmailCompania.Location = new System.Drawing.Point(368, 26);
            this.txtEmailCompania.Name = "txtEmailCompania";
            this.txtEmailCompania.Size = new System.Drawing.Size(230, 23);
            this.txtEmailCompania.TabIndex = 5;
            //
            // btnAñadirCompania
            //
            this.btnAñadirCompania.BackColor = System.Drawing.Color.FromArgb(33, 37, 41);
            this.btnAñadirCompania.FlatAppearance.BorderSize = 0;
            this.btnAñadirCompania.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAñadirCompania.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAñadirCompania.ForeColor = System.Drawing.Color.White;
            this.btnAñadirCompania.Location = new System.Drawing.Point(708, 14);
            this.btnAñadirCompania.Name = "btnAñadirCompania";
            this.btnAñadirCompania.Size = new System.Drawing.Size(176, 36);
            this.btnAñadirCompania.TabIndex = 6;
            this.btnAñadirCompania.Text = "Añadir compañía";
            this.btnAñadirCompania.UseVisualStyleBackColor = false;
            this.btnAñadirCompania.Click += new System.EventHandler(this.btnAñadirCompania_Click);
            //
            // pnlParametros
            //
            this.pnlParametros.BackColor = System.Drawing.Color.FromArgb(246, 247, 249);
            this.pnlParametros.Controls.Add(this.lblDistancia);
            this.pnlParametros.Controls.Add(this.txtDistancia);
            this.pnlParametros.Controls.Add(this.lblExplDistancia);
            this.pnlParametros.Controls.Add(this.lblErrDistancia);
            this.pnlParametros.Controls.Add(this.lblSeparacion);
            this.pnlParametros.Controls.Add(this.txtSeparacion);
            this.pnlParametros.Controls.Add(this.lblExplSeparacion);
            this.pnlParametros.Controls.Add(this.lblErrSeparacion);
            this.pnlParametros.Controls.Add(this.lblCiclo);
            this.pnlParametros.Controls.Add(this.txtCiclo);
            this.pnlParametros.Controls.Add(this.lblExplCiclo);
            this.pnlParametros.Controls.Add(this.lblErrCiclo);
            this.pnlParametros.Controls.Add(this.btnGuardarParametros);
            this.pnlParametros.Controls.Add(this.lblGuardado);
            this.pnlParametros.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlParametros.Location = new System.Drawing.Point(0, 124);
            this.pnlParametros.Name = "pnlParametros";
            this.pnlParametros.Size = new System.Drawing.Size(900, 452);
            this.pnlParametros.TabIndex = 6;
            this.pnlParametros.Visible = false;
            //
            // lblDistancia
            //
            this.lblDistancia.AutoSize = true;
            this.lblDistancia.Location = new System.Drawing.Point(32, 28);
            this.lblDistancia.Name = "lblDistancia";
            this.lblDistancia.Size = new System.Drawing.Size(116, 13);
            this.lblDistancia.TabIndex = 0;
            this.lblDistancia.Text = "Distancia de seguridad:";
            //
            // txtDistancia
            //
            this.txtDistancia.Location = new System.Drawing.Point(32, 48);
            this.txtDistancia.Name = "txtDistancia";
            this.txtDistancia.Size = new System.Drawing.Size(160, 20);
            this.txtDistancia.TabIndex = 1;
            //
            // lblExplDistancia
            //
            this.lblExplDistancia.AutoSize = true;
            this.lblExplDistancia.ForeColor = System.Drawing.Color.FromArgb(110, 117, 126);
            this.lblExplDistancia.Location = new System.Drawing.Point(32, 74);
            this.lblExplDistancia.Name = "lblExplDistancia";
            this.lblExplDistancia.Size = new System.Drawing.Size(400, 13);
            this.lblExplDistancia.TabIndex = 2;
            this.lblExplDistancia.Text = "Distancia mínima horizontal entre dos vuelos a niveles parecidos.";
            //
            // lblErrDistancia
            //
            this.lblErrDistancia.AutoSize = true;
            this.lblErrDistancia.ForeColor = System.Drawing.Color.FromArgb(200, 40, 40);
            this.lblErrDistancia.Location = new System.Drawing.Point(32, 94);
            this.lblErrDistancia.Name = "lblErrDistancia";
            this.lblErrDistancia.Size = new System.Drawing.Size(0, 13);
            this.lblErrDistancia.TabIndex = 3;
            //
            // lblSeparacion
            //
            this.lblSeparacion.AutoSize = true;
            this.lblSeparacion.Location = new System.Drawing.Point(32, 130);
            this.lblSeparacion.Name = "lblSeparacion";
            this.lblSeparacion.Size = new System.Drawing.Size(138, 13);
            this.lblSeparacion.TabIndex = 4;
            this.lblSeparacion.Text = "Separación vertical (niveles):";
            //
            // txtSeparacion
            //
            this.txtSeparacion.Location = new System.Drawing.Point(32, 150);
            this.txtSeparacion.Name = "txtSeparacion";
            this.txtSeparacion.Size = new System.Drawing.Size(160, 20);
            this.txtSeparacion.TabIndex = 5;
            //
            // lblExplSeparacion
            //
            this.lblExplSeparacion.AutoSize = true;
            this.lblExplSeparacion.ForeColor = System.Drawing.Color.FromArgb(110, 117, 126);
            this.lblExplSeparacion.Location = new System.Drawing.Point(32, 176);
            this.lblExplSeparacion.Name = "lblExplSeparacion";
            this.lblExplSeparacion.Size = new System.Drawing.Size(400, 13);
            this.lblExplSeparacion.TabIndex = 6;
            this.lblExplSeparacion.Text = "Diferencia de nivel desde la que dos vuelos ya no están en conflicto (10 = 1000 pies).";
            //
            // lblErrSeparacion
            //
            this.lblErrSeparacion.AutoSize = true;
            this.lblErrSeparacion.ForeColor = System.Drawing.Color.FromArgb(200, 40, 40);
            this.lblErrSeparacion.Location = new System.Drawing.Point(32, 196);
            this.lblErrSeparacion.Name = "lblErrSeparacion";
            this.lblErrSeparacion.Size = new System.Drawing.Size(0, 13);
            this.lblErrSeparacion.TabIndex = 7;
            //
            // lblCiclo
            //
            this.lblCiclo.AutoSize = true;
            this.lblCiclo.Location = new System.Drawing.Point(32, 232);
            this.lblCiclo.Name = "lblCiclo";
            this.lblCiclo.Size = new System.Drawing.Size(119, 13);
            this.lblCiclo.TabIndex = 8;
            this.lblCiclo.Text = "Tiempo de ciclo (min):";
            //
            // txtCiclo
            //
            this.txtCiclo.Location = new System.Drawing.Point(32, 252);
            this.txtCiclo.Name = "txtCiclo";
            this.txtCiclo.Size = new System.Drawing.Size(160, 20);
            this.txtCiclo.TabIndex = 9;
            //
            // lblExplCiclo
            //
            this.lblExplCiclo.AutoSize = true;
            this.lblExplCiclo.ForeColor = System.Drawing.Color.FromArgb(110, 117, 126);
            this.lblExplCiclo.Location = new System.Drawing.Point(32, 278);
            this.lblExplCiclo.Name = "lblExplCiclo";
            this.lblExplCiclo.Size = new System.Drawing.Size(400, 13);
            this.lblExplCiclo.TabIndex = 10;
            this.lblExplCiclo.Text = "Minutos que avanza la simulación en cada paso.";
            //
            // lblErrCiclo
            //
            this.lblErrCiclo.AutoSize = true;
            this.lblErrCiclo.ForeColor = System.Drawing.Color.FromArgb(200, 40, 40);
            this.lblErrCiclo.Location = new System.Drawing.Point(32, 298);
            this.lblErrCiclo.Name = "lblErrCiclo";
            this.lblErrCiclo.Size = new System.Drawing.Size(0, 13);
            this.lblErrCiclo.TabIndex = 11;
            //
            // btnGuardarParametros
            //
            this.btnGuardarParametros.BackColor = System.Drawing.Color.FromArgb(33, 37, 41);
            this.btnGuardarParametros.FlatAppearance.BorderSize = 0;
            this.btnGuardarParametros.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardarParametros.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardarParametros.ForeColor = System.Drawing.Color.White;
            this.btnGuardarParametros.Location = new System.Drawing.Point(32, 336);
            this.btnGuardarParametros.Name = "btnGuardarParametros";
            this.btnGuardarParametros.Size = new System.Drawing.Size(180, 36);
            this.btnGuardarParametros.TabIndex = 12;
            this.btnGuardarParametros.Text = "Guardar parámetros";
            this.btnGuardarParametros.UseVisualStyleBackColor = false;
            this.btnGuardarParametros.Click += new System.EventHandler(this.btnGuardarParametros_Click);
            //
            // lblGuardado
            //
            this.lblGuardado.AutoSize = true;
            this.lblGuardado.ForeColor = System.Drawing.Color.FromArgb(30, 140, 70);
            this.lblGuardado.Location = new System.Drawing.Point(228, 348);
            this.lblGuardado.Name = "lblGuardado";
            this.lblGuardado.Size = new System.Drawing.Size(140, 13);
            this.lblGuardado.TabIndex = 13;
            this.lblGuardado.Text = "Parámetros guardados.";
            this.lblGuardado.Visible = false;
            //
            // FormPrincipal
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(246, 247, 249);
            this.ClientSize = new System.Drawing.Size(900, 576);
            this.Controls.Add(this.pnlParametros);
            this.Controls.Add(this.pnlCompanias);
            this.Controls.Add(this.pnlVuelos);
            this.Controls.Add(this.pnlTabs);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.Name = "FormPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Deconflicting Tool";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormPrincipal_FormClosed);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlTabs.ResumeLayout(false);
            this.pnlVuelos.ResumeLayout(false);
            this.pnlBarra.ResumeLayout(false);
            this.pnlCompaniasBarra.ResumeLayout(false);
            this.pnlCompaniasBarra.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCompanias)).EndInit();
            this.pnlCompanias.ResumeLayout(false);
            this.pnlCompanias.PerformLayout();
            this.pnlParametros.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem vuelosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cargarVuelosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listaVuelosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem simulacionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem parametrosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem simularToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salirToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem companiasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem informeToolStripMenuItem;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblControlador;
        private System.Windows.Forms.LinkLabel lnkCerrarSesion;
        private System.Windows.Forms.Panel pnlTabs;
        private System.Windows.Forms.Button btnPestanaVuelos;
        private System.Windows.Forms.Button btnPestanaCompanias;
        private System.Windows.Forms.Button btnPestanaParametros;
        private System.Windows.Forms.Panel pnlLinea;
        private System.Windows.Forms.Panel pnlVuelos;
        private System.Windows.Forms.DataGridView dgvVuelos;
        private System.Windows.Forms.Label lblVacio;
        private System.Windows.Forms.Label lblAviso;
        private System.Windows.Forms.Panel pnlBarra;
        private System.Windows.Forms.Button btnCargar;
        private System.Windows.Forms.Button btnAbrirSimulacion;
        private System.Windows.Forms.Panel pnlCompanias;
        private System.Windows.Forms.DataGridView dgvCompanias;
        private System.Windows.Forms.Label lblVacioCompanias;
        private System.Windows.Forms.Label lblMensajeCompania;
        private System.Windows.Forms.Panel pnlCompaniasBarra;
        private System.Windows.Forms.Label lblNombreCompania;
        private System.Windows.Forms.TextBox txtNombreCompania;
        private System.Windows.Forms.Label lblTelefonoCompania;
        private System.Windows.Forms.TextBox txtTelefonoCompania;
        private System.Windows.Forms.Label lblEmailCompania;
        private System.Windows.Forms.TextBox txtEmailCompania;
        private System.Windows.Forms.Button btnAñadirCompania;
        private System.Windows.Forms.Panel pnlParametros;
        private System.Windows.Forms.Label lblDistancia;
        private System.Windows.Forms.TextBox txtDistancia;
        private System.Windows.Forms.Label lblExplDistancia;
        private System.Windows.Forms.Label lblErrDistancia;
        private System.Windows.Forms.Label lblSeparacion;
        private System.Windows.Forms.TextBox txtSeparacion;
        private System.Windows.Forms.Label lblExplSeparacion;
        private System.Windows.Forms.Label lblErrSeparacion;
        private System.Windows.Forms.Label lblCiclo;
        private System.Windows.Forms.TextBox txtCiclo;
        private System.Windows.Forms.Label lblExplCiclo;
        private System.Windows.Forms.Label lblErrCiclo;
        private System.Windows.Forms.Button btnGuardarParametros;
        private System.Windows.Forms.Label lblGuardado;
    }
}
