namespace AthenaArchive.Scraper.Twitter;

public class Imap
{
    public static readonly Dictionary<string, string> IMAP_MAPPING = new()
    {
        {"yahoo.com", "imap.mail.yahoo.com"},
        {"icloud.com", "imap.mail.me.com"},
        {"outlook.com", "imap-mail.outlook.com"},
        {"gmail.com", "imap.gmail.com"},
        {"hotmail.com", "imap-mail.outlook.com"}
    };
        
    
    
    public void AddImapMapping(string emailDomain, string imapServer)
    {
        IMAP_MAPPING.Add(emailDomain,imapServer);
    }
    
    protected 
}

public class EmailLoginException(string message = "Email login error") : Exception(message);

public class EmailCodeTimeoutError(string message = "Email code timeout") : Exception(message);