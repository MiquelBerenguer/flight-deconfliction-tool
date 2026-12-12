using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Text;
using System.Windows.Forms;
using FlightLib;

namespace SimulatorForms
{
    public partial class FormLogin : Form
    {
        // Atributos

        GestionUsuarios gestion; // acceso a la base de datos de usuarios
        string usuario; // nombre del usuario que ha entrado
        string baseDatos; // fichero de la base de datos
        bool registrando; // true si la tarjeta esta en modo registrarse
        Rectangle tarjeta; // posicion y tamaño de la tarjeta blanca
        Color rojo = Color.FromArgb(200, 40, 40); // color de los errores

        // Constructores

        public FormLogin(string baseDatos)
        // recibe el fichero de la base de datos, que se abre al cargar el formulario
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            AjustarModo();
            this.baseDatos = baseDatos;
            gestion = new GestionUsuarios();
        }

        // Metodos

        public string GetUsuario()
        // getter del atributo usuario
        { return usuario; }

        private void FormLogin_Load(object sender, EventArgs e)
        // al abrir el formulario abre la base de datos, que esta junto al programa
        {
            if (!gestion.Iniciar(baseDatos))
            {
                MessageBox.Show("No se encuentra la base de datos:\n" + baseDatos +
                    "\n\nSin ella no se puede entrar. Comprueba que el fichero no se ha borrado ni cambiado de nombre.",
                    "Base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnEntrar.Enabled = false;
                lnkModo.Enabled = false;
            }
        }

        private void AjustarModo()
        // coloca los controles y la tarjeta segun sea entrar o registrarse
        {
            int desplazamiento = 0;
            string texto = "¿No tienes cuenta? Registrarse";
            string palabra = "Registrarse";
            btnEntrar.Text = "Entrar";
            if (registrando)
            {
                desplazamiento = 60;
                texto = "¿Ya tienes cuenta? Entrar";
                palabra = "Entrar";
                btnEntrar.Text = "Crear cuenta";
            }
            lblRepetir.Visible = registrando;
            txtRepetir.Visible = registrando;
            lblMensaje.Top = 316 + desplazamiento;
            btnEntrar.Top = 346 + desplazamiento;
            lnkModo.Top = 400 + desplazamiento;
            lblDemo.Top = 436 + desplazamiento;
            lnkModo.Text = texto;
            lnkModo.LinkArea = new LinkArea(texto.IndexOf(palabra), palabra.Length);
            tarjeta = new Rectangle(80, 60, 360, 420 + desplazamiento);
            Invalidate();
        }

        private void MostrarMensaje(string texto, Color color)
        // escribe una linea de color bajo las cajas (rojo error, verde correcto)
        {
            lblMensaje.ForeColor = color;
            lblMensaje.Text = texto;
        }

        private GraphicsPath RectRedondeado(Rectangle r, int radio)
        // crea el contorno de un rectangulo con las esquinas redondeadas
        {
            GraphicsPath camino = new GraphicsPath();
            int d = radio * 2;
            camino.AddArc(r.X, r.Y, d, d, 180, 90);
            camino.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            camino.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            camino.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            camino.CloseFigure();
            return camino;
        }

        private void FormLogin_Paint(object sender, PaintEventArgs e)
        // dibuja el fondo de puntos, la tarjeta blanca con sombra y el icono del avion
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            SolidBrush punto = new SolidBrush(Color.FromArgb(214, 219, 227));
            for (int x = 12; x < ClientSize.Width; x += 24)
            {
                for (int y = 12; y < ClientSize.Height; y += 24)
                {
                    g.FillEllipse(punto, x - 1, y - 1, 3, 3);
                }
            }
            punto.Dispose();

            // sombra suave: rectangulos cada vez mas grandes y muy transparentes
            SolidBrush sombra = new SolidBrush(Color.FromArgb(7, 20, 30, 50));
            for (int i = 1; i <= 9; i++)
            {
                Rectangle r = new Rectangle(tarjeta.X - i, tarjeta.Y - i + 5, tarjeta.Width + 2 * i, tarjeta.Height + 2 * i);
                GraphicsPath camino = RectRedondeado(r, 16 + i);
                g.FillPath(sombra, camino);
                camino.Dispose();
            }
            sombra.Dispose();

            GraphicsPath tarj = RectRedondeado(tarjeta, 16);
            g.FillPath(Brushes.White, tarj);
            Pen borde = new Pen(Color.FromArgb(228, 231, 237));
            g.DrawPath(borde, tarj);
            borde.Dispose();
            tarj.Dispose();

            // cuadrado oscuro con el avion visto desde arriba
            Rectangle icono = new Rectangle(tarjeta.X + 158, tarjeta.Y + 32, 44, 44);
            GraphicsPath cuadro = RectRedondeado(icono, 10);
            SolidBrush oscuro = new SolidBrush(Color.FromArgb(24, 31, 45));
            g.FillPath(oscuro, cuadro);
            oscuro.Dispose();
            cuadro.Dispose();
            float cx = icono.X + 22;
            float cy = icono.Y + 22;
            PointF[] avion = new PointF[] {
                new PointF(cx, cy - 15), new PointF(cx + 2.5F, cy - 8), new PointF(cx + 2.5F, cy - 3),
                new PointF(cx + 15, cy + 4), new PointF(cx + 15, cy + 7), new PointF(cx + 2.5F, cy + 3),
                new PointF(cx + 2.5F, cy + 9), new PointF(cx + 6, cy + 12), new PointF(cx + 6, cy + 14),
                new PointF(cx, cy + 12.5F), new PointF(cx - 6, cy + 14), new PointF(cx - 6, cy + 12),
                new PointF(cx - 2.5F, cy + 9), new PointF(cx - 2.5F, cy + 3), new PointF(cx - 15, cy + 7),
                new PointF(cx - 15, cy + 4), new PointF(cx - 2.5F, cy - 3), new PointF(cx - 2.5F, cy - 8) };
            g.FillPolygon(Brushes.White, avion);
        }

