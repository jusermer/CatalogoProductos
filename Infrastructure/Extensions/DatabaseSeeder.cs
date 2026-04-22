using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Extensions;

/// <summary>
/// Extensiones para inicializar la base de datos con datos semilla (seed data).
/// </summary>
public static class DatabaseSeeder
{
    /// <summary>
    /// Inicializa la base de datos con usuarios y productos de prueba.
    /// Se ejecuta automáticamente al iniciar la aplicación.
    /// </summary>
    public static async Task SeedDatabaseAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<AppDbContext>>();

        try
        {
            // Asegurar que la base de datos existe
            await context.Database.EnsureCreatedAsync();

            // Seed Users
            await SeedUsersAsync(context, logger);

            // Seed Products
            await SeedProductsAsync(context, logger);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "❌ Error al inicializar datos de prueba.");
            throw;
        }
    }

    private static async Task SeedUsersAsync(AppDbContext context, ILogger logger)
    {
        // Verificar si ya existen usuarios
        if (await context.Users.AnyAsync())
        {
            logger.LogInformation("La base de datos ya contiene usuarios. Seed data omitida.");
            return;
        }

        logger.LogInformation("Creando usuarios de prueba...");

        // Crear usuarios con contraseñas hasheadas
        var users = new[]
        {
            // Usuario 1: admin@test.com / Test123
            new Domain.Entities.User(
                email: "admin@test.com",
                passwordHash: BCrypt.Net.BCrypt.HashPassword("Test123")
            ),
        };

        // Agregar usuarios a la base de datos
        await context.Users.AddRangeAsync(users);
        await context.SaveChangesAsync();

        logger.LogInformation("✅ Usuarios de prueba creados exitosamente:");
        logger.LogInformation("   - admin@test.com / Test123");
    }

    private static async Task SeedProductsAsync(AppDbContext context, ILogger logger)
    {
        // Verificar si ya existen productos
        if (await context.Products.AnyAsync())
        {
            logger.LogInformation("La base de datos ya contiene productos. Seed data omitida.");
            return;
        }

        logger.LogInformation("Creando productos de prueba...");

        // Crear 5 productos de ejemplo de moda
        var products = new[]
        {
            new Domain.Entities.Product(
                name: "Vestido Casual Floral",
                sku: "VES-CAS-001",
                price: 89.99m,
                stock: 25,
                category: "Vestidos"
            ),
            new Domain.Entities.Product(
                name: "Jeans Skinny Azul Oscuro",
                sku: "JEA-SKI-002",
                price: 65.50m,
                stock: 40,
                category: "Pantalones"
            ),
            new Domain.Entities.Product(
                name: "Blusa de Seda Elegante",
                sku: "BLU-SED-003",
                price: 75.00m,
                stock: 30,
                category: "Blusas"
            ),
            new Domain.Entities.Product(
                name: "Chaqueta de Cuero Negro",
                sku: "CHA-CUE-004",
                price: 199.99m,
                stock: 15,
                category: "Chaquetas"
            ),
            new Domain.Entities.Product(
                name: "Zapatos Tacón Alto Beige",
                sku: "ZAP-TAC-005",
                price: 120.00m,
                stock: 20,
                category: "Calzado"
            )
        };

        // Agregar productos a la base de datos
        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();

        logger.LogInformation("✅ Productos de prueba creados exitosamente:");
        logger.LogInformation("   - {Count} productos agregados al catálogo", products.Length);
        foreach (var product in products)
        {
            logger.LogInformation("   - {Sku}: {Name} - ${Price}", product.Sku, product.Name, product.Price);
        }
    }
}
