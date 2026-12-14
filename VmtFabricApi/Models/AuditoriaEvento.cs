using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace VmtFabricApi.Models;

[Table("auditoria_evento")]
public class AuditoriaEvento
{
    [Key]
    public long AuditoriaEventoId { get; set; }
    public int? UsuarioId { get; set; }
    public string Entidad { get; set; } = string.Empty;
    public long? EntidadId { get; set; }
    public string Accion { get; set; } = string.Empty;
    public string? DatosAnterioresJson { get; set; }
    public string? DatosNuevosJson { get; set; }
    public string? Motivo { get; set; }
    public DateTime CreadoEn { get; set; }
}
