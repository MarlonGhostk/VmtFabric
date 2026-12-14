using Microsoft.AspNetCore.Mvc;
using VmtFabricApi.Data;
using VmtFabricApi.Dtos;
using VmtFabricApi.Models;

namespace VmtFabricApi.Controllers;

[Route("api/rol")]
public class RolController(VmtFabricDbContext db) : CrudController<Rol, RolRequest>(db)
{
    protected override void Aplicar(RolRequest r, Rol e)
    {
        e.Codigo = r.Codigo;
        e.Nombre = r.Nombre;
        e.Descripcion = r.Descripcion;
    }
}
