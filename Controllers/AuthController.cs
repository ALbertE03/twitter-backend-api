using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TwitterBackend.DTOs;
using TwitterBackend.Services;

namespace TwitterBackend.Controllers;

/// <summary>
/// Controller para gestionar la autenticación y autorización de usuarios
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
    /// Inicia sesión de un usuario existente
    /// </summary>
    /// <param name="loginRequest">Datos de inicio de sesión (email y contraseña)</param>
    /// <returns>Token JWT y información del usuario</returns>
    /// <response code="200">Inicio de sesión exitoso</response>
    /// <response code="400">Datos de entrada inválidos</response>
    /// <response code="401">Credenciales incorrectas</response>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponseDto), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginRequestDto loginRequest)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var ipAddress = GetIpAddress();
        var result = await _authService.LoginAsync(loginRequest, ipAddress);

        if (result == null)
        {
            return Unauthorized(new { message = "Invalid email or password" });
        }

        SetRefreshTokenCookie(result.RefreshToken);
        return Ok(result);
    }

    /// <summary>
    /// Registra un nuevo usuario en el sistema
    /// </summary>
    /// <param name="registerRequest">Datos de registro del usuario</param>
    /// <returns>Token JWT y información del usuario creado</returns>
    /// <response code="201">Usuario registrado exitosamente</response>
    /// <response code="400">Datos inválidos o email/username ya en uso</response>
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponseDto), 201)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterRequestDto registerRequest)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if (!await _authService.IsEmailAvailableAsync(registerRequest.Email))
        {
            return BadRequest(new { message = "Email is already taken" });
        }

        if (!await _authService.IsUsernameAvailableAsync(registerRequest.Username))
        {
            return BadRequest(new { message = "Username is already taken" });
        }

        var ipAddress = GetIpAddress();
        var result = await _authService.RegisterAsync(registerRequest, ipAddress);

        if (result == null)
        {
            return BadRequest(new { message = "Registration failed" });
        }

        SetRefreshTokenCookie(result.RefreshToken);
        return CreatedAtAction(nameof(Register), result);
    }

    /// <summary>
    /// Renueva el token JWT usando el refresh token
    /// </summary>
    /// <param name="request">Request con el refresh token (opcional, se puede usar cookie)</param>
    /// <returns>Nuevo token JWT</returns>
    /// <response code="200">Token renovado exitosamente</response>
    /// <response code="400">Refresh token requerido</response>
    /// <response code="401">Refresh token inválido</response>
    [HttpPost("refresh-token")]
    [ProducesResponseType(typeof(AuthResponseDto), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<AuthResponseDto>> RefreshToken([FromBody] RefreshTokenRequestDto? request)
    {
        var refreshToken = request?.RefreshToken ?? Request.Cookies["refreshToken"];

        if (string.IsNullOrEmpty(refreshToken))
        {
            return BadRequest(new { message = "Refresh token is required" });
        }

        var ipAddress = GetIpAddress();
        var result = await _authService.RefreshTokenAsync(refreshToken, ipAddress);

        if (result == null)
        {
            return Unauthorized(new { message = "Invalid refresh token" });
        }

        SetRefreshTokenCookie(result.RefreshToken);
        return Ok(result);
    }

    /// <summary>
    /// Revoca un refresh token específico (requiere autenticación)
    /// </summary>
    /// <param name="request">Request con el refresh token a revocar</param>
    /// <returns>Confirmación de revocación</returns>
    /// <response code="200">Token revocado exitosamente</response>
    /// <response code="400">Datos inválidos</response>
    /// <response code="401">No autorizado</response>
    [HttpPost("revoke-token")]
    [Authorize]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> RevokeToken([FromBody] RefreshTokenRequestDto? request)
    {
        var refreshToken = request?.RefreshToken ?? Request.Cookies["refreshToken"];

        if (string.IsNullOrEmpty(refreshToken))
        {
            return BadRequest(new { message = "Refresh token is required" });
        }

        var ipAddress = GetIpAddress();
        var result = await _authService.RevokeTokenAsync(refreshToken, ipAddress);

        if (!result)
        {
            return BadRequest(new { message = "Invalid refresh token" });
        }

        Response.Cookies.Delete("refreshToken");
        return Ok(new { message = "Token revoked successfully" });
    }


    /// <summary>
    /// Cierra sesión del usuario actual
    /// </summary>
    /// <returns>Confirmación de cierre de sesión</returns>
    /// <response code="200">Sesión cerrada exitosamente</response>
    [HttpPost("logout")]
    [ProducesResponseType(200)]
    public async Task<IActionResult> Logout()
    {
        var userId = GetCurrentUserId();
        var refreshToken = Request.Cookies["refreshToken"];

        if (!string.IsNullOrEmpty(refreshToken))
        {
            await _authService.LogoutAsync(userId, refreshToken);
        }

        Response.Cookies.Delete("refreshToken");
        return Ok(new { message = "Logged out successfully" });
    }

    /// <summary>
    /// Cambia la contraseña del usuario autenticado
    /// </summary>
    /// <param name="changePasswordDto">Datos para cambio de contraseña</param>
    /// <returns>Confirmación del cambio</returns>
    /// <response code="200">Contraseña cambiada exitosamente</response>
    /// <response code="400">Datos inválidos o contraseña actual incorrecta</response>
    /// <response code="401">No autorizado</response>
    [HttpPost("change-password")]
    [Authorize]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto changePasswordDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = GetCurrentUserId();
        var result = await _authService.ChangePasswordAsync(userId, changePasswordDto);

        if (!result)
        {
            return BadRequest(new { message = "Failed to change password. Please check your current password." });
        }

        return Ok(new { message = "Password changed successfully" });
    }

    /// <summary>
    /// Verifica si un email está disponible para registro
    /// </summary>
    /// <param name="email">Email a verificar</param>
    /// <returns>Disponibilidad del email</returns>
    /// <response code="200">Verificación completada</response>
    [HttpGet("check-email/{email}")]
    [ProducesResponseType(typeof(object), 200)]
    public async Task<ActionResult<bool>> CheckEmailAvailability(string email)
    {
        var isAvailable = await _authService.IsEmailAvailableAsync(email);
        return Ok(new { available = isAvailable });
    }


    /// <summary>
    /// Verifica si un nombre de usuario está disponible para registro
    /// </summary>
    /// <param name="username">Nombre de usuario a verificar</param>
    /// <returns>Disponibilidad del username</returns>
    /// <response code="200">Verificación completada</response>
    [HttpGet("check-username/{username}")]
    [ProducesResponseType(typeof(object), 200)]
    public async Task<ActionResult<bool>> CheckUsernameAvailability(string username)
    {
        var isAvailable = await _authService.IsUsernameAvailableAsync(username);
        return Ok(new { available = isAvailable });
    }


    /// <summary>
    /// Obtiene la información del usuario autenticado actualmente
    /// </summary>
    /// <returns>Información del usuario actual</returns>
    /// <response code="200">Información del usuario</response>
    /// <response code="401">No autorizado</response>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(401)]
    public ActionResult<object> GetCurrentUser()
    {
        var userId = GetCurrentUserId();
        var username = User.FindFirst(ClaimTypes.Name)?.Value;
        var email = User.FindFirst(ClaimTypes.Email)?.Value;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;

        return Ok(new
        {
            id = userId,
            username,
            email,
            role
        });
    }

    #region Private Methods

    private void SetRefreshTokenCookie(string refreshToken)
    {
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Expires = DateTime.UtcNow.AddDays(7),
            SameSite = SameSiteMode.Strict,
            Secure = true 
        };

        Response.Cookies.Append("refreshToken", refreshToken, cookieOptions);
    }

    private string GetIpAddress()
    {
        return Request.Headers.ContainsKey("X-Forwarded-For")
            ? Request.Headers["X-Forwarded-For"].ToString()
            : HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(userIdClaim, out var userId) ? userId : 0;
    }

    #endregion
}
