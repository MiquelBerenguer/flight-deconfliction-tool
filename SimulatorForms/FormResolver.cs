using System;
using System.Windows.Forms;
using FlightLib;

namespace SimulatorForms
{
    public partial class FormResolver : Form
    {
        // Atributos

        Simulacion simulacion; // la simulacion de la que se propone; no se cambia hasta pulsar Aceptar
        double[] velocidades; // propuesta por velocidad, o null si no hay
        int[] niveles; // propuesta por nivel, o null si no hay

        // Constructores

        public FormResolver(Simulacion simulacion)
        // muestra la propuesta por velocidad (el modo que aparece al abrir)
        {
            InitializeComponent();
            this.simulacion = simulacion;
            ActualizarPropuesta();
        }

        // Metodos

        public bool PorNivel()
        // indica si el usuario ha elegido resolver por nivel
        { return rbNivel.Checked; }

        public double[] GetVelocidades()
        // getter de la propuesta de velocidades (null si no hay)
        { return velocidades; }

        public int[] GetNiveles()
        // getter de la propuesta de niveles (null si no hay)
        { return niveles; }

        private void rbModo_CheckedChanged(object sender, EventArgs e)
        // al cambiar de modo se calcula la propuesta de ese modo
        { ActualizarPropuesta(); }

        private void ActualizarPropuesta()
        // calcula la propuesta del modo elegido y la escribe en el cuadro.
        // Si no hay solucion lo dice y no deja aceptar
        {
            velocidades = null;
            niveles = null;
            if (rbNivel.Checked)
            {
                niveles = simulacion.RecomendarNiveles();
                txtPropuesta.Text = niveles == null ? "" : TextoNiveles(niveles);
            }
            else
            {
                velocidades = simulacion.RecomendarVelocidades();
                txtPropuesta.Text = velocidades == null ? "" : TextoVelocidades(velocidades);
            }

            if (velocidades == null && niveles == null)
            {
                txtPropuesta.Text = "No se ha encontrado ningún cambio que evite el conflicto." + Environment.NewLine +
                    "Nada cambia. Puedes cambiar los datos a mano en la tabla.";
            }
            btnAceptar.Enabled = velocidades != null || niveles != null;
        }

        private string TextoVelocidades(double[] nuevas)
        // devuelve una linea "vuelo: antes -> despues" por cada vuelo cuya velocidad cambia
        {
            FlightPlanList vuelos = simulacion.GetVuelos();
            string texto = "";
            int i = 0;
            while (i < nuevas.Length)
            {
                FlightPlan vuelo = vuelos.GetFlightPlan(i);
                if (vuelo.GetVelocidad() != nuevas[i])
                {
                    texto = texto + vuelo.GetId() + ": " + vuelo.GetVelocidad().ToString("F2") + " -> " +
                        nuevas[i].ToString("F2") + Environment.NewLine;
                }
                i++;
            }
            return texto;
        }

        private string TextoNiveles(int[] nuevos)
        // devuelve una linea "vuelo: FLantes -> FLdespues" por cada vuelo cuyo nivel cambia
        {
            FlightPlanList vuelos = simulacion.GetVuelos();
            string texto = "";
            int i = 0;
            while (i < nuevos.Length)
            {
                FlightPlan vuelo = vuelos.GetFlightPlan(i);
                if (vuelo.GetNivel() != nuevos[i])
                {
                    texto = texto + vuelo.GetId() + ": FL" + vuelo.GetNivel() + " -> FL" + nuevos[i] + Environment.NewLine;
                }
                i++;
            }
            return texto;
        }
    }
}
