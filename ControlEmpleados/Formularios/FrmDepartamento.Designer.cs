#nullable disable
namespace ControlEmpleados.Formularios;

partial class FrmDepartamento
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblNombre = new Label();
        txtNombre = new TextBox();
        btnGuardar = new Button();
        btnCancelar = new Button();
        SuspendLayout();

        // lblNombre
        lblNombre.AutoSize = true;
        lblNombre.Location = new Point(14, 20);
        lblNombre.Name = "lblNombre";
        lblNombre.Size = new Size(100, 15);
        lblNombre.TabIndex = 0;
        lblNombre.Text = "Nombre";

        // txtNombre
        txtNombre.Location = new Point(88, 16);
        txtNombre.Name = "txtNombre";
        txtNombre.Size = new Size(260, 23);
        txtNombre.TabIndex = 1;
        txtNombre.MaxLength = 70;

        // btnGuardar
        btnGuardar.Location = new Point(166, 59);
        btnGuardar.Name = "btnGuardar";
        btnGuardar.Size = new Size(86, 29);
        btnGuardar.TabIndex = 2;
        btnGuardar.Text = "Guardar";
        btnGuardar.UseVisualStyleBackColor = true;
        btnGuardar.Click += Guardar_Click;

        // btnCancelar
        btnCancelar.Location = new Point(262, 59);
        btnCancelar.Name = "btnCancelar";
        btnCancelar.Size = new Size(86, 29);
        btnCancelar.TabIndex = 3;
        btnCancelar.Text = "Cancelar";
        btnCancelar.UseVisualStyleBackColor = true;
        btnCancelar.DialogResult = DialogResult.Cancel;
        btnCancelar.CausesValidation = false;

        // FrmDepartamento
        AcceptButton = btnGuardar;
        CancelButton = btnCancelar;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(365, 104);
        Controls.Add(lblNombre);
        Controls.Add(txtNombre);
        Controls.Add(btnGuardar);
        Controls.Add(btnCancelar);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Name = "FrmDepartamento";
        Text = "Nuevo departamento";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblNombre;
    private TextBox txtNombre;
    private Button btnGuardar;
    private Button btnCancelar;
}
