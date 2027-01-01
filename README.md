# Sistema de Gestión de Calificaciones (ACA)

Aplicación de escritorio **WinForms (.NET Framework 4.7.2)** para gestionar solicitudes de inscripción a grupos-materia, aprobarlas o denegarlas, registrar inscripciones y asignar la nota definitiva (0.0 a 5.0).

## Estructura del proyecto

- `PanelPrincipal/PanelPrincipal/`: aplicación WinForms (entrega principal).
  - `Form1`, `FrmLogin`, `FrmNota`: formularios hechos con el diseñador de Visual Studio (`.cs`, `.Designer.cs`, `.resx`).
  - `Services/SistemaCalificacionesService.cs`: capa de lógica de negocio (validaciones por rol, duplicados, nota entre 0.0 y 5.0).
  - `Datos/Conexion.cs`: capa de datos con **SQLite** (`Microsoft.Data.Sqlite`), creación de tablas, datos de ejemplo, `INSERT/UPDATE` y consultas con `JOIN`.
  - `Models/Entidades.cs`: modelos del dominio.
- `PanelPrincipal/PanelPrincipal.slnx`: solución de la aplicación WinForms.
- `GestionCalificaciones/`: proyecto de consola base (lógica inicial del compañero).
- `GestionCalificaciones.sln`: solución del proyecto de consola.

## Cómo ejecutar

1. Abrir `PanelPrincipal/PanelPrincipal.slnx` en Visual Studio (o el archivo `PanelPrincipal/PanelPrincipal/PanelPrincipal.csproj`).
2. Visual Studio restaura automáticamente el paquete NuGet `Microsoft.Data.Sqlite`.
3. Ejecutar con **F5** o **Ctrl+F5**.

La base de datos `gestion.db` se crea automáticamente en `bin\Debug` la primera vez que se abre la aplicación. Si se borra ese archivo, se vuelven a crear las tablas y los datos de ejemplo.

## Usuarios de prueba

| Rol | Usuario | Clave | Nombre |
|---|---|---|---|
| Admin | `admin` | `admin123` | Admin General |
| Docente | `docente1` | `docente123` | Docente López (MAT101 Cálculo I y FIS102 Física I) |
| Docente | `docente2` | `docente123` | Docente Ramírez (PROG201 Programación II) |
| Alumno | `alumno1` | `alumno123` | Alumno Pérez |
| Alumno | `alumno2` | `alumno123` | Alumna Gómez |
| Alumno | `alumno3` | `alumno123` | Alumno Díaz |
| Alumno | `alumno4` | `alumno123` | Alumna Torres |
| Alumno | `alumno5` | `alumno123` | Alumno Ruiz |

Las claves se guardan en la base de datos como hash SHA256, no en texto plano.

## Roles y botones

- **Alumno**: solo puede *Solicitar inscripción* (elige alumno y grupo-materia en los combo box).
- **Docente**: solo puede *Asignar nota definitiva* a inscripciones de los grupos que dicta.
- **Admin**: solo puede *Aprobar* o *Denegar* solicitudes pendientes.
- **Cerrar sesión**: regresa al login para entrar con otro rol.

## Flujo sugerido para probar

1. Entrar como `admin` / `admin123`: aprobar la solicitud pendiente de la Alumna Torres (MAT101) y denegar la de Alumno Ruiz (PROG201).
2. Cerrar sesión y entrar como `docente1` / `docente123`: asignar nota a la inscripción de Alumno Díaz (FIS102). Probar con la de Alumno Pérez (PROG201) para ver que no lo deja porque ese grupo lo dicta otro docente.
3. Cerrar sesión y entrar como `alumno1` / `alumno123`: solicitar inscripción a FIS102; volver a intentarlo para ver la validación de solicitud pendiente.
4. En la franja superior se actualizan los totales: solicitudes, pendientes, aprobadas, inscripciones y promedio de notas.

## Base de datos

Tablas en SQLite: `Usuarios`, `GruposMateria`, `Solicitudes`, `Inscripciones`.

Las tablas del formulario se llenan con consultas `JOIN`:

```sql
SELECT s.Id, u.Nombre AS Alumno,
       g.CodigoMateria || ' - ' || g.NombreMateria || ' (' || g.Grupo || ')' AS GrupoMateria,
       s.Estado
FROM Solicitudes s
INNER JOIN Usuarios u ON u.Id = s.AlumnoId
INNER JOIN GruposMateria g ON g.Id = s.GrupoMateriaId
```
