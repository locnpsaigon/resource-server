using ResourceServer.Localization;
using Volo.Abp.Application.Services;

namespace ResourceServer;

/* Inherit your application services from this class.
 */
public abstract class ResourceServerAppService : ApplicationService
{
    protected ResourceServerAppService()
    {
        LocalizationResource = typeof(ResourceServerResource);
    }
}
