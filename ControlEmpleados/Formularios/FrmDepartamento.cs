using ControlEmpleados.Core.Servicios;

namespace ControlEmpleados.Formularios;

public partial class FrmDepartamento : Form
{
    private readonly Catalogos catalogos = new(Program.RutaBase);
    public int IdGuardado { get; private set; }

    public FrmDepartamento() => InitializeComponent();

    public FrmDepartamento(FilaDepartamento? departamento) : this()
    {
        if (departamento == null) return;
        IdGuardado = departamento.Id;
        txtNombre.Text = departamento.Nombre;
        lblTitulo.Text = "Editar departamento";
    }

    private void Guardar_Click(object? sender, EventArgs e)
    {
        if (Acciones.Intentar(this, () => IdGuardado = catalogos.GuardarDepartamento(IdGuardado, txtNombre.Text)))
            DialogResult = DialogResult.OK;
    }
}
