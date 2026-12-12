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
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.lblVuelos = new System.Windows.Forms.Label();
            this.lblParametros = new System.Windows.Forms.Label();
            this.lblPasos = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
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
            this.menuStrip1.Size = new System.Drawing.Size(560, 24);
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
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblTitulo.Location = new System.Drawing.Point(24, 40);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(245, 37);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "Deconflicting Tool";
            //
            // lblUsuario
            //
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.ForeColor = System.Drawing.Color.DimGray;
            this.lblUsuario.Location = new System.Drawing.Point(28, 84);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(46, 13);
            this.lblUsuario.TabIndex = 2;
            this.lblUsuario.Text = "Usuario:";
            //
            // lblVuelos
            //
            this.lblVuelos.AutoSize = true;
            this.lblVuelos.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVuelos.Location = new System.Drawing.Point(28, 120);
            this.lblVuelos.Name = "lblVuelos";
            this.lblVuelos.Size = new System.Drawing.Size(110, 17);
            this.lblVuelos.TabIndex = 3;
            this.lblVuelos.Text = "Vuelos cargados:";
            //
            // lblParametros
            //
            this.lblParametros.AutoSize = true;
            this.lblParametros.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblParametros.Location = new System.Drawing.Point(28, 146);
            this.lblParametros.Name = "lblParametros";
            this.lblParametros.Size = new System.Drawing.Size(77, 17);
            this.lblParametros.TabIndex = 4;
            this.lblParametros.Text = "Parámetros:";
            //
            // lblPasos
            //
            this.lblPasos.AutoSize = true;
            this.lblPasos.ForeColor = System.Drawing.Color.DimGray;
            this.lblPasos.Location = new System.Drawing.Point(28, 190);
            this.lblPasos.Name = "lblPasos";
            this.lblPasos.Size = new System.Drawing.Size(300, 52);
            this.lblPasos.TabIndex = 5;
            this.lblPasos.Text = "Cómo empezar:\r\n1. Vuelos > Cargar fichero de vuelos\r\n2. Simulación > Parámetros (distancia de seguridad y tiempo de ciclo)\r\n3. Simulación > Simular";
            //
            // FormPrincipal
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(560, 270);
            this.Controls.Add(this.lblPasos);
            this.Controls.Add(this.lblParametros);
            this.Controls.Add(this.lblVuelos);
            this.Controls.Add(this.lblUsuario);
            this.Controls.Add(this.lblTitulo);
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
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.Label lblVuelos;
        private System.Windows.Forms.Label lblParametros;
        private System.Windows.Forms.Label lblPasos;
    }
}
