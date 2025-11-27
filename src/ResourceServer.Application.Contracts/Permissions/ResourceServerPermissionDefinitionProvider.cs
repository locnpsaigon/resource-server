using ResourceServer.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace ResourceServer.Permissions;

public class ResourceServerPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(ResourceServerPermissions.GroupName);

        //Define your own permissions here. Example:
        //myGroup.AddPermission(ResourceServerPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<ResourceServerResource>(name);
    }
}
