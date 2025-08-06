using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TwitterBackend.Data;
using TwitterBackend.DTOs;
using TwitterBackend.Models;

namespace TwitterBackend.Controllers;

/// <summary>
/// Controller para gestionar tweets y interacciones relacionadas
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize] // Require authentication for all endpoints
[Produces("application/json")]
public class TweetsController : ControllerBase
{
    private readonly TwitterContext _context;

    public TweetsController(TwitterContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtiene todos los tweets con paginación (requiere autenticación)
    /// </summary>
    /// <param name="page">Número de página (por defecto: 1)</param>
    /// <param name="pageSize">Tamaño de página (por defecto: 20, máximo: 100)</param>
    /// <returns>Lista paginada de tweets</returns>
    /// <response code="200">Lista de tweets obtenida exitosamente</response>
    /// <response code="401">No autorizado</response>
    [HttpGet]
    [Authorize] // Requires authentication
    [ProducesResponseType(typeof(IEnumerable<object>), 200)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<IEnumerable<object>>> GetTweets([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        // Validate pagination parameters
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 20;

        var tweets = await _context.Tweets
            .Include(t => t.User)
            .Include(t => t.Likes)
            .OrderByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new
            {
                t.Id,
                t.Content,
                t.CreatedAt,
                User = new
                {
                    t.User.Id,
                    t.User.Username
                },
                LikesCount = t.Likes.Count(),
                IsLiked = t.Likes.Any(l => l.UserId == GetCurrentUserId())
            })
            .ToListAsync();

        return Ok(tweets);
    }

    /// <summary>
    /// Obtiene un tweet específico por ID (endpoint público)
    /// </summary>
    /// <param name="id">ID del tweet</param>
    /// <returns>Información del tweet</returns>
    /// <response code="200">Tweet encontrado</response>
    /// <response code="404">Tweet no encontrado</response>
    [HttpGet("{id}")]
    [AllowAnonymous] // Public endpoint
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<object>> GetTweet(int id)
    {
        var tweet = await _context.Tweets
            .Include(t => t.User)
            .Include(t => t.Likes)
            .Where(t => t.Id == id)
            .Select(t => new
            {
                t.Id,
                t.Content,
                t.CreatedAt,
                User = new
                {
                    t.User.Id,
                    t.User.Username
                },
                LikesCount = t.Likes.Count(),
                IsLiked = t.Likes.Any(l => l.UserId == GetCurrentUserId())
            })
            .FirstOrDefaultAsync();

        if (tweet == null)
        {
            return NotFound();
        }

        return Ok(tweet);
    }

    /// <summary>
    /// Crea un nuevo tweet (requiere autenticación)
    /// </summary>
    /// <param name="createTweetDto">Contenido del tweet</param>
    /// <returns>Tweet creado</returns>
    /// <response code="201">Tweet creado exitosamente</response>
    /// <response code="400">Datos inválidos</response>
    /// <response code="401">No autorizado</response>
    [HttpPost]
    [ProducesResponseType(typeof(object), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<object>> PostTweet([FromBody] CreateTweetDto createTweetDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = GetCurrentUserId();
        
        var tweet = new Tweet
        {
            Content = createTweetDto.Content,
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Tweets.Add(tweet);
        await _context.SaveChangesAsync();

        // Load the tweet with user information
        var createdTweet = await _context.Tweets
            .Include(t => t.User)
            .Where(t => t.Id == tweet.Id)
            .Select(t => new
            {
                t.Id,
                t.Content,
                t.CreatedAt,
                User = new
                {
                    t.User.Id,
                    t.User.Username
                },
                LikesCount = 0,
                IsLiked = false
            })
            .FirstOrDefaultAsync();

        return CreatedAtAction(nameof(GetTweet), new { id = tweet.Id }, createdTweet);
    }

    /// <summary>
    /// Actualiza un tweet existente (solo el autor o admin)
    /// </summary>
    /// <param name="id">ID del tweet a actualizar</param>
    /// <param name="updateTweetDto">Nuevo contenido del tweet</param>
    /// <returns>Confirmación de actualización</returns>
    /// <response code="200">Tweet actualizado exitosamente</response>
    /// <response code="400">Datos inválidos</response>
    /// <response code="401">No autorizado</response>
    /// <response code="403">Sin permisos para editar este tweet</response>
    /// <response code="404">Tweet no encontrado</response>
    [HttpPut("{id}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> UpdateTweet(int id, [FromBody] UpdateTweetDto updateTweetDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var tweet = await _context.Tweets.FindAsync(id);
        if (tweet == null)
        {
            return NotFound();
        }

        var currentUserId = GetCurrentUserId();
        var currentUserRole = User.FindFirst(ClaimTypes.Role)?.Value;

        // Only the author or admin can update the tweet
        if (tweet.UserId != currentUserId && currentUserRole != "Admin")
        {
            return Forbid();
        }

        tweet.Content = updateTweetDto.Content;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Tweet updated successfully" });
    }

    /// <summary>
    /// Elimina un tweet (solo el autor o admin)
    /// </summary>
    /// <param name="id">ID del tweet a eliminar</param>
    /// <returns>Confirmación de eliminación</returns>
    /// <response code="200">Tweet eliminado exitosamente</response>
    /// <response code="401">No autorizado</response>
    /// <response code="403">Sin permisos para eliminar este tweet</response>
    /// <response code="404">Tweet no encontrado</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> DeleteTweet(int id)
    {
        var tweet = await _context.Tweets.FindAsync(id);
        if (tweet == null)
        {
            return NotFound();
        }

        var currentUserId = GetCurrentUserId();
        var currentUserRole = User.FindFirst(ClaimTypes.Role)?.Value;

        // Only the author or admin can delete the tweet
        if (tweet.UserId != currentUserId && currentUserRole != "Admin")
        {
            return Forbid();
        }

        _context.Tweets.Remove(tweet);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Tweet deleted successfully" });
    }

    /// <summary>
    /// Da like o quita like a un tweet
    /// </summary>
    /// <param name="id">ID del tweet</param>
    /// <returns>Estado del like y contador actualizado</returns>
    /// <response code="200">Like procesado exitosamente</response>
    /// <response code="401">No autorizado</response>
    /// <response code="404">Tweet no encontrado</response>
    [HttpPost("{id}/like")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> ToggleLike(int id)
    {
        var tweet = await _context.Tweets.FindAsync(id);
        if (tweet == null)
        {
            return NotFound();
        }

        var userId = GetCurrentUserId();
        var existingLike = await _context.Likes
            .FirstOrDefaultAsync(l => l.TweetId == id && l.UserId == userId);

        if (existingLike != null)
        {
            // Unlike
            _context.Likes.Remove(existingLike);
            await _context.SaveChangesAsync();
            
            var likesCount = await _context.Likes.CountAsync(l => l.TweetId == id);
            return Ok(new { liked = false, likesCount });
        }
        else
        {
            // Like
            var like = new Like
            {
                TweetId = id,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };
            
            _context.Likes.Add(like);
            await _context.SaveChangesAsync();
            
            var likesCount = await _context.Likes.CountAsync(l => l.TweetId == id);
            return Ok(new { liked = true, likesCount });
        }
    }

    /// <summary>
    /// Obtiene tweets en tendencia (más likeados en las últimas 24 horas)
    /// </summary>
    /// <param name="limit">Límite de tweets a retornar (por defecto: 10, máximo: 50)</param>
    /// <returns>Lista de tweets en tendencia</returns>
    /// <response code="200">Tweets en tendencia obtenidos exitosamente</response>
    /// <response code="401">No autorizado</response>
    [HttpGet("trending")]
    [Authorize] // Requires authentication
    [ProducesResponseType(typeof(IEnumerable<object>), 200)]
    [ProducesResponseType(401)]
    public async Task<ActionResult<IEnumerable<object>>> GetTrendingTweets([FromQuery] int limit = 10)
    {
        if (limit < 1 || limit > 50) limit = 10;

        var yesterday = DateTime.UtcNow.AddDays(-1);
        
        var trendingTweets = await _context.Tweets
            .Include(t => t.User)
            .Include(t => t.Likes)
            .Where(t => t.CreatedAt >= yesterday)
            .OrderByDescending(t => t.Likes.Count())
            .ThenByDescending(t => t.CreatedAt)
            .Take(limit)
            .Select(t => new
            {
                t.Id,
                t.Content,
                t.CreatedAt,
                User = new
                {
                    t.User.Id,
                    t.User.Username
                },
                LikesCount = t.Likes.Count(),
                IsLiked = t.Likes.Any(l => l.UserId == GetCurrentUserId())
            })
            .ToListAsync();

        return Ok(trendingTweets);
    }

    private int GetCurrentUserId()
    {
        if (!User.Identity?.IsAuthenticated ?? true)
            return 0;
            
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(userIdClaim, out var userId) ? userId : 0;
    }
}