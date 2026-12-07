using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using SufiChain.SufiPlatform.UI.Localization;
using SufiChain.SufiPlatform.UI.Routing;
using SufiChain.SufiPlatform.Account;
using SufiChain.SufiPlatform.Account.Blazor;
using SufiChain.SufiPlatform.AspNetCore.Authentication.Server;
using SufiChain.SufiPlatform.Branding;
using SufiChain.SufiPlatform.Branding.Blazor;
using SufiChain.SufiPlatform.CE.Heartbeat;
using SufiChain.SufiPlatform.CE.Setup;
using SufiChain.SufiPlatform.Dashboard;
using SufiChain.SufiPlatform.Dashboard.Blazor;
using SufiChain.SufiPlatform.Editions;
using SufiChain.SufiPlatform.Editions.Blazor;
using SufiChain.SufiPlatform.HelpDesk;
using SufiChain.SufiPlatform.Identity;
using SufiChain.SufiPlatform.Identity.Blazor;
using SufiChain.SufiPlatform.Licensing;
using SufiChain.SufiPlatform.Licensing.Blazor;
using SufiChain.SufiPlatform.SufiCom;
using SufiChain.SufiPlatform.SufiForms;
using SufiChain.SufiPlatform.Tenants;
using SufiChain.SufiPlatform.Tenants.Blazor;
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
        context.Services.AddRazorComponents()
            .AddInteractiveServerComponents();
        context.Services.Replace(ServiceDescriptor.Scoped<IPreferredLanguageService, CePreferredLanguageService>());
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

    public override void OnApplicationInitialization(ApplicationInitializationContext context)
    {
        var app = context.GetApplicationBuilder();
        var env = context.GetEnvironment();

        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseAbpRequestLocalization();
        app.UseCorrelationId();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseAuthentication();
        app.UseMultiTenancy();
        app.UseUnitOfWork();
        app.UseAuthorization();
        app.UseAntiforgery();
        app.UseConfiguredEndpoints(endpoints =>
        {
            var routerOptions = endpoints.ServiceProvider
                .GetRequiredService<IOptions<SufiRouterOptions>>()
                .Value;
            var assemblies = routerOptions.AdditionalAssemblies
                .Append(typeof(SufiAccountBlazorModule).Assembly)
                .Distinct()
                .ToArray();
            endpoints.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode()
                .AddAdditionalAssemblies(assemblies);
            endpoints.MapPost("/api/ce/license-write-check", async (ILicenseGate gate) =>
            {
                try
                {
                    await gate.EnsureCanWriteAsync("HelpDesk");
                    return Results.Ok(new { allowed = true });
                }
                catch (Exception ex)
                {
                    var code = ex.GetType().GetProperty("Code")?.GetValue(ex) as string;
                    return Results.Json(new { code }, statusCode: 403);
                }
            }).RequireAuthorization();
        });
    }
}

[DependsOn(typeof(SufiCeModule), typeof(SufiCeEntityFrameworkCoreModule))]
public class SufiCeEfHostModule : AbpModule
{
}

public sealed class CePreferredLanguageService : IPreferredLanguageService
{
    public Task SetAsync(string cultureName) => Task.CompletedTask;
}

[DependsOn(typeof(SufiCeModule), typeof(SufiCeMongoDbModule))]
public class SufiCeMongoHostModule : AbpModule
{
}
