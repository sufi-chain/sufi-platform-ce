using System.Text.Json;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Hosting;
using SufiChain.SufiPlatform.CE.Setup;

namespace SufiChain.SufiPlatform.CE.Setup;

public partial class SetupApp
{
    private SufiCeSetupDocument _model = CreateDefault();
    private string? _error;

    [Inject] private IHostApplicationLifetime Lifetime { get; set; } = default!;

    private static SufiCeSetupDocument CreateDefault()
    {
        var inContainer = string.Equals(
            Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER"),
            "true",
            StringComparison.OrdinalIgnoreCase);

        return new SufiCeSetupDocument
        {
            AppUrl = "http://localhost:8080",
            Persistence = SufiCePersistenceKinds.Ef,
            Redis = inContainer ? "redis:6379" : "127.0.0.1:6379",
            Qdrant = inContainer ? "http://qdrant:6334" : "http://127.0.0.1:6334",
            ConfirmUrl = "https://console.sufichain.com/api/saas/licenses/confirm"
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
        return value == SuggestFor(SufiCePersistenceKinds.Mongo, null)
            || value == SuggestFor(SufiCePersistenceKinds.Ef, SufiCeEfProviders.SqlServer)
            || value == SuggestFor(SufiCePersistenceKinds.Ef, SufiCeEfProviders.PostgreSql)
            || value == SuggestFor(SufiCePersistenceKinds.Ef, SufiCeEfProviders.MySql)
            || value == SuggestFor(SufiCePersistenceKinds.Ef, SufiCeEfProviders.MariaDB)
            || value == SuggestFor(SufiCePersistenceKinds.Ef, SufiCeEfProviders.Sqlite);
    }

    private static string? SuggestConnection(SufiCeSetupDocument model)
    {
        if (string.Equals(model.Persistence, SufiCePersistenceKinds.Mongo, StringComparison.OrdinalIgnoreCase))
        {
            return SuggestFor(SufiCePersistenceKinds.Mongo, null);
        }

        return string.IsNullOrWhiteSpace(model.EfProvider)
            ? null
            : SuggestFor(SufiCePersistenceKinds.Ef, model.EfProvider);
    }

    private static string SuggestFor(string persistence, string? efProvider)
    {
        if (string.Equals(persistence, SufiCePersistenceKinds.Mongo, StringComparison.OrdinalIgnoreCase))
        {
            return "mongodb://mongo:27017/SufiCe";
        }

        return efProvider switch
        {
            SufiCeEfProviders.PostgreSql => "Host=postgres;Port=5432;Database=SufiCe;Username=sufi;Password=Your3Strong2Password",
            SufiCeEfProviders.MySql => "Server=mysql;Port=3306;Database=SufiCe;User=sufi;Password=Your3Strong2Password",
            SufiCeEfProviders.MariaDB => "Server=mariadb;Port=3306;Database=SufiCe;User=sufi;Password=Your3Strong2Password",
            SufiCeEfProviders.Sqlite => "Data Source=/app/data/sufice.db",
            SufiCeEfProviders.SqlServer => "Server=sqlserver,1433;Database=SufiCe;User Id=sa;Password=Your3Strong2Password;TrustServerCertificate=True",
            _ => string.Empty
        };
    }

    private Task SaveAsync()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(_model.AppUrl))
            {
                _error = "Public URL is required.";
                return Task.CompletedTask;
            }

            if (string.Equals(_model.Persistence, SufiCePersistenceKinds.Ef, StringComparison.OrdinalIgnoreCase)
                && string.IsNullOrWhiteSpace(_model.EfProvider))
            {
                _error = "Choose an EF provider. SQL Server is not assumed.";
                return Task.CompletedTask;
            }

            if (string.IsNullOrWhiteSpace(_model.ConnectionString))
            {
                _error = "Connection string is required after you choose the engine.";
                return Task.CompletedTask;
            }

            var rejection = SufiCeSetupLicense.RejectReason(_model.LicenseToken, _model.PublicKeyPem);
            if (rejection is not null)
            {
                _error = rejection;
                return Task.CompletedTask;
            }

            SufiCeSetupStore.Save(_model);
            Directory.CreateDirectory("data");
            File.WriteAllText(
                "data/ce-license.json",
                JsonSerializer.Serialize(new { Token = _model.LicenseToken }));

            Lifetime.StopApplication();
        }
        catch (Exception ex)
        {
            _error = ex.Message;
        }

        return Task.CompletedTask;
    }
}
