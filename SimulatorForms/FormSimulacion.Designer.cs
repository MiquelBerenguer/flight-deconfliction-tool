namespace SimulatorForms
{
    partial class FormSimulacion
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
            this.components = new System.ComponentModel.Container();
            this.pbMapa = new SimulatorForms.PanelVista();
            this.lblControles = new System.Windows.Forms.Label();
            this.btnPaso = new System.Windows.Forms.Button();
            this.btnDeshacer = new System.Windows.Forms.Button();
            this.btnComprobar = new System.Windows.Forms.Button();
            this.btnResolver = new System.Windows.Forms.Button();
            this.btnIniciar = new System.Windows.Forms.Button();
            this.btnDetener = new System.Windows.Forms.Button();
            this.btnReiniciar = new System.Windows.Forms.Button();
            this.lblTiempo = new System.Windows.Forms.Label();
            this.lblConflicto = new System.Windows.Forms.Label();
            this.lblVelocidades = new System.Windows.Forms.Label();
            this.dgvVelocidades = new System.Windows.Forms.DataGridView();
            this.btnAplicar = new System.Windows.Forms.Button();
            this.btnInforme = new System.Windows.Forms.Button();
            this.lblOtros = new System.Windows.Forms.Label();
            this.btnLista = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnVistaSuperior = new System.Windows.Forms.Button();
            this.lblAyuda = new System.Windows.Forms.Label();
            this.timerSimulacion = new System.Windows.Forms.Timer(this.components);
                        ((System.ComponentModel.ISupportInitialize)(this.dgvVelocidades)).BeginInit();
            this.SuspendLayout();
            //
            // pbMapa
            //
            this.pbMapa.BackColor = System.Drawing.Color.AliceBlue;
            this.pbMapa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbMapa.Location = new System.Drawing.Point(12, 12);
            this.pbMapa.Name = "pbMapa";
            this.pbMapa.Size = new System.Drawing.Size(600, 600);
            this.pbMapa.TabIndex = 0;
            this.pbMapa.Paint += new System.Windows.Forms.PaintEventHandler(this.pbMapa_Paint);
            this.pbMapa.MouseClick += new System.Windows.Forms.MouseEventHandler(this.pbMapa_MouseClick);
            this.pbMapa.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pbMapa_MouseDown);
            this.pbMapa.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pbMapa_MouseMove);
            this.pbMapa.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pbMapa_MouseUp);
            this.pbMapa.MouseWheel += new System.Windows.Forms.MouseEventHandler(this.pbMapa_MouseWheel);
            this.pbMapa.MouseEnter += new System.EventHandler(this.pbMapa_MouseEnter);
            //
            // lblControles
            //
            this.lblControles.AutoSize = true;
            this.lblControles.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblControles.Location = new System.Drawing.Point(628, 12);
            this.lblControles.Name = "lblControles";
            this.lblControles.Size = new System.Drawing.Size(82, 16);
            this.lblControles.TabIndex = 1;
            this.lblControles.Text = "Simulación";
            //
            // btnPaso
            //
            this.btnPaso.Location = new System.Drawing.Point(630, 34);
            this.btnPaso.Name = "btnPaso";
            this.btnPaso.Size = new System.Drawing.Size(115, 30);
            this.btnPaso.TabIndex = 2;
            this.btnPaso.Text = "Paso";
            this.btnPaso.UseVisualStyleBackColor = true;
            this.btnPaso.Click += new System.EventHandler(this.btnPaso_Click);
            //
            // btnDeshacer
            //
            this.btnDeshacer.Location = new System.Drawing.Point(752, 34);
            this.btnDeshacer.Name = "btnDeshacer";
            this.btnDeshacer.Size = new System.Drawing.Size(115, 30);
            this.btnDeshacer.TabIndex = 3;
            this.btnDeshacer.Text = "Deshacer paso";
            this.btnDeshacer.UseVisualStyleBackColor = true;
            this.btnDeshacer.Click += new System.EventHandler(this.btnDeshacer_Click);
            //
            // btnComprobar
            //
            this.btnComprobar.Location = new System.Drawing.Point(874, 34);
            this.btnComprobar.Name = "btnComprobar";
            this.btnComprobar.Size = new System.Drawing.Size(115, 30);
            this.btnComprobar.TabIndex = 4;
            this.btnComprobar.Text = "Anticipar conflictos";
            this.btnComprobar.UseVisualStyleBackColor = true;
            this.btnComprobar.Click += new System.EventHandler(this.btnComprobar_Click);
            //
            // btnResolver
            //
            this.btnResolver.Location = new System.Drawing.Point(874, 106);
            this.btnResolver.Name = "btnResolver";
            this.btnResolver.Size = new System.Drawing.Size(115, 30);
            this.btnResolver.TabIndex = 7;
            this.btnResolver.Text = "Resolver";
            this.btnResolver.UseVisualStyleBackColor = true;
            this.btnResolver.Click += new System.EventHandler(this.btnResolver_Click);
            //
            // btnIniciar
            //
            this.btnIniciar.Location = new System.Drawing.Point(630, 70);
            this.btnIniciar.Name = "btnIniciar";
            this.btnIniciar.Size = new System.Drawing.Size(115, 30);
            this.btnIniciar.TabIndex = 5;
            this.btnIniciar.Text = "Iniciar automático";
            this.btnIniciar.UseVisualStyleBackColor = true;
            this.btnIniciar.Click += new System.EventHandler(this.btnIniciar_Click);
            //
            // btnDetener
            //
            this.btnDetener.Location = new System.Drawing.Point(752, 70);
            this.btnDetener.Name = "btnDetener";
            this.btnDetener.Size = new System.Drawing.Size(115, 30);
            this.btnDetener.TabIndex = 6;
            this.btnDetener.Text = "Detener";
            this.btnDetener.UseVisualStyleBackColor = true;
            this.btnDetener.Click += new System.EventHandler(this.btnDetener_Click);
            //
            // btnReiniciar
            //
            this.btnReiniciar.Location = new System.Drawing.Point(874, 70);
            this.btnReiniciar.Name = "btnReiniciar";
            this.btnReiniciar.Size = new System.Drawing.Size(115, 30);
            this.btnReiniciar.TabIndex = 7;
            this.btnReiniciar.Text = "Reiniciar";
            this.btnReiniciar.UseVisualStyleBackColor = true;
            this.btnReiniciar.Click += new System.EventHandler(this.btnReiniciar_Click);
            //
            // lblTiempo
            //
            this.lblTiempo.AutoSize = true;
            this.lblTiempo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTiempo.Location = new System.Drawing.Point(628, 114);
            this.lblTiempo.Name = "lblTiempo";
            this.lblTiempo.Size = new System.Drawing.Size(90, 16);
            this.lblTiempo.TabIndex = 8;
            this.lblTiempo.Text = "Tiempo: 0 min";
            //
            // lblConflicto
            //
            this.lblConflicto.BackColor = System.Drawing.Color.Red;
            this.lblConflicto.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConflicto.ForeColor = System.Drawing.Color.White;
            this.lblConflicto.Location = new System.Drawing.Point(630, 138);
            this.lblConflicto.Name = "lblConflicto";
            this.lblConflicto.Size = new System.Drawing.Size(359, 40);
            this.lblConflicto.TabIndex = 9;
            this.lblConflicto.Text = "¡ALARMA! Conflicto";
            this.lblConflicto.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblConflicto.Visible = false;
            //
            // lblVelocidades
            //
            this.lblVelocidades.AutoSize = true;
            this.lblVelocidades.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVelocidades.Location = new System.Drawing.Point(628, 190);
            this.lblVelocidades.Name = "lblVelocidades";
            this.lblVelocidades.Size = new System.Drawing.Size(300, 16);
            this.lblVelocidades.TabIndex = 10;
            this.lblVelocidades.Text = "Velocidades (cámbialas y pulsa Aplicar)";
            //
            // dgvVelocidades
            //
            this.dgvVelocidades.AllowUserToAddRows = false;
            this.dgvVelocidades.AllowUserToDeleteRows = false;
            this.dgvVelocidades.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVelocidades.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVelocidades.Location = new System.Drawing.Point(630, 210);
            this.dgvVelocidades.Name = "dgvVelocidades";
            this.dgvVelocidades.RowHeadersVisible = false;
            this.dgvVelocidades.Size = new System.Drawing.Size(359, 270);
            this.dgvVelocidades.TabIndex = 11;
            //
            // btnAplicar
            //
            this.btnAplicar.Location = new System.Drawing.Point(630, 486);
            this.btnAplicar.Name = "btnAplicar";
            this.btnAplicar.Size = new System.Drawing.Size(150, 30);
            this.btnAplicar.TabIndex = 12;
            this.btnAplicar.Text = "Aplicar velocidades";
            this.btnAplicar.UseVisualStyleBackColor = true;
            this.btnAplicar.Click += new System.EventHandler(this.btnAplicar_Click);
            //
            // btnInforme
            //
            this.btnInforme.Location = new System.Drawing.Point(789, 486);
            this.btnInforme.Name = "btnInforme";
            this.btnInforme.Size = new System.Drawing.Size(200, 30);
            this.btnInforme.TabIndex = 17;
            this.btnInforme.Text = "Informe de cambios...";
            this.btnInforme.UseVisualStyleBackColor = true;
            this.btnInforme.Click += new System.EventHandler(this.btnInforme_Click);
            //
            // lblOtros
            //
            this.lblOtros.AutoSize = true;
            this.lblOtros.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOtros.Location = new System.Drawing.Point(628, 528);
            this.lblOtros.Name = "lblOtros";
            this.lblOtros.Size = new System.Drawing.Size(50, 16);
            this.lblOtros.TabIndex = 13;
            this.lblOtros.Text = "Vuelos";
            //
            // btnLista
            //
            this.btnLista.Location = new System.Drawing.Point(630, 548);
            this.btnLista.Name = "btnLista";
            this.btnLista.Size = new System.Drawing.Size(150, 30);
            this.btnLista.TabIndex = 14;
            this.btnLista.Text = "Lista y distancias";
            this.btnLista.UseVisualStyleBackColor = true;
            this.btnLista.Click += new System.EventHandler(this.btnLista_Click);
            //
            // btnGuardar
            //
            this.btnGuardar.Location = new System.Drawing.Point(789, 548);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(200, 30);
            this.btnGuardar.TabIndex = 15;
            this.btnGuardar.Text = "Guardar vuelos y salir...";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            //
            // btnVistaSuperior
            //
            this.btnVistaSuperior.Location = new System.Drawing.Point(874, 106);
            this.btnVistaSuperior.Name = "btnVistaSuperior";
            this.btnVistaSuperior.Size = new System.Drawing.Size(115, 26);
            this.btnVistaSuperior.TabIndex = 18;
            this.btnVistaSuperior.Text = "Vista superior";
            this.btnVistaSuperior.UseVisualStyleBackColor = true;
            this.btnVistaSuperior.Click += new System.EventHandler(this.btnVistaSuperior_Click);
            //
            // lblAyuda
            //
            this.lblAyuda.AutoSize = true;
            this.lblAyuda.ForeColor = System.Drawing.Color.DimGray;
            this.lblAyuda.Location = new System.Drawing.Point(628, 586);
            this.lblAyuda.Name = "lblAyuda";
            this.lblAyuda.Size = new System.Drawing.Size(250, 26);
            this.lblAyuda.TabIndex = 16;
            this.lblAyuda.Text = "Arrastra para girar y usa la rueda para acercar.\nHaz clic en un avión para ver sus datos.";
            //
            // timerSimulacion
            //
            this.timerSimulacion.Interval = 300;
            this.timerSimulacion.Tick += new System.EventHandler(this.timerSimulacion_Tick);
            //
            // FormSimulacion
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1002, 624);
            this.Controls.Add(this.btnVistaSuperior);
            this.Controls.Add(this.lblAyuda);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnLista);
            this.Controls.Add(this.lblOtros);
            this.Controls.Add(this.btnInforme);
            this.Controls.Add(this.btnAplicar);
            this.Controls.Add(this.dgvVelocidades);
            this.Controls.Add(this.lblVelocidades);
            this.Controls.Add(this.lblConflicto);
            this.Controls.Add(this.lblTiempo);
            this.Controls.Add(this.btnReiniciar);
            this.Controls.Add(this.btnDetener);
            this.Controls.Add(this.btnIniciar);
            this.Controls.Add(this.btnComprobar);
            this.Controls.Add(this.btnResolver);
            this.Controls.Add(this.btnDeshacer);
            this.Controls.Add(this.btnPaso);
            this.Controls.Add(this.lblControles);
            this.Controls.Add(this.pbMapa);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormSimulacion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Simulación";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormSimulacion_FormClosing);
            this.Shown += new System.EventHandler(this.FormSimulacion_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.dgvVelocidades)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private SimulatorForms.PanelVista pbMapa;
        private System.Windows.Forms.Label lblControles;
        private System.Windows.Forms.Button btnPaso;
        private System.Windows.Forms.Button btnDeshacer;
        private System.Windows.Forms.Button btnComprobar;
        private System.Windows.Forms.Button btnResolver;
        private System.Windows.Forms.Button btnIniciar;
        private System.Windows.Forms.Button btnDetener;
        private System.Windows.Forms.Button btnReiniciar;
        private System.Windows.Forms.Label lblTiempo;
        private System.Windows.Forms.Label lblConflicto;
        private System.Windows.Forms.Label lblVelocidades;
        private System.Windows.Forms.DataGridView dgvVelocidades;
        private System.Windows.Forms.Button btnAplicar;
        private System.Windows.Forms.Button btnInforme;
        private System.Windows.Forms.Label lblOtros;
        private System.Windows.Forms.Button btnLista;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnVistaSuperior;
        private System.Windows.Forms.Label lblAyuda;
        private System.Windows.Forms.Timer timerSimulacion;
    }
}
