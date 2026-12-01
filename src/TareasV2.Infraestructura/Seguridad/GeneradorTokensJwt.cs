using System.Globalization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using TareasV2.Dominio.Abstracciones;
using TareasV2.Dominio.Entidades;

namespace TareasV2.Infraestructura.Seguridad;

/// <summary>
/// Emite un JWT firmado con HMAC-SHA256 cuyo claim "sub" es el Id del usuario.
/// </summary>
public sealed class GeneradorTokensJwt(IOptions<OpcionesJwt> opciones, TimeProvider reloj) : IGeneradorTokens
{
    private readonly JsonWebTokenHandler _manejador = new();

    public string Generar(Usuario usuario)
    {
        var configuracion = opciones.Value;
        var ahora = reloj.GetUtcNow().UtcDateTime;

        return _manejador.CreateToken(new SecurityTokenDescriptor
        {
            Claims = new Dictionary<string, object>
            {
                [JwtRegisteredClaimNames.Sub] = usuario.Id.ToString(CultureInfo.InvariantCulture),
            },
            Issuer = configuracion.Emisor,
            Audience = configuracion.Audiencia,
            // Todas las fechas salen del mismo reloj; si no, el manejador usaría la hora del sistema para nbf/iat.
            IssuedAt = ahora,
            NotBefore = ahora,
            Expires = ahora.AddMinutes(configuracion.MinutosExpiracion),
            SigningCredentials = new SigningCredentials(configuracion.CrearLlaveFirma(), SecurityAlgorithms.HmacSha256),
        });
    }
}
