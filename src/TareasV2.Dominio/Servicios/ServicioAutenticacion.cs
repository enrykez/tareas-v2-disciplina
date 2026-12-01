using TareasV2.Dominio.Abstracciones;
using TareasV2.Dominio.Entidades;
using TareasV2.Dominio.Reglas;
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
    public async Task<Resultado<Usuario>> RegistrarAsync(string? nombreUsuario, string? contrasena, CancellationToken ct = default)
    {
        var error = ReglasValidacion.ValidarNombreUsuario(nombreUsuario) ?? ReglasValidacion.ValidarContrasena(contrasena);
        if (error is not null)
        {
            return Resultado<Usuario>.DatosInvalidos(error);
        }

        var usuario = await usuarios.CrearAsync(nombreUsuario!, hasher.Hashear(contrasena!), ct);

        return usuario is null
            ? Resultado<Usuario>.Conflicto("El username ya está registrado.")
            : Resultado<Usuario>.Exito(usuario);
    }

    /// <summary>
    /// Devuelve un token si las credenciales son correctas, o null en cualquier otro caso (401).
    /// No distingue entre usuario inexistente y contraseña incorrecta.
    /// </summary>
    public async Task<string?> IniciarSesionAsync(string? nombreUsuario, string? contrasena, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(nombreUsuario) || string.IsNullOrEmpty(contrasena))
        {
            return null;
        }

        var usuario = await usuarios.ObtenerPorNombreAsync(nombreUsuario, ct);
        if (usuario is null || !hasher.Verificar(usuario.HashContrasena, contrasena))
        {
            return null;
        }

        return tokens.Generar(usuario);
    }
}
