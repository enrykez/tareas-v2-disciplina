using System.Net;
using TareasV2.Api.Tests.Soporte;
using static TareasV2.Api.Tests.Soporte.Afirmaciones;

namespace TareasV2.Api.Tests;

/// <summary>POST /api/auth/login → 200 { token } / 401.</summary>
public class LoginTests : PruebaContrato
{
    [Fact]
    public async Task CredencialesCorrectas_Responde200SoloConToken()
    {
        await EstadoAsync(HttpStatusCode.Created, await Cliente.RegistrarAsync("emanuel", "12345678"));

        var respuesta = await Cliente.LoginAsync("emanuel", "12345678");

        await EstadoAsync(HttpStatusCode.OK, respuesta);
        var json = await LeerJsonAsync(respuesta);
        TieneExactamenteLosCampos(json, "token");
        Assert.False(string.IsNullOrWhiteSpace(json.GetProperty("token").GetString()));
    }

    [Fact]
    public async Task TokenDelLogin_SirveParaLasRutasDeTareas()
    {
        var sesion = await Cliente.RegistrarYEntrarAsync("emanuel");

        var respuesta = await Cliente.ListarTareasAsync(sesion.Token);

        await EstadoAsync(HttpStatusCode.OK, respuesta);
    }

    [Fact]
    public async Task ContrasenaIncorrecta_Responde401()
    {
        await EstadoAsync(HttpStatusCode.Created, await Cliente.RegistrarAsync("emanuel", "12345678"));

        var respuesta = await Cliente.LoginAsync("emanuel", "incorrecta");

        await EstadoAsync(HttpStatusCode.Unauthorized, respuesta);
    }

    [Fact]
    public async Task UsuarioInexistente_Responde401()
    {
        var respuesta = await Cliente.LoginAsync("nadie", "12345678");

        await EstadoAsync(HttpStatusCode.Unauthorized, respuesta);
    }

    [Theory]
    [InlineData(null, "12345678")]
    [InlineData("emanuel", null)]
    [InlineData("", "")]
    public async Task DatosVaciosONulos_Responde401(string? username, string? password)
    {
        // El contrato solo define 200 y 401 para el login: credenciales ausentes son credenciales incorrectas.
        await EstadoAsync(HttpStatusCode.Created, await Cliente.RegistrarAsync("emanuel", "12345678"));

        var respuesta = await Cliente.LoginAsync(username, password);

        await EstadoAsync(HttpStatusCode.Unauthorized, respuesta);
    }
}
