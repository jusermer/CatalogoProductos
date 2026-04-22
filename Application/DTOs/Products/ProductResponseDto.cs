namespace Application.DTOs.Products;

/// <summary>
/// DTO para respuestas que incluyen datos de productos.
/// </summary>
public class ProductResponseDto
{
    /// <summary>
    /// Identificador único del producto.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Nombre del producto.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// SKU único del producto.
    /// </summary>
    public string Sku { get; set; } = string.Empty;

    /// <summary>
    /// Precio del producto.
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Cantidad en stock.
    /// </summary>
    public int Stock { get; set; }

    /// <summary>
    /// Categoría del producto.
    /// </summary>
    public string Category { get; set; } = string.Empty;
}
