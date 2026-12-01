using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace TareasV2.Infraestructura.Seguridad;

/// <summary>
/// Configuración del JWT (sección "Jwt"). La llave viene de user-secrets y nunca tiene valor por defecto.
/// </summary>
public sealed class OpcionesJwt
{
    public const string Seccion = "Jwt";

    /// <summary>Bytes mínimos de la llave (en UTF-8) para firmar con HMAC-SHA256.</summary>
    public const int BytesMinimosLlave = 32;

    /// <summary>
    /// La llave son los bytes de este texto en UTF-8. Lo usan tanto el validador (para medirla)
    /// como la firma y la verificación del token (para construirla), así no pueden discrepar.
    /// </summary>
    public static readonly Encoding CodificacionLlave = Encoding.UTF8;

    public string? Llave { get; set; }
    public string Emisor { get; set; } = "TareasV2";
    public string Audiencia { get; set; } = "TareasV2";
    public int MinutosExpiracion { get; set; } = 60;

    /// <summary>Llave simétrica para firmar (generador) y verificar (JwtBearer) los tokens.</summary>
    public SymmetricSecurityKey CrearLlaveFirma() =>
        new(CodificacionLlave.GetBytes(Llave ?? throw new InvalidOperationException("La llave JWT no está configurada.")));
}
