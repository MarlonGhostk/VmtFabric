using System.ComponentModel.DataAnnotations;

namespace VmtFabricApi.Dtos;

/// <summary>Datos que el cliente (Angular) puede enviar para crear o actualizar <c>asignacion</c>.</summary>
public class AsignacionRequest
{
    [Range(1, int.MaxValue)]
    public int ColaboradorId { get; set; }

    [Range(1, int.MaxValue)]
    public int ClienteId { get; set; }

    [Range(1, int.MaxValue)]
    public int CargoId { get; set; }

    [Range(1, int.MaxValue)]
    public int? LiderAsignacionId { get; set; }

    [Range(1, int.MaxValue)]
    public int? AsignadoPorUsuarioId { get; set; }

    [Required]
    [StringLength(30)]
    [AllowedValues("Junior", "Semi Senior", "Senior", "Lead")]
    public string NivelSeniority { get; set; } = string.Empty;

    [Range(0.0, 1e12)]
    public decimal? TarifaMensualAsignada { get; set; }

    [StringLength(20)]
    [AllowedValues("PLANIFICADA", "ACTIVA", "FINALIZADA", "CANCELADA")]
    public string Estado { get; set; } = "ACTIVA";

    [Required]
    public DateOnly? FechaIngreso { get; set; }

    public DateOnly? FechaSalida { get; set; }

    public DateOnly? FechaFinContrato { get; set; }

    public string? FuncionesInicio { get; set; }

    public string? FuncionesActuales { get; set; }

    [Range(0.0, 100.0)]
    public decimal? Calificacion { get; set; }
}
