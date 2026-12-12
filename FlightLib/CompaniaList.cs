using System;
using System.Collections.Generic;

namespace FlightLib
{
    public class CompaniaList
    {
        // Atributos

        List<Compania> companias; // las compañias leidas de la base de datos

        // Constructores

        public CompaniaList()
        // crea una lista de compañias vacia
        {
            companias = new List<Compania>();
        }

        // Metodos

        public int Numero()
        // devuelve cuantas compañias hay en la lista
        {
            return companias.Count;
        }

        public Compania GetCompania(int i)
        // devuelve la compañia de la posicion i, o null si esa posicion no existe
        {
            if (i >= 0 && i < companias.Count)
            {
                return companias[i];
            }
            else
            {
                return null;
            }
        }

        public void Añadir(Compania compania)
        // añade una compañia al final de la lista
        {
            companias.Add(compania);
        }

        public Compania BuscarCompania(string nombre)
        // devuelve la compañia con ese nombre (sin mirar mayusculas), o null si no esta
        {
            int i = 0;
            while (i < companias.Count)
            {
                if (companias[i].GetNombre().ToUpper() == nombre.ToUpper())
                {
                    return companias[i];
                }
                i++;
            }
            return null;
        }
    }
}
