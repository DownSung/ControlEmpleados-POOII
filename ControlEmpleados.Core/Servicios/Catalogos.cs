using ControlEmpleados.Core.Datos;
using ControlEmpleados.Core.Modelos;
using Microsoft.EntityFrameworkCore;

namespace ControlEmpleados.Core.Servicios;

public record FilaDepartamento(int Id, string Nombre, int Empleados);

public class Catalogos
{
    private readonly string ruta;
    public Catalogos(string ruta) => this.ruta = ruta;

    public List<FilaDepartamento> Departamentos()
    {
        using var db = new AsistenciaContext(ruta);
        return db.Departamentos.OrderBy(d => d.Nombre)
            .Select(d => new FilaDepartamento(d.Id, d.Nombre, d.Empleados.Count)).ToList();
    }

    public int GuardarDepartamento(int id, string nombre)
    {
        nombre = ValidarTexto(nombre, "el nombre del departamento", 70);
        using var db = new AsistenciaContext(ruta);
        var existentes = db.Departamentos.Where(d => d.Id != id).Select(d => d.Nombre).ToList();
        if (existentes.Any(n => n.Equals(nombre, StringComparison.OrdinalIgnoreCase)))
            throw new ArgumentException("Ya existe un departamento con ese nombre.");

        var departamento = id == 0 ? new Departamento() :
            db.Departamentos.Find(id) ?? throw new ArgumentException("El departamento ya no existe.");
        departamento.Nombre = nombre;
        if (id == 0) db.Departamentos.Add(departamento);
        db.SaveChanges();
        return departamento.Id;
    }

    public void EliminarDepartamento(int id)
    {
        using var db = new AsistenciaContext(ruta);
        var departamento = db.Departamentos.Find(id)
            ?? throw new ArgumentException("El departamento ya no existe.");
        if (db.Empleados.Any(e => e.DepartamentoId == id))
            throw new ArgumentException("Este departamento tiene empleados. Reasígnalos antes de eliminarlo.");
        db.Departamentos.Remove(departamento);
        db.SaveChanges();
    }

    public List<Empleado> Empleados()
    {
        using var db = new AsistenciaContext(ruta);
        return db.Empleados.AsNoTracking().Include(e => e.Departamento)
            .OrderBy(e => e.Nombres).ToList();
    }

    public int GuardarEmpleado(int id, string identificacion, string nombres, string cargo, int departamentoId)
    {
        identificacion = ValidarTexto(identificacion, "la identificación", 25).ToUpperInvariant();
        nombres = ValidarTexto(nombres, "el nombre del empleado", 100);
        cargo = ValidarTexto(cargo, "el cargo", 70);
        using var db = new AsistenciaContext(ruta);
        if (!db.Departamentos.Any(d => d.Id == departamentoId))
            throw new ArgumentException("Selecciona un departamento válido.");
        if (db.Empleados.Any(e => e.Id != id && e.Identificacion == identificacion))
            throw new ArgumentException("Ya hay un empleado con esa identificación.");

        var empleado = id == 0 ? new Empleado() :
            db.Empleados.Find(id) ?? throw new ArgumentException("El empleado ya no existe.");
        empleado.Identificacion = identificacion;
        empleado.Nombres = nombres;
        empleado.Cargo = cargo;
        empleado.DepartamentoId = departamentoId;
        if (id == 0) db.Empleados.Add(empleado);
        db.SaveChanges();
        return empleado.Id;
    }

    public void EliminarEmpleado(int id)
    {
        using var db = new AsistenciaContext(ruta);
        var empleado = db.Empleados.Find(id)
            ?? throw new ArgumentException("El empleado ya no existe.");
        if (db.Asistencia.Any(a => a.EmpleadoId == id))
            throw new ArgumentException("No se puede eliminar a un empleado con registros de asistencia.");
        db.Empleados.Remove(empleado);
        db.SaveChanges();
    }

    private static string ValidarTexto(string texto, string campo, int longitud)
    {
        if (string.IsNullOrWhiteSpace(texto))
            throw new ArgumentException($"Ingresa {campo}.");
        texto = texto.Trim();
        if (texto.Length > longitud)
            throw new ArgumentException($"El máximo permitido para {campo} es de {longitud} caracteres.");
        return texto;
    }
}
