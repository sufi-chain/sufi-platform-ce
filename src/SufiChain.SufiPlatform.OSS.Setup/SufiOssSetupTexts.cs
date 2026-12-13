using System.Globalization;
using System.Reflection;
using System.Text.Json;

namespace SufiChain.SufiPlatform.OSS.Setup;

public static class SufiOssSetupTexts
{
    public const string Title = "Title";
    public const string Heading = "Heading";
    public const string HostOnlyNotice = "HostOnlyNotice";

    public static string Get(string key, string? culture = null)
    {
        var cultureName = string.IsNullOrWhiteSpace(culture)
            ? CultureInfo.CurrentUICulture.Name
            : culture;

        foreach (var candidate in Candidates(cultureName))
        {
            var map = Load(candidate);
            if (map is not null && map.TryGetValue(key, out var value))
            {
                return value;
            }
        }

        return key;
    }

    private static IEnumerable<string> Candidates(string cultureName)
    {
        yield return cultureName;
        var dash = cultureName.IndexOf('-');
        if (dash > 0)
        {
            yield return cultureName[..dash];
        }

        if (!cultureName.Equals("en", StringComparison.OrdinalIgnoreCase))
        {
            yield return "en";
        }
    }

    private static Dictionary<string, string>? Load(string culture)
    {
        var stream = Assembly.GetExecutingAssembly()
            .GetManifestResourceStream($"SufiOss.Localization.{culture}.json");
        if (stream is null)
        {
            return null;
        }

        using (stream)
        {
            return JsonSerializer.Deserialize<Dictionary<string, string>>(stream);
        }
    }
}
