using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FlightLib;

namespace SimulatorForms
{
    public partial class FormDatos : Form
    {
        // Atributos

        Simulacion simulacion; // de aqui sacamos los dos vuelos que se muestran

        // Constructores

        public FormDatos(Simulacion simulacion)
        {
            InitializeComponent();
            this.simulacion = simulacion;

            // Columnas de la tabla
            dgvVuelos.ColumnCount = 5;
            dgvVuelos.Columns[0].HeaderText = "Identificador";
            dgvVuelos.Columns[1].HeaderText = "Compañia";
            dgvVuelos.Columns[2].HeaderText = "Velocidad";
            dgvVuelos.Columns[3].HeaderText = "X";
            dgvVuelos.Columns[4].HeaderText = "Y";

            // Una fila por vuelo: la fila 0 es el vuelo A y la fila 1 el vuelo B
            AgregarFila(simulacion.GetVueloA());
            AgregarFila(simulacion.GetVueloB());
        }

        // Metodos

        private void AgregarFila(FlightPlan vuelo)
        // pone en una fila nueva de la tabla los datos de un vuelo
        {
            dgvVuelos.Rows.Add(vuelo.GetId(), vuelo.GetEmpresa(), vuelo.GetVelocidad().ToString("F2"),
                vuelo.GetCurrentPosition().GetX().ToString("F2"), vuelo.GetCurrentPosition().GetY().ToString("F2"));
        }

        private void dgvVuelos_CellClick(object sender, DataGridViewCellEventArgs e)
        // al clicar en la fila de un vuelo, muestra la distancia entre ese vuelo y el otro
        {
            // Si se clica en la cabecera, RowIndex vale -1 y no hacemos nada
            if (e.RowIndex >= 0)
            {
                FlightPlan vuelo;
                FlightPlan otro;

                if (e.RowIndex == 0)
                {
                    vuelo = simulacion.GetVueloA();
                    otro = simulacion.GetVueloB();
                }
                else
                {
                    vuelo = simulacion.GetVueloB();
                    otro = simulacion.GetVueloA();
                }

                FormDistancia formDistancia = new FormDistancia(vuelo, otro);
                formDistancia.ShowDialog();
            }
        }
    }
}
