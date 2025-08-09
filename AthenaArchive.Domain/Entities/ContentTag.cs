using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AthenaArchive.Domain.Entities;

/// <summary>
/// Join entity for the many-to-many relationship between Content and Tag.
/// 内容和标签之间多对多关系的连接实体。
/// </summary>
public class ContentTag
{
    [Required]
    public int ContentId { get; set; } // Foreign key to Content

    [Required]
    public int TagId { get; set; } // Foreign key to Tag

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    [ForeignKey(nameof(ContentId))]
    public Content Content { get; set; }

    [ForeignKey(nameof(TagId))]
    public Tag Tag { get; set; }
}