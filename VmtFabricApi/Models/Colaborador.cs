using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace VmtFabricApi.Models;

[Table("colaborador")]
public class Colaborador : IEliminable
{
    [Key]
    public int ColaboradorId { get; set; }
    public string CodigoEmpleado { get; set; } = string.Empty;
    public string TipoIdentificacion { get; set; } = string.Empty;
    public string NumeroIdentificacion { get; set; } = string.Empty;
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string CorreoCorporativo { get; set; } = string.Empty;
    public string? CorreoPersonal { get; set; }
    public string? Telefono { get; set; }
    public string Estado { get; set; } = string.Empty;
    public DateOnly? FechaIngreso { get; set; }
    public DateOnly? FechaDesvinculacion { get; set; }
    public int? LiderDirectoId { get; set; }
    public string? Observaciones { get; set; }
    public DateTime CreadoEn { get; set; }
    public DateTime ActualizadoEn { get; set; }
    public DateTime? EliminadoEn { get; set; }
}
