using System.ComponentModel.DataAnnotations;

namespace Front_End_Categorias.Models.Dtos;

public class CrearCategoriaDto
{
    [Required(ErrorMessage = "El nombre es obligatorio")]
    [MaxLength(100, ErrorMessage = "El número máximo de caracteres es 100")]
    public string Nombre { get; set; } = string.Empty;
}
