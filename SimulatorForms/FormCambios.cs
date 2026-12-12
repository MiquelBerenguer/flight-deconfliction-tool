using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using FlightLib;

namespace SimulatorForms
{
    public partial class FormCambios : Form
    {
        // Atributos

        FlightPlanList vuelos; // los vuelos de la simulacion
        CompaniaList companias; // para el telefono y el email de cada compañia

        // Constructores

        public FormCambios(FlightPlanList vuelos, CompaniaList companias)
        // muestra una fila por cada vuelo al que se le ha cambiado la velocidad o el nivel
        {
            InitializeComponent();
            this.vuelos = vuelos;
            this.companias = companias;

            dgvCambios.ColumnCount = 8;
            dgvCambios.Columns[0].HeaderText = "Vuelo";
            dgvCambios.Columns[1].HeaderText = "Compañía";
            dgvCambios.Columns[2].HeaderText = "Velocidad antes";
            dgvCambios.Columns[3].HeaderText = "Velocidad ahora";
            dgvCambios.Columns[4].HeaderText = "Nivel antes";
            dgvCambios.Columns[5].HeaderText = "Nivel ahora";
            dgvCambios.Columns[6].HeaderText = "Teléfono";
            dgvCambios.Columns[7].HeaderText = "Email";

            List<FlightPlan> cambiados = vuelos.VuelosConCambios();
            foreach (FlightPlan vuelo in cambiados)
            {
                AgregarFila(vuelo);
            }

            if (cambiados.Count == 0)
            {
                lblResumen.Text = "No se ha cambiado ninguna velocidad ni nivel desde que se cargó el fichero de vuelos.";
                btnGuardar.Enabled = false;
            }
            else
            {
                lblResumen.Text = "Vuelos con cambios: " + cambiados.Count +
                    ". Guarda el informe para avisar a las compañías.";
            }
        }

        // Metodos

        private void AgregarFila(FlightPlan vuelo)
        // pone en una fila nueva los cambios de velocidad y nivel del vuelo y el contacto de su compañia
        {
            string telefono = "(no registrada)";
            string email = "(no registrada)";
            Compania compania = companias.BuscarCompania(vuelo.GetEmpresa());
            if (compania != null)
            {
                telefono = compania.GetTelefono();
                email = compania.GetEmail();
            }
            dgvCambios.Rows.Add(vuelo.GetId(), vuelo.GetEmpresa(), vuelo.GetVelocidadInicial().ToString("F2"),
                vuelo.GetVelocidad().ToString("F2"), "FL" + vuelo.GetNivelInicial(), "FL" + vuelo.GetNivel(),
                telefono, email);
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        // guarda el informe de cambios en el fichero de texto que elija el usuario
        {
            SaveFileDialog dialogo = new SaveFileDialog();
            dialogo.Title = "Guardar el informe de cambios";
            dialogo.Filter = "Ficheros de texto (*.txt)|*.txt";
            dialogo.FileName = "cambios_velocidad.txt";

            if (dialogo.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    vuelos.GuardarCambios(dialogo.FileName, companias);
                    MessageBox.Show("Informe guardado en " + Path.GetFileName(dialogo.FileName) + ".", "Informe",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (IOException)
                {
                    MessageBox.Show("No se ha podido guardar el fichero.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (UnauthorizedAccessException)
                {
                    MessageBox.Show("No hay permiso para guardar en esa carpeta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        // cierra el informe
        {
            this.Close();
        }
    }
}
