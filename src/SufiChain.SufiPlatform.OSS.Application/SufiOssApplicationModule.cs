using SufiChain.SufiPlatform.Branding;
using SufiChain.SufiPlatform.Ddd;
using Volo.Abp.Modularity;

namespace SufiChain.SufiPlatform.OSS;

[DependsOn(
    typeof(SufiDddApplicationModule),
    typeof(SufiBrandingApplicationModule))]
public class SufiOssApplicationModule : AbpModule
{
}