        private void lnkModo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        // cambia entre entrar y registrarse
        {
            registrando = !registrando;
            txtPassword.Text = "";
            txtRepetir.Text = "";
            MostrarMensaje("", lblMensaje.ForeColor);
            AjustarModo();
            txtUsuario.Focus();
        }

        private bool DatosEscritos()
        // comprueba que se han escrito el usuario y la contraseña; si no, lo dice en rojo.
        // Devuelve true si estan los dos
        {
            if (txtUsuario.Text.Trim() == "" || txtPassword.Text == "")
            {
                MostrarMensaje("Escribe el usuario y la contraseña.", rojo);
                return false;
            }
            return true;
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        // segun el modo, entra o registra un usuario nuevo
        {
            if (!DatosEscritos())
            {
                return;
            }
            try
            {
                if (registrando)
                {
                    Registrar();
                }
                else
                {
                    Entrar();
                }
            }
            catch (SQLiteException)
            {
                MessageBox.Show("La base de datos de usuarios no es correcta (falta la tabla de usuarios).",
                    "Base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Entrar()
        // entra si el usuario y la contraseña son correctos; si no, linea roja y contraseña borrada
        {
            string nombre = txtUsuario.Text.Trim();
            if (gestion.Login(nombre, txtPassword.Text))
            {
                usuario = nombre;
                this.DialogResult = DialogResult.OK;
                this.Close();
                return;
            }
            if (gestion.ExisteUsuario(nombre))
            {
                MostrarMensaje("La contraseña no es correcta.", rojo);
            }
            else
            {
                MostrarMensaje("El usuario " + nombre + " no existe. Pulsa Registrarse.", rojo);
            }
            txtPassword.Text = "";
            txtPassword.Focus();
        }

        private void Registrar()
        // registra un usuario nuevo si las dos contraseñas coinciden y vuelve a la pantalla de entrar
        {
            string nombre = txtUsuario.Text.Trim();
            if (txtPassword.Text != txtRepetir.Text)
            {
                MostrarMensaje("Las contraseñas no coinciden", rojo);
                txtRepetir.Text = "";
                txtRepetir.Focus();
            }
            else if (gestion.Registrar(nombre, txtPassword.Text))
            {
                registrando = false;
                txtPassword.Text = "";
                txtRepetir.Text = "";
                AjustarModo();
                MostrarMensaje("Usuario " + nombre + " registrado. Ya puedes entrar.", Color.FromArgb(22, 140, 70));
                txtPassword.Focus();
            }
            else
            {
                MostrarMensaje("Ya existe un usuario llamado " + nombre + ".", rojo);
            }
        }

        private void FormLogin_FormClosed(object sender, FormClosedEventArgs e)
        // al cerrar el formulario cerramos la base de datos
        {
            gestion.Cerrar();
        }
    }
}
