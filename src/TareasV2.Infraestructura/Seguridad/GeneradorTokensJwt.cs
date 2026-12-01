using Microsoft.Extensions.Options;
using TareasV2.Dominio.Abstracciones;
using TareasV2.Dominio.Entidades;

namespace TareasV2.Infraestructura.Seguridad;

/// <summary>
/// Emite un JWT firmado con HMAC-SHA256 cuyo claim "sub" es el Id del usuario.
/// </summary>
public sealed class GeneradorTokensJwt(IOptions<OpcionesJwt> opciones, TimeProvider reloj) : IGeneradorTokens
{
    public string Generar(Usuario usuario) =>
        throw new NotImplementedException();
}
