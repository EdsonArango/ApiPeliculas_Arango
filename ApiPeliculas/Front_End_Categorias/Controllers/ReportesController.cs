using Microsoft.AspNetCore.Mvc;
using Front_End_Categorias.Servicios;

namespace Front_End_Categorias.Controllers;

public class ReportesController(ICategoriaServicio categoriaServicio, ReporteServicio reportes) : Controller
{
    public IActionResult Index(DateTime? desde, DateTime? hasta)
    {
        ViewData["Desde"] = desde?.ToString("yyyy-MM-dd");
        ViewData["Hasta"] = hasta?.ToString("yyyy-MM-dd");
        return View();
    }

    public async Task<IActionResult> Categorias(string formato = "pdf", DateTime? desde = null, DateTime? hasta = null, bool descargar = false)
    {
        formato = formato.ToLowerInvariant();
        if (!ReporteServicio.FormatoValido(formato))
            return BadRequest("Formato no válido. Use pdf o excel.");

        // 1. Obtener todas las categorías desde la API 
        var lista = await categoriaServicio.LeerCategoriasAsync();

        // 2. Filtrar con LINQ por rango de fechas
        var consulta = lista.AsQueryable();
        if (desde.HasValue)
            consulta = consulta.Where(c => c.FechaCreacion.Date >= desde.Value.Date);
        if (hasta.HasValue)
            consulta = consulta.Where(c => c.FechaCreacion.Date <= hasta.Value.Date);

        var categoriasFiltradas = consulta.OrderBy(c => c.Nombre).ToList();

        // 3. Armar texto del filtro para el encabezado
        var filtro = (desde, hasta) switch
        {
            (not null, not null) => $"Desde {desde:dd/MM/yyyy} hasta {hasta:dd/MM/yyyy}",
            (not null, null) => $"Desde {desde:dd/MM/yyyy}",
            (null, not null) => $"Hasta {hasta:dd/MM/yyyy}",
            _ => "Todas las categorías"
        };

        var (contenido, info) = reportes.GenerarReporteCategorias(
            categoriasFiltradas, "Reporte de categorías", filtro, formato);

        if (formato == "pdf" && !descargar)
            return File(contenido, info.MimeType);

        var nombreArchivo = $"ReporteCategorias_{DateTime.Now:yyyyMMdd_HHmm}.{info.Extension}";
        return File(contenido, info.MimeType, nombreArchivo);
    }
}
