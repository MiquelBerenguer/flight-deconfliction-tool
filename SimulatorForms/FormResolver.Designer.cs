namespace SimulatorForms
{
    partial class FormResolver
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
            this.lblModo = new System.Windows.Forms.Label();
            this.rbVelocidad = new System.Windows.Forms.RadioButton();
            this.rbNivel = new System.Windows.Forms.RadioButton();
            this.txtPropuesta = new System.Windows.Forms.TextBox();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblModo
            //
            this.lblModo.AutoSize = true;
            this.lblModo.Location = new System.Drawing.Point(12, 12);
            this.lblModo.Name = "lblModo";
            this.lblModo.Size = new System.Drawing.Size(120, 13);
            this.lblModo.TabIndex = 0;
            this.lblModo.Text = "Resolver el conflicto:";
            //
            // rbVelocidad
            //
            this.rbVelocidad.AutoSize = true;
            this.rbVelocidad.Checked = true;
            this.rbVelocidad.Location = new System.Drawing.Point(15, 32);
            this.rbVelocidad.Name = "rbVelocidad";
            this.rbVelocidad.Size = new System.Drawing.Size(101, 17);
            this.rbVelocidad.TabIndex = 1;
            this.rbVelocidad.TabStop = true;
            this.rbVelocidad.Text = "Por velocidad";
            this.rbVelocidad.UseVisualStyleBackColor = true;
            this.rbVelocidad.CheckedChanged += new System.EventHandler(this.rbModo_CheckedChanged);
            //
            // rbNivel
            //
            this.rbNivel.AutoSize = true;
            this.rbNivel.Location = new System.Drawing.Point(150, 32);
            this.rbNivel.Name = "rbNivel";
            this.rbNivel.Size = new System.Drawing.Size(74, 17);
            this.rbNivel.TabIndex = 2;
            this.rbNivel.Text = "Por nivel";
            this.rbNivel.UseVisualStyleBackColor = true;
            this.rbNivel.CheckedChanged += new System.EventHandler(this.rbModo_CheckedChanged);
            //
            // txtPropuesta
            //
            this.txtPropuesta.Location = new System.Drawing.Point(12, 60);
            this.txtPropuesta.Multiline = true;
            this.txtPropuesta.Name = "txtPropuesta";
            this.txtPropuesta.ReadOnly = true;
            this.txtPropuesta.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtPropuesta.Size = new System.Drawing.Size(360, 200);
            this.txtPropuesta.TabIndex = 3;
            //
            // btnAceptar
            //
            this.btnAceptar.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnAceptar.Location = new System.Drawing.Point(197, 275);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(85, 30);
            this.btnAceptar.TabIndex = 4;
            this.btnAceptar.Text = "Aceptar";
            this.btnAceptar.UseVisualStyleBackColor = true;
            //
            // btnCancelar
            //
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.Location = new System.Drawing.Point(287, 275);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(85, 30);
            this.btnCancelar.TabIndex = 5;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            //
            // FormResolver
            //
            this.AcceptButton = this.btnAceptar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancelar;
            this.ClientSize = new System.Drawing.Size(384, 317);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.txtPropuesta);
            this.Controls.Add(this.rbNivel);
            this.Controls.Add(this.rbVelocidad);
            this.Controls.Add(this.lblModo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormResolver";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Resolver conflicto";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblModo;
        private System.Windows.Forms.RadioButton rbVelocidad;
        private System.Windows.Forms.RadioButton rbNivel;
        private System.Windows.Forms.TextBox txtPropuesta;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Button btnCancelar;
    }
}
