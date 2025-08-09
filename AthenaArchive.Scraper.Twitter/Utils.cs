using System.Text.Json;

namespace AthenaArchive.Scraper.Twitter;

public static class Utils
{
    public static JsonElement? FindObject(JsonElement obj, Func<JsonElement, bool> predicate)
    {
        if (obj.ValueKind != JsonValueKind.Object)
        {
            return null;
        }
        
        if (predicate(obj))
        {
            return obj;
        }

        foreach (var value in obj.EnumerateObject())
        {
            switch (value.Value.ValueKind)
            {
                case JsonValueKind.Object:
                    var res=FindObject(value.Value, predicate);
                    if (res != null)
                    {
                        return res;
                    }
                    break;
                case JsonValueKind.Array:
                    foreach (var item in value.Value.EnumerateArray())
                    {
                         res=FindObject(item, predicate);
                        if (res != null)
                        {
                            return res;
                        }
                    }
                    break;
                default:
                    continue;
            }
        }

        return null;
    }
}