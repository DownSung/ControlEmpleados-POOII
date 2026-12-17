#nullable disable
namespace ControlEmpleados.Formularios;

partial class FrmDepartamento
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
        lblNombre = new Label();
        txtNombre = new TextBox();
        btnCancelar = new Button();
        btnGuardar = new Button();
        SuspendLayout();

        // lblTitulo
        lblTitulo.Location = new Point(26, 18);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Size = new Size(430, 36);
        lblTitulo.TabIndex = 0;
        lblTitulo.Text = "Nuevo departamento";
        lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
        lblTitulo.ForeColor = Color.FromArgb(24, 44, 64);
        lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);

        // lblNombre
        lblNombre.Location = new Point(27, 72);
        lblNombre.Name = "lblNombre";
        lblNombre.Size = new Size(415, 22);
        lblNombre.TabIndex = 1;
        lblNombre.Text = "Nombre del departamento";
        lblNombre.TextAlign = ContentAlignment.MiddleLeft;
        lblNombre.ForeColor = Color.FromArgb(24, 44, 64);
        lblNombre.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

        // txtNombre
        txtNombre.Location = new Point(28, 99);
        txtNombre.Name = "txtNombre";
        txtNombre.Size = new Size(424, 27);
        txtNombre.TabIndex = 2;
        txtNombre.MaxLength = 70;

        // btnCancelar
        btnCancelar.Location = new Point(198, 158);
        btnCancelar.Name = "btnCancelar";
        btnCancelar.Size = new Size(115, 39);
        btnCancelar.TabIndex = 3;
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
        btnGuardar.Location = new Point(327, 158);
        btnGuardar.Name = "btnGuardar";
        btnGuardar.Size = new Size(125, 39);
        btnGuardar.TabIndex = 4;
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

        // FrmDepartamento
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(24, 44, 64);
        ClientSize = new Size(480, 225);
        Controls.Add(lblTitulo);
        Controls.Add(lblNombre);
        Controls.Add(txtNombre);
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
        Name = "FrmDepartamento";
        Text = "Departamento";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblTitulo;
    private Label lblNombre;
    private TextBox txtNombre;
    private Button btnCancelar;
    private Button btnGuardar;
}
