using Volo.Abp.Reflection;

namespace Titanium.Framework.Permissions;

public class FrameworkPermissions
{
    public const string GroupName = "Framework";

    public static string[] GetAll()
    {
        return ReflectionHelper.GetPublicConstantsRecursively(typeof(FrameworkPermissions));
    }
}
