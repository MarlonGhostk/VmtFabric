using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace VmtFabricApi.Models;

[Table("asignacion_tecnologia")]
[PrimaryKey(nameof(AsignacionId), nameof(TecnologiaId))]
public class AsignacionTecnologia
{
    public int AsignacionId { get; set; }
    public int TecnologiaId { get; set; }
    public short Orden { get; set; }
    public DateTime CreadoEn { get; set; }
}
