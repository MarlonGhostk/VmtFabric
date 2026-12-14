using Microsoft.AspNetCore.Mvc;
using VmtFabricApi.Data;
using VmtFabricApi.Dtos;
using VmtFabricApi.Models;

namespace VmtFabricApi.Controllers;

[Route("api/plan_carrera")]
public class PlanCarreraController(VmtFabricDbContext db) : CrudController<PlanCarrera, PlanCarreraRequest>(db)
{
    protected override void Aplicar(PlanCarreraRequest r, PlanCarrera e)
    {
        e.ColaboradorId = r.ColaboradorId;
        e.CargoObjetivoId = r.CargoObjetivoId;
        e.MentorId = r.MentorId;
        e.ModoAvance = r.ModoAvance;
        e.PorcentajeAvance = r.PorcentajeAvance;
        e.ProximoObjetivo = r.ProximoObjetivo;
        e.UrlPlanHabilidades = r.UrlPlanHabilidades;
        if (r.FechaAsignacion is not null) e.FechaAsignacion = r.FechaAsignacion.Value;
        else if (e.FechaAsignacion == default) e.FechaAsignacion = DateOnly.FromDateTime(DateTime.UtcNow);
        e.FechaObjetivo = r.FechaObjetivo;
        e.Estado = r.Estado;
    }

    protected override IQueryable<PlanCarrera> Filtrar(IQueryable<PlanCarrera> q)
    {
        if (QueryInt("colaboradorId") is { } colaboradorId) q = q.Where(x => x.ColaboradorId == colaboradorId);
        if (QueryTexto("estado") is { } estado) q = q.Where(x => x.Estado == estado);
        return q;
    }
}
