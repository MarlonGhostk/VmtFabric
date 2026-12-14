using System.ComponentModel.DataAnnotations;

namespace VmtFabricApi.Dtos;

/// <summary>Datos que el cliente (Angular) puede enviar para crear o actualizar <c>evaluacion_tema</c>.</summary>
public class EvaluacionTemaRequest
{
    [Range(1, int.MaxValue)]
    public int EvaluacionId { get; set; }

    [Required]
    [StringLength(150)]
    public string Tema { get; set; } = string.Empty;

    [Required]
    [Range(0, 32767)]
    public short? RespuestasCorrectas { get; set; }

    [Required]
    [Range(1, 32767)]
    public short? TotalPreguntas { get; set; }

    [StringLength(500)]
    public string? Comentario { get; set; }

    public short Orden { get; set; } = 1;
}
