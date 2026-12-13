using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Serilog;
using SufiChain.SufiPlatform.OSS.Setup;
using Volo.Abp;

namespace SufiChain.SufiPlatform.OSS;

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
            if (!SufiOssSetupStore.Exists())
            {
                return await SufiOssSetupHost.RunAsync(args, builder => builder.Host.UseSerilog());
            }

            var builder = WebApplication.CreateBuilder(args);
            builder.Host.UseSerilog();
            builder.Host.UseAutofac();
            var setup = SufiOssSetupStore.Load();
            ApplySetup(builder.Configuration, setup);
            var module = string.Equals(setup?.Persistence, SufiOssPersistenceKinds.Mongo, StringComparison.OrdinalIgnoreCase)
                ? typeof(SufiOssMongoHostModule)
                : typeof(SufiOssEfHostModule);

            if (module == typeof(SufiOssEfHostModule))
            {
                await SufiOssEfSchemaMigrator.MigrateAsync(setup);
            }

            await builder.AddApplicationAsync(module);
            var app = builder.Build();
            await app.InitializeApplicationAsync();
            await app.RunAsync();
            return 0;
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "OSS host terminated.");
            return 1;
        }
        finally
        {
            await Log.CloseAndFlushAsync();
        }
    }

    private static void ApplySetup(IConfigurationManager configuration, SufiOssSetupDocument? setup)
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
