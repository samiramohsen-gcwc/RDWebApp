using System.Threading.Tasks;
using App.Authorization.Users;
using Template.Authorization.Users;

namespace Template.Authorization
{
    public static class UserManagerExtensions
    {
        public static async Task<User> GetAdminAsync(this UserManager userManager)
        {
            return await userManager.FindByNameAsync(AppUserBase.AdminUserName);
        }
    }
}
