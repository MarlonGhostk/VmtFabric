using Microsoft.AspNetCore.Mvc;
using VmtFabricApi.Data;
using VmtFabricApi.Dtos;
using VmtFabricApi.Models;

namespace VmtFabricApi.Controllers;

[Route("api/cargo")]
public class CargoController(VmtFabricDbContext db) : CrudController<Cargo, CargoRequest>(db)
{
    protected override void Aplicar(CargoRequest r, Cargo e)
    {
        e.Codigo = r.Codigo;
        e.Nombre = r.Nombre;
        e.Descripcion = r.Descripcion;
        e.Activo = r.Activo;
    }
}
