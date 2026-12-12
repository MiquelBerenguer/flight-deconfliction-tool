using System;
using System.Collections.Generic;
using System.IO;

namespace FlightLib
{
    public class FlightPlanList
    {
        // Atributos

        List<FlightPlan> vuelos; // los planes de vuelo que hay en el espacio aereo

        // Constructores

        public FlightPlanList()
        // crea una lista de vuelos vacia
        {
            vuelos = new List<FlightPlan>();
        }

        // Metodos

        public int Numero()
        // devuelve cuantos vuelos hay en la lista
        {
            return vuelos.Count;
        }

        public FlightPlan GetFlightPlan(int i)
        // devuelve el vuelo de la posicion i, o null si esa posicion no existe
        {
            if (i >= 0 && i < vuelos.Count)
            {
                return vuelos[i];
            }
            else
            {
                return null;
            }
        }

        public FlightPlan BuscarVuelo(string id)
        // devuelve el vuelo con ese identificador, o null si no esta en la lista
        {
            int i = 0;
            while (i < vuelos.Count)
            {
                if (vuelos[i].GetId() == id)
                {
                    return vuelos[i];
                }
                i++;
            }
            return null;
        }

        public int Añadir(FlightPlan vuelo)
        // añade un vuelo al final de la lista.
        // Devuelve 0 si se ha añadido y -1 si ya habia un vuelo con el mismo identificador
        {
            if (BuscarVuelo(vuelo.GetId()) != null)
            {
                return -1;
            }
            vuelos.Add(vuelo);
            return 0;
        }

        public int Cargar(string fichero)
        // lee los vuelos de un fichero de texto, uno por linea: ID Compañia X0 Y0 X1 Y1 Velocidad [Nivel].
        // Devuelve 0 si todo va bien, -1 si el fichero no existe, -2 si no tiene ningun vuelo,
        // o el numero de la primera linea que esta mal (formato, numeros, velocidad o ID repetido)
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

                // Las lineas en blanco (por ejemplo al final del fichero) no cuentan
                if (linea.Trim() != "")
                {
                    if (!AñadirLinea(linea))
                    {
                        error = numeroLinea;
                    }
                }
                linea = lector.ReadLine();
            }
            lector.Close();

