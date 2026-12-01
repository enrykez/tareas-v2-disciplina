using Dapper;
using MySqlConnector;
using TareasV2.Dominio.Abstracciones;
using TareasV2.Dominio.Entidades;

namespace TareasV2.Infraestructura.Persistencia;

/// <summary>Usuarios en MySQL. Todas las consultas son parametrizadas (@Parametro) vía Dapper.</summary>
public sealed class RepositorioUsuariosMySql(string cadenaConexion) : IRepositorioUsuarios
{
    private const string SqlInsertar = """
        INSERT INTO usuarios (username, password_hash) VALUES (@NombreUsuario, @HashContrasena);
        SELECT LAST_INSERT_ID();
        """;

    private const string SqlPorNombre = """
        SELECT id AS Id, username AS NombreUsuario, password_hash AS HashContrasena
        FROM usuarios
        WHERE username = @NombreUsuario;
        """;

    public async Task<Usuario?> CrearAsync(string nombreUsuario, string hashContrasena, CancellationToken ct = default)
    {
        await using var conexion = new MySqlConnection(cadenaConexion);
        try
        {
            var id = await conexion.ExecuteScalarAsync<int>(new CommandDefinition(
                SqlInsertar, new { NombreUsuario = nombreUsuario, HashContrasena = hashContrasena }, cancellationToken: ct));

            return new Usuario { Id = id, NombreUsuario = nombreUsuario, HashContrasena = hashContrasena };
        }
        catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
        {
            // El índice único decide la unicidad, sin carrera entre consultar e insertar.
            return null;
        }
    }

    public async Task<Usuario?> ObtenerPorNombreAsync(string nombreUsuario, CancellationToken ct = default)
    {
        await using var conexion = new MySqlConnection(cadenaConexion);
        var fila = await conexion.QuerySingleOrDefaultAsync<FilaUsuario>(new CommandDefinition(
            SqlPorNombre, new { NombreUsuario = nombreUsuario }, cancellationToken: ct));

        return fila is null
            ? null
            : new Usuario { Id = fila.Id, NombreUsuario = fila.NombreUsuario, HashContrasena = fila.HashContrasena };
    }

    /// <summary>Fila tal como sale de la base; se separa de la entidad para no atar el dominio a Dapper.</summary>
    private sealed class FilaUsuario
    {
        public int Id { get; set; }
        public string NombreUsuario { get; set; } = "";
        public string HashContrasena { get; set; } = "";
    }
}
