using SufiChain.SufiPlatform.OSS.Hosting;
using SufiChain.SufiPlatform.UI.Navigation;

namespace SufiChain.SufiPlatform.OSS.Blazor.WebApp.Hosting;

/// <summary>
/// Drops tenant-management entries after other contributors run.
/// </summary>
public sealed class OssHostOnlyMenuContributor : IMenuContributor
{
    public Task ConfigureMenuAsync(MenuConfigurationContext context)
    {
        SufiOssHostOnly.PruneMenus(
            context.Menu.Items,
            item => item.Name,
            item => item.Url,
            item => item.Items);
        return Task.CompletedTask;
    }
}
