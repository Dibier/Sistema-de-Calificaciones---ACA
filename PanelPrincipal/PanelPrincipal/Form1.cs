using System;
using System.Data;
using System.Windows.Forms;
using GestionCalificaciones.Models;
using GestionCalificaciones.Services;

namespace PanelPrincipal
{
    public partial class Form1 : Form
    {
        private readonly SistemaCalificacionesService _servicio = new SistemaCalificacionesService();

        public Usuario UsuarioActual { get; set; }
        public bool CerrarSesion { get; private set; }

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (UsuarioActual == null)
            {
                Close();
                return;
            }

            cboAlumno.DisplayMember = "Nombre";
            cboAlumno.ValueMember = "Id";
            cboAlumno.DataSource = _servicio.ObtenerAlumnos();

            cboGrupo.DisplayMember = "Descripcion";
            cboGrupo.ValueMember = "Id";
            cboGrupo.DataSource = _servicio.ObtenerGruposDisponibles();

            bool esAdmin = UsuarioActual.Rol == RolUsuario.Admin;
            bool esDocente = UsuarioActual.Rol == RolUsuario.Docente;
            bool esAlumno = UsuarioActual.Rol == RolUsuario.Alumno;

            btnSolicitar.Enabled = esAlumno;
            btnAprobar.Enabled = esAdmin;
            btnDenegar.Enabled = esAdmin;
            btnNota.Enabled = esDocente;
            cboAlumno.Enabled = esAlumno;
            cboGrupo.Enabled = esAlumno;

            if (esAlumno)
                cboAlumno.SelectedValue = UsuarioActual.Id;

            Text = "Sistema de Gestión de Calificaciones - " + UsuarioActual.Nombre + " (" + UsuarioActual.Rol + ")";
            lblSesion.Text = "Sesión: " + UsuarioActual.Nombre + Environment.NewLine + "Rol: " + UsuarioActual.Rol;
            lblEstado.Text = "Sesión iniciada como " + UsuarioActual.Nombre + ".";
            ActualizarTablas();
        }

        private void ActualizarTablas()
        {
            dgvSolicitudes.Rows.Clear();
            DataTable solicitudes = _servicio.ObtenerSolicitudes();
            foreach (DataRow fila in solicitudes.Rows)
            {
                dgvSolicitudes.Rows.Add(fila["Id"], fila["Alumno"], fila["GrupoMateria"], fila["Estado"]);
            }

            dgvInscripciones.Rows.Clear();
            DataTable inscripciones = _servicio.ObtenerInscripciones();
            foreach (DataRow fila in inscripciones.Rows)
            {
                string nota = fila.IsNull("NotaDefinitiva")
                    ? "Sin nota"
                    : Convert.ToDecimal(fila["NotaDefinitiva"]).ToString("0.0");
                dgvInscripciones.Rows.Add(fila["Id"], fila["Alumno"], fila["GrupoMateria"], nota);
            }

            Resumen resumen = _servicio.ObtenerResumen();
            string promedio = resumen.Promedio.HasValue
                ? resumen.Promedio.Value.ToString("0.0")
                : "Sin notas";
            lblResumen.Text = "Solicitudes: " + resumen.TotalSolicitudes
                + "   |   Pendientes: " + resumen.Pendientes
                + "   |   Aprobadas: " + resumen.Aprobadas
                + "   |   Inscripciones: " + resumen.TotalInscripciones
                + "   |   Promedio: " + promedio;
        }

        private void btnSolicitar_Click(object sender, EventArgs e)
        {
            if (cboAlumno.SelectedValue == null || cboGrupo.SelectedValue == null)
            {
                lblEstado.Text = "Selecciona un alumno y un grupo-materia.";
                return;
            }

            int alumnoId = Convert.ToInt32(cboAlumno.SelectedValue);
            int grupoId = Convert.ToInt32(cboGrupo.SelectedValue);
            var resultado = _servicio.SolicitarInscripcion(alumnoId, grupoId);
            lblEstado.Text = resultado.Mensaje;
            ActualizarTablas();
        }

        private void btnAprobar_Click(object sender, EventArgs e)
        {
            ResolverSolicitud(true);
        }

        private void btnDenegar_Click(object sender, EventArgs e)
        {
            ResolverSolicitud(false);
        }

        private void ResolverSolicitud(bool aprobar)
        {
            if (dgvSolicitudes.SelectedRows.Count == 0)
            {
                lblEstado.Text = "Selecciona una solicitud en la tabla.";
                return;
            }

            int solicitudId = Convert.ToInt32(dgvSolicitudes.SelectedRows[0].Cells["colSolicitud"].Value);
            var resultado = _servicio.ResolverSolicitud(UsuarioActual.Id, solicitudId, aprobar);
            lblEstado.Text = resultado.Mensaje;
            ActualizarTablas();
        }

        private void btnNota_Click(object sender, EventArgs e)
        {
            if (dgvInscripciones.SelectedRows.Count == 0)
            {
                lblEstado.Text = "Selecciona una inscripción en la tabla.";
                return;
            }

            int inscripcionId = Convert.ToInt32(dgvInscripciones.SelectedRows[0].Cells["colInscripcion"].Value);
            using (var frm = new FrmNota())
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    var resultado = _servicio.AsignarNotaDefinitiva(UsuarioActual.Id, inscripcionId, frm.Nota);
                    lblEstado.Text = resultado.Mensaje;
                    ActualizarTablas();
                }
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            CerrarSesion = true;
            Close();
        }
    }
}
