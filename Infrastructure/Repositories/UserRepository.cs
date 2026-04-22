using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio de usuarios.
/// Maneja el acceso a datos de la entidad User utilizando Entity Framework Core.
/// </summary>
public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtiene un usuario por su identificador único.
    /// </summary>
    /// <param name="id">Identificador del usuario.</param>
    /// <returns>Usuario encontrado o null si no existe.</returns>
    public async Task<User?> GetByIdAsync(int id)
    {
        return await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    /// <summary>
    /// Obtiene un usuario por su dirección de correo electrónico.
    /// </summary>
    /// <param name="email">Email del usuario. No distingue mayúsculas/minúsculas.</param>
    /// <returns>Usuario encontrado o null si no existe.</returns>
    public async Task<User?> GetByEmailAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return null;

        // Normalizamos el email a minúsculas para búsqueda consistente
        var normalizedEmail = email.ToLower().Trim();

        return await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == normalizedEmail);
    }

    /// <summary>
    /// Verifica si existe un usuario con el ID especificado.
    /// </summary>
    /// <param name="id">Identificador del usuario.</param>
    /// <returns>True si existe, false en caso contrario.</returns>
    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Users
            .AnyAsync(u => u.Id == id);
    }

    /// <summary>
    /// Verifica si existe un usuario con el email especificado.
    /// </summary>
    /// <param name="email">Email del usuario. No distingue mayúsculas/minúsculas.</param>
    /// <returns>True si existe, false en caso contrario.</returns>
    public async Task<bool> EmailExistsAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        // Normalizamos el email a minúsculas para búsqueda consistente
        var normalizedEmail = email.ToLower().Trim();

        return await _context.Users
            .AnyAsync(u => u.Email == normalizedEmail);
    }
}
