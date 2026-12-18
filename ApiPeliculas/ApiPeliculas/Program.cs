using ApiPeliculas.Datos;
using ApiPeliculas.Mapper;
using ApiPeliculas.Repositorio;
using ApiPeliculas.Repositorio.IRepositorio;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Base de datos
builder.Services.AddDbContext<AplicacionDbContexto>(opciones =>
    opciones.UseSqlServer(builder.Configuration.GetConnectionString("ConexionSql")));

// 2. Repositorios (interface + clase)
builder.Services.AddScoped<ICategoriaRepositorio, CategoriaRepositorio>();

// 3. AutoMapper (versión 14, gratuita)
builder.Services.AddAutoMapper(typeof(PeliculasMapper));

// 4. Controladores y documento OpenAPI nativo de .NET 10
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // Documento OpenAPI en /openapi/v1.json
    app.MapOpenApi();

    // Interfaz Scalar en /scalar
    app.MapScalarApiReference(opciones =>
    {
        opciones.Title = "API Películas - Categorías";
    });

    // Interfaz Swagger UI en /swagger (lee el mismo documento OpenAPI)
    app.UseSwaggerUI(opciones =>
    {
        opciones.SwaggerEndpoint("/openapi/v1.json", "API Películas v1");
    });
}

app.UseHttpsRedirection();

// 5. Página web que muestra los resultados del API (wwwroot/index.html)
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthorization();
app.MapControllers();

app.Run();
