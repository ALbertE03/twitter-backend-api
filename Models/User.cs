namespace TwitterBackend.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "User"; // User, Admin, Moderator
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime LastLoginAt { get; set; } = DateTime.UtcNow;
    public bool IsEmailVerified { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public int FailedLoginAttempts { get; set; } = 0;
    public DateTime? LockedUntil { get; set; }
    
    // Navigation properties
    public ICollection<Tweet> Tweets { get; set; } = new List<Tweet>();
    public ICollection<Like> Likes { get; set; } = new List<Like>();
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}