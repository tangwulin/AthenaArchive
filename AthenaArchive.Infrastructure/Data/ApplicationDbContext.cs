using AthenaArchive.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AthenaArchive.Infrastructure.Data;

/// <summary>
    /// The Entity Framework Core DbContext for the DataGrabber application.
    /// DataGrabber 应用程序的 Entity Framework Core DbContext。
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Define DbSet for each entity, representing a table in the database.
        public DbSet<Platform> Platforms { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Content> Contents { get; set; }
        public DbSet<MediaAttachment> MediaAttachments { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<ContentTag> ContentTags { get; set; }
        public DbSet<StorageProvider> StorageProviders { get; set; } // New DbSet for StorageProvider
                                                                     // StorageProvider 的新 DbSet

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Platform entity
            modelBuilder.Entity<Platform>(entity =>
            {
                entity.HasIndex(p => p.BaseUrl).IsUnique(); // Ensure BaseUrl is unique
                                                             // 确保 BaseUrl 唯一
            });

            // Configure User entity
            modelBuilder.Entity<Author>(entity =>
            {
                // Composite unique index for PlatformId and PlatformUserId
                // PlatformId 和 PlatformUserId 的复合唯一索引
                entity.HasIndex(u => new { u.PlatformId, u.PlatformUserId }).IsUnique();

                // One-to-many relationship: Platform has many Users
                // 一对多关系：一个平台有多个用户
                entity.HasOne(u => u.Platform)
                      .WithMany(p => p.Authors)
                      .HasForeignKey(u => u.PlatformId)
                      .OnDelete(DeleteBehavior.Restrict); // Prevent cascade delete if a platform is deleted
                                                          // 防止平台删除时级联删除
            });

            // Configure Content entity
            modelBuilder.Entity<Content>(entity =>
            {
                // Composite unique index for PlatformId and PlatformContentId
                // PlatformId 和 PlatformContentId 的复合唯一索引
                entity.HasIndex(c => new { c.PlatformId, c.PlatformContentId }).IsUnique();

                entity.HasIndex(c => c.Url).IsUnique(); // Ensure Content Url is unique
                                                         // 确保内容 URL 唯一

                // One-to-many relationship: Platform has many Contents
                // 一对多关系：一个平台有多个内容
                entity.HasOne(c => c.Platform)
                      .WithMany(p => p.Contents)
                      .HasForeignKey(c => c.PlatformId)
                      .OnDelete(DeleteBehavior.Restrict);

                // One-to-many relationship: User has many Contents
                // 一对多关系：一个用户有多个内容
                entity.HasOne(c => c.Author)
                      .WithMany(u => u.Contents)
                       .HasForeignKey(c => c.AuthorId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Configure OriginalData to be stored as JSONB in PostgreSQL
                // 将 OriginalData 配置为 PostgreSQL 中的 JSONB 类型
                entity.Property(c => c.OriginalData)
                      .HasColumnType("jsonb");
            });

            // Configure MediaAttachment entity
            modelBuilder.Entity<MediaAttachment>(entity =>
            {
                // One-to-many relationship: Content has many MediaAttachments
                // 一对多关系：一个内容有多个媒体附件
                entity.HasOne(ma => ma.Content)
                      .WithMany(c => c.MediaAttachments)
                      .HasForeignKey(ma => ma.ContentId)
                      .OnDelete(DeleteBehavior.Cascade); // If content is deleted, attachments are deleted
                                                          // 如果内容被删除，附件也会被删除

                // One-to-many relationship: StorageProvider has many MediaAttachments
                // StorageProviderId is nullable, so HasOne is used without IsRequired()
                // 一对多关系：一个存储提供方有多个媒体附件
                // StorageProviderId 可为空，因此使用 HasOne 而不使用 IsRequired()
                entity.HasOne(ma => ma.StorageProvider)
                      .WithMany(sp => sp.MediaAttachments)
                      .HasForeignKey(ma => ma.StorageProviderId)
                      .OnDelete(DeleteBehavior.Restrict); // Prevent cascade delete if a provider is deleted
                                                          // 防止提供方删除时级联删除
            });

            // Configure Tag entity
            modelBuilder.Entity<Tag>(entity =>
            {
                entity.HasIndex(t => t.Name).IsUnique(); // Ensure Tag Name is unique
                                                         // 确保标签名称唯一
            });

            // Configure ContentTag (Join Table) entity for many-to-many
            modelBuilder.Entity<ContentTag>(entity =>
            {
                // Define composite primary key
                // 定义复合主键
                entity.HasKey(ct => new { ct.ContentId, ct.TagId });

                // Many-to-many relationship: Content to Tag
                // 多对多关系：内容到标签
                entity.HasOne(ct => ct.Content)
                      .WithMany(c => c.ContentTags)
                      .HasForeignKey(ct => ct.ContentId);

                entity.HasOne(ct => ct.Tag)
                      .WithMany(t => t.ContentTags)
                      .HasForeignKey(ct => ct.TagId);
            });

            // Configure StorageProvider entity
            modelBuilder.Entity<StorageProvider>(entity =>
            {
                entity.HasIndex(sp => sp.Name).IsUnique(); // Ensure StorageProvider Name is unique
                                                         // 确保存储提供方名称唯一
            });
        }

        // Override SaveChanges to automatically update CreatedAt and UpdatedAt timestamps
        // 覆盖 SaveChanges 以自动更新 CreatedAt 和 UpdatedAt 时间戳
        public override int SaveChanges()
        {
            ApplyTimestamps();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ApplyTimestamps();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void ApplyTimestamps()
        {
            var entries = ChangeTracker.Entries()
                .Where(e => (e.Entity is Platform || e.Entity is Author || e.Entity is Content || e.Entity is MediaAttachment || e.Entity is Tag || e.Entity is ContentTag || e.Entity is StorageProvider) &&
                            (e.State == EntityState.Added || e.State == EntityState.Modified));

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    if (entry.Metadata.FindProperty("CreatedAt") != null)
                    {
                        // Only set if not already set by the model's default value
                        // 仅在模型默认值未设置时设置
                        if (entry.Property("CreatedAt").CurrentValue == null || (DateTime)entry.Property("CreatedAt").CurrentValue! == DateTime.MinValue)
                        {
                            entry.Property("CreatedAt").CurrentValue = DateTime.UtcNow;
                        }
                    }
                }
                if (entry.State == EntityState.Modified)
                {
                    if (entry.Metadata.FindProperty("UpdatedAt") != null)
                    {
                        entry.Property("UpdatedAt").CurrentValue = DateTime.UtcNow;
                    }
                }
            }
        }
    }