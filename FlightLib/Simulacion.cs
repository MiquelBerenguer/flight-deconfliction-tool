// FlightPlan solo sabe cosas de un vuelo (moverse, reiniciar, etc.).
// Aqui no hace falta duplicar esas funciones: las llamo dos veces (vuelo A y vuelo B)
// y junto con la configuracion (tiempo de ciclo y distancia de seguridad) hago la
// simulacion de los dos a la vez.
// Program y los formularios solo piden datos y muestran la interfaz; llaman a esta
// clase, pero la logica de simular no va ahi. Asi no la tengo que copiar en cada boton
// y la consola y los forms pueden usar la misma clase.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FlightLib
{
    public class Simulacion
    {
        // Atributos

        FlightPlan vueloA;
        FlightPlan vueloB;
        double distanciaSeguridad;
        double tiempoCiclo;
        double tiempoTranscurrido;

        // Constructores

        public Simulacion(FlightPlan vueloA, FlightPlan vueloB, double distanciaSeguridad, double tiempoCiclo)
        {
            this.vueloA = vueloA;
            this.vueloB = vueloB;
            this.distanciaSeguridad = distanciaSeguridad;
            this.tiempoCiclo = tiempoCiclo;
            this.tiempoTranscurrido = 0;
        }

        // Metodos

        public static bool DatosCorrectos(double velocidadA, double velocidadB, double distanciaSeguridad, double tiempoCiclo)
        // indica si los datos son validos: velocidades, distancia de seguridad y ciclo mayores que 0.
        // Es static porque se llama antes de crear la simulacion (todavia no hay objeto)
        {
            return velocidadA > 0 && velocidadB > 0 && distanciaSeguridad > 0 && tiempoCiclo > 0;
        }

        public FlightPlan GetVueloA()
        // getter del atributo vueloA
        { return vueloA; }

        public FlightPlan GetVueloB()
        // getter del atributo vueloB
        { return vueloB; }

        public double GetDistanciaSeguridad()
        // getter del atributo distanciaSeguridad
        { return distanciaSeguridad; }

        public double GetTiempoCiclo()
        // getter del atributo tiempoCiclo
        { return tiempoCiclo; }

        public double GetTiempoTranscurrido()
        // getter del atributo tiempoTranscurrido
        { return tiempoTranscurrido; }

        public bool HaTerminado()
        // indica si los dos vuelos han llegado ya a su destino
        {
            return vueloA.HaLlegado() && vueloB.HaLlegado();
        }

        public void Paso()
        // avanza la simulacion un ciclo de tiempo
        {
            if (!HaTerminado())
            {
                vueloA.Mover(tiempoCiclo);
                vueloB.Mover(tiempoCiclo);
                tiempoTranscurrido = tiempoTranscurrido + tiempoCiclo;
            }
        }

        public bool HayConflictoActual()
        // indica si, en la posicion actual, los dos vuelos estan en conflicto
        {
            return vueloA.EstaEnConflicto(vueloB, distanciaSeguridad);
        }

        public void Reiniciar()
        // vuelve a poner los dos vuelos en su posicion inicial
        {
            vueloA.Reiniciar();
            vueloB.Reiniciar();
            tiempoTranscurrido = 0;
        }

        public bool CambiarVelocidades(double velocidadA, double velocidadB)
        // cambia la velocidad de los dos vuelos y vuelve a empezar la simulacion,
        // para comprobar desde el principio si con las nuevas velocidades hay conflicto.
        // Si solo se quiere cambiar un vuelo, al otro se le pasa la velocidad que ya tenia.
        // Si alguna velocidad no es mayor que 0 no cambia nada y devuelve false
        {
            if (!DatosCorrectos(velocidadA, velocidadB, distanciaSeguridad, tiempoCiclo))
            {
                return false;
            }

            vueloA.SetVelocidad(velocidadA);
            vueloB.SetVelocidad(velocidadB);
            Reiniciar();
            return true;
        }

        public List<FlightPlan> VuelosEnPunto(double x, double y, double radio)
        // devuelve una lista con los vuelos que hay donde se ha clicado:
        // vacia, uno solo, o los dos si estan uno encima del otro
        {
            Position punto = new Position(x, y);
            List<FlightPlan> vuelos = new List<FlightPlan>();

            if (vueloA.GetCurrentPosition().Distancia(punto) <= radio)
            {
                vuelos.Add(vueloA);
            }
            if (vueloB.GetCurrentPosition().Distancia(punto) <= radio)
            {
                vuelos.Add(vueloB);
            }

            return vuelos;
        }

        public bool AnticipaConflicto()
        // simula el vuelo de dos copias de los vuelos, sin mover los vuelos reales,
        // para saber si en algun momento futuro estaran en conflicto
        {
            // Creamos dos vuelos nuevos con los mismos datos que los reales,
            // empezando desde donde estan ahora mismo
            FlightPlan copiaA = new FlightPlan(vueloA.GetId(), vueloA.GetEmpresa(),
                vueloA.GetCurrentPosition().GetX(), vueloA.GetCurrentPosition().GetY(),
                vueloA.GetFinalPosition().GetX(), vueloA.GetFinalPosition().GetY(),
                vueloA.GetVelocidad());
            FlightPlan copiaB = new FlightPlan(vueloB.GetId(), vueloB.GetEmpresa(),
                vueloB.GetCurrentPosition().GetX(), vueloB.GetCurrentPosition().GetY(),
                vueloB.GetFinalPosition().GetX(), vueloB.GetFinalPosition().GetY(),
                vueloB.GetVelocidad());

            // Empezamos mirando si ya estan en conflicto ahora mismo
            bool conflicto = copiaA.EstaEnConflicto(copiaB, distanciaSeguridad);

            while (!conflicto && !(copiaA.HaLlegado() && copiaB.HaLlegado()))
            {
                copiaA.Mover(tiempoCiclo);
                copiaB.Mover(tiempoCiclo);

                if (copiaA.EstaEnConflicto(copiaB, distanciaSeguridad))
                {
                    conflicto = true;
                }
            }

            return conflicto;
        }

        public bool ResolverConflicto()
        // cambia la velocidad del vuelo B lo minimo posible para que no haya conflicto.
        // Devuelve true si lo consigue; si no, deja la velocidad como estaba y devuelve false
        {
            double velocidadOriginal = vueloB.GetVelocidad();
            double paso = velocidadOriginal / 100; // vamos probando de 1% en 1%
            bool resuelto = false;
            int i = 1;

            // Probamos cada vez un cambio mas grande: 1% mas lento, 1% mas rapido,
            // 2% mas lento, 2% mas rapido... asi el primero que funciona es el mas pequeño
            while (!resuelto && i < 100)
            {
                vueloB.SetVelocidad(velocidadOriginal - i * paso);
                if (!AnticipaConflicto())
                {
                    resuelto = true;
                }
                else
                {
                    vueloB.SetVelocidad(velocidadOriginal + i * paso);
                    if (!AnticipaConflicto())
                    {
                        resuelto = true;
                    }
                }
                i++;
            }

            if (!resuelto)
            {
                vueloB.SetVelocidad(velocidadOriginal);
            }

            return resuelto;
        }
    }
}
