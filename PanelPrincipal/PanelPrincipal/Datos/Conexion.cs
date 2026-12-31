using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.Sqlite;
using GestionCalificaciones.Models;

namespace GestionCalificaciones.Datos
{
    public static class Conexion
    {
        private static readonly string Cadena =
            "Data Source=" + Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "gestion.db");

        private static SqliteConnection Abrir()
        {
            var cn = new SqliteConnection(Cadena);
            cn.Open();
            return cn;
        }

        public static void Inicializar()
        {
            using (var cn = Abrir())
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = @"
CREATE TABLE IF NOT EXISTS Usuarios (
    Id INTEGER PRIMARY KEY,
    Nombre TEXT NOT NULL,
    Usuario TEXT NOT NULL UNIQUE,
    Clave TEXT NOT NULL,
    Rol TEXT NOT NULL
);
CREATE TABLE IF NOT EXISTS GruposMateria (
    Id INTEGER PRIMARY KEY,
    CodigoMateria TEXT NOT NULL,
    NombreMateria TEXT NOT NULL,
    Grupo TEXT NOT NULL,
    DocenteId INTEGER NOT NULL,
    Disponible INTEGER NOT NULL
);
CREATE TABLE IF NOT EXISTS Solicitudes (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    AlumnoId INTEGER NOT NULL,
    GrupoMateriaId INTEGER NOT NULL,
    Estado TEXT NOT NULL
);
CREATE TABLE IF NOT EXISTS Inscripciones (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    AlumnoId INTEGER NOT NULL,
    GrupoMateriaId INTEGER NOT NULL,
    NotaDefinitiva REAL NULL
);";
                cmd.ExecuteNonQuery();
            }

            if (Convert.ToInt32(Escalar("SELECT COUNT(*) FROM Usuarios")) > 0)
                return;

            // Usuarios de ejemplo (la clave se guarda como hash SHA256)
            InsertarUsuario(1, "Admin General", "admin", "admin123", RolUsuario.Admin);
            InsertarUsuario(2, "Docente López", "docente1", "docente123", RolUsuario.Docente);
            InsertarUsuario(3, "Docente Ramírez", "docente2", "docente123", RolUsuario.Docente);
            InsertarUsuario(4, "Alumno Pérez", "alumno1", "alumno123", RolUsuario.Alumno);
            InsertarUsuario(5, "Alumna Gómez", "alumno2", "alumno123", RolUsuario.Alumno);
            InsertarUsuario(6, "Alumno Díaz", "alumno3", "alumno123", RolUsuario.Alumno);
            InsertarUsuario(7, "Alumna Torres", "alumno4", "alumno123", RolUsuario.Alumno);
            InsertarUsuario(8, "Alumno Ruiz", "alumno5", "alumno123", RolUsuario.Alumno);

            // Grupos-materia
            InsertarGrupo(10, "MAT101", "Cálculo I", "G1", 2, true);
            InsertarGrupo(11, "PROG201", "Programación II", "G1", 3, true);
            InsertarGrupo(12, "FIS102", "Física I", "G1", 2, true);

            // Solicitudes de ejemplo
            Ejecutar("INSERT INTO Solicitudes (Id, AlumnoId, GrupoMateriaId, Estado) VALUES (1, 4, 11, 'Aprobada')");
            Ejecutar("INSERT INTO Solicitudes (Id, AlumnoId, GrupoMateriaId, Estado) VALUES (2, 5, 10, 'Aprobada')");
            Ejecutar("INSERT INTO Solicitudes (Id, AlumnoId, GrupoMateriaId, Estado) VALUES (3, 6, 12, 'Aprobada')");
            Ejecutar("INSERT INTO Solicitudes (Id, AlumnoId, GrupoMateriaId, Estado) VALUES (4, 7, 10, 'Pendiente')");
            Ejecutar("INSERT INTO Solicitudes (Id, AlumnoId, GrupoMateriaId, Estado) VALUES (5, 8, 11, 'Pendiente')");
            Ejecutar("INSERT INTO Solicitudes (Id, AlumnoId, GrupoMateriaId, Estado) VALUES (6, 7, 11, 'Denegada')");

