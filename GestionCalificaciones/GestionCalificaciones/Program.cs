using GestionCalificaciones.Models;
using GestionCalificaciones.Services;

var servicio = new SistemaCalificacionesService();

// Datos semilla
servicio.Usuarios.AddRange(new Usuario[]
{
    new Usuario { Id = 1, Nombre = "Admin General", Rol = RolUsuario.Admin },
    new Usuario { Id = 2, Nombre = "Docente López", Rol = RolUsuario.Docente },
    new Usuario { Id = 3, Nombre = "Alumno Pérez", Rol = RolUsuario.Alumno }
});

servicio.Grupos.Add(new GrupoMateria
{
    Id = 10,
    CodigoMateria = "MAT101",
    NombreMateria = "Cálculo I",
    Grupo = "G1",
    DocenteId = 2,
    Disponible = true
});

// 1. Alumno solicita inscripción
var r1 = servicio.SolicitarInscripcion(alumnoId: 3, grupoId: 10);
Console.WriteLine($"Solicitud: {r1.Mensaje}");

// 2. Admin aprueba
var r2 = servicio.ResolverSolicitud(adminId: 1, solicitudId: 1, aprobar: true);
Console.WriteLine($"Resolución: {r2.Mensaje}");

// 3. Docente asigna nota definitiva
var r3 = servicio.AsignarNotaDefinitiva(docenteId: 2, inscripcionId: 1, nota: 4.3m);
Console.WriteLine($"Nota: {r3.Mensaje}");