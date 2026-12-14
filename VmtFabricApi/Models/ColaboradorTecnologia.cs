using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace VmtFabricApi.Models;

[Table("colaborador_tecnologia")]
[PrimaryKey(nameof(ColaboradorId), nameof(TecnologiaId))]
public class ColaboradorTecnologia
{
    public int ColaboradorId { get; set; }
    public int TecnologiaId { get; set; }
    public byte Nivel { get; set; }
    public DateOnly? UltimaEvaluacion { get; set; }
    public string? Fuente { get; set; }
    public DateTime ActualizadoEn { get; set; }
}
