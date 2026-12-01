using System.Text.Json.Serialization;

namespace TareasV2.Api.Contratos;

public sealed record SolicitudCrearTarea(
    [property: JsonPropertyName("title")] string? Titulo,
    [property: JsonPropertyName("description")] string? Descripcion);

/// <summary>Tarea según el contrato. CreadaEn se serializa en ISO 8601 UTC con sufijo "Z".</summary>
public sealed record RespuestaTarea(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("title")] string Titulo,
    [property: JsonPropertyName("description")] string? Descripcion,
    [property: JsonPropertyName("completed")] bool Completada,
    [property: JsonPropertyName("createdAt")] DateTime CreadaEn);

/// <summary>Cuerpo de los errores 400, 404 y 409 (acordado: { "error": "mensaje" }).</summary>
public sealed record RespuestaError(
    [property: JsonPropertyName("error")] string Error);
