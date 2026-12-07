using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using SufiChain.SufiPlatform.CE;
using SufiChain.SufiPlatform.CE.Setup;
using Volo.Abp;
using Volo.Abp.Data;

namespace SufiChain.SufiPlatform.CE.DbMigrator;

public class Program
{
    public static async Task<int> Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration().WriteTo.Console().CreateLogger();
        try
        {
            if (!SufiCeSetupStore.Exists())
            {
                Log.Information("CE setup file is missing. Skipping migrate until first-run wizard saves.");
                return 0;
            }

            var setup = SufiCeSetupStore.Load();
            var module = string.Equals(setup?.Persistence, SufiCePersistenceKinds.Mongo, StringComparison.OrdinalIgnoreCase)
                ? typeof(SufiCeMongoHostModule)
                : typeof(SufiCeEfHostModule);

            using var application = await AbpApplicationFactory.CreateAsync(module, options =>
            {
                options.UseAutofac();
                options.AddDataMigrationEnvironment();
                options.Services.AddLogging(c => c.AddSerilog());
            });
            if (module == typeof(SufiCeEfHostModule))
            {
                await SufiCeEfSchemaMigrator.MigrateAsync(setup);
            }

            await application.InitializeAsync();
            if (application.ServiceProvider.GetRequiredService<ILicenseGate>() is not LicenseGate)
            {
                throw new InvalidOperationException("ILicenseGate must be the licensing runtime LicenseGate.");
            }

            var seeder = application.ServiceProvider.GetRequiredService<IDataSeeder>();
            await seeder.SeedAsync();
            await application.ShutdownAsync();
            return 0;
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "CE migrator failed.");
            return 1;
        }
    }
}
