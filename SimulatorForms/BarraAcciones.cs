using System;
using System.Drawing;

namespace SimulatorForms
{
    public class BarraAcciones
    {
        // Atributos

        string[] textos; // texto de cada boton, en orden (Auto/Detener y Vista 2D/3D cambian)
        Rectangle[] botones; // donde se dibuja cada boton (se recalcula al dibujar)
        bool[] activos; // si cada boton se puede pulsar
        Rectangle fondo; // la barra entera
        int alto; // alto de la barra
        int margen; // pixeles entre la barra y el borde inferior de la vista
        int separacion; // pixeles entre dos botones
        Font fuente; // letra de los botones

        // Constructores

        public BarraAcciones()
        // prepara los textos de los botones y las medidas de la barra
        {
            this.textos = new string[] { "Paso", "Deshacer", "Auto", "Reiniciar", "Anticipar", "Resolver",
                "Informe", "Distancias", "Guardar", "Vista 2D", "← Inicio" };
            this.botones = new Rectangle[textos.Length];
            this.activos = new bool[textos.Length];
            this.fondo = new Rectangle(0, 0, 0, 0);
            this.alto = 44;
            this.margen = 12;
            this.separacion = 6;
            this.fuente = new Font("Segoe UI", 8.5F);
        }

        // Metodos

        private void Calcular(int anchoVista, int altoVista, bool enMarcha, bool terminado, bool vistaSuperior)
        // coloca la barra centrada abajo y reparte los botones; decide el texto de Auto/Detener y de la vista
        // (vistaSuperior: si ahora se mira desde arriba) y cuales se pueden pulsar
        {
            int n = textos.Length;
            int anchoBoton = Math.Min(92, (anchoVista - 2 * margen - 24 - (n - 1) * separacion) / n);
            int total = n * anchoBoton + (n - 1) * separacion + 24;
            int x0 = (anchoVista - total) / 2;
            fondo = new Rectangle(x0, altoVista - margen - alto, total, alto);

            int i = 0;
            while (i < n)
            {
                botones[i] = new Rectangle(x0 + 12 + i * (anchoBoton + separacion), fondo.Y + 7, anchoBoton, alto - 14);
                activos[i] = true;
                i++;
            }
            if (enMarcha)
            {
                textos[2] = "Detener";
            }
            else
            {
                textos[2] = "Auto";
            }
            if (vistaSuperior)
            {
                textos[9] = "Vista 3D";
            }
            else
            {
                textos[9] = "Vista 2D";
            }
            activos[0] = !terminado;
            activos[2] = enMarcha || !terminado;
        }

        public void Dibujar(Graphics g, int anchoVista, int altoVista, bool enMarcha, bool terminado, bool vistaSuperior)
        // dibuja la barra translucida con sus botones; Auto/Detener va en oscuro como boton principal
        {
            Calcular(anchoVista, altoVista, enMarcha, terminado, vistaSuperior);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            SolidBrush pincelFondo = new SolidBrush(Color.FromArgb(195, 255, 255, 255));
            g.FillRectangle(pincelFondo, fondo);
            pincelFondo.Dispose();

            StringFormat centrado = new StringFormat();
            centrado.Alignment = StringAlignment.Center;
            centrado.LineAlignment = StringAlignment.Center;

            int i = 0;
            while (i < textos.Length)
            {
                Color relleno = Color.FromArgb(235, 241, 245, 249);
                Color letra = Color.FromArgb(31, 41, 55);
                if (i == 2)
                {
                    relleno = Color.FromArgb(235, 30, 41, 59);
                    letra = Color.White;
                }
                if (!activos[i])
                {
                    relleno = Color.FromArgb(120, 226, 232, 240);
                    letra = Color.FromArgb(148, 163, 184);
                }
                SolidBrush pincelBoton = new SolidBrush(relleno);
                SolidBrush pincelLetra = new SolidBrush(letra);
                g.FillRectangle(pincelBoton, botones[i]);
                g.DrawString(textos[i], fuente, pincelLetra, botones[i], centrado);
                pincelBoton.Dispose();
                pincelLetra.Dispose();
                i++;
            }
            centrado.Dispose();
        }

        public int GetArriba()
        // devuelve el pixel donde empieza la barra por arriba (despues de dibujarla)
        {
            return fondo.Y;
        }

        public bool EnBarra(int x, int y)
        // devuelve true si el pixel (x, y) esta dentro de la barra
        {
            return fondo.Contains(x, y);
        }

        public int BotonEnPunto(int x, int y)
        // devuelve el indice del boton activo que contiene el pixel (x, y), o -1 si no hay ninguno
        {
            int i = 0;
            while (i < botones.Length)
            {
                if (activos[i] && botones[i].Contains(x, y))
                {
                    return i;
                }
                i++;
            }
            return -1;
        }
    }
}
