using Application.DTOs.Products;
using Application.Services.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

/// <summary>
/// Servicio de gestión de productos del catálogo.
/// Proporciona operaciones CRUD para productos.
/// </summary>
public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    /// <summary>
    /// Inicializa una nueva instancia de <see cref="ProductService"/>.
    /// </summary>
    /// <param name="productRepository">Repositorio de productos.</param>
    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    /// <summary>
    /// Obtiene todos los productos del catálogo.
    /// </summary>
    /// <returns>Colección de productos en formato DTO.</returns>
    public async Task<IEnumerable<ProductResponseDto>> GetAllProductsAsync()
    {
        var products = await _productRepository.GetAllAsync();
        return products.Select(MapToResponseDto);
    }

    /// <summary>
    /// Obtiene un producto por su identificador único.
    /// </summary>
    /// <param name="id">Identificador del producto.</param>
    /// <returns>Producto encontrado o null si no existe.</returns>
    public async Task<ProductResponseDto?> GetProductByIdAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        return product != null ? MapToResponseDto(product) : null;
    }

    /// <summary>
    /// Obtiene un producto por su SKU único.
    /// </summary>
    /// <param name="sku">SKU del producto.</param>
    /// <returns>Producto encontrado o null si no existe.</returns>
    public async Task<ProductResponseDto?> GetProductBySkuAsync(string sku)
    {
        var product = await _productRepository.GetBySkuAsync(sku);
        return product != null ? MapToResponseDto(product) : null;
    }

    /// <summary>
    /// Busca productos por nombre (búsqueda parcial).
    /// </summary>
    /// <param name="name">Nombre del producto a buscar.</param>
    /// <returns>Colección de productos que coinciden con el nombre.</returns>
    public async Task<IEnumerable<ProductResponseDto>> SearchByNameAsync(string name)
    {
        var products = await _productRepository.GetByNameAsync(name);
        return products.Select(MapToResponseDto);
    }

    /// <summary>
    /// Crea un nuevo producto en el catálogo.
    /// </summary>
    /// <param name="createDto">Datos del producto a crear.</param>
    /// <returns>Producto creado con su identificador asignado.</returns>
    /// <exception cref="InvalidOperationException">Se lanza si el SKU ya existe.</exception>
    public async Task<ProductResponseDto> CreateProductAsync(CreateProductDto createDto)
    {
        // Validar que el SKU no exista
        if (await _productRepository.SkuExistsAsync(createDto.Sku))
        {
            throw new InvalidOperationException($"Ya existe un producto con el SKU '{createDto.Sku}'");
        }

        var product = new Product(
            createDto.Name,
            createDto.Sku,
            createDto.Price,
            createDto.Stock,
            createDto.Category
        );

        await _productRepository.AddAsync(product);
        return MapToResponseDto(product);
    }

    /// <summary>
    /// Actualiza un producto existente.
    /// </summary>
    /// <param name="id">Identificador del producto a actualizar.</param>
    /// <param name="updateDto">Datos actualizados del producto.</param>
    /// <returns>True si la actualización fue exitosa, false si el producto no existe.</returns>
    /// <exception cref="InvalidOperationException">Se lanza si el SKU ya está en uso por otro producto.</exception>
    public async Task<bool> UpdateProductAsync(int id, UpdateProductDto updateDto)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product == null)
            return false;

        // Validar que el SKU no esté en uso por otro producto
        if (await _productRepository.SkuExistsAsync(updateDto.Sku, id))
        {
            throw new InvalidOperationException($"Ya existe otro producto con el SKU '{updateDto.Sku}'");
        }

        product.SetName(updateDto.Name);
        product.SetSku(updateDto.Sku);
        product.SetPrice(updateDto.Price);
        product.SetStock(updateDto.Stock);
        product.SetCategory(updateDto.Category);

        await _productRepository.UpdateAsync(product);
        return true;
    }

    /// <summary>
    /// Elimina un producto del catálogo.
    /// </summary>
    /// <param name="id">Identificador del producto a eliminar.</param>
    /// <returns>True si la eliminación fue exitosa, false si el producto no existe.</returns>
    public async Task<bool> DeleteProductAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product == null)
            return false;

        await _productRepository.DeleteAsync(id);
        return true;
    }

    /// <summary>
    /// Convierte una entidad <see cref="Product"/> a <see cref="ProductResponseDto"/>.
    /// </summary>
    /// <param name="product">Entidad de producto a convertir.</param>
    /// <returns>DTO de respuesta con los datos del producto.</returns>
    private static ProductResponseDto MapToResponseDto(Product product)
    {
        return new ProductResponseDto
        {
            Id = product.Id,
            Name = product.Name,
            Sku = product.Sku,
            Price = product.Price,
            Stock = product.Stock,
            Category = product.Category
        };
    }
}
