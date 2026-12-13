using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using FlightLib;

namespace SimulatorForms
{
    public class TirasVuelos
    {
        // Atributos

        int margen; // pixeles entre las tiras y el borde de la vista
        int ancho; // ancho de cada tira
        int alto; // alto de cada tira
        int separacion; // pixeles entre dos tiras
        Font fuente; // letra normal
        Font fuenteNegrita; // letra del indicativo y de la insignia

        // Constructores

        public TirasVuelos()
        // prepara las medidas y las letras de las tiras
        {
            this.margen = 12;
            this.ancho = 200;
            this.alto = 46;
            this.separacion = 6;
            this.fuente = new Font("Segoe UI", 8.5F);
            this.fuenteNegrita = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        }

        // Metodos

        private int AltoDe(int numeroVuelos, int altoVista)
        // devuelve el alto de cada tira: el normal, o menor si no caben todas en la vista
        {
            int disponible = altoVista - 2 * margen - 100;
            int necesario = numeroVuelos * (alto + separacion);
            if (necesario <= disponible || numeroVuelos == 0)
            {
                return alto;
            }
            return Math.Max(24, disponible / numeroVuelos - separacion);
        }

        public int VueloEnPunto(int x, int y, int numeroVuelos, int altoVista)
        // devuelve el indice del vuelo cuya tira contiene el pixel (x, y), o -1 si no hay ninguna
        {
            int altoTira = AltoDe(numeroVuelos, altoVista);
            int i = 0;
            while (i < numeroVuelos)
            {
                int arriba = margen + 40 + i * (altoTira + separacion);
                if (x >= margen && x <= margen + ancho && y >= arriba && y <= arriba + altoTira)
                {
                    return i;
                }
                i++;
            }
            return -1;
        }

        private bool EstaCerca(FlightPlan a, FlightPlan b, double distanciaSeguridad, int separacionVertical)
        // devuelve true si los dos vuelos estan a menos de 1,5 veces la distancia de seguridad y con niveles
        // que se pueden cruzar, aunque todavia no esten en conflicto (aviso en amarillo)
        {
            double dx = a.GetCurrentPosition().GetX() - b.GetCurrentPosition().GetX();
            double dy = a.GetCurrentPosition().GetY() - b.GetCurrentPosition().GetY();
            double distancia = Math.Sqrt(dx * dx + dy * dy);
            return distancia < 1.5 * distanciaSeguridad && Math.Abs(a.GetNivel() - b.GetNivel()) < separacionVertical;
        }

        private int Estado(FlightPlanList vuelos, int i, bool[] enConflicto, double distanciaSeguridad, int separacionVertical)
        // devuelve 2 si el vuelo i esta en conflicto, 1 si esta cerca de otro (aviso) y 0 si esta libre
        {
            if (enConflicto[i])
            {
                return 2;
            }
            int j = 0;
            while (j < vuelos.Numero())
            {
                if (j != i && EstaCerca(vuelos.GetFlightPlan(i), vuelos.GetFlightPlan(j), distanciaSeguridad, separacionVertical))
                {
                    return 1;
                }
                j++;
            }
            return 0;
        }

        private int ContarConflictos(FlightPlanList vuelos, double distanciaSeguridad, int separacionVertical)
        // devuelve cuantas parejas de vuelos estan ahora en conflicto
        {
            int total = 0;
            int i = 0;
            while (i < vuelos.Numero())
            {
                int j = i + 1;
                while (j < vuelos.Numero())
                {
                    if (vuelos.GetFlightPlan(i).EstaEnConflicto(vuelos.GetFlightPlan(j), distanciaSeguridad, separacionVertical))
                    {
                        total++;
                    }
                    j++;
                }
                i++;
            }
            return total;
        }

        public void Dibujar(Graphics g, int anchoVista, int altoVista, FlightPlanList vuelos, bool[] enConflicto,
            FlightPlan seleccionado, double distanciaSeguridad, int separacionVertical, double tiempo)
        // dibuja encima del 3D la insignia de conflictos con el tiempo y una tira translucida por vuelo
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            DibujarInsignia(g, anchoVista, vuelos, enConflicto, distanciaSeguridad, separacionVertical, tiempo);

