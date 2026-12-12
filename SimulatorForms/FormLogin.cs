using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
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

        // Constructores

        public FormLogin(string baseDatos)
        // recibe el fichero de la base de datos, que se abre al cargar el formulario
        {
            InitializeComponent();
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
                btnRegistrar.Enabled = false;
            }
        }

        private bool DatosEscritos()
        // comprueba que se han escrito el usuario y la contraseña; si no, avisa.
        // Devuelve true si estan los dos
        {
            if (txtUsuario.Text.Trim() == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Escribe el usuario y la contraseña.");
                return false;
            }
            return true;
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        // entra si el usuario y la contraseña son correctos
        {
            if (DatosEscritos())
            {
                try
                {
                    string nombre = txtUsuario.Text.Trim();
                    if (gestion.Login(nombre, txtPassword.Text))
                    {
                        usuario = nombre;
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else if (gestion.ExisteUsuario(nombre))
                    {
                        MessageBox.Show("La contraseña no es correcta.");
                    }
                    else
                    {
                        MessageBox.Show("El usuario " + nombre + " no existe. Pulsa Registrarse para crearlo.");
                    }
                }
                catch (SQLiteException)
                {
                    MessageBox.Show("La base de datos de usuarios no es correcta (falta la tabla de usuarios).",
                        "Base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        // registra un usuario nuevo con el nombre y la contraseña escritos y entra con el
        {
            if (DatosEscritos())
            {
                try
                {
                    string nombre = txtUsuario.Text.Trim();
                    if (gestion.Registrar(nombre, txtPassword.Text))
                    {
                        MessageBox.Show("Usuario " + nombre + " registrado.");
                        usuario = nombre;
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Ya existe un usuario llamado " + nombre + ". Elige otro nombre.");
                    }
                }
                catch (SQLiteException)
                {
                    MessageBox.Show("La base de datos de usuarios no es correcta (falta la tabla de usuarios).",
                        "Base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void FormLogin_FormClosed(object sender, FormClosedEventArgs e)
        // al cerrar el formulario cerramos la base de datos
        {
            gestion.Cerrar();
        }
    }
}
