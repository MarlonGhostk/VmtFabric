using System.ComponentModel.DataAnnotations;

namespace VmtFabricApi.Dtos;

/// <summary>Datos que el cliente (Angular) puede enviar para crear o actualizar <c>rol_permiso</c>.</summary>
public class RolPermisoRequest
{
    [Range(1, int.MaxValue)]
    public int RolId { get; set; }

    [Range(1, int.MaxValue)]
    public int PermisoId { get; set; }
}
