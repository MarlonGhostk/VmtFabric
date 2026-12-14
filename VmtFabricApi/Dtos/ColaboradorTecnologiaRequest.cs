using System.ComponentModel.DataAnnotations;

namespace VmtFabricApi.Dtos;

/// <summary>Datos que el cliente (Angular) puede enviar para crear o actualizar <c>colaborador_tecnologia</c>.</summary>
public class ColaboradorTecnologiaRequest
{
    [Range(1, int.MaxValue)]
    public int ColaboradorId { get; set; }

    [Range(1, int.MaxValue)]
    public int TecnologiaId { get; set; }

    [Required]
    [Range(1, 5)]
    public byte? Nivel { get; set; }

    public DateOnly? UltimaEvaluacion { get; set; }

    [StringLength(80)]
    public string? Fuente { get; set; }
}
