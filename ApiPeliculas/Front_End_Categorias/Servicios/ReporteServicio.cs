using Microsoft.Reporting.NETCore;
using Front_End_Categorias.Models.Dtos;

namespace Front_End_Categorias.Servicios;

public record FormatoReporte(string Motor, string MimeType, string Extension);

public class ReporteServicio
{
    private static readonly Dictionary<string, FormatoReporte> Formatos = new()
    {
        ["pdf"] = new("PDF", "application/pdf", "pdf"),
        ["excel"] = new("EXCELOPENXML", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "xlsx")
    };

    public static bool FormatoValido(string formato) => Formatos.ContainsKey(formato);

    public (byte[] Contenido, FormatoReporte Formato) GenerarReporteCategorias(
        IEnumerable<CategoriaDto> categorias, string titulo, string filtro, string formato)
    {
        var ruta = Path.Combine(AppContext.BaseDirectory, "Reportes", "ReporteCategorias.rdlc");
        using var definicion = File.OpenRead(ruta);

        var reporte = new LocalReport();
        reporte.LoadReportDefinition(definicion);

        // El nombre "DSCategorias" debe coincidir exactamente con el DataSet del .rdlc
        reporte.DataSources.Add(new ReportDataSource("DSCategorias", categorias));

        reporte.SetParameters(new[]
        {
            new ReportParameter("Titulo", titulo),
            new ReportParameter("Filtro", filtro)
        });

        var info = Formatos[formato];
        return (reporte.Render(info.Motor), info);
    }
}
