namespace AthenaArchive.Scraper.Twitter;

public class QueueClient
{
    public AccountPool Pool { get; set; }
    public string Queue { get; set; }
    public bool Debug { get; set; }
    public string Proxy { get; set; }

    private QueueClient(AccountPool pool, string queue, bool debug = false, string? proxy = null)
    {
        Pool = pool;
        Queue = queue;
        Debug = debug;
        Proxy = proxy ?? string.Empty;
    }
    
    // TODO:实现__aenter__和__aexit__ 方法
    
    // TODO:实现close_ctx和get_ctx
}