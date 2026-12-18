using ApiPeliculas.Modelos;
using Microsoft.EntityFrameworkCore;

namespace ApiPeliculas.Datos;

// Constructor primario (C# 12+): recibe las opciones y las pasa a DbContext
public class AplicacionDbContexto(DbContextOptions<AplicacionDbContexto> opciones)
    : DbContext(opciones)
{
    // Aquí pasan todas las entidades (Modelos)
    public DbSet<Categoria> Categorias => Set<Categoria>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // No se permiten dos categorías con el mismo nombre
        modelBuilder.Entity<Categoria>()
            .HasIndex(c => c.Nombre)
            .IsUnique();

        // Datos semilla: la API muestra resultados desde la primera ejecución.
        // Las fechas deben ser fijas (no DateTime.Now) para que la migración sea estable.
        modelBuilder.Entity<Categoria>().HasData(
            new Categoria { Id = 1, Nombre = "Acción", FechaCreacion = new DateTime(2026, 1, 1) },
            new Categoria { Id = 2, Nombre = "Comedia", FechaCreacion = new DateTime(2026, 1, 1) },
            new Categoria { Id = 3, Nombre = "Drama", FechaCreacion = new DateTime(2026, 1, 1) }
        );
    }
}
