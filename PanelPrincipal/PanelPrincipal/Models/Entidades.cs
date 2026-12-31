namespace GestionCalificaciones.Models;

public enum RolUsuario { Admin, Docente, Alumno }
public enum EstadoSolicitud { Pendiente, Aprobada, Denegada }

public class Usuario
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public RolUsuario Rol { get; set; }
}

public class GrupoMateria
{
    public int Id { get; set; }
    public string CodigoMateria { get; set; } = string.Empty;
    public string NombreMateria { get; set; } = string.Empty;
    public string Grupo { get; set; } = string.Empty;
    public int DocenteId { get; set; }
    public bool Disponible { get; set; } = true;
    public string Descripcion => CodigoMateria + " - " + NombreMateria + " (" + Grupo + ")";
}

public class SolicitudInscripcion
{
    public int Id { get; set; }
    public int AlumnoId { get; set; }
    public int GrupoMateriaId { get; set; }
    public EstadoSolicitud Estado { get; set; } = EstadoSolicitud.Pendiente;
}

public class Inscripcion
{
    public int Id { get; set; }
    public int AlumnoId { get; set; }
    public int GrupoMateriaId { get; set; }
    public decimal? NotaDefinitiva { get; set; }
}

public class Resumen
{
    public int TotalSolicitudes { get; set; }
    public int Pendientes { get; set; }
    public int Aprobadas { get; set; }
    public int TotalInscripciones { get; set; }
    public decimal? Promedio { get; set; }
}