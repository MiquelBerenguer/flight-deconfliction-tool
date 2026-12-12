using System;
using System.Drawing;
using FlightLib;

namespace SimulatorForms
{
    public class TarjetaVuelo
    {
        // Atributos

        int ancho; // ancho de la tarjeta
        int alto; // alto de la tarjeta
        int margen; // pixeles entre la tarjeta y el borde de la vista
        Font fuente; // letra normal
        Font fuenteNegrita; // letra del indicativo

        // Constructores

        public TarjetaVuelo()
        // prepara las medidas y las letras de la tarjeta
        {
            this.ancho = 260;
            this.alto = 280;
            this.margen = 12;
            this.fuente = new Font("Segoe UI", 8.5F);
            this.fuenteNegrita = new Font("Segoe UI", 11F, FontStyle.Bold);
        }

        // Metodos

        public Rectangle GetArea(int anchoVista)
        // devuelve el rectangulo de la tarjeta, pegada a la derecha bajo el reloj
        {
            return new Rectangle(anchoVista - margen - ancho, margen + 40, ancho, alto);
        }

        public Rectangle GetCerrar(int anchoVista)
        // devuelve el rectangulo del aspa que cierra la tarjeta
        {
            Rectangle area = GetArea(anchoVista);
            return new Rectangle(area.Right - 32, area.Y + 8, 24, 24);
        }

        public void Dibujar(Graphics g, int anchoVista, FlightPlan vuelo, Compania compania)
        // dibuja la tarjeta translucida con la compañia y su contacto; las cajas de velocidad y nivel son controles encima
        {
            Rectangle area = GetArea(anchoVista);
            SolidBrush fondo = new SolidBrush(Color.FromArgb(225, 255, 255, 255));
            SolidBrush azul = new SolidBrush(Color.FromArgb(37, 99, 235));
            SolidBrush texto = new SolidBrush(Color.FromArgb(31, 41, 55));
            SolidBrush gris = new SolidBrush(Color.FromArgb(100, 116, 139));
            g.FillRectangle(fondo, area);
            g.FillRectangle(azul, area.X, area.Y, 5, area.Height);

            string telefono = "(compañía no registrada)";
            string email = "(compañía no registrada)";
            if (compania != null)
            {
                telefono = compania.GetTelefono();
                email = compania.GetEmail();
            }

            g.DrawString(vuelo.GetId(), fuenteNegrita, texto, area.X + 16, area.Y + 8);
            g.DrawString("✕", fuente, gris, GetCerrar(anchoVista).X + 5, GetCerrar(anchoVista).Y + 4);
            g.DrawString(vuelo.GetEmpresa(), fuente, texto, area.X + 16, area.Y + 40);
            g.DrawString("Tel.: " + telefono, fuente, gris, area.X + 16, area.Y + 60);
            g.DrawString("Email: " + email, fuente, gris, area.X + 16, area.Y + 80);
            g.DrawString("Velocidad (km/h)", fuente, texto, area.X + 16, area.Y + 112);
            g.DrawString("Nivel (FL)", fuente, texto, area.X + 16, area.Y + 166);

            fondo.Dispose();
            azul.Dispose();
            texto.Dispose();
            gris.Dispose();
        }
    }
}
