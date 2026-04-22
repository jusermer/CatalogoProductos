using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio de productos.
/// Maneja el acceso a datos de la entidad Product utilizando Entity Framework Core.
/// </summary>
public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    // ==================== CONSULTAS (READ) ====================

    /// <summary>
    /// Obtiene todos los productos del catálogo.
    /// </summary>
    /// <returns>Lista de productos. Si no hay productos, retorna una colección vacía.</returns>
    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        return await _context.Products
            .AsNoTracking()
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    /// <summary>
    /// Obtiene un producto por su identificador único.
    /// </summary>
    /// <param name="id">Identificador del producto.</param>
    /// <returns>Producto encontrado o null si no existe.</returns>
    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    /// <summary>
    /// Obtiene un producto por su SKU único.
    /// </summary>
    /// <param name="sku">SKU del producto (no distingue mayúsculas/minúsculas).</param>
    /// <returns>Producto encontrado o null si no existe.</returns>
    public async Task<Product?> GetBySkuAsync(string sku)
    {
        if (string.IsNullOrWhiteSpace(sku))
            return null;

        // Normalizamos el SKU a mayúsculas para búsqueda consistente
        var normalizedSku = sku.Trim().ToUpper();

        return await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Sku == normalizedSku);
    }

    /// <summary>
    /// Obtiene productos por nombre (búsqueda parcial).
    /// </summary>
    /// <param name="name">Nombre del producto (no distingue mayúsculas/minúsculas).</param>
    /// <returns>Lista de productos que coinciden con el nombre.</returns>
    public async Task<IEnumerable<Product>> GetByNameAsync(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Enumerable.Empty<Product>();

        var normalizedName = name.Trim().ToLower();

        return await _context.Products
            .AsNoTracking()
            .Where(p => p.Name.ToLower().Contains(normalizedName))
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    // ==================== COMANDOS (CREATE, UPDATE, DELETE) ====================

    /// <summary>
    /// Agrega un nuevo producto al catálogo.
    /// </summary>
    /// <param name="product">Producto a agregar.</param>
    /// <returns>Producto creado con el Id generado por la base de datos.</returns>
    public async Task<Product> AddAsync(Product product)
    {
        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();
        return product;
    }

    /// <summary>
    /// Actualiza un producto existente.
    /// </summary>
    /// <param name="product">Producto con los datos actualizados.</param>
    public async Task UpdateAsync(Product product)
    {
        _context.Products.Update(product);
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Elimina un producto del catálogo.
    /// </summary>
    /// <param name="id">Identificador del producto a eliminar.</param>
    public async Task DeleteAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product != null)
        {
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }
    }

    // ==================== VALIDACIONES ====================

    /// <summary>
    /// Verifica si existe un producto con el SKU especificado.
    /// </summary>
    /// <param name="sku">SKU del producto.</param>
    /// <returns>True si existe, false en caso contrario.</returns>
    public async Task<bool> SkuExistsAsync(string sku)
    {
        if (string.IsNullOrWhiteSpace(sku))
            return false;

        // Normalizamos el SKU a mayúsculas para búsqueda consistente
        var normalizedSku = sku.Trim().ToUpper();

        return await _context.Products
            .AnyAsync(p => p.Sku == normalizedSku);
    }

    /// <summary>
    /// Verifica si existe otro producto con el mismo SKU (útil para validar en actualizaciones).
    /// </summary>
    /// <param name="sku">SKU a verificar.</param>
    /// <param name="excludeId">ID del producto a excluir de la búsqueda.</param>
    /// <returns>True si existe otro producto con ese SKU, false en caso contrario.</returns>
    public async Task<bool> SkuExistsAsync(string sku, int excludeId)
    {
        if (string.IsNullOrWhiteSpace(sku))
            return false;

        // Normalizamos el SKU a mayúsculas para búsqueda consistente
        var normalizedSku = sku.Trim().ToUpper();

        return await _context.Products
            .AnyAsync(p => p.Sku == normalizedSku && p.Id != excludeId);
    }
}
