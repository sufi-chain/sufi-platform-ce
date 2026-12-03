namespace SufiChain.SufiPlatform.CE.Setup;

public class SufiCeSetupDocument
{
    public string Persistence { get; set; } = "ef";

    public string? EfProvider { get; set; }

    public string? ConnectionString { get; set; }

    public string? Redis { get; set; }

    public string? Qdrant { get; set; }

    public string? AppUrl { get; set; }

    public string? LicenseToken { get; set; }

    public string? DisplayName { get; set; }

    public string? ConfirmUrl { get; set; }

    public string? PublicKeyPem { get; set; }
}

public static class SufiCePersistenceKinds
{
    public const string Ef = "ef";
    public const string Mongo = "mongo";
}

public static class SufiCeEfProviders
{
    public const string SqlServer = "SqlServer";
    public const string PostgreSql = "PostgreSql";
    public const string MySql = "MySql";
    public const string MariaDB = "MariaDB";
    public const string Sqlite = "Sqlite";
}
