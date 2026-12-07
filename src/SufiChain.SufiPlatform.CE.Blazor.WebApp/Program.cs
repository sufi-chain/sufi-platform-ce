using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using SufiChain.SufiPlatform.CE.Setup;
using SufiChain.SufiPlatform.Licensing;
using Volo.Abp;

namespace SufiChain.SufiPlatform.CE;

public class Program
{
    public static async Task<int> Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.Async(c => c.Console())
            .CreateLogger();

        try
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Host.UseSerilog();

            if (!SufiCeSetupStore.Exists())
            {
                builder.Services.AddRazorPages();
                builder.Services.AddServerSideBlazor();
                var setupApp = builder.Build();
                setupApp.UseStaticFiles();
                setupApp.UseRouting();
                setupApp.MapRazorPages();
                setupApp.MapBlazorHub();
                setupApp.MapFallbackToPage("/_SetupHost");
                await setupApp.RunAsync();
                return 0;
            }

            builder.Host.UseAutofac();
            var setup = SufiCeSetupStore.Load();
            ApplySetup(builder.Configuration, setup);
            var module = string.Equals(setup?.Persistence, SufiCePersistenceKinds.Mongo, StringComparison.OrdinalIgnoreCase)
                ? typeof(SufiCeMongoHostModule)
                : typeof(SufiCeEfHostModule);

            if (module == typeof(SufiCeEfHostModule))
            {
                await SufiCeEfSchemaMigrator.MigrateAsync(setup);
            }

            await builder.AddApplicationAsync(module);
            var app = builder.Build();
            if (app.Services.GetRequiredService<ILicenseGate>() is not LicenseGate)
            {
                throw new InvalidOperationException("ILicenseGate must be the licensing runtime LicenseGate.");
            }

            await app.InitializeApplicationAsync();
            await app.RunAsync();
            return 0;
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "CE host terminated.");
            return 1;
        }
        finally
        {
            await Log.CloseAndFlushAsync();
        }
    }

    private static void ApplySetup(IConfigurationManager configuration, SufiCeSetupDocument? setup)
    {
        if (setup is null)
        {
            return;
        }

        if (!string.IsNullOrWhiteSpace(setup.ConnectionString))
        {
            configuration["ConnectionStrings:Default"] = setup.ConnectionString;
        }

        if (!string.IsNullOrWhiteSpace(setup.AppUrl))
        {
            configuration["App:SelfUrl"] = setup.AppUrl;
            configuration["App:CorsOrigins"] = setup.AppUrl;
            configuration["App:RedirectAllowedUrls"] = setup.AppUrl;
        }

        if (!string.IsNullOrWhiteSpace(setup.Redis))
        {
            configuration["Redis:IsEnabled"] = "true";
            configuration["Redis:Configuration"] = setup.Redis;
        }

        if (!string.IsNullOrWhiteSpace(setup.Qdrant))
        {
            configuration["VectorStore:Qdrant:Url"] = setup.Qdrant;
        }
    }
}
