namespace SufiChain.SufiPlatform.OSS.Setup;

public static class SufiOssSetupCompletion
{
    public static string? TrySave(SufiOssSetupDocument model, string? configuredPath = null)
    {
        if (string.IsNullOrWhiteSpace(model.AppUrl))
        {
            return "Public URL is required.";
        }

        if (string.Equals(model.Persistence, SufiOssPersistenceKinds.Ef, StringComparison.OrdinalIgnoreCase)
            && string.IsNullOrWhiteSpace(model.EfProvider))
        {
            return "Choose an EF provider. SQL Server is not assumed.";
        }

        if (string.IsNullOrWhiteSpace(model.ConnectionString))
        {
            return "Connection string is required after you choose the engine.";
        }

        SufiOssSetupStore.Save(model, configuredPath);
        return null;
    }
}
