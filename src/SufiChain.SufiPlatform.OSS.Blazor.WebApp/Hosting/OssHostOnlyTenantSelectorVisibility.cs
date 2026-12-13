using SufiChain.SufiPlatform.UI.MultiTenancy;

namespace SufiChain.SufiPlatform.OSS.Blazor.WebApp.Hosting;

/// <summary>
/// The account layout hides the tenant switcher when this returns false.
/// </summary>
public sealed class OssHostOnlyTenantSelectorVisibility : ITenantSelectorVisibilityService
{
    public Task<(bool Show, string Mode)> GetOptionsAsync() =>
        Task.FromResult((false, "None"));
}
