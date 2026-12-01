namespace TareasV2.Api.Tests.Soporte;

/// <summary>
/// Base de las pruebas del contrato: cada prueba recibe una Api nueva con datos vacíos,
/// para que ninguna dependa del orden ni de los usuarios que creó otra.
/// </summary>
public abstract class PruebaContrato : IAsyncDisposable
{
    protected PruebaContrato()
    {
        Fabrica = new FabricaApi();
        Cliente = Fabrica.CreateClient();
    }

    protected FabricaApi Fabrica { get; }
    protected HttpClient Cliente { get; }

    public async ValueTask DisposeAsync()
    {
        Cliente.Dispose();
        await Fabrica.DisposeAsync();
        GC.SuppressFinalize(this);
    }
}
