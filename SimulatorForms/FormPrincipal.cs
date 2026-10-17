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
    public partial class FormPrincipal : Form
    {
        // Atributos

        Simulacion simulacion; // vuelos y datos de la simulacion introducidos por el usuario

        // Constructores

        public FormPrincipal()
        {
            InitializeComponent();
        }

        // Metodos

        private void introducirVuelosToolStripMenuItem_Click(object sender, EventArgs e)
        // abre el formulario para introducir los vuelos y los datos de la simulacion y se los guarda
        {
            FormVuelos formVuelos = new FormVuelos();

            // ShowDialog espera a que el usuario cierre el formulario
            if (formVuelos.ShowDialog() == DialogResult.OK)
            {
                simulacion = formVuelos.GetSimulacion();
                MessageBox.Show("Datos guardados: vuelos " + simulacion.GetVueloA().GetId() + " y " + simulacion.GetVueloB().GetId());
            }
        }

        private void simularToolStripMenuItem_Click(object sender, EventArgs e)
        // abre el formulario de simulacion con los datos introducidos
        {
            if (simulacion == null)
            {
                MessageBox.Show("Primero tienes que introducir los vuelos.");
            }
            else
            {
                FormSimulacion formSimulacion = new FormSimulacion(simulacion);
                formSimulacion.ShowDialog();
            }
        }
    }
}
