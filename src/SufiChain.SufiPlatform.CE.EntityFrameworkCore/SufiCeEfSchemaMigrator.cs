using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using SufiChain.SufiPlatform.CE.Setup;
using SufiChain.SufiPlatform.Editions.EntityFrameworkCore;
using SufiChain.SufiPlatform.Features.EntityFrameworkCore;
using SufiChain.SufiPlatform.Identity.EntityFrameworkCore;
using SufiChain.SufiPlatform.OpenIddict.EntityFrameworkCore;
using SufiChain.SufiPlatform.Permissions.EntityFrameworkCore;
using SufiChain.SufiPlatform.Settings.EntityFrameworkCore;
using SufiChain.SufiPlatform.SufiCom.EntityFrameworkCore;
using SufiChain.SufiPlatform.Tenants.EntityFrameworkCore;

namespace SufiChain.SufiPlatform.CE;

/// <summary>
/// Creates the CE EF schema before seed and before licensing reads identity.
/// Contexts that ship migrations use <see cref="DatabaseFacade.MigrateAsync"/>.
/// Contexts without a migration use the relational creator so a second context
/// can add its tables to a database the first context already created.
/// </summary>
public static class SufiCeEfSchemaMigrator
{
    public static async Task MigrateAsync(SufiCeSetupDocument? setup, CancellationToken cancellationToken = default)
    {
        if (setup is null ||
            string.Equals(setup.Persistence, SufiCePersistenceKinds.Mongo, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        await MigrateContextAsync(new SufiIdentityDbContext(Options<SufiIdentityDbContext>(setup)), cancellationToken);
        await MigrateContextAsync(new TenantsDbContext(Options<TenantsDbContext>(setup)), cancellationToken);
        await MigrateContextAsync(new SettingsDbContext(Options<SettingsDbContext>(setup)), cancellationToken);
        await MigrateContextAsync(new FeaturesDbContext(Options<FeaturesDbContext>(setup)), cancellationToken);
        await MigrateContextAsync(new PermissionsDbContext(Options<PermissionsDbContext>(setup)), cancellationToken);
        await MigrateContextAsync(new SufiComDbContext(Options<SufiComDbContext>(setup)), cancellationToken);
        await MigrateContextAsync(new OpenIddictDbContext(Options<OpenIddictDbContext>(setup)), cancellationToken);
        await MigrateContextAsync(new EditionsDbContext(Options<EditionsDbContext>(setup)), cancellationToken);
    }

    private static DbContextOptions<TContext> Options<TContext>(SufiCeSetupDocument setup)
        where TContext : DbContext
    {
        var builder = new DbContextOptionsBuilder<TContext>();
        SufiCeEntityFrameworkCoreModule.ApplyProvider(builder, setup);
        return builder.Options;
    }

    private static async Task MigrateContextAsync(DbContext context, CancellationToken cancellationToken)
    {
        await using (context)
        {
            if (context.Database.GetMigrations().Any())
            {
                await context.Database.MigrateAsync(cancellationToken);
                return;
            }

            var creator = context.GetService<IRelationalDatabaseCreator>();
            if (!await creator.ExistsAsync(cancellationToken))
            {
                await creator.CreateAsync(cancellationToken);
                return;
            }

            try
            {
                await creator.CreateTablesAsync(cancellationToken);
            }
            catch (Exception exception) when (AlreadyExists(exception))
            {
            }
        }
    }

    private static bool AlreadyExists(Exception exception)
    {
        var message = exception.ToString();
        return message.Contains("already exists", StringComparison.OrdinalIgnoreCase)
            || message.Contains("There is already an object named", StringComparison.OrdinalIgnoreCase);
    }
}
