using Abp.Authorization;
using GRC.Authorization.Roles;
using GRC.Authorization.Users;

namespace GRC.Authorization
{
    public class PermissionChecker : PermissionChecker<Role, User>
    {
        public PermissionChecker(UserManager userManager)
            : base(userManager)
        {

        }
    }
}
