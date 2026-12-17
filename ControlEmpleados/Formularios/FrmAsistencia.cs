using ControlEmpleados.Core.Modelos;
using ControlEmpleados.Core.Servicios;

namespace ControlEmpleados.Formularios;

public partial class FrmAsistencia : Form
{
    private readonly RegistroAsistencia registro = new(Program.RutaBase);
    public int IdGuardado { get; private set; }
    public DateTime Fecha => dtpFecha.Value.Date;
    public int EmpleadoId => (cboEmpleado.SelectedItem as OpcionEmpleado)?.Id ?? 0;
    private EstadoAsistencia Estado => (EstadoAsistencia)cboEstado.SelectedItem!;

    public FrmAsistencia() => InitializeComponent();

    public FrmAsistencia(Asistencia? actual, List<Empleado> empleados, int? filtro, DateTime fecha) : this()
    {
        cboEmpleado.DisplayMember = nameof(OpcionEmpleado.Nombre);
        cboEmpleado.ValueMember = nameof(OpcionEmpleado.Id);
        cboEmpleado.DataSource = OpcionEmpleado.Crear(empleados);
        int? seleccionado = actual?.EmpleadoId ?? filtro;
        if (seleccionado.HasValue) cboEmpleado.SelectedValue = seleccionado.Value;

        cboEstado.Items.AddRange(Enum.GetValues<EstadoAsistencia>().Cast<object>().ToArray());
        cboEstado.SelectedItem = actual?.Estado ?? EstadoAsistencia.Presente;
        dtpFecha.MaxDate = DateTime.Today;
        dtpFecha.Value = actual?.Fecha.ToDateTime(TimeOnly.MinValue) ?? fecha;
        dtpEntrada.Value = DateTime.Today.Add((actual?.Entrada ?? new TimeOnly(8, 0)).ToTimeSpan());
        dtpSalida.Value = DateTime.Today.Add((actual?.Salida ?? new TimeOnly(16, 0)).ToTimeSpan());
        chkSalida.Checked = actual?.Salida.HasValue ?? false;
        txtNota.Text = actual?.Observacion ?? "";
        if (actual != null)
        {
            IdGuardado = actual.Id;
            lblTitulo.Text = "Editar asistencia";
        }
        cboEstado.SelectedIndexChanged += CambiarHoras;
        chkSalida.CheckedChanged += CambiarHoras;
        CambiarHoras(null, EventArgs.Empty);
    }

    private void CambiarHoras(object? sender, EventArgs e)
    {
        bool asistio = Estado is EstadoAsistencia.Presente or EstadoAsistencia.Atraso;
        dtpEntrada.Enabled = lblEntrada.Enabled = chkSalida.Enabled = asistio;
        dtpSalida.Enabled = asistio && chkSalida.Checked;
        lblAyuda.Text = asistio
            ? "Para guardar solo la entrada, deja sin marcar la opción de salida. Puedes completarla al editar."
            : "Las faltas y los permisos justificados se registran sin horas de entrada ni salida.";
    }

    private static TimeOnly Hora(DateTimePicker reloj) => new(reloj.Value.Hour, reloj.Value.Minute);

    private void Guardar_Click(object? sender, EventArgs e)
    {
        TimeOnly? entrada = dtpEntrada.Enabled ? Hora(dtpEntrada) : null;
        TimeOnly? salida = dtpSalida.Enabled ? Hora(dtpSalida) : null;
        if (Acciones.Intentar(this, () => IdGuardado = registro.Guardar(IdGuardado, EmpleadoId,
            DateOnly.FromDateTime(Fecha), Estado, entrada, salida, txtNota.Text)))
            DialogResult = DialogResult.OK;
    }
}
