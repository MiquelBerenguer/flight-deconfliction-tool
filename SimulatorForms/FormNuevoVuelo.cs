using System;
using System.Drawing;
using System.Windows.Forms;
using FlightLib;

namespace SimulatorForms
{
    public partial class FormNuevoVuelo : Form
    {
        // Atributos

        FlightPlanList vuelos; // lista a la que se añade el vuelo
        FlightPlan nuevo; // el vuelo añadido (null hasta que se añade)

        // Constructores

        public FormNuevoVuelo(FlightPlanList vuelos, CompaniaList companias)
        // prepara el formulario para añadir un vuelo a la lista; el desplegable ofrece las compañias de la base de datos
        {
            InitializeComponent();
            this.vuelos = vuelos;
            this.nuevo = null;
            int i = 0;
            while (i < companias.Numero())
            {
                cmbCompania.Items.Add(companias.GetCompania(i).GetNombre());
                i++;
            }
        }

        // Metodos

        public FlightPlan GetVuelo()
        // devuelve el vuelo añadido, o null si no se ha añadido ninguno
        {
            return nuevo;
        }

        private bool LeerNumero(TextBox caja, Label error, out double valor)
        // lee un numero de la caja; si no lo es, escribe el error debajo y devuelve false
        {
            valor = 0;
            try
            {
                valor = Convert.ToDouble(caja.Text.Trim());
                return true;
            }
            catch (FormatException)
            {
                error.Text = "Escribe un número (decimales con punto).";
            }
            catch (OverflowException)
            {
                error.Text = "El número es demasiado grande.";
            }
            return false;
        }

        private bool LeerNivel(out int nivel)
        // lee el nivel como numero entero; si no lo es, escribe el error debajo y devuelve false
        {
            nivel = 0;
            try
            {
                nivel = Convert.ToInt32(txtNivel.Text.Trim());
                return true;
            }
            catch (FormatException)
            {
                lblErrorNivel.Text = "Escribe un número entero, por ejemplo 320.";
            }
            catch (OverflowException)
            {
                lblErrorNivel.Text = "El número es demasiado grande.";
            }
            return false;
        }

        private void BorrarErrores()
        // deja en blanco todos los mensajes de error
        {
            lblErrorId.Text = "";
            lblErrorCompania.Text = "";
            lblErrorX0.Text = "";
            lblErrorY0.Text = "";
            lblErrorX1.Text = "";
            lblErrorY1.Text = "";
            lblErrorVelocidad.Text = "";
            lblErrorNivel.Text = "";
            lblErrorGeneral.Text = "";
        }

        private void btnAñadir_Click(object sender, EventArgs e)
        // comprueba los datos con las mismas reglas que el fichero, avisa debajo de cada caja de lo que este mal
        // y, si todo es correcto, añade el vuelo y cierra el formulario
        {
            BorrarErrores();
            double x0;
            double y0;
            double x1;
            double y1;
            double velocidad;
            int nivel;
            bool numerosCorrectos = LeerNumero(txtX0, lblErrorX0, out x0);
            numerosCorrectos = LeerNumero(txtY0, lblErrorY0, out y0) && numerosCorrectos;
            numerosCorrectos = LeerNumero(txtX1, lblErrorX1, out x1) && numerosCorrectos;
            numerosCorrectos = LeerNumero(txtY1, lblErrorY1, out y1) && numerosCorrectos;
            numerosCorrectos = LeerNumero(txtVelocidad, lblErrorVelocidad, out velocidad) && numerosCorrectos;
            numerosCorrectos = LeerNivel(out nivel) && numerosCorrectos;
            if (!numerosCorrectos)
            {
                return;
            }

            FlightPlan vuelo = new FlightPlan(txtId.Text.Trim(), cmbCompania.Text.Trim(), x0, y0, x1, y1, velocidad, nivel);
            int error = vuelo.Validar();
            if (error == 1)
            {
                lblErrorId.Text = "Escribe un identificador sin espacios.";
            }
            else if (error == 2)
            {
                lblErrorCompania.Text = "Escribe la compañía sin espacios.";
            }
            else if (error == 3)
            {
                lblErrorVelocidad.Text = "Tiene que ser mayor que 0.";
            }
            else if (error == 4)
            {
                lblErrorNivel.Text = "Tiene que ser 0 o mayor.";
            }
            else if (error == 5)
            {
                lblErrorGeneral.Text = "El origen y el destino no pueden ser el mismo punto.";
            }
            else if (vuelos.Añadir(vuelo) != 0)
            {
                lblErrorId.Text = "Ya hay un vuelo con este identificador.";
            }
            else
            {
                nuevo = vuelo;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
