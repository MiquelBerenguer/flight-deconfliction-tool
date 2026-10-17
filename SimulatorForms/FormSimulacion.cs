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
    public partial class FormSimulacion : Form
    {
        // Atributos

        Simulacion simulacion; // la simulacion que se muestra en el formulario

        // Constructores

        public FormSimulacion(Simulacion simulacion)
        {
            InitializeComponent();
            this.simulacion = simulacion;

            // Por si se abre con la simulacion ya empezada o los vuelos ya en conflicto
            ActualizarPantalla();
        }

        // Metodos

        private void pnlMapa_Paint(object sender, PaintEventArgs e)
        // dibuja los dos vuelos cada vez que el panel se tiene que repintar
        {
            if (simulacion.HayConflictoActual())
            {
                // Si estan mas cerca que la distancia de seguridad, los dos en rojo
                DibujarVuelo(e.Graphics, simulacion.GetVueloA(), Pens.Red, Brushes.Red);
                DibujarVuelo(e.Graphics, simulacion.GetVueloB(), Pens.Red, Brushes.Red);
            }
            else
            {
                DibujarVuelo(e.Graphics, simulacion.GetVueloA(), Pens.Blue, Brushes.Blue);
                DibujarVuelo(e.Graphics, simulacion.GetVueloB(), Pens.Green, Brushes.Green);
            }
        }

        private void DibujarVuelo(Graphics g, FlightPlan vuelo, Pen lapiz, Brush relleno)
        // dibuja la ruta, el avion y el circulo de seguridad de un vuelo
        {
            // Ruta: linea desde la posicion inicial hasta la final
            g.DrawLine(lapiz,
                (float)vuelo.GetPosicionInicial().GetX(), (float)vuelo.GetPosicionInicial().GetY(),
                (float)vuelo.GetFinalPosition().GetX(), (float)vuelo.GetFinalPosition().GetY());

            float x = (float)vuelo.GetCurrentPosition().GetX();
            float y = (float)vuelo.GetCurrentPosition().GetY();

            // Avion: un punto de 10x10 centrado en la posicion actual
            g.FillEllipse(relleno, x - 5, y - 5, 10, 10);
            g.DrawString(vuelo.GetId(), this.Font, relleno, x + 6, y - 6);

            // Circulo de seguridad de radio la mitad de la distancia de seguridad:
            // si los circulos de los dos vuelos se tocan, estan en conflicto
            float radio = (float)simulacion.GetDistanciaSeguridad() / 2;
            g.DrawEllipse(lapiz, x - radio, y - radio, 2 * radio, 2 * radio);
        }

        private void ActualizarPantalla()
        // vuelve a dibujar el panel, muestra el tiempo transcurrido y avisa si hay conflicto
        {
            // Invalidate pide a Windows Forms que vuelva a dibujar el panel
            // (lo sugirió Claude; sin esto el mapa no se actualiza al mover)
            pnlMapa.Invalidate();
            lblTiempo.Text = "Tiempo: " + simulacion.GetTiempoTranscurrido() + " min";

            // El aviso solo se ve mientras los vuelos estan en conflicto
            lblConflicto.Visible = simulacion.HayConflictoActual();
        }

        private void AvanzarCiclo()
        // avanza la simulacion un ciclo; lo usan el boton Paso y el timer
        {
            simulacion.Paso();
            ActualizarPantalla();

            if (simulacion.HaTerminado())
            {
                // Paramos el timer antes del mensaje, si no seguiria haciendo ticks
                timerSimulacion.Stop();
                btnPaso.Enabled = false;
                btnIniciar.Enabled = false;
                MessageBox.Show("Los dos vuelos han llegado a su destino.");
            }
        }

        private void btnPaso_Click(object sender, EventArgs e)
        // avanza la simulacion un ciclo a mano
        {
            AvanzarCiclo();
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        // antes de empezar mira si habra conflicto y ofrece resolverlo; despues empieza la simulacion automatica
        {
            if (simulacion.AnticipaConflicto())
            {
                FlightPlan vueloB = simulacion.GetVueloB();
                DialogResult respuesta = MessageBox.Show("Los vuelos van a entrar en conflicto. ¿Quieres resolverlo cambiando la velocidad del vuelo " + vueloB.GetId() + "?",
                    "Conflicto", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (respuesta == DialogResult.Yes)
                {
                    double velocidadAntes = vueloB.GetVelocidad();

                    if (simulacion.ResolverConflicto())
                    {
                        MessageBox.Show("La velocidad del vuelo " + vueloB.GetId() + " ha pasado de " + velocidadAntes.ToString("F2") +
                            " a " + vueloB.GetVelocidad().ToString("F2") + ".");
                    }
                    else
                    {
                        MessageBox.Show("No se ha encontrado una velocidad que evite el conflicto. Se simula sin cambios.");
                    }
                }
            }

            timerSimulacion.Start();
        }

        private void btnDetener_Click(object sender, EventArgs e)
        // para la simulacion automatica
        {
            timerSimulacion.Stop();
        }

        private void timerSimulacion_Tick(object sender, EventArgs e)
        // cada vez que salta el timer, la simulacion avanza un ciclo
        {
            AvanzarCiclo();
        }

        private void btnPrediccion_Click(object sender, EventArgs e)
        // dice si, siguiendo como van ahora, los vuelos entraran en conflicto
        {
            if (simulacion.AnticipaConflicto())
            {
                MessageBox.Show("Los vuelos van a entrar en conflicto: en algun momento estaran mas cerca que la distancia de seguridad.",
                    "Prediccion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Los vuelos no van a entrar en conflicto.",
                    "Prediccion", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDatos_Click(object sender, EventArgs e)
        // abre la tabla con los datos de los dos vuelos
        {
            // Paramos la simulacion para que los datos de la tabla no se queden atrasados
            timerSimulacion.Stop();

            FormDatos formDatos = new FormDatos(simulacion);
            formDatos.ShowDialog();
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        // para la simulacion y vuelve a poner los vuelos en su posicion inicial
        {
            timerSimulacion.Stop();
            simulacion.Reiniciar();
            ActualizarPantalla();
            btnPaso.Enabled = true;
            btnIniciar.Enabled = true;
        }
    }
}
