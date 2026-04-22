namespace Application.DTOs.Auth;

/// <summary>
/// DTO para validar un token JWT.
/// </summary>
public class ValidateTokenRequestDto
{
    /// <summary>
    /// Token JWT a validar.
    /// </summary>
    public string Token { get; set; } = string.Empty;
}
