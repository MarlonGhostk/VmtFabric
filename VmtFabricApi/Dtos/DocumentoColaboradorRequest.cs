using System.ComponentModel.DataAnnotations;

namespace VmtFabricApi.Dtos;

/// <summary>Datos que el cliente (Angular) puede enviar para crear o actualizar <c>documento_colaborador</c>.</summary>
public class DocumentoColaboradorRequest
{
    [Range(1, int.MaxValue)]
    public int ColaboradorId { get; set; }

    [Range(1, int.MaxValue)]
    public int? CargadoPorUsuarioId { get; set; }

    [Required]
    [StringLength(30)]
    [AllowedValues("CV", "CEDULA", "CONTRATO", "CERTIFICADO", "OTRO")]
    public string TipoDocumento { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string NombreArchivo { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    public string RutaAlmacenamiento { get; set; } = string.Empty;

    [StringLength(100)]
    public string? TipoContenido { get; set; }

    [Range(0, 9.2e18)]
    public long? TamanoBytes { get; set; }

    [StringLength(64, MinimumLength = 64)]
    [RegularExpression("^[0-9A-Fa-f]{64}$")]
    public string? HuellaSha256 { get; set; }
}
