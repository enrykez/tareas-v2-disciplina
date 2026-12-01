using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TareasV2.Dominio.Abstracciones;
using TareasV2.Dominio.Tests.Fakes;
using TareasV2.Infraestructura.Persistencia;

namespace TareasV2.Api.Tests.Soporte;

/// <summary>
/// Levanta la Api en memoria con repositorios falsos. El hasher y el generador de tokens son los reales,
/// para que la validación del JWT se pruebe de punta a punta.
/// </summary>
public sealed class FabricaApi(string? llaveJwt = FabricaApi.LlavePrueba) : WebApplicationFactory<Program>
{
    // Llave solo para pruebas; no es un secreto real.
    public const string LlavePrueba = "llave-de-pruebas-de-contrato-http-con-mas-de-32-bytes";
    public const string Emisor = "TareasV2";
    public const string Audiencia = "TareasV2";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Un entorno distinto de Development evita que se carguen los user-secrets reales del desarrollador.
        builder.UseEnvironment("Pruebas");

        if (llaveJwt is not null)
        {
            builder.UseSetting("Jwt:Llave", llaveJwt);
        }

        // Cadena inválida a propósito: si algo intentara usar MySQL, fallaría en vez de tocar la base real.
        builder.UseSetting("ConnectionStrings:TareasV2", "Server=127.0.0.1;Port=1;Database=no_usar;User ID=no_usar");

        builder.ConfigureTestServices(servicios =>
        {
            servicios.RemoveAll<IRepositorioUsuarios>();
            servicios.AddSingleton<IRepositorioUsuarios>(new RepositorioUsuariosEnMemoria());

            servicios.RemoveAll<IRepositorioTareas>();
            servicios.AddSingleton<IRepositorioTareas>(new RepositorioTareasEnMemoria());

            servicios.RemoveAll<IInicializadorEsquema>();
            servicios.AddSingleton<IInicializadorEsquema, InicializadorEsquemaNulo>();
        });
    }

    private sealed class InicializadorEsquemaNulo : IInicializadorEsquema
    {
        public Task InicializarAsync(CancellationToken ct = default) => Task.CompletedTask;
    }
}
