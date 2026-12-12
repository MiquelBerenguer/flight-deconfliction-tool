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

        // Limites del espacio aereo y paso a pixeles con la vista 3D
        Proyeccion3D proyeccion; // calcula donde cae cada punto 3D en la pantalla
        double minX;
        double minY;
        double maxX;
        double maxY;
        int margen; // pixeles libres alrededor del mapa
        double nivelSuelo; // nivel que se dibuja en el suelo de la vista 3D
        double alturaPorNivel; // altura dibujada por cada nivel (exagerada para que se vean las diferencias)
        double alturaMaxima; // altura dibujada del nivel mas alto
        bool arrastrando; // si el boton del raton esta pulsado sobre el mapa
        bool hanArrastrado; // si el raton se ha movido de verdad mientras estaba pulsado
        Point ultimoPunto; // ultima posicion del raton mientras se arrastra

        TirasVuelos tiras; // tiras de vuelos e insignia de conflictos dibujadas sobre la vista 3D
        DibujoAvion silueta; // la silueta de avion que se dibuja en cada vuelo (la misma que la del login)
        FlightPlan seleccionado; // vuelo seleccionado con el clic (null si ninguno)
        Timer timerPulso; // hace latir el halo rojo de los vuelos en conflicto
        double fasePulso; // punto del latido, en radianes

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
            this.proyeccion = new Proyeccion3D();
            this.silueta = new DibujoAvion();
            this.tiras = new TirasVuelos();
            this.seleccionado = null;
            this.fasePulso = 0;
            this.timerPulso = new Timer();
            this.timerPulso.Interval = 60;
            this.timerPulso.Tick += new EventHandler(timerPulso_Tick);
            this.timerPulso.Start();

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
        // calcula los limites del espacio aereo para que todas las rutas (y sus elipses) quepan en el mapa
        {
            FlightPlanList vuelos = simulacion.GetVuelos();
            minX = vuelos.GetFlightPlan(0).GetPosicionInicial().GetX();
            minY = vuelos.GetFlightPlan(0).GetPosicionInicial().GetY();
            maxX = minX;
            maxY = minY;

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

            PrepararVista();
            VistaSuperior();
        }

        private void PrepararVista()
        // recalcula la altura dibujada de cada nivel y centra la vista 3D en el espacio aereo.
        // El nivel mas bajo queda un poco por encima del suelo y el mas alto a 0.4 veces el lado del mapa
        {
            FlightPlanList vuelos = simulacion.GetVuelos();
            int nivelMin = vuelos.GetFlightPlan(0).GetNivel();
            int nivelMax = nivelMin;
            int i = 1;
            while (i < vuelos.Numero())
            {
                nivelMin = Math.Min(nivelMin, vuelos.GetFlightPlan(i).GetNivel());
                nivelMax = Math.Max(nivelMax, vuelos.GetFlightPlan(i).GetNivel());
                i++;
            }

            double ancho = maxX - minX;
            double largo = maxY - minY;
            nivelSuelo = nivelMin - 20;
            alturaMaxima = 0.4 * Math.Max(ancho, largo);
            alturaPorNivel = alturaMaxima / (nivelMax - nivelSuelo);

            // La escala base hace que la caja entera (mapa y altura) quepa en el panel con cualquier giro
            double diagonal = Math.Sqrt(ancho * ancho + largo * largo + alturaMaxima * alturaMaxima);
            double lado = Math.Min(pbMapa.ClientSize.Width, pbMapa.ClientSize.Height) - 2 * margen;
            proyeccion.SetCentro((minX + maxX) / 2, (minY + maxY) / 2, alturaMaxima / 2);
            proyeccion.SetPantalla(pbMapa.ClientSize.Width / 2.0, pbMapa.ClientSize.Height / 2.0, lado / diagonal);
        }

        private void VistaSuperior()
        // pone la vista desde arriba, con el mapa llenando el panel (como el mapa plano de antes)
        {
            double ancho = maxX - minX;
            double largo = maxY - minY;
            double diagonal = Math.Sqrt(ancho * ancho + largo * largo + alturaMaxima * alturaMaxima);
            proyeccion.VistaSuperior();
            proyeccion.SetZoom(diagonal / Math.Max(ancho, largo));
        }

        private double Altura(int nivel)
        // devuelve la altura dibujada de un nivel de vuelo
        {
            return (nivel - nivelSuelo) * alturaPorNivel;
        }

        private PointF Punto(double x, double y, double z)
        // devuelve el pixel donde se dibuja el punto (x, y) del espacio aereo a la altura z
        {
            double[] p = proyeccion.Proyectar(x, y, z);
            return new PointF((float)p[0], (float)p[1]);
        }

        private void DibujarSuelo(Graphics g)
        // dibuja la rejilla del suelo, de 10 x 10 casillas, para ver el espacio aereo
        {
            Pen rejilla = new Pen(Color.FromArgb(120, 150, 160, 175));
            int i = 0;
            while (i <= 10)
            {
                double x = minX + (maxX - minX) * i / 10;
                double y = minY + (maxY - minY) * i / 10;
                g.DrawLine(rejilla, Punto(x, minY, 0), Punto(x, maxY, 0));
                g.DrawLine(rejilla, Punto(minX, y, 0), Punto(maxX, y, 0));
                i++;
            }
            rejilla.Dispose();
        }

        private void pbMapa_Paint(object sender, PaintEventArgs e)
        // dibuja el suelo y todos los vuelos cada vez que el mapa se tiene que repintar
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            DibujarSuelo(e.Graphics);
            FlightPlanList vuelos = simulacion.GetVuelos();
            DibujarEnlaces(e.Graphics);

            int i = 0;
            while (i < vuelos.Numero())
            {
                DibujarVuelo(e.Graphics, vuelos.GetFlightPlan(i), i);
                i++;
            }

            // Tiras e insignia encima del 3D, con transparencia
            tiras.Dibujar(e.Graphics, pbMapa.ClientSize.Width, pbMapa.ClientSize.Height, vuelos, enConflicto, seleccionado,
                simulacion.GetDistanciaSeguridad(), simulacion.GetSeparacionVertical(), simulacion.GetTiempoTranscurrido());
        }

        private void DibujarVuelo(Graphics g, FlightPlan vuelo, int i)
        // dibuja la ruta, el destino, el avion, su linea hasta el suelo y la elipse de seguridad del vuelo i,
        // todo a la altura de su nivel. Si esta en conflicto se dibuja en rojo
        {
            Brush relleno = colores[i % colores.Length];
            Pen lapiz = lapices[i % lapices.Length];
            if (enConflicto[i])
            {
                relleno = Brushes.Red;
                lapiz = Pens.Red;
            }
            double z = Altura(vuelo.GetNivel());
            double xAvion = vuelo.GetCurrentPosition().GetX();
            double yAvion = vuelo.GetCurrentPosition().GetY();

            // Ruta completa: linea desde la posicion inicial hasta la final, y un cuadrado en el destino
            PointF fin = Punto(vuelo.GetFinalPosition().GetX(), vuelo.GetFinalPosition().GetY(), z);
            g.DrawLine(lapiz, Punto(vuelo.GetPosicionInicial().GetX(), vuelo.GetPosicionInicial().GetY(), z), fin);
            g.FillRectangle(relleno, fin.X - 3, fin.Y - 3, 6, 6);

            // Linea vertical hasta el suelo, con un punto debajo del avion
            PointF avion = Punto(xAvion, yAvion, z);
            PointF suelo = Punto(xAvion, yAvion, 0);
            Pen vertical = new Pen(Color.FromArgb(110, 90, 90, 90));
            vertical.DashStyle = DashStyle.Dot;
            g.DrawLine(vertical, avion, suelo);
            vertical.Dispose();
            g.FillEllipse(Brushes.Gray, suelo.X - 2, suelo.Y - 2, 4, 4);

            // Halos: rojo que late si esta en conflicto, azul si esta seleccionado
            double radio = simulacion.GetDistanciaSeguridad() / 2;
            if (enConflicto[i])
            {
                double latido = 0.5 + 0.5 * Math.Sin(fasePulso);
                SolidBrush halo = new SolidBrush(Color.FromArgb(40 + (int)(90 * latido), 220, 30, 30));
                g.FillPolygon(halo, PuntosCirculo(xAvion, yAvion, z, radio * (0.6 + 0.4 * latido)));
                halo.Dispose();
            }
            if (vuelo == seleccionado)
            {
                SolidBrush azul = new SolidBrush(Color.FromArgb(70, 30, 110, 230));
                g.FillPolygon(azul, PuntosCirculo(xAvion, yAvion, z, radio * 0.7));
                azul.Dispose();
            }

            // Avion: silueta tumbada a su nivel, con el morro hacia su destino, y su identificador
            g.FillPolygon(relleno, PuntosAvion(vuelo, xAvion, yAvion, z));
            g.DrawString(vuelo.GetId(), this.Font, relleno, avion.X + 7, avion.Y - 7);

            // Elipse de seguridad de radio la mitad de la distancia de seguridad (un circulo en el aire,
            // que en la vista 3D se ve como elipse): si las de dos vuelos se tocan, estan en conflicto
            g.DrawPolygon(lapiz, PuntosCirculo(xAvion, yAvion, z, radio));
        }

        private PointF[] PuntosCirculo(double x, double y, double z, double radio)
        // devuelve los pixeles de un circulo horizontal de ese radio centrado en (x, y) a la altura z
        {
            PointF[] circulo = new PointF[36];
            int k = 0;
            while (k < circulo.Length)
            {
                double angulo = 2 * Math.PI * k / circulo.Length;
                circulo[k] = Punto(x + radio * Math.Cos(angulo), y + radio * Math.Sin(angulo), z);
                k++;
            }
            return circulo;
        }

        private PointF[] PuntosAvion(FlightPlan vuelo, double x, double y, double z)
        // devuelve los pixeles de la silueta del avion tumbada a la altura z, con el morro hacia el destino.
        // Su tamaño es proporcional al lado del mapa y, al ser parte del espacio, se inclina con la vista
        {
            double dx = vuelo.GetFinalPosition().GetX() - vuelo.GetPosicionInicial().GetX();
            double dy = vuelo.GetFinalPosition().GetY() - vuelo.GetPosicionInicial().GetY();
            double giroAvion = Math.Atan2(dy, dx) + Math.PI / 2;
            float escala = (float)(0.002 * Math.Max(maxX - minX, maxY - minY));
            PointF[] local = silueta.GetPuntos(escala);
            PointF[] pixeles = new PointF[local.Length];
            int k = 0;
            while (k < local.Length)
            {
                double px = x + local[k].X * Math.Cos(giroAvion) - local[k].Y * Math.Sin(giroAvion);
                double py = y + local[k].X * Math.Sin(giroAvion) + local[k].Y * Math.Cos(giroAvion);
                pixeles[k] = Punto(px, py, z);
                k++;
            }
            return pixeles;
        }

        private void DibujarEnlaces(Graphics g)
        // une con una linea roja cada pareja de vuelos que esta en conflicto
        {
            FlightPlanList vuelos = simulacion.GetVuelos();
            Pen rojo = new Pen(Color.FromArgb(220, 220, 30, 30), 2);
            int i = 0;
            while (i < vuelos.Numero())
            {
                int j = i + 1;
                while (j < vuelos.Numero())
                {
                    if (vuelos.GetFlightPlan(i).EstaEnConflicto(vuelos.GetFlightPlan(j),
                        simulacion.GetDistanciaSeguridad(), simulacion.GetSeparacionVertical()))
                    {
                        FlightPlan a = vuelos.GetFlightPlan(i);
                        FlightPlan b = vuelos.GetFlightPlan(j);
                        g.DrawLine(rojo, Punto(a.GetCurrentPosition().GetX(), a.GetCurrentPosition().GetY(), Altura(a.GetNivel())),
                            Punto(b.GetCurrentPosition().GetX(), b.GetCurrentPosition().GetY(), Altura(b.GetNivel())));
                    }
                    j++;
                }
                i++;
            }
            rojo.Dispose();
        }

        private void timerPulso_Tick(object sender, EventArgs e)
        // hace avanzar el latido y repinta solo si hay algun vuelo en conflicto
        {
            fasePulso = fasePulso + 0.35;
            if (enConflicto != null && Array.IndexOf(enConflicto, true) >= 0)
            {
                pbMapa.Invalidate();
            }
        }

        private void ActualizarPantalla()
        // vuelve a dibujar el mapa, muestra el tiempo y la alarma si hay conflicto
        {
            enConflicto = simulacion.VuelosEnConflicto();
            PrepararVista();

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

        private List<FlightPlan> VuelosEnPixel(int pixelX, int pixelY)
        // devuelve los vuelos cuyo avion se dibuja a menos de 14 pixeles del punto clicado
        {
            FlightPlanList vuelos = simulacion.GetVuelos();
            List<FlightPlan> encontrados = new List<FlightPlan>();
            int i = 0;
            while (i < vuelos.Numero())
            {
                FlightPlan vuelo = vuelos.GetFlightPlan(i);
                PointF avion = Punto(vuelo.GetCurrentPosition().GetX(), vuelo.GetCurrentPosition().GetY(), Altura(vuelo.GetNivel()));
                double dx = avion.X - pixelX;
                double dy = avion.Y - pixelY;
                if (Math.Sqrt(dx * dx + dy * dy) <= 14)
                {
                    encontrados.Add(vuelo);
                }
                i++;
            }
            return encontrados;
        }

        private void pbMapa_MouseDown(object sender, MouseEventArgs e)
        // empieza a arrastrar para girar la vista
        {
            arrastrando = true;
            hanArrastrado = false;
            ultimoPunto = e.Location;
        }

        private void pbMapa_MouseMove(object sender, MouseEventArgs e)
        // mientras se arrastra, gira la vista en horizontal y la inclina en vertical
        {
            if (arrastrando)
            {
                int dx = e.X - ultimoPunto.X;
                int dy = e.Y - ultimoPunto.Y;
                if (Math.Abs(dx) + Math.Abs(dy) > 0)
                {
                    // Hasta moverse 3 pixeles desde el principio se considera un clic y no un arrastre
                    hanArrastrado = hanArrastrado || Math.Abs(dx) + Math.Abs(dy) > 3;
                    if (hanArrastrado)
                    {
                        proyeccion.Girar(dx * 0.01, dy * 0.01);
                        ultimoPunto = e.Location;
                        pbMapa.Invalidate();
                    }
                }
            }
        }

        private void pbMapa_MouseUp(object sender, MouseEventArgs e)
        // termina el arrastre
        {
            arrastrando = false;
        }

        private void pbMapa_MouseWheel(object sender, MouseEventArgs e)
        // la rueda acerca o aleja la vista
        {
            if (e.Delta > 0)
            {
                proyeccion.SetZoom(proyeccion.GetZoom() * 1.1);
            }
            else
            {
                proyeccion.SetZoom(proyeccion.GetZoom() / 1.1);
            }
            pbMapa.Invalidate();
        }

        private void pbMapa_MouseEnter(object sender, EventArgs e)
        // da el foco al mapa para que reciba la rueda del raton, solo si no se esta editando otra cosa
        {
            if (ActiveControl == null || ActiveControl is Button)
            {
                pbMapa.Focus();
            }
        }

        private void btnVistaSuperior_Click(object sender, EventArgs e)
        // vuelve a la vista plana desde arriba
        {
            VistaSuperior();
            pbMapa.Invalidate();
        }

        private void pbMapa_MouseClick(object sender, MouseEventArgs e)
        // si se clica en un avion, abre sus datos y deja cambiar su velocidad.
        // Si hay varios aviones en el punto clicado, se abren uno detras de otro
        {
            // Si se ha arrastrado para girar, no es un clic sobre un avion
            if (hanArrastrado)
            {
                return;
            }

            // Si se clica una tira, se selecciona ese vuelo sin abrir sus datos
            int tira = tiras.VueloEnPunto(e.X, e.Y, simulacion.GetVuelos().Numero(), pbMapa.ClientSize.Height);
            if (tira >= 0)
            {
                seleccionado = simulacion.GetVuelos().GetFlightPlan(tira);
                pbMapa.Invalidate();
                return;
            }
            List<FlightPlan> clicados = VuelosEnPixel(e.X, e.Y);

            if (clicados.Count > 0)
            {
                seleccionado = clicados[0];
                pbMapa.Invalidate();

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
            timerPulso.Stop();
        }
    }
}
