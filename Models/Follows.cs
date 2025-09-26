// Models/Follow.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MusicStreamingAPI.Models
{
    public class Follow
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int FollowerUserId { get; set; }

        [Required]
        public int FollowedUserId { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("FollowerUserId")]
        public virtual User FollowerUser { get; set; } = null!;

        [ForeignKey("FollowedUserId")]
        public virtual User FollowedUser { get; set; } = null!;
    }
}

// You'll also need to update your existing User model to include these navigation properties:

/* 
Add these properties to your existing User.cs model:

// Social features navigation properties
public virtual ICollection<Follow> Following { get; set; } = new List<Follow>(); // Users this user follows
public virtual ICollection<Follow> Followers { get; set; } = new List<Follow>(); // Users following this user
public virtual ICollection<Playlist> Playlists { get; set; } = new List<Playlist>(); // User's playlists
public virtual ICollection<Track> Tracks { get; set; } = new List<Track>(); // User's tracks

// Add CreatedAt if it doesn't exist
public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
*/

// You'll also need to update your MusicDbContext.cs to include:

/*
Add this to your DbContext:

public DbSet<Follow> Follows { get; set; }

And in OnModelCreating method, add these configurations:

protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    // Existing configurations...

    // Follow relationship configuration
    modelBuilder.Entity<Follow>(entity =>
    {
        // Unique constraint to prevent duplicate follows
        entity.HasIndex(e => new { e.FollowerUserId, e.FollowedUserId })
              .IsUnique();

        // Self-referencing relationship for followers
        entity.HasOne(f => f.FollowerUser)
              .WithMany(u => u.Following)
              .HasForeignKey(f => f.FollowerUserId)
              .OnDelete(DeleteBehavior.Restrict);

        // Self-referencing relationship for followed users
        entity.HasOne(f => f.FollowedUser)
              .WithMany(u => u.Followers)
              .HasForeignKey(f => f.FollowedUserId)
              .OnDelete(DeleteBehavior.Restrict);

        // Check constraint to prevent self-following
        entity.HasCheckConstraint("CK_Follow_NoSelfFollow", 
                                 "FollowerUserId != FollowedUserId");
    });

    // Update existing Playlist configuration if needed
    modelBuilder.Entity<Playlist>(entity =>
    {
        entity.HasOne(p => p.User)
              .WithMany(u => u.Playlists)
              .HasForeignKey(p => p.UserId)
              .OnDelete(DeleteBehavior.Cascade);

        // Add CreatedAt default value
        entity.Property(p => p.CreatedAt)
              .HasDefaultValueSql("GETUTCDATE()");

        entity.Property(p => p.UpdatedAt)
              .HasDefaultValueSql("GETUTCDATE()");
    });

    // Update existing Track configuration if needed
    modelBuilder.Entity<Track>(entity =>
    {
        entity.HasOne(t => t.User)
              .WithMany(u => u.Tracks)
              .HasForeignKey(t => t.UserId)
              .OnDelete(DeleteBehavior.Cascade);

        // Add CreatedAt default value if it doesn't exist
        entity.Property(t => t.CreatedAt)
              .HasDefaultValueSql("GETUTCDATE()");
    });
}
*/