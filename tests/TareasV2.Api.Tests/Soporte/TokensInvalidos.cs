using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace TareasV2.Api.Tests.Soporte;

/// <summary>Formas de mandar un Authorization que no debe ser aceptado.</summary>
public enum TipoTokenInvalido
{
    SinHeader,
    BearerSinToken,
    TokenSinEsquemaBearer,
    TextoBasura,
    FirmaAlterada,
    SubjectCambiadoSinRefirmar,
    FirmadoConOtraLlave,
    Expirado,
}

/// <summary>
/// Construye el header Authorization inválido a partir de una sesión válida, para que cada caso difiera
/// del token bueno en una sola cosa.
/// </summary>
public static class TokensInvalidos
{
    public static string? Authorization(TipoTokenInvalido tipo, SesionPrueba sesion) => tipo switch
    {
        TipoTokenInvalido.SinHeader => null,
        TipoTokenInvalido.BearerSinToken => "Bearer ",
        TipoTokenInvalido.TokenSinEsquemaBearer => sesion.Token,
        TipoTokenInvalido.TextoBasura => "Bearer esto.no.es-un-jwt",
        TipoTokenInvalido.FirmaAlterada => Peticiones.Bearer(AlterarFirma(sesion.Token)),
        TipoTokenInvalido.SubjectCambiadoSinRefirmar => Peticiones.Bearer(CambiarSubject(sesion.Token, sesion.Id + 1000)),
        TipoTokenInvalido.FirmadoConOtraLlave => Peticiones.Bearer(Firmar(
            sesion.Id, "otra-llave-distinta-a-la-de-la-api-de-mas-de-32-bytes", DateTime.UtcNow.AddMinutes(60))),
        TipoTokenInvalido.Expirado => Peticiones.Bearer(Firmar(
            sesion.Id, FabricaApi.LlavePrueba, DateTime.UtcNow.AddMinutes(-30))),
        _ => throw new ArgumentOutOfRangeException(nameof(tipo)),
    };

    /// <summary>
    /// Cambia el primer carácter de la firma. Se usa el primero y no el último porque el último
    /// puede llevar bits de relleno que no alteran los bytes decodificados.
    /// </summary>
    private static string AlterarFirma(string token)
    {
        var partes = token.Split('.');
        var firma = partes[2];
        partes[2] = (firma[0] == 'A' ? 'B' : 'A') + firma[1..];
        return string.Join('.', partes);
    }

    /// <summary>Reescribe el claim "sub" del payload conservando la firma original: simula suplantar a otro usuario.</summary>
    private static string CambiarSubject(string token, int nuevoSubject)
    {
        var partes = token.Split('.');
        var payload = Encoding.UTF8.GetString(Base64UrlEncoder.DecodeBytes(partes[1]));
        var original = new JsonWebToken(token).Subject;
        var alterado = payload.Replace($"\"sub\":\"{original}\"", $"\"sub\":\"{nuevoSubject}\"");
        Assert.NotEqual(payload, alterado); // si no cambió, la prueba no estaría probando nada
        partes[1] = Base64UrlEncoder.Encode(Encoding.UTF8.GetBytes(alterado));
        return string.Join('.', partes);
    }

    /// <summary>Token bien formado, con el emisor y la audiencia de la Api, firmado con la llave indicada.</summary>
    private static string Firmar(int usuarioId, string llave, DateTime expira) =>
        new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity([new Claim(JwtRegisteredClaimNames.Sub, usuarioId.ToString())]),
            Issuer = FabricaApi.Emisor,
            Audience = FabricaApi.Audiencia,
            IssuedAt = expira.AddMinutes(-60),
            NotBefore = expira.AddMinutes(-60),
            Expires = expira,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(llave)), SecurityAlgorithms.HmacSha256),
        });
}
