using Dapper;
using MySqlConnector;

namespace TareasV2.Infraestructura.Persistencia;

/// <summary>Ejecuta el script CREATE TABLE IF NOT EXISTS (db/esquema.sql) al arrancar la Api.</summary>
public sealed class InicializadorEsquemaMySql(string cadenaConexion) : IInicializadorEsquema
{
    private const string NombreRecurso = "TareasV2.Esquema.sql";

    public async Task InicializarAsync(CancellationToken ct = default)
    {
        await using var conexion = new MySqlConnection(cadenaConexion);
        await conexion.OpenAsync(ct);
        await conexion.ExecuteAsync(new CommandDefinition(LeerScript(), cancellationToken: ct));
    }

    private static string LeerScript()
    {
        using var flujo = typeof(InicializadorEsquemaMySql).Assembly.GetManifestResourceStream(NombreRecurso)
            ?? throw new InvalidOperationException($"No se encontró el recurso embebido {NombreRecurso}.");
        using var lector = new StreamReader(flujo);
        return lector.ReadToEnd();
    }
}
