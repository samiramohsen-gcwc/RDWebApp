using App.AspNetCore.Mvc.Controllers;
using App.Web.Configuration;
using App.Web.Models.AppUserConfiguration;
using Template.Authorization.Roles;
using Template.Authorization.Users;
using Template.Organizations.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Template.Web.Host.Controllers
{
    public class UserConfigurationController : AppController
    {
        private readonly UserManager _userManager;
        private readonly AppUserConfigurationBuilder _appUserConfigurationBuilder;
        private readonly IOrganizationUnitRepository _organizationUnitRepository;
        public UserConfigurationController(
            UserManager userManager,
            AppUserConfigurationBuilder appUserConfigurationBuilder,
            IOrganizationUnitRepository organizationUnitRepository)
        {
            _userManager = userManager;
            _appUserConfigurationBuilder = appUserConfigurationBuilder;
            _organizationUnitRepository = organizationUnitRepository;
        }

        public async Task<JsonResult> GetAll()
        {
            var userConfig = await _appUserConfigurationBuilder.GetAll();
            if (AppSession.UserId.HasValue)
            {
                var currentUser = await _userManager.GetUserByIdAsync(AppSession.UserId.Value);
                var isSystemAdmin = await _userManager.IsInRoleAsync(currentUser, StaticRoleNames.Tenants.Admin);
                var userOrgnizationUnits = (await _userManager.GetOrganizationUnitsAsync(currentUser)).Select(unit => unit.Id).ToArray();
                var organizationUnitsManagedByUser = (await _organizationUnitRepository.OrganizationUnitsManagedByUser(currentUser.Id)).Select(u => u.Id).ToArray();

                var session = new UserSessionConfigDto()
                {
                    ImpersonatorTenantId = userConfig.Session.ImpersonatorTenantId,
                    ImpersonatorUserId = userConfig.Session.ImpersonatorUserId,
                    MultiTenancySide = userConfig.Session.MultiTenancySide,
                    TenantId = userConfig.Session.TenantId,
                    UserId = userConfig.Session.UserId,
                    UserEmail = currentUser.EmailAddress,
                    IsSystemAdmin = isSystemAdmin,
                    OrgnizationUnitsManagedByUser = organizationUnitsManagedByUser,
                    UserOrgnizationUnits = userOrgnizationUnits,
                };
                userConfig.Session = session;
            }
            return Json(userConfig);
        }
    }

    public class UserSessionConfigDto : AppUserSessionConfigDto
    {
        public long[] OrgnizationUnitsManagedByUser { get; set; }
        public long[] UserOrgnizationUnits { get; set; }
        public string UserEmail { get; set; }
        public bool IsSystemAdmin { get; set; }
    }
}
