using Microsoft.AspNetCore.Mvc;
using VmtFabricApi.Data;
using VmtFabricApi.Dtos;
using VmtFabricApi.Models;

namespace VmtFabricApi.Controllers;

[Route("api/colaborador")]
public class ColaboradorController(VmtFabricDbContext db) : CrudController<Colaborador, ColaboradorRequest>(db)
{
    protected override void Aplicar(ColaboradorRequest r, Colaborador e)
    {
        e.CodigoEmpleado = r.CodigoEmpleado;
        e.TipoIdentificacion = r.TipoIdentificacion;
        e.NumeroIdentificacion = r.NumeroIdentificacion;
        e.Nombres = r.Nombres;
        e.Apellidos = r.Apellidos;
        e.CorreoCorporativo = r.CorreoCorporativo;
        e.CorreoPersonal = r.CorreoPersonal;
        e.Telefono = r.Telefono;
        e.Estado = r.Estado;
        e.FechaIngreso = r.FechaIngreso;
        e.FechaDesvinculacion = r.FechaDesvinculacion;
        e.LiderDirectoId = r.LiderDirectoId;
        e.Observaciones = r.Observaciones;
    }

    protected override IQueryable<Colaborador> Filtrar(IQueryable<Colaborador> q)
    {
        if (QueryTexto("estado") is { } estado) q = q.Where(x => x.Estado == estado);
        if (QueryInt("liderDirectoId") is { } liderDirectoId) q = q.Where(x => x.LiderDirectoId == liderDirectoId);
        return q;
    }
}
