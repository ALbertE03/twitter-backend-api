using Microsoft.EntityFrameworkCore;
using TwitterBackend.Models;

namespace TwitterBackend.Data;

public class TwitterContext : DbContext
{
    public TwitterContext(DbContextOptions<TwitterContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Tweet> Tweets { get; set; }
    public DbSet<Like> Likes { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // User configurations
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Email).IsUnique();
            entity.HasIndex(u => u.Username).IsUnique();
            entity.Property(u => u.Email).HasMaxLength(255);
            entity.Property(u => u.Username).HasMaxLength(50);
            entity.Property(u => u.Role).HasMaxLength(20);
        });

        // Tweet configurations
        modelBuilder.Entity<Tweet>(entity =>
        {
            entity.Property(t => t.Content).HasMaxLength(280);
            entity.HasOne(t => t.User)
                .WithMany(u => u.Tweets)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Like configurations
        modelBuilder.Entity<Like>(entity =>
        {
            entity.HasOne(l => l.User)
                .WithMany(u => u.Likes)
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(l => l.Tweet)
                .WithMany(t => t.Likes)
                .HasForeignKey(l => l.TweetId)
                .OnDelete(DeleteBehavior.Cascade);

            // Ensure one like per user per tweet
            entity.HasIndex(l => new { l.UserId, l.TweetId }).IsUnique();
        });

        // RefreshToken configurations
        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.Property(rt => rt.Token).HasMaxLength(200);
            entity.HasIndex(rt => rt.Token).IsUnique();
            entity.HasOne(rt => rt.User)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(rt => rt.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}