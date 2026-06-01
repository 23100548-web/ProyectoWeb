using Microsoft.EntityFrameworkCore;
using ProyectoWeb.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. Configuración de la conexión a SQL Server
builder.Services.AddDbContext<ExchangeProDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Configuración de CORS para permitir peticiones desde el Frontend (Vue.js)
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirFrontend", policy =>
    {
        policy.AllowAnyOrigin()    // Permite peticiones desde cualquier puerto
              .AllowAnyHeader()    // Permite cualquier tipo de cabecera en la petición
              .AllowAnyMethod();   // Permite todos los métodos (GET, POST, PUT, DELETE)
    });
});

builder.Services.AddControllers();

// Configuración de OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

// Configuración del pipeline de peticiones HTTP
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// 3. ACTIVAR CORS (Debe ir exactamente aquí, antes de la autorización)
app.UseCors("PermitirFrontend");

app.UseAuthorization();

app.MapControllers();

app.Run();