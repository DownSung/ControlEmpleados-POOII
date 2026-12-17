using ControlEmpleados.Core.Datos;
using ControlEmpleados.Core.Modelos;
using Microsoft.EntityFrameworkCore;

namespace ControlEmpleados.Core.Servicios;

public class RegistroAsistencia
{
    private readonly string ruta;
    public RegistroAsistencia(string ruta) => this.ruta = ruta;

    public List<Asistencia> ConsultarMes(int anio, int mes, int? empleadoId = null)
    {
        using var db = new AsistenciaContext(ruta);
        var inicio = new DateOnly(anio, mes, 1);
        var fin = inicio.AddMonths(1);
        var consulta = db.Asistencia.AsNoTracking().Include(a => a.Empleado)
            .ThenInclude(e => e.Departamento).Where(a => a.Fecha >= inicio && a.Fecha < fin);
        if (empleadoId.HasValue)
            consulta = consulta.Where(a => a.EmpleadoId == empleadoId.Value);
        return consulta.OrderByDescending(a => a.Fecha).ThenBy(a => a.Empleado.Nombres).ToList();
    }

    public int Guardar(int id, int empleadoId, DateOnly fecha, EstadoAsistencia estado,
        TimeOnly? entrada, TimeOnly? salida, string observacion)
    {
        if (fecha > DateOnly.FromDateTime(DateTime.Today))
            throw new ArgumentException("La fecha de asistencia no puede ser futura.");
        if (!Enum.IsDefined(estado)) throw new ArgumentException("El estado no es válido.");
        if (estado is EstadoAsistencia.Ausente or EstadoAsistencia.Justificado)
        {
            entrada = null;
            salida = null;
        }
        else
        {
            if (entrada == null) throw new ArgumentException("Ingresa la hora de entrada.");
            if (salida.HasValue && salida.Value <= entrada.Value)
                throw new ArgumentException("La salida debe ser posterior a la entrada del mismo día.");
        }
        observacion = observacion.Trim();
        if (observacion.Length > 200)
            throw new ArgumentException("La observación admite hasta 200 caracteres.");

        using var db = new AsistenciaContext(ruta);
        if (!db.Empleados.Any(e => e.Id == empleadoId))
            throw new ArgumentException("Selecciona un empleado válido.");
        if (db.Asistencia.Any(a => a.EmpleadoId == empleadoId && a.Fecha == fecha && a.Id != id))
            throw new ArgumentException("Ya existe un registro para ese empleado en esa fecha. Puedes editarlo.");

        var registro = id == 0 ? new Asistencia() :
            db.Asistencia.Find(id) ?? throw new ArgumentException("El registro ya no existe.");
        registro.EmpleadoId = empleadoId;
        registro.Fecha = fecha;
        registro.Estado = estado;
        registro.Entrada = entrada;
        registro.Salida = salida;
        registro.Observacion = observacion;
        if (id == 0) db.Asistencia.Add(registro);
        db.SaveChanges();
        return registro.Id;
    }

    public void Eliminar(int id)
    {
        using var db = new AsistenciaContext(ruta);
        var registro = db.Asistencia.Find(id)
            ?? throw new ArgumentException("El registro ya no existe.");
        db.Asistencia.Remove(registro);
        db.SaveChanges();
    }
}
