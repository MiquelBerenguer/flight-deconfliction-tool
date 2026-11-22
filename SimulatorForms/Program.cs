using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SimulatorForms
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Primero hay que entrar con un usuario; si se cierra el login, la aplicacion termina
            FormLogin formLogin = new FormLogin();
            if (formLogin.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new FormPrincipal(formLogin.GetUsuario()));
            }
        }
    }
}
