using System.Globalization;
using ControlEmpleados.Core.Datos;
using ControlEmpleados.Formularios;

namespace ControlEmpleados;

internal static class Program
{
    public static readonly string RutaBase = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "ControlEmpleados", "asistencia.db");

    [STAThread]
    private static void Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("es-EC");
        ApplicationConfiguration.Initialize();
        try
        {
            DatosIniciales.Preparar(RutaBase);
            Application.Run(new FrmPrincipal());
        }
        catch (Exception ex)
        {
            MessageBox.Show($"No se pudo abrir el sistema.\n{ex.GetBaseException().Message}\n\nBase de datos\n{RutaBase}",
                "Control de empleados", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
