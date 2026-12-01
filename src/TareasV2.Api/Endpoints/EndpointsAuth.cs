using TareasV2.Api.Contratos;
using TareasV2.Dominio.Servicios;

namespace TareasV2.Api.Endpoints;

public static class EndpointsAuth
{
    public static IEndpointRouteBuilder MapearAuth(this IEndpointRouteBuilder rutas)
    {
        var grupo = rutas.MapGroup("/api/auth");

        // 201 { id, username } / 400 / 409
        grupo.MapPost("/register", async (SolicitudRegistro solicitud, ServicioAutenticacion servicio, CancellationToken ct) =>
        {
            var resultado = await servicio.RegistrarAsync(solicitud.NombreUsuario, solicitud.Contrasena, ct);
            return resultado.EsExito
                ? Respuestas.Creado(new RespuestaRegistro(resultado.Valor!.Id, resultado.Valor.NombreUsuario))
                : Respuestas.Fallo(resultado);
        });

        // 200 { token } / 401
        grupo.MapPost("/login", async (SolicitudLogin solicitud, ServicioAutenticacion servicio, CancellationToken ct) =>
        {
            var token = await servicio.IniciarSesionAsync(solicitud.NombreUsuario, solicitud.Contrasena, ct);
            return token is null ? Results.Unauthorized() : Results.Ok(new RespuestaLogin(token));
        });

        return rutas;
    }
}
