using TareasV2.Dominio.Entidades;

namespace TareasV2.Dominio.Abstracciones;

/// <remarks>Convención: el usuarioId va siempre primero, para no confundirlo con el tareaId (ambos son int).</remarks>
public interface IRepositorioTareas
{
    /// <summary>Inserta la tarea y la devuelve con su Id asignado.</summary>
    Task<Tarea> CrearAsync(Tarea tarea, CancellationToken ct = default);

    /// <summary>Devuelve solo las tareas del usuario indicado, ordenadas por Id.</summary>
    Task<IReadOnlyList<Tarea>> ListarPorUsuarioAsync(int usuarioId, CancellationToken ct = default);

    /// <summary>
    /// Marca la tarea como completada solo si pertenece al usuario.
    /// Devuelve null si no existe o es de otro usuario (la Api responde 404 en ambos casos).
    /// </summary>
    Task<Tarea?> CompletarAsync(int usuarioId, int tareaId, CancellationToken ct = default);
}
