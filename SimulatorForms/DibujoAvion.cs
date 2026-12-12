using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;

namespace SimulatorForms
{
    public class DibujoAvion
    {
        // Atributos

        PointF[] contorno; // silueta de un avion visto desde arriba, con el morro hacia arriba y centrada en (0,0)

        // Constructores

        public DibujoAvion()
        // crea la silueta del avion (medio ancho de 15 unidades)
        {
            contorno = new PointF[] {
                new PointF(0, -15), new PointF(2.5F, -8), new PointF(2.5F, -3),
                new PointF(15, 4), new PointF(15, 7), new PointF(2.5F, 3),
                new PointF(2.5F, 9), new PointF(6, 12), new PointF(6, 14),
                new PointF(0, 12.5F), new PointF(-6, 14), new PointF(-6, 12),
                new PointF(-2.5F, 9), new PointF(-2.5F, 3), new PointF(-15, 7),
                new PointF(-15, 4), new PointF(-2.5F, -3), new PointF(-2.5F, -8) };
        }

        // Metodos

        public PointF[] GetPuntos(float escala)
        // devuelve los puntos de la silueta multiplicados por la escala (para dibujarla en otras vistas)
        {
            PointF[] resultado = new PointF[contorno.Length];
            for (int i = 0; i < contorno.Length; i++)
            {
                resultado[i] = new PointF(contorno[i].X * escala, contorno[i].Y * escala);
            }
            return resultado;
        }

        public void Dibujar(Graphics g, Brush pincel, float x, float y, float escala, float rumbo)
        // dibuja el avion centrado en (x,y); rumbo son los grados hacia donde apunta el morro
        // (0 = derecha, 90 = abajo, como en pantalla)
        {
            GraphicsState estado = g.Save();
            g.TranslateTransform(x, y);
            g.RotateTransform(rumbo + 90);
            g.ScaleTransform(escala, escala);
            g.FillPolygon(pincel, contorno);
            g.Restore(estado);
        }
    }
}
