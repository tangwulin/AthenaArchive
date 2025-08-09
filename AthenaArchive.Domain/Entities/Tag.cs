using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AthenaArchive.Domain.Entities;

/// <summary>
/// Represents a tag associated with content.
/// 表示与内容关联的标签。
/// </summary>
public class Tag
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int TagId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } // Tag name (e.g., "meme", "二次元")

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties for many-to-many with Content
    public ICollection<ContentTag> ContentTags { get; set; }
}