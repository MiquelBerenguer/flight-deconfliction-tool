using System;

namespace FlightLib
{
    public class Proyeccion3D
    {
        // Atributos

        double giro; // angulo (radianes) con el que se gira la vista alrededor del eje vertical
        double inclinacion; // angulo de la camara: PI/2 mira desde arriba (vista clasica), 0 de lado
        double zoom; // factor de acercamiento elegido por el usuario
        double escalaBase; // pixeles por unidad del espacio aereo con zoom 1
        double centroX; // punto del espacio que se dibuja en el centro de la pantalla
        double centroY;
        double centroZ;
        double pantallaX; // centro de la pantalla, en pixeles
        double pantallaY;

        // Constructores

        public Proyeccion3D()
        // empieza con una vista inclinada, con zoom 1 y todo en el origen
        {
            giro = -0.6;
            inclinacion = 0.9;
            zoom = 1;
            escalaBase = 1;
            centroX = 0;
            centroY = 0;
            centroZ = 0;
            pantallaX = 0;
            pantallaY = 0;
        }

        // Metodos

        public double GetGiro()
        // devuelve el giro actual de la vista
        {
            return giro;
        }

        public double GetInclinacion()
        // devuelve la inclinacion actual de la camara
        {
            return inclinacion;
        }

        public double GetZoom()
        // devuelve el zoom actual
        {
            return zoom;
        }

        public void SetZoom(double zoom)
        // fija el zoom, siempre entre 0.2 y 20
        {
            this.zoom = Math.Max(0.2, Math.Min(20, zoom));
        }

        public void SetCentro(double x, double y, double z)
        // fija el punto del espacio que queda en el centro de la pantalla
        {
            centroX = x;
            centroY = y;
            centroZ = z;
        }

        public void SetPantalla(double centroPantallaX, double centroPantallaY, double escalaBase)
        // fija el centro de la pantalla en pixeles y los pixeles por unidad con zoom 1
        {
            pantallaX = centroPantallaX;
            pantallaY = centroPantallaY;
            this.escalaBase = escalaBase;
        }

        public void Girar(double deltaGiro, double deltaInclinacion)
        // gira la vista; la inclinacion se limita entre de lado (0) y desde arriba (PI/2)
        {
            giro = giro + deltaGiro;
            inclinacion = Math.Max(0, Math.Min(Math.PI / 2, inclinacion + deltaInclinacion));
        }

        public void VistaSuperior()
        // mira desde arriba y sin giro: es la vista plana clasica
        {
            giro = 0;
            inclinacion = Math.PI / 2;
        }

        public void VistaInicial()
        // vista con la que empieza: un poco por encima del suelo y algo girada, se ven el mapa y los niveles de vuelo
        {
            giro = -0.25;
            inclinacion = 0.3;
        }

        public bool EsVistaSuperior()
        // indica si la vista es la superior
        {
            return giro == 0 && inclinacion == Math.PI / 2;
        }

        public double[] Proyectar(double x, double y, double z)
        // pasa un punto del espacio (x, y, altura z) a pixeles. Devuelve {pixelX, pixelY, profundidad};
        // cuanto mayor es la profundidad, mas cerca de la camara esta el punto
        {
            double dx = x - centroX;
            double dy = y - centroY;
            double dz = z - centroZ;

            // Giro alrededor del eje vertical
            double x1 = dx * Math.Cos(giro) - dy * Math.Sin(giro);
            double y1 = dx * Math.Sin(giro) + dy * Math.Cos(giro);

            // Inclinacion de la camara: con PI/2 la altura no se ve
            double sx = x1;
            double sy = y1 * Math.Sin(inclinacion) - dz * Math.Cos(inclinacion);
            double profundidad = y1 * Math.Cos(inclinacion) + dz * Math.Sin(inclinacion);

            double factor = escalaBase * zoom;
            double[] resultado = new double[3];
            resultado[0] = pantallaX + sx * factor;
            resultado[1] = pantallaY + sy * factor;
            resultado[2] = profundidad;
            return resultado;
        }
    }
}
