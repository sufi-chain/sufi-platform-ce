using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SufiChain.SufiPlatform.Branding;
using SufiChain.SufiPlatform.CE.Heartbeat;
using SufiChain.SufiPlatform.Ddd;
using SufiChain.SufiPlatform.Licensing;
using Volo.Abp.Modularity;

namespace SufiChain.SufiPlatform.CE;

[DependsOn(
    typeof(SufiDddApplicationModule),
    typeof(SufiLicensingRuntimeModule),
    typeof(SufiBrandingApplicationModule))]
public class SufiCeApplicationModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.Replace(ServiceDescriptor.Transient<ILicenseHeartbeatReporter, IdentityLicenseHeartbeatReporter>());
    }
}
