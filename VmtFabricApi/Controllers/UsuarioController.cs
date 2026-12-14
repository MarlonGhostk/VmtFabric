using Microsoft.AspNetCore.Mvc;
using VmtFabricApi.Data;
using VmtFabricApi.Dtos;
using VmtFabricApi.Exceptions;
using VmtFabricApi.Models;
using VmtFabricApi.Services;

namespace VmtFabricApi.Controllers;

[Route("api/usuario")]
public class UsuarioController(VmtFabricDbContext db) : CrudController<Usuario, UsuarioRequest, UsuarioResponse>(db)
{
    protected override void AlCrear(UsuarioRequest r)
    {
        if (string.IsNullOrWhiteSpace(r.Clave))
            throw new ReglaNegocioException("La clave es obligatoria al crear un usuario.");
    }

    protected override void Aplicar(UsuarioRequest r, Usuario e)
    {
        e.RolId = r.RolId;
        e.ColaboradorId = r.ColaboradorId;
        e.NombreVisible = r.NombreVisible;
        e.Correo = r.Correo;
        e.Estado = r.Estado;
        if (!string.IsNullOrWhiteSpace(r.Clave)) e.ClaveHash = ClaveHasher.Hash(r.Clave);
    }

    protected override UsuarioResponse Mapear(Usuario e) => new(
        e.UsuarioId, e.RolId, e.ColaboradorId, e.NombreVisible, e.Correo, e.Estado,
        !string.IsNullOrEmpty(e.ClaveHash), e.UltimoAccesoEn, e.CreadoEn, e.ActualizadoEn);

    protected override IQueryable<Usuario> Filtrar(IQueryable<Usuario> q)
    {
        if (QueryInt("rolId") is { } rolId) q = q.Where(x => x.RolId == rolId);
        if (QueryTexto("estado") is { } estado) q = q.Where(x => x.Estado == estado);
        return q;
    }
}
