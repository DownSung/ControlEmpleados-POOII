using ControlEmpleados.Core.Modelos;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ControlEmpleados.Core.Datos;

public sealed class AsistenciaContext : DbContext
{
    private readonly string ruta;

    public AsistenciaContext(string ruta) => this.ruta = ruta;

    public DbSet<Departamento> Departamentos => Set<Departamento>();
    public DbSet<Empleado> Empleados => Set<Empleado>();
    public DbSet<Asistencia> Asistencia => Set<Asistencia>();

    protected override void OnConfiguring(DbContextOptionsBuilder opciones)
    {
        var conexion = new SqliteConnectionStringBuilder
        {
            DataSource = ruta,
            ForeignKeys = true,
            Pooling = false
        };
        opciones.UseSqlite(conexion.ToString());
    }

    protected override void OnModelCreating(ModelBuilder modelo)
    {
        var departamentos = modelo.Entity<Departamento>();
        departamentos.ToTable("Departamentos");
        departamentos.Property(d => d.Nombre).UseCollation("NOCASE").IsRequired();
        departamentos.HasIndex(d => d.Nombre).IsUnique();

        var empleados = modelo.Entity<Empleado>();
        empleados.ToTable("Empleados");
        empleados.Property(e => e.Identificacion).UseCollation("NOCASE").IsRequired();
        empleados.HasIndex(e => e.Identificacion).IsUnique();
        empleados.HasOne(e => e.Departamento).WithMany(d => d.Empleados)
            .HasForeignKey(e => e.DepartamentoId).OnDelete(DeleteBehavior.Restrict);

        var asistencia = modelo.Entity<Asistencia>();
        asistencia.ToTable("Asistencia");
        asistencia.HasOne(a => a.Empleado).WithMany(e => e.Asistencias)
            .HasForeignKey(a => a.EmpleadoId).OnDelete(DeleteBehavior.Restrict);
        asistencia.HasIndex(a => new { a.EmpleadoId, a.Fecha }).IsUnique();
        asistencia.HasIndex(a => a.Fecha);
        asistencia.Property(a => a.Estado).HasConversion<string>();
    }
}
