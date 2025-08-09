using AthenaArchive.Infrastructure.Configuration.Model;
using LiteDB;
using Microsoft.Extensions.Configuration;

namespace AthenaArchive.Infrastructure.Configuration;

public class ConfigurationDbContext
{
    private readonly LiteDatabase _database;
    private readonly IConfiguration _configuration;

    public ConfigurationDbContext(IConfiguration configuration)
    {
        _configuration = configuration;
        // 从配置中获取数据库文件路径
        var dbPath = _configuration.GetConnectionString("LiteDbConnection");
            
        // 确保目录存在
        var directory = Path.GetDirectoryName(dbPath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        _database = new LiteDatabase(dbPath);

        // 确保索引存在，对于 Id 字段通常是必需的
        // Config.EnsureIndex(x => x.Id, true); // true 表示唯一索引
    }

    // 获取 AppConfig 集合
    public AppConfig Config => _database.GetCollection<AppConfig>("AppConfig").FindById(1);
}