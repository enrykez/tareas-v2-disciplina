using System.Net;
using TareasV2.Api.Tests.Soporte;
using static TareasV2.Api.Tests.Soporte.Afirmaciones;

namespace TareasV2.Api.Tests;

/// <summary>POST /api/auth/register → 201 { id, username } / 400 / 409.</summary>
public class RegistroTests : PruebaContrato
{
    [Fact]
    public async Task DatosValidos_Responde201ConIdYUsername()
    {
        var respuesta = await Cliente.RegistrarAsync("emanuel", "12345678");

        await EstadoAsync(HttpStatusCode.Created, respuesta);
        var json = await LeerJsonAsync(respuesta);
        TieneExactamenteLosCampos(json, "id", "username");
        Assert.True(json.GetProperty("id").GetInt32() > 0);
        Assert.Equal("emanuel", json.GetProperty("username").GetString());
    }

    [Fact]
    public async Task UsernameEnLosLimites3Y30_Responde201()
    {
        await EstadoAsync(HttpStatusCode.Created, await Cliente.RegistrarAsync("abc", "12345678"));
        await EstadoAsync(HttpStatusCode.Created, await Cliente.RegistrarAsync(new string('u', 30), "12345678"));
    }

    [Theory]
    [InlineData("ab", "12345678")]          // username de 2
    [InlineData("", "12345678")]
    [InlineData(null, "12345678")]
    [InlineData("emanuel", "1234567")]      // password de 7
    [InlineData("emanuel", "")]
    [InlineData("emanuel", null)]
    public async Task DatosInvalidos_Responde400ConError(string? username, string? password)
    {
        var respuesta = await Cliente.RegistrarAsync(username, password);

        await EsErrorConMensajeAsync(HttpStatusCode.BadRequest, respuesta);
    }

    [Fact]
    public async Task UsernameDe31Caracteres_Responde400ConError()
    {
        var respuesta = await Cliente.RegistrarAsync(new string('u', 31), "12345678");

        await EsErrorConMensajeAsync(HttpStatusCode.BadRequest, respuesta);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("""{ "username": "emanuel" }""")]
    [InlineData("""{ "username": "emanuel", "password": """)]  // JSON mal formado
    public async Task CuerpoIncompletoOMalFormado_Responde400ConError(string cuerpo)
    {
        var respuesta = await Cliente.PostAsync(Peticiones.RutaRegistro, Peticiones.JsonCrudo(cuerpo),
            TestContext.Current.CancellationToken);

        await EsErrorConMensajeAsync(HttpStatusCode.BadRequest, respuesta);
    }

    [Fact]
    public async Task UsuarioRepetido_Responde409ConError()
    {
        await EstadoAsync(HttpStatusCode.Created, await Cliente.RegistrarAsync("emanuel", "12345678"));

        var respuesta = await Cliente.RegistrarAsync("emanuel", "otraClave99");

        await EsErrorConMensajeAsync(HttpStatusCode.Conflict, respuesta);
    }

    [Fact]
    public async Task UsuarioRepetidoConOtrasMayusculas_Responde409ConError()
    {
        // Punto 2 acordado: con la collation por defecto de MySQL, "Emanuel" y "emanuel" son el mismo usuario.
        await EstadoAsync(HttpStatusCode.Created, await Cliente.RegistrarAsync("emanuel", "12345678"));

        var respuesta = await Cliente.RegistrarAsync("Emanuel", "12345678");

        await EsErrorConMensajeAsync(HttpStatusCode.Conflict, respuesta);
    }
}
