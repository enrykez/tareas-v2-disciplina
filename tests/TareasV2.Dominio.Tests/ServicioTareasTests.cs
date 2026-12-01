using TareasV2.Dominio.Entidades;
using TareasV2.Dominio.Resultados;
using TareasV2.Dominio.Servicios;
using TareasV2.Dominio.Tests.Fakes;

namespace TareasV2.Dominio.Tests;

public class ServicioTareasTests
{
    private const int UsuarioA = 1;
    private const int UsuarioB = 2;
    private static readonly DateTimeOffset Ahora = new(2026, 11, 30, 18, 0, 0, TimeSpan.Zero);

    private readonly RepositorioTareasEnMemoria _tareas = new();
    private readonly ServicioTareas _servicio;

    public ServicioTareasTests() =>
        _servicio = new ServicioTareas(_tareas, new RelojFijo(Ahora));

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Crear_DatosValidos_DevuelveTareaNoCompletadaDelUsuarioConFechaUtc()
    {
        var resultado = await _servicio.CrearAsync(UsuarioA, "Comprar leche", "Deslactosada", Ct);

        Assert.True(resultado.EsExito);
        var tarea = resultado.Valor!;
        Assert.True(tarea.Id > 0);
        Assert.Equal(UsuarioA, tarea.UsuarioId);
        Assert.Equal("Comprar leche", tarea.Titulo);
        Assert.Equal("Deslactosada", tarea.Descripcion);
        Assert.False(tarea.Completada);
        Assert.Equal(Ahora.UtcDateTime, tarea.CreadaEn);
        Assert.Equal(DateTimeKind.Utc, tarea.CreadaEn.Kind);
        Assert.Single(_tareas.Guardadas);
    }

    [Fact]
    public async Task Crear_SinDescripcion_DescripcionQuedaNull()
    {
        var resultado = await _servicio.CrearAsync(UsuarioA, "Comprar leche", null, Ct);

        Assert.True(resultado.EsExito);
        Assert.Null(resultado.Valor!.Descripcion);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Crear_TituloVacio_DevuelveDatosInvalidosYNoGuarda(string? titulo)
    {
        var resultado = await _servicio.CrearAsync(UsuarioA, titulo, null, Ct);

        Assert.Equal(TipoError.DatosInvalidos, resultado.Error);
        Assert.Empty(_tareas.Guardadas);
    }

    [Fact]
    public async Task Crear_TituloDe201Caracteres_DevuelveDatosInvalidosYNoGuarda()
    {
        var resultado = await _servicio.CrearAsync(UsuarioA, new string('t', 201), null, Ct);

        Assert.Equal(TipoError.DatosInvalidos, resultado.Error);
        Assert.Empty(_tareas.Guardadas);
    }

    [Fact]
    public async Task Crear_TituloDe200Caracteres_EsExito()
    {
        var resultado = await _servicio.CrearAsync(UsuarioA, new string('t', 200), null, Ct);

        Assert.True(resultado.EsExito);
    }

    [Fact]
    public async Task Listar_DevuelveSoloLasTareasDelUsuario()
    {
        await _servicio.CrearAsync(UsuarioA, "De A 1", null, Ct);
        await _servicio.CrearAsync(UsuarioB, "De B", null, Ct);
        await _servicio.CrearAsync(UsuarioA, "De A 2", null, Ct);

        var lista = await _servicio.ListarAsync(UsuarioA, Ct);

        Assert.Equal(["De A 1", "De A 2"], lista.Select(t => t.Titulo));
        Assert.All(lista, t => Assert.Equal(UsuarioA, t.UsuarioId));
    }

    [Fact]
    public async Task Listar_UsuarioSinTareas_DevuelveListaVacia()
    {
        await _servicio.CrearAsync(UsuarioA, "De A", null, Ct);

        var lista = await _servicio.ListarAsync(UsuarioB, Ct);

        Assert.Empty(lista);
    }

    [Fact]
    public async Task Completar_TareaPropia_LaDevuelveCompletada()
    {
        var creada = (await _servicio.CrearAsync(UsuarioA, "Comprar leche", null, Ct)).Valor!;

        var tarea = await _servicio.CompletarAsync(UsuarioA, creada.Id, Ct);

        Assert.NotNull(tarea);
        Assert.True(tarea.Completada);
        Assert.Equal(creada.Id, tarea.Id);
    }

    [Fact]
    public async Task Completar_TareaYaCompletada_LaDevuelveSinError()
    {
        var creada = (await _servicio.CrearAsync(UsuarioA, "Comprar leche", null, Ct)).Valor!;
        await _servicio.CompletarAsync(UsuarioA, creada.Id, Ct);

        var tarea = await _servicio.CompletarAsync(UsuarioA, creada.Id, Ct);

        Assert.NotNull(tarea);
        Assert.True(tarea.Completada);
    }

    [Fact]
    public async Task Completar_TareaInexistente_DevuelveNull()
    {
        var tarea = await _servicio.CompletarAsync(UsuarioA, 999, Ct);

        Assert.Null(tarea);
    }

    [Fact]
    public async Task Completar_TareaDeOtroUsuario_DevuelveNullYNoLaModifica()
    {
        var deB = (await _servicio.CrearAsync(UsuarioB, "De B", null, Ct)).Valor!;

        var tarea = await _servicio.CompletarAsync(UsuarioA, deB.Id, Ct);

        Assert.Null(tarea);
        Assert.False(_tareas.Guardadas.Single(t => t.Id == deB.Id).Completada);
    }
}
