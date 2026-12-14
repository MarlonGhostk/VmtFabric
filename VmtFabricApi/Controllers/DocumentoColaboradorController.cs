using Microsoft.AspNetCore.Mvc;
using VmtFabricApi.Data;
using VmtFabricApi.Dtos;
using VmtFabricApi.Models;

namespace VmtFabricApi.Controllers;

[Route("api/documento_colaborador")]
public class DocumentoColaboradorController(VmtFabricDbContext db) : CrudController<DocumentoColaborador, DocumentoColaboradorRequest>(db)
{
    protected override void Aplicar(DocumentoColaboradorRequest r, DocumentoColaborador e)
    {
        e.ColaboradorId = r.ColaboradorId;
        e.CargadoPorUsuarioId = r.CargadoPorUsuarioId;
        e.TipoDocumento = r.TipoDocumento;
        e.NombreArchivo = r.NombreArchivo;
        e.RutaAlmacenamiento = r.RutaAlmacenamiento;
        e.TipoContenido = r.TipoContenido;
        e.TamanoBytes = r.TamanoBytes;
        e.HuellaSha256 = r.HuellaSha256;
    }

    protected override IQueryable<DocumentoColaborador> Filtrar(IQueryable<DocumentoColaborador> q)
    {
        if (QueryInt("colaboradorId") is { } colaboradorId) q = q.Where(x => x.ColaboradorId == colaboradorId);
        if (QueryTexto("tipoDocumento") is { } tipoDocumento) q = q.Where(x => x.TipoDocumento == tipoDocumento);
        return q;
    }
}
