using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace SimulatorForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        // abre el login y, si el usuario entra, el formulario principal
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Los decimales se escriben siempre con punto, sea cual sea el idioma del PC.
            // Sin esto, en un Windows en español "0.5" se leia como 5 sin dar error.
            // Al quitar el separador de miles, "0,5" da error en vez de leerse como 5.
            CultureInfo cultura = (CultureInfo)CultureInfo.InvariantCulture.Clone();
            cultura.NumberFormat.NumberGroupSeparator = "";
            Thread.CurrentThread.CurrentCulture = cultura;

            // Una sola base de datos, junto al programa, con las tablas de usuarios y compañias
            string baseDatos = Path.Combine(Application.StartupPath, "datos.sqlite");

            // Primero hay que entrar con un usuario; si se cierra el login, la aplicacion termina
            // Si el controlador pulsa Cerrar sesión, se vuelve a pedir el login
            FormLogin formLogin = new FormLogin(baseDatos);
            while (formLogin.ShowDialog() == DialogResult.OK)
            {
                FormPrincipal formPrincipal = new FormPrincipal(formLogin.GetUsuario(), baseDatos);
                Application.Run(formPrincipal);
                if (!formPrincipal.GetCerrarSesion())
                {
                    break;
                }
                formLogin = new FormLogin(baseDatos);
            }
        }
    }
}
