using System.Globalization;
using System.Net;
using System.Text.Json;

namespace TareasV2.Api.Tests.Soporte;

/// <summary>Comprobaciones de forma del contrato: códigos, tipo de contenido y nombres exactos de campos.</summary>
public static class Afirmaciones
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    /// <summary>Compara el código HTTP e incluye el cuerpo en el mensaje para diagnosticar el fallo.</summary>
    public static async Task EstadoAsync(HttpStatusCode esperado, HttpResponseMessage respuesta)
    {
        if (respuesta.StatusCode != esperado)
        {
            var cuerpo = await respuesta.Content.ReadAsStringAsync(Ct);
            Assert.Fail($"{respuesta.RequestMessage?.Method} {respuesta.RequestMessage?.RequestUri?.PathAndQuery}: " +
                        $"se esperaba {(int)esperado} y llegó {(int)respuesta.StatusCode}. Cuerpo: «{cuerpo}»");
        }
    }

    /// <summary>Verifica que la respuesta sea application/json y devuelve su raíz.</summary>
    public static async Task<JsonElement> LeerJsonAsync(HttpResponseMessage respuesta)
    {
        Assert.Equal("application/json", respuesta.Content.Headers.ContentType?.MediaType);
        using var documento = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync(Ct));
        return documento.RootElement.Clone();
    }

    /// <summary>El objeto tiene exactamente estos campos, con mayúsculas y minúsculas exactas, ni más ni menos.</summary>
    public static void TieneExactamenteLosCampos(JsonElement objeto, params string[] campos)
    {
        Assert.Equal(JsonValueKind.Object, objeto.ValueKind);
        Assert.Equal(
            campos.Order(StringComparer.Ordinal),
            objeto.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
    }

    /// <summary>Errores 400/404/409 con cuerpo { "error": "mensaje" } (punto 1 acordado).</summary>
    public static async Task EsErrorConMensajeAsync(HttpStatusCode esperado, HttpResponseMessage respuesta)
    {
        await EstadoAsync(esperado, respuesta);
        var json = await LeerJsonAsync(respuesta);
        TieneExactamenteLosCampos(json, "error");
        Assert.Equal(JsonValueKind.String, json.GetProperty("error").ValueKind);
        Assert.False(string.IsNullOrWhiteSpace(json.GetProperty("error").GetString()));
    }

    /// <summary>Forma completa de una tarea según el contrato.</summary>
    public static void EsTarea(JsonElement tarea)
    {
        TieneExactamenteLosCampos(tarea, "id", "title", "description", "completed", "createdAt");
        Assert.Equal(JsonValueKind.Number, tarea.GetProperty("id").ValueKind);
        Assert.Equal(JsonValueKind.String, tarea.GetProperty("title").ValueKind);
        Assert.Contains(tarea.GetProperty("description").ValueKind, new[] { JsonValueKind.String, JsonValueKind.Null });
        Assert.Contains(tarea.GetProperty("completed").ValueKind, new[] { JsonValueKind.True, JsonValueKind.False });
        EsFechaIsoUtc(tarea.GetProperty("createdAt"));
    }

    /// <summary>createdAt en ISO 8601 UTC con sufijo "Z" (punto 4 acordado).</summary>
    public static void EsFechaIsoUtc(JsonElement valor)
    {
        Assert.Equal(JsonValueKind.String, valor.ValueKind);
        var texto = valor.GetString()!;
        Assert.EndsWith("Z", texto);
        Assert.True(
            DateTime.TryParse(texto, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var fecha),
            $"createdAt no es una fecha ISO 8601: «{texto}»");
        Assert.Equal(DateTimeKind.Utc, fecha.Kind);
    }
}
