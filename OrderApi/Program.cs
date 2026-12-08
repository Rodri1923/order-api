using OrderApi.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Registrar servicios (DI)
builder.Services.AddSingleton<CarritoService>();

// Activar controllers
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// Mapear controllers
app.MapControllers();

app.Run();