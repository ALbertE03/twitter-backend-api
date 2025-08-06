using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TwitterBackend.Data;
using TwitterBackend.DTOs;
using TwitterBackend.Models;

namespace TwitterBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Require authentication for all endpoints
public class UsersController : ControllerBase
{
    private readonly TwitterContext _context;

    public UsersController(TwitterContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Get all users (Admin only)
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<UserResponseDto>>> GetUsers()
    {
        var users = await _context.Users
            .Select(u => new UserResponseDto
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email,
                Role = u.Role,
                CreatedAt = u.CreatedAt
            })
            .ToListAsync();

        return Ok(users);
    }

    /// <summary>
    /// Get user by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<UserResponseDto>> GetUser(int id)
    {
        var currentUserId = GetCurrentUserId();
        var currentUserRole = User.FindFirst(ClaimTypes.Role)?.Value;

        // Users can only access their own profile unless they're admin
        if (currentUserId != id && currentUserRole != "Admin")
        {
            return Forbid();
        }

        var user = await _context.Users.FindAsync(id);

        if (user == null)
        {
            return NotFound();
        }

        var userResponse = new UserResponseDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role,
            CreatedAt = user.CreatedAt
        };

        return Ok(userResponse);
    }

    /// <summary>
    /// Update user profile
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserDto updateUserDto)
    {
        var currentUserId = GetCurrentUserId();
        var currentUserRole = User.FindFirst(ClaimTypes.Role)?.Value;

        // Users can only update their own profile unless they're admin
        if (currentUserId != id && currentUserRole != "Admin")
        {
            return Forbid();
        }

        var user = await _context.Users.FindAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        // Check if new username is available (if changed)
        if (!string.IsNullOrEmpty(updateUserDto.Username) && 
            updateUserDto.Username != user.Username)
        {
            var usernameExists = await _context.Users
                .AnyAsync(u => u.Username.ToLower() == updateUserDto.Username.ToLower() && u.Id != id);
            
            if (usernameExists)
            {
                return BadRequest(new { message = "Username is already taken" });
            }
            
            user.Username = updateUserDto.Username;
        }

        // Check if new email is available (if changed)
        if (!string.IsNullOrEmpty(updateUserDto.Email) && 
            updateUserDto.Email != user.Email)
        {
            var emailExists = await _context.Users
                .AnyAsync(u => u.Email.ToLower() == updateUserDto.Email.ToLower() && u.Id != id);
            
            if (emailExists)
            {
                return BadRequest(new { message = "Email is already taken" });
            }
            
            user.Email = updateUserDto.Email.ToLower();
            user.IsEmailVerified = false; // Reset email verification
        }

        await _context.SaveChangesAsync();

        return Ok(new { message = "Profile updated successfully" });
    }

    /// <summary>
    /// Delete user (Admin only or own account)
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var currentUserId = GetCurrentUserId();
        var currentUserRole = User.FindFirst(ClaimTypes.Role)?.Value;

        // Users can only delete their own account unless they're admin
        if (currentUserId != id && currentUserRole != "Admin")
        {
            return Forbid();
        }

        var user = await _context.Users.FindAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        // Prevent admin from deleting themselves if they're the only admin
        if (currentUserId == id && currentUserRole == "Admin")
        {
            var adminCount = await _context.Users.CountAsync(u => u.Role == "Admin");
            if (adminCount <= 1)
            {
                return BadRequest(new { message = "Cannot delete the last admin account" });
            }
        }

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();

        return Ok(new { message = "User deleted successfully" });
    }

    /// <summary>
    /// Get current user's profile
    /// </summary>
    [HttpGet("profile")]
    public async Task<ActionResult<UserResponseDto>> GetProfile()
    {
        var userId = GetCurrentUserId();
        var user = await _context.Users.FindAsync(userId);

        if (user == null)
        {
            return NotFound();
        }

        var userResponse = new UserResponseDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role,
            CreatedAt = user.CreatedAt
        };

        return Ok(userResponse);
    }

    /// <summary>
    /// Get user's tweets
    /// </summary>
    [HttpGet("{id}/tweets")]
    public async Task<ActionResult<IEnumerable<object>>> GetUserTweets(int id)
    {
        var userExists = await _context.Users.AnyAsync(u => u.Id == id);
        if (!userExists)
        {
            return NotFound();
        }

        var tweets = await _context.Tweets
            .Where(t => t.UserId == id)
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new
            {
                t.Id,
                t.Content,
                t.CreatedAt,
                LikesCount = t.Likes.Count()
            })
            .ToListAsync();

        return Ok(tweets);
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(userIdClaim, out var userId) ? userId : 0;
    }
}