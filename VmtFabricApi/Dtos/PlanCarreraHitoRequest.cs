using System.ComponentModel.DataAnnotations;

namespace VmtFabricApi.Dtos;

/// <summary>Datos que el cliente (Angular) puede enviar para crear o actualizar <c>plan_carrera_hito</c>.</summary>
public class PlanCarreraHitoRequest
{
    [Range(1, int.MaxValue)]
    public int PlanCarreraId { get; set; }

    [Required]
    [StringLength(30)]
    [AllowedValues("OBJETIVO", "CURSO", "CERTIFICACION", "PROMOCION", "OTRO")]
    public string TipoHito { get; set; } = string.Empty;

    [Required]
    [StringLength(180)]
    public string Titulo { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Descripcion { get; set; }

    public DateOnly? FechaObjetivo { get; set; }

    public DateOnly? FechaCompletado { get; set; }

    [Range(0.0, 100.0)]
    public decimal PorcentajeAvance { get; set; } = 0;

    [StringLength(20)]
    [AllowedValues("PENDIENTE", "EN_PROGRESO", "COMPLETADO", "CANCELADO")]
    public string Estado { get; set; } = "PENDIENTE";

    public short Orden { get; set; } = 1;
}
