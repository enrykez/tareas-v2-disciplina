using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using TareasV2.Dominio.Abstracciones;
using TareasV2.Dominio.Servicios;
using TareasV2.Infraestructura.Persistencia;
using TareasV2.Infraestructura.Seguridad;

namespace TareasV2.Api.Configuracion;

/// <summary>
/// Raíz de composición. La configuración (cadena de conexión y llave JWT) se lee de forma diferida,
/// al resolver cada servicio, y no al registrar; así las pruebas pueden sustituirla.
/// </summary>
public static class RegistroServicios
{
    public const string NombreCadenaConexion = "TareasV2";

    public static IServiceCollection AgregarTareasV2(this IServiceCollection servicios)
    {
        servicios.AddSingleton(TimeProvider.System);

        // Persistencia: se registra por interfaz para que las pruebas puedan reemplazarla.
        servicios.AddSingleton<IRepositorioUsuarios>(sp => new RepositorioUsuariosMySql(CadenaConexion(sp)));
        servicios.AddSingleton<IRepositorioTareas>(sp => new RepositorioTareasMySql(CadenaConexion(sp)));
        servicios.AddSingleton<IInicializadorEsquema>(sp => new InicializadorEsquemaMySql(CadenaConexion(sp)));

        // Seguridad.
        servicios.AddSingleton<IHasherContrasenas, HasherContrasenasIdentity>();
        servicios.AddSingleton<IGeneradorTokens, GeneradorTokensJwt>();

        // Dominio.
        servicios.AddScoped<ServicioAutenticacion>();
        servicios.AddScoped<ServicioTareas>();

        return servicios;
    }

    public static IServiceCollection AgregarAutenticacionJwt(this IServiceCollection servicios)
    {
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
                    IssuerSigningKey = GeneradorTokensJwt.CrearLlave(jwt),
                    // Solo HS256: evita aceptar tokens con otro algoritmo (confusión de algoritmos).
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                };
            });

        servicios.AddAuthorization();
        return servicios;
    }

    private static string CadenaConexion(IServiceProvider sp) =>
        sp.GetRequiredService<IConfiguration>().GetConnectionString(NombreCadenaConexion)
        ?? throw new InvalidOperationException(
            $"Falta la cadena de conexión ConnectionStrings:{NombreCadenaConexion}. Configúrala con dotnet user-secrets.");
}
