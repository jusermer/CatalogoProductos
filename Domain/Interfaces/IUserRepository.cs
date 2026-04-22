using Domain.Entities;

namespace Domain.Interfaces;

/// <summary>
/// Define el contrato para el repositorio de usuarios.
/// Proporciona operaciones CRUD y consultas específicas para la entidad <see cref="User"/>.
/// </summary>
public interface IUserRepository
{
    /// <summary>
    /// Obtiene un usuario por su identificador único.
    /// </summary>
    Task<User?> GetByIdAsync(int id);

    /// <summary>
    /// Obtiene un usuario por su dirección de correo electrónico.
    /// </summary>
    /// <param name="email">Email del usuario. No distingue mayúsculas/minúsculas.</param>
    Task<User?> GetByEmailAsync(string email);

    /// <summary>
    /// Verifica si existe un usuario con el ID especificado.
    /// </summary>
    Task<bool> ExistsAsync(int id);

    /// <summary>
    /// Verifica si existe un usuario con el email especificado.
    /// </summary>
    Task<bool> EmailExistsAsync(string email);
}
