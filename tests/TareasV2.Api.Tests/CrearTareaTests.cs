using System.Net;
using System.Text.Json;
using TareasV2.Api.Tests.Soporte;
using static TareasV2.Api.Tests.Soporte.Afirmaciones;

namespace TareasV2.Api.Tests;

/// <summary>POST /api/tasks → 201 { id, title, description, completed: false, createdAt } / 400 / 401.</summary>
public class CrearTareaTests : PruebaContrato
{
    [Fact]
    public async Task DatosValidos_Responde201ConLaTareaNoCompletada()
    {
        var sesion = await Cliente.RegistrarYEntrarAsync("emanuel");
        var antes = DateTime.UtcNow.AddSeconds(-5);

        var respuesta = await Cliente.CrearTareaAsync(sesion.Token, "Comprar leche", "Deslactosada");

        await EstadoAsync(HttpStatusCode.Created, respuesta);
        var tarea = await LeerJsonAsync(respuesta);
        EsTarea(tarea);
        Assert.True(tarea.GetProperty("id").GetInt32() > 0);
        Assert.Equal("Comprar leche", tarea.GetProperty("title").GetString());
        Assert.Equal("Deslactosada", tarea.GetProperty("description").GetString());
        Assert.Equal(JsonValueKind.False, tarea.GetProperty("completed").ValueKind);
        var creadaEn = tarea.GetProperty("createdAt").GetDateTime();
        Assert.InRange(creadaEn, antes, DateTime.UtcNow.AddSeconds(5));
    }

    [Fact]
    public async Task SinDescription_Responde201ConDescriptionNull()
    {
        var sesion = await Cliente.RegistrarYEntrarAsync("emanuel");

        var respuesta = await Cliente.EnviarAsync(HttpMethod.Post, Peticiones.RutaTareas, Peticiones.Bearer(sesion.Token),
            Peticiones.JsonCrudo("""{ "title": "Solo título" }"""));

        await EstadoAsync(HttpStatusCode.Created, respuesta);
        var tarea = await LeerJsonAsync(respuesta);
        EsTarea(tarea);
        Assert.Equal(JsonValueKind.Null, tarea.GetProperty("description").ValueKind);
    }

    [Fact]
    public async Task TitleDe200Caracteres_Responde201()
    {
        var sesion = await Cliente.RegistrarYEntrarAsync("emanuel");

        var respuesta = await Cliente.CrearTareaAsync(sesion.Token, new string('t', 200), null);

        await EstadoAsync(HttpStatusCode.Created, respuesta);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task TitleVacio_Responde400ConError(string? title)
    {
        var sesion = await Cliente.RegistrarYEntrarAsync("emanuel");

        var respuesta = await Cliente.CrearTareaAsync(sesion.Token, title, "algo");

        await EsErrorConMensajeAsync(HttpStatusCode.BadRequest, respuesta);
    }

    [Fact]
    public async Task TitleDe201Caracteres_Responde400ConError()
    {
        var sesion = await Cliente.RegistrarYEntrarAsync("emanuel");

        var respuesta = await Cliente.CrearTareaAsync(sesion.Token, new string('t', 201), null);

        await EsErrorConMensajeAsync(HttpStatusCode.BadRequest, respuesta);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("""{ "title": """)]   // JSON mal formado
    public async Task CuerpoSinTitleOMalFormado_Responde400ConError(string cuerpo)
    {
        var sesion = await Cliente.RegistrarYEntrarAsync("emanuel");

        var respuesta = await Cliente.EnviarAsync(HttpMethod.Post, Peticiones.RutaTareas, Peticiones.Bearer(sesion.Token),
            Peticiones.JsonCrudo(cuerpo));

        await EsErrorConMensajeAsync(HttpStatusCode.BadRequest, respuesta);
    }

    [Fact]
    public async Task SinToken_Responde401AunqueElTitleSeaInvalido()
    {
        // La autenticación se evalúa antes que la validación: sin token, 401 y no 400.
        var respuesta = await Cliente.EnviarAsync(HttpMethod.Post, Peticiones.RutaTareas, authorization: null,
            Peticiones.JsonCrudo("""{ "title": "" }"""));

        await EstadoAsync(HttpStatusCode.Unauthorized, respuesta);
    }

    [Fact]
    public async Task SinToken_Responde401YNoCreaLaTarea()
    {
        var sesion = await Cliente.RegistrarYEntrarAsync("emanuel");

        var respuesta = await Cliente.EnviarAsync(HttpMethod.Post, Peticiones.RutaTareas, authorization: null,
            Peticiones.JsonCrudo("""{ "title": "No debe existir" }"""));

        await EstadoAsync(HttpStatusCode.Unauthorized, respuesta);
        var lista = await LeerJsonAsync(await Cliente.ListarTareasAsync(sesion.Token));
        Assert.Equal(0, lista.GetArrayLength());
    }
}
