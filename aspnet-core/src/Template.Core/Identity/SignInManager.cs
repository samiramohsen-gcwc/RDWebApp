using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using App.Authorization;
using App.Authorization.Users;
using App.Configuration;
using App.Domain.Uow;
using Template.Authorization.Roles;
using Template.Authorization.Users;
using Template.MultiTenancy;
using App.Runtime.Session;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Template.Configuration;

namespace Template.Identity
{
    public class SignInManager : AppSignInManager<Tenant, Role, User>
    {
        private readonly ISettingManager _settingManager;
        private readonly IAppSession _appSession;

        public SignInManager(
            UserManager userManager,
            IHttpContextAccessor contextAccessor,
            UserClaimsPrincipalFactory claimsFactory,
            IOptions<IdentityOptions> optionsAccessor,
            ILogger<SignInManager<User>> logger,
            IUnitOfWorkManager unitOfWorkManager,
            ISettingManager settingManager,
            IAuthenticationSchemeProvider schemes,
            IUserConfirmation<User> userConfirmation,
            IAppSession appSession)
            : base(userManager, contextAccessor, claimsFactory, optionsAccessor, logger, unitOfWorkManager, settingManager, schemes, userConfirmation)
        {
            _settingManager = settingManager;
            _appSession = appSession;
        }

        public override async Task<IEnumerable<AuthenticationScheme>> GetExternalAuthenticationSchemesAsync()
        {
            var schemes = await base.GetExternalAuthenticationSchemesAsync();

            if (_appSession.TenantId.HasValue)
            {
                schemes = schemes.Where(IsSchemeEnabledOnTenant);
            }

            return schemes;
        }

        private bool IsSchemeEnabledOnTenant(AuthenticationScheme scheme)
        {
            switch (scheme.Name)
            {
                case "OpenIdConnect":
                    return !_settingManager.GetSettingValueForTenant<bool>(AppSettingNames.ExternalLoginProvider.Tenant.OpenIdConnect_IsDeactivated, _appSession.GetTenantId());
                case "Microsoft":
                    return !_settingManager.GetSettingValueForTenant<bool>(AppSettingNames.ExternalLoginProvider.Tenant.Microsoft_IsDeactivated, _appSession.GetTenantId());
                case "Google":
                    return !_settingManager.GetSettingValueForTenant<bool>(AppSettingNames.ExternalLoginProvider.Tenant.Google_IsDeactivated, _appSession.GetTenantId());
                case "Twitter":
                    return !_settingManager.GetSettingValueForTenant<bool>(AppSettingNames.ExternalLoginProvider.Tenant.Twitter_IsDeactivated, _appSession.GetTenantId());
                case "Facebook":
                    return !_settingManager.GetSettingValueForTenant<bool>(AppSettingNames.ExternalLoginProvider.Tenant.Facebook_IsDeactivated, _appSession.GetTenantId());
                case "WsFederation":
                    return !_settingManager.GetSettingValueForTenant<bool>(AppSettingNames.ExternalLoginProvider.Tenant.WsFederation_IsDeactivated, _appSession.GetTenantId());
                default: return true;
            }
        }
    }

}
