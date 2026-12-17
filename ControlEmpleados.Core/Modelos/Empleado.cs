namespace ControlEmpleados.Core.Modelos;

public class Empleado
{
    public int Id { get; set; }
    public string Identificacion { get; set; } = "";
    public string Nombres { get; set; } = "";
    public string Cargo { get; set; } = "";
    public int DepartamentoId { get; set; }
    public Departamento Departamento { get; set; } = null!;
    public List<Asistencia> Asistencias { get; set; } = new();
}
