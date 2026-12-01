using System.Text;
using Microsoft.Extensions.Options;

namespace TareasV2.Infraestructura.Seguridad;

/// <summary>
/// Rechaza la configuración si la llave falta o mide menos de 32 bytes en UTF-8.
/// Se registra con ValidateOnStart para que la Api no arranque con una llave inválida.
/// </summary>
public sealed class ValidadorOpcionesJwt : IValidateOptions<OpcionesJwt>
{
    public ValidateOptionsResult Validate(string? name, OpcionesJwt options)
    {
        if (string.IsNullOrWhiteSpace(options.Llave))
        {
            return ValidateOptionsResult.Fail(
                "Falta la llave JWT (Jwt:Llave). Configúrala con dotnet user-secrets; no hay valor por defecto.");
        }

        var bytes = Encoding.UTF8.GetByteCount(options.Llave);
        return bytes < OpcionesJwt.BytesMinimosLlave
            ? ValidateOptionsResult.Fail(
                $"La llave JWT mide {bytes} bytes; se requieren al menos {OpcionesJwt.BytesMinimosLlave}.")
            : ValidateOptionsResult.Success;
    }
}
