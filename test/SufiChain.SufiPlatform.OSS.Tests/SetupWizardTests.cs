using System.Net.Http.Headers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using SufiChain.SufiPlatform.OSS.Setup;
using Xunit;

namespace SufiChain.SufiPlatform.OSS.Tests;

public class SetupWizardTests
{
    [Fact]
    public async Task SetupHost_starts_and_serves_wizard_without_license_fields()
    {
        var app = SufiOssSetupHost.Build(configure: builder => builder.WebHost.UseUrls("http://127.0.0.1:0"));
        try
        {
            Assert.False(app.Configuration.GetSection("SufiLicensing").Exists());
            await app.StartAsync();

            using var client = new HttpClient { BaseAddress = new Uri(app.Urls.Single()) };
            var english = await client.GetStringAsync("/_SetupHost");
            Assert.Contains("Open Source", english, StringComparison.Ordinal);
            Assert.Contains("host-only", english, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("https://sufichain.com", english, StringComparison.Ordinal);
            Assert.DoesNotContain("Community" + " Edition", english, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("Community" + " Education", english, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("Licence token", english, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("License key", english, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("Public key", english, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("confirm URL", english, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("tenant name", english, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("Public URL", english, StringComparison.Ordinal);
            Assert.Contains("Redis", english, StringComparison.Ordinal);
            Assert.Contains("Qdrant", english, StringComparison.Ordinal);

            using var faRequest = new HttpRequestMessage(HttpMethod.Get, "/_SetupHost");
            faRequest.Headers.AcceptLanguage.Add(new StringWithQualityHeaderValue("fa"));
            using var faResponse = await client.SendAsync(faRequest);
            faResponse.EnsureSuccessStatusCode();
            var farsi = await faResponse.Content.ReadAsStringAsync();
            Assert.Contains("متن‌باز", farsi, StringComparison.Ordinal);
            Assert.Contains("میزبان", farsi, StringComparison.Ordinal);
            Assert.Contains("https://sufichain.com", farsi, StringComparison.Ordinal);
        }
        finally
        {
            await app.StopAsync();
            await app.DisposeAsync();
        }
    }

    [Fact]
    public void SetupWizard_completes_with_zero_license_data()
    {
        var directory = Directory.CreateTempSubdirectory("sufi-oss-setup-");
        try
        {
            var path = Path.Combine(directory.FullName, "oss-setup.json");
            var model = new SufiOssSetupDocument
            {
                DisplayName = "Workspace",
                AppUrl = "http://localhost:8080",
                Persistence = SufiOssPersistenceKinds.Ef,
                EfProvider = SufiOssEfProviders.Sqlite,
                ConnectionString = "Data Source=/app/data/sufioss.db",
                Redis = "redis:6379",
                Qdrant = "http://qdrant:6334"
            };

            var error = SufiOssSetupCompletion.TrySave(model, path);

            Assert.Null(error);
            Assert.True(File.Exists(path));
            var json = File.ReadAllText(path);
            Assert.DoesNotContain("license", json, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("licence", json, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("PublicKey", json, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("ConfirmUrl", json, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("http://localhost:8080", json, StringComparison.Ordinal);
            Assert.Contains("redis:6379", json, StringComparison.Ordinal);
            Assert.Contains("qdrant:6334", json, StringComparison.Ordinal);
            Assert.Contains("sufioss.db", json, StringComparison.Ordinal);
            Assert.Empty(Directory.GetFiles(directory.FullName, "*license*"));
            Assert.Empty(Directory.GetFiles(directory.FullName, "*licence*"));
            Assert.False(File.Exists(Path.Combine(directory.FullName, "ce-license.json")));
            Assert.False(File.Exists(Path.Combine(directory.FullName, "oss-license.json")));

            var loaded = SufiOssSetupStore.Load(path);
            Assert.NotNull(loaded);
            Assert.Equal(model.AppUrl, loaded.AppUrl);
            Assert.Equal(model.Persistence, loaded.Persistence);
            Assert.Equal(model.ConnectionString, loaded.ConnectionString);
            Assert.Equal(model.Redis, loaded.Redis);
            Assert.Equal(model.Qdrant, loaded.Qdrant);
            Assert.Equal(model.DisplayName, loaded.DisplayName);

            var propertyNames = typeof(SufiOssSetupDocument).GetProperties().Select(property => property.Name).ToArray();
            Assert.DoesNotContain("LicenseToken", propertyNames);
            Assert.DoesNotContain("PublicKeyPem", propertyNames);
            Assert.DoesNotContain("ConfirmUrl", propertyNames);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    [Fact]
    public void SetupWizard_does_not_require_license_data()
    {
        var error = SufiOssSetupCompletion.TrySave(new SufiOssSetupDocument());
        Assert.Equal("Public URL is required.", error);
        Assert.DoesNotContain("licen", error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void OpenSource_wording_is_translated_for_en_fa_ar_and_es()
    {
        Assert.Equal("Open Source setup", SufiOssSetupTexts.Get(SufiOssSetupTexts.Heading, "en"));
        Assert.Equal("Sufi Platform Open Source setup", SufiOssSetupTexts.Get(SufiOssSetupTexts.Title, "en"));
        Assert.Contains("متن‌باز", SufiOssSetupTexts.Get(SufiOssSetupTexts.Heading, "fa"), StringComparison.Ordinal);
        Assert.Contains("متن‌باز", SufiOssSetupTexts.Get(SufiOssSetupTexts.Title, "fa"), StringComparison.Ordinal);
        Assert.Contains("المصدر المفتوح", SufiOssSetupTexts.Get(SufiOssSetupTexts.Heading, "ar"), StringComparison.Ordinal);
        Assert.Contains("المصدر المفتوح", SufiOssSetupTexts.Get(SufiOssSetupTexts.Title, "ar"), StringComparison.Ordinal);
        Assert.Contains("código abierto", SufiOssSetupTexts.Get(SufiOssSetupTexts.Heading, "es"), StringComparison.Ordinal);
        Assert.Contains("código abierto", SufiOssSetupTexts.Get(SufiOssSetupTexts.Title, "es"), StringComparison.Ordinal);

        foreach (var culture in new[] { "en", "fa", "ar", "es" })
        {
            var notice = SufiOssSetupTexts.Get(SufiOssSetupTexts.HostOnlyNotice, culture);
            Assert.Contains("https://sufichain.com", notice, StringComparison.Ordinal);
            Assert.NotEqual(SufiOssSetupTexts.HostOnlyNotice, notice);
        }
    }
}