            if (error == 0 && vuelos.Count == 0)
            {
                error = -2;
            }
            return error;
        }

        private bool AñadirLinea(string linea)
        // crea el vuelo descrito en una linea del fichero y lo añade.
        // Devuelve false si la linea esta mal: no tiene 7 u 8 datos, algun numero no lo es,
        // la velocidad no es mayor que 0, el nivel es negativo, el origen es igual al destino o el ID esta repetido
        {
            string[] trozos = linea.Trim().Split(' ');
            if (trozos.Length != 7 && trozos.Length != 8)
            {
                return false;
            }

            try
            {
                double x0 = Convert.ToDouble(trozos[2]);
                double y0 = Convert.ToDouble(trozos[3]);
                double x1 = Convert.ToDouble(trozos[4]);
                double y1 = Convert.ToDouble(trozos[5]);
                double velocidad = Convert.ToDouble(trozos[6]);

                // Sin nivel en el fichero, el vuelo va a FL300
                int nivel = 300;
                if (trozos.Length == 8)
                {
                    nivel = Convert.ToInt32(trozos[7]);
                }

                if (velocidad <= 0 || nivel < 0 || (x0 == x1 && y0 == y1))
                {
                    return false;
                }

                FlightPlan vuelo = new FlightPlan(trozos[0], trozos[1], x0, y0, x1, y1, velocidad, nivel);
                return Añadir(vuelo) == 0;
            }
            catch (FormatException)
            {
                return false;
            }
            catch (OverflowException)
            {
                return false;
            }
        }

        public void Guardar(string fichero)
        // escribe los vuelos en un fichero con el mismo formato que Cargar, pero con la posicion
        // actual como posicion inicial: al volver a cargarlo se sigue desde donde se dejo
        {
            StreamWriter escritor = new StreamWriter(fichero);
            foreach (FlightPlan vuelo in vuelos)
            {
                escritor.WriteLine(vuelo.GetId() + " " + vuelo.GetEmpresa() + " " +
                    vuelo.GetCurrentPosition().GetX() + " " + vuelo.GetCurrentPosition().GetY() + " " +
                    vuelo.GetFinalPosition().GetX() + " " + vuelo.GetFinalPosition().GetY() + " " +
                    vuelo.GetVelocidad() + " " + vuelo.GetNivel());
            }
            escritor.Close();
        }

        public List<FlightPlan> VuelosConCambios()
        // devuelve los vuelos cuya velocidad o nivel son distintos de los que tenian al cargar el fichero
        {
            List<FlightPlan> cambiados = new List<FlightPlan>();
            foreach (FlightPlan vuelo in vuelos)
            {
                if (vuelo.HaCambiadoVelocidad() || vuelo.HaCambiadoNivel())
                {
                    cambiados.Add(vuelo);
                }
            }
            return cambiados;
        }

        public List<FlightPlan> VuelosConCambioNivel()
        // devuelve los vuelos cuyo nivel es distinto del que tenian al cargar el fichero
        {
            List<FlightPlan> cambiados = new List<FlightPlan>();
            foreach (FlightPlan vuelo in vuelos)
            {
                if (vuelo.HaCambiadoNivel())
                {
                    cambiados.Add(vuelo);
                }
            }
            return cambiados;
        }

        public bool UsaCompania(string nombre)
        // indica si algun vuelo de la lista es de la compañia indicada (sin mirar mayusculas)
        {
            foreach (FlightPlan vuelo in vuelos)
            {
                if (vuelo.GetEmpresa().ToUpper() == nombre.ToUpper())
                {
                    return true;
                }
            }
            return false;
        }

        public List<string> CompaniasNoRegistradas(CompaniaList companias)
        // devuelve, sin repetir, las compañias de los vuelos que no estan en la lista recibida
        {
            List<string> noRegistradas = new List<string>();
            foreach (FlightPlan vuelo in vuelos)
            {
                if (companias.BuscarCompania(vuelo.GetEmpresa()) == null && !noRegistradas.Contains(vuelo.GetEmpresa()))
                {
                    noRegistradas.Add(vuelo.GetEmpresa());
                }
            }
            return noRegistradas;
        }

        public void GuardarCambios(string fichero, CompaniaList companias)
        // escribe en un fichero cada cambio de velocidad o de nivel con el telefono y el email de la compañia,
        // para poder avisarla. Si la compañia no esta en la base de datos lo indica
        {
            StreamWriter escritor = new StreamWriter(fichero);
            escritor.WriteLine("INFORME DE CAMBIOS");
            escritor.WriteLine();
            foreach (FlightPlan vuelo in VuelosConCambios())
            {
                escritor.WriteLine("Vuelo " + vuelo.GetId() + " (" + vuelo.GetEmpresa() + "): " + TextoCambios(vuelo));

                Compania compania = companias.BuscarCompania(vuelo.GetEmpresa());
                if (compania == null)
                {
                    escritor.WriteLine("    Compañía no registrada en la base de datos: sin datos de contacto");
                }
                else
                {
                    escritor.WriteLine("    Teléfono: " + compania.GetTelefono() + "    Email: " + compania.GetEmail());
                }
            }
            escritor.Close();
        }

        private string TextoCambios(FlightPlan vuelo)
        // devuelve el cambio del vuelo como "velocidad antes -> despues" y/o "nivel FLantes -> FLdespues"
        {
            string texto = "";
            if (vuelo.HaCambiadoVelocidad())
            {
                texto = "velocidad " + vuelo.GetVelocidadInicial().ToString("F2") + " -> " + vuelo.GetVelocidad().ToString("F2");
            }
            if (vuelo.HaCambiadoNivel())
            {
                if (texto != "")
                {
                    texto = texto + ", ";
                }
                texto = texto + "nivel FL" + vuelo.GetNivelInicial() + " -> FL" + vuelo.GetNivel();
            }
            return texto;
        }

        public FlightPlanList Copia()
        // devuelve una lista nueva con una copia de cada vuelo que empieza en su posicion actual.
        // Sirve para anticipar conflictos sin mover los vuelos reales
        {
            FlightPlanList copia = new FlightPlanList();
            foreach (FlightPlan vuelo in vuelos)
            {
                copia.vuelos.Add(new FlightPlan(vuelo.GetId(), vuelo.GetEmpresa(),
                    vuelo.GetCurrentPosition().GetX(), vuelo.GetCurrentPosition().GetY(),
                    vuelo.GetFinalPosition().GetX(), vuelo.GetFinalPosition().GetY(),
                    vuelo.GetVelocidad(), vuelo.GetNivel()));
            }
            return copia;
        }

        public void Mover(double tiempo, int numero)
        // mueve durante el tiempo indicado los primeros "numero" vuelos de la lista
        {
            int i = 0;
            while (i < numero)
            {
                vuelos[i].Mover(tiempo);
                i++;
            }
        }

        public bool HanLlegado(int numero)
        // indica si los primeros "numero" vuelos de la lista han llegado todos a su destino
        {
            int i = 0;
            while (i < numero)
            {
                if (!vuelos[i].HaLlegado())
                {
                    return false;
                }
                i++;
            }
            return true;
        }

        public bool HayConflicto(double distanciaSeguridad, int separacionVertical, int numero)
        // indica si alguna pareja de entre los primeros "numero" vuelos esta en conflicto ahora mismo.
        // Cada pareja se mira una sola vez (j > i) y paramos en el primer conflicto
        {
            int i = 0;
            while (i < numero - 1)
            {
                int j = i + 1;
                while (j < numero)
                {
                    if (vuelos[i].EstaEnConflicto(vuelos[j], distanciaSeguridad, separacionVertical))
                    {
                        return true;
                    }
                    j++;
                }
                i++;
            }
            return false;
        }

        public bool[] VuelosEnConflicto(double distanciaSeguridad, int separacionVertical)
        // devuelve, para cada vuelo de la lista, si esta en conflicto con algun otro ahora mismo
        {
            bool[] enConflicto = new bool[vuelos.Count];
            int i = 0;
            while (i < vuelos.Count - 1)
            {
                int j = i + 1;
                while (j < vuelos.Count)
                {
                    if (vuelos[i].EstaEnConflicto(vuelos[j], distanciaSeguridad, separacionVertical))
                    {
                        enConflicto[i] = true;
                        enConflicto[j] = true;
                    }
                    j++;
                }
                i++;
            }
            return enConflicto;
        }

        public void Reiniciar()
        // devuelve todos los vuelos a su posicion inicial
        {
            foreach (FlightPlan vuelo in vuelos)
            {
                vuelo.Reiniciar();
            }
        }

        public List<Position> GetPosiciones()
        // devuelve la posicion actual de cada vuelo, en el mismo orden que la lista
        {
            List<Position> posiciones = new List<Position>();
            foreach (FlightPlan vuelo in vuelos)
            {
                posiciones.Add(vuelo.GetCurrentPosition());
            }
            return posiciones;
        }

        public void SetPosiciones(List<Position> posiciones)
        // pone a cada vuelo la posicion que le toca de la lista recibida (la de GetPosiciones)
        {
            int i = 0;
            while (i < vuelos.Count)
            {
                vuelos[i].SetCurrentPosition(posiciones[i]);
                i++;
            }
        }
    }
}
