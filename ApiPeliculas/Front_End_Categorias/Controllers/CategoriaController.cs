using Front_End_Categorias.Models.Dtos;
using Front_End_Categorias.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace Front_End_Categorias.Controllers;

public class CategoriaController(ICategoriaServicio api) : Controller
{
    // GET /Categoria
    public async Task<IActionResult> Index()
    {
        try
        {
            var categorias = await api.LeerCategoriasAsync();
            return View(categorias);
        }
        catch (HttpRequestException)
        {
            ViewData["Error"] = "No se pudo conectar con el API. Verifique que ApiPeliculas esté en ejecución.";
            return View(new List<CategoriaDto>());
        }
    }

    // GET /Categoria/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var categoria = await api.LeerCategoriaPorIdAsync(id);
        return categoria is null ? NotFound() : View(categoria);
    }

    // GET /Categoria/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST /Categoria/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CrearCategoriaDto crearCategoriaDto)
    {
        if (!ModelState.IsValid)
        {
            return View(crearCategoriaDto);
        }

        var resultado = await api.CrearAsync(crearCategoriaDto);
        if (!resultado.Exito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje!);
            return View(crearCategoriaDto);
        }

        TempData["Mensaje"] = $"Categoría \"{crearCategoriaDto.Nombre}\" registrada.";
        return RedirectToAction(nameof(Index));
    }

    // GET /Categoria/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var categoria = await api.LeerCategoriaPorIdAsync(id);
        return categoria is null ? NotFound() : View(categoria);
    }

    // POST /Categoria/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CategoriaDto categoriaDto)
    {
        if (id != categoriaDto.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(categoriaDto);
        }

        var resultado = await api.ActualizarAsync(id, categoriaDto);
        if (!resultado.Exito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje!);
            return View(categoriaDto);
        }

        TempData["Mensaje"] = $"Categoría \"{categoriaDto.Nombre}\" actualizada.";
        return RedirectToAction(nameof(Index));
    }

    // GET /Categoria/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var categoria = await api.LeerCategoriaPorIdAsync(id);
        return categoria is null ? NotFound() : View(categoria);
    }

    // POST /Categoria/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var resultado = await api.EliminarAsync(id);
        if (resultado.Exito)
        {
            TempData["Mensaje"] = "Categoría eliminada.";
        }
        else
        {
            TempData["Error"] = resultado.Mensaje;
        }

        return RedirectToAction(nameof(Index));
    }
}
