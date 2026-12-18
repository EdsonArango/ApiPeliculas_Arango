using System.ComponentModel.DataAnnotations;

namespace Front_End_Categorias.Models.Dtos;

// Mismo contrato que el CategoriaDto del API (Taller 2)
public class CategoriaDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [MaxLength(100, ErrorMessage = "El número máximo de caracteres es 100")]
    public string Nombre { get; set; } = string.Empty;

    [Display(Name = "Fecha de creación")]
    public DateTime FechaCreacion { get; set; }
}
