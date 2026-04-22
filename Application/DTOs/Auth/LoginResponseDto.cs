namespace Application.DTOs.Auth;

/// <summary>
/// DTO para respuesta de inicio de sesión exitoso.
/// </summary>
public class LoginResponseDto
{
    /// <summary>
    /// Token JWT para autenticación.
    /// </summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// Correo electrónico del usuario.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Identificador único del usuario.
    /// </summary>
    public int Id { get; set; }
}
