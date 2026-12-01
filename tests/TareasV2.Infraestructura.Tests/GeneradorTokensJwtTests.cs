using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using TareasV2.Dominio.Entidades;
using TareasV2.Infraestructura.Seguridad;

namespace TareasV2.Infraestructura.Tests;

public class GeneradorTokensJwtTests
{
    // Llave de prueba generada solo para esta clase; no es un secreto real.
    private const string LlavePrueba = "llave-de-prueba-unitaria-con-mas-de-32-bytes";
    private static readonly DateTimeOffset Ahora = new(2026, 11, 30, 18, 0, 0, TimeSpan.Zero);

    private readonly OpcionesJwt _opciones = new()
    {
        Llave = LlavePrueba,
        Emisor = "TareasV2",
        Audiencia = "TareasV2",
        MinutosExpiracion = 60,
    };

    private string GenerarPara(int usuarioId) =>
        new GeneradorTokensJwt(Options.Create(_opciones), new RelojFijo(Ahora))
            .Generar(new Usuario { Id = usuarioId, NombreUsuario = "emanuel", HashContrasena = "x" });

    [Fact]
    public void Generar_IncluyeIdDelUsuarioEnSubYEmisorYAudiencia()
    {
        var jwt = new JsonWebTokenHandler().ReadJsonWebToken(GenerarPara(7));

        Assert.Equal("7", jwt.Subject);
        Assert.Equal("TareasV2", jwt.Issuer);
        Assert.Contains("TareasV2", jwt.Audiences);
    }

    [Fact]
    public void Generar_ExpiraSegunLaConfiguracion_UsandoElReloj()
    {
        var jwt = new JsonWebTokenHandler().ReadJsonWebToken(GenerarPara(7));

        Assert.Equal(Ahora.UtcDateTime.AddMinutes(60), jwt.ValidTo);
    }

    [Fact]
    public async Task Generar_FirmaVerificableConLaLlaveConfigurada()
    {
        var token = GenerarPara(7);

        var resultado = await new JsonWebTokenHandler().ValidateTokenAsync(token, new TokenValidationParameters
        {
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(LlavePrueba)),
            ValidIssuer = "TareasV2",
            ValidAudience = "TareasV2",
            ValidateLifetime = false, // el reloj de la prueba está fijo; la expiración se prueba aparte
        });

        Assert.True(resultado.IsValid, resultado.Exception?.Message);
    }

    private sealed class RelojFijo(DateTimeOffset ahora) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => ahora;
    }
}
