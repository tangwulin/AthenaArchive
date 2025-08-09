using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AthenaArchive.Domain.Enums;

namespace AthenaArchive.Domain.Entities;

public class StorageProvider
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int StorageProviderId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } // e.g., "My Local Storage", "AWS S3 Main", "MinIO Dev"
                                         // 例如："我的本地存储", "AWS S3 主桶", "MinIO 开发服务器"

        [Required]
        public StorageProviderType ProviderType { get; set; } // e.g., LocalStorage, S3Compatible
                                                              // 例如：LocalStorage, S3Compatible

        [MaxLength(500)]
        public string EndpointUrl { get; set; } // For object storage (e.g., https://s3.us-east-1.amazonaws.com, http://localhost:9000)
                                                 // 对象存储的端点 URL（例如：https://s3.us-east-1.amazonaws.com, http://localhost:9000）

        [MaxLength(100)]
        public string BucketName { get; set; } // For object storage (e.g., "my-media-bucket")
                                                // 对象存储的存储桶名称（例如："my-media-bucket"）

        [MaxLength(255)]
        public string AccessKeyId { get; set; } // Credentials for object storage
                                                 // 对象存储的访问密钥 ID

        [MaxLength(255)]
        public string SecretAccessKey { get; set; } // Credentials for object storage (sensitive, handle securely)
                                                     // 对象存储的秘密访问密钥（敏感信息，请安全处理）

        [MaxLength(500)]
        public string RootPath { get; set; } // For LocalStorage: the base directory on the server
                                              // 对于本地存储：服务器上的基础目录

        public bool IsDefault { get; set; } = false; // Flag to mark a default provider for a type
                                                      // 标记为某种类型的默认提供方

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<MediaAttachment> MediaAttachments { get; set; }
    }