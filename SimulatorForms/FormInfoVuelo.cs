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
    public partial class FormInfoVuelo : Form
    {
        // Atributos

        double velocidadOriginal; // la velocidad que tenia el vuelo al abrir el formulario
        string textoOriginal; // como se ha escrito esa velocidad en la caja de texto
        double velocidad; // la velocidad que ha escrito el usuario
        int nivelOriginal; // el nivel que tenia el vuelo al abrir el formulario
        string textoNivelOriginal; // como se ha escrito ese nivel en la caja de texto
        int nivel; // el nivel que ha escrito el usuario

        // Constructores

        public FormInfoVuelo(FlightPlan vuelo, Compania compania)
        // muestra los datos del vuelo clicado y los de contacto de su compañia (null si no esta
        // en la base de datos), y deja cambiar su velocidad y su nivel
        {
            InitializeComponent();

            string estado = "En vuelo";
            if (vuelo.HaLlegado())
            {
                estado = "Ha llegado a su destino";
            }

            lblInfo.Text = "Vuelo: " + vuelo.GetId() + "\n" +
                "Compañía: " + vuelo.GetEmpresa() + "\n" +
                "Posición actual: (" + vuelo.GetCurrentPosition().GetX().ToString("F2") + ", " +
                    vuelo.GetCurrentPosition().GetY().ToString("F2") + ")\n" +
                "Destino: (" + vuelo.GetFinalPosition().GetX().ToString("F2") + ", " +
                    vuelo.GetFinalPosition().GetY().ToString("F2") + ")\n" +
                "Estado: " + estado + "\n" +
                TextoContacto(compania);
            this.Text = "Vuelo " + vuelo.GetId();

            velocidadOriginal = vuelo.GetVelocidad();
            textoOriginal = velocidadOriginal.ToString("F2");
            velocidad = velocidadOriginal;
            txtVelocidad.Text = textoOriginal;

            nivelOriginal = vuelo.GetNivel();
            textoNivelOriginal = nivelOriginal.ToString();
            nivel = nivelOriginal;
            txtNivel.Text = textoNivelOriginal;
        }

        // Metodos

        private string TextoContacto(Compania compania)
        // devuelve las lineas de telefono y email de la compañia, o un aviso si no esta registrada
        {
            if (compania == null)
            {
                return "Teléfono: (compañía no registrada)\nEmail: (compañía no registrada)";
            }
            return "Teléfono: " + compania.GetTelefono() + "\nEmail: " + compania.GetEmail();
        }

        public double GetVelocidad()
        // getter del atributo velocidad
        { return velocidad; }

        public int GetNivel()
        // getter del atributo nivel
        { return nivel; }

        private void btnAceptar_Click(object sender, EventArgs e)
        // guarda la velocidad y el nivel escritos y cierra el formulario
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
            }
            catch (FormatException)
            {
                MessageBox.Show("La velocidad tiene que ser un número (los decimales con punto, por ejemplo 250.5).");
                return;
            }

            try
            {
                if (txtNivel.Text == textoNivelOriginal)
                {
                    nivel = nivelOriginal;
                }
                else
                {
                    nivel = Convert.ToInt32(txtNivel.Text);
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("El nivel tiene que ser un número entero (por ejemplo 300).");
                return;
            }
            catch (OverflowException)
            {
                MessageBox.Show("El nivel es demasiado grande.");
                return;
            }

            // Un nivel negativo no tiene sentido: lo avisamos aqui para que el usuario lo corrija
            if (nivel < 0)
            {
                MessageBox.Show("El nivel tiene que ser 0 o mayor.");
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        // cierra el formulario sin cambiar la velocidad
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
