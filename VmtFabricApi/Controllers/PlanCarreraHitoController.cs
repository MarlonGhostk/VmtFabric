using Microsoft.AspNetCore.Mvc;
using VmtFabricApi.Data;
using VmtFabricApi.Dtos;
using VmtFabricApi.Models;

namespace VmtFabricApi.Controllers;

[Route("api/plan_carrera_hito")]
public class PlanCarreraHitoController(VmtFabricDbContext db) : CrudController<PlanCarreraHito, PlanCarreraHitoRequest>(db)
{
    protected override void Aplicar(PlanCarreraHitoRequest r, PlanCarreraHito e)
    {
        e.PlanCarreraId = r.PlanCarreraId;
        e.TipoHito = r.TipoHito;
        e.Titulo = r.Titulo;
        e.Descripcion = r.Descripcion;
        e.FechaObjetivo = r.FechaObjetivo;
        e.FechaCompletado = r.FechaCompletado;
        e.PorcentajeAvance = r.PorcentajeAvance;
        e.Estado = r.Estado;
        e.Orden = r.Orden;
    }

    protected override IQueryable<PlanCarreraHito> Filtrar(IQueryable<PlanCarreraHito> q)
    {
        if (QueryInt("planCarreraId") is { } planCarreraId) q = q.Where(x => x.PlanCarreraId == planCarreraId);
        return q;
    }
}
