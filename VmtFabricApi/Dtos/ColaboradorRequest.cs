using System.ComponentModel.DataAnnotations;

namespace VmtFabricApi.Dtos;

/// <summary>Datos que el cliente (Angular) puede enviar para crear o actualizar <c>colaborador</c>.</summary>
public class ColaboradorRequest
{
    [Required]
    [StringLength(32)]
    public string CodigoEmpleado { get; set; } = string.Empty;

    [StringLength(20)]
    [AllowedValues("CEDULA", "PASAPORTE", "RUC")]
    public string TipoIdentificacion { get; set; } = "CEDULA";

    [Required]
    [StringLength(30)]
    public string NumeroIdentificacion { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Nombres { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Apellidos { get; set; } = string.Empty;

    [Required]
    [StringLength(180)]
    [EmailAddress]
    public string CorreoCorporativo { get; set; } = string.Empty;

    [StringLength(180)]
    [EmailAddress]
    public string? CorreoPersonal { get; set; }

    [StringLength(30)]
    public string? Telefono { get; set; }

    [StringLength(20)]
    [AllowedValues("ACTIVO", "ASIGNADO", "EN_BANCA", "DESVINCULADO")]
    public string Estado { get; set; } = "EN_BANCA";

    public DateOnly? FechaIngreso { get; set; }

    public DateOnly? FechaDesvinculacion { get; set; }

    [Range(1, int.MaxValue)]
    public int? LiderDirectoId { get; set; }

    [StringLength(1000)]
    public string? Observaciones { get; set; }
}
