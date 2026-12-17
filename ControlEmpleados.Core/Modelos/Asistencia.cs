namespace ControlEmpleados.Core.Modelos;

public enum EstadoAsistencia { Presente, Atraso, Ausente, Justificado }

public class Asistencia
{
    public int Id { get; set; }
    public int EmpleadoId { get; set; }
    public Empleado Empleado { get; set; } = null!;
    public DateOnly Fecha { get; set; }
    public EstadoAsistencia Estado { get; set; }
    public TimeOnly? Entrada { get; set; }
    public TimeOnly? Salida { get; set; }
    public string Observacion { get; set; } = "";
}
