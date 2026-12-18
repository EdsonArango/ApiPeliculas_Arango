using Front_End_Categorias.Models.Dtos;

namespace Front_End_Categorias.Servicios;

public interface ICategoriaServicio
{
    Task<List<CategoriaDto>> LeerCategoriasAsync();
    Task<CategoriaDto?> LeerCategoriaPorIdAsync(int id);
    Task<ResultadoApi> CrearAsync(CrearCategoriaDto crearCategoriaDto);
    Task<ResultadoApi> ActualizarAsync(int id, CategoriaDto categoriaDto);
    Task<ResultadoApi> EliminarAsync(int id);
}
