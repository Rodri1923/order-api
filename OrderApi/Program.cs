using OrderApi.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Registrar servicios (DI)
builder.Services.AddSingleton<ICarritoService, CarritoService>();

// Activar controllers
builder.Services.AddControllers();

// Documentación OpenAPI (solo en desarrollo)
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(); // UI en /scalar
}

// Mapear controllers
app.MapControllers();

app.Run();