using ApiPeliculas.Datos;
using ApiPeliculas.Modelos;
using ApiPeliculas.Repositorio.IRepositorio;
using Microsoft.EntityFrameworkCore;

namespace ApiPeliculas.Repositorio;

public class CategoriaRepositorio(AplicacionDbContexto bd) : ICategoriaRepositorio
{
    public async Task<ICollection<Categoria>> GetCategoriasAsync()
    {
        return await bd.Categorias
            .AsNoTracking()
            .OrderBy(c => c.Nombre)
            .ToListAsync();
    }

    public async Task<Categoria?> GetCategoriaAsync(int categoriaId)
    {
        return await bd.Categorias.FirstOrDefaultAsync(c => c.Id == categoriaId);
    }

    public async Task<bool> ExisteCategoriaAsync(int categoriaId)
    {
        return await bd.Categorias.AnyAsync(c => c.Id == categoriaId);
    }

    public async Task<bool> ExisteCategoriaAsync(string nombre, int? excluirId = null)
    {
        var valor = nombre.Trim().ToLower();
        return await bd.Categorias.AnyAsync(c =>
            c.Nombre.Trim().ToLower() == valor &&
            (excluirId == null || c.Id != excluirId));
    }

    public async Task<bool> CrearCategoriaAsync(Categoria categoria)
    {
        categoria.FechaCreacion = DateTime.Now;
        bd.Categorias.Add(categoria);
        return await GuardarAsync();
    }

    public async Task<bool> ActualizarCategoriaAsync(Categoria categoria)
    {
        // Se busca la categoría existente y solo se cambia el nombre:
        // así se conserva la FechaCreacion original (corrige el problema del PUT).
        var categoriaExistente = await bd.Categorias.FindAsync(categoria.Id);
        if (categoriaExistente is null)
        {
            return false;
        }

        categoriaExistente.Nombre = categoria.Nombre.Trim();
        return await GuardarAsync();
    }

    public async Task<bool> BorrarCategoriaAsync(Categoria categoria)
    {
        bd.Categorias.Remove(categoria);
        return await GuardarAsync();
    }

    public async Task<bool> GuardarAsync()
    {
        // SaveChangesAsync devuelve las filas afectadas. Se usa >= 0 porque un PUT
        // que envía el mismo nombre no cambia filas (0) y no es un error.
        // Si algo falla de verdad, EF Core lanza una excepción.
        return await bd.SaveChangesAsync() >= 0;
    }
}
