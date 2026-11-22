// En el ejemplo del profesor la clase de la base de datos va en un proyecto aparte.
// Claude (el asistente de IA que he usado de tutor) me sugirio ponerla en FlightLib,
// asi toda la parte de datos esta en una sola libreria y los formularios solo la usan.
// Me parecio bien porque es una sola clase y no hacia falta otro proyecto.

using System;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace FlightLib
{
    public class GestionUsuarios
    {
        // Atributos

        SQLiteConnection cnx; // conexion con la base de datos de usuarios

        // Metodos

        public bool Iniciar(string fichero)
        // abre la base de datos que esta en el fichero indicado.
        // Devuelve false si el fichero no existe (SQLite crearia uno vacio sin avisar)
        {
            if (!File.Exists(fichero))
            {
                return false;
            }
            cnx = new SQLiteConnection("Data Source=" + fichero + ";Version=3;");
            cnx.Open();
            return true;
        }

        public void Cerrar()
        // cierra la base de datos si esta abierta
        {
            if (cnx != null)
            {
                cnx.Close();
            }
        }

        private string QuitarComillas(string texto)
        // duplica las comillas simples para que no rompan la consulta SQL
        {
            return texto.Replace("'", "''");
        }

        public bool ExisteUsuario(string nombre)
        // indica si ya hay un usuario registrado con ese nombre
        {
            DataTable dt = new DataTable();
            string sql = "SELECT * FROM usuarios WHERE nombre='" + QuitarComillas(nombre) + "'";
            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, cnx);
            adp.Fill(dt);
            return dt.Rows.Count > 0;
        }

        public bool Login(string nombre, string password)
        // indica si el nombre y la contraseña corresponden a un usuario registrado
        {
            DataTable dt = new DataTable();
            string sql = "SELECT * FROM usuarios WHERE nombre='" + QuitarComillas(nombre) +
                "' AND password='" + QuitarComillas(password) + "'";
            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, cnx);
            adp.Fill(dt);
            return dt.Rows.Count == 1;
        }

        public bool Registrar(string nombre, string password)
        // añade un usuario nuevo. Devuelve false si ya existe uno con ese nombre
        {
            if (ExisteUsuario(nombre))
            {
                return false;
            }
            string sql = "INSERT INTO usuarios VALUES ('" + QuitarComillas(nombre) + "', '" + QuitarComillas(password) + "')";
            SQLiteCommand command = new SQLiteCommand(sql, cnx);
            int filasAfectadas = command.ExecuteNonQuery();
            return filasAfectadas == 1;
        }
    }
}
