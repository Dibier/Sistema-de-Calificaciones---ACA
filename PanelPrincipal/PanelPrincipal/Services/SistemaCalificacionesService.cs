using System.Collections.Generic;
using System.Data;
using GestionCalificaciones.Datos;
using GestionCalificaciones.Models;

namespace GestionCalificaciones.Services;

public class SistemaCalificacionesService
{
    public (bool Ok, Usuario UsuarioLogueado, string Mensaje) IniciarSesion(string usuario, string clave)
    {
        if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(clave))
            return (false, null, "Escribe tu usuario y contraseña.");

        var encontrado = Conexion.Login(usuario.Trim(), clave);
        if (encontrado is null)
            return (false, null, "Usuario o contraseña incorrectos.");

        return (true, encontrado, "Bienvenido, " + encontrado.Nombre);
    }

    public List<Usuario> ObtenerAlumnos() => Conexion.ObtenerAlumnos();

    public List<GrupoMateria> ObtenerGruposDisponibles() => Conexion.ObtenerGruposDisponibles();

    public DataTable ObtenerSolicitudes() => Conexion.ObtenerSolicitudes();

    public DataTable ObtenerInscripciones() => Conexion.ObtenerInscripciones();

    public Resumen ObtenerResumen() => Conexion.ObtenerResumen();

    public (bool Ok, string Mensaje) SolicitarInscripcion(int alumnoId, int grupoId)
    {
        var alumno = Conexion.BuscarUsuario(alumnoId);
        if (alumno is null || alumno.Rol != RolUsuario.Alumno) return (false, "Alumno no válido.");

        var grupo = Conexion.BuscarGrupo(grupoId);
        if (grupo is null || !grupo.Disponible) return (false, "Grupo-materia no disponible.");

        if (Conexion.AlumnoInscrito(alumnoId, grupoId))
            return (false, "Ya estás inscrito en este grupo-materia.");

        if (Conexion.TieneSolicitudPendiente(alumnoId, grupoId))
            return (false, "Ya existe una solicitud pendiente para este grupo-materia.");

        Conexion.InsertarSolicitud(alumnoId, grupoId, EstadoSolicitud.Pendiente.ToString());

        return (true, "Solicitud registrada en estado Pendiente.");
    }

    public (bool Ok, string Mensaje) ResolverSolicitud(int adminId, int solicitudId, bool aprobar)
    {
        var admin = Conexion.BuscarUsuario(adminId);
        if (admin is null || admin.Rol != RolUsuario.Admin) return (false, "Solo un administrador puede resolver solicitudes.");

        var solicitud = Conexion.BuscarSolicitud(solicitudId);
        if (solicitud is null) return (false, "Solicitud no encontrada.");
        if (solicitud.Estado != EstadoSolicitud.Pendiente)
            return (false, $"La solicitud ya fue resuelta ({solicitud.Estado}).");

        if (!aprobar)
        {
            Conexion.CambiarEstadoSolicitud(solicitudId, EstadoSolicitud.Denegada.ToString());
            return (true, "Solicitud denegada.");
        }

        Conexion.CambiarEstadoSolicitud(solicitudId, EstadoSolicitud.Aprobada.ToString());

        if (!Conexion.AlumnoInscrito(solicitud.AlumnoId, solicitud.GrupoMateriaId))
        {
            Conexion.InsertarInscripcion(solicitud.AlumnoId, solicitud.GrupoMateriaId);
        }

        return (true, "Solicitud aprobada y alumno inscrito.");
    }

    public (bool Ok, string Mensaje) AsignarNotaDefinitiva(int docenteId, int inscripcionId, decimal nota)
    {
        var docente = Conexion.BuscarUsuario(docenteId);
        if (docente is null || docente.Rol != RolUsuario.Docente) return (false, "Solo un docente puede asignar notas.");

        if (nota < 0m || nota > 5m)
            return (false, "La nota debe estar entre 0.0 y 5.0.");

        var inscripcion = Conexion.BuscarInscripcion(inscripcionId);
        if (inscripcion is null) return (false, "Inscripción no encontrada.");

        var grupo = Conexion.BuscarGrupo(inscripcion.GrupoMateriaId);
        if (grupo is null || grupo.DocenteId != docenteId)
            return (false, "No eres el docente asignado a este grupo-materia.");

        Conexion.GuardarNota(inscripcionId, nota);
        return (true, $"Nota definitiva {nota:0.0} guardada.");
    }
}
