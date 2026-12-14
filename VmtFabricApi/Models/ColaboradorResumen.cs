using Microsoft.EntityFrameworkCore;

namespace VmtFabricApi.Models;

/// <summary>Fila de la vista <c>v_colaborador_resumen</c> (solo lectura).</summary>
public class ColaboradorResumen
{
    public int ColaboradorId { get; set; }
    public string CodigoEmpleado { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;
    public string TipoIdentificacion { get; set; } = string.Empty;
    public string NumeroIdentificacion { get; set; } = string.Empty;
    public string CorreoCorporativo { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public int? AsignacionActivaId { get; set; }
    public int? ClienteActualId { get; set; }
    public string? ClienteActual { get; set; }
    public int? CargoActualId { get; set; }
    public string? CargoActual { get; set; }
    public string? NivelActual { get; set; }
    public DateOnly? FechaInicioAsignacion { get; set; }
    public DateOnly? FechaFinContrato { get; set; }
    public int? DiasParaVencer { get; set; }
    public int? PlanCarreraActivoId { get; set; }
    public string? ModoAvancePlanCarrera { get; set; }
    [Precision(5, 2)]
    public decimal? AvancePlanCarrera { get; set; }
    public string? ProximoObjetivo { get; set; }
}
