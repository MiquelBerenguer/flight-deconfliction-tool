using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using FlightLib;

namespace SimulatorForms
{
    public partial class FormDatos : Form
    {
        // Atributos

        Simulacion simulacion; // de aqui sacamos la lista de vuelos que se muestra
        CompaniaList companias; // para mostrar el telefono y el email de la compañia de cada vuelo

        // Constructores

        public FormDatos(Simulacion simulacion, CompaniaList companias)
        // muestra en la tabla una fila por cada vuelo de la lista, con los datos de su compañia
        {
            InitializeComponent();
            this.simulacion = simulacion;
            this.companias = companias;

            dgvVuelos.ColumnCount = 10;
            dgvVuelos.Columns[0].HeaderText = "Vuelo";
            dgvVuelos.Columns[1].HeaderText = "Compañía";
            dgvVuelos.Columns[2].HeaderText = "Velocidad";
            dgvVuelos.Columns[3].HeaderText = "Nivel";
            dgvVuelos.Columns[4].HeaderText = "Posición actual";
            dgvVuelos.Columns[5].HeaderText = "Origen";
            dgvVuelos.Columns[6].HeaderText = "Destino";
            dgvVuelos.Columns[7].HeaderText = "Estado";
            dgvVuelos.Columns[8].HeaderText = "Teléfono";
            dgvVuelos.Columns[9].HeaderText = "Email";

            FlightPlanList vuelos = simulacion.GetVuelos();
            int i = 0;
            while (i < vuelos.Numero())
            {
                AgregarFila(vuelos.GetFlightPlan(i));
                i++;
            }
        }

        // Metodos

        private string TextoPosicion(Position posicion)
        // devuelve una posicion escrita como (x, y) con dos decimales
        {
            return "(" + posicion.GetX().ToString("F2") + ", " + posicion.GetY().ToString("F2") + ")";
        }

        private void AgregarFila(FlightPlan vuelo)
        // pone en una fila nueva de la tabla los datos de un vuelo y los de contacto de su compañia
        {
            string estado = "En vuelo";
            if (vuelo.HaLlegado())
            {
                estado = "Ha llegado";
            }

            string telefono = "(no registrada)";
            string email = "(no registrada)";
            Compania compania = companias.BuscarCompania(vuelo.GetEmpresa());
            if (compania != null)
            {
                telefono = compania.GetTelefono();
                email = compania.GetEmail();
            }

            dgvVuelos.Rows.Add(vuelo.GetId(), vuelo.GetEmpresa(), vuelo.GetVelocidad().ToString("F2"),
                "FL" + vuelo.GetNivel(), TextoPosicion(vuelo.GetCurrentPosition()), TextoPosicion(vuelo.GetPosicionInicial()),
                TextoPosicion(vuelo.GetFinalPosition()), estado, telefono, email);
        }

        private void dgvVuelos_CellClick(object sender, DataGridViewCellEventArgs e)
        // al clicar en la fila de un vuelo, muestra la distancia entre ese vuelo y todos los demas
        {
            // Si se clica en la cabecera, RowIndex vale -1 y no hacemos nada
            if (e.RowIndex >= 0)
            {
                FormDistancia formDistancia = new FormDistancia(simulacion, e.RowIndex);
                formDistancia.ShowDialog();
            }
        }
    }
}
