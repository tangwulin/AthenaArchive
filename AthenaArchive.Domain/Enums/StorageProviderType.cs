namespace AthenaArchive.Domain.Enums;

/// <summary>
/// Defines the different types of storage locations for media attachments.
/// 定义媒体附件的不同存储位置类型。
/// </summary>
/// <summary>
/// Defines the general type of storage for a StorageProvider.
/// 定义 StorageProvider 的通用存储类型。
/// </summary>
public enum StorageProviderType
{
    /// <summary>
    /// Local file system storage.
    /// 本地文件系统存储。
    /// </summary>
    LocalStorage = 0,

    /// <summary>
    /// S3-compatible object storage (e.g., AWS S3, MinIO, Alibaba OSS using S3 API).
    /// S3 兼容对象存储（例如，AWS S3、MinIO、使用 S3 API 的阿里云 OSS）。
    /// </summary>
    S3Compatible = 1,

    /// <summary>
    /// Azure Blob Storage.
    /// Azure Blob 存储。
    /// </summary>
    AzureBlobStorage = 2,

    /// <summary>
    /// Google Cloud Storage.
    /// 谷歌云存储。
    /// </summary>
    GoogleCloudStorage = 3
}