using SufiChain.SufiPlatform.Application.Services;

namespace SufiChain.SufiPlatform.OSS.Import;

public interface IOssWorkspaceImportAppService : IApplicationService
{
    Task ImportAsync(byte[] zipContent);
}
