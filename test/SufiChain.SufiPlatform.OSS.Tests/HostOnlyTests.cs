using SufiChain.SufiPlatform.OSS.Hosting;
using Volo.Abp.MultiTenancy;
using Xunit;

namespace SufiChain.SufiPlatform.OSS.Tests;

public class HostOnlyTests
{
    [Fact]
    public void Multi_tenancy_is_forced_off()
    {
        var options = new AbpMultiTenancyOptions { IsEnabled = true };
        SufiOssHostOnly.Apply(options);
        Assert.False(SufiOssHostOnly.MultiTenancyEnabled);
        Assert.False(options.IsEnabled);
    }

    [Theory]
    [InlineData("/api/tenants")]
    [InlineData("/api/tenants/tenants")]
    [InlineData("/api/tenants/tenant-lookup")]
    [InlineData("/API/Tenants/tenants/")]
    [InlineData("/api/multi-tenancy/tenants")]
    [InlineData("/Account/SwitchTenant")]
    [InlineData("/account/switchtenant?tenantName=acme")]
    [InlineData("/panel/admin/tenant-management/tenants")]
    [InlineData("/panel/admin/tenant-management/tenants/11111111-1111-1111-1111-111111111111/settings")]
    public void Tenant_onboarding_and_switch_paths_are_blocked(string path)
    {
        Assert.True(SufiOssHostOnly.IsBlockedPath(path));
    }

    [Theory]
    [InlineData("/api/ce/license-write-check")]
    [InlineData("/account/login")]
    [InlineData("/account/register")]
    [InlineData("/panel/admin/editions")]
    [InlineData("/panel/dashboard")]
    [InlineData("/_SetupHost")]
    public void Ordinary_host_paths_stay_open(string path)
    {
        Assert.False(SufiOssHostOnly.IsBlockedPath(path));
    }

    [Fact]
    public void Tenant_menus_are_removed_and_edition_menu_stays()
    {
        var saas = Node("SufiSaas", null);
        saas.Children.Add(Node("SufiTenants", "/panel/admin/tenant-management/tenants"));
        saas.Children.Add(Node("SufiEditions.Editions", "/panel/admin/editions"));
        var root = new List<MenuNode>
        {
            Node("Administration", null, saas),
            Node("SufiTenants.Tenants", "/panel/admin/tenant-management/tenants")
        };

        SufiOssHostOnly.PruneMenus(root, item => item.Name, item => item.Url, item => item.Children);

        var administration = Assert.Single(root);
        var saasGroup = Assert.Single(administration.Children);
        Assert.Equal("SufiSaas", saasGroup.Name);
        var remaining = Assert.Single(saasGroup.Children);
        Assert.Equal("SufiEditions.Editions", remaining.Name);
        Assert.Equal("/panel/admin/editions", remaining.Url);
    }

    [Fact]
    public void Empty_saas_group_is_removed_when_only_tenants_were_present()
    {
        var saas = Node("SufiSaas", null, Node("SufiTenants", "/panel/admin/tenant-management/tenants"));
        var root = new List<MenuNode> { saas };

        SufiOssHostOnly.PruneMenus(root, item => item.Name, item => item.Url, item => item.Children);

        Assert.Empty(root);
    }

    [Theory]
    [InlineData("SufiChain.SufiPlatform.Tenants.Blazor", true)]
    [InlineData("SufiChain.SufiPlatform.Tenants.HttpApi", true)]
    [InlineData("SufiChain.SufiPlatform.Tenants.Application", true)]
    [InlineData("SufiChain.SufiPlatform.Tenants.Application.Contracts", false)]
    [InlineData("SufiChain.SufiPlatform.Tenants.EntityFrameworkCore", false)]
    [InlineData("SufiChain.SufiPlatform.Tenants.MongoDB", false)]
    [InlineData("SufiChain.SufiPlatform.Tenants.Domain", false)]
    [InlineData("SufiChain.SufiPlatform.Editions.Blazor", false)]
    public void Tenant_onboarding_assemblies_are_identified(string assemblyName, bool blocked)
    {
        Assert.Equal(blocked, SufiOssHostOnly.IsTenantOnboardingAssembly(assemblyName));
    }

