using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AthenaArchive.Scraper.Twitter.Utilities;

public static class CookieUtil
{
    public static Dictionary<string, string> ParseCookies(string cookies)
    {
        try
        {
            cookies = Encoding.UTF8.GetString(Convert.FromBase64String(cookies));
        }
        catch (FormatException)
        {
            // cookies不是base64编码，继续处理
        }
        catch (DecoderFallbackException exception)
        {
            // 从base64解码出的字节建立utf8字符串失败
            throw new Exception("Parse cookie failed.", exception);
        }

        try
        {
            try
            {
                var result = JsonDocument.Parse(cookies);
                var element = result.RootElement;
                if (element.ValueKind == JsonValueKind.Object &&
                    element.TryGetProperty("cookies", out var cookiesElement))
                {
                    element = cookiesElement;
                }

                if (element.ValueKind == JsonValueKind.Array)
                {
                    return element
                        .EnumerateArray()
                        .ToDictionary(
                            item => item.GetProperty("name").GetString()!,
                            item => item.GetProperty("value").GetString()!
                        );
                    // 不是字符串就是使用者的问题
                }

                if (element.ValueKind == JsonValueKind.Object)
                {
                    return element
                        .EnumerateObject()
                        .ToDictionary(
                            item => item.Name,
                            item => item.Value.GetString()!
                        );
                    // 不是字符串就是使用者的问题
                }
            }
            catch (JsonException)
            {
                // 说明不是json
                return cookies
                    .Split(';')
                    .Select(item => item.Split('='))
                    .Where(item => item.Length == 2)
                    .ToDictionary(
                        item => item[0].Trim(),
                        item => item[1].Trim()
                    );
            }
        }
        catch (Exception)
        {
            // ignored
        }

        throw new Exception($"Invalid cookie value: {cookies}");
    }
}