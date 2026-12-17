#nullable disable
namespace ControlEmpleados.Formularios;

partial class FrmAsistencia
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
        lblEmpleado = new Label();
        cboEmpleado = new ComboBox();
        lblFecha = new Label();
        dtpFecha = new DateTimePicker();
        lblEstado = new Label();
        cboEstado = new ComboBox();
        lblEntrada = new Label();
        chkSalida = new CheckBox();
        dtpEntrada = new DateTimePicker();
        dtpSalida = new DateTimePicker();
        lblAyuda = new Label();
        lblNota = new Label();
        txtNota = new TextBox();
        btnCancelar = new Button();
        btnGuardar = new Button();
        SuspendLayout();

        // lblTitulo
        lblTitulo.Location = new Point(26, 15);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Size = new Size(430, 36);
        lblTitulo.TabIndex = 0;
        lblTitulo.Text = "Registrar asistencia";
        lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
        lblTitulo.ForeColor = Color.FromArgb(24, 44, 64);
        lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);

        // lblEmpleado
        lblEmpleado.Location = new Point(27, 62);
        lblEmpleado.Name = "lblEmpleado";
        lblEmpleado.Size = new Size(420, 23);
        lblEmpleado.TabIndex = 1;
        lblEmpleado.Text = "Empleado";
        lblEmpleado.TextAlign = ContentAlignment.MiddleLeft;
        lblEmpleado.ForeColor = Color.FromArgb(24, 44, 64);
        lblEmpleado.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

        // cboEmpleado
        cboEmpleado.Location = new Point(28, 89);
        cboEmpleado.Name = "cboEmpleado";
        cboEmpleado.Size = new Size(424, 27);
        cboEmpleado.TabIndex = 2;
        cboEmpleado.DropDownStyle = ComboBoxStyle.DropDownList;
        cboEmpleado.DropDownWidth = 480;

        // lblFecha
        lblFecha.Location = new Point(27, 134);
        lblFecha.Name = "lblFecha";
        lblFecha.Size = new Size(200, 23);
        lblFecha.TabIndex = 3;
        lblFecha.Text = "Fecha";
        lblFecha.TextAlign = ContentAlignment.MiddleLeft;
        lblFecha.ForeColor = Color.FromArgb(24, 44, 64);
        lblFecha.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

        // dtpFecha
        dtpFecha.Location = new Point(28, 161);
        dtpFecha.Name = "dtpFecha";
        dtpFecha.Size = new Size(201, 27);
        dtpFecha.TabIndex = 4;
        dtpFecha.Format = DateTimePickerFormat.Custom;
        dtpFecha.CustomFormat = "dd/MM/yyyy";

        // lblEstado
        lblEstado.Location = new Point(249, 134);
        lblEstado.Name = "lblEstado";
        lblEstado.Size = new Size(200, 23);
        lblEstado.TabIndex = 5;
        lblEstado.Text = "Estado";
        lblEstado.TextAlign = ContentAlignment.MiddleLeft;
        lblEstado.ForeColor = Color.FromArgb(24, 44, 64);
        lblEstado.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

        // cboEstado
        cboEstado.Location = new Point(250, 161);
        cboEstado.Name = "cboEstado";
        cboEstado.Size = new Size(202, 27);
        cboEstado.TabIndex = 6;
        cboEstado.DropDownStyle = ComboBoxStyle.DropDownList;

        // lblEntrada
        lblEntrada.Location = new Point(27, 205);
        lblEntrada.Name = "lblEntrada";
        lblEntrada.Size = new Size(200, 23);
        lblEntrada.TabIndex = 7;
        lblEntrada.Text = "Hora de entrada";
        lblEntrada.TextAlign = ContentAlignment.MiddleLeft;
        lblEntrada.ForeColor = Color.FromArgb(24, 44, 64);
        lblEntrada.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

        // chkSalida
        chkSalida.Location = new Point(250, 205);
        chkSalida.Name = "chkSalida";
        chkSalida.Size = new Size(202, 23);
        chkSalida.TabIndex = 8;
        chkSalida.Text = "Registrar salida";
        chkSalida.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

        // dtpEntrada
        dtpEntrada.Location = new Point(28, 232);
        dtpEntrada.Name = "dtpEntrada";
        dtpEntrada.Size = new Size(201, 27);
        dtpEntrada.TabIndex = 9;
        dtpEntrada.Format = DateTimePickerFormat.Custom;
        dtpEntrada.CustomFormat = "HH:mm";
        dtpEntrada.ShowUpDown = true;

        // dtpSalida
        dtpSalida.Location = new Point(250, 232);
        dtpSalida.Name = "dtpSalida";
        dtpSalida.Size = new Size(201, 27);
        dtpSalida.TabIndex = 10;
        dtpSalida.Format = DateTimePickerFormat.Custom;
        dtpSalida.CustomFormat = "HH:mm";
        dtpSalida.ShowUpDown = true;

        // lblAyuda
        lblAyuda.Location = new Point(27, 267);
        lblAyuda.Name = "lblAyuda";
        lblAyuda.Size = new Size(426, 42);
        lblAyuda.TabIndex = 11;
        lblAyuda.Text = "Puedes guardar la entrada y agregar la salida más tarde.";
        lblAyuda.TextAlign = ContentAlignment.MiddleLeft;
        lblAyuda.ForeColor = Color.FromArgb(71, 94, 112);
        lblAyuda.Font = new Font("Segoe UI", 9F);

        // lblNota
        lblNota.Location = new Point(27, 320);
        lblNota.Name = "lblNota";
        lblNota.Size = new Size(420, 23);
        lblNota.TabIndex = 12;
        lblNota.Text = "Observación (opcional)";
        lblNota.TextAlign = ContentAlignment.MiddleLeft;
        lblNota.ForeColor = Color.FromArgb(24, 44, 64);
        lblNota.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

        // txtNota
        txtNota.Location = new Point(28, 347);
        txtNota.Name = "txtNota";
        txtNota.Size = new Size(424, 67);
        txtNota.TabIndex = 13;
        txtNota.MaxLength = 200;
        txtNota.Multiline = true;
        txtNota.ScrollBars = ScrollBars.Vertical;

        // btnCancelar
        btnCancelar.Location = new Point(198, 441);
        btnCancelar.Name = "btnCancelar";
        btnCancelar.Size = new Size(115, 39);
        btnCancelar.TabIndex = 14;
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
        btnGuardar.Location = new Point(327, 441);
        btnGuardar.Name = "btnGuardar";
        btnGuardar.Size = new Size(125, 39);
        btnGuardar.TabIndex = 15;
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

        // FrmAsistencia
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(24, 44, 64);
        ClientSize = new Size(480, 508);
        Controls.Add(lblTitulo);
        Controls.Add(lblEmpleado);
        Controls.Add(cboEmpleado);
        Controls.Add(lblFecha);
        Controls.Add(dtpFecha);
        Controls.Add(lblEstado);
        Controls.Add(cboEstado);
        Controls.Add(lblEntrada);
        Controls.Add(chkSalida);
        Controls.Add(dtpEntrada);
        Controls.Add(dtpSalida);
        Controls.Add(lblAyuda);
        Controls.Add(lblNota);
        Controls.Add(txtNota);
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
        Name = "FrmAsistencia";
        Text = "Asistencia";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblTitulo;
    private Label lblEmpleado;
    private ComboBox cboEmpleado;
    private Label lblFecha;
    private DateTimePicker dtpFecha;
    private Label lblEstado;
    private ComboBox cboEstado;
    private Label lblEntrada;
    private CheckBox chkSalida;
    private DateTimePicker dtpEntrada;
    private DateTimePicker dtpSalida;
    private Label lblAyuda;
    private Label lblNota;
    private TextBox txtNota;
    private Button btnCancelar;
    private Button btnGuardar;
}
