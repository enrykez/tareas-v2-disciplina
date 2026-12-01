using Dapper;
using MySqlConnector;
using TareasV2.Dominio.Abstracciones;
using TareasV2.Dominio.Entidades;

namespace TareasV2.Infraestructura.Persistencia;

/// <summary>
/// Tareas en MySQL. Todas las consultas son parametrizadas y filtran por usuario_id,
/// de modo que un usuario nunca lee ni modifica tareas de otro.
/// </summary>
public sealed class RepositorioTareasMySql(string cadenaConexion) : IRepositorioTareas
{
    private const string Columnas = """
        id AS Id, usuario_id AS UsuarioId, title AS Titulo, description AS Descripcion,
        completed AS Completada, created_at AS CreadaEn
        """;

    private const string SqlInsertar = """
        INSERT INTO tareas (usuario_id, title, description, completed, created_at)
        VALUES (@UsuarioId, @Titulo, @Descripcion, @Completada, @CreadaEn);
        SELECT LAST_INSERT_ID();
        """;

    private const string SqlListar = $"""
        SELECT {Columnas} FROM tareas WHERE usuario_id = @UsuarioId ORDER BY id;
        """;

    private const string SqlCompletar = """
        UPDATE tareas SET completed = 1 WHERE id = @TareaId AND usuario_id = @UsuarioId;
        """;

    private const string SqlPorId = $"""
        SELECT {Columnas} FROM tareas WHERE id = @TareaId AND usuario_id = @UsuarioId;
        """;

    public async Task<Tarea> CrearAsync(Tarea tarea, CancellationToken ct = default)
    {
        await using var conexion = new MySqlConnection(cadenaConexion);
        tarea.Id = await conexion.ExecuteScalarAsync<int>(new CommandDefinition(SqlInsertar, new
        {
            tarea.UsuarioId,
            tarea.Titulo,
            tarea.Descripcion,
            tarea.Completada,
            tarea.CreadaEn,
        }, cancellationToken: ct));
        return tarea;
    }

    public async Task<IReadOnlyList<Tarea>> ListarPorUsuarioAsync(int usuarioId, CancellationToken ct = default)
    {
        await using var conexion = new MySqlConnection(cadenaConexion);
        var filas = await conexion.QueryAsync<FilaTarea>(new CommandDefinition(
            SqlListar, new { UsuarioId = usuarioId }, cancellationToken: ct));
        return filas.Select(ADominio).ToList();
    }

    public async Task<Tarea?> CompletarAsync(int tareaId, int usuarioId, CancellationToken ct = default)
    {
        var parametros = new { TareaId = tareaId, UsuarioId = usuarioId };
        await using var conexion = new MySqlConnection(cadenaConexion);
        await conexion.ExecuteAsync(new CommandDefinition(SqlCompletar, parametros, cancellationToken: ct));
        var fila = await conexion.QuerySingleOrDefaultAsync<FilaTarea>(new CommandDefinition(
            SqlPorId, parametros, cancellationToken: ct));
        return fila is null ? null : ADominio(fila);
    }

    /// <summary>MySQL devuelve DATETIME sin zona; se marca como UTC porque así se guardó.</summary>
    private static Tarea ADominio(FilaTarea fila) => new()
    {
        Id = fila.Id,
        UsuarioId = fila.UsuarioId,
        Titulo = fila.Titulo,
        Descripcion = fila.Descripcion,
        Completada = fila.Completada,
        CreadaEn = DateTime.SpecifyKind(fila.CreadaEn, DateTimeKind.Utc),
    };

    private sealed class FilaTarea
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public string Titulo { get; set; } = "";
        public string? Descripcion { get; set; }
        public bool Completada { get; set; }
        public DateTime CreadaEn { get; set; }
    }
}
