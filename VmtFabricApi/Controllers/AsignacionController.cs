using Microsoft.AspNetCore.Mvc;
using VmtFabricApi.Data;
using VmtFabricApi.Dtos;
using VmtFabricApi.Models;

namespace VmtFabricApi.Controllers;

[Route("api/asignacion")]
public class AsignacionController(VmtFabricDbContext db) : CrudController<Asignacion, AsignacionRequest>(db)
{
    protected override void Aplicar(AsignacionRequest r, Asignacion e)
    {
        e.ColaboradorId = r.ColaboradorId;
        e.ClienteId = r.ClienteId;
        e.CargoId = r.CargoId;
        e.LiderAsignacionId = r.LiderAsignacionId;
        e.AsignadoPorUsuarioId = r.AsignadoPorUsuarioId;
        e.NivelSeniority = r.NivelSeniority;
        e.TarifaMensualAsignada = r.TarifaMensualAsignada;
        e.Estado = r.Estado;
        e.FechaIngreso = r.FechaIngreso!.Value;
        e.FechaSalida = r.FechaSalida;
        e.FechaFinContrato = r.FechaFinContrato;
        e.FuncionesInicio = r.FuncionesInicio;
        e.FuncionesActuales = r.FuncionesActuales;
        e.Calificacion = r.Calificacion;
    }

    protected override IQueryable<Asignacion> Filtrar(IQueryable<Asignacion> q)
    {
        if (QueryInt("colaboradorId") is { } colaboradorId) q = q.Where(x => x.ColaboradorId == colaboradorId);
        if (QueryInt("clienteId") is { } clienteId) q = q.Where(x => x.ClienteId == clienteId);
        if (QueryTexto("estado") is { } estado) q = q.Where(x => x.Estado == estado);
        return q;
    }
}
