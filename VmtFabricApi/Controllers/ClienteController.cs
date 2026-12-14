using Microsoft.AspNetCore.Mvc;
using VmtFabricApi.Data;
using VmtFabricApi.Dtos;
using VmtFabricApi.Models;

namespace VmtFabricApi.Controllers;

[Route("api/cliente")]
public class ClienteController(VmtFabricDbContext db) : CrudController<Cliente, ClienteRequest>(db)
{
    protected override void Aplicar(ClienteRequest r, Cliente e)
    {
        e.Codigo = r.Codigo;
        e.Nombre = r.Nombre;
        e.Industria = r.Industria;
        e.Responsable = r.Responsable;
        e.Correo = r.Correo;
        e.Telefono = r.Telefono;
        e.FechaInicioRelacion = r.FechaInicioRelacion;
        e.TarifaMensual = r.TarifaMensual;
        e.Estado = r.Estado;
        e.Notas = r.Notas;
    }

    protected override IQueryable<Cliente> Filtrar(IQueryable<Cliente> q)
    {
        if (QueryTexto("estado") is { } estado) q = q.Where(x => x.Estado == estado);
        return q;
    }
}
