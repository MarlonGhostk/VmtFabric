using Microsoft.AspNetCore.Mvc;
using VmtFabricApi.Data;
using VmtFabricApi.Dtos;
using VmtFabricApi.Models;

namespace VmtFabricApi.Controllers;

[Route("api/tecnologia")]
public class TecnologiaController(VmtFabricDbContext db) : CrudController<Tecnologia, TecnologiaRequest>(db)
{
    protected override void Aplicar(TecnologiaRequest r, Tecnologia e)
    {
        e.Nombre = r.Nombre;
        e.Categoria = r.Categoria;
        e.Activa = r.Activa;
    }
}
