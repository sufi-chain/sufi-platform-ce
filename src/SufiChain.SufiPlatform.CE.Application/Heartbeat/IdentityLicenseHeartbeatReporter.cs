using SufiChain.SufiPlatform.Identity;
using SufiChain.SufiPlatform.Licensing;
using Volo.Abp.DependencyInjection;

namespace SufiChain.SufiPlatform.CE.Heartbeat;

/// <summary>
/// Local usage for the licence gate. The daily confirm does not send these figures.
/// </summary>
public class IdentityLicenseHeartbeatReporter : ILicenseHeartbeatReporter, ITransientDependency
{
    private readonly IIdentityUserRepository _users;

    public IdentityLicenseHeartbeatReporter(IIdentityUserRepository users)
    {
        _users = users;
    }

    public async Task<LicenseHeartbeatSnapshot> CaptureAsync(CancellationToken cancellationToken = default)
    {
        var total = await _users.GetCountAsync(cancellationToken: cancellationToken);
        // notActive true is the inactive set on both EF and Mongo. Active seats are the rest.
        var inactive = await _users.GetCountAsync(notActive: true, cancellationToken: cancellationToken);
        var active = total - inactive;
        if (active < 0)
        {
            active = 0;
        }

        if (active > int.MaxValue)
        {
            active = int.MaxValue;
        }

        return new LicenseHeartbeatSnapshot
        {
            UserCount = (int)active,
            DatabaseBytes = 0
        };
    }
}
