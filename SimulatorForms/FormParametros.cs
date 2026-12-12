using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using FlightLib;

namespace SimulatorForms
{
    public partial class FormParametros : Form
    {
        // Atributos

        Simulacion simulacion; // a la que se le ponen la distancia de seguridad y el tiempo de ciclo

        // Constructores

        public FormParametros(Simulacion simulacion)
        // si ya habia parametros, los muestra para que se puedan cambiar
        {
            InitializeComponent();
            this.simulacion = simulacion;

            if (simulacion.TieneParametros())
            {
                txtDistancia.Text = simulacion.GetDistanciaSeguridad().ToString();
                txtCiclo.Text = simulacion.GetTiempoCiclo().ToString();
            }
            // La separacion vertical siempre tiene valor (por defecto 10 niveles)
            txtSeparacion.Text = simulacion.GetSeparacionVertical().ToString();
        }

        // Metodos

        private void btnAceptar_Click(object sender, EventArgs e)
        // guarda los parametros escritos en la simulacion y cierra el formulario
        {
            try
            {
                double distancia = Convert.ToDouble(txtDistancia.Text);
                double ciclo = Convert.ToDouble(txtCiclo.Text);
                int separacion = Convert.ToInt32(txtSeparacion.Text);

                // La regla de que valores son validos esta en Simulacion; aqui solo avisamos
                if (!simulacion.SetParametros(distancia, ciclo, separacion))
                {
                    MessageBox.Show("La distancia de seguridad, el tiempo de ciclo y la separación vertical tienen que ser mayores que 0.");
                }
                else
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("La distancia de seguridad y el tiempo de ciclo tienen que ser números (los decimales con punto, por ejemplo 0.5). " +
                    "La separación vertical tiene que ser un número entero (por ejemplo 10).");
            }
            catch (OverflowException)
            {
                MessageBox.Show("La separación vertical es demasiado grande.");
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        // cierra el formulario sin cambiar nada
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
