using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using App.Application.Services;
using App.IdentityFramework;
using App.Runtime.Session;
using Template.Authorization.Users;
using Template.MultiTenancy;

namespace Template
{
    /// <summary>
    /// Derive your application services from this class.
    /// </summary>
    public abstract class TemplateAppServiceBase : ApplicationService
    {
        public TenantManager TenantManager { get; set; }

        public UserManager UserManager { get; set; }

        protected TemplateAppServiceBase()
        {
            LocalizationSourceName = TemplateConsts.LocalizationSourceName;
        }

        protected virtual async Task<User> GetCurrentUserAsync()
        {
            var user = await UserManager.FindByIdAsync(AppSession.GetUserId().ToString());
            if (user == null)
            {
                throw new Exception("There is no current user!");
            }

            return user;
        }

        protected virtual Task<Tenant> GetCurrentTenantAsync()
        {
            return TenantManager.GetByIdAsync(AppSession.GetTenantId());
        }

        protected virtual void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}
