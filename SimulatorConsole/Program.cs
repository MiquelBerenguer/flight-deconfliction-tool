using System;
using System.Globalization;
using System.Threading;
using FlightLib;

namespace SimulatorConsole
{
    public class Program
    {
        static void Main(string[] args)
        // version de consola: carga el fichero de vuelos, pide los parametros,
        // avisa de los conflictos y simula paso a paso hasta que todos llegan
        {
            // Decimales siempre con punto, igual que en la version de formularios
            CultureInfo cultura = (CultureInfo)CultureInfo.InvariantCulture.Clone();
            cultura.NumberFormat.NumberGroupSeparator = "";
            Thread.CurrentThread.CurrentCulture = cultura;

            Console.WriteLine("Escribe el nombre del fichero de vuelos");
            string fichero = Console.ReadLine();

            FlightPlanList vuelos = new FlightPlanList();
            int resultado = vuelos.Cargar(fichero);
            if (resultado == -1)
            {
                Console.WriteLine("No se encuentra el fichero " + fichero);
            }
            else if (resultado == -2)
            {
                Console.WriteLine("El fichero no tiene ningun vuelo");
            }
            else if (resultado > 0)
            {
                Console.WriteLine("Error en la linea " + resultado + " del fichero");
            }
            else
            {
                Simulacion simulacion = new Simulacion();
                simulacion.SetVuelos(vuelos);

                try
                {
                    Console.WriteLine("Escribe la distancia de seguridad");
                    double distancia = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine("Escribe el tiempo de ciclo");
                    double ciclo = Convert.ToDouble(Console.ReadLine());

                    if (!simulacion.SetParametros(distancia, ciclo))
                    {
                        Console.WriteLine("La distancia y el ciclo tienen que ser mayores que 0");
                    }
                    else
                    {
                        if (simulacion.AnticipaConflicto())
                        {
                            Console.WriteLine("Habra conflicto");
                        }
                        else
                        {
                            Console.WriteLine("No habra conflicto");
                        }

                        // Simulamos ciclo a ciclo hasta que todos los vuelos llegan
                        while (!simulacion.HaTerminado())
                        {
                            simulacion.Paso();
                            Console.WriteLine("Tiempo: " + simulacion.GetTiempoTranscurrido());
                            int i = 0;
                            while (i < vuelos.Numero())
                            {
                                vuelos.GetFlightPlan(i).EscribeConsola();
                                i++;
                            }
                            if (simulacion.HayConflictoActual())
                            {
                                Console.WriteLine("¡CONFLICTO!");
                            }
                        }
                        Console.WriteLine("Todos los vuelos han llegado");
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("La distancia y el ciclo tienen que ser numeros");
                }
            }
            Console.ReadLine();
        }
    }
}
