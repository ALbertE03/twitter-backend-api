using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace TwitterBackend.DTOs;

/// <summary>
/// Datos para crear un nuevo tweet
/// </summary>
public class CreateTweetDto
{
    /// <summary>
    /// Contenido del tweet
    /// </summary>
    /// <example>¡Este es mi primer tweet! 🚀 #NuevoEnTwitter</example>
    [Required]
    [StringLength(280, MinimumLength = 1)]
    [Description("Contenido del tweet (1-280 caracteres)")]
    public string Content { get; set; } = string.Empty;
}

/// <summary>
/// Datos para actualizar un tweet existente
/// </summary>
public class UpdateTweetDto
{
    /// <summary>
    /// Nuevo contenido del tweet
    /// </summary>
    /// <example>Tweet actualizado con nueva información 📝</example>
    [Required]
    [StringLength(280, MinimumLength = 1)]
    [Description("Nuevo contenido del tweet (1-280 caracteres)")]
    public string Content { get; set; } = string.Empty;
}

public class TweetResponseDto
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public UserResponseDto User { get; set; } = new();
    public int LikesCount { get; set; }
    public bool IsLiked { get; set; }
}
