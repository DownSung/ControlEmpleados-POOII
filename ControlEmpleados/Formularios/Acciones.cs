using ControlEmpleados.Core.Modelos;
using Microsoft.EntityFrameworkCore;

namespace ControlEmpleados.Formularios;

internal record OpcionEmpleado(int Id, string Nombre)
{
    public static List<OpcionEmpleado> Crear(IEnumerable<Empleado> empleados) =>
        empleados.Select(e => new OpcionEmpleado(e.Id, $"{e.Nombres}  ·  {e.Identificacion}")).ToList();
}

internal static class Acciones
{
    // Si se corrige un dato inválido, el formulario conserva lo que ya se escribió.
    public static bool Intentar(Form ventana, Action accion)
    {
        try
        {
            accion();
            return true;
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ventana, ex.Message, "Revisa los datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (DbUpdateException)
        {
            MessageBox.Show(ventana, "No se guardaron los cambios. Verifica los datos repetidos y los registros relacionados.",
                "Base de datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ventana, ex.GetBaseException().Message, "No se pudo completar la operación",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return false;
    }
}
