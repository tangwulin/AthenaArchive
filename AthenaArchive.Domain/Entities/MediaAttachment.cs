using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AthenaArchive.Domain.Entities;

/// <summary>
/// Represents a media attachment (image, video, GIF) associated with content.
/// 表示与内容关联的媒体附件（图像、视频、GIF）。
/// </summary>
/// <summary>
    /// Represents a media attachment (image, video, GIF) associated with content.
    /// 表示与内容关联的媒体附件（图像、视频、GIF）。
    /// </summary>
    public class MediaAttachment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AttachmentId { get; set; }

        [Required]
        public int ContentId { get; set; } // Foreign key to Content
                                           // 内容的外键

        [MaxLength(50)]
        public string MediaType { get; set; } // Type of media (e.g., "image", "video", "gif")
                                               // 媒体类型（例如："image", "video", "gif"）

        [Required]
        [MaxLength(500)]
        public string Url { get; set; } // The publicly accessible URL of the media file.
                                        // If StorageProviderId is null, this is an external URL.
                                        // If StorageProviderId is not null, this URL can be derived or stored for caching.
                                        // 媒体文件的公共访问 URL。
                                        // 如果 StorageProviderId 为空，则这是一个外部 URL。
                                        // 如果 StorageProviderId 不为空，则此 URL 可以从提供方信息派生或存储以进行缓存。

        public int? StorageProviderId { get; set; } // Foreign key to StorageProvider (nullable for external URLs)
                                                    // 存储提供方 ID（对于外部 URL 可为空）

        [MaxLength(500)]
        public string StorageKey { get; set; } // The unique key/identifier within the specific storage provider.
                                                // For local storage, this is the relative path from the provider's RootPath.
                                                // 对于特定存储提供方内部的唯一键/标识符。
                                                // 对于本地存储，这是相对于提供方 RootPath 的相对路径。

        [MaxLength(500)]
        public string ThumbnailUrl { get; set; } // URL to thumbnail (optional)
                                                 // 缩略图 URL（可选）

        public int? Width { get; set; } // Media width in pixels
                                         // 媒体宽度（像素）
        public int? Height { get; set; } // Media height in pixels
                                          // 媒体高度（像素）
        public long? FileSizeInBytes { get; set; } // File size in bytes
                                                    // 文件大小（字节）

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey(nameof(ContentId))]
        public Content Content { get; set; }

        [ForeignKey(nameof(StorageProviderId))]
        public StorageProvider StorageProvider { get; set; }
    }