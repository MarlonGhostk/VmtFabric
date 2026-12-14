using System.ComponentModel.DataAnnotations;

namespace VmtFabricApi.Dtos;

/// <summary>Datos que el cliente (Angular) puede enviar para crear o actualizar <c>evaluacion</c>.</summary>
public class EvaluacionRequest
{
    [Required]
    [StringLength(30)]
    public string CodigoEvaluacion { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int ColaboradorId { get; set; }

    [Range(1, int.MaxValue)]
    public int? EvaluadorUsuarioId { get; set; }

    [Required]
    [StringLength(150)]
    public string NombreEvaluador { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string NombrePrueba { get; set; } = string.Empty;

    [Required]
    public DateOnly? FechaEvaluacion { get; set; }

    [Required]
    [Range(1, 32767)]
    public short? DuracionMinutos { get; set; }

    [Required]
    [Range(0.0, 100.0)]
    public decimal? Calificacion { get; set; }

    [StringLength(1000)]
    public string? Observaciones { get; set; }
}
