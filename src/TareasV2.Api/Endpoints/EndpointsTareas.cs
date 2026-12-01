using System.Globalization;
using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;
using TareasV2.Api.Contratos;
using TareasV2.Dominio.Servicios;

namespace TareasV2.Api.Endpoints;

/// <summary>
/// Rutas de tareas. Todas exigen token: la autorización corre antes que el endpoint,
/// así que sin token válido la respuesta es 401 aunque el cuerpo sea inválido.
/// </summary>
public static class EndpointsTareas
{
    public static IEndpointRouteBuilder MapearTareas(this IEndpointRouteBuilder rutas)
    {
        var grupo = rutas.MapGroup("/api/tasks").RequireAuthorization();

        // 201 tarea / 400 / 401
        grupo.MapPost("", async (SolicitudCrearTarea solicitud, ClaimsPrincipal usuario, ServicioTareas servicio, CancellationToken ct) =>
        {
            if (UsuarioId(usuario) is not { } usuarioId) return Results.Unauthorized();

            var resultado = await servicio.CrearAsync(usuarioId, solicitud.Titulo, solicitud.Descripcion, ct);
            return resultado.EsExito ? Respuestas.Creado(Respuestas.ATarea(resultado.Valor!)) : Respuestas.Fallo(resultado);
        });

        // 200 lista del usuario / 401
        grupo.MapGet("", async (ClaimsPrincipal usuario, ServicioTareas servicio, CancellationToken ct) =>
        {
            if (UsuarioId(usuario) is not { } usuarioId) return Results.Unauthorized();

            var tareas = await servicio.ListarAsync(usuarioId, ct);
            return Results.Ok(tareas.Select(Respuestas.ATarea));
        });

        // 200 tarea completada / 404 si no existe o es de otro usuario / 401.
        // La restricción :int hace que un id no numérico no encuentre ruta (404).
        grupo.MapPatch("/{id:int}/complete", async (int id, ClaimsPrincipal usuario, ServicioTareas servicio, CancellationToken ct) =>
        {
            if (UsuarioId(usuario) is not { } usuarioId) return Results.Unauthorized();

            var tarea = await servicio.CompletarAsync(usuarioId, id, ct);
            return tarea is null
                ? Respuestas.Error(StatusCodes.Status404NotFound, "La tarea no existe.")
                : Results.Ok(Respuestas.ATarea(tarea));
        });

        return rutas;
    }

    /// <summary>Id del usuario autenticado, tomado del claim "sub" del token.</summary>
    private static int? UsuarioId(ClaimsPrincipal usuario) =>
        int.TryParse(usuario.FindFirstValue(JwtRegisteredClaimNames.Sub), NumberStyles.None, CultureInfo.InvariantCulture, out var id)
            ? id
            : null;
}
