using System.Text.Json;

namespace SufiChain.SufiPlatform.OSS.Setup;

public static class SufiOssSetupStore
{
    public const string DefaultPath = "data/oss-setup.json";

    public static string ResolvePath(string? configuredPath = null)
    {
        var path = string.IsNullOrWhiteSpace(configuredPath) ? DefaultPath : configuredPath;
        return Path.IsPathRooted(path) ? path : Path.GetFullPath(path);
    }

    public static bool Exists(string? configuredPath = null) => File.Exists(ResolvePath(configuredPath));

    public static SufiOssSetupDocument? Load(string? configuredPath = null)
    {
        var path = ResolvePath(configuredPath);
        if (!File.Exists(path))
        {
            return null;
        }

        return JsonSerializer.Deserialize<SufiOssSetupDocument>(File.ReadAllText(path));
    }

    public static void Save(SufiOssSetupDocument document, string? configuredPath = null)
    {
        var path = ResolvePath(configuredPath);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, JsonSerializer.Serialize(document, new JsonSerializerOptions { WriteIndented = true }));
    }
}
