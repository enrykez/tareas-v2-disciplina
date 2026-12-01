using TareasV2.Dominio.Abstracciones;
using TareasV2.Dominio.Entidades;

namespace TareasV2.Infraestructura.Persistencia;

public sealed class RepositorioUsuariosMySql(string cadenaConexion) : IRepositorioUsuarios
{
    public Task<Usuario?> CrearAsync(string nombreUsuario, string hashContrasena, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<Usuario?> ObtenerPorNombreAsync(string nombreUsuario, CancellationToken ct = default) =>
        throw new NotImplementedException();
}
