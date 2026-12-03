using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SufiChain.SufiPlatform.Account;
using SufiChain.SufiPlatform.AspNetCore.Authentication.Server;
using SufiChain.SufiPlatform.Branding;
using SufiChain.SufiPlatform.CE.Heartbeat;
using SufiChain.SufiPlatform.CE.Setup;
using SufiChain.SufiPlatform.Dashboard;
using SufiChain.SufiPlatform.Editions;
using SufiChain.SufiPlatform.HelpDesk;
using SufiChain.SufiPlatform.Identity;
using SufiChain.SufiPlatform.Licensing;
using SufiChain.SufiPlatform.Licensing.Blazor;
using SufiChain.SufiPlatform.SufiCom;
using SufiChain.SufiPlatform.SufiForms;
using SufiChain.SufiPlatform.Tenants;
using SufiChain.SufiTheme.Blazor.Server;
using Volo.Abp;
using Volo.Abp.AspNetCore.MultiTenancy;
using Volo.Abp.AspNetCore.Serilog;
using Volo.Abp.Autofac;
using Volo.Abp.Caching.StackExchangeRedis;
using Volo.Abp.Modularity;

namespace SufiChain.SufiPlatform.CE;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(AbpAspNetCoreMultiTenancyModule),
    typeof(AbpAspNetCoreSerilogModule),
    typeof(AbpCachingStackExchangeRedisModule),
    typeof(SufiCeApplicationModule),
    typeof(SufiLicensingRuntimeModule),
    typeof(SufiLicensingBlazorModule),
    typeof(SufiAuthenticationServerModule),
    typeof(SufiAccountApplicationModule),
    typeof(SufiAccountHttpApiModule),
    typeof(SufiAccountBlazorModule),
    typeof(SufiIdentityApplicationModule),
    typeof(SufiIdentityHttpApiModule),
    typeof(SufiIdentityBlazorModule),
    typeof(SufiTenantsApplicationModule),
    typeof(SufiTenantsHttpApiModule),
    typeof(SufiTenantsBlazorModule),
    typeof(SufiEditionsApplicationModule),
    typeof(SufiEditionsHttpApiModule),
    typeof(SufiEditionsBlazorModule),
    typeof(SufiBrandingApplicationModule),
    typeof(SufiBrandingBlazorModule),
    typeof(SufiDashboardApplicationModule),
    typeof(SufiDashboardBlazorModule),
    typeof(HelpDeskApplicationModule),
    typeof(HelpDeskBlazorModule),
    typeof(SufiFormsApplicationModule),
    typeof(SufiComApplicationModule),
    typeof(SufiComForeignHostGatewayModule),
    typeof(SufiThemeBlazorServerModule))]
public class SufiCeModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.Replace(ServiceDescriptor.Transient<ILicenseHeartbeatReporter, IdentityLicenseHeartbeatReporter>());
        var setup = SufiCeSetupStore.Load();
        if (setup is not null)
        {
            Configure<SufiLicensingOptions>(options =>
            {
                options.ConfirmUrl = setup.ConfirmUrl;
                options.PublicKeyPem = setup.PublicKeyPem;
                options.LicensePath = "data/ce-license.json";
            });
        }
    }
}

[DependsOn(typeof(SufiCeModule), typeof(SufiCeEntityFrameworkCoreModule))]
public class SufiCeEfHostModule : AbpModule
{
}

[DependsOn(typeof(SufiCeModule), typeof(SufiCeMongoDbModule))]
public class SufiCeMongoHostModule : AbpModule
{
}
