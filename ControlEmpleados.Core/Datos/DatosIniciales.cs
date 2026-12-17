using ControlEmpleados.Core.Modelos;

namespace ControlEmpleados.Core.Datos;

public static class DatosIniciales
{
    public static void Preparar(string ruta, bool conEjemplos = true)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(ruta))!);
        using var db = new AsistenciaContext(ruta);
        // Solo se agrega la demostración si EF Core acaba de crear las tablas.
        if (!db.Database.EnsureCreated() || !conEjemplos)
            return;

        var operaciones = new Departamento { Nombre = "Operaciones" };
        var ventas = new Departamento { Nombre = "Ventas" };
        var sistemas = new Departamento { Nombre = "Sistemas" };
        var empleados = new[]
        {
            new Empleado { Identificacion = "EMP-001", Nombres = "Daniela Ríos", Cargo = "Coordinadora", Departamento = operaciones },
            new Empleado { Identificacion = "EMP-002", Nombres = "Mateo Ortiz", Cargo = "Asistente", Departamento = operaciones },
            new Empleado { Identificacion = "EMP-003", Nombres = "Lucía Mena", Cargo = "Asesora", Departamento = ventas },
            new Empleado { Identificacion = "EMP-004", Nombres = "Javier Lara", Cargo = "Técnico", Departamento = sistemas },
            new Empleado { Identificacion = "EMP-005", Nombres = "Valeria Paz", Cargo = "Analista", Departamento = sistemas }
        };
        db.Empleados.AddRange(empleados);

        var hoy = DateOnly.FromDateTime(DateTime.Today);
        // La última empleada queda libre para probar un registro nuevo.
        for (int dia = 0; dia < 5; dia++)
        {
            for (int i = 0; i < empleados.Length - 1; i++)
            {
                var estado = (dia, i) switch
                {
                    (0, 1) or (3, 3) => EstadoAsistencia.Atraso,
                    (1, 2) => EstadoAsistencia.Ausente,
                    (2, 0) => EstadoAsistencia.Justificado,
                    _ => EstadoAsistencia.Presente
                };
                bool asistio = estado is EstadoAsistencia.Presente or EstadoAsistencia.Atraso;
                db.Asistencia.Add(new Asistencia
                {
                    Empleado = empleados[i], Fecha = hoy.AddDays(-dia), Estado = estado,
                    Entrada = asistio ? new TimeOnly(8, estado == EstadoAsistencia.Atraso ? 15 : 0) : null,
                    Salida = asistio && dia != 0 ? new TimeOnly(16, 0) : null,
                    Observacion = estado == EstadoAsistencia.Justificado ? "Permiso autorizado" : ""
                });
            }
        }
        db.SaveChanges();
    }
}
