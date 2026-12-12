using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Media;
using System.Text;
using System.Windows.Forms;
using FlightLib;

namespace SimulatorForms
{
    public partial class FormSimulacion : Form
    {
        // Atributos

        Simulacion simulacion; // la simulacion que se muestra en el formulario
        CompaniaList companias; // datos de contacto de las compañias, para los datos de cada vuelo
        bool[] enConflicto; // para cada vuelo, si esta en conflicto (se calcula una vez por paso)
        bool habiaConflicto; // si en el paso anterior ya habia conflicto (para pitar solo al empezar)
        bool conflictosComprobados; // si ya se ha anticipado el conflicto desde la posicion inicial

        // Para pasar de coordenadas del espacio aereo a pixeles del mapa
        double escala;
        double minX;
        double minY;
        int margen; // pixeles libres alrededor del mapa

        Brush[] colores; // un color para cada vuelo (se repiten si hay mas vuelos que colores)
        Pen[] lapices; // los mismos colores para las lineas

        // Constructores

        public FormSimulacion(Simulacion simulacion, CompaniaList companias)
        // prepara el mapa y la tabla de velocidades para los vuelos de la simulacion
        {
            InitializeComponent();
            this.simulacion = simulacion;
            this.companias = companias;
            this.habiaConflicto = false;
            this.conflictosComprobados = false;
            this.margen = 30;

            colores = new Brush[] { Brushes.Blue, Brushes.Green, Brushes.DarkOrange, Brushes.Purple,
                Brushes.Teal, Brushes.Brown, Brushes.DeepPink, Brushes.Olive };
            lapices = new Pen[] { Pens.Blue, Pens.Green, Pens.DarkOrange, Pens.Purple,
                Pens.Teal, Pens.Brown, Pens.DeepPink, Pens.Olive };

            CalcularEscala();

            // Tabla de velocidades: el vuelo, la compañia y el nivel no se pueden tocar, la velocidad si
            dgvVelocidades.ColumnCount = 4;
            dgvVelocidades.Columns[0].HeaderText = "Vuelo";
            dgvVelocidades.Columns[0].ReadOnly = true;
            dgvVelocidades.Columns[1].HeaderText = "Compañía";
            dgvVelocidades.Columns[1].ReadOnly = true;
            dgvVelocidades.Columns[2].HeaderText = "Velocidad";
            dgvVelocidades.Columns[3].HeaderText = "Nivel";
            dgvVelocidades.Columns[3].ReadOnly = true;

            // Una fila por vuelo, en el mismo orden que la lista
            FlightPlanList vuelos = simulacion.GetVuelos();
            int i = 0;
            while (i < vuelos.Numero())
            {
                dgvVelocidades.Rows.Add(vuelos.GetFlightPlan(i).GetId(), vuelos.GetFlightPlan(i).GetEmpresa(), "", "");
                i++;
            }
            ActualizarTablaVelocidades();
            ActualizarPantalla();
        }

        // Metodos

        private void CalcularEscala()
        // calcula la escala para que todas las rutas (y sus elipses) quepan en el mapa
        {
            FlightPlanList vuelos = simulacion.GetVuelos();
            minX = vuelos.GetFlightPlan(0).GetPosicionInicial().GetX();
            minY = vuelos.GetFlightPlan(0).GetPosicionInicial().GetY();
            double maxX = minX;
            double maxY = minY;

            int i = 0;
            while (i < vuelos.Numero())
            {
                Position inicio = vuelos.GetFlightPlan(i).GetPosicionInicial();
                Position fin = vuelos.GetFlightPlan(i).GetFinalPosition();
                minX = Math.Min(minX, Math.Min(inicio.GetX(), fin.GetX()));
                maxX = Math.Max(maxX, Math.Max(inicio.GetX(), fin.GetX()));
                minY = Math.Min(minY, Math.Min(inicio.GetY(), fin.GetY()));
                maxY = Math.Max(maxY, Math.Max(inicio.GetY(), fin.GetY()));
                i++;
            }

            // Dejamos sitio para la elipse de seguridad de los aviones del borde
            double radio = simulacion.GetDistanciaSeguridad() / 2;
            minX = minX - radio;
            minY = minY - radio;
            maxX = maxX + radio;
            maxY = maxY + radio;

            double escalaX = (pbMapa.ClientSize.Width - 2 * margen) / (maxX - minX);
            double escalaY = (pbMapa.ClientSize.Height - 2 * margen) / (maxY - minY);
            escala = Math.Min(escalaX, escalaY);
        }

