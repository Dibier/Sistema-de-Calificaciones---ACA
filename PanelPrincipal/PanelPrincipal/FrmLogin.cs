using System;
using System.Windows.Forms;
using GestionCalificaciones.Models;
using GestionCalificaciones.Services;

namespace PanelPrincipal
{
    public partial class FrmLogin : Form
    {
        private readonly SistemaCalificacionesService _servicio = new SistemaCalificacionesService();

        public Usuario UsuarioLogueado { get; private set; }

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            var resultado = _servicio.IniciarSesion(txtUsuario.Text, txtClave.Text);
            if (!resultado.Ok)
            {
                lblMensaje.Text = resultado.Mensaje;
                return;
            }

            UsuarioLogueado = resultado.UsuarioLogueado;
            DialogResult = DialogResult.OK;
        }

        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
