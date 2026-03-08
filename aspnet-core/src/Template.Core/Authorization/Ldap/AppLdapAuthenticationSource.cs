using App.Zero.Ldap.Authentication;
using App.Zero.Ldap.Configuration;

using Template.MultiTenancy;
using Template.Authorization.Users;

namespace Template.Authorization.Ldap
{
    public class AppLdapAuthenticationSource : LdapAuthenticationSource<Tenant, User>
    {
        public AppLdapAuthenticationSource(ILdapSettings settings, IAppZeroLdapModuleConfig ldapModuleConfig)
            : base(settings, ldapModuleConfig)
        {
        }
    }
}