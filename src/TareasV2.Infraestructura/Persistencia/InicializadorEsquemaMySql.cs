namespace TareasV2.Infraestructura.Persistencia;

/// <summary>Ejecuta el script CREATE TABLE IF NOT EXISTS al arrancar la Api.</summary>
public sealed class InicializadorEsquemaMySql(string cadenaConexion) : IInicializadorEsquema
{
    public Task InicializarAsync(CancellationToken ct = default) =>
        throw new NotImplementedException();
}
