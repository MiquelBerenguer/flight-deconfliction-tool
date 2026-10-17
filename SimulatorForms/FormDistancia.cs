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
    public partial class FormDistancia : Form
    {
        // Constructores

        public FormDistancia(FlightPlan vuelo, FlightPlan otro)
        // muestra la distancia actual entre el vuelo clicado y el otro vuelo
        {
            InitializeComponent();

            double distancia = vuelo.GetCurrentPosition().Distancia(otro.GetCurrentPosition());
            lblDistancia.Text = "Distancia entre " + vuelo.GetId() + " y " + otro.GetId() + ": " + distancia.ToString("F2");
        }
    }
}
