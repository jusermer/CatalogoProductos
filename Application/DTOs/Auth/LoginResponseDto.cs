namespace Application.DTOs.Auth;

/// <summary>
/// DTO para respuestas de login exitoso.
/// </summary>
public class LoginResponseDto
{
    /// <summary>
    /// Token JWT generado para el usuario.
    /// </summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// Email del usuario autenticado.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// ID del usuario autenticado.
    /// </summary>
    public int Id { get; set; }
}