            // Inscripciones de ejemplo
            Ejecutar("INSERT INTO Inscripciones (Id, AlumnoId, GrupoMateriaId, NotaDefinitiva) VALUES (1, 4, 11, 4.2)");
            Ejecutar("INSERT INTO Inscripciones (Id, AlumnoId, GrupoMateriaId, NotaDefinitiva) VALUES (2, 5, 10, 3.8)");
            Ejecutar("INSERT INTO Inscripciones (Id, AlumnoId, GrupoMateriaId, NotaDefinitiva) VALUES (3, 6, 12, NULL)");
        }

        private static void InsertarUsuario(int id, string nombre, string usuario, string clave, RolUsuario rol)
        {
            Ejecutar("INSERT INTO Usuarios (Id, Nombre, Usuario, Clave, Rol) VALUES ($id, $nombre, $usuario, $clave, $rol)",
                ("$id", id), ("$nombre", nombre), ("$usuario", usuario), ("$clave", Hash(clave)), ("$rol", rol.ToString()));
        }

        private static void InsertarGrupo(int id, string codigo, string nombre, string grupo, int docenteId, bool disponible)
        {
            Ejecutar("INSERT INTO GruposMateria (Id, CodigoMateria, NombreMateria, Grupo, DocenteId, Disponible) VALUES ($id, $codigo, $nombre, $grupo, $docente, $disponible)",
                ("$id", id), ("$codigo", codigo), ("$nombre", nombre), ("$grupo", grupo), ("$docente", docenteId), ("$disponible", disponible ? 1 : 0));
        }

        private static string Hash(string texto)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(texto));
                return BitConverter.ToString(bytes).Replace("-", "");
            }
        }

        private static DataTable Consultar(string sql, params (string Nombre, object Valor)[] parametros)
        {
            using (var cn = Abrir())
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = sql;
                foreach (var p in parametros) cmd.Parameters.AddWithValue(p.Nombre, p.Valor ?? DBNull.Value);
                using (var reader = cmd.ExecuteReader())
                {
                    var tabla = new DataTable();
                    tabla.Load(reader);
                    return tabla;
                }
            }
        }

        private static object Escalar(string sql, params (string Nombre, object Valor)[] parametros)
        {
            using (var cn = Abrir())
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = sql;
                foreach (var p in parametros) cmd.Parameters.AddWithValue(p.Nombre, p.Valor ?? DBNull.Value);
                return cmd.ExecuteScalar();
            }
        }

        private static void Ejecutar(string sql, params (string Nombre, object Valor)[] parametros)
        {
            using (var cn = Abrir())
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = sql;
                foreach (var p in parametros) cmd.Parameters.AddWithValue(p.Nombre, p.Valor ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        // ---------- LOGIN ----------

        public static Usuario Login(string usuario, string clave)
        {
            var tabla = Consultar("SELECT Id, Nombre, Rol FROM Usuarios WHERE Usuario = $usuario AND Clave = $clave",
                ("$usuario", usuario), ("$clave", Hash(clave)));
            if (tabla.Rows.Count == 0) return null;
            return new Usuario
            {
                Id = Convert.ToInt32(tabla.Rows[0]["Id"]),
                Nombre = tabla.Rows[0]["Nombre"].ToString(),
                Rol = (RolUsuario)Enum.Parse(typeof(RolUsuario), tabla.Rows[0]["Rol"].ToString())
            };
        }

        // ---------- CONSULTAS DE APOYO ----------

        public static Usuario BuscarUsuario(int id)
        {
            var tabla = Consultar("SELECT Id, Nombre, Rol FROM Usuarios WHERE Id = $id", ("$id", id));
            if (tabla.Rows.Count == 0) return null;
            return new Usuario
            {
                Id = Convert.ToInt32(tabla.Rows[0]["Id"]),
                Nombre = tabla.Rows[0]["Nombre"].ToString(),
                Rol = (RolUsuario)Enum.Parse(typeof(RolUsuario), tabla.Rows[0]["Rol"].ToString())
            };
        }

        public static List<Usuario> ObtenerAlumnos()
        {
            var lista = new List<Usuario>();
            var tabla = Consultar("SELECT Id, Nombre, Rol FROM Usuarios WHERE Rol = 'Alumno' ORDER BY Nombre");
            foreach (DataRow fila in tabla.Rows)
            {
                lista.Add(new Usuario
                {
                    Id = Convert.ToInt32(fila["Id"]),
                    Nombre = fila["Nombre"].ToString(),
                    Rol = RolUsuario.Alumno
                });
            }
            return lista;
        }

        private static GrupoMateria LeerGrupo(DataRow fila)
        {
            return new GrupoMateria
            {
                Id = Convert.ToInt32(fila["Id"]),
                CodigoMateria = fila["CodigoMateria"].ToString(),
                NombreMateria = fila["NombreMateria"].ToString(),
                Grupo = fila["Grupo"].ToString(),
                DocenteId = Convert.ToInt32(fila["DocenteId"]),
                Disponible = Convert.ToInt32(fila["Disponible"]) == 1
            };
        }

        public static List<GrupoMateria> ObtenerGruposDisponibles()
        {
            var lista = new List<GrupoMateria>();
            var tabla = Consultar("SELECT Id, CodigoMateria, NombreMateria, Grupo, DocenteId, Disponible FROM GruposMateria WHERE Disponible = 1 ORDER BY CodigoMateria");
            foreach (DataRow fila in tabla.Rows) lista.Add(LeerGrupo(fila));
            return lista;
        }

        public static GrupoMateria BuscarGrupo(int id)
        {
            var tabla = Consultar("SELECT Id, CodigoMateria, NombreMateria, Grupo, DocenteId, Disponible FROM GruposMateria WHERE Id = $id", ("$id", id));
            if (tabla.Rows.Count == 0) return null;
            return LeerGrupo(tabla.Rows[0]);
        }

        public static bool AlumnoInscrito(int alumnoId, int grupoId)
        {
            return Convert.ToInt32(Escalar("SELECT COUNT(*) FROM Inscripciones WHERE AlumnoId = $alumno AND GrupoMateriaId = $grupo",
                ("$alumno", alumnoId), ("$grupo", grupoId))) > 0;
        }

        public static bool TieneSolicitudPendiente(int alumnoId, int grupoId)
        {
            return Convert.ToInt32(Escalar("SELECT COUNT(*) FROM Solicitudes WHERE AlumnoId = $alumno AND GrupoMateriaId = $grupo AND Estado = 'Pendiente'",
                ("$alumno", alumnoId), ("$grupo", grupoId))) > 0;
        }

        public static void InsertarSolicitud(int alumnoId, int grupoId, string estado)
        {
            Ejecutar("INSERT INTO Solicitudes (AlumnoId, GrupoMateriaId, Estado) VALUES ($alumno, $grupo, $estado)",
                ("$alumno", alumnoId), ("$grupo", grupoId), ("$estado", estado));
        }

        public static SolicitudInscripcion BuscarSolicitud(int id)
        {
            var tabla = Consultar("SELECT Id, AlumnoId, GrupoMateriaId, Estado FROM Solicitudes WHERE Id = $id", ("$id", id));
            if (tabla.Rows.Count == 0) return null;
            var fila = tabla.Rows[0];
            return new SolicitudInscripcion
            {
                Id = Convert.ToInt32(fila["Id"]),
                AlumnoId = Convert.ToInt32(fila["AlumnoId"]),
                GrupoMateriaId = Convert.ToInt32(fila["GrupoMateriaId"]),
                Estado = (EstadoSolicitud)Enum.Parse(typeof(EstadoSolicitud), fila["Estado"].ToString())
            };
        }

        public static void CambiarEstadoSolicitud(int id, string estado)
        {
            Ejecutar("UPDATE Solicitudes SET Estado = $estado WHERE Id = $id", ("$estado", estado), ("$id", id));
        }

        public static void InsertarInscripcion(int alumnoId, int grupoId)
        {
            Ejecutar("INSERT INTO Inscripciones (AlumnoId, GrupoMateriaId) VALUES ($alumno, $grupo)",
                ("$alumno", alumnoId), ("$grupo", grupoId));
        }

        public static Inscripcion BuscarInscripcion(int id)
        {
            var tabla = Consultar("SELECT Id, AlumnoId, GrupoMateriaId, NotaDefinitiva FROM Inscripciones WHERE Id = $id", ("$id", id));
            if (tabla.Rows.Count == 0) return null;
            var fila = tabla.Rows[0];
            return new Inscripcion
            {
                Id = Convert.ToInt32(fila["Id"]),
                AlumnoId = Convert.ToInt32(fila["AlumnoId"]),
                GrupoMateriaId = Convert.ToInt32(fila["GrupoMateriaId"]),
                NotaDefinitiva = fila.IsNull("NotaDefinitiva") ? (decimal?)null : Convert.ToDecimal(fila["NotaDefinitiva"])
            };
        }

        public static void GuardarNota(int inscripcionId, decimal nota)
        {
            Ejecutar("UPDATE Inscripciones SET NotaDefinitiva = $nota WHERE Id = $id",
                ("$nota", Convert.ToDouble(nota)), ("$id", inscripcionId));
        }

        // ---------- CONSULTAS CON JOIN PARA LAS TABLAS ----------

        public static DataTable ObtenerSolicitudes()
        {
            return Consultar(@"
SELECT s.Id,
       u.Nombre AS Alumno,
       g.CodigoMateria || ' - ' || g.NombreMateria || ' (' || g.Grupo || ')' AS GrupoMateria,
       s.Estado
FROM Solicitudes s
INNER JOIN Usuarios u ON u.Id = s.AlumnoId
INNER JOIN GruposMateria g ON g.Id = s.GrupoMateriaId
ORDER BY s.Id");
        }

        public static DataTable ObtenerInscripciones()
        {
            return Consultar(@"
SELECT i.Id,
       u.Nombre AS Alumno,
       g.CodigoMateria || ' - ' || g.NombreMateria || ' (' || g.Grupo || ')' AS GrupoMateria,
       i.NotaDefinitiva
FROM Inscripciones i
INNER JOIN Usuarios u ON u.Id = i.AlumnoId
INNER JOIN GruposMateria g ON g.Id = i.GrupoMateriaId
ORDER BY i.Id");
        }

        public static Resumen ObtenerResumen()
        {
            var tabla = Consultar(@"
SELECT (SELECT COUNT(*) FROM Solicitudes) AS TotalSolicitudes,
       (SELECT COUNT(*) FROM Solicitudes WHERE Estado = 'Pendiente') AS Pendientes,
       (SELECT COUNT(*) FROM Solicitudes WHERE Estado = 'Aprobada') AS Aprobadas,
       (SELECT COUNT(*) FROM Inscripciones) AS TotalInscripciones,
       (SELECT AVG(NotaDefinitiva) FROM Inscripciones WHERE NotaDefinitiva IS NOT NULL) AS Promedio");
            var fila = tabla.Rows[0];
            return new Resumen
            {
                TotalSolicitudes = Convert.ToInt32(fila["TotalSolicitudes"]),
                Pendientes = Convert.ToInt32(fila["Pendientes"]),
                Aprobadas = Convert.ToInt32(fila["Aprobadas"]),
                TotalInscripciones = Convert.ToInt32(fila["TotalInscripciones"]),
                Promedio = fila.IsNull("Promedio") ? (decimal?)null : Convert.ToDecimal(fila["Promedio"])
            };
        }
    }
}
