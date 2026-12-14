using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace VmtFabricApi.Models;

[Table("plan_carrera")]
public class PlanCarrera : IEliminable
{
    [Key]
    public int PlanCarreraId { get; set; }
    public int ColaboradorId { get; set; }
    public int? CargoObjetivoId { get; set; }
    public int? MentorId { get; set; }
    public string ModoAvance { get; set; } = string.Empty;
    [Precision(5, 2)]
    public decimal PorcentajeAvance { get; set; }
    public string ProximoObjetivo { get; set; } = string.Empty;
    public string? UrlPlanHabilidades { get; set; }
    public DateOnly FechaAsignacion { get; set; }
    public DateOnly? FechaObjetivo { get; set; }
    public string Estado { get; set; } = string.Empty;
    public DateTime CreadoEn { get; set; }
    public DateTime ActualizadoEn { get; set; }
    public DateTime? EliminadoEn { get; set; }
}
