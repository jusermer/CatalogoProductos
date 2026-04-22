using Domain.Entities;

namespace Domain.Interfaces;

/// <summary>
/// Define el contrato para el repositorio de productos.
/// Proporciona operaciones CRUD y consultas específicas para la entidad <see cref="Product"/>.
/// </summary>
public interface IProductRepository
{
    // ==================== CONSULTAS (READ) ====================

    /// <summary>
    /// Obtiene todos los productos del catálogo.
    /// </summary>
    /// <returns>Lista de productos. Si no hay productos, retorna una colección vacía.</returns>
    Task<IEnumerable<Product>> GetAllAsync();

    /// <summary>
    /// Obtiene un producto por su identificador único.
    /// </summary>
    /// <param name="id">Identificador del producto.</param>
    /// <returns>Producto encontrado o null si no existe.</returns>
    Task<Product?> GetByIdAsync(int id);

    /// <summary>
    /// Obtiene un producto por su SKU único.
    /// </summary>
    /// <param name="sku">SKU del producto (no distingue mayúsculas/minúsculas).</param>
    /// <returns>Producto encontrado o null si no existe.</returns>
    Task<Product?> GetBySkuAsync(string sku);

    /// <summary>
    /// Obtiene productos por nombre (búsqueda parcial).
    /// </summary>
    /// <param name="name">Nombre del producto (no distingue mayúsculas/minúsculas).</param>
    /// <returns>Lista de productos que coinciden con el nombre.</returns>
    Task<IEnumerable<Product>> GetByNameAsync(string name);

    // ==================== COMANDOS (CREATE, UPDATE, DELETE) ====================

    /// <summary>
    /// Agrega un nuevo producto al catálogo.
    /// </summary>
    /// <param name="product">Producto a agregar.</param>
    /// <returns>Producto creado con el Id generado por la base de datos.</returns>
    Task<Product> AddAsync(Product product);

    /// <summary>
    /// Actualiza un producto existente.
    /// </summary>
    /// <param name="product">Producto con los datos actualizados.</param>
    Task UpdateAsync(Product product);

    /// <summary>
    /// Elimina un producto del catálogo.
    /// </summary>
    /// <param name="id">Identificador del producto a eliminar.</param>
    Task DeleteAsync(int id);

    // ==================== VALIDACIONES ====================

    /// <summary>
    /// Verifica si existe un producto con el SKU especificado.
    /// </summary>
    /// <param name="sku">SKU del producto.</param>
    /// <returns>True si existe, false en caso contrario.</returns>
    Task<bool> SkuExistsAsync(string sku);

    /// <summary>
    /// Verifica si existe otro producto con el mismo SKU (útil para validar en actualizaciones).
    /// </summary>
    /// <param name="sku">SKU a verificar.</param>
    /// <param name="excludeId">ID del producto a excluir de la búsqueda.</param>
    /// <returns>True si existe otro producto con ese SKU, false en caso contrario.</returns>
    Task<bool> SkuExistsAsync(string sku, int excludeId);
}