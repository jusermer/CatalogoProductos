
using Application.DTOs.Auth;
using Application.Services.Interfaces;
using Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

/// <summary>
/// Controlador de autenticación.
/// Maneja las operaciones de login y validación de usuarios.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    /// <summary>
    /// Autentica un usuario y retorna un token JWT.
    /// </summary>
    /// <param name="request">Credenciales del usuario (email y contraseña)</param>
    /// <returns>Token JWT y datos del usuario si la autenticación es exitosa</returns>
    /// <response code="200">Login exitoso, retorna token JWT</response>
    /// <response code="400">Datos de entrada inválidos</response>
    /// <response code="401">Credenciales incorrectas</response>
    /// <response code="500">Error interno del servidor</response>
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        try
        {
            _logger.LogInformation("Intento de login para el usuario: {Email}", request.Email);

            var response = await _authService.LoginAsync(request);

            _logger.LogInformation("Login exitoso para el usuario: {Email}", request.Email);

            return Ok(response);
        }
        catch (InvalidCredentialsException ex)
        {
            _logger.LogWarning("Credenciales inválidas para: {Email}", request.Email);
            return Unauthorized(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Credenciales inválidas",
                Detail = ex.Message,
                Instance = HttpContext.Request.Path
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inesperado durante el login de: {Email}", request.Email);
            return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Error interno del servidor",
                Detail = "Ha ocurrido un error inesperado. Por favor, intente nuevamente.",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Valida si un token JWT es válido.
    /// </summary>
    /// <param name="request">Objeto con el token JWT a validar</param>
    /// <returns>Estado de validación del token</returns>
    /// <response code="200">Token válido</response>
    /// <response code="400">Token inválido o expirado</response>
    [HttpPost("validate-token")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ValidateToken([FromBody] ValidateTokenRequestDto request)
    {
        try
        {
            var isValid = await _authService.ValidateTokenAsync(request.Token);

            if (isValid)
            {
                return Ok(new { isValid = true, message = "Token válido" });
            }

            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Token inválido",
                Detail = "El token proporcionado no es válido o ha expirado",
                Instance = HttpContext.Request.Path
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al validar token");
            return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Error al validar token",
                Detail = "Ha ocurrido un error inesperado",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Endpoint de health check para verificar que el servicio de autenticación está funcionando.
    /// </summary>
    /// <returns>Estado del servicio</returns>
    /// <response code="200">Servicio funcionando correctamente</response>
    [HttpGet("health")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public IActionResult HealthCheck()
    {
        return Ok(new
        {
            status = "healthy",
            service = "AuthService",
            timestamp = DateTime.UtcNow
        });
    }
}
