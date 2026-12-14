using System.ComponentModel.DataAnnotations;

namespace VmtFabricApi.Dtos;

/// <summary>Datos que el cliente (Angular) puede enviar para crear o actualizar <c>tecnologia</c>.</summary>
public class TecnologiaRequest
{
    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(80)]
    public string? Categoria { get; set; }

    public bool Activa { get; set; } = true;
}
