using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VmtFabricApi.Data;
using VmtFabricApi.Exceptions;
using VmtFabricApi.Models;

namespace VmtFabricApi.Controllers;

/// <summary>Resumen de colaboradores (cliente, cargo y plan de carrera actuales) desde la vista del DDL.</summary>
[ApiController]
[Route("api/colaborador/resumen")]
public class ColaboradorResumenController(VmtFabricDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ColaboradorResumen>>> Listar(
        [FromQuery] string? estado, [FromQuery] int? clienteId, CancellationToken ct)
    {
        var q = db.ColaboradorResumen.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(estado)) q = q.Where(x => x.Estado == estado);
        if (clienteId is not null) q = q.Where(x => x.ClienteActualId == clienteId);
        return Ok(await q.OrderBy(x => x.NombreCompleto).ToListAsync(ct));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ColaboradorResumen>> Obtener(int id, CancellationToken ct) =>
        Ok(await db.ColaboradorResumen.AsNoTracking().FirstOrDefaultAsync(x => x.ColaboradorId == id, ct)
           ?? throw new NoEncontradoException($"No existe el colaborador {id}."));
}
