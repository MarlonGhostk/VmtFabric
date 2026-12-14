using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace VmtFabricApi.Models;

[Table("documento_colaborador")]
public class DocumentoColaborador : IEliminable
{
    [Key]
    public int DocumentoColaboradorId { get; set; }
    public int ColaboradorId { get; set; }
    public int? CargadoPorUsuarioId { get; set; }
    public string TipoDocumento { get; set; } = string.Empty;
    public string NombreArchivo { get; set; } = string.Empty;
    public string RutaAlmacenamiento { get; set; } = string.Empty;
    public string? TipoContenido { get; set; }
    public long? TamanoBytes { get; set; }
    public string? HuellaSha256 { get; set; }
    public DateTime CreadoEn { get; set; }
    public DateTime ActualizadoEn { get; set; }
    public DateTime? EliminadoEn { get; set; }
}
