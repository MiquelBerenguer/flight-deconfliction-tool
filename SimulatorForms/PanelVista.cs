using System.Windows.Forms;

namespace SimulatorForms
{
    public class PanelVista : Panel
    {
        public PanelVista()
        // panel con doble buffer: se dibuja primero fuera de pantalla para que no parpadee al girar
        {
            this.DoubleBuffered = true;
        }
    }
}
