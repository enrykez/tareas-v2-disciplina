using TareasV2.Dominio.Abstracciones;
using TareasV2.Dominio.Entidades;

namespace TareasV2.Infraestructura.Persistencia;

public sealed class RepositorioTareasMySql(string cadenaConexion) : IRepositorioTareas
{
    public Task<Tarea> CrearAsync(Tarea tarea, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<IReadOnlyList<Tarea>> ListarPorUsuarioAsync(int usuarioId, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<Tarea?> CompletarAsync(int tareaId, int usuarioId, CancellationToken ct = default) =>
        throw new NotImplementedException();
}
