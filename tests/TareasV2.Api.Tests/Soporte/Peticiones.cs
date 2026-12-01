using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;

namespace TareasV2.Api.Tests.Soporte;

/// <summary>Sesión de un usuario de prueba: su Id (del registro) y su token (del login).</summary>
public sealed record SesionPrueba(int Id, string Token);

/// <summary>Atajos para llamar a las rutas del contrato tal como lo haría un cliente externo.</summary>
public static class Peticiones
{
    public const string RutaRegistro = "/api/auth/register";
    public const string RutaLogin = "/api/auth/login";
    public const string RutaTareas = "/api/tasks";
    public static string RutaCompletar(object id) => $"/api/tasks/{id}/complete";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    /// <summary>Cuerpo JSON escrito a mano, para probar campos ausentes o JSON mal formado.</summary>
    public static StringContent JsonCrudo(string json) => new(json, Encoding.UTF8, "application/json");

    public static Task<HttpResponseMessage> RegistrarAsync(this HttpClient cliente, string? username, string? password) =>
        cliente.PostAsJsonAsync(RutaRegistro, new { username, password }, Ct);

    public static Task<HttpResponseMessage> LoginAsync(this HttpClient cliente, string? username, string? password) =>
        cliente.PostAsJsonAsync(RutaLogin, new { username, password }, Ct);

    /// <summary>
    /// Envía una petición con el valor exacto del header Authorization (null = sin header).
    /// Se arma por petición para no compartir headers entre usuarios de la misma prueba.
    /// </summary>
    public static Task<HttpResponseMessage> EnviarAsync(
        this HttpClient cliente, HttpMethod metodo, string ruta, string? authorization, HttpContent? cuerpo = null)
    {
        var peticion = new HttpRequestMessage(metodo, ruta) { Content = cuerpo };
        if (authorization is not null)
        {
            peticion.Headers.TryAddWithoutValidation("Authorization", authorization);
        }
        return cliente.SendAsync(peticion, Ct);
    }

    public static Task<HttpResponseMessage> CrearTareaAsync(this HttpClient cliente, string token, string? title, string? description) =>
        cliente.EnviarAsync(HttpMethod.Post, RutaTareas, Bearer(token), JsonContent.Create(new { title, description }));

    public static Task<HttpResponseMessage> ListarTareasAsync(this HttpClient cliente, string token) =>
        cliente.EnviarAsync(HttpMethod.Get, RutaTareas, Bearer(token));

    public static Task<HttpResponseMessage> CompletarTareaAsync(this HttpClient cliente, string token, object id) =>
        cliente.EnviarAsync(HttpMethod.Patch, RutaCompletar(id), Bearer(token));

    public static string Bearer(string token) => new AuthenticationHeaderValue("Bearer", token).ToString();

    /// <summary>Registra e inicia sesión; falla la prueba con el detalle si alguno de los dos pasos no responde lo esperado.</summary>
    public static async Task<SesionPrueba> RegistrarYEntrarAsync(this HttpClient cliente, string username, string password = "12345678")
    {
        var registro = await cliente.RegistrarAsync(username, password);
        await Afirmaciones.EstadoAsync(HttpStatusCode.Created, registro);
        var id = (await Afirmaciones.LeerJsonAsync(registro)).GetProperty("id").GetInt32();

        var login = await cliente.LoginAsync(username, password);
        await Afirmaciones.EstadoAsync(HttpStatusCode.OK, login);
        var token = (await Afirmaciones.LeerJsonAsync(login)).GetProperty("token").GetString()!;

        return new SesionPrueba(id, token);
    }

    /// <summary>Crea una tarea y devuelve su Id; falla la prueba si no responde 201.</summary>
    public static async Task<int> CrearTareaYObtenerIdAsync(this HttpClient cliente, string token, string title)
    {
        var respuesta = await cliente.CrearTareaAsync(token, title, null);
        await Afirmaciones.EstadoAsync(HttpStatusCode.Created, respuesta);
        return (await Afirmaciones.LeerJsonAsync(respuesta)).GetProperty("id").GetInt32();
    }
}
