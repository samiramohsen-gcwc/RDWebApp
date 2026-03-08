using System.Linq;
using System.Threading.Tasks;
using App.Application.Services.Dto;
using App.Authorization;
using App.Collections.Extensions;
using App.Extensions;
using App.Linq.Extensions;
using App.Runtime.Session;
using Microsoft.EntityFrameworkCore;
using Template.Common.Dto;
using Template.Authorization.Users;
using App.Domain.Repositories;
using Template.Organizations.Dto;
using Template.Organizations;
using Template.Sessions;
using Template.Authorization.Users.Dto;
using Template.EmployeeAssetsRecord.EmpAssetSource.Dto;
using Template.EmployeeAssetsRecord;
using Template.EmployeeAssetsRecord.EmpAssetType.Dto;
using System;
using Template.EmployeeAssetsRecord.EmpAssetAttribute.Dto;

namespace Template.Common
{
    [AppAuthorize]
    public class CommonLookupAppService : TemplateAppServiceBase, ICommonLookupAppService
    {
        private readonly IRepository<User, long> _usersRepository;
        private readonly IRepository<OrganizationUnitExtended, long> _organizationUnitRepository;
        private readonly IRepository<AssetSource, Guid> _assetSourceRepository;
        private readonly IRepository<AssetType, Guid> _assetTypeRepository;
        private readonly IRepository<AssetType, Guid> _assetAttributeRepository;

        public CommonLookupAppService(
            IRepository<User, long> usersRepository,
            IRepository<OrganizationUnitExtended, long> organizationUnitRepository,
            IRepository<AssetSource, Guid> assetSourceRepository,
            IRepository<AssetType, Guid> assetTypeRepository, IRepository<AssetType, Guid> assetAttributeRepository)
        {
            _usersRepository = usersRepository;
            _organizationUnitRepository = organizationUnitRepository;
            _assetSourceRepository = assetSourceRepository;  
            _assetTypeRepository = assetTypeRepository;
            _assetAttributeRepository = assetAttributeRepository;
        }

        public async Task<PagedResultDto<NameValueDto>> FindUsers(FindUsersInput input)
        {
            if (AppSession.TenantId != null)
            {
                //Prevent tenants to get other tenant's users.
                input.TenantId = AppSession.TenantId;
            }

            using (CurrentUnitOfWork.SetTenantId(input.TenantId))
            {
                var query = UserManager.Users
                    .WhereIf(
                        !input.Filter.IsNullOrWhiteSpace(),
                        u =>
                            u.Name.Contains(input.Filter) ||
                            u.Surname.Contains(input.Filter) ||
                            u.UserName.Contains(input.Filter) ||
                            u.EmailAddress.Contains(input.Filter)
                    ).WhereIf(input.ExcludeCurrentUser, u => u.Id != AppSession.GetUserId());

                var userCount = await query.CountAsync();
                var users = await query
                    .OrderBy(u => u.Name)
                    .ThenBy(u => u.Surname)
                    .PageBy(input)
                    .ToListAsync();

                return new PagedResultDto<NameValueDto>(
                    userCount,
                    users.Select(u =>
                        new NameValueDto(
                            u.FullName + " (" + u.EmailAddress + ")",
                            u.Id.ToString()
                            )
                        ).ToList()
                    );
            }
        }

     

        public async Task<ListResultDto<UserComboboxItemDto>> GetUsersForCombobox(long? OrganizationUnitId = null)
        {
            var users = await _usersRepository.GetAllIncluding(u => u.OrganizationUnits)
                .WhereIf(OrganizationUnitId.HasValue, e => e.OrganizationUnits.Any(ou => ou.OrganizationUnitId == OrganizationUnitId))
                .Select(u => new UserComboboxItemDto(u.Id.ToString(), u.FullName, null)
                {
                    EmailAddress = u.EmailAddress,
                    OrganizationUnitId = u.OrganizationUnits != null
                    ? u.OrganizationUnits.FirstOrDefault(ou => !OrganizationUnitId.HasValue || ou.OrganizationUnitId == OrganizationUnitId).OrganizationUnitId
                    : null
                }).ToListAsync();
            return new ListResultDto<UserComboboxItemDto>(users);
        }

        public async Task<ListResultDto<OrganizationUnitDto>> GetOrganizationUnitsForCombobox()
        {
            var organizationUnits = await _organizationUnitRepository.GetAll()
                .Select(u => new OrganizationUnitDto()
                {
                    Id = u.Id,
                    ParentId = u.ParentId,
                    DisplayName = u.DisplayName,
                    ManagerId = u.ManagerId,
                    ViceManagerId = u.ViceManagerId
                }).ToListAsync();
            return new ListResultDto<OrganizationUnitDto>(organizationUnits);
        }

        public async Task<ListResultDto<AssetSourceDto>> GetAssetSourcesForCombobox()
        {
            var assetSources = await _assetSourceRepository.GetAll()
                .Select(u => new AssetSourceDto()
                {
                    Id = u.Id,
                    Name = u.Name
                }).ToListAsync();
            return new ListResultDto<AssetSourceDto>(assetSources);
        }

        public async Task<ListResultDto<AssetTypeDto>> GetAssetTypesForCombobox()
        {
            var assetTypes = await _assetTypeRepository.GetAll()
                .Select(u => new AssetTypeDto()
                {
                    Id = u.Id,
                    Name = u.Name
                }).ToListAsync();
            return new ListResultDto<AssetTypeDto>(assetTypes);
        }

        public async Task<ListResultDto<AssetAttributeDto>> GetAssetAttributesForCombobox()
        {
            var assetAttributes = await _assetAttributeRepository.GetAll()
                .Select(u => new AssetAttributeDto()
                {
                    Id = u.Id,
                    Name = u.Name
                }).ToListAsync();
            return new ListResultDto<AssetAttributeDto>(assetAttributes);
        }
    }
}
