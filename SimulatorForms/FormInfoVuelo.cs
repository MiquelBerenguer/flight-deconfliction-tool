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
    public partial class FormInfoVuelo : Form
    {
        // Atributos

        double velocidadOriginal; // la velocidad que tenia el vuelo al abrir el formulario
        string textoOriginal; // como se ha escrito esa velocidad en la caja de texto
        double velocidad; // la velocidad que ha escrito el usuario

        // Constructores

        public FormInfoVuelo(FlightPlan vuelo, FlightPlan otro)
        // muestra los datos del vuelo clicado y su distancia con el otro, y deja cambiar su velocidad
        {
            InitializeComponent();

            double distancia = vuelo.GetCurrentPosition().Distancia(otro.GetCurrentPosition());
            lblInfo.Text = "Identificador: " + vuelo.GetId() + "\n" +
                "Compañia: " + vuelo.GetEmpresa() + "\n" +
                "Posicion actual: (" + vuelo.GetCurrentPosition().GetX().ToString("F2") + ", " +
                    vuelo.GetCurrentPosition().GetY().ToString("F2") + ")\n" +
                "Destino: (" + vuelo.GetFinalPosition().GetX().ToString("F2") + ", " +
                    vuelo.GetFinalPosition().GetY().ToString("F2") + ")\n" +
                "Distancia con " + otro.GetId() + ": " + distancia.ToString("F2");

            velocidadOriginal = vuelo.GetVelocidad();
            textoOriginal = velocidadOriginal.ToString("F2");
            velocidad = velocidadOriginal;
            txtVelocidad.Text = textoOriginal;
        }

        // Metodos

        public double GetVelocidad()
        // getter del atributo velocidad
        { return velocidad; }

        private void btnAceptar_Click(object sender, EventArgs e)
        // guarda la velocidad escrita y cierra el formulario
        {
            try
            {
                if (txtVelocidad.Text == textoOriginal)
                {
                    // No la ha tocado: nos quedamos con la velocidad exacta, sin el redondeo a 2 decimales
                    velocidad = velocidadOriginal;
                }
                else
                {
                    // Que sea mayor que 0 lo comprueba Simulacion al cambiarla
                    velocidad = Convert.ToDouble(txtVelocidad.Text);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (FormatException)
            {
                MessageBox.Show("La velocidad tiene que ser un numero.");
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        // cierra el formulario sin cambiar la velocidad
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
