using Application.DTOs.Auth;

namespace Application.Services.Interfaces;

/// <summary>
/// Servicio de autenticación de usuarios.
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Autentica un usuario y genera un token JWT.
    /// </summary>
    /// <param name="request">Credenciales del usuario.</param>
    /// <returns>Token JWT y datos del usuario.</returns>
    Task<LoginResponseDto> LoginAsync(LoginRequestDto request);

    /// <summary>
    /// Valida si un token JWT es válido.
    /// </summary>
    /// <param name="token">Token a validar.</param>
    /// <returns>True si el token es válido, False en caso contrario.</returns>
    Task<bool> ValidateTokenAsync(string token);
}
