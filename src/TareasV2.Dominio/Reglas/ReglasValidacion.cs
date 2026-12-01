namespace TareasV2.Dominio.Reglas;

/// <summary>
/// Reglas de entrada del contrato. Cada método devuelve null si el valor es válido
/// o un mensaje de error si no lo es.
/// </summary>
public static class ReglasValidacion
{
    public const int LongitudMinimaUsuario = 3;
    public const int LongitudMaximaUsuario = 30;
    public const int LongitudMinimaContrasena = 8;
    public const int LongitudMaximaTitulo = 200;

    /// <summary>Usuario de 3 a 30 caracteres. La longitud se cuenta tal cual llega, sin recortar espacios.</summary>
    public static string? ValidarNombreUsuario(string? nombreUsuario) =>
        nombreUsuario is null
        || nombreUsuario.Length < LongitudMinimaUsuario
        || nombreUsuario.Length > LongitudMaximaUsuario
            ? $"El username debe tener entre {LongitudMinimaUsuario} y {LongitudMaximaUsuario} caracteres."
            : null;

    /// <summary>Contraseña de al menos 8 caracteres.</summary>
    public static string? ValidarContrasena(string? contrasena) =>
        contrasena is null || contrasena.Length < LongitudMinimaContrasena
            ? $"El password debe tener al menos {LongitudMinimaContrasena} caracteres."
            : null;

    /// <summary>Título obligatorio (uno con solo espacios cuenta como vacío) y de máximo 200 caracteres.</summary>
    public static string? ValidarTitulo(string? titulo)
    {
        if (string.IsNullOrWhiteSpace(titulo))
        {
            return "El title es obligatorio.";
        }

        return titulo.Length > LongitudMaximaTitulo
            ? $"El title no puede tener más de {LongitudMaximaTitulo} caracteres."
            : null;
    }
}
