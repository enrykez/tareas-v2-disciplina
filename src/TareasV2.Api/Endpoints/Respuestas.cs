using TareasV2.Api.Contratos;
using TareasV2.Dominio.Entidades;
using TareasV2.Dominio.Resultados;

namespace TareasV2.Api.Endpoints;

/// <summary>Traducción de resultados y entidades del dominio a respuestas HTTP del contrato.</summary>
internal static class Respuestas
{
    public static IResult Creado<T>(T cuerpo) => Results.Json(cuerpo, statusCode: StatusCodes.Status201Created);

    public static IResult Error(int codigo, string mensaje) => Results.Json(new RespuestaError(mensaje), statusCode: codigo);

    /// <summary>DatosInvalidos → 400, Conflicto → 409.</summary>
    public static IResult Fallo<T>(Resultado<T> resultado) => resultado.Error switch
    {
        TipoError.DatosInvalidos => Error(StatusCodes.Status400BadRequest, resultado.Mensaje!),
        TipoError.Conflicto => Error(StatusCodes.Status409Conflict, resultado.Mensaje!),
        _ => throw new InvalidOperationException($"El resultado no es un fallo: {resultado.Error}."),
    };

    public static RespuestaTarea ATarea(Tarea tarea) =>
        new(tarea.Id, tarea.Titulo, tarea.Descripcion, tarea.Completada, tarea.CreadaEn);
}
