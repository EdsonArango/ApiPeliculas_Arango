using System.Net;
using Front_End_Categorias.Models.Dtos;

namespace Front_End_Categorias.Servicios;

public class CategoriaServicio(HttpClient http) : ICategoriaServicio
{
    private const string Ruta = "api/categorias";

    // GET api/categorias
    public async Task<List<CategoriaDto>> LeerCategoriasAsync()
    {
        return await http.GetFromJsonAsync<List<CategoriaDto>>(Ruta) ?? [];
    }

    // GET api/categorias/{id}
    public async Task<CategoriaDto?> LeerCategoriaPorIdAsync(int id)
    {
        var response = await http.GetAsync($"{Ruta}/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<CategoriaDto>();
    }

    // POST api/categorias
    public async Task<ResultadoApi> CrearAsync(CrearCategoriaDto crearCategoriaDto)
    {
        var response = await http.PostAsJsonAsync(Ruta, crearCategoriaDto);
        return Interpretar(response);
    }

    // PUT api/categorias/{id}
    public async Task<ResultadoApi> ActualizarAsync(int id, CategoriaDto categoriaDto)
    {
        var response = await http.PutAsJsonAsync($"{Ruta}/{id}", categoriaDto);
        return Interpretar(response);
    }

    // DELETE api/categorias/{id}
    public async Task<ResultadoApi> EliminarAsync(int id)
    {
        var response = await http.DeleteAsync($"{Ruta}/{id}");
        return Interpretar(response);
    }

    // Traduce el código de estado HTTP del API a un mensaje amigable
    private static ResultadoApi Interpretar(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return new ResultadoApi(true);
        }

        return response.StatusCode switch
        {
            HttpStatusCode.Conflict => new ResultadoApi(false, "Ya existe una categoría con ese nombre."),
            HttpStatusCode.NotFound => new ResultadoApi(false, "La categoría no existe en el API."),
            HttpStatusCode.BadRequest => new ResultadoApi(false, "El API rechazó los datos enviados."),
            _ => new ResultadoApi(false, $"El API respondió {(int)response.StatusCode} {response.ReasonPhrase}.")
        };
    }
}
