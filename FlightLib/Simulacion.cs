// FlightPlan solo sabe cosas de un vuelo (moverse, reiniciar, etc.) y FlightPlanList
// de la lista de vuelos. Aqui junto la lista con la configuracion (tiempo de ciclo y
// distancia de seguridad) y hago la simulacion de todos a la vez.
// Program y los formularios solo piden datos y muestran la interfaz; llaman a esta
// clase, pero la logica de simular no va ahi. Asi no la tengo que copiar en cada boton
// y la consola y los forms pueden usar la misma clase.
// Esta separacion me la sugirio Claude (IA) y la acepte por eso mismo.

using System;
using System.Collections.Generic;

namespace FlightLib
{
    public class Simulacion
    {
        // Atributos

        FlightPlanList vuelos; // los vuelos que se simulan (null hasta que se carga un fichero)
        double distanciaSeguridad; // 0 hasta que el usuario la introduce
        double tiempoCiclo; // 0 hasta que el usuario lo introduce
        int separacionVertical; // en niveles (10 = 1000 pies): dos vuelos mas juntos en nivel estan en conflicto
        double tiempoTranscurrido;
        Stack<List<Position>> pasosAnteriores; // posiciones antes de cada paso, para poder deshacerlo

        // Constructores

        public Simulacion()
        // crea una simulacion vacia: sin vuelos y sin parametros
        {
            this.vuelos = null;
            this.distanciaSeguridad = 0;
            this.tiempoCiclo = 0;
            this.separacionVertical = 10;
            this.tiempoTranscurrido = 0;
            this.pasosAnteriores = new Stack<List<Position>>();
        }

        // Metodos

        public FlightPlanList GetVuelos()
        // getter del atributo vuelos
        { return vuelos; }

        public double GetDistanciaSeguridad()
        // getter del atributo distanciaSeguridad
        { return distanciaSeguridad; }

        public double GetTiempoCiclo()
        // getter del atributo tiempoCiclo
        { return tiempoCiclo; }

        public int GetSeparacionVertical()
        // getter del atributo separacionVertical
        { return separacionVertical; }

        public double GetTiempoTranscurrido()
        // getter del atributo tiempoTranscurrido
        { return tiempoTranscurrido; }

        public void SetVuelos(FlightPlanList vuelos)
        // cambia la lista de vuelos (al cargar un fichero) y empieza la simulacion de cero
        {
            this.vuelos = vuelos;
            this.tiempoTranscurrido = 0;
            pasosAnteriores.Clear();
        }

        public bool SetParametros(double distanciaSeguridad, double tiempoCiclo)
        // cambia la distancia de seguridad y el tiempo de ciclo, dejando la separacion vertical como estaba
        {
            return SetParametros(distanciaSeguridad, tiempoCiclo, separacionVertical);
        }

        public bool SetParametros(double distanciaSeguridad, double tiempoCiclo, int separacionVertical)
        // cambia la distancia de seguridad, el tiempo de ciclo y la separacion vertical.
        // Devuelve false (y no cambia nada) si alguno no es mayor que 0
        {
            if (distanciaSeguridad <= 0 || tiempoCiclo <= 0 || separacionVertical <= 0)
            {
                return false;
            }
            this.distanciaSeguridad = distanciaSeguridad;
            this.tiempoCiclo = tiempoCiclo;
            this.separacionVertical = separacionVertical;

            // Los pasos guardados se hicieron con el ciclo anterior
            pasosAnteriores.Clear();
            return true;
        }

        public bool TieneVuelos()
        // indica si ya se ha cargado una lista de vuelos
        {
            return vuelos != null;
        }

        public bool TieneParametros()
        // indica si ya se han introducido la distancia de seguridad y el tiempo de ciclo
        {
            return distanciaSeguridad > 0 && tiempoCiclo > 0;
        }

        public bool HaTerminado()
        // indica si todos los vuelos han llegado ya a su destino
        {
            return vuelos.HanLlegado(vuelos.Numero());
        }

        public void Paso()
        // avanza la simulacion un ciclo de tiempo, guardando antes las posiciones para poder deshacerlo
        {
            if (!HaTerminado())
            {
                // Mover crea una Position nueva, asi que basta con guardar las referencias actuales
                pasosAnteriores.Push(vuelos.GetPosiciones());
                vuelos.Mover(tiempoCiclo, vuelos.Numero());
                tiempoTranscurrido = tiempoTranscurrido + tiempoCiclo;
            }
        }

