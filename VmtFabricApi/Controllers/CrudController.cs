using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VmtFabricApi.Data;
using VmtFabricApi.Exceptions;
using VmtFabricApi.Models;

namespace VmtFabricApi.Controllers;

/// <summary>
/// CRUD genérico para tablas con clave primaria entera simple.
/// Recibe un DTO de entrada (<typeparamref name="TRequest"/>), nunca la entidad: así el cliente no puede
/// tocar columnas de auditoría ni enviar fechas basura. Las consultas ya excluyen lo eliminado lógicamente.
/// </summary>
[ApiController]
public abstract class CrudController<TEntity, TRequest, TResponse>(VmtFabricDbContext db) : ControllerBase
    where TEntity : class, new()
{
    protected VmtFabricDbContext Db { get; } = db;

    private string? _pk;
    private string NombrePk => _pk ??=
        Db.Model.FindEntityType(typeof(TEntity))!.FindPrimaryKey()!.Properties[0].Name;

    /// <summary>Copia los datos del DTO sobre la entidad (alta y modificación).</summary>
    protected abstract void Aplicar(TRequest request, TEntity entity);

    /// <summary>Convierte la entidad en lo que se devuelve al cliente.</summary>
    protected abstract TResponse Mapear(TEntity entity);

    /// <summary>Filtros opcionales por query string (?estado=ACTIVO, ?colaboradorId=3...).</summary>
    protected virtual IQueryable<TEntity> Filtrar(IQueryable<TEntity> consulta) => consulta;

    /// <summary>Validaciones extra que solo aplican al crear.</summary>
    protected virtual void AlCrear(TRequest request) { }

    [HttpGet]
    public virtual async Task<ActionResult<IEnumerable<TResponse>>> Listar(CancellationToken ct)
    {
        var pk = NombrePk;
        var filas = await Filtrar(Db.Set<TEntity>().AsNoTracking())
            .OrderBy(e => EF.Property<int>(e, pk))
            .ToListAsync(ct);
        return Ok(filas.Select(Mapear));
    }

    [HttpGet("{id:int}")]
    public virtual async Task<ActionResult<TResponse>> Obtener(int id, CancellationToken ct) =>
        Ok(Mapear(await Buscar(id, rastrear: false, ct)));

    [HttpPost]
    public virtual async Task<ActionResult<TResponse>> Crear([FromBody] TRequest request, CancellationToken ct)
    {
        AlCrear(request);
        var entidad = new TEntity();
        Aplicar(request, entidad);
        Db.Set<TEntity>().Add(entidad);
        await Db.SaveChangesAsync(ct);

        var id = Db.Entry(entidad).Property(NombrePk).CurrentValue;
        return CreatedAtAction(nameof(Obtener), new { id }, Mapear(entidad));
    }

    [HttpPut("{id:int}")]
    public virtual async Task<ActionResult<TResponse>> Actualizar(int id, [FromBody] TRequest request, CancellationToken ct)
    {
        var entidad = await Buscar(id, rastrear: true, ct);
        Aplicar(request, entidad);
        await Db.SaveChangesAsync(ct);
        return Ok(Mapear(entidad));
    }

    /// <summary>Borrado lógico si la tabla tiene <c>eliminado_en</c>; físico en caso contrario.</summary>
    [HttpDelete("{id:int}")]
    public virtual async Task<IActionResult> Eliminar(int id, CancellationToken ct)
    {
        var entidad = await Buscar(id, rastrear: true, ct);
        if (entidad is IEliminable eliminable) eliminable.EliminadoEn = DateTime.UtcNow;
        else Db.Set<TEntity>().Remove(entidad);
        await Db.SaveChangesAsync(ct);
        return NoContent();
    }

    protected async Task<TEntity> Buscar(int id, bool rastrear, CancellationToken ct)
    {
        var pk = NombrePk;
        var consulta = rastrear ? Db.Set<TEntity>().AsTracking() : Db.Set<TEntity>().AsNoTracking();
        // FirstOrDefaultAsync (y no FindAsync) para que se aplique el filtro de borrado lógico.
        return await consulta.FirstOrDefaultAsync(e => EF.Property<int>(e, pk) == id, ct)
               ?? throw new NoEncontradoException($"No existe {typeof(TEntity).Name} con id {id}.");
    }

    protected int? QueryInt(string nombre) =>
        int.TryParse(Request.Query[nombre].FirstOrDefault(), out var valor) ? valor : null;

    protected string? QueryTexto(string nombre) =>
        string.IsNullOrWhiteSpace(Request.Query[nombre].FirstOrDefault()) ? null : Request.Query[nombre].First();
}

/// <summary>Variante donde la respuesta es la propia entidad.</summary>
public abstract class CrudController<TEntity, TRequest>(VmtFabricDbContext db)
    : CrudController<TEntity, TRequest, TEntity>(db)
    where TEntity : class, new()
{
    protected override TEntity Mapear(TEntity entity) => entity;
}
