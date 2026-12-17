using ControlEmpleados.Core.Modelos;
using ControlEmpleados.Core.Servicios;

namespace ControlEmpleados.Formularios;

public partial class FrmEmpleado : Form
{
    private readonly Catalogos catalogos = new(Program.RutaBase);
    public int IdGuardado { get; private set; }

    public FrmEmpleado() => InitializeComponent();

    public FrmEmpleado(Empleado? empleado) : this()
    {
        cboDepartamento.DisplayMember = nameof(FilaDepartamento.Nombre);
        cboDepartamento.ValueMember = nameof(FilaDepartamento.Id);
        cboDepartamento.DataSource = catalogos.Departamentos();
        if (empleado == null) return;

        IdGuardado = empleado.Id;
        lblTitulo.Text = "Editar empleado";
        txtIdentificacion.Text = empleado.Identificacion;
        txtNombres.Text = empleado.Nombres;
        txtCargo.Text = empleado.Cargo;
        cboDepartamento.SelectedValue = empleado.DepartamentoId;
    }

    private void Guardar_Click(object? sender, EventArgs e)
    {
        int departamentoId = (cboDepartamento.SelectedItem as FilaDepartamento)?.Id ?? 0;
        if (Acciones.Intentar(this, () => IdGuardado = catalogos.GuardarEmpleado(
            IdGuardado, txtIdentificacion.Text, txtNombres.Text, txtCargo.Text, departamentoId)))
            DialogResult = DialogResult.OK;
    }
}
