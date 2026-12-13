
var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () =>
{
    return Results.Ok(new
    {
        mensaje = "¡Hola Mundo!",
        proyecto = "Proyecto Final DevOps",
        estado = "Aplicacion funcionando correctamente"
    });
});

app.MapGet("/health", () =>
{
    return Results.Ok(new
    {
        estado = "Healthy"
    });
});

app.Run();

public partial class Program { }
