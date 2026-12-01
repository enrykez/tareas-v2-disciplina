using TareasV2.Dominio.Entidades;

namespace TareasV2.Dominio.Abstracciones;

public interface IGeneradorTokens
{
    string Generar(Usuario usuario);
}
