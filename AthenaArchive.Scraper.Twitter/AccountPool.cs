using System.Collections.Frozen;
using AthenaArchive.Scraper.Twitter.Utilities;

namespace AthenaArchive.Scraper.Twitter;

public class AccountPool
{
    protected const string OrderBy  = "username";
    protected LoginConfig LoginConfig { get; set; }
    protected bool RaiseWhenNoAccount { get; set; }
    
    private Dictionary<string, Account> _accounts = new();

    private FrozenSet<string> _requiredField = FrozenSet.Create("username", "password", "email", "email_password");

    public AccountPool(LoginConfig? loginConfig, bool raiseWhenNoAccount)
    {
        LoginConfig = loginConfig ?? new LoginConfig();
        RaiseWhenNoAccount = raiseWhenNoAccount;
    }

    public void LoadFromFile(string filePath, string lineFormat)
    {
        var lineDelim = TextUtil.GuessDelim(lineFormat);
        var tokens = lineFormat.Split(lineDelim);

        if (!_requiredField.IsSubsetOf(tokens))
        {
            throw new Exception($"Invalid line format: {lineFormat}");
        }

        var accounts = File.ReadLines(filePath).Select((line, lineIndex) =>
        {
            var data = line.Split(lineDelim);
            if (data.Length < tokens.Length)
            {
                throw new Exception($"Invalid line: {line}");
            }

            var vals =
                tokens.Select
                ((token, tokenIndex)
                    => (token, data[tokenIndex])
                );
            var account = new Account();
            foreach (var (token, value) in vals)
            {
                switch (token)
                {
                    case "username":
                        account.Username = value;
                        break;
                    case "password":
                        account.Password = value;
                        break;
                    case "email":
                        account.Email = value;
                        break;
                    case "email_password":
                        account.EmailPassword = value;
                        break;
                    case "user_agent":
                        account.UserAgent = value;
                        break;
                    case "cookies":
                        account.Cookies = CookieUtil.ParseCookies(value);
                        break;
                    case "proxy":
                        account.Proxy = value;
                        break;
                    case "mfa_code":
                        account.MfaCode = value;
                        break;
                }
            }

            if (account.Cookies.ContainsKey("ct0"))
            {
                account.Active = true;
            }

            return account;
        });
        
        Save(accounts);
    }

    public void DeleteAccount(string username) => _accounts.Remove(username);

    public void DeleteAccounts(IEnumerable<string> usernames)
    {
        foreach (var username in usernames)
        {
            _accounts.Remove(username);
        }
    }

    public void DeleteInactive()
    {
        DeleteAccounts(
            _accounts
                .Where(item => !item.Value.Active)
                .Select(item => item.Key)
        );
    }

    public Account? Get(string username)
    {
        return _accounts.GetValueOrDefault(username);
    }

    public Account[] GetAll()
    {
        return _accounts.Select(item=>item.Value).ToArray();
    }

    public void Save(Account account)
    {
        _accounts.Add(account.Username,account);
    }
    public void Save(IEnumerable<Account> accounts)
    {
        foreach (var account in accounts)
        {
            _accounts.Add(account.Username,account);
        }
    }

    public void Login(Account account)
    {
        
    }
}