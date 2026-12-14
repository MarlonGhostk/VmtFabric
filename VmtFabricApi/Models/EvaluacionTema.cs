using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace VmtFabricApi.Models;

[Table("evaluacion_tema")]
public class EvaluacionTema
{
    [Key]
    public int EvaluacionTemaId { get; set; }
    public int EvaluacionId { get; set; }
    public string Tema { get; set; } = string.Empty;
    public short RespuestasCorrectas { get; set; }
    public short TotalPreguntas { get; set; }
    public string? Comentario { get; set; }
    public short Orden { get; set; }
}
