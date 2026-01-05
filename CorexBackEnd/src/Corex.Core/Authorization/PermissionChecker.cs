using Abp.Authorization;
using Corex.Authorization.Roles;
using Corex.Authorization.Users;

namespace Corex.Authorization;

public class PermissionChecker : PermissionChecker<Role, User>
{
    public PermissionChecker(UserManager userManager)
        : base(userManager)
    {
    }
}
