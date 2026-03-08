using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Template.Authentication.TwoFactor.Google;
using Template.Authorization;
using Template.Authorization.Roles;
using Template.Authorization.Users;
using Template.Editions;
using Template.MultiTenancy;

namespace Template.Identity
{
    public static class IdentityRegistrar
    {
        public static IdentityBuilder Register(IServiceCollection services)
        {
            services.AddLogging();

            return services.AddAppIdentity<Tenant, User, Role>(options =>
            {
                options.Tokens.ProviderMap[GoogleAuthenticatorProvider.Name] = new TokenProviderDescriptor(typeof(GoogleAuthenticatorProvider));
            })
                .AddAppTenantManager<TenantManager>()
                .AddAppUserManager<UserManager>()
                .AddAppRoleManager<RoleManager>()
                .AddAppEditionManager<EditionManager>()
                .AddAppUserStore<UserStore>()
                .AddAppRoleStore<RoleStore>()
                .AddAppSignInManager<SignInManager>()
                .AddAppUserClaimsPrincipalFactory<UserClaimsPrincipalFactory>()
                .AddAppSecurityStampValidator<SecurityStampValidator>()
                .AddPermissionChecker<PermissionChecker>()
                .AddDefaultTokenProviders();
        }
    }
}
