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

        // Constructores

        public FormDatos(Simulacion simulacion)
        // muestra en la tabla una fila por cada vuelo de la lista
        {
            InitializeComponent();
            this.simulacion = simulacion;

            dgvVuelos.ColumnCount = 7;
            dgvVuelos.Columns[0].HeaderText = "Vuelo";
            dgvVuelos.Columns[1].HeaderText = "Compañía";
            dgvVuelos.Columns[2].HeaderText = "Velocidad";
            dgvVuelos.Columns[3].HeaderText = "Posición actual";
            dgvVuelos.Columns[4].HeaderText = "Origen";
            dgvVuelos.Columns[5].HeaderText = "Destino";
            dgvVuelos.Columns[6].HeaderText = "Estado";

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
        // pone en una fila nueva de la tabla los datos de un vuelo
        {
            string estado = "En vuelo";
            if (vuelo.HaLlegado())
            {
                estado = "Ha llegado";
            }

            dgvVuelos.Rows.Add(vuelo.GetId(), vuelo.GetEmpresa(), vuelo.GetVelocidad().ToString("F2"),
                TextoPosicion(vuelo.GetCurrentPosition()), TextoPosicion(vuelo.GetPosicionInicial()),
                TextoPosicion(vuelo.GetFinalPosition()), estado);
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
