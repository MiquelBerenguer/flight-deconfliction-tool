using System;
using System.Collections.Generic;
using System.Text;

namespace FlightLib
{
    public class FlightPlan
    {
        // Atributos

        string id; // identificador
        string empresa; // compañia propietaria del vuelo
        Position posicionInicial; // posicion en la que empezo el vuelo
        Position currentPosition; // posicion actual
        Position finalPosition; // posicion final
        double velocidad;
        double velocidadInicial; // la velocidad con la que se cargo, para saber si se ha cambiado
        int nivel; // nivel de vuelo (FL300 = 30.000 pies)
        int nivelInicial; // el nivel con el que se cargo, para saber si se ha cambiado

        // Constructures
        public FlightPlan(string id, string empresa, double cpx, double cpy, double fpx, double fpy, double velocidad, int nivel)
        // crea un vuelo que empieza en (cpx, cpy), va a (fpx, fpy) con la velocidad y el nivel indicados
        {
            this.id = id;
            this.empresa = empresa;
            this.posicionInicial = new Position(cpx, cpy);
            this.currentPosition = new Position(cpx, cpy);
            this.finalPosition = new Position(fpx, fpy);
            this.velocidad = velocidad;
            this.velocidadInicial = velocidad;
            this.nivel = nivel;
            this.nivelInicial = nivel;
        }

        // Metodos

        public string GetId()
        // getter del atributo id
        { return id; }

        public void SetId(string id)
        // setter del atributo id
        { this.id = id; }

        public string GetEmpresa()
        // getter del atributo empresa
        { return empresa; }

        public void SetEmpresa(string empresa)
        // setter del atributo empresa
        { this.empresa = empresa; }

        public double GetVelocidad()
        // getter del atributo velocidad
        { return velocidad; }

        public void SetVelocidad(double velocidad)
        // setter del atributo velocidad
        { this.velocidad = velocidad; }

        public double GetVelocidadInicial()
        // getter del atributo velocidadInicial
        { return velocidadInicial; }

        public bool HaCambiadoVelocidad()
        // indica si la velocidad actual es distinta de la que tenia al cargarlo
        {
            return velocidad != velocidadInicial;
        }

        public int GetNivel()
        // getter del atributo nivel
        { return nivel; }

        public void SetNivel(int nivel)
        // setter del atributo nivel
        { this.nivel = nivel; }

        public int GetNivelInicial()
        // getter del atributo nivelInicial
        { return nivelInicial; }

        public bool HaCambiadoNivel()
        // indica si el nivel actual es distinto del que tenia al cargarlo
        {
            return nivel != nivelInicial;
        }

        public Position GetPosicionInicial()
        // getter del atributo posicionInicial
        { return posicionInicial; }

        public Position GetCurrentPosition()
        // getter del atributo currentPosition
        { return currentPosition; }

        public void SetCurrentPosition(Position posicion)
        // setter del atributo currentPosition (lo usa deshacer para volver a la posicion anterior)
        { this.currentPosition = posicion; }

        public Position GetFinalPosition()
        // getter del atributo finalPosition
        { return finalPosition; }

        public bool HaLlegado()
        // indica si el vuelo ya ha llegado a su posicion final
        {
            if (currentPosition.GetX() == finalPosition.GetX() && currentPosition.GetY() == finalPosition.GetY())
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public void Reiniciar()
        // devuelve el vuelo a su posicion inicial, como si no se hubiera movido
        {
            currentPosition = new Position(posicionInicial.GetX(), posicionInicial.GetY());
        }

        public int Validar()
        // comprueba los datos del vuelo, igual para el fichero que para el formulario. Devuelve 0 si son correctos,
        // 1 si el identificador esta vacio o tiene espacios, 2 si la compañia esta vacia o tiene espacios,
        // 3 si la velocidad no es mayor que 0, 4 si el nivel es negativo y 5 si el origen es igual al destino
        {
            if (id == "" || id.Contains(" "))
            {
                return 1;
            }
            if (empresa == "" || empresa.Contains(" "))
            {
                return 2;
            }
            if (velocidad <= 0)
            {
                return 3;
            }
            if (nivel < 0)
            {
                return 4;
            }
            if (posicionInicial.GetX() == finalPosition.GetX() && posicionInicial.GetY() == finalPosition.GetY())
            {
                return 5;
            }
            return 0;
        }

        public bool EstaEnConflicto(FlightPlan FlightPlanB, double distanciaSeguridad, int separacionVertical)
        // indica si este vuelo y otro estan en conflicto: mas cerca de la distancia de seguridad en horizontal
        // y con menos niveles de diferencia que la separacion vertical
        {
            bool cercaHorizontal = currentPosition.Distancia(FlightPlanB.currentPosition) < distanciaSeguridad;
            bool cercaVertical = Math.Abs(nivel - FlightPlanB.nivel) < separacionVertical;
            return cercaHorizontal && cercaVertical;
        }

        public void Mover(double tiempo)
        // Mueve el vuelo durante el tiempo que se recibe como parametro
        {
            // Si ya hemos llegado al destino, el vuelo no se mueve mas
            if (HaLlegado())
            {
                return;
            }

            //Calculamos la distancia recorrida en el tiempo dado
            double distancia = tiempo * this.velocidad / 60;

            //Calculamos las razones trigonometricas
            double hipotenusa = Math.Sqrt((finalPosition.GetX() - currentPosition.GetX()) * (finalPosition.GetX() - currentPosition.GetX()) + (finalPosition.GetY() - currentPosition.GetY()) * (finalPosition.GetY() - currentPosition.GetY()));

            if (distancia >= hipotenusa)
            {
                // Si en este paso llegariamos mas alla del destino, nos quedamos en el destino
                currentPosition = new Position(finalPosition.GetX(), finalPosition.GetY());
            }
            else
            {
                double coseno = (finalPosition.GetX() - currentPosition.GetX()) / hipotenusa;
                double seno = (finalPosition.GetY() - currentPosition.GetY()) / hipotenusa;

                //Caculamos la nueva posicion del vuelo
                double x = currentPosition.GetX() + distancia * coseno;
                double y = currentPosition.GetY() + distancia * seno;

                currentPosition = new Position(x, y);
            }
        }

        public void EscribeConsola()
        // escribe en consola los datos del plan de vuelo
        {
            Console.WriteLine("******************************");
            Console.WriteLine("Datos del vuelo: ");
            Console.WriteLine("Identificador: {0}", id);
            Console.WriteLine("Compañia: {0}", empresa);
            Console.WriteLine("Velocidad: {0:F2}", velocidad);
            Console.WriteLine("Posicion actual: ({0:F2},{1:F2})", currentPosition.GetX(), currentPosition.GetY());
            Console.WriteLine("******************************");
        }
    }
}
