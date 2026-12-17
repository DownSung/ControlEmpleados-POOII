using ControlEmpleados.Core.Modelos;
using ControlEmpleados.Core.Servicios;
using System.Globalization;

namespace ControlEmpleados.Formularios;

public partial class FrmPrincipal : Form
{
    private readonly Catalogos catalogos = new(Program.RutaBase);
    private readonly RegistroAsistencia asistencia = new(Program.RutaBase);
    private readonly ReporteMensual reporte = new(Program.RutaBase);
    private List<ResumenEmpleado> resumen = new();

    // Asistencia y reporte comparten el periodo y el empleado seleccionado.
    private int mes = DateTime.Today.Month;
    private int anio = DateTime.Today.Year;
    private int? empleadoId;
    private bool cargando;

    public FrmPrincipal()
    {
        InitializeComponent();
    }

    private void FrmPrincipal_Load(object? sender, EventArgs e)
    {
        CrearColumnas(dgvAsistencia, "Fecha", "Empleado", "Departamento", "Estado",
            "Entrada", "Salida", "Observación");
        CrearColumnas(dgvEmpleados, "Identificación", "Empleado", "Cargo", "Departamento");
        CrearColumnas(dgvDepartamentos, "Código", "Departamento", "Empleados asignados");
        CrearColumnas(dgvReporte, "Identificación", "Empleado", "Departamento", "Presentes",
            "Atrasos", "Días asistidos", "Ausentes", "Justificados", "Sin salida", "Horas");

        var cultura = CultureInfo.CurrentCulture;
        for (int i = 1; i <= 12; i++)
        {
            string nombre = cultura.TextInfo.ToTitleCase(cultura.DateTimeFormat.GetMonthName(i));
            cboMes.Items.Add(nombre);
            cboMesReporte.Items.Add(nombre);
        }

        pestanas.SelectedIndexChanged += CambiarPestana;
        cboMes.SelectedIndexChanged += FiltrarMes;
        numAnio.ValueChanged += FiltrarMes;
        cboEmpleado.SelectedIndexChanged += FiltrarMes;
        cboMesReporte.SelectedIndexChanged += FiltrarMes;
        numAnioReporte.ValueChanged += FiltrarMes;
        cboEmpleadoReporte.SelectedIndexChanged += FiltrarMes;
        txtBuscarEmpleados.TextChanged += Buscar;
        txtBuscarDepartamentos.TextChanged += Buscar;
        CambiarPestana(sender, e);
    }

    private void CrearColumnas(DataGridView tabla, params string[] titulos)
    {
        foreach (string titulo in titulos)
        {
            int indice = tabla.Columns.Add("col" + tabla.Columns.Count, titulo);
            var columna = tabla.Columns[indice];
            columna.SortMode = DataGridViewColumnSortMode.NotSortable;
            columna.FillWeight = titulo == "Empleado" || titulo == "Departamento" ? 160 : 100;
            columna.MinimumWidth = LogicalToDeviceUnits(titulo.Length >= 12 ? 95 : 65);
        }
    }

    private void CambiarPestana(object? sender, EventArgs e)
    {
        Acciones.Intentar(this, () =>
        {
            if (pestanas.SelectedTab == tabAsistencia)
                PrepararFiltros(cboMes, numAnio, cboEmpleado);
            else if (pestanas.SelectedTab == tabReporte)
                PrepararFiltros(cboMesReporte, numAnioReporte, cboEmpleadoReporte);

            ActualizarTabla();
        });
    }

    private void PrepararFiltros(ComboBox meses, NumericUpDown anios, ComboBox empleados)
    {
        cargando = true;
        try
        {
            meses.SelectedIndex = mes - 1;
            anios.Value = anio;
            var lista = OpcionEmpleado.Crear(catalogos.Empleados());
            lista.Insert(0, new OpcionEmpleado(0, "Todos los empleados"));
            empleados.DisplayMember = nameof(OpcionEmpleado.Nombre);
            empleados.Items.Clear();
            empleados.Items.AddRange(lista.ToArray());
            int indice = lista.FindIndex(p => p.Id == empleadoId);
            empleados.SelectedIndex = indice < 0 ? 0 : indice;
            if (indice < 0) empleadoId = null;
        }
        finally { cargando = false; }
    }

