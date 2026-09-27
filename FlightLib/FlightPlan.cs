using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        // Constructures
        public FlightPlan(string id, string empresa, double cpx, double cpy, double fpx, double fpy, double velocidad)
        {
            this.id = id;
            this.empresa = empresa;
            this.posicionInicial = new Position(cpx, cpy);
            this.currentPosition = new Position(cpx, cpy);
            this.finalPosition = new Position(fpx, fpy);
            this.velocidad = velocidad;
        }

        // Metodos

        public string GetId()
        // getter del atributo id
        { return id; }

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

        public Position GetCurrentPosition()
        // getter del atributo currentPosition
        { return currentPosition; }

        public Position GetFinalPosition()
        // getter del atributo finalPosition
        { return finalPosition; }

        public bool HaLlegado()
        // indica si el vuelo ya ha llegado a su posición final
        {
            return currentPosition.Distancia(finalPosition) < 0.0001;
        }

        public void Reiniciar()
        // devuelve el vuelo a su posición inicial, como si no se hubiera movido
        {
            currentPosition = new Position(posicionInicial.GetX(), posicionInicial.GetY());
        }

        public FlightPlan Clonar()
        // crea una copia independiente del vuelo, en su posición inicial
        {
            return new FlightPlan(id, empresa, posicionInicial.GetX(), posicionInicial.GetY(), finalPosition.GetX(), finalPosition.GetY(), velocidad);
        }

        public bool EstaEnConflicto(FlightPlan otro, double distanciaSeguridad)
        // indica si este vuelo y otro están, en este momento, más cerca de lo permitido
        {
            return currentPosition.Distancia(otro.currentPosition) < distanciaSeguridad;
        }

        public void Mover(double tiempo)
        // Mueve el vuelo a la posición correspondiente a viajar durante el tiempo que se recibe como parámetro
        {
            // Si ya hemos llegado al destino, el vuelo no se mueve más
            if (HaLlegado())
            {
                return;
            }

            //Calculamos la distancia recorrida en el tiempo dado
            double distancia = tiempo * this.velocidad / 60;

            //Calculamos las razones trigonométricas
            double hipotenusa = Math.Sqrt((finalPosition.GetX() - currentPosition.GetX()) * (finalPosition.GetX() - currentPosition.GetX()) + (finalPosition.GetY() - currentPosition.GetY()) * (finalPosition.GetY() - currentPosition.GetY()));

            if (distancia >= hipotenusa)
            {
                // Si en este paso llegaríamos más allá del destino, nos quedamos en el destino
                currentPosition = new Position(finalPosition.GetX(), finalPosition.GetY());
            }
            else
            {
                double coseno = (finalPosition.GetX() - currentPosition.GetX()) / hipotenusa;
                double seno = (finalPosition.GetY() - currentPosition.GetY()) / hipotenusa;

                //Caculamos la nueva posición del vuelo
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
            Console.WriteLine("Velocidad: {0}", velocidad);
            Console.WriteLine("Posición actual: ({0},{1})", currentPosition.GetX(), currentPosition.GetY());
            Console.WriteLine("******************************");
        }
    }
}