            int altoTira = AltoDe(vuelos.Numero(), altoVista);
            int i = 0;
            while (i < vuelos.Numero())
            {
                FlightPlan vuelo = vuelos.GetFlightPlan(i);
                int estado = Estado(vuelos, i, enConflicto, distanciaSeguridad, separacionVertical);
                Color borde = Color.FromArgb(46, 160, 67);
                if (estado == 2)
                {
                    borde = Color.FromArgb(220, 38, 38);
                }
                else if (estado == 1)
                {
                    borde = Color.FromArgb(245, 158, 11);
                }

                int arriba = margen + 40 + i * (altoTira + separacion);
                Rectangle tira = new Rectangle(margen, arriba, ancho, altoTira);
                Color fondo = Color.FromArgb(185, 255, 255, 255);
                if (vuelo == seleccionado)
                {
                    fondo = Color.FromArgb(215, 219, 234, 254);
                }
                SolidBrush pincelFondo = new SolidBrush(fondo);
                SolidBrush pincelBorde = new SolidBrush(borde);
                g.FillRectangle(pincelFondo, tira);
                g.FillRectangle(pincelBorde, margen, arriba, 5, altoTira);
                if (vuelo == seleccionado)
                {
                    Pen azul = new Pen(Color.FromArgb(37, 99, 235), 2);
                    g.DrawRectangle(azul, tira);
                    azul.Dispose();
                }

                SolidBrush texto = new SolidBrush(Color.FromArgb(31, 41, 55));
                string datos = vuelo.GetVelocidad().ToString("F0") + " km/h · FL " + vuelo.GetNivel();
                if (altoTira >= 40)
                {
                    g.DrawString(vuelo.GetId(), fuenteNegrita, texto, margen + 12, arriba + 4);
                    g.DrawString(vuelo.GetEmpresa(), fuente, texto, margen + 12, arriba + 22);
                    g.DrawString(datos, fuente, texto, margen + 100, arriba + 4);
                }
                else
                {
                    g.DrawString(vuelo.GetId() + " · " + datos, fuente, texto, margen + 12, arriba + 4);
                }
                pincelFondo.Dispose();
                pincelBorde.Dispose();
                texto.Dispose();
                i++;
            }
        }

        private void DibujarInsignia(Graphics g, int anchoVista, FlightPlanList vuelos, bool[] enConflicto,
            double distanciaSeguridad, int separacionVertical, double tiempo)
        // dibuja arriba la insignia verde "Sin conflictos" o roja "N conflictos · M vuelos" y el tiempo simulado
        {
            int conflictos = ContarConflictos(vuelos, distanciaSeguridad, separacionVertical);
            int implicados = 0;
            int i = 0;
            while (i < enConflicto.Length)
            {
                if (enConflicto[i])
                {
                    implicados++;
                }
                i++;
            }

            string texto = "Sin conflictos";
            Color color = Color.FromArgb(46, 160, 67);
            if (conflictos > 0)
            {
                texto = conflictos + " conflictos · " + implicados + " vuelos";
                if (conflictos == 1)
                {
                    texto = "1 conflicto · " + implicados + " vuelos";
                }
                color = Color.FromArgb(220, 38, 38);
            }

            SizeF medida = g.MeasureString(texto, fuenteNegrita);
            Rectangle insignia = new Rectangle(anchoVista / 2 - (int)medida.Width / 2 - 14, margen, (int)medida.Width + 28, 30);
            SolidBrush pincel = new SolidBrush(Color.FromArgb(225, color));
            g.FillRectangle(pincel, insignia);
            g.DrawString(texto, fuenteNegrita, Brushes.White, insignia.X + 14, insignia.Y + 5);

            string reloj = "Tiempo " + tiempo.ToString("F1") + " min";
            SizeF medidaReloj = g.MeasureString(reloj, fuente);
            Rectangle cajaReloj = new Rectangle(insignia.Right + 8, margen, (int)medidaReloj.Width + 20, 30);
            SolidBrush fondoReloj = new SolidBrush(Color.FromArgb(185, 255, 255, 255));
            g.FillRectangle(fondoReloj, cajaReloj);
            g.DrawString(reloj, fuente, Brushes.Black, cajaReloj.X + 10, cajaReloj.Y + 7);
            pincel.Dispose();
            fondoReloj.Dispose();
        }
    }
}
