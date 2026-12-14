using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VmtFabricApi.Data;
using VmtFabricApi.Dtos;
using VmtFabricApi.Exceptions;
using VmtFabricApi.Models;

namespace VmtFabricApi.Controllers;

[ApiController]
[Route("api/rol_permiso")]
public class RolPermisoController(VmtFabricDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<RolPermiso>>> Listar([FromQuery] int? rolId, [FromQuery] int? permisoId, CancellationToken ct)
    {
        var q = db.RolPermiso.AsNoTracking();
        if (rolId is not null) q = q.Where(x => x.RolId == rolId);
        if (permisoId is not null) q = q.Where(x => x.PermisoId == permisoId);
        return Ok(await q.OrderBy(x => x.RolId).ThenBy(x => x.PermisoId).ToListAsync(ct));
    }

    [HttpGet("{rolId:int}/{permisoId:int}")]
    public async Task<ActionResult<RolPermiso>> Obtener(int rolId, int permisoId, CancellationToken ct) =>
        Ok(await Buscar(rolId, permisoId, rastrear: false, ct));

    [HttpPost]
    public async Task<ActionResult<RolPermiso>> Crear([FromBody] RolPermisoRequest r, CancellationToken ct)
    {
        var e = new RolPermiso
        {
            RolId = r.RolId,
            PermisoId = r.PermisoId,
        };
        db.RolPermiso.Add(e);
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(Obtener), new { rolId = e.RolId, permisoId = e.PermisoId }, e);
    }

    [HttpDelete("{rolId:int}/{permisoId:int}")]
    public async Task<IActionResult> Eliminar(int rolId, int permisoId, CancellationToken ct)
    {
        var e = await Buscar(rolId, permisoId, rastrear: true, ct);
        db.RolPermiso.Remove(e);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    private async Task<RolPermiso> Buscar(int rolId, int permisoId, bool rastrear, CancellationToken ct)
    {
        var q = rastrear ? db.RolPermiso.AsTracking() : db.RolPermiso.AsNoTracking();
        return await q.FirstOrDefaultAsync(x => x.RolId == rolId && x.PermisoId == permisoId, ct)
            ?? throw new NoEncontradoException($"No existe la relación rol_permiso ({rolId}, {permisoId}).");
    }
}
