using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace VmtFabricApi.Models;

[Table("plan_carrera_hito")]
public class PlanCarreraHito
{
    [Key]
    public int PlanCarreraHitoId { get; set; }
    public int PlanCarreraId { get; set; }
    public string TipoHito { get; set; } = string.Empty;
    public string Titulo { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public DateOnly? FechaObjetivo { get; set; }
    public DateOnly? FechaCompletado { get; set; }
    [Precision(5, 2)]
    public decimal PorcentajeAvance { get; set; }
    public string Estado { get; set; } = string.Empty;
    public short Orden { get; set; }
    public DateTime CreadoEn { get; set; }
    public DateTime ActualizadoEn { get; set; }
}
