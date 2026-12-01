using TareasV2.Dominio.Abstracciones;
using TareasV2.Dominio.Entidades;
using TareasV2.Dominio.Resultados;

namespace TareasV2.Dominio.Servicios;

/// <summary>
/// Operaciones sobre tareas. El reloj se inyecta como TimeProvider para fijar la fecha en las pruebas.
/// </summary>
public sealed class ServicioTareas(IRepositorioTareas tareas, TimeProvider reloj)
{
    /// <summary>Crea una tarea no completada con fecha UTC actual. Devuelve DatosInvalidos si el título no es válido.</summary>
    public Task<Resultado<Tarea>> CrearAsync(int usuarioId, string? titulo, string? descripcion, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<IReadOnlyList<Tarea>> ListarAsync(int usuarioId, CancellationToken ct = default) =>
        throw new NotImplementedException();

    /// <summary>
    /// Marca como completada una tarea del usuario. Devuelve null si no existe o es de otro usuario.
    /// Completar una tarea ya completada no es error: se devuelve igual.
    /// </summary>
    public Task<Tarea?> CompletarAsync(int usuarioId, int tareaId, CancellationToken ct = default) =>
        throw new NotImplementedException();
}
