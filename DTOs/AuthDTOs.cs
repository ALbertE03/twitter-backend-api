using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace TwitterBackend.DTOs;

/// <summary>
/// Datos requeridos para iniciar sesión
/// </summary>
public class LoginRequestDto
{
    /// <summary>
    /// Email del usuario
    /// </summary>
    /// <example>test@twitter.com</example>
    [Required]
    [EmailAddress]
    [Description("Email del usuario")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Contraseña del usuario
    /// </summary>
    /// <example>User123!</example>
    [Required]
    [MinLength(8)]
    [Description("Contraseña del usuario (mínimo 8 caracteres)")]
    public string Password { get; set; } = string.Empty;
}

/// <summary>
/// Datos requeridos para registrar un nuevo usuario
/// </summary>
public class RegisterRequestDto
{
    /// <summary>
    /// Nombre de usuario único
    /// </summary>
    /// <example>nuevo_usuario</example>
    [Required]
    [StringLength(50, MinimumLength = 3)]
    [Description("Nombre de usuario (3-50 caracteres, único)")]
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Email único del usuario
    /// </summary>
    /// <example>nuevo@ejemplo.com</example>
    [Required]
    [EmailAddress]
    [Description("Email del usuario (único)")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Contraseña segura
    /// </summary>
    /// <example>MiPassword123!</example>
    [Required]
    [MinLength(8)]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\w\d\s]).{8,}$",
        ErrorMessage = "Password must contain at least one uppercase letter, one lowercase letter, one digit and one special character.")]
    [Description("Contraseña (mín. 8 caracteres, debe incluir mayúscula, minúscula, número y símbolo)")]
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// Confirmación de contraseña
    /// </summary>
    /// <example>MiPassword123!</example>
    [Required]
    [Compare("Password")]
    [Description("Confirmación de contraseña (debe coincidir)")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class UpdateUserDto
{
    [StringLength(50, MinimumLength = 3)]
    public string? Username { get; set; }

    [EmailAddress]
    public string? Email { get; set; }
}

public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public UserResponseDto User { get; set; } = new();
}

public class RefreshTokenRequestDto
{
    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}

public class UserResponseDto
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class ChangePasswordDto
{
    [Required]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required]
    [MinLength(8)]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]", 
        ErrorMessage = "Password must contain at least one uppercase letter, one lowercase letter, one digit and one special character.")]
    public string NewPassword { get; set; } = string.Empty;

    [Required]
    [Compare("NewPassword")]
    public string ConfirmNewPassword { get; set; } = string.Empty;
}
