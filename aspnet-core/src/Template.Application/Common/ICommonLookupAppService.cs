using System.Threading.Tasks;
using Template.Authorization.Users.Dto;
using App.Application.Services;
using App.Application.Services.Dto;
using Template.Common.Dto;

namespace Template.Common
{
    public interface ICommonLookupAppService : IApplicationService
    {
        Task<ListResultDto<UserComboboxItemDto>> GetUsersForCombobox(long? OrganizationUnitId = null);
        Task<PagedResultDto<NameValueDto>> FindUsers(FindUsersInput input);
    }
}