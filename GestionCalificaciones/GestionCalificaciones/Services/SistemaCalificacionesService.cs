using System.Linq;
using GestionCalificaciones.Models;

namespace GestionCalificaciones.Services;

public class SistemaCalificacionesService
{
    public List<Usuario> Usuarios { get; } = new List<Usuario>();
    public List<GrupoMateria> Grupos { get; } = new List<GrupoMateria>();
    public List<SolicitudInscripcion> Solicitudes { get; } = new List<SolicitudInscripcion>();
    public List<Inscripcion> Inscripciones { get; } = new List<Inscripcion>();

    private int _nextSolicitudId = 1;
    private int _nextInscripcionId = 1;

    public (bool Ok, string Mensaje) SolicitarInscripcion(int alumnoId, int grupoId)
    {
        var alumno = Usuarios.FirstOrDefault(u => u.Id == alumnoId && u.Rol == RolUsuario.Alumno);
        if (alumno is null) return (false, "Alumno no válido.");

        var grupo = Grupos.FirstOrDefault(g => g.Id == grupoId && g.Disponible);
        if (grupo is null) return (false, "Grupo-materia no disponible.");

        if (Inscripciones.Any(i => i.AlumnoId == alumnoId && i.GrupoMateriaId == grupoId))
            return (false, "Ya estás inscrito en este grupo-materia.");

        if (Solicitudes.Any(s => s.AlumnoId == alumnoId && s.GrupoMateriaId == grupoId && s.Estado == EstadoSolicitud.Pendiente))
            return (false, "Ya existe una solicitud pendiente para este grupo-materia.");

        Solicitudes.Add(new SolicitudInscripcion
        {
            Id = _nextSolicitudId++,
            AlumnoId = alumnoId,
            GrupoMateriaId = grupoId,
            Estado = EstadoSolicitud.Pendiente
        });

        return (true, "Solicitud registrada en estado Pendiente.");
    }

    public (bool Ok, string Mensaje) ResolverSolicitud(int adminId, int solicitudId, bool aprobar)
    {
        var admin = Usuarios.FirstOrDefault(u => u.Id == adminId && u.Rol == RolUsuario.Admin);
        if (admin is null) return (false, "Solo un administrador puede resolver solicitudes.");

        var solicitud = Solicitudes.FirstOrDefault(s => s.Id == solicitudId);
        if (solicitud is null) return (false, "Solicitud no encontrada.");
        if (solicitud.Estado != EstadoSolicitud.Pendiente)
            return (false, $"La solicitud ya fue resuelta ({solicitud.Estado}).");

        if (!aprobar)
        {
            solicitud.Estado = EstadoSolicitud.Denegada;
            return (true, "Solicitud denegada.");
        }

        solicitud.Estado = EstadoSolicitud.Aprobada;

        if (!Inscripciones.Any(i => i.AlumnoId == solicitud.AlumnoId && i.GrupoMateriaId == solicitud.GrupoMateriaId))
        {
            Inscripciones.Add(new Inscripcion
            {
                Id = _nextInscripcionId++,
                AlumnoId = solicitud.AlumnoId,
                GrupoMateriaId = solicitud.GrupoMateriaId
            });
        }

        return (true, "Solicitud aprobada y alumno inscrito.");
    }

    public (bool Ok, string Mensaje) AsignarNotaDefinitiva(int docenteId, int inscripcionId, decimal nota)
    {
        var docente = Usuarios.FirstOrDefault(u => u.Id == docenteId && u.Rol == RolUsuario.Docente);
        if (docente is null) return (false, "Solo un docente puede asignar notas.");

        if (nota < 0m || nota > 5m)
            return (false, "La nota debe estar entre 0.0 y 5.0.");

        var inscripcion = Inscripciones.FirstOrDefault(i => i.Id == inscripcionId);
        if (inscripcion is null) return (false, "Inscripción no encontrada.");

        var grupo = Grupos.FirstOrDefault(g => g.Id == inscripcion.GrupoMateriaId);
        if (grupo is null || grupo.DocenteId != docenteId)
            return (false, "No eres el docente asignado a este grupo-materia.");

        inscripcion.NotaDefinitiva = nota;
        return (true, $"Nota definitiva {nota:0.0} guardada.");
    }
}