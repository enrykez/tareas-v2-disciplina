using TareasV2.Dominio.Abstracciones;
using TareasV2.Dominio.Entidades;

namespace TareasV2.Dominio.Tests.Fakes;

/// <summary>
/// Repositorio en memoria. Compara nombres sin distinguir mayúsculas para imitar la collation por defecto de MySQL.
/// </summary>
internal sealed class RepositorioUsuariosEnMemoria : IRepositorioUsuarios
{
    private readonly List<Usuario> _usuarios = [];

    public IReadOnlyList<Usuario> Guardados => _usuarios;

    public Task<Usuario?> CrearAsync(string nombreUsuario, string hashContrasena, CancellationToken ct = default)
    {
        if (_usuarios.Any(u => string.Equals(u.NombreUsuario, nombreUsuario, StringComparison.OrdinalIgnoreCase)))
        {
            return Task.FromResult<Usuario?>(null);
        }

        var usuario = new Usuario
        {
            Id = _usuarios.Count + 1,
            NombreUsuario = nombreUsuario,
            HashContrasena = hashContrasena,
        };
        _usuarios.Add(usuario);
        return Task.FromResult<Usuario?>(usuario);
    }

    public Task<Usuario?> ObtenerPorNombreAsync(string nombreUsuario, CancellationToken ct = default) =>
        Task.FromResult(_usuarios.FirstOrDefault(u =>
            string.Equals(u.NombreUsuario, nombreUsuario, StringComparison.OrdinalIgnoreCase)));
}
