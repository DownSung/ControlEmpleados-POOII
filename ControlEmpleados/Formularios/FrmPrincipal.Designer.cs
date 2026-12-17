#nullable disable
namespace ControlEmpleados.Formularios;

partial class FrmPrincipal
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        barra = new Panel();
        acento = new Panel();
        lblMarca = new Label();
        btnAsistencia = new Button();
        btnEmpleados = new Button();
        btnDepartamentos = new Button();
        btnReporte = new Button();
        lblTitulo = new Label();
        lblSubtitulo = new Label();
        btnEliminar = new Button();
        btnEditar = new Button();
        btnNuevo = new Button();
        filtros = new FlowLayoutPanel();
        lblMes = new Label();
        cboMes = new ComboBox();
        lblAnio = new Label();
        numAnio = new NumericUpDown();
        lblEmpleado = new Label();
        cboEmpleado = new ComboBox();
        lblBuscar = new Label();
        txtBuscar = new TextBox();
        tabla = new DataGridView();
        lblPie = new Label();
        barra.SuspendLayout();
        acento.SuspendLayout();
        filtros.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numAnio).BeginInit();
        ((System.ComponentModel.ISupportInitialize)tabla).BeginInit();
        SuspendLayout();

        // barra
        barra.Location = new Point(0, 0);
        barra.Name = "barra";
        barra.Size = new Size(1120, 70);
        barra.TabIndex = 0;
        barra.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        barra.BackColor = Color.FromArgb(18, 43, 64);
        barra.Controls.Add(acento);
        barra.Controls.Add(lblMarca);
        barra.Controls.Add(btnAsistencia);
        barra.Controls.Add(btnEmpleados);
        barra.Controls.Add(btnDepartamentos);
        barra.Controls.Add(btnReporte);

        // acento
        acento.Location = new Point(28, 21);
        acento.Name = "acento";
        acento.Size = new Size(5, 28);
        acento.TabIndex = 0;
        acento.BackColor = Color.FromArgb(54, 211, 179);

        // lblMarca
        lblMarca.Location = new Point(44, 11);
        lblMarca.Name = "lblMarca";
        lblMarca.Size = new Size(238, 48);
        lblMarca.TabIndex = 1;
        lblMarca.Text = "Control de empleados";
        lblMarca.TextAlign = ContentAlignment.MiddleLeft;
        lblMarca.ForeColor = Color.White;
        lblMarca.Font = new Font("Segoe UI", 15F, FontStyle.Bold);

        // btnAsistencia
        btnAsistencia.Location = new Point(484, 13);
        btnAsistencia.Name = "btnAsistencia";
        btnAsistencia.Size = new Size(130, 44);
        btnAsistencia.TabIndex = 2;
        btnAsistencia.Text = "Asistencia";
        btnAsistencia.BackColor = Color.FromArgb(18, 43, 64);
        btnAsistencia.ForeColor = Color.White;
        btnAsistencia.FlatStyle = FlatStyle.Flat;
        btnAsistencia.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnAsistencia.Cursor = Cursors.Hand;
        btnAsistencia.UseVisualStyleBackColor = false;
        btnAsistencia.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnAsistencia.FlatAppearance.BorderSize = 0;
        btnAsistencia.FlatAppearance.BorderColor = Color.FromArgb(198, 211, 220);
        btnAsistencia.Click += Navegar_Click;

        // btnEmpleados
        btnEmpleados.Location = new Point(618, 13);
        btnEmpleados.Name = "btnEmpleados";
        btnEmpleados.Size = new Size(130, 44);
        btnEmpleados.TabIndex = 3;
        btnEmpleados.Text = "Empleados";
        btnEmpleados.BackColor = Color.FromArgb(18, 43, 64);
        btnEmpleados.ForeColor = Color.White;
        btnEmpleados.FlatStyle = FlatStyle.Flat;
        btnEmpleados.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnEmpleados.Cursor = Cursors.Hand;
        btnEmpleados.UseVisualStyleBackColor = false;
        btnEmpleados.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnEmpleados.FlatAppearance.BorderSize = 0;
        btnEmpleados.FlatAppearance.BorderColor = Color.FromArgb(198, 211, 220);
        btnEmpleados.Click += Navegar_Click;

        // btnDepartamentos
        btnDepartamentos.Location = new Point(752, 13);
        btnDepartamentos.Name = "btnDepartamentos";
        btnDepartamentos.Size = new Size(168, 44);
        btnDepartamentos.TabIndex = 4;
        btnDepartamentos.Text = "Departamentos";
        btnDepartamentos.BackColor = Color.FromArgb(18, 43, 64);
        btnDepartamentos.ForeColor = Color.White;
        btnDepartamentos.FlatStyle = FlatStyle.Flat;
        btnDepartamentos.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnDepartamentos.Cursor = Cursors.Hand;
        btnDepartamentos.UseVisualStyleBackColor = false;
        btnDepartamentos.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnDepartamentos.FlatAppearance.BorderSize = 0;
        btnDepartamentos.FlatAppearance.BorderColor = Color.FromArgb(198, 211, 220);
        btnDepartamentos.Click += Navegar_Click;

        // btnReporte
        btnReporte.Location = new Point(924, 13);
        btnReporte.Name = "btnReporte";
        btnReporte.Size = new Size(168, 44);
        btnReporte.TabIndex = 5;
        btnReporte.Text = "Reporte mensual";
        btnReporte.BackColor = Color.FromArgb(18, 43, 64);
        btnReporte.ForeColor = Color.White;
        btnReporte.FlatStyle = FlatStyle.Flat;
        btnReporte.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnReporte.Cursor = Cursors.Hand;
        btnReporte.UseVisualStyleBackColor = false;
        btnReporte.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnReporte.FlatAppearance.BorderSize = 0;
        btnReporte.FlatAppearance.BorderColor = Color.FromArgb(198, 211, 220);
        btnReporte.Click += Navegar_Click;

        // lblTitulo
        lblTitulo.Location = new Point(26, 87);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Size = new Size(447, 44);
        lblTitulo.TabIndex = 1;
        lblTitulo.Text = "Asistencia";
        lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
        lblTitulo.ForeColor = Color.FromArgb(24, 44, 64);
        lblTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);

        // lblSubtitulo
        lblSubtitulo.Location = new Point(28, 135);
        lblSubtitulo.Name = "lblSubtitulo";
        lblSubtitulo.Size = new Size(1050, 30);
        lblSubtitulo.TabIndex = 2;
        lblSubtitulo.Text = "Consulta las entradas y salidas del mes.";
        lblSubtitulo.TextAlign = ContentAlignment.MiddleLeft;
        lblSubtitulo.ForeColor = Color.FromArgb(71, 94, 112);
        lblSubtitulo.Font = new Font("Segoe UI", 10F);
        lblSubtitulo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        // btnEliminar
        btnEliminar.Location = new Point(671, 94);
        btnEliminar.Name = "btnEliminar";
        btnEliminar.Size = new Size(109, 39);
        btnEliminar.TabIndex = 3;
        btnEliminar.Text = "Eliminar";
        btnEliminar.BackColor = Color.White;
        btnEliminar.ForeColor = Color.FromArgb(168, 42, 55);
        btnEliminar.FlatStyle = FlatStyle.Flat;
        btnEliminar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnEliminar.Cursor = Cursors.Hand;
        btnEliminar.UseVisualStyleBackColor = false;
        btnEliminar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnEliminar.FlatAppearance.BorderSize = 1;
        btnEliminar.FlatAppearance.BorderColor = Color.FromArgb(198, 211, 220);
        btnEliminar.Click += Eliminar_Click;

        // btnEditar
        btnEditar.Location = new Point(792, 94);
        btnEditar.Name = "btnEditar";
        btnEditar.Size = new Size(103, 39);
        btnEditar.TabIndex = 4;
        btnEditar.Text = "Editar";
        btnEditar.BackColor = Color.White;
        btnEditar.ForeColor = Color.FromArgb(24, 44, 64);
        btnEditar.FlatStyle = FlatStyle.Flat;
        btnEditar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnEditar.Cursor = Cursors.Hand;
        btnEditar.UseVisualStyleBackColor = false;
        btnEditar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnEditar.FlatAppearance.BorderSize = 1;
        btnEditar.FlatAppearance.BorderColor = Color.FromArgb(198, 211, 220);
        btnEditar.Click += Editar_Click;

        // btnNuevo
        btnNuevo.Location = new Point(907, 94);
        btnNuevo.Name = "btnNuevo";
        btnNuevo.Size = new Size(185, 39);
        btnNuevo.TabIndex = 5;
        btnNuevo.Text = "Nuevo registro";
        btnNuevo.BackColor = Color.FromArgb(0, 112, 104);
        btnNuevo.ForeColor = Color.White;
        btnNuevo.FlatStyle = FlatStyle.Flat;
        btnNuevo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnNuevo.Cursor = Cursors.Hand;
        btnNuevo.UseVisualStyleBackColor = false;
        btnNuevo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnNuevo.FlatAppearance.BorderSize = 0;
        btnNuevo.FlatAppearance.BorderColor = Color.FromArgb(198, 211, 220);
        btnNuevo.Click += Nuevo_Click;

        // filtros
        filtros.Location = new Point(28, 177);
        filtros.Name = "filtros";
        filtros.Size = new Size(1064, 61);
        filtros.TabIndex = 6;
        filtros.BackColor = Color.White;
        filtros.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        filtros.WrapContents = false;
        filtros.Padding = new Padding(12, 0, 5, 0);
        filtros.Controls.Add(lblMes);
        filtros.Controls.Add(cboMes);
        filtros.Controls.Add(lblAnio);
        filtros.Controls.Add(numAnio);
        filtros.Controls.Add(lblEmpleado);
        filtros.Controls.Add(cboEmpleado);
        filtros.Controls.Add(lblBuscar);
        filtros.Controls.Add(txtBuscar);

        // lblMes
        lblMes.Location = new Point(15, 14);
        lblMes.Name = "lblMes";
        lblMes.Size = new Size(39, 30);
        lblMes.TabIndex = 0;
        lblMes.Text = "Mes";
        lblMes.TextAlign = ContentAlignment.MiddleLeft;
        lblMes.ForeColor = Color.FromArgb(24, 44, 64);
        lblMes.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblMes.Margin = new Padding(3, 14, 3, 0);

        // cboMes
        cboMes.Location = new Point(60, 16);
        cboMes.Name = "cboMes";
        cboMes.Size = new Size(141, 27);
        cboMes.TabIndex = 1;
        cboMes.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMes.Margin = new Padding(3, 16, 14, 0);

        // lblAnio
        lblAnio.Location = new Point(219, 14);
        lblAnio.Name = "lblAnio";
        lblAnio.Size = new Size(39, 30);
        lblAnio.TabIndex = 2;
        lblAnio.Text = "Año";
        lblAnio.TextAlign = ContentAlignment.MiddleLeft;
        lblAnio.ForeColor = Color.FromArgb(24, 44, 64);
        lblAnio.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblAnio.Margin = new Padding(3, 14, 3, 0);

        // numAnio
        numAnio.Location = new Point(264, 16);
        numAnio.Name = "numAnio";
        numAnio.Size = new Size(84, 27);
        numAnio.TabIndex = 3;
        numAnio.Margin = new Padding(3, 16, 14, 0);
        numAnio.Maximum = new decimal(new int[] { 9998, 0, 0, 0 });
        numAnio.Minimum = new decimal(new int[] { 1753, 0, 0, 0 });
        numAnio.Value = new decimal(new int[] { 2026, 0, 0, 0 });

        // lblEmpleado
        lblEmpleado.Location = new Point(365, 14);
        lblEmpleado.Name = "lblEmpleado";
        lblEmpleado.Size = new Size(87, 30);
        lblEmpleado.TabIndex = 4;
        lblEmpleado.Text = "Empleado";
        lblEmpleado.TextAlign = ContentAlignment.MiddleLeft;
        lblEmpleado.ForeColor = Color.FromArgb(24, 44, 64);
        lblEmpleado.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblEmpleado.Margin = new Padding(3, 14, 3, 0);

        // cboEmpleado
        cboEmpleado.Location = new Point(458, 16);
        cboEmpleado.Name = "cboEmpleado";
        cboEmpleado.Size = new Size(341, 27);
        cboEmpleado.TabIndex = 5;
        cboEmpleado.DropDownStyle = ComboBoxStyle.DropDownList;
        cboEmpleado.Margin = new Padding(3, 16, 14, 0);

        // lblBuscar
        lblBuscar.Location = new Point(816, 14);
        lblBuscar.Name = "lblBuscar";
        lblBuscar.Visible = false;
        lblBuscar.Size = new Size(67, 30);
        lblBuscar.TabIndex = 6;
        lblBuscar.Text = "Buscar";
        lblBuscar.TextAlign = ContentAlignment.MiddleLeft;
        lblBuscar.ForeColor = Color.FromArgb(24, 44, 64);
        lblBuscar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblBuscar.Margin = new Padding(3, 14, 3, 0);

        // txtBuscar
        txtBuscar.Location = new Point(889, 16);
        txtBuscar.Name = "txtBuscar";
        txtBuscar.Visible = false;
        txtBuscar.Size = new Size(380, 27);
        txtBuscar.TabIndex = 7;
        txtBuscar.Margin = new Padding(3, 16, 10, 0);
        txtBuscar.MaxLength = 120;

        // tabla
        tabla.Location = new Point(28, 253);
        tabla.Name = "tabla";
        tabla.Size = new Size(1064, 346);
        tabla.TabIndex = 7;
        tabla.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        tabla.BackgroundColor = Color.White;
        tabla.BorderStyle = BorderStyle.None;
        tabla.AllowUserToAddRows = false;
        tabla.AllowUserToDeleteRows = false;
        tabla.AllowUserToResizeRows = false;
        tabla.AllowUserToOrderColumns = false;
        tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        tabla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        tabla.ColumnHeadersHeight = 42;
        tabla.MultiSelect = false;
        tabla.ReadOnly = true;
        tabla.RowHeadersVisible = false;
        tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        tabla.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        tabla.AccessibleName = "Listado de registros";

        // lblPie
        lblPie.Location = new Point(28, 608);
        lblPie.Name = "lblPie";
        lblPie.Size = new Size(1060, 40);
        lblPie.TabIndex = 8;
        lblPie.Text = "Registros del mes";
        lblPie.TextAlign = ContentAlignment.MiddleLeft;
        lblPie.ForeColor = Color.FromArgb(71, 94, 112);
        lblPie.Font = new Font("Segoe UI", 10F);
        lblPie.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        // FrmPrincipal
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(244, 247, 250);
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(24, 44, 64);
        ClientSize = new Size(1120, 665);
        Controls.Add(barra);
        Controls.Add(lblTitulo);
        Controls.Add(lblSubtitulo);
        Controls.Add(btnEliminar);
        Controls.Add(btnEditar);
        Controls.Add(btnNuevo);
        Controls.Add(filtros);
        Controls.Add(tabla);
        Controls.Add(lblPie);
        MinimumSize = new Size(940, 540);
        StartPosition = FormStartPosition.CenterScreen;
        Name = "FrmPrincipal";
        Text = "Control de empleados";
        barra.ResumeLayout(false);
        acento.ResumeLayout(false);
        filtros.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)numAnio).EndInit();
        ((System.ComponentModel.ISupportInitialize)tabla).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private Panel barra;
    private Panel acento;
    private Label lblMarca;
    private Button btnAsistencia;
    private Button btnEmpleados;
    private Button btnDepartamentos;
    private Button btnReporte;
    private Label lblTitulo;
    private Label lblSubtitulo;
    private Button btnEliminar;
    private Button btnEditar;
    private Button btnNuevo;
    private FlowLayoutPanel filtros;
    private Label lblMes;
    private ComboBox cboMes;
    private Label lblAnio;
    private NumericUpDown numAnio;
    private Label lblEmpleado;
    private ComboBox cboEmpleado;
    private Label lblBuscar;
    private TextBox txtBuscar;
    private DataGridView tabla;
    private Label lblPie;
}
