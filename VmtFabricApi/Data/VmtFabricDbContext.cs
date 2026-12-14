using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using VmtFabricApi.Models;

namespace VmtFabricApi.Data;

/// <summary>
/// Contexto de EF Core sobre la base de datos existente <c>VmtFabric</c>.
/// El DDL sigue siendo la fuente de verdad: aquí no hay migraciones.
/// </summary>
public class VmtFabricDbContext(DbContextOptions<VmtFabricDbContext> options) : DbContext(options)
{
    public DbSet<Rol> Rol => Set<Rol>();
    public DbSet<Permiso> Permiso => Set<Permiso>();
    public DbSet<Cargo> Cargo => Set<Cargo>();
    public DbSet<Cliente> Cliente => Set<Cliente>();
    public DbSet<Tecnologia> Tecnologia => Set<Tecnologia>();
    public DbSet<Colaborador> Colaborador => Set<Colaborador>();
    public DbSet<Usuario> Usuario => Set<Usuario>();
    public DbSet<DocumentoColaborador> DocumentoColaborador => Set<DocumentoColaborador>();
    public DbSet<Asignacion> Asignacion => Set<Asignacion>();
    public DbSet<PlanCarrera> PlanCarrera => Set<PlanCarrera>();
    public DbSet<PlanCarreraHito> PlanCarreraHito => Set<PlanCarreraHito>();
    public DbSet<Evaluacion> Evaluacion => Set<Evaluacion>();
    public DbSet<EvaluacionTema> EvaluacionTema => Set<EvaluacionTema>();
    public DbSet<AuditoriaEvento> AuditoriaEvento => Set<AuditoriaEvento>();
    public DbSet<RolPermiso> RolPermiso => Set<RolPermiso>();
    public DbSet<ColaboradorTecnologia> ColaboradorTecnologia => Set<ColaboradorTecnologia>();
    public DbSet<AsignacionTecnologia> AsignacionTecnologia => Set<AsignacionTecnologia>();

    /// <summary>Vista <c>v_colaborador_resumen</c> (solo lectura).</summary>
    public DbSet<ColaboradorResumen> ColaboradorResumen => Set<ColaboradorResumen>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        // Borrado lógico: las consultas ocultan automáticamente lo que tiene eliminado_en.
        FiltroEliminado<Rol>(mb);
        FiltroEliminado<Permiso>(mb);
        FiltroEliminado<Cargo>(mb);
        FiltroEliminado<Cliente>(mb);
        FiltroEliminado<Tecnologia>(mb);
        FiltroEliminado<Colaborador>(mb);
        FiltroEliminado<Usuario>(mb);
        FiltroEliminado<DocumentoColaborador>(mb);
        FiltroEliminado<Asignacion>(mb);
        FiltroEliminado<PlanCarrera>(mb);
        FiltroEliminado<Evaluacion>(mb);

        // Vista de solo lectura.
        mb.Entity<ColaboradorResumen>().HasNoKey().ToView("v_colaborador_resumen");

        // Casi todas las tablas tienen un trigger AFTER UPDATE (actualizado_en).
        // EF Core 8+ usa "OUTPUT" en INSERT/UPDATE, y SQL Server lo rechaza en tablas con triggers
        // (Msg 334). Con esto EF usa un SELECT posterior en su lugar.
        SinOutput<Rol>(mb);
        SinOutput<Permiso>(mb);
        SinOutput<Cargo>(mb);
        SinOutput<Cliente>(mb);
        SinOutput<Tecnologia>(mb);
        SinOutput<Colaborador>(mb);
        SinOutput<Usuario>(mb);
        SinOutput<DocumentoColaborador>(mb);
        SinOutput<Asignacion>(mb);
        SinOutput<PlanCarrera>(mb);
        SinOutput<PlanCarreraHito>(mb);
        SinOutput<Evaluacion>(mb);
        SinOutput<EvaluacionTema>(mb);
        SinOutput<AuditoriaEvento>(mb);
        SinOutput<RolPermiso>(mb);
        SinOutput<ColaboradorTecnologia>(mb);
        SinOutput<AsignacionTecnologia>(mb);

        // Convención: PropiedadPascal -> columna_snake_case (igual que el DDL).
        foreach (var et in mb.Model.GetEntityTypes().ToList())
        {
            foreach (var p in et.GetProperties())
                p.SetColumnName(ASnake(p.Name));

            if (et.IsKeyless) continue;
            var eb = mb.Entity(et.ClrType);

            // creado_en / actualizado_en los pone la BD (DEFAULT + trigger); EF nunca los envía.
            if (et.FindProperty("CreadoEn") is not null)
            {
                var pb = eb.Property<DateTime>("CreadoEn").ValueGeneratedOnAdd().HasDefaultValueSql("SYSUTCDATETIME()");
                pb.Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);
            }
            if (et.FindProperty("ActualizadoEn") is not null)
            {
                var pb = eb.Property<DateTime>("ActualizadoEn").ValueGeneratedOnAddOrUpdate().HasDefaultValueSql("SYSUTCDATETIME()");
                pb.Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);
            }
        }
    }

    private static void FiltroEliminado<T>(ModelBuilder mb) where T : class, IEliminable =>
        mb.Entity<T>().HasQueryFilter(e => e.EliminadoEn == null);

    private static void SinOutput<T>(ModelBuilder mb) where T : class =>
        mb.Entity<T>().ToTable(tb => tb.UseSqlOutputClause(false));

    private static string ASnake(string nombre) =>
        Regex.Replace(nombre, "(?<=[a-z0-9])([A-Z])", "_$1").ToLowerInvariant();
}
