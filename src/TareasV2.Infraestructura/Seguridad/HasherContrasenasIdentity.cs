using Microsoft.AspNetCore.Identity;
using TareasV2.Dominio.Abstracciones;

namespace TareasV2.Infraestructura.Seguridad;

/// <summary>
/// Adaptador sobre PasswordHasher de ASP.NET Core Identity (PBKDF2 con sal), para no implementar criptografía a mano.
/// </summary>
public sealed class HasherContrasenasIdentity : IHasherContrasenas
{
    // PasswordHasher no usa el usuario en su implementación por defecto; se pasa un objeto vacío.
    private static readonly object UsuarioNoUsado = new();
    private readonly PasswordHasher<object> _hasher = new();

    public string Hashear(string contrasena) =>
        _hasher.HashPassword(UsuarioNoUsado, contrasena);

    public bool Verificar(string hash, string contrasena) =>
        _hasher.VerifyHashedPassword(UsuarioNoUsado, hash, contrasena) != PasswordVerificationResult.Failed;
}
