using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace VmtFabricApi.Models;

[Table("evaluacion")]
public class Evaluacion : IEliminable
{
    [Key]
    public int EvaluacionId { get; set; }
    public string CodigoEvaluacion { get; set; } = string.Empty;
    public int ColaboradorId { get; set; }
    public int? EvaluadorUsuarioId { get; set; }
    public string NombreEvaluador { get; set; } = string.Empty;
    public string NombrePrueba { get; set; } = string.Empty;
    public DateOnly FechaEvaluacion { get; set; }
    public short DuracionMinutos { get; set; }
    [Precision(5, 2)]
    public decimal Calificacion { get; set; }
    public string? Observaciones { get; set; }
    public DateTime CreadoEn { get; set; }
    public DateTime ActualizadoEn { get; set; }
    public DateTime? EliminadoEn { get; set; }
}
