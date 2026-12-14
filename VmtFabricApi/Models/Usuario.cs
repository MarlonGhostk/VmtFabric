using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace VmtFabricApi.Models;

[Table("usuario")]
public class Usuario : IEliminable
{
    [Key]
    public int UsuarioId { get; set; }
    public int RolId { get; set; }
    public int? ColaboradorId { get; set; }
    public string NombreVisible { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string? ClaveHash { get; set; }
    public string Estado { get; set; } = string.Empty;
    public DateTime? UltimoAccesoEn { get; set; }
    public DateTime CreadoEn { get; set; }
    public DateTime ActualizadoEn { get; set; }
    public DateTime? EliminadoEn { get; set; }
}
