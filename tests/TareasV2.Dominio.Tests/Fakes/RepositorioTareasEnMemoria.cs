using TareasV2.Dominio.Abstracciones;
using TareasV2.Dominio.Entidades;

namespace TareasV2.Dominio.Tests.Fakes;

internal sealed class RepositorioTareasEnMemoria : IRepositorioTareas
{
    private readonly List<Tarea> _tareas = [];

    public IReadOnlyList<Tarea> Guardadas => _tareas;

    public Task<Tarea> CrearAsync(Tarea tarea, CancellationToken ct = default)
    {
        tarea.Id = _tareas.Count + 1;
        _tareas.Add(tarea);
        return Task.FromResult(tarea);
    }

    public Task<IReadOnlyList<Tarea>> ListarPorUsuarioAsync(int usuarioId, CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Tarea>>(_tareas.Where(t => t.UsuarioId == usuarioId).OrderBy(t => t.Id).ToList());

    public Task<Tarea?> CompletarAsync(int usuarioId, int tareaId, CancellationToken ct = default)
    {
        var tarea = _tareas.FirstOrDefault(t => t.Id == tareaId && t.UsuarioId == usuarioId);
        if (tarea is not null)
        {
            tarea.Completada = true;
        }
        return Task.FromResult(tarea);
    }
}
