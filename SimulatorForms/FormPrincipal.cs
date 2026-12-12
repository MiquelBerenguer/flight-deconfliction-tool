using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using FlightLib;

namespace SimulatorForms
{
    public partial class FormPrincipal : Form
    {
        // Atributos

        Simulacion simulacion; // vuelos cargados y parametros introducidos por el usuario
        GestionCompanias companias; // acceso a la tabla de compañias de la base de datos
        bool hayCompanias; // si se ha podido abrir la tabla de compañias
        bool cerrarSesion; // true si el controlador ha pulsado Cerrar sesión (vuelve al login)

        // Constructores

        public FormPrincipal(string usuario, string baseDatos)
        // recibe el nombre del usuario que ha entrado y el fichero de la base de datos
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            simulacion = new Simulacion();
            lblControlador.Text = "Controlador: " + usuario + " ▾";
            ConfigurarTabla();
            ConfigurarTablaCompanias();
            ConfigurarPestanaParametros();
            MostrarPestana(pnlVuelos, btnPestanaVuelos);

            companias = new GestionCompanias();
            hayCompanias = companias.Iniciar(baseDatos);
            if (!hayCompanias)
            {
                MessageBox.Show("No se puede leer la tabla de compañías de la base de datos:\n" + baseDatos +
                    "\n\nLos vuelos se mostrarán sin teléfono ni email.", "Base de datos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                companiasToolStripMenuItem.Enabled = false;
                btnPestanaCompanias.Enabled = false;
            }
            ActualizarEstado();
        }

        // Metodos

        private CompaniaList ListaCompanias()
        // devuelve las compañias de la base de datos, o una lista vacia si no se ha podido abrir
        {
            if (hayCompanias)
            {
                return companias.GetLista();
            }
            return new CompaniaList();
        }

        private void ConfigurarTabla()
        // pone los titulos de las columnas de la tabla de vuelos
        {
            dgvVuelos.ColumnCount = 7;
            dgvVuelos.Columns[0].HeaderText = "Vuelo";
            dgvVuelos.Columns[1].HeaderText = "Compañía";
            dgvVuelos.Columns[2].HeaderText = "Teléfono";
            dgvVuelos.Columns[3].HeaderText = "Email";
            dgvVuelos.Columns[4].HeaderText = "Nivel";
            dgvVuelos.Columns[5].HeaderText = "Velocidad";
            dgvVuelos.Columns[6].HeaderText = "Conflicto";
        }

        private void ConfigurarPestanaParametros()
        // pone en los campos los parametros ya guardados; la separacion vertical siempre tiene valor (por defecto 10)
        {
            if (simulacion.TieneParametros())
            {
                txtDistancia.Text = simulacion.GetDistanciaSeguridad().ToString();
                txtCiclo.Text = simulacion.GetTiempoCiclo().ToString();
            }
            txtSeparacion.Text = simulacion.GetSeparacionVertical().ToString();
        }

        private bool LeerParametros(out double distancia, out double ciclo, out int separacion)
        // lee los tres campos y pone en rojo debajo de cada uno el error si no es valido; devuelve true si todos lo son
        {
            lblErrDistancia.Text = "";
            lblErrSeparacion.Text = "";
            lblErrCiclo.Text = "";
            lblGuardado.Visible = false;

            bool correcto = true;
            if (!double.TryParse(txtDistancia.Text.Replace(',', '.'), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out distancia) || distancia <= 0)
            {
                lblErrDistancia.Text = "Escribe un número mayor que 0 (decimales con punto o coma, por ejemplo 0.5).";
                correcto = false;
            }
            if (!int.TryParse(txtSeparacion.Text, out separacion) || separacion <= 0)
            {
                lblErrSeparacion.Text = "Escribe un número entero mayor que 0 (por ejemplo 10).";
                correcto = false;
            }
            if (!double.TryParse(txtCiclo.Text.Replace(',', '.'), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out ciclo) || ciclo <= 0)
            {
                lblErrCiclo.Text = "Escribe un número mayor que 0 (decimales con punto o coma, por ejemplo 0.5).";
                correcto = false;
            }
            return correcto;
        }

