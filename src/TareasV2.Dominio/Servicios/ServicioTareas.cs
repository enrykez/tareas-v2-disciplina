using TareasV2.Dominio.Abstracciones;
using TareasV2.Dominio.Entidades;
using TareasV2.Dominio.Reglas;
using TareasV2.Dominio.Resultados;

namespace TareasV2.Dominio.Servicios;

/// <summary>
/// Operaciones sobre tareas. El reloj se inyecta como TimeProvider para fijar la fecha en las pruebas.
/// </summary>
public sealed class ServicioTareas(IRepositorioTareas tareas, TimeProvider reloj)
{
    /// <summary>Crea una tarea no completada con fecha UTC actual. Devuelve DatosInvalidos si el título no es válido.</summary>
    public async Task<Resultado<Tarea>> CrearAsync(int usuarioId, string? titulo, string? descripcion, CancellationToken ct = default)
    {
        var error = ReglasValidacion.ValidarTitulo(titulo);
        if (error is not null)
        {
            return Resultado<Tarea>.DatosInvalidos(error);
        }

        var tarea = new Tarea
        {
            UsuarioId = usuarioId,
            Titulo = titulo!,
            Descripcion = descripcion,
            Completada = false,
            CreadaEn = AMilisegundos(reloj.GetUtcNow().UtcDateTime),
        };

        return Resultado<Tarea>.Exito(await tareas.CrearAsync(tarea, ct));
    }

    public Task<IReadOnlyList<Tarea>> ListarAsync(int usuarioId, CancellationToken ct = default) =>
        tareas.ListarPorUsuarioAsync(usuarioId, ct);

    /// <summary>
    /// Marca como completada una tarea del usuario. Devuelve null si no existe o es de otro usuario.
    /// Completar una tarea ya completada no es error: se devuelve igual.
    /// </summary>
    public Task<Tarea?> CompletarAsync(int usuarioId, int tareaId, CancellationToken ct = default) =>
        tareas.CompletarAsync(tareaId, usuarioId, ct);

    /// <summary>
    /// Trunca a milisegundos, la precisión con la que se guarda en MySQL (DATETIME(3)),
    /// para que createdAt sea idéntico al crear y al listar.
    /// </summary>
    private static DateTime AMilisegundos(DateTime fecha) =>
        fecha.AddTicks(-(fecha.Ticks % TimeSpan.TicksPerMillisecond));
}
