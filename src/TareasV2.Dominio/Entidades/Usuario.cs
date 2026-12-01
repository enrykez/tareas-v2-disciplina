namespace TareasV2.Dominio.Entidades;

/// <summary>
/// Usuario registrado. Solo se conserva el hash de la contraseña, nunca el texto en claro.
/// </summary>
public sealed class Usuario
{
    public int Id { get; init; }
    public required string NombreUsuario { get; init; }
    public required string HashContrasena { get; init; }
}
