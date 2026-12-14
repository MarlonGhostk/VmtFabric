using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace VmtFabricApi.Models;

[Table("tecnologia")]
public class Tecnologia : IEliminable
{
    [Key]
    public int TecnologiaId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Categoria { get; set; }
    public bool Activa { get; set; }
    public DateTime CreadoEn { get; set; }
    public DateTime ActualizadoEn { get; set; }
    public DateTime? EliminadoEn { get; set; }
}
