using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Auth;

/// <summary>
/// DTO para solicitudes de validación de token.
/// </summary>
public class ValidateTokenRequestDto
{
    /// <summary>
    /// Token JWT a validar.
    /// </summary>
    [Required(ErrorMessage = "El token es requerido")]
    public string Token { get; set; } = string.Empty;
}
