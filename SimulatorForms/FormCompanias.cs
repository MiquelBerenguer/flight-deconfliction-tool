using System;
using System.Data;
using System.Windows.Forms;
using FlightLib;

namespace SimulatorForms
{
    public partial class FormCompanias : Form
    {
        // Atributos

        GestionCompanias gestion; // acceso a la tabla de compañias
        Simulacion simulacion; // para avisar si se borra una compañia que tienen los vuelos cargados

        // Constructores

        public FormCompanias(GestionCompanias gestion, Simulacion simulacion)
        // muestra las compañias que hay en la base de datos
        {
            InitializeComponent();
            this.gestion = gestion;
            this.simulacion = simulacion;
            MostrarCompanias();
        }

        // Metodos

        private void MostrarCompanias()
        // vuelve a leer las compañias de la base de datos y las pone en la tabla
        {
            DataTable dt = gestion.GetCompanias();
            dgvCompanias.DataSource = dt;
            lblVacio.Visible = dt.Rows.Count == 0;
        }

        private void btnAñadir_Click(object sender, EventArgs e)
        // comprueba los datos escritos y añade la compañia a la base de datos
        {
            Compania compania = new Compania(txtNombre.Text.Trim(), txtTelefono.Text.Trim(), txtEmail.Text.Trim());

            // Las reglas de que datos son validos estan en Compania; aqui solo avisamos
            int resultado = compania.Validar();
            if (resultado == -1)
            {
                MessageBox.Show("El nombre no puede estar vacío ni tener espacios: tiene que ser igual que en el fichero de vuelos (por ejemplo AirEuropa).",
                    "Nombre", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
            }
            else if (resultado == -2)
            {
                MessageBox.Show("El teléfono tiene que tener entre 9 y 15 números, sin letras ni espacios (puede empezar por +). Ejemplo: +34912345678",
                    "Teléfono", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefono.Focus();
            }
            else if (resultado == -3)
            {
                MessageBox.Show("El email no es correcto. Ejemplo: operaciones@compania.com",
                    "Email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
            }
            else if (!gestion.Añadir(compania))
            {
                MessageBox.Show("Ya existe una compañía llamada " + compania.GetNombre() + ".",
                    "Compañías", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MostrarCompanias();
                txtNombre.Text = "";
                txtTelefono.Text = "";
                txtEmail.Text = "";
                MessageBox.Show("Compañía " + compania.GetNombre() + " añadida.", "Compañías",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        // borra de la base de datos la compañia seleccionada en la tabla, despues de confirmarlo
        {
            if (dgvCompanias.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona en la tabla la compañía que quieres borrar.", "Compañías",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string nombre = Convert.ToString(dgvCompanias.SelectedRows[0].Cells[0].Value);
            string pregunta = "¿Seguro que quieres borrar la compañía " + nombre + "?";
            if (simulacion.TieneVuelos() && simulacion.GetVuelos().UsaCompania(nombre))
            {
                pregunta = pregunta + "\n\nHay vuelos cargados de esta compañía: se mostrarán sin teléfono ni email.";
            }

            if (MessageBox.Show(pregunta, "Borrar compañía", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                gestion.Borrar(nombre);
                MostrarCompanias();
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        // cierra el formulario
        {
            this.Close();
        }
    }
}
