namespace AthenaArchive.Scraper.Twitter.Utilities;

public static class TextUtil
{
    public static char GuessDelim(string line)
    {
        var parts = line.Split("username").Select(x => x.Trim()).ToArray();
        var lp = parts[0];
        var rp = parts[1];

        return string.IsNullOrEmpty(lp) ? rp[0] : lp[^1];
    }
}