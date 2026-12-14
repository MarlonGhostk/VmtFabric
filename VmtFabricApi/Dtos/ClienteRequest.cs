using System.ComponentModel.DataAnnotations;

namespace VmtFabricApi.Dtos;

/// <summary>Datos que el cliente (Angular) puede enviar para crear o actualizar <c>cliente</c>.</summary>
public class ClienteRequest
{
    [StringLength(30)]
    public string? Codigo { get; set; }

    [Required]
    [StringLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Industria { get; set; }

    [StringLength(150)]
    public string? Responsable { get; set; }

    [Required]
    [StringLength(180)]
    [EmailAddress]
    public string Correo { get; set; } = string.Empty;

    [StringLength(30)]
    public string? Telefono { get; set; }

    public DateOnly? FechaInicioRelacion { get; set; }

    [Range(0.0, 1e12)]
    public decimal? TarifaMensual { get; set; }

    [StringLength(20)]
    [AllowedValues("ACTIVO", "INACTIVO")]
    public string Estado { get; set; } = "ACTIVO";

    [StringLength(1000)]
    public string? Notas { get; set; }
}
