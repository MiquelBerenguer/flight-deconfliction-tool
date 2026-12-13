using System;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace FlightLib
{
    public class GestionCompanias
    {
        // Atributos

        SQLiteConnection cnx; // conexion con la base de datos (la misma que la de usuarios)

        // Metodos

        public bool Iniciar(string fichero)
        // abre la base de datos del fichero indicado.
        // Devuelve false si el fichero no existe o no tiene la tabla de compañias
        {
            if (!File.Exists(fichero))
            {
                return false;
            }
            cnx = new SQLiteConnection("Data Source=" + fichero + ";Version=3;");
            try
            {
                cnx.Open();
                GetCompanias();
                return true;
            }
            catch (SQLiteException)
            {
                cnx.Close();
                return false;
            }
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

        public DataTable GetCompanias()
        // devuelve todas las compañias ordenadas por nombre, para mostrarlas en una tabla
        {
            DataTable dt = new DataTable();
            string sql = "SELECT nombre AS Compañía, telefono AS Teléfono, email AS Email FROM companias ORDER BY nombre";
            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, cnx);
            adp.Fill(dt);
            return dt;
        }

        public CompaniaList GetLista()
        // devuelve todas las compañias en una lista, para buscar los datos de contacto de cada vuelo
        {
            DataTable dt = GetCompanias();
            CompaniaList lista = new CompaniaList();
            int i = 0;
            while (i < dt.Rows.Count)
            {
                lista.Añadir(new Compania(Convert.ToString(dt.Rows[i][0]), Convert.ToString(dt.Rows[i][1]),
                    Convert.ToString(dt.Rows[i][2])));
                i++;
            }
            return lista;
        }

        public bool ExisteCompania(string nombre)
        // indica si ya hay una compañia con ese nombre (sin mirar mayusculas)
        {
            DataTable dt = new DataTable();
            string sql = "SELECT * FROM companias WHERE UPPER(nombre)=UPPER('" + QuitarComillas(nombre) + "')";
            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, cnx);
            adp.Fill(dt);
            return dt.Rows.Count > 0;
        }

        public bool Añadir(Compania compania)
        // añade una compañia nueva. Devuelve false si ya existe una con ese nombre
        {
            if (ExisteCompania(compania.GetNombre()))
            {
                return false;
            }
            string sql = "INSERT INTO companias VALUES ('" + QuitarComillas(compania.GetNombre()) + "', '" +
                QuitarComillas(compania.GetTelefono()) + "', '" + QuitarComillas(compania.GetEmail()) + "')";
            SQLiteCommand command = new SQLiteCommand(sql, cnx);
            return command.ExecuteNonQuery() == 1;
        }

        public bool Borrar(string nombre)
        // borra la compañia con ese nombre. Devuelve false si no existia
        {
            string sql = "DELETE FROM companias WHERE nombre='" + QuitarComillas(nombre) + "'";
            SQLiteCommand command = new SQLiteCommand(sql, cnx);
            return command.ExecuteNonQuery() == 1;
        }
    }
}
