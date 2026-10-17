using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FlightLib;

namespace SimulatorForms
{
    public partial class FormVuelos : Form
    {
        // Atributos

        Simulacion simulacion; // los dos vuelos, la distancia de seguridad y el tiempo de ciclo

        // Constructores

        public FormVuelos()
        {
            InitializeComponent();
        }

        // Metodos

        public Simulacion GetSimulacion()
        // getter del atributo simulacion
        { return simulacion; }

        private void btnAceptar_Click(object sender, EventArgs e)
        // hacemos la simulacion con los datos escritos y cierra el formulario
        {
            try
            {
                // Convertimos a numero la velocidad y las posiciones de los dos vuelos
                double velocidadA = Convert.ToDouble(txtVelocidadA.Text);
                double iniXA = Convert.ToDouble(txtIniXA.Text);
                double iniYA = Convert.ToDouble(txtIniYA.Text);
                double finXA = Convert.ToDouble(txtFinXA.Text);
                double finYA = Convert.ToDouble(txtFinYA.Text);

                double velocidadB = Convert.ToDouble(txtVelocidadB.Text);
                double iniXB = Convert.ToDouble(txtIniXB.Text);
                double iniYB = Convert.ToDouble(txtIniYB.Text);
                double finXB = Convert.ToDouble(txtFinXB.Text);
                double finYB = Convert.ToDouble(txtFinYB.Text);

                double distancia = Convert.ToDouble(txtDistancia.Text);
                double ciclo = Convert.ToDouble(txtCiclo.Text);

                if (velocidadA <= 0 || velocidadB <= 0)
                {
                    MessageBox.Show("La velocidad de los vuelos tiene que ser mayor que 0.");
                }
                else if (distancia <= 0 || ciclo <= 0)
                {
                    // con un ciclo de 0 los vuelos no avanzarian nunca y la simulacion no acabaria
                    MessageBox.Show("La distancia de seguridad y el tiempo de ciclo tienen que ser mayores que 0.");
                }
                else
                {
                    FlightPlan vueloA = new FlightPlan(txtIdA.Text, txtEmpresaA.Text, iniXA, iniYA, finXA, finYA, velocidadA);
                    FlightPlan vueloB = new FlightPlan(txtIdB.Text, txtEmpresaB.Text, iniXB, iniYB, finXB, finYB, velocidadB);
                    simulacion = new Simulacion(vueloA, vueloB, distancia, ciclo);

                    // Avisamos a quien abrio el formulario de que los datos son correctos
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Revisa los datos: la velocidad, las posiciones, la distancia y el ciclo tienen que ser numeros.");
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        // cierra el formulario sin crear los vuelos
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
