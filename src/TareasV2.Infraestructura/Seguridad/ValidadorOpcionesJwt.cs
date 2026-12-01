using Microsoft.Extensions.Options;

namespace TareasV2.Infraestructura.Seguridad;

/// <summary>
/// Rechaza la configuración si la llave falta o mide menos de 32 bytes en UTF-8.
/// Se registra con ValidateOnStart para que la Api no arranque con una llave inválida.
/// </summary>
public sealed class ValidadorOpcionesJwt : IValidateOptions<OpcionesJwt>
{
    public ValidateOptionsResult Validate(string? name, OpcionesJwt options) =>
        throw new NotImplementedException();
}
