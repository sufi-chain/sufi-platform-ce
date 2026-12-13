using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using SufiChain.SufiPlatform.Account;
using SufiChain.SufiPlatform.Account.Blazor;
using SufiChain.SufiPlatform.AspNetCore.Authentication.Server;
using SufiChain.SufiPlatform.Branding;
using SufiChain.SufiPlatform.Branding.Blazor;
using SufiChain.SufiPlatform.Dashboard;
using SufiChain.SufiPlatform.Dashboard.Blazor;
using SufiChain.SufiPlatform.Editions;
using SufiChain.SufiPlatform.Editions.Blazor;
using SufiChain.SufiPlatform.HelpDesk;
using SufiChain.SufiPlatform.Identity;
using SufiChain.SufiPlatform.Identity.Blazor;
using SufiChain.SufiPlatform.OSS.Blazor.WebApp.Hosting;
using SufiChain.SufiPlatform.OSS.Hosting;
using SufiChain.SufiPlatform.SufiCom;
using SufiChain.SufiPlatform.SufiForms;
using SufiChain.SufiPlatform.UI.Localization;
using SufiChain.SufiPlatform.UI.Routing;
using SufiChain.SufiTheme.Blazor.Server;
using Volo.Abp;
using Volo.Abp.AspNetCore.Serilog;
using Volo.Abp.Autofac;
using Volo.Abp.Caching.StackExchangeRedis;
using Volo.Abp.Modularity;

namespace SufiChain.SufiPlatform.OSS;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(AbpAspNetCoreSerilogModule),
    typeof(AbpCachingStackExchangeRedisModule),
    typeof(SufiOssApplicationModule),
    typeof(SufiAuthenticationServerModule),
    typeof(SufiAccountApplicationModule),
    typeof(SufiAccountHttpApiModule),
    typeof(SufiAccountBlazorModule),
    typeof(SufiIdentityApplicationModule),
    typeof(SufiIdentityHttpApiModule),
    typeof(SufiIdentityBlazorModule),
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
public class SufiOssModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddRazorComponents()
            .AddInteractiveServerComponents();
        context.Services.Replace(ServiceDescriptor.Scoped<IPreferredLanguageService, OssPreferredLanguageService>());
        SufiOssHostOnlyEnforcement.Apply(context);
    }

    public override void PostConfigureServices(ServiceConfigurationContext context)
    {
        SufiOssHostOnlyEnforcement.Apply(context);
    }

    public override void OnApplicationInitialization(ApplicationInitializationContext context)
    {
        var app = context.GetApplicationBuilder();
        var env = context.GetEnvironment();

        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.Use(async (httpContext, next) =>
        {
            if (SufiOssHostOnly.IsBlockedPath(httpContext.Request.Path.Value))
            {
                httpContext.Response.StatusCode = StatusCodes.Status404NotFound;
                return;
            }

            await next(httpContext);
        });
        app.UseAbpRequestLocalization();
        app.UseCorrelationId();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseAuthentication();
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
                .Where(assembly => !SufiOssHostOnly.IsTenantOnboardingAssembly(assembly.GetName().Name))
                .Distinct()
                .ToArray();
            endpoints.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode()
                .AddAdditionalAssemblies(assemblies);
        });
    }
}

[DependsOn(typeof(SufiOssModule), typeof(SufiOssEntityFrameworkCoreModule))]
public class SufiOssEfHostModule : AbpModule
{
    public override void PostConfigureServices(ServiceConfigurationContext context)
    {
        SufiOssHostOnlyEnforcement.Apply(context);
    }
}

public sealed class OssPreferredLanguageService : IPreferredLanguageService
{
    public Task SetAsync(string cultureName) => Task.CompletedTask;
}

[DependsOn(typeof(SufiOssModule), typeof(SufiOssMongoDbModule))]
public class SufiOssMongoHostModule : AbpModule
{
    public override void PostConfigureServices(ServiceConfigurationContext context)
    {
        SufiOssHostOnlyEnforcement.Apply(context);
    }
}
