namespace TareasV2.Dominio.Resultados;

/// <summary>
/// Tipos de fallo que el dominio reporta; la Api los traduce a códigos HTTP (400 y 409).
/// </summary>
public enum TipoError
{
    Ninguno,
    DatosInvalidos,
    Conflicto,
}

/// <summary>
/// Resultado de una operación que puede fallar por reglas de negocio, sin usar excepciones para el flujo normal.
/// </summary>
public sealed class Resultado<T>
{
    private Resultado(T? valor, TipoError error, string? mensaje)
    {
        Valor = valor;
        Error = error;
        Mensaje = mensaje;
    }

    public T? Valor { get; }
    public TipoError Error { get; }
    public string? Mensaje { get; }
    public bool EsExito => Error == TipoError.Ninguno;

    public static Resultado<T> Exito(T valor) => new(valor, TipoError.Ninguno, null);
    public static Resultado<T> DatosInvalidos(string mensaje) => new(default, TipoError.DatosInvalidos, mensaje);
    public static Resultado<T> Conflicto(string mensaje) => new(default, TipoError.Conflicto, mensaje);
}
