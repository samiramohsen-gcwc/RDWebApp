using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using App.Authorization;
using Template.Authorization.Roles;
using Template.Authorization.Users;
using Template.MultiTenancy;
using Microsoft.Extensions.Logging;
using App.Domain.Uow;
using App.UI;
using App;
using Microsoft.AspNetCore.Authentication.Cookies;
using System;
using Template.Authorization;
using System.Threading.Tasks;

namespace Template.Identity
{
    public class SecurityStampValidator : AppSecurityStampValidator<Tenant, Role, User>
    {
        private readonly PermissionChecker _permissionChecker;

        public SecurityStampValidator(
            IOptions<SecurityStampValidatorOptions> options,
            SignInManager signInManager,
            ILoggerFactory loggerFactory,
            PermissionChecker permissionChecker,
            IUnitOfWorkManager unitOfWorkManager)
            : base(options, signInManager, loggerFactory, unitOfWorkManager)
        {
            _permissionChecker = permissionChecker;
        }

        public override Task ValidateAsync(CookieValidatePrincipalContext context)
        {
            return base.ValidateAsync(context);
        }
    }
}
