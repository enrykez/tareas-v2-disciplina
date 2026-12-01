using TareasV2.Dominio.Abstracciones;

namespace TareasV2.Infraestructura.Seguridad;

/// <summary>
/// Adaptador sobre PasswordHasher de ASP.NET Core Identity (PBKDF2 con sal), para no implementar criptografía a mano.
/// </summary>
public sealed class HasherContrasenasIdentity : IHasherContrasenas
{
    public string Hashear(string contrasena) =>
        throw new NotImplementedException();

    public bool Verificar(string hash, string contrasena) =>
        throw new NotImplementedException();
}
