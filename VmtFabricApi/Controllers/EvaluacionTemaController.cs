using Microsoft.AspNetCore.Mvc;
using VmtFabricApi.Data;
using VmtFabricApi.Dtos;
using VmtFabricApi.Models;

namespace VmtFabricApi.Controllers;

[Route("api/evaluacion_tema")]
public class EvaluacionTemaController(VmtFabricDbContext db) : CrudController<EvaluacionTema, EvaluacionTemaRequest>(db)
{
    protected override void Aplicar(EvaluacionTemaRequest r, EvaluacionTema e)
    {
        e.EvaluacionId = r.EvaluacionId;
        e.Tema = r.Tema;
        e.RespuestasCorrectas = r.RespuestasCorrectas!.Value;
        e.TotalPreguntas = r.TotalPreguntas!.Value;
        e.Comentario = r.Comentario;
        e.Orden = r.Orden;
    }

    protected override IQueryable<EvaluacionTema> Filtrar(IQueryable<EvaluacionTema> q)
    {
        if (QueryInt("evaluacionId") is { } evaluacionId) q = q.Where(x => x.EvaluacionId == evaluacionId);
        return q;
    }
}