    [Fact]
    public void Host_module_does_not_load_tenant_management_and_forces_host_only()
    {
        var module = ReadRepoFile("src/SufiChain.SufiPlatform.OSS.Blazor.WebApp/SufiOssModule.cs");
        var enforcement = ReadRepoFile("src/SufiChain.SufiPlatform.OSS.Blazor.WebApp/Hosting/SufiOssHostOnlyEnforcement.cs");
        var project = ReadRepoFile("src/SufiChain.SufiPlatform.OSS.Blazor.WebApp/SufiChain.SufiPlatform.OSS.Blazor.WebApp.csproj");

        Assert.Contains("SufiOssHostOnly.Apply", enforcement, StringComparison.Ordinal);
        Assert.Contains("OssHostOnlyTenantSelectorVisibility", enforcement, StringComparison.Ordinal);
        Assert.Contains("OssHostOnlyMenuContributor", enforcement, StringComparison.Ordinal);
        Assert.Contains("OssHostOnlyStartupFilter", enforcement, StringComparison.Ordinal);
        Assert.Contains("SufiOssHostOnlyEnforcement.Apply", module, StringComparison.Ordinal);
        Assert.Contains("IsBlockedPath", module, StringComparison.Ordinal);
        Assert.Contains("IsTenantOnboardingAssembly", module, StringComparison.Ordinal);
        Assert.DoesNotContain("UseMultiTenancy(", module, StringComparison.Ordinal);
        Assert.DoesNotContain("SufiTenantsApplicationModule", module, StringComparison.Ordinal);
        Assert.DoesNotContain("SufiTenantsHttpApiModule", module, StringComparison.Ordinal);
        Assert.DoesNotContain("SufiTenantsBlazorModule", module, StringComparison.Ordinal);
        Assert.DoesNotContain("AbpAspNetCoreMultiTenancyModule", module, StringComparison.Ordinal);

        Assert.DoesNotContain("SufiChain.SufiPlatform.Tenants.Application\"", project, StringComparison.Ordinal);
        Assert.DoesNotContain("SufiChain.SufiPlatform.Tenants.HttpApi\"", project, StringComparison.Ordinal);
        Assert.DoesNotContain("SufiChain.SufiPlatform.Tenants.Blazor\"", project, StringComparison.Ordinal);
        Assert.DoesNotContain("Volo.Abp.AspNetCore.MultiTenancy", project, StringComparison.Ordinal);
    }

    [Fact]
    public void Readme_states_host_only_and_points_enterprise_onboarding_at_sufichain()
    {
        var readme = ReadRepoFile("README.md");
        Assert.Contains("host-only", readme, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("single organization", readme, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("https://sufichain.com", readme, StringComparison.Ordinal);
        Assert.Contains("Enterprise licenses", readme, StringComparison.Ordinal);
        Assert.Contains("Sufi Cloud SaaS", readme, StringComparison.Ordinal);
    }

    private static MenuNode Node(string name, string? url, params MenuNode[] children)
    {
        var node = new MenuNode(name, url);
        node.Children.AddRange(children);
        return node;
    }

    private static string ReadRepoFile(string relativePath)
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "SufiChain.SufiPlatform.OSS.slnx")))
        {
            dir = dir.Parent;
        }

        Assert.NotNull(dir);
        return File.ReadAllText(Path.Combine(dir!.FullName, relativePath));
    }

    private sealed class MenuNode
    {
        public MenuNode(string name, string? url)
        {
            Name = name;
            Url = url;
        }

        public string Name { get; }

        public string? Url { get; }

        public List<MenuNode> Children { get; } = [];
    }
}
