using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using App.Authorization;
using Template.Authorization.Roles;
using App.Domain.Uow;

namespace Template.Authorization.Users
{
    public class UserClaimsPrincipalFactory : AppUserClaimsPrincipalFactory<User, Role>
    {
        public UserClaimsPrincipalFactory(
            UserManager userManager,
            RoleManager roleManager,
            IOptions<IdentityOptions> optionsAccessor,
            IUnitOfWorkManager unitOfWorkManager)
            : base(
                  userManager,
                  roleManager,
                  optionsAccessor,
                  unitOfWorkManager)
        {
        }
    }
}
