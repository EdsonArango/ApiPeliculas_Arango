using ApiPeliculas.Modelos;
using ApiPeliculas.Modelos.Dtos;
using ApiPeliculas.Repositorio.IRepositorio;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace ApiPeliculas.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoriasController(ICategoriaRepositorio ctRepo, IMapper mapper) : ControllerBase
{
    // GET: api/categorias
    [HttpGet]
    [ProducesResponseType<List<CategoriaDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> LeerCategorias()
    {
        var listaCategorias = await ctRepo.GetCategoriasAsync();
        var listaCategoriasDto = mapper.Map<List<CategoriaDto>>(listaCategorias);
        return Ok(listaCategoriasDto);
    }

    // GET: api/categorias/5
    [HttpGet("{categoriaId:int}", Name = "LeerCategoria")]
    [ProducesResponseType<CategoriaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> LeerCategoria(int categoriaId)
    {
        var itemCategoria = await ctRepo.GetCategoriaAsync(categoriaId);
        if (itemCategoria is null)
        {
            return NotFound($"No se encontró la categoría con Id {categoriaId}");
        }

        return Ok(mapper.Map<CategoriaDto>(itemCategoria));
    }

    // POST: api/categorias
    [HttpPost]
    [ProducesResponseType<CategoriaDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CrearCategoria([FromBody] CrearCategoriaDto crearCategoriaDto)
    {
        // Con [ApiController], si el DTO no es válido se responde 400 automáticamente.
        if (await ctRepo.ExisteCategoriaAsync(crearCategoriaDto.Nombre))
        {
            ModelState.AddModelError("Nombre", "La categoría ya existe");
            return Conflict(ModelState);
        }

        var categoria = mapper.Map<Categoria>(crearCategoriaDto);
        if (!await ctRepo.CrearCategoriaAsync(categoria))
        {
            ModelState.AddModelError("", $"Algo salió mal guardando el registro {categoria.Nombre}");
            return StatusCode(StatusCodes.Status500InternalServerError, ModelState);
        }

        var categoriaDto = mapper.Map<CategoriaDto>(categoria);
        return CreatedAtRoute("LeerCategoria", new { categoriaId = categoria.Id }, categoriaDto);
    }

    // PUT: api/categorias/5  (reemplaza la categoría completa)
    [HttpPut("{categoriaId:int}", Name = "ActualizarPutCategoria")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ActualizarPutCategoria(int categoriaId, [FromBody] CategoriaDto categoriaDto)
    {
        if (categoriaId != categoriaDto.Id)
        {
            return BadRequest("El Id de la ruta no coincide con el Id del cuerpo");
        }

        if (!await ctRepo.ExisteCategoriaAsync(categoriaId))
        {
            return NotFound($"No se encontró la categoría con Id {categoriaId}");
        }

        if (await ctRepo.ExisteCategoriaAsync(categoriaDto.Nombre, categoriaId))
        {
            ModelState.AddModelError("Nombre", "Ya existe otra categoría con ese nombre");
            return Conflict(ModelState);
        }

        var categoria = mapper.Map<Categoria>(categoriaDto);
        if (!await ctRepo.ActualizarCategoriaAsync(categoria))
        {
            ModelState.AddModelError("", $"Algo salió mal actualizando el registro {categoria.Nombre}");
            return StatusCode(StatusCodes.Status500InternalServerError, ModelState);
        }

        return NoContent();
    }

    // PATCH: api/categorias/5  (actualización parcial: solo el nombre)
    [HttpPatch("{categoriaId:int}", Name = "ActualizarPatchCategoria")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ActualizarPatchCategoria(int categoriaId, [FromBody] CrearCategoriaDto categoriaDto)
    {
        var categoriaExistente = await ctRepo.GetCategoriaAsync(categoriaId);
        if (categoriaExistente is null)
        {
            return NotFound($"No se encontró la categoría con Id {categoriaId}");
        }

        if (await ctRepo.ExisteCategoriaAsync(categoriaDto.Nombre, categoriaId))
        {
            ModelState.AddModelError("Nombre", "Ya existe otra categoría con ese nombre");
            return Conflict(ModelState);
        }

        categoriaExistente.Nombre = categoriaDto.Nombre;
        if (!await ctRepo.ActualizarCategoriaAsync(categoriaExistente))
        {
            ModelState.AddModelError("", $"Algo salió mal actualizando el registro {categoriaExistente.Nombre}");
            return StatusCode(StatusCodes.Status500InternalServerError, ModelState);
        }

        return NoContent();
    }

    // DELETE: api/categorias/5
    [HttpDelete("{categoriaId:int}", Name = "BorrarCategoria")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> BorrarCategoria(int categoriaId)
    {
        var categoria = await ctRepo.GetCategoriaAsync(categoriaId);
        if (categoria is null)
        {
            return NotFound($"No se encontró la categoría con Id {categoriaId}");
        }

        if (!await ctRepo.BorrarCategoriaAsync(categoria))
        {
            ModelState.AddModelError("", $"Algo salió mal borrando el registro {categoria.Nombre}");
            return StatusCode(StatusCodes.Status500InternalServerError, ModelState);
        }

        return NoContent();
    }
}
