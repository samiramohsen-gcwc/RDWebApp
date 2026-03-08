using App.Application.Services;
using App.Application.Services.Dto;
using Template.Authorization.Permissions.Dto;

namespace Template.Authorization.Permissions
{
    public interface IPermissionAppService : IApplicationService
    {
        ListResultDto<FlatPermissionWithLevelDto> GetAllPermissions();
    }
}
