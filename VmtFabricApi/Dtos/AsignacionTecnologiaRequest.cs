using System.ComponentModel.DataAnnotations;

namespace VmtFabricApi.Dtos;

/// <summary>Datos que el cliente (Angular) puede enviar para crear o actualizar <c>asignacion_tecnologia</c>.</summary>
public class AsignacionTecnologiaRequest
{
    [Range(1, int.MaxValue)]
    public int AsignacionId { get; set; }

    [Range(1, int.MaxValue)]
    public int TecnologiaId { get; set; }

    public short Orden { get; set; } = 1;
}
