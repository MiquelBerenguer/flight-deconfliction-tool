using System;
using System.Collections.Generic;
using System.IO;

namespace FlightLib
{
    public class Mapa
    {
        // Atributos

        List<Position> frontera; // puntos del contorno de Catalunya, en orden, en km
        List<Position> lugares; // posicion de cada ciudad, aeropuerto o nombre de region
        List<string> nombres; // nombre de cada lugar
        List<string> tipos; // tipo de cada lugar: C ciudad, A aeropuerto, R region vecina o mar

        // Constructores

        public Mapa()
        // crea un mapa vacio
        {
            this.frontera = new List<Position>();
            this.lugares = new List<Position>();
            this.nombres = new List<string>();
            this.tipos = new List<string>();
        }

        // Metodos

        public int Cargar(string fichero)
        // lee el mapa de un fichero de texto: "P x y" es un punto del contorno y "C|A|R nombre x y" un lugar;
        // las lineas que empiezan por # se saltan. Devuelve 0 si todo va bien, -1 si el fichero no existe
        // o el numero de la primera linea que esta mal (en ese caso el mapa se queda vacio)
        {
            if (!File.Exists(fichero))
            {
                return -1;
            }

            StreamReader lector = new StreamReader(fichero);
            int numeroLinea = 0;
            int error = 0;
            string linea = lector.ReadLine();
            while (linea != null && error == 0)
            {
                numeroLinea++;
                if (linea.Trim() != "" && !linea.StartsWith("#") && !AñadirLinea(linea.Trim()))
                {
                    error = numeroLinea;
                }
                linea = lector.ReadLine();
            }
            lector.Close();

            if (error != 0)
            {
                frontera.Clear();
                lugares.Clear();
                nombres.Clear();
                tipos.Clear();
            }
            return error;
        }

        private bool AñadirLinea(string linea)
        // añade el punto o el lugar descrito en una linea. Devuelve false si la linea esta mal
        {
            string[] trozos = linea.Split(' ');
            try
            {
                if (trozos[0] == "P" && trozos.Length == 3)
                {
                    frontera.Add(new Position(Convert.ToDouble(trozos[1]), Convert.ToDouble(trozos[2])));
                    return true;
                }
                if ((trozos[0] == "C" || trozos[0] == "A" || trozos[0] == "R") && trozos.Length == 4)
                {
                    lugares.Add(new Position(Convert.ToDouble(trozos[2]), Convert.ToDouble(trozos[3])));
                    nombres.Add(trozos[1].Replace('_', ' '));
                    tipos.Add(trozos[0]);
                    return true;
                }
                return false;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        public int NumeroPuntosFrontera()
        // devuelve cuantos puntos tiene el contorno (0 si no se ha cargado)
        {
            return frontera.Count;
        }

        public Position GetPuntoFrontera(int i)
        // devuelve el punto i del contorno
        {
            return frontera[i];
        }

        public int NumeroLugares()
        // devuelve cuantos lugares con nombre hay
        {
            return lugares.Count;
        }

        public Position GetLugar(int i)
        // devuelve la posicion del lugar i
        {
            return lugares[i];
        }

        public string GetNombre(int i)
        // devuelve el nombre del lugar i
        {
            return nombres[i];
        }

        public string GetTipo(int i)
        // devuelve el tipo del lugar i: C ciudad, A aeropuerto o R region
        {
            return tipos[i];
        }

        public double[] GetLimites()
        // devuelve {minX, minY, maxX, maxY} del contorno; el mapa debe tener algun punto
        {
            double[] limites = new double[] { frontera[0].GetX(), frontera[0].GetY(), frontera[0].GetX(), frontera[0].GetY() };
            int i = 1;
            while (i < frontera.Count)
            {
                limites[0] = Math.Min(limites[0], frontera[i].GetX());
                limites[1] = Math.Min(limites[1], frontera[i].GetY());
                limites[2] = Math.Max(limites[2], frontera[i].GetX());
                limites[3] = Math.Max(limites[3], frontera[i].GetY());
                i++;
            }
            return limites;
        }

        public bool Cubre(FlightPlanList vuelos, double margen)
        // indica si el origen y el destino de todos los vuelos caen dentro del rectangulo del mapa ampliado margen km
        {
            if (frontera.Count == 0)
            {
                return false;
            }
            double[] limites = GetLimites();
            int i = 0;
            while (i < vuelos.Numero())
            {
                Position inicio = vuelos.GetFlightPlan(i).GetPosicionInicial();
                Position fin = vuelos.GetFlightPlan(i).GetFinalPosition();
                if (!Dentro(inicio, limites, margen) || !Dentro(fin, limites, margen))
                {
                    return false;
                }
                i++;
            }
            return true;
        }

        private bool Dentro(Position punto, double[] limites, double margen)
        // indica si el punto cae dentro de los limites ampliados margen km
        {
            return punto.GetX() >= limites[0] - margen && punto.GetY() >= limites[1] - margen &&
                punto.GetX() <= limites[2] + margen && punto.GetY() <= limites[3] + margen;
        }
    }
}