        public bool Deshacer()
        // vuelve a las posiciones de antes del ultimo paso.
        // Devuelve false si no hay ningun paso que deshacer
        {
            if (pasosAnteriores.Count == 0)
            {
                return false;
            }
            vuelos.SetPosiciones(pasosAnteriores.Pop());
            tiempoTranscurrido = tiempoTranscurrido - tiempoCiclo;
            return true;
        }

        public bool HayConflictoActual()
        // indica si, en la posicion actual, alguna pareja de vuelos esta en conflicto
        {
            return vuelos.HayConflicto(distanciaSeguridad, separacionVertical, vuelos.Numero());
        }

        public bool[] VuelosEnConflicto()
        // devuelve, para cada vuelo, si ahora mismo esta en conflicto con algun otro
        {
            return vuelos.VuelosEnConflicto(distanciaSeguridad, separacionVertical);
        }

        public void Reiniciar()
        // vuelve a poner todos los vuelos en su posicion inicial
        {
            vuelos.Reiniciar();
            tiempoTranscurrido = 0;
            pasosAnteriores.Clear();
        }

        public bool CambiarVelocidades(double[] velocidades)
        // cambia la velocidad de cada vuelo (una por vuelo, en el orden de la lista) y vuelve a
        // empezar la simulacion, para comprobar desde el principio si sigue habiendo conflicto.
        // Si alguna velocidad no es mayor que 0 no cambia nada y devuelve false
        {
            int i = 0;
            while (i < velocidades.Length)
            {
                if (velocidades[i] <= 0)
                {
                    return false;
                }
                i++;
            }

            i = 0;
            while (i < velocidades.Length)
            {
                vuelos.GetFlightPlan(i).SetVelocidad(velocidades[i]);
                i++;
            }
            Reiniciar();
            return true;
        }

        public bool CambiarNivel(int indice, int nivel)
        // cambia el nivel de un vuelo y vuelve a empezar la simulacion, igual que al cambiar una velocidad.
        // Devuelve false (y no cambia nada) si el vuelo no existe o el nivel es negativo
        {
            if (indice < 0 || indice >= vuelos.Numero() || nivel < 0)
            {
                return false;
            }
            vuelos.GetFlightPlan(indice).SetNivel(nivel);
            Reiniciar();
            return true;
        }

        public bool CambiarNivelesAhora(int[] niveles)
        // cambia el nivel de cada vuelo (uno por vuelo) sin volver al principio: la simulacion sigue desde
        // donde esta. Devuelve false (y no cambia nada) si algun nivel es negativo
        {
            int i = 0;
            while (i < niveles.Length)
            {
                if (niveles[i] < 0)
                {
                    return false;
                }
                i++;
            }

            i = 0;
            while (i < niveles.Length)
            {
                vuelos.GetFlightPlan(i).SetNivel(niveles[i]);
                i++;
            }
            return true;
        }

        public List<FlightPlan> VuelosEnPunto(double x, double y, double radio)
        // devuelve una lista con los vuelos que estan a menos de "radio" del punto clicado
        // (vacia si no hay ninguno, varios si estan uno encima del otro)
        {
            Position punto = new Position(x, y);
            List<FlightPlan> encontrados = new List<FlightPlan>();

            int i = 0;
            while (i < vuelos.Numero())
            {
                if (vuelos.GetFlightPlan(i).GetCurrentPosition().Distancia(punto) <= radio)
                {
                    encontrados.Add(vuelos.GetFlightPlan(i));
                }
                i++;
            }
            return encontrados;
        }

        public bool AnticipaConflicto()
        // simula una copia de los vuelos, sin mover los reales, para saber si
        // en algun momento futuro habra dos vuelos en conflicto
        {
            FlightPlanList copia = vuelos.Copia();
            return ConflictoFuturo(copia, vuelos.Numero());
        }