        private float PantallaX(double x)
        // convierte una coordenada X del espacio aereo en la X del pixel del mapa
        {
            return (float)(margen + (x - minX) * escala);
        }

        private float PantallaY(double y)
        // convierte una coordenada Y del espacio aereo en la Y del pixel del mapa
        {
            return (float)(margen + (y - minY) * escala);
        }

        private void pbMapa_Paint(object sender, PaintEventArgs e)
        // dibuja todos los vuelos cada vez que el mapa se tiene que repintar
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            FlightPlanList vuelos = simulacion.GetVuelos();
            float radio = (float)(simulacion.GetDistanciaSeguridad() / 2 * escala);

            int i = 0;
            while (i < vuelos.Numero())
            {
                DibujarVuelo(e.Graphics, vuelos.GetFlightPlan(i), i, radio);
                i++;
            }
        }

        private void DibujarVuelo(Graphics g, FlightPlan vuelo, int i, float radio)
        // dibuja la ruta, el destino, el avion y la elipse de seguridad del vuelo i.
        // Si esta en conflicto se dibuja en rojo
        {
            Brush relleno = colores[i % colores.Length];
            Pen lapiz = lapices[i % lapices.Length];
            if (enConflicto[i])
            {
                relleno = Brushes.Red;
                lapiz = Pens.Red;
            }

            // Ruta completa: linea desde la posicion inicial hasta la final, y un cuadrado en el destino
            float xFin = PantallaX(vuelo.GetFinalPosition().GetX());
            float yFin = PantallaY(vuelo.GetFinalPosition().GetY());
            g.DrawLine(lapiz, PantallaX(vuelo.GetPosicionInicial().GetX()), PantallaY(vuelo.GetPosicionInicial().GetY()), xFin, yFin);
            g.FillRectangle(relleno, xFin - 3, yFin - 3, 6, 6);

            // Avion: un punto de 10x10 centrado en la posicion actual, con su identificador
            float x = PantallaX(vuelo.GetCurrentPosition().GetX());
            float y = PantallaY(vuelo.GetCurrentPosition().GetY());
            g.FillEllipse(relleno, x - 5, y - 5, 10, 10);
            g.DrawString(vuelo.GetId(), this.Font, relleno, x + 7, y - 7);

            // Elipse de seguridad de radio la mitad de la distancia de seguridad:
            // si las de dos vuelos se tocan, estan en conflicto
            g.DrawEllipse(lapiz, x - radio, y - radio, 2 * radio, 2 * radio);
        }

