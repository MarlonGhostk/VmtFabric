using System.ComponentModel.DataAnnotations;

namespace VmtFabricApi.Dtos;

/// <summary>Datos que el cliente (Angular) puede enviar para crear o actualizar <c>permiso</c>.</summary>
public class PermisoRequest
{
    [Required]
    [StringLength(80)]
    public string Codigo { get; set; } = string.Empty;

    [Required]
    [StringLength(120)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [StringLength(60)]
    public string Modulo { get; set; } = string.Empty;
}
