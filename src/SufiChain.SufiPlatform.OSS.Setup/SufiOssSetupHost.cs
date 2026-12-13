using System.Text.Encodings.Web;
using System.Text.Unicode;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.WebEncoders;

namespace SufiChain.SufiPlatform.OSS.Setup;

public static class SufiOssSetupHost
{
    public static readonly string[] Cultures = ["en", "fa", "ar", "es"];

    public static WebApplication Build(string[]? args = null, Action<WebApplicationBuilder>? configure = null)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            Args = args ?? [],
            ApplicationName = typeof(SufiOssSetupHost).Assembly.GetName().Name
        });

        configure?.Invoke(builder);

        builder.Services.AddWebEncoders(options =>
        {
            options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All);
        });
        builder.Services.AddLocalization();
        builder.Services.AddRazorPages()
            .AddApplicationPart(typeof(SufiOssSetupHost).Assembly);
        builder.Services.AddServerSideBlazor();

        var app = builder.Build();
        var webRoot = app.Environment.WebRootPath;
        app.UseRequestLocalization(new RequestLocalizationOptions()
            .SetDefaultCulture("en")
            .AddSupportedCultures(Cultures)
            .AddSupportedUICultures(Cultures));
        if (!string.IsNullOrEmpty(webRoot) && Directory.Exists(webRoot))
        {
            app.UseStaticFiles();
        }

        app.UseRouting();
        app.MapRazorPages();
        app.MapBlazorHub();
        app.MapFallbackToPage("/_SetupHost");
        return app;
    }

    public static async Task<int> RunAsync(string[] args, Action<WebApplicationBuilder>? configure = null)
    {
        var app = Build(args, configure);
        await app.RunAsync();
        return 0;
    }
}
