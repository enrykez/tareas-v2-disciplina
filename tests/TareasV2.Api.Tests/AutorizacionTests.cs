using System.Net;
using System.Net.Http.Json;
using TareasV2.Api.Tests.Soporte;
using static TareasV2.Api.Tests.Soporte.Afirmaciones;

namespace TareasV2.Api.Tests;

/// <summary>
/// Las tres rutas de tareas responden 401 ante cualquier Authorization que no sea un token válido de esta Api.
/// Se prueba cada ruta contra cada forma de token inválido.
/// </summary>
public class AutorizacionTests : PruebaContrato
{
    public static MatrixTheoryData<string, TipoTokenInvalido> Casos { get; } = new(
        ["POST /api/tasks", "GET /api/tasks", "PATCH /api/tasks/{id}/complete"],
        Enum.GetValues<TipoTokenInvalido>());

    [Theory]
    [MemberData(nameof(Casos))]
    public async Task TokenAusenteOInvalido_Responde401(string ruta, TipoTokenInvalido tipo)
    {
        // Sesión y tarea reales, para que el 401 se deba solo al token y no a que falte el recurso.
        var sesion = await Cliente.RegistrarYEntrarAsync("emanuel");
        var idTarea = await Cliente.CrearTareaYObtenerIdAsync(sesion.Token, "Existente");
        var authorization = TokensInvalidos.Authorization(tipo, sesion);

        var respuesta = ruta switch
        {
            "POST /api/tasks" => await Cliente.EnviarAsync(HttpMethod.Post, Peticiones.RutaTareas, authorization,
                JsonContent.Create(new { title = "Con token inválido", description = (string?)null })),
            "GET /api/tasks" => await Cliente.EnviarAsync(HttpMethod.Get, Peticiones.RutaTareas, authorization),
            "PATCH /api/tasks/{id}/complete" => await Cliente.EnviarAsync(HttpMethod.Patch,
                Peticiones.RutaCompletar(idTarea), authorization),
            _ => throw new ArgumentOutOfRangeException(nameof(ruta)),
        };

        await EstadoAsync(HttpStatusCode.Unauthorized, respuesta);
    }
}
