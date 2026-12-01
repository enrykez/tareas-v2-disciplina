using TareasV2.Dominio.Resultados;
using TareasV2.Dominio.Servicios;
using TareasV2.Dominio.Tests.Fakes;

namespace TareasV2.Dominio.Tests;

public class ServicioAutenticacionTests
{
    private readonly RepositorioUsuariosEnMemoria _usuarios = new();
    private readonly ServicioAutenticacion _servicio;

    public ServicioAutenticacionTests() =>
        _servicio = new ServicioAutenticacion(_usuarios, new HasherFalso(), new GeneradorTokensFalso());

    [Fact]
    public async Task Registrar_DatosValidos_DevuelveUsuarioConId()
    {
        var resultado = await _servicio.RegistrarAsync("emanuel", "12345678", TestContext.Current.CancellationToken);

        Assert.True(resultado.EsExito);
        Assert.NotNull(resultado.Valor);
        Assert.True(resultado.Valor.Id > 0);
        Assert.Equal("emanuel", resultado.Valor.NombreUsuario);
    }

    [Fact]
    public async Task Registrar_GuardaElHashYNoLaContrasenaEnClaro()
    {
        await _servicio.RegistrarAsync("emanuel", "12345678", TestContext.Current.CancellationToken);

        var guardado = Assert.Single(_usuarios.Guardados);
        Assert.NotEqual("12345678", guardado.HashContrasena);
        Assert.Equal("hash:12345678", guardado.HashContrasena);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("ab")]
    public async Task Registrar_NombreInvalido_DevuelveDatosInvalidosYNoGuarda(string? nombre)
    {
        var resultado = await _servicio.RegistrarAsync(nombre, "12345678", TestContext.Current.CancellationToken);

        Assert.Equal(TipoError.DatosInvalidos, resultado.Error);
        Assert.Empty(_usuarios.Guardados);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("1234567")]
    public async Task Registrar_ContrasenaInvalida_DevuelveDatosInvalidosYNoGuarda(string? contrasena)
    {
        var resultado = await _servicio.RegistrarAsync("emanuel", contrasena, TestContext.Current.CancellationToken);

        Assert.Equal(TipoError.DatosInvalidos, resultado.Error);
        Assert.Empty(_usuarios.Guardados);
    }

    [Fact]
    public async Task Registrar_UsuarioRepetido_DevuelveConflicto()
    {
        await _servicio.RegistrarAsync("emanuel", "12345678", TestContext.Current.CancellationToken);

        var resultado = await _servicio.RegistrarAsync("emanuel", "otraClave99", TestContext.Current.CancellationToken);

        Assert.Equal(TipoError.Conflicto, resultado.Error);
        Assert.Single(_usuarios.Guardados);
    }

    [Fact]
    public async Task IniciarSesion_CredencialesCorrectas_DevuelveToken()
    {
        await _servicio.RegistrarAsync("emanuel", "12345678", TestContext.Current.CancellationToken);

        var token = await _servicio.IniciarSesionAsync("emanuel", "12345678", TestContext.Current.CancellationToken);

        Assert.Equal("token-1", token);
    }

    [Fact]
    public async Task IniciarSesion_UsuarioInexistente_DevuelveNull()
    {
        var token = await _servicio.IniciarSesionAsync("nadie", "12345678", TestContext.Current.CancellationToken);

        Assert.Null(token);
    }

    [Fact]
    public async Task IniciarSesion_ContrasenaIncorrecta_DevuelveNull()
    {
        await _servicio.RegistrarAsync("emanuel", "12345678", TestContext.Current.CancellationToken);

        var token = await _servicio.IniciarSesionAsync("emanuel", "incorrecta", TestContext.Current.CancellationToken);

        Assert.Null(token);
    }

    [Theory]
    [InlineData(null, "12345678")]
    [InlineData("emanuel", null)]
    [InlineData("", "")]
    public async Task IniciarSesion_DatosNulosOVacios_DevuelveNullSinExcepcion(string? nombre, string? contrasena)
    {
        await _servicio.RegistrarAsync("emanuel", "12345678", TestContext.Current.CancellationToken);

        var token = await _servicio.IniciarSesionAsync(nombre, contrasena, TestContext.Current.CancellationToken);

        Assert.Null(token);
    }
}
