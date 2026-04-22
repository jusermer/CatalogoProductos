using Application.DTOs.Auth;

namespace Application.Services.Interfaces;

/// <summary>
/// Define el contrato para el servicio de autenticación.
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Autentica un usuario en el sistema.
    /// </summary>
    /// <param name="request">Credenciales del usuario (email y contraseña).</param>
    /// <returns>Token JWT y datos básicos del usuario si las credenciales son válidas.</returns>
    /// <exception cref="Domain.Exceptions.InvalidCredentialsException">
    /// Si el email o contraseña son incorrectos.
    /// </exception>
    Task<LoginResponseDto> LoginAsync(LoginRequestDto request);

    /// <summary>
    /// Valida si un token JWT es válido.
    /// </summary>
    /// <param name="token">Token JWT a validar.</param>
    /// <returns>True si el token es válido, false en caso contrario.</returns>
    Task<bool> ValidateTokenAsync(string token);
}