        private bool ConflictoFuturo(FlightPlanList copia, int numero)
        // mueve los primeros "numero" vuelos de la copia hasta que dos entran en conflicto
        // o todos llegan. Devuelve true si ha habido conflicto
        {
            bool conflicto = copia.HayConflicto(distanciaSeguridad, separacionVertical, numero);
            while (!conflicto && !copia.HanLlegado(numero))
            {
                copia.Mover(tiempoCiclo, numero);
                conflicto = copia.HayConflicto(distanciaSeguridad, separacionVertical, numero);
            }
            return conflicto;
        }

        public double[] RecomendarVelocidades()
        // propone una velocidad para cada vuelo de manera que no haya ningun conflicto.
        // No cambia los vuelos reales: el usuario decide si acepta la propuesta.
        // Vamos vuelo a vuelo: el primero se queda igual y a cada siguiente le buscamos el cambio
        // mas pequeño que lo deja sin conflicto con los anteriores (que ya estan arreglados).
        // Devuelve las velocidades propuestas, o null si no se encuentra solucion
        {
            int n = vuelos.Numero();
            double[] propuesta = new double[n];
            int i = 0;
            while (i < n)
            {
                propuesta[i] = vuelos.GetFlightPlan(i).GetVelocidad();
                i++;
            }

            // Una sola copia para todas las pruebas: antes de cada prueba se reinicia
            FlightPlanList copia = vuelos.Copia();
            bool posible = true;
            int j = 1;
            while (posible && j < n)
            {
                if (ConflictoConVelocidades(copia, propuesta, j + 1))
                {
                    posible = BuscarVelocidad(copia, propuesta, j);
                }
                j++;
            }

            if (!posible)
            {
                return null;
            }
            return propuesta;
        }

        private bool BuscarVelocidad(FlightPlanList copia, double[] propuesta, int j)
        // prueba velocidades para el vuelo j cada vez mas lejos de la suya: 1% mas lenta, 1% mas rapida,
        // 2% mas lenta... asi la primera que funciona es el cambio mas pequeño.
        // Devuelve true si encuentra una (y la deja en propuesta[j]); si no, deja la original
        {
            double original = propuesta[j];
            double paso = original / 100;
            bool encontrada = false;
            int i = 1;

            while (!encontrada && i < 100)
            {
                propuesta[j] = original - i * paso;
                if (!ConflictoConVelocidades(copia, propuesta, j + 1))
                {
                    encontrada = true;
                }
                else
                {
                    propuesta[j] = original + i * paso;
                    if (!ConflictoConVelocidades(copia, propuesta, j + 1))
                    {
                        encontrada = true;
                    }
                }
                i++;
            }

            if (!encontrada)
            {
                propuesta[j] = original;
            }
            return encontrada;
        }

        private bool ConflictoConVelocidades(FlightPlanList copia, double[] velocidades, int numero)
        // pone a los primeros "numero" vuelos de la copia las velocidades indicadas, los devuelve a
        // donde estaban los vuelos reales y dice si entre ellos habra algun conflicto
        {
            int i = 0;
            while (i < numero)
            {
                copia.GetFlightPlan(i).SetVelocidad(velocidades[i]);
                copia.GetFlightPlan(i).Reiniciar();
                i++;
            }
            return ConflictoFuturo(copia, numero);
        }

        public int[] RecomendarNiveles()
        // propone un nivel para cada vuelo de manera que no haya ningun conflicto, con el cambio mas pequeño.
        // Igual que RecomendarVelocidades: vuelo a vuelo, sin mover los vuelos reales.
        // Devuelve los niveles propuestos, o null si no se encuentra solucion
        {
            int n = vuelos.Numero();
            int[] propuesta = new int[n];
            int i = 0;
            while (i < n)
            {
                propuesta[i] = vuelos.GetFlightPlan(i).GetNivel();
                i++;
            }

            FlightPlanList copia = vuelos.Copia();
            bool posible = true;
            int j = 1;
            while (posible && j < n)
            {
                if (ConflictoConNiveles(copia, propuesta, j + 1))
                {
                    posible = BuscarNivel(copia, propuesta, j);
                }
                j++;
            }

            if (!posible)
            {
                return null;
            }
            return propuesta;
        }

