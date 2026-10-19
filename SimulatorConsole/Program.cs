using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FlightLib;

namespace SimulatorConsole
{
    public class Program
    {
        static FlightPlan LeerVuelo()
        // pide por consola los datos de un vuelo y lo crea
        {
            Console.WriteLine("Escribe el identificador");
            string identificador = Console.ReadLine();

            Console.WriteLine("Escribe la compañia");
            string empresa = Console.ReadLine();

            Console.WriteLine("Escribe la velocidad");
            double velocidad = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Escribe las coordenadas de la posicion inicial, separadas por un blanco");
            string linea = Console.ReadLine();
            string[] trozos = linea.Split(' ');
            double ix = Convert.ToDouble(trozos[0]);
            double iy = Convert.ToDouble(trozos[1]);

            Console.WriteLine("Escribe las coordenadas de la posicion final, separadas por un blanco");
            linea = Console.ReadLine();
            trozos = linea.Split(' ');
            double fx = Convert.ToDouble(trozos[0]);
            double fy = Convert.ToDouble(trozos[1]);

            return new FlightPlan(identificador, empresa, ix, iy, fx, fy, velocidad);
        }

        static void Main(string[] args)
        {
            Console.WriteLine("--- Vuelo A ---");
            FlightPlan vueloA = LeerVuelo();

            Console.WriteLine("--- Vuelo B ---");
            FlightPlan vueloB = LeerVuelo();

            Console.WriteLine("Escribe la distancia de seguridad");
            double distancia = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Escribe el tiempo de ciclo");
            double ciclo = Convert.ToDouble(Console.ReadLine());

            Simulacion simulacion = new Simulacion(vueloA, vueloB, distancia, ciclo);

            // Antes de empezar miramos si habra conflicto y, si el usuario quiere, lo resolvemos
            if (simulacion.AnticipaConflicto())
            {
                Console.WriteLine("Habra conflicto. ¿Quieres cambiar la velocidad del vuelo B? (s/n)");
                if (Console.ReadLine() == "s")
                {
                    if (simulacion.ResolverConflicto())
                    {
                        Console.WriteLine("Nueva velocidad del vuelo B: " + vueloB.GetVelocidad());
                    }
                    else
                    {
                        Console.WriteLine("No se ha podido resolver el conflicto");
                    }
                }
            }
            else
            {
                Console.WriteLine("No habra conflicto");
            }

            // Simulamos ciclo a ciclo hasta que los dos vuelos llegan
            while (!simulacion.HaTerminado())
            {
                simulacion.Paso();
                Console.WriteLine("Tiempo: " + simulacion.GetTiempoTranscurrido());
                vueloA.EscribeConsola();
                vueloB.EscribeConsola();
                if (simulacion.HayConflictoActual())
                {
                    Console.WriteLine("¡CONFLICTO!");
                }
            }

            Console.WriteLine("Los dos vuelos han llegado");
            Console.ReadLine();
        }
    }
}
