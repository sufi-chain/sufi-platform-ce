using SufiChain.SufiPlatform.Licensing;

namespace SufiChain.SufiPlatform.CE.Setup;

public static class SufiCeSetupLicense
{
    public const string Required = "A valid licence key is required. Setup cannot finish without one.";

    public const string Invalid = "The licence key is not valid. Check the key and the public key.";

    public const string Expired = "The licence key has expired.";

    public static string? RejectReason(string? token, string? publicKeyPem, DateTimeOffset? utcNow = null)
    {
        if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(publicKeyPem))
        {
            return Required;
        }

        LicenseEntitlement entitlement;
        try
        {
            entitlement = new LicenseTokenService().Validate(token, publicKeyPem, expectedInstanceId: null);
        }
        catch (Exception)
        {
            return Invalid;
        }

        if (!entitlement.SignatureValid || !entitlement.IsPresent)
        {
            return Invalid;
        }

        var now = utcNow ?? DateTimeOffset.UtcNow;
        if (entitlement.ExpiresAt is { } expires && expires <= now)
        {
            return Expired;
        }

        return null;
    }
}
