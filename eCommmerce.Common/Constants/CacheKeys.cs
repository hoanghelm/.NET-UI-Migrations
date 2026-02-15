namespace eCommmerce.Common.Constants;

public static class CacheKeys
{
    public const string Categories = "master:categories";
    public const string Roles = "master:roles";
    public const string Permissions = "master:permissions";
    public const string RolePermissions = "master:role-permissions:{0}";

    public static string RolePermissionKey(Guid roleId) => string.Format(RolePermissions, roleId);
}
