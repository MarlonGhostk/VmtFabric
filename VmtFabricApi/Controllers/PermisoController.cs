using Microsoft.AspNetCore.Mvc;
using VmtFabricApi.Data;
using VmtFabricApi.Dtos;
using VmtFabricApi.Models;

namespace VmtFabricApi.Controllers;

[Route("api/permiso")]
public class PermisoController(VmtFabricDbContext db) : CrudController<Permiso, PermisoRequest>(db)
{
    protected override void Aplicar(PermisoRequest r, Permiso e)
    {
        e.Codigo = r.Codigo;
        e.Nombre = r.Nombre;
        e.Modulo = r.Modulo;
    }
}
