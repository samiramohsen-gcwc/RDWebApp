using App.Authorization.Users;
using App.Configuration.Startup;
using App.Dependency;
using App.Domain.Repositories;
using App.MultiTenancy;
using App.Runtime;
using App.Runtime.Session;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using App.Linq.Extensions;
using System.Linq.Dynamic.Core;
using App.Collections.Extensions;
using Template.Organizations;
using Template.Authorization.Roles;

namespace Template.Sessions
{
    public class AppSession : ClaimsAppSession, ITransientDependency
    {
        private readonly IRepository<OrganizationUnitExtended, long> _organizationUnitRepository;
        private readonly IRepository<UserOrganizationUnit, long> _userOrganizationUnitRepository;
        public AppSession(
            IPrincipalAccessor principalAccessor,
            IMultiTenancyConfig multiTenancy,
            ITenantResolver tenantResolver,
            IAmbientScopeProvider<SessionOverride> sessionOverrideScopeProvider,
            IRepository<OrganizationUnitExtended, long> organizationUnitRepository,
            IRepository<UserOrganizationUnit, long> userOrganizationUnitRepository) :
            base(principalAccessor, multiTenancy, tenantResolver, sessionOverrideScopeProvider)
        {
            _organizationUnitRepository = organizationUnitRepository;
            _userOrganizationUnitRepository = userOrganizationUnitRepository;
        }

        public string UserEmail
        {
            get
            {
                var userEmailClaim = PrincipalAccessor.Principal?.Claims.FirstOrDefault(c => c.Type == "Application_UserEmail");
                if (string.IsNullOrEmpty(userEmailClaim?.Value))
                {
                    return null;
                }

                return userEmailClaim.Value;
            }
        }

        public string UserRole { 
            get 
            { 
                var role = PrincipalAccessor.Principal?.Claims.FirstOrDefault(u => u.Type == ClaimTypes.Role);
                if (!string.IsNullOrEmpty(role?.Value))
                {
                    return role.Value;
                }
                return "";
            } 
        }

        public bool IsSystemAdmin { 
            get 
            {
                var role = PrincipalAccessor.Principal?.Claims.FirstOrDefault(u => u.Type == ClaimTypes.Role);
                if (!string.IsNullOrEmpty(role?.Value) && (role.Value == StaticRoleNames.Tenants.Admin || role.Value == StaticRoleNames.Host.Admin))
                {
                    return true;
                }
                return false;
            } 
        }

        public bool IsManager {
            get
            {
                var role = PrincipalAccessor.Principal?.Claims
                      .FirstOrDefault(u => u.Type == ClaimTypes.Role && u.Value == StaticRoleNames.Tenants.Manager);
                if (!string.IsNullOrEmpty(role?.Value))
                {
                    return true;
                }
                return false;
            } 
           
        }

        public IQueryable<long> OrganizationUnitsManagedByUser
        {
            get
            {
                var mainUnits = _organizationUnitRepository.GetAll()
                    .Where(u => u.ManagerId == UserId || u.ViceManagerId == UserId)
                    .Select(u => u.Id);

                return OrganizationUnitsWithChildren(mainUnits);
            }
        }

        public IQueryable<long> UserOrganizationUnits
        {
            get
            {
                var mainUnits = _userOrganizationUnitRepository.GetAll()
                    .Where(u => u.UserId == UserId)
                    .Select(u => u.OrganizationUnitId);
                return OrganizationUnitsWithChildren(mainUnits);
            }
        }

        private IQueryable<long> OrganizationUnitsWithChildren(IQueryable<long> organizationUnits)
        {
            var childrenUnits = _organizationUnitRepository.GetAll()
                .Where(u => organizationUnits.Contains(u.ParentId.Value))
                .Select(u => u.Id);
            return organizationUnits.Concat(childrenUnits);
        }

        public async Task<long[]> GetOrganizationUnitsManagedByCurrentUser()
        {
            var units = await _organizationUnitRepository.GetAll()
                .Where(u => u.ManagerId == UserId || u.ViceManagerId == UserId)
                .Select(u => u.Id).ToArrayAsync();
            return units;
        }
        public async Task<long[]> GetOrganizationUnitsManagedByUser(long userId)
        {
            var units = await _organizationUnitRepository.GetAll()
                .Where(u => u.ManagerId == userId || u.ViceManagerId == userId)
                .Select(u => u.Id).ToArrayAsync();
            return units;
        }
    }
}
