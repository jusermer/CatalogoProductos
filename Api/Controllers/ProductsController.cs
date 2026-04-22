using Application.DTOs.Products;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

/// <summary>
/// Controlador de productos.
/// Maneja las operaciones CRUD sobre el catálogo de productos.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(IProductService productService, ILogger<ProductsController> logger)
    {
        _productService = productService;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene todos los productos del catálogo.
    /// </summary>
    /// <returns>Lista de productos</returns>
    /// <response code="200">Lista de productos obtenida exitosamente</response>
    /// <response code="500">Error interno del servidor</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ProductResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAllProducts()
    {
        try
        {
            _logger.LogInformation("Obteniendo todos los productos");

            var products = await _productService.GetAllProductsAsync();

            _logger.LogInformation("Se obtuvieron {Count} productos", products.Count());

            return Ok(products);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener la lista de productos");
            return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Error interno del servidor",
                Detail = "Ha ocurrido un error al obtener los productos",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Obtiene un producto por su identificador.
    /// </summary>
    /// <param name="id">Identificador del producto</param>
    /// <returns>Producto encontrado</returns>
    /// <response code="200">Producto encontrado</response>
    /// <response code="404">Producto no encontrado</response>
    /// <response code="500">Error interno del servidor</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetProductById(int id)
    {
        try
        {
            _logger.LogInformation("Buscando producto con ID: {ProductId}", id);

            var product = await _productService.GetProductByIdAsync(id);

            if (product == null)
            {
                _logger.LogWarning("Producto con ID {ProductId} no encontrado", id);
                return NotFound(new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Producto no encontrado",
                    Detail = $"No existe un producto con el ID {id}",
                    Instance = HttpContext.Request.Path
                });
            }

            _logger.LogInformation("Producto con ID {ProductId} encontrado: {ProductName}", id, product.Name);

            return Ok(product);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener el producto con ID: {ProductId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Error interno del servidor",
                Detail = "Ha ocurrido un error al obtener el producto",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Obtiene un producto por su SKU único.
    /// </summary>
    /// <param name="sku">SKU del producto</param>
    /// <returns>Producto encontrado</returns>
    /// <response code="200">Producto encontrado</response>
    /// <response code="404">Producto no encontrado</response>
    /// <response code="500">Error interno del servidor</response>
    [HttpGet("sku/{sku}")]
    [ProducesResponseType(typeof(ProductResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetProductBySku(string sku)
    {
        try
        {
            _logger.LogInformation("Buscando producto con SKU: {Sku}", sku);

            var product = await _productService.GetProductBySkuAsync(sku);

            if (product == null)
            {
                _logger.LogWarning("Producto con SKU {Sku} no encontrado", sku);
                return NotFound(new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Producto no encontrado",
                    Detail = $"No existe un producto con el SKU '{sku}'",
                    Instance = HttpContext.Request.Path
                });
            }

            _logger.LogInformation("Producto con SKU {Sku} encontrado: {ProductName}", sku, product.Name);

            return Ok(product);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener el producto con SKU: {Sku}", sku);
            return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Error interno del servidor",
                Detail = "Ha ocurrido un error al obtener el producto",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Busca productos por nombre (búsqueda parcial).
    /// </summary>
    /// <param name="name">Nombre o parte del nombre a buscar</param>
    /// <returns>Lista de productos que coinciden con la búsqueda</returns>
    /// <response code="200">Búsqueda exitosa</response>
    /// <response code="500">Error interno del servidor</response>
    [HttpGet("search")]
    [ProducesResponseType(typeof(IEnumerable<ProductResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SearchProducts([FromQuery] string name)
    {
        try
        {
            _logger.LogInformation("Buscando productos con nombre: {Name}", name);

            var products = await _productService.SearchByNameAsync(name);

            _logger.LogInformation("Se encontraron {Count} productos con el nombre '{Name}'", products.Count(), name);

            return Ok(products);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al buscar productos por nombre: {Name}", name);
            return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Error interno del servidor",
                Detail = "Ha ocurrido un error al buscar productos",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Crea un nuevo producto en el catálogo.
    /// </summary>
    /// <param name="createDto">Datos del producto a crear</param>
    /// <returns>Producto creado</returns>
    /// <response code="201">Producto creado exitosamente</response>
    /// <response code="400">Datos de entrada inválidos o SKU duplicado</response>
    /// <response code="500">Error interno del servidor</response>
    [HttpPost]
    [ProducesResponseType(typeof(ProductResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductDto createDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Datos de entrada inválidos al crear producto");
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Creando producto con SKU: {Sku}", createDto.Sku);

            var product = await _productService.CreateProductAsync(createDto);

            _logger.LogInformation("Producto creado exitosamente con ID: {ProductId}", product.Id);

            return CreatedAtAction(
                nameof(GetProductById),
                new { id = product.Id },
                product
            );
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Error de validación al crear producto: {Message}", ex.Message);
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Error de validación",
                Detail = ex.Message,
                Instance = HttpContext.Request.Path
            });
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning("Argumento inválido al crear producto: {Message}", ex.Message);
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Datos inválidos",
                Detail = ex.Message,
                Instance = HttpContext.Request.Path
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear producto");
            return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Error interno del servidor",
                Detail = "Ha ocurrido un error al crear el producto",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Actualiza un producto existente.
    /// </summary>
    /// <param name="id">Identificador del producto a actualizar</param>
    /// <param name="updateDto">Datos actualizados del producto</param>
    /// <returns>Confirmación de actualización</returns>
    /// <response code="200">Producto actualizado exitosamente</response>
    /// <response code="400">Datos de entrada inválidos o SKU duplicado</response>
    /// <response code="404">Producto no encontrado</response>
    /// <response code="500">Error interno del servidor</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductDto updateDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Datos de entrada inválidos al actualizar producto con ID: {ProductId}", id);
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Actualizando producto con ID: {ProductId}", id);

            var updated = await _productService.UpdateProductAsync(id, updateDto);

            if (!updated)
            {
                _logger.LogWarning("Producto con ID {ProductId} no encontrado para actualizar", id);
                return NotFound(new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Producto no encontrado",
                    Detail = $"No existe un producto con el ID {id}",
                    Instance = HttpContext.Request.Path
                });
            }

            _logger.LogInformation("Producto con ID {ProductId} actualizado exitosamente", id);

            return Ok(new { message = "Producto actualizado exitosamente", id });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Error de validación al actualizar producto: {Message}", ex.Message);
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Error de validación",
                Detail = ex.Message,
                Instance = HttpContext.Request.Path
            });
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning("Argumento inválido al actualizar producto: {Message}", ex.Message);
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Datos inválidos",
                Detail = ex.Message,
                Instance = HttpContext.Request.Path
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar producto con ID: {ProductId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Error interno del servidor",
                Detail = "Ha ocurrido un error al actualizar el producto",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Elimina un producto del catálogo.
    /// </summary>
    /// <param name="id">Identificador del producto a eliminar</param>
    /// <returns>Confirmación de eliminación</returns>
    /// <response code="200">Producto eliminado exitosamente</response>
    /// <response code="404">Producto no encontrado</response>
    /// <response code="500">Error interno del servidor</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        try
        {
            _logger.LogInformation("Eliminando producto con ID: {ProductId}", id);

            var deleted = await _productService.DeleteProductAsync(id);

            if (!deleted)
            {
                _logger.LogWarning("Producto con ID {ProductId} no encontrado para eliminar", id);
                return NotFound(new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Producto no encontrado",
                    Detail = $"No existe un producto con el ID {id}",
                    Instance = HttpContext.Request.Path
                });
            }

            _logger.LogInformation("Producto con ID {ProductId} eliminado exitosamente", id);

            return Ok(new { message = "Producto eliminado exitosamente", id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar producto con ID: {ProductId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Error interno del servidor",
                Detail = "Ha ocurrido un error al eliminar el producto",
                Instance = HttpContext.Request.Path
            });
        }
    }
}
