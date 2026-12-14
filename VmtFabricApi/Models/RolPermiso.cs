using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace VmtFabricApi.Models;

[Table("rol_permiso")]
[PrimaryKey(nameof(RolId), nameof(PermisoId))]
public class RolPermiso
{
    public int RolId { get; set; }
    public int PermisoId { get; set; }
    public DateTime CreadoEn { get; set; }
}
