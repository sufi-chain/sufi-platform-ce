using Microsoft.Extensions.DependencyInjection;
using SufiChain.SufiPlatform.CE.Setup;
using SufiChain.SufiPlatform.Editions.MongoDB;
using SufiChain.SufiPlatform.Features.MongoDB;
using SufiChain.SufiPlatform.Identity.MongoDB;
using SufiChain.SufiPlatform.OpenIddict.MongoDB;
using SufiChain.SufiPlatform.Permissions.MongoDB;
using SufiChain.SufiPlatform.Settings.MongoDB;
using SufiChain.SufiPlatform.Tenants.MongoDB;
using Volo.Abp.Data;
using Volo.Abp.Modularity;
using Volo.Abp.MongoDB;

namespace SufiChain.SufiPlatform.CE;

[DependsOn(
    typeof(SufiIdentityMongoDbModule),
    typeof(SufiTenantsMongoDbModule),
    typeof(SufiSettingsMongoDbModule),
    typeof(SufiFeaturesMongoDbModule),
    typeof(SufiPermissionsMongoDbModule),
    typeof(SufiOpenIddictMongoDbModule),
    typeof(SufiEditionsMongoDbModule))]
public class SufiCeMongoDbModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        var setup = SufiCeSetupStore.Load();
        var connection = setup?.ConnectionString ?? "mongodb://localhost:27017/SufiCe";
        Configure<AbpMongoDbOptions>(options =>
        {
            // Connection strings stay in configuration; this documents the CE Mongo composition.
        });
        context.Services.Configure<AbpDbConnectionOptions>(options =>
        {
            options.ConnectionStrings.Default = connection;
        });
    }
}
