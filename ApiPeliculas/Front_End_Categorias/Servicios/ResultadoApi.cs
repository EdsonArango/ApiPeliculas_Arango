namespace Front_End_Categorias.Servicios;

// Resultado de una operación de escritura en el API: éxito o mensaje de error
public record ResultadoApi(bool Exito, string? Mensaje = null);
