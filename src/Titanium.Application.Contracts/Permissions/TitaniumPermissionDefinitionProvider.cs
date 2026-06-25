using Titanium.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace Titanium.Permissions;

public class TitaniumPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(TitaniumPermissions.GroupName);

        var booksPermission = myGroup.AddPermission(TitaniumPermissions.Books.Default, L("Permission:Books"));
        booksPermission.AddChild(TitaniumPermissions.Books.Create, L("Permission:Books.Create"));
        booksPermission.AddChild(TitaniumPermissions.Books.Edit, L("Permission:Books.Edit"));
        booksPermission.AddChild(TitaniumPermissions.Books.Delete, L("Permission:Books.Delete"));

        var authorsPermission = myGroup.AddPermission(TitaniumPermissions.Authors.Default, L("Permission:Authors"));
        authorsPermission.AddChild(TitaniumPermissions.Authors.Create, L("Permission:Authors.Create"));
        authorsPermission.AddChild(TitaniumPermissions.Authors.Edit, L("Permission:Authors.Edit"));
        authorsPermission.AddChild(TitaniumPermissions.Authors.Delete, L("Permission:Authors.Delete"));
        //Define your own permissions here. Example:
        //myGroup.AddPermission(TitaniumPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<TitaniumResource>(name);
    }
}