        private void ConfigurarTablaCompanias()
        // pone las columnas de la tabla de compañias: nombre, telefono, email y un boton Borrar en cada fila
        {
            dgvCompanias.Columns.Add("colNombre", "Compañía");
            dgvCompanias.Columns["colNombre"].DataPropertyName = "Compañía";
            dgvCompanias.Columns.Add("colTelefono", "Teléfono");
            dgvCompanias.Columns["colTelefono"].DataPropertyName = "Teléfono";
            dgvCompanias.Columns.Add("colEmail", "Email");
            dgvCompanias.Columns["colEmail"].DataPropertyName = "Email";

            DataGridViewButtonColumn colBorrar = new DataGridViewButtonColumn();
            colBorrar.Name = "colBorrar";
            colBorrar.HeaderText = "";
            colBorrar.Text = "Borrar";
            colBorrar.UseColumnTextForButtonValue = true;
            dgvCompanias.Columns.Add(colBorrar);
        }

        private void MostrarCompanias()
        // vuelve a leer las compañias de la base de datos y las pone en la tabla
        {
            if (!hayCompanias)
            {
                return;
            }
            DataTable dt = companias.GetCompanias();
            dgvCompanias.DataSource = dt;
            dgvCompanias.Visible = dt.Rows.Count > 0;
            lblVacioCompanias.Visible = dt.Rows.Count == 0;
        }

        private void MostrarMensajeCompania(string texto, bool esError)
        // pone el aviso debajo de la tabla de compañias: en rojo si es un error y en verde si ha salido bien
        {
            lblMensajeCompania.Text = texto;
            lblMensajeCompania.ForeColor = esError ? Color.FromArgb(200, 40, 40) : Color.FromArgb(30, 140, 70);
        }

        private void btnAñadirCompania_Click(object sender, EventArgs e)
        // comprueba los datos escritos y añade la compañia; los avisos salen en la propia pestaña
        {
            Compania compania = new Compania(txtNombreCompania.Text.Trim(), txtTelefonoCompania.Text.Trim(), txtEmailCompania.Text.Trim());

            // Las reglas de que datos son validos estan en Compania; aqui solo mostramos el aviso
            int resultado = compania.Validar();
            if (resultado == -1)
            {
                MostrarMensajeCompania("El nombre no puede estar vacío ni tener espacios: tiene que ser igual que en el fichero de vuelos (por ejemplo AirEuropa).", true);
                txtNombreCompania.Focus();
            }
            else if (resultado == -2)
            {
                MostrarMensajeCompania("El teléfono tiene que tener entre 9 y 15 números, sin letras ni espacios (puede empezar por +). Ejemplo: +34912345678", true);
                txtTelefonoCompania.Focus();
            }
            else if (resultado == -3)
            {
                MostrarMensajeCompania("El email no es correcto. Ejemplo: operaciones@compania.com", true);
                txtEmailCompania.Focus();
            }
            else if (!companias.Añadir(compania))
            {
                MostrarMensajeCompania("Ya existe una compañía llamada " + compania.GetNombre() + ".", true);
                txtNombreCompania.Focus();
            }
            else
            {
                txtNombreCompania.Text = "";
                txtTelefonoCompania.Text = "";
                txtEmailCompania.Text = "";
                MostrarMensajeCompania("Compañía " + compania.GetNombre() + " añadida.", false);
                MostrarCompanias();
                ActualizarEstado();
                txtNombreCompania.Focus();
            }
        }

