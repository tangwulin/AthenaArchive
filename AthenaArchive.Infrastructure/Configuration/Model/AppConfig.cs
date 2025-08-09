using LiteDB;

namespace AthenaArchive.Infrastructure.Configuration.Model;

public class AppConfig
{
    [BsonId] public int Id { get; set; }

    //TODO
    public string AppName { get; set; }

    public string DatabaseHost { get; set; }
    public string DatabasePort { get; set; }

    public string DatabaseName { get; set; }
    public string DatabaseUser { get; set; }
    public string DatabasePassword { get; set; }
}