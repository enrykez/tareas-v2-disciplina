namespace TareasV2.Dominio.Entidades;

/// <summary>
/// Tarea de un usuario. Los nombres del JSON del contrato se definen en los DTOs de la Api, no aquí.
/// </summary>
public sealed class Tarea
{
    public int Id { get; set; }
    public int UsuarioId { get; init; }
    public required string Titulo { get; init; }
    public string? Descripcion { get; init; }
    public bool Completada { get; set; }

    /// <summary>Fecha de creación en UTC, con precisión de milisegundos.</summary>
    public DateTime CreadaEn { get; init; }
}
