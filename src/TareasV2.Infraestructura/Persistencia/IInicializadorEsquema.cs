namespace TareasV2.Infraestructura.Persistencia;

/// <summary>
/// Crea las tablas si no existen. Es una abstracción para que las pruebas HTTP la sustituyan
/// y no necesiten MySQL.
/// </summary>
public interface IInicializadorEsquema
{
    Task InicializarAsync(CancellationToken ct = default);
}
