using ResourceServer.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace ResourceServer.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class ResourceServerController : AbpControllerBase
{
    protected ResourceServerController()
    {
        LocalizationResource = typeof(ResourceServerResource);
    }
}
