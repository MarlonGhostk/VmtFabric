using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VmtFabricApi.Data;
using VmtFabricApi.Dtos;
using VmtFabricApi.Exceptions;
using VmtFabricApi.Models;

namespace VmtFabricApi.Controllers;

[ApiController]
[Route("api/colaborador_tecnologia")]
public class ColaboradorTecnologiaController(VmtFabricDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ColaboradorTecnologia>>> Listar([FromQuery] int? colaboradorId, [FromQuery] int? tecnologiaId, CancellationToken ct)
    {
        var q = db.ColaboradorTecnologia.AsNoTracking();
        if (colaboradorId is not null) q = q.Where(x => x.ColaboradorId == colaboradorId);
        if (tecnologiaId is not null) q = q.Where(x => x.TecnologiaId == tecnologiaId);
        return Ok(await q.OrderBy(x => x.ColaboradorId).ThenBy(x => x.TecnologiaId).ToListAsync(ct));
    }

    [HttpGet("{colaboradorId:int}/{tecnologiaId:int}")]
    public async Task<ActionResult<ColaboradorTecnologia>> Obtener(int colaboradorId, int tecnologiaId, CancellationToken ct) =>
        Ok(await Buscar(colaboradorId, tecnologiaId, rastrear: false, ct));

    [HttpPost]
    public async Task<ActionResult<ColaboradorTecnologia>> Crear([FromBody] ColaboradorTecnologiaRequest r, CancellationToken ct)
    {
        var e = new ColaboradorTecnologia
        {
            ColaboradorId = r.ColaboradorId,
            TecnologiaId = r.TecnologiaId,
            Nivel = r.Nivel!.Value,
            UltimaEvaluacion = r.UltimaEvaluacion,
            Fuente = r.Fuente,
        };
        db.ColaboradorTecnologia.Add(e);
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(Obtener), new { colaboradorId = e.ColaboradorId, tecnologiaId = e.TecnologiaId }, e);
    }

    [HttpPut("{colaboradorId:int}/{tecnologiaId:int}")]
    public async Task<ActionResult<ColaboradorTecnologia>> Actualizar(int colaboradorId, int tecnologiaId, [FromBody] ColaboradorTecnologiaRequest r, CancellationToken ct)
    {
        if (r.ColaboradorId != colaboradorId || r.TecnologiaId != tecnologiaId)
            throw new ReglaNegocioException("Las claves de la ruta no coinciden con las del cuerpo.");

        var e = await Buscar(colaboradorId, tecnologiaId, rastrear: true, ct);
        e.Nivel = r.Nivel!.Value;
        e.UltimaEvaluacion = r.UltimaEvaluacion;
        e.Fuente = r.Fuente;
        await db.SaveChangesAsync(ct);
        return Ok(e);
    }

    [HttpDelete("{colaboradorId:int}/{tecnologiaId:int}")]
    public async Task<IActionResult> Eliminar(int colaboradorId, int tecnologiaId, CancellationToken ct)
    {
        var e = await Buscar(colaboradorId, tecnologiaId, rastrear: true, ct);
        db.ColaboradorTecnologia.Remove(e);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    private async Task<ColaboradorTecnologia> Buscar(int colaboradorId, int tecnologiaId, bool rastrear, CancellationToken ct)
    {
        var q = rastrear ? db.ColaboradorTecnologia.AsTracking() : db.ColaboradorTecnologia.AsNoTracking();
        return await q.FirstOrDefaultAsync(x => x.ColaboradorId == colaboradorId && x.TecnologiaId == tecnologiaId, ct)
            ?? throw new NoEncontradoException($"No existe la relación colaborador_tecnologia ({colaboradorId}, {tecnologiaId}).");
    }
}