        private void ActualizarPantalla()
        // vuelve a dibujar el mapa, muestra el tiempo y la alarma si hay conflicto
        {
            enConflicto = simulacion.VuelosEnConflicto();

            // Texto de la alarma con los vuelos que estan en conflicto
            FlightPlanList vuelos = simulacion.GetVuelos();
            string vuelosEnConflicto = "";
            int i = 0;
            while (i < enConflicto.Length)
            {
                if (enConflicto[i])
                {
                    vuelosEnConflicto = vuelosEnConflicto + " " + vuelos.GetFlightPlan(i).GetId();
                }
                i++;
            }

            if (vuelosEnConflicto != "")
            {
                lblConflicto.Text = "¡ALARMA! Conflicto entre:" + vuelosEnConflicto;
                lblConflicto.Visible = true;
                if (!habiaConflicto)
                {
                    // Pitamos solo en el momento en que empieza el conflicto
                    SystemSounds.Exclamation.Play();
                }
                habiaConflicto = true;
            }
            else
            {
                lblConflicto.Visible = false;
                habiaConflicto = false;
            }

            lblTiempo.Text = "Tiempo: " + simulacion.GetTiempoTranscurrido().ToString("F1") + " min";

            bool terminado = simulacion.HaTerminado();
            btnPaso.Enabled = !terminado;
            btnIniciar.Enabled = !terminado;

            // Invalidate pide a Windows Forms que vuelva a dibujar el mapa
            pbMapa.Invalidate();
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
                MessageBox.Show("Todos los vuelos han llegado a su destino.");
            }
        }

        private double[] VelocidadesActuales()
        // devuelve la velocidad que tiene ahora cada vuelo, en el orden de la lista
        {
            FlightPlanList vuelos = simulacion.GetVuelos();
            double[] velocidades = new double[vuelos.Numero()];
            int i = 0;
            while (i < vuelos.Numero())
            {
                velocidades[i] = vuelos.GetFlightPlan(i).GetVelocidad();
                i++;
            }
            return velocidades;
        }

        private int[] NivelesActuales()
        // devuelve el nivel que tiene ahora cada vuelo, en el orden de la lista
        {
            FlightPlanList vuelos = simulacion.GetVuelos();
            int[] niveles = new int[vuelos.Numero()];
            int i = 0;
            while (i < vuelos.Numero())
            {
                niveles[i] = vuelos.GetFlightPlan(i).GetNivel();
                i++;
            }
            return niveles;
        }

        private string TextoNiveles(int[] antes, int[] despues)
        // devuelve una linea "vuelo: FLantes -> FLdespues" por cada vuelo cuyo nivel cambia (vacio si ninguno)
        {
            FlightPlanList vuelos = simulacion.GetVuelos();
            string texto = "";
            int i = 0;
            while (i < antes.Length)
            {
                if (antes[i] != despues[i])
                {
                    texto = texto + vuelos.GetFlightPlan(i).GetId() + ": FL" + antes[i] +
                        " -> FL" + despues[i] + "\n";
                }
                i++;
            }
            return texto;
        }

        private string TextoCambios(double[] antes, double[] despues)
        // devuelve una linea "vuelo: antes -> despues" por cada vuelo cuya velocidad cambia
        {
            FlightPlanList vuelos = simulacion.GetVuelos();
            string texto = "";
            int i = 0;
            while (i < antes.Length)
            {
                if (antes[i] != despues[i])
                {
                    texto = texto + vuelos.GetFlightPlan(i).GetId() + ": " + antes[i].ToString("F2") +
                        " -> " + despues[i].ToString("F2") + "\n";
                }
                i++;
            }
            if (texto == "")
            {
                texto = "No ha cambiado ninguna velocidad.\n";
            }
            return texto;
        }

        private void ComprobarConflictos()
        // anticipa si habra conflicto y, si la simulacion no ha empezado, propone
        // cambios de velocidad que el usuario puede aceptar o rechazar
        {
            conflictosComprobados = true;

            if (!simulacion.AnticipaConflicto())
            {
                MessageBox.Show("No se anticipa ningún conflicto.", "Conflictos", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (simulacion.GetTiempoTranscurrido() > 0)
            {
                // Los cambios de velocidad reinician la simulacion, asi que solo proponemos desde el principio
                MessageBox.Show("Se anticipa un conflicto. Pulsa Reiniciar y vuelve a comprobarlo para ver una propuesta de velocidades.",
                    "Conflictos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                double[] propuesta = simulacion.RecomendarVelocidades();
                if (propuesta == null)
                {
                    MessageBox.Show("Se anticipa un conflicto y no se ha encontrado ningún cambio de velocidades que lo evite " +
                        "(puede que dos vuelos empiecen demasiado cerca). Puedes cambiar las velocidades a mano en la tabla.",
                        "Conflictos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    DialogResult respuesta = MessageBox.Show("Se anticipa un conflicto entre los vuelos.\n\n" +
                        "Propuesta de velocidades para evitarlo:\n" + TextoCambios(VelocidadesActuales(), propuesta) +
                        "\n¿Aceptas los cambios?", "Conflicto anticipado", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (respuesta == DialogResult.Yes)
                    {
                        simulacion.CambiarVelocidades(propuesta);
                        ActualizarTablaVelocidades();
                        ActualizarPantalla();

                        DialogResult verInforme = MessageBox.Show("Velocidades cambiadas. Ya no se anticipa ningún conflicto.\n\n" +
                            "¿Quieres ver el informe de cambios para avisar a las compañías?", "Velocidades cambiadas",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (verInforme == DialogResult.Yes)
                        {
                            MostrarInforme();
                        }
                    }
                }
            }
        }

        private void FormSimulacion_Shown(object sender, EventArgs e)
        // al abrir el formulario, antes de empezar a simular, anticipa los conflictos
        {
            if (simulacion.GetTiempoTranscurrido() == 0)
            {
                ComprobarConflictos();
            }
        }

        private void IniciarSimulacion()
        // empieza la simulacion automatica; si no se ha hecho, antes anticipa los conflictos
        {
            if (!conflictosComprobados)
            {
                ComprobarConflictos();
            }
            if (!simulacion.HaTerminado())
            {
                timerSimulacion.Start();
            }
        }

        private void btnPaso_Click(object sender, EventArgs e)
        // avanza la simulacion un ciclo a mano
        {
            timerSimulacion.Stop();
            AvanzarCiclo();
        }

        private void btnDeshacer_Click(object sender, EventArgs e)
        // deshace el ultimo paso de la simulacion
        {
            timerSimulacion.Stop();
            if (!simulacion.Deshacer())
            {
                MessageBox.Show("No hay ningún paso que deshacer.");
            }
            else
            {
                ActualizarPantalla();
            }
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        // empieza la simulacion automatica
        {
            IniciarSimulacion();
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

        private void btnReiniciar_Click(object sender, EventArgs e)
        // para la simulacion y vuelve a poner los vuelos en su posicion inicial
        {
            timerSimulacion.Stop();
            simulacion.Reiniciar();
            conflictosComprobados = false;
            ActualizarPantalla();
        }

        private void btnComprobar_Click(object sender, EventArgs e)
        // anticipa los conflictos desde la posicion actual
        {
            timerSimulacion.Stop();
            ComprobarConflictos();
        }

        private void btnResolver_Click(object sender, EventArgs e)
        // deja elegir resolver por velocidad o por nivel y, si se acepta, aplica la propuesta desde el principio
        {
            timerSimulacion.Stop();

            if (!simulacion.AnticipaConflicto())
            {
                MessageBox.Show("No se anticipa ningún conflicto.", "Resolver", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (simulacion.GetTiempoTranscurrido() > 0)
            {
                MessageBox.Show("Pulsa Reiniciar y vuelve a resolverlo para ver una propuesta.", "Resolver",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            FormResolver formResolver = new FormResolver(simulacion);
            if (formResolver.ShowDialog() == DialogResult.OK)
            {
                // Lo que no se cambia en el modo elegido se queda como esta
                double[] nuevas = formResolver.GetVelocidades();
                if (nuevas == null)
                {
                    nuevas = VelocidadesActuales();
                }
                int[] nuevosNiveles = formResolver.GetNiveles();
                if (nuevosNiveles == null)
                {
                    nuevosNiveles = NivelesActuales();
                }

                simulacion.CambiarVelocidades(nuevas);
                int i = 0;
                while (i < nuevosNiveles.Length)
                {
                    simulacion.CambiarNivel(i, nuevosNiveles[i]);
                    i++;
                }

                ActualizarTablaVelocidades();
                conflictosComprobados = false;
                ActualizarPantalla();

                DialogResult verInforme = MessageBox.Show("Cambios aplicados. La simulación vuelve a empezar desde el principio.\n\n" +
                    "¿Quieres ver el informe de cambios para avisar a las compañías?", "Resolver", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (verInforme == DialogResult.Yes)
                {
                    MostrarInforme();
                }
            }
        }

        private void ActualizarTablaVelocidades()
        // pone en la tabla la velocidad y el nivel que tiene ahora cada vuelo.
        // No se llama en cada tick del timer, si no borraria lo que el usuario esta escribiendo
        {
            FlightPlanList vuelos = simulacion.GetVuelos();
            int i = 0;
            while (i < vuelos.Numero())
            {
                dgvVelocidades.Rows[i].Cells[2].Value = vuelos.GetFlightPlan(i).GetVelocidad().ToString("F2");
                dgvVelocidades.Rows[i].Cells[3].Value = "FL" + vuelos.GetFlightPlan(i).GetNivel();
                i++;
            }
        }

        private double LeerVelocidadTabla(int fila)
        // lee la velocidad de una fila de la tabla. Si el usuario no la ha tocado, devolvemos
        // la velocidad exacta del vuelo (en la tabla sale redondeada a 2 decimales)
        {
            FlightPlan vuelo = simulacion.GetVuelos().GetFlightPlan(fila);
            string texto = Convert.ToString(dgvVelocidades.Rows[fila].Cells[2].Value);

            if (texto == vuelo.GetVelocidad().ToString("F2"))
            {
                return vuelo.GetVelocidad();
            }
            else
            {
                return Convert.ToDouble(texto);
            }
        }

        private void btnAplicar_Click(object sender, EventArgs e)
        // cambia las velocidades por las de la tabla y vuelve a empezar desde el principio
        {
            timerSimulacion.Stop();

            // Si el usuario esta escribiendo en una celda, guardamos lo que ha escrito
            dgvVelocidades.EndEdit();

            try
            {
                double[] nuevas = new double[dgvVelocidades.Rows.Count];
                int i = 0;
                while (i < nuevas.Length)
                {
                    nuevas[i] = LeerVelocidadTabla(i);
                    i++;
                }
                AplicarCambios(nuevas, NivelesActuales());
            }
            catch (FormatException)
            {
                MessageBox.Show("Revisa las velocidades: tienen que ser números (los decimales con punto, por ejemplo 250.5).");
                ActualizarTablaVelocidades();
            }
        }

        private void AplicarCambios(double[] nuevas, int[] nuevosNiveles)
        // cambia las velocidades y los niveles, vuelve a empezar desde el principio, avisa al usuario
        // y, cuando cierra el mensaje, arranca la simulacion igual que el boton Iniciar.
        // Lo usan la tabla (btnAplicar) y el clic en un avion
        {
            double[] antes = VelocidadesActuales();
            int[] nivelesAntes = NivelesActuales();

            // La regla de que velocidades son validas esta en Simulacion; aqui solo avisamos
            if (!simulacion.CambiarVelocidades(nuevas))
            {
                MessageBox.Show("Las velocidades tienen que ser mayores que 0.");
                ActualizarTablaVelocidades();
            }
            else
            {
                // CambiarVelocidades ya ha devuelto los vuelos al principio.
                // Los niveles ya los ha validado FormInfoVuelo (0 o mayor)
                int i = 0;
                while (i < nuevosNiveles.Length)
                {
                    simulacion.CambiarNivel(i, nuevosNiveles[i]);
                    i++;
                }

                ActualizarTablaVelocidades();
                conflictosComprobados = false;
                ActualizarPantalla();

                MessageBox.Show("Cambios aplicados. La simulación vuelve a empezar desde el principio.\n\n" +
                    TextoCambios(antes, nuevas) + TextoNiveles(nivelesAntes, nuevosNiveles), "Cambios aplicados");

                // Al pulsar Aceptar seguimos igual que con el boton Iniciar
                IniciarSimulacion();
            }
        }

        private int IndiceDe(FlightPlan vuelo)
        // devuelve la posicion del vuelo en la lista de la simulacion
        {
            FlightPlanList vuelos = simulacion.GetVuelos();
            int i = 0;
            while (i < vuelos.Numero() && vuelos.GetFlightPlan(i) != vuelo)
            {
                i++;
            }
            return i;
        }

        private void pbMapa_MouseClick(object sender, MouseEventArgs e)
        // si se clica en un avion, abre sus datos y deja cambiar su velocidad.
        // Si hay varios aviones en el punto clicado, se abren uno detras de otro
        {
            // Pasamos el pixel clicado a coordenadas del espacio aereo.
            // El avion se dibuja con radio 5 pixeles; dejamos 8 para que sea facil acertar
            double x = minX + (e.X - margen) / escala;
            double y = minY + (e.Y - margen) / escala;
            List<FlightPlan> clicados = simulacion.VuelosEnPunto(x, y, 8 / escala);

            if (clicados.Count > 0)
            {
                // Paramos mientras se miran los datos, para que no se queden atrasados
                bool estabaEnMarcha = timerSimulacion.Enabled;
                timerSimulacion.Stop();

                // Primero recogemos lo que escriba en cada ventana y al final lo aplicamos una sola vez
                double[] nuevas = VelocidadesActuales();
                int[] nuevosNiveles = NivelesActuales();
                bool cambiada = false;
                foreach (FlightPlan vuelo in clicados)
                {
                    FormInfoVuelo formInfo = new FormInfoVuelo(vuelo, companias.BuscarCompania(vuelo.GetEmpresa()));
                    if (formInfo.ShowDialog() == DialogResult.OK)
                    {
                        int indice = IndiceDe(vuelo);
                        nuevas[indice] = formInfo.GetVelocidad();
                        nuevosNiveles[indice] = formInfo.GetNivel();
                        if (formInfo.GetVelocidad() != vuelo.GetVelocidad() || formInfo.GetNivel() != vuelo.GetNivel())
                        {
                            cambiada = true;
                        }
                    }
                }

                if (cambiada)
                {
                    AplicarCambios(nuevas, nuevosNiveles);
                }
                else if (estabaEnMarcha)
                {
                    // Solo ha mirado los datos: seguimos donde estabamos
                    timerSimulacion.Start();
                }
            }
        }

        private void btnLista_Click(object sender, EventArgs e)
        // abre la lista de vuelos (desde ahi se ven las distancias entre ellos)
        {
            // Paramos la simulacion para que los datos de la tabla no se queden atrasados
            timerSimulacion.Stop();
            FormDatos formDatos = new FormDatos(simulacion, companias);
            formDatos.ShowDialog();
        }

        private void MostrarInforme()
        // abre el informe de cambios de velocidad, desde donde se puede guardar en un fichero
        {
            FormCambios formCambios = new FormCambios(simulacion.GetVuelos(), companias);
            formCambios.ShowDialog();
        }

        private void btnInforme_Click(object sender, EventArgs e)
        // muestra los cambios de velocidad hechos, con los datos de contacto de cada compañia
        {
            timerSimulacion.Stop();
            MostrarInforme();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        // guarda los vuelos, con su posicion actual, en un fichero y ofrece salir de la aplicacion.
        // Cargando ese fichero mas tarde se sigue la simulacion desde aqui
        {
            timerSimulacion.Stop();

            SaveFileDialog dialogo = new SaveFileDialog();
            dialogo.Title = "Guardar los vuelos";
            dialogo.Filter = "Ficheros de texto (*.txt)|*.txt";
            dialogo.FileName = "simulacion_guardada.txt";

            if (dialogo.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    simulacion.GetVuelos().Guardar(dialogo.FileName);

                    DialogResult respuesta = MessageBox.Show("Vuelos guardados en " + Path.GetFileName(dialogo.FileName) + ".\n" +
                        "Para seguir más tarde, carga este fichero desde el menú Vuelos.\n\n¿Quieres salir de la aplicación?",
                        "Guardado", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (respuesta == DialogResult.Yes)
                    {
                        Application.Exit();
                    }
                }
                catch (IOException)
                {
                    MessageBox.Show("No se ha podido guardar el fichero.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (UnauthorizedAccessException)
                {
                    MessageBox.Show("No hay permiso para guardar en esa carpeta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void FormSimulacion_FormClosing(object sender, FormClosingEventArgs e)
        // al cerrar el formulario paramos el timer
        {
            timerSimulacion.Stop();
        }
    }
}
