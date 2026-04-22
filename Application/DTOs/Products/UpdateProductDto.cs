using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Products;

/// <summary>
/// DTO para actualizar un producto existente.
/// </summary>
public class UpdateProductDto
{
    /// <summary>
    /// Nombre del producto.
    /// </summary>
    [Required(ErrorMessage = "El nombre es requerido")]
    [StringLength(200, ErrorMessage = "El nombre no puede exceder 200 caracteres")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// SKU único del producto.
    /// </summary>
    [Required(ErrorMessage = "El SKU es requerido")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "El SKU debe tener entre 3 y 50 caracteres")]
    public string Sku { get; set; } = string.Empty;

    /// <summary>
    /// Precio del producto.
    /// </summary>
    [Required(ErrorMessage = "El precio es requerido")]
    [Range(0, double.MaxValue, ErrorMessage = "El precio no puede ser negativo")]
    public decimal Price { get; set; }

    /// <summary>
    /// Cantidad en stock.
    /// </summary>
    [Required(ErrorMessage = "El stock es requerido")]
    [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo")]
    public int Stock { get; set; }

    /// <summary>
    /// Categoría del producto.
    /// </summary>
    [Required(ErrorMessage = "La categoría es requerida")]
    [StringLength(100, ErrorMessage = "La categoría no puede exceder 100 caracteres")]
    public string Category { get; set; } = string.Empty;
}
