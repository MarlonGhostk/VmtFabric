using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace VmtFabricApi.Models;

[Table("asignacion")]
public class Asignacion : IEliminable
{
    [Key]
    public int AsignacionId { get; set; }
    public int ColaboradorId { get; set; }
    public int ClienteId { get; set; }
    public int CargoId { get; set; }
    public int? LiderAsignacionId { get; set; }
    public int? AsignadoPorUsuarioId { get; set; }
    public string NivelSeniority { get; set; } = string.Empty;
    [Precision(14, 2)]
    public decimal? TarifaMensualAsignada { get; set; }
    public string Estado { get; set; } = string.Empty;
    public DateOnly FechaIngreso { get; set; }
    public DateOnly? FechaSalida { get; set; }
    public DateOnly? FechaFinContrato { get; set; }
    public string? FuncionesInicio { get; set; }
    public string? FuncionesActuales { get; set; }
    [Precision(5, 2)]
    public decimal? Calificacion { get; set; }
    public DateTime CreadoEn { get; set; }
    public DateTime ActualizadoEn { get; set; }
    public DateTime? EliminadoEn { get; set; }
}