    private void FiltrarMes(object? sender, EventArgs e)
    {
        if (cargando) return;
        bool esReporte = pestanas.SelectedTab == tabReporte;
        var meses = esReporte ? cboMesReporte : cboMes;
        var anios = esReporte ? numAnioReporte : numAnio;
        var empleados = esReporte ? cboEmpleadoReporte : cboEmpleado;
        if (meses.SelectedIndex < 0 || empleados.SelectedItem is not OpcionEmpleado elegido) return;

        mes = meses.SelectedIndex + 1;
        anio = (int)anios.Value;
        empleadoId = elegido.Id == 0 ? null : elegido.Id;
        Acciones.Intentar(this, () => ActualizarTabla());
    }

    private void Buscar(object? sender, EventArgs e)
    {
        if (!cargando) Acciones.Intentar(this, () => ActualizarTabla());
    }

    private void ActualizarTabla(int seleccionarId = 0)
    {
        if (pestanas.SelectedTab == tabDepartamentos)
            VerDepartamentos(seleccionarId);
        else if (pestanas.SelectedTab == tabEmpleados)
            VerEmpleados(seleccionarId);
        else if (pestanas.SelectedTab == tabAsistencia)
            VerAsistencia(seleccionarId);
        else
            VerReporte();
    }

    private void AgregarFila(DataGridView tabla, object dato, bool seleccionar, params object[] valores)
    {
        int i = tabla.Rows.Add(valores);
        tabla.Rows[i].Tag = dato;
        if (seleccionar) tabla.CurrentCell = tabla.Rows[i].Cells[0];
    }

    private void VerDepartamentos(int seleccionado)
    {
        dgvDepartamentos.Rows.Clear();
        string buscar = txtBuscarDepartamentos.Text.Trim();
        foreach (var d in catalogos.Departamentos())
        {
            if (d.Nombre.Contains(buscar, StringComparison.CurrentCultureIgnoreCase))
                AgregarFila(dgvDepartamentos, d, d.Id == seleccionado, d.Id, d.Nombre, d.Empleados);
        }
        int total = dgvDepartamentos.Rows.Count;
        lblTotalDepartamentos.Text = $"Departamentos encontrados: {total}";
        btnEditarDepartamento.Enabled = btnEliminarDepartamento.Enabled = total > 0;
    }

    private void VerEmpleados(int seleccionado)
    {
        dgvEmpleados.Rows.Clear();
        string buscar = txtBuscarEmpleados.Text.Trim();
        foreach (var emp in catalogos.Empleados())
        {
            string datos = $"{emp.Identificacion} {emp.Nombres} {emp.Cargo} {emp.Departamento.Nombre}";
            if (datos.Contains(buscar, StringComparison.CurrentCultureIgnoreCase))
                AgregarFila(dgvEmpleados, emp, emp.Id == seleccionado, emp.Identificacion,
                    emp.Nombres, emp.Cargo, emp.Departamento.Nombre);
        }
        int total = dgvEmpleados.Rows.Count;
        lblTotalEmpleados.Text = $"Empleados encontrados: {total}";
        btnEditarEmpleado.Enabled = btnEliminarEmpleado.Enabled = total > 0;
    }

    private void VerAsistencia(int seleccionado)
    {
        dgvAsistencia.Rows.Clear();
        var datos = asistencia.ConsultarMes(anio, mes, empleadoId);
        foreach (var a in datos)
        {
            string salida = a.Salida?.ToString("HH:mm") ?? (a.Entrada.HasValue ? "Pendiente" : "");
            AgregarFila(dgvAsistencia, a, a.Id == seleccionado, a.Fecha.ToString("dd/MM/yyyy"),
                a.Empleado.Nombres, a.Empleado.Departamento.Nombre, a.Estado,
                a.Entrada?.ToString("HH:mm") ?? "", salida, a.Observacion);
        }
        int pendientes = datos.Count(a => a.Entrada.HasValue && !a.Salida.HasValue);
        lblTotalAsistencia.Text = $"Registros: {datos.Count}     Sin salida: {pendientes}";
        btnEditarAsistencia.Enabled = btnEliminarAsistencia.Enabled = datos.Count > 0;
    }

    private void VerReporte()
    {
        dgvReporte.Rows.Clear();
        btnExportar.Enabled = false;
        resumen = reporte.Generar(anio, mes, empleadoId);
        foreach (var f in resumen)
        {
            dgvReporte.Rows.Add(f.Identificacion, f.Nombre, f.Departamento, f.Presentes,
                f.Atrasos, f.DiasAsistidos, f.Ausentes, f.Justificados, f.Pendientes, f.Horas);
        }
        int minutos = resumen.Sum(f => f.Minutos);
        lblTotalReporte.Text = $"Empleados: {resumen.Count}     Registros: {resumen.Sum(f => f.Registros)}" +
            $"     Total de horas: {minutos / 60:00}:{minutos % 60:00}";
        btnExportar.Enabled = resumen.Count > 0;
    }

