namespace VmtFabricApi.Models;

/// <summary>Entidad con borrado lógico (columna <c>eliminado_en</c>).</summary>
public interface IEliminable
{
    DateTime? EliminadoEn { get; set; }
}
