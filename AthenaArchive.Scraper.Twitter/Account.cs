namespace AthenaArchive.Scraper.Twitter;

public class Account
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string EmailPassword { get; set; } = string.Empty;
    public string UserAgent { get; set; } = string.Empty;
    public bool Active { get; set; }

    // queue:datetime
    public Dictionary<string, DateTime> Locks { get; set; } = new();

    // queue:request
    public Dictionary<string, int> Limits { get; set; } = new();

    public Dictionary<string, string> Headers { get; set; } = new();
    public Dictionary<string, string> Cookies { get; set; } = new();
    public string MfaCode { get; set; } = string.Empty;
    public string Proxy { get; set; } = string.Empty;
    public string ErrorMessage { get; set; } = string.Empty;
    public DateTime LastUsed { get; set; }
    protected string Tx { get; set; } = string.Empty;
    
    public Account Login(LoginConfig? loginConfig=null)
    {
        if (Active)
        {
            Logger.Info($"account already active {Username} - {Email}");
            return this;
        }

        loginConfig ??= new LoginConfig();
        var imap=
    }
}