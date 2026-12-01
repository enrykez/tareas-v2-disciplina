using TareasV2.Dominio.Entidades;

namespace TareasV2.Dominio.Abstracciones;

public interface IRepositorioUsuarios
{
    /// <summary>
    /// Inserta el usuario y lo devuelve con su Id. Devuelve null si el nombre ya existe.
    /// La unicidad la decide el índice único de la base, para no tener carrera entre consultar e insertar.
    /// </summary>
    Task<Usuario?> CrearAsync(string nombreUsuario, string hashContrasena, CancellationToken ct = default);

    Task<Usuario?> ObtenerPorNombreAsync(string nombreUsuario, CancellationToken ct = default);
}
