using ControlEmpleados.Core.Datos;
using ControlEmpleados.Core.Modelos;
using ControlEmpleados.Core.Servicios;
using Microsoft.EntityFrameworkCore;

string carpeta = Path.Combine(Path.GetTempPath(), "PruebaAsistencia-" + Guid.NewGuid().ToString("N"));
int pruebas = 0;

void Verificar(bool condicion, string caso)
{
    if (!condicion) throw new Exception("Falló la prueba de " + caso);
    Console.WriteLine($"OK {++pruebas:00}  {caso}");
}

void Rechazar(Action accion, string caso)
{
    try { accion(); }
    catch (ArgumentException) { Verificar(true, caso); return; }
    throw new Exception("Se permitió una operación inválida en " + caso);
}

try
{
    string ruta = Path.Combine(carpeta, "pruebas.db");
    DatosIniciales.Preparar(ruta, false);
    var catalogos = new Catalogos(ruta);
    var registro = new RegistroAsistencia(ruta);
    var informe = new ReporteMensual(ruta);
    int ventas = catalogos.GuardarDepartamento(0, " Ventas ");
    int sistemas = catalogos.GuardarDepartamento(0, "Sistemas");
    Verificar(catalogos.Departamentos().Count == 2, "crear y consultar departamentos");
    catalogos.GuardarDepartamento(sistemas, "Tecnología");
    Verificar(catalogos.Departamentos().Any(d => d.Nombre == "Tecnología"), "editar departamento");
    Rechazar(() => catalogos.GuardarDepartamento(0, "tecnología  "), "rechazar nombre repetido");
    Rechazar(() => catalogos.GuardarDepartamento(0, "   "), "rechazar nombre vacío");
    int empleado = catalogos.GuardarEmpleado(0, "a-1", "Teresa López", "Asesora", ventas);
    Verificar(catalogos.Empleados().Single().Departamento.Nombre == "Ventas", "crear empleado y consultar su relación");
    Rechazar(() => catalogos.GuardarEmpleado(0, "A-1", "Juan", "Auxiliar", ventas), "identificación repetida");
    Rechazar(() => catalogos.GuardarEmpleado(0, "A-2", "Juan", "Auxiliar", -1), "departamento inexistente");
    catalogos.GuardarEmpleado(empleado, "A-1", "Teresa López", "Analista", sistemas);
    Verificar(catalogos.Empleados().Single().Cargo == "Analista" &&
              catalogos.Departamentos().Single(d => d.Id == sistemas).Empleados == 1, "actualizar empleado y cambiar de área");
    Rechazar(() => catalogos.EliminarDepartamento(sistemas), "proteger departamento en uso");
    int segundo = catalogos.GuardarEmpleado(0, "B-2", "=Texto; \"B\"", "Asistente", ventas);
    var inicio = new TimeOnly(8, 0);
    var fin = new TimeOnly(16, 0);
    var fecha = new DateOnly(2024, 2, 29);
    int id = registro.Guardar(0, empleado, fecha, EstadoAsistencia.Presente, inicio, null, "");
    Verificar(registro.ConsultarMes(2024, 2).Single().Salida == null, "entrada sin salida en año bisiesto");
    Verificar(informe.Generar(2024, 2, empleado).Single().Pendientes == 1, "jornada abierta pendiente");
    Rechazar(() => registro.Guardar(0, empleado, fecha, EstadoAsistencia.Presente, inicio, fin, ""), "registro duplicado");
    Rechazar(() => registro.Guardar(id, empleado, fecha, EstadoAsistencia.Presente, fin, inicio, ""), "horas invertidas");
    Rechazar(() => registro.Guardar(id, empleado, fecha, EstadoAsistencia.Atraso, null, fin, ""), "falta hora de entrada");
    Rechazar(() => registro.Guardar(id, empleado, DateOnly.FromDateTime(DateTime.Today).AddDays(1),
        EstadoAsistencia.Presente, inicio, fin, ""), "fecha futura");
    Rechazar(() => catalogos.EliminarEmpleado(empleado), "protección del historial");
    registro.Guardar(id, empleado, fecha, EstadoAsistencia.Presente, inicio, fin, "Completo");
    Verificar(registro.ConsultarMes(2024, 2).Single().Salida == fin, "actualizar hora de salida");
    int atraso = registro.Guardar(0, empleado, fecha.AddDays(-1), EstadoAsistencia.Atraso, new TimeOnly(8, 15), fin, "");
    registro.Guardar(0, empleado, fecha.AddDays(-2), EstadoAsistencia.Ausente, inicio, fin, "");
    registro.Guardar(0, empleado, fecha.AddDays(-3), EstadoAsistencia.Justificado, null, null, "Permiso");
    registro.Guardar(0, empleado, fecha.AddDays(1), EstadoAsistencia.Presente, inicio, fin, "");
    Rechazar(() => registro.Guardar(atraso, empleado, fecha, EstadoAsistencia.Presente, inicio, fin, ""), "duplicado al editar");
    var filas = informe.Generar(2024, 2);
    var resumen = informe.Generar(2024, 2, empleado).Single();
    Verificar(resumen.Registros == 4 && resumen.DiasAsistidos == 2 && resumen.Presentes == 1 &&
        resumen.Atrasos == 1 && resumen.Ausentes == 1 && resumen.Justificados == 1, "totales por estado");
    Verificar(resumen.Horas == "15:45" && resumen.Pendientes == 0, "sumar horas y minutos de jornadas cerradas");
    Verificar(registro.ConsultarMes(2024, 3).Count == 1 && registro.ConsultarMes(2025, 2).Count == 0, "separar mes y año");
    Verificar(registro.ConsultarMes(2024, 2).Single(a => a.Estado == EstadoAsistencia.Ausente).Entrada == null,
        "ausencias sin horas");
    Verificar(filas.Count == 2 && filas.Any(f => f.Registros == 0), "incluir empleados sin registros sin inventar faltas");
    string csv = Path.Combine(carpeta, "reporte.csv");
    ReporteMensual.ExportarCsv(csv, 2024, 2, filas);
    string texto = File.ReadAllText(csv);
    Verificar(File.ReadAllLines(csv).Length == 3 && texto.Contains("2024-02") && texto.Contains("15:45") &&
              texto.Contains("López") && texto.Contains("\"'=Texto; \"\"B\"\"\""), "CSV del periodo con tildes, comillas y separadores");
    foreach (int mes in new[] { 2, 3 })
        foreach (var fila in registro.ConsultarMes(2024, mes)) registro.Eliminar(fila.Id);
    Verificar(registro.ConsultarMes(2024, 2).Count == 0 && registro.ConsultarMes(2024, 3).Count == 0, "eliminar asistencias");
    catalogos.EliminarEmpleado(empleado);
    catalogos.EliminarEmpleado(segundo);
    Verificar(catalogos.Empleados().Count == 0, "eliminar empleados");
    catalogos.EliminarDepartamento(ventas);
    catalogos.EliminarDepartamento(sistemas);
    DatosIniciales.Preparar(ruta);
    Verificar(catalogos.Departamentos().Count == 0, "eliminar departamentos sin que reaparezcan ejemplos al reiniciar");

    string demo = Path.Combine(carpeta, "ejemplos.db");
    DatosIniciales.Preparar(demo);
    DatosIniciales.Preparar(demo);
    using var db = new AsistenciaContext(demo);
    Verificar(db.Departamentos.Count() == 3 && db.Empleados.Count() == 5 &&
              db.Asistencia.Count() == 20, "inicialización sin duplicar ejemplos");
    var original = db.Asistencia.AsNoTracking().First();
    original.Id = 0;
    db.Asistencia.Add(original);
    bool bloqueado = false;
    try { db.SaveChanges(); } catch (DbUpdateException) { bloqueado = true; }
    Verificar(bloqueado, "índice único por empleado y fecha en SQLite");
    Console.WriteLine($"\n{pruebas} verificaciones correctas.");
}
finally
{
    if (Directory.Exists(carpeta)) Directory.Delete(carpeta, true);
}
