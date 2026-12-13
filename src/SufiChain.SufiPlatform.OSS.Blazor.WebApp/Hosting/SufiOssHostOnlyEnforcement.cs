using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SufiChain.SufiPlatform.OSS.Hosting;
using SufiChain.SufiPlatform.UI.MultiTenancy;
using SufiChain.SufiPlatform.UI.Navigation;
using SufiChain.SufiPlatform.UI.Routing;
using Volo.Abp.Modularity;
using Volo.Abp.MultiTenancy;

namespace SufiChain.SufiPlatform.OSS.Blazor.WebApp.Hosting;

public static class SufiOssHostOnlyEnforcement
{
    public static void Apply(ServiceConfigurationContext context)
    {
        context.Services.Configure<AbpMultiTenancyOptions>(SufiOssHostOnly.Apply);
        context.Services.Replace(ServiceDescriptor.Scoped<ITenantSelectorVisibilityService, OssHostOnlyTenantSelectorVisibility>());
        context.Services.Configure<SufiRouterOptions>(options =>
        {
            options.AdditionalAssemblies.RemoveAll(assembly =>
                SufiOssHostOnly.IsTenantOnboardingAssembly(assembly.GetName().Name));
        });
        context.Services.Configure<SufiNavigationOptions>(options =>
        {
            if (options.MenuContributors.All(contributor => contributor is not OssHostOnlyMenuContributor))
            {
                options.MenuContributors.Add(new OssHostOnlyMenuContributor());
            }
        });
        context.Services.TryAddEnumerable(ServiceDescriptor.Transient<IStartupFilter, OssHostOnlyStartupFilter>());
    }
}
