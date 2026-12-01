using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MySqlConnector;
using TareasV2.Dominio.Abstracciones;
using TareasV2.Dominio.Servicios;
using TareasV2.Infraestructura.Persistencia;
using TareasV2.Infraestructura.Seguridad;

namespace TareasV2.Api.Configuracion;

/// <summary>
/// Raíz de composición. La configuración (cadena de conexión y llave JWT) se lee de forma diferida,
/// al resolver cada servicio y no al registrarlo; así las pruebas pueden sustituirla.
/// </summary>
public static class RegistroServicios
{
    public const string NombreCadenaConexion = "TareasV2";

    public static IServiceCollection AgregarDominio(this IServiceCollection servicios)
    {
        servicios.AddSingleton(TimeProvider.System);
        servicios.AddScoped<ServicioAutenticacion>();
        servicios.AddScoped<ServicioTareas>();
        return servicios;
    }

    /// <summary>
    /// Un único MySqlDataSource (con su pool de conexiones) compartido por repositorios e inicializador.
    /// Todo se registra por interfaz para que las pruebas lo reemplacen sin tocar MySQL.
    /// </summary>
    public static IServiceCollection AgregarPersistenciaMySql(this IServiceCollection servicios)
    {
        servicios.AddSingleton(sp => new MySqlDataSource(CadenaConexion(sp.GetRequiredService<IConfiguration>())));
        servicios.AddSingleton<IRepositorioUsuarios, RepositorioUsuariosMySql>();
        servicios.AddSingleton<IRepositorioTareas, RepositorioTareasMySql>();
        servicios.AddSingleton<IInicializadorEsquema, InicializadorEsquemaMySql>();
        return servicios;
    }

    public static IServiceCollection AgregarAutenticacionJwt(this IServiceCollection servicios)
    {
        servicios.AddSingleton<IHasherContrasenas, HasherContrasenasIdentity>();
        servicios.AddSingleton<IGeneradorTokens, GeneradorTokensJwt>();

        // La llave no tiene valor por defecto; si falta o mide menos de 32 bytes la Api no arranca.
        servicios.AddSingleton<IValidateOptions<OpcionesJwt>, ValidadorOpcionesJwt>();
        servicios.AddOptions<OpcionesJwt>()
            .BindConfiguration(OpcionesJwt.Seccion)
            .ValidateOnStart();

        servicios.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        servicios.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<OpcionesJwt>>((bearer, opcionesJwt) =>
            {
                var jwt = opcionesJwt.Value;
                // Conserva "sub" tal cual en vez de traducirlo al tipo largo de claim de .NET.
                bearer.MapInboundClaims = false;
                bearer.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Emisor,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audiencia,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = jwt.CrearLlaveFirma(),
                    // Solo HS256: evita aceptar tokens con otro algoritmo (confusión de algoritmos).
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                };
            });

        servicios.AddAuthorization();
        return servicios;
    }

    private static string CadenaConexion(IConfiguration configuracion) =>
        configuracion.GetConnectionString(NombreCadenaConexion)
        ?? throw new InvalidOperationException(
            $"Falta la cadena de conexión ConnectionStrings:{NombreCadenaConexion}. Configúrala con dotnet user-secrets.");
}
