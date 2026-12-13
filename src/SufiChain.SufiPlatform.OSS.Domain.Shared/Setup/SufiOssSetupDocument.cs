namespace SufiChain.SufiPlatform.OSS.Setup;

public class SufiOssSetupDocument
{
    public string Persistence { get; set; } = "ef";

    public string? EfProvider { get; set; }

    public string? ConnectionString { get; set; }

    public string? Redis { get; set; }

    public string? Qdrant { get; set; }

    public string? AppUrl { get; set; }

    public string? DisplayName { get; set; }
}

public static class SufiOssPersistenceKinds
{
    public const string Ef = "ef";
    public const string Mongo = "mongo";
}

public static class SufiOssEfProviders
{
    public const string SqlServer = "SqlServer";
    public const string PostgreSql = "PostgreSql";
    public const string MySql = "MySql";
    public const string MariaDB = "MariaDB";
    public const string Sqlite = "Sqlite";
}
