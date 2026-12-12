namespace SimulatorForms
{
    partial class FormCompanias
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
            this.lblLista = new System.Windows.Forms.Label();
            this.dgvCompanias = new System.Windows.Forms.DataGridView();
            this.lblVacio = new System.Windows.Forms.Label();
            this.btnBorrar = new System.Windows.Forms.Button();
            this.lblNueva = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.btnAñadir = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCompanias)).BeginInit();
            this.SuspendLayout();
            //
            // lblLista
            //
            this.lblLista.AutoSize = true;
            this.lblLista.Location = new System.Drawing.Point(12, 12);
            this.lblLista.Name = "lblLista";
            this.lblLista.TabIndex = 0;
            this.lblLista.Text = "Compañías de la base de datos (selecciona una para borrarla):";
            //
            // dgvCompanias
            //
            this.dgvCompanias.AllowUserToAddRows = false;
            this.dgvCompanias.AllowUserToDeleteRows = false;
            this.dgvCompanias.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCompanias.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCompanias.Location = new System.Drawing.Point(12, 32);
            this.dgvCompanias.MultiSelect = false;
            this.dgvCompanias.Name = "dgvCompanias";
            this.dgvCompanias.ReadOnly = true;
            this.dgvCompanias.RowHeadersVisible = false;
            this.dgvCompanias.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCompanias.Size = new System.Drawing.Size(560, 200);
            this.dgvCompanias.TabIndex = 1;
            //
            // lblVacio
            //
            this.lblVacio.AutoSize = true;
            this.lblVacio.ForeColor = System.Drawing.Color.DimGray;
            this.lblVacio.Location = new System.Drawing.Point(20, 70);
            this.lblVacio.Name = "lblVacio";
            this.lblVacio.TabIndex = 2;
            this.lblVacio.Text = "No hay compañías. Añade la primera con los datos de abajo.";
            //
            // btnBorrar
            //
            this.btnBorrar.Location = new System.Drawing.Point(12, 240);
            this.btnBorrar.Name = "btnBorrar";
            this.btnBorrar.Size = new System.Drawing.Size(160, 30);
            this.btnBorrar.TabIndex = 3;
            this.btnBorrar.Text = "Borrar seleccionada";
            this.btnBorrar.UseVisualStyleBackColor = true;
            this.btnBorrar.Click += new System.EventHandler(this.btnBorrar_Click);
            //
            // lblNueva
            //
            this.lblNueva.AutoSize = true;
            this.lblNueva.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNueva.Location = new System.Drawing.Point(12, 286);
            this.lblNueva.Name = "lblNueva";
            this.lblNueva.TabIndex = 4;
            this.lblNueva.Text = "Nueva compañía:";
            //
            // lblNombre
            //
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(12, 313);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.TabIndex = 5;
            this.lblNombre.Text = "Nombre (sin espacios):";
            //
            // txtNombre
            //
            this.txtNombre.Location = new System.Drawing.Point(140, 310);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(200, 20);
            this.txtNombre.TabIndex = 6;
            //
            // lblTelefono
            //
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Location = new System.Drawing.Point(12, 339);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.TabIndex = 7;
            this.lblTelefono.Text = "Teléfono:";
            //
            // txtTelefono
            //
            this.txtTelefono.Location = new System.Drawing.Point(140, 336);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(200, 20);
            this.txtTelefono.TabIndex = 8;
            //
            // lblEmail
            //
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(12, 365);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.TabIndex = 9;
            this.lblEmail.Text = "Email:";
            //
            // txtEmail
            //
            this.txtEmail.Location = new System.Drawing.Point(140, 362);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(200, 20);
            this.txtEmail.TabIndex = 10;
            //
            // btnAñadir
            //
            this.btnAñadir.Location = new System.Drawing.Point(140, 392);
            this.btnAñadir.Name = "btnAñadir";
            this.btnAñadir.Size = new System.Drawing.Size(120, 30);
            this.btnAñadir.TabIndex = 11;
            this.btnAñadir.Text = "Añadir";
            this.btnAñadir.UseVisualStyleBackColor = true;
            this.btnAñadir.Click += new System.EventHandler(this.btnAñadir_Click);
            //
            // btnCerrar
            //
            this.btnCerrar.Location = new System.Drawing.Point(482, 392);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(90, 30);
            this.btnCerrar.TabIndex = 12;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            //
            // FormCompanias
            //
            this.AcceptButton = this.btnAñadir;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 434);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.btnAñadir);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtTelefono);
            this.Controls.Add(this.lblTelefono);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.lblNueva);
            this.Controls.Add(this.btnBorrar);
            this.Controls.Add(this.lblVacio);
            this.Controls.Add(this.dgvCompanias);
            this.Controls.Add(this.lblLista);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormCompanias";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Compañías aéreas";
            ((System.ComponentModel.ISupportInitialize)(this.dgvCompanias)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblLista;
        private System.Windows.Forms.DataGridView dgvCompanias;
        private System.Windows.Forms.Label lblVacio;
        private System.Windows.Forms.Button btnBorrar;
        private System.Windows.Forms.Label lblNueva;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Button btnAñadir;
        private System.Windows.Forms.Button btnCerrar;
    }
}
