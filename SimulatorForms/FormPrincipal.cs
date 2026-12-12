using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using FlightLib;

namespace SimulatorForms
{
    public partial class FormPrincipal : Form
    {
        // Atributos

        Simulacion simulacion; // vuelos cargados y parametros introducidos por el usuario
        GestionCompanias companias; // acceso a la tabla de compañias de la base de datos
        bool hayCompanias; // si se ha podido abrir la tabla de compañias

        // Constructores

        public FormPrincipal(string usuario, string baseDatos)
        // recibe el nombre del usuario que ha entrado y el fichero de la base de datos
        {
            InitializeComponent();
            simulacion = new Simulacion();
            lblUsuario.Text = "Usuario: " + usuario;

            companias = new GestionCompanias();
            hayCompanias = companias.Iniciar(baseDatos);
            if (!hayCompanias)
            {
                MessageBox.Show("No se puede leer la tabla de compañías de la base de datos:\n" + baseDatos +
                    "\n\nLos vuelos se mostrarán sin teléfono ni email.", "Base de datos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                companiasToolStripMenuItem.Enabled = false;
            }
            ActualizarEstado();
        }

        // Metodos

        private CompaniaList ListaCompanias()
        // devuelve las compañias de la base de datos, o una lista vacia si no se ha podido abrir
        {
            if (hayCompanias)
            {
                return companias.GetLista();
            }
            return new CompaniaList();
        }

        private void ActualizarEstado()
        // muestra si ya hay vuelos cargados y parametros introducidos
        {
            if (simulacion.TieneVuelos())
            {
                lblVuelos.Text = "Vuelos cargados: " + simulacion.GetVuelos().Numero();
            }
            else
            {
                lblVuelos.Text = "Vuelos cargados: ninguno";
            }

            if (simulacion.TieneParametros())
            {
                lblParametros.Text = "Distancia de seguridad: " + simulacion.GetDistanciaSeguridad() +
                    "     Tiempo de ciclo: " + simulacion.GetTiempoCiclo() + " min";
            }
            else
            {
                lblParametros.Text = "Parámetros: sin introducir";
            }
        }

        private void cargarVuelosToolStripMenuItem_Click(object sender, EventArgs e)
        // deja elegir el fichero de vuelos y lo carga
        {
            OpenFileDialog dialogo = new OpenFileDialog();
            dialogo.Title = "Elige el fichero de vuelos";
            dialogo.Filter = "Ficheros de texto (*.txt)|*.txt|Todos los ficheros (*.*)|*.*";
            // Si se escribe un nombre que no existe, avisamos nosotros (ver CargarFichero)
            dialogo.CheckFileExists = false;

            // Los ficheros de ejemplo estan en la carpeta Ficheros de la solucion
            string carpetaEjemplos = Path.GetFullPath(Path.Combine(Application.StartupPath, "..\\..\\..\\Ficheros"));
            if (Directory.Exists(carpetaEjemplos))
            {
                dialogo.InitialDirectory = carpetaEjemplos;
            }

            if (dialogo.ShowDialog() == DialogResult.OK)
            {
                CargarFichero(dialogo.FileName);
            }
        }

        private void CargarFichero(string fichero)
        // carga los vuelos del fichero y avisa de lo que haya ido mal.
        // Si hay un error, se quedan los vuelos que habia antes
        {
            FlightPlanList vuelos = new FlightPlanList();
            int resultado;
            try
            {
                resultado = vuelos.Cargar(fichero);
            }
            catch (IOException)
            {
                MessageBox.Show("No se ha podido leer el fichero " + fichero + ".", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (resultado == -1)
            {
                MessageBox.Show("No se encuentra el fichero:\n" + fichero, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (resultado == -2)
            {
                MessageBox.Show("El fichero no tiene ningún vuelo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (resultado > 0)
            {
                MessageBox.Show("Error en la línea " + resultado + " del fichero.\n\n" +
                    "Cada línea tiene que ser: ID Compañía X0 Y0 X1 Y1 Velocidad [Nivel]\n" +
                    "separados por un espacio, con números en las posiciones y la velocidad, " +
                    "velocidad mayor que 0, nivel entero 0 o mayor (si no se pone, FL300), " +
                    "origen distinto del destino y sin identificadores repetidos.",
                    "Error en el fichero", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                simulacion.SetVuelos(vuelos);
                ActualizarEstado();
                MessageBox.Show("Se han cargado " + vuelos.Numero() + " vuelos de " + Path.GetFileName(fichero) + ".");
                AvisarCompaniasNoRegistradas(vuelos);
            }
        }

        private void AvisarCompaniasNoRegistradas(FlightPlanList vuelos)
        // avisa si algun vuelo es de una compañia que no esta en la base de datos
        {
            List<string> noRegistradas = vuelos.CompaniasNoRegistradas(ListaCompanias());
            if (hayCompanias && noRegistradas.Count > 0)
            {
                MessageBox.Show("Estas compañías no están en la base de datos: " + string.Join(", ", noRegistradas) +
                    ".\n\nSus vuelos se mostrarán sin teléfono ni email. Puedes añadirlas en el menú Compañías.",
                    "Compañías", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void parametrosToolStripMenuItem_Click(object sender, EventArgs e)
        // abre el formulario para introducir la distancia de seguridad y el tiempo de ciclo
        {
            FormParametros formParametros = new FormParametros(simulacion);
            formParametros.ShowDialog();
            ActualizarEstado();
        }

        private void listaVuelosToolStripMenuItem_Click(object sender, EventArgs e)
        // muestra la lista de vuelos que hay en el espacio aereo
        {
            if (!simulacion.TieneVuelos())
            {
                MessageBox.Show("Primero tienes que cargar un fichero de vuelos.");
            }
            else
            {
                FormDatos formDatos = new FormDatos(simulacion, ListaCompanias());
                formDatos.ShowDialog();
            }
        }

        private void simularToolStripMenuItem_Click(object sender, EventArgs e)
        // abre el formulario de simulacion si ya hay vuelos y parametros
        {
            if (!simulacion.TieneVuelos())
            {
                MessageBox.Show("Primero tienes que cargar un fichero de vuelos (menú Vuelos).");
            }
            else if (!simulacion.TieneParametros())
            {
                MessageBox.Show("Primero tienes que introducir la distancia de seguridad y el tiempo de ciclo (menú Simulación > Parámetros).");
            }
            else
            {
                FormSimulacion formSimulacion = new FormSimulacion(simulacion, ListaCompanias());
                formSimulacion.ShowDialog();
                ActualizarEstado();
            }
        }

        private void companiasToolStripMenuItem_Click(object sender, EventArgs e)
        // abre el formulario para ver, añadir y borrar compañias
        {
            FormCompanias formCompanias = new FormCompanias(companias, simulacion);
            formCompanias.ShowDialog();
        }

        private void informeToolStripMenuItem_Click(object sender, EventArgs e)
        // muestra los cambios de velocidad hechos, con los datos de contacto de cada compañia
        {
            if (!simulacion.TieneVuelos())
            {
                MessageBox.Show("Primero tienes que cargar un fichero de vuelos (menú Vuelos).");
            }
            else
            {
                FormCambios formCambios = new FormCambios(simulacion.GetVuelos(), ListaCompanias());
                formCambios.ShowDialog();
            }
        }

        private void FormPrincipal_FormClosed(object sender, FormClosedEventArgs e)
        // al cerrar la aplicacion cerramos la base de datos
        {
            companias.Cerrar();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        // cierra la aplicacion
        {
            this.Close();
        }
    }
}
