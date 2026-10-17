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
            this.pnlMapa = new System.Windows.Forms.Panel();
            this.btnPaso = new System.Windows.Forms.Button();
            this.btnReiniciar = new System.Windows.Forms.Button();
            this.btnIniciar = new System.Windows.Forms.Button();
            this.btnDetener = new System.Windows.Forms.Button();
            this.btnPrediccion = new System.Windows.Forms.Button();
            this.btnDatos = new System.Windows.Forms.Button();
            this.lblTiempo = new System.Windows.Forms.Label();
            this.lblConflicto = new System.Windows.Forms.Label();
            this.timerSimulacion = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // pnlMapa
            // 
            this.pnlMapa.BackColor = System.Drawing.Color.White;
            this.pnlMapa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMapa.Location = new System.Drawing.Point(12, 12);
            this.pnlMapa.Name = "pnlMapa";
            this.pnlMapa.Size = new System.Drawing.Size(500, 500);
            this.pnlMapa.TabIndex = 0;
            this.pnlMapa.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMapa_Paint);
            // 
            // btnPaso
            // 
            this.btnPaso.Location = new System.Drawing.Point(525, 12);
            this.btnPaso.Name = "btnPaso";
            this.btnPaso.Size = new System.Drawing.Size(100, 30);
            this.btnPaso.TabIndex = 1;
            this.btnPaso.Text = "Paso";
            this.btnPaso.UseVisualStyleBackColor = true;
            this.btnPaso.Click += new System.EventHandler(this.btnPaso_Click);
            // 
            // btnReiniciar
            // 
            this.btnReiniciar.Location = new System.Drawing.Point(525, 48);
            this.btnReiniciar.Name = "btnReiniciar";
            this.btnReiniciar.Size = new System.Drawing.Size(100, 30);
            this.btnReiniciar.TabIndex = 2;
            this.btnReiniciar.Text = "Reiniciar";
            this.btnReiniciar.UseVisualStyleBackColor = true;
            this.btnReiniciar.Click += new System.EventHandler(this.btnReiniciar_Click);
            // 
            // btnIniciar
            // 
            this.btnIniciar.Location = new System.Drawing.Point(525, 96);
            this.btnIniciar.Name = "btnIniciar";
            this.btnIniciar.Size = new System.Drawing.Size(100, 30);
            this.btnIniciar.TabIndex = 3;
            this.btnIniciar.Text = "Iniciar";
            this.btnIniciar.UseVisualStyleBackColor = true;
            this.btnIniciar.Click += new System.EventHandler(this.btnIniciar_Click);
            // 
            // btnDetener
            // 
            this.btnDetener.Location = new System.Drawing.Point(525, 132);
            this.btnDetener.Name = "btnDetener";
            this.btnDetener.Size = new System.Drawing.Size(100, 30);
            this.btnDetener.TabIndex = 4;
            this.btnDetener.Text = "Detener";
            this.btnDetener.UseVisualStyleBackColor = true;
            this.btnDetener.Click += new System.EventHandler(this.btnDetener_Click);
            // 
            // btnPrediccion
            // 
            this.btnPrediccion.Location = new System.Drawing.Point(525, 180);
            this.btnPrediccion.Name = "btnPrediccion";
            this.btnPrediccion.Size = new System.Drawing.Size(100, 30);
            this.btnPrediccion.TabIndex = 5;
            this.btnPrediccion.Text = "¿Habra conflicto?";
            this.btnPrediccion.UseVisualStyleBackColor = true;
            this.btnPrediccion.Click += new System.EventHandler(this.btnPrediccion_Click);
            // 
            // btnDatos
            // 
            this.btnDatos.Location = new System.Drawing.Point(525, 216);
            this.btnDatos.Name = "btnDatos";
            this.btnDatos.Size = new System.Drawing.Size(100, 30);
            this.btnDatos.TabIndex = 6;
            this.btnDatos.Text = "Datos vuelos";
            this.btnDatos.UseVisualStyleBackColor = true;
            this.btnDatos.Click += new System.EventHandler(this.btnDatos_Click);
            // 
            // lblTiempo
            // 
            this.lblTiempo.AutoSize = true;
            this.lblTiempo.Location = new System.Drawing.Point(525, 264);
            this.lblTiempo.Name = "lblTiempo";
            this.lblTiempo.Size = new System.Drawing.Size(64, 13);
            this.lblTiempo.TabIndex = 7;
            this.lblTiempo.Text = "Tiempo: 0 min";
            // 
            // lblConflicto
            // 
            this.lblConflicto.AutoSize = true;
            this.lblConflicto.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConflicto.ForeColor = System.Drawing.Color.Red;
            this.lblConflicto.Location = new System.Drawing.Point(525, 289);
            this.lblConflicto.Name = "lblConflicto";
            this.lblConflicto.Size = new System.Drawing.Size(87, 16);
            this.lblConflicto.TabIndex = 8;
            this.lblConflicto.Text = "CONFLICTO";
            this.lblConflicto.Visible = false;
            // 
            // timerSimulacion
            // 
            this.timerSimulacion.Interval = 500;
            this.timerSimulacion.Tick += new System.EventHandler(this.timerSimulacion_Tick);
            // 
            // FormSimulacion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(640, 524);
            this.Controls.Add(this.lblConflicto);
            this.Controls.Add(this.lblTiempo);
            this.Controls.Add(this.btnDatos);
            this.Controls.Add(this.btnPrediccion);
            this.Controls.Add(this.btnDetener);
            this.Controls.Add(this.btnIniciar);
            this.Controls.Add(this.btnReiniciar);
            this.Controls.Add(this.btnPaso);
            this.Controls.Add(this.pnlMapa);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormSimulacion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Simulacion";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlMapa;
        private System.Windows.Forms.Button btnPaso;
        private System.Windows.Forms.Button btnReiniciar;
        private System.Windows.Forms.Button btnIniciar;
        private System.Windows.Forms.Button btnDetener;
        private System.Windows.Forms.Button btnPrediccion;
        private System.Windows.Forms.Button btnDatos;
        private System.Windows.Forms.Label lblTiempo;
        private System.Windows.Forms.Label lblConflicto;
        private System.Windows.Forms.Timer timerSimulacion;
    }
}
