using System.ComponentModel.DataAnnotations;

namespace VmtFabricApi.Dtos;

public class UsuarioRequest
{
    [Range(1, int.MaxValue)]
    public int RolId { get; set; }

    [Range(1, int.MaxValue)]
    public int? ColaboradorId { get; set; }

    [Required, StringLength(120)]
    public string NombreVisible { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(180)]
    public string Correo { get; set; } = string.Empty;

    /// <summary>Obligatoria al crear. Al actualizar, si se omite se conserva la clave actual.</summary>
    [StringLength(100, MinimumLength = 8)]
    public string? Clave { get; set; }

    [AllowedValues("ACTIVO", "INACTIVO")]
    public string Estado { get; set; } = "ACTIVO";
}

/// <summary>Respuesta pública del usuario: nunca incluye el hash de la clave.</summary>
public record UsuarioResponse(
    int UsuarioId,
    int RolId,
    int? ColaboradorId,
    string NombreVisible,
    string Correo,
    string Estado,
    bool TieneClave,
    DateTime? UltimoAccesoEn,
    DateTime CreadoEn,
    DateTime ActualizadoEn);
