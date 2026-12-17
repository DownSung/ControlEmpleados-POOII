#nullable disable
namespace ControlEmpleados.Formularios;

partial class FrmEmpleado
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblIdentificacion = new Label();
        txtIdentificacion = new TextBox();
        lblNombres = new Label();
        txtNombres = new TextBox();
        lblCargo = new Label();
        txtCargo = new TextBox();
        lblDepartamento = new Label();
        cboDepartamento = new ComboBox();
        btnGuardar = new Button();
        btnCancelar = new Button();
        SuspendLayout();

        // lblIdentificacion
        lblIdentificacion.AutoSize = true;
        lblIdentificacion.Location = new Point(14, 20);
        lblIdentificacion.Name = "lblIdentificacion";
        lblIdentificacion.Size = new Size(115, 15);
        lblIdentificacion.TabIndex = 0;
        lblIdentificacion.Text = "Identificación";

        // txtIdentificacion
        txtIdentificacion.Location = new Point(142, 16);
        txtIdentificacion.Name = "txtIdentificacion";
        txtIdentificacion.Size = new Size(260, 23);
        txtIdentificacion.TabIndex = 1;
        txtIdentificacion.MaxLength = 25;

        // lblNombres
        lblNombres.AutoSize = true;
        lblNombres.Location = new Point(14, 56);
        lblNombres.Name = "lblNombres";
        lblNombres.Size = new Size(115, 15);
        lblNombres.TabIndex = 2;
        lblNombres.Text = "Nombres y apellidos";

        // txtNombres
        txtNombres.Location = new Point(142, 52);
        txtNombres.Name = "txtNombres";
        txtNombres.Size = new Size(260, 23);
        txtNombres.TabIndex = 3;
        txtNombres.MaxLength = 100;

        // lblCargo
        lblCargo.AutoSize = true;
        lblCargo.Location = new Point(14, 92);
        lblCargo.Name = "lblCargo";
        lblCargo.Size = new Size(115, 15);
        lblCargo.TabIndex = 4;
        lblCargo.Text = "Cargo";

        // txtCargo
        txtCargo.Location = new Point(142, 88);
        txtCargo.Name = "txtCargo";
        txtCargo.Size = new Size(260, 23);
        txtCargo.TabIndex = 5;
        txtCargo.MaxLength = 70;

        // lblDepartamento
        lblDepartamento.AutoSize = true;
        lblDepartamento.Location = new Point(14, 128);
        lblDepartamento.Name = "lblDepartamento";
        lblDepartamento.Size = new Size(115, 15);
        lblDepartamento.TabIndex = 6;
        lblDepartamento.Text = "Departamento";

        // cboDepartamento
        cboDepartamento.DropDownStyle = ComboBoxStyle.DropDownList;
        cboDepartamento.FormattingEnabled = true;
        cboDepartamento.Location = new Point(142, 124);
        cboDepartamento.Name = "cboDepartamento";
        cboDepartamento.Size = new Size(260, 23);
        cboDepartamento.TabIndex = 7;

        // btnGuardar
        btnGuardar.Location = new Point(220, 167);
        btnGuardar.Name = "btnGuardar";
        btnGuardar.Size = new Size(86, 29);
        btnGuardar.TabIndex = 8;
        btnGuardar.Text = "Guardar";
        btnGuardar.UseVisualStyleBackColor = true;
        btnGuardar.Click += Guardar_Click;

        // btnCancelar
        btnCancelar.Location = new Point(316, 167);
        btnCancelar.Name = "btnCancelar";
        btnCancelar.Size = new Size(86, 29);
        btnCancelar.TabIndex = 9;
        btnCancelar.Text = "Cancelar";
        btnCancelar.UseVisualStyleBackColor = true;
        btnCancelar.DialogResult = DialogResult.Cancel;
        btnCancelar.CausesValidation = false;

        // FrmEmpleado
        AcceptButton = btnGuardar;
        CancelButton = btnCancelar;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(420, 212);
        Controls.Add(lblIdentificacion);
        Controls.Add(txtIdentificacion);
        Controls.Add(lblNombres);
        Controls.Add(txtNombres);
        Controls.Add(lblCargo);
        Controls.Add(txtCargo);
        Controls.Add(lblDepartamento);
        Controls.Add(cboDepartamento);
        Controls.Add(btnGuardar);
        Controls.Add(btnCancelar);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Name = "FrmEmpleado";
        Text = "Nuevo empleado";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblIdentificacion;
    private TextBox txtIdentificacion;
    private Label lblNombres;
    private TextBox txtNombres;
    private Label lblCargo;
    private TextBox txtCargo;
    private Label lblDepartamento;
    private ComboBox cboDepartamento;
    private Button btnGuardar;
    private Button btnCancelar;
}
