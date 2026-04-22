using Application.DTOs.Products;

namespace Application.Services.Interfaces;

/// <summary>
/// Servicio de aplicación para gestión de productos.
/// Coordina la lógica de negocio entre el repositorio y los controladores.
/// </summary>
public interface IProductService
{
    /// <summary>
    /// Obtiene todos los productos del catálogo.
    /// </summary>
    /// <returns>Lista de productos.</returns>
    Task<IEnumerable<ProductResponseDto>> GetAllProductsAsync();

    /// <summary>
    /// Obtiene un producto por su ID.
    /// </summary>
    /// <param name="id">ID del producto.</param>
    /// <returns>Producto encontrado o null si no existe.</returns>
    Task<ProductResponseDto?> GetProductByIdAsync(int id);

    /// <summary>
    /// Obtiene un producto por su SKU.
    /// </summary>
    /// <param name="sku">SKU del producto.</param>
    /// <returns>Producto encontrado o null si no existe.</returns>
    Task<ProductResponseDto?> GetProductBySkuAsync(string sku);

    /// <summary>
    /// Busca productos por nombre (búsqueda parcial).
    /// </summary>
    /// <param name="name">Nombre o parte del nombre a buscar.</param>
    /// <returns>Lista de productos que coinciden.</returns>
    Task<IEnumerable<ProductResponseDto>> SearchByNameAsync(string name);

    /// <summary>
    /// Crea un nuevo producto en el catálogo.
    /// Valida que el SKU sea único antes de crear.
    /// </summary>
    /// <param name="createDto">Datos del producto a crear.</param>
    /// <returns>Producto creado con su ID asignado.</returns>
    /// <exception cref="InvalidOperationException">Si el SKU ya existe.</exception>
    Task<ProductResponseDto> CreateProductAsync(CreateProductDto createDto);

    /// <summary>
    /// Actualiza un producto existente.
    /// Valida que el SKU sea único (excluyendo el producto actual).
    /// </summary>
    /// <param name="id">ID del producto a actualizar.</param>
    /// <param name="updateDto">Nuevos datos del producto.</param>
    /// <returns>True si se actualizó correctamente, False si no se encontró el producto.</returns>
    /// <exception cref="InvalidOperationException">Si el SKU ya existe en otro producto.</exception>
    Task<bool> UpdateProductAsync(int id, UpdateProductDto updateDto);

    /// <summary>
    /// Elimina un producto del catálogo.
    /// </summary>
    /// <param name="id">ID del producto a eliminar.</param>
    /// <returns>True si se eliminó correctamente, False si no se encontró el producto.</returns>
    Task<bool> DeleteProductAsync(int id);
}
