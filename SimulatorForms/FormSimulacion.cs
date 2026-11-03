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

            // Columnas de la tabla de velocidades: el identificador no se puede tocar, la velocidad si
            dgvVelocidades.ColumnCount = 2;
            dgvVelocidades.Columns[0].HeaderText = "Vuelo";
            dgvVelocidades.Columns[0].ReadOnly = true;
            dgvVelocidades.Columns[1].HeaderText = "Velocidad";

            // Una fila por vuelo: la fila 0 es el vuelo A y la fila 1 el vuelo B (como en FormDatos)
            dgvVelocidades.Rows.Add(simulacion.GetVueloA().GetId(), "");
            dgvVelocidades.Rows.Add(simulacion.GetVueloB().GetId(), "");
            ActualizarTablaVelocidades();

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

        private void ActualizarTablaVelocidades()
        // pone en la tabla la velocidad que tiene ahora cada vuelo.
        // No se llama en cada tick del timer, si no borraria lo que el usuario esta escribiendo
        {
            dgvVelocidades.Rows[0].Cells[1].Value = simulacion.GetVueloA().GetVelocidad().ToString("F2");
            dgvVelocidades.Rows[1].Cells[1].Value = simulacion.GetVueloB().GetVelocidad().ToString("F2");
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        // empieza la simulacion automatica (lo hace IniciarSimulacion, que tambien usa btnAplicar)
        {
            IniciarSimulacion();
        }

        private void IniciarSimulacion()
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
                        // La velocidad de B ha cambiado, asi que la tabla tambien
                        ActualizarTablaVelocidades();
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

        private void btnAplicar_Click(object sender, EventArgs e)
        // cambia las velocidades por las de la tabla, vuelve a empezar desde el principio
        // y, cuando el usuario cierra el mensaje, arranca la simulacion otra vez
        {
            timerSimulacion.Stop();

            // Si el usuario esta escribiendo en una celda, guardamos lo que ha escrito
            dgvVelocidades.EndEdit();

            try
            {
                double nuevaA = LeerVelocidadTabla(0, simulacion.GetVueloA());
                double nuevaB = LeerVelocidadTabla(1, simulacion.GetVueloB());
                AplicarVelocidades(nuevaA, nuevaB);
            }
            catch (FormatException)
            {
                MessageBox.Show("Revisa las velocidades: tienen que ser numeros.");
                ActualizarTablaVelocidades();
            }
        }

        private double LeerVelocidadTabla(int fila, FlightPlan vuelo)
        // lee la velocidad de una fila de la tabla. Si el usuario no la ha tocado, devolvemos
        // la velocidad exacta del vuelo (en la tabla sale redondeada a 2 decimales)
        {
            string texto = Convert.ToString(dgvVelocidades.Rows[fila].Cells[1].Value);

            if (texto == vuelo.GetVelocidad().ToString("F2"))
            {
                return vuelo.GetVelocidad();
            }
            else
            {
                return Convert.ToDouble(texto);
            }
        }

        private void AplicarVelocidades(double nuevaA, double nuevaB)
        // cambia las velocidades, vuelve a empezar desde el principio, avisa al usuario
        // y, cuando cierra el mensaje, arranca la simulacion igual que el boton Iniciar.
        // Lo usan la tabla (btnAplicar) y el clic en un avion
        {
            FlightPlan vueloA = simulacion.GetVueloA();
            FlightPlan vueloB = simulacion.GetVueloB();
            double antesA = vueloA.GetVelocidad();
            double antesB = vueloB.GetVelocidad();

            // La regla de que velocidades son validas esta en Simulacion; aqui solo avisamos
            if (!simulacion.CambiarVelocidades(nuevaA, nuevaB))
            {
                MessageBox.Show("Las velocidades tienen que ser mayores que 0.");
                ActualizarTablaVelocidades();
            }
            else
            {
                // CambiarVelocidades ya ha devuelto los vuelos al principio
                ActualizarTablaVelocidades();
                ActualizarPantalla();
                btnPaso.Enabled = true;
                btnIniciar.Enabled = true;

                MessageBox.Show("Velocidades cambiadas. La simulacion vuelve a empezar desde el principio.\n" +
                    vueloA.GetId() + ": " + antesA.ToString("F2") + " -> " + nuevaA.ToString("F2") + "\n" +
                    vueloB.GetId() + ": " + antesB.ToString("F2") + " -> " + nuevaB.ToString("F2"),
                    "Velocidades cambiadas");

                // Al pulsar Aceptar seguimos igual que con el boton Iniciar
                IniciarSimulacion();
            }
        }

        private void pnlMapa_MouseClick(object sender, MouseEventArgs e)
        // si se clica en un avion, abre sus datos y deja cambiar su velocidad.
        // Si los dos aviones estan en el punto clicado, primero uno y despues el otro
        {
            // El avion se dibuja con radio 5; dejamos 8 para que sea facil acertar
            List<FlightPlan> vuelos = simulacion.VuelosEnPunto(e.X, e.Y, 8);

            if (vuelos.Count > 0)
            {
                // Paramos mientras se miran los datos, para que no se queden atrasados
                bool estabaEnMarcha = timerSimulacion.Enabled;
                timerSimulacion.Stop();

                FlightPlan vueloA = simulacion.GetVueloA();
                FlightPlan vueloB = simulacion.GetVueloB();
                double nuevaA = vueloA.GetVelocidad();
                double nuevaB = vueloB.GetVelocidad();

                // Primero recogemos lo que escriba en cada ventana y al final lo aplicamos una sola vez
                foreach (FlightPlan vuelo in vuelos)
                {
                    FlightPlan otro;
                    if (vuelo == vueloA)
                    {
                        otro = vueloB;
                    }
                    else
                    {
                        otro = vueloA;
                    }

                    FormInfoVuelo formInfo = new FormInfoVuelo(vuelo, otro);
                    if (formInfo.ShowDialog() == DialogResult.OK)
                    {
                        if (vuelo == vueloA)
                        {
                            nuevaA = formInfo.GetVelocidad();
                        }
                        else
                        {
                            nuevaB = formInfo.GetVelocidad();
                        }
                    }
                }

                if (nuevaA != vueloA.GetVelocidad() || nuevaB != vueloB.GetVelocidad())
                {
                    AplicarVelocidades(nuevaA, nuevaB);
                }
                else if (estabaEnMarcha)
                {
                    // Solo ha mirado los datos: seguimos donde estabamos
                    timerSimulacion.Start();
                }
            }
        }
    }
}
