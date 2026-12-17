#nullable disable
namespace ControlEmpleados.Formularios;

partial class FrmEmpleado
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitulo = new Label();
        lblIdentificacion = new Label();
        txtIdentificacion = new TextBox();
        lblNombres = new Label();
        txtNombres = new TextBox();
        lblCargo = new Label();
        txtCargo = new TextBox();
        lblDepartamento = new Label();
        cboDepartamento = new ComboBox();
        btnCancelar = new Button();
        btnGuardar = new Button();
        SuspendLayout();

        // lblTitulo
        lblTitulo.Location = new Point(26, 18);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Size = new Size(430, 36);
        lblTitulo.TabIndex = 0;
        lblTitulo.Text = "Nuevo empleado";
        lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
        lblTitulo.ForeColor = Color.FromArgb(24, 44, 64);
        lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);

        // lblIdentificacion
        lblIdentificacion.Location = new Point(27, 69);
        lblIdentificacion.Name = "lblIdentificacion";
        lblIdentificacion.Size = new Size(415, 22);
        lblIdentificacion.TabIndex = 1;
        lblIdentificacion.Text = "Identificación o código";
        lblIdentificacion.TextAlign = ContentAlignment.MiddleLeft;
        lblIdentificacion.ForeColor = Color.FromArgb(24, 44, 64);
        lblIdentificacion.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

        // txtIdentificacion
        txtIdentificacion.Location = new Point(28, 95);
        txtIdentificacion.Name = "txtIdentificacion";
        txtIdentificacion.Size = new Size(424, 27);
        txtIdentificacion.TabIndex = 2;
        txtIdentificacion.MaxLength = 25;

        // lblNombres
        lblNombres.Location = new Point(27, 142);
        lblNombres.Name = "lblNombres";
        lblNombres.Size = new Size(415, 22);
        lblNombres.TabIndex = 3;
        lblNombres.Text = "Nombres y apellidos";
        lblNombres.TextAlign = ContentAlignment.MiddleLeft;
        lblNombres.ForeColor = Color.FromArgb(24, 44, 64);
        lblNombres.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

        // txtNombres
        txtNombres.Location = new Point(28, 168);
        txtNombres.Name = "txtNombres";
        txtNombres.Size = new Size(424, 27);
        txtNombres.TabIndex = 4;
        txtNombres.MaxLength = 100;

        // lblCargo
        lblCargo.Location = new Point(27, 215);
        lblCargo.Name = "lblCargo";
        lblCargo.Size = new Size(415, 22);
        lblCargo.TabIndex = 5;
        lblCargo.Text = "Cargo";
        lblCargo.TextAlign = ContentAlignment.MiddleLeft;
        lblCargo.ForeColor = Color.FromArgb(24, 44, 64);
        lblCargo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

        // txtCargo
        txtCargo.Location = new Point(28, 241);
        txtCargo.Name = "txtCargo";
        txtCargo.Size = new Size(424, 27);
        txtCargo.TabIndex = 6;
        txtCargo.MaxLength = 70;

        // lblDepartamento
        lblDepartamento.Location = new Point(27, 288);
        lblDepartamento.Name = "lblDepartamento";
        lblDepartamento.Size = new Size(415, 22);
        lblDepartamento.TabIndex = 7;
        lblDepartamento.Text = "Departamento";
        lblDepartamento.TextAlign = ContentAlignment.MiddleLeft;
        lblDepartamento.ForeColor = Color.FromArgb(24, 44, 64);
        lblDepartamento.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

        // cboDepartamento
        cboDepartamento.Location = new Point(28, 314);
        cboDepartamento.Name = "cboDepartamento";
        cboDepartamento.Size = new Size(424, 27);
        cboDepartamento.TabIndex = 8;
        cboDepartamento.DropDownStyle = ComboBoxStyle.DropDownList;

        // btnCancelar
        btnCancelar.Location = new Point(198, 371);
        btnCancelar.Name = "btnCancelar";
        btnCancelar.Size = new Size(115, 39);
        btnCancelar.TabIndex = 9;
        btnCancelar.Text = "Cancelar";
        btnCancelar.BackColor = Color.White;
        btnCancelar.ForeColor = Color.FromArgb(24, 44, 64);
        btnCancelar.FlatStyle = FlatStyle.Flat;
        btnCancelar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnCancelar.Cursor = Cursors.Hand;
        btnCancelar.UseVisualStyleBackColor = false;
        btnCancelar.DialogResult = DialogResult.Cancel;
        btnCancelar.CausesValidation = false;
        btnCancelar.FlatAppearance.BorderSize = 1;
        btnCancelar.FlatAppearance.BorderColor = Color.FromArgb(198, 211, 220);

        // btnGuardar
        btnGuardar.Location = new Point(327, 371);
        btnGuardar.Name = "btnGuardar";
        btnGuardar.Size = new Size(125, 39);
        btnGuardar.TabIndex = 10;
        btnGuardar.Text = "Guardar";
        btnGuardar.BackColor = Color.FromArgb(0, 112, 104);
        btnGuardar.ForeColor = Color.White;
        btnGuardar.FlatStyle = FlatStyle.Flat;
        btnGuardar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnGuardar.Cursor = Cursors.Hand;
        btnGuardar.UseVisualStyleBackColor = false;
        btnGuardar.FlatAppearance.BorderSize = 0;
        btnGuardar.FlatAppearance.BorderColor = Color.FromArgb(198, 211, 220);
        btnGuardar.Click += Guardar_Click;

        // FrmEmpleado
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(24, 44, 64);
        ClientSize = new Size(480, 437);
        Controls.Add(lblTitulo);
        Controls.Add(lblIdentificacion);
        Controls.Add(txtIdentificacion);
        Controls.Add(lblNombres);
        Controls.Add(txtNombres);
        Controls.Add(lblCargo);
        Controls.Add(txtCargo);
        Controls.Add(lblDepartamento);
        Controls.Add(cboDepartamento);
        Controls.Add(btnCancelar);
        Controls.Add(btnGuardar);
        AcceptButton = btnGuardar;
        CancelButton = btnCancelar;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ShowIcon = false;
        StartPosition = FormStartPosition.CenterParent;
        Name = "FrmEmpleado";
        Text = "Empleado";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblTitulo;
    private Label lblIdentificacion;
    private TextBox txtIdentificacion;
    private Label lblNombres;
    private TextBox txtNombres;
    private Label lblCargo;
    private TextBox txtCargo;
    private Label lblDepartamento;
    private ComboBox cboDepartamento;
    private Button btnCancelar;
    private Button btnGuardar;
}
