using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SufiChain.SufiPlatform.CE.Setup;
using SufiChain.SufiPlatform.Editions.EntityFrameworkCore;
using SufiChain.SufiPlatform.Features.EntityFrameworkCore;
using SufiChain.SufiPlatform.Identity.EntityFrameworkCore;
using SufiChain.SufiPlatform.OpenIddict.EntityFrameworkCore;
using SufiChain.SufiPlatform.Permissions.EntityFrameworkCore;
using SufiChain.SufiPlatform.Settings.EntityFrameworkCore;
using SufiChain.SufiPlatform.SufiCom.EntityFrameworkCore;
using SufiChain.SufiPlatform.Tenants.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Modularity;

namespace SufiChain.SufiPlatform.CE;

[DependsOn(
    typeof(SufiIdentityEntityFrameworkCoreModule),
    typeof(SufiTenantsEntityFrameworkCoreModule),
    typeof(SufiSettingsEntityFrameworkCoreModule),
    typeof(SufiFeaturesEntityFrameworkCoreModule),
    typeof(SufiPermissionsEntityFrameworkCoreModule),
    typeof(SufiComEntityFrameworkCoreModule),
    typeof(SufiOpenIddictEntityFrameworkCoreModule),
    typeof(SufiEditionsEntityFrameworkCoreModule))]
public class SufiCeEntityFrameworkCoreModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        var setup = SufiCeSetupStore.Load();
        context.Services.AddTransient<ISufiPermissionsDbContext>(sp => sp.GetRequiredService<PermissionsDbContext>());
        Configure<AbpDbContextOptions>(options =>
        {
            options.Configure(builder => ApplyProvider(builder.DbContextOptions, setup));
        });
    }

    public static void ApplyProvider(DbContextOptionsBuilder builder, SufiCeSetupDocument? setup)
    {
        var connection = setup?.ConnectionString
            ?? "Server=localhost;Database=SufiCe;Trusted_Connection=True;TrustServerCertificate=True";
        var provider = setup?.EfProvider ?? SufiCeEfProviders.SqlServer;
        switch (provider)
        {
            case SufiCeEfProviders.PostgreSql:
                builder.UseNpgsql(connection);
                break;
            case SufiCeEfProviders.MySql:
            case SufiCeEfProviders.MariaDB:
                builder.UseMySQL(connection);
                break;
            case SufiCeEfProviders.Sqlite:
                builder.UseSqlite(connection);
                break;
            default:
                builder.UseSqlServer(connection);
                break;
        }
    }
}
