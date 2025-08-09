using System.Text.Json;
using static AthenaArchive.Scraper.Twitter.Constant;

namespace AthenaArchive.Scraper.Twitter;

public class Api
{
    public Api()
    {
        //TODO
    }


    #region General Helpers

    protected (HttpResponseMessage? responseMessage, int newTotal, bool hasNextPage) IsEnd(HttpResponseMessage responseMessage, Dictionary<string, string> res, string? current,
        int count, int limit)
    {
        var newCount = res.Count;
        var newTotal=count+newCount;
        var isRes=newCount>0;
        var isCur = current==null;
        var isLim=limit>0 && newTotal>=limit;

        return (isRes ? responseMessage : null, newTotal, isCur && !isLim);
    }

    protected string? GetCursor(JsonElement obj, string cursorType = "Bottom")
    {
        var cursor = Utils.FindObject(obj, (x) =>
        {
            x.TryGetProperty("cursorType", out var element);
            return element.GetString() == cursorType;
        } );
        return cursor?.GetProperty("value").GetString();
    }

    #endregion

    #region GraphQL Helpers

    protected object? GraphQLItems(string op, Dictionary<string, string> kv, Dictionary<string, bool>? ft = null,
        int limit = -1, string cursorType = "Bottom")
    {
        var queue = op.Split('/')[^1];
        var cursor = string.Empty;
        var count = 0;
        var active =true;

        var keyValue=kv.ToDictionary(x => x.Key, x => x.Value);
        // TODO
        var feature=ft switch
        {
            null => GqlFeatures,
            _ => GqlFeatures.Concat(ft)
        };
        

    }

    #endregion
}