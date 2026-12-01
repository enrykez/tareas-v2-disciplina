using System.Net;
using System.Text.Json;
using TareasV2.Api.Tests.Soporte;
using static TareasV2.Api.Tests.Soporte.Afirmaciones;

namespace TareasV2.Api.Tests;

/// <summary>PATCH /api/tasks/{id}/complete → 200 tarea con completed: true / 404 / 401.</summary>
public class CompletarTareaTests : PruebaContrato
{
    [Fact]
    public async Task TareaPropia_Responde200ConLaTareaCompletada()
    {
        var sesion = await Cliente.RegistrarYEntrarAsync("emanuel");
        var id = await Cliente.CrearTareaYObtenerIdAsync(sesion.Token, "Comprar leche");

        var respuesta = await Cliente.CompletarTareaAsync(sesion.Token, id);

        await EstadoAsync(HttpStatusCode.OK, respuesta);
        var tarea = await LeerJsonAsync(respuesta);
        EsTarea(tarea);
        Assert.Equal(id, tarea.GetProperty("id").GetInt32());
        Assert.Equal("Comprar leche", tarea.GetProperty("title").GetString());
        Assert.Equal(JsonValueKind.True, tarea.GetProperty("completed").ValueKind);
    }

    [Fact]
    public async Task TareaCompletada_SeVeCompletadaAlListar()
    {
        var sesion = await Cliente.RegistrarYEntrarAsync("emanuel");
        var id = await Cliente.CrearTareaYObtenerIdAsync(sesion.Token, "Comprar leche");

        await EstadoAsync(HttpStatusCode.OK, await Cliente.CompletarTareaAsync(sesion.Token, id));

        var lista = await LeerJsonAsync(await Cliente.ListarTareasAsync(sesion.Token));
        Assert.True(Assert.Single(lista.EnumerateArray()).GetProperty("completed").GetBoolean());
    }

    [Fact]
    public async Task TareaYaCompletada_Responde200()
    {
        // Punto 5 acordado: completar dos veces no es error.
        var sesion = await Cliente.RegistrarYEntrarAsync("emanuel");
        var id = await Cliente.CrearTareaYObtenerIdAsync(sesion.Token, "Comprar leche");
        await EstadoAsync(HttpStatusCode.OK, await Cliente.CompletarTareaAsync(sesion.Token, id));

        var respuesta = await Cliente.CompletarTareaAsync(sesion.Token, id);

        await EstadoAsync(HttpStatusCode.OK, respuesta);
        Assert.True((await LeerJsonAsync(respuesta)).GetProperty("completed").GetBoolean());
    }

    [Fact]
    public async Task TareaInexistente_Responde404ConError()
    {
        var sesion = await Cliente.RegistrarYEntrarAsync("emanuel");

        var respuesta = await Cliente.CompletarTareaAsync(sesion.Token, 999);

        await EsErrorConMensajeAsync(HttpStatusCode.NotFound, respuesta);
    }

    [Fact]
    public async Task IdNoNumerico_Responde404()
    {
        // Punto 6 acordado. Solo se exige el código: el 404 lo da el enrutamiento, antes de llegar al endpoint.
        var sesion = await Cliente.RegistrarYEntrarAsync("emanuel");

        var respuesta = await Cliente.CompletarTareaAsync(sesion.Token, "abc");

        await EstadoAsync(HttpStatusCode.NotFound, respuesta);
    }

    [Fact]
    public async Task SinToken_Responde401YNoCompletaLaTarea()
    {
        var sesion = await Cliente.RegistrarYEntrarAsync("emanuel");
        var id = await Cliente.CrearTareaYObtenerIdAsync(sesion.Token, "Comprar leche");

        var respuesta = await Cliente.EnviarAsync(HttpMethod.Patch, Peticiones.RutaCompletar(id), authorization: null);

        await EstadoAsync(HttpStatusCode.Unauthorized, respuesta);
        var lista = await LeerJsonAsync(await Cliente.ListarTareasAsync(sesion.Token));
        Assert.False(Assert.Single(lista.EnumerateArray()).GetProperty("completed").GetBoolean());
    }
}
