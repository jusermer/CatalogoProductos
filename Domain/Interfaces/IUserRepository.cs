using Domain.Entities;

namespace Domain.Interfaces;

/// <summary>
/// Repositorio para gestión de usuarios en la base de datos.
/// </summary>
public interface IUserRepository
{
    /// <summary>
    /// Obtiene un usuario por su email.
    /// </summary>
    /// <param name="email">Email del usuario.</param>
    /// <returns>Usuario encontrado o null si no existe.</returns>
    Task<User?> GetByEmailAsync(string email);

    /// <summary>
    /// Agrega un nuevo usuario a la base de datos.
    /// </summary>
    /// <param name="user">Usuario a agregar.</param>
    Task AddAsync(User user);

    /// <summary>
    /// Verifica si existe un usuario con el email especificado.
    /// </summary>
    /// <param name="email">Email a verificar.</param>
    /// <returns>True si existe, False en caso contrario.</returns>
    Task<bool> ExistsAsync(string email);
}
