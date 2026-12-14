using System.ComponentModel.DataAnnotations;

namespace VmtFabricApi.Dtos;

/// <summary>Datos que el cliente (Angular) puede enviar para crear o actualizar <c>plan_carrera</c>.</summary>
public class PlanCarreraRequest
{
    [Range(1, int.MaxValue)]
    public int ColaboradorId { get; set; }

    [Range(1, int.MaxValue)]
    public int? CargoObjetivoId { get; set; }

    [Range(1, int.MaxValue)]
    public int? MentorId { get; set; }

    [StringLength(20)]
    [AllowedValues("MANUAL", "AUTOMATICO")]
    public string ModoAvance { get; set; } = "MANUAL";

    [Range(0.0, 100.0)]
    public decimal PorcentajeAvance { get; set; } = 0;

    [Required]
    [StringLength(250)]
    public string ProximoObjetivo { get; set; } = string.Empty;

    [StringLength(500)]
    public string? UrlPlanHabilidades { get; set; }

    public DateOnly? FechaAsignacion { get; set; }

    public DateOnly? FechaObjetivo { get; set; }

    [StringLength(20)]
    [AllowedValues("ACTIVO", "COMPLETADO", "ARCHIVADO")]
    public string Estado { get; set; } = "ACTIVO";
}
