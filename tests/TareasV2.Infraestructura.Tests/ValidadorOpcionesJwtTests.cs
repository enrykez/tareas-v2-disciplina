using TareasV2.Infraestructura.Seguridad;

namespace TareasV2.Infraestructura.Tests;

public class ValidadorOpcionesJwtTests
{
    private readonly ValidadorOpcionesJwt _validador = new();

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void LlaveFaltante_FallaLaValidacion(string? llave)
    {
        var resultado = _validador.Validate(null, new OpcionesJwt { Llave = llave });

        Assert.True(resultado.Failed);
    }

    [Fact]
    public void LlaveDe31Bytes_FallaLaValidacion()
    {
        var resultado = _validador.Validate(null, new OpcionesJwt { Llave = new string('k', 31) });

        Assert.True(resultado.Failed);
    }

    [Fact]
    public void LlaveDe32Bytes_PasaLaValidacion()
    {
        var resultado = _validador.Validate(null, new OpcionesJwt { Llave = new string('k', 32) });

        Assert.True(resultado.Succeeded);
    }

    [Fact]
    public void LongitudSeCuentaEnBytesUtf8_NoEnCaracteres()
    {
        // 16 caracteres "ñ" ocupan 32 bytes en UTF-8: válida.
        var valida = _validador.Validate(null, new OpcionesJwt { Llave = new string('ñ', 16) });
        // 15 "ñ" (30 bytes) + "a" (1 byte) = 16 caracteres pero 31 bytes: inválida.
        var invalida = _validador.Validate(null, new OpcionesJwt { Llave = new string('ñ', 15) + "a" });

        Assert.True(valida.Succeeded);
        Assert.True(invalida.Failed);
    }
}
