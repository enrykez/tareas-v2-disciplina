namespace TareasV2.Infraestructura.Seguridad;

/// <summary>
/// Configuración del JWT (sección "Jwt"). La llave viene de user-secrets y nunca tiene valor por defecto.
/// </summary>
public sealed class OpcionesJwt
{
    public const string Seccion = "Jwt";

    /// <summary>Bytes mínimos de la llave (en UTF-8) para firmar con HMAC-SHA256.</summary>
    public const int BytesMinimosLlave = 32;

    public string? Llave { get; set; }
    public string Emisor { get; set; } = "TareasV2";
    public string Audiencia { get; set; } = "TareasV2";
    public int MinutosExpiracion { get; set; } = 60;
}
