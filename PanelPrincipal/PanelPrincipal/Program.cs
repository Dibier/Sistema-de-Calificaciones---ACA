using System;
using System.Windows.Forms;
using GestionCalificaciones.Datos;
using GestionCalificaciones.Models;

namespace PanelPrincipal
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                Conexion.Inicializar();

                while (true)
                {
                    Usuario usuario = null;
                    using (var login = new FrmLogin())
                    {
                        if (login.ShowDialog() != DialogResult.OK)
                            break;
                        usuario = login.UsuarioLogueado;
                    }

                    var principal = new Form1 { UsuarioActual = usuario };
                    Application.Run(principal);

                    if (!principal.CerrarSesion)
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al iniciar el sistema: " + ex.Message,
                    "Sistema de Gestión de Calificaciones", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
