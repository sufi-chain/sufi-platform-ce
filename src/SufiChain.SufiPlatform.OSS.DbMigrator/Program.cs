using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using SufiChain.SufiPlatform.OSS;
using SufiChain.SufiPlatform.OSS.Setup;
using Volo.Abp;
using Volo.Abp.Data;

namespace SufiChain.SufiPlatform.OSS.DbMigrator;

public class Program
{
    public static async Task<int> Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration().WriteTo.Console().CreateLogger();
        try
        {
            if (!SufiOssSetupStore.Exists())
            {
                Log.Information("OSS setup file is missing. Skipping migrate until first-run wizard saves.");
                return 0;
            }

            var setup = SufiOssSetupStore.Load();
            var module = string.Equals(setup?.Persistence, SufiOssPersistenceKinds.Mongo, StringComparison.OrdinalIgnoreCase)
                ? typeof(SufiOssMongoHostModule)
                : typeof(SufiOssEfHostModule);

            using var application = await AbpApplicationFactory.CreateAsync(module, options =>
            {
                options.UseAutofac();
                options.AddDataMigrationEnvironment();
                options.Services.AddLogging(c => c.AddSerilog());
            });
            if (module == typeof(SufiOssEfHostModule))
            {
                await SufiOssEfSchemaMigrator.MigrateAsync(setup);
            }

            await application.InitializeAsync();
            var seeder = application.ServiceProvider.GetRequiredService<IDataSeeder>();
            await seeder.SeedAsync();
            await application.ShutdownAsync();
            return 0;
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "OSS migrator failed.");
            return 1;
        }
    }
}
