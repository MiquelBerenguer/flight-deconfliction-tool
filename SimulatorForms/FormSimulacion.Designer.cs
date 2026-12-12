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
            this.txtVelocidad = new System.Windows.Forms.TextBox();
            this.txtNivel = new System.Windows.Forms.TextBox();
            this.btnAplicarTarjeta = new System.Windows.Forms.Button();
            this.timerSimulacion = new System.Windows.Forms.Timer(this.components);
            this.pbMapa.SuspendLayout();
            this.SuspendLayout();
            //
            // pbMapa
            //
            this.pbMapa.BackColor = System.Drawing.Color.AliceBlue;
            this.pbMapa.Controls.Add(this.btnAplicarTarjeta);
            this.pbMapa.Controls.Add(this.txtNivel);
            this.pbMapa.Controls.Add(this.txtVelocidad);
            this.pbMapa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pbMapa.Location = new System.Drawing.Point(0, 0);
            this.pbMapa.Name = "pbMapa";
            this.pbMapa.Size = new System.Drawing.Size(1100, 680);
            this.pbMapa.TabIndex = 0;
            this.pbMapa.Paint += new System.Windows.Forms.PaintEventHandler(this.pbMapa_Paint);
            this.pbMapa.MouseClick += new System.Windows.Forms.MouseEventHandler(this.pbMapa_MouseClick);
            this.pbMapa.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pbMapa_MouseDown);
            this.pbMapa.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pbMapa_MouseMove);
            this.pbMapa.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pbMapa_MouseUp);
            this.pbMapa.MouseWheel += new System.Windows.Forms.MouseEventHandler(this.pbMapa_MouseWheel);
            this.pbMapa.MouseEnter += new System.EventHandler(this.pbMapa_MouseEnter);
            this.pbMapa.Resize += new System.EventHandler(this.pbMapa_Resize);
            //
            // txtVelocidad
            //
            this.txtVelocidad.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtVelocidad.Name = "txtVelocidad";
            this.txtVelocidad.Size = new System.Drawing.Size(228, 24);
            this.txtVelocidad.TabIndex = 1;
            this.txtVelocidad.Visible = false;
            //
            // txtNivel
            //
            this.txtNivel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtNivel.Name = "txtNivel";
            this.txtNivel.Size = new System.Drawing.Size(228, 24);
            this.txtNivel.TabIndex = 2;
            this.txtNivel.Visible = false;
            //
            // btnAplicarTarjeta
            //
            this.btnAplicarTarjeta.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnAplicarTarjeta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAplicarTarjeta.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAplicarTarjeta.ForeColor = System.Drawing.Color.White;
            this.btnAplicarTarjeta.Name = "btnAplicarTarjeta";
            this.btnAplicarTarjeta.Size = new System.Drawing.Size(228, 32);
            this.btnAplicarTarjeta.TabIndex = 3;
            this.btnAplicarTarjeta.Text = "Aplicar";
            this.btnAplicarTarjeta.UseVisualStyleBackColor = false;
            this.btnAplicarTarjeta.Visible = false;
            this.btnAplicarTarjeta.Click += new System.EventHandler(this.btnAplicarTarjeta_Click);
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
            this.ClientSize = new System.Drawing.Size(1100, 680);
            this.Controls.Add(this.pbMapa);
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "FormSimulacion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Simulación";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormSimulacion_FormClosing);
            this.Shown += new System.EventHandler(this.FormSimulacion_Shown);
            this.pbMapa.ResumeLayout(false);
            this.pbMapa.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private SimulatorForms.PanelVista pbMapa;
        private System.Windows.Forms.TextBox txtVelocidad;
        private System.Windows.Forms.TextBox txtNivel;
        private System.Windows.Forms.Button btnAplicarTarjeta;
        private System.Windows.Forms.Timer timerSimulacion;
    }
}
