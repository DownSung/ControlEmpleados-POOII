using System.Globalization;
using ControlEmpleados.Core.Modelos;
using ControlEmpleados.Core.Servicios;

namespace ControlEmpleados.Formularios;

public partial class FrmPrincipal : Form
{
    private enum Seccion { Asistencia, Empleados, Departamentos, Reporte }

    private readonly Catalogos catalogos = new(Program.RutaBase);
    private readonly RegistroAsistencia asistencia = new(Program.RutaBase);
    private readonly ReporteMensual reporte = new(Program.RutaBase);
    private List<ResumenEmpleado> resumen = new();
    private Seccion actual;
    private bool cambiandoFiltros;
    private int Mes => cboMes.SelectedIndex + 1;
    private int Anio => (int)numAnio.Value;
    private object? Seleccion => tabla.CurrentRow?.Tag;
    private int? FiltroEmpleado => cboEmpleado.SelectedItem is OpcionEmpleado { Id: > 0 } e ? e.Id : null;

    public FrmPrincipal()
    {
        InitializeComponent();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode) return;
        ConfigurarTabla();
        var cultura = CultureInfo.CurrentCulture;
        for (int mes = 1; mes <= 12; mes++)
            cboMes.Items.Add(cultura.TextInfo.ToTitleCase(cultura.DateTimeFormat.GetMonthName(mes)));
        cboMes.SelectedIndex = DateTime.Today.Month - 1;
        numAnio.Value = DateTime.Today.Year;
        cboMes.SelectedIndexChanged += FiltroCambiado;
        numAnio.ValueChanged += FiltroCambiado;
        cboEmpleado.SelectedIndexChanged += FiltroCambiado;
        txtBuscar.TextChanged += FiltroCambiado;
        tabla.SelectionChanged += (_, _) => ActualizarAcciones();
        tabla.CellDoubleClick += (_, args) =>
        {
            if (args.RowIndex >= 0 && actual != Seccion.Reporte)
                Editar_Click(this, EventArgs.Empty);
        };
        MostrarSeccion(Seccion.Asistencia);
    }

    private void ConfigurarTabla()
    {
        tabla.EnableHeadersVisualStyles = false;
        tabla.GridColor = Color.FromArgb(227, 234, 239);
        tabla.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        tabla.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(222, 233, 241);
        tabla.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(31, 57, 80);
        tabla.ColumnHeadersDefaultCellStyle.SelectionBackColor = tabla.ColumnHeadersDefaultCellStyle.BackColor;
        tabla.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        tabla.ColumnHeadersDefaultCellStyle.Padding = new Padding(5, 0, 2, 0);
        tabla.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
        tabla.DefaultCellStyle.Padding = new Padding(5, 0, 2, 0);
        tabla.DefaultCellStyle.SelectionBackColor = Color.FromArgb(203, 240, 230);
        tabla.DefaultCellStyle.SelectionForeColor = Color.FromArgb(14, 58, 60);
        tabla.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        tabla.RowTemplate.Height = LogicalToDeviceUnits(38);
        tabla.ColumnHeadersHeight = LogicalToDeviceUnits(46);
    }

    private void Navegar_Click(object? sender, EventArgs e)
    {
        var destino = sender == btnEmpleados ? Seccion.Empleados :
                      sender == btnDepartamentos ? Seccion.Departamentos :
                      sender == btnReporte ? Seccion.Reporte : Seccion.Asistencia;
        Acciones.Intentar(this, () => MostrarSeccion(destino));
    }

    private void MostrarSeccion(Seccion destino)
    {
        actual = destino;
        var botonActivo = actual switch
        {
            Seccion.Empleados => btnEmpleados,
            Seccion.Departamentos => btnDepartamentos,
            Seccion.Reporte => btnReporte,
            _ => btnAsistencia
        };
        foreach (var boton in new[] { btnAsistencia, btnEmpleados, btnDepartamentos, btnReporte })
            boton.BackColor = boton == botonActivo ? Color.FromArgb(0, 112, 104) : barra.BackColor;

        bool porMes = actual is Seccion.Asistencia or Seccion.Reporte;
        lblAnio.Visible = numAnio.Visible = lblMes.Visible = cboMes.Visible = porMes;
        lblEmpleado.Visible = cboEmpleado.Visible = porMes;
        lblBuscar.Visible = txtBuscar.Visible = !porMes;
        btnEditar.Visible = btnEliminar.Visible = actual != Seccion.Reporte;
        lblTitulo.Text = botonActivo.Text;
        btnNuevo.Text = actual switch
        {
            Seccion.Empleados => "Nuevo empleado",
            Seccion.Departamentos => "Nuevo departamento",
            Seccion.Reporte => "Exportar CSV",
            _ => "Registrar asistencia"
        };
        lblSubtitulo.Text = actual switch
        {
            Seccion.Empleados => "Consulta los datos de cada empleado y el departamento al que pertenece.",
            Seccion.Departamentos => "Organiza las áreas de trabajo y consulta cuántos empleados tiene cada una.",
            Seccion.Reporte => "Los días asistidos incluyen atrasos. Las horas suman solo jornadas con entrada y salida.",
            _ => "Consulta las entradas, salidas y novedades de cada empleado."
        };

        cambiandoFiltros = true;
        try
        {
            txtBuscar.Clear();
            txtBuscar.PlaceholderText = actual == Seccion.Empleados
                ? "Identificación, nombre, cargo o departamento" : "Nombre del departamento";
            if (porMes)
            {
                int anterior = FiltroEmpleado ?? 0;
                var lista = OpcionEmpleado.Crear(catalogos.Empleados());
                lista.Insert(0, new OpcionEmpleado(0, "Todos los empleados"));
                cboEmpleado.DisplayMember = nameof(OpcionEmpleado.Nombre);
                cboEmpleado.ValueMember = nameof(OpcionEmpleado.Id);
                cboEmpleado.DataSource = lista;
                cboEmpleado.SelectedValue = lista.Any(x => x.Id == anterior) ? anterior : 0;
            }
        }
        finally { cambiandoFiltros = false; }
        Refrescar();
    }

    private void FiltroCambiado(object? sender, EventArgs e)
    {
        if (!cambiandoFiltros) Acciones.Intentar(this, () => Refrescar());
    }

    private void Refrescar(int seleccionarId = 0)
    {
        tabla.SuspendLayout();
        try
        {
            tabla.Rows.Clear();
            tabla.Columns.Clear();
            switch (actual)
            {
                case Seccion.Departamentos: VerDepartamentos(); break;
                case Seccion.Empleados: VerEmpleados(); break;
                case Seccion.Asistencia: VerAsistencia(); break;
                case Seccion.Reporte: VerReporte(); break;
            }
            if (tabla.Rows.Count == 0)
                lblPie.Text = "Sin resultados. Revisa los filtros o registra nuevos datos.";
            foreach (DataGridViewRow fila in tabla.Rows)
            {
                if (seleccionarId != 0 && IdFila(fila.Tag) == seleccionarId)
                {
                    tabla.CurrentCell = fila.Cells[0];
                    break;
                }
            }
            ActualizarAcciones();
        }
        finally { tabla.ResumeLayout(); }
    }

    private static int IdFila(object? fila) => fila switch
    {
        Empleado e => e.Id,
        FilaDepartamento d => d.Id,
        Asistencia a => a.Id,
        _ => 0
    };

    private void Columna(string titulo, int peso, int minimo = 80)
    {
        tabla.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "col" + tabla.Columns.Count,
            HeaderText = titulo,
            FillWeight = peso,
            MinimumWidth = LogicalToDeviceUnits(minimo),
            SortMode = DataGridViewColumnSortMode.NotSortable
        });
    }

    private void AgregarFila(object dato, params object[] celdas)
    {
        int i = tabla.Rows.Add(celdas);
        tabla.Rows[i].Tag = dato;
    }

    private bool Coincide(string valor) => valor.Contains(txtBuscar.Text.Trim(), StringComparison.CurrentCultureIgnoreCase);

    private void VerDepartamentos()
    {
        Columna("Código", 15);
        Columna("Departamento", 55);
        Columna("Empleados asignados", 30, 170);
        foreach (var d in catalogos.Departamentos().Where(d => Coincide(d.Nombre)))
            AgregarFila(d, d.Id, d.Nombre, d.Empleados);
        lblPie.Text = $"{tabla.Rows.Count} departamentos     ·     Doble clic en una fila para editar.";
    }

    private void VerEmpleados()
    {
        Columna("Identificación", 18, 110);
        Columna("Empleado", 33, 150);
        Columna("Cargo", 24);
        Columna("Departamento", 25, 130);
        foreach (var emp in catalogos.Empleados())
        {
            if (Coincide(emp.Nombres) || Coincide(emp.Identificacion) || Coincide(emp.Cargo) || Coincide(emp.Departamento.Nombre))
                AgregarFila(emp, emp.Identificacion, emp.Nombres, emp.Cargo, emp.Departamento.Nombre);
        }
        lblPie.Text = $"{tabla.Rows.Count} empleados     ·     Doble clic en una fila para editar.";
    }

    private void VerAsistencia()
    {
        Columna("Fecha", 13, 100);
        Columna("Empleado", 21, 144);
        Columna("Departamento", 16, 122);
        Columna("Estado", 14, 100);
        Columna("Entrada", 10, 74);
        Columna("Salida", 10, 81);
        Columna("Observación", 16, 102);
        var datos = asistencia.ConsultarMes(Anio, Mes, FiltroEmpleado);
        foreach (var a in datos)
        {
            string salida = a.Salida?.ToString("HH:mm") ?? (a.Entrada.HasValue ? "Pendiente" : "—");
            AgregarFila(a, a.Fecha.ToString("dd/MM/yyyy"), a.Empleado.Nombres, a.Empleado.Departamento.Nombre,
                a.Estado, a.Entrada?.ToString("HH:mm") ?? "—", salida, a.Observacion);
            var celda = tabla.Rows[tabla.Rows.Count - 1].Cells[3];
            celda.Style.ForeColor = a.Estado switch
            {
                EstadoAsistencia.Presente => Color.FromArgb(0, 107, 84),
                EstadoAsistencia.Atraso => Color.FromArgb(146, 82, 1),
                EstadoAsistencia.Ausente => Color.FromArgb(174, 39, 54),
                _ => Color.FromArgb(28, 91, 171)
            };
        }
        int abiertos = datos.Count(a => a.Entrada.HasValue && !a.Salida.HasValue);
        lblPie.Text = $"{datos.Count} registros     ·     {abiertos} sin salida     ·     Doble clic en una fila para editar.";
    }

    private void VerReporte()
    {
        Columna("Identificación", 13, 106);
        Columna("Empleado", 19, 135);
        Columna("Departamento", 15, 116);
        Columna("Presentes", 9, 79);
        Columna("Atrasos", 8, 67);
        Columna("Días asistidos", 8, 73);
        Columna("Ausentes", 9, 78);
        Columna("Justificados", 11, 93);
        Columna("Sin salida", 7, 58);
        Columna("Horas", 8, 69);
        resumen = reporte.Generar(Anio, Mes, FiltroEmpleado);
        foreach (var f in resumen)
            AgregarFila(f, f.Identificacion, f.Nombre, f.Departamento, f.Presentes, f.Atrasos,
                f.DiasAsistidos, f.Ausentes, f.Justificados, f.Pendientes, f.Horas);
        int minutos = resumen.Sum(f => f.Minutos);
        lblPie.Text = $"{resumen.Count} empleados     ·     {resumen.Sum(f => f.Registros)} registros     ·     " +
            $"{resumen.Sum(f => f.Pendientes)} sin salida     ·     {minutos / 60:00}:{minutos % 60:00} horas en total";
    }

    private void ActualizarAcciones()
    {
        btnEditar.Enabled = btnEliminar.Enabled = Seleccion != null;
        btnNuevo.Enabled = actual != Seccion.Reporte || resumen.Count > 0;
    }

    private void Nuevo_Click(object? sender, EventArgs e) => Acciones.Intentar(this, () =>
    {
        if (actual == Seccion.Reporte) Exportar();
        else AbrirEditor(null);
    });

    private void Editar_Click(object? sender, EventArgs e)
    {
        if (Seleccion != null)
            Acciones.Intentar(this, () => AbrirEditor(Seleccion));
    }

    private void AbrirEditor(object? seleccionado)
    {
        int id;
        switch (actual)
        {
            case Seccion.Departamentos:
                using (var ventana = new FrmDepartamento(seleccionado as FilaDepartamento))
                {
                    if (ventana.ShowDialog(this) != DialogResult.OK) return;
                    id = ventana.IdGuardado;
                }
                break;
            case Seccion.Empleados:
                if (catalogos.Departamentos().Count == 0)
                    throw new ArgumentException("Primero crea un departamento en la sección Departamentos.");
                using (var ventana = new FrmEmpleado(seleccionado as Empleado))
                {
                    if (ventana.ShowDialog(this) != DialogResult.OK) return;
                    id = ventana.IdGuardado;
                }
                break;
            case Seccion.Asistencia:
                var empleados = catalogos.Empleados();
                if (empleados.Count == 0)
                    throw new ArgumentException("Primero registra un empleado en la sección Empleados.");
                var hoy = DateTime.Today;
                var fecha = new DateTime(Anio, Mes, 1);
                if (fecha > hoy || (fecha.Month == hoy.Month && fecha.Year == hoy.Year))
                    fecha = hoy;
                using (var ventana = new FrmAsistencia(seleccionado as Asistencia, empleados, FiltroEmpleado, fecha))
                {
                    if (ventana.ShowDialog(this) != DialogResult.OK) return;
                    id = ventana.IdGuardado;
                    cambiandoFiltros = true;
                    try
                    {
                        cboMes.SelectedIndex = ventana.Fecha.Month - 1;
                        numAnio.Value = ventana.Fecha.Year;
                        if (FiltroEmpleado.HasValue) cboEmpleado.SelectedValue = ventana.EmpleadoId;
                    }
                    finally { cambiandoFiltros = false; }
                }
                break;
            default: return;
        }

        cambiandoFiltros = true;
        try { txtBuscar.Clear(); }
        finally { cambiandoFiltros = false; }
        Refrescar(id);
    }

    private void Eliminar_Click(object? sender, EventArgs e)
    {
        var fila = Seleccion;
        if (fila == null || actual == Seccion.Reporte) return;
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
            Refrescar();
        });
    }

    private void Exportar()
    {
        using var dialogo = new SaveFileDialog
        {
            Title = "Guardar reporte mensual",
            FileName = $"Asistencia_{Anio:0000}_{Mes:00}.csv",
            Filter = "Archivo CSV (*.csv)|*.csv",
            DefaultExt = "csv",
            AddExtension = true,
            OverwritePrompt = true
        };
        if (dialogo.ShowDialog(this) != DialogResult.OK) return;
        ReporteMensual.ExportarCsv(dialogo.FileName, Anio, Mes, resumen);
        MessageBox.Show(this, $"Se guardó el reporte en\n{dialogo.FileName}", "Reporte mensual",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
