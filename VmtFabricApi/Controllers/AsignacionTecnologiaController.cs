using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VmtFabricApi.Data;
using VmtFabricApi.Dtos;
using VmtFabricApi.Exceptions;
using VmtFabricApi.Models;

namespace VmtFabricApi.Controllers;

[ApiController]
[Route("api/asignacion_tecnologia")]
public class AsignacionTecnologiaController(VmtFabricDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AsignacionTecnologia>>> Listar([FromQuery] int? asignacionId, [FromQuery] int? tecnologiaId, CancellationToken ct)
    {
        var q = db.AsignacionTecnologia.AsNoTracking();
        if (asignacionId is not null) q = q.Where(x => x.AsignacionId == asignacionId);
        if (tecnologiaId is not null) q = q.Where(x => x.TecnologiaId == tecnologiaId);
        return Ok(await q.OrderBy(x => x.AsignacionId).ThenBy(x => x.TecnologiaId).ToListAsync(ct));
    }

    [HttpGet("{asignacionId:int}/{tecnologiaId:int}")]
    public async Task<ActionResult<AsignacionTecnologia>> Obtener(int asignacionId, int tecnologiaId, CancellationToken ct) =>
        Ok(await Buscar(asignacionId, tecnologiaId, rastrear: false, ct));

    [HttpPost]
    public async Task<ActionResult<AsignacionTecnologia>> Crear([FromBody] AsignacionTecnologiaRequest r, CancellationToken ct)
    {
        var e = new AsignacionTecnologia
        {
            AsignacionId = r.AsignacionId,
            TecnologiaId = r.TecnologiaId,
            Orden = r.Orden,
        };
        db.AsignacionTecnologia.Add(e);
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(Obtener), new { asignacionId = e.AsignacionId, tecnologiaId = e.TecnologiaId }, e);
    }

    [HttpPut("{asignacionId:int}/{tecnologiaId:int}")]
    public async Task<ActionResult<AsignacionTecnologia>> Actualizar(int asignacionId, int tecnologiaId, [FromBody] AsignacionTecnologiaRequest r, CancellationToken ct)
    {
        if (r.AsignacionId != asignacionId || r.TecnologiaId != tecnologiaId)
            throw new ReglaNegocioException("Las claves de la ruta no coinciden con las del cuerpo.");

        var e = await Buscar(asignacionId, tecnologiaId, rastrear: true, ct);
        e.Orden = r.Orden;
        await db.SaveChangesAsync(ct);
        return Ok(e);
    }

    [HttpDelete("{asignacionId:int}/{tecnologiaId:int}")]
    public async Task<IActionResult> Eliminar(int asignacionId, int tecnologiaId, CancellationToken ct)
    {
        var e = await Buscar(asignacionId, tecnologiaId, rastrear: true, ct);
        db.AsignacionTecnologia.Remove(e);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    private async Task<AsignacionTecnologia> Buscar(int asignacionId, int tecnologiaId, bool rastrear, CancellationToken ct)
    {
        var q = rastrear ? db.AsignacionTecnologia.AsTracking() : db.AsignacionTecnologia.AsNoTracking();
        return await q.FirstOrDefaultAsync(x => x.AsignacionId == asignacionId && x.TecnologiaId == tecnologiaId, ct)
            ?? throw new NoEncontradoException($"No existe la relación asignacion_tecnologia ({asignacionId}, {tecnologiaId}).");
    }
}
