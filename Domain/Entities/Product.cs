namespace Domain.Entities;

/// <summary>
/// Representa un producto del catálogo.
/// </summary>
public class Product
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Sku { get; private set; } = string.Empty;
    public decimal Price { get; private set; } = 0;
    public int Stock { get; private set; } = 0;
    public string Category { get; private set; } = string.Empty;

    // Constructor privado para Entity Framework
    private Product() { }

    /// <summary>
    /// Crea un nuevo producto con validación de datos.
    /// El Id será asignado automáticamente por la base de datos (autoincremental).
    /// </summary>
    /// <param name="name">Nombre del producto.</param>
    /// <param name="sku">SKU único del producto.</param>
    /// <param name="price">Precio del producto (>= 0).</param>
    /// <param name="stock">Cantidad en stock del producto (>= 0).</param>
    /// <param name="category">Categoría del producto.</param>
    public Product(
        string name,
        string sku,
        decimal price,
        int stock,
        string category)
    {
        SetName(name);
        SetSku(sku);
        SetPrice(price);
        SetStock(stock);  // Valida stock >= 0
        SetCategory(category);
    }



    /// <summary>
    /// Establece el nombre del producto con validación.
    /// </summary>
    /// <exception cref="ArgumentException">Se lanza si el nombre es inválido o vacío.</exception>
    public void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("El nombre es requerido", nameof(name));

        if (name.Length > 200)
            throw new ArgumentException("El nombre no puede exceder 200 caracteres", nameof(name));

        Name = name.Trim();
    }

    /// <summary>
    /// Establece el SKU del producto con validación y normalización.
    /// El SKU se normaliza a MAYÚSCULAS y sin espacios.
    /// </summary>
    /// <exception cref="ArgumentException">Se lanza si el SKU es inválido o vacío.</exception>
    public void SetSku(string sku)
    {
        if (string.IsNullOrWhiteSpace(sku))
            throw new ArgumentException("El SKU es requerido", nameof(sku));

        // Normalizar: MAYÚSCULAS, sin espacios extra, reemplazar espacios con guiones
        var skuNormalizado = sku.Trim().ToUpper().Replace(" ", "-");

        if (skuNormalizado.Length < 3)
            throw new ArgumentException("El SKU debe tener al menos 3 caracteres", nameof(sku));

        Sku = skuNormalizado;
    }

    /// <summary>
    /// Establece el precio del producto con validación.
    /// </summary>
    /// <exception cref="ArgumentException">Se lanza si el precio es negativo.</exception>
    public void SetPrice(decimal price)
    {
        if (price < 0)
            throw new ArgumentException("El precio no puede ser negativo", nameof(price));

        Price = price;
    }

    /// <summary>
    /// Establece el stock del producto con validación.
    /// </summary>
    /// <exception cref="ArgumentException">Se lanza si el stock es negativo.</exception>
    public void SetStock(int stock)
    {
        if (stock < 0)
            throw new ArgumentException("El stock no puede ser negativo", nameof(stock));

        Stock = stock;
    }

    /// <summary>
    /// Establece la categoría del producto con validación.
    /// </summary>
    /// <exception cref="ArgumentException">Se lanza si la categoría es inválida o vacía.</exception>
    public void SetCategory(string category)
    {
        if (string.IsNullOrWhiteSpace(category))
            throw new ArgumentException("La categoría es requerida", nameof(category));

        if (category.Length > 100)
            throw new ArgumentException("La categoría no puede exceder 100 caracteres", nameof(category));

        Category = category.Trim();
    }

    /// <summary>
    /// Agrega unidades al stock del producto.
    /// </summary>
    /// <param name="cantidad">Cantidad a agregar (debe ser mayor a cero).</param>
    /// <exception cref="ArgumentException">Se lanza si la cantidad es menor o igual a cero.</exception>
    public void AgregarStock(int cantidad)
    {
        if (cantidad <= 0)
            throw new ArgumentException("La cantidad debe ser mayor a cero", nameof(cantidad));

        Stock += cantidad;
    }

    /// <summary>
    /// Quita unidades del stock del producto.
    /// </summary>
    /// <param name="cantidad">Cantidad a quitar (debe ser mayor a cero).</param>
    /// <exception cref="ArgumentException">Se lanza si la cantidad es menor o igual a cero.</exception>
    /// <exception cref="InvalidOperationException">Se lanza si no hay stock suficiente.</exception>
    public void QuitarStock(int cantidad)
    {
        if (cantidad <= 0)
            throw new ArgumentException("La cantidad debe ser mayor a cero", nameof(cantidad));

        if (Stock < cantidad)
            throw new InvalidOperationException($"Stock insuficiente. Disponible: {Stock}, Solicitado: {cantidad}");

        Stock -= cantidad;
    }

    /// <summary>
    /// Indica si el producto está agotado (stock = 0).
    /// </summary>
    public bool EstaAgotado => Stock == 0;
}