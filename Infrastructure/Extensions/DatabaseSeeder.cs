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
    /// Inicializa la base de datos con usuarios de prueba.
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
                // Usuario 1: admin@test.com / Password123
                new Domain.Entities.User(
                    email: "admin@test.com",
                    passwordHash: BCrypt.Net.BCrypt.HashPassword("Test123")
                ),

            };

            // Agregar usuarios a la base de datos
            await context.Users.AddRangeAsync(users);
            await context.SaveChangesAsync();

            logger.LogInformation("✅ Usuarios de prueba creados exitosamente:");
            logger.LogInformation("   - admin@test.com / Password123");
            logger.LogInformation("   - user@test.com / Test1234");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "❌ Error al crear usuarios de prueba.");
            throw;
        }
    }
}
