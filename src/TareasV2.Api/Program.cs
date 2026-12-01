using TareasV2.Api.Configuracion;
using TareasV2.Api.Endpoints;
using TareasV2.Infraestructura.Persistencia;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AgregarDominio()
    .AgregarPersistenciaMySql()
    .AgregarAutenticacionJwt();
// Un cuerpo ausente o mal formado lanza BadHttpRequestException, que ManejoErrores convierte en 400 { "error" }.
builder.Services.Configure<RouteHandlerOptions>(opciones => opciones.ThrowOnBadRequest = true);

var app = builder.Build();

app.UseExceptionHandler(ManejoErrores.Configurar);
app.UseAuthentication();
app.UseAuthorization();

app.MapearAuth();
app.MapearTareas();

// Crea las tablas si no existen antes de aceptar peticiones.
await app.Services.GetRequiredService<IInicializadorEsquema>().InicializarAsync();

await app.RunAsync();

/// <summary>Visible para WebApplicationFactory en las pruebas del contrato HTTP.</summary>
public partial class Program;