    private object? FilaSeleccionada()
    {
        if (pestanas.SelectedTab == tabEmpleados) return dgvEmpleados.CurrentRow?.Tag;
        if (pestanas.SelectedTab == tabDepartamentos) return dgvDepartamentos.CurrentRow?.Tag;
        return dgvAsistencia.CurrentRow?.Tag;
    }

    private void Tabla_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) Editar_Click(sender, EventArgs.Empty);
    }

    private void Nuevo_Click(object? sender, EventArgs e)
    {
        Acciones.Intentar(this, () => AbrirEditor(null));
    }

    private void Editar_Click(object? sender, EventArgs e)
    {
        var fila = FilaSeleccionada();
        if (fila != null) Acciones.Intentar(this, () => AbrirEditor(fila));
    }

    private void AbrirEditor(object? fila)
    {
        int id;
        if (pestanas.SelectedTab == tabDepartamentos)
        {
            using var ventana = new FrmDepartamento(fila as FilaDepartamento);
            if (ventana.ShowDialog(this) != DialogResult.OK) return;
            id = ventana.IdGuardado;
        }
        else if (pestanas.SelectedTab == tabEmpleados)
        {
            if (catalogos.Departamentos().Count == 0)
                throw new ArgumentException("Primero registra un departamento.");
            using var ventana = new FrmEmpleado(fila as Empleado);
            if (ventana.ShowDialog(this) != DialogResult.OK) return;
            id = ventana.IdGuardado;
        }
        else
        {
            var empleados = catalogos.Empleados();
            if (empleados.Count == 0)
                throw new ArgumentException("Primero registra un empleado.");
            var fecha = new DateTime(anio, mes, 1);
            if (fecha >= new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1))
                fecha = DateTime.Today;
            using var ventana = new FrmAsistencia(fila as Asistencia, empleados, empleadoId, fecha);
            if (ventana.ShowDialog(this) != DialogResult.OK) return;
            id = ventana.IdGuardado;
            mes = ventana.Fecha.Month;
            anio = ventana.Fecha.Year;
            if (empleadoId.HasValue) empleadoId = ventana.EmpleadoId;
            PrepararFiltros(cboMes, numAnio, cboEmpleado);
        }

        cargando = true;
        txtBuscarEmpleados.Clear();
        txtBuscarDepartamentos.Clear();
        cargando = false;
        ActualizarTabla(id);
    }

    private void Eliminar_Click(object? sender, EventArgs e)
    {
        var fila = FilaSeleccionada();
        if (fila == null) return;
        string descripcion = fila switch
        {
            FilaDepartamento d => $"el departamento {d.Nombre}",
            Empleado emp => $"al empleado {emp.Nombres} ({emp.Identificacion})",
            Asistencia a => $"el registro de {a.Empleado.Nombres} del {a.Fecha:dd/MM/yyyy}",
            _ => "el registro"
        };
        var respuesta = MessageBox.Show(this, $"¿Deseas eliminar {descripcion}?", "Confirmar eliminación",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (respuesta != DialogResult.Yes) return;
        Acciones.Intentar(this, () =>
        {
            switch (fila)
            {
                case FilaDepartamento d: catalogos.EliminarDepartamento(d.Id); break;
                case Empleado emp: catalogos.EliminarEmpleado(emp.Id); break;
                case Asistencia a: asistencia.Eliminar(a.Id); break;
            }
            ActualizarTabla();
        });
    }

    private void Exportar_Click(object? sender, EventArgs e)
    {
        using var dialogo = new SaveFileDialog
        {
            Title = "Guardar reporte mensual",
            FileName = $"Asistencia_{anio:0000}_{mes:00}.csv",
            Filter = "Archivo CSV (*.csv)|*.csv",
            DefaultExt = "csv"
        };
        if (dialogo.ShowDialog(this) != DialogResult.OK) return;
        if (Acciones.Intentar(this, () => ReporteMensual.ExportarCsv(dialogo.FileName, anio, mes, resumen)))
            MessageBox.Show(this, "Se guardó el reporte mensual.", "Control de empleados");
    }
}
