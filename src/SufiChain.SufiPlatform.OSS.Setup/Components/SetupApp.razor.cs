using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Hosting;
using SufiChain.SufiPlatform.OSS.Setup;

namespace SufiChain.SufiPlatform.OSS.Setup;

public partial class SetupApp
{
    private SufiOssSetupDocument _model = CreateDefault();
    private string? _error;

    [Inject] private IHostApplicationLifetime Lifetime { get; set; } = default!;

    private static SufiOssSetupDocument CreateDefault()
    {
        var inContainer = string.Equals(
            Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER"),
            "true",
            StringComparison.OrdinalIgnoreCase);

        return new SufiOssSetupDocument
        {
            AppUrl = "http://localhost:8080",
            Persistence = SufiOssPersistenceKinds.Ef,
            Redis = inContainer ? "redis:6379" : "127.0.0.1:6379",
            Qdrant = inContainer ? "http://qdrant:6334" : "http://127.0.0.1:6334"
        };
    }

    private string ConnectionHint => SuggestConnection(_model) ?? string.Empty;

    private void OnEngineChanged()
    {
        var suggestion = SuggestConnection(_model);
        if (string.IsNullOrWhiteSpace(suggestion))
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(_model.ConnectionString) || IsKnownSuggestion(_model.ConnectionString))
        {
            _model.ConnectionString = suggestion;
        }
    }

    private static bool IsKnownSuggestion(string value)
    {
        return value == SuggestFor(SufiOssPersistenceKinds.Mongo, null)
            || value == SuggestFor(SufiOssPersistenceKinds.Ef, SufiOssEfProviders.SqlServer)
            || value == SuggestFor(SufiOssPersistenceKinds.Ef, SufiOssEfProviders.PostgreSql)
            || value == SuggestFor(SufiOssPersistenceKinds.Ef, SufiOssEfProviders.MySql)
            || value == SuggestFor(SufiOssPersistenceKinds.Ef, SufiOssEfProviders.MariaDB)
            || value == SuggestFor(SufiOssPersistenceKinds.Ef, SufiOssEfProviders.Sqlite);
    }

    private static string? SuggestConnection(SufiOssSetupDocument model)
    {
        if (string.Equals(model.Persistence, SufiOssPersistenceKinds.Mongo, StringComparison.OrdinalIgnoreCase))
        {
            return SuggestFor(SufiOssPersistenceKinds.Mongo, null);
        }

        return string.IsNullOrWhiteSpace(model.EfProvider)
            ? null
            : SuggestFor(SufiOssPersistenceKinds.Ef, model.EfProvider);
    }

    private static string SuggestFor(string persistence, string? efProvider)
    {
        if (string.Equals(persistence, SufiOssPersistenceKinds.Mongo, StringComparison.OrdinalIgnoreCase))
        {
            return "mongodb://mongo:27017/SufiOss";
        }

        return efProvider switch
        {
            SufiOssEfProviders.PostgreSql => "Host=postgres;Port=5432;Database=SufiOss;Username=sufi;Password=Your3Strong2Password",
            SufiOssEfProviders.MySql => "Server=mysql;Port=3306;Database=SufiOss;User=sufi;Password=Your3Strong2Password",
            SufiOssEfProviders.MariaDB => "Server=mariadb;Port=3306;Database=SufiOss;User=sufi;Password=Your3Strong2Password",
            SufiOssEfProviders.Sqlite => "Data Source=/app/data/sufioss.db",
            SufiOssEfProviders.SqlServer => "Server=sqlserver,1433;Database=SufiOss;User Id=sa;Password=Your3Strong2Password;TrustServerCertificate=True",
            _ => string.Empty
        };
    }

    private Task SaveAsync()
    {
        try
        {
            var error = SufiOssSetupCompletion.TrySave(_model);
            if (error is not null)
            {
                _error = error;
                return Task.CompletedTask;
            }

            Lifetime.StopApplication();
        }
        catch (Exception ex)
        {
            _error = ex.Message;
        }

        return Task.CompletedTask;
    }
}