        private bool BuscarNivel(FlightPlanList copia, int[] propuesta, int j)
        // prueba niveles a 10, 20, 30... por debajo y por encima del suyo (1 nivel = 100 pies, 10 = 1000 pies).
        // No baja de FL0. Devuelve true si encuentra uno sin conflicto (y lo deja en propuesta[j])
        {
            int original = propuesta[j];
            bool encontrada = false;
            int i = 1;

            while (!encontrada && i <= 30)
            {
                if (original - i * 10 >= 0)
                {
                    propuesta[j] = original - i * 10;
                    encontrada = !ConflictoConNiveles(copia, propuesta, j + 1);
                }
                if (!encontrada)
                {
                    propuesta[j] = original + i * 10;
                    encontrada = !ConflictoConNiveles(copia, propuesta, j + 1);
                }
                i++;
            }

            if (!encontrada)
            {
                propuesta[j] = original;
            }
            return encontrada;
        }

        private bool ConflictoConNiveles(FlightPlanList copia, int[] niveles, int numero)
        // pone a los primeros "numero" vuelos de la copia los niveles indicados, los devuelve a su
        // posicion inicial y dice si entre ellos habra algun conflicto
        {
            int i = 0;
            while (i < numero)
            {
                copia.GetFlightPlan(i).SetNivel(niveles[i]);
                copia.GetFlightPlan(i).Reiniciar();
                i++;
            }
            return ConflictoFuturo(copia, numero);
        }

        public int[] RecomendarNivelesConflicto()
        // propone un nivel nuevo solo para los vuelos que estan ahora en conflicto, desde donde estan
        // (sin volver al principio); los demas se quedan igual. Devuelve un nivel por vuelo, o null si
        // algun vuelo en conflicto no se puede separar
        {
            int n = vuelos.Numero();
            int[] propuesta = new int[n];
            int i = 0;
            while (i < n)
            {
                propuesta[i] = vuelos.GetFlightPlan(i).GetNivel();
                i++;
            }

            bool[] enConflicto = vuelos.VuelosEnConflicto(distanciaSeguridad, separacionVertical);
            FlightPlanList copia = vuelos.Copia();
            int j = 0;
            while (j < n)
            {
                // Si al cambiar el otro vuelo de la pareja este ya queda libre, no lo tocamos
                if (enConflicto[j] && ConflictoDeVuelo(copia, propuesta, j))
                {
                    BuscarNivelVuelo(copia, propuesta, j);
                }
                j++;
            }

            j = 0;
            while (j < n)
            {
                if (enConflicto[j] && ConflictoDeVuelo(copia, propuesta, j))
                {
                    return null;
                }
                j++;
            }
            return propuesta;
        }

        private bool BuscarNivelVuelo(FlightPlanList copia, int[] propuesta, int j)
        // prueba niveles a 10, 20, 30... por debajo y por encima del suyo hasta que el vuelo j no tiene
        // conflicto con nadie desde ahora hasta el final. Devuelve true si lo encuentra (y lo deja en propuesta[j])
        {
            int original = propuesta[j];
            bool encontrada = false;
            int i = 1;

            while (!encontrada && i <= 30)
            {
                if (original - i * 10 >= 0)
                {
                    propuesta[j] = original - i * 10;
                    encontrada = !ConflictoDeVuelo(copia, propuesta, j);
                }
                if (!encontrada)
                {
                    propuesta[j] = original + i * 10;
                    encontrada = !ConflictoDeVuelo(copia, propuesta, j);
                }
                i++;
            }

            if (!encontrada)
            {
                propuesta[j] = original;
            }
            return encontrada;
        }

        private bool ConflictoDeVuelo(FlightPlanList copia, int[] niveles, int vuelo)
        // pone a la copia los niveles indicados, la devuelve a donde estan ahora los vuelos reales y dice
        // si el vuelo indicado estara en conflicto con alguno, desde ahora hasta que todos lleguen
        {
            int n = copia.Numero();
            int i = 0;
            while (i < n)
            {
                copia.GetFlightPlan(i).SetNivel(niveles[i]);
                copia.GetFlightPlan(i).Reiniciar();
                i++;
            }

            bool conflicto = copia.VuelosEnConflicto(distanciaSeguridad, separacionVertical)[vuelo];
            while (!conflicto && !copia.HanLlegado(n))
            {
                copia.Mover(tiempoCiclo, n);
                conflicto = copia.VuelosEnConflicto(distanciaSeguridad, separacionVertical)[vuelo];
            }
            return conflicto;
        }
    }
}
