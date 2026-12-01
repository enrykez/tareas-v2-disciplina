using TareasV2.Dominio.Abstracciones;
using TareasV2.Dominio.Entidades;
using TareasV2.Dominio.Resultados;

namespace TareasV2.Dominio.Servicios;

public sealed class ServicioAutenticacion(
    IRepositorioUsuarios usuarios,
    IHasherContrasenas hasher,
    IGeneradorTokens tokens)
{
    /// <summary>
    /// Registra un usuario guardando solo el hash de su contraseña.
    /// Devuelve DatosInvalidos (400) o Conflicto si el nombre ya existe (409).
    /// </summary>
    public Task<Resultado<Usuario>> RegistrarAsync(string? nombreUsuario, string? contrasena, CancellationToken ct = default) =>
        throw new NotImplementedException();

    /// <summary>
    /// Devuelve un token si las credenciales son correctas, o null en cualquier otro caso (401).
    /// No distingue entre usuario inexistente y contraseña incorrecta.
    /// </summary>
    public Task<string?> IniciarSesionAsync(string? nombreUsuario, string? contrasena, CancellationToken ct = default) =>
        throw new NotImplementedException();
}