        private void dgvCompanias_CellContentClick(object sender, DataGridViewCellEventArgs e)
        // si se pulsa el boton Borrar de una fila, borra la compañia de esa fila
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dgvCompanias.Columns["colBorrar"].Index)
            {
                BorrarCompania(Convert.ToString(dgvCompanias.Rows[e.RowIndex].Cells["colNombre"].Value));
            }
        }

        private void BorrarCompania(string nombre)
        // pide confirmacion y borra la compañia de la base de datos; despues actualiza las tablas
        {
            string pregunta = "¿Seguro que quieres borrar la compañía " + nombre + "?";
            if (simulacion.TieneVuelos() && simulacion.GetVuelos().UsaCompania(nombre))
            {
                pregunta = pregunta + "\n\nHay vuelos cargados de esta compañía: se mostrarán sin teléfono ni email.";
            }

            if (MessageBox.Show(pregunta, "Borrar compañía", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                companias.Borrar(nombre);
                MostrarMensajeCompania("Compañía " + nombre + " borrada.", false);
                MostrarCompanias();
                ActualizarEstado();
            }
        }

        private void MostrarPestana(Panel contenido, Button pestana)
        // muestra solo el contenido de la pestaña elegida y pone la linea azul debajo de su nombre
        {
            pnlVuelos.Visible = (contenido == pnlVuelos);
            pnlCompanias.Visible = (contenido == pnlCompanias);
            pnlParametros.Visible = (contenido == pnlParametros);
            pnlLinea.Location = new Point(pestana.Left + 16, pnlTabs.Height - 3);
            pnlLinea.Width = pestana.Width - 32;
        }

        private void ActualizarEstado()
        // refresca la pestaña de vuelos: la tabla, el boton de simular y el aviso de lo que falta
        {
            RellenarTabla();

            bool hayVuelos = simulacion.TieneVuelos();
            bool hayParametros = simulacion.TieneParametros();
            lblVacio.Visible = !hayVuelos;
            dgvVuelos.Visible = hayVuelos;
            btnAbrirSimulacion.Enabled = hayVuelos && hayParametros;

            if (!hayVuelos)
            {
                lblAviso.Text = "Falta cargar el fichero de vuelos.";
            }
            else if (!hayParametros)
            {
                lblAviso.Text = "Falta introducir los parámetros (pestaña Parámetros).";
            }
            else
            {
                lblAviso.Text = "Todo listo: pulsa Abrir simulación.";
            }
        }

        private void RellenarTabla()
        // pone una fila por cada vuelo; si ya hay parametros, marca los que estan en conflicto
        {
            dgvVuelos.Rows.Clear();
            if (simulacion.TieneVuelos())
            {
                FlightPlanList vuelos = simulacion.GetVuelos();
                CompaniaList lista = ListaCompanias();
                bool[] enConflicto = null;
                if (simulacion.TieneParametros())
                {
                    enConflicto = simulacion.VuelosEnConflicto();
                }
                int i = 0;
                while (i < vuelos.Numero())
                {
                    AgregarFila(vuelos.GetFlightPlan(i), lista, enConflicto, i);
                    i++;
                }
            }
        }

        private void AgregarFila(FlightPlan vuelo, CompaniaList lista, bool[] enConflicto, int indice)
        // pone en una fila los datos de un vuelo; la compañia no registrada sale en ambar
        {
            string empresa = vuelo.GetEmpresa();
            string telefono = "-";
            string email = "-";
            Compania compania = lista.BuscarCompania(empresa);
            if (compania != null)
            {
                telefono = compania.GetTelefono();
                email = compania.GetEmail();
            }
            else
            {
                empresa = empresa + " (no registrada)";
            }

            // Sin parametros todavia no se puede saber si hay conflicto
            string conflicto = "● Sin calcular";
            Color colorConflicto = Color.Gray;
            if (enConflicto != null && enConflicto[indice])
            {
                conflicto = "● En conflicto";
                colorConflicto = Color.FromArgb(200, 40, 40);
            }
            else if (enConflicto != null)
            {
                conflicto = "● Sin conflicto";
                colorConflicto = Color.FromArgb(30, 140, 70);
            }

            int fila = dgvVuelos.Rows.Add(vuelo.GetId(), empresa, telefono, email,
                "FL" + vuelo.GetNivel(), vuelo.GetVelocidad().ToString("F2"), conflicto);
            dgvVuelos.Rows[fila].Cells[6].Style.ForeColor = colorConflicto;
            if (compania == null)
            {
                dgvVuelos.Rows[fila].Cells[1].Style.ForeColor = Color.FromArgb(200, 120, 0);
            }
        }

        private void btnPestanaVuelos_Click(object sender, EventArgs e)
        // muestra la pestaña de vuelos
        {
            MostrarPestana(pnlVuelos, btnPestanaVuelos);
        }

        private void btnPestanaCompanias_Click(object sender, EventArgs e)
        // muestra la pestaña de compañias y vuelve a leer la tabla de la base de datos
        {
            MostrarCompanias();
            MostrarPestana(pnlCompanias, btnPestanaCompanias);
        }

        private void btnPestanaParametros_Click(object sender, EventArgs e)
        // muestra la pestaña de parametros
        {
            MostrarPestana(pnlParametros, btnPestanaParametros);
        }

        private void btnGuardarParametros_Click(object sender, EventArgs e)
        // guarda los parametros si son correctos y refresca la pestaña de vuelos (conflictos y boton de simular)
        {
            double distancia;
            double ciclo;
            int separacion;
            if (LeerParametros(out distancia, out ciclo, out separacion))
            {
                simulacion.SetParametros(distancia, ciclo, separacion);
                ActualizarEstado();
                lblGuardado.Visible = true;
            }
        }

        private void btnCargar_Click(object sender, EventArgs e)
        // carga un fichero de vuelos, igual que el menu Vuelos
        {
            cargarVuelosToolStripMenuItem_Click(sender, e);
        }

        private void btnAbrirSimulacion_Click(object sender, EventArgs e)
        // abre la simulacion, igual que el menu Simulación > Simular
        {
            simularToolStripMenuItem_Click(sender, e);
        }

        private void lnkCerrarSesion_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        // cierra esta ventana y vuelve al login; Program vuelve a abrir el login
        {
            cerrarSesion = true;
            this.Close();
        }

        public bool GetCerrarSesion()
        // indica si el controlador ha pulsado Cerrar sesión
        { return cerrarSesion; }

        private void cargarVuelosToolStripMenuItem_Click(object sender, EventArgs e)
        // deja elegir el fichero de vuelos y lo carga
        {
            OpenFileDialog dialogo = new OpenFileDialog();
            dialogo.Title = "Elige el fichero de vuelos";
            dialogo.Filter = "Ficheros de texto (*.txt)|*.txt|Todos los ficheros (*.*)|*.*";
            // Si se escribe un nombre que no existe, avisamos nosotros (ver CargarFichero)
            dialogo.CheckFileExists = false;

            // Los ficheros de ejemplo estan en la carpeta Ficheros de la solucion
            string carpetaEjemplos = Path.GetFullPath(Path.Combine(Application.StartupPath, "..\\..\\..\\Ficheros"));
            if (Directory.Exists(carpetaEjemplos))
            {
                dialogo.InitialDirectory = carpetaEjemplos;
            }

            if (dialogo.ShowDialog() == DialogResult.OK)
            {
                CargarFichero(dialogo.FileName);
            }
        }

        private void CargarFichero(string fichero)
        // carga los vuelos del fichero y avisa de lo que haya ido mal.
        // Si hay un error, se quedan los vuelos que habia antes
        {
            FlightPlanList vuelos = new FlightPlanList();
            int resultado;
            try
            {
                resultado = vuelos.Cargar(fichero);
            }
            catch (IOException)
            {
                MessageBox.Show("No se ha podido leer el fichero " + fichero + ".", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (resultado == -1)
            {
                MessageBox.Show("No se encuentra el fichero:\n" + fichero, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (resultado == -2)
            {
                MessageBox.Show("El fichero no tiene ningún vuelo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (resultado > 0)
            {
                MessageBox.Show("Error en la línea " + resultado + " del fichero.\n\n" +
                    "Cada línea tiene que ser: ID Compañía X0 Y0 X1 Y1 Velocidad [Nivel]\n" +
                    "separados por un espacio, con números en las posiciones y la velocidad, " +
                    "velocidad mayor que 0, nivel entero 0 o mayor (si no se pone, FL300), " +
                    "origen distinto del destino y sin identificadores repetidos.",
                    "Error en el fichero", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                simulacion.SetVuelos(vuelos);
                ActualizarEstado();
                MessageBox.Show("Se han cargado " + vuelos.Numero() + " vuelos de " + Path.GetFileName(fichero) + ".");
                AvisarCompaniasNoRegistradas(vuelos);
            }
        }

        private void AvisarCompaniasNoRegistradas(FlightPlanList vuelos)
        // avisa si algun vuelo es de una compañia que no esta en la base de datos
        {
            List<string> noRegistradas = vuelos.CompaniasNoRegistradas(ListaCompanias());
            if (hayCompanias && noRegistradas.Count > 0)
            {
                MessageBox.Show("Estas compañías no están en la base de datos: " + string.Join(", ", noRegistradas) +
                    ".\n\nSus vuelos se mostrarán sin teléfono ni email. Puedes añadirlas en el menú Compañías.",
                    "Compañías", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void parametrosToolStripMenuItem_Click(object sender, EventArgs e)
        // muestra la pestaña de parametros, igual que el boton de la pestaña
        {
            MostrarPestana(pnlParametros, btnPestanaParametros);
        }

        private void listaVuelosToolStripMenuItem_Click(object sender, EventArgs e)
        // muestra la lista de vuelos que hay en el espacio aereo
        {
            if (!simulacion.TieneVuelos())
            {
                MessageBox.Show("Primero tienes que cargar un fichero de vuelos.");
            }
            else
            {
                FormDatos formDatos = new FormDatos(simulacion, ListaCompanias());
                formDatos.ShowDialog();
            }
        }

        private void simularToolStripMenuItem_Click(object sender, EventArgs e)
        // abre el formulario de simulacion si ya hay vuelos y parametros
        {
            if (!simulacion.TieneVuelos())
            {
                MessageBox.Show("Primero tienes que cargar un fichero de vuelos (menú Vuelos).");
            }
            else if (!simulacion.TieneParametros())
            {
                MessageBox.Show("Primero tienes que introducir la distancia de seguridad, la separación vertical y el tiempo de ciclo (pestaña Parámetros).");
            }
            else
            {
                FormSimulacion formSimulacion = new FormSimulacion(simulacion, ListaCompanias());
                formSimulacion.ShowDialog();
                ActualizarEstado();
            }
        }

        private void companiasToolStripMenuItem_Click(object sender, EventArgs e)
        // muestra la pestaña de compañias, igual que su boton
        {
            btnPestanaCompanias_Click(sender, e);
        }

        private void informeToolStripMenuItem_Click(object sender, EventArgs e)
        // muestra los cambios de velocidad hechos, con los datos de contacto de cada compañia
        {
            if (!simulacion.TieneVuelos())
            {
                MessageBox.Show("Primero tienes que cargar un fichero de vuelos (menú Vuelos).");
            }
            else
            {
                FormCambios formCambios = new FormCambios(simulacion.GetVuelos(), ListaCompanias());
                formCambios.ShowDialog();
            }
        }

        private void FormPrincipal_FormClosed(object sender, FormClosedEventArgs e)
        // al cerrar la aplicacion cerramos la base de datos
        {
            companias.Cerrar();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        // cierra la aplicacion
        {
            this.Close();
        }
    }
}
