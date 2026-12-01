using Microsoft.AspNetCore.Diagnostics;
using TareasV2.Api.Contratos;

namespace TareasV2.Api.Configuracion;

/// <summary>
/// Convierte excepciones en respuestas JSON { "error": "..." }. Con ThrowOnBadRequest activado,
/// un cuerpo ausente o mal formado llega aquí como BadHttpRequestException y sale como 400.
/// </summary>
public static class ManejoErrores
{
    public static void Configurar(IApplicationBuilder app) => app.Run(async contexto =>
    {
        var error = contexto.Features.Get<IExceptionHandlerFeature>()?.Error;

        // No se expone el detalle interno de la excepción al cliente.
        var (codigo, mensaje) = error is BadHttpRequestException peticionInvalida
            ? (peticionInvalida.StatusCode, "El cuerpo de la petición no es un JSON válido para esta ruta.")
            : (StatusCodes.Status500InternalServerError, "Error interno del servidor.");

        contexto.Response.StatusCode = codigo;
        await contexto.Response.WriteAsJsonAsync(new RespuestaError(mensaje));
    });
}
