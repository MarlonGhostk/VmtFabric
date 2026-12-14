using Microsoft.AspNetCore.Mvc;
using VmtFabricApi.Data;
using VmtFabricApi.Dtos;
using VmtFabricApi.Models;

namespace VmtFabricApi.Controllers;

[Route("api/evaluacion")]
public class EvaluacionController(VmtFabricDbContext db) : CrudController<Evaluacion, EvaluacionRequest>(db)
{
    protected override void Aplicar(EvaluacionRequest r, Evaluacion e)
    {
        e.CodigoEvaluacion = r.CodigoEvaluacion;
        e.ColaboradorId = r.ColaboradorId;
        e.EvaluadorUsuarioId = r.EvaluadorUsuarioId;
        e.NombreEvaluador = r.NombreEvaluador;
        e.NombrePrueba = r.NombrePrueba;
        e.FechaEvaluacion = r.FechaEvaluacion!.Value;
        e.DuracionMinutos = r.DuracionMinutos!.Value;
        e.Calificacion = r.Calificacion!.Value;
        e.Observaciones = r.Observaciones;
    }

    protected override IQueryable<Evaluacion> Filtrar(IQueryable<Evaluacion> q)
    {
        if (QueryInt("colaboradorId") is { } colaboradorId) q = q.Where(x => x.ColaboradorId == colaboradorId);
        return q;
    }
}
