using TareasV2.Dominio.Reglas;

namespace TareasV2.Dominio.Tests;

public class ReglasValidacionTests
{
    [Theory]
    [InlineData("abc")]                 // 3: mínimo
    [InlineData("usuario_valido")]
    [InlineData(" ab")]                 // 3 contando el espacio: no se recorta (punto 3)
    public void NombreUsuario_Valido_NoDevuelveError(string nombre) =>
        Assert.Null(ReglasValidacion.ValidarNombreUsuario(nombre));

    [Fact]
    public void NombreUsuario_De30Caracteres_EsValido() =>
        Assert.Null(ReglasValidacion.ValidarNombreUsuario(new string('a', 30)));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("ab")]                  // 2: uno menos del mínimo
    public void NombreUsuario_Invalido_DevuelveError(string? nombre) =>
        Assert.NotNull(ReglasValidacion.ValidarNombreUsuario(nombre));

    [Fact]
    public void NombreUsuario_De31Caracteres_EsInvalido() =>
        Assert.NotNull(ReglasValidacion.ValidarNombreUsuario(new string('a', 31)));

    [Theory]
    [InlineData("12345678")]            // 8: mínimo
    [InlineData("una contraseña bastante larga")]
    public void Contrasena_Valida_NoDevuelveError(string contrasena) =>
        Assert.Null(ReglasValidacion.ValidarContrasena(contrasena));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("1234567")]             // 7: uno menos del mínimo
    public void Contrasena_Invalida_DevuelveError(string? contrasena) =>
        Assert.NotNull(ReglasValidacion.ValidarContrasena(contrasena));

    [Theory]
    [InlineData("a")]
    [InlineData("Comprar leche")]
    public void Titulo_Valido_NoDevuelveError(string titulo) =>
        Assert.Null(ReglasValidacion.ValidarTitulo(titulo));

    [Fact]
    public void Titulo_De200Caracteres_EsValido() =>
        Assert.Null(ReglasValidacion.ValidarTitulo(new string('t', 200)));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]                 // solo espacios cuenta como vacío (punto 3)
    public void Titulo_Vacio_DevuelveError(string? titulo) =>
        Assert.NotNull(ReglasValidacion.ValidarTitulo(titulo));

    [Fact]
    public void Titulo_De201Caracteres_EsInvalido() =>
        Assert.NotNull(ReglasValidacion.ValidarTitulo(new string('t', 201)));
}
