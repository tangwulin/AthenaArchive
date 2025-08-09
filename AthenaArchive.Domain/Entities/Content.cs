using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AthenaArchive.Domain.Entities;

/// <summary>
    /// Represents a piece of content scraped from a platform (e.g., tweet, video, post).
    /// 表示从平台抓取的内容（例如，推文、视频、帖子）。
    /// </summary>
    public class Content
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ContentId { get; set; }

        [Required]
        public int PlatformId { get; set; } // Foreign key to Platform

        [Required]
        [MaxLength(255)]
        public string PlatformContentId { get; set; } // Platform's internal content ID (e.g., Twitter Tweet ID, Bilibili BV/AV)

        [Required]
        public int AuthorId { get; set; } // Foreign key to User who posted the content

        [Required]
        [MaxLength(50)]
        public string ContentType { get; set; } // Type of content (e.g., "tweet", "video", "post", "image")

        [MaxLength(500)]
        public string Title { get; set; } // Title of the content (e.g., video title, Zhihu question title)

        public string TextContent { get; set; } // Main text content (e.g., tweet text, post body)

        [Required]
        [MaxLength(500)]
        public string Url { get; set; } // Original URL of the content

        [Required]
        public DateTime PublishDate { get; set; } // Date and time content was published

        public int? ViewsCount { get; set; } // View/read count (optional)
        public int? LikesCount { get; set; } // Like count (optional)
        public int? CommentsCount { get; set; } // Comment count (optional)
        public int? SharesCount { get; set; } // Share/repost count (optional)

        public int? DurationSeconds { get; set; } // Duration for video content (in seconds)

        public bool IsNsfw { get; set; } // Is Not Safe For Work content

        // This will be stored as JSONB in PostgreSQL.
        // 用于存储平台特有的非结构化数据，方便日后扩展。
        public string OriginalData { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastFetchedAt { get; set; } // Last time this content's data was fetched

        // Navigation properties
        [ForeignKey(nameof(PlatformId))]
        public Platform Platform { get; set; }

        [ForeignKey(nameof(AuthorId))]
        public Author Author { get; set; }

        public ICollection<MediaAttachment> MediaAttachments { get; set; }
        public ICollection<ContentTag> ContentTags { get; set; } // Many-to-many relationship with Tag
    }