using System;

namespace FlightLib
{
    public class Compania
    {
        // Atributos

        string nombre; // igual que en el fichero de vuelos, sin espacios
        string telefono;
        string email;

        // Constructores

        public Compania(string nombre, string telefono, string email)
        // crea una compañia con sus datos de contacto
        {
            this.nombre = nombre;
            this.telefono = telefono;
            this.email = email;
        }

        // Metodos

        public string GetNombre()
        // getter del atributo nombre
        { return nombre; }

        public string GetTelefono()
        // getter del atributo telefono
        { return telefono; }

        public string GetEmail()
        // getter del atributo email
        { return email; }

        public int Validar()
        // comprueba los datos antes de guardarlos en la base de datos.
        // Devuelve 0 si estan bien, -1 si el nombre esta vacio o tiene espacios,
        // -2 si el telefono no es correcto y -3 si el email no es correcto
        {
            if (nombre == "" || nombre.Contains(" "))
            {
                return -1;
            }
            if (!TelefonoCorrecto())
            {
                return -2;
            }
            if (!EmailCorrecto())
            {
                return -3;
            }
            return 0;
        }

        private bool TelefonoCorrecto()
        // indica si el telefono tiene entre 9 y 15 cifras y nada mas (se permite un + delante)
        {
            int inicio = 0;
            if (telefono.StartsWith("+"))
            {
                inicio = 1;
            }
            int cifras = telefono.Length - inicio;
            if (cifras < 9 || cifras > 15)
            {
                return false;
            }

            int i = inicio;
            while (i < telefono.Length)
            {
                if (telefono[i] < '0' || telefono[i] > '9')
                {
                    return false;
                }
                i++;
            }
            return true;
        }

        private bool EmailCorrecto()
        // indica si el email tiene una sola @, texto antes de ella y un punto despues, sin espacios
        {
            int arroba = email.IndexOf('@');
            if (arroba <= 0 || arroba != email.LastIndexOf('@') || email.Contains(" "))
            {
                return false;
            }
            int punto = email.LastIndexOf('.');
            return punto > arroba + 1 && punto < email.Length - 1;
        }
    }
}
