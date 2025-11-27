using Microsoft.Extensions.Localization;
using ResourceServer.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace ResourceServer;

[Dependency(ReplaceServices = true)]
public class ResourceServerBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<ResourceServerResource> _localizer;

    public ResourceServerBrandingProvider(IStringLocalizer<ResourceServerResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
