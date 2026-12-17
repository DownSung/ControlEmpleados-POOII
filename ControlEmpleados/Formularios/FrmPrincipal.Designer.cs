#nullable disable
namespace ControlEmpleados.Formularios;

partial class FrmPrincipal
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pestanas = new TabControl();
        tabAsistencia = new TabPage();
        lblMes = new Label();
        cboMes = new ComboBox();
        lblAnio = new Label();
        numAnio = new NumericUpDown();
        lblEmpleado = new Label();
        cboEmpleado = new ComboBox();
        dgvAsistencia = new DataGridView();
        btnRegistrarAsistencia = new Button();
        btnEditarAsistencia = new Button();
        btnEliminarAsistencia = new Button();
        lblTotalAsistencia = new Label();
        tabEmpleados = new TabPage();
        lblBuscarEmpleados = new Label();
        txtBuscarEmpleados = new TextBox();
        dgvEmpleados = new DataGridView();
        btnNuevoEmpleado = new Button();
        btnEditarEmpleado = new Button();
        btnEliminarEmpleado = new Button();
        lblTotalEmpleados = new Label();
        tabDepartamentos = new TabPage();
        lblBuscarDepartamentos = new Label();
        txtBuscarDepartamentos = new TextBox();
        dgvDepartamentos = new DataGridView();
        btnNuevoDepartamento = new Button();
        btnEditarDepartamento = new Button();
        btnEliminarDepartamento = new Button();
        lblTotalDepartamentos = new Label();
        tabReporte = new TabPage();
        lblMesReporte = new Label();
        cboMesReporte = new ComboBox();
        lblAnioReporte = new Label();
        numAnioReporte = new NumericUpDown();
        lblEmpleadoReporte = new Label();
        cboEmpleadoReporte = new ComboBox();
        dgvReporte = new DataGridView();
        btnExportar = new Button();
        lblTotalReporte = new Label();
        pestanas.SuspendLayout();
        tabAsistencia.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numAnio).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvAsistencia).BeginInit();
        tabEmpleados.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvEmpleados).BeginInit();
        tabDepartamentos.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvDepartamentos).BeginInit();
        tabReporte.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numAnioReporte).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvReporte).BeginInit();
        SuspendLayout();

        // pestanas
        pestanas.Location = new Point(10, 10);
        pestanas.Name = "pestanas";
        pestanas.Size = new Size(946, 480);
        pestanas.TabIndex = 0;
        pestanas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pestanas.Controls.Add(tabAsistencia);
        pestanas.Controls.Add(tabEmpleados);
        pestanas.Controls.Add(tabDepartamentos);
        pestanas.Controls.Add(tabReporte);
        pestanas.SelectedIndex = 0;

        // tabAsistencia
        tabAsistencia.Location = new Point(4, 24);
        tabAsistencia.Name = "tabAsistencia";
        tabAsistencia.Size = new Size(938, 452);
        tabAsistencia.TabIndex = 0;
        tabAsistencia.Text = "Asistencia";
        tabAsistencia.UseVisualStyleBackColor = true;
        tabAsistencia.Padding = new Padding(3);
        tabAsistencia.Controls.Add(lblMes);
        tabAsistencia.Controls.Add(cboMes);
        tabAsistencia.Controls.Add(lblAnio);
        tabAsistencia.Controls.Add(numAnio);
        tabAsistencia.Controls.Add(lblEmpleado);
        tabAsistencia.Controls.Add(cboEmpleado);
        tabAsistencia.Controls.Add(dgvAsistencia);
        tabAsistencia.Controls.Add(btnRegistrarAsistencia);
        tabAsistencia.Controls.Add(btnEditarAsistencia);
        tabAsistencia.Controls.Add(btnEliminarAsistencia);
        tabAsistencia.Controls.Add(lblTotalAsistencia);

        // lblMes
        lblMes.AutoSize = true;
        lblMes.Location = new Point(12, 18);
        lblMes.Name = "lblMes";
        lblMes.Size = new Size(30, 15);
        lblMes.TabIndex = 0;
        lblMes.Text = "Mes";

        // cboMes
        cboMes.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMes.FormattingEnabled = true;
        cboMes.Location = new Point(49, 14);
        cboMes.Name = "cboMes";
        cboMes.Size = new Size(127, 23);
        cboMes.TabIndex = 1;

        // lblAnio
        lblAnio.AutoSize = true;
        lblAnio.Location = new Point(193, 18);
        lblAnio.Name = "lblAnio";
        lblAnio.Size = new Size(30, 15);
        lblAnio.TabIndex = 2;
        lblAnio.Text = "Año";

        // numAnio
        numAnio.Location = new Point(229, 14);
        numAnio.Name = "numAnio";
        numAnio.Size = new Size(78, 23);
        numAnio.TabIndex = 3;
        numAnio.Maximum = new decimal(new int[] { 9998, 0, 0, 0 });
        numAnio.Minimum = new decimal(new int[] { 1753, 0, 0, 0 });
        numAnio.Value = new decimal(new int[] { 2026, 0, 0, 0 });

        // lblEmpleado
        lblEmpleado.AutoSize = true;
        lblEmpleado.Location = new Point(329, 18);
        lblEmpleado.Name = "lblEmpleado";
        lblEmpleado.Size = new Size(67, 15);
        lblEmpleado.TabIndex = 4;
        lblEmpleado.Text = "Empleado";

        // cboEmpleado
        cboEmpleado.DropDownStyle = ComboBoxStyle.DropDownList;
        cboEmpleado.FormattingEnabled = true;
        cboEmpleado.Location = new Point(402, 14);
        cboEmpleado.Name = "cboEmpleado";
        cboEmpleado.Size = new Size(287, 23);
        cboEmpleado.TabIndex = 5;
        cboEmpleado.DropDownWidth = 340;

        // dgvAsistencia
        dgvAsistencia.Location = new Point(12, 51);
        dgvAsistencia.Name = "dgvAsistencia";
        dgvAsistencia.Size = new Size(914, 345);
        dgvAsistencia.TabIndex = 6;
        dgvAsistencia.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvAsistencia.AllowUserToAddRows = false;
        dgvAsistencia.AllowUserToDeleteRows = false;
        dgvAsistencia.ReadOnly = true;
        dgvAsistencia.RowHeadersVisible = false;
        dgvAsistencia.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvAsistencia.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvAsistencia.MultiSelect = false;
        dgvAsistencia.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvAsistencia.AccessibleName = "Asistencia";
        dgvAsistencia.CellDoubleClick += Tabla_CellDoubleClick;

        // btnRegistrarAsistencia
        btnRegistrarAsistencia.Location = new Point(12, 409);
        btnRegistrarAsistencia.Name = "btnRegistrarAsistencia";
        btnRegistrarAsistencia.Size = new Size(149, 29);
        btnRegistrarAsistencia.TabIndex = 7;
        btnRegistrarAsistencia.Text = "Registrar asistencia";
        btnRegistrarAsistencia.UseVisualStyleBackColor = true;
        btnRegistrarAsistencia.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnRegistrarAsistencia.Click += Nuevo_Click;

        // btnEditarAsistencia
        btnEditarAsistencia.Location = new Point(169, 409);
        btnEditarAsistencia.Name = "btnEditarAsistencia";
        btnEditarAsistencia.Size = new Size(83, 29);
        btnEditarAsistencia.TabIndex = 8;
        btnEditarAsistencia.Text = "Editar";
        btnEditarAsistencia.UseVisualStyleBackColor = true;
        btnEditarAsistencia.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnEditarAsistencia.Click += Editar_Click;

        // btnEliminarAsistencia
        btnEliminarAsistencia.Location = new Point(260, 409);
        btnEliminarAsistencia.Name = "btnEliminarAsistencia";
        btnEliminarAsistencia.Size = new Size(83, 29);
        btnEliminarAsistencia.TabIndex = 9;
        btnEliminarAsistencia.Text = "Eliminar";
        btnEliminarAsistencia.UseVisualStyleBackColor = true;
        btnEliminarAsistencia.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnEliminarAsistencia.Click += Eliminar_Click;

        // lblTotalAsistencia
        lblTotalAsistencia.AutoSize = true;
        lblTotalAsistencia.Location = new Point(529, 411);
        lblTotalAsistencia.Name = "lblTotalAsistencia";
        lblTotalAsistencia.Size = new Size(397, 25);
        lblTotalAsistencia.TabIndex = 10;
        lblTotalAsistencia.TextAlign = ContentAlignment.MiddleRight;
        lblTotalAsistencia.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

        // tabEmpleados
        tabEmpleados.Location = new Point(4, 24);
        tabEmpleados.Name = "tabEmpleados";
        tabEmpleados.Size = new Size(938, 452);
        tabEmpleados.TabIndex = 1;
        tabEmpleados.Text = "Empleados";
        tabEmpleados.UseVisualStyleBackColor = true;
        tabEmpleados.Padding = new Padding(3);
        tabEmpleados.Controls.Add(lblBuscarEmpleados);
        tabEmpleados.Controls.Add(txtBuscarEmpleados);
        tabEmpleados.Controls.Add(dgvEmpleados);
        tabEmpleados.Controls.Add(btnNuevoEmpleado);
        tabEmpleados.Controls.Add(btnEditarEmpleado);
        tabEmpleados.Controls.Add(btnEliminarEmpleado);
        tabEmpleados.Controls.Add(lblTotalEmpleados);

        // lblBuscarEmpleados
        lblBuscarEmpleados.AutoSize = true;
        lblBuscarEmpleados.Location = new Point(12, 18);
        lblBuscarEmpleados.Name = "lblBuscarEmpleados";
        lblBuscarEmpleados.Size = new Size(48, 15);
        lblBuscarEmpleados.TabIndex = 0;
        lblBuscarEmpleados.Text = "Buscar";

        // txtBuscarEmpleados
        txtBuscarEmpleados.Location = new Point(68, 14);
        txtBuscarEmpleados.Name = "txtBuscarEmpleados";
        txtBuscarEmpleados.Size = new Size(280, 23);
        txtBuscarEmpleados.TabIndex = 1;
        txtBuscarEmpleados.MaxLength = 120;

        // dgvEmpleados
        dgvEmpleados.Location = new Point(12, 51);
        dgvEmpleados.Name = "dgvEmpleados";
        dgvEmpleados.Size = new Size(914, 345);
        dgvEmpleados.TabIndex = 2;
        dgvEmpleados.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvEmpleados.AllowUserToAddRows = false;
        dgvEmpleados.AllowUserToDeleteRows = false;
        dgvEmpleados.ReadOnly = true;
        dgvEmpleados.RowHeadersVisible = false;
        dgvEmpleados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvEmpleados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvEmpleados.MultiSelect = false;
        dgvEmpleados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvEmpleados.AccessibleName = "Empleados";
        dgvEmpleados.CellDoubleClick += Tabla_CellDoubleClick;

        // btnNuevoEmpleado
        btnNuevoEmpleado.Location = new Point(12, 409);
        btnNuevoEmpleado.Name = "btnNuevoEmpleado";
        btnNuevoEmpleado.Size = new Size(149, 29);
        btnNuevoEmpleado.TabIndex = 3;
        btnNuevoEmpleado.Text = "Nuevo empleado";
        btnNuevoEmpleado.UseVisualStyleBackColor = true;
        btnNuevoEmpleado.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnNuevoEmpleado.Click += Nuevo_Click;

        // btnEditarEmpleado
        btnEditarEmpleado.Location = new Point(169, 409);
        btnEditarEmpleado.Name = "btnEditarEmpleado";
        btnEditarEmpleado.Size = new Size(83, 29);
        btnEditarEmpleado.TabIndex = 4;
        btnEditarEmpleado.Text = "Editar";
        btnEditarEmpleado.UseVisualStyleBackColor = true;
        btnEditarEmpleado.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnEditarEmpleado.Click += Editar_Click;

        // btnEliminarEmpleado
        btnEliminarEmpleado.Location = new Point(260, 409);
        btnEliminarEmpleado.Name = "btnEliminarEmpleado";
        btnEliminarEmpleado.Size = new Size(83, 29);
        btnEliminarEmpleado.TabIndex = 5;
        btnEliminarEmpleado.Text = "Eliminar";
        btnEliminarEmpleado.UseVisualStyleBackColor = true;
        btnEliminarEmpleado.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnEliminarEmpleado.Click += Eliminar_Click;

        // lblTotalEmpleados
        lblTotalEmpleados.AutoSize = true;
        lblTotalEmpleados.Location = new Point(529, 411);
        lblTotalEmpleados.Name = "lblTotalEmpleados";
        lblTotalEmpleados.Size = new Size(397, 25);
        lblTotalEmpleados.TabIndex = 6;
        lblTotalEmpleados.TextAlign = ContentAlignment.MiddleRight;
        lblTotalEmpleados.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

        // tabDepartamentos
        tabDepartamentos.Location = new Point(4, 24);
        tabDepartamentos.Name = "tabDepartamentos";
        tabDepartamentos.Size = new Size(938, 452);
        tabDepartamentos.TabIndex = 2;
        tabDepartamentos.Text = "Departamentos";
        tabDepartamentos.UseVisualStyleBackColor = true;
        tabDepartamentos.Padding = new Padding(3);
        tabDepartamentos.Controls.Add(lblBuscarDepartamentos);
        tabDepartamentos.Controls.Add(txtBuscarDepartamentos);
        tabDepartamentos.Controls.Add(dgvDepartamentos);
        tabDepartamentos.Controls.Add(btnNuevoDepartamento);
        tabDepartamentos.Controls.Add(btnEditarDepartamento);
        tabDepartamentos.Controls.Add(btnEliminarDepartamento);
        tabDepartamentos.Controls.Add(lblTotalDepartamentos);

        // lblBuscarDepartamentos
        lblBuscarDepartamentos.AutoSize = true;
        lblBuscarDepartamentos.Location = new Point(12, 18);
        lblBuscarDepartamentos.Name = "lblBuscarDepartamentos";
        lblBuscarDepartamentos.Size = new Size(48, 15);
        lblBuscarDepartamentos.TabIndex = 0;
        lblBuscarDepartamentos.Text = "Buscar";

        // txtBuscarDepartamentos
        txtBuscarDepartamentos.Location = new Point(68, 14);
        txtBuscarDepartamentos.Name = "txtBuscarDepartamentos";
        txtBuscarDepartamentos.Size = new Size(280, 23);
        txtBuscarDepartamentos.TabIndex = 1;
        txtBuscarDepartamentos.MaxLength = 120;

        // dgvDepartamentos
        dgvDepartamentos.Location = new Point(12, 51);
        dgvDepartamentos.Name = "dgvDepartamentos";
        dgvDepartamentos.Size = new Size(914, 345);
        dgvDepartamentos.TabIndex = 2;
        dgvDepartamentos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvDepartamentos.AllowUserToAddRows = false;
        dgvDepartamentos.AllowUserToDeleteRows = false;
        dgvDepartamentos.ReadOnly = true;
        dgvDepartamentos.RowHeadersVisible = false;
        dgvDepartamentos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvDepartamentos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvDepartamentos.MultiSelect = false;
        dgvDepartamentos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvDepartamentos.AccessibleName = "Departamentos";
        dgvDepartamentos.CellDoubleClick += Tabla_CellDoubleClick;

        // btnNuevoDepartamento
        btnNuevoDepartamento.Location = new Point(12, 409);
        btnNuevoDepartamento.Name = "btnNuevoDepartamento";
        btnNuevoDepartamento.Size = new Size(149, 29);
        btnNuevoDepartamento.TabIndex = 3;
        btnNuevoDepartamento.Text = "Nuevo departamento";
        btnNuevoDepartamento.UseVisualStyleBackColor = true;
        btnNuevoDepartamento.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnNuevoDepartamento.Click += Nuevo_Click;

        // btnEditarDepartamento
        btnEditarDepartamento.Location = new Point(169, 409);
        btnEditarDepartamento.Name = "btnEditarDepartamento";
        btnEditarDepartamento.Size = new Size(83, 29);
        btnEditarDepartamento.TabIndex = 4;
        btnEditarDepartamento.Text = "Editar";
        btnEditarDepartamento.UseVisualStyleBackColor = true;
        btnEditarDepartamento.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnEditarDepartamento.Click += Editar_Click;

        // btnEliminarDepartamento
        btnEliminarDepartamento.Location = new Point(260, 409);
        btnEliminarDepartamento.Name = "btnEliminarDepartamento";
        btnEliminarDepartamento.Size = new Size(83, 29);
        btnEliminarDepartamento.TabIndex = 5;
        btnEliminarDepartamento.Text = "Eliminar";
        btnEliminarDepartamento.UseVisualStyleBackColor = true;
        btnEliminarDepartamento.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnEliminarDepartamento.Click += Eliminar_Click;

        // lblTotalDepartamentos
        lblTotalDepartamentos.AutoSize = true;
        lblTotalDepartamentos.Location = new Point(529, 411);
        lblTotalDepartamentos.Name = "lblTotalDepartamentos";
        lblTotalDepartamentos.Size = new Size(397, 25);
        lblTotalDepartamentos.TabIndex = 6;
        lblTotalDepartamentos.TextAlign = ContentAlignment.MiddleRight;
        lblTotalDepartamentos.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

        // tabReporte
        tabReporte.Location = new Point(4, 24);
        tabReporte.Name = "tabReporte";
        tabReporte.Size = new Size(938, 452);
        tabReporte.TabIndex = 3;
        tabReporte.Text = "Reporte mensual";
        tabReporte.UseVisualStyleBackColor = true;
        tabReporte.Padding = new Padding(3);
        tabReporte.Controls.Add(lblMesReporte);
        tabReporte.Controls.Add(cboMesReporte);
        tabReporte.Controls.Add(lblAnioReporte);
        tabReporte.Controls.Add(numAnioReporte);
        tabReporte.Controls.Add(lblEmpleadoReporte);
        tabReporte.Controls.Add(cboEmpleadoReporte);
        tabReporte.Controls.Add(dgvReporte);
        tabReporte.Controls.Add(btnExportar);
        tabReporte.Controls.Add(lblTotalReporte);

        // lblMesReporte
        lblMesReporte.AutoSize = true;
        lblMesReporte.Location = new Point(12, 18);
        lblMesReporte.Name = "lblMesReporte";
        lblMesReporte.Size = new Size(30, 15);
        lblMesReporte.TabIndex = 0;
        lblMesReporte.Text = "Mes";

        // cboMesReporte
        cboMesReporte.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMesReporte.FormattingEnabled = true;
        cboMesReporte.Location = new Point(49, 14);
        cboMesReporte.Name = "cboMesReporte";
        cboMesReporte.Size = new Size(127, 23);
        cboMesReporte.TabIndex = 1;

        // lblAnioReporte
        lblAnioReporte.AutoSize = true;
        lblAnioReporte.Location = new Point(193, 18);
        lblAnioReporte.Name = "lblAnioReporte";
        lblAnioReporte.Size = new Size(30, 15);
        lblAnioReporte.TabIndex = 2;
        lblAnioReporte.Text = "Año";

        // numAnioReporte
        numAnioReporte.Location = new Point(229, 14);
        numAnioReporte.Name = "numAnioReporte";
        numAnioReporte.Size = new Size(78, 23);
        numAnioReporte.TabIndex = 3;
        numAnioReporte.Maximum = new decimal(new int[] { 9998, 0, 0, 0 });
        numAnioReporte.Minimum = new decimal(new int[] { 1753, 0, 0, 0 });
        numAnioReporte.Value = new decimal(new int[] { 2026, 0, 0, 0 });

        // lblEmpleadoReporte
        lblEmpleadoReporte.AutoSize = true;
        lblEmpleadoReporte.Location = new Point(329, 18);
        lblEmpleadoReporte.Name = "lblEmpleadoReporte";
        lblEmpleadoReporte.Size = new Size(67, 15);
        lblEmpleadoReporte.TabIndex = 4;
        lblEmpleadoReporte.Text = "Empleado";

        // cboEmpleadoReporte
        cboEmpleadoReporte.DropDownStyle = ComboBoxStyle.DropDownList;
        cboEmpleadoReporte.FormattingEnabled = true;
        cboEmpleadoReporte.Location = new Point(402, 14);
        cboEmpleadoReporte.Name = "cboEmpleadoReporte";
        cboEmpleadoReporte.Size = new Size(287, 23);
        cboEmpleadoReporte.TabIndex = 5;
        cboEmpleadoReporte.DropDownWidth = 340;

        // dgvReporte
        dgvReporte.Location = new Point(12, 51);
        dgvReporte.Name = "dgvReporte";
        dgvReporte.Size = new Size(914, 345);
        dgvReporte.TabIndex = 6;
        dgvReporte.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvReporte.AllowUserToAddRows = false;
        dgvReporte.AllowUserToDeleteRows = false;
        dgvReporte.ReadOnly = true;
        dgvReporte.RowHeadersVisible = false;
        dgvReporte.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvReporte.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvReporte.MultiSelect = false;
        dgvReporte.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvReporte.AccessibleName = "Reporte mensual";

        // btnExportar
        btnExportar.Location = new Point(12, 409);
        btnExportar.Name = "btnExportar";
        btnExportar.Size = new Size(117, 29);
        btnExportar.TabIndex = 7;
        btnExportar.Text = "Exportar CSV";
        btnExportar.UseVisualStyleBackColor = true;
        btnExportar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnExportar.Click += Exportar_Click;

        // lblTotalReporte
        lblTotalReporte.AutoSize = true;
        lblTotalReporte.Location = new Point(346, 411);
        lblTotalReporte.Name = "lblTotalReporte";
        lblTotalReporte.Size = new Size(580, 25);
        lblTotalReporte.TabIndex = 8;
        lblTotalReporte.TextAlign = ContentAlignment.MiddleRight;
        lblTotalReporte.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

        // FrmPrincipal
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(966, 500);
        Controls.Add(pestanas);
        MinimumSize = new Size(820, 420);
        StartPosition = FormStartPosition.CenterScreen;
        Name = "FrmPrincipal";
        Text = "Control de empleados";
        Load += FrmPrincipal_Load;
        pestanas.ResumeLayout(false);
        tabAsistencia.ResumeLayout(false);
        tabAsistencia.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numAnio).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvAsistencia).EndInit();
        tabEmpleados.ResumeLayout(false);
        tabEmpleados.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvEmpleados).EndInit();
        tabDepartamentos.ResumeLayout(false);
        tabDepartamentos.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvDepartamentos).EndInit();
        tabReporte.ResumeLayout(false);
        tabReporte.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numAnioReporte).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvReporte).EndInit();
        ResumeLayout(false);
    }

    private TabControl pestanas;
    private TabPage tabAsistencia;
    private Label lblMes;
    private ComboBox cboMes;
    private Label lblAnio;
    private NumericUpDown numAnio;
    private Label lblEmpleado;
    private ComboBox cboEmpleado;
    private DataGridView dgvAsistencia;
    private Button btnRegistrarAsistencia;
    private Button btnEditarAsistencia;
    private Button btnEliminarAsistencia;
    private Label lblTotalAsistencia;
    private TabPage tabEmpleados;
    private Label lblBuscarEmpleados;
    private TextBox txtBuscarEmpleados;
    private DataGridView dgvEmpleados;
    private Button btnNuevoEmpleado;
    private Button btnEditarEmpleado;
    private Button btnEliminarEmpleado;
    private Label lblTotalEmpleados;
    private TabPage tabDepartamentos;
    private Label lblBuscarDepartamentos;
    private TextBox txtBuscarDepartamentos;
    private DataGridView dgvDepartamentos;
    private Button btnNuevoDepartamento;
    private Button btnEditarDepartamento;
    private Button btnEliminarDepartamento;
    private Label lblTotalDepartamentos;
    private TabPage tabReporte;
    private Label lblMesReporte;
    private ComboBox cboMesReporte;
    private Label lblAnioReporte;
    private NumericUpDown numAnioReporte;
    private Label lblEmpleadoReporte;
    private ComboBox cboEmpleadoReporte;
    private DataGridView dgvReporte;
    private Button btnExportar;
    private Label lblTotalReporte;
}
