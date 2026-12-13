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

        BarraAcciones barra; // barra flotante de acciones, dibujada abajo sobre la vista 3D
        TarjetaVuelo tarjeta; // tarjeta con los datos del vuelo seleccionado, dibujada sobre la vista 3D
        bool tarjetaAbierta; // si la tarjeta del vuelo seleccionado esta a la vista
        string textoVelocidad; // como se escribio la velocidad al abrir la tarjeta
        string textoNivel; // como se escribio el nivel al abrir la tarjeta
        TirasVuelos tiras; // tiras de vuelos e insignia de conflictos dibujadas sobre la vista 3D
        DibujoAvion silueta; // la silueta de avion que se dibuja en cada vuelo (la misma que la del login)
        FlightPlan seleccionado; // vuelo seleccionado con el clic (null si ninguno)
        Timer timerPulso; // hace latir el halo rojo de los vuelos en conflicto
        double fasePulso; // punto del latido, en radianes

        Mapa mapa; // contorno de Catalunya con ciudades y aeropuertos, en km
        bool mostrarMapa; // si los vuelos caen dentro del mapa y por tanto se dibuja debajo
        Font fuenteCiudad; // letra de los nombres de ciudades y aeropuertos
        Font fuenteRegion; // letra de los nombres de regiones vecinas y del mar
        Font fuenteAyuda; // letra de la ayuda que explica como usar el mapa
        int opacidadAyuda; // 255 la ayuda se ve entera, 0 ya no se ve
        bool ocultandoAyuda; // si la ayuda se esta desvaneciendo (tras abrir la primera tarjeta)

        Brush[] colores; // un color para cada vuelo (se repiten si hay mas vuelos que colores)
        Pen[] lapices; // los mismos colores para las lineas

        // Constructores

        public FormSimulacion(Simulacion simulacion, CompaniaList companias)
        // prepara el mapa 3D con la barra de acciones y la tarjeta de datos para los vuelos de la simulacion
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
            this.barra = new BarraAcciones();
            this.tarjeta = new TarjetaVuelo();
            this.tarjetaAbierta = false;
            this.seleccionado = null;
            this.fasePulso = 0;
            this.mapa = new Mapa();
            this.mapa.Cargar(Path.Combine(Application.StartupPath, "catalunya.txt"));
            this.mostrarMapa = false;
            this.fuenteCiudad = new Font("Segoe UI", 8F);
            this.fuenteRegion = new Font("Segoe UI Semibold", 10F);
            this.fuenteAyuda = new Font("Segoe UI", 9F);
            this.opacidadAyuda = 255;
            this.ocultandoAyuda = false;
            this.timerPulso = new Timer();
            this.timerPulso.Interval = 60;
            this.timerPulso.Tick += new EventHandler(timerPulso_Tick);
            this.timerPulso.Start();

            colores = new Brush[] { Brushes.Blue, Brushes.Green, Brushes.DarkOrange, Brushes.Purple,
                Brushes.Teal, Brushes.Brown, Brushes.DeepPink, Brushes.Olive };
            lapices = new Pen[] { Pens.Blue, Pens.Green, Pens.DarkOrange, Pens.Purple,
                Pens.Teal, Pens.Brown, Pens.DeepPink, Pens.Olive };

            CalcularEscala();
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

            // Si todos los vuelos estan sobre Catalunya, el mapa entero tambien tiene que caber
            mostrarMapa = mapa.Cubre(vuelos, 20);
            if (mostrarMapa)
            {
                double[] limites = mapa.GetLimites();
                minX = Math.Min(minX, limites[0]);
                minY = Math.Min(minY, limites[1]);
                maxX = Math.Max(maxX, limites[2]);
                maxY = Math.Max(maxY, limites[3]);
            }

            // Dejamos sitio para la elipse de seguridad de los aviones del borde
            double radio = simulacion.GetDistanciaSeguridad() / 2;
            minX = minX - radio;
            minY = minY - radio;
            maxX = maxX + radio;
            maxY = maxY + radio;

            PrepararVista();
            PonerVista(false);
        }

        private void PrepararVista()
        // recalcula la altura dibujada de cada nivel y centra la vista 3D en el espacio aereo.
        // El nivel mas bajo queda un poco por encima del suelo y el mas alto a 0.4 veces el lado del mapa
        // (0.25 con el mapa de Catalunya, para que las rutas no queden lejos de lo que sobrevuelan)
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
            if (mostrarMapa)
            {
                alturaMaxima = 0.25 * Math.Max(ancho, largo);
            }
            alturaPorNivel = alturaMaxima / (nivelMax - nivelSuelo);
            proyeccion.SetCentro((minX + maxX) / 2, (minY + maxY) / 2, alturaMaxima / 2);
        }

        private void PonerVista(bool desdeArriba)
        // pone la vista plana desde arriba (desdeArriba true) o la lateral a ras de suelo, y la encuadra
        {
            if (desdeArriba)
            {
                proyeccion.VistaSuperior();
            }
            else
            {
                proyeccion.VistaInicial();
            }
            Encuadrar();
        }

        private void Encuadrar()
        // ajusta escala y centro para que el espacio aereo (con su altura) llene la zona libre de la vista:
        // a la derecha de las tiras, debajo de la insignia y encima de la barra. Quita el zoom de la rueda
        {
            proyeccion.SetZoom(1);
            proyeccion.SetPantalla(0, 0, 1);

            // Extremos en pantalla de las 8 esquinas de la caja, con escala 1
            double[] xs = new double[] { minX, maxX };
            double[] ys = new double[] { minY, maxY };
            double[] zs = new double[] { 0, alturaMaxima };
            double izquierdaCaja = double.MaxValue;
            double derechaCaja = double.MinValue;
            double arribaCaja = double.MaxValue;
            double abajoCaja = double.MinValue;
            int i = 0;
            while (i < 8)
            {
                double[] p = proyeccion.Proyectar(xs[i % 2], ys[(i / 2) % 2], zs[i / 4]);
                izquierdaCaja = Math.Min(izquierdaCaja, p[0]);
                derechaCaja = Math.Max(derechaCaja, p[0]);
                arribaCaja = Math.Min(arribaCaja, p[1]);
                abajoCaja = Math.Max(abajoCaja, p[1]);
                i++;
            }

            // Zona libre de la vista, en pixeles
            int izquierda = 230;
            int derecha = pbMapa.ClientSize.Width - margen;
            int arriba = 70;
            int abajo = pbMapa.ClientSize.Height - 110;
            double anchoLibre = Math.Max(100, derecha - izquierda);
            double altoLibre = Math.Max(100, abajo - arriba);

            double escala = Math.Min(anchoLibre / (derechaCaja - izquierdaCaja), altoLibre / (abajoCaja - arribaCaja));
            double pantallaX = (izquierda + derecha) / 2.0 - escala * (izquierdaCaja + derechaCaja) / 2;
            double pantallaY = (arriba + abajo) / 2.0 - escala * (arribaCaja + abajoCaja) / 2;
            proyeccion.SetPantalla(pantallaX, pantallaY, escala);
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
        // dibuja en el suelo Catalunya (si toca) y la rejilla de 10 x 10 casillas, para ver el espacio aereo
        {
            if (mostrarMapa)
            {
                DibujarMapa(g);
            }
            if (proyeccion.GetInclinacion() < 0.35)
            {
                DibujarNiveles(g);
            }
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

        private void DibujarNiveles(Graphics g)
        // con la camara baja, dibuja una linea discontinua con su nombre (FL300...) para cada nivel que usan los vuelos
        {
            FlightPlanList vuelos = simulacion.GetVuelos();
            List<int> niveles = new List<int>();
            Pen linea = new Pen(Color.FromArgb(110, 120, 135, 155));
            linea.DashStyle = DashStyle.Dash;
            SolidBrush letra = new SolidBrush(Color.FromArgb(100, 116, 139));
            int i = 0;
            while (i < vuelos.Numero())
            {
                int nivel = vuelos.GetFlightPlan(i).GetNivel();
                if (!niveles.Contains(nivel))
                {
                    niveles.Add(nivel);
                    PointF inicio = Punto(minX, maxY, Altura(nivel));
                    g.DrawLine(linea, inicio, Punto(maxX, maxY, Altura(nivel)));
                    g.DrawString("FL" + nivel, fuenteCiudad, letra, inicio.X + 4, inicio.Y - 16);
                }
                i++;
            }
            linea.Dispose();
            letra.Dispose();
        }

        private void DibujarMapa(Graphics g)
        // dibuja el contorno de Catalunya relleno en el suelo
        {
            PointF[] contorno = new PointF[mapa.NumeroPuntosFrontera()];
            int i = 0;
            while (i < contorno.Length)
            {
                contorno[i] = Punto(mapa.GetPuntoFrontera(i).GetX(), mapa.GetPuntoFrontera(i).GetY(), 0);
                i++;
            }
            SolidBrush tierra = new SolidBrush(Color.FromArgb(246, 242, 232));
            Pen costa = new Pen(Color.FromArgb(160, 150, 130), 1.5F);
            g.FillPolygon(tierra, contorno);
            g.DrawPolygon(costa, contorno);
            tierra.Dispose();
            costa.Dispose();
        }

        private void DibujarLugares(Graphics g)
        // escribe en el suelo los nombres de ciudades (punto gris), aeropuertos (cuadro azul) y regiones vecinas
        {
            SolidBrush gris = new SolidBrush(Color.FromArgb(105, 105, 105));
            SolidBrush azul = new SolidBrush(Color.FromArgb(40, 80, 160));
            SolidBrush region = new SolidBrush(Color.FromArgb(150, 165, 185));
            Pen lapizAzul = new Pen(Color.FromArgb(40, 80, 160));
            int i = 0;
            while (i < mapa.NumeroLugares())
            {
                PointF p = Punto(mapa.GetLugar(i).GetX(), mapa.GetLugar(i).GetY(), 0);
                if (mapa.GetTipo(i) == "C")
                {
                    g.FillEllipse(gris, p.X - 2.5F, p.Y - 2.5F, 5, 5);
                    g.DrawString(mapa.GetNombre(i), fuenteCiudad, gris, p.X + 4, p.Y - 7);
                }
                else if (mapa.GetTipo(i) == "A")
                {
                    g.DrawRectangle(lapizAzul, p.X - 3.5F, p.Y - 3.5F, 7, 7);
                    g.DrawString(mapa.GetNombre(i), fuenteCiudad, azul, p.X + 5, p.Y - 7);
                }
                else
                {
                    g.DrawString(mapa.GetNombre(i), fuenteRegion, region, p.X, p.Y);
                }
                i++;
            }
            gris.Dispose();
            azul.Dispose();
            region.Dispose();
            lapizAzul.Dispose();
        }

        private void DibujarAyuda(Graphics g)
        // escribe encima de la barra, en gris suave, como se usa el mapa; se desvanece al abrir la primera tarjeta
        {
            string texto = "Clic en un avión: ver datos y cambiar velocidad o nivel   ·   Arrastrar: girar la vista   ·   Rueda: zoom";
            SizeF medida = g.MeasureString(texto, fuenteAyuda);
            float x = (pbMapa.ClientSize.Width - medida.Width) / 2;
            float y = barra.GetArriba() - medida.Height - 14;
            SolidBrush fondo = new SolidBrush(Color.FromArgb(opacidadAyuda * 170 / 255, 255, 255, 255));
            SolidBrush letra = new SolidBrush(Color.FromArgb(opacidadAyuda, 100, 116, 139));
            g.FillRectangle(fondo, x - 10, y - 4, medida.Width + 20, medida.Height + 8);
            g.DrawString(texto, fuenteAyuda, letra, x, y);
            fondo.Dispose();
            letra.Dispose();
        }

        private void pbMapa_Paint(object sender, PaintEventArgs e)
        // dibuja el suelo y todos los vuelos cada vez que el mapa se tiene que repintar
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            DibujarSuelo(e.Graphics);
            // Con la camara casi a ras de suelo los nombres se amontonarian, asi que solo se escriben si se ve el suelo
            if (mostrarMapa && proyeccion.GetInclinacion() > 0.35)
            {
                DibujarLugares(e.Graphics);
            }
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

            // Tarjeta del vuelo seleccionado y barra de acciones, tambien encima del 3D
            if (tarjetaAbierta)
            {
                tarjeta.Dibujar(e.Graphics, pbMapa.ClientSize.Width, seleccionado, companias.BuscarCompania(seleccionado.GetEmpresa()));
            }
            barra.Dibujar(e.Graphics, pbMapa.ClientSize.Width, pbMapa.ClientSize.Height, timerSimulacion.Enabled, simulacion.HaTerminado(),
                proyeccion.EsVistaSuperior());
            if (opacidadAyuda > 0)
            {
                DibujarAyuda(e.Graphics);
            }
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

            // Avion: silueta de tamaño fijo en pantalla, con el morro hacia donde se ve su destino, y su identificador
            silueta.Dibujar(g, relleno, avion.X, avion.Y, 0.8F,
                Rumbo(Punto(vuelo.GetPosicionInicial().GetX(), vuelo.GetPosicionInicial().GetY(), z), fin));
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

        private float Rumbo(PointF origen, PointF destino)
        // devuelve los grados en pantalla de la ruta de origen a destino, hacia donde apunta el morro (0 = derecha, 90 = abajo).
        // Con la camara a ras de suelo solo cuenta si va a la izquierda o a la derecha, para que no parezca que cae
        {
            double dx = destino.X - origen.X;
            double dy = destino.Y - origen.Y;
            if (proyeccion.GetInclinacion() < 0.35)
            {
                dy = 0;
            }
            if (Math.Abs(dx) + Math.Abs(dy) < 0.5)
            {
                return 0;
            }
            return (float)(Math.Atan2(dy, dx) * 180 / Math.PI);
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
            if (ocultandoAyuda && opacidadAyuda > 0)
            {
                opacidadAyuda = Math.Max(0, opacidadAyuda - 15);
                pbMapa.Invalidate();
            }
            if (enConflicto != null && Array.IndexOf(enConflicto, true) >= 0)
            {
                pbMapa.Invalidate();
            }
        }

        private void ActualizarPantalla()
        // vuelve a dibujar el mapa y hace sonar la alarma cuando empieza un conflicto
        {
            enConflicto = simulacion.VuelosEnConflicto();
            PrepararVista();

            // Pitamos solo en el momento en que empieza el conflicto
            bool hayConflicto = Array.IndexOf(enConflicto, true) >= 0;
            if (hayConflicto && !habiaConflicto)
            {
                SystemSounds.Exclamation.Play();
            }
            habiaConflicto = hayConflicto;

            // Invalidate pide a Windows Forms que vuelva a dibujar el mapa
            pbMapa.Invalidate();
        }

        private void AvanzarCiclo()
        // avanza la simulacion un ciclo; lo usan el boton Paso y el timer.
        // Si en este paso algun vuelo entra en conflicto, salta la alarma con la propuesta para resolverlo
        {
            bool[] antes = enConflicto;
            simulacion.Paso();
            ActualizarPantalla();

            if (HayConflictoNuevo(antes, enConflicto))
            {
                bool enMarcha = timerSimulacion.Enabled;
                timerSimulacion.Stop();
                ResolverConflictoActual("¡Conflicto!", enMarcha);
            }
            else if (simulacion.HaTerminado())
            {
                // Paramos el timer antes del mensaje, si no seguiria haciendo ticks
                timerSimulacion.Stop();
                MessageBox.Show("Todos los vuelos han llegado a su destino.");
            }
        }

        private bool HayConflictoNuevo(bool[] antes, bool[] ahora)
        // indica si algun vuelo esta ahora en conflicto y antes no lo estaba (antes null: ninguno lo estaba)
        {
            int i = 0;
            while (i < ahora.Length)
            {
                if (ahora[i] && (antes == null || i >= antes.Length || !antes[i]))
                {
                    return true;
                }
                i++;
            }
            return false;
        }

        private void ResolverConflictoActual(string titulo, bool seguir)
        // dice que vuelos estan en conflicto y propone cambiar el nivel solo de esos, desde donde estan.
        // Si se acepta, la simulacion sigue sin volver al principio (y en automatico si seguir es true)
        {
            FlightPlanList vuelos = simulacion.GetVuelos();
            string implicados = "";
            int i = 0;
            while (i < enConflicto.Length)
            {
                if (enConflicto[i])
                {
                    if (implicados != "")
                    {
                        implicados = implicados + ", ";
                    }
                    implicados = implicados + vuelos.GetFlightPlan(i).GetId();
                }
                i++;
            }

            int[] antes = NivelesActuales();
            int[] propuesta = simulacion.RecomendarNivelesConflicto();
            if (propuesta == null)
            {
                MessageBox.Show("Conflicto entre " + implicados + ".\n\nNingún cambio de nivel lo evita: clica un avión rojo " +
                    "y cambia su velocidad o su nivel en la tarjeta.", titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show("Conflicto entre " + implicados + ".\n\n" +
                "Propuesta para separarlos, sin volver al principio:\n" + TextoNiveles(antes, propuesta) +
                "\n¿Aplicarla y seguir la simulación?", titulo, MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (respuesta == DialogResult.Yes)
            {
                simulacion.CambiarNivelesAhora(propuesta);
                CargarTarjeta();
                ActualizarPantalla();
                if (seguir && !simulacion.HaTerminado())
                {
                    timerSimulacion.Start();
                }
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
        // anticipa si habra conflicto y propone como evitarlo: primero cambiando velocidades y, si no se puede,
        // cambiando niveles. El usuario acepta o rechaza. Si la simulacion ya ha empezado, pregunta si volver al principio
        {
            conflictosComprobados = true;

            if (!simulacion.AnticipaConflicto())
            {
                MessageBox.Show("No se anticipa ningún conflicto.", "Conflictos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (simulacion.GetTiempoTranscurrido() > 0)
            {
                // Las propuestas se calculan desde la posicion inicial
                DialogResult reiniciar = MessageBox.Show("Se anticipa un conflicto.\n\n¿Quieres volver al principio y ver una propuesta para evitarlo?",
                    "Conflicto anticipado", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (reiniciar != DialogResult.Yes)
                {
                    return;
                }
                timerSimulacion.Stop();
                simulacion.Reiniciar();
                ActualizarPantalla();
            }

            double[] propuesta = simulacion.RecomendarVelocidades();
            if (propuesta != null)
            {
                DialogResult respuesta = MessageBox.Show("Se anticipa un conflicto entre los vuelos.\n\n" +
                    "Propuesta de velocidades para evitarlo:\n" + TextoCambios(VelocidadesActuales(), propuesta) +
                    "\n¿Aceptas los cambios?", "Conflicto anticipado", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (respuesta == DialogResult.Yes)
                {
                    simulacion.CambiarVelocidades(propuesta);
                    CambiosAceptados("Velocidades cambiadas");
                }
                return;
            }

            int[] niveles = simulacion.RecomendarNiveles();
            if (niveles != null)
            {
                DialogResult respuesta = MessageBox.Show("Se anticipa un conflicto y ningún cambio de velocidad lo evita " +
                    "(hay vuelos demasiado cerca).\n\nPropuesta de niveles para evitarlo:\n" + TextoNiveles(NivelesActuales(), niveles) +
                    "\n¿Aceptas los cambios?", "Conflicto anticipado", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (respuesta == DialogResult.Yes)
                {
                    int i = 0;
                    while (i < niveles.Length)
                    {
                        simulacion.CambiarNivel(i, niveles[i]);
                        i++;
                    }
                    CambiosAceptados("Niveles cambiados");
                }
                return;
            }

            MessageBox.Show("Se anticipa un conflicto y no se ha encontrado ningún cambio de velocidad ni de nivel que lo evite.\n\n" +
                "Haz clic en uno de los aviones en conflicto (en rojo) para cambiar su velocidad o su nivel a mano.",
                "Conflicto anticipado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void CambiosAceptados(string titulo)
        // tras aceptar una propuesta, actualiza la pantalla y ofrece el informe para avisar a las compañias
        {
            CargarTarjeta();
            ActualizarPantalla();
            DialogResult verInforme = MessageBox.Show("Ya no se anticipa ningún conflicto.\n\n" +
                "¿Quieres ver el informe de cambios para avisar a las compañías?", titulo, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (verInforme == DialogResult.Yes)
            {
                MostrarInforme();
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
        // si ahora hay un conflicto, propone separar solo esos vuelos sin volver al principio. Si no, deja
        // elegir resolver por velocidad o por nivel y, si se acepta, aplica la propuesta desde el principio
        {
            timerSimulacion.Stop();

            if (simulacion.HayConflictoActual())
            {
                ResolverConflictoActual("Resolver", false);
                return;
            }

            if (!simulacion.AnticipaConflicto())
            {
                MessageBox.Show("No se anticipa ningún conflicto.", "Resolver", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (simulacion.GetTiempoTranscurrido() > 0)
            {
                DialogResult volver = MessageBox.Show("Se anticipa un conflicto. La propuesta se calcula desde el principio.\n\n" +
                    "¿Quieres volver al principio y verla?", "Resolver", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (volver != DialogResult.Yes)
                {
                    return;
                }
                simulacion.Reiniciar();
                ActualizarPantalla();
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

                CargarTarjeta();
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

        private void AplicarCambios(double[] nuevas, int[] nuevosNiveles)
        // cambia las velocidades y los niveles, vuelve a empezar desde el principio, avisa al usuario
        // y, cuando cierra el mensaje, arranca la simulacion igual que el boton Iniciar.
        // Lo usa el boton Aplicar de la tarjeta
        {
            double[] antes = VelocidadesActuales();
            int[] nivelesAntes = NivelesActuales();

            // La regla de que velocidades son validas esta en Simulacion; aqui solo avisamos
            if (!simulacion.CambiarVelocidades(nuevas))
            {
                MessageBox.Show("Las velocidades tienen que ser mayores que 0.");
                CargarTarjeta();
            }
            else
            {
                // CambiarVelocidades ya ha devuelto los vuelos al principio.
                // Los niveles ya los ha validado la tarjeta (0 o mayor)
                int i = 0;
                while (i < nuevosNiveles.Length)
                {
                    simulacion.CambiarNivel(i, nuevosNiveles[i]);
                    i++;
                }

                CargarTarjeta();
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
            // Si se pulsa la barra, una tira o la tarjeta, no se empieza a girar la vista
            arrastrando = !barra.EnBarra(e.X, e.Y) && !EnTarjeta(e.X, e.Y) &&
                tiras.VueloEnPunto(e.X, e.Y, simulacion.GetVuelos().Numero(), pbMapa.ClientSize.Height) < 0;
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

        private void btnCambiarVista_Click(object sender, EventArgs e)
        // cambia entre la vista plana desde arriba (2D) y la lateral (3D)
        {
            PonerVista(!proyeccion.EsVistaSuperior());
            pbMapa.Invalidate();
        }

        private bool EnTarjeta(int x, int y)
        // devuelve true si la tarjeta esta a la vista y el pixel (x, y) cae dentro
        {
            return tarjetaAbierta && tarjeta.GetArea(pbMapa.ClientSize.Width).Contains(x, y);
        }

        private void PosicionarTarjeta()
        // coloca las cajas de velocidad y nivel y el boton Aplicar dentro de la tarjeta
        {
            Rectangle area = tarjeta.GetArea(pbMapa.ClientSize.Width);
            txtVelocidad.Location = new Point(area.X + 16, area.Y + 132);
            txtNivel.Location = new Point(area.X + 16, area.Y + 186);
            btnAplicarTarjeta.Location = new Point(area.X + 16, area.Y + 230);
        }

        private void CargarTarjeta()
        // pone en las cajas la velocidad y el nivel actuales del vuelo seleccionado (no hace nada si no hay tarjeta)
        {
            if (!tarjetaAbierta)
            {
                return;
            }
            textoVelocidad = seleccionado.GetVelocidad().ToString("F2");
            textoNivel = seleccionado.GetNivel().ToString();
            txtVelocidad.Text = textoVelocidad;
            txtNivel.Text = textoNivel;
            PosicionarTarjeta();
            txtVelocidad.Visible = true;
            txtNivel.Visible = true;
            btnAplicarTarjeta.Visible = true;
        }

        private void Seleccionar(FlightPlan vuelo)
        // selecciona un vuelo y abre su tarjeta de datos
        {
            seleccionado = vuelo;
            tarjetaAbierta = true;
            ocultandoAyuda = true;
            CargarTarjeta();
            pbMapa.Invalidate();
        }

        private void CerrarTarjeta()
        // cierra la tarjeta y deja de tener seleccionado el vuelo
        {
            tarjetaAbierta = false;
            seleccionado = null;
            txtVelocidad.Visible = false;
            txtNivel.Visible = false;
            btnAplicarTarjeta.Visible = false;
            pbMapa.Invalidate();
        }

        private void pbMapa_Resize(object sender, EventArgs e)
        // al cambiar el tamaño de la ventana, reajusta la vista 3D y la tarjeta
        {
            if (simulacion == null)
            {
                return;
            }
            PrepararVista();
            Encuadrar();
            PosicionarTarjeta();
            pbMapa.Invalidate();
        }

        private void PulsarBoton(int boton)
        // ejecuta la accion del boton de la barra: 0 Paso, 1 Deshacer, 2 Auto/Detener, 3 Reiniciar, 4 Anticipar,
        // 5 Resolver, 6 Informe, 7 Distancias, 8 Guardar, 9 Vista 2D/3D, 10 Inicio
        {
            if (boton == 0)
            {
                btnPaso_Click(this, EventArgs.Empty);
            }
            else if (boton == 1)
            {
                btnDeshacer_Click(this, EventArgs.Empty);
            }
            else if (boton == 2)
            {
                if (timerSimulacion.Enabled)
                {
                    btnDetener_Click(this, EventArgs.Empty);
                }
                else
                {
                    btnIniciar_Click(this, EventArgs.Empty);
                }
            }
            else if (boton == 3)
            {
                btnReiniciar_Click(this, EventArgs.Empty);
            }
            else if (boton == 4)
            {
                btnComprobar_Click(this, EventArgs.Empty);
            }
            else if (boton == 5)
            {
                btnResolver_Click(this, EventArgs.Empty);
            }
            else if (boton == 6)
            {
                btnInforme_Click(this, EventArgs.Empty);
            }
            else if (boton == 7)
            {
                btnLista_Click(this, EventArgs.Empty);
            }
            else if (boton == 8)
            {
                btnGuardar_Click(this, EventArgs.Empty);
            }
            else if (boton == 9)
            {
                btnCambiarVista_Click(this, EventArgs.Empty);
            }
            else
            {
                timerSimulacion.Stop();
                this.Close();
            }
            pbMapa.Invalidate();
        }

        private void pbMapa_MouseClick(object sender, MouseEventArgs e)
        // atiende un clic sobre la vista: un boton de la barra, la tarjeta, una tira o un avion.
        // Clicar una tira o un avion selecciona el vuelo y abre su tarjeta
        {
            // Si se ha arrastrado para girar, no es un clic
            if (hanArrastrado)
            {
                return;
            }

            int boton = barra.BotonEnPunto(e.X, e.Y);
            if (boton >= 0)
            {
                PulsarBoton(boton);
                return;
            }
            if (barra.EnBarra(e.X, e.Y))
            {
                return;
            }
            if (tarjetaAbierta && tarjeta.GetCerrar(pbMapa.ClientSize.Width).Contains(e.X, e.Y))
            {
                CerrarTarjeta();
                return;
            }
            if (EnTarjeta(e.X, e.Y))
            {
                return;
            }

            int tira = tiras.VueloEnPunto(e.X, e.Y, simulacion.GetVuelos().Numero(), pbMapa.ClientSize.Height);
            if (tira >= 0)
            {
                Seleccionar(simulacion.GetVuelos().GetFlightPlan(tira));
                return;
            }
            List<FlightPlan> clicados = VuelosEnPixel(e.X, e.Y);
            if (clicados.Count > 0)
            {
                Seleccionar(clicados[0]);
            }
        }

        private void btnAplicarTarjeta_Click(object sender, EventArgs e)
        // valida la velocidad y el nivel escritos en la tarjeta y, si cambian, los aplica y vuelve a empezar desde el principio
        {
            double velocidad = seleccionado.GetVelocidad();
            int nivel = seleccionado.GetNivel();

            try
            {
                if (txtVelocidad.Text != textoVelocidad)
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
                if (txtNivel.Text != textoNivel)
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

            if (nivel < 0)
            {
                MessageBox.Show("El nivel tiene que ser 0 o mayor.");
                return;
            }
            if (velocidad == seleccionado.GetVelocidad() && nivel == seleccionado.GetNivel())
            {
                return;
            }

            // Cambiamos solo este vuelo; los demas se quedan como estan
            timerSimulacion.Stop();
            double[] nuevas = VelocidadesActuales();
            int[] nuevosNiveles = NivelesActuales();
            int indice = IndiceDe(seleccionado);
            nuevas[indice] = velocidad;
            nuevosNiveles[indice] = nivel;
            AplicarCambios(nuevas, nuevosNiveles);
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
                        "Para seguir más tarde, carga este fichero con Cargar fichero, en la pestaña Vuelos.\n\n¿Quieres salir de la aplicación?",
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
            fuenteCiudad.Dispose();
            fuenteRegion.Dispose();
            fuenteAyuda.Dispose();
        }
    }
}
