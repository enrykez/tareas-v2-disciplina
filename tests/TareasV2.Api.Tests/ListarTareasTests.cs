using System.Net;
using System.Text.Json;
using TareasV2.Api.Tests.Soporte;
using static TareasV2.Api.Tests.Soporte.Afirmaciones;

namespace TareasV2.Api.Tests;

/// <summary>GET /api/tasks → 200 lista de tareas del usuario autenticado / 401.</summary>
public class ListarTareasTests : PruebaContrato
{
    [Fact]
    public async Task UsuarioSinTareas_Responde200ConListaVacia()
    {
        var sesion = await Cliente.RegistrarYEntrarAsync("emanuel");

        var respuesta = await Cliente.ListarTareasAsync(sesion.Token);

        await EstadoAsync(HttpStatusCode.OK, respuesta);
        var lista = await LeerJsonAsync(respuesta);
        Assert.Equal(JsonValueKind.Array, lista.ValueKind);
        Assert.Equal(0, lista.GetArrayLength());
    }

    [Fact]
    public async Task ConTareas_Responde200ConCadaTareaEnLaFormaDelContrato()
    {
        var sesion = await Cliente.RegistrarYEntrarAsync("emanuel");
        await Cliente.CrearTareaYObtenerIdAsync(sesion.Token, "Primera");
        await Cliente.CrearTareaYObtenerIdAsync(sesion.Token, "Segunda");

        var respuesta = await Cliente.ListarTareasAsync(sesion.Token);

        await EstadoAsync(HttpStatusCode.OK, respuesta);
        var lista = await LeerJsonAsync(respuesta);
        Assert.Equal(JsonValueKind.Array, lista.ValueKind);
        Assert.All(lista.EnumerateArray(), EsTarea);
        Assert.Equal(["Primera", "Segunda"], lista.EnumerateArray().Select(t => t.GetProperty("title").GetString()));
    }

    [Fact]
    public async Task SinToken_Responde401()
    {
        var respuesta = await Cliente.EnviarAsync(HttpMethod.Get, Peticiones.RutaTareas, authorization: null);

        await EstadoAsync(HttpStatusCode.Unauthorized, respuesta);
    }
}
