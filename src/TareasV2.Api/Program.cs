// Esqueleto: el registro de servicios, la autenticación JWT y las rutas se agregan
// en el paso de implementación, después de tener las pruebas en rojo.
var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.Run();

/// <summary>Visible para WebApplicationFactory en las pruebas del contrato HTTP.</summary>
public partial class Program;
