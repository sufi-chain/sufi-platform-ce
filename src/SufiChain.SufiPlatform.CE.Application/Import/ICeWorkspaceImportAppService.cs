using SufiChain.SufiPlatform.Application.Services;

namespace SufiChain.SufiPlatform.CE.Import;

public interface ICeWorkspaceImportAppService : IApplicationService
{
    Task ImportAsync(byte[] zipContent);
}
