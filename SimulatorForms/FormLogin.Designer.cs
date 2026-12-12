namespace SimulatorForms
{
    partial class FormLogin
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
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblRepetir = new System.Windows.Forms.Label();
            this.txtRepetir = new System.Windows.Forms.TextBox();
            this.lblMensaje = new System.Windows.Forms.Label();
            this.btnEntrar = new System.Windows.Forms.Button();
            this.lnkModo = new System.Windows.Forms.LinkLabel();
            this.lblDemo = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // lblTitulo
            //
            this.lblTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(24, 31, 45);
            this.lblTitulo.Location = new System.Drawing.Point(112, 146);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(296, 34);
            this.lblTitulo.TabIndex = 8;
            this.lblTitulo.Text = "Deconflicting Tool";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblUsuario
            //
            this.lblUsuario.BackColor = System.Drawing.Color.Transparent;
            this.lblUsuario.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUsuario.ForeColor = System.Drawing.Color.FromArgb(90, 98, 112);
            this.lblUsuario.Location = new System.Drawing.Point(112, 196);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(296, 18);
            this.lblUsuario.TabIndex = 9;
            this.lblUsuario.Text = "Usuario";
            //
            // txtUsuario
            //
            this.txtUsuario.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUsuario.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtUsuario.Location = new System.Drawing.Point(112, 216);
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.Size = new System.Drawing.Size(296, 27);
            this.txtUsuario.TabIndex = 0;
            //
            // lblPassword
            //
            this.lblPassword.BackColor = System.Drawing.Color.Transparent;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(90, 98, 112);
            this.lblPassword.Location = new System.Drawing.Point(112, 256);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(296, 18);
            this.lblPassword.TabIndex = 10;
            this.lblPassword.Text = "Contraseña";
            //
            // txtPassword
            //
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPassword.Location = new System.Drawing.Point(112, 276);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(296, 27);
            this.txtPassword.TabIndex = 1;
            //
            // lblRepetir
            //
            this.lblRepetir.BackColor = System.Drawing.Color.Transparent;
            this.lblRepetir.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRepetir.ForeColor = System.Drawing.Color.FromArgb(90, 98, 112);
            this.lblRepetir.Location = new System.Drawing.Point(112, 316);
            this.lblRepetir.Name = "lblRepetir";
            this.lblRepetir.Size = new System.Drawing.Size(296, 18);
            this.lblRepetir.TabIndex = 11;
            this.lblRepetir.Text = "Repite la contraseña";
            this.lblRepetir.Visible = false;
            //
            // txtRepetir
            //
            this.txtRepetir.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRepetir.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtRepetir.Location = new System.Drawing.Point(112, 336);
            this.txtRepetir.Name = "txtRepetir";
            this.txtRepetir.PasswordChar = '*';
            this.txtRepetir.Size = new System.Drawing.Size(296, 27);
            this.txtRepetir.TabIndex = 2;
            this.txtRepetir.Visible = false;
            //
            // lblMensaje
            //
            this.lblMensaje.BackColor = System.Drawing.Color.Transparent;
            this.lblMensaje.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMensaje.ForeColor = System.Drawing.Color.FromArgb(200, 40, 40);
            this.lblMensaje.Location = new System.Drawing.Point(112, 316);
            this.lblMensaje.Name = "lblMensaje";
            this.lblMensaje.Size = new System.Drawing.Size(296, 20);
            this.lblMensaje.TabIndex = 12;
            //
            // btnEntrar
            //
            this.btnEntrar.BackColor = System.Drawing.Color.FromArgb(24, 31, 45);
            this.btnEntrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEntrar.FlatAppearance.BorderSize = 0;
            this.btnEntrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEntrar.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnEntrar.ForeColor = System.Drawing.Color.White;
            this.btnEntrar.Location = new System.Drawing.Point(112, 346);
            this.btnEntrar.Name = "btnEntrar";
            this.btnEntrar.Size = new System.Drawing.Size(296, 42);
            this.btnEntrar.TabIndex = 3;
            this.btnEntrar.Text = "Entrar";
            this.btnEntrar.UseVisualStyleBackColor = false;
            this.btnEntrar.Click += new System.EventHandler(this.btnEntrar_Click);
            //
            // lnkModo
            //
            this.lnkModo.ActiveLinkColor = System.Drawing.Color.FromArgb(30, 90, 200);
            this.lnkModo.BackColor = System.Drawing.Color.Transparent;
            this.lnkModo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lnkModo.ForeColor = System.Drawing.Color.FromArgb(90, 98, 112);
            this.lnkModo.LinkColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lnkModo.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lnkModo.Location = new System.Drawing.Point(112, 400);
            this.lnkModo.Name = "lnkModo";
            this.lnkModo.Size = new System.Drawing.Size(296, 20);
            this.lnkModo.TabIndex = 4;
            this.lnkModo.TabStop = true;
            this.lnkModo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lnkModo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkModo_LinkClicked);
            //
            // lblDemo
            //
            this.lblDemo.BackColor = System.Drawing.Color.Transparent;
            this.lblDemo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblDemo.ForeColor = System.Drawing.Color.FromArgb(140, 146, 158);
            this.lblDemo.Location = new System.Drawing.Point(112, 436);
            this.lblDemo.Name = "lblDemo";
            this.lblDemo.Size = new System.Drawing.Size(296, 18);
            this.lblDemo.TabIndex = 13;
            this.lblDemo.Text = "Usuario de prueba: demo / demo";
            this.lblDemo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // FormLogin
            //
            this.AcceptButton = this.btnEntrar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(246, 247, 249);
            this.ClientSize = new System.Drawing.Size(520, 600);
            this.Controls.Add(this.lblDemo);
            this.Controls.Add(this.lnkModo);
            this.Controls.Add(this.btnEntrar);
            this.Controls.Add(this.lblMensaje);
            this.Controls.Add(this.txtRepetir);
            this.Controls.Add(this.lblRepetir);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtUsuario);
            this.Controls.Add(this.lblUsuario);
            this.Controls.Add(this.lblTitulo);
            this.MinimumSize = new System.Drawing.Size(536, 639);
            this.Name = "FormLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Deconflicting Tool";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormLogin_FormClosed);
            this.Load += new System.EventHandler(this.FormLogin_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.FormLogin_Paint);
            this.Resize += new System.EventHandler(this.FormLogin_Resize);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblRepetir;
        private System.Windows.Forms.TextBox txtRepetir;
        private System.Windows.Forms.Label lblMensaje;
        private System.Windows.Forms.Button btnEntrar;
        private System.Windows.Forms.LinkLabel lnkModo;
        private System.Windows.Forms.Label lblDemo;
    }
}
