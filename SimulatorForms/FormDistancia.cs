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
    public partial class FormDistancia : Form
    {
        // Constructores

        public FormDistancia(Simulacion simulacion, int indice)
        // muestra la distancia actual entre el vuelo de la posicion "indice" y todos los demas.
        // Si ya hay distancia de seguridad, marca en rojo los que estan mas cerca de lo permitido
        {
            InitializeComponent();

            FlightPlanList vuelos = simulacion.GetVuelos();
            FlightPlan vuelo = vuelos.GetFlightPlan(indice);
            double seguridad = simulacion.GetDistanciaSeguridad();

            lblDistancia.Text = "Distancias desde el vuelo " + vuelo.GetId() + " a los demás vuelos.";
            if (simulacion.TieneParametros())
            {
                lblDistancia.Text = lblDistancia.Text + "\nDistancia de seguridad: " + seguridad;
            }

            dgvDistancias.ColumnCount = 3;
            dgvDistancias.Columns[0].HeaderText = "Vuelo";
            dgvDistancias.Columns[1].HeaderText = "Distancia";
            dgvDistancias.Columns[2].HeaderText = "Estado";

            int i = 0;
            while (i < vuelos.Numero())
            {
                if (i != indice)
                {
                    FlightPlan otro = vuelos.GetFlightPlan(i);
                    double distancia = vuelo.GetCurrentPosition().Distancia(otro.GetCurrentPosition());

                    string estado = "";
                    if (simulacion.TieneParametros())
                    {
                        estado = "Correcto";
                        if (distancia < seguridad)
                        {
                            estado = "CONFLICTO";
                        }
                    }

                    int fila = dgvDistancias.Rows.Add(otro.GetId(), distancia.ToString("F2"), estado);
                    if (estado == "CONFLICTO")
                    {
                        dgvDistancias.Rows[fila].DefaultCellStyle.ForeColor = Color.Red;
                    }
                }
                i++;
            }
        }
    }
}
