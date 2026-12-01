using TareasV2.Infraestructura.Seguridad;

namespace TareasV2.Infraestructura.Tests;

public class HasherContrasenasIdentityTests
{
    private readonly HasherContrasenasIdentity _hasher = new();

    [Fact]
    public void Hashear_NoDevuelveLaContrasenaNiLaContiene()
    {
        var hash = _hasher.Hashear("12345678");

        Assert.False(string.IsNullOrWhiteSpace(hash));
        Assert.DoesNotContain("12345678", hash);
    }

    [Fact]
    public void Hashear_DosVeces_DaHashesDistintosPorLaSal()
    {
        Assert.NotEqual(_hasher.Hashear("12345678"), _hasher.Hashear("12345678"));
    }

    [Fact]
    public void Verificar_ContrasenaCorrecta_DevuelveTrue()
    {
        var hash = _hasher.Hashear("12345678");

        Assert.True(_hasher.Verificar(hash, "12345678"));
    }

    [Fact]
    public void Verificar_ContrasenaIncorrecta_DevuelveFalse()
    {
        var hash = _hasher.Hashear("12345678");

        Assert.False(_hasher.Verificar(hash, "87654321"));
    }
}
