using System;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Drawing2D;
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
        DibujoAvion avion; // silueta del avion mascota
        Timer reloj; // mueve el avion cada pocos milisegundos
        float avionX; // posicion del avion en el formulario
        float avionY;
        double rumbo; // direccion del morro en radianes
        float[,] brillo; // brillo (0 a 1) de cada punto del fondo, para la estela
        float avionEscala; // tamaño del avion (crece al despegar)
        int vuelta; // ciclos que le quedan al bucle del avion (0 = no esta haciendo el bucle)
        bool despegando; // true mientras el avion despega tras entrar
        int ciclosDespegue; // ciclos transcurridos desde que empezo el despegue
        int sacudida; // ciclos de la sacudida de la tarjeta (0 = parada)
        int desplazado; // pixeles que estan movidos ahora los controles por la sacudida
        int[] pasosSacudida; // desplazamientos pequeños de la sacudida, uno cada dos ciclos
        int margenX; // pixeles que se han movido la tarjeta y sus controles para quedar centrados
        int margenY;

        // Constructores

        public FormLogin(string baseDatos)
        // recibe el fichero de la base de datos, que se abre al cargar el formulario
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            AjustarModo();
            this.baseDatos = baseDatos;
            gestion = new GestionUsuarios();
            avion = new DibujoAvion();
            avionX = 60;
            avionY = 60;
            rumbo = 0.5;
            avionEscala = 1.1F;
            pasosSacudida = new int[] { -10, 10, -8, 8, -5, 5, -3, 3, -1, 1, 0 };
            this.MouseDown += new MouseEventHandler(FormLogin_MouseDown);
            brillo = new float[Screen.PrimaryScreen.Bounds.Width / 24 + 2, Screen.PrimaryScreen.Bounds.Height / 24 + 2];
            reloj = new Timer();
            reloj.Interval = 20;
            reloj.Tick += new EventHandler(reloj_Tick);
            reloj.Start();
        }

        // Metodos

        public string GetUsuario()
        // getter del atributo usuario
        { return usuario; }

        private void FormLogin_Load(object sender, EventArgs e)
        // al abrir el formulario centra la tarjeta y abre la base de datos, que esta junto al programa
        {
            FormLogin_Resize(sender, e);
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
            lblMensaje.Top = 316 + desplazamiento + margenY;
            btnEntrar.Top = 346 + desplazamiento + margenY;
            lnkModo.Top = 400 + desplazamiento + margenY;
            lblDemo.Top = 436 + desplazamiento + margenY;
            lnkModo.Text = texto;
            lnkModo.LinkArea = new LinkArea(texto.IndexOf(palabra), palabra.Length);
            tarjeta = new Rectangle(80 + desplazado + margenX, 60 + margenY, 360, 420 + desplazamiento);
            Invalidate();
        }

        private void FormLogin_Resize(object sender, EventArgs e)
        // al cambiar el tamaño de la ventana vuelve a centrar la tarjeta y sus controles
        {
            int nuevoX = (ClientSize.Width - 360) / 2 - 80;
            int nuevoY = (ClientSize.Height - tarjeta.Height) / 2 - 60;
            if (nuevoX < 0) { nuevoX = 0; }
            if (nuevoY < 0) { nuevoY = 0; }
            foreach (Control c in this.Controls)
            {
                c.Left += nuevoX - margenX;
                c.Top += nuevoY - margenY;
            }
            tarjeta.X += nuevoX - margenX;
            tarjeta.Y += nuevoY - margenY;
            margenX = nuevoX;
            margenY = nuevoY;
            Invalidate();
        }

        private void ApartarDeTarjeta()
        // si el avion esta sobre la tarjeta (o muy cerca) lo saca por el borde mas cercano
        {
            Rectangle prohibida = Rectangle.Inflate(tarjeta, 30, 30);
            if (prohibida.Contains((int)avionX, (int)avionY))
            {
                float izquierda = avionX - prohibida.Left;
                float derecha = prohibida.Right - avionX;
                float arriba = avionY - prohibida.Top;
                float abajo = prohibida.Bottom - avionY;
                float menor = Math.Min(Math.Min(izquierda, derecha), Math.Min(arriba, abajo));
                if (menor == izquierda) { avionX = prohibida.Left; }
                else if (menor == derecha) { avionX = prohibida.Right; }
                else if (menor == arriba) { avionY = prohibida.Top; }
                else { avionY = prohibida.Bottom; }
            }
        }

        private void reloj_Tick(object sender, EventArgs e)
        // cada 20 ms mueve el avion (sigue al raton, hace el bucle, se aparta o despega) y sacude la tarjeta si toca
        {
            Rectangle zona = new Rectangle((int)avionX - 45, (int)avionY - 45, 90, 90);
            Point raton = PointToClient(Cursor.Position);
            double dx = raton.X - avionX;
            double dy = raton.Y - avionY;
            double distancia = Math.Sqrt(dx * dx + dy * dy);
            double velocidad = distancia * 0.07;
            if (velocidad < 3) { velocidad = 3; }
            if (velocidad > 10) { velocidad = 10; }

            if (despegando)
            {
                // sube hacia la esquina de arriba a la derecha cada vez mas rapido y mas grande
                GirarHacia(-0.7);
                ciclosDespegue++;
                velocidad = 8 + ciclosDespegue * 0.8;
                avionEscala = 1.1F + ciclosDespegue * 0.03F;
            }
            else if (vuelta > 0)
            {
                // bucle rapido: da una vuelta completa en 25 ciclos
                rumbo += 2 * Math.PI / 25;
                vuelta--;
                velocidad = 6;
            }
            else
            {
                // si se escribe la contraseña se aleja del raton; si no, va hacia el
                double objetivo = Math.Atan2(dy, dx);
                if (txtPassword.Focused || txtRepetir.Focused)
                {
                    objetivo += Math.PI;
                }
                GirarHacia(objetivo);
            }

            // nunca se para, asi que si el raton no se mueve da vueltas
            avionX += (float)(Math.Cos(rumbo) * velocidad);
            avionY += (float)(Math.Sin(rumbo) * velocidad);
            if (!despegando)
            {
                // sin despegar no sale de la ventana
                if (avionX < 0) { avionX = 0; }
                if (avionY < 0) { avionY = 0; }
                if (avionX > ClientSize.Width) { avionX = ClientSize.Width; }
                if (avionY > ClientSize.Height) { avionY = ClientSize.Height; }
                ApartarDeTarjeta();
            }

            ActualizarEstela();
            zona = Rectangle.Union(zona, new Rectangle((int)avionX - 45, (int)avionY - 45, 90, 90));
            Invalidate(zona);

            if (sacudida > 0)
            {
                Sacudir();
            }
            // se abre la pagina principal al salir de la ventana, o por tiempo para no bloquear nunca el acceso
            if (despegando && (avionX > ClientSize.Width + 40 || avionY < -40 || ciclosDespegue >= 100))
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void GirarHacia(double objetivo)
        // gira el rumbo del avion un poco hacia el angulo objetivo (radianes) por el camino mas corto
        {
            double dif = objetivo - rumbo;
            while (dif > Math.PI) { dif -= 2 * Math.PI; }
            while (dif < -Math.PI) { dif += 2 * Math.PI; }
            double giro = dif * 0.15;
            if (giro > 0.1) { giro = 0.1; }
            if (giro < -0.1) { giro = -0.1; }
            rumbo += giro;
        }

        private void Sacudir()
        // mueve la tarjeta y sus controles al siguiente desplazamiento pequeño de la sacudida
        {
            int nuevo = pasosSacudida[(pasosSacudida.Length * 2 - sacudida) / 2];
            int delta = nuevo - desplazado;
            foreach (Control c in this.Controls)
            {
                c.Left += delta;
            }
            tarjeta.X += delta;
            desplazado = nuevo;
            sacudida--;
            Invalidate();
        }

        private void FormLogin_MouseDown(object sender, MouseEventArgs e)
        // si se pulsa sobre el avion hace un bucle
        {
            double dx = e.X - avionX;
            double dy = e.Y - avionY;
            if (!despegando && vuelta == 0 && Math.Sqrt(dx * dx + dy * dy) < 30)
            {
                vuelta = 25;
            }
        }

        private void ActualizarEstela()
        // ilumina los puntos cercanos al avion y apaga poco a poco los demas
        {
            for (int i = 0; i < brillo.GetLength(0); i++)
            {
                for (int j = 0; j < brillo.GetLength(1); j++)
                {
                    float antes = brillo[i, j];
                    float px = 12 + 24 * i;
                    float py = 12 + 24 * j;
                    float d = (float)Math.Sqrt((px - avionX) * (px - avionX) + (py - avionY) * (py - avionY));
                    if (d < 30)
                    {
                        brillo[i, j] = 1;
                    }
                    else if (antes > 0)
                    {
                        brillo[i, j] = antes - 0.025F;
                        if (brillo[i, j] < 0) { brillo[i, j] = 0; }
                    }
                    if (antes > 0 || brillo[i, j] > 0)
                    {
                        Invalidate(new Rectangle((int)px - 5, (int)py - 5, 10, 10));
                    }
                }
            }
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
        // dibuja el fondo de puntos con la estela, la tarjeta blanca con sombra, el icono y el avion mascota
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            SolidBrush punto = new SolidBrush(Color.FromArgb(214, 219, 227));
            for (int i = 0; 12 + 24 * i < ClientSize.Width && i < brillo.GetLength(0); i++)
            {
                for (int j = 0; 12 + 24 * j < ClientSize.Height && j < brillo.GetLength(1); j++)
                {
                    int x = 12 + 24 * i;
                    int y = 12 + 24 * j;
                    g.FillEllipse(punto, x - 1, y - 1, 3, 3);
                    if (brillo[i, j] > 0)
                    {
                        // punto azul que se desvanece segun su brillo
                        SolidBrush luz = new SolidBrush(Color.FromArgb((int)(brillo[i, j] * 255), 37, 99, 235));
                        float r = 1.5F + 2 * brillo[i, j];
                        g.FillEllipse(luz, x + 0.5F - r, y + 0.5F - r, 2 * r, 2 * r);
                        luz.Dispose();
                    }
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
            avion.Dibujar(g, Brushes.White, icono.X + 22, icono.Y + 22, 1, -90);

            // avion mascota que sigue al raton, por encima del fondo y por debajo de los controles
            SolidBrush cuerpo = new SolidBrush(Color.FromArgb(24, 31, 45));
            avion.Dibujar(g, cuerpo, avionX, avionY, avionEscala, (float)(rumbo * 180 / Math.PI));
            cuerpo.Dispose();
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
                // el avion despega y cuando sale de la ventana el reloj cierra el formulario
                usuario = nombre;
                btnEntrar.Enabled = false;
                lnkModo.Enabled = false;
                despegando = true;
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
            sacudida = pasosSacudida.Length * 2;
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
            reloj.Stop();
            reloj.Dispose();
            gestion.Cerrar();
        }
    }
}
