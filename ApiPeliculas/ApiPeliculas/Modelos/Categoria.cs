using System.ComponentModel.DataAnnotations;

namespace ApiPeliculas.Modelos;

public class Categoria
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    public DateTime FechaCreacion { get; set; }
}
