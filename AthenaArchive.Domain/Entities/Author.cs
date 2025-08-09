using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AthenaArchive.Domain.Entities;

/// <summary>
/// Represents a author on a specific platform.
/// 表示特定平台上的作者。
/// </summary>
public class Author
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int UserId { get; set; }

    [Required]
    public int PlatformId { get; set; } // Foreign key to Platform

    [Required]
    [MaxLength(255)]
    public string PlatformUserId { get; set; } // Platform's internal user ID (e.g., Twitter @handle, Bilibili UID)

    [MaxLength(255)]
    public string Username { get; set; } // Display name of the user

    [MaxLength(500)]
    public string AvatarUrl { get; set; } // URL to user's avatar

    [MaxLength(500)]
    public string ProfileUrl { get; set; } // URL to user's profile page

    public int? FollowersCount { get; set; } // Number of followers (optional)

    [MaxLength(1000)]
    public string Description { get; set; } // User's profile description (optional)

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastFetchedAt { get; set; } // Last time this user's data was fetched

    // Navigation properties
    [ForeignKey(nameof(PlatformId))]
    public Platform Platform { get; set; }
    public ICollection<Content> Contents { get; set; } // Content posted by this user
}