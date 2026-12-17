using System.Globalization;
using System.Text;
using ControlEmpleados.Core.Modelos;

namespace ControlEmpleados.Core.Servicios;

public record ResumenEmpleado(string Identificacion, string Nombre, string Departamento,
    int Presentes, int Atrasos, int Ausentes, int Justificados, int Pendientes, int Minutos)
{
    public int DiasAsistidos => Presentes + Atrasos;
    public int Registros => DiasAsistidos + Ausentes + Justificados;
    public string Horas => $"{Minutos / 60:00}:{Minutos % 60:00}";
}

public class ReporteMensual
{
    private readonly string ruta;
    public ReporteMensual(string ruta) => this.ruta = ruta;

    public List<ResumenEmpleado> Generar(int anio, int mes, int? empleadoId = null)
    {
        var empleados = new Catalogos(ruta).Empleados();
        var registros = new RegistroAsistencia(ruta).ConsultarMes(anio, mes, empleadoId)
            .ToLookup(a => a.EmpleadoId);
        var resultado = new List<ResumenEmpleado>();

        foreach (var empleado in empleados)
        {
            if (empleadoId.HasValue && empleado.Id != empleadoId) continue;
            var dias = registros[empleado.Id];
            int minutos = dias.Where(a => a.Entrada.HasValue && a.Salida.HasValue)
                .Sum(a => (int)(a.Salida!.Value - a.Entrada!.Value).TotalMinutes);
            resultado.Add(new ResumenEmpleado(
                empleado.Identificacion, empleado.Nombres, empleado.Departamento.Nombre,
                dias.Count(a => a.Estado == EstadoAsistencia.Presente),
                dias.Count(a => a.Estado == EstadoAsistencia.Atraso),
                dias.Count(a => a.Estado == EstadoAsistencia.Ausente),
                dias.Count(a => a.Estado == EstadoAsistencia.Justificado),
                dias.Count(a => a.Entrada.HasValue && !a.Salida.HasValue), minutos));
        }
        return resultado;
    }

    public static void ExportarCsv(string archivo, int anio, int mes, IEnumerable<ResumenEmpleado> filas)
    {
        using var salida = new StreamWriter(archivo, false, new UTF8Encoding(true));
        salida.WriteLine("Periodo;Identificación;Empleado;Departamento;Presentes;Atrasos;Días asistidos;Ausentes;Justificados;Sin salida;Horas (hh:mm);Minutos");
        string periodo = new DateOnly(anio, mes, 1).ToString("yyyy-MM", CultureInfo.InvariantCulture);
        foreach (var f in filas)
        {
            salida.WriteLine(string.Join(";", periodo, Campo(f.Identificacion), Campo(f.Nombre),
                Campo(f.Departamento), f.Presentes, f.Atrasos, f.DiasAsistidos,
                f.Ausentes, f.Justificados, f.Pendientes, f.Horas, f.Minutos));
        }
    }

    private static string Campo(string texto)
    {
        // Evita que la hoja de cálculo interprete un dato escrito por el usuario como fórmula.
        if (texto.Length > 0 && "=+-@\t\r\n".Contains(texto[0])) texto = "'" + texto;
        return "\"" + texto.Replace("\"", "\"\"") + "\"";
    }
}
