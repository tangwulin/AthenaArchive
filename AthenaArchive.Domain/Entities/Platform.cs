using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AthenaArchive.Domain.Entities;

/// <summary>
/// Represents a platform from which content is scraped (e.g., Twitter, Bilibili).
/// 表示内容抓取的平台（例如，Twitter、Bilibili）。
/// </summary>
public class Platform
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int PlatformId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } // Platform name (e.g., "Twitter", "Bilibili")

    [MaxLength(255)]
    public string BaseUrl { get; set; } // Base URL of the platform (optional)

    [MaxLength(500)]
    public string Description { get; set; } // Description of the platform (optional)

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ICollection<Author> Authors { get; set; }
    public ICollection<Content> Contents { get; set; }
}