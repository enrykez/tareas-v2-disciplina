using System.Net;
using TareasV2.Api.Tests.Soporte;
using static TareasV2.Api.Tests.Soporte.Afirmaciones;

namespace TareasV2.Api.Tests;

/// <summary>Un usuario no puede ver ni completar tareas de otro.</summary>
public class AislamientoEntreUsuariosTests : PruebaContrato
{
    [Fact]
    public async Task Listar_CadaUsuarioVeSoloSusTareas()
    {
        var ana = await Cliente.RegistrarYEntrarAsync("ana");
        var beto = await Cliente.RegistrarYEntrarAsync("beto");
        await Cliente.CrearTareaYObtenerIdAsync(ana.Token, "De Ana 1");
        await Cliente.CrearTareaYObtenerIdAsync(beto.Token, "De Beto");
        await Cliente.CrearTareaYObtenerIdAsync(ana.Token, "De Ana 2");

        var deAna = await LeerJsonAsync(await Cliente.ListarTareasAsync(ana.Token));
        var deBeto = await LeerJsonAsync(await Cliente.ListarTareasAsync(beto.Token));

        Assert.Equal(["De Ana 1", "De Ana 2"], deAna.EnumerateArray().Select(t => t.GetProperty("title").GetString()));
        Assert.Equal(["De Beto"], deBeto.EnumerateArray().Select(t => t.GetProperty("title").GetString()));
    }

    [Fact]
    public async Task Listar_UsuarioNuevoNoVeTareasDeOtros()
    {
        var ana = await Cliente.RegistrarYEntrarAsync("ana");
        await Cliente.CrearTareaYObtenerIdAsync(ana.Token, "De Ana");
        var beto = await Cliente.RegistrarYEntrarAsync("beto");

        var deBeto = await LeerJsonAsync(await Cliente.ListarTareasAsync(beto.Token));

        Assert.Equal(0, deBeto.GetArrayLength());
    }

    [Fact]
    public async Task Completar_TareaDeOtroUsuario_Responde404YNoLaModifica()
    {
        var ana = await Cliente.RegistrarYEntrarAsync("ana");
        var beto = await Cliente.RegistrarYEntrarAsync("beto");
        var idDeAna = await Cliente.CrearTareaYObtenerIdAsync(ana.Token, "De Ana");

        var respuesta = await Cliente.CompletarTareaAsync(beto.Token, idDeAna);

        // 404 y no 403: no se revela que la tarea existe.
        await EsErrorConMensajeAsync(HttpStatusCode.NotFound, respuesta);
        var deAna = await LeerJsonAsync(await Cliente.ListarTareasAsync(ana.Token));
        Assert.False(Assert.Single(deAna.EnumerateArray()).GetProperty("completed").GetBoolean());
    }
}
