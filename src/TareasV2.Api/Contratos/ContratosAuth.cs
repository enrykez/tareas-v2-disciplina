using System.Text.Json.Serialization;

namespace TareasV2.Api.Contratos;

// Los nombres JSON se fijan con JsonPropertyName para que el contrato no dependa de la política de nombres del serializador.

public sealed record SolicitudRegistro(
    [property: JsonPropertyName("username")] string? NombreUsuario,
    [property: JsonPropertyName("password")] string? Contrasena);

public sealed record RespuestaRegistro(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("username")] string NombreUsuario);

public sealed record SolicitudLogin(
    [property: JsonPropertyName("username")] string? NombreUsuario,
    [property: JsonPropertyName("password")] string? Contrasena);

public sealed record RespuestaLogin(
    [property: JsonPropertyName("token")] string Token);
