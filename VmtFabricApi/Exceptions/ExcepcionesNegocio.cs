namespace VmtFabricApi.Exceptions;

/// <summary>El recurso pedido no existe (o fue eliminado lógicamente) → 404.</summary>
public class NoEncontradoException(string mensaje) : Exception(mensaje);

/// <summary>El estado actual impide la operación (duplicados, registros en uso) → 409.</summary>
public class ConflictoException(string mensaje) : Exception(mensaje);

/// <summary>Se incumple una regla de negocio → 400.</summary>
public class ReglaNegocioException(string mensaje) : Exception(mensaje);
