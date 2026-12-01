using Microsoft.Extensions.Options;
using TareasV2.Api.Tests.Soporte;

namespace TareasV2.Api.Tests;

/// <summary>Requisito agregado: si la llave JWT falta o mide menos de 32 bytes, la Api no arranca.</summary>
public class ArranqueTests
{
    [Theory]
    [InlineData(null)]                                  // sin llave configurada
    [InlineData("")]
    [InlineData("llave-de-solo-31-bytes-xxxxxxxx")]     // 31 bytes
    public async Task LlaveJwtFaltanteOCorta_LaApiNoArranca(string? llave)
    {
        Assert.True(llave is null || System.Text.Encoding.UTF8.GetByteCount(llave) < 32, "el caso debe ser una llave inválida");
        await using var fabrica = new FabricaApi(llave);

        var error = Assert.ThrowsAny<Exception>(() => fabrica.CreateClient());

        Assert.Contains(Cadena(error), e => e is OptionsValidationException);
    }

    [Fact]
    public async Task LlaveJwtDe32Bytes_LaApiArranca()
    {
        await using var fabrica = new FabricaApi(new string('k', 32));

        using var cliente = fabrica.CreateClient();
    }

    /// <summary>La excepción de validación puede llegar envuelta (por ejemplo, en AggregateException).</summary>
    private static IEnumerable<Exception> Cadena(Exception error)
    {
        var pendientes = new Stack<Exception>([error]);
        while (pendientes.TryPop(out var actual))
        {
            yield return actual;
            if (actual is AggregateException agregada)
            {
                foreach (var interna in agregada.InnerExceptions) pendientes.Push(interna);
            }
            else if (actual.InnerException is not null)
            {
                pendientes.Push(actual.InnerException);
            }
        }
    }
}
