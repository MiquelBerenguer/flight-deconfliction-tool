namespace SimulatorForms
{
    partial class FormNuevoVuelo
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
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblId = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.lblErrorId = new System.Windows.Forms.Label();
            this.lblCompania = new System.Windows.Forms.Label();
            this.cmbCompania = new System.Windows.Forms.ComboBox();
            this.lblErrorCompania = new System.Windows.Forms.Label();
            this.lblX0 = new System.Windows.Forms.Label();
            this.txtX0 = new System.Windows.Forms.TextBox();
            this.lblErrorX0 = new System.Windows.Forms.Label();
            this.lblY0 = new System.Windows.Forms.Label();
            this.txtY0 = new System.Windows.Forms.TextBox();
            this.lblErrorY0 = new System.Windows.Forms.Label();
            this.lblX1 = new System.Windows.Forms.Label();
            this.txtX1 = new System.Windows.Forms.TextBox();
            this.lblErrorX1 = new System.Windows.Forms.Label();
            this.lblY1 = new System.Windows.Forms.Label();
            this.txtY1 = new System.Windows.Forms.TextBox();
            this.lblErrorY1 = new System.Windows.Forms.Label();
            this.lblVelocidad = new System.Windows.Forms.Label();
            this.txtVelocidad = new System.Windows.Forms.TextBox();
            this.lblErrorVelocidad = new System.Windows.Forms.Label();
            this.lblNivel = new System.Windows.Forms.Label();
            this.txtNivel = new System.Windows.Forms.TextBox();
            this.lblErrorNivel = new System.Windows.Forms.Label();
            this.lblErrorGeneral = new System.Windows.Forms.Label();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnAñadir = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41);
            this.lblTitulo.Location = new System.Drawing.Point(20, 18);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Text = "Nuevo vuelo";
            //
            // lblId
            //
            this.lblId.AutoSize = true;
            this.lblId.ForeColor = System.Drawing.Color.FromArgb(73, 80, 87);
            this.lblId.Location = new System.Drawing.Point(24, 60);
            this.lblId.Name = "lblId";
            this.lblId.Text = "Identificador";
            //
            // txtId
            //
            this.txtId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtId.Location = new System.Drawing.Point(24, 80);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(176, 23);
            this.txtId.TabIndex = 0;
            //
            // lblErrorId
            //
            this.lblErrorId.AutoSize = true;
            this.lblErrorId.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblErrorId.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblErrorId.Location = new System.Drawing.Point(24, 107);
            this.lblErrorId.Name = "lblErrorId";
            this.lblErrorId.Text = "";
            //
            // lblCompania
            //
            this.lblCompania.AutoSize = true;
            this.lblCompania.ForeColor = System.Drawing.Color.FromArgb(73, 80, 87);
            this.lblCompania.Location = new System.Drawing.Point(220, 60);
            this.lblCompania.Name = "lblCompania";
            this.lblCompania.Text = "Compañía";
            //
            // cmbCompania
            //
            this.cmbCompania.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cmbCompania.Location = new System.Drawing.Point(220, 80);
            this.cmbCompania.Name = "cmbCompania";
            this.cmbCompania.Size = new System.Drawing.Size(176, 23);
            this.cmbCompania.TabIndex = 1;
            //
            // lblErrorCompania
            //
            this.lblErrorCompania.AutoSize = true;
            this.lblErrorCompania.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblErrorCompania.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblErrorCompania.Location = new System.Drawing.Point(220, 107);
            this.lblErrorCompania.Name = "lblErrorCompania";
            this.lblErrorCompania.Text = "";
            //
            // lblX0
            //
            this.lblX0.AutoSize = true;
            this.lblX0.ForeColor = System.Drawing.Color.FromArgb(73, 80, 87);
            this.lblX0.Location = new System.Drawing.Point(24, 134);
            this.lblX0.Name = "lblX0";
            this.lblX0.Text = "Origen X (km)";
            //
            // txtX0
            //
            this.txtX0.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtX0.Location = new System.Drawing.Point(24, 154);
            this.txtX0.Name = "txtX0";
            this.txtX0.Size = new System.Drawing.Size(176, 23);
            this.txtX0.TabIndex = 2;
            //
            // lblErrorX0
            //
            this.lblErrorX0.AutoSize = true;
            this.lblErrorX0.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblErrorX0.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblErrorX0.Location = new System.Drawing.Point(24, 181);
            this.lblErrorX0.Name = "lblErrorX0";
            this.lblErrorX0.Text = "";
            //
            // lblY0
            //
            this.lblY0.AutoSize = true;
            this.lblY0.ForeColor = System.Drawing.Color.FromArgb(73, 80, 87);
            this.lblY0.Location = new System.Drawing.Point(220, 134);
            this.lblY0.Name = "lblY0";
            this.lblY0.Text = "Origen Y (km)";
            //
            // txtY0
            //
            this.txtY0.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtY0.Location = new System.Drawing.Point(220, 154);
            this.txtY0.Name = "txtY0";
            this.txtY0.Size = new System.Drawing.Size(176, 23);
            this.txtY0.TabIndex = 3;
            //
            // lblErrorY0
            //
            this.lblErrorY0.AutoSize = true;
            this.lblErrorY0.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblErrorY0.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblErrorY0.Location = new System.Drawing.Point(220, 181);
            this.lblErrorY0.Name = "lblErrorY0";
            this.lblErrorY0.Text = "";
            //
            // lblX1
            //
            this.lblX1.AutoSize = true;
            this.lblX1.ForeColor = System.Drawing.Color.FromArgb(73, 80, 87);
            this.lblX1.Location = new System.Drawing.Point(24, 208);
            this.lblX1.Name = "lblX1";
            this.lblX1.Text = "Destino X (km)";
            //
            // txtX1
            //
            this.txtX1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtX1.Location = new System.Drawing.Point(24, 228);
            this.txtX1.Name = "txtX1";
            this.txtX1.Size = new System.Drawing.Size(176, 23);
            this.txtX1.TabIndex = 4;
            //
            // lblErrorX1
            //
            this.lblErrorX1.AutoSize = true;
            this.lblErrorX1.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblErrorX1.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblErrorX1.Location = new System.Drawing.Point(24, 255);
            this.lblErrorX1.Name = "lblErrorX1";
            this.lblErrorX1.Text = "";
            //
            // lblY1
            //
            this.lblY1.AutoSize = true;
            this.lblY1.ForeColor = System.Drawing.Color.FromArgb(73, 80, 87);
            this.lblY1.Location = new System.Drawing.Point(220, 208);
            this.lblY1.Name = "lblY1";
            this.lblY1.Text = "Destino Y (km)";
            //
            // txtY1
            //
            this.txtY1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtY1.Location = new System.Drawing.Point(220, 228);
            this.txtY1.Name = "txtY1";
            this.txtY1.Size = new System.Drawing.Size(176, 23);
            this.txtY1.TabIndex = 5;
            //
            // lblErrorY1
            //
            this.lblErrorY1.AutoSize = true;
            this.lblErrorY1.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblErrorY1.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblErrorY1.Location = new System.Drawing.Point(220, 255);
            this.lblErrorY1.Name = "lblErrorY1";
            this.lblErrorY1.Text = "";
            //
            // lblVelocidad
            //
            this.lblVelocidad.AutoSize = true;
            this.lblVelocidad.ForeColor = System.Drawing.Color.FromArgb(73, 80, 87);
            this.lblVelocidad.Location = new System.Drawing.Point(24, 282);
            this.lblVelocidad.Name = "lblVelocidad";
            this.lblVelocidad.Text = "Velocidad (km/h)";
            //
            // txtVelocidad
            //
            this.txtVelocidad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVelocidad.Location = new System.Drawing.Point(24, 302);
            this.txtVelocidad.Name = "txtVelocidad";
            this.txtVelocidad.Size = new System.Drawing.Size(176, 23);
            this.txtVelocidad.TabIndex = 6;
            //
            // lblErrorVelocidad
            //
            this.lblErrorVelocidad.AutoSize = true;
            this.lblErrorVelocidad.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblErrorVelocidad.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblErrorVelocidad.Location = new System.Drawing.Point(24, 329);
            this.lblErrorVelocidad.Name = "lblErrorVelocidad";
            this.lblErrorVelocidad.Text = "";
            //
            // lblNivel
            //
            this.lblNivel.AutoSize = true;
            this.lblNivel.ForeColor = System.Drawing.Color.FromArgb(73, 80, 87);
            this.lblNivel.Location = new System.Drawing.Point(220, 282);
            this.lblNivel.Name = "lblNivel";
            this.lblNivel.Text = "Nivel (FL)";
            //
            // txtNivel
            //
            this.txtNivel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNivel.Location = new System.Drawing.Point(220, 302);
            this.txtNivel.Name = "txtNivel";
            this.txtNivel.Size = new System.Drawing.Size(176, 23);
            this.txtNivel.TabIndex = 7;
            //
            // lblErrorNivel
            //
            this.lblErrorNivel.AutoSize = true;
            this.lblErrorNivel.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblErrorNivel.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblErrorNivel.Location = new System.Drawing.Point(220, 329);
            this.lblErrorNivel.Name = "lblErrorNivel";
            this.lblErrorNivel.Text = "";
            //
            // lblErrorGeneral
            //
            this.lblErrorGeneral.AutoSize = true;
            this.lblErrorGeneral.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblErrorGeneral.Location = new System.Drawing.Point(24, 360);
            this.lblErrorGeneral.Name = "lblErrorGeneral";
            this.lblErrorGeneral.Text = "";
            //
            // btnCancelar
            //
            this.btnCancelar.BackColor = System.Drawing.Color.White;
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(206, 212, 218);
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Location = new System.Drawing.Point(24, 392);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(176, 36);
            this.btnCancelar.TabIndex = 9;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            //
            // btnAñadir
            //
            this.btnAñadir.BackColor = System.Drawing.Color.FromArgb(33, 37, 41);
            this.btnAñadir.FlatAppearance.BorderSize = 0;
            this.btnAñadir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAñadir.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnAñadir.ForeColor = System.Drawing.Color.White;
            this.btnAñadir.Location = new System.Drawing.Point(220, 392);
            this.btnAñadir.Name = "btnAñadir";
            this.btnAñadir.Size = new System.Drawing.Size(176, 36);
            this.btnAñadir.TabIndex = 8;
            this.btnAñadir.Text = "Añadir vuelo";
            this.btnAñadir.UseVisualStyleBackColor = false;
            this.btnAñadir.Click += new System.EventHandler(this.btnAñadir_Click);
            //
            // FormNuevoVuelo
            //
            this.AcceptButton = this.btnAñadir;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancelar;
            this.ClientSize = new System.Drawing.Size(420, 448);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblId);
            this.Controls.Add(this.txtId);
            this.Controls.Add(this.lblErrorId);
            this.Controls.Add(this.lblCompania);
            this.Controls.Add(this.cmbCompania);
            this.Controls.Add(this.lblErrorCompania);
            this.Controls.Add(this.lblX0);
            this.Controls.Add(this.txtX0);
            this.Controls.Add(this.lblErrorX0);
            this.Controls.Add(this.lblY0);
            this.Controls.Add(this.txtY0);
            this.Controls.Add(this.lblErrorY0);
            this.Controls.Add(this.lblX1);
            this.Controls.Add(this.txtX1);
            this.Controls.Add(this.lblErrorX1);
            this.Controls.Add(this.lblY1);
            this.Controls.Add(this.txtY1);
            this.Controls.Add(this.lblErrorY1);
            this.Controls.Add(this.lblVelocidad);
            this.Controls.Add(this.txtVelocidad);
            this.Controls.Add(this.lblErrorVelocidad);
            this.Controls.Add(this.lblNivel);
            this.Controls.Add(this.txtNivel);
            this.Controls.Add(this.lblErrorNivel);
            this.Controls.Add(this.lblErrorGeneral);
            this.Controls.Add(this.btnAñadir);
            this.Controls.Add(this.btnCancelar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormNuevoVuelo";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Añadir vuelo";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label lblErrorId;
        private System.Windows.Forms.Label lblCompania;
        private System.Windows.Forms.ComboBox cmbCompania;
        private System.Windows.Forms.Label lblErrorCompania;
        private System.Windows.Forms.Label lblX0;
        private System.Windows.Forms.TextBox txtX0;
        private System.Windows.Forms.Label lblErrorX0;
        private System.Windows.Forms.Label lblY0;
        private System.Windows.Forms.TextBox txtY0;
        private System.Windows.Forms.Label lblErrorY0;
        private System.Windows.Forms.Label lblX1;
        private System.Windows.Forms.TextBox txtX1;
        private System.Windows.Forms.Label lblErrorX1;
        private System.Windows.Forms.Label lblY1;
        private System.Windows.Forms.TextBox txtY1;
        private System.Windows.Forms.Label lblErrorY1;
        private System.Windows.Forms.Label lblVelocidad;
        private System.Windows.Forms.TextBox txtVelocidad;
        private System.Windows.Forms.Label lblErrorVelocidad;
        private System.Windows.Forms.Label lblNivel;
        private System.Windows.Forms.TextBox txtNivel;
        private System.Windows.Forms.Label lblErrorNivel;
        private System.Windows.Forms.Label lblErrorGeneral;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnAñadir;
    }
}
