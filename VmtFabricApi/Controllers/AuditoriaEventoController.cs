using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VmtFabricApi.Data;
using VmtFabricApi.Exceptions;
using VmtFabricApi.Models;

namespace VmtFabricApi.Controllers;

/// <summary>Bitácora de auditoría: solo lectura (la tabla es append-only por trigger).</summary>
[ApiController]
[Route("api/auditoria_evento")]
public class AuditoriaEventoController(VmtFabricDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AuditoriaEvento>>> Listar(
        [FromQuery] string? entidad, [FromQuery] long? entidadId, [FromQuery] int? usuarioId,
        [FromQuery] int take = 200, CancellationToken ct = default)
    {
        var q = db.AuditoriaEvento.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(entidad)) q = q.Where(x => x.Entidad == entidad);
        if (entidadId is not null) q = q.Where(x => x.EntidadId == entidadId);
        if (usuarioId is not null) q = q.Where(x => x.UsuarioId == usuarioId);

        return Ok(await q.OrderByDescending(x => x.CreadoEn)
                         .ThenByDescending(x => x.AuditoriaEventoId)
                         .Take(Math.Clamp(take, 1, 1000))
                         .ToListAsync(ct));
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<AuditoriaEvento>> Obtener(long id, CancellationToken ct) =>
        Ok(await db.AuditoriaEvento.AsNoTracking().FirstOrDefaultAsync(x => x.AuditoriaEventoId == id, ct)
           ?? throw new NoEncontradoException($"No existe el evento de auditoría {id}."));
}
