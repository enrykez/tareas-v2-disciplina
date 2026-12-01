using TareasV2.Dominio.Abstracciones;
using TareasV2.Dominio.Entidades;

namespace TareasV2.Dominio.Tests.Fakes;

/// <summary>Hasher predecible: permite comprobar que se guarda el hash y no la contraseña.</summary>
internal sealed class HasherFalso : IHasherContrasenas
{
    public string Hashear(string contrasena) => "hash:" + contrasena;
    public bool Verificar(string hash, string contrasena) => hash == "hash:" + contrasena;
}

internal sealed class GeneradorTokensFalso : IGeneradorTokens
{
    public string Generar(Usuario usuario) => $"token-{usuario.Id}";
}

/// <summary>Reloj fijo para que la fecha de creación sea verificable.</summary>
internal sealed class RelojFijo(DateTimeOffset ahora) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => ahora;
}
