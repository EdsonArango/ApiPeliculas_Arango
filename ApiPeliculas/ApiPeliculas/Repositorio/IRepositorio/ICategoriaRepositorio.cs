using ApiPeliculas.Modelos;

namespace ApiPeliculas.Repositorio.IRepositorio;

public interface ICategoriaRepositorio
{
    Task<ICollection<Categoria>> GetCategoriasAsync();
    Task<Categoria?> GetCategoriaAsync(int categoriaId);
    Task<bool> ExisteCategoriaAsync(int categoriaId);
    // excluirId permite validar duplicados al actualizar sin chocar con la propia categoría
    Task<bool> ExisteCategoriaAsync(string nombre, int? excluirId = null);
    Task<bool> CrearCategoriaAsync(Categoria categoria);
    Task<bool> ActualizarCategoriaAsync(Categoria categoria);
    Task<bool> BorrarCategoriaAsync(Categoria categoria);
    Task<bool> GuardarAsync();
}
