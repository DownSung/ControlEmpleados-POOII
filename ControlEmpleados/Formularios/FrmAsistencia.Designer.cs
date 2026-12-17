#nullable disable
namespace ControlEmpleados.Formularios;

partial class FrmAsistencia
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblEmpleado = new Label();
        cboEmpleado = new ComboBox();
        lblFecha = new Label();
        dtpFecha = new DateTimePicker();
        lblEstado = new Label();
        cboEstado = new ComboBox();
        lblEntrada = new Label();
        dtpEntrada = new DateTimePicker();
        chkSalida = new CheckBox();
        dtpSalida = new DateTimePicker();
        lblNota = new Label();
        txtNota = new TextBox();
        btnGuardar = new Button();
        btnCancelar = new Button();
        SuspendLayout();

        // lblEmpleado
        lblEmpleado.AutoSize = true;
        lblEmpleado.Location = new Point(14, 20);
        lblEmpleado.Name = "lblEmpleado";
        lblEmpleado.Size = new Size(100, 15);
        lblEmpleado.TabIndex = 0;
        lblEmpleado.Text = "Empleado";

        // cboEmpleado
        cboEmpleado.DropDownStyle = ComboBoxStyle.DropDownList;
        cboEmpleado.FormattingEnabled = true;
        cboEmpleado.Location = new Point(147, 16);
        cboEmpleado.Name = "cboEmpleado";
        cboEmpleado.Size = new Size(282, 23);
        cboEmpleado.TabIndex = 1;
        cboEmpleado.DropDownWidth = 350;

        // lblFecha
        lblFecha.AutoSize = true;
        lblFecha.Location = new Point(14, 55);
        lblFecha.Name = "lblFecha";
        lblFecha.Size = new Size(100, 15);
        lblFecha.TabIndex = 2;
        lblFecha.Text = "Fecha";

        // dtpFecha
        dtpFecha.Location = new Point(147, 51);
        dtpFecha.Name = "dtpFecha";
        dtpFecha.Size = new Size(143, 23);
        dtpFecha.TabIndex = 3;
        dtpFecha.Format = DateTimePickerFormat.Custom;
        dtpFecha.CustomFormat = "dd/MM/yyyy";

        // lblEstado
        lblEstado.AutoSize = true;
        lblEstado.Location = new Point(14, 90);
        lblEstado.Name = "lblEstado";
        lblEstado.Size = new Size(100, 15);
        lblEstado.TabIndex = 4;
        lblEstado.Text = "Estado";

        // cboEstado
        cboEstado.DropDownStyle = ComboBoxStyle.DropDownList;
        cboEstado.FormattingEnabled = true;
        cboEstado.Location = new Point(147, 86);
        cboEstado.Name = "cboEstado";
        cboEstado.Size = new Size(143, 23);
        cboEstado.TabIndex = 5;

        // lblEntrada
        lblEntrada.AutoSize = true;
        lblEntrada.Location = new Point(14, 125);
        lblEntrada.Name = "lblEntrada";
        lblEntrada.Size = new Size(100, 15);
        lblEntrada.TabIndex = 6;
        lblEntrada.Text = "Hora de entrada";

        // dtpEntrada
        dtpEntrada.Location = new Point(147, 121);
        dtpEntrada.Name = "dtpEntrada";
        dtpEntrada.Size = new Size(97, 23);
        dtpEntrada.TabIndex = 7;
        dtpEntrada.Format = DateTimePickerFormat.Custom;
        dtpEntrada.CustomFormat = "HH:mm";
        dtpEntrada.ShowUpDown = true;

        // chkSalida
        chkSalida.Location = new Point(15, 157);
        chkSalida.Name = "chkSalida";
        chkSalida.Size = new Size(121, 21);
        chkSalida.TabIndex = 8;
        chkSalida.Text = "Registrar salida";
        chkSalida.UseVisualStyleBackColor = true;
        chkSalida.AutoSize = true;

        // dtpSalida
        dtpSalida.Location = new Point(147, 156);
        dtpSalida.Name = "dtpSalida";
        dtpSalida.Size = new Size(97, 23);
        dtpSalida.TabIndex = 9;
        dtpSalida.Format = DateTimePickerFormat.Custom;
        dtpSalida.CustomFormat = "HH:mm";
        dtpSalida.ShowUpDown = true;
        dtpSalida.Enabled = false;

        // lblNota
        lblNota.AutoSize = true;
        lblNota.Location = new Point(14, 195);
        lblNota.Name = "lblNota";
        lblNota.Size = new Size(100, 15);
        lblNota.TabIndex = 10;
        lblNota.Text = "Observación";

        // txtNota
        txtNota.Location = new Point(147, 191);
        txtNota.Name = "txtNota";
        txtNota.Size = new Size(282, 60);
        txtNota.TabIndex = 11;
        txtNota.MaxLength = 200;
        txtNota.Multiline = true;
        txtNota.ScrollBars = ScrollBars.Vertical;

        // btnGuardar
        btnGuardar.Location = new Point(247, 268);
        btnGuardar.Name = "btnGuardar";
        btnGuardar.Size = new Size(86, 29);
        btnGuardar.TabIndex = 12;
        btnGuardar.Text = "Guardar";
        btnGuardar.UseVisualStyleBackColor = true;
        btnGuardar.Click += Guardar_Click;

        // btnCancelar
        btnCancelar.Location = new Point(343, 268);
        btnCancelar.Name = "btnCancelar";
        btnCancelar.Size = new Size(86, 29);
        btnCancelar.TabIndex = 13;
        btnCancelar.Text = "Cancelar";
        btnCancelar.UseVisualStyleBackColor = true;
        btnCancelar.DialogResult = DialogResult.Cancel;
        btnCancelar.CausesValidation = false;

        // FrmAsistencia
        AcceptButton = btnGuardar;
        CancelButton = btnCancelar;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(446, 314);
        Controls.Add(lblEmpleado);
        Controls.Add(cboEmpleado);
        Controls.Add(lblFecha);
        Controls.Add(dtpFecha);
        Controls.Add(lblEstado);
        Controls.Add(cboEstado);
        Controls.Add(lblEntrada);
        Controls.Add(dtpEntrada);
        Controls.Add(chkSalida);
        Controls.Add(dtpSalida);
        Controls.Add(lblNota);
        Controls.Add(txtNota);
        Controls.Add(btnGuardar);
        Controls.Add(btnCancelar);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Name = "FrmAsistencia";
        Text = "Registrar asistencia";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblEmpleado;
    private ComboBox cboEmpleado;
    private Label lblFecha;
    private DateTimePicker dtpFecha;
    private Label lblEstado;
    private ComboBox cboEstado;
    private Label lblEntrada;
    private DateTimePicker dtpEntrada;
    private CheckBox chkSalida;
    private DateTimePicker dtpSalida;
    private Label lblNota;
    private TextBox txtNota;
    private Button btnGuardar;
    private Button btnCancelar;
}
