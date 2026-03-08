using App.Authorization.Roles;
using App.Domain.Repositories;
using App.Domain.Uow;
using Template.Authorization.Users;

namespace Template.Authorization.Roles
{
    public class RoleStore : AppRoleStore<Role, User>
    {
        public RoleStore(
            IUnitOfWorkManager unitOfWorkManager,
            IRepository<Role> roleRepository,
            IRepository<RolePermissionSetting, long> rolePermissionSettingRepository)
            : base(
                unitOfWorkManager,
                roleRepository,
                rolePermissionSettingRepository)
        {
        }
    }
}
